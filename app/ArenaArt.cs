using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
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
    }
}
