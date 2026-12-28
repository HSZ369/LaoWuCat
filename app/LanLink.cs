using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace LaoWuCat
{
    // One invitation, one private IPv4 interface, one authenticated peer.
    // LAN presence is a separate, opt-in service. This link carries only match data.
    // HMAC authenticates each frame. Card tables additionally require an
    // encrypted stream. Older duels and RPS use their original wire format.
    internal sealed class LanLink : IDisposable
    {
        const int BasePort=54272, MaxQueue=16, MaxMessagesPerSecond=48;
        const string Alphabet="0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        const string BadCode="邀请码有误，请重新复制完整的 27 位邀请码。";
        const string BadRoute="无法直连，请确认两台电脑在同一局域网网段。";
        const string NoRoom="未连上房主，请确认房间仍开放且公司网络允许设备互连。";
        const string RoomExpired="房间等待超时，请重新创建房间。";
        const string Lost="连接已断开，请重新邀请对方。";
        static readonly byte[] Magic=Encoding.ASCII.GetBytes("LWC1");

        internal event Action Connected;
        internal event Action<string> Received,Closed;
        internal string Code {get;private set;}
        // Local hint from the accepted presence card. Manual rooms have none.
        internal string InvitedSkin;
        // Only automatic battles opt into the appearance extension. The
        // reliable, authenticated stream delivers its preamble before any
        // card. Legacy links already accept and ignore empty keepalives.
        internal bool OfferWardrobe;
        internal bool PeerWardrobe {get;private set;}
        internal bool IsRps {get;set;}
        internal bool IsStopped {get{return stopped;}}
        CardFrames cards;
        internal void UseCardFrames()
        {
            lock(gate){
                if(started||stopped||cards!=null||IsRps||OfferWardrobe)
                    throw new InvalidOperationException("此连接无法用于牌桌，请重新邀请。");
                cards=new CardFrames();
            }
        }

        readonly object gate=new object();
        readonly Queue<byte[]> outgoing=new Queue<byte[]>();
        readonly Stopwatch clock=new Stopwatch();
        readonly Route route;
        readonly IPEndPoint endpoint;
        IPAddress invitedPeer;
        readonly byte[] key;
        readonly bool hosting;
        Socket listener,peer;
        volatile bool stopped;
        bool started,ready;
        int roomMs=180000,handshakeMs=4000,idleMs=180000,beatMs=5000,deadMs=18000;

        internal sealed class Route
        {
            internal IPAddress Address;
            internal uint Mask;
            internal int Index;
            internal IPAddress Broadcast
            {
                get{
                    var network=Number(Address)&Mask;
                    var last=network|~Mask;
                    return Private(IPv4(network))&&Private(IPv4(last))?IPv4(last):null;
                }
            }
            internal bool HasGateway;
            internal HashSet<IPAddress> Local;
#if TEST
            internal bool LocalTest;
            internal IPAddress TestPeer=IPAddress.Loopback;
#endif
            internal bool Allows(IPAddress address)
            {
#if TEST
                if(LocalTest)return TestPeer.Equals(address)&&IPAddress.IsLoopback(address);
#endif
                if(!Private(Address)||!IsHost(Address,Mask)||!Private(address)||!IsHost(address,Mask))return false;
                if(Address.Equals(address)||(Local!=null&&Local.Contains(address)))return false;
                return ((Number(Address)^Number(address))&Mask)==0;
            }
        }

        static bool Private(IPAddress address)
        {
            if(address==null||address.AddressFamily!=AddressFamily.InterNetwork)return false;
            var bytes=address.GetAddressBytes();
            return bytes[0]==10||(bytes[0]==172&&bytes[1]>=16&&bytes[1]<=31)||
                (bytes[0]==192&&bytes[1]==168);
        }
        static uint Number(IPAddress address)
        {
            var b=address.GetAddressBytes();
            return ((uint)b[0]<<24)|((uint)b[1]<<16)|((uint)b[2]<<8)|b[3];
        }
        static IPAddress IPv4(uint n){return new IPAddress(new byte[]{(byte)(n>>24),(byte)(n>>16),(byte)(n>>8),(byte)n});}
        static bool IsHost(IPAddress address,uint mask)
        {
            uint hosts=~mask;
            if(mask==0||hosts<3||(hosts&(hosts+1))!=0)return false;
            uint portion=Number(address)&hosts;
            return portion!=0&&portion!=hosts;
        }
        static Route[] Routes(HashSet<IPAddress> local)
        {
            var list=new List<Route>();
            try{
                foreach(var nic in NetworkInterface.GetAllNetworkInterfaces()){
                    if(nic.OperationalStatus!=OperationalStatus.Up)continue;
                    var type=nic.NetworkInterfaceType;
                    bool lan=type==NetworkInterfaceType.Ethernet||type==NetworkInterfaceType.Wireless80211||
                        type==NetworkInterfaceType.GigabitEthernet||type==NetworkInterfaceType.FastEthernetFx||
                        type==NetworkInterfaceType.FastEthernetT||type==NetworkInterfaceType.Ethernet3Megabit;
                    var props=nic.GetIPProperties();
                    foreach(var ip in props.UnicastAddresses){
                        var a=ip.Address;
                        if(!Private(a))continue;
                        local.Add(a);
                        if(!lan||ip.IPv4Mask==null)continue;
                        uint mask=Number(ip.IPv4Mask);
                        if(!IsHost(a,mask))continue;
                        list.Add(new Route{Address=a,Mask=mask,Local=local,Index=props.GetIPv4Properties().Index,
                            HasGateway=props.GatewayAddresses.Any(g=>g.Address.AddressFamily==AddressFamily.InterNetwork)});
                    }
                }
            }catch(NetworkInformationException){return new Route[0];}
            return list.OrderByDescending(v=>v.HasGateway).ThenByDescending(v=>v.Mask).ToArray();
        }
        internal static string[] Addresses()
        {
            return Routes(new HashSet<IPAddress>()).Select(r=>r.Address.ToString()).Distinct().ToArray();
        }
        internal static Route PresenceRoute()
        {
            return Routes(new HashSet<IPAddress>()).FirstOrDefault(r=>r.Broadcast!=null);
        }
        // Only an explicitly accepted invitation can enter this path. Pin
        // the TCP peer to the exact address verified by the UDP exchange.
        internal static LanLink PairedHost(Route local,IPAddress remote)
        {
            if(!local.Allows(remote))throw new InvalidOperationException(BadRoute);
            var room=CreateHost(local);
            room.invitedPeer=remote;room.roomMs=15000;
            return room;
        }
        internal static LanLink PairedJoin(Route local,IPAddress remote,string code)
        {
            var invitation=Parse(code);
            if(!local.Allows(remote)||!remote.Equals(invitation.Address)||invitation.Encode()!=code)
                throw new InvalidOperationException(BadRoute);
            return new LanLink(local,invitation,null);
        }
        internal static LanLink Host(string address)
        {
            var route=Routes(new HashSet<IPAddress>()).FirstOrDefault(r=>r.Address.ToString()==address);
            if(route==null)throw new InvalidOperationException("请选择已连接的局域网网卡。");
            return CreateHost(route);
        }
        internal static LanLink Join(string code)
        {
            var invitation=Parse(code);
            var local=new HashSet<IPAddress>();
            var routes=Routes(local);
            if(local.Contains(invitation.Address))throw new InvalidOperationException("请在另一台电脑输入邀请码。");
            var route=routes.Where(r=>r.Allows(invitation.Address)).OrderByDescending(r=>r.Mask).FirstOrDefault();
            if(route==null)throw new InvalidOperationException(BadRoute);
            return new LanLink(route,invitation,null);
        }

        // 24 Base32 characters encode the host, a restricted port offset and
        // 80 random bits. Three checksum symbols catch typos before any I/O.
        sealed class Invitation
        {
            internal IPAddress Address;
            internal byte Offset;
            internal byte[] Secret;
            internal string Encode()
            {
                var buffer=new byte[17];
                Address.GetAddressBytes().CopyTo(buffer,0);
                buffer[4]=Offset;Secret.CopyTo(buffer,5);
                using(var hash=SHA256.Create()){
                    var digest=hash.ComputeHash(buffer,0,15);
                    buffer[15]=digest[0];buffer[16]=digest[1];
                }
                var text=new StringBuilder(27);
                uint bits=0;int count=0;
                foreach(byte b in buffer){
                    bits=(bits<<8)|b;count+=8;
                    while(count>=5){count-=5;text.Append(Alphabet[(int)((bits>>count)&31)]);}
                }
                return text.ToString();
            }
        }
        static Invitation Parse(string input)
        {
            if(input==null||input.Length>96)throw new ArgumentException(BadCode);
            var text=new StringBuilder(27);
            var bytes=new byte[16];int count=0,pos=0;uint bits=0;
            foreach(char c in input){
                if(c=='-'||char.IsWhiteSpace(c))continue;
                if(text.Length>=27||c>127)throw new ArgumentException(BadCode);
                char value=char.ToUpperInvariant(c);
                if(value=='O')value='0';
                if(value=='I'||value=='L')value='1';
                int index=Alphabet.IndexOf(value);
                if(index<0)throw new ArgumentException(BadCode);
                text.Append(value);bits=(bits<<5)|(uint)index;count+=5;
                if(count>=8){count-=8;bytes[pos++]=(byte)((bits>>count)&255);}
            }
            if(text.Length!=27)throw new ArgumentException(BadCode);
            var invitation=new Invitation{Address=new IPAddress(bytes.Take(4).ToArray()),Offset=bytes[4],
                Secret=bytes.Skip(5).Take(10).ToArray()};
            if(invitation.Encode()!=text.ToString())throw new ArgumentException(BadCode);
            return invitation;
        }
        static byte[] RandomBytes(int n)
        {
            byte[] bytes=new byte[n];
            using(var random=RandomNumberGenerator.Create())random.GetBytes(bytes);
            return bytes;
        }
        static LanLink CreateHost(Route route)
        {
            var invitation=new Invitation{Address=route.Address,Secret=RandomBytes(10)};
            int first=RandomBytes(1)[0];
            for(int i=0;i<32;i++){
                invitation.Offset=(byte)((first+i*67)&255);
                Socket socket=null;
                try{
                    socket=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
                    socket.ExclusiveAddressUse=true;socket.Ttl=1;
                    socket.Bind(new IPEndPoint(route.Address,BasePort+invitation.Offset));
                    return new LanLink(route,invitation,socket);
                }catch(SocketException ex){
                    CloseSocket(socket);
                    if(ex.SocketErrorCode!=SocketError.AddressAlreadyInUse&&ex.SocketErrorCode!=SocketError.AccessDenied)break;
                }
            }
            throw new InvalidOperationException("无法在这张网卡创建房间，请检查网络或换一张网卡。");
        }
        LanLink(Route selection,Invitation invitation,Socket server)
        {
            route=selection;listener=server;hosting=server!=null;
            key=invitation.Secret;Code=invitation.Encode();
            endpoint=new IPEndPoint(invitation.Address,BasePort+invitation.Offset);
        }
        internal void Start()
        {
            lock(gate){
                if(stopped||started)return;
                started=true;clock.Start();
                // Listen returns immediately. All accepts, connects, frames and
                // callbacks are serialized on the same background worker.
                if(hosting){
                    try{listener.Listen(1);}
                    catch(SocketException){Dispose();throw new InvalidOperationException("无法开启局域网房间。");}
                }
                new Thread(Run){IsBackground=true,Name="LaoWuCat LAN"}.Start();
            }
        }
        internal bool Send(string data)
        {
            byte[] bytes;
            if(cards!=null){
                if(!CardFrames.Encode(data,out bytes))return false;
            }else{
                if(string.IsNullOrEmpty(data)||data.Length>255||data.Any(c=>c<32||c>126))return false;
                bytes=Encoding.ASCII.GetBytes(data);
            }
            lock(gate){
                if(stopped||!ready||outgoing.Count>=MaxQueue)return false;
                outgoing.Enqueue(bytes);
                return true;
            }
        }
        static void CloseSocket(Socket socket)
        {
            if(socket==null)return;
            try{socket.Close();}catch(SocketException){}catch(ObjectDisposedException){}
        }
        bool Stop()
        {
            Socket active,bound;
            lock(gate){
                if(stopped)return false;
                stopped=true;ready=false;outgoing.Clear();Code=String.Empty;
                if(!started)Array.Clear(key,0,key.Length);
                active=peer;peer=null;bound=listener;listener=null;
            }
            CloseSocket(bound);CloseSocket(active);
            return true;
        }
        public void Dispose(){Stop();}
        void Attach(Socket socket)
        {
            lock(gate){
                if(stopped){CloseSocket(socket);throw new ObjectDisposedException("LanLink");}
                peer=socket;
            }
            socket.Ttl=1;
            socket.NoDelay=true;
            socket.SendTimeout=2500;
        }
        void Run()
        {
            string reason=hosting?RoomExpired:NoRoom;
            try{
                byte[] challenge=hosting?AcceptOne():Connect();
                if(challenge==null)return;
                Socket current;
                lock(gate){
                    if(stopped)return;
                    current=peer;ready=true;
                }
                reason=Lost;
                var handler=Connected;
                if(handler!=null)handler();
                Pump(current,challenge);
            }catch(InvalidDataException){reason="联机校验未通过，请使用同一版本并重新邀请。";}
            catch(CryptographicException){reason="联机加密校验失败，请重新邀请。";}
            catch(TimeoutException ex){reason=ex.Message;}
            catch(SocketException){if(!ready&&hosting)reason="网络已变化，请重新创建房间。";}
            catch(EndOfStreamException){}
            catch(ObjectDisposedException){}
            catch(Exception){reason="本次联机已结束，请重新邀请。";}
            finally{
                bool signal=Stop();
                Array.Clear(key,0,key.Length);
                if(cards!=null)cards.Dispose();
                var handler=Closed;
                if(signal&&handler!=null){try{handler(reason);}catch(Exception){}}
            }
        }
        byte[] AcceptOne()
        {
            var bound=listener;
            while(!stopped&&clock.ElapsedMilliseconds<roomMs){
                if(!bound.Poll(100000,SelectMode.SelectRead))continue;
                var socket=bound.Accept();
                bool valid=false;
                try{
                    Attach(socket);
                    var address=((IPEndPoint)socket.RemoteEndPoint).Address;
                    if(!route.Allows(address)||(invitedPeer!=null&&!invitedPeer.Equals(address)))continue;
                    byte[] challenge=Handshake(socket,Math.Min(roomMs,clock.ElapsedMilliseconds+handshakeMs));
                    lock(gate){
                        if(stopped)return null;
                        listener=null;
                    }
                    CloseSocket(bound);
                    valid=true;
                    return challenge;
                }catch(SocketException){}
                catch(IOException){}
                catch(TimeoutException){}
                catch(InvalidDataException){}
                finally{
                    if(!valid){
                        lock(gate)if(peer==socket)peer=null;
                        CloseSocket(socket);
                    }
                }
            }
            return null;
        }
        byte[] Connect()
        {
            var socket=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
            Attach(socket);
            socket.Bind(new IPEndPoint(route.Address,0));
            IAsyncResult pending=socket.BeginConnect(endpoint,null,null);
            using(var handle=pending.AsyncWaitHandle){
                if(!handle.WaitOne(7000))throw new TimeoutException(NoRoom);
                socket.EndConnect(pending);
            }
            return Handshake(socket,clock.ElapsedMilliseconds+handshakeMs);
        }

        static void Write(Socket socket,byte[] data)
        {
            for(int offset=0;offset<data.Length;){
                int n=socket.Send(data,offset,data.Length-offset,SocketFlags.None);
                if(n<=0)throw new EndOfStreamException();
                offset+=n;
            }
        }
        byte[] Read(Socket socket,int size,long until)
        {
            var data=new byte[size];
            for(int offset=0;offset<size;){
                long left=until-clock.ElapsedMilliseconds;
                if(left<=0)throw new TimeoutException(ready?Lost:NoRoom);
                socket.ReceiveTimeout=(int)left;
                int n=socket.Receive(data,offset,size-offset,SocketFlags.None);
                if(n<=0)throw new EndOfStreamException();
                offset+=n;
            }
            return data;
        }
        // Distinct role labels, fresh nonces and directional sequence numbers
        // bind every proof and frame to this connection and its exact order.
        byte[] Tag(byte role,byte[] challenge,uint sequence,byte[] data)
        {
            var input=new byte[5+challenge.Length+data.Length];
            input[0]=role;
            for(int i=0;i<4;i++)input[1+i]=(byte)((sequence>>(24-i*8))&255);
            challenge.CopyTo(input,5);data.CopyTo(input,5+challenge.Length);
            using(var hmac=new HMACSHA256(key))return hmac.ComputeHash(input);
        }
        static void Verify(byte[] actual,byte[] expected)
        {
            if(actual.Length!=expected.Length)throw new InvalidDataException();
            int diff=0;
            for(int i=0;i<actual.Length;i++)diff|=actual[i]^expected[i];
            if(diff!=0)throw new InvalidDataException();
        }
        byte[] Handshake(Socket socket,long until)
        {
            byte[] mine=(cards==null?Magic:cards.Hello()).Concat(RandomBytes(16)).ToArray();
            // The guest sends no application data unless the host has given
            // the expected preamble. The invitation key never goes on the wire.
            if(hosting)Write(socket,mine);
            byte[] other=Read(socket,mine.Length,until);
            if(cards!=null)cards.Identify(other);
            else if(!other.Take(Magic.Length).SequenceEqual(Magic))throw new InvalidDataException();
            byte[] challenge=hosting?mine.Concat(other).ToArray():other.Concat(mine).ToArray();
            if(!hosting)Write(socket,mine);
            byte[] guest=Tag(1,challenge,0,new byte[0]),host=Tag(2,challenge,0,new byte[0]);
            if(hosting){Verify(Read(socket,32,until),guest);Write(socket,host);}
            else{Write(socket,guest);Verify(Read(socket,32,until),host);}
            return challenge;
        }
        void WriteFrame(Socket socket,byte[] challenge,uint sequence,byte[] data)
        {
            int header=cards==null?1:2;
            if(cards!=null&&data.Length!=0)data=cards.Seal(data);
            byte[] packet=new byte[header+data.Length+32];
            packet[0]=(byte)data.Length;
            if(cards!=null)packet[1]=(byte)(data.Length>>8);
            data.CopyTo(packet,header);
            Tag((byte)(hosting?3:4),challenge,sequence,data).CopyTo(packet,header+data.Length);
            Write(socket,packet);
        }
        void Pump(Socket socket,byte[] challenge)
        {
            uint tx=0,rx=0;
            long active=clock.ElapsedMilliseconds,sent=active,received=active,window=active;
            int count=0,bytes=0;
            bool first=true;
            // Four initial empty frames are reserved for wardrobe v1.
            // With the original 5 s idle period and 18 s connection limit,
            // an older peer cannot send four keepalives ahead of its card.
            // All frames use the normal authentication and sequence checks.
            const int wardrobeV1=4;
            if(OfferWardrobe){
                var empty=new byte[0];
                for(int i=0;i<wardrobeV1;i++)WriteFrame(socket,challenge,checked(tx++),empty);
            }
            while(!stopped){
                long now=clock.ElapsedMilliseconds;
                if(now-received>=deadMs)throw new TimeoutException("对方连接超时，请重新邀请。");
                if(now-active>=idleMs)throw new TimeoutException("房间长时间无操作，已自动关闭。");
                byte[] data=null;
                lock(gate)if(outgoing.Count>0)data=outgoing.Dequeue();
                if(data!=null||now-sent>=beatMs){
                    WriteFrame(socket,challenge,checked(tx++),data??new byte[0]);
                    sent=now;
                    if(data!=null)active=now;
                }
                if(!socket.Poll(data==null?40000:0,SelectMode.SelectRead))continue;
                long until=clock.ElapsedMilliseconds+handshakeMs;
                byte[] header=Read(socket,cards==null?1:2,until);
                int length=header[0];
                if(cards!=null){
                    length|=header[1]<<8;
                    if(length>CardFrames.MaxWire||length!=0&&length<=LanChatCrypto.Header)throw new InvalidDataException();
                }
                byte[] message=Read(socket,length,until);
                Verify(Read(socket,32,until),Tag((byte)(hosting?4:3),challenge,checked(rx++),message));
                received=clock.ElapsedMilliseconds;
                if(received-window>=1000){window=received;count=bytes=0;}
                if(++count>MaxMessagesPerSecond||(bytes+=length)>512*1024)throw new InvalidDataException();
                if(length==0)continue; // Heartbeats do not keep an abandoned room open.
                if(first){
                    PeerWardrobe=OfferWardrobe&&rx>wardrobeV1;
                    first=false;
                }
                string text;
                if(cards!=null)text=cards.Open(message);
                else{
                    if(message.Any(b=>b<32||b>126))throw new InvalidDataException();
                    text=Encoding.ASCII.GetString(message);
                }
                active=received;
                var handler=Received;
                if(!stopped&&handler!=null)handler(text);
            }
        }

#if TEST
        internal static Route LocalRoute(){return new Route{Address=IPAddress.Loopback,Index=NetworkInterface.LoopbackInterfaceIndex,LocalTest=true};}
        internal static LanLink TestHost(){return CreateHost(LocalRoute());}
        internal static LanLink TestJoin(string code)
        {
            var invitation=Parse(code);
            if(!IPAddress.Loopback.Equals(invitation.Address))throw new ArgumentException(BadRoute);
            return new LanLink(LocalRoute(),invitation,null);
        }
        internal void TestTimeouts(int room,int handshake,int idle,int beat,int dead)
        {
            roomMs=room;handshakeMs=handshake;idleMs=idle;beatMs=beat;deadMs=dead;
        }
        internal IPEndPoint TestEndpoint {get{return endpoint;}}
        internal void TestWrongInvitation(){key[0]^=1;}
        internal static bool TestAllows(string address,string mask,string other)
        {
            return new Route{Address=IPAddress.Parse(address),Mask=Number(IPAddress.Parse(mask))}.Allows(IPAddress.Parse(other));
        }
#endif
    }
}
