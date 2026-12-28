#if TEST
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        internal void TestRequiredProgress()
        {
            transfer=new CancellationTokenSource();downloadPercent=62;updateStep=UpdateStep.Downloading;Build();
            DeskTestShot("v842/proof/progress");
            CancelDownload();
            Checks.Check(RequiredLocked&&transfer.IsCancellationRequested&&updateStep==UpdateStep.Cancelling,"cancel stays locked");
            transfer.Dispose();transfer=null;updateStep=UpdateStep.Idle;updateFailed=true;
            updateMessage="未能下载，请重试或从本机文件更新。";Build();DeskTestShot("v842/proof/retry");
            Checks.Check(RequiredLocked&&MayUpdate(),"mandatory retry available");
            updateFailed=false;updateMessage="";Build();
        }
        internal void TestPeek(bool open)
        {
            var a=table.View.Seats[cardPeer];
            Checks.Check(cardSheet=="peer"&&open==(a.Cards.Length!=0&&!a.Folded),"seat privacy source");
            Checks.Check(Checks.Elements<TextBlock>(cardFrame).Any(x=>x.Text.StartsWith(open?"公开手牌":HiddenHand(a,table.View.Over))),"hand view label");
        }
    }

    partial class Checks
    {
        static void RequiredUpdateTests()
        {
            string dir=Path.GetFullPath("work/required-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.GetFullPath("work/v842/proof"));
            string previous=UpdateClient.DataDirectory;
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var h=ArenaSeat(dir,true);var p=h.Panel;var state=h.S;
            Func<string,bool,bool,UpdateInfo> test=(version,required,builtIn)=>new UpdateInfo(new SignedPayload{
                Kind=Protocol.FeedKind,Url=Protocol.PublicFeed,Version=version,Required=required,Size=80510000,DeltaSize=6980000,
                NoticeId="independent-news",NoticeBody="测试",Sha256=new string('3',64),
                Notes="棋牌牌桌全新分区，点玩家可以查看已公开的手牌。更新会保留原有的游戏币、牌局记录和收藏。"
            },builtIn);
            try{
                var now=DateTime.UtcNow;
                state.LanEnabled=false;state.NewsAlert=false;state.AutoCheck=false;
                var requiredOffer=test("90.4.2",true,true);
                foreach(var bypass in new[]{test(UpdateClient.CurrentVersion,true,true),test("8.0.0",true,true),test("90.4.2",false,true),test("90.4.2",true,false)}){
                    p.TestNotices(bypass);p.RemindUpdate(now);
                    Check(!p.RequiredLocked&&!p.RequiredPending&&!p.TestPopups.HasRelease,"only higher official mandatory");
                }
                state.Mini=true;p.Build();p.Hide();
                p.TestPopups.Message("上局已结束");p.TestNotices(requiredOffer);p.RemindUpdate(now);Pump(50);
                Check(p.RequiredLocked&&p.IsVisible&&p.TestPopups.VisiblePopup==null&&TextOn(p,"必须更新才能继续"),"required despite hidden mini and optional preferences");
                string[] buttons=Elements<Button>(p).Where(b=>b.IsEnabled).Select(b=>AutomationProperties.GetName(b)).ToArray();
                Check(buttons.Length==4&&new[]{"立即更新","退出桌宠","从文件更新","重新检查"}.All(buttons.Contains),"no postponement or stale controls");
                p.DeskTestShot("v842/proof/required");p.TestRequiredProgress();
                long total=state.Total;h.OnKey();h.TrayCommand("cards");p.Navigate(2);h.Open(1,1);p.OpenCards();
                Check(state.Total==total+1&&p.TestCardWindow==null&&p.RequiredLocked&&state.Mini&&state.Hidden&&TextOn(p,"必须更新才能继续"),"commands stay gated, count and preferences preserved");
                p.TestNotices(test("90.4.2",false,true));p.RemindUpdate(now);
                Check(!p.RequiredLocked&&state.Mini&&state.Hidden&&p.Height<130,"same-version signed withdrawal restores layout");
                p.TestNotices(test(UpdateClient.CurrentVersion,true,true));state.Mini=false;p.Navigate(0);p.Reveal();
                state.CardGift842=true;state.CardGift842Seen=false;state.CardAdjustment=3000;state.CardNet=2800;state.CardFees=50;
                p.ShowCompensation();Pump(50);Check(TextOn(p,"+5,000,000")&&h.Data.Load().CardGift842Seen,"gift receipt");
                p.DeskTestShot("v842/proof/gift");Click(p,"去看新牌桌");p.StaticTable();
                var w=p.TestCardWindow;Click(w,"明细  ›");
                Check(TextOn(w,"5,000,000")&&TextOn(w,"3,000")&&TextOn(w,"-150"),"gift and adjustment distinct from game results");
                p.CardTestView("gift-wallet");Click(w,"知道了");Click(w,"德州扑克");
                Click(w,"100,000 币");p.CardTestView("high-setup");
                Check(TextOn(w,"50,000")&&TextOn(w,"8.4.2"),"max stake warning and fee");
                Click(w,"和 AI 玩");p.StaticTable();var t=p.TestTable;
                Check(t.Unit==100000&&t.Playing,"large room");p.CardTestView("high-opening");
                Click(w,"查看 2 号手牌");p.TestPeek(false);p.CardTestView("private");Click(w,"返回牌桌");
                p.TestNotices(requiredOffer);p.RemindUpdate(now);
                Check(!p.RequiredLocked&&p.RequiredPending&&!t.CanStart&&t.Playing,"finish hand before lock");
                int rounds=state.CardRounds;
                for(int i=0;i<200&&t.Playing;i++){t.TestTimeout();p.RemindUpdate(now);}
                p.RemindUpdate(now);Pump(50);
                Check(p.RequiredLocked&&p.TestTable==null&&!w.IsVisible&&state.CardRounds==rounds+1&&state.CardFees==50050,"exactly one paid result before required lock");
                p.TestNotices(test(UpdateClient.CurrentVersion,false,true));p.RemindUpdate(now);
                Check(!p.RequiredLocked&&!state.Mini&&state.Hidden,"restore normal panel");
                p.OpenCards();p.StaticTable();Click(w,"斗地主");Click(w,"友谊局");Click(w,"和 AI 玩");t=p.TestTable;
                for(int i=0;i<300&&t.Playing;i++)t.TestTimeout();
                int shown=Enumerable.Range(1,t.Size-1).First(i=>t.View.Seats[i].Cards.Length>0);
                Click(w,"查看 "+(shown+1)+" 号手牌");p.TestPeek(true);p.CardTestView("opened");Click(w,"返回牌桌");
                Console.WriteLine("PASS mandatory gate, official/optional/current/withdrawal, pending hand, receipt, six-digit stakes and hand privacy");
            }finally{h.Cleanup();UpdateClient.DataDirectory=previous;}
        }
    }
}
#endif
