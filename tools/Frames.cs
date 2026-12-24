using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

class FrameMap
{
    int w,h;
    byte[] alpha;
    int[] tags, stack;
    string id;
    List<string> result=new List<string>();
    readonly Dictionary<string,Rectangle> adjust=new Dictionary<string,Rectangle>();
    void Load(string file)
    {
        id=Path.GetFileNameWithoutExtension(file);
        using(var img=new Bitmap(file)){
            w=img.Width;h=img.Height;
            BitmapData data=img.LockBits(new Rectangle(0,0,w,h), ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
            byte[] buf=new byte[data.Stride*h];Marshal.Copy(data.Scan0,buf,0,buf.Length);
            alpha=new byte[w*h];
            for(int y=0;y<h;y++) for(int x=0;x<w;x++) alpha[y*w+x]=buf[data.Stride*y+4*x+3];
            img.UnlockBits(data);
        }
    }
    void Measure(int cols,int rows)
    {
        int n=cols*rows;
        tags=new int[w*h];stack=new int[w*h];var found=new Rectangle[n];var sizes=new int[n];int tag=0;
        for(int i=0;i<w*h;i++){
            if(tags[i]!=0||alpha[i]<105)continue;
            int minX=w,minY=h,maxX=-1,maxY=-1;
            int used=0,ptr=0;stack[used++]=i;tags[i]=++tag;
            while(ptr<used){
                int v=stack[ptr++],x=v%w,y=v/w;
                if(x<minX)minX=x;if(y<minY)minY=y;if(x>maxX) maxX=x;if(y>maxY)maxY=y;
                for(int dy=Math.Max(0,y-1);dy<=Math.Min(h-1,y+1);dy++)
                    for(int dx=Math.Max(0,x-1);dx<=Math.Min(w-1,x+1);dx++){
                        int pos=dy*w+dx;
                        if(tags[pos]==0&&alpha[pos]>=105){tags[pos]=tag;stack[used++]=pos;}
                    }
            }
            if(used<1000)continue;
            int col=(minX+maxX)*cols/(w*2),row=(minY+maxY)*rows/(h*2),k=row*cols+col;
            if(used>sizes[k]){found[k]=Rectangle.FromLTRB(minX,minY,maxX+1,maxY+1);sizes[k]=used;}
        }
        Console.Write("{0,-8}",id);
        for(int i=0;i<n;i++){
            var rect=found[i];rect.Inflate(2,2);rect.Intersect(new Rectangle(0,0,w,h));
            var key=id+"."+i;
            if(adjust.ContainsKey(key)) rect=adjust[key];
            if(rect.Width>w/cols*1.13 || rect.Height>h/rows*1.17||rect.Width<w/cols*.30 || rect.Height<h/rows*.32){
                Console.Write(" INVALID "+key+":"+rect.ToString());
                rect=new Rectangle((i%cols)*w/cols,(i/cols)*h/rows,w/cols,h/rows);
            }else if(rect.Width>1.01*w/cols||rect.Height>1.02*h/rows)Console.Write(" large "+key);
            result.Add(string.Format("{0} {1} {2} {3} {4}",key,rect.X,rect.Y,rect.Width,rect.Height));
        }
        Console.WriteLine();
    }
    void Run()
    {
        foreach(var line in File.ReadAllLines("assets/adjust.txt")){
            if(line.StartsWith("#")||line.Trim().Length==0)continue;
            var f=line.Split(' ');adjust[f[0]]=new Rectangle(int.Parse(f[1]),int.Parse(f[2]),int.Parse(f[3]),int.Parse(f[4]));
        }
        foreach(var path in Directory.GetFiles("assets/original","*.png")){Load(path);int n=id=="walk"||id=="gifts"?3:2;Measure(n,n);}
        foreach(var path in Directory.GetFiles("assets/breeds","*.png")){Load(path);Measure(4,4);}
        // The open-source distribution restores packed textures directly.
        // Preserve their measured crops when only part of a set is replaced.
        var packed=Directory.GetFiles("assets/breeds","*.lwskin");
        Array.Sort(packed,StringComparer.Ordinal);
        foreach(var file in packed){
            string skin=Path.GetFileNameWithoutExtension(file);
            if(File.Exists("assets/breeds/"+skin+".png"))continue;
            int start=result.Count;
            foreach(var row in File.ReadAllLines("assets/frames.txt"))
                if(row.StartsWith(skin+".",StringComparison.Ordinal))result.Add(row);
            if(result.Count-start!=16)throw new InvalidDataException("Missing packed frame map for "+skin);
        }
        File.WriteAllLines("assets/frames.txt",result);
    }
    static void Main(){new FrameMap().Run();}
}
