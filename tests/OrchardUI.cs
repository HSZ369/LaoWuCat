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
        internal GardenGame OrchardTestGame {get{return orchardGame;}}
        internal bool OrchardMotion {get{return fruitBoard!=null&&fruitBoard.Animating;}}
        internal void OrchardSnap(){if(fruitBoard!=null)fruitBoard.Snap();}
        internal void OrchardStroke(int a,int b,bool tap=false)
        {
            var first=new Point(OrchardBoard.X(a),OrchardBoard.Y(a));
            var end=new Point(OrchardBoard.X(b),OrchardBoard.Y(b));
            if(tap){fruitBoard.Gesture(first,first);fruitBoard.Gesture(end,end);}
            else fruitBoard.Gesture(first,end);
        }
        internal void OrchardEdgeStroke(){fruitBoard.Gesture(new Point(139,53),new Point(97,50));}
        internal void OrchardKeyboard(params Key[] keys)
        {
            foreach(var k in keys)Checks.Check(fruitBoard.Handle(k),"board key "+k);
        }
        internal void OrchardStageForTest(int level,int seed)
        {
            orchardGame=GardenGame.New(level,seed);orchardDaily=false;orchardChapter=(level-1)/12;Build();
        }
        internal bool OrchardRepeatSave(){return OrchardSave();}
        internal void OrchardOfferForTest(int n){OrchardOffer(n,false);}
        internal void OrchardDailyForTest(){OrchardOffer(TrialStage,true);}
        internal void OrchardSample(string name)
        {
            Frame.UpdateLayout();Checks.Capture(Frame,"work/v850/proof/"+name,468,666);
        }
        internal void ArcadeSample(string name)
        {
            cardWindow.UpdateLayout();Checks.Capture(cardFrame,"work/v850/proof/"+name,452,524);
        }
        internal bool InvalidArcadeReceipts()
        {
            var id=Guid.NewGuid().ToString("N");long balance=s.CardCoins;
            return !ArcadeSettle(id,-50,0,"","")&&!ArcadeSettle(id,PlayBook.MaxStake+1,0,"","")&&!ArcadeSettle(id,0,PlayBook.MaxReturn+1,"","")&&
                !ArcadeSettle(id,0,-1,"","")&&!ArcadeSettle(id,100,321,"",new string('X',16385))&&
                !ArcadeSettle("invalid",100,321,"","")&&!ArcadeSettle(Guid.Empty.ToString("N"),100,321,"","")&&balance==s.CardCoins;
        }
        internal void TestArcadeItems()
        {
            for(int i=0;i<29;i++)Checks.Check(ArcadeSettle(Guid.NewGuid().ToString("N"),100,180,"第 "+(i+1)+" 局",""),"wallet activity");
        }
    }
    partial class Checks
    {
        static void OrchardSolve(Desk p)
        {
            for(int i=0;!p.OrchardTestGame.Over&&i<60;i++){
                var g=p.OrchardTestGame;int steps=g.Moves;
                var h=g.Hint();Check(h.Length==2,"hint");
                p.OrchardStroke(h[0],h[1],i%2==0);
                Check(p.OrchardMotion&&g.Moves==steps-1,"valid stroke consumes one step");
                p.OrchardSnap();
            }
        }
        static string OrchardButton(Desk p,string prefix)
        {
            return Elements<Button>(p).Select(b=>AutomationProperties.GetName(b)).First(n=>n!=null&&n.StartsWith(prefix));
        }
        static void OrchardUITests()
        {
            string dir=Path.GetFullPath("work/v850/qa/fruit-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory("work/v850/proof");
            string original=UpdateClient.DataDirectory;
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var a=ArenaSeat(dir,false);var p=a.Panel;
            try{
                a.Save();long before=a.S.CardCoins;int total=(int)a.S.Total;
                p.OrchardSample("home");
                Click(p,"消消乐");p.CheckCardNav(7);
                p.OrchardSample("map");
                Check(!Elements<Button>(p).Single(b=>AutomationProperties.GetName(b)=="第 2 关").IsEnabled,"stage lock");
                Click(p,"花园手册");p.OrchardSample("album");Click(p,"知道了");
                Click(p,"下一章");p.OrchardSample("locked");Click(p,"上一章");
                Click(p,"消消乐玩法");p.OrchardSample("howto");Click(p,"特效组合");p.OrchardSample("combos");Click(p,"道具与挑战");p.OrchardSample("tools");Click(p,"知道了");
                Click(p,"第 1 关");p.OrchardSample("offer");Click(p,"开始游戏");p.OrchardSample("tutorial");
                var g=p.OrchardTestGame;string initial=g.Save();
                Check(g.Level==1&&a.Data.Load().Play.Orchard==initial,"entry snapshot");
                p.OrchardStageForTest(1,1);g=p.OrchardTestGame;initial=g.Save();
                p.OrchardStroke(0,1);
                Check(g.Save()==initial,"bounce never charged");
                p.OrchardSnap();p.OrchardEdgeStroke();
                Check(g.Moves==g.StageInfo.Moves-1&&p.OrchardMotion,"drag over the correct shared edge");
                var first=g.Save();p.OrchardStroke(0,1);
                Check(first==g.Save()&&first==a.Data.Load().Play.Orchard,"no double move during animation");
                Pump(215);p.OrchardSample("blast");
                for(int t=0;t<90&&p.OrchardMotion;t++)Pump(60);
                Check(!p.OrchardMotion,"animation completes");
                p.OrchardSample("board");
                Click(p,"暂停游戏");p.OrchardSample("pause");Click(p,"回到地图");
                p.OrchardSample("resumemap");
                Click(p,OrchardButton(p,"每日挑战  ·"));Click(p,"开始游戏");var daily=p.OrchardTestGame.Save();
                Check(daily!=first&&a.S.Play.Orchard==first&&a.S.Play.DailyBoard==daily,"separate daily");
                Click(p,"回到地图");Click(p,"第 1 关");Click(p,"继续游戏");
                Check(first==p.OrchardTestGame.Save(),"resume");
                g=p.OrchardTestGame;int moves=g.Moves;
                Click(p,"小铲");p.OrchardStroke(0,0);p.OrchardSnap();
                Check(g.Tools[0]==0&&moves==g.Moves,"shovel");
                if(!g.Over){
                    Click(p,"重排");Click(p,"使用重排");p.OrchardSnap();
                    Check(g.Tools[1]==0&&moves==g.Moves,"shuffle");
                }
                if(!g.Over){
                    Click(p,"十字");p.OrchardStroke(18,18);p.OrchardSnap();
                    Check(g.Tools[2]==0&&moves==g.Moves,"cross");
                }
                p.OrchardStageForTest(1,1);
                OrchardSolve(p);Pump(35);
                Check(p.OrchardTestGame.Won&&a.S.Play.Stars[0]==3&&a.Data.Load().Play.Available==2,"3-star solution unlocks next");
                p.OrchardSample("win");Click(p,OrchardButton(p,"下一关   ·"));p.OrchardSample("dew");
                g=p.OrchardTestGame;var beforeFail=g.Save();
                var stage=Path.Combine(dir,"home-v8.json.new");Directory.CreateDirectory(stage);
                try{
                    var hint=g.Hint();p.OrchardStroke(hint[0],hint[1]);
                    Check(p.OrchardTestGame.Save()==beforeFail&&a.S.Play.Orchard==beforeFail&&a.Data.Load().Play.Orchard==beforeFail,"failed save undoes move");
                }finally{Directory.Delete(stage);}
                a.Save();
                p.Navigate(0);p.Navigate(7);Click(p,"第 2 关");Click(p,"继续游戏");
                Check(p.OrchardTestGame.Save()==beforeFail,"close tab restores progress");
                Check(a.S.CardCoins==before&&a.S.Total==total,"no charge or key inflation");
                for(int level=1;level<=72;level++){
                    p.OrchardStageForTest(level,17);Pump(5);
                    if(level==12||level==28||level==44||level==62||level==72)p.OrchardSample("stage-"+level);
                }
                p.Navigate(0);Click(p,"棋牌");p.StaticTable();var w=p.TestCardWindow;
                p.ArcadeSample("menu");Click(w,"老虎机");p.ArcadeSample("reels");
                Check(p.InvalidArcadeReceipts(),"reject malformed arcade receipts");
                p.TestArcadeItems();Check(a.S.Play.Recent.Count==24&&a.S.CardCoins==before+29*80&&a.S.Play.Reels==29*80,"bounded local ledger");
                Click(w,"我的游戏币");p.ArcadeSample("wallet");Click(w,"老虎机与赛马明细");p.ArcadeSample("transactions");
                for(int j=0;j<4;j++)Click(w,"下一页记录");
                Check(TextOn(w,"5 / 5"),"last receipt page");
                Click(w,"回到明细");Click(w,"知道了");Click(w,"返回");
                Click(w,"赛马");p.ArcadeSample("derby");Click(w,"玩法说明");p.ArcadeSample("derby-rules");Click(w,"返回");Click(w,"返回");
                Click(w,"关闭棋牌小窗");
                string stable=a.Data.Load().Play.Orchard;
                a.Cleanup();a=DerbyHost(dir,true);p=a.Panel;
                Check(a.S.Play.Stars[0]==3&&a.S.Play.Orchard==stable&&a.S.Play.DailyBoard==daily&&a.S.Play.Recent.Count==24,"restart restores all three games");
                Click(p,"消消乐");Click(p,"第 2 关");Click(p,"继续游戏");
                Check(p.OrchardTestGame.Save()==beforeFail,"restarted play matches");
                long coins=a.S.CardCoins,keys=a.S.Total;
                Click(p,"回到地图");
                for(int i=1;i<71;i++)a.S.Play.Stars[i]=1;
                p.Navigate(0);p.Navigate(7);
                Check(!a.S.Play.UnlockedEndless,"71/72 remains locked");
                Click(p,"无限模式");p.OrchardSample("endless-locked");Check(TextOn(p,"已通过 71 / 72 关"),"unlock tip progress");Click(p,"知道了");
                a.S.Play.Stars[71]=1;
                a.Save();p.Navigate(0);p.Navigate(7);
                Check(a.Data.Load().Play.UnlockedEndless,"one star is enough");
                Click(p,"无限模式");p.OrchardSample("endless-start");Click(p,"开始本轮");
                g=p.OrchardTestGame;
                Check(g.Endless&&g.Wave==1&&!g.Over&&g.Moves==0&&TextOn(p,"∞"),"endless wave 1");
                var hh=g.Hint();p.OrchardStroke(hh[0],hh[1]);p.OrchardSnap();
                Check(g.Score>0&&!g.Over&&g.Moves==0,"endless move is free");p.OrchardSample("endless");
                var snapshot=g.Save();
                Check(a.Data.Load().Play.EndlessBoard==snapshot,"separate endless checkpoint");
                Click(p,"暂停游戏");p.OrchardSample("endless-pause");Click(p,"回到地图");
                a.Cleanup();a=DerbyHost(dir,true);p=a.Panel;
                Click(p,"消消乐");Click(p,"无限模式");Click(p,"继续本轮");
                g=p.OrchardTestGame;
                Check(g.Save()==snapshot&&a.S.Play.EndlessScore==0,"after restart resume unbanked score");
                Directory.CreateDirectory(stage);
                try{
                    hh=g.Hint();p.OrchardStroke(hh[0],hh[1]);
                    Check(p.OrchardTestGame.Save()==snapshot&&a.Data.Load().Play.EndlessBoard==snapshot,"endless failed write rolls back");
                }finally{Directory.Delete(stage);}
                g=p.OrchardTestGame;
                for(int j=0;!g.Over&&j<350;j++){
                    hh=g.Hint();Check(hh.Length==2,"endless legal hint");
                    p.OrchardStroke(hh[0],hh[1],j%2==0);p.OrchardSnap();
                }
                Check(g.Won&&g.Stars==0&&a.S.Play.EndlessDone==1&&a.S.Play.EndlessBoard==""&&a.S.Play.EndlessChain>=g.BestChain,"unlimited round completes");
                Check(!p.OrchardRepeatSave()&&a.S.Play.EndlessScore==g.Score&&a.Data.Load().Play.EndlessScore==g.Score,"one-time wave score");
                p.OrchardSample("endless-result");
                Click(p,OrchardButton(p,"下一轮   ·"));
                var second=p.OrchardTestGame;
                Check(second.Wave==2&&second.Score==0&&second.Tools.Sum()==3&&second.Id!=g.Id,"fresh goals and tools");
                Click(p,"暂停游戏");Click(p,"更换本轮");Click(p,"确认更换");
                Check(p.OrchardTestGame.Id!=second.Id&&p.OrchardTestGame.Wave==2&&a.S.Play.EndlessScore==g.Score,"reroll current only");
                var latest=a.Data.Load();
                Check(latest.Play.Orchard==beforeFail&&latest.Play.DailyBoard==daily&&latest.Play.Stars.Sum()==74&&coins==latest.CardCoins&&keys==latest.Total,"separate story, daily and wallet");
                Console.WriteLine("PASS endless unlock gate, resume, rollback, free steps, victory, repeat prevention, isolated progress and new wave");
                Console.WriteLine("PASS integrated 8.5.0 UI, 72 boards, edge drag, invalid swap, animation guard, progression, restart, daily, rollback, 24-record ledger, wallet reconciliation");
            }finally{a.Cleanup();UpdateClient.DataDirectory=original;}
        }
    }
}
