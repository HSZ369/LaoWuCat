using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
namespace LaoWuCat
{
    partial class Checks
    {
        public static IEnumerable<T> Elements<T>(DependencyObject root) where T:DependencyObject
        {
            if(root is T)yield return (T)root;
            for(int i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)
                foreach(var element in Elements<T>(VisualTreeHelper.GetChild(root,i)))yield return element;
        }
        public static void Click(FrameworkElement root,string label)
        {
            root.UpdateLayout();
            var button=Elements<Button>(root).FirstOrDefault(b=>AutomationProperties.GetName(b)==label&&b.IsEnabled);
            Check(button!=null,"missing or disabled button "+label);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Pump(60);
        }
        public static void Walkthrough()
        {
            var dir=Path.GetFullPath("work/walkthrough-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var h=new Host(dir);var s=h.S;var p=h.Panel;
            try{
                // Run normal controls and layout without taking over the desktop.
                // Only test-injected counter changes may affect the fixture.
                h.Counter.Released-=h.OnKey;
                s.AutoCheck=false;
                p.ShowActivated=false;p.ShowInTaskbar=false;p.Opacity=0;
                h.Pet.Opacity=0;
                h.Start(false);Pump(140);
                Check(p.IsVisible&&h.Pet.IsVisible&&h.Counter.Active,"automatic counting on first open");
                var nick=Elements<TextBox>(p).Single(t=>AutomationProperties.GetName(t)=="玩家昵称");
                nick.Text="小汤圆";Click(p,"仅保存昵称");
                Check(!s.LanEnabled&&s.Nickname=="小汤圆","offline naming and no automatic sharing");
                Check(Elements<TextBlock>(p).Any(t=>t.Text==Desk.CountNotice),"visible count notice");
                Click(p,"打字记录  ›");
                Check(Elements<TextBlock>(p).Any(t=>t.Text=="近 7 天"),"journal from homepage");
                Click(p,"陪伴");
                Click(p,"隐藏桌宠");Check(!h.Pet.IsVisible&&h.Counter.Active,"pet hidden while counting");
                Click(p,"显示桌宠");Check(h.Pet.IsVisible,"pet restored");
                Click(p,"迷你计数窗");Check(s.Mini&&p.Width<330,"compact mode");
                Click(p,"展开小窗");Check(!s.Mini,"expand");
                Click(p,"隐藏到托盘");Check(!p.IsVisible&&h.Pet.IsVisible&&h.Counter.Active,"tray hide");
                h.Pet.OpenFromTest("skins");Pump(100);Check(p.IsVisible,"menu reopen");
                Click(p,"英短蓝猫");Click(p,"换上");
                Check(s.Skin=="blue","apply another cat");
                h.Pet.OpenFromTest("skin:orange");Pump();Check(s.Skin=="orange","swap from right click");
                h.Pet.OpenFromTest("skin:red");Check(s.Skin=="orange","reject locked");
                WardrobeFlow(h);
                h.Pet.OpenFromTest("closet");Pump();
                Click(p,"小豆芽");Click(p,"去抽奖");Click(p,"抽 1 次");Pump(950);
                Check(s.Tickets==2&&s.Draws==1&&s.Recent.Count==1,"draw button");
                Click(p,"返回扭蛋机");
                s.Total=799;s.Today=799;h.Open(2,0);Pump();
                Func<bool> canDrawTen=()=>Elements<Button>(p).Any(b=>AutomationProperties.GetName(b)=="抽 10 次"&&b.IsEnabled);
                Check(s.Tickets==9&&!canDrawTen()&&Elements<TextBlock>(p).Any(t=>t.Text=="再敲 1 次获得下一张券"),
                    "nine tickets leave the ten-draw button disabled");
                h.OnKey();Pump(100);
                Check(s.Tickets==10&&canDrawTen()&&h.Data.Load().Tickets==10&&
                    Elements<TextBlock>(p).Any(t=>t.Text=="再敲 100 次获得下一张券"),"800th key enables and saves the tenth ticket");
                Click(p,"抽 10 次");Pump(1250);p.DeskTestShot("ten");
                Check(s.Tickets==0&&s.Draws==11&&s.Recent.Count==11&&h.Data.Load().Tickets==0,
                    "exact ten-ticket payment persisted");
                Click(p,"返回扭蛋机");
                Check(!canDrawTen()&&!Elements<Button>(p).Any(b=>AutomationProperties.GetName(b)=="抽 1 次"&&b.IsEnabled),
                    "no draw button stays enabled with an empty balance");
                s.Total=9999;s.Today=9999;h.Open(2,0);Pump();
                Check(s.Tickets==91&&Elements<TextBlock>(p).Any(t=>t.Text=="再敲 1 次获得下一张券"),"last step on lottery page");
                h.OnKey();Pump();
                Check(s.Tickets==92&&Elements<TextBlock>(p).Any(t=>t.Text=="再敲 100 次获得下一张券"),
                    "ticket granted at 10000 and progress reset");
                Check(Elements<TextBlock>(p).Any(t=>t.Text.Contains("解锁礼物")&&t.Text.Contains("抽奖券 +1")),
                    "simultaneous gift and ticket notice survives page refresh");
                Click(p,"规则说明  ›");
                Check(Elements<TextBlock>(p).Any(t=>t.Text=="累计每敲 100 次，获得 1 张抽奖券"),"updated lottery rules");
                p.DeskTestShot("rules");Click(p,"知道了");
                s.Inventory["blue"]=15;s.Inventory["orange"]=2;
                h.Pet.OpenFromTest("furnace");Pump(100);
                Click(p,"一键填充");Click(p,"开始融合    3 / 3");p.DeskTestShot("confirm");Click(p,"取消");
                Check(s.Qty("blue")==15,"cancel unchanged");
                Click(p,"开始融合    3 / 3");Click(p,"确认融合");Pump(1200);p.DeskTestShot("won");
                Check(s.Qty("blue")==12&&Catalog.Find(s.Recent[0]).Rank==1&&s.Tickets==92,"fusion accounting");
                Click(p,"返回熔炉");Click(p,"查看可得皮肤  ›");p.DeskTestShot("options");Click(p,"返回");
                h.Pet.OpenFromTest("closet");Pump();
                s.Give(Catalog.Find("h1"));h.Open(1,1);Pump();Click(p,"小王冠");Click(p,"换上");Check(s.Hat=="h1","hat on");
                Click(p,"我的搭配");Click(p,"保存当前搭配");Check(s.Looks.Count==1,"outfit saved");p.DeskTestShot("looks");
                Click(p,"取下所有装饰");Check(s.Hat=="","remove");Click(p,"我的搭配");Click(p,"换上搭配");Check(s.Hat=="h1","restore");
                Click(p,"图鉴");Click(p,"爪印来信");Click(p,"让它叼来");Check(s.Gift==4,"replay gift");
                Click(p,"打字记录");Click(p,"设置");
                var slider=Elements<Slider>(p).Single();slider.Value=318;Pump();
                Check(s.Size==318,"slider event");
                Click(p,"恢复默认");Check(s.Size==180,"button size default");
                var scroll=Elements<ScrollViewer>(p).First();scroll.ScrollToBottom();Pump(120);
                Check(scroll.VerticalOffset>400,"settings scroll");p.DeskTestShot("settings-bottom");
                Click(p,"静音 已关闭");Check(s.Muted,"muted via settings");
                Check(Elements<ScrollViewer>(p).First().VerticalOffset>400,"scroll preserved");
                Click(p,"版本与公告  ›");Click(p,"返回设置");
                Click(p,"陪伴");Click(p,"摸摸头");Check(s.Love==3,"pet interaction");
                h.Pet.OpenFromTest("album");Pump();Check(Elements<Button>(p).Any(b=>AutomationProperties.GetName(b)=="打字记录"),"album menu entry");
                h.TrayCommand("toggle");Checks.Check(s.Hidden,"tray toggle");h.TrayCommand("home");Checks.Check(h.Pet.IsVisible&&!s.Hidden,"tray restore");
                h.TrayCommand("journal");Pump();
                Check(h.Counter.Active&&Elements<TextBlock>(p).Any(t=>t.Text=="近 7 天"),"tray journal");
                long previous=s.Today;
                h.OnKey();
                Check(s.Today==previous+1&&Elements<TextBlock>(p).Any(t=>t.Text=="合计  "+s.Today.ToString("N0",System.Globalization.CultureInfo.InvariantCulture)+"  次"),"live weekly graph");
                Check(Elements<TextBlock>(p).Any(t=>t.Text=="再敲 "+s.UntilTicket+" 次获得下一张券"),"live ticket progress beside typing chart");
                h.Pet.RealCapture(s);
                h.Save();var saved=h.Data.Load();
                Check(saved.Draws==s.Draws&&saved.Tickets==s.Tickets&&saved.UntilTicket==s.UntilTicket&&
                    saved.Qty("blue")==s.Qty("blue")&&saved.Looks.Count==1&&saved.Size==s.Size&&saved.Muted,"restart persistence");
                Console.WriteLine("PASS live WPF interaction walkthrough "+Assertions+" assertions");
            }finally{h.Cleanup();}
        }
    }
    public partial class PetWindow
    {
        internal void OpenFromTest(string name){Command(name);}
        internal void RealCapture(PetState s)
        {
            s.Skin="blue";s.Hat="h1";s.Neck="n0";s.Prop="p0";s.Effect="e0";s.Total=85200;s.Size=270;
            RefreshPet();Act("rest");Hit();
            Checks.Pump(65);
            Take("tap");
            Act("gift35");Checks.Pump(380);Take("key-gift");
            Act("sleep");Checks.Pump(1950);Take("sleep");
            s.Size=72;RefreshPet();Act("gift10");Checks.Pump(380);Take("tiny");
            s.Size=480;RefreshPet();Act("gift9");Checks.Pump(380);Take("large");
            menu.Build(area);var popup=menu.Menu;
            popup.Visibility=Visibility.Visible;
            popup.Measure(new Size(500,950));popup.Arrange(new Rect(popup.DesiredSize));
            Checks.Capture(popup,"work/menu",(int)popup.DesiredSize.Width,(int)popup.DesiredSize.Height);
            menu.Tray(area);popup.Measure(new Size(500,950));popup.Arrange(new Rect(popup.DesiredSize));
            Checks.Capture(popup,"work/tray",(int)popup.DesiredSize.Width,(int)popup.DesiredSize.Height);
        }
        void Take(string name){Checks.Capture(ui.Stage,"work/pet-"+name,(int)Math.Ceiling(Width),(int)Math.Ceiling(Height));}
    }
}
