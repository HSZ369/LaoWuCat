#if TEST
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Threading;

namespace LaoWuCat
{
    // Four real dispatchers and processes. Never start Host, subscribe to input,
    // resolve a LAN interface or access an installed profile in this fixture.
    internal static class MahjongNetworkTests
    {
        static void Check(bool ok,string message)
        {
            if(!ok)throw new InvalidOperationException("Mahjong network: "+message);
        }
        internal static void Run(string[] args)
        {
            Console.OutputEncoding=new UTF8Encoding(false);
            Check(args.Length==6||args.Length==8,"mj-peer seat kind unit port0 port1 [port2 port3]");
            int slot=Int32.Parse(args[1]),kind=Int32.Parse(args[2]),unit=Int32.Parse(args[3]);
            int[] ports=args.Skip(4).Select(Int32.Parse).ToArray();
            Check(args[0]=="mj-peer"&&CardRules.IsMahjong(kind)&&CardRules.Valid(kind,unit)&&
                slot>=0&&slot<ports.Length&&ports.Distinct().Count()==ports.Length&&
                ports.All(p=>p>=1024&&p<=65535),"arguments");
            var test=new Peer(slot,kind,unit,ports.Length);
            using(var lan=new LanPresence(Dispatcher.CurrentDispatcher,ports[slot],slot==0?ports.Skip(1).ToArray():new[]{ports[0]}))
                test.Execute(lan,ports[slot]);
        }

        sealed class Peer
        {
            readonly int slot,kind,unit,humans;
            readonly Dispatcher ui=Dispatcher.CurrentDispatcher;
            readonly JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=16384,RecursionLimit=12};
            readonly Profile profile;
            readonly PetState state;
            readonly long initial;
            readonly Stopwatch time=Stopwatch.StartNew();
            readonly List<string> seals=new List<string>();
            readonly List<string> ids=new List<string>();
            long pulse,nextMove;
            int connections,saves,totalMoves,totalBots,packets,wins,proofs;
            int chatEvents;
            long lastChat=-1000;
            string status="",path;
            LanPresence lan;
            CardRoom room;

