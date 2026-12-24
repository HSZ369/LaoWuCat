#if PET_STUB
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    // Used only to test window/interaction behavior independently of the
    // main program's skin renderer. The product build excludes this file.
    internal class CatVisual : FrameworkElement
    {
        private static readonly Dictionary<string, BitmapSource> cache = new Dictionary<string, BitmapSource>();
        private static readonly Dictionary<string, Int32Rect> clips = new Dictionary<string, Int32Rect>();
        private BitmapSource image;
        private bool flip;
        public static int Count;
        public void SetProp(string prop) {}
        public void StopMotion(bool value) {}
        static CatVisual()
        {
            foreach (string line in File.ReadAllLines("assets/frames.txt"))
            {
                string[] f = line.Split(' ');
                clips.Add(f[0], new Int32Rect(int.Parse(f[1]),int.Parse(f[2]),int.Parse(f[3]),int.Parse(f[4])));
            }
        }
        public void Pose(string skin, int frame, bool right, string hat, string neck, string effect)
        {
            Count++;
            flip = right;
            if (frame >= 26) frame = 5;
            string file = frame < 4 ? "cat" : frame < 8 ? "look" : frame < 17 ? "walk" : "gifts";
            int index = frame < 4 ? frame : frame < 8 ? frame - 4 : frame < 17 ? frame - 8 : frame - 17;
            BitmapSource source;
            if (!cache.TryGetValue(file, out source))
            {
                source = new BitmapImage(new Uri(Path.GetFullPath("assets/original/" + file + ".png")));
                source.Freeze();
                cache.Add(file, source);
            }
            image = new CroppedBitmap(source, clips[file + "." + index]);
            InvalidateVisual();
        }
        protected override void OnRender(DrawingContext dc)
        {
            if (image == null) return;
            double s = Math.Min(ActualWidth * .94/image.PixelWidth,ActualHeight * .78/image.PixelHeight);
            double w = image.PixelWidth * s, h = image.PixelHeight * s;
            if (flip) dc.PushTransform(new ScaleTransform(-1,1,ActualWidth*.5,0));
            dc.DrawImage(image,new Rect((ActualWidth-w)*.5, ActualHeight*.94-h,w,h));
            if (flip) dc.Pop();
        }
    }
}
#endif

