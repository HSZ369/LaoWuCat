using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LaoWuCat
{
    public sealed partial class PetWindow
    {
        private enum PetAction { Rest, Walk, Sleep, Laser, Follow, Feed, Pat, Gift, Ask, Hiss }

        public event Action OpenAlbum;
        internal static readonly string[] GiftNames = Art.GiftNames;
        private static readonly string[] GiftWords =
        {
            "线头归你，球归我", "它说它会游泳", "路上捡的，送你", "抓到了！是假鼠",
            "盖了爪印，亲笔的", "夹住今天的秋天", "里面藏了场彩虹", "松鼠让我捎给你",
            "甜的那颗留给你", "咦，鱼里是红豆", "给你的夏天降降温", "别把桃子捏扁啦",
            "贴耳朵听，有海浪", "这颗星星会游泳", "等你写一封回信", "船长，出发喵！",
            "看，大鱼在天上", "风路过时会唱歌", "给你扇一点晚风", "这盏灯等你回家",
            "这局换你先玩", "翻面还有一首歌", "这颗按键归我拍", "一边一只小耳朵",
            "从山洞一路叼回来", "指针一直朝着家", "这点时间陪我吧", "把噩梦都拦住了",
            "戴上还认得我吗", "第一千次折好啦", "送给今天的冠军", "上来，一起看云",
            "倒数三二一，喵！", "趁它还亮，许愿", "北极光，双人票", "城门一开，全是猫"
        };
        private readonly Random random = new Random();
        private readonly PetIdle idle = new PetIdle();
        private bool sitting, sleepFromSit;
        private long glanceAt;
        private PetAction mode;
        private long since, until, nextGift = 95000, nextAsk, catchUntil;
        private bool manual, reached, pointerOk = true, followsLeft;
        private long hitAt = -5000, lastKey = -5000;
        private bool tapRight, queuedTap;
        private Window laser;
        private SoundPlayer hiss;
        private bool hissing;
        private bool Moving { get { return mode == PetAction.Walk || mode == PetAction.Laser || mode == PetAction.Follow; } }

        public void Say(string message)
        {
            ShortNotice(message, 3450);
        }

        private void ShortNotice(string message, int duration)
        {
            if (closed) return;
            notice = message;
            noticeUntil = String.IsNullOrWhiteSpace(message) ? 0 : real.ElapsedMilliseconds + duration;
            Render();
            Schedule();
        }

        public void Hit()
        {
            if (closed || !IsVisible) return;
            ui.UpdateNumber(data.Today);
            if (data.Paused || pressing || ContextMenu.IsOpen) return;
            long t = active.ElapsedMilliseconds;
            if ((mode == PetAction.Walk || mode == PetAction.Ask || mode == PetAction.Sleep) && !manual)
                Begin(PetAction.Rest, 8000);
            if (mode == PetAction.Rest)
            {
                sitting = true;
                until = Math.Max(until, t + 5000);
            }
            lastKey = t;
            // All strokes have already been counted. Only merge visual taps
            // from very fast bursts, keeping alternate paws readable.
            if (t - hitAt >= 58) Strike(t);
            else queuedTap = true;
            Render();
            Schedule();
        }

        private void Strike(long t)
        {
            tapRight = !tapRight;
            hitAt = t;
            queuedTap = false;
        }

        public void Act(string action)
        {
            if (closed || String.IsNullOrEmpty(action)) return;
            if (action == "album")
            {
                Action open = OpenAlbum ?? OpenPanel;
                if (open != null) open();
                return;
            }
            PetAction kind;
            int duration;
            int replay = -1;
            if (action.Length > 4 && action.StartsWith("gift", StringComparison.Ordinal))
            {
                if (!Int32.TryParse(action.Substring(4), System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out replay) ||
                    replay < 0 || replay >= GiftNames.Length) return;
                if (!data.HasGift(replay)) { Say("这件礼物还没解锁"); return; }
                action = "gift";
            }
            switch (action)
            {
                case "feed": kind = PetAction.Feed; duration = 3500; break;
                case "pat": kind = PetAction.Pat; duration = 3500; break;
                case "gift": kind = PetAction.Gift; duration = 4900; break;
                case "laser": kind = PetAction.Laser; duration = 20000; break;
                case "follow": kind = PetAction.Follow; duration = 30000; break;
                case "walk": kind = PetAction.Walk; duration = 24000; break;
                case "sleep": kind = PetAction.Sleep; duration = 60000; break;
                case "ask": kind = PetAction.Ask; duration = 4250; break;
                case "hiss": kind = PetAction.Hiss; duration = 3150; break;
                case "rest": kind = PetAction.Rest; duration = 12000; break;
                default: return;
            }
            clickDue = noticeUntil = resizeUntil = 0;
            bool resumed = data.Paused && kind != PetAction.Rest;
            if (resumed)
            {
                data.Paused = false;
                ui.Refresh(data);
            }
            Begin(kind, duration);
            manual = true;
            nextAsk = since + random.Next(60000, 180001);
            bool changed = resumed;
            if (kind == PetAction.Feed || kind == PetAction.Pat)
            {
                int old = data.Love;
                data.Love = Math.Min(100, old + (kind == PetAction.Feed ? 5 : 3));
                if (old / 10 != data.Love / 10) nextGift = since + 4400;
                changed = true;
            }
            if (kind == PetAction.Gift)
            {
                ChooseGift(replay);
                changed = true;
            }
            if (kind == PetAction.Hiss && !data.Muted && IsVisible) PlayHiss();
            SyncClock();
            if (changed) Notify();
        }

        private void ChooseGift(int replay)
        {
            data.Gift = replay;
            if (replay >= 0) return;
            data.Gift = random.Next(4);
            // Scavenging is an alternative to typing for the original set
            // only. Prefer anything still missing through both routes.
            for (int i = 0; i < 4 && data.HasGift(data.Gift); ++i)
                data.Gift = (data.Gift + 1) % 4;
            data.Gifts |= 1 << data.Gift;
            nextGift = since + random.Next(150000, 300000);
        }

        private void Begin(PetAction action, int duration)
        {
            if (mode == PetAction.Hiss) StopHiss();
            HideLaser();
            mode = action;
            if (action == PetAction.Rest)
            {
                sitting = ui.Frame >= 17 || (ui.Frame >= 5 && ui.Frame <= 7);
                glanceAt = random.Next(1800, 4700);
            }
            if (action == PetAction.Sleep) sleepFromSit = sitting && ui.Frame >= 5 && ui.Frame <= 7;
            since = active.ElapsedMilliseconds;
            until = since + duration;
            hitAt = lastKey = -5000;
            queuedTap = reached = manual = false;
            catchUntil = 0;
            motion.Reset();
            area = desktop.Where(motion.Position);
            MoveTo(layout.Fit(motion.Position, area));
            if (action == PetAction.Walk || action == PetAction.Laser) ChooseTarget();
            else if (action == PetAction.Follow)
            {
                Point pointer;
                followsLeft = !desktop.Pointer(out pointer) || pointer.X >= motion.Position.X;
                Aim();
            }
        }

        private void NextIdle()
        {
            if (!data.Stay && !IsMouseOver && !sitting && random.Next(3) == 0)
            {
                Begin(PetAction.Walk, 24000);
                return;
            }
            IdlePose next = idle.Next(random);
            if (next == IdlePose.Sleep)
                Begin(PetAction.Sleep, random.Next(13000, 27500));
            else
            {
                Begin(PetAction.Rest, random.Next(6500, 14500));
                sitting = next == IdlePose.Sit;
            }
        }

        private void ChooseTarget()
        {
            Point current = motion.Position;
            bool chase = mode == PetAction.Laser;
            double size = layout.Size;
            for (int i = 0; i < 10; i++)
            {
                // Wander close to the current desktop "floor". A laser game,
                // by contrast, may use the entire visible working area.
                double x = chase ? area.X + random.NextDouble() * area.Width :
                    current.X + (random.Next(2) == 0 ? -1 : 1) * size * (1.5 + random.NextDouble() * 2.75);
                double y = chase ? area.Y + random.NextDouble() * area.Height :
                    current.Y + (random.NextDouble() - .4) * size * .42;
                motion.Target = layout.Fit(new Point(x, y), area);
                if ((motion.Target - current).Length >= Math.Min(size * 1.1, 240)) break;
            }
            if (Math.Abs(motion.Target.X - current.X) > 6) motion.Right = motion.Target.X > current.X;
            motion.Reset();
            PositionLaser();
        }

        private void Aim()
        {
            Point p;
            pointerOk = desktop.Pointer(out p);
            if (!pointerOk) { motion.Reset(); return; }
            area = desktop.Where(p);
            double standOff = layout.Width * .5 + 15;
            // Keep the cursor clear of the cat's silhouette, with hysteresis
            // so it does not dart back and forth when a pointer quivers.
            if (p.X < area.Left + standOff * 1.7) followsLeft = false;
            else if (p.X > area.Right - standOff * 1.7) followsLeft = true;
            motion.Target = layout.Fit(new Point(p.X + (followsLeft ? -standOff : standOff),
                p.Y + layout.Size * .50), area);
        }

        private void Step(long t, double dt)
        {
            if (queuedTap && t - hitAt >= 58) Strike(t);
            if ((mode == PetAction.Rest || mode == PetAction.Walk) && t - lastKey > 3700)
            {
                if (t >= nextGift)
                {
                    Begin(PetAction.Gift, 4900);
                    ChooseGift(-1);
                    Notify();
                    return;
                }
                if (t >= nextAsk)
                {
                    Begin(PetAction.Ask, 4250);
                    nextAsk = since + random.Next(60000, 180001);
                    return;
                }
            }
            if (t >= until)
            {
                if (mode == PetAction.Rest) NextIdle();
                else if (mode == PetAction.Sleep) Begin(PetAction.Rest, 3600);
                else Begin(PetAction.Rest, random.Next(6800, 15000));
                return;
            }
            if (!Moving) return;
            bool follow = mode == PetAction.Follow, chasing = mode == PetAction.Laser;
            if (chasing)
            {
                if (catchUntil != 0)
                {
                    if (t < catchUntil) return;
                    catchUntil = 0;
                    ChooseTarget();
                }
                if (t - since < 390) return;
            }
            if (follow)
            {
                Aim();
                if (!pointerOk) return;
                if (reached && (motion.Position - motion.Target).Length < Math.Max(12, layout.Size * .08))
                    return;
            }
            // Hovering an idle wanderer gives the user a chance to catch it.
            if (mode == PetAction.Walk && IsMouseOver && !manual)
            {
                Begin(PetAction.Rest, 8500);
                return;
            }
            reached = motion.Advance(dt, layout.Size, follow, chasing);
            Point anchor = motion.Position;
            if (!follow || area.Contains(anchor))
                anchor = layout.Fit(anchor, area);
            else
            {
                // Follow across displays. A disconnected monitor or virtual
                // gap should never strand a pet in invisible desktop space.
                Rect near = desktop.Where(anchor);
                if (!near.Contains(anchor)) anchor = layout.Fit(anchor, area);
            }
            MoveTo(anchor);
            if (!reached) return;
            if (chasing)
            {
                catchUntil = t + 690;
                HideLaser();
            }
            else if (follow) motion.Right = followsLeft;
            else Begin(PetAction.Rest, random.Next(6200, 14000));
        }

        private void Render()
        {
            long t = active.ElapsedMilliseconds, realTime = real.ElapsedMilliseconds, elapsed = Math.Max(0, t - since);
            long afterHit = t - hitAt;
            double size = layout.Size, y = 0, x = 0;
            double scale = 1 + .007 * Math.Sin(t * .00259);
            double love = 0;
            double tap = afterHit < 215 ? Math.Sin(Math.PI * (.14 + .86 * afterHit / 215.0)) : 0;
            int frame = 4;
            string speech = null;
            switch (mode)
            {
                case PetAction.Rest:
                    if (t - lastKey < 1100)
                    {
                        frame = afterHit < 135 ? (tapRight ? 27 : 26) : 5;
                        scale = 1 - tap * .014;
                        x = (tapRight ? 1 : -1) * size * tap * .006;
                    }
                    else if (sitting)
                    {
                        long look = elapsed - glanceAt;
                        frame = look < 0 || look > 1850 ? 5 : look < 450 || look > 1470 ? 6 : 7;
                        if (elapsed < 310) scale -= .015 * Math.Sin(Math.PI * elapsed / 310.0);
                    }
                    else if (elapsed >= glanceAt && elapsed < glanceAt + 2200) frame = 0;
                    break;
                case PetAction.Follow:
                case PetAction.Walk:
                case PetAction.Laser:
                    if (mode == PetAction.Follow && !pointerOk)
                    {
                        frame = 5;
                        speech = "暂时读不到鼠标位置";
                    }
                    else if (mode == PetAction.Laser && (catchUntil != 0 || elapsed < 390))
                    {
                        frame = 14;
                        scale = .993 + .007 * Math.Cos(elapsed * .016);
                    }
                    else if (mode == PetAction.Follow && reached) frame = 5;
                    else
                    {
                        frame = motion.Frame(data.Skin == "orange");
                        // Two small weight shifts per stride. Paw contact stays
                        // on the baseline independent of update frequency.
                        double swing = .5 - .5 * Math.Cos(motion.Phase * 4 * Math.PI);
                        scale = .997 + swing * .008;
                        y = -swing * size * (mode == PetAction.Laser ? .009 : .004);
                    }
                    break;
                case PetAction.Sleep:
                    frame = PetIdle.SleepFrame(sleepFromSit, elapsed, until - t);
                    scale = 1 + .012 * Math.Sin(elapsed * .00196);
                    if (frame == 14) scale -= .024 * Math.Sin(Math.PI * (until - t - 320) / 930.0);
                    break;
                case PetAction.Feed:
                    frame = elapsed < 450 ? 17 : elapsed < 1850 ? 18 : 19;
                    if (elapsed < 1850) scale = .994 + .009 * Math.Cos(elapsed * .019);
                    speech = elapsed < 1850 ? "开饭啦！" : data.Love < 50 ? "还有一条吗？" : "老吴，分你一口";
                    break;
                case PetAction.Pat:
                    frame = (elapsed / 820) % 2 == 0 ? 20 : 21;
                    love = elapsed % 1150 / 1150.0;
                    scale = 1 + .012 * Math.Sin(elapsed * .00766);
                    speech = elapsed > 1650 ? "♥ 好感度 " + data.Love : data.Love < 30 ? "再挠挠下巴～" : "最喜欢老吴了";
                    break;
                case PetAction.Gift:
                    int id = Math.Max(0, Math.Min(GiftNames.Length - 1, data.Gift));
                    frame = id < 4 ? 22 + id : 100 + id;
                    speech = elapsed < 1450 ? (id < 4 ? "老吴，给你！" : GiftNames[id] + "，给你！") : GiftWords[id];
                    if (elapsed < 450) y = -size * .026 * Math.Sin(Math.PI * elapsed / 450.0);
                    break;
                case PetAction.Ask:
                    frame = elapsed < 180 ? 4 : elapsed < 390 ? 5 : elapsed < 1250 ? 6 :
                        elapsed < 3450 ? 7 : elapsed < 3850 ? 6 : elapsed < 4010 ? 5 : 4;
                    if (elapsed >= 560 && elapsed < 3700) speech = "吴一把？";
                    break;
                case PetAction.Hiss:
                    frame = elapsed < 125 ? 1 : elapsed < 510 ? 2 : elapsed < 850 ? 3 :
                            elapsed < 1300 ? 2 : elapsed < 2940 ? 3 : elapsed < 3100 ? 1 : 0;
                    if (elapsed >= 140 && elapsed < 2870) speech = elapsed < 1100 ? "老吴" : "欧内个内个内个";
                    if (elapsed < 380) y = -size * .023 * Math.Sin(Math.PI * elapsed / 380.0);
                    break;
            }
            if (!data.Paused && (pressing || clickDue != 0))
            {
                frame = dragging ? 6 : 5;
                speech = null;
                scale = pressing ? .988 : 1;
                if (dragging) y = -size * .018;
            }
            ui.SetPose(data, frame, motion.Right);
            ui.Move(scale, y, x);
            ui.Text(noticeUntil > realTime ? notice : speech, realTime);
            ui.Reaction(tap, tapRight != motion.Right, love);
        }

        private void PositionLaser()
        {
            if (mode != PetAction.Laser || catchUntil != 0 || !active.IsRunning || !IsVisible || closed) return;
            if (laser == null)
            {
                var beam = new RadialGradientBrush();
                beam.GradientStops.Add(new GradientStop(Colors.White, 0));
                beam.GradientStops.Add(new GradientStop(Colors.Red, .27));
                beam.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 15, 0), 1));
                laser = new Window
                {
                    Title = "老吴的猫 · 小红点",
                    WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize, AllowsTransparency = true,
                    Owner = this, Background = null, ShowActivated = false, ShowInTaskbar = false,
                    Focusable = false, IsHitTestVisible = false, Topmost = data.OnTop,
                    Width = 24, Height = 24, Content = new Ellipse { Fill = beam }
                };
                laser.SourceInitialized += delegate { PetDesktop.Configure(laser, true); };
                laser.Closed += delegate { laser = null; };
            }
            laser.Left = motion.Target.X + (motion.Right ? .32 : -.32) * layout.Size - 12;
            laser.Top = motion.Target.Y - 18;
            if (!laser.IsVisible) laser.Show();
        }

        private void HideLaser()
        {
            if (laser != null && laser.IsVisible) laser.Hide();
        }

        // Match the original short procedural hiss. No asset downloads or
        // changes to the user's output device/volume are needed.
        private void PlayHiss()
        {
            try
            {
                if (hiss == null)
                {
                    const int hz = 24000;
                    var bytes = new MemoryStream();
                    var w = new BinaryWriter(bytes);
                    w.Write(0x46464952); w.Write(36 + hz * 2); w.Write(0x45564157);
                    w.Write(0x20746d66); w.Write(16); w.Write(65537); w.Write(hz); w.Write(hz * 2);
                    w.Write((short)2); w.Write((short)16); w.Write(0x61746164); w.Write(hz * 2);
                    var noise = new Random(31);
                    double last = 0, filtered = 0;
                    for (int i = 0; i < hz; ++i)
                    {
                        double t = i / (double)hz, current = noise.NextDouble() * 2 - 1;
                        filtered = .47 * filtered + current - last;
                        last = current;
                        double gain = Math.Min(t * 40, 1) * Math.Pow(1 - t, 1.35) * (.87 + .13 * Math.Cos(39 * t));
                        w.Write((short)(8800 * gain * filtered));
                    }
                    w.Flush();
                    bytes.Position = 0;
                    hiss = new SoundPlayer(bytes);
                    hiss.Load();
                }
                hiss.Play();
                hissing = true;
            }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception) { }
            catch (TimeoutException) { }
        }

        private void StopHiss()
        {
            if (!hissing || hiss == null) return;
            hissing = false;
            hiss.Stop();
        }
    }
}
