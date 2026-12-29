// Lossless entropy recoding for the single-scan baseline JPEG produced by
// PackSkins. This runs only at build time. Quantization, DC differences,
// runs and coefficient values stay intact. A reserved final code prevents
// the all-ones pad from becoming a symbol. No external codec is needed.
using System;
using System.IO;
using System.Collections.Generic;

namespace LaoWuCat
{
    internal static class OptimizeSkinJpeg
    {
        sealed class Bits
        {
            readonly byte[] input;
            internal int Position;
            int bits, remaining;
            internal Bits(byte[] source, int start) { input=source; Position=start; }
            internal int Read(int length)
            {
                while(remaining<length) {
                    int b=input[Position++];
                    if (b==255 && input[Position++]!=0) throw new InvalidDataException("JPEG marker inside scan");
                    bits=(bits<<8)|b;
                    remaining+=8;
                }
                remaining-=length;
                return (bits>>remaining)&((1<<length)-1);
            }
        }
        sealed class Sink
        {
            readonly Stream data;
            int bits, pending;
            internal Sink(Stream stream) { data=stream; }
            internal void Write(int length,int value)
            {
                bits=(bits<<length)|value;
                pending+=length;
                while(pending>=8) {
                    pending-=8;
                    byte b=(byte)(bits>>pending);
                    data.WriteByte(b);
                    if (b==255) data.WriteByte(0);
                }
            }
            internal void Finish() { if(pending>0) Write(8-pending,(1<<(8-pending))-1); }
        }
        sealed class Table
        {
            readonly int[] min=new int[17], past=new int[17], offsets=new int[17];
            readonly int[] uses=new int[256], widths=new int[256], codes=new int[256];
            readonly byte[] values;
            internal Table(byte[] data,ref int pos)
            {
                int start=pos+16,count=0,code=0;
                for (int i=1;i<=16;i++) {
                    int n=data[pos++];
                    offsets[i]=count-code; min[i]=code; past[i]=code+n;
                    count+=n; code=(code+n)*2;
                }
                if (count==0||count>256||code>131072) throw new InvalidDataException("Invalid Huffman tree");
                values=new byte[count];
                Array.Copy(data,start,values,0,count);
                pos+=count;
            }
            internal int Symbol(Bits input,Sink output)
            {
                int value=0;
                for (int i=1;i<=16;i++) {
                    value=value*2+input.Read(1);
                    if(value<min[i]||value>=past[i]) continue;
                    int symbol=values[offsets[i]+value];
                    if(output==null) uses[symbol]++;
                    else output.Write(widths[symbol],codes[symbol]);
                    int n=symbol&15;
                    if (n!=0) {
                        int extra=input.Read(n);
                        if(output!=null)output.Write(n,extra);
                    }
                    return symbol;
                }
                throw new InvalidDataException("Unrecognized JPEG code");
            }

            // Frequency ties use the numeric symbol order. If a pathological
            // distribution needs more than 16 bits, raise the minimum weight
            // and retry. The extra leaf has no assigned JPEG symbol.
            internal void Emit(Stream stream,int id)
            {
                List<int> symbols=new List<int>();
                for(int i=0;i<256;i++)if(uses[i]>0)symbols.Add(i);
                if(symbols.Count==0)return;
                symbols.Sort(delegate(int a,int b){int d=uses[b].CompareTo(uses[a]);return d==0?a-b:d;});
                int n=symbols.Count+1;
                int[] lengths=new int[n];
                for(int floor=1;;floor*=2) {
                    int[] parents=new int[2*n-1];
                    int[] weights=new int[parents.Length];
                    for(int i=0;i<n-1;i++)weights[i]=Math.Max(floor,uses[symbols[i]]);
                    weights[n-1]=1;
                    for (int i=n;i<weights.Length;i++) {
                        int a=-1,b=-1;
                        for (int j=0;j<i;j++)if(parents[j]==0) {
                            if(a<0||weights[j]<weights[a]) {b=a;a=j;}
                            else if(b<0||weights[j]<weights[b])b=j;
                        }
                        parents[a]=parents[b]=i;
                        weights[i]=weights[a]+weights[b];
                    }
                    for(int i=0;i<n;i++) {
                        lengths[i]=0;
                        for(int j=i;parents[j]!=0;j=parents[j])lengths[i]++;
                    }
                    Array.Sort(lengths);
                    if(lengths[n-1]<=16)break;
                }
                byte[] counts=new byte[16]; int prefix=0,depth=0;
                for(int i=0;i<symbols.Count;i++){
                    int d=lengths[i];
                    prefix<<=d-depth;
                    widths[symbols[i]]=d;
                    codes[symbols[i]]=prefix++;
                    counts[d-1]++;
                    depth=d;
                }
                int segment=19+symbols.Count;
                stream.WriteByte(255);stream.WriteByte(196);
                stream.WriteByte((byte)(segment>>8));stream.WriteByte((byte)segment);
                stream.WriteByte((byte)id);stream.Write(counts,0,counts.Length);
                foreach(int s in symbols) stream.WriteByte((byte)s);
            }
        }

