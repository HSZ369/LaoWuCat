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
        static void RoundAnnouncements(Dispatcher ui)
        {
            var ports=PresencePorts();
            using(var client=new LanPresence(ui,ports[0],ports[1]))
            using(var old=new UdpClient(new IPEndPoint(IPAddress.Loopback,ports[1]))){
                var card=PresenceCard("小圆");card.Skin="round";client.Tick(card);
                Func<string[]> read=delegate{
                    WaitPresence(()=>old.Available>0,"round discovery datagram");
                    var from=new IPEndPoint(IPAddress.Loopback,0);
                    return Encoding.UTF8.GetString(old.Receive(ref from)).Split('|');
                };
                var pair=new[]{read(),read()};
                Check(pair.All(f=>f.Length==12&&f[0]=="LWC82"&&f[1]=="H"&&f[2]==client.Id),"unmodified presence protocol");
                var known=pair.Single(f=>Catalog.DrawCats.Any(c=>c.Id==f[5]));
                var real=pair.Single(f=>f[5]=="round");
                Check(known[5]=="orange"&&long.Parse(known[3])<long.Parse(real[3])&&known[4]==real[4]&&
                    known.Skip(6).SequenceEqual(real.Skip(6)),"old clients see a complete fallback, latest sequence keeps round");

                string id=new string('Z',24),key=new string('A',24);
                string hello="H|"+id+"|1|橘子|orange|"+card.Day+"|7|90|700|450|0";
                PresencePacket(old,ports[0],hello);
                WaitPresence(()=>client.Peers.Length==1,"legacy peer seen by round wearer");
                PresencePacket(old,ports[0],"I|"+id+"|"+known[2]+"|"+key);
                WaitPresence(()=>client.Incoming!=null&&client.Incoming.Id==id,"legacy invitation via fallback id");
                client.Answer(false);
                // Reverse delivery and duplicate the lower sequence.
                PresencePacket(old,ports[0],hello.Replace("|1|","|2|"));
                PresencePacket(old,ports[0],hello.Replace("|1|","|3|").Replace("orange","round"));
                PresencePacket(old,ports[0],hello.Replace("|1|","|2|"));
                WaitPresence(()=>client.Peers.Single().Skin=="round","round survives reordered fallback");
            }
        }
        static void RpsCompatibility(Dispatcher ui)
        {
            var ports=PresencePorts();
            using(var local=new LanPresence(ui,ports[0],ports[1]))
            using(var remote=new UdpClient(new IPEndPoint(IPAddress.Loopback,ports[1]))){
                var mine=PresenceCard("牛奶");
                string id=new string('T',24),key=new string('P',24),pair=id+"|"+local.Id+"|",note="";
                local.Notice+=s=>note=s;
                local.Tick(mine);
                Action<string> send=message=>PresencePacket(remote,ports[0],message);
                Func<string,string[]> read=kind=>{
                    string[] result=null;
                    WaitPresence(()=>{
                        var ep=new IPEndPoint(IPAddress.Loopback,0);
                        while(result==null&&remote.Available>0){
                            var f=Encoding.UTF8.GetString(remote.Receive(ref ep)).Split('|');
                            Check(f[1]!="I","never downgrade RPS to an automatic invitation");
                            if(f[1]==kind)result=f;
                        }
                        return result!=null;
                    },"received "+kind);
                    return result;
                };
                send("H|"+id+"|1|小鱼|orange|"+mine.Day+"|4|7|10|100|0");
                WaitPresence(()=>local.Peers.Length==1,"original 8.2 peer discovered");
                var cap=read("RPS");
                Check(cap.Length==5&&cap[2]==local.Id&&cap[3]==id&&cap[4]=="1","directed game capability");
                local.InviteRps(id);
                Check(note.Contains("猜拳")&&!local.CanRps(id)&&local.Outgoing==null&&!local.RpsInvitation,
                    "an old client never receives an RPS invitation");
                send("RPS|"+id+"|"+key+"|1");send("RPS|"+pair+"2");send("RI|"+pair+key);
                Pump(160);
                Check(!local.CanRps(id)&&local.Incoming==null,"wrong target, unsupported version and unannounced offer ignored");
                send("RPS|"+pair+"1");WaitPresence(()=>local.CanRps(id),"compatible client announced");
                local.InviteRps(id);
                var invite=read("RI");
                Check(invite.Length==5&&invite[2]==local.Id&&invite[3]==id&&local.RpsInvitation,"RPS invitation only");
                send("A|"+pair+invite[4]+"|"+key);send("C|"+pair+invite[4]);Pump(160);
                Check(local.Outgoing!=null&&!local.IsPairing&&local.RpsInvitation,"ordinary replies cannot accept or cancel RPS");
                local.Cancel();
                Check(read("RC")[4]==invite[4]&&!local.RpsInvitation,"mode-specific cancellation");
                send("RI|"+pair+key);
                WaitPresence(()=>local.Incoming!=null&&local.RpsInvitation,"incoming RPS");
                local.Answer(false);
                Check(read("RD")[4]==key,"mode-specific decline");
                send("RI|"+pair+key);Pump(160);
                Check(local.Incoming==null&&!local.RpsInvitation,"late RPS request stays declined");
                local.TestTimeouts(420,8000,3000);note="";
                local.InviteRps(id);
                WaitPresence(()=>local.Outgoing==null&&note.Contains("超时"),"RPS timeout");
                Check(read("RT").Length==5&&!local.RpsInvitation,"RPS timeout never sends a legacy response");
                send("I|"+pair+key);
                WaitPresence(()=>local.Incoming!=null&&!local.RpsInvitation,"legacy offer remains distinct even with the same key");
                send("RC|"+pair+key);Pump(100);
                Check(local.Incoming!=null&&!local.RpsInvitation,"RPS controls cannot cancel ordinary battles");
                local.Answer(false);
                local.InviteRps(id);Check(local.RpsInvitation,"new offer after timeout");
                send("X|"+id);
                WaitPresence(()=>local.Peers.Length==0&&local.Outgoing==null,"peer disconnect ends RPS invitation");
                Check(!local.CanRps(id)&&!local.RpsInvitation,"disconnected peer loses capability");
            }
        }
        static void RpsPair(Dispatcher ui)
        {
            var ports=PresencePorts();
            using(var x=new LanPresence(ui,ports[0],ports[1]))
            using(var y=new LanPresence(ui,ports[1],ports[0])) {
                var a=PresenceCard("小橘");var b=PresenceCard("小蓝");b.Skin="round";
                string note="";int starts=0,received=0;
                x.Notice+=s=>note=s;
                x.Tick(a);y.Tick(b);
                WaitPresence(()=>x.CanRps(y.Id)&&y.CanRps(x.Id),"two RPS peers",6500);
                Check(!x.CanRps(null)&&!x.CanRps(x.Id),"no empty or self invitation");
                x.InviteRps(y.Id);WaitPresence(()=>y.Incoming!=null&&y.RpsInvitation,"incoming hand game");
                Pump(740);
                Check(x.RpsInvitation&&!x.IsPairing&&!y.IsPairing,"retries never imply consent");
                y.Answer(false);WaitPresence(()=>!x.RpsInvitation&&note.Contains("拒"),"decline RPS");
                x.InviteRps(y.Id);WaitPresence(()=>y.Incoming!=null,"withdrawable RPS invitation");
                x.Cancel();WaitPresence(()=>y.Incoming==null&&!y.RpsInvitation,"RPS withdrawal");
                x.InviteRps(y.Id);WaitPresence(()=>y.Incoming!=null,"recipient becomes busy");
                b.Busy=true;y.Tick(b);
                WaitPresence(()=>!x.RpsInvitation&&!y.RpsInvitation&&x.Peers[0].Busy,"busy cancels pending invitation");
                note="";x.InviteRps(y.Id);
                Check(x.Outgoing==null&&note.Contains("忙"),"busy friend cannot be challenged");
                b.Busy=false;y.Tick(b);WaitPresence(()=>!x.Peers[0].Busy,"peer available again");
                foreach(bool firstRps in new[]{true,false}){
                    if(firstRps){x.InviteRps(y.Id);y.Invite(x.Id);}
                    else{x.Invite(y.Id);y.InviteRps(x.Id);}
                    WaitPresence(()=>(x.Incoming!=null&&y.Outgoing!=null)||(y.Incoming!=null&&x.Outgoing!=null),
                        "one crossed request survives mixed modes");
                    bool expected=String.CompareOrdinal(x.Id,y.Id)<0?firstRps:!firstRps;
                    Check(x.RpsInvitation==expected&&y.RpsInvitation==expected&&!x.IsPairing&&!y.IsPairing,
                        "crossed invitations agree on one mode without accepting");
                    (x.Incoming!=null?x:y).Answer(false);
                    WaitPresence(()=>x.Outgoing==null&&y.Outgoing==null,"crossed request declined");
                }
                LanLink host=null,guest=null;
                try{
                    x.Matched+=(link,hosting,peer)=>{
                        host=link;starts++;
                        Check(hosting&&link.IsRps&&link.InvitedSkin=="round"&&!x.RpsInvitation,"RPS host handoff");
                        link.Connected+=delegate{link.Send("READY");};
                        link.Start();
                    };
                    y.Matched+=(link,hosting,peer)=>{
                        guest=link;starts++;
                        Check(!hosting&&link.IsRps&&!y.RpsInvitation,"RPS guest handoff");
                        link.Received+=s=>{if(s=="READY")Interlocked.Increment(ref received);};
                        link.Start();
                    };
                    x.InviteRps(y.Id);WaitPresence(()=>y.Incoming!=null&&y.RpsInvitation,"explicit consent requested");
                    y.Answer(true);
                    Check(x.RpsInvitation&&y.RpsInvitation&&y.IsPairing,"mode preserved through pairing");
                    WaitPresence(()=>Interlocked.CompareExchange(ref received,0,0)==1,"RPS TCP channel",6000);
                    Check(starts==2&&host.Code==guest.Code&&!x.IsPairing&&!y.IsPairing,"exactly one matching RPS room");
                }finally{if(host!=null)host.Dispose();if(guest!=null)guest.Dispose();}
            }
            Console.WriteLine("PASS RPS capability, legacy isolation, decline, withdraw, expiry, busy, crossed modes, disconnect and accepted TCP pair");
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
            RoundAnnouncements(ui);
            RpsCompatibility(ui);
            RpsPair(ui);
            int[] ports=PresencePorts();
            var a=PresenceCard("橘子同学");var b=PresenceCard("蓝猫 2");
            a.Skin="round";
            var home=new PetState{Skin=a.Skin,Nickname=a.Name,Total=a.Total,Hat="h0"};
            home.Inventory["h0"]=1;
            var away=new PetState{Skin=b.Skin,Nickname=b.Name,Total=b.Total};
            a.Power=BattleRules.Power(home).Total;b.Power=BattleRules.Power(away).Total;
            using(var x=new LanPresence(ui,ports[0],ports[1]))
            using(var y=new LanPresence(ui,ports[1],ports[0])){
                int changes=0,prompts=0,starts=0;
                string note="";
                x.Changed+=delegate{Check(ui.CheckAccess(),"presence UI thread");changes++;};
                y.Changed+=delegate{if(y.Incoming!=null)prompts++;};
                x.Notice+=s=>note=s;
                x.Tick(a);y.Tick(b);
                Check(x.Status==""&&y.Status==""&&x.Id!=y.Id,"private local sessions");
                WaitPresence(()=>x.Peers.Length==1&&y.Peers.Length==1&&x.CanRps(y.Id)&&y.CanRps(x.Id),"two-way discovery",6500);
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
                LanDuel hostGame=null,guestGame=null;
                int hello=0;
                string wire=new DuelPlayer(home).Card();
                try{
                    x.Matched+=(link,hosting,other)=>{
                        Check(hosting&&!link.IsRps&&other.Id==y.Id&&x.Incoming==null&&x.Outgoing==null&&!x.IsPairing,"host transfer");
                        host=link;starts++;
                        hostGame=new LanDuel(ui,link,true,home,other.Name){TestSpeed=60};hostGame.Start();
                    };
                    y.Matched+=(link,hosting,other)=>{
                        Check(!hosting&&!link.IsRps&&other.Id==x.Id&&y.Incoming==null&&y.Outgoing==null&&!y.IsPairing,"guest transfer");
                        guest=link;starts++;
                        link.Received+=s=>{if(s==wire)Interlocked.Increment(ref hello);};
                        guestGame=new LanDuel(ui,link,false,away,other.Name){TestSpeed=60};guestGame.Start();
                    };
                    y.Answer(true);
                    Check(y.IsPairing&&y.Incoming==null&&y.Outgoing.Id==x.Id,"pending confirmation");
                    WaitPresence(()=>Interlocked.CompareExchange(ref hello,0,0)==1,"real TCP transfer",5000);
                    Check(starts==2&&host.Code==guest.Code,"single private room");
                    WaitPresence(()=>hostGame.Phase==DuelPhase.Finished&&guestGame.Phase==DuelPhase.Finished,
                        "round skin passes both script verification and completion",6000);
                    Check(wire.Contains("|orange|h0|")&&hostGame.Me.Look.Skin=="round"&&guestGame.Other.Look.Skin=="round"&&
                        guestGame.Other.Look.Hat=="h0"&&guestGame.Other.Card()==wire&&hostGame.Other.Look.Skin=="lihua"&&
                        hostGame.Won!=guestGame.Won,"real round skin restored after invite, compatible wire and opposite results");
                }finally{if(guestGame!=null)guestGame.Dispose();if(hostGame!=null)hostGame.Dispose();}
                y.Dispose();WaitPresence(()=>x.Peers.Length==0,"explicit offline");
            }
            PresenceBoundaries(ui);
            Console.WriteLine("PASS expiry, malformed packets, private endpoints, recovery, UDP presence, crossed invites, cancel, busy, decline, one accepted TCP pair, shutdown");
        }
    }
}
#endif
