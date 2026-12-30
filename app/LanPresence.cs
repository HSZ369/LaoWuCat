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
using System.Runtime.InteropServices;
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
        // Keep the original on-wire endpoint when it is available. The
        // alternates are outside the default Windows dynamic port range.
        static readonly int[] Ports={Port,44821,44822};
        readonly int[] bindPorts=Ports,discoveryPorts=Ports;
        internal int BoundPort {get;private set;}
        internal bool OnBackup {get{return BoundPort!=0&&BoundPort!=bindPorts[0];}}
        internal string LocalEndpoint {get{return route==null||BoundPort==0?"":route.Address+"  ·  UDP "+BoundPort;}}
        [DllImport("kernel32.dll",SetLastError=true)]
        static extern bool SetHandleInformation(IntPtr handle,uint mask,uint flags);
        Socket socket;
        LanLink.Route route;
        IPEndPoint[] targets;
        IPAddress broadcastAddress;
        LanPlayer me;
        Offer offer;
        bool disposed,dirty,polling;
        int receiveError,missedAnnouncements;
        long checkAt,beatAt,seq,limitAt,reserved;
        int inviteMs=20000,offlineMs=12000,beatMs=3000,processed;
        long Now {get{return clock.ElapsedMilliseconds;}}

        sealed class Peer
        {
            internal readonly ChatPeer Chat=new ChatPeer();
            internal LanPlayer Card;
            internal IPEndPoint Address;
            internal long Heard,Sequence,RpsUntil,RpsAnnounce,CardsUntil,SixUntil,MahjongUntil,TableChatUntil,WildUntil;
        }
        internal bool CanTableChat(string id){return CanCards(id)&&Now<peers[id].TableChatUntil;}
        internal bool CanMahjong(string id){return CanCards(id)&&Now<peers[id].MahjongUntil;}
        internal bool CanWild(string id){return CanCards(id)&&Now<peers[id].WildUntil;}
        internal bool CanSixCards(string id){return CanCards(id)&&Now<peers[id].SixUntil;}
        enum Mode { Battle, Rps, Cards }
        enum Step { Asking, Incoming, Accepted, Sealing, Opening, Hosting, Joining }
        sealed class Offer
        {
            internal Peer Peer;
            internal Step Step;
            internal Mode Mode;
            internal bool Initiator;
            internal int Game,Unit;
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
        internal bool RpsInvitation {get{return offer!=null&&offer.Mode==Mode.Rps;}}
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
        readonly IPAddress testBind,testTarget;
        internal int TestBoundPort {get{return BoundPort;}}
        internal LanPresence(Dispatcher dispatcher,IPAddress testBind,IPAddress target,int[] discoveryPorts):this(dispatcher)
        {
            if(testBind==null||target==null||testBind.AddressFamily!=AddressFamily.InterNetwork||
                target.AddressFamily!=AddressFamily.InterNetwork||!IPAddress.IsLoopback(testBind)||!IPAddress.IsLoopback(target)||
                discoveryPorts==null||discoveryPorts.Length!=3||discoveryPorts.Distinct().Count()!=3||
                discoveryPorts.Any(p=>p<1024||p>65535))throw new ArgumentException("本机测试地址或端口无效。");
            this.testBind=testBind;this.testTarget=target;
            bindPorts=this.discoveryPorts=discoveryPorts.ToArray();
        }
        internal LanPresence(Dispatcher dispatcher,int localPort,int remotePort):this(dispatcher)
        {
            if(localPort<1024||localPort>65535||remotePort<1024||remotePort>65535||remotePort==localPort)
                throw new ArgumentException("回环测试需使用两个不同的本机端口。");
            testBind=testTarget=IPAddress.Loopback;
            bindPorts=new[]{localPort};discoveryPorts=new[]{remotePort};
        }
        internal LanPresence(Dispatcher dispatcher,int localPort,int[] remotePorts):this(dispatcher)
        {
            if(localPort<1024||localPort>65535||remotePorts==null||remotePorts.Length<1||
                remotePorts.Length>6||remotePorts.Distinct().Count()!=remotePorts.Length||
                remotePorts.Any(p=>p<1024||p>65535||p==localPort))throw new ArgumentException("回环测试端口无效。");
            testBind=testTarget=IPAddress.Loopback;
            bindPorts=new[]{localPort};discoveryPorts=remotePorts.ToArray();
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
            if(me.Busy&&offer!=null&&!InvitingToTable)Drop("B","当前忙碌，已结束邀请。");
            if(Now>=checkAt)Refresh();
            Poll(null,null);
        }
        void BindListener(IPAddress bind)
        {
            // Never share an occupied socket. Another process can retain a
            // Windows port even after its owning desktop client has exited.
            foreach(int port in bindPorts){
                var candidate=new Socket(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp);
                try{
                    const uint Inherit=1;
                    if(!SetHandleInformation(candidate.Handle,Inherit,0))throw new SocketException(Marshal.GetLastWin32Error());
                    candidate.ExclusiveAddressUse=true;candidate.Blocking=false;candidate.Ttl=1;
                    candidate.EnableBroadcast=!IPAddress.IsLoopback(bind);
                    // ReceiveMessageFrom checks both destination and inbound
                    // interface. Do not remove that check on alternate ports.
                    candidate.SetSocketOption(SocketOptionLevel.IP,SocketOptionName.PacketInformation,true);
                    try{candidate.Bind(new IPEndPoint(bind,port));}
                    catch(SocketException ex){
                        if(port!=bindPorts[bindPorts.Length-1]&&
                            (ex.SocketErrorCode==SocketError.AddressAlreadyInUse||ex.SocketErrorCode==SocketError.AccessDenied))continue;
                        throw;
                    }
                    socket=candidate;BoundPort=port;dirty=true;return;
                }finally{if(socket!=candidate)candidate.Dispose();}
            }
        }
        void Refresh()
        {
            checkAt=Now+3000;
            string stage="读取局域网网卡";
            try{
                LanLink.Route current;
#if TEST
                if(testBind!=null){
                    current=LanLink.LocalRoute();current.Address=testBind;current.TestPeer=testTarget;
                }else
#endif
                current=LanLink.PresenceRoute();
                if(current==null){Shutdown();SetStatus("未找到可用的私有局域网，连接恢复后会自动重试。");return;}
                if(socket!=null&&current.Address.Equals(route.Address)&&current.Mask==route.Mask&&current.Index==route.Index){
                    route=current;return;
                }
                Shutdown();route=current;
                var bind=IPAddress.Any;
                var target=route.Broadcast;
#if TEST
                if(testBind!=null){bind=testBind;target=testTarget;}
#endif
                broadcastAddress=target;
                targets=discoveryPorts.Select(p=>new IPEndPoint(target,p)).ToArray();
                stage="绑定发现端口";
                BindListener(bind);
                stage="设置局域网网卡";
                const SocketOptionName Outbound=(SocketOptionName)31,AddInterface=(SocketOptionName)29,Filter=(SocketOptionName)28;
                socket.SetSocketOption(SocketOptionLevel.IP,Outbound,IPAddress.HostToNetworkOrder(route.Index));
                try{
                    socket.SetSocketOption(SocketOptionLevel.IP,AddInterface,route.Index);
                    socket.SetSocketOption(SocketOptionLevel.IP,Filter,true);
                }catch(SocketException){}
                beatAt=0;timer.Start();SetStatus("");
            }catch(SocketException ex){Unavailable(stage,ex.NativeErrorCode);}
            catch(NetworkInformationException ex){Unavailable(stage,ex.ErrorCode);}
            catch(NotSupportedException){Unavailable(stage,0);}
            catch(System.Security.SecurityException){Unavailable(stage,5);}
        }
        void Unavailable(string stage,int error)
        {
            Shutdown();
            if(error==(int)SocketError.AddressAlreadyInUse)SetStatus("发现端口均被占用（10048），正在自动重试。");
            else if(error==(int)SocketError.AccessDenied)SetStatus(stage+"受限（10013），正在自动重试。");
            else SetStatus(stage+"失败"+(error!=0?"（"+error+"）":"")+"，正在自动重试。");
        }
        void Shutdown()
        {
            timer.Stop();receiveError=missedAnnouncements=BoundPort=0;
            targets=null;broadcastAddress=null;
            if(offer!=null){if(offer.Link!=null)offer.Link.Dispose();offer=null;dirty=true;}
            if(socket!=null){socket.Close();socket=null;dirty=true;}
            route=null;
            peers.Clear();receipts.Clear();traffic.Clear();ForgetChat(null);
        }
        int Send(IPEndPoint endpoint,string message)
        {
            if(socket==null||String.IsNullOrEmpty(message))return 0;
            var bytes=Utf8.GetBytes(Protocol+message);
            if(bytes.Length>MaxPacket)return (int)SocketError.MessageSize;
            try{socket.SendTo(bytes,endpoint);return 0;}
            catch(SocketException ex){
                // One inaccessible player must not disconnect every friend.
                // Invitations and chat already have their own retry policies.
                return ex.NativeErrorCode;
            }
        }
        int Hello(IPEndPoint target)
        {
            // The earlier receiver discards unknown skin IDs. It sees the
            // lower-sequence classic card, while current peers keep the
            // newest sequence regardless of UDP delivery order.
            bool fallback=me.Skin=="round"||Season833.Latest(Catalog.Find(me.Skin));
            seq+=fallback?2:1;
            int result=SendCard(target,seq,me.Skin);
            if(fallback)SendCard(target,seq-1,"orange");
            return result;
        }
        int SendCard(IPEndPoint target,long number,string skin)
        {
            return Send(target,String.Format(Inv,"H|{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}",Id,number,
                me.Name,skin,me.Day,me.Today,me.Week,me.Total,me.Power,Busy?1:0));
        }
        bool Announce()
        {
            // Each player listens on exactly one port. Announce to the small
            // fixed set, then address replies to the verified source endpoint.
            int error=0;bool sent=false;
            foreach(var target in targets){
                int result=Hello(target);
                if(result==0)sent=true;else error=result;
            }
            if(sent){missedAnnouncements=0;return true;}
            if(++missedAnnouncements<3){beatAt=Now+800;return true;}
            Unavailable("发送好友广播",error);return false;
        }
        void Poll(object sender,EventArgs args)
        {
            if(disposed||polling)return;
            polling=true;
            try{
                if(socket==null)return;
                if(Now>=beatAt){beatAt=Now+beatMs;if(!Announce())return;}
                if(Now>=limitAt){limitAt=Now+1000;traffic.Clear();processed=0;}
                for(int i=0;i<24&&socket!=null&&processed<240;i++){
                    try{
                        if(!socket.Poll(0,SelectMode.SelectRead))break;
                        processed++;Receive();
                    }catch(DecoderFallbackException){}
                    catch(SocketException ex){
                        if(ex.SocketErrorCode==SocketError.WouldBlock)break;
                        if(ex.SocketErrorCode!=SocketError.MessageSize&&ex.SocketErrorCode!=SocketError.ConnectionReset){receiveError=ex.NativeErrorCode;break;}
                    }
                }
                if(socket==null)return;
                if(receiveError!=0){Unavailable("接收局域网消息",receiveError);return;}
                foreach(var p in peers.Values.Where(p=>Now-p.Heard>=offlineMs).ToArray())Remove(p);
                foreach(var p in peers.Values){
                    if(p.RpsUntil!=0&&Now>=p.RpsUntil){p.RpsUntil=0;dirty=true;}
                    if(p.TableChatUntil!=0&&Now>=p.TableChatUntil){p.TableChatUntil=0;dirty=true;}
                    if(p.MahjongUntil!=0&&Now>=p.MahjongUntil){p.MahjongUntil=0;dirty=true;}
                    if(p.WildUntil!=0&&Now>=p.WildUntil){p.WildUntil=0;dirty=true;}
                    if(p.SixUntil!=0&&Now>=p.SixUntil){p.SixUntil=0;dirty=true;}
                    if(p.CardsUntil!=0&&Now>=p.CardsUntil){p.CardsUntil=0;dirty=true;}
                }
                PumpChat();
                if(offer!=null){
                    if(Expired())Drop("T","邀请已超时。");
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
            if(size<32||size>LanChatCrypto.MaxWire||(flags&SocketFlags.Truncated)!=0||Array.IndexOf(discoveryPorts,from.Port)<0||
               (route.Index!=0&&info.Interface!=route.Index)||!route.Allows(from.Address))return;
            bool direct=route.Address.Equals(info.Address);
            if(!direct&&!broadcastAddress.Equals(info.Address))return;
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
            // Keep the original CARDS capability intact for 2–4 player rooms.
            if(f[1]=="TABLECHAT"&&f.Length==5&&f[4]=="1"){
                if(peer.TableChatUntil==0)dirty=true;
                peer.TableChatUntil=Now+15000;
                return;
            }
            if(f[1]=="LAND870"&&f.Length==5&&f[4]=="1"){
                if(peer.WildUntil==0)dirty=true;
                peer.WildUntil=Now+15000;
                return;
            }
            if(f[1]=="MAHJONG"&&f.Length==5&&f[4]=="1"){
                if(peer.MahjongUntil==0)dirty=true;
                peer.MahjongUntil=Now+15000;
                return;
            }
            if(f[1]=="TEXAS"&&f.Length==5&&f[4]=="6"){
                if(peer.SixUntil==0)dirty=true;
                peer.SixUntil=Now+15000;
                return;
            }
            if(f[1]=="CARDS"&&f.Length==5&&f[4]=="1"){
                if(peer.CardsUntil==0)dirty=true;
                peer.CardsUntil=Now+15000;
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
                if(crypto!=null){
                    Send(peer.Address,"CARDS|"+Id+"|"+peer.Card.Id+"|1");
                    Send(peer.Address,"TEXAS|"+Id+"|"+peer.Card.Id+"|6");
                    Send(peer.Address,"MAHJONG|"+Id+"|"+peer.Card.Id+"|1");
                    Send(peer.Address,"LAND870|"+Id+"|"+peer.Card.Id+"|1");
                    Send(peer.Address,"TABLECHAT|"+Id+"|"+peer.Card.Id+"|1");
                }
            }
        }
        void Remove(Peer p)
        {
            peers.Remove(p.Card.Id);dirty=true;ForgetChat(p);
            if(offer!=null&&offer.Peer==p)Drop(null,"好友已离线，邀请已结束。");
        }
        static string Prefix(Mode mode){return mode==Mode.Cards?"P":mode==Mode.Rps?"R":"";}
        string Packet(string type,Peer p,string key,Mode mode)
        {
            return Prefix(mode)+type+"|"+Id+"|"+p.Card.Id+"|"+key;
        }
        void Advance(Step next,string type,string extra)
        {
            offer.Step=next;
            offer.Packet=Packet(type,offer.Peer,offer.Key,offer.Mode)+extra;
            if(next!=Step.Asking)offer.Until=Now+9000;
            Resend();dirty=true;
        }
        void Resend(){offer.Again=Now+650;Send(offer.Peer.Address,offer.Packet);}
        internal void Invite(string peerId){Invite(peerId,Mode.Battle);}
        internal void InviteRps(string peerId){Invite(peerId,Mode.Rps);}
        void Invite(string peerId,Mode mode,int game=0,int unit=0)
        {
            if(disposed)return;
            Peer p;
            if(offer!=null||me==null||mode!=Mode.Cards&&Busy){Notify("当前忙碌，请稍后再邀请。");return;}
            if(socket==null||peerId==null||!peers.TryGetValue(peerId,out p)||Now-p.Heard>=offlineMs){
                Notify("好友已离线。");return;
            }
            if(p.Card.Busy){Notify("好友正在忙，请稍后再试。");return;}
            if(mode==Mode.Rps&&!CanRps(peerId)){Notify("对方暂不支持猜拳，请确认双方已升级到 8.3.1。");return;}
            if(mode==Mode.Cards&&!CanInviteCards(peerId,game,unit))return;
            offer=new Offer{Peer=p,Key=Token(),Until=Now+inviteMs,Mode=mode,Game=game,Unit=unit,Initiator=true};
            Advance(Step.Asking,"I",mode==Mode.Cards?"|"+game.ToString(Inv)+"|"+unit.ToString(Inv):"");Flush();
        }
        bool Expired()
        {
            return Now>=offer.Until||Now-offer.Peer.Heard>=offlineMs||
                RpsInvitation&&!CanRps(offer.Peer.Card.Id)||CardInvitation&&(!CanCards(offer.Peer.Card.Id)||
                CardRules.Advanced(offer.Game)&&!CanWild(offer.Peer.Card.Id)||CardRules.IsMahjong(offer.Game)&&!CanMahjong(offer.Peer.Card.Id));
        }
        internal void Answer(bool accept)
        {
            if(disposed||offer==null||offer.Step!=Step.Incoming)return;
            if(Expired())Drop("T","邀请已过期。");
            else if(!accept)Drop("D",null);
            else if(Busy)Drop("B","当前忙碌，无法接受邀请。");
            else{
                offer.Reply=Token();
                if(CardInvitation)SealCardEnvelope();
                else Advance(Step.Accepted,"A","|"+offer.Reply);
            }
            Flush();
        }
        internal void Cancel()
        {
            if(!disposed&&offer!=null){Drop("C",null);Flush();}
        }
        static string ReceiptKey(Peer p,string key,Mode mode){return p.Card.Id+Prefix(mode)+key;}
        void Remember(Peer p,string key,Mode mode,string packet,bool retry)
        {
            if(receipts.Count>=128)receipts.Remove(receipts.OrderBy(x=>x.Value.Until).First().Key);
            receipts[ReceiptKey(p,key,mode)]=new Receipt{Peer=p,Until=Now+45000,Packet=packet,Retry=retry?Now+360:0};
        }
        void Drop(string type,string note)
        {
            var old=offer;offer=null;dirty=true;
            if(old.Link!=null)old.Link.Dispose();
            string msg=type==null?null:Packet(type,old.Peer,old.Key,old.Mode);
            Remember(old.Peer,old.Key,old.Mode,msg,msg!=null);
            Send(old.Peer.Address,msg);
            if(note!=null)Notify(note);
        }
        void Request(Peer peer,string key,Mode mode,int game=0,int unit=0)
        {
            if(offer!=null&&offer.Peer==peer&&offer.Key==key)return;
            // Crossed invitations leave exactly one prompt, never automatic
            // consent. Deterministic order is independent of packet timing.
            if(!Busy&&offer!=null&&offer.Peer==peer&&offer.Step==Step.Asking&&String.CompareOrdinal(Id,peer.Card.Id)>0)
                Drop("C",null);
            if(Busy||offer!=null){
                string busy=Packet("B",peer,key,mode);
                Remember(peer,key,mode,busy,false);Send(peer.Address,busy);return;
            }
            offer=new Offer{Peer=peer,Key=key,Step=Step.Incoming,Until=Now+inviteMs,Mode=mode,Game=game,Unit=unit};
            dirty=true;
        }

        // I -> A (manual consent) -> M (private room code) -> K -> G.
        // Prefix every RPS and card step, including cancellation. Older
        // clients never see a plain I, and replies cannot cross game modes.
        // Only the two unicast endpoints see the request and consent tokens.
        // Each pending step is retried until confirmed or cancelled.
        void Control(Peer peer,string[] f)
        {
            string type=f[1],key=f[4];
            Mode mode=Mode.Battle;
            if(type.Length==2){
                if(type[0]=='R'&&CanRps(peer.Card.Id))mode=Mode.Rps;
                else if(type[0]=='P'&&CanCards(peer.Card.Id))mode=Mode.Cards;
                else return;
                type=type.Substring(1);
            }else if(type.Length!=1)return;
            Receipt record;
            if(receipts.TryGetValue(ReceiptKey(peer,key,mode),out record)){
                if(record.Peer==peer&&(type=="I"||type=="A"||type=="M"||type=="K"))Send(peer.Address,record.Packet);
                return;
            }
            if(type=="I"){
                if(mode==Mode.Cards)RequestCards(peer,key,f);
                else if(f.Length==5)Request(peer,key,mode);
                return;
            }
            if(offer==null||offer.Peer!=peer||offer.Key!=key||offer.Mode!=mode){
                if(type=="C"&&f.Length==5)Remember(peer,key,mode,null,false);
                return;
            }
            if(Expired()){Drop("T","邀请已超时。");return;}
            if(f.Length==5){
                if(type=="C")Drop(null,"对方已取消邀请。");
                else if(type=="D")Drop(null,"好友婉拒了本次邀请。");
                else if(type=="T")Drop(null,"邀请已超时。");
                else if(type=="B")Drop(null,"好友正在忙，请稍后再试。");
                return;
            }
            if(mode==Mode.Cards&&(type=="A"||type=="M")){
                if(f.Length==6&&(type=="A"&&offer.Step==Step.Asking||type=="M"&&offer.Step==Step.Accepted))
                    OpenCardEnvelope(f[5]);
                return;
            }
            if(!ValidToken(f[5]))return;
            if(type=="A"&&f.Length==6&&offer.Step==Step.Asking){
                HostAfterApproval(f[5]);return;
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
        void HostAfterApproval(string reply)
        {
            offer.Reply=reply;
            try{offer.Link=LanLink.PairedHost(route,offer.Peer.Address.Address);}
            catch(InvalidOperationException){PairError();return;}
            catch(SocketException){PairError();return;}
            if(CardInvitation)SealCardEnvelope();
            else Advance(Step.Hosting,"M","|"+offer.Reply+"|"+offer.Link.Code);
        }
        void PairError(){Drop("C",CardInvitation?"牌桌连接失败，请重新邀请。":
            RpsInvitation?"猜拳配对失败，请重新邀请。":"自动配对失败，请重新邀请或使用手工邀请码。");}
        void Transfer(bool hosting)
        {
            var handler=Matched;
            var cards=CardMatched;
            if(CardInvitation?cards==null:handler==null){PairError();return;}
            var done=offer;offer=null;dirty=true;
            string go=hosting?Packet("G",done.Peer,done.Key,done.Mode)+"|"+done.Reply:null;
            Remember(done.Peer,done.Key,done.Mode,go,false);
            if(done.Mode!=Mode.Cards)reserved=Now+1500;
            beatAt=0;
            // Start the TCP listener in the owner's callback before telling
            // the guest to connect. Retransmitted K packets replay G only.
            done.Link.InvitedSkin=done.Peer.Card.Skin;
            done.Link.IsRps=done.Mode==Mode.Rps;
            if(done.Mode==Mode.Cards){
                AddSeat(done,hosting);
                cards(done.Link,hosting,Copy(done.Peer.Card),done.Game,done.Unit);
            }else handler(done.Link,hosting,Copy(done.Peer.Card));
            if(hosting){
                if(String.IsNullOrEmpty(done.Link.Code)){
                    go=Packet("B",done.Peer,done.Key,done.Mode);Remember(done.Peer,done.Key,done.Mode,go,true);
                }
                Send(done.Peer.Address,go);
            }
        }
        public void Dispose()
        {
            if(disposed)return;
            disposed=true;
            if(offer!=null)Drop("C",null);
            if(socket!=null)foreach(var target in targets)Send(target,"X|"+Id);
            Shutdown();StopChat();timer.Tick-=Poll;clock.Stop();
        }
    }
}