        sealed class Component
        {
            internal int Blocks;
            internal Table DC, AC;
        }

        static void Scan(byte[] bytes,int start,int count,Component[] order,Sink encoded)
        {
            Bits bits=new Bits(bytes,start);
            for(int i=0;i<count;i++)foreach(Component c in order)for(int j=0;j<c.Blocks;j++){
                c.DC.Symbol(bits,encoded);
                for(int k=1;k<64;){
                    int s=c.AC.Symbol(bits,encoded);
                    if(s==0)break;
                    k+=(s>>4)+1;
                    if(k>64)throw new InvalidDataException("Invalid coefficient run");
                }
            }
            if(bits.Position!=bytes.Length-2 || bytes[bits.Position]!=255 || bytes[bits.Position+1]!=217)
                throw new InvalidDataException("JPEG has trailing scan data");
            if(encoded!=null)encoded.Finish();
        }
        static int U16(byte[] bytes,int p){return (bytes[p]<<8)|bytes[p+1];}
        internal static byte[] Pack(byte[] data)
        {
            if(data.Length<40||U16(data,0)!=0xffd8)return data;
            var tables=new Table[32];
            int width=0,height=0,mx=1,my=1;
            int[] blocks=new int[256];
            using(var stream=new MemoryStream()){
                stream.Write(data,0,2);
                for(int p=2;p+4<=data.Length;){
                    if(data[p]!=255)return data;
                    int marker=data[p+1],end=p+2+U16(data,p+2),q=p+4;
                    if(end<q||end>data.Length)return data;
                    if(marker==0xc0){
                        if(end-q!=15||data[q]!=8||data[q+5]!=3)return data;
                        height=U16(data,q+1);width=U16(data,q+3);
                        if(width<1||height<1||width>4096||height>4096)return data;
                        for(int t=q+6;t<end;t+=3){
                            int x=data[t+1]>>4,y=data[t+1]&15;
                            blocks[data[t]]=x*y;
                            mx=Math.Max(mx,x);my=Math.Max(my,y);
                        }
                    }else if(marker==0xc4){
                        while(q<end){
                            int id=data[q++]; if(id>19)return data;
                            tables[id]=new Table(data,ref q);
                        }
                        if(q!=end)return data;
                    }else if(marker==0xda){
                        if(width==0||end-q!=10||data[q]!=3||data[end-3]!=0||data[end-2]!=63||data[end-1]!=0)return data;
                        var order=new Component[3];
                        for(int i=0;i<3;i++){
                            int id=data[q+1+2*i],pair=data[q+2+2*i];
                            var c=order[i]=new Component{Blocks=blocks[id],DC=tables[pair>>4],AC=tables[16+(pair&15)]};
                            if(c.Blocks==0||c.DC==null||c.AC==null)return data;
                        }
                        int count=((width+mx*8-1)/(mx*8))*((height+my*8-1)/(my*8));
                        Scan(data,end,count,order,null);
                        for(int j=0;j<tables.Length;j++)if(tables[j]!=null)tables[j].Emit(stream,j);
                        stream.Write(data,p,end-p);
                        Scan(data,end,count,order,new Sink(stream));
                        stream.WriteByte(255);stream.WriteByte(217);
                        return stream.Length<data.Length?stream.ToArray():data;
                    }else if (marker!=0xdb&&marker!=0xfe&&(marker<0xe0||marker>0xef))return data;
                    if(marker!=0xc4)stream.Write(data,p,end-p);
                    p=end;
                }
                return data;
            }
        }
    }
}
