using System;
using System.IO;
using System.IO.Compression;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    static class PackSkins
    {
        [STAThread]
        static void Main(string[] args)
        {
            if(args.Length!=4)throw new ArgumentException("PackSkins input.png output.lwskin quality matte");
            int quality=int.Parse(args[2]),floor=int.Parse(args[3]);
            if(floor<0||floor>=100||quality<1||quality>100)throw new ArgumentOutOfRangeException();
            int w,h;byte[] source;
            using(var s=File.OpenRead(args[0])){
                BitmapSource image=new PngBitmapDecoder(s,BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.OnLoad).Frames[0];
                w=image.PixelWidth;h=image.PixelHeight;
                if(w<1||h<1||w>4096||h>4096)throw new InvalidDataException("Unexpected sheet dimensions");
                if(image.Format!=PixelFormats.Bgra32)image=new FormatConvertedBitmap(image,PixelFormats.Bgra32,null,0);
                source=new byte[w*h*4];image.CopyPixels(source,w*4,0);
            }
            var alpha=new byte[w*h];
            var color=new byte[alpha.Length*3];
            for(int i=0;i<alpha.Length;i++){
                // Fold the same matte rejection as Atlas.Sheet into the decoded
                // texture cache. Keep opaque fur and the PNG masters intact.
                int a=source[i*4+3];
                if(a<=floor)continue;
                alpha[i]=(byte)(a>=175?a:175*(a-floor)/(175-floor));
                for(int k=0;k<3;k++)color[i*3+k]=source[i*4+k];
            }
            var encoder=new JpegBitmapEncoder{QualityLevel=quality};
            encoder.Frames.Add(BitmapFrame.Create(BitmapSource.Create(w,h,96,96,PixelFormats.Bgr24,null,color,w*3)));
            using(var data=new MemoryStream()){
                using(var jpeg=new MemoryStream()){
                    encoder.Save(jpeg);
                    using(var writer=new BinaryWriter(data,System.Text.Encoding.UTF8,true)){
                        writer.Write(SkinTexture.Magic);writer.Write(w);writer.Write(h);writer.Write((int)jpeg.Length);
                        jpeg.Position=0;jpeg.CopyTo(data);
                    }
                }
                using(var z=new DeflateStream(data,CompressionMode.Compress,true))z.Write(alpha,0,alpha.Length);
                var bytes=data.ToArray();
                var decoded=SkinTexture.Decode(new MemoryStream(bytes,false));
                var check=new byte[source.Length];decoded.CopyPixels(check,w*4,0);
                double mse=0,weight=0;
                for(int i=0;i<alpha.Length;i++){
                    if(check[i*4+3]!=alpha[i])throw new InvalidDataException("Alpha round-trip failed");
                    if(alpha[i]==0)continue;
                    double opacity=alpha[i]/255.0;
                    for(int k=0;k<3;k++){
                        double e=check[i*4+k]-source[i*4+k];
                        mse+=e*e*opacity*opacity;
                    }
                    weight+=3*opacity*opacity;
                }
                double psnr=10*Math.Log10(65025*weight/mse);
                if(!(psnr>=31.5))throw new InvalidDataException("Skin quality check failed for "+args[0]);
                File.WriteAllBytes(args[1],bytes);
                Console.WriteLine("{0,-10} {1,7} bytes   {2}x{3}  q={4}  PSNR={5:F1} dB  alpha verified",
                    Path.GetFileNameWithoutExtension(args[0]),bytes.Length,w,h,quality,psnr);
            }
        }
    }
}
