using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

// Private-window tests run as a separate build. No global input, registry,
// launch-on-startup entries or user profile files are touched.
namespace LaoWuCat
{
    public sealed partial class PetWindow
    {
        private static int checks;
        private static void Check(bool ok, string why)
        {
            ++checks;
            if (!ok) throw new Exception(why);
        }

        private static void GeometryChecks()
        {
            var random = new Random(280653);
            var screens = new[] {
                new Rect(0,0,1920,1040), new Rect(-1253,-420,1253,702),
                new Rect(1000,750,380,372), new Rect(-1150.5, -1020.25,1228.75,775.5)
            };
            foreach (Rect a in screens)
                for (int size = 50; size <= 550; ++size)
                {
                    var layout = new PetLayout(size, size % 2 == 0, a);
                    Check(layout.Size >= 72 && layout.Size <= 480, "size limits");
                    Point pt = new Point(random.Next(-6000,6000), random.Next(-3500,3500));
                    Point foot = layout.Fit(pt,a);
                    Point origin = layout.Origin(foot);
                    Check(Math.Round(origin.X-a.Left,8)>=0 && Math.Round(origin.Y-a.Top,8)>=0 &&
                          Math.Round(origin.X+layout.Width-a.Right,8)<=0 &&
                          Math.Round(origin.Y+layout.Height-a.Bottom,8)<=0, "work area containment");
                    Check((foot-layout.Foot(origin)).Length < .001, "foot round-trip");
                }
            var idle = new PetIdle();
            var last = IdlePose.Stand;
            int[] counts = {1,0,0};
            for (int n = 1; n < 3000; ++n)
            {
                IdlePose p = idle.Next(random);
                Check(p!=last, "duplicate idle selection");
                counts[(int)p]++;
                if ((n+1)%3==0) Check(counts.Distinct().Count()==1, "unbalanced idle mix");
                last = p;
            }
            Check(PetIdle.SleepFrame(false,100,5000)==4 && PetIdle.SleepFrame(true,100,5000)==5, "stand/sit entrance");
            Check(PetIdle.SleepFrame(false,700,5000)==5 && PetIdle.SleepFrame(false,1250,5000)==15, "settling");
            Check(PetIdle.SleepFrame(false,1900,5000)==16, "sleep");
            Check(PetIdle.SleepFrame(false,19000,1360)==15 && PetIdle.SleepFrame(false,19000,700)==14 &&
                  PetIdle.SleepFrame(false,19000,80)==4, "wake stretch");

            foreach (int size in new[]{72,120,180,240,480})
            foreach (int hz in new[]{20,30,60,120})
            foreach (int kind in new[]{0,1,2})
            {
                var m = new PetMotion { Position = new Point(670,274), Target = new Point(-385,935) };
                double lastSpeed = 0, maxStep = 0;
                int mask = 0, mask2 = 0;
                for (int i=0; i<45*hz; ++i)
                {
                    Point p = m.Position;
                    if (m.Advance(1.0/hz,size,kind==2,kind==1)) break;
                    mask |= 1<<(m.Frame(true)-8);
                    mask2 |= 1<<(m.Frame(false)-8);
                    maxStep = Math.Max(maxStep,(m.Position-p).Length);
                    Check(m.Speed <= 880.1 && m.Speed >= 0, "speed finite and bounded");
                    Check((m.Target-m.Position).Length <= (m.Target-p).Length + .001, "monotonic approach");
                    lastSpeed=m.Speed;
                }
                Check((m.Target-m.Position).Length<=Math.Max(5,.035*size), "arrival");
                Check(maxStep<=880.01/hz && lastSpeed>0, "bounded step");
                Check(mask==63 && mask2==15, "all walk frames");
            }
            Console.WriteLine("PASS geometry, 3,000 idle poses, sleep transitions and walk/laser/follow across 20-120 Hz.");
        }

        static void Capture(FrameworkElement element, string name)
        {
            element.UpdateLayout();
            int w=(int)Math.Ceiling(element.ActualWidth), h=(int)Math.Ceiling(element.ActualHeight);
            Check(w>0&&h>0,"capture requires arranged element: "+name);
            var bitmap = new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
            bitmap.Render(element);
            var encoder=new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using(var stream=File.Create(Path.Combine("pet/test-output",name+".png"))) encoder.Save(stream);
        }

        private static void RunFrames(int ms)
        {
            var frame = new DispatcherFrame();
            var end = new DispatcherTimer(DispatcherPriority.Normal);
            end.Interval = TimeSpan.FromMilliseconds(ms);
            end.Tick += delegate { end.Stop(); frame.Continue=false; };
            end.Start();
            Dispatcher.PushFrame(frame);
        }