            internal Peer(int slot,int kind,int unit,int humans)
            {
                this.slot=slot;this.kind=kind;this.unit=unit;this.humans=humans;
                path="seat-"+slot+"-"+Guid.NewGuid().ToString("N");
                profile=new Profile(Path.GetFullPath(path));
                state=new PetState{Total=20000000+slot,Nickname=Name(slot),RankPopups=false};
                state.Validate();initial=state.CardCoins;
                Check(initial==state.Total&&profile.Save(state),"initial synthetic profile");
            }
            static string Name(int i){return "牌友"+(i+1);}
            void Report(object o){Console.WriteLine(json.Serialize(o));}
            void Pump()
            {
                // Service both the production UDP dispatcher and the room's
                // heartbeats while keeping each seat on its own UI thread.
                if(time.ElapsedMilliseconds>=pulse){
                    pulse=time.ElapsedMilliseconds+310;
                    lan.Tick(Leaderboard.Local(state,lan.Id,BattleRules.Base,slot==0||connections>0,DateTime.Now));
                    if(room!=null)room.Pulse(DateTime.UtcNow);
                }
                var frame=new DispatcherFrame();
                ui.BeginInvoke(DispatcherPriority.Background,new Action(()=>frame.Continue=false));
                Dispatcher.PushFrame(frame);Thread.Sleep(4);
            }
            void Wait(Func<bool> ready,string target,int ms=15000)
            {
                long deadline=time.ElapsedMilliseconds+ms;
                while(!ready()){
                    if(time.ElapsedMilliseconds>deadline||room.Disposed&&!ready())
                        throw new Exception(target+" slot="+slot+" status="+status+" room="+room.Status+" step="+room.TileStep);
                    Pump();
                }
            }
            void Matched(LanLink link,bool host,LanPlayer friend,int g,int u)
            {
                Check(IPAddress.IsLoopback(link.TestEndpoint.Address)&&host==(slot==0)&&kind==g&&unit==u&&
                    friend.Name==Name(host?connections+1:0)&&lan.CanMahjong(friend.Id),"loopback match, peer and offer terms");
                var wire=new CardWire(ui,link);
                if(!host)wire.Received+=Inspect;
                connections++;
                room.Add(wire,friend);
            }
            void Inspect(string text)
            {
                if(text.StartsWith("CT1|",StringComparison.Ordinal))return;
                var p=json.Deserialize<CardPacket>(text);
                if(p.Type=="alive")return;
                Check(p.Type=="table"&&p.Kind==kind&&p.Unit==unit&&p.Me==slot&&p.Size==4,"table routing");
                if(p.View==null){Check(String.IsNullOrEmpty(p.Replay),"no lobby replay");return;}
                Check(p.Seal!=null&&p.Seal.Length==44&&p.View.Over==!String.IsNullOrEmpty(p.Replay),
                    "wall only revealed at settlement");
                int which=ids.IndexOf(p.Round);
                if(which<0){
                    Check(p.Ply==0&&!p.View.Over&&!seals.Contains(p.Seal),"fresh round commitment");
                    ids.Add(p.Round);seals.Add(p.Seal);
                }else Check(p.Seal==seals[which],"stable commitment");
                if(p.View.Over)proofs++;
                packets++;
            }
            void Connect(int port)
            {
                lan.Notice+=text=>status=text;
                lan.CardMatched+=Matched;
                Pump();
                Check(lan.TestBoundPort==port&&lan.LocalEndpoint.StartsWith("127.0.0.1",StringComparison.Ordinal),"loopback discovery");
                if(slot==0){
                    Wait(()=>lan.Peers.Length==humans-1&&lan.Peers.All(x=>lan.CanMahjong(x.Id)&&lan.CanTableChat(x.Id)),"discover all players",23000);
                    for(int i=1;i<humans;i++){
                        var member=lan.Peers.Single(p=>p.Name==Name(i));
                        Check(room.CanInvite&&!lan.CardInvitation,"can invite");
                        lan.InviteCards(member.Id,kind,unit);
                        Check(lan.CardInvitation&&lan.Outgoing.Id==member.Id,"directed invitation");
                        Wait(()=>room.Humans==i+1&&room.Connected,"join "+i);
                    }
                }else{
                    Wait(()=>lan.Incoming!=null&&lan.CanTableChat(lan.Incoming.Id),"incoming invitation",55000);
                    Check(lan.Incoming.Name==Name(0)&&lan.CardKind==kind&&lan.CardUnit==unit&&
                        lan.CanMahjong(lan.Incoming.Id)&&connections==0,"wait for consent");
                    lan.Answer(true);
                    Wait(()=>room.Connected&&room.Humans==humans,"complete roster",42000);
                }
                Check(connections==(slot==0?humans-1:1)&&room.Me==slot&&room.Size==4&&room.TilesGame&&
                    room.People.Count(p=>p.AI)==4-humans&&room.People.Take(humans).Select(x=>x.Name)
                    .SequenceEqual(Enumerable.Range(0,humans).Select(Name)),"independent seat or AI assignment");
                Report(new{Event="JOIN",Slot=slot,Pid=Process.GetCurrentProcess().Id,Port=port,Kind=kind,
                    Unit=unit,Humans=humans,Connections=connections,Initial=initial,Profile=path});
            }
            static string Greeting(int n,int i){return Name(i)+"，第"+n+"局见！ | \U0001F3B4";}
            void Exchange(int n)
            {
                int start=humans*(n-1);
                Wait(()=>room.CanChat&&room.ChatHistory.Length>=start+slot&&time.ElapsedMilliseconds-lastChat>900,
                    "chat ready "+n,13000);
                string error;
                Check(room.ChatHistory.Length==start+slot,"one echo per sender");
                Check(room.SendChat(Greeting(n,slot),out error),"send chat "+error);
                lastChat=time.ElapsedMilliseconds;
                if(slot>0)Check(room.ChatHistory.Length==start+slot,"guest awaits server echo");
                Wait(()=>room.ChatHistory.Length==start+humans,"everyone receives each line",10000);
                var lines=room.ChatHistory;
                for(int i=0;i<humans;i++){
                    var line=lines[start+i];
                    Check(line.Seat==i&&line.Name==Name(i)&&line.Number==start+i+1&&line.Text==Greeting(n,i),"chat identity and order");
                }
                Check(chatEvents==lines.Length,"no duplicate echo");
            }
            void StartRound()
            {
                var old=room.Review;
                var first=old==null?null:old[0];
                if(slot==0){
                    Wait(()=>room.CanStart,"guests prepared",26000);
                    Check(room.Humans==humans&&room.Begin(),"begin "+room.Status);
                }else{
                    Check(!room.Ready&&!room.Pending&&room.ToggleReady(),"explicit ready");
                    Wait(()=>room.Playing||room.Review!=null&&room.Review[0]!=first,"deal",26000);
                }
                Check(room.Humans==humans&&!room.CanStart&&!room.CanInvite,"same table");
            }
            static CardMove Choose(CardView v)
            {
                // Make every decision exclusively from this player's projection.
                foreach(string id in new[]{"hu","show","take","kong","bu","peng","chi","discard","pass"}){
                    var a=v.Actions.FirstOrDefault(x=>x.Id.StartsWith(id,StringComparison.Ordinal));
                    if(a==null)continue;
                    if(id!="discard")return new CardMove(a.Id);
                    int f=v.Mahjong.Advice;
                    Check(f>=a.Min&&f<=a.Max&&v.Seats[v.Turn].Cards.Contains(f),"legal discard hint");
                    return new CardMove("discard",f);
                }
                throw new Exception("No legal visible decision in "+v.Stage);
            }
            void PlayOut()
            {
                long deadline=time.ElapsedMilliseconds+80000;
                while(room.Playing){
                    Check(!room.Disposed&&room.Humans==humans&&room.Review==null&&time.ElapsedMilliseconds<deadline,"running game");
                    int turn=room.View.Turn;
                    bool ai=slot==0&&room.People[turn].AI;
                    if(!room.Pending&&(ai||turn==slot)&&time.ElapsedMilliseconds>=nextMove){
                        // Advance only the AI clock. Human actions still cross CardWire.
                        int before=room.TileStep;
                        if(ai){room.TestStep();totalBots++;}
                        else{Check(room.Act(Choose(room.View)),"submit visible action");totalMoves++;}
                        Wait(()=>room.TileStep>before||!room.Playing,"action receipt");
                    }else Pump();
                }
                Check(room.Connected&&room.Review!=null&&room.View.Over,"termination "+room.Status);
            }
            string Common(CardView v)
            {
                // Use ordered arrays. Reflection member order on DTOs can vary
                // between CLR invocations even when their data is identical.
                var m=v.Mahjong;
                return json.Serialize(new object[]{v.Stage,v.Turn,v.LastSeat,v.Over,m.Phase,m.Dealer,m.NextDealer,
                    m.Left,m.Rivers,m.Focus,m.Openings,m.Reveal,m.Locked,m.Winners,m.Birds,m.Hits,m.Details,m.Lines,
                    v.Seats.Select(s=>s.Count).ToArray(),
                    m.Melds.Select(list=>list.Select(z=>new object[]{z.From,z.Kind}).ToArray()).ToArray(),
                    v.Over?v.Seats.Select(s=>new object[]{s.Cards,s.Delta}).ToArray():null});
            }
            string Replay(int priorDealer)
            {
                var frames=room.Review;
                Check(frames.Count>1&&frames.Count==room.TileStep+1&&frames.Count<=361,"complete journal");
                var first=frames[0].Mahjong;
                Check(first.Red==(kind==5)&&first.Left==(kind==5?59:55)&&
                    (priorDealer<0||first.Dealer==priorDealer),"mode, wall and next dealer");
                var publicState=new StringBuilder();
                for(int i=0;i<frames.Count;i++){
                    var v=frames[i];var m=v.Mahjong;
                    Check(v.Over==(i==frames.Count-1)&&m.Dealer==first.Dealer&&m.Red==first.Red&&
                        (v.Turn==slot)==(v.Actions.Count>0)&&v.Seats[slot].Cards.Length==v.Seats[slot].Count,"viewer-specific replay");
                    for(int j=0;j<4;j++){
                        var seat=v.Seats[j];
                        bool hidden=!v.Over&&j!=slot;
                        Check(seat.Cards.Length==(hidden?0:seat.Count)&&(!hidden||seat.Delta==0),"concealed hand");
                        foreach(var meld in m.Melds[j])if(hidden&&meld.Concealed)
                            Check(meld.Tile==-1&&meld.Tiles.All(x=>x==-1),"hidden kong");
                    }
                    // Compare the common projection, never another player's live hand.
                    publicState.AppendLine(Common(v));
                }
                Check(Common(frames[frames.Count-1])==Common(room.View),"review ends on receipt");
                using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(publicState.ToString())));
            }
            PetState Reopen()
            {
                var copy=new Profile(profile.DirectoryPath).Load();
                Check(copy.Nickname==Name(slot)&&copy.CardCoins==state.CardCoins&&copy.CardNet==state.CardNet&&
                    copy.CardRounds==state.CardRounds&&copy.CardWins==state.CardWins&&copy.CardFees==state.CardFees&&
                    copy.LastCardRound==state.LastCardRound&&copy.Total==initial,"fresh disk load");
                return copy;
            }
            void Rounds()
            {
                int dealer=-1;
                for(int n=1;n<=2;n++){
                    long before=state.CardCoins;
                    string last=state.LastCardRound;
                    int moves=totalMoves,bots=totalBots;
                    Wait(()=>time.ElapsedMilliseconds-lastChat>900,"chat interval");
                    StartRound();Exchange(n);PlayOut();
                    long raw=room.View.Seats[slot].Delta,net=unit==0?0:raw-unit/2;
                    if(unit!=0&&raw>0)wins++;
                    var d=room.View.Seats.Select(s=>s.Delta).ToArray();
                    long cap=40L*CardRules.Base(unit);
                    Check(d.Sum()==0&&d.All(x=>x>=-cap&&x<=cap),"bounded zero-sum scores");
                    Check(state.CardCoins==before+net&&state.CardRounds==(unit==0?0:n)&&saves==state.CardRounds&&
                        state.CardWins==wins&&state.CardFees==n*(unit/2)&&state.CardNet==state.CardCoins-initial,"net ledger");
                    var reopened=Reopen();
                    if(unit==0)Check(String.IsNullOrEmpty(state.LastCardRound)&&before==initial,"practice has no cost or receipt");
                    else Check(state.LastCardRound!=last&&(slot==0||state.LastCardRound==ids[n-1])&&
                        !reopened.RecordCards(state.LastCardRound,raw,cap,unit/2),"matching receipt, duplicate blocked");
                    string first=Replay(dealer);
                    Check(Replay(dealer)==first&&Reopen().CardCoins==before+net&&saves==state.CardRounds,"read-only review");
                    var m=room.View.Mahjong;dealer=m.NextDealer;
                    Report(new{Event="ROUND",Round=n,Slot=slot,ID=state.LastCardRound,Dealer=m.Dealer,Next=dealer,
                        Frames=room.Review.Count,Public=first,Deltas=d,Net=net,Fee=unit/2,Before=before,After=state.CardCoins,
                        Moves=totalMoves-moves,Bots=totalBots-bots,Wins=wins,Chat=room.ChatHistory.Length});
                }
            }
            void Interrupt()
            {
                // After a second re-ready, lose a real connection before the first
                // move. On a guest drop the other guests acknowledge the reset.
                long balance=state.CardCoins;
                string id=state.LastCardRound;
                int count=saves;
                StartRound();
                Check(room.Playing&&room.TileStep==0&&room.Review==null,"unsettled third deal");
                int leaver=kind==4?humans-1:0;
                if(slot==leaver){
                    long at=time.ElapsedMilliseconds+550;
                    while(time.ElapsedMilliseconds<at)Pump();
                    room.Dispose();
                }else if(leaver==0){
                    Wait(()=>room.Disposed,"host disconnect");
                    Check(room.Status.Contains("未结算"),"lost host without settlement");
                }else{
                    Wait(()=>room.View==null&&room.Humans==humans-1,"guest disconnect");
                    Wait(()=>room.ChatHistory.Length==0,"clear chat on membership change");
                    Check(room.Status.Contains("作废")&&!room.Playing&&room.Review==null,"reset notice");
                    if(slot==0){
                        Wait(()=>room.CanStart,"reset acknowledged");
                        Check(room.Humans==humans-1,"surviving guests");
                        room.Dispose();
                    }else{
                        Check(!room.Ready&&room.ToggleReady(),"ready after reset");
                        Wait(()=>room.Disposed,"owner exits");
                    }
                }
                Check(room.Review==null&&room.ChatHistory.Length==0&&saves==count&&Reopen().CardCoins==balance&&state.LastCardRound==id,"no disconnect charge");
                Check(slot==0||ids.Count==3&&proofs>=2&&packets>=5,"two proofs and one unsealed deal");
                Report(new{Event="PASS",Slot=slot,Leaver=leaver,After=balance,Saves=saves,Packets=packets,Proofs=proofs});
            }
            internal void Execute(LanPresence service,int port)
            {
                lan=service;
                using(room=new CardRoom(state,delegate{Check(profile.Save(state),"save");saves++;},slot==0,kind,unit,4)){
                    room.AllowsMahjong=lan.CanMahjong;
                    room.AllowsTableChat=lan.CanTableChat;
                    room.ChatReceived+=line=>{if(line!=null)chatEvents++;};
                    // Real production receivers rate-limit to 90 packets per two
                    // seconds. Pace consecutive decisions below that threshold.
                    room.Changed+=()=>{nextMove=time.ElapsedMilliseconds+31;};
                    Connect(port);Rounds();Interrupt();
                }
            }
        }
    }
}
#endif
