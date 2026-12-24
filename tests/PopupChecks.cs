#if TEST
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;

namespace LaoWuCat
{
    partial class Checks
    {
        [DllImport("user32.dll",EntryPoint="GetWindowLongW")]
        static extern int PopupStyle(IntPtr handle,int field);
        static void CheckPopupWindow(Window w)
        {
            Pump(40);
            Check(w!=null&&w.IsVisible&&w.Owner==null&&!w.ShowInTaskbar&&w.Topmost&&w.Opacity==0,"independent topmost notification hidden in test runs");
            int flags=PopupStyle(new WindowInteropHelper(w).Handle,-20);
            Check(!w.ShowActivated&&!w.Focusable&&!w.IsActive&&w.IsHitTestVisible&&
                (flags&0x08000080)==0x08000080&&(flags&0x20)==0,"nonactivating clickable tool window");
            Check(Elements<Button>(w).All(t=>!t.Focusable&&!t.IsTabStop),"notification does not accept keyboard input");
            var desktop=new PetDesktop();desktop.ReadScale(w);
            var area=desktop.Where(new Point(w.Left+w.Width/2,w.Top+w.Height/2));
            area.Inflate(1,1);
            Check(area.Contains(new Rect(w.Left,w.Top,w.Width,w.Height)),"notification fits the display working area");
        }
        internal static void PopupTests()
        {
            var friend=new LanPlayer{Id="ed4ac301",Name="奶茶猫今天也在认真敲键盘",Skin="sun",Power=726};
            var b=new LanPlayer{Id="p2",Name="云团",Skin="tux"};
            var c=new LanPlayer{Id="p3",Name="蓝莓",Skin="berry"};
            var me=new LanPlayer{Id="self",Name="我家橘猫",Skin="orange"};
            int tab=-1,chosen=-1,calls=0,reads=0,extra=0;
            Func<int,RankRow[]> data=period=>{
                tab=period;reads++;
                return new[]{
                    new RankRow{Place=1,Player=friend,Count=period==2?999999999999L:15879},
                    new RankRow{Place=2,Player=b,Count=13671},new RankRow{Place=2,Player=c,Count=13671},
                    new RankRow{Place=4,Player=me,Count=8796+period+extra}
                };
            };
            using(var alerts=new LanPopups()){
                Func<string,bool> text=label=>Elements<TextBlock>(alerts.VisiblePopup).Any(t=>t.Text.Contains(label));
                Action<int> open=value=>{chosen=value;Check(!alerts.HasRank,"close before opening the full ranking");};
                Action<bool> reply=yes=>{calls+=yes?10:1;Check(!alerts.HasInvite,"close before replying");};
                alerts.ShowRank(me.Id,data,open);
                CheckPopupWindow(alerts.VisiblePopup);
                Check(alerts.HasRank&&!alerts.HasInvite&&tab==0&&text("15,879")&&text("第 4 名")&&text("8,796"),"daily top three plus local rank");
                Check(Elements<Image>(alerts.VisiblePopup).Count()==3&&
                    Elements<TextBlock>(alerts.VisiblePopup).Count(t=>t.Text=="2")==2,"three portraits and tied positions");
                Click(alerts.VisiblePopup,"周榜");Check(tab==1&&text("8,797"),"week rank and exact count");
                extra=1000;Pump(1730);
                Check(tab==1&&text("9,797"),"live refresh on selected tab within two seconds");
                Click(alerts.VisiblePopup,"总榜");Check(tab==2&&text("999,999,999,999"),"large total is not rounded");
                Click(alerts.VisiblePopup,"查看完整排行榜");
                Check(chosen==2&&alerts.VisiblePopup==null,"selected tab handed off");
                int stopped=reads;Pump(1630);
                Check(reads==stopped,"closed ranking stops polling");
                alerts.ShowRank(me.Id,data,open);
                var rank=alerts.VisiblePopup;
                alerts.ShowInvite(friend,reply);
                CheckPopupWindow(alerts.VisiblePopup);
                Check(alerts.HasInvite&&!alerts.HasRank&&!rank.IsVisible&&text(friend.Name)&&text("#ED4A")&&text("726")&&text("自动开打"),"full nickname, temporary id and invitation priority");
                var invite=alerts.VisiblePopup;
                alerts.ShowRank(me.Id,data,open);alerts.Message("稍后再试");alerts.HideRank();
                Check(invite==alerts.VisiblePopup,"invitation keeps priority");
                var accept=Elements<Button>(invite).Single(t=>AutomationProperties.GetName(t)=="同意");
                Click(invite,"同意");
                accept.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check(calls==10&&alerts.VisiblePopup==null,"accepted once even after a repeated event");
                alerts.ShowInvite(friend,reply);Click(alerts.VisiblePopup,"拒绝");
                alerts.ShowInvite(friend,reply);Click(alerts.VisiblePopup,"关闭");
                alerts.ShowInvite(friend,reply);alerts.VisiblePopup.Close();
                Check(calls==13&&alerts.VisiblePopup==null,"reject and both user-close paths decline exactly once");
                alerts.ShowInvite(friend,reply);alerts.HideInvite();
                Check(calls==13&&!alerts.HasInvite,"withdrawn invitation disappears silently");
                alerts.ShowRank(me.Id,i=>new RankRow[0],open);Pump(40);
                Check(text("暂无")&&text("暂未上榜"),"empty ranking");
                alerts.HideRank();Check(!alerts.HasRank&&chosen==2,"hide ranking silently");
                alerts.Message("对方拒绝了约战");CheckPopupWindow(alerts.VisiblePopup);
                Check(text("拒绝了约战"),"short message visible with no main window");
                Click(alerts.VisiblePopup,"关闭");
                alerts.ShowInvite(friend,reply);alerts.Dispose();alerts.Message("忽略");
                Check(alerts.VisiblePopup==null&&calls==13,"disposing the service is silent and permanent");
            }
            Console.WriteLine("PASS independent LAN invitation, message and top-three ranking notifications");
        }
    }
}
#endif
