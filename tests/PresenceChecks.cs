#if TEST
using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Checks
    {
        static void WaitPresence(Func<bool> ready,string label,int ms=3000)
        {
            var sw=Stopwatch.StartNew();
            while(!ready()&&sw.ElapsedMilliseconds<ms)Pump(20);
            Check(ready(),label);
        }
        static int[] PresencePorts()
        {
            using(var a=new UdpClient(new IPEndPoint(IPAddress.Loopback,0)))
            using(var b=new UdpClient(new IPEndPoint(IPAddress.Loopback,0)))
                return new[]{((IPEndPoint)a.Client.LocalEndPoint).Port,((IPEndPoint)b.Client.LocalEndPoint).Port};
        }
        static LanPlayer PresenceCard(string name)
        {
            return new LanPlayer{Name=name,Skin="lihua",Day=PetState.Key(DateTime.Now),Today=180,Week=230,Total=800,Power=270};
        }
        static void PresencePacket(UdpClient source,int port,string value)
        {
            byte[] b=Encoding.UTF8.GetBytes("LWC82|"+value);
            source.Send(b,b.Length,new IPEndPoint(IPAddress.Loopback,port));
        }
        static void PresenceBoundaries(Dispatcher ui)
        {
            int[] ports=PresencePorts();
            var mine=PresenceCard("好友小蓝");
            using(var target=new LanPresence(ui,ports[0],ports[1]))
            using(var fake=new UdpClient(new IPEndPoint(IPAddress.Loopback,ports[1])))
            using(var stray=new UdpClient(new IPEndPoint(IPAddress.Loopback,0))){
                target.TestTimeouts(460,2400,3000);
                string note="";int matches=0;
                target.Notice+=s=>note=s;
                target.Matched+=(link,hosting,player)=>{matches++;link.Dispose();};
                target.Tick(mine);
                string id=new string('Z',24),key=new string('A',24);
                string card="H|"+id+"|1|黑猫|lihua|"+mine.Day+"|7|90|700|450|0";
                PresencePacket(stray,ports[0],card);
                PresencePacket(fake,ports[0],new string('x',1024));
                PresencePacket(fake,ports[0],card.Replace("黑猫","黑\n猫"));
                PresencePacket(fake,ports[0],card.Replace("lihua","g1"));
                PresencePacket(fake,ports[0],card.Replace("450","1450"));
                PresencePacket(fake,ports[0],card.Replace("700","70"));
                PresencePacket(fake,ports[0],card.Replace(mine.Day,"n/a"));
                Pump(220);Check(target.Peers.Length==0,"wrong port, oversize and invalid cards rejected");
                PresencePacket(fake,ports[0],card);
                WaitPresence(()=>target.Peers.Length==1,"valid card after malformed traffic");
                string invite=id+"|"+target.Id+"|"+key;
                PresencePacket(fake,ports[0],card.Replace("黑猫","旧名"));
                PresencePacket(fake,ports[0],"I|"+invite.Replace(target.Id,new string('Q',24)));
                PresencePacket(stray,ports[0],"I|"+invite);
                PresencePacket(fake,ports[0],"I|"+invite+"|extra");
                PresencePacket(fake,ports[0],"A|"+invite+"|"+key);
                Pump(220);
                Check(target.Peers[0].Name=="黑猫"&&target.Incoming==null,"stale heartbeat, wrong target, source and unsolicited approval");
                PresencePacket(fake,ports[0],"I|"+invite);
                WaitPresence(()=>target.Incoming!=null,"valid incoming request");
                PresencePacket(fake,ports[0],"C|"+invite.Replace(key,new string('B',24)));
                Pump(150);Check(target.Incoming!=null,"mismatched cancel token ignored");
                PresencePacket(fake,ports[0],"C|"+invite);
                PresencePacket(fake,ports[0],"I|"+invite);
                Pump(200);Check(target.Incoming==null,"late duplicate cannot recreate cancelled prompt");
                target.Invite(id);WaitPresence(()=>target.Outgoing==null&&note.Contains("超时"),"outgoing invitation timeout");
                WaitPresence(()=>target.Peers.Length==0,"missed heartbeat expiry");
                Check(matches==0,"no match without mutual consent");
            }
            using(var room=LanLink.TestHost()){
                var local=new LanLink.Route{Address=IPAddress.Parse("192.168.1.10"),Mask=0xffffff00};
                Check(local.Broadcast.Equals(IPAddress.Parse("192.168.1.255")),"directional private broadcast");
                bool denied=false;
                try{using(var link=LanLink.PairedJoin(local,IPAddress.Parse("192.168.1.11"),room.Code)){}}
                catch(InvalidOperationException){denied=true;}
                Check(denied,"room address must match inviter");
                local.Mask=0xff000000;Check(local.Broadcast==null,"no directed broadcast outside private space");
            }
            using(var retry=new LanPresence(ui,ports[0],ports[1]))
            using(var sink=new UdpClient(new IPEndPoint(IPAddress.Loopback,ports[1]))){
                using(var occupied=new UdpClient(new IPEndPoint(IPAddress.Loopback,ports[0]))){
                    retry.Tick(mine);
                    Check(!String.IsNullOrEmpty(retry.Status),"unavailable UDP port explained");
                }
                WaitPresence(()=>{retry.Tick(mine);return retry.Status=="";},"automatic recovery after port released",4500);
            }
            using(var free=new UdpClient(new IPEndPoint(IPAddress.Loopback,ports[0]))){}
        }
        internal static void PresenceTests()
        {
            var ui=Dispatcher.CurrentDispatcher;
            int[] ports=PresencePorts();
            var a=PresenceCard("橘子同学");var b=PresenceCard("蓝猫 2");
            using(var x=new LanPresence(ui,ports[0],ports[1]))
            using(var y=new LanPresence(ui,ports[1],ports[0])){
                int changes=0,prompts=0,starts=0;
                string note="";
                x.Changed+=delegate{Check(ui.CheckAccess(),"presence UI thread");changes++;};
                y.Changed+=delegate{if(y.Incoming!=null)prompts++;};
                x.Notice+=s=>note=s;
                x.Tick(a);y.Tick(b);
                Check(x.Status==""&&y.Status==""&&x.Id!=y.Id,"private local sessions");
                WaitPresence(()=>x.Peers.Length==1&&y.Peers.Length==1,"two-way discovery");
                var snapshot=x.Peers.Single();
                Check(changes>0&&snapshot.Id==y.Id&&snapshot.Name==b.Name&&snapshot.Skin==b.Skin&&
                    snapshot.Power==b.Power&&snapshot.Total==b.Total&&snapshot.Today==b.Today&&snapshot.Week==b.Week,"online card");
                snapshot.Total=0;Check(x.Peers[0].Total==800,"read-only snapshot");
                x.Invite(y.Id);x.Invite(y.Id);
                WaitPresence(()=>y.Incoming!=null,"manual invitation");
                Pump(730);
                Check(prompts==1&&!y.IsPairing&&x.Outgoing.Id==y.Id&&y.Incoming.Id==x.Id,"no duplicate or auto-accept");
                x.Cancel();WaitPresence(()=>y.Incoming==null,"cancellation withdraws prompt",950);
                x.Invite(y.Id);WaitPresence(()=>y.Incoming!=null,"second invitation");
                y.Answer(false);WaitPresence(()=>x.Outgoing==null&&note.Contains("拒"),"decline");
                b.Busy=true;y.Tick(b);WaitPresence(()=>x.Peers[0].Busy,"busy status");
                x.Invite(y.Id);Check(x.Outgoing==null&&note.Contains("忙"),"busy blocks invitation");
                b.Busy=false;y.Tick(b);WaitPresence(()=>!x.Peers[0].Busy,"available again");
                x.Invite(y.Id);y.Invite(x.Id);
                WaitPresence(()=>(x.Incoming!=null&&y.Outgoing!=null)||(y.Incoming!=null&&x.Outgoing!=null),"one crossed request survives");
                Check(!x.IsPairing&&!y.IsPairing,"crossed invitations still need consent");
                (x.Incoming!=null?x:y).Answer(false);
                WaitPresence(()=>x.Outgoing==null&&y.Outgoing==null,"crossed prompt declined");
                x.Invite(y.Id);WaitPresence(()=>y.Incoming!=null,"consent prompt");
                LanLink host=null,guest=null;
                int hello=0;
                try{
                    x.Matched+=(link,hosting,other)=>{
                        Check(hosting&&other.Id==y.Id&&x.Incoming==null&&x.Outgoing==null&&!x.IsPairing,"host transfer");
                        host=link;starts++;
                        link.Connected+=delegate{link.Send("HELLO");};
                        link.Start();
                    };
                    y.Matched+=(link,hosting,other)=>{
                        Check(!hosting&&other.Id==x.Id&&y.Incoming==null&&y.Outgoing==null&&!y.IsPairing,"guest transfer");
                        guest=link;starts++;
                        link.Received+=s=>{if(s=="HELLO")Interlocked.Increment(ref hello);};
                        link.Start();
                    };
                    y.Answer(true);
                    Check(y.IsPairing&&y.Incoming==null&&y.Outgoing.Id==x.Id,"pending confirmation");
                    WaitPresence(()=>Interlocked.CompareExchange(ref hello,0,0)==1,"real TCP transfer",5000);
                    Check(starts==2&&host.Code==guest.Code,"single private room");
                }finally{if(guest!=null)guest.Dispose();if(host!=null)host.Dispose();}
                y.Dispose();WaitPresence(()=>x.Peers.Length==0,"explicit offline");
            }
            PresenceBoundaries(ui);
            Console.WriteLine("PASS expiry, malformed packets, private endpoints, recovery, UDP presence, crossed invites, cancel, busy, decline, one accepted TCP pair, shutdown");
        }
    }
}
#endif
