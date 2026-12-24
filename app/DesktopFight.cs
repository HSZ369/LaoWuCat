using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    // A short-lived, non-activating window over the pet's own work area.
    // There is no global input handler or drawing onto the desktop itself.
    internal sealed class DesktopFight:Window
    {
        readonly PetDesktop desktop=new PetDesktop();
        readonly Point anchor;
        readonly LanDuel match;
        readonly int size;
        internal readonly Desk.FightScene Scene;
        readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Render);
        Rect last;
        int lastAreaCheck=-1000,lastTime=-1;
        internal DesktopFight(LanDuel d,PetWindow pet,Desk panel,int petSize)
        {
            match=d;size=petSize;
            Window location=pet.IsVisible?(Window)pet:panel;
            if(!location.IsVisible||location.WindowState==WindowState.Minimized){
                var area=desktop.Current();
                anchor=new Point(area.X+.5*area.Width,area.Y+.5*area.Height);
            }else anchor=new Point(location.Left+.5*location.Width,location.Top+.5*location.Height);
            Title="老吴的猫 · 桌面对战";
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
            WindowStartupLocation=WindowStartupLocation.Manual;
            Background=null;AllowsTransparency=true;ShowActivated=false;ShowInTaskbar=false;
            Topmost=true;Focusable=false;IsHitTestVisible=false;
            Scene=new Desk.FightScene(d.Fight,d.Hosting?d.Me:d.Other,d.Hosting?d.Other:d.Me,d.Hosting,d.IsPractice);
            Content=Scene;Fit();
            timer.Interval=TimeSpan.FromMilliseconds(20);
            timer.Tick+=Paint;
            Loaded+=delegate{if(IsVisible){Paint(null,null);timer.Start();}};
            Closed+=delegate{timer.Stop();timer.Tick-=Paint;Scene.Stop();};
        }
        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            PetDesktop.Configure(this,true);desktop.ReadScale(this);Fit();
        }
        internal static Rect Bounds(Rect area,int size)
        {
            double scale=Math.Min(Math.Min(area.Width/FightMotion.Width,area.Height/FightMotion.Height),
                Math.Min(1.44,Math.Max(.76,size/(double)PetLayout.DefaultSize)));
            double w=FightMotion.Width*scale,h=FightMotion.Height*scale;
            return new Rect(area.Left+(area.Width-w)/2,area.Bottom-h,w,h);
        }
        void Fit()
        {
            var r=Bounds(desktop.Where(anchor),size);
            if(r==last)return;
            last=r;
            double scale=r.Width/FightMotion.Width;
            Scene.LayoutTransform=new ScaleTransform(scale,scale);
            Width=r.Width;Height=r.Height;Left=r.Left;Top=r.Top;
        }
        void Paint(object sender,EventArgs e)
        {
            int t=match.ElapsedMs;
            if(t==lastTime)return;
            if(t-lastAreaCheck>=1000){desktop.ReadScale(this);Fit();lastAreaCheck=t;}
            lastTime=t;Scene.Seek(t);
            if(t>=Scene.Motion.Length)timer.Stop();
        }
    }
}
