using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Threading;

namespace LaoWuCat
{
    internal sealed partial class LanPresence
    {
        sealed class ChatPeer
        {
            internal string Key;
            internal bool Validating;
            internal long Until,Announce,Highest;
            internal readonly Queue<long> Sends=new Queue<long>(),Reads=new Queue<long>();
            internal readonly Dictionary<Guid,SeenChat> Seen=new Dictionary<Guid,SeenChat>();
        }
        sealed class SeenChat
        {
            internal long Serial;
            internal string Digest;
            internal byte[] Ack;
        }
        sealed class ChatMail
        {
            internal Peer Peer;
            internal Guid Id;
            internal string Original;
            internal long Serial,Until,Next;
            internal int Attempts;
            internal byte[] Wire;
        }
        internal event Action<LanPlayer,string,string> ChatReceived;
        internal event Action<string,string,bool> ChatDelivered;

        readonly List<ChatMail> outbox=new List<ChatMail>();
        readonly Queue<long> sent=new Queue<long>(),received=new Queue<long>();
        BlockingCollection<Action> chatJobs;
        LanChatCrypto crypto;
        long serial;
        int mailTimeout=6000;
#if TEST
        internal Func<byte[],byte[]> TestChatWire;
        internal void TestChatTimeout(int ms){mailTimeout=ms;}
#endif
        void InitChat()
        {
            try{crypto=new LanChatCrypto();Id=crypto.Id;}
            catch(CryptographicException){Id=Token();}
            catch(NotSupportedException){Id=Token();}
            catch(DllNotFoundException){Id=Token();}
            catch(EntryPointNotFoundException){Id=Token();}
            catch(System.Security.SecurityException){Id=Token();}
        }
        void StopChat()
        {
            if(chatJobs!=null)chatJobs.CompleteAdding();
            else if(crypto!=null)crypto.Dispose();
        }
        void ChatWorker()
        {
            try{
                foreach(var job in chatJobs.GetConsumingEnumerable()){
                    if(chatJobs.IsAddingCompleted)break;
                    job();
                }
            }finally{crypto.Dispose();chatJobs.Dispose();}
        }
        // One bounded worker owns all key agreements, encryption and decryption.
        // No network or crypto waits occur on the dispatcher.
        bool OnWorker(Peer peer,Func<byte[]> run,Action<byte[]> completed)
        {
            if(disposed||crypto==null)return false;
            if(chatJobs==null){
                chatJobs=new BlockingCollection<Action>(48);
                new Thread(ChatWorker){IsBackground=true,Name="LaoWuCat chat"}.Start();
            }
            return chatJobs.TryAdd(delegate{
                byte[] result=null;
                try{result=run();}
                catch(CryptographicException){}
                catch(ArgumentException){}
                catch(NotSupportedException){}
                catch(FormatException){}
                catch(InvalidOperationException){}
                var ui=timer.Dispatcher;
                if(ui.HasShutdownStarted)return;
                ui.BeginInvoke(DispatcherPriority.Background,new Action(delegate{
                    Peer current;
                    if(!disposed&&peers.TryGetValue(peer.Card.Id,out current)&&current==peer)completed(result);
                }));
            });
        }

