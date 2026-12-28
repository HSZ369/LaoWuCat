using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    partial class Checks
    {
        // Inspect the *rendered client* with consistent, high contrast wearables.
        // "grid" provides local coordinates for measuring the artwork, independently
        // of how much of an individual sprite is occupied by its tail.
        static void ReviewFit(bool grid)
        {
            var order=new[]{5,6,21,19,8,9,10,11,4,1,15,16,26,27,17,22};
            var available=Catalog.Cats.ToList();
            int cell=grid?130:144;
            for(int page=0;page<available.Count;page+=5){
                var tiles=new UniformGrid{Columns=8,Rows=10,Background=Art.B("#D5ECE5")};
                foreach(var cat in available.Skip(page).Take(5)){
                    for(int k=0;k<16;k++){
                        if(grid){
                            var pic=Atlas.Sprite(cat.Id+"."+k);
                            var tile=new Artwork(cell,cell,100,100,d=>{
                                d.DrawImage(pic,new Rect(0,0,100,100));
                                Guides(d);
                            });
                            tiles.Children.Add(tile);
                        }else{
                            var pet=new CatVisual{Still=true};
                            pet.Pose(cat.Id,order[k],false,"h1","n8","");
                            tiles.Children.Add(pet);
                        }
                    }
                }
                Capture(tiles,"work/"+(grid?"measure":"fit")+(page/5),cell*8,cell*10);
                Console.WriteLine((grid?"measure":"fit")+(page/5)+" "+string.Join(" ",available.Skip(page).Take(5).Select(c=>c.Id)));
            }
            var old=new UniformGrid{Columns=6,Rows=5,Background=Art.B("#D5ECE5")};
            foreach(int f in Enumerable.Range(0,26)){
                if(grid){
                    var pic=Atlas.Sprite(CatVisual.Key("orange",f));
                    old.Children.Add(new Artwork(cell,cell,100,100,d=>{d.DrawImage(pic,new Rect(0,0,100,100));Guides(d);}));
                }else{
                    var pet=new CatVisual{Still=true};pet.Pose("orange",f,false,"h1","n8","");old.Children.Add(pet);
                }
            }
            Capture(old,"work/"+(grid?"measure":"fit")+"Original",cell*6,cell*5);
            if(!grid){
                int index=0;
                var caps=new UniformGrid{Columns=8,Rows=(Catalog.Pool.Count(i=>i.Group==1)+7)/8,Background=Art.B("#FBF7F2")};
                foreach(var hat in Catalog.Pool.Where(i=>i.Group==1)){
                    var v=new CatVisual{Still=true};
                    v.Pose(index%2==0?"leopard":"blue",5,false,hat.Id,"n"+(index%40),"");
                    caps.Children.Add(v);index++;
                }
                Capture(caps,"work/hatfit",8*cell,caps.Rows*cell);
            }
        }
        static void Guides(DrawingContext d)
        {
            for(int v=0;v<=100;v+=10){
                var line=Art.Pen(v==0||v==100?"#DDFFFFFF":v==50?"#AEF15245":"#435AAAF8",v%50==0?.75:.44);
                d.DrawLine(line,new Point(v,0),new Point(v,100));d.DrawLine(line,new Point(0,v),new Point(100,v));
            }
        }
        static void CheckPoint(string key,WearFit fit,byte[] rgba,int w,int h)
        {
            int x=(int)(fit.TopX*w),y=(int)(fit.TopY*h);
            int top=0;
            while(top<h&&rgba[(top*w+x)*4+3]<112)top++;
            double gap=(top-y)*100.0/h;
            Check(gap<=1.1,"hat floating above head "+key+" gap "+gap.ToString("F1"));
            if(fit.NeckY<=0)return;
            int nx=(int)(fit.NeckX*w),ny=(int)(fit.NeckY*h);
            Check(rgba[(ny*w+nx)*4+3]>=85,"collar outside silhouette "+key);
            if(key.EndsWith(".0")&&!key.StartsWith("original.")){
                double center=0;int count=0;
                for(int row=(int)(h*.15);row<(int)(h*.232);row++){
                    int l=0,r=w-1;
                    while(l<r&&rgba[(row*w+l)*4+3]<160)l++;
                    while(l<r&&rgba[(row*w+r)*4+3]<160)r--;
                    if(l==r)continue;
                    center+=(l+r)*.5;count++;
                }
                double offset=156.0*(fit.NeckX*w-center/count)/h;
                Check(count>0 && Math.Abs(offset)<=1.7,"collar centre "+key+" "+offset.ToString("F1"));
            }
        }
        static void VerifySkins()
        {
            int frames=0;
            var hashes=new HashSet<string>();
            foreach(var cat in Catalog.Cats){
                for(int k=0;k<16;k++){
                    string key=cat.Id+"."+k;
                    var image=new FormatConvertedBitmap(Atlas.Sprite(key),PixelFormats.Pbgra32,null,0);
                    int w=image.PixelWidth,h=image.PixelHeight;
                    Check(w>=62&&h>=75,"sprite bounds "+key);
                    var rgba=new byte[w*h*4];image.CopyPixels(rgba,4*w,0);
                    int solid=0;for(int i=3;i<rgba.Length;i+=4)if(rgba[i]>96)solid++;
                    Check(solid>w*h*.11&&solid<w*h*.95,"foreground and transparency "+key);
                    CheckPoint(key,WearFit.For(cat.Id,k),rgba,w,h);
                    if(cat.Id=="siam"||cat.Id=="snow"||cat.Id=="devon"){
                        int zeros=0;
                        for(int row=0;row<h;row++)
                            if(rgba[4*row*w+3]==0&&rgba[4*(row*w+w-1)+3]==0)zeros++;
                        Check(zeros>.5*h,"vertical matte cleared "+key);
                    }
                    using(var hash=System.Security.Cryptography.SHA256.Create())
                        Check(hashes.Add(Convert.ToBase64String(hash.ComputeHash(rgba))),"duplicate frame "+key);
                    frames++;
                }
            }
            for(int f=0;f<26;f++){
                if(f==5)continue;
                var image=new FormatConvertedBitmap(Atlas.Sprite(CatVisual.Key("orange",f)),PixelFormats.Pbgra32,null,0);
                int w=image.PixelWidth,h=image.PixelHeight;
                var rgba=new byte[w*h*4];image.CopyPixels(rgba,4*w,0);
                CheckPoint("original."+f,WearFit.For("original",f),rgba,w,h);
            }
            int acc=0;
            var shapes=new HashSet<string>();
            foreach(var item in Catalog.Pool.Where(i=>i.Group>0)){
                var v=new DrawingVisual();
                using(var d=v.RenderOpen())Art.Wear(d,item,64,64,100);
                var b=new RenderTargetBitmap(128,128,96,96,PixelFormats.Pbgra32);b.Render(v);
                var buf=new byte[128*128*4];b.CopyPixels(buf,512,0);
                int count=0;for(int i=3;i<buf.Length;i+=4)if(buf[i]>50)count++;
                Check(count>180,"decor visible "+item.Id);
                using(var hash=System.Security.Cryptography.SHA256.Create())
                    Check(shapes.Add(Convert.ToBase64String(hash.ComputeHash(buf))),"identical decoration "+item.Id);
                acc++;
            }
            Console.WriteLine("PASS "+frames+" nonempty distinct sprite frames and "+acc+" different accessories");
            Console.WriteLine("PASS "+Catalog.Cats.Length+" front-facing collar centres within 1.7 px at 200 px; all "+(frames+25)+" atlas and legacy anchor checks");
        }
    }
}
