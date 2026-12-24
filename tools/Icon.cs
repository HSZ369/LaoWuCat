using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace LaoWuCat
{
    static class Icon
    {
        [STAThread]static void Main(string[] args)
        {
            var sizes=new int[]{16,20,24,32,40,48,64,128,256};
            var image=new MemoryStream();
            using(var f=new BinaryWriter(File.Create(args[0]))){
                f.Write((short)0);f.Write((short)1);f.Write((short)sizes.Length);
                foreach(int size in sizes){
                    var v=new DrawingVisual();
                    using(var d=v.RenderOpen()){ d.PushTransform(new ScaleTransform(size/100.0,size/100.0));Art.Logo(d);d.Pop(); }
                    var b=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);b.Render(v);
                    var p=new PngBitmapEncoder();p.Frames.Add(BitmapFrame.Create(b));
                    int start=(int)image.Position;p.Save(image);
                    f.Write((byte)size);f.Write((byte)size);f.Write((short)0);f.Write((short)1);f.Write((short)32);
                    f.Write((int)image.Position-start);f.Write(6+16*sizes.Length+start);
                }
                f.Write(image.ToArray());
            }
        }
    }
}
