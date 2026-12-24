using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Threading;

namespace LaoWuCat
{
    // Explicit online mode only. Every socket is nonblocking. A short,
    // bounded dispatcher poll keeps both state and callbacks on the UI thread.
    internal sealed partial class LanPresence : IDisposable
    {
        const int Port=54821, MaxPacket=320, MaxPeers=96;
        const string Protocol="LWC82|";
        static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
        static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);
        readonly DispatcherTimer timer;
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly byte[] buffer=new byte[LanChatCrypto.MaxWire+1];
        readonly Dictionary<string,Peer> peers=new Dictionary<string,Peer>();
        readonly Dictionary<string,Receipt> receipts=new Dictionary<string,Receipt>();
        readonly Dictionary<IPAddress,int> traffic=new Dictionary<IPAddress,int>();
        readonly int localPort=Port,remotePort=Port;
        Socket socket;
        LanLink.Route route;
        IPEndPoint broadcast;
        LanPlayer me;
        Offer offer;
        bool disposed,fault,dirty,polling;
        long checkAt,beatAt,seq,limitAt,reserved;
        int inviteMs=20000,offlineMs=12000,beatMs=3000,processed;
        long Now {get{return clock.ElapsedMilliseconds;}}

        sealed class Peer
        {
            internal readonly ChatPeer Chat=new ChatPeer();
            internal LanPlayer Card;
            internal IPEndPoint Address;
            internal long Heard,Sequence,RpsUntil,RpsAnnounce;
        }
        enum Step { Asking, Incoming, Accepted, Hosting, Joining }
        sealed class Offer
        {
            internal Peer Peer;
            internal Step Step;
            internal bool Rps;
            internal string Key,Reply,Packet;
            internal LanLink Link;
            internal long Until,Again;
        }
        sealed class Receipt
        {
            internal Peer Peer;
            internal string Packet;
            internal long Until,Retry;
        }

        internal string Id {get;private set;}
        internal string Status {get;private set;}
        internal LanPlayer[] Peers {get{return peers.Values.Select(p=>Copy(p.Card)).ToArray();}}
        internal LanPlayer Incoming {get{return offer!=null&&offer.Step==Step.Incoming?Copy(offer.Peer.Card):null;}}
        internal LanPlayer Outgoing {get{return offer!=null&&offer.Step!=Step.Incoming?Copy(offer.Peer.Card):null;}}
        internal bool IsPairing {get{return offer!=null&&offer.Step!=Step.Asking&&offer.Step!=Step.Incoming;}}
        internal bool RpsInvitation {get{return offer!=null&&offer.Rps;}}
        internal bool CanRps(string peerId)
        {
            Peer peer;
            return !disposed&&socket!=null&&peerId!=null&&peers.TryGetValue(peerId,out peer)&&
                Now<peer.RpsUntil&&Now-peer.Heard<offlineMs;
        }
        internal event Action Changed;
        internal event Action<string> Notice;
        internal event Action<LanLink,bool,LanPlayer> Matched;

