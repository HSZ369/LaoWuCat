using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Checks
    {
        static void RpsUiTests()
        {
            var root=Path.GetFullPath("work/rps-ui-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            var a=ArenaSeat(Path.Combine(root,"left"),false);
            var b=ArenaSeat(Path.Combine(root,"right"),true);
            var p=a.Panel;var q=b.Panel;
            try{
                a.S.Skin="round";a.S.Neck=a.S.Hat=a.S.Effect=a.S.Prop="";
                a.S.LanEnabled=b.S.LanEnabled=true;
                a.S.RankPopups=b.S.RankPopups=false;
                long tickets=a.S.Tickets;
                var ports=PresencePorts();
                p.TestLocalPort=q.TestRemotePort=ports[0];
                q.TestLocalPort=p.TestRemotePort=ports[1];
                p.StartSocial();q.StartSocial();
                p.TestPresence.TestTimeouts(10000,5500,420);q.TestPresence.TestTimeouts(10000,5500,420);
                Click(p,"对战");Click(p,"猜拳对战");
                AwaitDuel(()=>p.TestPresence.Peers.Length==1&&q.TestPresence.Peers.Length==1&&TextOn(p,"邀请猜拳")&&
                    p.TestPresence.CanRps(q.TestPresence.Id)&&q.TestPresence.CanRps(p.TestPresence.Id),"RPS capability");
                p.DeskTestShot("rps-lobby");
                Click(p,"猜拳规则");p.DeskTestShot("rps-help");Click(p.mask,"知道了");
                q.Hide();
                Click(p,"邀请猜拳 山竹");
                AwaitDuel(()=>q.TestPopups.HasInvite,"RPS invite while hidden");
                Check(TextOn(q.TestPopups.VisiblePopup,"邀你猜拳")&&!TextOn(q.TestPopups.VisiblePopup,"自动开打"),"explicit RPS consent");
                PopupShot(q.TestPopups.VisiblePopup,"rps-invite");
                Click(q.TestPopups.VisiblePopup,"同意");
                AwaitDuel(()=>p.CurrentRps!=null&&q.CurrentRps!=null&&p.CurrentRps.Phase==RpsPhase.Choosing&&
                    q.CurrentRps.Phase==RpsPhase.Choosing&&q.IsVisible,"RPS opens panel");
                var m=p.CurrentRps;var n=q.CurrentRps;
                Check(q.CurrentRoom==null&&p.CurrentRoom==null&&m.Round==1&&n.Round==1&&m.Seconds>=4,"five seconds, separate room");
                p.DeskTestShot("rps-choice");q.DeskTestShot("rps-peer");
                Click(p,"石头");Check(m.MyHand==RpsHand.Rock&&n.TheirHand==RpsHand.None,"manual hand hidden");
                p.DeskTestShot("rps-locked");
                Click(q,"剪刀");
                AwaitDuel(()=>m.Phase==RpsPhase.Revealing&&n.Phase==RpsPhase.Revealing,"round one revealed");
                Pump(260);p.DeskTestShot("rps-reveal");q.DeskTestShot("rps-loss");
                Check(m.Mine==1&&n.Theirs==1&&m.TheirHand==RpsHand.Scissors,"matching scores");
                AwaitDuel(()=>m.Round==2&&n.Round==2,"next round");
                Click(p,"布");Click(q,"布");
                AwaitDuel(()=>m.History.Count==2&&n.History.Count==2,"draw appeared");
                Check(m.Mine==1&&m.Theirs==0&&n.Mine==0&&n.Theirs==1,"draw no points");
                AwaitDuel(()=>m.Round==3&&n.Round==3,"third round");
                Click(p,"剪刀");Click(q,"布");
                AwaitDuel(()=>m.Round==4&&n.Round==4,"fourth round");
                Click(p,"布");Click(q,"石头");
                AwaitDuel(()=>m.Phase==RpsPhase.Finished&&n.Phase==RpsPhase.Finished,"both see final round");
                Check(m.Outcome==1&&n.Outcome==-1&&m.Mine==3&&n.Theirs==3&&n.Mine==0,"opposite outcomes");
                Check(a.Data.Load().RpsWins==1&&b.Data.Load().RpsLosses==1&&a.S.DuelWins==0&&b.S.DuelLosses==0&&
                    a.S.Tickets==tickets,"separate records and no rewards taken");
                p.DeskTestShot("rps-win");
                Click(p,"查看出拳记录");p.DeskTestShot("rps-rounds");Click(p.mask,"返回");
                Click(p,"返回大厅");Click(q,"返回大厅");
                Check(a.S.RpsWins==1&&b.S.RpsLosses==1,"single settlement");
                p.RpsChooseMs=q.RpsChooseMs=1100;p.RpsRevealMs=q.RpsRevealMs=520;
                p.SocialPulse(DateTime.Now);q.SocialPulse(DateTime.Now);
                AwaitDuel(()=>p.TestPresence.Peers.All(c=>!c.Busy)&&q.TestPresence.Peers.All(c=>!c.Busy),"not busy after RPS");
                Click(q,"邀请猜拳 桂圆");AwaitDuel(()=>p.TestPopups.HasInvite,"second invitation in reverse");
                Click(p.TestPopups.VisiblePopup,"同意");
                AwaitDuel(()=>p.CurrentRps!=null&&p.CurrentRps.Phase==RpsPhase.Choosing,"return match");
                m=p.CurrentRps;n=q.CurrentRps;
                Click(q,"石头");Click(p,"隐藏到托盘");
                AwaitDuel(()=>m.History.Count==1&&n.History.Count==1,"automatic hand after timeout");
                Check(!p.IsVisible&&m.History[0].MyAuto&&n.History[0].TheirAuto&&!n.History[0].MyAuto&&
                    m.History[0].MyHand==n.History[0].TheirHand,"hidden AI substitutes only the missed choice");
                p.Reveal();Click(p,"结束猜拳");Click(p.mask,"结束猜拳");
                AwaitDuel(()=>n.Phase==RpsPhase.Closed,"disconnect on leave");
                Check(a.S.RpsWins==1&&b.S.RpsLosses==1&&a.S.RpsLosses==0&&b.S.RpsWins==0,"aborted game not scored");
                p.RpsChooseMs=380;p.RpsRevealMs=120;
                Click(p,"和 AI 猜拳");m=p.CurrentRps;
                Click(p,"剪刀");Click(p,"陪伴");
                AwaitDuel(()=>m.Phase==RpsPhase.Finished,"practice finishes in background",14000);
                Click(p,"对战");
                Check(m.Practice&&m.History.Count>=3&&m.History[0].MyHand==RpsHand.Scissors&&
                    m.History.Skip(1).All(turn=>turn.MyAuto&&turn.TheirAuto)&&a.S.RpsWins==1&&a.S.RpsLosses==0&&
                    a.S.RpsDraws==0&&a.S.Tickets==tickets,"practice has no score impact");
                Click(p,"再练一局");Check(p.CurrentRps!=m&&p.CurrentRps.Practice,"practice replay");
                Click(p,"结束猜拳");Check(p.CurrentRps==null,"return to lobby");
                Console.WriteLine("PASS RPS WPF lobby, hidden invitation, both players, three winning hands, tie, timeout takeover, saved result, early exit, practice and replay");
            }finally{a.Cleanup();b.Cleanup();}
        }
    }
}
