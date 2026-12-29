using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    // Original icon set at 48 design units. Every colour has a unique
    // silhouette. The game pieces and the goal chips share the same art.
    internal static class OrchardInk
    {
        internal static readonly string[] Names={"草莓","橘子","水滴","叶片","葡萄","铃铛","露珠","木箱","造特效","分数"};
        internal static readonly string[] Hues={"#FA5967","#FF9223","#319FED","#50B64D","#9860E0","#FFCE2B"};
        internal static readonly string[] Woods={"#16624F","#A54E2A","#166588","#7B5523","#684379","#3F568B"};
        internal static readonly string[] Hills={"#ABC975","#E6AF61","#65B7A1","#E7B260","#B996C1","#8FABC7"};
        internal static readonly string[] Sky={"#BDE9DE","#FFE7B8","#BEE8F6","#FFE6A2","#EAD9FC","#D4E6FE"};
        const string White="#FFFFFF";
        static readonly DrawingGroup[] Pieces=new DrawingGroup[11];
        static readonly DrawingGroup[] Tags=new DrawingGroup[4];
        static readonly string[] Shapes={
            "M23 10 C7 5 2 19 10 31 Q14 40 23 43 C30 45 41 31 42 19 Q41 6 23 10 Z",
            "M23 11 C12 8 4 16 5 26 C5 38 13 43 25 43 C37 43 43 35 42 24 Q41 9 23 11 Z",
            "M24 3 C19 11 7 20 7 29 A17 15 0 0 0 41 29 C41 19 31 12 24 3 Z",
            "M8 34 C3 18 15 9 29 8 Q37 8 41 4 Q45 14 41 25 C36 38 22 43 8 34 Z",
            "",
            "M17 11 Q9 14 9 24 L8 30 Q2 33 6 37 Q24 41 42 37 Q46 33 40 30 L39 24 Q39 13 30 11 Z"
        };
        static readonly string[] Tops={"#FF9380","#FFDA55","#73EBFC","#CAEF60","#C9A0FF","#FFF8A3"};
        static readonly string[] Depth={"#D9284A","#F47719","#226ADD","#2BA754","#8345CE","#F5A614"};
        static readonly string[] Edge={"#A93043","#BA5423","#255D99","#23804C","#683492","#BD741D"};
        static void Fill(DrawingContext d,string path,string a,string b,string line,double w=1.9)
        {
            d.DrawGeometry(Art.Fade(a,b,78),Art.Pen(line,w),Geometry.Parse(path));
        }
        static void Line(DrawingContext d,string path,string ink,double w){Art.Shape(d,path,null,ink,w);}
        internal static void Star(DrawingContext d,double x,double y,double size,bool on)
        {
            Art.Place(d,x-size/2,y-size/2,size/32);
            const string star="M14 3 Q16 -1 18 3 L21 10 L29 11 Q33 11 30 15 L24 20 L25 28 Q26 32 22 30 L16 26 L9 30 Q5 32 6 28 L7.5 20 L2 15 Q-1 11 3 11 L11 10 Z";
            Art.Shape(d,star,on?"#FFD548":"#DDE5DF",on?"#C77820":"#A9BBB1",1.7);
            if(on)Line(d,"M5 14 L12 13 15 6","#FFF8AA",2.6);
            d.Pop();
        }
        static void Fruit(DrawingContext d,int k)
        {
            if(k==6){
                Art.Box(d,4,4,40,40,12,"#8FE4F3","#3192AF",2.5);
                Art.Box(d,8,8,32,32,9,"#D4FAF7",White,1.6);
                Art.Dot(d,22,26,9,9,"#6EE2F7","#269DB2",1.8);
                Art.Dot(d,19,23,3,3,White);Art.Dot(d,33,15,3,3,"#75CBEC","#238BAD",1);
                return;
            }
            if(k==7){
                Art.Box(d,2,3,44,43,7,"#9A5735","#683626",2);
                for(int i=0;i<3;i++){
                    Art.Box(d,4,5+13*i,40,12,2,"#DFA15F","#9A5934",1.5);
                    Art.Box(d,6,5+13*i,33,2,1,"#FFDA98");
                    Art.Dot(d,i%2==0?30:13,11+13*i,4,1.6,"#C28248");
                }
                Art.Shape(d,"M4 35 L36 4 L44 4 L44 12 L12 43 L4 43Z","#FFCB84","#814626",2);
                Art.Dot(d,10,37,2,2,"#834731");Art.Dot(d,38,10,2,2,"#834731");
                return;
            }
            if(k==8){
                Art.Dot(d,24,24,20,20,"#3B7967","#1F574F",2);
                Art.Shape(d,"M24 5 Q25 22 43 24 Q25 26 24 43 Q22 26 5 24 Q22 22 24 5","#FFF193");
                Art.Dot(d,35,10,4,4,"#FFB834",White,1.7);return;
            }
            if(k==9){Star(d,24,24,42,true);return;}
            if(k==10){
                Art.Dot(d,24,24,21,21,"#514482","#30315E",2);
                for(int i=0;i<6;i++){
                    d.PushTransform(new RotateTransform(i*60,24,24));
                    Art.Shape(d,"M24 24 L24 5 A19 19 0 0 1 40.45 14.5 Z",Hues[i]);
                    d.Pop();
                }
                Art.Dot(d,24,24,10,10,"#513B87",White,1.5);
                Art.Shape(d,"M24 15 Q25 23 33 24 Q25 25 24 33 Q23 25 15 24 Q23 23 24 15",White);
                Line(d,"M10 18 Q12 12 19 10","#CFFFFFFF",3);return;
            }
            if(k<0||k>5)return;
            if(k==5){
                Art.Dot(d,24,39,6,5,"#CE761F","#864925",1.6);
                Art.Dot(d,24,9,5,5,null,"#B9741A",5);
                Art.Dot(d,24,9,5,5,null,"#FFDC55",2.7);
            }
            if(k!=4)Fill(d,Shapes[k],Tops[k],Depth[k],Edge[k]);
            switch(k){
                case 0:
                    Line(d,"M11 20 Q12 15 17 16","#FFBDA8",3.5);
                    Art.Shape(d,"M24 10 Q16 3 12 6 L16 11 L9 14 Q13 18 20 15 L24 20 L28 14 Q34 17 39 14 L32 10 L36 6 Q29 4 24 10Z","#7FDA5A","#298455",1.6);
                    Line(d,"M24 12 Q24 7 21 4","#2C8457",3);
                    for(int i=0;i<6;i++)Art.Dot(d,new[]{16,25,34,20,29,24}[i],new[]{23,25,22,30,30,36}[i],1.35,1.85,"#FFE59D");
                    break;
                case 1:
                    Art.Shape(d,"M25 13 Q27 0 41 6 Q38 15 25 13","#62C956","#367E3B",1.8);
                    Line(d,"M24 14 L20 6","#945634",2.8);
                    Line(d,"M10 23 Q12 17 18 17","#FFF4A3",3.8);
                    Art.Dot(d,31,33,1.7,1.7,"#DD6516");Art.Dot(d,35,29,1.5,1.5,"#DD6516");Art.Dot(d,25,35,1.35,1.35,"#E47313");
                    break;
                case 2:
                    Line(d,"M14 28 Q14 24 20 18","#FCFFFF",3.8);
                    Line(d,"M31 35 Q36 32 35 28","#64DBFE",3);
                    Art.Dot(d,16,33,1.6,1.6,White);
                    break;
                case 3:
                    Line(d,"M6 40 Q18 29 35 15","#1F7948",3);
                    Line(d,"M18 29 L17 21 M25 24 L32 24","#238846",2.4);
                    Line(d,"M12 23 Q14 16 24 14","#EDFF92",3.4);break;
                case 4:
                    Line(d,"M23 13 Q22 5 30 4","#747236",3);
                    Art.Shape(d,"M24 13 Q16 13 12 5 Q21 2 24 13Z","#74C94A","#4E973B",1.7);
                    int[] px={24,13,34,19,29,24},py={16,20,20,28,28,36};
                    for(int i=0;i<6;i++){
                        d.DrawEllipse(Art.Fade(Tops[4],Depth[4]),Art.Pen(Edge[4],1.5),new Point(px[i],py[i]),8,8);
                        Art.Dot(d,px[i]-2,py[i]-3,2.2,1.6,"#F3DBFF");
                    }
                    break;
                case 5:
                    Line(d,"M15 23 Q15 17 21 16",White,3.4);
                    Art.Box(d,5,30,38,7,3.5,"#FFDE48","#C77913",1.7);
                    Art.Dot(d,32,23,1.5,3,"#DD8013");
                    break;
            }
        }
        static void Special(DrawingContext d,int k)
        {
            string edge="#293859";
            if(k==3){
                Art.Dot(d,34,33,12,12,"#312E52",White,1.7);
                Art.Shape(d,"M34 22 L36 29 L43 27 L39 33 L44 38 L36 37 L34 44 L31 37 L24 39 L29 33 L24 28 L31 29Z","#FFD352");return;
            }
            if(k==2)d.PushTransform(new RotateTransform(90,24,24));
            Art.Shape(d,"M2 24 L12 16 L12 21 H36 V16 L46 24 L36 32 V27 H12 V32Z","#FFFEED",edge,1.8);
            if(k==2)d.Pop();
        }
        static DrawingGroup Stamp(DrawingGroup[] cache,int k,Action<DrawingContext,int> draw)
        {
            if(cache[k]==null){
                var group=new DrawingGroup();
                using(var dc=group.Open())draw(dc,k);
                group.Freeze();cache[k]=group;
            }
            return cache[k];
        }
        internal static void Piece(DrawingContext d,int k,double x,double y,double size,int special=0,int box=0)
        {
            if(box>0)k=7;
            if(special==4)k=10;
            if(k<0||k>=Pieces.Length||size<=0)return;
            Art.Place(d,x-size/2,y-size/2,size/48);
            d.DrawDrawing(Stamp(Pieces,k,Fruit));
            if(special>=1&&special<=3)d.DrawDrawing(Stamp(Tags,special,Special));
            if(box==2){
                Line(d,"M8 8 L40 40","#632D24",10);
                Line(d,"M8 8 L40 40","#FFCF85",7);
                Art.Dot(d,9,9,2,2,"#834731");Art.Dot(d,39,39,2,2,"#834731");
            }
            d.Pop();
        }
        static void Flower(DrawingContext d,double x,double y,double size,string petals)
        {
            Art.Place(d,x,y,size);
            for(int i=0;i<5;i++){
                d.PushTransform(new RotateTransform(72*i));Art.Dot(d,0,-7,4.6,6,petals);d.Pop();
            }
            Art.Dot(d,0,0,4.1,4.1,"#FFB635");d.Pop();
        }
        internal static void Landscape(DrawingContext d,int index)
        {
            int k=Math.Max(0,Math.Min(5,index));
            d.PushClip(new RectangleGeometry(new Rect(0,0,404,114),21,21));
            d.DrawRectangle(Art.Fade(Sky[k],k==5?"#FFE5EB":"#FFF4C8",82),null,new Rect(0,0,404,114));
            Art.Dot(d,300,52,50,50,"#65FFFFFF");
            Art.Dot(d,300,52,39,39,k==5?"#FFFDFC":"#FFF19E");
            Art.Shape(d,"M189 37 Q185 29 198 28 Q205 8 223 21 Q235 17 242 28 Q254 27 254 37Z M324 30 Q328 22 335 22 Q345 7 358 20 Q374 17 380 30Z","#C2FFFFFF");
            Art.Shape(d,"M0 57 Q73 39 128 78 Q178 32 243 61 Q284 82 339 55 Q372 33 404 41 V114 H0Z",Hills[k]);
            Art.Shape(d,"M0 31 Q80 39 160 80 Q210 109 280 84 Q355 59 404 76 V114 H0Z",Woods[k]);
            if(k==5){
                for(int i=0;i<21;i++)Art.Dot(d,166+(i*53)%234,5+(i*31)%80,1.7,1.7,"#DBFFFFFF");
            }
            // Glasshouse with sloping panes.
            Art.Shape(d,"M206 88 V63 L235 37 L267 65 V94Z","#7BDCEEEE","#FEFADE",2.5);
            Line(d,"M235 37 V97 M218 88 V63 L235 37 L252 63 V91 M206 63 H266","#FEFADE",2.1);
            Art.Shape(d,"M185 82 Q185 68 203 71 Q207 56 221 70 Q239 62 245 85 Q251 79 269 86 L262 109 H176Z","#69AC69");
            Art.Shape(d,"M357 80 Q336 57 359 61 Q345 28 375 50 Q387 17 402 38 Q417 34 420 55 V110 H333Z","#5AA169");
            Art.Place(d,253,10,1.06);Art.Logo(d);d.Pop();
            Art.Shape(d,"M0 0 H134 Q183 0 172 42 Q166 71 186 90 Q201 104 234 114 H0Z","#E31A473E");
            Art.Shape(d,"M136 114 Q168 88 191 94 Q233 65 253 93 Q276 77 286 103 Q302 100 314 114Z M328 114 Q351 78 366 90 Q384 59 404 72 V114Z","#24795B");
            for(int j=0;j<8;j++){
                var x=j<4?190+19*j:340+16*(j-4);
                Flower(d,x,101-(j*13)%21,j%2==0?.67:.48,j%3==0?"#FFD994":"#FFFCE1");
            }
            Piece(d,new[]{0,1,2,5,4,10}[k],359,78,44);
            d.Pop();
        }
        internal static void Tool(DrawingContext d,int n)
        {
            if(n==0){
                d.PushTransform(new RotateTransform(38,20,20));
                Art.Box(d,17,6,6,23,2,"#F5AE57","#75462C",1.7);
                Art.Box(d,13,2,14,8,4,"#FFCA63","#75462C",2);
                Art.Shape(d,"M9 21 Q20 17 31 21 Q32 33 20 38 Q9 33 9 21Z","#5EB8A8","#215750",2);
                Line(d,"M20 21 V30","#B8EAD7",2.7);
                d.Pop();
            }else if(n==1){
                Line(d,"M6 11 Q13 10 20 20 T34 29 M6 29 Q13 30 20 20 T34 11","#26795F",4);
                Art.Shape(d,"M27 4 L38 10 L28 18Z M28 22 L38 30 L27 36Z","#26795F");
            }else if(n==2){
                Art.Shape(d,"M20 1 L26 10 L23 10 L23 17 H30 V14 L39 20 L30 26 V23 H23 V30 H26 L20 39 L14 30 H17 V23 H10 V26 L1 20 L10 14 V17 H17 V10 H14Z","#FBBD41","#A85925",1.35);
                Art.Dot(d,20,20,6,6,"#FFED80","#C5652D",2);
            }else{
                Art.Shape(d,"M14 28 Q15 25 10 21 A13 12 0 1 1 30 21 Q25 25 26 28Z","#FFDC67","#B4772D",2);
                Line(d,"M15 32 H25 M17 36 H23","#2C6D5D",2.8);
                Line(d,"M13 14 L20 20 L27 14 M20 20 V27","#D68D27",2.4);
            }
        }
    }
}
