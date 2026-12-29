#if TEST
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Threading;

namespace LaoWuCat
{
    internal sealed partial class LanPresence
    {
        // Model an 8.4.x player: normal chat and CARDS still work but the
        // directed six-seat capability has never arrived. No traffic is sent.
        internal void WithoutSixCapability(string id,Action check)
        {
            var peer=peers[id];long saved=peer.SixUntil;
            try{peer.SixUntil=0;check();}
            finally{peer.SixUntil=saved;}
        }
    }

    partial class Checks
    {
        static void TableFrames(Dispatcher ui)
        {
            const string json="{\"玩家\":\"小鱼🐟\",\"牌\":[3,4,5]}";
            string large="[\""+new string('汉',5460)+"\"]";
            Check(Encoding.UTF8.GetByteCount(large)==16384,"exact 16 KiB UTF-8 fixture");
            using(var a=new CardFrames())
            using(var b=new CardFrames()){
                var ha=a.Hello();var hb=b.Hello();a.Identify(hb);b.Identify(ha);
                byte[] plain=Encoding.UTF8.GetBytes(json);
                var first=a.Seal(plain);var second=a.Seal(plain);
                Check(!first.SequenceEqual(second)&&!Encoding.UTF8.GetString(first).Contains("小鱼")&&
                    b.Open(first)==json&&b.Open(second)==json,"per-frame encrypted card text");
            }
            using(var h=LanLink.TestHost())
            using(var g=LanLink.TestJoin(h.Code))
            using(var a=new CardWire(ui,h))
            using(var b=new CardWire(ui,g)){
                var order=new List<string>();
                int connected=0,closed=0,local=0;
                a.Connected+=()=>{Check(ui.CheckAccess(),"cards host dispatcher");connected++;};
                b.Connected+=()=>{Check(ui.CheckAccess(),"cards guest dispatcher");connected++;};
                a.Received+=text=>{Check(ui.CheckAccess(),"cards receive dispatcher");order.Add(text);};
                b.Received+=text=>{Check(ui.CheckAccess()&&text==json&&b.Send(text),"table duplex");};
                a.Closed+=why=>{Check(ui.CheckAccess()&&!String.IsNullOrEmpty(why),"table close dispatcher");closed++;};
                b.Closed+=why=>local++;
                Check(!a.Send(json),"no early game data");
                a.Start();a.Start();b.Start();b.Start();
                WaitPresence(()=>connected==2,"encrypted pair",6000);
                foreach(var invalid in new[]{null,"","  ","\0","{\"\udc00\"}",large+"x",new string('x',16385)})
                    Check(!a.Send(invalid),"reject invalid card data");
                Check(b.Send(large)&&b.Send("[]")&&a.Send(json),"maximum table payload and replies");
                WaitPresence(()=>order.Count==3,"all frames delivered");
                Check(order.SequenceEqual(new[]{large,"[]",json}),"Unicode table order");
                b.Dispose();b.Dispose();
                WaitPresence(()=>closed==1,"guest leave");Pump(120);
                Check(closed==1&&local==0&&!a.Send(json)&&!b.Send(json),"one remote close and silent disposal");
            }
        }

