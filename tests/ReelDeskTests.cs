#if TEST
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace LaoWuCat
{
    internal static partial class ReelChecks
    {
        internal static void OnDesk(){Checks.ReelDeskTests();}
    }

    partial class Desk
    {
        internal void ReelPulseForTest(){CardTick(null,EventArgs.Empty);}
        internal bool ReelAnimatingForTest {get{return ReelBusy;}}
        internal void ReelCapture(string name)
        {
            cardWindow.UpdateLayout();
            Checks.Capture(cardFrame,Path.Combine("work/v850/reels",name),452,524);
        }
        internal bool ReelSettleForTest(string id,ReelBook b)
        {
            var r=b.Latest;return ArcadeSettle(id,r.Cost,r.Paid,r.Note,b.Save());
        }
    }

    partial class Checks
    {
        static Button ReelFindButton(Window window,string start)
        {
            window.UpdateLayout();
            return Elements<Button>(window).First(b=>b.IsEnabled&&AutomationProperties.GetName(b).StartsWith(start,StringComparison.Ordinal));
        }
        static Window ReelOpen(Host host)
        {
            var p=host.Panel;Click(p,"棋牌");var w=p.TestCardWindow;p.StaticTable();
            Click(w,"老虎机");Check(TextOn(w,"星港夜航"),"reel desktop entry");
            return w;
        }
        static void ReelCheckMirror(string path,PetState state)
        {
            var copy=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<PetState>(File.ReadAllText(path+".bak"));
            Check(copy.CardCoins==state.CardCoins&&copy.Play.Reels==state.Play.Reels&&copy.Play.ReelsState==state.Play.ReelsState&&
                  copy.Play.Recent[0].Id==state.Play.Recent[0].Id,"reel transaction mirrored into backup");
            var saved=new Profile(Path.GetDirectoryName(path)).Load();
            Check(saved.CardCoins==state.CardCoins&&saved.Play.Reels==state.Play.Reels&&
                  saved.Play.ReelsState==state.Play.ReelsState&&saved.Play.Recent[0].Id==state.Play.Recent[0].Id,
                  "reel saved receipt and wallet agree");
        }
        internal static void ReelDeskTests()
        {
            string old=UpdateClient.DataDirectory;
            string root=Path.GetFullPath("work/v850/reels/profile-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string path=Path.Combine(root,"home-v8.json");
            UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            Host h=null;
            try{
                h=ArenaSeat(root,false);h.S.Total=8750000;h.Save();
                var p=h.Panel;var w=ReelOpen(h);var state=h.S;
                long initial=state.CardCoins,keys=state.Total,tickets=state.Tickets;
                p.ReelCapture("desk-start");
                Click(w,"玩法说明");Check(TextOn(w,"百搭爪"),"reel paytable");p.ReelCapture("desk-rules");
                Click(w,"线路图");Check(TextOn(w,"当前启用前 20 条线"),"reel line map");
                Click(w,"免费转与结算");Check(TextOn(w,"95.07%"),"reel advertised return");
                Click(w,"返回");Click(w,"练习");Click(w,"练习转一次");
                Check(p.ReelAnimatingForTest&&state.Play.Recent.Count==0&&state.CardCoins==initial,"practice isolated");
                Click(w,"跳过动画");Click(w,"复盘");Click(w,"复盘最近第 1 局");
                Click(w,"重播本局");Click(w,"跳过动画");Click(w,"回到转轮");Click(w,"计币");
                Check(state.Play.Recent.Count==0&&state.Play.ReelsState==""&&state.CardCoins==initial,"practice replay does not spend");
                Click(w,"10 线");
                Click(w,AutomationProperties.GetName(ReelFindButton(w,"总额")));
                p.ReelCapture("desk-stakes");
                Check(Elements<Button>(w).Count(b=>AutomationProperties.GetName(b).StartsWith("总额 "))==14,"all 14 total stake buttons");
                Click(w,"总额 5,000,000币");Click(w,"转一次   ·   5,000,000 币");
                Check(TextOn(w,"当前余额")&&TextOn(w,"扣除后余额")&&TextOn(w,"3,750,000 币"),"5000000 total and after-cost balance");
                h.OnKey();initial+=20;keys++;p.ReelPulseForTest();
                Check(TextOn(w,"3,750,020 币")&&TextOn(w,"8,750,020 币"),"confirmation updates while typing");
                p.ReelCapture("desk-confirm");Check(state.CardCoins==initial&&state.Play.Recent.Count==0,"no charge on high stake confirmation");
                Click(w,"玩法说明");Click(w,"返回");
                Check(TextOn(w,"确认本次大额转动")&&state.CardCoins==initial,"rules retain confirmation without payment");
                Click(w,"取消");Click(w,"转一次   ·   5,000,000 币");
                long oldNet=state.CardNet;
                state.CardNet=PetState.MaxTotal-1;
                Click(w,"确认转一次");
                Check(state.CardNet==PetState.MaxTotal-1&&!p.ReelAnimatingForTest&&state.Play.Recent.Count==0&&state.Play.ReelsState=="","ledger capacity check before both wins and losses");
                state.CardNet=oldNet;
                Click(w,"转一次   ·   5,000,000 币");
                string badStage=path+".new";Directory.CreateDirectory(badStage);
                try{Click(w,"确认转一次");}finally{Directory.Delete(badStage);}
                Check(h.Data.Failed&&!p.ReelAnimatingForTest&&state.CardCoins==initial&&state.Play.Recent.Count==0&&state.Play.ReelsState=="","high stake save error debits nothing");
                Click(w,"转一次   ·   5,000,000 币");
                Button pay=ReelFindButton(w,"确认转一次");
                Click(w,"确认转一次");
                var first=state.Play.Recent.Single();var book=ReelBook.Load(state.Play.ReelsState);var result=book.Latest;
                Check(first.Kind==0&&first.Cost==5000000&&first.Returned==result.Paid&&result.Lines==10&&result.Stake==5000000,"stake and receipt");
                Check(state.CardCoins==initial+result.Net&&state.Play.Reels==result.Net&&state.Play.Races==0&&state.Total==keys&&
                    state.Tickets==tickets&&state.CardRounds==0&&state.CardFees==0&&state.CardWins==0&&state.CardAdjustment==0,
                    "real reel settlement, other accounts unaffected");
                ReelCheckMirror(path,state);
                pay.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check(p.ReelAnimatingForTest&&state.Play.Recent.Count==1,"detached click ignored");
                p.ShowCardSheet("wallet");p.ShowCardSheet("rules");w.UpdateLayout();
                Check(p.ReelAnimatingForTest&&TextOn(w,"跳过动画")&&!TextOn(w,"图案倍率")&&!TextOn(w,"游戏币明细"),"a live turn cannot be interrupted by sheets");
                double originalWidth=w.Width;
                Click(w,"缩小牌桌");Check(w.Width<originalWidth&&p.ReelAnimatingForTest,"small desk retains motion");
                var restore=Elements<Button>(w).First(b=>AutomationProperties.GetName(b)=="还原大小"||AutomationProperties.GetName(b)=="缩小牌桌");
                restore.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Check(Math.Abs(w.Width-originalWidth)<.1,"restore during motion");
                Click(w,"关闭棋牌小窗");Check(!w.IsVisible&&!p.ReelAnimatingForTest,"close in motion stops timer");
                w=ReelOpen(h);
                Check(!p.ReelSettleForTest(first.Id,book)&&state.Play.Recent.Count==1,"same id cannot be charged on reopen");
                pay.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check(state.CardCoins==initial+result.Net&&state.Play.Recent.Count==1,"reopen does not repeat");
                Click(w,"我的游戏币");Check(TextOn(w,"老虎机净额"),"wallet reel subtotal");
                Click(w,"老虎机与赛马明细");Check(TextOn(w,"投入 5,000,000"),"combined log");
                Click(w,"回到明细");Click(w,"知道了");
                Click(w,"复盘");Click(w,"复盘最近第 1 局");
                Click(w,"玩法说明");Click(w,"返回");
                Click(w,"我的游戏币");Click(w,"知道了");
                Check(TextOn(w,"重播本局")&&state.Play.Recent.Count==1,"rules and wallet restore replay position");
                Click(w,"重播本局");Click(w,"最小化");p.OpenCards();p.StaticTable();
                Check(w.WindowState==WindowState.Normal&&p.ReelAnimatingForTest,"restore a running replay");
                AwaitDuel(()=>!p.ReelAnimatingForTest,"normal replay completion");
                Check(state.Play.Recent.Count==1&&state.CardCoins==initial+result.Net,"replay cannot settle again");
                Click(w,"回到转轮");Click(w,"关闭棋牌小窗");
                h.Cleanup();h=null;

                string bonus=Path.Combine(root,"bonus");
                UpdateClient.DataDirectory=Path.Combine(bonus,"Updates");
                h=ArenaSeat(bonus,false);p=h.Panel;w=ReelOpen(h);state=h.S;
                path=Path.Combine(bonus,"home-v8.json");state.Total=0;state.Today=0;h.Save();
                Click(w,"转一次   ·   100 币");Check(state.Play.Recent.Count==0&&state.CardCoins==0&&!p.ReelAnimatingForTest,"no overdraft");
                var seeded=new ReelBook();var moon=seeded.Turn(100,20,ReelChecks.Seek("86031"));
                Check(moon.Added==6&&moon.Paid==0,"fixed three-moon receipt");
                state.Total=100;
                Check(p.ReelSettleForTest(Guid.NewGuid().ToString("N"),seeded)&&state.CardCoins==0,"funded test award");
                ReelCheckMirror(path,state);Click(w,"关闭棋牌小窗");h.Cleanup();h=null;
                h=new Host(bonus);p=h.Panel;state=h.S;state.AutoCheck=false;
                p.ShowActivated=false;p.ShowInTaskbar=false;p.Opacity=0;p.Navigate(0);p.Show();Pump();
                w=ReelOpen(h);p.ReelCapture("desk-bonus");
                Check(TextOn(w,"免费转剩 6 次")&&state.CardCoins==0,"zero coins retains free spins after process-equivalent reopen");
                string saved=state.Play.ReelsState;
                // A directory in place of the staging file simulates an
                // unwritable save without touching system or real profile files.
                string block=path+".new";Directory.CreateDirectory(block);
                try{Click(w,"免费转一次");}
                finally{Directory.Delete(block);}
                Check(h.Data.Failed&&!p.ReelAnimatingForTest&&state.Play.ReelsState==saved&&state.Play.Recent.Count==1&&state.CardCoins==0,
                    "failed write preserves coins and bonus");
                Check(!TextOn(w,"揭晓中")&&TextOn(w,"免费转剩 6 次"),"rollback restores bank and pending bonus");
                Click(w,"我的游戏币");Click(w,"知道了");Click(w,"玩法说明");Click(w,"返回");
                Check(TextOn(w,"免费转剩 6 次"),"wallet and rules retain bonus after rollback");
                Click(w,"免费转一次");var hit=ReelBook.Load(state.Play.ReelsState).Latest;
                Check(hit.Free&&hit.Cost==0&&hit.Left==5+hit.Added&&state.CardCoins==hit.Paid&&state.Play.Recent.Count==2&&
                    state.Play.Recent[0].Cost==0&&state.Play.Recent[0].Returned==hit.Paid,"one successful bonus transaction");
                ReelCheckMirror(path,state);
                h.OnKey();Check(state.CardCoins==hit.Paid+20&&state.Total==101,"key income independent while reels move");
                Click(w,"跳过动画");Click(w,"关闭棋牌小窗");
                h.Save();Check(h.Data.Load().CardCoins==hit.Paid+20,"typing and spin retained");
                h.Cleanup();h=null;
                string huge=Path.Combine(root,"large-receipt");UpdateClient.DataDirectory=Path.Combine(huge,"Updates");
                h=ArenaSeat(huge,false);h.S.Total=15000000;h.Save();p=h.Panel;w=ReelOpen(h);state=h.S;
                path=Path.Combine(huge,"home-v8.json");
                var large=new ReelBook();
                var baseHit=large.Turn(5000000,5,new[]{96,4,80,67,2});
                Check(p.ReelSettleForTest(Guid.NewGuid().ToString("N"),large)&&baseHit.Paid==2240000000L&&state.CardCoins==2250000000L,"large base award in real profile");
                var burst=large.Turn(5000000,5,ReelChecks.Seek("88888"));
                Check(p.ReelSettleForTest(Guid.NewGuid().ToString("N"),large)&&burst.Left==12,"5000000 total bonus activated");
                long prevBalance=state.CardCoins;
                var doubled=large.Turn(100,20,new[]{96,4,80,67,2});
                Check(p.ReelSettleForTest(Guid.NewGuid().ToString("N"),large)&&doubled.Paid==4480000000L&&state.CardCoins==prevBalance+4480000000L,"64-bit free award in real profile");
                ReelCheckMirror(path,state);Click(w,"关闭棋牌小窗");w=ReelOpen(h);
                Check(TextOn(w,"4,480,000,000")&&TextOn(w,"1,000,000"),"high amounts shown in full on free turn");
                p.ReelCapture("desk-high-bonus");Click(w,"复盘");p.ReelCapture("desk-high-list");
                Click(w,"复盘最近第 1 局");p.ReelCapture("desk-high-detail");
                Click(w,"我的游戏币");Click(w,"老虎机与赛马明细");p.ReelCapture("desk-high-wallet");
                Check(TextOn(w,"4,480,000,000"),"combined log 64-bit display");
                Console.WriteLine("PASS 14 stake options, 5000000 confirm, typing, rollback, paid and free 64-bit receipt 2240000000 / 4480000000");
                Console.WriteLine("PASS real Desk reel click path, amount confirmation, wallet, duplicate receipt, skip, close, replay, free restart, failed save rollback, backup and typing");
            }finally{
                if(h!=null)h.Cleanup();
                UpdateClient.DataDirectory=old;
            }
        }
    }
}
#endif
