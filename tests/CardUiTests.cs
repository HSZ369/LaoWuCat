using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;

namespace LaoWuCat
{
    partial class Desk
    {
        internal Window TestCardWindow{get{return cardWindow;}}
        internal void CheckCardNav(int expected)
        {
            var tabs=root.Children.OfType<Button>().Where(x=>Canvas.GetTop(x)>573).OrderBy(x=>Canvas.GetLeft(x)).ToArray();
            Checks.Check(page==expected&&tabs.Select(x=>AutomationProperties.GetName(x)).SequenceEqual(
                new[]{"陪伴","衣橱","扭蛋","棋牌","消消乐","对战","图鉴","设置"}),"底栏位置与顺序");
            double right=0;
            foreach(var b in tabs){
                double left=Canvas.GetLeft(b);
                Checks.Check(left>=right&&b.Width>=54&&b.Height>=50&&b.IsEnabled&&Canvas.GetTop(b)+b.Height<=642,"底栏按钮面积与边界");
                right=left+b.Width;
            }
            Checks.Check(right<=444&&Canvas.GetLeft(tabs[3])+tabs[3].Width/2+Canvas.GetLeft(tabs[4])+tabs[4].Width/2==444,"棋牌及消消乐并排居中");
        }
        internal CardRoom TestTable{get{return table;}}
        internal void StaticTable(){cardPulse.Stop();}
        internal void CardTestView(string name)
        {
            cardWindow.UpdateLayout();
            Checks.Capture(cardFrame,"work/card-"+name,452,524);
        }
        internal void ShowCardSheet(string name){CardShow(name);}
        internal void TestTap(int id)
        {
            var face=Checks.Elements<Canvas>(cardPage).First(x=>AutomationProperties.GetName(x)==CardName(id));
            face.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left){RoutedEvent=UIElement.MouseLeftButtonDownEvent});
        }
        internal void TestLeave(){LeaveCards();cardChoice=-1;cardSheet="";CardBuild();}
    }
    partial class Checks
    {
        internal static void CardUiTests()
        {
            var old=new PetState{Total=1278,Today=400};
            long tickets=old.Tickets;
            string id=Guid.NewGuid().ToString("N");
            Check(old.CardCoins==1278&&old.RecordCards(id,-33,50)&&old.CardCoins==1245&&old.Tickets==tickets&&old.Today==400&&old.Total==1278,"历史打字转账与独立性");
            Check(!old.RecordCards(id,-33,50)&&!old.RecordCards(Guid.NewGuid().ToString("N"),-70,40)&&old.CardCoins==1245,"重复 / 超额结算");
            old.CardNet=Int64.MinValue;old.Validate();Check(old.CardCoins==0,"负余额");
            old.CardNet=Int64.MaxValue;old.Validate();Check(old.CardCoins>0&&old.CardCoins<2100000000000L,"防止异常存档溢出");
            string dir=Path.GetFullPath("work/cards-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var a=ArenaSeat(dir,false);var p=a.Panel;
            try{
                a.S.Nickname="春天的橘子和一杯甜牛奶";
                a.Save();
                long total=a.S.Total;
                Check(a.S.CardCoins==total,"起始余额");
                p.DeskTestShot("card-home");
                Click(p,"棋牌小窗");
                var w=p.TestCardWindow;
                p.StaticTable();
                Check(w.IsVisible&&w.Width<=452&&w.Height<=524&&Math.Abs(w.Left+w.Width-SystemParameters.WorkArea.Right)<1,"右下角小窗");
                Click(w,"关闭棋牌小窗");
                foreach(int page in new[]{1,2,5,3,4,6,7,0}){
                    p.Navigate(page);p.CheckCardNav(page);
                    if(page==1||page==4||page==6)p.DeskTestShot("card-nav-"+page);
                    Click(p,"棋牌");p.StaticTable();
                    Check(w==p.TestCardWindow&&w.IsVisible,"底栏唤起同一牌桌 "+page);
                    p.CheckCardNav(page);Click(w,"关闭棋牌小窗");
                }
                Click(p,"棋牌");w.WindowState=WindowState.Minimized;Click(p,"棋牌");p.StaticTable();
                Check(w==p.TestCardWindow&&w.WindowState==WindowState.Normal,"底栏恢复最小化桌面");
                Console.WriteLine("PASS eight navigation buttons, paired central games across eight views, same window and restore");
                p.CardTestView("menu");Click(w,"缩小牌桌");
                Check(w.Width<=380,"小桌");Click(w,"还原大小");
                Click(w,"明细  ›");p.CardTestView("wallet");Click(w,"知道了");
                for(int k=0;k<4;k++){
                    Click(w,CardRules.Names[k]);
                    p.CardTestView("setup"+k);
                    Click(w,"玩法说明");p.CardTestView("rules"+k);Click(w,"知道了");
                    Click(w,"10 币");
                    if(k==1)Click(w,"4 人");
                    Click(w,"和 AI 玩");p.StaticTable();
                    var t=p.TestTable;Check(t!=null&&t.Playing&&t.Humans==1,"AI 入席");
                    Click(p,"棋牌");p.StaticTable();
                    Check(t==p.TestTable&&t.Playing&&p.TestCardWindow==w,"重开按钮保留本局 "+k);
                    long pre=a.S.CardCoins;
                    a.OnKey();total++;Check(a.S.CardCoins==pre+20&&a.S.Total==total,"局中来键");
                    pre+=20;
                    long priorTickets=a.S.Tickets;
                    p.CardTestView("opening"+k);
                    bool picked=false,snap=false;
                    for(int n=0;n<200&&t.Playing;n++){
                        var v=t.View;int i=v.Turn;
                        if(!snap&&(k==0&&v.Trick.Length>0||k==1&&v.Board.Length>0||k==2&&v.Board.Length>=3||k==3&&v.Trick.Length>0)){
                            p.CardTestView("mid"+k);snap=true;
                        }
                        if(i!=0){t.TestStep();continue;}
                        var options=v.Actions;
                        if(k==0&&options.Any(o=>o.Id=="bid3")){Click(w,"3 分");continue;}
                        if(k==0&&v.Hint.Length>0&&!picked){
                            p.TestTap(v.Hint[0]);Click(w,"重选");Click(w,"提示");p.CardTestView("picked");
                            Click(w,"出牌");Check(t.View!=v,"斗地主出牌");picked=true;continue;
                        }
                        if(k==1&&options.Any(o=>o.Id=="bet1")){Click(w,"下 10");continue;}
                        if(k==2&&options.Any(o=>o.Id=="raise")&&!picked){
                            Click(w,options.First(o=>o.Id=="raise").Title);Click(w,"加 1");
                            p.CardTestView("raise");Click(w,"确认下注");Check(v!=t.View,"加注");picked=true;continue;
                        }
                        if(k==3&&v.Stage=="亮牌"){Click(w,"找牛");p.CardTestView("bull");Click(w,"亮牌");continue;}
                        if(k==3&&v.Stage=="抢庄"){Click(w,"抢庄");continue;}
                        var m=t.TestGame.Bot(i);
                        if(m.Id=="play"||m.Id=="raise")Check(t.Act(m),"可执行的决策");
                        else Click(w,options.First(x=>x.Id==m.Id).Title);
                    }
                    var end=t.View;
                    Check(end.Over&&end.Seats[0].Delta+pre-5==a.S.CardCoins&&a.S.CardFees==(k+1)*5&&a.S.CardRounds==k+1,"正确结算 "+k);
                    Check(a.S.Total==total&&priorTickets==a.S.Tickets&&a.Data.Load().CardCoins==a.S.CardCoins,"存档、键数、抽奖");
                    p.CardTestView("end"+k);Click(w,"记录  ›");p.CardTestView("record"+k);Click(w,"返回牌桌");
                    int nextButton=(t.TestGame.Button+1)%t.Size;
                    Click(w,"再来一局");Check(t.Playing&&t.TestGame.Button==nextButton,"轮转");
                    Click(w,"返回");p.CardTestView("leave");Click(w,"离开牌桌");
                    Check(a.S.CardRounds==k+1&&p.TestTable==null,"离开不结算");
                    Click(w,"返回");
                }
                a.S.Total=0;a.S.CardNet=0;a.S.CardTypingBonus=0;
                Click(w,"斗地主");Click(w,"100 币");p.CardTestView("low");
                Check(!Elements<Button>(w).First(b=>AutomationProperties.GetName(b)=="和 AI 玩").IsEnabled,"余额不足");
                Click(w,"友谊局");Click(w,"和 AI 玩");
                var free=p.TestTable;for(int i=0;i<200&&free.Playing;i++)free.TestStep();
                Check(!free.Playing&&a.S.CardRounds==4&&a.S.CardCoins==0,"友谊赛零余额");
                p.TestLeave();Click(w,"关闭棋牌小窗");Check(!w.IsVisible,"关闭");
                p.Navigate(5);p.DeskTestShot("card-arena");Click(p,"棋牌小窗");Check(w.IsVisible,"对战入口");
                Console.WriteLine("PASS compact window, all four games, balances, 20:1 new key credits, no double payments, repeated tables, free mode and snapshots");
            }finally{a.Cleanup();}
        }
        internal static void CardInviteTests()
        {
            string root=Path.GetFullPath("work/party-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            var ports=PresencePorts();
            var a=ArenaSeat(Path.Combine(root,"a"),false);var b=ArenaSeat(Path.Combine(root,"b"),true);
            var p=a.Panel;var q=b.Panel;
            try{
                p.TestLocalPort=q.TestRemotePort=ports[0];p.TestRemotePort=q.TestLocalPort=ports[1];
                a.S.LanEnabled=b.S.LanEnabled=true;a.S.RankPopups=b.S.RankPopups=false;
                p.StartSocial();q.StartSocial();q.Hide();
                var x=p.TestPresence;var y=q.TestPresence;
                AwaitDuel(()=>x.CanSixCards(y.Id)&&y.CanSixCards(x.Id),"双方识别六人德州功能",14000);
                p.OpenCards();var w=p.TestCardWindow;
                Click(w,"德州扑克");Click(w,"6 人");Click(w,"10 币");Click(w,"创建好友桌");
                p.CardTestView("friends");
                Click(w,"邀请");AwaitDuel(()=>q.TestPopups.HasInvite,"邀请弹出",8500);
                PopupShot(q.TestPopups.VisiblePopup,"card-offer");
                Check(TextOn(q.TestPopups.VisiblePopup,"德州扑克")&&TextOn(q.TestPopups.VisiblePopup,"底注 10"),"玩法和底注明示");
                Click(q.TestPopups.VisiblePopup,"同意");
                AwaitDuel(()=>q.TestTable!=null&&q.TestTable.Connected&&p.TestTable.Humans==2,"房间连接",10000);
                var t=p.TestTable;var r=q.TestTable;
                Check(!t.CanStart&&r.Me==1&&t.Size==6&&r.Size==6,"同意后六人桌要点准备");
                p.CardTestView("lobby");q.CardTestView("guest");
                Click(q.TestCardWindow,"我准备好了");AwaitDuel(()=>t.CanStart,"房主可开始");
                Click(w,"开始游戏");AwaitDuel(()=>t.Playing&&r.Playing,"两位真人四位AI进入牌桌");
                p.StaticTable();q.StaticTable();
                p.CardTestView("host-play");q.CardTestView("guest-play");
                for(int i=0;t.Playing&&i<120;i++){
                    var before=t.View;
                    if(t.View.Turn==1){
                        AwaitDuel(()=>r.View.Turn==1&&!r.Pending,"同步出牌权");
                        var m=r.View.Actions.First(o=>o.Id=="check"||o.Id=="call");
                        Click(q.TestCardWindow,m.Title);
                        AwaitDuel(()=>t.View!=before,"客户下注");
                    }else t.TestStep();
                    Pump(25);
                }
                AwaitDuel(()=>r.View.Over,"同时看到终局");
                Check(t.View.Over&&a.S.CardRounds==1&&b.S.CardRounds==1,"双方结算");
                Click(q.TestCardWindow,"准备下一局");AwaitDuel(()=>t.CanStart,"准备再来");
                Click(w,"再来一局");AwaitDuel(()=>t.Playing&&r.Playing,"开始第二局");
                long coins=a.S.CardCoins;
                q.TestLeave();
                AwaitDuel(()=>!t.Playing&&t.Humans==1,"客人退出");
                Check(a.S.CardCoins==coins&&a.S.CardRounds==1,"中断不扣币");
                Console.WriteLine("PASS UI invitation from lobby, popup, consent, ready, hidden client, four bots, remote action, restart and cancellation");
            }finally{a.Cleanup();b.Cleanup();}
        }
    }
}