        static void TableCompatibility(Dispatcher ui)
        {
            var ports=PresencePorts();
            using(var local=new LanPresence(ui,ports[0],ports[1]))
            using(var remote=new UdpClient(new IPEndPoint(IPAddress.Loopback,ports[1])))
            using(var box=new LanChatCrypto()){
                string id=box.Id,key=new string('G',24),pair=id+"|"+local.Id+"|",note="";
                int matches=0;
                local.Notice+=m=>note=m;
                local.CardMatched+=(l,h,p,g,u)=>{matches++;l.Dispose();};
                local.Matched+=(l,h,p)=>{matches++;l.Dispose();};
                local.TestTimeouts(850,10000,3000);
                var mine=PresenceCard("甲");local.Tick(mine);
                Action<string> send=s=>PresencePacket(remote,ports[0],s);
                Func<string,string[]> read=kind=>{
                    string[] result=null;
                    WaitPresence(()=>{
                        var ep=new IPEndPoint(IPAddress.Loopback,0);
                        while(result==null&&remote.Available>0){
                            byte[] bytes=remote.Receive(ref ep);
                            var fields=Encoding.UTF8.GetString(bytes).Split('|');
                            Check(bytes.Length<=320&&fields[1]!="I"&&fields[1]!="RI","table never falls back to battle");
                            if(fields[1]==kind)result=fields;
                        }
                        return result!=null;
                    },"table received "+kind);
                    return result;
                };
                send("H|"+id+"|1|旧版|orange|"+mine.Day+"|5|6|10|100|0");
                WaitPresence(()=>local.Peers.Length==1,"old client remains visible");
                string publicKey=read("J")[4];
                Check(read("CARDS")[4]=="1"&&!local.CanCards(id)&&!local.CanCards(null),"directed capability required");
                local.InviteCards(id,1,10);
                Check(local.Outgoing==null&&note.Contains("棋牌"),"legacy peer cannot be invited");
                send("J|"+pair+box.PublicKey);
                send("CARDS|"+id+"|"+key+"|1");send("CARDS|"+pair+"2");
                send("PI|"+pair+key+"|1|10");
                WaitPresence(()=>local.CanChat(id),"known chat identity");Pump(130);
                Check(!local.CanCards(id)&&local.Incoming==null,"unsupported and wrongly addressed caps ignored");
                send("CARDS|"+pair+"1");
                WaitPresence(()=>local.CanCards(id),"table capable peer");
                send("TEXAS|"+id+"|"+key+"|6");send("TEXAS|"+pair+"5");
                Pump(110);
                Check(!local.CanSixCards(id)&&!local.CanSixCards(null),"wrong destination or size never grants six seats");
                foreach(string bad in new[]{"0|1","4|10","-1|10","1|-2","1|00","3|50|extra",
                    "1|0100000","2|100001","3|30000","2|2147483648"})
                    send("PI|"+pair+key+"|"+bad);
                Pump(170);
                Check(local.Incoming==null&&local.CardKind==-1,"malformed table rules rejected");
                local.InviteCards(id,4,0);local.InviteCards(id,1,5);local.InviteCards(id,2,100001);
                Check(!local.CardInvitation,"invalid local rules rejected");
                Pump(1000);
                local.InviteCards(id,2,100000);
                string[] invite=read("PI");
                Check(invite.Length==7&&invite[5]=="2"&&invite[6]=="100000","terms in single directed invite");
                send("A|"+pair+invite[4]+"|"+key);send("RC|"+pair+invite[4]);Pump(160);
                Check(local.CardInvitation&&!local.IsPairing,"other modes cannot change table requests");
                send("PA|"+pair+invite[4]+"|"+key);Pump(120);
                Check(local.CardInvitation&&!local.IsPairing,"unsealed approval cannot start a listener");
                byte[] approval=Encoding.ASCII.GetBytes("P1|2|100000|"+invite[4]+"|"+key);
                send("PA|"+pair+invite[4]+"|"+Convert.ToBase64String(box.Seal(publicKey,local.Id,approval)));
                string[] message=read("PM");
                Check(message.Length==6&&message[4]==invite[4]&&message[5].Length>27,"room code is sealed");
                var code=Encoding.ASCII.GetString(box.Open(publicKey,local.Id,Convert.FromBase64String(message[5]))).Split('|');
                Check(code.Length==6&&code[0]=="P1"&&code[1]=="2"&&code[2]=="100000"&&code[3]==invite[4]&&
                    code[4]==key&&code[5].Length==27,"room code bound to both nonces and approved rules");
                local.Cancel();Check(read("PC")[4]==invite[4],"cancel after approval");
                send("PK|"+pair+invite[4]+"|"+key);Pump(160);
                Check(matches==0&&!local.IsPairing&&!local.CardInvitation,"late confirmation cannot pair");
                local.InviteCards(id,0,0);WaitPresence(()=>local.Outgoing==null&&note.Contains("超时"),"table timeout");
                Check(read("PT").Length==5&&matches==0,"no silent join after timeout");
                send("TEXAS|"+pair+"6");
                WaitPresence(()=>local.CanSixCards(id),"directed six-seat declaration");
                send("X|"+id);WaitPresence(()=>!local.CanCards(id),"table capability cleared offline");
                Check(!local.CanSixCards(id),"six-seat capability cleared offline");
            }
        }

