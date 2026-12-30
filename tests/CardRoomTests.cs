#if TEST
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Checks
    {
        // Use a real encrypted connection for every seat. Profiles and their
        // save callbacks are memory-only, including disconnect scenarios.
        sealed class CardRoomBench : IDisposable
        {
            internal readonly PetState[] States;
            internal readonly CardRoom[] Rooms;
            internal readonly int[] Saves;
            internal readonly CardWire[] Clients;
            internal CardRoom Owner {get{return Rooms[0];}}
            readonly string title;
            readonly long startingCoins;
            internal CardRoomBench(int kind,int unit,int size)
            {
                title=CardRules.GameName(kind)+" / "+unit;
                startingCoins=Math.Max(700000L,2L*(CardRules.Limit(kind,unit,size)+CardRules.Fee(unit)));
                Rooms=new CardRoom[size];States=new PetState[size];Saves=new int[size];Clients=new CardWire[size];
                var peers=new LanPlayer[size];
                try{
                    var ui=Dispatcher.CurrentDispatcher;
                    for(int i=0;i<size;i++){
                        int slot=i;
                        var p=peers[i]=PresenceCard("朋友"+i);
                        p.Id=Convert.ToBase64String(Enumerable.Repeat((byte)(i+1),18).ToArray());p.Total=startingCoins+slot;
                        var s=States[i]=new PetState{Nickname=p.Name,Skin=p.Skin,Total=p.Total,Today=p.Today};
                        Rooms[i]=new CardRoom(s,()=>Saves[slot]++,i==0,kind,unit,i==0?size:CardRules.Max(kind));
                    }
                    for(int i=1;i<size;i++){
                        var home=LanLink.TestHost();var guest=LanLink.TestJoin(home.Code);
                        try{
                            home.InvitedSkin=peers[i].Skin;guest.InvitedSkin=peers[0].Skin;
                            Owner.Add(new CardWire(ui,home),peers[i]);
                            Rooms[i].Add(Clients[i]=new CardWire(ui,guest),peers[0]);
                        }catch{home.Dispose();guest.Dispose();throw;}
                        Wait(()=>Rooms[i].Connected&&Owner.Humans==i+1,"connection "+i);
                    }
                    Wait(()=>Rooms.All(r=>r.Size==size&&r.Humans==size&&r.View==null),"synchronised lobby");
                    Check(Rooms.Select(r=>r.Me).Distinct().Count()==size&&Owner.Me==0&&
                        Rooms.All(r=>r.Kind==CardRules.Family(kind)&&r.GameCode==kind&&r.Unit==unit),"seat, game and unit assigned by host");
                }catch{Dispose();throw;}
            }
            internal void Pulse()
            {
                var now=DateTime.UtcNow;
                foreach(var r in Rooms)if(r!=null&&!r.Disposed)r.Pulse(now);
            }
            internal void Wait(Func<bool> condition,string stage)
            {
                var time=Stopwatch.StartNew();
                while(!condition()&&time.ElapsedMilliseconds<6500){Pulse();Pump(10);}
                if(!condition()){
                    foreach(var r in Rooms)Console.WriteLine("  seat {0} ready={1} live={2} closed={3} humans={4} {5}",
                        r.Me,r.Ready,r.Connected,r.Disposed,r.Humans,r.View==null?"lobby":r.View.Stage+" "+r.View.Turn+" "+r.View.Note);
                    throw new Exception("Table "+title+" timeout: "+stage);
                }
            }
            void ReadyTogether(bool ready)
            {
                var guests=Rooms.Skip(1).ToArray();
                int premature=0;
                var watch=guests.Select(r=>new Action(delegate{
                    if(!r.Disposed&&!r.Pending&&r.Ready!=ready)premature++;
                })).ToArray();
                try{
                    // Submit every request before pumping any acknowledgements.
                    for(int i=0;i<guests.Length;i++){
                        var r=guests[i];r.Changed+=watch[i];
                        Check(r.Ready!=ready&&r.ToggleReady()&&r.Pending&&!r.ToggleReady(),"concurrent ready lock");
                    }
                    Wait(()=>guests.Any(r=>r.Disposed)||
                         Owner.CanStart==ready&&guests.All(r=>!r.Pending&&r.Ready==ready),
                         "simultaneous ready "+ready);
                    Check(guests.All(r=>!r.Disposed)&&premature==0,
                        "concurrent ready "+ready+" closed="
                        +guests.Count(r=>r.Disposed)+" premature acknowledgements="+premature);
                }finally{for(int i=0;i<guests.Length;i++)guests[i].Changed-=watch[i];}
            }
            internal void Begin(bool checkCancel,bool simultaneous=false)
            {
                Check(!Owner.CanStart&&!Owner.Begin()&&!Rooms[1].Begin(),"unready table cannot begin");
                if(simultaneous){
                    ReadyTogether(true);
                    if(checkCancel){ReadyTogether(false);ReadyTogether(true);}
                }else foreach(var r in Rooms.Skip(1)){
                    Check(!r.Ready&&r.ToggleReady(),"remote ready");
                    Wait(()=>r.Ready,"ready ack");
                }
                Wait(()=>Owner.CanStart,"all ready");
                if(checkCancel&&!simultaneous){
                    Check(Rooms[1].ToggleReady(),"remote withdraws ready");
                    Wait(()=>!Rooms[1].Ready&&!Owner.CanStart,"withdraw ack");
                    Check(!Owner.Begin()&&Rooms[1].ToggleReady(),"fresh ready required");
                    Wait(()=>Rooms[1].Ready&&Owner.CanStart,"ready after cancellation");
                }
                Check(Owner.Begin(),"host deals");
                Wait(()=>Rooms.All(r=>r.Playing&&r.View!=null&&!r.View.Over),"deal");
                Check(!Owner.CanStart&&!Owner.Begin()&&!Rooms[1].ToggleReady(),"no midround ready or redeal");
            }
            static bool SameView(CardView actual,CardView expected)
            {
                if(actual==null||(actual.Land==null)!=(expected.Land==null)||actual.Land!=null&&
                    (actual.Land.Sky!=expected.Land.Sky||actual.Land.Earth!=expected.Land.Earth||actual.Land.Lead!=expected.Land.Lead||
                    actual.Land.Hint!=expected.Land.Hint||actual.Land.Multiplier!=expected.Land.Multiplier)||
                    actual.Over!=expected.Over||actual.Turn!=expected.Turn||
                    actual.Stage!=expected.Stage||actual.LastSeat!=expected.LastSeat||actual.Pot!=expected.Pot||
                    !actual.Board.SequenceEqual(expected.Board)||!actual.Trick.SequenceEqual(expected.Trick)||
                    !actual.Extra.SequenceEqual(expected.Extra)||actual.Second!=expected.Second||
                    !actual.Actions.Select(x=>x.Id).SequenceEqual(expected.Actions.Select(x=>x.Id))||
                    actual.Seats.Length!=expected.Seats.Length)return false;
                for(int i=0;i<expected.Seats.Length;i++){
                    var a=actual.Seats[i];var b=expected.Seats[i];
                    if(a.Count!=b.Count||a.Delta!=b.Delta||a.Bet!=b.Bet||a.Stack!=b.Stack||a.Folded!=b.Folded||
                        !a.Cards.SequenceEqual(b.Cards))return false;
                }
                return true;
            }
            void Sync()
            {
                foreach(var r in Rooms){
                    var expected=Owner.TestGame.View(r.Me);
                    Wait(()=>SameView(r.View,expected),"per-player view "+r.Me+" "+expected.Stage+" turn "+expected.Turn);
                }
            }
            internal void Play(int number,string afterAllIn=null,bool simultaneous=false)
            {
                Begin(number==1,simultaneous);
                long[] before=States.Select(s=>s.CardNet).ToArray();
                int[] wins=States.Select(s=>s.CardWins).ToArray();
                int steps=0,remote=0;
                while(!Owner.TestGame.Over){
                    Sync();
                    if(++steps>256)throw new Exception("Round did not terminate: "+title);
                    var game=Owner.TestGame;
                    var actor=Rooms.Single(r=>r.Me==game.Turn);
                    if(!actor.Hosting)remote++;
                    var action=afterAllIn==null?game.Bot(actor.Me):new CardMove(steps==1?"allin":afterAllIn);
                    if(steps==1&&afterAllIn=="call"&&Owner.Unit==CardRules.TopUnit){
                        Check(actor.View.Actions.Any(a=>a.Id=="raise"&&a.Max==4000000),"opening seat sees full raise range");
                        Check(!actor.Act(new CardMove("raise",4000001))&&!actor.Act(new CardMove("raise",long.MaxValue))&&
                            !actor.Pending,"oversized bets do not enter the send queue");
                        action=new CardMove("raise",4000000);
                    }
                    var previous=Owner.View;
                    Check(action!=null&&actor.View.Actions.Any(a=>a.Id==action.Id)&&actor.Act(action),
                        title+" legal seat action "+actor.Me+" "+(action==null?"?":action.Id));
                    Wait(()=>Owner.View!=previous,"host accepts "+action.Id+" from "+actor.Me);
                }
                Sync();
                Check(remote>0&&Rooms.All(r=>!r.Playing&&r.View.Over),"all remote seats receive result");
                if(Owner.Unit>0)Wait(()=>States.All(s=>s.CardRounds==number),"one local settlement per player");
                for(int k=0;k<3;k++){Pulse();Pump(35);}
                for(int i=0;i<Rooms.Length;i++){
                    var r=Rooms[i];var s=States[i];
                    long delta=r.Unit==0?0:r.View.Seats[r.Me].Delta;
                    Check(s.CardNet==before[i]+delta-r.Fee&&s.CardFees==number*r.Fee&&s.Total==startingCoins+i&&s.CardCoins==s.Total+s.CardNet&&
                        s.CardWins==wins[i]+(delta>0?1:0)&&s.CardRounds==(r.Unit==0?0:number)&&
                        (r.Unit==0||Saves[i]>=number),"single correct settlement, typing unchanged: "+title+" seat "+r.Me);
                }
                Console.WriteLine("PASS "+title+" round "+number+", "+Rooms.Length+" real endpoints, "+
                    steps+" moves incl. "+remote+" from guests, exact private views and balances");
            }
            public void Dispose(){foreach(var r in Rooms)if(r!=null)r.Dispose();}
        }

        static void CardRoomInterruptions()
        {
            foreach(bool hostLeaves in new[]{false,true}){
                using(var bench=new CardRoomBench(3,50,3)){
                    bench.Begin(false);
                    var owner=bench.Owner;var rooms=bench.Rooms;
                    owner.TestStep();
                    bench.Wait(()=>rooms.All(r=>r.View.Turn==owner.View.Turn),"first action before disconnect");
                    if(hostLeaves){
                        owner.Dispose();
                        bench.Wait(()=>rooms.All(r=>r.Disposed),"host departure closes guests");
                    }else{
                        bench.Clients[2].Dispose();
                        bench.Wait(()=>owner.Humans==2&&rooms.Take(2).All(r=>!r.Disposed&&!r.Playing&&r.View==null),
                            "guest departure cancels live round");
                    }
                    Check(bench.States.All(s=>s.CardNet==0&&s.CardFees==0&&s.CardRounds==0&&s.CardWins==0&&s.LastCardRound==""),
                        "unfinished table must not settle");
                }
            }
        }
        internal static void WildRooms()
        {
            for(int code=6;code<=10;code++){
                using(var bench=new CardRoomBench(code,100000,3)){
                    bench.Play(1,null,true);bench.Play(2);
                    bench.Owner.Lobby();bench.Wait(()=>bench.Rooms.All(x=>x.View==null),"lobby");
                }
                using(var bench=new CardRoomBench(code,0,3))bench.Play(1);
                Console.WriteLine("PASS three seats "+CardRules.GameName(code)+" friendly + high + rematch");
            }
        }
        internal static void CardRoomTests()
        {
            using(var team=new CardRoomBench(3,10,4)){
                team.Play(1,null,true);team.Play(2,null,true);
            }
            int[] sizes={3,2,4,4},units={10,500,1000,2000};
            for(int kind=0;kind<4;kind++){
                using(var bench=new CardRoomBench(kind,units[kind],sizes[kind])){
                    bench.Play(1);bench.Play(2);
                    bench.Owner.Lobby();
                    bench.Wait(()=>bench.Rooms.All(r=>r.View==null&&!r.Playing),"return to lobby");
                }
            }
            using(var friendly=new CardRoomBench(3,0,2))friendly.Play(1);
            using(var high=new CardRoomBench(2,5000,4)){
                high.Play(1,"fold");
                Check(high.Owner.View.Seats .Max(s=>s.Stack)>200000,"Texas winner collects more than entry limit");
                high.Play(2,"call");
                Check(high.Owner.View.Seats.Sum(s=>s.Stack)==800000,"four full entries settle consistently");
            }
            foreach(int kind in new[]{0,1,3})
                using(var top=new CardRoomBench(kind,CardRules.TopUnit,CardRules.Max(kind)))top.Play(1,null,true);
            using(var top=new CardRoomBench(2,CardRules.TopUnit,4)){
                top.Play(1,"call",true);
                var v=top.Owner.View;
                Check(v.Pot==16000000&&v.Seats.Sum(s=>s.Stack)==v.Pot&&v.Seats.Sum(s=>s.Delta)==0&&
                    top.States.Sum(s=>s.CardNet)==-200000,"four maximum entries, only four fees leave the table");
                top.Play(2,"fold",true);
                Check(top.Owner.View.Seats.Max(s=>s.Stack)>4000000,"maximum-entry winner receives the blinds");
            }
            CardRoomInterruptions();
            Console.WriteLine("PASS ready, cancellation, four full table types, rematches, friendly play and both disconnect directions");
        }
    }
}
#endif
