using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    // Coordinates are in hundredths of a tile's width. Only the lightweight
    // Image belongs to a particular hand. The frozen artwork can be shared.
    internal static class MahjongArt
    {
        const string Ink="#142C46",Red="#C81F32",Jade="#007650",Blue="#164E8A",Milk="#FFFCED";
        static readonly DrawingImage[,] images=new DrawingImage[29,8];
        static readonly string[] suits={"万","筒","条"};
        static readonly string[] digits={
            "M2 5 L8 1 V20 M3 20 H13",
            "M1 5 C4 -2 15 0 13 7 C12 11 5 15 1 20 H14",
            "M1 4 C6 -1 14 0 13 6 Q13 10 7 10 C17 10 15 24 1 19",
            "M11 20 V1 H10 L0 14 H15",
            "M13 1 H3 L2 10 C16 4 18 25 1 19",
            "M12 1 C5 1 0 9 1 15 C2 23 14 22 14 14 C14 8 6 7 2 12",
            "M0 1 H14 Q6 12 4 20",
            "M7 10 C-2 8 0 1 7 1 C15 1 15 8 7 10 C-2 12 -1 21 7 21 C16 21 16 12 7 10",
            "M2 20 C9 20 15 12 13 6 C12 -1 1 -1 1 7 C1 13 8 14 13 10"
        };
        // Original brush silhouettes, with no dependency on symbol fonts.
        static readonly string[] numerals={
            "M1 21 Q16 22 52 16 Q59 16 65 23 Q64 26 57 26 Q43 25 10 30 Q5 30 1 21Z",
            "M10 8 Q24 10 47 4 Q53 3 57 11 Q55 14 45 14 L19 17 Q13 17 10 8Z M1 34 Q17 35 54 29 Q61 28 65 37 Q63 39 55 39 Q39 37 9 43 Q4 43 1 34Z",
            "M8 5 Q27 6 50 1 Q56 1 59 7 L15 12 Q11 11 8 5Z M14 19 Q25 20 44 16 Q50 15 53 22 L22 26 Q17 26 14 19Z M1 35 Q16 36 54 31 Q62 30 65 38 Q62 40 55 40 Q28 39 10 43 Q4 43 1 35Z",
            "F1 M2 5 Q7 4 12 7 L54 2 L64 8 L60 41 Q55 46 51 39 L15 42 Q10 46 7 40Z M13 14 L15 35 L51 32 L54 10Z M22 11 L31 10 Q32 29 15 33 Q23 22 22 11Z M35 10 L44 8 L43 21 L52 20 L52 28 Q33 32 35 23Z",
            "M7 6 Q29 6 54 1 L61 8 L38 11 L34 18 L48 15 L56 20 L52 32 L60 31 L66 39 Q43 37 8 43 L1 35 L20 34 L23 25 L13 26 L8 19 L25 18 L28 12 L14 14Z M32 24 L29 34 L43 32 L45 22Z",
            "M22 1 Q33 -2 40 6 L35 12 Q45 12 55 9 L63 17 L9 23 L3 15 L29 13Z M16 24 L28 25 Q21 40 2 44 Q14 32 16 24Z M38 23 Q56 25 61 37 Q62 43 54 44Z",
            "M18 2 L30 4 L29 17 L58 8 L65 16 L29 25 L29 33 Q30 37 48 34 L53 25 L60 38 Q59 45 32 44 Q19 43 19 36 L19 27 L7 31 L0 23 L19 19Z",
            "M17 7 L28 12 Q25 36 0 43 Q15 29 17 7Z M32 4 L44 1 Q48 18 66 34 L55 42 Q40 31 32 4Z",
            "M19 1 L30 4 L29 13 L44 9 L54 14 L46 31 Q43 38 55 35 L60 24 L65 39 Q60 46 43 44 Q31 43 35 33 L41 19 L28 21 Q23 40 1 44 Q13 35 17 22 L7 24 L1 16 L19 14Z"
        };

        internal static FrameworkElement Tile(int face,double width,bool highlighted=false,bool wildcard=false)
        {
            if(width<=0||Double.IsNaN(width)||Double.IsInfinity(width))throw new ArgumentOutOfRangeException("width");
            if(face<0||face>27){face=-1;wildcard=false;}
            bool small=width<38;
            int style=(small?1:0)|(highlighted?2:0)|(wildcard?4:0);
            DrawingImage source;
            lock(images){
                source=images[face+1,style];
                if(source==null){
                    var group=new DrawingGroup();
                    using(var d=group.Open())Paint(d,face,small,highlighted,wildcard);
                    source=new DrawingImage(group);source.Freeze();images[face+1,style]=source;
                }
            }
            var image=new Image{Width=width,Height=1.36*width,Source=source,Stretch=Stretch.Fill,
                RenderTransformOrigin=new Point(.5,.5)};
            string label=face<0?"牌背":face==27?"红中":"一二三四五六七八九"[face%9]+suits[face/9];
            AutomationProperties.SetName(image,label+(wildcard?" 百搭":""));
            return image;
        }

        static void Paint(DrawingContext d,int face,bool small,bool lit,bool wild)
        {
            // A fixed transparent bound prevents different motifs changing the
            // scale, even when the tile is rotated for one of the side seats.
            d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,100,136));
            Art.Box(d,1,4,98,132,12,"#40001812");
            d.DrawRoundedRectangle(Art.Fade("#43B68C","#176D52",18),Art.Pen("#154C40",1.4),new Rect(1.2,3,97.6,131),11,11);
            if(!small)Art.Shape(d,"M6 128 Q8 131 14 131 H82",null,"#888BFFCA",1.5);
            d.DrawRoundedRectangle(Art.Fade("#F3EACE","#B4AB94",30),null,new Rect(1.2,2,97.6,127),10,10);
            d.DrawRoundedRectangle(Art.Fade(lit?"#FFF9D2":"#FFFFFD",lit?"#FFE9A3":"#F4F0E0",63),
                Art.Pen(lit?"#F19A27":"#CCC4AD",2),new Rect(1.2,1.2,97.6,121.5),10,10);
            Art.Box(d,3,3,94,118,8,null,"#ECFFFFFF",2);
            if(!small)Art.Shape(d,"M7 60 L7 13 Q7 7 14 7 H67",null,"#A0FFFFFF",2.2);
            if(face<0)Back(d,small);
            else if(face==27){
                Art.Shape(d,"M12 31 L24 35 L78 31 L88 37 L85 88 Q81 96 73 89 L27 92 Q20 98 16 90Z M27 48 L28 79 L72 76 L74 44Z",Red);
                Art.Shape(d,"M40 12 Q48 8 59 15 L56 102 Q55 115 48 117 Q44 115 43 103 L43 25Z",Red);
            }else{
                int n=face%9+1;
                if(wild)d.PushTransform(new MatrixTransform(1,0,0,.86,0,16));
                if(face<9)Characters(d,n,small);
                else if(face<18)Circles(d,n,small);
                else Bamboo(d,n,small);
                if(wild)d.Pop();
                Art.Place(d,small?10:9,small?9:8,small?1.04:.88);
                Art.Shape(d,digits[n-1],null,face<9?Red:face<18?Blue:Jade,small?4.4:4.2);
                d.Pop();
            }
            if(lit)Art.Box(d,3,3,94,118,9,null,"#F5A528",small?5.4:4);
            if(wild){
                Art.Dot(d,84,16,14,14,"#FDCA4F","#BB5F09",2.2);
                Art.Shape(d,"M84 4 Q86 14 96 16 Q86 18 84 28 Q82 18 72 16 Q82 14 84 4Z","#A14B0C");
            }
        }

        static void Characters(DrawingContext d,int n,bool small)
        {
            Art.Place(d,small?31:25,small?23:19,small?.85:.91);
            Art.Shape(d,numerals[n-1],Ink);d.Pop();
            if(small){
                Art.Shape(d,"M14 70 L79 66 L87 76 L47 79 L46 84 L68 82 L78 87 Q74 120 61 119 L48 108 Q61 110 63 106 L65 94 L43 95 Q35 114 12 120 Q30 101 32 79 L20 81Z",Red);
                return;
            }
            Art.Shape(d,"M19 69 L78 66 M33 64 L35 73 M64 63 L62 72 M29 79 L30 94 L70 92 L71 77Z M30 86 L70 84 M24 117 L23 101 L77 98 L76 116 L70 114 M49 78 L50 109 M36 111 L63 108 L61 105",null,Red,5.8);
        }

        static void Coin(DrawingContext d,double x,double y,double radius,string color,bool small)
        {
            double band=small?.28:.23;
            Art.Dot(d,x,y,radius,radius,color);
            Art.Dot(d,x,y,radius*(1-band),radius*(1-band),Milk);
            Art.Dot(d,x,y,radius*.51,radius*.51,color);
            if(!small&&radius>=13){
                Art.Dot(d,x,y,radius*.19,radius*.19,Milk);
                for(int i=0;i<6;i++){
                    double t=i*Math.PI/3;
                    Art.Dot(d,x+Math.Cos(t)*.87*radius,y+Math.Sin(t)*.87*radius,.82,.82,"#90FFFFFF");
                }
            }
        }
        static void Circles(DrawingContext d,int n,bool small)
        {
            if(n==1){
                Art.Dot(d,50,66,37,37,Blue);
                Art.Dot(d,50,66,32,32,Jade,Milk,3);
                for(int i=0;i<8;i++){
                    Art.Place(d,50,66,1,45*i);
                    Art.Shape(d,"M-7 -22 C-7 -31 7 -31 7 -22 Q7 -17 0 -13 Q-7 -17 -7 -22Z",Milk);
                    Art.Dot(d,0,-22,3.6,4.4,Jade);d.Pop();
                }
                Art.Dot(d,50,66,13,13,Red,Milk,3);
                Art.Dot(d,50,66,5,5,"#F9C44B");return;
            }
            if(n==2){Coin(d,50,36,20,Jade,small);Coin(d,50,90,20,Blue,small);return;}
            if(n==3){
                Coin(d,small?37:35,small?43:39,14.5,Blue,small);
                Coin(d,52,small?72:70,14.5,Red,small);Coin(d,68,101,14.5,Jade,small);return;
            }
            if(n<=5){
                double r=n==4?16:14,y=small?50:45;
                Coin(d,29,y,r,Blue,small);Coin(d,71,y,r,Jade,small);
                Coin(d,29,96,r,Jade,small);Coin(d,71,96,r,Blue,small);
                if(n==5)Coin(d,50,(y+96)/2,14,Red,small);return;
            }
            if(n==7){
                for(int i=0;i<3;i++)Coin(d,40+i*20,24+i*14,10.6,Jade,small);
                for(int i=0;i<4;i++)Coin(d,32+i%2*36,74+i/2*27,12.2,Red,small);
                return;
            }
            int rows=n==8?4:3,cols=n==9?3:2;
            for(int row=0;row<rows;row++)for(int col=0;col<cols;col++){
                string color=n==6?(row==0?Jade:Red):n==8?Blue:row==0?Blue:row==1?Red:Jade;
                double top=(small?44:40)+(n==6?2:n==8?-3:0);
                Coin(d,cols==2?32+36*col:24+26*col,top+row*(104-top)/(rows-1),n==6?12.8:n==8?9.7:11.6,color,small);
            }
        }

        static void Reed(DrawingContext d,double x,double y,double width,double height,string color,bool small,double angle=0)
        {
            // Bamboo joints have slightly thickened ends and a fine carved groove.
            var matrix=new Matrix();matrix.Scale(width/20,height/40);matrix.Rotate(angle);matrix.Translate(x,y);
            d.PushTransform(new MatrixTransform(matrix));
            Art.Shape(d,"M-10 -16 Q-10 -20 -5 -20 H5 Q10 -20 10 -16 L8 -12 V-4 Q12 0 8 4 V12 L10 16 Q10 20 5 20 H-5 Q-10 20 -10 16 L-8 12 V4 Q-12 0 -8 -4 V-12Z",color);
            if(!small||width>=18){
                Art.Shape(d,"M-2 -12 V-5 M-2 5 V12",null,"#E9F7DD",small?3.4:3);
                if(!small)Art.Shape(d,"M-6 -16 H5 M-7 -1 H6 M-6 15 H5",null,"#85FFF5B2",1.7);
            }
            d.Pop();
        }
        static void Bamboo(DrawingContext d,int n,bool small)
        {
            if(n==1){
                // A crested finch perching on its branch, the one of bamboo.
                Art.Shape(d,"M47 77 Q30 87 17 112 Q32 106 54 86 M46 83 Q39 95 39 115 Q53 105 56 82",Blue);
                Art.Shape(d,"M21 92 Q50 96 83 81 M59 88 L55 76 M67 87 L64 76",null,"#925326",4);
                Art.Shape(d,"M63 87 Q87 91 87 108 Q72 105 63 87 M67 88 Q69 102 60 110 Q53 102 67 88",Jade);
                Art.Shape(d,"M41 31 Q24 13 36 10 Q47 10 49 29 M50 27 Q51 5 62 10 Q68 16 53 29",Red);
                Art.Shape(d,"M62 32 L86 39 L62 44Z","#EE9A24");
                Art.Shape(d,"M37 39 Q36 21 55 23 Q68 23 69 39 C68 53 81 63 69 76 Q59 88 36 76 Q18 67 37 39Z",Jade);
                Art.Shape(d,"M48 43 Q61 50 68 42 Q87 75 59 79 Q46 72 48 43Z",Milk);
                Art.Shape(d,"M50 49 Q65 55 69 47 Q76 53 72 64 Q60 64 50 49Z",Red);
                Art.Shape(d,"M16 87 C20 47 39 38 51 57 C63 79 37 83 16 87Z",Blue,Milk,2.2);
                Art.Shape(d,"M26 77 Q47 52 47 63 Q47 70 26 77Z","#44C290");
                Art.Dot(d,56,35,6.4,6.4,Milk);Art.Dot(d,57,35,4,4,Ink);
                Art.Dot(d,58,33,1.3,1.3,Milk);return;
            }
            if(n==2){Reed(d,50,35,24,39,Jade,small);Reed(d,50,90,24,39,Jade,small);return;}
            if(n==3){Reed(d,50,34,21,36,Red,small);Reed(d,31,89,21,40,Jade,small);Reed(d,69,89,21,40,Jade,small);return;}
            if(n<=5){
                for(int i=0;i<4;i++)Reed(d,28+i%2*44,(small?51:47)+i/2*45,18,33,Jade,small);
                if(n==5)Reed(d,50,70,17,34,Red,small);
                return;
            }
            if(n==8){
                for(int i=0;i<8;i++)Reed(d,18.5+21*(i%4),(small?51:47)+i/4*45,12,32,i%4<2?Jade:Blue,small,
                    (i%2==0?11:-11)*(i<4?1:-1));
                return;
            }
            if(n==7)Reed(d,50,24,16,25,Red,small);
            for(int i=0;i<(n==9?9:6);i++){
                int col=i%3,row=i/3;
                string color=n==9&&col==1?Red:Jade;
                Reed(d,23+27*col,n==6?(small?51:47)+row*45:n==7?60+row*37:(small?46:41)+29*row,
                    16,n==6?33:n==7?31:24,color,small);
            }
        }

        static void Back(DrawingContext d,bool small)
        {
            d.DrawRoundedRectangle(Art.Fade("#259875","#075543",58),Art.Pen("#044E3D",2),new Rect(5,5,90,115),8,8);
            Art.Box(d,9,9,82,107,6,null,"#8ECBAC",1.8);
            d.PushClip(new RectangleGeometry(new Rect(11,11,78,103),5,5));
            if(!small)for(int i=-100;i<=100;i+=17){
                d.DrawLine(Art.Pen("#32ADFCE0",1.3),new Point(i,7),new Point(i+110,117));
                d.DrawLine(Art.Pen("#32ADFCE0",1.3),new Point(i,117),new Point(i+110,7));
            }
            d.Pop();
            Art.Shape(d,"M50 23 L81 62 50 101 19 62Z","#09684E","#AADBBB",2);
            Art.Shape(d,"M50 29 L76 62 50 95 24 62Z",null,"#63B598",1.4);
            const string seal="#FCE7A8";
            Art.Shape(d,"M37 69 Q50 48 63 69 Q67 78 55 75 Q50 73 45 75 Q33 79 37 69Z",seal);
            Art.Dot(d,45,51,3.5,5,seal);Art.Dot(d,55,51,3.5,5,seal);
            Art.Dot(d,37,59,3.2,4.4,seal);Art.Dot(d,63,59,3.2,4.4,seal);
        }
    }
}
