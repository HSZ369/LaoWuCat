#if TEST
using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Checks
    {
        // Two simulated PCs, never a real LAN address or production discovery port.
        // Keep earlier ports exclusively bound to simulate an orphaned process.
        sealed class PortBench : IDisposable
        {
            internal readonly IPAddress[] Node={IPAddress.Loopback,IPAddress.Parse("127.0.0.2")};
            internal readonly int[] Ports=new int[3];
            internal readonly UdpClient[,] Held=new UdpClient[2,3];

            internal PortBench()
            {
                var random=new Random(Guid.NewGuid().GetHashCode());
                try{
                    for(int i=0;i<3;i++){
                        for(int attempt=0;;attempt++){
                            int port=random.Next(28000,43000);
                            try{
                                for(int side=0;side<2;side++){
                                    var udp=Held[side,i]=new UdpClient(AddressFamily.InterNetwork);
                                    udp.ExclusiveAddressUse=true;
                                    udp.Client.Bind(new IPEndPoint(Node[side],port));
                                }
                                Ports[i]=port;break;
                            }catch(SocketException ex){
                                Free(0,i);Free(1,i);
                                if(attempt>=15||(ex.SocketErrorCode!=SocketError.AddressAlreadyInUse&&
                                    ex.SocketErrorCode!=SocketError.AccessDenied))throw;
                            }
                        }
                    }
                }catch{Dispose();throw;}
            }
            internal void Free(int side,int i)
            {
                if(Held[side,i]!=null){Held[side,i].Close();Held[side,i]=null;}
            }
            internal LanPresence Open(int side,int firstFree)
            {
                for(int i=firstFree;i<3;i++)Free(side,i);
                return new LanPresence(Dispatcher.CurrentDispatcher,Node[side],Node[1-side],(int[])Ports.Clone());
            }
            internal void CheckPublic(int side,int i,int sourcePort,bool requireHello)
            {
                var udp=Held[side,i];bool hello=false;
                while(udp.Available>0){
                    var ep=new IPEndPoint(IPAddress.Any,0);
                    string[] f=Encoding.UTF8.GetString(udp.Receive(ref ep)).Split('|');
                    Check(ep.Address.Equals(Node[1-side])&&ep.Port==sourcePort,"discovery uses its selected source port");
                    Check(f[0]=="LWC82"&&((f.Length==12&&f[1]=="H")||(f.Length==3&&f[1]=="X")),
                        "occupied ports must never receive private chat, capabilities or invitations");
                    if(f[1]=="H")hello=true;
                }
                if(requireHello)Check(hello,"heartbeat reaches each candidate port");
            }
            public void Dispose(){for(int side=0;side<2;side++)for(int i=0;i<3;i++)Free(side,i);}
        }

        static void PortCompatibility()
        {
            using(var bench=new PortBench())
            using(var local=bench.Open(0,0))
            using(var stray=new UdpClient(new IPEndPoint(bench.Node[1],0))){
                var card=PresenceCard("小橘");local.Tick(card);
                int port=bench.Ports[0];
                Check(local.TestBoundPort==port&&local.Status=="","prefer the original port when available");
                WaitPresence(()=>Enumerable.Range(0,3).All(i=>bench.Held[1,i].Available>0),"all three discovery destinations");
                for(int i=0;i<3;i++)bench.CheckPublic(1,i,port,true);
                string id=new string('Q',24),key=new string('R',24);
                string hello="H|"+id+"|1|老朋友|orange|"+card.Day+"|4|7|11|120|0";
                string pair=id+"|"+local.Id+"|";
                PresencePacket(stray,port,hello);
                PresencePacket(stray,port,"I|"+pair+key);
                Pump(220);
                Check(local.Peers.Length==0&&local.Incoming==null,"reject a fourth source port on the allowed IP");
                var old=bench.Held[1,0];
                PresencePacket(old,port,hello);
                WaitPresence(()=>local.Peers.Length==1,"original single-port peer still visible");
                PresencePacket(bench.Held[1,2],port,"X|"+id);
                PresencePacket(bench.Held[1,1],port,"RPS|"+pair+"1");
                PresencePacket(stray,port,"I|"+pair+key);
                Pump(200);
                Check(local.Peers.Length==1&&local.Peers[0].Id==id&&!local.CanRps(id)&&local.Incoming==null,
                    "another port cannot impersonate an established session");
                PresencePacket(old,port,"I|"+pair+key);
                WaitPresence(()=>local.Incoming!=null&&!local.RpsInvitation,"legacy automatic invitation on original port");
                local.Answer(false);
                bool declined=false;
                WaitPresence(()=>{
                    while(old.Available>0){
                        var ep=new IPEndPoint(IPAddress.Any,0);
                        if(Encoding.UTF8.GetString(old.Receive(ref ep))=="LWC82|D|"+local.Id+"|"+id+"|"+key&&ep.Port==port)
                            declined=true;
                    }
                    return declined;
                },"ordinary decline delivered to the legacy port");
                bench.CheckPublic(1,1,port,false);bench.CheckPublic(1,2,port,false);
            }
        }

        static void PortReady(LanPresence a,LanPresence b)
        {
            WaitPresence(()=>a.CanChat(b.Id)&&b.CanChat(a.Id)&&a.CanRps(b.Id)&&b.CanRps(a.Id),
                "chat and RPS negotiated across discovery ports",6500);
            Check(a.Peers.Length==1&&a.Peers[0].Id==b.Id&&b.Peers.Length==1&&b.Peers[0].Id==a.Id,
                "one entry per friend despite multiple discovery destinations");
        }
        static void PortPair(int left,int right)
        {
            using(var bench=new PortBench())
            using(var a=bench.Open(0,left))
            using(var b=bench.Open(1,right)){
                string route=(left+1)+" -> "+(right+1);
                var cat=PresenceCard("小圆");cat.Skin=left==right?"round":"melon";
                a.Tick(cat);b.Tick(PresenceCard("小蓝"));
                Check(a.TestBoundPort==bench.Ports[left]&&b.TestBoundPort==bench.Ports[right]&&
                    a.Status==""&&b.Status=="","choose first free port "+route);
                PortReady(a,b);
                Check(b.Peers[0].Skin==cat.Skin,"exact skin survives fallback discovery "+route);
                string mid=Guid.NewGuid().ToString("N"),reply=Guid.NewGuid().ToString("N");
                int sent=0,received=0;
                a.ChatReceived+=(p,id,text)=>{Check(p.Id==b.Id&&id==reply&&text=="好呀 🐾","reply "+route);received++;};
                b.ChatReceived+=(p,id,text)=>{Check(p.Id==a.Id&&id==mid&&text=="下班一起走吗？","message "+route);received++;};
                a.ChatDelivered+=(peer,id,ok)=>{Check(ok&&peer==b.Id&&id==mid,"ack "+route);sent++;};
                b.ChatDelivered+=(peer,id,ok)=>{Check(ok&&peer==a.Id&&id==reply,"return ack "+route);sent++;};
                Check(a.SendChat(b.Id,mid,"下班一起走吗？")&&b.SendChat(a.Id,reply,"好呀 🐾"),"duplex send "+route);
                WaitPresence(()=>sent==2&&received==2,"both deliveries confirmed "+route,6000);
                a.InviteRps(b.Id);
                WaitPresence(()=>b.Incoming!=null&&b.Incoming.Id==a.Id&&b.RpsInvitation,"RPS arrives "+route);
                b.Answer(false);
                WaitPresence(()=>a.Outgoing==null&&!a.RpsInvitation,"RPS decline returns "+route);
                b.Invite(a.Id);
                WaitPresence(()=>a.Incoming!=null&&a.Incoming.Id==b.Id&&!a.RpsInvitation,"reverse ordinary invite "+route);
                b.Cancel();WaitPresence(()=>a.Incoming==null,"reverse cancellation "+route);
                Check(sent==2&&received==2&&a.Status==""&&b.Status=="","no duplication or reconnect "+route);
                for(int i=0;i<left;i++)bench.CheckPublic(0,i,bench.Ports[right],true);
                for(int i=0;i<right;i++)bench.CheckPublic(1,i,bench.Ports[left],true);
                b.Dispose();
                WaitPresence(()=>a.Peers.Length==0&&!a.CanChat(b.Id)&&!a.CanRps(b.Id),"exit reaches selected port "+route);
                Check(b.TestBoundPort==0,"exiting releases the discovery socket "+route);
            }
        }

        static void PortRecovery()
        {
            using(var bench=new PortBench())
            using(var a=bench.Open(0,3))
            using(var b=bench.Open(1,1)){
                var me=PresenceCard("小云");
                b.Tick(PresenceCard("小鱼"));a.Tick(me);
                Check(a.TestBoundPort==0&&!String.IsNullOrEmpty(a.Status)&&a.Peers.Length==0,"all ports occupied is visible");
                bench.Free(0,2);
                WaitPresence(()=>{a.Tick(me);return a.Status==""&&a.TestBoundPort==bench.Ports[2];},
                    "automatic recovery when only the third port becomes free",7500);
                PortReady(a,b);
                a.InviteRps(b.Id);WaitPresence(()=>b.Incoming!=null&&b.RpsInvitation,"invite after recovery");
                a.Dispose();
                WaitPresence(()=>b.Peers.Length==0&&b.Incoming==null&&!b.RpsInvitation&&!b.CanChat(a.Id),
                    "exit during invitation clears the old session");
                using(var returned=bench.Open(0,0)){
                    returned.Tick(me);
                    Check(returned.TestBoundPort==bench.Ports[0]&&returned.Id!=a.Id,"restart returns to primary with fresh ID");
                    PortReady(returned,b);
                    Check(!b.CanRps(a.Id)&&!b.CanChat(a.Id)&&b.Incoming==null,"no stale friend or prompt on reconnect");
                }
            }
        }

        internal static void PresencePortTests()
        {
            PortCompatibility();
            for(int left=0;left<3;left++)for(int right=0;right<3;right++)PortPair(left,right);
            PortRecovery();
            Console.WriteLine("PASS LAN discovery 3x3 ports, legacy primary, endpoint filtering, private duplex chat, both invitations, exhaustion, retry and restart");
        }
    }
}
#endif
