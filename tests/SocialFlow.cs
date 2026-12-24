using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Checks
    {
        // Two separate review processes can run this test at normal speed.
        // Ports are loopback-only. No real profile or keyboard hook is used.
        internal static void LiveSeat(string[] args)
        {
            Console.OutputEncoding=new System.Text.UTF8Encoding(false);
            bool guest=args[1]=="guest";
            var dir=Path.GetFullPath("work/seat-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var h=ArenaSeat(dir,guest);
            var p=h.Panel;
            var tick=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
            try{
                h.S.LanEnabled=true;h.S.RankPopups=false;
                if(args.Contains("round"))h.S.Skin="round";
                p.ArenaTestSpeed=1;
                p.TestLocalPort=int.Parse(args[2]);p.TestRemotePort=int.Parse(args[3]);
                h.Save();p.StartSocial();p.Navigate(5);Pump(100);
                tick.Tick+=delegate{p.SocialPulse(DateTime.Now);};tick.Start();
                if(guest)p.Hide();
                AwaitDuel(()=>p.TestPresence.Peers.Length==1,"process discovery",12000);
                string name=p.TestPresence.Peers[0].Name;
                Console.WriteLine("peer="+name+"; hidden="+!p.IsVisible);
                if(guest){
                    AwaitDuel(()=>p.TestPopups.HasInvite,"cross-process invite",9000);
                    Check(p.CurrentRoom==null,"cannot enter before consent");
                    Pump(440);
                    Click(p.TestPopups.VisiblePopup,"同意");
                }else{
                    AwaitDuel(()=>TextOn(p,"邀请")&&TextOn(p,name),"active friend list");
                    Click(p,"邀请 "+name);
                }
                AwaitDuel(()=>p.OnBattlefield,"desktop battle",10000);
                var game=p.CurrentRoom;
                Console.WriteLine("started="+DateTime.UtcNow.ToString("O")+"; mine="+game.Me.Name+"; other="+game.Other.Name+"; mineSkin="+game.Me.Look.Skin+"; otherSkin="+game.Other.Look.Skin);
                Check(game.DirectInvite&&game.Other.Name==name,"same name on match");
                AssertPassThrough(p.Stage);long begin=h.S.Total;
                for(int i=0;i<10;i++)h.OnKey();
                AwaitDuel(()=>p.TestPresence.Peers.Any(v=>v.Busy&&v.Today==1244),"ongoing presence and aggregate refresh",8000);
                Check(h.S.Total==begin+10,"counter remains available");
                AwaitDuel(()=>game.Phase==DuelPhase.Finished,"normal-speed match",60000);
                Console.WriteLine("finished="+DateTime.UtcNow.ToString("O")+"; beats="+game.Fight.Beats.Length+"; win="+game.Won);
                Check(h.S.DuelWins+h.S.DuelLosses==1&&p.IsVisible!=guest,"room and host state");
                Pump(700);
                Check(h.Data.Load().Total==begin+10,"launch and win persistence");
                Console.WriteLine("PASS independent "+args[1]);
            }finally{tick.Stop();h.Cleanup();}
        }
        static TextBox NickField(Desk panel)
        {
            return Elements<TextBox>(panel).Single(t=>AutomationProperties.GetName(t)=="玩家昵称");
        }
        static void PopupShot(Window popup,string name)
        {
            var root=(FrameworkElement)popup.Content;
            Capture(root,"work/social-"+name,(int)root.Width,(int)root.Height);
        }
        internal static void SocialFlow()
        {
            string root=Path.GetFullPath("work/social-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            var ports=PresencePorts();
            var a=ArenaSeat(Path.Combine(root,"left"),false);
            var b=ArenaSeat(Path.Combine(root,"right"),true);
            var p=a.Panel;var q=b.Panel;
            var day=DateTime.Today;
            var alarms=p.TestPopups;var requests=q.TestPopups;
            try{
                p.TestLocalPort=q.TestRemotePort=ports[0];
                p.TestRemotePort=q.TestLocalPort=ports[1];
                a.S.Nickname=b.S.Nickname="";
                a.S.Today=1233;b.S.Today=1234;
                p.StartSocial();q.StartSocial();
                Check(p.TestPresence==null&&q.TestPresence==null,"no discovery without consent");
                p.Reveal();Pump(60);
                p.DeskTestShot("social-name");
                Click(p,"保存并上线");
                Check(p.TestPresence==null&&TextOn(p,"请填写有效昵称"),"cannot use a blank name");
                NickField(p).Text="  橘子汽水  ";Click(p,"保存并上线");
                Check(a.S.LanEnabled&&a.S.Nickname=="橘子汽水"&&a.Data.Load().Nickname=="橘子汽水","launch prompt persisted");
                p.DeskTestShot("social-empty");
                Click(p,"看不到好友？");p.DeskTestShot("social-help");Click(p,"知道了");
                Click(q,"对战");q.DeskTestShot("social-private");
                Click(q,"创建房间");
                Check(q.CurrentRoom==null&&NickField(q)!=null,"manual room requires a name too");
                NickField(q).Text="年糕";Click(q,"保存并上线");
                var left=p.TestPresence;var right=q.TestPresence;
                Check(left!=null&&right!=null,"two isolated loopback services");
                left.TestTimeouts(5000,4000,360);right.TestTimeouts(5000,4000,360);
                AwaitDuel(()=>left.Peers.Length==1&&right.Peers.Length==1&&TextOn(p,"年糕")&&TextOn(q,"橘子汽水"),"mutual discovery");
                p.DeskTestShot("social-friends");q.DeskTestShot("social-second");
                var crowd=Enumerable.Range(1,20).Select(i=>new LanPlayer{Id=i.ToString("D4")+"player",Name="猫友"+i,
                    Skin=Catalog.Cats[i].Id,Day=PetState.Key(day),Today=i*430,Week=i*1200,Total=i*70000,Power=100+i*30,Busy=i%2==0}).ToArray();
                crowd[0].Name=crowd[1].Name="好朋友的猫咪今天也在摸鱼";
                p.TestRoster=crowd;p.Navigate(5);Pump(100);
                p.DeskTestShot("social-more");
                var scroll=Elements<ScrollViewer>(p).First();scroll.ScrollToBottom();Pump(110);
                double position=scroll.VerticalOffset;
                Check(position>700&&TextOn(p,"忙碌中"),"large lobby scroll and busy markers");
                crowd[2].Power++;p.SocialPulse(day.AddHours(8));Pump(65);
                Check(scroll.VerticalOffset==position,"lobby scroll preserved");
                Click(p,"排行榜");p.DeskTestShot("social-many");
                scroll=Elements<ScrollViewer>(p).First();scroll.ScrollToBottom();Pump(100);
                position=scroll.VerticalOffset;
                crowd[0].Total=crowd[0].Week=crowd[0].Today=999999999999L;
                p.SocialPulse(day.AddHours(8));Pump(55);
                Check(position>500&&scroll.VerticalOffset==position&&TextOn(p,"999,999,999,999"),"full-width scores and rank reorder preserve scroll");
                p.DeskTestShot("social-scroll");
                p.TestRoster=null;p.Navigate(5);Pump(60);
                Click(p,"排行榜");p.DeskTestShot("social-daily");
                Check(TextOn(p,"第 2 名")&&TextOn(p,"1,234"),"daily ordering and exact count");
                Click(p,"周榜");p.DeskTestShot("social-week");
                Check(TextOn(p,"本周敲键"),"weekly ranking");
                Click(p,"总榜");p.DeskTestShot("social-total");
                Check(TextOn(p,"第 1 名")&&TextOn(p,"187,444")&&TextOn(p,"20,480"),"cumulative order");
                Click(p,"排行榜说明");p.DeskTestShot("social-rules");Click(p,"知道了");
                Click(p,"日榜");
                a.OnKey();a.OnKey();p.SocialPulse(day.AddHours(8));
                Check(TextOn(p,"第 1 名")&&TextOn(p,"1,235"),"live reordering without tab change");
                Click(q,"排行榜");
                AwaitDuel(()=>TextOn(q,"1,235")&&TextOn(q,"第 2 名"),"remote aggregate refresh");
                Click(q,"改名");NickField(q).Text="橘子汽水";Click(q,"保存昵称");
                AwaitDuel(()=>left.Peers[0].Name=="橘子汽水","nickname change propagated");
                Check(left.Peers.Length==1,"rename does not multiply peers");
                p.DeskTestShot("social-same");
                Click(q,"改名");NickField(q).Text="年糕";Click(q,"保存昵称");
                AwaitDuel(()=>left.Peers[0].Name=="年糕","peer identity remains stable");
                Click(p,"榜单提醒 已开启");p.SocialPulse(day.AddHours(9.5));
                Check(!alarms.HasRank&&!a.Data.Load().RankPopups,"notifications disabled only");
                Click(p,"榜单提醒 已关闭");Click(p,"隐藏到托盘");
                p.SocialPulse(day.AddHours(9.5));Pump(100);
                Check(!p.IsVisible&&alarms.HasRank&&a.Data.Load().LastRankSlot==a.S.LastRankSlot,"hidden window got one persisted morning notification");
                PopupShot(alarms.VisiblePopup,"alert");
                Click(alarms.VisiblePopup,"周榜");Click(alarms.VisiblePopup,"查看完整排行榜");
                Check(p.IsVisible&&TextOn(p,"本周敲键")&&!alarms.HasRank,"opens selected period");
                p.SocialPulse(day.AddHours(9.5).AddMinutes(1));
                Check(!alarms.HasRank,"no duplicate on repeated tick");
                Click(p,"在线好友");Click(q,"隐藏到托盘");
                Click(p,"邀请 年糕");
                AwaitDuel(()=>requests.HasInvite,"background invitation");
                Check(!q.IsVisible&&TextOn(requests.VisiblePopup,"橘子汽水")&&!q.OnBattlefield&&!p.OnBattlefield,"both wait for consent");
                p.DeskTestShot("social-outgoing");PopupShot(requests.VisiblePopup,"invite");
                q.SocialPulse(day.AddHours(12));
                Check(requests.HasInvite&&!requests.HasRank&&b.S.LastRankSlot=="","invitation takes precedence");
                Click(requests.VisiblePopup,"拒绝");
                AwaitDuel(()=>left.Outgoing==null&&TextOn(p,"婉拒"),"rejection delivered");
                q.SocialPulse(day.AddHours(12).AddSeconds(1));Check(requests.HasRank,"deferred noon reminder");
                Click(requests.VisiblePopup,"关闭");
                Check(q.CurrentRoom==null&&p.CurrentRoom==null,"rejected invite cannot start a game");
                Click(p,"邀请 年糕");AwaitDuel(()=>requests.HasInvite,"second request");
                Click(p,"取消邀请 年糕");AwaitDuel(()=>!requests.HasInvite&&right.Incoming==null,"withdraw closes remote prompt");
                Check(q.CurrentRoom==null&&p.CurrentRoom==null,"withdrawn invite cannot start a game");
                Click(p,"邀请 年糕");AwaitDuel(()=>requests.HasInvite,"third request");
                Click(requests.VisiblePopup,"同意");
                AwaitDuel(()=>p.OnBattlefield&&q.OnBattlefield,"desktop fight starts on both screens");
                var x=p.CurrentRoom;var y=q.CurrentRoom;
                Check(x.DirectInvite&&y.DirectInvite&&x.Hosting&&!y.Hosting&&x.Me.Name=="橘子汽水"&&y.Me.Name=="年糕"&&
                    y.Other.Name==x.Me.Name&&x.Other.Name==y.Me.Name,"named match on both screens");
                AssertPassThrough(p.Stage);AssertPassThrough(q.Stage);
                Check(!p.IsVisible&&!q.IsVisible&&!requests.HasInvite,"no forced panel on hidden client");
                p.SocialPulse(day.AddHours(18).AddMinutes(25));q.SocialPulse(day.AddHours(18).AddMinutes(25));
                Check(!alarms.HasRank&&!requests.HasRank,"fight takes precedence over a new ranking");
                AwaitDuel(()=>x.Phase==DuelPhase.Finished&&y.Phase==DuelPhase.Finished,"finished automatically",13000);
                Check(x.Won!=y.Won&&a.S.DuelWins+a.S.DuelLosses==1&&b.S.DuelWins+b.S.DuelLosses==1,"one result per client");
                Check(p.IsVisible&&!q.IsVisible&&TextOn(p,"年糕")&&TextOn(p,"橘子汽水"),"participants and visibility preserved");
                p.DeskTestShot("social-score");
                Click(p,"再来一局");
                AwaitDuel(()=>requests.HasInvite&&TextOn(requests.VisiblePopup,"再来一局"),"rematch while panel hidden");
                PopupShot(requests.VisiblePopup,"rematch");
                q.SocialPulse(day.AddHours(18).AddMinutes(25));
                Check(requests.HasInvite&&!q.IsVisible&&y.PeerReady&&!y.Ready,"lobby pulse preserves rematch prompt");
                Click(requests.VisiblePopup,"同意");
                AwaitDuel(()=>x.Match==2&&y.Match==2&&p.OnBattlefield&&q.OnBattlefield,"rematch from hidden notification");
                AwaitDuel(()=>x.Phase==DuelPhase.Finished&&y.Phase==DuelPhase.Finished,"second complete result",13000);
                Check(a.S.DuelLosses+a.S.DuelWins==2&&b.S.DuelWins+b.S.DuelLosses==2,"rematch counted once");
                Click(p,"再来一局");AwaitDuel(()=>requests.HasInvite,"rematch can be declined");
                Click(requests.VisiblePopup,"拒绝");AwaitDuel(()=>!x.Active&&q.CurrentRoom==null,"declining ends room");
                Click(p,"返回大厅");
                b.TrayCommand("duel");
                p.SocialPulse(day.AddHours(18).AddMinutes(26));q.SocialPulse(day.AddHours(18).AddMinutes(26));
                Check(alarms.HasRank&&requests.HasRank,"evening notification within grace period");
                Click(alarms.VisiblePopup,"关闭");Click(requests.VisiblePopup,"关闭");
                a.TrayCommand("rank");Check(TextOn(p,"今日敲键"),"tray leaderboard shortcut");
                b.Pet.OpenFromTest("rank");Pump(80);Check(TextOn(q,"今日敲键"),"pet leaderboard shortcut");
                Click(q,"下线");Check(!b.S.LanEnabled&&q.TestPresence==null&&!b.Data.Load().LanEnabled,"going offline persists");
                AwaitDuel(()=>left.Peers.Length==0&&!TextOn(p,"年糕"),"offline player removed from rankings");
                b.S.LastRankSlot="";q.SocialPulse(day.AddHours(18).AddMinutes(30));
                Check(!requests.HasRank,"no stale or offline reminder");
                Click(p,"下线");
                int previous=a.S.Draws;long total=a.S.Total;
                a.OnKey();Check(a.S.Total==total+1&&previous==a.S.Draws,"offline never disables counting");
                Console.WriteLine("PASS two WPF clients: name, consent, discovery, live day/week/all, reminders and persistence, decline, cancel, hidden acceptance, automatic desktop fight, score, offline");
            }finally{a.Cleanup();b.Cleanup();}
        }
    }
}
