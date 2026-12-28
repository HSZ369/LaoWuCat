using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace LaoWuCat
{
    // Reuse the same non-activating window as invitations and daily rankings.
    // Only trusted UpdateInfo objects from the configured subscription reach it.
    internal sealed partial class LanPopups
    {
        internal bool HasRelease {get;private set;}
        internal void HideRelease(){if(HasRelease)Close(null);}

        internal bool ShowRelease(UpdateInfo info,string skin,Action later,Action details,Action install)
        {
            if(disposed||card!=null||info==null||!info.HasUpdate)return false;
            var view=card=new Card("发现新版本",294);
            var c=view.Body;
            Header(c,"建议更新到新版本",false);
            Box(c,16,47,308,78,14,null).Background=Art.Fade("#133D37","#20765B",12);
            Portrait(c,new LanPlayer{Skin=skin},27,56,60,"#FFEAB8");
            Text(c,"新版本  v"+info.Version,99,56,213,17,White,true);
            bool compact=info.AtlasSize>0;
            long bytes=compact?(info.DeltaSize>0?info.DeltaSize:info.ChangeBytes):info.SizeBytes;
            string size=(bytes/1048576.0).ToString("0.0",CultureInfo.InvariantCulture);
            Text(c,(compact?"优先增量  ":"完整安装包  ")+size+" MB",100,87,211,12,"#FBE6AC",true);
            string copy=String.IsNullOrWhiteSpace(info.Notes)?"下载后自动保存进度，保留原有收藏和敲键次数。":info.Notes;
            var intro=Text(c,copy.Replace('\r',' ').Replace('\n',' ').Trim(),18,136,304,13);
            intro.TextWrapping=TextWrapping.Wrap;intro.LineHeight=20;intro.MaxHeight=61;
            Text(c,"自动保存进度，只重启桌宠",18,209,204,12,Sub);
            ButtonAt(c,226,201,98,32,"查看详情",()=>{Close(null);details();},null,Green);
            ButtonAt(c,16,241,122,37,"稍后提醒",()=>{Close(null);later();},"#EDF2EE",Ink).ToolTip=Host.CheckMinutes+" 分钟后再提醒";
            ButtonAt(c,148,241,176,37,"立即更新",()=>{Close(null);install();});
            HasRelease=true;
            Present(view,45);
            return true;
        }
    }

    partial class Desk
    {
        bool checkedSubscription;
        static long NextReminder(DateTime utc)
        {
            return utc.AddMinutes(Host.CheckMinutes).Ticks;
        }
        void PostponeDuringPlay()
        {
            // Keep the existing deadline. Interrupting a card must not replace
            // the user's snooze or trigger another card before it expires.
            popups.HideRelease();
        }
        internal void RemindUpdate(DateTime utc)
        {
            if(SyncRequired())return;
            var info=news;
            if(host.Closed||stop.IsCancellationRequested||!checkedSubscription||info==null)return;
            if(!info.HasUpdate){
                popups.HideRelease();
                if(s.NextUpdateReminderUtc!=0){s.NextUpdateReminderUtc=0;host.Save();}
                return;
            }
            if(!s.NewsAlert||!s.AutoCheck||SeeingNews||BusyHere||HasInvitation){
                popups.HideRelease();
                return;
            }
            string id=info.ReleaseId;
            if(popups.HasRelease&&s.AnnouncedRelease!=id)popups.HideRelease();
            if(checking||popups.HasRelease||popups.HasRank||popups.HasInvite||popups.HasChat||(IsVisible&&modal))return;
            if(id==s.AnnouncedRelease&&s.NextUpdateReminderUtc>utc.Ticks){
                // Older builds stored two-hour or one-day delays. Clamp once
                // instead of postponing on every poll or every one-second pulse.
                long next=NextReminder(utc);
                if(s.NextUpdateReminderUtc>next){s.NextUpdateReminderUtc=next;host.Save();}
                return;
            }
            Func<bool> same=()=>!host.Closed&&news!=null&&news.HasUpdate&&news.ReleaseId==id;
            Action later=delegate{
                if(!same())return;
                s.NextUpdateReminderUtc=NextReminder(DateTime.UtcNow);host.Save();
                popups.Message("将在 "+Host.CheckMinutes+" 分钟后再次提醒你更新。");
            };
            Action details=delegate{if(!host.Closed)host.Open(4,1);};
            Action install=delegate{
                if(host.Closed)return;
                details();
                if(!same()){Toast("版本已变化，请确认后再更新。");return;}
                Download();
            };
            if(!popups.ShowRelease(info,s.Skin,later,details,install))return;
            s.AnnouncedNotice=info.NoticeId;
            s.AnnouncedRelease=id;
            s.NextUpdateReminderUtc=NextReminder(utc);host.Save();
        }
    }
}
