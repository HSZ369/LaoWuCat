using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    partial class Checks
    {
        static void MotionTests()
        {
            foreach(var screen in new[]{new Rect(-1536,0,1536,824),new Rect(0,0,1920,1040),
                new Rect(230,-720,1280,696),new Rect(0,0,600,294),new Rect(-500,-440,470,178)})
                foreach(int size in new[]{72,180,240,320,400,480}){
                    var area=DesktopFight.Bounds(screen,size);
                    Check(area.Left>=screen.Left-.01&&area.Top>=screen.Top-.01&&area.Right<=screen.Right+.01&&
                        Math.Abs(area.Bottom-screen.Bottom)<.01&&Math.Abs(area.Width/area.Height-2.25)<.0001,"stage inside monitor work area");
                }
            int samples=0;double narrow=900,delta=0;
            for(int seed=0;seed<250;seed++){
                var m=new FightMotion(AutoFight.Create(100+seed*47%901,100+seed*27%901,seed));
                int elapsed=LanDuel.IntroMs,lh=100,rh=100;
                foreach(var beat in m.Fight.Beats){
                    int contact=elapsed+(int)Math.Ceiling(beat.DurationMs*(beat.Defense==FightDefense.Counter?.68:.48));
                    m.Seek(contact-1);
                    Check(m.LeftHP==lh&&m.RightHP==rh,"no damage before contact");
                    m.Seek(contact+1);
                    Check(m.LeftHP==beat.LeftHp&&m.RightHP==beat.RightHp,"damage at contact");
                    lh=beat.LeftHp;rh=beat.RightHp;elapsed+=beat.DurationMs;
                }
                Check(m.Length==elapsed+LanDuel.OutroMs,"end of scene");
                m.Seek(0);
                for(int i=0;i<m.Length;i+=16){
                    double x=m.Left.X,y=m.Right.X;
                    m.Seek(i);
                    delta=Math.Max(delta,Math.Max(Math.Abs(x-m.Left.X),Math.Abs(y-m.Right.X)));
                    narrow=Math.Min(narrow,m.Right.X-m.Left.X);
                    Check(m.Left.X>=90&&m.Right.X<=810&&m.Right.X-m.Left.X>75,"cats within view and do not cross");
                    Check(m.Left.Height>=0&&m.Right.Height>=0&&m.Left.Height<=90&&m.Right.Height<=90,"feet and jump envelope");
                    Check(m.LeftHP>=0&&m.RightHP>=0&&m.LeftHP<=m.LeftTrail+.001&&m.RightHP<=m.RightTrail+.001,"trailing hp");
                    samples++;
                }
                m.Seek(m.Length);Check(m.Finale&&m.Opacity==0&&m.LeftHP==lh&&m.RightHP==rh,"clean exit");
            }
            Console.WriteLine("PASS "+samples+" timeline samples, min separation "+narrow.ToString("0.0")+", max 16ms step "+delta.ToString("0.0"));
            Check(delta<=40,"no discontinuous jumps");
        }
        static DuelPlayer OutfitForShot(string skin,string head,string collar,string effect,string prop)
        {
            var s=new PetState{Total=187444,Skin=skin,Hat=head,Neck=collar,Effect=effect,Prop=prop};
            foreach(var cat in Catalog.Cats.Take(27))s.Inventory[cat.Id]=2;
            for(int j=0;j<5;j++)if(!String.IsNullOrEmpty(s.Get(j)))s.Inventory[s.Get(j)]=2;
            return new DuelPlayer(s);
        }
        static void Backdrop(DrawingContext dc)
        {
            dc.DrawRectangle(Art.Fade("#B9DEE1","#FAF2D8",74),null,new Rect(0,0,1024,576));
            Art.Dot(dc,830,107,78,78,"#35FFF2B3");
            Art.Dot(dc,830,107,54,54,"#FAF3C8");
            Art.Shape(dc,"M0 122 Q75 125 105 93 Q132 71 151 98 Q216 108 201 128 Q338 157 0 150Z","#58FFFFFF");
            Art.Shape(dc,"M0 345 C235 300 202 186 452 316 S824 225 1024 281 V576 H0Z","#A3CFC3");
            Art.Shape(dc,"M0 296 Q99 286 309 365 C523 455 690 214 1024 347 V576 H0Z","#75B3AB");
            Art.Shape(dc,"M0 370 C190 419 436 297 638 382 Q860 431 1024 362 V576 H0Z","#6D9F92");
            Art.Shape(dc,"M0 416 Q236 392 557 420 Q804 443 1024 402 V576 H0Z","#D6E7B8");
            Art.Shape(dc,"M0 457 Q325 406 583 450 T1024 428 V576 H0Z","#BCD9A6");
            Art.Shape(dc,"M0 532 C149 481 308 560 583 527 Q788 506 1024 535 V576 H0Z","#9BBE90");
            for(int j=0;j<28;j++){
                int x=(j*191+12)%1024,y=528+(j*29)%62;
                Art.Place(dc,x,y,.5+j%3*.2);
                Art.Shape(dc,"M0 0 Q-10 -3 -15 -15 Q-2 -12 0 0 Q0 -15 11 -17 Q9 -5 0 0Z","#7DAA80");
                if(j%2==0){Art.Dot(dc,-2,-21,5.5,5.5,Art.White);Art.Dot(dc,-2,-21,2.6,2.6,"#FFC25E");}
                dc.Pop();
            }
        }
        static void FightFrames(bool film)
        {
            string path="work/arena811/";
            Directory.CreateDirectory(path+"frames");
            // A neutral illustrated wallpaper stands in for the desktop. No
            // pixels from the user's work or other applications are captured.
            var backing=new Canvas{Width=1024,Height=576};
            backing.Children.Add(new Artwork(1024,576,1024,576,Backdrop));
            var a=OutfitForShot("leopard","h0","n8","","p7");
            var b=OutfitForShot("blue","h1","n0","","p3");
            var scene=new Desk.FightScene(AutoFight.Create(a.Power,b.Power,13),a,b,true,false);
            Canvas.SetLeft(scene,62);Canvas.SetTop(scene,128);backing.Children.Add(scene);
            var m=scene.Motion;
            Console.WriteLine("Duel "+a.Power+"/"+b.Power+" "+m.Length+" ms");
            if(film){
                for(int j=0;j*1000/30<m.Length;j++){
                    scene.Seek(j*1000/30);
                    Capture(backing,path+"frames/"+j.ToString("0000"),1024,576);
                }
            }else{
                Action<string,int> shot=(name,t)=>{scene.Seek(t);Capture(backing,path+name,1024,576);};
                shot("ready",1550);
                int elapsed=LanDuel.IntroMs;
                var used=new System.Collections.Generic.HashSet<string>();
                foreach(var beat in m.Fight.Beats){
                    string move=beat.Move.ToString(),defense=beat.Defense.ToString();
                    if(used.Add(move))shot(move,elapsed+(int)(.339*beat.DurationMs));
                    if(used.Add(defense))shot(defense,elapsed+(int)((beat.Defense==FightDefense.Counter?.68:.48)*beat.DurationMs)+73);
                    elapsed+=beat.DurationMs;
                }
                shot("winner",m.End+955);
                scene.Seek(2300);
                Capture(scene,path+"transparent",900,400);
            }
            Console.WriteLine("PASS rendered desktop fight "+(film?"frames":"shots"));
        }
    }
}