        static void TableInvitations(Dispatcher ui)
        {
            using(var ports=new PortBench())
            using(var a=ports.Open(0,1))
            using(var b=ports.Open(1,2)){
                var left=PresenceCard("常青");var right=PresenceCard("雪团");
                string note="";int matched=0,wrong=0,ready=0,answered=0,chat=0;
                a.Notice+=text=>note=text;
                a.Matched+=(l,h,p)=>{wrong++;l.Dispose();};b.Matched+=(l,h,p)=>{wrong++;l.Dispose();};
                a.Tick(left);b.Tick(right);
                WaitPresence(()=>a.CanCards(b.Id)&&b.CanCards(a.Id),"cards on distinct backup ports",7000);
                a.InviteCards(b.Id,0,0);
                WaitPresence(()=>b.Incoming!=null,"friendship table");
                Pump(710);
                Check(a.CardInvitation&&b.CardInvitation&&b.CardKind==0&&b.CardUnit==0&&!b.IsPairing,
                    "retry waits for explicit approval");
                b.Answer(false);
                WaitPresence(()=>!a.CardInvitation&&note.Contains("拒"),"table decline");
                a.InviteCards(b.Id,1,5000);
                WaitPresence(()=>b.CardKind==1&&b.CardUnit==5000,"second table");
                a.Cancel();WaitPresence(()=>!b.CardInvitation,"withdraw table");
                a.InviteCards(b.Id,3,50);WaitPresence(()=>b.CardInvitation,"busy during invitation");
                right.Busy=true;b.Tick(right);
                WaitPresence(()=>!a.CardInvitation&&!b.CardInvitation&&a.Peers[0].Busy,"busy guest ends request");
                right.Busy=false;b.Tick(right);WaitPresence(()=>!a.Peers[0].Busy,"guest available");
                a.InviteCards(b.Id,2,10);b.InviteRps(a.Id);
                WaitPresence(()=>a.Incoming!=null||b.Incoming!=null,"crossed table and RPS");
                Check(a.CardInvitation==b.CardInvitation&&a.RpsInvitation==b.RpsInvitation&&
                    a.RpsInvitation!=a.CardInvitation&&!a.IsPairing&&!b.IsPairing,"single consistent crossed offer");
                (a.Incoming!=null?a:b).Answer(false);
                WaitPresence(()=>a.Outgoing==null&&b.Outgoing==null,"crossed offer ended");
                CardWire host=null,guest=null;
                try{
                    a.CardMatched+=(l,h,p,g,u)=>{
                        Check(h&&p.Id==b.Id&&g==3&&u==50&&!a.CardInvitation&&!l.IsRps,"table host metadata");
                        matched++;host=new CardWire(ui,l);
                        host.Connected+=()=>{ready++;Check(host.Send("[\"起手\"]"),"host opening");};
                        host.Start();
                    };
                    b.CardMatched+=(l,h,p,g,u)=>{
                        Check(!h&&p.Id==a.Id&&g==3&&u==50&&!b.CardInvitation&&!l.IsRps,"table guest metadata");
                        matched++;guest=new CardWire(ui,l);
                        guest.Connected+=()=>ready++;
                        guest.Received+=s=>{if(s=="[\"起手\"]")answered++;};guest.Start();
                    };
                    left.Busy=true;a.Tick(left);
                    a.InviteCards(b.Id,3,50);a.Tick(left);
                    WaitPresence(()=>b.Incoming!=null,"busy host may invite");
                    b.Answer(true);Check(b.CardInvitation&&b.IsPairing,"pairing retains metadata");
                    WaitPresence(()=>ready==2&&answered==1,"fallback port secure TCP session",8500);
                    Check(wrong==0&&matched==2&&!a.IsPairing&&!b.IsPairing,"pair transferred once");
                    b.ChatReceived+=(p,id,msg)=>{if(msg=="同桌聊天")chat++;};
                    Check(a.SendChat(b.Id,Guid.NewGuid().ToString("N"),"同桌聊天"),"chat while seated");
                    WaitPresence(()=>chat==1,"independent encrypted chat");
                    ports.CheckPublic(0,0,b.TestBoundPort,true);
                    ports.CheckPublic(1,1,a.TestBoundPort,true);
                }finally{if(host!=null)host.Dispose();if(guest!=null)guest.Dispose();}
            }
        }

