using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Checks
    {
        [DllImport("user32.dll",EntryPoint="GetWindowLongW")]
        static extern int OverlayStyle(IntPtr hwnd,int field);
        static void AssertPassThrough(DesktopFight view)
        {
            int flags=OverlayStyle(new WindowInteropHelper(view).Handle,-20);
            const int required=0x08000000|0x20|0x80;
            Check(view.IsVisible&&!view.ShowInTaskbar&&!view.ShowActivated&&!view.IsHitTestVisible&&
                !view.Focusable&&view.Topmost&&(flags&required)==required,"nonactivating transparent tool window");
            Check(Elements<CatVisual>(view.Scene).Count()==2,"one pair of cats per desktop");
        }
        static Host ArenaSeat(string dir,bool visiting)
        {
            var h=new Host(dir);
            var s=h.S;var panel=h.Panel;
            s.Hidden=visiting;s.AutoCheck=false;s.Nickname=visiting?"山竹":"桂圆";s.NewItems.Clear();
            s.Skin=visiting?"sun":"leopard";s.Neck=visiting?"n0":"n8";s.Hat=visiting?"h1":"h0";
            s.Effect=visiting?"e3":"e4";s.Prop=visiting?"p3":"p7";
            foreach(var item in Catalog.Cats.Take(visiting?14:27))s.Inventory[item.Id]=2;
            for(int k=0;k<5;k++)s.Inventory[s.Get(k)]=2;
            s.Total=visiting?20480:187444;s.Today=1234;
            h.Pet.Opacity=0;if(!s.Hidden)h.Pet.Show();
            panel.ArenaTestSpeed=5;panel.LoopbackArena=true;panel.ShowActivated=false;panel.ShowInTaskbar=false;panel.Opacity=0;
            panel.Navigate(0);panel.Show();Pump(70);
            return h;
        }
        static bool TextOn(FrameworkElement view,string str)
        {return Elements<TextBlock>(view).Any(t=>t.Text.Contains(str));}
        internal static void ArenaFlow()
        {
            var dir=Path.GetFullPath("work/arena-test-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var a=ArenaSeat(Path.Combine(dir,"home"),false);
            var b=ArenaSeat(Path.Combine(dir,"away"),true);
            var p=a.Panel;var q=b.Panel;
            try{
                Click(p,"对战");Click(p,"我的战力");p.DeskTestShot("arena-lobby");
                Check(TextOn(p,"我的战力")&&TextOn(p,"再敲 736 次 +1"),"power lobby and next threshold");
                a.OnKey();Check(TextOn(p,"再敲 735 次 +1"),"dynamic growth within lobby");
                Click(p,"玩法说明");p.DeskTestShot("arena-help");Click(p,"知道了");
                Click(p,"创建房间");p.DeskTestShot("arena-host");
                Click(p,"在此建房 127.0.0.1");
                var x=p.CurrentRoom;
                Check(x!=null&&x.Code.Length==27&&x.Phase==DuelPhase.Waiting,"created through real controls");
                p.DeskTestShot("arena-wait");
                Click(p,"陪伴");Check(p.CurrentRoom==x&&x.Active,"navigate away retains room");
                a.Pet.OpenFromTest("duel");Pump(70);
                b.TrayCommand("duel");Pump(50);Check(TextOn(q,"桌面对战"),"tray entry");
                Click(q,"加入房间");q.DeskTestShot("arena-join");
                var box=Elements<TextBox>(q).Single(t=>AutomationProperties.GetName(t)=="房间邀请码");
                box.Text="ABC";Click(q,"连接好友");
                Check(q.CurrentRoom==null&&TextOn(q,"邀请码有误"),"bad invitation keeps input open");
                box.Text=x.Code.ToLowerInvariant();Click(q,"连接好友");
                var y=q.CurrentRoom;
                AwaitDuel(()=>y!=null&&x.Phase==DuelPhase.Fighting&&y.Phase==x.Phase&&q.OnBattlefield&&p.OnBattlefield,
                    "both screens fight automatically on join");
                Check(x.Code==""&&x.Me.Look.Skin==y.Other.Look.Skin&&y.Me.Look.Skin==x.Other.Look.Skin,"invitation gone and outfits match");
                Check(!p.IsVisible&&!q.IsVisible&&!a.Pet.IsVisible&&!b.Pet.IsVisible,"no panel or third pet");
                AssertPassThrough(p.Stage);AssertPassThrough(q.Stage);
                int points=x.Me.Power;long tickets=a.S.Tickets;
                var left=a.S.X;var top=a.S.Y;
                a.S.Skin="blue";a.OnKey();
                Check(x.Me.Power==points&&x.Me.Look.Skin=="leopard"&&a.S.Total==187446,"fight snapshot remains fixed while counting");
                Check(!a.S.Hidden&&b.S.Hidden,"no change to profile visibility");
                a.TrayCommand("duel");Pump(90);p.DeskTestShot("arena-match");
                Check(TextOn(p,"正在桌面交手")&&!TextOn(p,"选定"),"no turn controls");
                Click(p,"回到桌面观战");Check(!p.IsVisible&&p.OnBattlefield,"view desktop again");
                AwaitDuel(()=>x.Phase==DuelPhase.Finished&&y.Phase==x.Phase,"complete without any moves",11000);
                Pump(100);p.DeskTestShot("arena-end");q.DeskTestShot("arena-other");
                Check(p.IsVisible&&q.IsVisible&&!p.OnBattlefield&&!q.OnBattlefield,"summary and overlay lifetime");
                Check(a.Pet.IsVisible&&!b.Pet.IsVisible&&!a.S.Hidden&&b.S.Hidden,"restore original pet visibility");
                Check(Math.Abs(left-a.S.X)<2&&Math.Abs(top-a.S.Y)<2,"saved pet position retained");
                Check(x.Won!=y.Won&&TextOn(p,"我方命中")&&TextOn(q,"我方反击"),"opposite results and action counts");
                var home=a.Data.Load();var away=b.Data.Load();
                Check(home.DuelWins+home.DuelLosses==1&&home.DuelWins==away.DuelLosses&&home.DuelLosses==away.DuelWins&&a.S.Tickets==tickets,"one result only");
                Click(q,"再来一局");AwaitDuel(()=>x.PeerReady,"rematch requested");Click(p,"再来一局");
                AwaitDuel(()=>x.Match==2&&y.Match==2&&q.OnBattlefield&&p.OnBattlefield,"rematch agreement");
                a.TrayCommand("duel");Pump(70);
                Click(p,"关闭房间");Click(p,"取消");Check(x.Active,"cancel leaving");
                Click(p,"关闭房间");Click(p,"退出对战");
                AwaitDuel(()=>y.Phase==DuelPhase.Closed,"on disconnect");
                Check(!x.Active&&p.CurrentRoom==null&&!p.OnBattlefield&&!q.OnBattlefield,"both overlays closed");
                q.DeskTestShot("arena-disconnect");Click(q,"回到对战大厅");
                Check(q.CurrentRoom==null&&b.S.DuelWins+b.S.DuelLosses==1,"incomplete rematch not added");
                Click(p,"开始 AI 对练");var solo=p.CurrentRoom;
                Check(solo.IsPractice&&!p.IsVisible&&p.OnBattlefield&&!a.Pet.IsVisible&&solo.Other.Look.Skin!=solo.Me.Look.Skin,"one-click offline spar");
                string skin=solo.Other.Look.Skin;
                AwaitDuel(()=>solo.Phase==DuelPhase.Finished,"spar ended",11000);
                Check(p.IsVisible&&a.Pet.IsVisible&&a.S.DuelWins+a.S.DuelLosses==1,"spar does not change scores");
                p.DeskTestShot("arena-solo");
                Click(p,"再来一局");Check(p.OnBattlefield&&skin!=solo.Other.Look.Skin,"new sparring partner");
                a.TrayCommand("duel");Click(p,"结束对练");
                Click(p,"隐藏到托盘");a.Pet.OpenFromTest("practice");Pump(60);
                Check(p.OnBattlefield&&!p.IsVisible,"pet quick spar without opening the client");
                a.TrayCommand("duel");Click(p,"隐藏到托盘");
                AwaitDuel(()=>!p.OnBattlefield,"hidden spar stopped",11000);
                Check(!p.IsVisible&&a.Pet.IsVisible,"respect explicit tray choice");
                b.TrayCommand("practice");Pump(70);var z=q.CurrentRoom;
                Check(q.OnBattlefield&&z.IsPractice,"tray quick spar");
                b.Cleanup();Check(!z.Active&&!q.OnBattlefield,"hidden room stopped on quit");
                Console.WriteLine("PASS WPF automatic desktop LAN fight, scoring, damage, interruption, visibility, click-through, quick practice, rematch, cleanup");
            }finally{a.Cleanup();b.Cleanup();}
        }
    }
}
