using System;
using System.IO;
using System.IO.Compression;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    static class PackSkins
    {
        static byte[] DecodeColor(byte[] encoded,int w,int h)
        {
            using(var input=new MemoryStream(encoded,false)){
                BitmapSource image=new JpegBitmapDecoder(input,BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.OnLoad).Frames[0];
                if(image.PixelWidth!=w||image.PixelHeight!=h)throw new InvalidDataException("Skin dimensions changed");
                if(image.Format!=PixelFormats.Bgr32)image=new FormatConvertedBitmap(image,PixelFormats.Bgr32,null,0);
                var pixels=new byte[w*h*4];image.CopyPixels(pixels,w*4,0);
                return pixels;
            }
        }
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
                // Retain the native pixel grid. Suppress faint background noise
                int a=source[i*4+3];
                if(a<=floor)continue;
                a=a>=175?a:175*(a-floor)/(175-floor);
                // and store nine levels of antialiased coverage. The codec
                // verifies the resulting coverage plane byte for byte.
                alpha[i]=(byte)(a>=240?255:(a+16)/32*32);
                for(int k=0;k<3;k++)color[i*3+k]=source[i*4+k];
            }
            // Extend colour into transparent pixels only. JPEG chroma blocks
            // straddle the silhouette and would otherwise pick up a dark rim.
            for(int y=0;y<h;y+=8)for(int x=0;x<w;x+=8){
                int xmax=Math.Min(x+8,w),ymax=Math.Min(y+8,h);
                int b=0,g=0,r=0,sum=0;
                for(int j=y;j<ymax;j++)for(int i=x;i<xmax;i++){
                    int at=j*w+i,a=alpha[at];
                    b+=color[at*3]*a;g+=color[at*3+1]*a;r+=color[at*3+2]*a;sum+=a;
                }
                if(sum==64*255)continue;
                if(sum==0){b=g=r=125;sum=1;}
                b/=sum;g/=sum;r/=sum;
                for(int j=y;j<ymax;j++)for(int i=x;i<xmax;i++){
                    int at=j*w+i;if(alpha[at]!=0)continue;
                    color[at*3]=(byte)b;color[at*3+1]=(byte)g;color[at*3+2]=(byte)r;
                }
            }
            var encoder=new JpegBitmapEncoder{QualityLevel=quality};
            encoder.Frames.Add(BitmapFrame.Create(BitmapSource.Create(w,h,96,96,PixelFormats.Bgr24,null,color,w*3)));
            using(var data=new MemoryStream()){
                using(var jpeg=new MemoryStream()){
                    encoder.Save(jpeg);
                    byte[] original=jpeg.ToArray();
                    byte[] compact=OptimizeSkinJpeg.Pack(original);
                    // Preserve every channel value the stock Windows decoder
                    // returns, including pixels that are normally transparent.
                    if(!Object.ReferenceEquals(compact,original)){
                        var before=DecodeColor(original,w,h);
                        var after=DecodeColor(compact,w,h);
                        for(int i=0;i<before.Length;i++)
                            if(before[i]!=after[i])throw new InvalidDataException("Entropy recoding changed a pixel");
                    }
                    using(var writer=new BinaryWriter(data,System.Text.Encoding.UTF8,true)){
                        writer.Write(SkinTexture.Magic);writer.Write(w);writer.Write(h);writer.Write(compact.Length);
                        writer.Write(compact);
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
                if(!(psnr>=31.5))throw new InvalidDataException("Skin quality check failed for "+args[0]+" (PSNR="+psnr.ToString("F2")+")");
                File.WriteAllBytes(args[1],bytes);
                Console.WriteLine("{0,-10} {1,7} bytes   {2}x{3}  q={4}  PSNR={5:F1} dB  alpha verified",
                    Path.GetFileNameWithoutExtension(args[0]),bytes.Length,w,h,quality,psnr);
            }
        }
    }
}
