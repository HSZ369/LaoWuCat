using System;
using System.Windows;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Diagnostics;

namespace LaoWuCat
{
    partial class Checks
    {
        static void Demo(bool live)
        {
            var dir=Path.GetFullPath("work/demo-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            if(live){
                if(UpdateClient.SourceUrl!=Protocol.PublicFeed)throw new InvalidDataException("A signed public channel is required.");
                var info=UpdateClient.CheckAsync().GetAwaiter().GetResult();
                if(!info.HasNotice || info.Version!=UpdateClient.CurrentVersion)throw new InvalidDataException("The demo requires the current live notice.");
            }
            var h=new Host(dir);var s=h.S;var p=h.Panel;
            s.Total=37994;s.Today=1994;s.Love=52;s.Size=336;s.Stay=true;
            s.Draws=25;s.Pity=7;
            foreach(string id in new[]{"cow","rag","calico","gold","siam","black","h1","n0","h26","h12","h14","h5","h4","p0","p10","p12","e0","e1","e4","blue","blue","blue","blue"})s.Give(Catalog.Find(id));
            s.Inventory["blue"]=6;
            s.NewItems.Clear();s.Skin="orange";s.Muted=true;
            h.Pet.RefreshPet();
            h.Pet.Opacity=0;h.Pet.ShowActivated=false;h.Pet.Show();
            p.Opacity=0;p.ShowInTaskbar=false;p.ShowActivated=false;p.Build();p.Show();
            h.Pet.Act("rest");
            Pump(120);
            try{p.PreviewClip(live);}finally{h.Cleanup();}
        }
    }
    partial class Desk
    {
        void FilmLabel(Canvas c,string note,int i,int count){
            Box(c,555,71,6,38,Green,3);
            L(c,note,578,68,26,Ink,true);
            L(c,"老吴的猫   v"+UpdateClient.CurrentVersion+"     /     功能演示     /     测试存档",555,122,14,Sub);
            int gap=424/count;
            for(int j=0;j<count;j++)Box(c,555+gap*j,647,gap-8,6,j<=i?Green:"#B8D3C7",3);
        }
        void WearForDemo(string skin,string hat,string collar,string prop,string fx){
            s.Skin=skin;s.Hat=hat;s.Neck=collar;s.Prop=prop;s.Effect=fx;host.Change();host.Pet.Act("rest");
            host.Pet.Hit();
        }
        static BitmapSource TileCapture(FrameworkElement e){
            e.UpdateLayout();
            var b=new RenderTargetBitmap((int)Math.Ceiling(e.ActualWidth),(int)Math.Ceiling(e.ActualHeight),96,96,PixelFormats.Pbgra32);
            b.Render(e);return b;
        }
        internal void PreviewClip(bool live)
        {
            const int w=1040,h=704,rate=24;
            string file=live?"docs/v"+UpdateClient.CurrentVersion+"/demo.mp4":"docs/Preview.mp4";
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            var proc=Process.Start(new ProcessStartInfo{
                FileName="ffmpeg.exe",Arguments="-loglevel error -y -f rawvideo -pixel_format bgra -video_size 1040x704 -framerate 24 -i pipe:0 -an -c:v libx264 -pix_fmt yuv420p -crf 16 -preset veryfast -movflags +faststart "+file,
                WorkingDirectory=Directory.GetCurrentDirectory(),UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true});
            Canvas back=C(w,h);int part=-1;
            var titles=new[]{"每敲 "+PetState.TicketCost+" 次，得 1 张抽奖券","换一只猫，戴上新帽子","头饰、领饰、特效和摆件","扭蛋十连，收集新装扮","一键填充，三份升一档","解锁礼物，让它叼给你","原地陪伴，趴下打个盹","点开小铃铛，查看作者来信"};
            byte[] pixels=new byte[w*h*4];
            var target=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
            var sw=Stopwatch.StartNew();
            var stream=proc.StandardInput.BaseStream;
            try{
                for(int frame=0;frame<rate*(live?31:27);frame++){
                    int scene=frame<rate*4?0:frame<rate*7?1:frame<rate*10?2:frame<rate*14?3:frame<rate*19?4:frame<rate*23?5:frame<rate*27?6:7;
                    if(part!=scene){
                        part=scene;back.Children.Clear();back.Background=Art.Fade("#F9F4E7","#C4E6D7",125);
                        Box(back,548,189,430,430,"#8CFFFFFF",215);
                        FilmLabel(back,titles[part],part,live?8:7);
                        back.Measure(new Size(w,h));back.Arrange(new Rect(0,0,w,h));back.UpdateLayout();
                        if(part==1)Navigate(1,0);
                        if(part==2){WearForDemo("blue","h1","n0","p0","e0");Navigate(1,1);}
                        if(part==3)Navigate(2,0);
                        if(part==4)Navigate(2,1);
                        if(part==5){Navigate(3,0);giftIndex=4;Build();host.Action("gift4");}
                        if(part==6){Navigate(0);host.Action("sleep");}
                        if(part==7){s.Mini=false;Navigate(0);host.Action("rest");}
                    }
                    if((part==0||part==2)&&frame%8==0)host.OnKey();
                    if(frame==rate*5){WearForDemo("blue","","","","");Build();}
                    if(frame==rate*6){WearForDemo("blue","h1","","","");Navigate(1,1);}
                    if(frame==rate*8){WearForDemo("blue","h1","n0","p0","e0");Navigate(1,4);}
                    if(frame==rate*9){WearForDemo("blue","h1","n0","p12","e1");Build();}
                    if(frame==rate*11+8)DrawNow(10);
                    if(frame==rate*15){slots.AddRange(host.Game.Fill(fuelRank,slots));Build();}
                    if(frame==rate*16)FuseAsk();
                    if(frame==rate*17)Checks.Click(this,"确认融合");
                    if(frame==rate*21){giftIndex=19;Build(true);host.Action("gift19");}
                    if(frame==rate*24){s.Mini=true;Build();}
                    if(frame==rate*28)Checks.Click(this,"版本与公告");
                    Checks.Pump(2);
                    var draw=new DrawingVisual();
                    using(var ctx=draw.RenderOpen()){
                        ctx.DrawRectangle(new VisualBrush(back),null,new Rect(0,0,w,h));
                        var app=TileCapture(Frame);
                        ctx.DrawImage(app,new Rect(42+(468-app.Width)*.5,(704-app.Height)*.5,app.Width,app.Height));
                        var pet=TileCapture((FrameworkElement)host.Pet.Content);
                        ctx.DrawImage(pet,new Rect(763-pet.Width/2,605-pet.Height,pet.Width,pet.Height));
                    }
                    target.Clear();target.Render(draw);
                    target.CopyPixels(pixels,w*4,0);stream.Write(pixels,0,pixels.Length);
                    int wait=(int)Math.Round(1000.0*(frame+1)/rate-sw.Elapsed.TotalMilliseconds);
                    if(wait>0)Checks.Pump(wait);
                }
            }finally{stream.Close();proc.WaitForExit();Console.WriteLine("Demo exit "+proc.ExitCode+" duration "+sw.Elapsed);}
            if(proc.ExitCode!=0)throw new IOException("Video export failed.");
        }
    }
}