        internal LanPresence(Dispatcher dispatcher)
        {
            InitChat();Status="";
            timer=new DispatcherTimer(DispatcherPriority.Background,dispatcher);
            timer.Interval=TimeSpan.FromMilliseconds(80);
            timer.Tick+=Poll;
        }
#if TEST
        readonly bool loopback;
        internal LanPresence(Dispatcher dispatcher,int localPort,int remotePort):this(dispatcher)
        {
            if(localPort<1024||localPort>65535||remotePort<1024||remotePort>65535||remotePort==localPort)
                throw new ArgumentException("回环测试需使用两个不同的本机端口。");
            loopback=true;this.localPort=localPort;this.remotePort=remotePort;
        }
        internal void TestTimeouts(int invite,int away,int pulse){inviteMs=invite;offlineMs=away;beatMs=pulse;}
#endif
        static string Token()
        {
            var b=new byte[18];
            using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);
            return Convert.ToBase64String(b);
        }
        static bool ValidToken(string s)
        {
            return s.Length==24&&s.All(c=>c>='a'&&c<='z'||c>='A'&&c<='Z'||c>='0'&&c<='9'||c=='+'||c=='/');
        }
        static LanPlayer Copy(LanPlayer p)
        {
            return new LanPlayer{Id=p.Id,Name=p.Name,Skin=p.Skin,Day=p.Day,Power=p.Power,
                Today=p.Today,Week=p.Week,Total=p.Total,Busy=p.Busy};
        }
        static bool Valid(LanPlayer p)
        {
            DateTime day;
            if(p==null||String.IsNullOrEmpty(p.Name)||Leaderboard.CleanName(p.Name)!=p.Name||
                !DateTime.TryParseExact(p.Day,"yyyy-MM-dd",Inv,DateTimeStyles.None,out day))return false;
            var skin=Catalog.Find(p.Skin);
            return skin!=null&&skin.Group==0&&p.Power>=BattleRules.Base&&p.Power<=BattleRules.MaxPower&&
                p.Today>=0&&p.Today<=p.Week&&p.Week<=p.Total&&p.Total<=PetState.MaxTotal;
        }
        void Notify(string message){if(!disposed&&Notice!=null)Notice(message);}
        void Flush(){if(dirty&&!disposed){dirty=false;if(Changed!=null)Changed();}}
        void SetStatus(string text){if(Status!=text){Status=text;dirty=true;}}

        internal void Tick(LanPlayer mine)
        {
            if(disposed)return;
            if(!Valid(mine)){Shutdown();SetStatus("请先填写有效昵称并检查资料。");Flush();return;}
            if(me==null||me.Busy!=mine.Busy||me.Name!=mine.Name||me.Skin!=mine.Skin)beatAt=0;
            me=Copy(mine);me.Id=Id;
            if(me.Busy&&offer!=null)Drop("B","当前忙碌，已结束邀请。");
            if(Now>=checkAt||fault)Refresh();
            Poll(null,null);
        }
        void Refresh()
        {
            checkAt=Now+3000;
            try{
                LanLink.Route current;
#if TEST
                if(loopback)current=LanLink.LocalRoute();else
#endif
                current=LanLink.PresenceRoute();
                if(current==null){Shutdown();SetStatus("未找到可用的私有局域网，连接恢复后会自动重试。");return;}
                if(!fault&&socket!=null&&current.Address.Equals(route.Address)&&current.Mask==route.Mask&&current.Index==route.Index){
                    route=current;return;
                }
                Shutdown();route=current;
                var bind=IPAddress.Any;
                var target=route.Broadcast;
#if TEST
                if(loopback)bind=target=IPAddress.Loopback;
#endif
                broadcast=new IPEndPoint(target,remotePort);
                socket=new Socket(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp);
                socket.ExclusiveAddressUse=true;socket.Blocking=false;socket.Ttl=1;
                socket.EnableBroadcast=!IPAddress.IsLoopback(bind);
                // A wildcard receiver is needed for a directed subnet broadcast.
                // Check IP_PKTINFO for the destination AND incoming interface
                // before parsing a packet. Never send to INADDR_BROADCAST.
                socket.SetSocketOption(SocketOptionLevel.IP,SocketOptionName.PacketInformation,true);
                socket.Bind(new IPEndPoint(bind,localPort));
                // Winsock IP_UNICAST_IF takes a network-order interface index.
                // Also ask recent Windows builds to discard other interfaces
                // in the kernel. IP_PKTINFO remains mandatory on all builds.
                const SocketOptionName Outbound=(SocketOptionName)31,AddInterface=(SocketOptionName)29,Filter=(SocketOptionName)28;
                socket.SetSocketOption(SocketOptionLevel.IP,Outbound,IPAddress.HostToNetworkOrder(route.Index));
                try{
                    socket.SetSocketOption(SocketOptionLevel.IP,AddInterface,route.Index);
                    socket.SetSocketOption(SocketOptionLevel.IP,Filter,true);
                }catch(SocketException){}
                beatAt=0;timer.Start();SetStatus("");
            }catch(SocketException){Unavailable();}
            catch(NetworkInformationException){Unavailable();}
            catch(NotSupportedException){Unavailable();}
            catch(System.Security.SecurityException){Unavailable();}
        }
        void Unavailable()
        {
            Shutdown();SetStatus("局域网发现暂时不可用，将自动重试。仍可尝试手工邀请码。");
        }
        void Shutdown()
        {
            timer.Stop();fault=false;
            if(offer!=null){if(offer.Link!=null)offer.Link.Dispose();offer=null;dirty=true;}
            if(socket!=null){socket.Close();socket=null;route=null;dirty=true;}
            peers.Clear();receipts.Clear();traffic.Clear();ForgetChat(null);
        }
        void Send(IPEndPoint endpoint,string message)
        {
            if(socket==null||String.IsNullOrEmpty(message))return;
            var bytes=Utf8.GetBytes(Protocol+message);
            if(bytes.Length>MaxPacket)return;
            try{socket.SendTo(bytes,endpoint);}
            catch(SocketException ex){
                if(ex.SocketErrorCode!=SocketError.WouldBlock&&ex.SocketErrorCode!=SocketError.ConnectionReset)fault=true;
            }
        }
        void Hello(IPEndPoint target)
        {
            // 8.2 and 8.3.0 discard unknown skins before recording the
            // sequence. Give them the same card with a known fallback.
            // The real skin wins on current clients in either arrival order.
            bool round=me.Skin=="round";
            seq+=round?2:1;
            SendCard(target,seq,me.Skin);
            if(round)SendCard(target,seq-1,"orange");
        }
        void SendCard(IPEndPoint target,long number,string skin)
        {
            Send(target,String.Format(Inv,"H|{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}",Id,number,
                me.Name,skin,me.Day,me.Today,me.Week,me.Total,me.Power,me.Busy||Now<reserved?1:0));
        }
        void Poll(object sender,EventArgs args)
        {
            if(disposed||polling)return;
            polling=true;
            try{
                if(socket==null)return;
                if(Now>=beatAt){beatAt=Now+beatMs;Hello(broadcast);}
                if(Now>=limitAt){limitAt=Now+1000;traffic.Clear();processed=0;}
                for(int i=0;i<24&&socket!=null&&processed<240;i++){
                    try{
                        if(!socket.Poll(0,SelectMode.SelectRead))break;
                        processed++;Receive();
                    }catch(DecoderFallbackException){}
                    catch(SocketException ex){
                        if(ex.SocketErrorCode==SocketError.WouldBlock)break;
                        if(ex.SocketErrorCode!=SocketError.MessageSize&&ex.SocketErrorCode!=SocketError.ConnectionReset){fault=true;break;}
                    }
                }
                if(socket==null)return;
                if(fault){Unavailable();return;}
                foreach(var p in peers.Values.Where(p=>Now-p.Heard>=offlineMs).ToArray())Remove(p);
                foreach(var p in peers.Values)
                    if(p.RpsUntil!=0&&Now>=p.RpsUntil){p.RpsUntil=0;dirty=true;}
                PumpChat();
                if(offer!=null){
                    if(Now>=offer.Until||offer.Rps&&offer.Peer.RpsUntil==0)Drop("T","邀请已超时。");
                    else if(offer.Packet!=null&&Now>=offer.Again)Resend();
                }
                foreach(var pair in receipts.ToArray()){
                    var record=pair.Value;
                    if(Now>=record.Until)receipts.Remove(pair.Key);
                    else if(record.Retry!=0&&Now>=record.Retry){
                        record.Retry=0;Send(record.Peer.Address,record.Packet);
                    }
                }
            }finally{polling=false;Flush();}
        }
        void Receive()
        {
            EndPoint endpoint=new IPEndPoint(IPAddress.Any,0);
            IPPacketInformation info;
            var flags=SocketFlags.None;
            int size=socket.ReceiveMessageFrom(buffer,0,buffer.Length,ref flags,ref endpoint,out info);
            var from=(IPEndPoint)endpoint;
            if(size<32||size>LanChatCrypto.MaxWire||(flags&SocketFlags.Truncated)!=0||from.Port!=remotePort||
               (route.Index!=0&&info.Interface!=route.Index)||!route.Allows(from.Address))return;
            bool direct=route.Address.Equals(info.Address);
            if(!direct&&!broadcast.Address.Equals(info.Address))return;
            int count;traffic.TryGetValue(from.Address,out count);
            if(count>=20)return;
            traffic[from.Address]=count+1;
            if(buffer[0]=='L'&&buffer[1]=='W'&&buffer[2]=='C'&&buffer[3]=='3'){
                if(direct)ReadChat(from,size);
                return;
            }
            if(size>MaxPacket)return;
            string text=Utf8.GetString(buffer,0,size);
            if(!text.StartsWith(Protocol,StringComparison.Ordinal))return;
            var f=text.Split('|');
            if(f.Length<3||f[2]==Id||!ValidToken(f[2]))return;
            Peer peer;
            if(peers.TryGetValue(f[2],out peer)&&!peer.Address.Equals(from))return;
            if(f[1]=="H"){Heartbeat(from,peer,f);return;}
            if(peer==null)return;
            if(f[1]=="X"&&f.Length==3){Remove(peer);return;}
            if(!direct||f.Length<5||f[3]!=Id)return;
            if(f[1]=="J"&&f.Length==5){ChatHello(peer,f[4]);return;}
            if(f[1]=="RPS"&&f.Length==5&&f[4]=="1"){
                if(peer.RpsUntil==0)dirty=true;
                peer.RpsUntil=Now+15000;
                return;
            }
            if(!ValidToken(f[4]))return;
            Control(peer,f);
        }
        void Heartbeat(IPEndPoint from,Peer peer,string[] f)
        {
            long sequence;
            if(f.Length!=12||!Int64.TryParse(f[3],NumberStyles.None,Inv,out sequence)||
                sequence<1||peer!=null&&sequence<=peer.Sequence||f[11]!="0"&&f[11]!="1")return;
            var card=new LanPlayer{Id=f[2],Name=f[4],Skin=f[5],Day=f[6],Busy=f[11]=="1"};
            if(!Int64.TryParse(f[7],NumberStyles.None,Inv,out card.Today)||
                !Int64.TryParse(f[8],NumberStyles.None,Inv,out card.Week)||
                !Int64.TryParse(f[9],NumberStyles.None,Inv,out card.Total)||
                !Int32.TryParse(f[10],NumberStyles.None,Inv,out card.Power)||!Valid(card))return;
            if(peer==null){
                if(peers.Count>=MaxPeers||peers.Values.Any(p=>p.Address.Equals(from)))return;
                peers[card.Id]=peer=new Peer{Address=from};
                Hello(from);
            }
            var old=peer.Card;
            if(old==null||card.Name!=old.Name||card.Skin!=old.Skin||card.Day!=old.Day||
                card.Today!=old.Today||card.Week!=old.Week||card.Total!=old.Total||
                card.Power!=old.Power||card.Busy!=old.Busy)dirty=true;
            peer.Card=card;peer.Heard=Now;peer.Sequence=sequence;
            AdvertiseChat(peer);
            // A separate directed capability keeps old heartbeats and chat
            // intact. Late or lost announcements recover on the next pulse.
            if(Now>=peer.RpsAnnounce){
                peer.RpsAnnounce=Now+2200;
                Send(peer.Address,"RPS|"+Id+"|"+peer.Card.Id+"|1");
            }
        }
        void Remove(Peer p)
        {
            peers.Remove(p.Card.Id);dirty=true;ForgetChat(p);
            if(offer!=null&&offer.Peer==p)Drop(null,"好友已离线，邀请已结束。");
        }
        string Packet(string type,Peer p,string key,bool rps)
        {
            return (rps?"R":"")+type+"|"+Id+"|"+p.Card.Id+"|"+key;
        }
        void Advance(Step next,string type,string extra)
        {
            offer.Step=next;
            offer.Packet=Packet(type,offer.Peer,offer.Key,offer.Rps)+extra;
            if(next!=Step.Asking)offer.Until=Now+9000;
            Resend();dirty=true;
        }
        void Resend(){offer.Again=Now+650;Send(offer.Peer.Address,offer.Packet);}
        internal void Invite(string peerId){Invite(peerId,false);}
        internal void InviteRps(string peerId){Invite(peerId,true);}
        void Invite(string peerId,bool rps)
        {
            if(disposed)return;
            Peer p;
            if(offer!=null||me==null||me.Busy||Now<reserved){Notify("当前忙碌，请稍后再邀请。");return;}
            if(socket==null||peerId==null||!peers.TryGetValue(peerId,out p)||Now-p.Heard>=offlineMs){
                Notify("好友已离线。");return;
            }
            if(p.Card.Busy){Notify("好友正在忙，请稍后再试。");return;}
            if(rps&&!CanRps(peerId)){Notify("对方暂不支持猜拳，请确认双方已升级到 8.3.1。");return;}
            offer=new Offer{Peer=p,Key=Token(),Until=Now+inviteMs,Rps=rps};
            Advance(Step.Asking,"I","");Flush();
        }
        internal void Answer(bool accept)
        {
            if(disposed||offer==null||offer.Step!=Step.Incoming)return;
            if(Now>=offer.Until||Now-offer.Peer.Heard>=offlineMs||offer.Rps&&!CanRps(offer.Peer.Card.Id))Drop("T","邀请已过期。");
            else if(!accept)Drop("D",null);
            else if(me.Busy)Drop("B","当前忙碌，无法接受邀请。");
            else{
                offer.Reply=Token();
                Advance(Step.Accepted,"A","|"+offer.Reply);
            }
            Flush();
        }
        internal void Cancel()
        {
            if(!disposed&&offer!=null){Drop("C",null);Flush();}
        }
        static string ReceiptKey(Peer p,string key,bool rps){return p.Card.Id+(rps?"R":"")+key;}
        void Remember(Peer p,string key,bool rps,string packet,bool retry)
        {
            if(receipts.Count>=128)receipts.Remove(receipts.OrderBy(x=>x.Value.Until).First().Key);
            receipts[ReceiptKey(p,key,rps)]=new Receipt{Peer=p,Until=Now+45000,Packet=packet,Retry=retry?Now+360:0};
        }
        void Drop(string type,string note)
        {
            var old=offer;offer=null;dirty=true;
            if(old.Link!=null)old.Link.Dispose();
            string msg=type==null?null:Packet(type,old.Peer,old.Key,old.Rps);
            Remember(old.Peer,old.Key,old.Rps,msg,msg!=null);
            Send(old.Peer.Address,msg);
            if(note!=null)Notify(note);
        }
        void Request(Peer peer,string key,bool rps)
        {
            if(offer!=null&&offer.Peer==peer&&offer.Key==key)return;
            // Crossed invitations leave exactly one prompt, never automatic
            // consent. Deterministic order is independent of packet timing.
            if(offer!=null&&offer.Peer==peer&&offer.Step==Step.Asking&&String.CompareOrdinal(Id,peer.Card.Id)>0)
                Drop("C",null);
            if(me.Busy||offer!=null||Now<reserved){
                string busy=Packet("B",peer,key,rps);
                Remember(peer,key,rps,busy,false);Send(peer.Address,busy);return;
            }
            offer=new Offer{Peer=peer,Key=key,Step=Step.Incoming,Until=Now+inviteMs,Rps=rps};
            dirty=true;
        }

        // I -> A (manual consent) -> M (private room code) -> K -> G.
        // Prefix every RPS step, including cancellation and retries. Older
        // clients never see a plain I, and replies cannot cross game modes.
        // Only the two unicast endpoints see the request and consent tokens.
        // Each pending step is retried until confirmed or cancelled.
        void Control(Peer peer,string[] f)
        {
            string type=f[1],key=f[4];
            bool rps=type.Length==2&&type[0]=='R';
            if(rps){
                if(!CanRps(peer.Card.Id))return;
                type=type.Substring(1);
            }else if(type.Length!=1)return;
            Receipt record;
            if(receipts.TryGetValue(ReceiptKey(peer,key,rps),out record)){
                if(record.Peer==peer&&(type=="I"||type=="A"||type=="M"||type=="K"))Send(peer.Address,record.Packet);
                return;
            }
            if(type=="I"&&f.Length==5){Request(peer,key,rps);return;}
            if(offer==null||offer.Peer!=peer||offer.Key!=key||offer.Rps!=rps){
                if(type=="C"&&f.Length==5)Remember(peer,key,rps,null,false);
                return;
            }
            if(Now>=offer.Until){Drop("T","邀请已超时。");return;}
            if(f.Length==5){
                if(type=="C")Drop(null,"对方已取消邀请。");
                else if(type=="D")Drop(null,"好友婉拒了本次邀请。");
                else if(type=="T")Drop(null,"邀请已超时。");
                else if(type=="B")Drop(null,"好友正在忙，请稍后再试。");
                return;
            }
            if(!ValidToken(f[5]))return;
            if(type=="A"&&f.Length==6&&offer.Step==Step.Asking){
                offer.Reply=f[5];
                try{offer.Link=LanLink.PairedHost(route,peer.Address.Address);}
                catch(InvalidOperationException){PairError();return;}
                catch(SocketException){PairError();return;}
                Advance(Step.Hosting,"M","|"+offer.Reply+"|"+offer.Link.Code);return;
            }
            if(offer.Reply!=f[5])return;
            if(type=="M"&&f.Length==7&&offer.Step==Step.Accepted&&f[6].Length==27){
                try{offer.Link=LanLink.PairedJoin(route,peer.Address.Address,f[6]);}
                catch(ArgumentException){PairError();return;}
                catch(InvalidOperationException){PairError();return;}
                Advance(Step.Joining,"K","|"+offer.Reply);return;
            }
            if(type=="K"&&f.Length==6&&offer.Step==Step.Hosting)Transfer(true);
            else if(type=="G"&&f.Length==6&&offer.Step==Step.Joining)Transfer(false);
        }
        void PairError(){Drop("C",offer.Rps?"猜拳配对失败，请重新邀请。":"自动配对失败，请重新邀请或使用手工邀请码。");}
        void Transfer(bool hosting)
        {
            var handler=Matched;
            if(handler==null){PairError();return;}
            var done=offer;offer=null;dirty=true;
            string go=hosting?Packet("G",done.Peer,done.Key,done.Rps)+"|"+done.Reply:null;
            Remember(done.Peer,done.Key,done.Rps,go,false);
            reserved=Now+1500;beatAt=0;
            // Start the TCP listener in the owner's callback before telling
            // the guest to connect. Retransmitted K packets replay G only.
            done.Link.InvitedSkin=done.Peer.Card.Skin;
            done.Link.IsRps=done.Rps;
            handler(done.Link,hosting,Copy(done.Peer.Card));
            if(hosting){
                if(String.IsNullOrEmpty(done.Link.Code)){
                    go=Packet("B",done.Peer,done.Key,done.Rps);Remember(done.Peer,done.Key,done.Rps,go,true);
                }
                Send(done.Peer.Address,go);
            }
        }
        public void Dispose()
        {
            if(disposed)return;
            disposed=true;
            if(offer!=null)Drop("C",null);
            if(socket!=null)Send(broadcast,"X|"+Id);
            Shutdown();StopChat();timer.Tick-=Poll;clock.Stop();
        }
    }
}
