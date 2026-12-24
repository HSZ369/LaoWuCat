using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace LaoWuCat
{
    internal enum IdlePose { Stand, Sit, Sleep }

    // Shuffle the three idle behaviors in sets. Each set includes all three
    // and no two consecutive draws are equal, including across set boundaries.
    internal sealed class PetIdle
    {
        private int remaining = 6; // standing is already the initial pose
        private int last = 0;

        internal IdlePose Next(Random random)
        {
            if (remaining == 0) remaining = 7;
            int k;
            do { k = random.Next(3); }
            while ((remaining & (1 << k)) == 0 || k == last);
            remaining &= ~(1 << k);
            last = k;
            return (IdlePose)k;
        }

        internal static int SleepFrame(bool fromSit, long elapsed, long left)
        {
            if (elapsed < 300 && !fromSit) return 4;
            if (elapsed < 980) return 5;
            if (elapsed < 1820) return 15;
            if (left > 1820) return 16;
            if (left > 1250) return 15;
            if (left > 320) return 14;
            return 4;
        }
    }

    // Pet, cursor and camera all use logical pixels. World-space positions are
    // measured at the paws, so changing the canvas or hiding a badge never
    // moves the animal itself unless the monitor edge requires it.
    internal struct PetLayout
    {
        internal const int MinSize = 72, DefaultSize = 180, MaxSize = 480;
        internal readonly int Size;
        internal readonly double Width, Height, BodyY, FootY;
        internal double FootX { get { return Width * .5; } }

        internal PetLayout(int requested, bool badge, Rect work)
        {
            int limit = (int)Math.Floor(Math.Min(work.Width - 12, work.Height - 104));
            Size = Math.Max(MinSize, Math.Min(Math.Min(MaxSize, limit), requested));
            Width = Math.Min(work.Width, Math.Max(128, Size + 12));
            BodyY = 68;
            FootY = BodyY + Size * .94;
            Height = Math.Min(work.Height,
                Math.Ceiling(Math.Max(BodyY + Size + 2, FootY + (badge ? 31 : 3))));
        }

        internal Point Foot(Point origin) { return new Point(origin.X + FootX, origin.Y + FootY); }
        internal Point Origin(Point foot) { return new Point(foot.X - FootX, foot.Y - FootY); }

        internal Point Fit(Point foot, Rect work)
        {
            Point p = Origin(foot);
            return Foot(new Point(Clamp(p.X, work.Left, work.Right - Width),
                                  Clamp(p.Y, work.Top, work.Bottom - Height)));
        }

        internal Point Home(Rect work)
        {
            return Fit(Foot(new Point(work.Right - Width - 32, work.Bottom - Height - 10)), work);
        }

        internal static double Clamp(double v, double a, double b)
        {
            return Math.Max(a, Math.Min(v, b));
        }

        internal static bool Valid(double v)
        {
            return !double.IsNaN(v) && !double.IsInfinity(v) && Math.Abs(v) < 1000000;
        }
    }

    // Integrates real distances. Capping the time step prevents a teleport or
    // an animation burst if the desktop wakes up or the UI thread was blocked.
    internal sealed class PetMotion
    {
        internal Point Position, Target;
        internal bool Right;
        internal double Phase;
        internal Vector Velocity;
        internal double Speed { get { return Velocity.Length; } }
        private double turnTime;

        internal void Reset()
        {
            Velocity = new Vector();
            Phase = turnTime = 0;
        }

        internal bool Advance(double seconds, int size, bool follow, bool laser)
        {
            double dt = PetLayout.Clamp(seconds, 0, .05);
            Vector gap = Target - Position;
            double distance = gap.Length;
            double tolerance = follow ? Math.Max(5, size * .035) : .5;
            if (distance <= tolerance)
            {
                if (!follow) Position = Target;
                Velocity = new Vector();
                return true;
            }
            if (dt <= 0) return false;

            double cruise = follow ? PetLayout.Clamp(size * 3.25, 310, 880) :
                            laser ? PetLayout.Clamp(size * 2.5, 265, 750) :
                                    PetLayout.Clamp(size * .69, 63, 205);
            double acceleration = cruise * (follow ? 5.4 : laser ? 5 : 3.9);
            // Ease in and spend the last few pixels slowing down. Limit the
            // steering impulse too when a cursor abruptly reverses direction.
            double desiredSpeed = Math.Min(cruise, Math.Sqrt(2 * acceleration * distance));
            Vector desired = gap * (desiredSpeed / distance);
            Vector impulse = desired - Velocity;
            double accel = acceleration * dt;
            if (impulse.LengthSquared > accel * accel) impulse *= accel / impulse.Length;
            Velocity += impulse;
            Vector step = Velocity * dt;
            if (Vector.Multiply(step, gap) >= distance * distance) step = gap;
            Position += step;

            bool turn = Math.Abs(Velocity.X) > 9 && (Velocity.X > 0) != Right;
            turnTime = turn ? turnTime + dt : 0;
            if (turnTime >= .072 || (turn && Speed < 45))
            {
                Right = !Right;
                turnTime = 0;
            }

            // One stride is a proportion of body length. Fast pursuits stretch
            // it slightly, so paws do not flicker on a small pet.
            double stride = size * .45 + Math.Max(0, Speed - size * .85) * .18;
            Phase = (Phase + Math.Min(3.1 * dt, step.Length / stride)) % 1;
            return false;
        }

        internal int Frame(bool original)
        {
            return 8 + (int)(Phase * (original ? 6 : 4));
        }
    }

    internal sealed class PetDesktop
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect { public int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)]
        private struct MonitorInfo
        {
            public int Size;
            public NativeRect Bounds, Work;
            public int Flags;
        }

        [DllImport("user32.dll")] private static extern bool GetCursorPos(out NativePoint point);
        [DllImport("user32.dll")] private static extern IntPtr MonitorFromPoint(NativePoint point, int flags);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern bool GetMonitorInfo(IntPtr handle, ref MonitorInfo info);
        [DllImport("user32.dll")] private static extern int GetSystemMetrics(int index);
        [DllImport("user32.dll")] internal static extern uint GetDoubleClickTime();
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLong(IntPtr hwnd, int field);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")] private static extern int SetWindowLong(IntPtr hwnd, int field, int value);

        private double scaleX = 1, scaleY = 1;
        internal PetDesktop()
        {
            double logical = SystemParameters.PrimaryScreenWidth;
            int pixels = GetSystemMetrics(0);
            if (logical > 0 && pixels > 0) scaleX = scaleY = pixels / logical;
        }

        internal void ReadScale(Visual visual)
        {
            PresentationSource source = PresentationSource.FromVisual(visual);
            if (source != null && source.CompositionTarget != null)
            {
                Matrix scale = source.CompositionTarget.TransformToDevice;
                scaleX = scale.M11;
                scaleY = scale.M22;
            }
        }

        internal bool Pointer(out Point pt)
        {
            NativePoint native;
            bool ok = GetCursorPos(out native);
            pt = new Point(native.X / scaleX, native.Y / scaleY);
            return ok;
        }

        internal Rect Where(Point p)
        {
            NativePoint native = new NativePoint
            {
                X = (int)Math.Round(p.X * scaleX),
                Y = (int)Math.Round(p.Y * scaleY)
            };
            IntPtr screen = MonitorFromPoint(native, 2); // MONITOR_DEFAULTTONEAREST
            var info = new MonitorInfo { Size = Marshal.SizeOf(typeof(MonitorInfo)) };
            if (screen != IntPtr.Zero && GetMonitorInfo(screen, ref info))
            {
                var work = info.Work;
                return new Rect(work.Left / scaleX, work.Top / scaleY,
                    (work.Right - work.Left) / scaleX, (work.Bottom - work.Top) / scaleY);
            }
            return SystemParameters.WorkArea;
        }

        internal Rect Current()
        {
            Point p;
            return Pointer(out p) ? Where(p) : SystemParameters.WorkArea;
        }

        // A transparent tool window never takes keyboard focus from the editor.
        // The laser itself is a tiny separate click-through window.
        internal static void Configure(Window window, bool clickThrough)
        {
            IntPtr hwnd = new WindowInteropHelper(window).Handle;
            int exStyle = GetWindowLong(hwnd, -20);
            const int tool = 0x80, noActivate = 0x08000000, transparent = 0x20;
            SetWindowLong(hwnd, -20, exStyle | tool | noActivate | (clickThrough ? transparent : 0));
        }
    }
}
