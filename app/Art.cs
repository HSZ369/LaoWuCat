using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        public const string Ink="#173F39", Sub="#627771", Mint="#C6F2D8", Orange="#FF935B", Paper="#FBF9F5", Line="#E8ECE6", Green="#22785D", White="#FFFFFF", Dark="#263C37";
        static readonly Dictionary<string, SolidColorBrush> brushes = new Dictionary<string,SolidColorBrush>();
        static readonly Dictionary<string,Geometry> paths = new Dictionary<string,Geometry>();
        public static SolidColorBrush B(string hex)
        {
            if (hex==null) return null;
            SolidColorBrush b;
            if (!brushes.TryGetValue(hex,out b)) {
                b=new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));b.Freeze();brushes.Add(hex,b);
            }
            return b;
        }
        public static LinearGradientBrush Fade(string a,string b,double angle=90)
        {
            var g=new LinearGradientBrush(B(a).Color,B(b).Color,angle);g.Freeze();return g;
        }
        public static Pen Pen(string c,double amount)
        {
            if(c==null)return null;
            var p=new Pen(B(c),amount){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};p.Freeze();return p;
        }
        static Geometry G(string data)
        {
            Geometry g;
            if(!paths.TryGetValue(data,out g)){g=Geometry.Parse(data);g.Freeze();paths[data]=g;}return g;
        }
        public static void Shape(DrawingContext d,string data,string fill,string line=null,double sw=2)
        {
            d.DrawGeometry(B(fill),Pen(line,sw),G(data));
        }
        public static void Dot(DrawingContext d,double x,double y,double w,double h,string color,string stroke=null,double sw=2)
        {
            d.DrawEllipse(B(color),Pen(stroke,sw),new Point(x,y),w,h);
        }
        public static void Box(DrawingContext d,double x,double y,double w,double h,double r,string color,string stroke=null,double sw=2)
        {
            d.DrawRoundedRectangle(B(color),Pen(stroke,sw),new Rect(x,y,w,h),r,r);
        }
        public static void Place(DrawingContext d,double x,double y,double s,double r=0)
        {
            var m=new Matrix();m.Scale(s,s);m.Rotate(r);m.Translate(x,y);d.PushTransform(new MatrixTransform(m));
        }
        public static void Logo(DrawingContext d)
        {
            // An orange tabby resting its chin on its two paws.
            Shape(d,"M12 43 C8 25 7 7 17 8 Q24 7 38 20 Q50 17 62 20 Q77 7 84 8 Q94 10 88 43 Q96 56 92 69 Q89 89 50 89 Q11 89 8 69 Q4 56 12 43Z","#FFAD57",Ink,5);
            Shape(d,"M17 33 Q14 11 28 26Z M73 25 Q87 11 83 33Z","#E97453");
            Shape(d,"M40 22 L42 31 M50 21 L50 34 M60 22 L58 31",null,"#D27132",4.8);
            Shape(d,"M13 68 Q29 67 34 57 Q50 42 66 57 Q71 67 87 68 C83 90 16 90 13 68Z","#FFF3D7");
            Dot(d,31,48,3.7,5.6,Ink);Dot(d,69,48,3.7,5.6,Ink);
            Dot(d,22,58,6,3.2,"#FF7F66");Dot(d,78,58,6,3.2,"#FF7F66");
            Shape(d,"M46 55 Q50 52 54 55 L50 59Z",Ink,Ink,2);
            Shape(d,"M39 61 Q43 68 50 60 Q57 68 61 61 M6 53 L17 55 M4 64 L17 63 M94 53 L83 55 M96 64 L83 63",null,Ink,3.4);
            Box(d,14,74,28,18,9,"#FFF3D7",Ink,4.4);Box(d,58,74,28,18,9,"#FFF3D7",Ink,4.4);
            Shape(d,"M24 86 L24 91 M32 86 L32 91 M68 86 L68 91 M76 86 L76 91",null,Ink,2.4);
        }
    }
    internal sealed class Artwork:FrameworkElement
    {
        readonly Action<DrawingContext> paint;
        readonly double vw,vh;
        public Artwork(double w,double h,double designW,double designH,Action<DrawingContext> draw)
        {
            Width=w; Height=h;vw=designW;vh=designH;paint=draw;IsHitTestVisible=false;
        }
        protected override void OnRender(DrawingContext dc) {
            dc.PushTransform(new ScaleTransform(ActualWidth/vw,ActualHeight/vh));paint(dc);dc.Pop();
        }
    }
}