        static void TableParty(Dispatcher ui)
        {
            const int stake=100000;
            // A loopback star simulates one host, five players and a waiting
            // replacement. No UDP broadcast, LAN adapter or actual profile.
            const int count=6;
            var sockets=new List<UdpClient>();int[] ports;
            try{
                for(int i=0;i<=count;i++)sockets.Add(new UdpClient(new IPEndPoint(IPAddress.Loopback,0)));
                ports=sockets.Select(s=>((IPEndPoint)s.Client.LocalEndPoint).Port).ToArray();
            }finally{foreach(var s in sockets)s.Close();}
            var owner=PresenceCard("桌主");owner.Busy=true;
            var guests=new LanPresence[count];var client=new CardWire[count];var server=new CardWire[count];
            var seen=new int[count];int hosted=0,ready=0,lost=0;string note="";
            using(var table=new LanPresence(ui,ports[0],ports.Skip(1).ToArray())){
                try{
                    table.Notice+=s=>note=s;
                    table.CardMatched+=(l,h,p,g,u)=>{
                        int n=Array.FindIndex(guests,v=>v.Id==p.Id);
                        Check(n>=0&&h&&g==2&&u==stake&&server[n]==null,"unique host seat");
                        hosted++;var wire=server[n]=new CardWire(ui,l);
                        wire.Connected+=()=>ready++;wire.Closed+=s=>lost++;
                        wire.Received+=s=>{Check(s=="player"+n,"reply belongs to this seat");seen[n]++;};
                        wire.Start();
                    };
                    table.Tick(owner);
                    for(int i=0;i<count;i++){
                        // Stagger test peers sharing one loopback IP. Keep the
                        // production per-address traffic limit in this test.
                        if(i>0&&i%2==0)Pump(1100);
                        int n=i;var member=guests[n]=new LanPresence(ui,ports[n+1],ports[0]);
                        member.CardMatched+=(l,h,p,g,u)=>{
                            Check(!h&&p.Id==table.Id&&g==2&&u==stake,"guest seat metadata");
                            var wire=client[n]=new CardWire(ui,l);
                            wire.Connected+=()=>ready++;
                            wire.Received+=s=>{Check(s=="手牌"+n&&wire.Send("player"+n),"private hand stays at its seat");};
                            wire.Start();
                        };
                        member.Tick(PresenceCard("牌友"+n));
                    }
                    WaitPresence(()=>guests.All(p=>table.CanSixCards(p.Id)&&p.CanSixCards(table.Id)),"six friends discovered",12500);
                    Pump(1080);
                    for(int n=0;n<count;n++){
                        var member=guests[n];
                        if(n==3||n==4){
                            foreach(string legacy in new[]{member.Id,guests[0].Id})
                                table.WithoutSixCapability(legacy,delegate{
                                    note="";
                                    Check(table.CanCards(legacy)&&!table.CanSixCards(legacy),"legacy player still supports four");
                                    table.InviteCards(member.Id,2,stake);
                                    Check(!table.CardInvitation&&note.Contains("8.5.0"),"legacy player cannot enter or expand past four");
                                });
                        }
                        if(n==count-1){
                            table.InviteCards(member.Id,2,stake);
                            Check(!table.CardInvitation&&note.Contains("满"),"sixth guest refused while full");
                            client[0].Dispose();WaitPresence(()=>lost==1,"one guest leaves");
                        }
                        table.InviteCards(member.Id,2,stake);table.Tick(owner);
                        if(n==0)table.InviteCards(guests[1].Id,2,stake);
                        WaitPresence(()=>member.Incoming!=null,"single invited seat "+n,5000);
                        Check(table.Outgoing.Id==member.Id&&member.CardUnit==stake&&guests.Count(p=>p.Incoming!=null)==1,"one pending table offer");
                        member.Answer(true);
                        WaitPresence(()=>ready==(n+1)*2,"independent connection "+n,10000);
                        table.InviteCards(member.Id,2,stake);
                        Check(!table.CardInvitation,"cannot invite one guest twice");
                        if(n==0){
                            table.InviteCards(guests[1].Id,3,stake);
                            Check(!table.CardInvitation,"cannot mix terms across one table");
                            table.InviteCards(guests[1].Id,2,50000);
                            Check(!table.CardInvitation,"cannot switch stakes across one table");
                        }
                        Check(server[n].Send("手牌"+n),"private projection");
                        WaitPresence(()=>seen[n]==1,"seat reply");
                    }
                    for(int i=1;i<count;i++)Check(server[i].Send("手牌"+i),"surviving seat");
                    WaitPresence(()=>seen.Skip(1).All(v=>v==2),"remaining links survive replacement");
                    Check(hosted==count&&lost==1&&seen[0]==1,"only the departing player disconnected");
                }finally{
                    foreach(var w in server.Concat(client))if(w!=null)w.Dispose();
                    foreach(var p in guests)if(p!=null)p.Dispose();
                }
            }
        }
        static void TableSeatCompatibility(Dispatcher ui)
        {
            using(var bench=new CardRoomBench(2,0,4)){
                var host=bench.Owner;
                host.AllowsSix=id=>false;
                Check(!host.CanResize(5)&&!host.Resize(6)&&host.Size==4&&host.Humans==4,"legacy seat blocks expansion");
                host.AllowsSix=id=>true;
                Check(host.CanResize(5)&&host.Resize(5),"modern players may expand");
                bench.Wait(()=>bench.Rooms.All(r=>r.Size==5&&r.Humans==4),"AI fifth player after resize");
                host.AllowsSix=id=>false;
                Check(!host.CanResize(6)&&host.Humans==4&&host.Connected,"expired capability keeps existing players seated");
                Check(host.Resize(4),"shrink to legacy size");
            }
            using(var host=new CardRoom(new PetState(),()=>{},true,2,0,6))
            using(var link=LanLink.TestHost()){
                host.AllowsSix=id=>false;
                host.Add(new CardWire(ui,link),PresenceCard("旧版"));
                Check(link.IsStopped&&host.Humans==1,"legacy guest rejected before wire transfer");
            }
        }
        internal static void CardNetworkTests()
        {
            var ui=Dispatcher.CurrentDispatcher;
            TableFrames(ui);
            TableCompatibility(ui);
            TableInvitations(ui);
            TableParty(ui);
            TableSeatCompatibility(ui);
            Console.WriteLine("PASS card network: secure 16 KiB Unicode, legacy isolation, consent, crossed/busy/expired offers, backup ports, chat, five guests and seat replacement");
        }
    }
}
#endif
