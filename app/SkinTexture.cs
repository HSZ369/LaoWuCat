using System;
using System.IO;
using System.IO.Compression;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    // New sheets keep their original pixel dimensions. The opaque colour plane
    // uses the built-in Windows JPEG codec, the coverage plane is lossless.
    // Older clients can reuse the entire preceding block of PNG resources.
    static class SkinTexture
    {
        internal const uint Magic=0x3143574c; // LWC1
        internal static BitmapSource Decode(Stream stream)
        {
            using(var reader=new BinaryReader(stream)){
                if(reader.ReadUInt32()!=Magic)throw new InvalidDataException("贴图版本不支持");
                int w=reader.ReadInt32(),h=reader.ReadInt32(),size=reader.ReadInt32();
                if(w<1||h<1||w>4096||h>4096||size<1||size>stream.Length-stream.Position||size>16777216)
                    throw new InvalidDataException("贴图尺寸异常");
                byte[] rgba=new byte[w*h*4],a=new byte[w*h];
                using(var rgb=new MemoryStream(reader.ReadBytes(size),false)){
                    BitmapSource image=new JpegBitmapDecoder(rgb,BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.OnLoad).Frames[0];
                    if(image.PixelWidth!=w||image.PixelHeight!=h)throw new InvalidDataException("贴图通道大小不一致");
                    if(image.Format!=PixelFormats.Bgr32)
                        image=new FormatConvertedBitmap(image,PixelFormats.Bgr32,null,0);
                    image.CopyPixels(rgba,w*4,0);
                }
                using(var z=new DeflateStream(stream,CompressionMode.Decompress,true)){
                    for(int p=0;p<a.Length;){
                        int n=z.Read(a,p,a.Length-p);
                        if(n==0)throw new EndOfStreamException("贴图透明通道不完整");
                        p+=n;
                    }
                    if(z.ReadByte()!=-1)throw new InvalidDataException("贴图通道长度异常");
                }
                for(int j=0;j<a.Length;j++)rgba[4*j+3]=a[j];
                var result=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,rgba,w*4);
                result.Freeze();
                return result;
            }
        }
    }
}
