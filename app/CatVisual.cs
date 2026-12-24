using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Reflection;
using System.IO;
using System.Linq;

namespace LaoWuCat
{
    static class Atlas
    {
        static readonly Dictionary<string,Int32Rect> clips=new Dictionary<string,Int32Rect>();
        static readonly Dictionary<string,BitmapSource> sheets=new Dictionary<string,BitmapSource>();
        static readonly List<string> recent=new List<string>();
        static readonly Dictionary<string,WeakReference> cells=new Dictionary<string,WeakReference>();
        static readonly Dictionary<string,BitmapSource> portraits=new Dictionary<string,BitmapSource>();
        public static Stream Read(string name)
        {
            Stream result=Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
            if(result==null)throw new InvalidOperationException("缺少内嵌资源 "+name);
            return result;
        }
        static Atlas(){
            using(var reader=new StreamReader(Read("frames.txt"))){
                string line;
                while((line=reader.ReadLine())!=null){
                    var f=line.Split(' ');
                    if(f.Length==5) clips.Add(f[0],new Int32Rect(int.Parse(f[1]),int.Parse(f[2]),int.Parse(f[3]),int.Parse(f[4])));
                }
            }
        }
        static BitmapSource Sheet(string name)
        {
            BitmapSource source;recent.Remove(name);recent.Add(name);
            if(sheets.TryGetValue(name,out source))return source;
            var packed=Assembly.GetExecutingAssembly().GetManifestResourceStream(name+".lwskin");
            if(packed!=null)source=SkinTexture.Decode(packed);
            else using(var s=Read(name+".png")){
                var b=new BitmapImage();b.BeginInit();b.CacheOption=BitmapCacheOption.OnLoad;
                b.StreamSource=s;b.CreateOptions=BitmapCreateOptions.IgnoreColorProfile;b.EndInit();b.Freeze();source=b;
            }
            // Some transparent atlases have a faint matte. Suppress the matte
            // when sampling these textures, without changing opaque fur or the
            // original files. Convert before blending so RGB remains straight.
            int floor=name=="siam"?86:name=="devon"?50:name=="snow"?48:0;
            if(floor>0){
                var straight=new FormatConvertedBitmap(source,PixelFormats.Bgra32,null,0);
                int w=straight.PixelWidth,h=straight.PixelHeight;
                byte[] pixels=new byte[w*h*4];
                straight.CopyPixels(pixels,w*4,0);
                for(int i=3;i<pixels.Length;i+=4){
                    int a=pixels[i];
                    if(a<175)pixels[i]=(byte)(a<=floor?0:175*(a-floor)/(175-floor));
                }
                source=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,pixels,w*4);
                source.Freeze();
            }
            sheets[name]=source;
            if(recent.Count>4){sheets.Remove(recent[0]);recent.RemoveAt(0);}
            return source;
        }
        public static BitmapSource Sprite(string key)
        {
            BitmapSource src;
            if(portraits.TryGetValue(key,out src))return src;
            WeakReference weak;
            if(cells.TryGetValue(key,out weak)&&(src=weak.Target as BitmapSource)!=null)return src;
            int split=key.IndexOf('.');
            var crop=new CroppedBitmap(Sheet(key.Substring(0,split)),clips[key]); crop.Freeze();
            // Independent, compact portrait bitmaps keep wardrobe lists from pinning every atlas.
            if(key.EndsWith(".0") || key=="look.1" || key=="gifts.4"){
                var portrait=new WriteableBitmap(crop);portrait.Freeze(); portraits[key]=portrait;return portrait;
            }
            cells[key]=new WeakReference(crop);
            return crop;
        }
    }
    public sealed class CatVisual:FrameworkElement
    {
        static readonly int[] poses={8,9,9,9,8,0,1,1,4,5,6,7,4,5,8,10,11,14,14,3,2,2,15,0,0,0,12,13};
        string skin="orange",hat="",neck="",fx="",prop="";
        int frame=5;bool mirror;BitmapSource current;
        DispatcherTimer sparkles;
        double phase;
        public bool Still;
        public CatVisual()
        {
            RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
            IsVisibleChanged+=delegate{Animation();};
            Unloaded+=delegate{if(sparkles!=null)sparkles.Stop();};
        }
        public void Pose(string id,int f,bool right,string h,string n,string effect)
        {
            if(current!=null&&skin==id&&frame==f&&mirror==right&&h==hat&&n==neck&&effect==fx)return;
            skin=id;frame=f;mirror=right;hat=h;neck=n;fx=effect;
            current=Atlas.Sprite(Key(skin,frame));
            InvalidateVisual();Animation();
        }
        public void SetProp(string value){if(value!=prop){prop=value;InvalidateVisual();}}
        public void Dress(Outfit o,int pose=5){Pose(o.Skin,pose,false,o.Hat,o.Neck,o.Effect);SetProp(o.Prop);}
        public static string Key(string skin,int f)
        {
            if(f>=100)f=5;
            if(skin=="orange"&&f<26&&f!=5){
                if(f<4)return "cat."+f;
                if(f<8)return "look."+(f-4);
                if(f<17)return "walk."+(f-8);
                return "gifts."+(f-17);
            }
            return skin+"."+poses[f];
        }
        public void StopMotion(bool value){if(Still!=value){Still=value;Animation();}}
        void Animation()
        {
            bool show=!Still&&IsVisible&&!string.IsNullOrEmpty(fx);
            if(!show){if(sparkles!=null)sparkles.Stop();return;}
            if(sparkles==null){
                sparkles=new DispatcherTimer(DispatcherPriority.Background,Dispatcher);
                sparkles.Interval=TimeSpan.FromMilliseconds(75);
                sparkles.Tick+=delegate{phase=(phase+.125)%(2*Math.PI);InvalidateVisual();};
            }
            sparkles.Start();
        }
        protected override void OnRender(DrawingContext d)
        {
            if(current==null)return;
            double s=Math.Min(ActualWidth,ActualHeight);
            if(s<=0)return;
            d.PushTransform(new ScaleTransform(s/100,s/100));
            if(mirror)d.PushTransform(new ScaleTransform(-1,1,50,0));
            bool orig=skin=="orange"&&frame<26&&frame!=5, walking=frame>=8&&frame<=13;
            bool asleep=frame==16,loaf=frame==15;
            bool feeding=frame==17||frame==18;
            bool hasGift=frame>=100||frame>=22&&frame<=25;
            bool upright=frame==5||frame==6||frame==7||frame>=19;
            double height=walking?72:loaf?49:asleep?45:feeding?66:78;
            if(frame==14)height=69;
            double ratio=current.PixelWidth/(double)current.PixelHeight;
            height=Math.Min(height,94/ratio);
            double width=ratio*height;
            double x=(100-width)*.5,y=94-height;
            int atlasFrame=poses[frame>=100?5:frame];
            var fit=WearFit.For(orig?"original":skin,orig?frame:atlasFrame);
            double mx=fit.TopX;
            if(upright&&!feeding){
                // Stabilise the chest during the alternating paw animation.
                // Let a tilted head move naturally relative to the collar.
                double axis=fit.NeckX>0?fit.NeckX:mx;
                x+=Math.Min(Math.Max(50-x-width*axis,1-x),99-x-width);
            }
            double headX=x+width*mx,headY=y+height*fit.TopY;
            double collarX=x+width*fit.NeckX,collarY=y+height*fit.NeckY;
            int gift=frame>=100?frame-100:frame-22;
            double turn=fit.Tilt;
            d.DrawImage(current,new Rect(x,y,width,height));
            if(!string.IsNullOrEmpty(neck)&&fit.NeckY>0&&!asleep&&!feeding&&!hasGift){
                double size=height*(walking?.224:loaf?.435:upright?fit.Width:fit.Width*.92);
                if(!orig&&atlasFrame==9)size*=.88;
                size=Math.Min(size,(94-collarY)*1.29);
                // Wear from the strap, not from the centre of the pendant.
                // Rotate around the strap so it stays directly under the chin.
                double angle=walking?-18:turn*.32;
                double rad=angle*Math.PI/180;
                var accessory=Catalog.Find(neck);
                int n=accessory==null?-1:accessory.Number;
                bool bow=n==0||n==4||n==14||n==33||n==39;
                double drop=size*(accessory!=null&&accessory.Theme>=0?Art.CollarDrop804.Drop(accessory.Theme):bow?.155:.273);
                Art.Wear(d,accessory,collarX-drop*Math.Sin(rad),
                         collarY+drop*Math.Cos(rad),size,angle);
            }
            if(!string.IsNullOrEmpty(hat)){
                var accessory=Catalog.Find(hat);
                double size=height*(walking?.235:loaf||asleep?.455:feeding?.322:
                    upright?fit.Width+.048:fit.Width+.012);
                int n=accessory==null?-1:accessory.Number;
                if(n==12||n==5||n==23)size*=1.055;
                if(n==40)size*=1.12;
                if(walking)turn=-8;
                double rad=turn*Math.PI/180;
                // Keep goggles, ear bands and the brims of individual hats
                // seated on the cat, regardless of height inside their icons.
                double lift=accessory!=null&&accessory.Theme>=0?Art.HatDrop804.Lift(accessory.Theme):
                    n==40?.055:n==30?.082:n==5||n==12||n==23?.163:
                    n==26?.126:n==28||n==31||n==36||n==43||n==45?.199:
                    n==13||n==19||n==27||n==34||n==35?.245:.32;
                double reach=lift*Math.Cos(rad);
                size=Math.Min(size,(headY-.5)/(.51+reach));
                double cx=headX+size*lift*Math.Sin(rad);
                double cy=headY-size*reach;
                cx=Math.Min(99-size*.48,Math.Max(size*.48+1,cx));
                Art.Wear(d,accessory,cx,cy,size,turn);
            }
            if(hasGift&&!orig&&!(gift==0&&frame<100)){
                double sz=19.5;
                Art.Place(d,collarX-sz*.5,collarY-height*.082,sz/100);
                Art.GiftIcon(d,gift);d.Pop();
            }
            if(!string.IsNullOrEmpty(fx)){
                var item=Catalog.Find(fx);
                if(item!=null&&item.Theme>=0)Art.EffectDrop804.Animate(d,item,phase);
                else for(int i=0;i<5;i++){
                    double a=phase+i*2.1;
                    double px=new[]{12d,85,21,91,8}[i]+Math.Sin(a)*3;
                    double py=new[]{44d,20,14,55,69}[i]+Math.Cos(a)*4;
                    double z=(i%2==0?8:11)+1.3*Math.Sin(2*a);
                    d.PushOpacity(.8+.18*Math.Sin(a));Art.Wear(d,item,px,py,z,15*Math.Sin(a));d.Pop();
                }
            }
            if(!string.IsNullOrEmpty(prop)){
                // Place the toy by the tail when sleeping so it never covers the face.
                double toyX=asleep&&mx>.5?17:83;
                Art.Dot(d,toyX,94,14,2,"#341C3932");
                Art.Wear(d,Catalog.Find(prop),toyX,81,30);
            }
            if(mirror)d.Pop();d.Pop();
        }
    }
}
