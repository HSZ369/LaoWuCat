using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    // Hand-drawn side-on sprites. The four limbs have separate joint curves;
    // the chest, neck, rider and tail follow different phases of the stride.
    internal static class DerbyArt
    {
        internal static readonly string[] Silk={"#CC433D","#4151AF","#007C80","#7A4B9E","#AE5907","#266A48"};
        internal static readonly string[] Wash={"#FEE9E5","#E7EBFF","#DDF7F3","#F3E8FE","#FFEFCE","#DFF4DF"};
        static readonly string[] Coat={"#C96434","#534657","#F4DDB2","#91604C","#EDA756","#E7E7EE"};
        static readonly string[] Mane={"#642F2D","#282333","#946244","#372432","#974829","#697697"};
        static readonly string[] Dark={"#8C372A","#312B3B","#B78054","#5B392F","#AD5A23","#8D9AAF"};
        static readonly string[] Light={"#F6A666","#85708D","#FFF7DF","#D18C5B","#FFD488","#FFFFFF"};
        static readonly string[] Sky={"#7CC7D5","#FFAB83","#9AADBC","#485794"};
        static readonly string[] Glow={"#FFEFBA","#FFE5B0","#DCECCB","#F89D91"};
        static readonly string[] Range={"#659B86","#D47764","#719095","#4A6281"};
        static readonly string[] Crest={"#8ABF84","#E09862","#9CAF82","#537070"};
        static readonly string[] Field={"#99CE86","#F1C58B","#A6CB9A","#DABB92"};
        static readonly string[] Alternate={"#86BD76","#EABC7D","#96BC8F","#CFAE85"};
        static readonly Typeface Typeface=new Typeface(new FontFamily("Segoe UI, Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
        static readonly Brush[] Skies=new Brush[4];
        static readonly Pen[] BackPen=new Pen[6],NearPen=new Pen[6],BackShin=new Pen[6],NearShin=new Pen[6],Hoof=new Pen[6];
        static readonly Pen Socks=Art.Pen("#FFF1CF",3.4);
        static DerbyArt()
        {
            for(int i=0;i<4;i++)Skies[i]=Art.Fade(Sky[i],Glow[i],88);
            for(int i=0;i<6;i++){
                NearPen[i]=Art.Pen(Coat[i],7);BackPen[i]=Art.Pen(Dark[i],6.5);
                NearShin[i]=Art.Pen(Coat[i],4.5);BackShin[i]=Art.Pen(Dark[i],4.2);
                Hoof[i]=Art.Pen(Mane[i],4.7);
            }
        }

        // Stifle/elbow, hock/knee, fetlock. The hoof travels backwards on
        // the ground, then folds under the body and reaches forward in the air.
        static readonly double[,] Hind={
            {42,61,36,68,47,80}, {40,61,30,69,35,80}, {35,61,23,69,22,80}, {30,60,16,66,8,75},
            {27,59,16,62,6,64}, {32,60,20,62,19,69}, {39,61,29,62,33,71}, {44,60,38,65,48,73}
        };
        static readonly double[,] Fore={
            {68,61,78,67,87,80}, {66,62,73,70,74,80}, {60,61,61,70,60,80}, {57,61,54,67,47,77},
            {58,60,59,68,49,71}, {62,61,68,63,59,68}, {68,59,76,59,71,67}, {71,59,80,61,90,70}
        };
        static double Curve(double[,] keys,int col,double p)
        {
            double frame=(p-Math.Floor(p))*8;
            int i=(int)frame;
            double a=keys[(i+7)&7,col],b=keys[i&7,col],c=keys[(i+1)&7,col],d=keys[(i+2)&7,col],t=frame-i;
            return b+.5*t*(c-a+t*(2*a-5*b+4*c-d+t*(3*(b-c)+d-a)));
        }
        static void Leg(DrawingContext d,int i,bool back,bool far,double cycle,double bob,double motion)
        {
            double t=cycle+(back?0:-.42)+(far?.13:0);
            double[,] keys=back?Hind:Fore;
            double shift=far?(back?-4:4):0;
            var hip=new Point((back?30:65)+shift,52+bob);
            var upper=new Point(((back?36:62)+shift)*(1-motion)+motion*Curve(keys,0,t),61+bob+(Curve(keys,1,t)-61)*motion);
            var joint=new Point(((back?27:66)+shift)*(1-motion)+motion*Curve(keys,2,t),70+(Curve(keys,3,t)-70)*motion+bob*.45);
            var hoof=new Point(((back?26:67)+shift*1.8)*(1-motion)+motion*Curve(keys,4,t),80+(Curve(keys,5,t)-80)*motion);
            var pastern=new Point(joint.X*.42+hoof.X*.58,joint.Y*.42+hoof.Y*.58);
            d.DrawLine(far?BackPen[i]:NearPen[i],hip,upper);
            d.DrawLine(far?BackShin[i]:NearShin[i],upper,joint);
            d.DrawLine(far?BackShin[i]:NearShin[i],joint,hoof);
            if(!far)d.DrawLine(Socks,pastern,hoof);
            d.DrawLine(Hoof[i],hoof,new Point(hoof.X+2.8,hoof.Y+.35));
        }
        internal static void Horse(DrawingContext d,int i,double x,double y,double scale,double cycle,double motion)
        {
            Art.Place(d,x,y,scale);
            double a=cycle*2*Math.PI,bob=-motion*(1+1.4*Math.Cos(a*2-.3));
            Leg(d,i,true,true,cycle,bob,motion);Leg(d,i,false,true,cycle,bob,motion);
            Art.Place(d,26,45+bob,1,(-32+motion*(35+10*Math.Sin(a+.6))));
            Art.Shape(d,"M3 0 C-5 -8 -12 1 -30 0 C-26 7 -17 9 -13 7 Q-18 10 -23 10 Q-12 13 -5 7 L4 6Z",Mane[i]);
            Art.Shape(d,"M-1 1 Q-11 5 -19 4",null,Dark[i],1.8);
            d.Pop();
            Leg(d,i,true,false,cycle,bob,motion);Leg(d,i,false,false,cycle,bob,motion);
            Art.Place(d,0,bob,1);
            Art.Shape(d,"M17 50 Q15 37 30 37 Q52 43 67 37 C86 30 83 58 67 61 Q56 65 39 59 Q22 65 17 50Z",Coat[i]);
            Art.Shape(d,"M21 48 Q23 39 33 41",null,Light[i],2.7);
            Art.Shape(d,"M37 57 Q53 60 67 54 Q62 64 39 59Z",Dark[i]);
            Art.Place(d,66,45,1,motion*(3.7*Math.Sin(a+.45)+4));
            Art.Shape(d,"M-10 -5 C-7 -15 3 -33 14 -28 L20 -19 Q12 -16 13 4 Q14 14 1 15 L-12 8Z",Coat[i]);
            Art.Shape(d,"M-15 -7 Q-10 -15 -19 -15 Q-11 -17 -6 -16 L-11 -21 Q-4 -20 0 -22 L-4 -26 Q3 -25 9 -29 L13 -25 Q4 -23 -3 -11 L-9 -3Z",Mane[i]);
            Art.Shape(d,"M5 -24 L4 -34 Q11 -32 13 -27 L19 -35 Q22 -31 19 -25 L32 -17 Q44 -12 37 -5 Q34 -1 25 -5 L17 -8 Q6 -5 4 -16Z",Coat[i]);
            Art.Shape(d,"M3 -25 L12 -28 Q19 -29 26 -23 L18 -24 L20 -21 Q12 -24 9 -20Z",Mane[i]);
            Art.Shape(d,"M22 -21 Q29 -16 32 -12 L29 -11 L18 -18Z",Light[i]);
            Art.Shape(d,"M29 -16 L36 -13 Q42 -8 36 -5 Q32 -2 26 -5Z",Light[i]);
            Art.Dot(d,35,-10,1.9,1.6,Mane[i]);
            Art.Dot(d,17,-17,3.1,3.4,"#28222B",Art.White,.9);
            Art.Dot(d,17.5,-18,1,1,Art.White);
            Art.Shape(d,"M25 -18 L23 -8 Q11 7 -18 -9 M8 -24 L23 -8",null,Mane[i],1.8);
            Art.Shape(d,"M26 -17 L23 -8",null,Silk[i],3.1);
            Art.Dot(d,23,-8,1.8,1.8,"#FFDE6E");
            d.Pop();
            Art.Shape(d,"M35 37 L58 37 L60 52 Q60 55 55 55 L39 55 Q34 55 35 50Z",Silk[i],"#FFF5D9",1.4);
            Art.Shape(d,"M37 38 L58 38 L55 43 L41 43Z",Mane[i]);
            Art.Shape(d,"M44 36 L55 41 L50 49 L46 49 L48 43 L40 41Z","#2B3641");
            Art.Place(d,46,35+motion*1.4*Math.Sin(a*2-.4),1,motion*(3+2*Math.Cos(a)));
            Art.Shape(d,"M-9 2 Q-5 -14 7 -14 L12 -8 L4 5Z",Silk[i],"#FFF5D9",1.2);
            Art.Shape(d,"M6 -8 L11 -3 L18 -5",null,"#FFF2CF",4);
            Art.Shape(d,"M8 -9 L12 -5",null,Silk[i],4);
            // A tiny cat jockey, team-coloured helmet and windblown scarf.
            Art.Shape(d,"M-3 -9 Q-14 -14 -23 -9 L-19 -5 L-25 -2 Q-12 -3 -5 -6Z",Silk[i]);
            Art.Shape(d,"M-4 -21 L-6 -30 Q-1 -30 3 -27 L13 -28 L18 -31 L17 -21 Q23 -8 8 -8 Q-5 -8 -4 -21Z","#FFB85F","#5B3930",1.5);
            Art.Dot(d,10,-14,8,5,"#FFF1D4");
            Art.Dot(d,14,-16,1.5,1.2,"#7D3726");
            Art.Dot(d,7,-18,1.7,1.9,"#49302E");
            Art.Shape(d,"M-5 -21 C-5 -35 16 -36 19 -23 L24 -21 L22 -19 L-4 -19Z",Silk[i],"#FFF3D7",1.2);
            Art.Shape(d,"M1 -29 L5 -30 L12 -20 L7 -20Z","#FFF3D9");
            d.Pop();d.Pop();d.Pop();
        }
        internal static void Panorama(DrawingContext d,int track,double height,double scroll)
        {
            // The caller clips to width 400. Distant ridge and foreground move
            // at different speeds, with the white rail as a distance cue.
            d.DrawRectangle(Skies[track],null,new Rect(0,0,400,height));
            Art.Dot(d,294,height*.43,height*.28,height*.28,track==3?"#F4F7FF":"#FFEDAE");
            if(track==3){
                Art.Dot(d,300,height*.36,height*.24,height*.24,"#665D95");
                for(int i=0;i<16;i++)Art.Dot(d,8+i*25,(i*23%19)*height/39,1,1,"#FFEDBE");
            }else for(int i=0;i<4;i++){
                double x=i*126+27-scroll*.02;
                Art.Box(d,x,height*(i%2==0?.23:.39),38,5,2.5,"#83FFFFFF");
                Art.Dot(d,x+22,height*(i%2==0?.23:.39),8,4.5,"#82FFFFFF");
            }
            for(int i=0;i<5;i++){
                Art.Place(d,i*116-35-scroll*.015,height-7,1);
                d.PushTransform(new ScaleTransform(1,height/70));
                Art.Shape(d,"M-3 1 Q52 -55 89 -31 Q109 -21 161 1Z",Range[track]);
                Art.Shape(d,"M3 1 Q45 -13 76 -18 Q112 -21 149 1Z",Crest[track]);d.Pop();d.Pop();
            }
            Art.Box(d,0,height-9,400,10,0,Crest[track]);
            for(int i=0;i<15;i++){
                double x=i*32-scroll*.35%32;
                Art.Box(d,x,height-9,2,10,0,"#FFF3D8");
            }
            Art.Box(d,0,height-9,400,2.3,0,"#FFF5E4");
            Art.Box(d,0,height-5,400,1.5,0,"#F5E4CD");
        }
        internal static void Badge(DrawingContext d,int lane,double x,double y,double size,bool bright)
        {
            Art.Dot(d,x,y,size*.52,size*.52,Silk[lane],bright?"#FFE476":"#F6FBF0",bright?2.4:1.25);
            var n=new FormattedText((lane+1).ToString(CultureInfo.InvariantCulture),CultureInfo.InvariantCulture,FlowDirection.LeftToRight,
                Typeface,size*.72,Art.B(Art.White),1.0);
            d.DrawText(n,new Point(x-n.Width/2,y-n.Height/2-.45));
        }
        internal static void Track(DrawingContext d,DerbyRound round,double clock,double animation,bool finish)
        {
            int track=round.Card.Track;
            d.PushClip(new RectangleGeometry(new Rect(0,0,400,254),16,16));
            double leader=0;
            for(int i=0;i<6;i++)leader=Math.Max(leader,Derby.Progress(round,i,clock));
            double camera=86+255*leader+60*Math.Sin(Math.PI*leader);
            double scroll=1000*leader-camera+86,post=1000-scroll+86;
            Panorama(d,track,42,scroll);
            for(int i=0;i<6;i++){
                double top=42+35*i;
                bool mine=i==round.Ticket.A||i==round.Ticket.B;
                Art.Box(d,0,top,400,35,0,i%2==0?Field[track]:Alternate[track]);
                if(mine)Art.Box(d,0,top,400,35,0,"#4FFFEB7D");
                Art.Box(d,0,top+34,400,1,0,"#C2FFF7D5");
                for(int mark=0;mark<7;mark++){
                    double px=mark*72-scroll%72;
                    Art.Box(d,px,top+8,10,1.4,.7,"#23326A37");
                    Art.Box(d,px+24,top+25,8,1.5,.75,"#55FFFFFF");
                }
            }
            if(post<404){
                Art.Box(d,post,42,9,210,0,"#FFFDDF");
                for(int j=0;j<47;j++)Art.Box(d,post+4.5*(j%2),42+4.5*j,4.5,4.5,0,"#304348");
                Art.Box(d,post,20,3,22,0,"#FFEDCB");
                Art.Place(d,post,20,1);Art.Shape(d,"M-19 0 H2 V12 H-19 L-14 6Z","#C84243");d.Pop();
            }
            for(int i=0;i<6;i++){
                double top=42+35*i,p=Derby.Progress(round,i,clock);
                bool mine=i==round.Ticket.A||i==round.Ticket.B;
                double x=Math.Max(74,camera-1000*(leader-p));
                if(p>=1)x+=Math.Min(14,(clock-round.Time[i])*.04);
                double cycle=i*.31+animation*(2.35+.055*i),motion=clock<=0||finish?0:p>=1?.28:1;
                if(mine){
                    Art.Box(d,1,top+2,4,31,1.5,"#FFDE70");
                    Art.Box(d,x-45,top+28,37,4,2,"#FFE373");
                }
                Badge(d,i,17,top+17.5,18,mine);
                Art.Dot(d,x-22,top+30.6,16,2.4,"#493A3528");
                if(motion>.5)for(int n=0;n<4;n++){
                    double t=cycle*2+.25*n;t-=Math.Floor(t);
                    Art.Dot(d,x-35-18*t,top+28-6*t,2.7*(1-t),1.8*(1-t),"#8CFFF1BA");
                }
                Horse(d,i,x-40,top-.1,.38,cycle,motion);
                if(p>=1){
                    int place=Array.IndexOf(round.Order,i);
                    Art.Dot(d,377,top+17,10,10,place==0?"#FFDB62":"#E8F8E6");
                    var rank=new FormattedText((place+1).ToString(CultureInfo.InvariantCulture),CultureInfo.InvariantCulture,
                        FlowDirection.LeftToRight,Typeface,13,Art.B(Art.Ink),1.0);
                    d.DrawText(rank,new Point(377-rank.Width/2,top+16-rank.Height/2));
                }
            }
            Art.Box(d,0,252,400,3,0,"#FFEAC7");d.Pop();
        }
    }
}
