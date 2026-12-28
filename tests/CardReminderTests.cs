#if TEST
using System;
using System.IO;

namespace LaoWuCat
{
    partial class Desk
    {
        // Simulate a busy interval without opening an actual room or file picker.
        internal void ReminderBusyForTest(bool value) { choosingUpdate = value; }
    }

    partial class Checks
    {
        internal static void CardReminderTests()
        {
            string folder = Path.Combine(Path.GetTempPath(), "LaoWuCat-Reminder-" + Guid.NewGuid().ToString("N"));
            string oldDirectory = UpdateClient.DataDirectory;
            UpdateClient.DataDirectory = Path.Combine(folder, "Updates");
            Directory.CreateDirectory(UpdateClient.DataDirectory);
            Host h = null;
            try
            {
                h = new Host(folder);
                var p = h.Panel;
                var pop = p.TestPopups;
                Func<string,UpdateInfo> offer = version => new UpdateInfo(new SignedPayload {
                    Version = version, Size = 1100000, Url = "https://preview.invalid/",
                    Sha256 = new string('7',64), Notes = "仅测试更新提示，不发起下载。"
                });
                var now = DateTime.UtcNow;
                var info = offer("90.4.1");
                p.TestNotices(info);
                p.ReminderBusyForTest(true);
                p.RemindUpdate(now);
                Check(!pop.HasRelease && h.S.NextUpdateReminderUtc == 0, "busy time cannot consume a reminder");
                p.ReminderBusyForTest(false);
                p.RemindUpdate(now);
                var first = pop.VisiblePopup;
                Check(pop.HasRelease && first != null && !first.ShowActivated && !first.ShowInTaskbar &&
                    h.S.NextUpdateReminderUtc == now.AddMinutes(15).Ticks, "first verified release opens one nonactivating card");
                p.TestNotices(offer(info.Version));
                p.RemindUpdate(now.AddSeconds(1));
                Check(pop.VisiblePopup == first && h.S.NextUpdateReminderUtc == now.AddMinutes(15).Ticks,
                    "a poll for the same release cannot duplicate or move the active reminder");
                p.ReminderBusyForTest(true);
                p.RemindUpdate(now.AddSeconds(2));
                Check(!pop.HasRelease && !first.IsVisible, "newly busy host dismisses the live recommendation");
                p.RemindUpdate(now.AddMinutes(16));
                Check(!pop.HasRelease && h.S.NextUpdateReminderUtc == now.AddMinutes(15).Ticks,
                    "due reminder remains pending during play");
                p.ReminderBusyForTest(false);
                now = now.AddMinutes(16);
                p.RemindUpdate(now);
                Check(pop.HasRelease && pop.VisiblePopup != first, "first idle pulse makes up a deferred reminder");
                pop.HideRelease();
                for (int n = 0; n < 4; n++)
                {
                    p.TestNotices(offer(info.Version));
                    p.RemindUpdate(now.AddMinutes(15).AddTicks(-1));
                    Check(!pop.HasRelease, "no early reminder " + n);
                    now = now.AddMinutes(15);
                    p.RemindUpdate(now);
                    Check(pop.HasRelease && h.Data.Load().NextUpdateReminderUtc == now.AddMinutes(15).Ticks,
                        "same verified release repeats on a persisted 15-minute schedule " + n);
                    pop.HideRelease();
                }
                h.S.NextUpdateReminderUtc = now.AddDays(1).Ticks;
                p.RemindUpdate(now);
                Check(!pop.HasRelease && h.Data.Load().NextUpdateReminderUtc == now.AddMinutes(15).Ticks,
                    "legacy day-long delay is capped once");
                h.S.NewsAlert = false;
                now = now.AddMinutes(15);
                p.RemindUpdate(now);
                Check(!pop.HasRelease, "news opt-out is respected when a reminder is due");
                h.S.NewsAlert = true;
                p.RemindUpdate(now);
                Check(pop.HasRelease, "eligible reminder resumes when notifications are enabled");
                h.S.AutoCheck = false;
                p.RemindUpdate(now);
                Check(!pop.HasRelease, "manual-only mode clears a visible reminder");
                h.S.AutoCheck = true;
                p.TestNotices(offer("90.4.2"));
                p.RemindUpdate(now);
                Check(pop.HasRelease && h.S.AnnouncedRelease == offer("90.4.2").ReleaseId,
                    "verified newer offer ignores previous release's delay");
                p.TestNotices(offer(UpdateClient.CurrentVersion));
                p.RemindUpdate(now);
                p.RemindUpdate(now.AddDays(1));
                Check(!pop.HasRelease && h.S.NextUpdateReminderUtc == 0 && h.Data.Load().NextUpdateReminderUtc == 0,
                    "current or withdrawn version ends prompting");
                Console.WriteLine("PASS verified 15-minute recommendations, same-release polling, busy deferral, opt-outs and stopping");
            }
            finally
            {
                if (h != null) h.Cleanup();
                UpdateClient.DataDirectory = oldDirectory;
                Directory.Delete(folder, true);
            }
        }
    }
}
#endif
