using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading;

namespace LaoWuCat
{
    // Large .NET resources use a 4-byte length followed by the PNG and up
    // to 7 alignment bytes. Identify the largest adjacent set. This is only
    // an optimization: the signed hash of the COMPLETE installer is mandatory.
    internal sealed class AtlasBlock
    {
        const int MinImage = 512 * 1024;
        internal const int MinSpan = 4 * 1024 * 1024;
        static readonly byte[] Png = {137,80,78,71,13,10,26,10,0,0,0,13,73,72,68,82};
        static readonly byte[] End = {73,69,78,68,174,66,96,130};
        internal readonly long Start, Length;

        private AtlasBlock(long start,long length) { Start=start; Length=length; }
        static bool Match(byte[] buffer,int offset,byte[] pattern)
        {
            for(int j=0;j<pattern.Length;j++) if(buffer[offset+j]!=pattern[j])return false;
            return true;
        }
        internal static AtlasBlock Find(Stream input,CancellationToken token)
        {
            if(!input.CanSeek||input.Length<MinSpan||input.Length>Protocol.SetupLimit)return null;
            byte[] scan=new byte[65536],end=new byte[End.Length];
            long pos=0,begin=-1,last=-1;
            AtlasBlock best=null;
            while(pos<=input.Length-MinImage-4){
                token.ThrowIfCancellationRequested();
                input.Position=pos;
                int n=input.Read(scan,0,scan.Length);
                if(n<4+Png.Length)break;
                int at=4;
                bool advanced=false;
                while(at<=n-Png.Length){
                    at=Array.IndexOf(scan,Png[0],at,n-at);
                    if(at<0||at>n-Png.Length)break;
                    int len=BitConverter.ToInt32(scan,at-4);
                    if(len>=MinImage&&len<=input.Length-pos-at&&Match(scan,at,Png)){
                        long start=pos+at;
                        input.Position=start+len-end.Length;
                        if(input.Read(end,0,end.Length)==end.Length&&Match(end,0,End)){
                            if(begin<0||start-last<4||start-last>11)begin=start;
                            last=start+len;
                            if(last-begin>=MinSpan&&(best==null||last-begin>best.Length))
                                best=new AtlasBlock(begin,last-begin);
                            pos=last;
                            advanced=true;
                            break;
                        }
                    }
                    at++;
                }
                if(!advanced)pos+=n-4-Png.Length+1;
            }
            return best;
        }
        internal string Digest(Stream input,CancellationToken token)
        {
            input.Position=Start;
            using(var sha=SHA256.Create()){
                byte[] block=new byte[65536];long remaining=Length;
                while(remaining>0){
                    token.ThrowIfCancellationRequested();
                    int n=input.Read(block,0,(int)Math.Min(block.Length,remaining));
                    if(n==0)throw new EndOfStreamException();
                    sha.TransformBlock(block,0,n,block,0);remaining-=n;
                }
                sha.TransformFinalBlock(block,0,0);
                return Protocol.Hex(sha.Hash);
            }
        }
        internal void Copy(Stream source,Stream target,CancellationToken token)
        {
            source.Position=Start;
            CopyExactly(source,target,Length,token);
        }
        static void CopyExactly(Stream input,Stream output,long count,CancellationToken token)
        {
            byte[] buffer=new byte[65536];
            while(count>0) {
                token.ThrowIfCancellationRequested();
                int n=input.Read(buffer,0,(int)Math.Min(buffer.Length,count));
                if(n<=0)throw new InvalidDataException("增量文件不完整。");
                output.Write(buffer,0,n);
                count-=n;
            }
        }
        // Optional small public file. A single gzip stream contains just the
        // prefix and suffix of the signed installer. There are no paths, URLs
        // or instructions in the format. Publish at most one current delta.
        internal static byte[] Pack(Stream installer,SignedPayload feed)
        {
            if(feed.Url!=Protocol.PublicFeed||feed.AtlasSize==0||feed.Size-feed.AtlasSize>Protocol.DeltaLimit)return null;
            long position=installer.Position;
            try {
                using(var output=new MemoryStream()){
                    using(var gzip=new GZipStream(output,CompressionMode.Compress,true)){
                        installer.Position=0;
                        CopyExactly(installer,gzip,feed.AtlasOffset,CancellationToken.None);
                        installer.Position=feed.AtlasOffset+feed.AtlasSize;
                        CopyExactly(installer,gzip,feed.Size-installer.Position,CancellationToken.None);
                    }
                    if(output.Length>Protocol.DeltaLimit)return null;
                    feed.DeltaSize=output.Length;
                    output.Position=0;feed.DeltaSha256=Protocol.Hash(output);
                    return output.ToArray();
                }
            } finally {installer.Position=position;}
        }
        internal void Expand(Stream delta,UpdateInfo info,Stream source,Stream output,CancellationToken token)
        {
            // The caller has already checked the compressed digest and size.
            if(Length!=info.AtlasSize||info.ChangeBytes>Protocol.DeltaLimit)
                throw new InvalidDataException("素材大小与增量文件不匹配。");
            using(var gzip=new GZipStream(delta,CompressionMode.Decompress,true)){
                CopyExactly(gzip,output,info.AtlasOffset,token);
                Copy(source,output,token);
                CopyExactly(gzip,output,info.ChangeBytes-info.AtlasOffset,token);
                if(gzip.ReadByte()!=-1)throw new InvalidDataException("增量文件超出预期。");
            }
        }
        internal static void Describe(Stream installer,SignedPayload feed)
        {
            long position=installer.Position;
            try{
                var block=Find(installer,CancellationToken.None);
                if(block==null||block.Start<=0||block.Start+block.Length>=feed.Size)return;
                feed.AtlasOffset=block.Start;feed.AtlasSize=block.Length;
                feed.AtlasSha256=block.Digest(installer,CancellationToken.None);
            }finally{installer.Position=position;}
        }
    }
}
