using System;
using System.IO;
using System.Linq;
using System.Windows.Threading;

namespace LaoWuCat
{
    // One isolated UI, profile and discovery socket per process. These tests
    // never start Host.Start, bind a public interface or hook the keyboard.
    partial class Checks
    {
        static void CardPeerProcess(string[] args)
        {
            Console.OutputEncoding=new System.Text.UTF8Encoding(false);
            bool highest=args.Last()=="--max";
            int slot=int.Parse(args[1]),kind=int.Parse(args[2]),unit=highest?CardRules.TopUnit:5000;
            int fee=CardRules.Fee(unit);
            var ports=args.Take(args.Length-(highest?1:0)).Skip(3).Select(Int32.Parse).ToArray();
            int seats=ports.Length;
            Check(CardRules.Valid(kind,unit)&&seats>=(kind==2?CardRules.Min(kind):CardRules.Max(kind))&&
                seats<=CardRules.Max(kind)&&slot>=0&&slot<seats&&ports.Distinct().Count()==seats&&
                ports.All(port=>port>=1024&&port<=65535),"loopback args");
            var dir=Path.GetFullPath("work/test-card-peer-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var h=ArenaSeat(dir,slot!=0);var p=h.Panel;
            var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(420)};
            try{
                h.S.Total=(highest?13000000:2010000)+slot;h.S.Nickname="牌友"+(slot+1);
                h.S.LanEnabled=true;h.S.RankPopups=false;
                p.TestLocalPort=ports[slot];p.TestRemotePort=slot==0?ports[1]:ports[0];
                p.TestCardPorts=slot==0?ports.Skip(1).ToArray():new[]{ports[0]};
                h.Save();p.StartSocial();p.Hide();
                timer.Tick+=delegate{p.SocialPulse(DateTime.Now);};timer.Start();
                var lan=p.TestPresence;
                if(slot==0){
                    AwaitDuel(()=>lan.Peers.Count(x=>seats>4?lan.CanSixCards(x.Id):lan.CanCards(x.Id))==seats-1,
                        "discover table members",22000);
                    p.OpenCards();var w=p.TestCardWindow;
                    Click(w,CardRules.Names[kind]);if(kind==1)Click(w,"4 人");
                    if(kind==2)Click(w,seats+" 人");
                    Click(w,highest?"100,000 币":"5,000 币");Click(w,"创建好友桌");
                    Check(p.TestTable!=null&&p.TestTable.Size==seats,"table size selected");
                    for(int i=1;i<seats;i++){
                        var friend=lan.Peers.First(x=>x.Name=="牌友"+(i+1));
                        lan.InviteCards(friend.Id,kind,unit);
                        AwaitDuel(()=>p.TestTable.Humans==i+1&&p.TestTable.Connected,"invite "+i,14000);
                    }
                }else{
                    AwaitDuel(()=>p.TestPopups.HasInvite,"incoming table "+slot,55000);
                    Check(lan.CardKind==kind&&lan.CardUnit==unit,"correct table offer");
                    Click(p.TestPopups.VisiblePopup,"同意");
                    AwaitDuel(()=>p.TestTable!=null&&p.TestTable.Connected&&p.TestTable.Humans==seats,"join all",42000);
                }
                var t=p.TestTable;Check(t.Me==slot&&t.Unit==unit&&t.Size==seats&&t.Humans==seats,"private seat assignment");
                int actions=0;
                for(int round=1;round<=2;round++){
                    if(slot!=0)Click(p.TestCardWindow,round==1?"我准备好了":"准备下一局");
                    else {
                        AwaitDuel(()=>t.CanStart,"all ready",18000);
                        Click(p.TestCardWindow,round==1?"开始游戏":"再来一局");
                    }
                    AwaitDuel(()=>t.Playing,"game started",12000);
                    long before=h.S.CardCoins;
                    int prior=actions;
                    int[] own=t.View.Seats[slot].Cards;
                    p.CardTestView("process-"+kind+"-"+slot);
                    var clock=System.Diagnostics.Stopwatch.StartNew();
                    while(t.Playing&&clock.ElapsedMilliseconds<45000){
                        if(kind==2){
                            var live=t.View;
                            Check(live.Seats.Length==seats&&own.Length==2&&live.Seats[slot].Cards.SequenceEqual(own)&&
                                live.Seats.Where((s,i)=>i!=slot).All(s=>s.Cards.Length==0)&&
                                (live.Turn==slot||live.Actions.Count==0),"private live projection");
                        }
                        if(t.Pending||t.View.Turn!=slot){Pump(16);continue;}
                        var v=t.View;var options=v.Actions;
                        string[] order={"bid3","bid0","bet2","grab","stand","check","call","show","play","pass"};
                        var pick=order.First(id=>options.Any(o=>o.Id==id)&&!(id=="play"&&v.Hint.Length==0));
                        // One four-street showdown, then a max-stack showdown. Follow
                        // the actual turn so a random initial dealer is always valid.
                        if(kind==2&&round==2&&options.Any(o=>o.Id=="allin"))pick="allin";
                        if(pick=="play")Click(p.TestCardWindow,"提示");
                        if(pick=="show")Click(p.TestCardWindow,"找牛");
                        Click(p.TestCardWindow,options.First(o=>o.Id==pick).Title);
                        actions++;
                        AwaitDuel(()=>t.View!=v,"private remote action",5000);
                    }
                    Check(t.View!=null&&t.View.Over&&!t.Disposed,"result published");
                    long raw=t.View.Seats[slot].Delta;
                    if(kind==2){
                        var done=t.View;
                        long bet=round==1?unit:40L*unit;
                        var cards=done.Board.Concat(done.Seats.SelectMany(s=>s.Cards)).ToArray();
                        Check(t.Humans==seats&&done.Seats.Length==seats&&done.Seats.All(s=>!s.Folded&&s.Cards.Length==2&&s.Bet==bet)&&
                            done.Board.Length==5&&cards.Distinct().Count()==5+2*seats&&done.Seats[slot].Cards.SequenceEqual(own)&&
                            done.Pot==bet*seats&&done.Seats.Sum(s=>s.Delta)==0&&actions-prior==(round==1?4:1),"full table showdown");
                        int dealer=Array.FindIndex(done.Seats,s=>s.Role.StartsWith("庄",StringComparison.Ordinal));
                        Check(dealer>=0&&done.Seats.Count(s=>s.Role.StartsWith("庄",StringComparison.Ordinal))==1,"one dealer");
                        Console.WriteLine("TABLE "+round+" SLOT "+slot+" SEATS "+seats+" UNIT "+unit+" HUMANS "+t.Humans+
                            " BUTTON "+dealer+" POT "+done.Pot+" CARDS "+String.Join(",",cards)+
                            " DELTAS "+String.Join(",",done.Seats.Select(s=>s.Delta)));
                    }
                    var stored=h.Data.Load();
                    Check(stored.CardCoins==before+raw-fee&&stored.CardRounds==round&&stored.CardFees==fee*round,"net persisted");
                    Console.WriteLine("ROUND "+round+" SLOT "+slot+" RAW "+raw+" FEE "+fee+" BAL "+stored.CardCoins+" ID "+stored.LastCardRound);
                    if(slot==0)p.CardTestView("process-end-"+kind);
                    if(kind==2){
                        Click(p.TestCardWindow,"底池明细   ›");
                        if(slot==0)p.CardTestView("process-pots-"+round);
                        Click(p.TestCardWindow,"返回解析");
                        Click(p.TestCardWindow,"回看原牌桌");
                        if(slot==0)p.CardTestView("process-recap-"+round);
                        Click(p.TestCardWindow,"看牌局解析");
                        Check(h.S.CardRounds==round&&h.S.LastCardRound==stored.LastCardRound&&h.S.CardCoins==stored.CardCoins,
                              "review does not settle twice");
                    }
                }
                if(slot!=0){
                    Click(p.TestCardWindow,"准备下一局");
                    AwaitDuel(()=>p.TestTable==null||t.Disposed,"owner closes table",12000);
                }else {
                    AwaitDuel(()=>t.CanStart,"all results acknowledged",12000);
                    Pump(220);p.TestLeave();
                }
                Console.WriteLine("PASS game="+kind+" slot="+slot+" actions="+actions);
            }finally{timer.Stop();h.Cleanup();}
        }
    }
}
