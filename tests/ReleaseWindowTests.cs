using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Desk
    {
        internal void TestNotices(UpdateInfo value)
        {
            news=value;checkedSubscription=true;
        }
    }

    partial class Checks
    {
        static void CaptureRelease(string path)
        {
            var dir=Path.GetFullPath("work/notification-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            Directory.CreateDirectory(UpdateClient.DataDirectory);
            string file=Protocol.HashText(UpdateClient.SourceUrl).Substring(0,24)+".json";
            File.Copy(path,Path.Combine(UpdateClient.DataDirectory,file));
            var info=UpdateClient.ReadCached();
            Check(info!=null&&info.HasUpdate,"signed later update from the subscribed source");
            var h=new Host(dir);
            try{
                var p=h.Panel;p.TestNotices(info);p.RemindUpdate(DateTime.UtcNow);Pump(80);
                Check(p.TestPopups.HasRelease,"real release visible in hidden mode");
                PopupShot(p.TestPopups.VisiblePopup,"release");
                Click(p.TestPopups.VisiblePopup,"关闭");
                Console.WriteLine("PASS genuine signed notice for "+info.Version);
            }finally{h.Cleanup();}
        }
        static void ReleaseWindowTests()
        {
            var dir=Path.GetFullPath("work/prompt-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var h=new Host(dir);
            var p=h.Panel;var card=p.TestPopups;
            // The deliberately unrelated URI can never pass VerifiedPath.
            // No request or worker is allowed in this notification test.
            Func<string,UpdateInfo> sample=version=>new UpdateInfo(new SignedPayload{
                Version=version,Size=80500000,Url="https://preview.invalid/",
                Notes="双方在局域网取名上线，点邀请就能约战。对方同意后两只猫会在桌面自动开打。日榜、周榜和总榜实时更新。更多消息见完整更新日志。",
                Sha256=new string('D',64)
            });
            DateTime now=DateTime.UtcNow;
            try{
                p.Opacity=0;p.ShowActivated=false;p.ShowInTaskbar=false;
                p.TestNotices(sample(UpdateClient.CurrentVersion));p.RemindUpdate(now);
                Check(!card.HasRelease,"do not prompt for current version");
                var next=sample("90.2.1");
                h.S.AutoCheck=false;p.TestNotices(next);p.RemindUpdate(now);
                Check(!card.HasRelease,"respect manual-only checking");
                h.S.AutoCheck=true;h.S.NewsAlert=false;p.RemindUpdate(now);
                Check(!card.HasRelease,"respect notification preference");
                h.S.NewsAlert=true;p.RemindUpdate(now);Pump(90);
                CheckPopupWindow(card.VisiblePopup);
                Check(!p.IsVisible&&card.HasRelease&&TextOn(card.VisiblePopup,next.Version),"tray mode receives version card");
                PopupShot(card.VisiblePopup,"test-update");
                DateTime click=DateTime.UtcNow;
                Click(card.VisiblePopup,"稍后提醒");var saved=h.Data.Load();
                Check(!card.HasRelease&&!p.IsVisible&&saved.AnnouncedRelease==next.ReleaseId&&
                    saved.NextUpdateReminderUtc>=click.AddMinutes(15).Ticks&&
                    saved.NextUpdateReminderUtc<=DateTime.UtcNow.AddMinutes(15).Ticks,"15-minute snooze persisted with version");
                Click(card.VisiblePopup,"关闭");
                var due=new DateTime(saved.NextUpdateReminderUtc,DateTimeKind.Utc);
                p.RemindUpdate(due.AddTicks(-1));Check(!card.HasRelease,"no reminder before snooze elapses");
                p.RemindUpdate(due);Check(card.HasRelease,"reminder returns at deadline");
                Click(card.VisiblePopup,"查看详情");
                Check(!card.HasRelease&&p.IsVisible&&TextOn(p,"立即更新")&&h.S.LastRelease==next.ReleaseId,"details open the embedded update panel");
                due=new DateTime(h.S.NextUpdateReminderUtc,DateTimeKind.Utc);
                p.RemindUpdate(due);Check(!card.HasRelease,"no second reminder over the open update page");
                Click(p,"隐藏到托盘");
                p.RemindUpdate(due);Check(card.HasRelease,"read release returns after 15 minutes while hidden");
                Click(card.VisiblePopup,"关闭");
                p.TestNotices(sample("90.2.2"));p.RemindUpdate(due);Pump(40);
                Check(card.HasRelease&&TextOn(card.VisiblePopup,"90.2.2"),"newer version overrides old delay");
                Click(card.VisiblePopup,"关闭");p.RemindUpdate(due.AddMinutes(14));Check(!card.HasRelease,"close respects the reminder interval");
                p.RemindUpdate(due.AddMinutes(15));Check(card.HasRelease,"closed recommendation repeats after 15 minutes");
                Click(card.VisiblePopup,"立即更新");
                AwaitDuel(()=>TextOn(p,"更新未完成"),"install button invokes verified embedded download");
                Check(!card.HasRelease&&p.IsVisible&&!h.Closed&&!Directory.Exists(Path.Combine(dir,"Updates","Downloads")),
                    "a different subscription never downloads or starts a worker");
                Console.WriteLine("PASS hidden verified version card actions, snooze, preferences, new release, client-only update and mismatch rejection");
            }finally{h.Cleanup();}
        }
    }
}
