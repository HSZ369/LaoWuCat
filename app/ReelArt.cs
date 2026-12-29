using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    // All illustrations are vector artwork. Cache the tiny symbol drawings so
    // the animation only moves frozen artwork and never allocates new paths.
    internal static class ReelArt
    {
        const string Cocoa="#803D2B",Blue="#113857",Cream="#FFFAE9",Raspberry="#932346";
        static readonly DrawingGroup[] Icons=new DrawingGroup[9];
        internal static void Put(DrawingContext d,int symbol,double cx,double cy,double size)
        {
            if(Icons[symbol]==null){
                var g=new DrawingGroup();
                using(var p=g.Open()){
                    Art.Dot(p,51,89,31,5,"#180F3649");
                    switch(symbol){
                        case 0:Cat(p);break;case 1:Fish(p);break;case 2:Gem(p);break;
                        case 3:Bell(p);break;case 4:Clover(p);break;case 5:Yarn(p);break;
                        case 6:Cherries(p);break;case 7:Wild(p);break;case 8:Moon(p);break;
                    }
                }
                g.Freeze();Icons[symbol]=g;
            }
            Art.Place(d,cx-size*.5,cy-size*.5,size/100);d.DrawDrawing(Icons[symbol]);d.Pop();
        }
        internal static void Star(DrawingContext d,double x,double y,double size,string hue)
        {
            Art.Place(d,x,y,size/20);
            Art.Shape(d,"M-9 0 Q-2 -1 0 -11 Q2 -1 9 0 Q2 1 0 11 Q-2 1 -9 0Z",hue);d.Pop();
        }
        static void Cat(DrawingContext d)
        {
            Art.Shape(d,"M26 54 Q5 49 6 70 Q7 89 30 76Z","#F3B447",Cocoa,4);
            Art.Shape(d,"M23 82 Q18 57 34 49 L63 50 Q79 58 74 83 Q49 97 23 82Z","#FFF3D1",Cocoa,4);
            Art.Shape(d,"M66 74 Q91 78 87 48 Q100 30 89 24 Q71 15 73 40 Q73 50 66 55",Cream,Cocoa,4);
            Art.Shape(d,"M76 38 L90 39 M80 25 L80 30 M87 25 L87 30",null,Cocoa,3);
            Art.Box(d,22,55,49,12,6,"#F64F41",Cocoa,3);
            Art.Shape(d,"M15 28 C11 3 17 2 34 16 Q46 12 57 16 C76 1 80 6 76 30 C86 55 66 60 45 60 C21 60 5 50 15 28Z",Cream,Cocoa,4.2);
            Art.Shape(d,"M19 25 L18 11 30 19Z M61 19 L73 11 72 25Z","#F88A73");
            Art.Shape(d,"M32 18 Q40 15 52 18 Q46 32 32 18Z M57 21 Q75 20 74 37 Q61 37 57 21Z","#F6AF36");
            Art.Shape(d,"M23 37 Q28 29 34 37 M53 37 Q60 29 65 37 M38 43 Q42 49 46 43 Q50 49 54 43",null,Cocoa,3.7);
            Art.Dot(d,45.5,40,3.1,2,"#E36549");Art.Dot(d,26,44,5,3,"#FFA58B");Art.Dot(d,65,44,5,3,"#FFA58B");
            Art.Dot(d,46,78,14,13,"#FFD742","#9F541E",3.8);Star(d,46,77,17,"#B86212");
            Art.Shape(d,"M20 82 Q31 69 37 85",Cream,Cocoa,3.6);Star(d,11,14,13,"#F9BE32");
        }
        static void Fish(DrawingContext d)
        {
            Art.Place(d,1,0,1);d.PushTransform(new RotateTransform(-15,50,50));
            Art.Shape(d,"M31 30 Q47 4 62 16 L61 32 M29 69 Q46 92 58 83 L56 65","#FFBD4C",Cocoa,4);
            Art.Shape(d,"M70 46 Q97 15 94 32 Q90 48 95 65 Q94 75 73 58Z","#FE8448",Cocoa,4);
            Art.Shape(d,"M10 45 Q33 3 80 51 Q35 100 10 56 L17 51Z","#FA633A",Cocoa,4);
            Art.Shape(d,"M18 59 Q42 62 70 55 Q40 85 18 59Z","#FFCE7C");
            Art.Dot(d,31,44,11,11,Cream,Cocoa,2.5);Art.Dot(d,28,44,5,6,Cocoa);Art.Dot(d,27,42,1.8,2,Cream);
            Art.Shape(d,"M42 32 Q56 46 42 66 M56 38 Q63 42 58 46 M65 44 Q72 48 65 51",null,"#B82E20",3);
            Art.Shape(d,"M37 30 L47 31 M24 59 L29 59",null,Cream,4);
            Art.Shape(d,"M41 56 Q55 42 62 56 Q56 69 41 56Z","#FFC35D",Cocoa,3);
            d.Pop();d.Pop();
            Art.Dot(d,20,23,5,5,"#C5F7FB","#388ABC",2);Art.Dot(d,10,33,3,3,null,"#388ABC",2);
        }
        static void Gem(DrawingContext d)
        {
            const string line="#4B2579";
            Art.Shape(d,"M9 40 L28 13 H72 L91 40 L50 88Z","#7252DA",line,5);
            Art.Shape(d,"M12 38 L29 15 43 38Z M51 86 L44 42 69 42Z","#C65FFF");
            Art.Shape(d,"M30 16 L51 15 41 38Z M51 15 L73 15 63 38Z","#DDAAFF");
            Art.Shape(d,"M44 37 L52 17 62 37Z M53 80 L71 42 87 42Z","#955AED");
            Art.Shape(d,"M33 42 L67 42 50 84Z","#BD73FB");
            Art.Shape(d,"M12 40 H88 M27 17 L38 40 50 84 65 40 75 20 M38 39 L51 16 65 39",null,line,3);
            Art.Shape(d,"M21 35 L31 21 M44 48 L49 64",null,"#F6E2FF",5);
            Star(d,77,22,32,"#FFFCEA");Star(d,20,68,16,"#7F43C8");
        }
        static void Bell(DrawingContext d)
        {
            Art.Dot(d,50,20,11,12,"#FFBD44",Cocoa,4);
            Art.Dot(d,50,18,5,6,Cream);
            Art.Shape(d,"M50 28 Q14 -2 14 21 Q11 52 50 28 Q88 51 86 20 Q87 0 50 28Z","#EB5150","#932333",3.7);
            Art.Shape(d,"M17 24 L34 21 M79 20 L64 23",null,"#FF9E8B",5);
            Art.Dot(d,50,79,10,10,"#F8982A",Cocoa,4.4);
            Art.Shape(d,"M18 69 C29 56 16 26 50 25 C84 26 71 56 82 69Z","#FFCD37",Cocoa,4.1);
            Art.Shape(d,"M59 31 Q75 39 72 66 H54 Q68 55 59 31Z","#FF962F");
            Art.Box(d,13,64,74,14,7,"#FFB72D",Cocoa,4);
            Art.Shape(d,"M33 54 Q33 39 43 37 M23 70 H39",null,"#FFFFC0",6);
            Art.Dot(d,50,25,7,7,"#F14D3C","#932333",3);
            Star(d,86,46,19,"#F77822");
        }
        static void Clover(DrawingContext d)
        {
            Art.Shape(d,"M46 47 Q75 58 73 90",null,"#165F55",9);
            Art.Shape(d,"M46 47 Q74 60 73 88",null,"#76D73B",4.5);
            for(int i=0;i<4;i++){
                d.PushTransform(new RotateTransform(i*90-19,47,47));
                Art.Shape(d,"M47 51 C43 47 17 32 27 15 Q35 6 47 13 Q60 4 67 18 C75 33 53 48 47 51Z",i%2==1?"#48CB79":"#89D849","#156556",4);
                Art.Shape(d,"M48 43 L48 17 C71 4 74 29 48 43Z","#339E63");
                Art.Shape(d,"M33 25 Q33 18 40 19",null,"#E9FFAC",4.5);d.Pop();
            }
            Art.Dot(d,47,47,10,10,"#FFC92B","#176153",3);Art.Dot(d,44,44,3,3,Cream);
        }
        static void Yarn(DrawingContext d)
        {
            const string edge="#1D528E";
            Art.Shape(d,"M51 79 Q54 92 75 88 Q93 85 85 72 Q82 64 92 64",null,edge,9);
            Art.Shape(d,"M51 79 Q54 92 75 88 Q93 85 85 72 Q82 64 92 64",null,"#73D8FD",4);
            Art.Dot(d,45,48,36,36,"#45BCF1",edge,4.4);
            Art.Shape(d,"M12 54 Q41 17 72 26 M16 65 Q45 28 77 36 M23 70 Q45 41 81 45 M39 82 Q38 61 18 42 M49 83 Q49 59 27 36 M61 80 Q63 59 37 28 M71 72 Q71 46 50 22",null,"#2474BB",3.4);
            Art.Shape(d,"M10 50 Q29 31 45 25 M14 58 Q31 38 45 34 M24 73 Q37 56 45 54",null,"#ABF1FF",4.5);
            Art.Shape(d,"M40 15 Q80 26 80 55 Q74 68 68 73 Q62 42 27 25Z","#50BAEF",edge,3.3);
            Art.Shape(d,"M39 22 Q61 29 72 51 M46 34 Q63 43 70 62",null,"#ADF4FF",3.8);
        }
        static void Cherries(DrawingContext d)
        {
            Art.Shape(d,"M29 60 Q53 34 47 15 M69 63 Q67 33 47 15",null,"#266250",7);
            Art.Shape(d,"M31 56 Q50 35 47 15 M69 63 Q67 33 47 15",null,"#6ABC41",2.6);
            Art.Shape(d,"M48 17 Q72 4 86 25 Q61 39 48 17Z","#8ED751","#266250",4);
            Art.Shape(d,"M48 17 L70 21",null,"#266250",3);
            Art.Dot(d,29,64,21,21,"#ED3462",Raspberry,4);
            Art.Dot(d,68,66,22,22,"#ED3462",Raspberry,4);
            Art.Shape(d,"M12 66 Q22 84 45 69 Q28 96 12 66 M51 72 Q72 85 88 65 Q85 78 73 84 Q57 88 51 72Z","#BE2A54");
            Art.Shape(d,"M17 62 Q17 55 25 54 M56 63 Q56 55 66 55",null,"#FFD4DA",6);Star(d,34,26,15,"#FA9A4A");
        }
        static void Wild(DrawingContext d)
        {
            Art.Shape(d,"M50 3 L61 15 78 11 81 29 96 36 90 51 96 68 79 74 75 91 59 87 47 97 35 86 18 90 16 72 3 61 11 47 6 30 24 22 33 7Z","#FFE577","#B9591F",3.2);
            Art.Dot(d,50,48,36,36,"#F4932C","#FFF6BD",4);Art.Dot(d,50,48,30,30,"#FFCB3A","#C55A1A",2);
            Art.Shape(d,"M29 53 C24 40 46 28 52 32 C72 34 84 62 61 58 Q51 54 43 58 Q31 61 29 53Z","#944226");
            Art.Dot(d,27,37,6,7,"#944226");Art.Dot(d,41,25,6,8,"#944226");
            Art.Dot(d,59,25,6,8,"#944226");Art.Dot(d,74,37,6,7,"#944226");
            Art.Box(d,12,58,76,34,10,"#BB3632","#862527",3);
            Label(d,"百搭",50,74,26,Cream);Star(d,82,20,23,Cream);
        }
        static void Moon(DrawingContext d)
        {
            Art.Dot(d,50,50,44,43,"#4D469E","#362974",4);
            Art.Dot(d,50,50,39,38,"#675BC5","#A5B6FF",2);
            Art.Shape(d,"M56 16 C18 6 4 64 46 77 Q74 85 85 54 C50 67 31 37 56 16Z","#FFD95D","#412C76",3.7);
            Art.Shape(d,"M45 20 Q24 21 24 42",null,Cream,5);
            Star(d,69,31,30,"#FFF4B6");Star(d,86,15,14,"#ECAE41");Star(d,15,76,18,"#FFF0A7");
            Art.Dot(d,75,44,2,2,Cream);Art.Dot(d,50,85,2,2,Cream);
        }
        static readonly Typeface Face=new Typeface(new FontFamily("Microsoft YaHei UI, Microsoft YaHei, Segoe UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
        static void Label(DrawingContext d,string t,double x,double y,double size,string ink)
        {
            var f=new FormattedText(t,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,Face,size,Art.B(ink),1.0);
            d.DrawText(f,new Point(x-f.Width/2,y-f.Height/2));
        }
        internal static void Cabinet(DrawingContext d)
        {
            d.PushTransform(new RotateTransform(6,38,36));
            Art.Dot(d,40,61,30,4,"#23203A5B");
            Art.Box(d,64,28,9,16,4,"#FFA637",Cocoa,1.7);
            Art.Shape(d,"M70 37 L73 19",null,Cocoa,4.6);Art.Shape(d,"M70 37 L73 19",null,"#FFDE80",2.2);
            Art.Dot(d,73,16,5,5,"#FA6047",Cocoa,1.7);Art.Dot(d,72,15,1.6,1.5,Cream);
            Art.Box(d,9,11,57,48,9,"#283966",Blue,2);
            Art.Box(d,8,9,57,46,9,"#485396",Blue,2);
            Art.Box(d,16,5,41,14,6,"#FFC854",Cocoa,1.7);
            for(int x=0;x<5;x++)Art.Dot(d,23+x*7,11,1.8,1.8,Cream);
            Art.Box(d,10,17,53,26,5,"#FFC854",Blue,2);
            for(int x=0;x<3;x++){
                Art.Box(d,12.5+x*16.5,19.5,15,21,3,Cream);
                Put(d,x==1?0:6,20+x*16.5,30,16);
            }
            Art.Box(d,16,46,23,5,2,Blue);Art.Box(d,44,46,14,5,2,"#FFD566");
            Art.Box(d,5,54,64,7,3,"#FFB446",Cocoa,1.8);
            Star(d,8,10,12,"#FFB338");Star(d,58,12,10,Cream);
            d.Pop();
        }
    }
    partial class Desk
    {
        void ReelIcon(Canvas c){A(c,new Artwork(80,68,80,68,ReelArt.Cabinet),0,0);}
    }
}
