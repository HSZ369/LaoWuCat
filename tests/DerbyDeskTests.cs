using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Desk
    {
        internal bool DerbyInMotion{get{return DerbyBusy&&derbyTimer!=null&&derbyTimer.IsEnabled;}}
        internal bool DerbyDebitPreview(long value){
            CardTick(null,EventArgs.Empty);
            return derbyAfter!=null&&derbyAfter.Text==F(value)+" 币";
        }
        internal bool DerbyShowingResult{get{return derbyView==DerbyView.Results&&!DerbyBusy&&derbyTimer==null;}}
        internal bool DerbyRejectDuplicate(string id)
        {
            return !ArcadeSettle(id,100,10000,"重复事务",ArcadeData);
        }
        internal void DerbyShot(string name)
        {
            cardWindow.UpdateLayout();
            Checks.Capture(cardFrame,"work/v850/derby/"+name,452,524);
        }
    }

    partial class Checks
    {
        // The new desk intentionally reopens its own disk state, rather than
        // resetting coins and key counters like the initial test fixture.
        internal static Host DerbyHost(string root,bool reopen)
        {
            if(!reopen)return ArenaSeat(root,false);
            var h=new Host(root);
            h.Pet.Opacity=0;
            var p=h.Panel;
            p.ShowActivated=false;p.ShowInTaskbar=false;p.Opacity=0;
            p.Navigate(0);p.Show();Pump();
            return h;
        }
    }

    internal static partial class DerbyChecks
    {
        static void SelectHorse(Window w,int lane)
        {
            string prefix=lane+" 号";
            w.UpdateLayout();
            string label=Checks.Elements<Button>(w).Select(AutomationProperties.GetName)
                .Single(t=>t!=null&&t.StartsWith(prefix,StringComparison.Ordinal));
            Checks.Click(w,label);
        }
        static void VerifyMirrors(string root,PetState expected)
        {
            string file=Path.Combine(root,"home-v8.json");
            Assert(File.Exists(file)&&File.Exists(file+".bak"),"primary and backup exist");
            foreach(string path in new[]{file,file+".bak"}){
                var copy=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<PetState>(File.ReadAllText(path));
                copy.Validate();
                Assert(copy.CardCoins==expected.CardCoins&&copy.Total==expected.Total&&copy.Play.Races==expected.Play.Races&&
                    copy.Play.RacesState==expected.Play.RacesState&&copy.Play.Recent[0].Id==expected.Play.Recent[0].Id&&
                    copy.Play.Recent.Count==expected.Play.Recent.Count,"primary and recovery carry the exact same settlement");
            }
        }
        internal static void OnDesk()
        {
            string root=Path.GetFullPath("work/v850/derby/profile-"+Guid.NewGuid().ToString("N"));
            string old=UpdateClient.DataDirectory;
            Directory.CreateDirectory(root);UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            Host host=null;
            try{
                host=Checks.DerbyHost(root,false);
                var s=host.S;var p=host.Panel;
                s.Total=9300000;
                host.Save();long balance=s.CardCoins,keys=s.Total,tickets=s.Tickets;
                Checks.Click(p,"棋牌");
                var w=p.TestCardWindow;p.StaticTable();
                Checks.Click(w,"赛马");p.DerbyShot("actual-entry");
                Checks.Click(w,"玩法说明");Checks.Click(w,"返回");
                Checks.Click(w,"赛前分析");Checks.Click(w,"回到赛场");
                Checks.Click(w,"赛果记录");Checks.Click(w,"回到赛场");
                Checks.Click(w,"免费开跑");
                Assert(p.DerbyInMotion&&s.Play.Recent.Count==1&&s.Play.Recent[0].Kind==1&&
                    s.Play.Recent[0].Cost==0&&s.Play.Recent[0].Returned==0&&s.CardCoins==balance,"free race");
                VerifyMirrors(root,s);
                Checks.Click(w,"2 倍速");Checks.Click(w,"恢复原速");Checks.Click(w,"跳过动画");
                Assert(p.DerbyShowingResult&&s.CardCoins==balance,"practice result");
                Checks.Click(w,"再选一场");Checks.Click(w,"双马");SelectHorse(w,2);SelectHorse(w,6);
                Checks.Click(w,"100000 币");Checks.Click(w,"大额 ›");
                foreach(int high in new[]{200000,500000,1000000,2000000,5000000})Checks.Click(w,high+" 币");
                p.DerbyShot("actual-high");
                Checks.Click(w,"核对选择");
                Assert(s.CardCoins==balance&&s.Play.Recent.Count==1,"review is not settlement");
                Assert(p.DerbyDebitPreview(balance-5000000),"show the amount after stake");
                host.OnKey();balance+=20;keys++;host.Save();
                host.Save();
                Assert(p.DerbyDebitPreview(balance-5000000),"recompute balance on new keys");
                Checks.Click(w,"返回修改");Checks.Click(w,"核对选择");
                p.DerbyShot("actual-confirm");
                long oldNet=s.CardNet;
                s.CardNet=PetState.MaxTotal-1;
                Checks.Click(w,"确认参赛");
                Assert(!p.DerbyInMotion&&s.CardNet==PetState.MaxTotal-1&&s.Play.Recent.Count==1,"guard wallet capacity before drawing the race");
                s.CardNet=oldNet;
                // A directory at the staging-file path forces the real profile
                // writer to fail before it can commit anything.
                string blocked=Path.Combine(root,"home-v8.json.new");
                Directory.CreateDirectory(blocked);
                try{
                    string previous=s.Play.RacesState;
                    Checks.Click(w,"确认参赛");
                    Assert(!p.DerbyInMotion&&s.CardCoins==balance&&s.Play.RacesState==previous&&
                        s.Play.Recent.Count==1&&s.Play.Races==0,"failed write leaves all live fields intact");
                    VerifyMirrors(root,s);
                }finally{Directory.Delete(blocked);}
                var stale=Checks.Elements<Button>(w).Single(b=>AutomationProperties.GetName(b)=="确认参赛");
                Checks.Click(w,"确认参赛");
                stale.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var record=s.Play.Recent[0];var saved=DerbyBook.Decode(s.Play.RacesState);
                Assert(saved!=null&&saved.Results.Count==2&&p.DerbyInMotion&&s.Play.Recent.Count==2,"single retry after blocked save");
                var race=saved.Results[0];
                Assert(race.Ticket.A==1&&race.Ticket.B==5&&race.Ticket.Mode==2&&
                    race.Ticket.Cost==5000000&&record.Cost==5000000&&record.Returned==race.Paid(),"ticket matches posted result");
                long net=race.Paid()-5000000L;
                Assert(s.CardCoins==balance+net&&s.Play.Races==net&&s.Play.Reels==0&&s.CardFees==0&&s.CardRounds==0&&
                    s.Total==keys&&s.Tickets==tickets&&p.DerbyRejectDuplicate(record.Id),"separate ledger and duplicate rejection");
                VerifyMirrors(root,s);
                Checks.Click(w,"关闭棋牌小窗");
                Assert(!p.DerbyInMotion&&!w.IsVisible,"closing a race retires its animation");
                Checks.Click(p,"棋牌");p.StaticTable();Checks.Click(w,"赛马");
                Assert(p.DerbyShowingResult&&s.CardCoins==balance+net,"reopening without a new draw");
                p.DerbyShot("actual-result");
                Checks.Click(w,"回放比赛");Checks.Click(w,"跳过动画");
                Checks.Click(w,"我的游戏币");Checks.Click(w,"老虎机与赛马明细");
                Checks.Click(w,"回到明细");Checks.Click(w,"知道了");
                Assert(s.CardCoins==balance+net&&s.Play.Recent.Count==2&&p.DerbyShowingResult,"wallet and replay cannot pay twice");
                host.Cleanup();host=null;
                host=Checks.DerbyHost(root,true);p=host.Panel;s=host.S;
                Checks.Click(p,"棋牌");p.StaticTable();w=p.TestCardWindow;Checks.Click(w,"赛马");Checks.Click(w,"赛果记录");
                Checks.Click(w,"查看第 2 场");Checks.Click(w,"回放比赛");Checks.Click(w,"跳过动画");
                Assert(s.CardCoins==balance+net&&s.Play.Recent.Count==2&&s.Play.Races==net&&s.Play.RacesState==saved.Encode()&&
                    s.Total==keys&&s.Tickets==tickets&&p.DerbyShowingResult,"cold start ledger, counters, result and replay");
                Checks.Click(w,"再选一场");Checks.Click(w,"前二");Checks.Click(w,"100 币");Checks.Click(w,"核对选择");Checks.Click(w,"确认参赛");
                var third=s.Play.Recent.First();long after=balance+net+third.Returned-100;
                Assert(s.CardCoins==after&&s.Play.Recent.Count==3&&third.Cost==100,"fresh paid entry after restart");
                VerifyMirrors(root,s);
                Checks.Click(w,"跳过动画");Checks.Click(w,"再选一场");
                s.CardNet=-s.CardKeyIncome-s.CardGift842Value;
                Checks.Click(w,"冠军");Checks.Click(w,"100 币");Checks.Click(w,"核对选择");
                Assert(s.CardCoins==0&&s.Play.Recent.Count==3&&!p.DerbyInMotion,"insufficient funds");
                Checks.Click(w,"免费练习");Checks.Click(w,"免费开跑");Checks.Click(w,"跳过动画");
                Assert(s.CardCoins==0&&s.Play.Recent.Count==4,"zero balance practice");
                Console.WriteLine("PASS Derby real WPF: 5M stake, live key+20, review/cancel, blocked save/retry, duplicate, both files, close/reopen, replay and restart");
            }finally{
                if(host!=null)host.Cleanup();
                UpdateClient.DataDirectory=old;
            }
        }
    }
}