        private static void GiftChecks()
        {
            Check(Art.GiftNames.Length==36 && GiftWords.Length==36 &&
                  Catalog.Gifts.Length==36 && Art.GiftNames.Distinct().Count()==36,"36 distinct gifts");
            var collection=new DrawingVisual();
            using(DrawingContext sheet=collection.RenderOpen())
            {
                sheet.DrawRectangle(Brushes.FloralWhite,null,new Rect(0,0,780,828));
                for (int i=0;i<36;i++)
                {
                    var state=new PetState { Total=Catalog.Gifts[i].At-1 };
                    Check(!state.HasGift(i),"early gift "+i);
                    Item it=state.Press(DateTime.Now);
                    Check(state.HasGift(i)&&it==Catalog.Gifts[i]&&state.GiftCount()==i+1,"gift trigger "+i);
                    if (i<4)
                    {
                        var old=new PetState { Gifts=1<<i,Total=Catalog.Gifts[i].At-1 };
                        Check(old.HasGift(i)&&old.Press(DateTime.Now)==null,"deduplicate original gift "+i);
                    }
                    DrawingGroup icon=new DrawingGroup();
                    using (DrawingContext dc=icon.Open()) Art.GiftIcon(dc,i);
                    Check(icon.Children.Count==1 && icon.Children[0].IsFrozen,"cached vector "+i);
                    Check(icon.Bounds.Width>46&&icon.Bounds.Height>45, "visible icon "+i);
                    sheet.PushTransform(new TranslateTransform(i%6*130+15,i/6*138+6));
                    sheet.DrawDrawing(icon);
                    var title=new FormattedText(Art.GiftNames[i],CultureInfo.InvariantCulture,FlowDirection.LeftToRight,
                        new Typeface("Microsoft YaHei UI"),13,PetChrome.Ink,1.0);
                    sheet.DrawText(title,new Point(50-title.Width/2,104));
                    sheet.Pop();
                }
            }
            var bitmap=new RenderTargetBitmap(780,828,96,96,PixelFormats.Pbgra32);
            bitmap.Render(collection);
            var encoder=new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using(var stream=File.Create("pet/test-output/gift-sheet.png")) encoder.Save(stream);
            Console.WriteLine("PASS 36 illustrated gifts, precise thresholds, original-save deduplication.");
        }

