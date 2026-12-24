using System;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace LaoWuCat
{
    internal sealed class PetChrome
    {
        internal static readonly Brush Ink = Solid("#173F39"), Mint = Solid("#C6F2D8"),
            Tangerine = Solid("#FF935B"), Quiet = Solid("#637B72"), Cream = Solid("#FBF9F5");
        internal static readonly FontFamily Typeface = new FontFamily("Microsoft YaHei UI,Microsoft YaHei,Segoe UI");
        internal const string Paw = "M 6,15 C 6,12 9,9 12,9 C 15,9 18,12 18,15 C 18,18 16,19 13,18 L 11,18 C 8,19 6,18 6,15 Z M 2,8 a 2,2.7 -23 1 0 4,0 a 2,2.7 -23 1 0 -4,0 M 7,5 a 2,2.8 0 1 0 4,0 a 2,2.8 0 1 0 -4,0 M 13,5 a 2,2.8 0 1 0 4,0 a 2,2.8 0 1 0 -4,0 M 18,8 a 2,2.7 23 1 0 4,0 a 2,2.7 23 1 0 -4,0";
        internal const string Heart = "M12,20 L4,12 C-2,5 7,-1 12,6 C17,-1 26,5 20,12 Z";
        internal const string Pause = "M7,4 L7,20 M17,4 L17,20";
        internal const string Play = "M6,3 L20,12 L6,21 Z";

        internal readonly Grid Stage = new Grid();
        internal readonly CatVisual Body = new CatVisual();
        internal readonly Button PauseButton = new Button();
        internal readonly StackPanel Bubble = new StackPanel();
        internal readonly Border Badge = new Border();
        private readonly TextBlock words = new TextBlock(), number = new TextBlock();
        private readonly ScaleTransform breath = new ScaleTransform(), bump = new ScaleTransform();
        private readonly TranslateTransform lift = new TranslateTransform(), talk = new TranslateTransform();
        private readonly TranslateTransform flashPlace = new TranslateTransform(), heartPlace = new TranslateTransform();
        private readonly Ellipse ground = new Ellipse();
        private readonly Path flash = new Path(), heart = new Path();
        private PetLayout layout;
        private long lastCount = -1, bubbleAt;
        private bool? wasPaused;
        private int previousFrame = -1;
        internal int Frame { get { return previousFrame; } }
        private bool previousRight;
        private string previousSkin, previousHat, previousNeck, previousEffect, previousProp;

        internal static Brush Solid(string code)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(code));
            b.Freeze();
            return b;
        }

        internal static Geometry Shape(string path)
        {
            var g = Geometry.Parse(path);
            g.Freeze();
            return g;
        }

        internal static Path Icon(string path, double size, Brush color, bool filled)
        {
            return new Path
            {
                Width = size, Height = size, Data = Shape(path), Stretch = Stretch.Uniform,
                Fill = filled ? color : null, Stroke = filled ? null : color,
                StrokeThickness = path == Pause ? 3 : 1.55,
                StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round, IsHitTestVisible = false,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        internal static DropShadowEffect Shade()
        {
            return new DropShadowEffect
            {
                Color = Color.FromRgb(18, 45, 36), Direction = 270,
                Opacity = .21, BlurRadius = 8, ShadowDepth = 2
            };
        }

        internal PetChrome()
        {
            Stage.UseLayoutRounding = true;
            // Alpha-zero pixels of the layered HWND still pass through to the
            // desktop. Painted pixels stay interactive even for decorative
            // children whose own hit testing is disabled.
            Stage.Background = Brushes.Transparent;
            TextOptions.SetTextFormattingMode(Stage, TextFormattingMode.Display);
            ground.Fill = new RadialGradientBrush(Color.FromArgb(65, 37, 31, 21), Color.FromArgb(0, 37, 31, 21));
            ground.VerticalAlignment = VerticalAlignment.Top;
            ground.HorizontalAlignment = HorizontalAlignment.Center;
            ground.IsHitTestVisible = false;
            Stage.Children.Add(ground);

            Body.VerticalAlignment = VerticalAlignment.Top;
            Body.HorizontalAlignment = HorizontalAlignment.Center;
            Body.RenderTransformOrigin = new Point(.5, .94);
            var transforms = new TransformGroup();
            transforms.Children.Add(breath);
            transforms.Children.Add(lift);
            Body.RenderTransform = transforms;
            Stage.Children.Add(Body);

            flash.Data = Shape("M1,12 L5,15 M4,3 L9,10 M15,1 L15,7");
            flash.Stroke = Tangerine;
            flash.StrokeThickness = 2.6;
            flash.StrokeStartLineCap = flash.StrokeEndLineCap = PenLineCap.Round;
            flash.RenderTransform = flashPlace;
            heart.Data = Shape(Heart);
            heart.Fill = Solid("#F47166");
            heart.RenderTransform = heartPlace;
            foreach (Path p in new[] { flash, heart })
            {
                p.VerticalAlignment = VerticalAlignment.Top;
                p.HorizontalAlignment = HorizontalAlignment.Center;
                p.Opacity = 0;
                p.IsHitTestVisible = false;
                p.Stretch = Stretch.Uniform;
                Stage.Children.Add(p);
            }

            Bubble.HorizontalAlignment = HorizontalAlignment.Center;
            Bubble.VerticalAlignment = VerticalAlignment.Bottom;
            Bubble.RenderTransform = talk;
            Bubble.Effect = Shade();
            Bubble.Visibility = Visibility.Hidden;
            words.FontFamily = Typeface;
            words.FontWeight = FontWeights.SemiBold;
            words.FontSize = 13;
            words.Foreground = Ink;
            words.TextAlignment = TextAlignment.Center;
            words.TextWrapping = TextWrapping.Wrap;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.LineHeight = 18;
            words.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
            words.MaxHeight = 36;
            Bubble.Children.Add(new Border
            {
                CornerRadius = new CornerRadius(14), Background = Brushes.White,
                Padding = new Thickness(12, 6, 12, 6), Child = words
            });
            Bubble.Children.Add(new Path
            {
                Data = Shape("M0,0 L12,0 L5,7 Z"), Fill = Brushes.White,
                Margin = new Thickness(0, -1, 0, 0), HorizontalAlignment = HorizontalAlignment.Center
            });
            Stage.Children.Add(Bubble);

            Badge.Background = Solid("#F2173F39");
            Badge.BorderThickness = new Thickness(1);
            Badge.BorderBrush = Solid("#9FFFFFFF");
            Badge.CornerRadius = new CornerRadius(13);
            Badge.Padding = new Thickness(9, 0, 10, 0);
            Badge.Height = 24;
            Badge.HorizontalAlignment = HorizontalAlignment.Center;
            Badge.VerticalAlignment = VerticalAlignment.Top;
            Badge.RenderTransformOrigin = new Point(.5, .5);
            Badge.RenderTransform = bump;
            Badge.ToolTip = "今日敲击次数  ·  双击打开小窗";
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(Icon(Paw, 14, Mint, true));
            number.FontSize = 12;
            number.FontFamily = new FontFamily("Segoe UI,Microsoft YaHei UI");
            number.FontWeight = FontWeights.SemiBold;
            number.Foreground = Brushes.White;
            number.Margin = new Thickness(5, -1, 0, 0);
            number.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(number);
            Badge.Child = row;
            Stage.Children.Add(Badge);

            PauseButton.Template = (ControlTemplate)XamlReader.Parse(
                @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>
                <Border x:Name='disk' CornerRadius='16' Background='#F2173F39' BorderBrush='#B0FFFFFF' BorderThickness='1'>
                 <ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Center'/>
                </Border><ControlTemplate.Triggers>
                 <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='disk' Property='Background' Value='#285F55'/></Trigger>
                 <Trigger Property='IsPressed' Value='True'><Setter TargetName='disk' Property='Background' Value='#0D302A'/></Trigger>
                </ControlTemplate.Triggers></ControlTemplate>");
            PauseButton.Width = PauseButton.Height = 28;
            PauseButton.HorizontalAlignment = HorizontalAlignment.Right;
            PauseButton.VerticalAlignment = VerticalAlignment.Top;
            PauseButton.Focusable = false;
            PauseButton.Cursor = Cursors.Hand;
            PauseButton.Visibility = Visibility.Hidden;
            Stage.Children.Add(PauseButton);
        }

        internal void Arrange(PetLayout next)
        {
            layout = next;
            int s = next.Size;
            Body.Width = Body.Height = s;
            Body.Margin = new Thickness(0, next.BodyY, 0, 0);
            ground.Height = Math.Max(4, s * .055);
            ground.Width = s * .84;
            ground.Margin = new Thickness(0, next.FootY - ground.Height * .5, 0, 0);
            Bubble.MaxWidth = Math.Min(264, next.Width - 10);
            Bubble.Margin = new Thickness(0, 0, 0, Math.Max(0, next.Height - next.BodyY + 2));
            Badge.Margin = new Thickness(0, next.FootY + 4, 0, 0);
            PauseButton.Margin = new Thickness(0, next.BodyY + 1, 4, 0);
            flash.Width = flash.Height = PetLayout.Clamp(s * .09, 13, 26);
            heart.Width = heart.Height = PetLayout.Clamp(s * .115, 13, 30);
        }

        internal void Refresh(PetState data)
        {
            Badge.Visibility = data.ShowCounter ? Visibility.Visible : Visibility.Hidden;
            if (wasPaused != data.Paused)
            {
                wasPaused = data.Paused;
                string title = data.Paused ? "继续活动" : "暂停动作";
                PauseButton.ToolTip = title;
                AutomationProperties.SetName(PauseButton, title);
                PauseButton.Content = data.Paused ? Icon(Play, 13, Mint, true) : Icon(Pause, 13, Brushes.White, false);
            }
            UpdateNumber(data.Today);
        }

        internal void UpdateNumber(long value)
        {
            if (value == lastCount) return;
            number.FontSize = value > 999999999 ? 10 : 12;
            number.Text = value.ToString("N0", CultureInfo.InvariantCulture);
            lastCount = value;
        }

        internal void SetPose(PetState data, int frame, bool right)
        {
            Body.StopMotion(data.Paused);
            if (frame == previousFrame && right == previousRight && previousSkin == data.Skin &&
                previousHat == data.Hat && previousNeck == data.Neck && previousEffect == data.Effect &&
                previousProp == data.Prop) return;
            Body.Pose(data.Skin, frame, right, data.Hat, data.Neck, data.Effect);
            Body.SetProp(data.Prop);
            
            previousFrame = frame;
            previousRight = right;
            previousSkin = data.Skin;
            previousHat = data.Hat;
            previousNeck = data.Neck;
            previousEffect = data.Effect;
            previousProp = data.Prop;
        }

        internal void Text(string message, long now)
        {
            if (String.IsNullOrEmpty(message))
            {
                Bubble.Visibility = Visibility.Hidden;
                return;
            }
            if (words.Text != message || Bubble.Visibility != Visibility.Visible)
            {
                words.Text = message;
                Bubble.Visibility = Visibility.Visible;
                bubbleAt = now;
            }
            double u = PetLayout.Clamp((now - bubbleAt) / 155.0, 0, 1);
            talk.Y = 6 * (1 - u) * (1 - u);
            Bubble.Opacity = .62 + .38 * u;
        }

        internal void Move(double scaleY, double offsetY, double offsetX)
        {
            // Pivot at the paws. Tiny chest movement on inhaling, no drift on the ground.
            breath.ScaleY = scaleY;
            breath.ScaleX = 1 - (scaleY - 1) * .21;
            lift.Y = offsetY;
            lift.X = offsetX;
        }

        internal void Reaction(double tap, bool rightPaw, double love)
        {
            double s = layout.Size;
            bump.ScaleX = bump.ScaleY = 1 + tap * .06;
            flash.Opacity = tap;
            if (tap > 0)
            {
                flashPlace.X = (rightPaw ? 1 : -1) * s * .18;
                flashPlace.Y = layout.FootY - s * .21 - 5 * (1 - tap);
            }
            heart.Opacity = love > 0 && love < 1 ? Math.Sin(love * Math.PI) : 0;
            if (heart.Opacity > 0)
            {
                heartPlace.X = (.23 + Math.Sin(love * 6) * .04) * s;
                heartPlace.Y = layout.BodyY + s * (.34 - .23 * love);
            }
        }
    }
}
