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
        static Host ArenaSeat(string dir,bool visiting)
        {
            var h=new Host(dir);
            var s=h.S;var panel=h.Panel;
            s.Hidden=true;s.AutoCheck=false;s.NewItems.Clear();
            s.Skin=visiting?"sun":"leopard";s.Neck=visiting?"n0":"n8";s.Hat=visiting?"h1":"h0";
            s.Effect=visiting?"e3":"e4";s.Prop=visiting?"p3":"p7";
            foreach(var item in Catalog.Cats.Take(visiting?14:27))s.Inventory[item.Id]=2;
            for(int k=0;k<5;k++)s.Inventory[s.Get(k)]=2;
            s.Total=visiting?20480:187444;s.Today=1234;
            panel.LoopbackArena=true;panel.ShowActivated=false;panel.ShowInTaskbar=false;panel.Opacity=0;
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
                Click(p,"对战");p.DeskTestShot("arena-lobby");
                Check(TextOn(p,"我的战力")&&TextOn(p,"再敲 736 次 +1"),"power lobby and next threshold");
                a.OnKey();Check(TextOn(p,"再敲 735 次 +1"),"dynamic growth within lobby");
                Click(p,"玩法说明");p.DeskTestShot("arena-help");Click(p,"知道了");
                Click(p,"创建房间");p.DeskTestShot("arena-host");
                Click(p,"在此建房 127.0.0.1");
                var x=p.CurrentRoom;
                Check(x!=null&&x.Code.Length==27&&x.Phase==DuelPhase.Waiting,"created through real controls");
                p.DeskTestShot("arena-wait");
                Click(p,"陪伴");Check(p.CurrentRoom==x&&x.Active,"navigate away retains room");
                b.TrayCommand("duel");Pump(50);Check(TextOn(q,"局域网对战"),"tray entry");
                Click(q,"加入房间");q.DeskTestShot("arena-join");
                var box=Elements<TextBox>(q).Single(t=>AutomationProperties.GetName(t)=="房间邀请码");
                box.Text="ABC";Click(q,"连接好友");
                Check(q.CurrentRoom==null&&TextOn(q,"邀请码有误"),"bad invitation keeps input open");
                box.Text=x.Code.ToLowerInvariant();Click(q,"连接好友");
                var y=q.CurrentRoom;
                AwaitDuel(()=>y!=null&&x.Phase==DuelPhase.Confirm&&y.Phase==x.Phase,"two windows confirmed identities");
                Check(x.Code==""&&x.Me.Look.Skin==y.Other.Look.Skin&&y.Me.Look.Skin==x.Other.Look.Skin,"invitation gone and outfits match");
                a.Pet.OpenFromTest("duel");Pump(80);p.DeskTestShot("arena-ready");
                int points=x.Me.Power;long tickets=a.S.Tickets;
                a.S.Skin="blue";a.OnKey();
                Click(q,"准备开战");AwaitDuel(()=>x.PeerReady,"one side ready");
                Check(x.Me.Power==points&&x.Me.Look.Skin=="leopard"&&x.Phase==DuelPhase.Confirm,"unchanged matchup");
                Click(p,"准备开战");
                AwaitDuel(()=>x.Phase==DuelPhase.Choosing&&y.Phase==x.Phase,"first turn");
                p.DeskTestShot("arena-match");
                for(int i=0;i<5;i++){
                    Click(q,BattleRules.Moves[(i+2)%3]);
                    AwaitDuel(()=>x.PeerLocked,"other player chosen");
                    Check(x.Results.Count==i&&x.Choice==-1,"cannot peek");
                    if(i==0)q.DeskTestShot("arena-locked");
                    Click(p,BattleRules.Moves[i%3]);
                    AwaitDuel(()=>x.Results.Count==i+1&&y.Results.Count==i+1,"reveal");
                    Check(x.Mine==y.Theirs&&x.Theirs==y.Mine,"match score symmetry");
                    if(x.Phase==DuelPhase.Finished)break;
                    if(i==0){Pump(760);p.DeskTestShot("arena-round");}
                    AwaitDuel(()=>x.Phase==DuelPhase.Choosing&&y.Phase==x.Phase,"next turn on both",7200);
                }
                Check(x.Phase==DuelPhase.Finished&&y.Phase==DuelPhase.Finished,"victory");
                Pump(900);p.DeskTestShot("arena-end");q.DeskTestShot("arena-other");
                var home=a.Data.Load();var away=b.Data.Load();
                Check(home.DuelWins+home.DuelLosses==1&&home.DuelWins==away.DuelLosses&&home.DuelLosses==away.DuelWins&&a.S.Tickets==tickets,"only win/loss changed");
                Click(q,"再来一局");Click(p,"再来一局");
                AwaitDuel(()=>x.Match==2&&y.Match==2,"rematch agreement");
                Click(p,"关闭房间");Click(p,"取消");Check(x.Active,"cancel leaving");
                Click(p,"关闭房间");Click(p,"退出对战");
                AwaitDuel(()=>y.Phase==DuelPhase.Closed,"on disconnect");
                Check(!x.Active&&p.CurrentRoom==null,"both closed");
                q.DeskTestShot("arena-disconnect");Click(q,"回到对战大厅");
                Check(q.CurrentRoom==null&&b.S.DuelWins+b.S.DuelLosses==1,"incomplete rematch not added");
                Click(q,"创建房间");Click(q,"在此建房 127.0.0.1");var z=q.CurrentRoom;
                Click(q,"隐藏到托盘");b.Cleanup();Check(!z.Active,"hidden room stopped on quit");
                Console.WriteLine("PASS WPF LAN lobby, main menu, pet, tray, invitation, sealed choices, scoring, save, rematch, disconnect and shutdown");
            }finally{a.Cleanup();b.Cleanup();}
        }
    }
}
