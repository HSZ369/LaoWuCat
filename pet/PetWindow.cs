using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    public sealed partial class PetWindow : Window
    {
        public event Action Changed, OpenPanel, OpenSkinGallery, OpenArena, OpenRanks, OpenChats, OpenPractice, OpenCards, Quit;
        public event Action<int> OpenCloset, OpenGames;

        private readonly PetState data;
        private readonly PetChrome ui = new PetChrome();
        private readonly PetDesktop desktop = new PetDesktop();
        private readonly PetMotion motion = new PetMotion();
        private readonly PetMenu menu;
        private PetLayout layout;
        private Rect area;
        private readonly DispatcherTimer timer;
        // Active clock freezes on pause, hide and menus. Pointer timing and
        // notifications are independent so resume never causes a time jump.
        private readonly Stopwatch active = new Stopwatch();
        private readonly Stopwatch real = Stopwatch.StartNew();
        private long lastStep, clickDue, downAt, leaveAt, resizeUntil;
        private bool closed, pressing, dragging, displayQueued, stayed, badgeShown;
        private Point downCursor, downFoot, resizeFoot;
        private int wheel;
        private string notice;
        private long noticeUntil;
        private HwndSource source;

        public PetWindow(PetState data)
        {
            if (data == null) throw new ArgumentNullException("data");
            this.data = data;
            Title = "老吴的猫 · 桌宠";
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.Manual;
            AllowsTransparency = true;
            ShowActivated = false;
            Focusable = false;
            Background = null;
            ShowInTaskbar = false;
            FontFamily = PetChrome.Typeface;
            Content = ui.Stage;

            timer = new DispatcherTimer(DispatcherPriority.Background, Dispatcher);
            timer.Tick += OnTick;
            menu = new PetMenu(data, Command);
            ContextMenu = menu.Menu;
            ContextMenuOpening += delegate
            {
                clickDue = 0;
                menu.Build(desktop.Current());
            };
            ContextMenu.Opened += delegate { SyncClock(); };
            ContextMenu.Closed += delegate { SyncClock(); };
            ui.PauseButton.Click += delegate { Command("pause"); };

            MouseLeftButtonDown += Press;
            MouseLeftButtonUp += Release;
            MouseMove += Drag;
            LostMouseCapture += delegate { if (pressing) EndPress(false); };
            MouseEnter += delegate { leaveAt = 0; ToggleHover(); };
            MouseLeave += delegate { leaveAt = real.ElapsedMilliseconds + 950; Schedule(); };
            PreviewMouseWheel += Zoom;
            IsVisibleChanged += delegate { VisibilityUpdate(); };

            bool saved = PetLayout.Valid(data.X) && PetLayout.Valid(data.Y);
            Point origin = new Point(data.X, data.Y);
            area = saved ? desktop.Where(origin + new Vector(data.Size * .5, data.Size * .6)) : desktop.Current();
            layout = new PetLayout(data.Size, data.ShowCounter, area);
            ApplyLayout(saved ? layout.Foot(origin) : layout.Home(area));
            stayed = data.Stay;
            Topmost = data.OnTop;
            ui.Refresh(data);
            Begin(PetAction.Rest, 8500);
            nextAsk = random.Next(60000, 180001);
            ToggleHover();
            Render();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            PetDesktop.Configure(this, false);
            source = PresentationSource.FromVisual(this) as HwndSource;
            if (source != null) source.AddHook(Messages);
            desktop.ReadScale(this);
            FitScreen(false);
        }

        private IntPtr Messages(IntPtr hwnd, int message, IntPtr w, IntPtr l, ref bool handled)
        {
            if (message == 0x21) // WM_MOUSEACTIVATE
            {
                handled = true;
                return new IntPtr(3); // MA_NOACTIVATE, still deliver mouse input
            }
            if ((message == 0x007E || message == 0x02E0 || message == 0x001A)
                && !closed && !displayQueued) // display, DPI or working area changed
            {
                displayQueued = true;
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    displayQueued = false;
                    if (closed) return;
                    desktop.ReadScale(this);
                    FitScreen(true);
                }), DispatcherPriority.Loaded);
            }
            return IntPtr.Zero;
        }

        private void FitScreen(bool report)
        {
            double x = data.X, y = data.Y;
            int size = data.Size;
            area = desktop.Where(motion.Position);
            layout = new PetLayout(size, data.ShowCounter, area);
            ApplyLayout(motion.Position);
            if (report && (x != data.X || y != data.Y || size != data.Size)) Notify();
        }

        private void ApplyLayout(Point anchor)
        {
            data.Size = layout.Size;
            badgeShown = data.ShowCounter;
            Width = layout.Width;
            Height = layout.Height;
            ui.Arrange(layout);
            motion.Target = layout.Fit(motion.Target, area);
            MoveTo(layout.Fit(anchor, area));
            PositionLaser();
        }

        private void MoveTo(Point anchor)
        {
            motion.Position = anchor;
            Point origin = layout.Origin(anchor);
            if (Left != origin.X) Left = origin.X;
            if (Top != origin.Y) Top = origin.Y;
            // WPF rounds HWND coordinates to device pixels. Persist the real
            // placement, while keeping sub-pixel precision in the integrator.
            data.X = Left;
            data.Y = Top;
        }

        /// <summary>Refresh shared state. Both slider and wheel keep the old foot anchor.</summary>
        public void RefreshPet()
        {
            if (closed) return;
            if (layout.Size != data.Size || badgeShown != data.ShowCounter)
            {
                long now = real.ElapsedMilliseconds;
                if (resizeUntil <= now) resizeFoot = motion.Position;
                resizeUntil = now + 330;
                area = desktop.Where(resizeFoot);
                layout = new PetLayout(data.Size, data.ShowCounter, area);
                ApplyLayout(resizeFoot);
            }
            if (stayed != data.Stay)
            {
                stayed = data.Stay;
                if (stayed && Moving) Begin(PetAction.Rest, 9500);
                else if (!stayed && mode == PetAction.Rest) until = active.ElapsedMilliseconds + 1750;
            }
            if (data.Muted) StopHiss();
            if (data.Paused) clickDue = 0;
            Topmost = data.OnTop;
            if (laser != null) laser.Topmost = data.OnTop;
            ui.Refresh(data);
            SyncClock();
        }

        /// <summary>Return to the lower right of the display under the pointer.</summary>
        public void BringHome()
        {
            if (closed) return;
            resizeUntil = 0;
            area = desktop.Current();
            layout = new PetLayout(data.Size, data.ShowCounter, area);
            Begin(PetAction.Rest, 14000);
            ApplyLayout(layout.Home(area));
            Render();
            Notify();
        }

        private void Notify()
        {
            Action handler = Changed;
            if (handler != null) handler();
        }

        private void Command(string name)
        {
            if (closed || name == null) return;
            if(name.StartsWith("skin:",StringComparison.Ordinal)){
                var cat=Catalog.Find(name.Substring(5));
                if(cat!=null && cat.Group==0 && data.Qty(cat.Id)>0){
                    data.Skin=cat.Id;data.NewItems.Remove(cat.Id);RefreshPet();Notify();Say("今天是"+cat.Name);
                }
                return;
            }
            if(name=="draw"||name=="furnace"){if(OpenGames!=null)OpenGames(name=="draw"?0:1);return;}
            if(name=="cards"){if(OpenCards!=null)OpenCards();return;}
            if(name=="practice"){if(OpenPractice!=null)OpenPractice();return;}
            if(name=="rank"){if(OpenRanks!=null)OpenRanks();return;}
            if(name=="chat"){if(OpenChats!=null)OpenChats();return;}
            if(name=="duel"){if(OpenArena!=null)OpenArena();return;}
            if(name=="new-skins"){if(OpenSkinGallery!=null)OpenSkinGallery();return;}
            if(name=="skins"||name=="closet"){
                if(OpenCloset!=null) OpenCloset(name=="skins"?0:1);
                return;
            }
            switch (name)
            {
                case "panel":
                    Action open = OpenPanel;
                    if (open != null) open();
                    return;
                case "quit":
                    Action quit = Quit;
                    if (quit != null) quit();
                    return;
                case "stay": data.Stay = !data.Stay; break;
                case "pause": data.Paused = !data.Paused; break;
                case "mute": data.Muted = !data.Muted; break;
                case "top": data.OnTop = !data.OnTop; break;
                case "counter": data.ShowCounter = !data.ShowCounter; break;
                default:
                    int value;
                    if (name.StartsWith("size", StringComparison.Ordinal) && Int32.TryParse(name.Substring(4), out value))
                        SetSize(value);
                    else Act(name);
                    return;
            }
            RefreshPet();
            Notify();
        }

        private void SetSize(int size)
        {
            data.Size = Math.Max(PetLayout.MinSize, Math.Min(PetLayout.MaxSize, size));
            RefreshPet();
            ShortNotice("大小  " + data.Size + " px", 930);
            Notify();
        }

        private void Zoom(object sender, MouseWheelEventArgs e)
        {
            if (closed || pressing || ContextMenu.IsOpen ||
                (Keyboard.Modifiers & ModifierKeys.Control) == 0) return;
            e.Handled = true;
            wheel += e.Delta;
            int ticks = wheel / Mouse.MouseWheelDeltaForOneLine;
            wheel %= Mouse.MouseWheelDeltaForOneLine;
            if (ticks != 0) SetSize(data.Size + ticks * 12);
        }

        private void Press(object sender, MouseButtonEventArgs e)
        {
            if (closed || pressing || e.Handled || ui.PauseButton.IsMouseOver || ContextMenu.IsOpen) return;
            e.Handled = true;
            if (e.ClickCount >= 2 && clickDue != 0)
            {
                clickDue = 0;
                Command("panel");
                return;
            }
            if (!desktop.Pointer(out downCursor) || !CaptureMouse()) return;
            clickDue = 0;
            pressing = true;
            dragging = false;
            downAt = real.ElapsedMilliseconds;
            downFoot = motion.Position;
            SyncClock();
        }

        private void Drag(object sender, MouseEventArgs e)
        {
            if (!pressing) return;
            if (e.LeftButton != MouseButtonState.Pressed) { EndPress(false); return; }
            Point cursor;
            if (!desktop.Pointer(out cursor)) return;
            Vector offset = cursor - downCursor;
            if (!dragging && offset.Length < 4) return;
            if (!dragging)
            {
                dragging = true;
                resizeUntil = noticeUntil = 0;
                if (!data.Paused) Begin(PetAction.Rest, 11500);
                else motion.Velocity = new Vector();
            }
            area = desktop.Where(cursor);
            // Cursor capture keeps the drag alive across a monitor seam. Use
            // absolute displacement to avoid accumulating rounding errors.
            MoveTo(layout.Fit(downFoot + offset, area));
            Render();
        }

        private void Release(object sender, MouseButtonEventArgs e)
        {
            if (!pressing) return;
            e.Handled = true;
            EndPress(true);
        }

        private void EndPress(bool click)
        {
            if (!pressing) return;
            bool moved = dragging;
            dragging = pressing = false;
            if (IsMouseCaptured) ReleaseMouseCapture();
            if (closed) return;
            if (moved)
            {
                FitScreen(false);
                Notify();
            }
            else if (click)
            {
                long now = real.ElapsedMilliseconds;
                if (now - downAt >= 480)
                {
                    if (!data.Paused) Act("pat");
                }
                else
                {
                    // Delay only the sound and full hiss. The pressed pose is
                    // immediate, but a double-click opens the panel quietly.
                    clickDue = now + PetDesktop.GetDoubleClickTime();
                }
            }
            SyncClock();
        }

        private void ToggleHover()
        {
            bool hovered = IsMouseOver || leaveAt > real.ElapsedMilliseconds;
            ui.PauseButton.Visibility = data.Paused || (hovered && !pressing)
                ? Visibility.Visible : Visibility.Hidden;
        }

        private void VisibilityUpdate()
        {
            if (closed) return;
            if (!IsVisible)
            {
                clickDue = resizeUntil = leaveAt = 0;
                if (pressing) EndPress(false);
                if (ContextMenu.IsOpen) ContextMenu.IsOpen = false;
            }
            else FitScreen(false);
            SyncClock();
        }

        private void SyncClock()
        {
            if (closed) return;
            bool run = IsVisible && !data.Paused && !pressing && !ContextMenu.IsOpen;
            if (run && !active.IsRunning)
            {
                active.Start();
                lastStep = active.ElapsedMilliseconds;
                PositionLaser();
            }
            else if (!run)
            {
                active.Stop();
                HideLaser();
                StopHiss();
            }
            ToggleHover();
            Render();
            Schedule();
        }

        private void Schedule()
        {
            long now = real.ElapsedMilliseconds;
            bool pending = pressing || clickDue != 0 || leaveAt > now || noticeUntil > now;
            if (closed || !IsVisible || (!active.IsRunning && !pending))
            {
                timer.Stop();
                return;
            }
            long t = active.ElapsedMilliseconds;
            int interval = Moving || t - hitAt < 245 ? 16 :
                pressing || clickDue != 0 || noticeUntil > now || mode == PetAction.Hiss ? 28 :
                mode == PetAction.Rest || mode == PetAction.Sleep ? 83 : 42;
            if (timer.Interval.TotalMilliseconds != interval) timer.Interval = TimeSpan.FromMilliseconds(interval);
            if (!timer.IsEnabled) timer.Start();
        }

        private void OnTick(object sender, EventArgs args)
        {
            if (closed || !IsVisible) { timer.Stop(); return; }
            long now = real.ElapsedMilliseconds;
            if (leaveAt > 0 && now >= leaveAt) { leaveAt = 0; ToggleHover(); }
            if (pressing && !dragging && !data.Paused && now - downAt >= 480) EndPress(true);
            if (clickDue != 0 && now >= clickDue)
            {
                clickDue = 0;
                if (!data.Paused) Act("hiss");
            }
            long t = active.ElapsedMilliseconds;
            double dt = (t - lastStep) * .001;
            lastStep = t;
            if (active.IsRunning && now >= resizeUntil && clickDue == 0) Step(t, dt);
            Render();
            Schedule();
        }

        protected override void OnClosed(EventArgs e)
        {
            closed = true;
            timer.Stop();
            timer.Tick -= OnTick;
            active.Stop();
            if (source != null && !source.IsDisposed) source.RemoveHook(Messages);
            if (ContextMenu.IsOpen) ContextMenu.IsOpen = false;
            if (laser != null) laser.Close();
            StopHiss();
            if (hiss != null) hiss.Dispose();
            base.OnClosed(e);
        }
    }
}