        // Separate unicast capability keeps the original 8.2 heartbeat intact.
        // A valid public key must hash to the exact advertised session ID.
        void AdvertiseChat(Peer p)
        {
            if(crypto==null||Now<p.Chat.Announce)return;
            p.Chat.Announce=Now+2200;
            Send(p.Address,"J|"+Id+"|"+p.Card.Id+"|"+crypto.PublicKey);
        }
        void ChatHello(Peer p,string key)
        {
            if(crypto==null||p.Chat.Validating||key==crypto.PublicKey)return;
            if(key==p.Chat.Key){p.Chat.Until=Now+15000;return;}
            string sender=p.Card.Id;
            if(p.Chat.Key!=null||!LanChatCrypto.Matches(sender,key))return;
            p.Chat.Validating=OnWorker(p,delegate{
                crypto.Validate(key,sender);return new byte[0];
            },ok=>{
                p.Chat.Validating=false;
                if(ok==null)return;
                p.Chat.Key=key;p.Chat.Until=Now+15000;dirty=true;Flush();
            });
        }
        internal bool CanChat(string peerId)
        {
            Peer p;
            return !disposed&&socket!=null&&peerId!=null&&peers.TryGetValue(peerId,out p)&&
                p.Chat.Key!=null&&Now<p.Chat.Until&&Now-p.Heard<offlineMs;
        }
        static bool RoomInWindow(Queue<long> q,long now,int max)
        {
            while(q.Count>0&&now-q.Peek()>=1000)q.Dequeue();
            return q.Count<max;
        }
        internal bool SendChat(string peerId,string messageId,string text)
        {
            Guid id;
            if(!CanChat(peerId)||messageId==null||messageId.Length!=32||
                !Guid.TryParseExact(messageId,"N",out id)||id==Guid.Empty||!ChatText.Valid(text))return false;
            Peer p=peers[peerId];
            if(outbox.Count>=24||outbox.Any(m=>m.Peer==p&&m.Id==id)||
                outbox.Count(m=>m.Peer==p)>=6||!RoomInWindow(sent,Now,16)||!RoomInWindow(p.Chat.Sends,Now,5))return false;
            var mail=new ChatMail{Peer=p,Id=id,Original=messageId,Serial=++serial,Until=Now+mailTimeout*2};
            var key=p.Chat.Key;
            if(!OnWorker(p,()=>crypto.Seal(key,peerId,Body(id,mail.Serial,text)),wire=>{
                if(!outbox.Contains(mail))return;
                if(wire==null||!CanChat(peerId)||Now>=mail.Until){FinishChat(mail,false);return;}
                mail.Wire=wire;TryTransmit(mail);
            }))return false;
            outbox.Add(mail);sent.Enqueue(Now);p.Chat.Sends.Enqueue(Now);
            return true;
        }
        // The encrypted body contains a kind byte, GUID, little-endian counter
        // and (only for messages) strict UTF-8. ACKs identify the exact attempt.
        static byte[] Body(Guid id,long number,string text)
        {
            var b=new byte[LanChatCrypto.BodyHeader+(text==null?0:Utf8.GetByteCount(text))];
            b[0]=(byte)(text==null?2:1);id.ToByteArray().CopyTo(b,1);BitConverter.GetBytes(number).CopyTo(b,17);
            if(text!=null)Utf8.GetBytes(text,0,text.Length,b,LanChatCrypto.BodyHeader);
            return b;
        }
        void ChatWrite(Peer peer,byte[] wire)
        {
            if(wire==null||!CanChat(peer.Card.Id)||!route.Allows(peer.Address.Address))return;
#if TEST
            if(TestChatWire!=null)wire=TestChatWire((byte[])wire.Clone());
            if(wire==null)return;
#endif
            try{socket.SendTo(wire,peer.Address);}
            catch(SocketException){} // Only the authenticated receipt can confirm delivery.
        }
        // Stop and wait per peer. When an earlier datagram is lost, later
        // messages must not overtake it or replace a newer popup with old text.
        // Other conversations and incoming ACKs never wait behind this peer.
        void TryTransmit(ChatMail mail)
        {
            if(mail.Attempts==0){
                if(outbox.FirstOrDefault(m=>m.Peer==mail.Peer)!=mail)return;
                mail.Until=Now+mailTimeout;
            }
            mail.Next=Now+750*(++mail.Attempts);
            ChatWrite(mail.Peer,mail.Wire);
        }
        void FinishChat(ChatMail mail,bool ok)
        {
            if(!outbox.Remove(mail))return;
            if(ChatDelivered!=null)ChatDelivered(mail.Peer.Card.Id,mail.Original,ok);
        }
        void ForgetChat(Peer p)
        {
            if(p!=null){p.Chat.Key=null;p.Chat.Until=0;}
            foreach(var m in outbox.Where(m=>p==null||p==m.Peer).ToArray())FinishChat(m,false);
        }
        void PumpChat()
        {
            foreach(var p in peers.Values.Where(p=>p.Chat.Key!=null&&Now>=p.Chat.Until).ToArray()){
                ForgetChat(p);dirty=true;
            }
            foreach(var m in outbox.ToArray()){
                if(Now>=m.Until)FinishChat(m,false);
                else if(m.Wire!=null&&Now>=m.Next)TryTransmit(m);
            }
        }
        void ReadChat(System.Net.IPEndPoint from,int size)
        {
            if(size<LanChatCrypto.Header+LanChatCrypto.BodyHeader||size>LanChatCrypto.MaxWire||
                Encoding.ASCII.GetString(buffer,28,24)!=Id)return;
            string sender=Encoding.ASCII.GetString(buffer,4,24);
            Peer p;
            if(!CanChat(sender)||!peers.TryGetValue(sender,out p)||!p.Address.Equals(from))return;
            var packet=new byte[size];Buffer.BlockCopy(buffer,0,packet,0,size);
            var key=p.Chat.Key;
            OnWorker(p,()=>crypto.Open(key,sender,packet),data=>{
                if(data!=null&&CanChat(sender)&&p.Chat.Key==key)ProcessChat(p,data);
            });
        }
        void ProcessChat(Peer peer,byte[] data)
        {
            var bytes=new byte[16];Buffer.BlockCopy(data,1,bytes,0,16);
            Guid id=new Guid(bytes);long number=BitConverter.ToInt64(data,17);
            if(id==Guid.Empty||number<=0)return;
            if(data[0]==2&&data.Length==LanChatCrypto.BodyHeader){
                var mail=outbox.FirstOrDefault(m=>m.Peer==peer&&m.Id==id&&m.Serial==number&&m.Attempts>0);
                if(mail!=null)FinishChat(mail,Now<mail.Until);
                return;
            }
            if(data[0]!=1||ChatReceived==null)return;
            string text;
            try{text=Utf8.GetString(data,LanChatCrypto.BodyHeader,data.Length-LanChatCrypto.BodyHeader);}
            catch(DecoderFallbackException){return;}
            if(!ChatText.Valid(text))return;
            string digest;
            using(var hash=SHA256.Create())digest=Convert.ToBase64String(hash.ComputeHash(data,LanChatCrypto.BodyHeader,data.Length-LanChatCrypto.BodyHeader));
            var state=peer.Chat;SeenChat seen;
            if(state.Seen.TryGetValue(id,out seen)){
                if(seen.Serial==0||seen.Digest!=digest||seen.Serial>number)return;
                if(seen.Serial==number&&seen.Ack!=null){ChatWrite(peer,seen.Ack);return;}
            }else{
                if(number<=state.Highest-256||!RoomInWindow(state.Reads,Now,6)||!RoomInWindow(received,Now,24))return;
                state.Reads.Enqueue(Now);received.Enqueue(Now);
                // Reserve the ID across any nested UI message loop. A failed
                // consumer may be retried and never gets a positive receipt.
                state.Seen[id]=seen=new SeenChat{Digest=digest};
                try{ChatReceived(Copy(peer.Card),id.ToString("N"),text);}
                catch(Exception){state.Seen.Remove(id);return;}
                if(disposed||!CanChat(peer.Card.Id)){state.Seen.Remove(id);return;}
            }
            state.Highest=Math.Max(state.Highest,number);
            seen.Serial=number;seen.Ack=null;
            if(state.Seen.Count>256)state.Seen.Remove(state.Seen.OrderBy(k=>k.Value.Serial).First().Key);
            string target=peer.Card.Id,key=state.Key;
            OnWorker(peer,()=>crypto.Seal(key,target,Body(id,number,null)),wire=>{
                if(wire==null||seen.Serial!=number||state.Key!=key)return;
                seen.Ack=wire;ChatWrite(peer,wire);
            });
        }
    }
}
