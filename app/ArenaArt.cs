using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LaoWuCat
{
    partial class Desk
    {
        static readonly string[] MoveWash={"#FFEADB","#DCF4E9","#EAE6FF"};
        static readonly string[] MoveInk={"#A04C27","#16604D","#594398"};
        static void TinyStar(DrawingContext dc,double x,double y,double size,string color)
        {
            Art.Place(dc,x,y,size/10);
            Art.Shape(dc,"M0 -10 Q1.8 -1.8 8 0 Q1.8 1.8 0 10 Q-1.8 1.8 -8 0 Q-1.8 -1.8 0 -10Z",color);
            dc.Pop();
        }
        static void Fish(DrawingContext dc,bool active)
        {
            string edge=active?"#B7602F":"#AAC1B6",fill=active?"#FFC964":"#F8FCF7";
            Art.Shape(dc,"M45 16 Q52 10 59 7 L56 20 59 32 Q51 30 45 24Z",active?"#FF9551":fill,edge,2.9);
            Art.Shape(dc,"M2 20 Q22 -8 47 20 Q22 48 2 20Z",fill,edge,2.9);
            if(!active)return;
            Art.Shape(dc,"M21 7 Q28 20 21 33 M29 8 L31 14 M37 12 L38 15",null,edge,2.2);
            Art.Dot(dc,14,19,2.8,2.8,Ink);
            Art.Shape(dc,"M7 22 Q19 33 36 25 Q20 38 7 22","#FFECAC");
        }
        static Artwork FishIcon(Canvas canvas,double x,double y,double w,bool active)
        {
            return A(canvas,new Artwork(w,w*2/3,62,40,dc=>Fish(dc,active)),x,y);
        }
        static void ArenaBanner(Canvas canvas,double y)
        {
            Box(canvas,0,y,W,158,Ink,19).Background=Art.Fade("#113E3B","#247C65",2);
            A(canvas,new Artwork(W,158,W,158,dc=>{
                dc.PushClip(new RectangleGeometry(new Rect(0,0,W,158),19,19));
                Art.Dot(dc,298,78,110,110,"#0AFFFFFF","#1BFFFFFF",1.5);
                Art.Dot(dc,298,78,91,91,"#0EFFFFFF","#22FFFFFF",1.4);
                Art.Dot(dc,298,78,69,69,"#FFEBB1");
                Art.Shape(dc,"M60 162 Q213 123 322 129 Q371 123 409 104 V165Z","#327E67");
                Art.Shape(dc,"M138 162 Q301 119 410 137 V167Z","#266B5A");
                Art.Dot(dc,298,139,59,6,"#2D102F2C");
                TinyStar(dc,224,38,10,"#FFD36A");TinyStar(dc,375,84,8,Mint);
                TinyStar(dc,177,97,5,White);TinyStar(dc,209,65,4,"#FFF1BC");TinyStar(dc,359,19,4,White);
                Art.Place(dc,370,39,.55,23);Fish(dc,true);dc.Pop();
                Art.Place(dc,189,119,.61,-17);Fish(dc,true);dc.Pop();
                dc.Pop();
            }),0,y);
        }
        static void MovePicture(Canvas c,int i,double x,double y,double size)
        {
            A(c,new Artwork(size,size,64,64,dc=>{
                if(i==0){
                    Art.Shape(dc,"M4 44 L15 39 M9 51 L22 44 M18 55 L25 51",null,"#F48345",3.8);
                    Art.Place(dc,30,29,1,25);
                    Art.Shape(dc,"M-15 12 C-16 6 -10 5 -8 -1 Q-1 -14 8 -1 C11 4 18 6 16 13 C14 23 5 18 0 18 C-8 18 -13 22 -15 12Z","#FF9C53",MoveInk[0],2.6);
                    for(int k=0;k<4;k++){
                        double yy=k==0||k==3?-7:-17;
                        Art.Dot(dc,k*12-18,yy,4.6,6.6,"#FFC078",MoveInk[0],2.6);
                    }
                    Art.Shape(dc,"M-7 9 L-3 4",null,White,2.8);
                    dc.Pop();
                }else if(i==1){
                    Art.Shape(dc,"M32 4 Q44 13 56 12 L54 32 Q51 50 32 59 Q13 50 10 32 L8 12 Q21 13 32 4Z","#76D8B1",MoveInk[1],3.2);
                    Art.Shape(dc,"M32 12 Q39 17 49 18 Q48 41 32 51Z","#37AD88");
                    Art.Shape(dc,"M15 20 L17 31 M23 30 L30 37 43 23",null,White,3.8);
                }else{
                    Art.Shape(dc,"M5 38 Q4 11 36 12 L33 5 53 13 36 26 37 19 Q19 17 16 34Z","#B39AF0",MoveInk[2],2.6);
                    Art.Shape(dc,"M59 27 Q60 54 28 53 L31 60 11 52 28 39 27 46 Q45 48 48 31Z","#9671DA",MoveInk[2],2.6);
                    TinyStar(dc,32,32,9,MoveInk[2]);TinyStar(dc,54,23,5,"#F5A75C");
                }
            }),x,y);
        }
        static void FishFlight(Canvas c,bool won)
        {
            var fish=FishIcon(c,182,148,40,true);
            var t=new TranslateTransform();fish.RenderTransform=t;
            var duration=TimeSpan.FromMilliseconds(760);
            var ease=new QuadraticEase{EasingMode=EasingMode.EaseInOut};
            t.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(0,won?-102:102,duration){EasingFunction=ease});
            var arc=new DoubleAnimationUsingKeyFrames{Duration=duration};
            arc.KeyFrames.Add(new LinearDoubleKeyFrame(0,KeyTime.FromPercent(0)));
            arc.KeyFrames.Add(new EasingDoubleKeyFrame(-101,KeyTime.FromPercent(.66)){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}});
            arc.KeyFrames.Add(new EasingDoubleKeyFrame(-77,KeyTime.FromPercent(1)){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseIn}});
            t.BeginAnimation(TranslateTransform.YProperty,arc);
            fish.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(1,0,TimeSpan.FromMilliseconds(145)){BeginTime=TimeSpan.FromMilliseconds(650)});
        }
    }
}