        private void WindowChecks()
        {
            int changes=0, opened=0, exited=0, albums=0, tables=0;
            OpenCards += delegate { tables++; };
            Changed += delegate { changes++; };
            OpenAlbum += delegate { albums++; };
            OpenPanel += delegate { opened++; };
            Quit += delegate { exited++; };
            Check(!IsVisible&&!timer.IsEnabled, "hidden construction");
            Show();
            RunFrames(120);
            Check(IsVisible&&active.IsRunning&&timer.IsEnabled, "show starts active timer");
            Check(Left>=area.Left && Top>=area.Top && Left+Width<=area.Right+.01 && Top+Height<=area.Bottom+.01, "invalid saved position");
            Command("panel"); Command("quit"); Command("album"); Command("cards");
            Check(opened==1&&exited==1&&albums==1&&tables==1,"event dispatch");
            MoveTo(new Point(area.Left+area.Width*.5,area.Top+area.Height*.65));
            Point initial=motion.Position;
            foreach(int s in new[]{72,100,120,180,240,320,400,480,180})
            {
                data.Size=s;
                RefreshPet();
                Check((motion.Position-layout.Fit(initial,area)).Length<.001, "live size foot anchor");
                Check(Math.Abs(data.X-Left)<.001&&Math.Abs(data.Y-Top)<.001,"saved size position s=" + data.Size + " actual (" + Left + "," + Top + ") persisted (" + data.X + "," + data.Y + ")");
                Check(data.Size==layout.Size,"normalized effective size");
                Say("新装饰解锁 · 小王冠");
                Capture(ui.Stage, "size-"+s);
            }
            Command("size72"); Command("size240"); Command("size180");
            Check(data.Size==180, "menu reset size");
            Command("counter");
            Check(ui.Badge.Visibility==Visibility.Hidden && (motion.Position-initial).Length<.01,"hide badge");
            Command("counter");
            Check(ui.Badge.Visibility==Visibility.Visible,"show badge");
            data.Prop="p3";data.Effect="e1";data.Hat="h1";data.Neck="n0";
            RefreshPet();
            data.Total=0;
            int snapshot=data.Love;
            Act("feed"); Check(data.Love==snapshot+5&&ui.Frame==17,"feed");
            Act("pat"); Check(data.Love==snapshot+8&&ui.Frame==20,"pat");
            Act("pat"); Check(data.Love==snapshot+11&&nextGift==since+4400,"love milestone");
            Step(nextGift,0); // still patting, do not interrupt
            Step(nextGift,0); // now resting, choose a present
            Check(data.Gifts!=0,"automatic gift");
            for(int i=0;i<3;i++)Act("gift");
            Check(data.Gifts==15&&data.GiftCount()==4, "original set complete");
            for(int i=0;i<4;i++)
            {
                Act("gift"+i);
                Check(data.Gift==i&&ui.Frame==22+i,"album replay");
            }
            Capture(ui.Stage,"gift");
            Act("gift35");
            Check(data.Gift==3&&ui.Frame==25, "locked gift stays unavailable");
            data.Total=Catalog.Gifts.Last().At;
            for(int i=4;i<36;i++)
            {
                Command("gift"+i);
                Check(data.Gift==i&&ui.Frame==100+i, "new gift replay "+i);
                since=active.ElapsedMilliseconds-1800;
                Render();
            }
            Check(data.GiftCount()==36&&data.Gifts==15,"all gifts and 4-bit save compatibility");
            Act("gift36");Act("gift-1");Act("gift99999999999999");
            Check(data.Gift==35&&ui.Frame==135,"invalid gift IDs");
            Act("hiss");
            Check(ui.Frame==1&&!hissing,"muted hiss");
            Act("ask");
            since=active.ElapsedMilliseconds-2000;
            Render();
            Check(ui.Frame==7&&ui.Bubble.IsVisible,"ask easter egg");
            Capture(ui.Stage,"ask");
            Act("sleep");
            since=active.ElapsedMilliseconds-4400;
            Render(); Hit();
            Check(mode==PetAction.Sleep&&ui.Frame==16,"explicit nap stays asleep on typing");
            Command("pause");
            Check(data.Paused&&!active.IsRunning&&!timer.IsEnabled, "paused timer");
            long frozen=active.ElapsedMilliseconds;
            int pose=ui.Frame;
            data.Today++;Hit();RunFrames(130);
            Check(active.ElapsedMilliseconds==frozen&&pose==ui.Frame,"paused typing");
            Command("pause");
            Check(active.IsRunning,"resume");
            manual=false;
            Hit();
            Check(mode==PetAction.Rest && ui.Frame>=26, "wake for typing");
            int first=ui.Frame;
            RunFrames(77);
            Hit();
            Check(first!=ui.Frame&&ui.Frame>=26,"alternating taps");
            Capture(ui.Stage,"tap");
            RunFrames(330);
            Check(ui.Frame==5, "typing release seated");
            int sample=0;
            data.Stay=true;
            RefreshPet();
            nextAsk=nextGift=long.MaxValue;
            initial=motion.Position;
            for(int i=0;i<120;i++)
            {
                until=active.ElapsedMilliseconds;
                Step(until,.05);
                Check(!Moving, "stay blocks auto roam");
                if(mode==PetAction.Sleep)
                {
                    since=active.ElapsedMilliseconds-2700;
                    Render();
                    Check(ui.Frame==16, "idle sleep frame");
                    sample|=4;
                    until=active.ElapsedMilliseconds+800;
                    Render();
                    Check(ui.Frame==14, "wake stretch");
                }
                else
                {
                    Render();
                    sample|=ui.Frame==5?2:1;
                }
            }
            Check(sample==7 && (motion.Position-initial).Length<.01,"stand, sit, sleep in place");
            Act("walk");
            RunFrames(350);
            Check((motion.Position-initial).Length>5,"visible walking");
            Command("pause");
            Point frozenPosition=motion.Position;
            RunFrames(100);
            Check((motion.Position-frozenPosition).Length==0,"movement freeze");
            Command("pause");
            Act("follow");
            RunFrames(140);
            Check(mode==PetAction.Follow&&pointerOk,"follow pointer");
            Act("laser");
            if (laser!=null) laser.Opacity=0;
            Check(laser!=null&&laser.IsVisible, "laser active");
            Command("pause");
            Check(!laser.IsVisible, "laser hidden while paused");
            Command("pause");
            Check(laser.IsVisible,"laser restored");
            Hide();
            Check(!laser.IsVisible&&!timer.IsEnabled&&!active.IsRunning,"hide stops everything");
            Show();Act("rest");
            Check(!laser.IsVisible,"laser released");
            BringHome();
            Check((motion.Position-layout.Home(area)).Length<.01,"bring home");
            data.Size=9999;RefreshPet();
            Check(data.Size<=480&&Left+Width<=area.Right+.01&&Top+Height<=area.Bottom+.01,"upper bound at edge");
            data.Size=-10;RefreshPet();Check(data.Size==72,"lower bound");
            data.Size=180;RefreshPet();
            Check(changes>12,"change callbacks");
            menu.Build(area);
            var popup=menu.Menu;
            popup.Visibility=Visibility.Visible;
            popup.Measure(new Size(500,900));
            popup.Arrange(new Rect(popup.DesiredSize));
            Capture(popup,"context");
            Check(popup.Items.Count>=13,"menu available");
            Console.WriteLine("PASS WPF hidden/show, size anchoring, all interactions, 120 pinned idle transitions, typing, pause, resume, laser, menu.");
        }

        [STAThread]
        private static int Main()
        {
            try
            {
                GeometryChecks();
                var app=new Application { ShutdownMode=ShutdownMode.OnExplicitShutdown };
                GiftChecks();
                var profile = new PetState { Muted=true, X=99999,Y=-99999, OnTop=false,Today=1684,Total=99999 };
                var window=new PetWindow(profile) { Opacity=0 };
                try { window.WindowChecks(); }
                finally { window.Close(); app.Shutdown(); }
                Console.WriteLine("PASS {0} assertions.",checks);
                return 0;
            }
            catch(Exception e) { Console.Error.WriteLine(e); return 1; }
        }
    }
}
