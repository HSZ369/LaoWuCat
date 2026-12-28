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
            bool highest=args.Last()=="--max";
            int slot=int.Parse(args[1]),kind=int.Parse(args[2]),unit=highest?CardRules.TopUnit:5000;
            int fee=CardRules.Fee(unit);
            var ports=args.Take(args.Length-(highest?1:0)).Skip(3).Select(Int32.Parse).ToArray();
            int seats=CardRules.Max(kind);
            Check(ports.Length==seats&&slot>=0&&slot<seats,"loopback args");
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
                    AwaitDuel(()=>lan.Peers.Count(x=>lan.CanCards(x.Id))==seats-1,"discover table members",22000);
                    p.OpenCards();var w=p.TestCardWindow;
                    Click(w,CardRules.Names[kind]);if(kind==1)Click(w,"4 人");
                    Click(w,highest?"100,000 币":"5,000 币");Click(w,"创建好友桌");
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
                var t=p.TestTable;Check(t.Me==slot&&t.Unit==unit,"private seat assignment");
                int actions=0;
                for(int round=1;round<=2;round++){
                    if(slot!=0)Click(p.TestCardWindow,round==1?"我准备好了":"准备下一局");
                    else {
                        AwaitDuel(()=>t.CanStart,"all ready",18000);
                        Click(p.TestCardWindow,round==1?"开始游戏":"再来一局");
                    }
                    AwaitDuel(()=>t.Playing,"game started",12000);
                    long before=h.S.CardCoins;
                    p.CardTestView("process-"+kind+"-"+slot);
                    var clock=System.Diagnostics.Stopwatch.StartNew();
                    while(t.Playing&&clock.ElapsedMilliseconds<45000){
                        if(t.Pending||t.View.Turn!=slot){Pump(16);continue;}
                        var v=t.View;var options=v.Actions;
                        string[] order={"bid3","bid0","bet2","grab","stand","check","call","show","play","pass"};
                        var pick=order.First(id=>options.Any(o=>o.Id==id)&&!(id=="play"&&v.Hint.Length==0));
                        if(pick=="play")Click(p.TestCardWindow,"提示");
                        if(pick=="show")Click(p.TestCardWindow,"找牛");
                        Click(p.TestCardWindow,options.First(o=>o.Id==pick).Title);
                        actions++;
                        AwaitDuel(()=>t.View!=v,"private remote action",5000);
                    }
                    Check(t.View!=null&&t.View.Over&&!t.Disposed,"result published");
                    long raw=t.View.Seats[slot].Delta;
                    var stored=h.Data.Load();
                    Check(stored.CardCoins==before+raw-fee&&stored.CardRounds==round&&stored.CardFees==fee*round,"net persisted");
                    Console.WriteLine("ROUND "+round+" SLOT "+slot+" RAW "+raw+" FEE "+fee+" BAL "+stored.CardCoins+" ID "+stored.LastCardRound);
                    if(slot==0)p.CardTestView("process-end-"+kind);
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
