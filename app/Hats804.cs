using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Indices are relative to h46. The wardrobe and pet both use the same
        // cached drawing. Each lift locates the contact line, not the base of
        // the bounding box (tassels and ear flaps sometimes hang below it).
        internal static class HatDrop804
        {
            internal static readonly string[] Names={
                "抹茶竹筅","格纹侦探帽","柑橘气泡盖","晴雨斗篷帽","荷塘粉莲","珊瑚阳伞",
                "彩绘调色盘","糖心栗子","蓝轨车长帽","蜜桃双叶","松林篝火","玫瑰花篮",
                "丹枫剑髻","黄铜潜水盔","芋圆奶盖","烈焰消防帽","白兔月灯","舞池黑胶帽",
                "雪峰绒帽","熊猫一筒","蓝莓药瓶","飞翼银盔","飞天宝冠","蒸汽齿轮帽",
                "晨曦双翼","红绸花轿顶","水晶棋后","紫星天仪","龙宫宝珠","赤焰凤翎"
            };
            static readonly double[] lifts={
                .287,.237,.188,.187,.233,.298,
                .243,.296,.258,.287,.309,.289,
                .258,.279,.301,.202,.298,.263,
                .264,.306,.302,.221,.228,.280,
                .238,.216,.321,.321,.238,.236
            };
            internal static double Lift(int index){return index>=Season833.SetStart?HatDrop833.Lift(index-Season833.SetStart):lifts[index];}

            const string Edge="#462E3B",Ivory="#FFF7DE",Gold="#FFCF50",DarkGold="#B36425",
                Berry="#F64765",Shade="#962C50",Jade="#42CC97",Sea="#268E83",Indigo="#344878",
                SkyBlue="#63D4FF",LilacBlue="#AA8BFF",Frost="#ECFEFF",Petal="#FF9AC1";
            static void P(DrawingContext d,string data,string fill,string bottom=null,double w=3.6)
            {
                if(bottom==null)Shape(d,data,fill,Edge,w);
                else d.DrawGeometry(Fade(fill,bottom),Pen(Edge,w),G(data));
            }
            static void O(DrawingContext d,double x,double y,double rx,double ry,string fill,double w=3.4)
            {
                Dot(d,x,y,rx,ry,fill,Edge,w);
            }
            static void L(DrawingContext d,string data,string color=Edge,double w=3.2)
            {
                Shape(d,data,null,color,w);
            }
            static void Band(DrawingContext d,string data,string color,double w)
            {
                L(d,data,Edge,w+6);L(d,data,color,w);
            }
            static void Mirror(DrawingContext d,Action draw)
            {
                draw();
                d.PushTransform(new MatrixTransform(-1,0,0,1,100,0));draw();d.Pop();
            }
            static void Spark(DrawingContext d,double x,double y,double r,string color=White)
            {
                Place(d,x,y,r);
                Shape(d,"M0 -1 Q.13 -.17 1 0 Q.13 .17 0 1 Q-.13 .17 -1 0 Q-.13 -.17 0 -1Z",color);
                d.Pop();
            }
            static void Pearl(DrawingContext d,double x,double y,double r,string top,string bottom)
            {
                d.DrawEllipse(Fade(top,bottom,70),Pen(Edge,3),new Point(x,y),r,r);
                Dot(d,x-r*.32,y-r*.36,r*.26,r*.21,White);
            }
            static void Eyes(DrawingContext d,double x,double y,double gap)
            {
                Dot(d,x-gap,y,3.4,4.7,Edge);Dot(d,x+gap,y,3.4,4.7,Edge);
                Dot(d,x-gap-6,y+6,4.6,2.8,"#FF8580");Dot(d,x+gap+6,y+6,4.6,2.8,"#FF8580");
                Place(d,x,y,1);L(d,"M-5 2 Q0 9 5 2",Edge,2.6);d.Pop();
            }
            internal static void Paint(DrawingContext d,int index)
            {
                switch(index){
                    case 0: Matcha(d);break;
                    case 1: Detective(d);break;
                    case 2: Citrus(d);break;
                    case 3: Rain(d);break;
                    case 4: Lotus(d);break;
                    case 5: Parasol(d);break;
                    case 6: Palette(d);break;
                    case 7: Chestnut(d);break;
                    case 8: Conductor(d);break;
                    case 9: Peach(d);break;
                    case 10: Fire(d);break;
                    case 11: Florist(d);break;
                    case 12: Swordsman(d);break;
                    case 13: Diver(d);break;
                    case 14: Taro(d);break;
                    case 15: Firefighter(d);break;
                    case 16: Rabbit(d);break;
                    case 17: Record(d);break;
                    case 18: Nordic(d);break;
                    case 19: Panda(d);break;
                    case 20: Potion(d);break;
                    case 21: Knight(d);break;
                    case 22: SkyCrown(d);break;
                    case 23: Brass(d);break;
                    case 24: Angel(d);break;
                    case 25: Bridal(d);break;
                    case 26: Queen(d);break;
                    case 27: Armillary(d);break;
                    case 28: Dragon(d);break;
                    case 29: Phoenix(d);break;
                    default:throw new ArgumentOutOfRangeException("index");
                }
            }

            static void Matcha(DrawingContext d)
            {
                Box(d,29,72,42,15,6,Sea,Edge,3.6);
                P(d,"M7 45 Q10 80 50 82 Q90 80 93 45Z","#FFFFE4","#8EE4C6");
                O(d,50,45,43,14,Ivory);
                Dot(d,50,47,36,8,"#7DBD40");
                L(d,"M19 47 Q32 40 44 45 T65 47","#E1FF8D",3);
                P(d,"M45 47 L57 25 69 18 82 37 75 52 Q63 56 45 47Z","#FFE68C","#E1A34B",3);
                P(d,"M59 27 L70 12 Q75 7 84 18 L74 35Z","#FDD475");
                L(d,"M58 27 L77 37",Edge,6);
                L(d,"M56 46 L61 33 M63 48 L68 36 M70 49 L74 40",DarkGold,2.5);
                P(d,"M35 34 Q15 34 11 12 Q35 12 35 34Z M35 34 Q29 14 47 10 Q53 27 35 34Z","#AFDB50",null,3);
                L(d,"M30 66 Q50 78 70 66",Sea,4);
                Dot(d,50,70,6,6,Gold,DarkGold,2);
            }
            static void Detective(DrawingContext d)
            {
                P(d,"M33 25 C11 7 41 3 49 20 Q66 -1 76 16 Q74 24 56 27Z","#A45D37");
                O(d,51,22,7,7,"#F1C17C");
                P(d,"M14 66 Q17 20 48 22 Q83 19 85 65Z","#FFDF90","#CB7D46");
                L(d,"M22 43 H76 M17 56 H83 M33 28 Q27 44 28 63 M62 26 L67 63","#B26C43",6);
                L(d,"M21 48 H75 M38 27 L35 60 M56 26 L60 64",Ivory,2.2);
                P(d,"M5 68 Q32 49 82 57 L95 71 Q64 84 5 77Z","#D68A4F");
                P(d,"M31 64 Q31 37 46 32 Q63 29 64 48 L60 74 Q49 90 33 77Z","#FCD685","#B76836");
                L(d,"M43 41 L40 69 M54 42 L52 69 M36 54 H60","#936045",3);
                Band(d,"M79 68 L90 85","#CA7B45",6);
                O(d,73,56,17,17,Gold);
                d.DrawEllipse(Fade("#7CB6D5","#DFFCF4"),Pen(Edge,2.5),new Point(73,56),11.6,11.6);
                L(d,"M67 57 Q67 51 73 50",White,3.3);
            }
            static void Citrus(DrawingContext d)
            {
                Pearl(d,23,25,10,"#FFFDED","#FFBD56");Pearl(d,40,12,5,White,"#FFAD42");
                P(d,"M7 55 L14 41 Q50 25 87 42 L93 56 96 74 84 78 76 74 63 82 50 78 37 82 25 75 15 78 4 72Z",Gold,"#FF7733");
                L(d,"M13 58 L11 72 M26 62 V74 M38 65 V78 M50 66 V77 M63 65 V78 M76 62 V74 M87 57 L90 72","#CA5621",3.5);
                O(d,50,49,42,14,"#FFA738");
                L(d,"M19 48 Q33 41 45 44",Ivory,4.3);
                P(d,"M53 24 Q66 2 92 12 Q84 32 60 31Z",Jade);
                L(d,"M58 26 L75 19",Sea,3);
                O(d,58,40,24,24,Ivory);
                Dot(d,58,40,19.2,19.2,"#FF912D");
                for(int j=0;j<6;j++){
                    d.PushTransform(new RotateTransform(60*j,58,40));
                    L(d,"M58 40 L58 20",Ivory,3.2);d.Pop();
                }
                Dot(d,58,40,4,4,Ivory);Spark(d,27,49,8);
            }
            static void Rain(DrawingContext d)
            {
                P(d,"M19 63 C17 6 80 6 80 63 L96 77 Q81 83 74 81 L55 78 33 79 Q16 88 4 79Z","#FFEB53","#FB9B25");
                L(d,"M31 40 Q34 29 47 27",Ivory,5);
                P(d,"M11 64 Q51 45 89 65 L95 75 Q49 80 5 77Z","#FFC234");
                L(d,"M11 71 Q39 63 59 65",Ivory,3.8);
                P(d,"M37 63 Q26 62 29 54 Q30 49 36 49 C37 36 55 35 59 46 Q70 43 72 54 Q73 63 66 63Z",White,"#97DEF8",3);
                Dot(d,43,53,2.5,3,Edge);Dot(d,57,53,2.5,3,Edge);
                L(d,"M46 57 Q50 61 54 57",Edge,2.1);
                P(d,"M83 9 Q69 25 78 32 C94 43 95 22 83 9Z M13 22 Q0 38 12 40 Q24 39 13 22Z",Frost,SkyBlue,3);
            }
            static void Lotus(DrawingContext d)
            {
                P(d,"M9 61 Q23 51 47 57 Q84 53 95 67 Q98 78 68 83 L51 72 47 85 Q4 85 4 69Z","#A3F58E","#269C68");
                L(d,"M15 73 L46 65 77 74 M70 65 L86 65",Sea,2.6);
                Mirror(d,delegate{
                    P(d,"M50 67 Q18 64 19 24 Q46 29 50 67Z","#FFE8ED","#FD719B");
                });
                P(d,"M50 9 Q21 38 50 69 Q79 38 50 9Z","#FFF6EB","#F96FAD");
                Mirror(d,delegate{
                    P(d,"M50 68 Q23 75 7 43 Q36 43 50 68Z","#FFB8CD","#EC5684",3);
                });
                O(d,50,55,12,10,Gold,3);
                P(d,"M50 73 Q27 69 29 45 Q45 47 50 59 Q55 47 71 45 Q73 69 50 73Z","#FFF1D3","#FF90A9",3.2);
                Dot(d,25,75,5,3,Frost);Dot(d,77,76,3,2,Frost);
                Spark(d,49,32,7);
            }
            static void Parasol(DrawingContext d)
            {
                Band(d,"M55 12 L43 79","#FFD188",5);
                d.PushTransform(new RotateTransform(11,50,43));
                P(d,"M4 52 Q13 17 50 17 Q87 17 96 52 Q84 46 75 57 Q62 49 50 58 Q38 49 25 57 Q16 46 4 52Z","#FF875D","#F45257");
                P(d,"M25 57 Q31 18 50 17 Q61 30 50 58 Q38 49 25 57Z",Ivory,null,3);
                P(d,"M50 17 Q75 20 96 52 Q82 46 75 57 Q72 25 50 17Z","#FFF7E0",null,3);
                O(d,50,16,5.5,5.5,Gold,3);d.Pop();
                P(d,"M16 85 Q18 73 34 76 Q46 64 62 74 Q81 69 85 85 Q63 92 16 85Z","#FFEEA3","#E6AD54");
                P(d,"M61 88 C39 74 39 65 47 65 Q49 56 56 61 Q65 54 70 64 Q79 66 72 76Z","#FFE6CA",Petal,3);
                L(d,"M53 68 L60 81 M65 66 L63 81","#EB728A",2.6);
                Dot(d,27,81,3,2,DarkGold);Dot(d,39,79,2,2,DarkGold);
            }
            static void Palette(DrawingContext d)
            {
                P(d,"M86 34 C70 17 18 25 8 51 C-5 83 46 96 71 81 Q79 74 66 68 Q45 63 60 56 Q100 61 86 34Z","#FFEDA5","#ECA057");
                O(d,43,64,7.5,6.5,Ivory,2.6);
                O(d,19,59,8,8,Berry,2.5);O(d,32,43,8,8,Gold,2.5);
                O(d,49,37,7,7,Jade,2.5);O(d,66,39,8,7,SkyBlue,2.5);
                O(d,29,75,7,6,LilacBlue,2.4);
                P(d,"M25 88 Q24 84 63 43 L74 54 Q29 96 25 88Z","#F35767",null,3.3);
                P(d,"M54 56 L68 36 82 46 65 67Z",White,"#839ED2",3.2);
                P(d,"M67 34 C67 16 91 23 86 8 C104 39 83 52 69 43Z","#82EBFD","#3373CD");
                L(d,"M74 32 Q76 27 82 27",White,4);
                L(d,"M60 52 L68 59",Indigo,2.7);
            }
            static void Chestnut(DrawingContext d)
            {
                P(d,"M51 9 C55 28 90 24 91 59 Q90 90 50 90 Q9 90 9 59 Q9 39 29 30 Q28 20 40 25 Q43 14 51 9Z","#EFA854","#8E3B23");
                L(d,"M23 49 Q26 40 38 35","#FFE1A3",5);
                P(d,"M11 67 Q50 52 89 67 Q80 91 50 90 Q19 91 11 67Z","#F4C283",null,3.4);
                L(d,"M25 73 L30 78 M38 68 L44 79 M51 68 L58 81 M66 70 L70 76","#C47D47",3);
                Eyes(d,50,48,15);
                P(d,"M61 25 Q61 10 82 12 Q82 28 61 25Z","#90DB65",null,3);
                L(d,"M60 25 L73 17",Sea,2.6);
                Spark(d,17,30,7,Gold);
            }
            static void Conductor(DrawingContext d)
            {
                P(d,"M13 57 Q-4 43 7 34 Q48 4 93 34 Q104 41 87 57Z","#81D6F9","#395CAC");
                L(d,"M18 36 Q39 22 64 26",Frost,4);
                P(d,"M16 54 Q50 48 84 54 L83 70 Q50 78 17 70Z",Indigo);
                P(d,"M10 67 Q50 73 90 67 Q82 86 50 84 Q18 86 10 67Z","#374462","#171B42");
                L(d,"M23 74 Q48 81 77 74","#AAC3F2",3.2);
                L(d,"M19 62 Q50 68 81 62",Gold,4.5);
                Mirror(d,delegate{
                    P(d,"M46 49 L18 43 Q21 55 39 57Z",Gold,null,2.7);
                });
                O(d,50,49,14,15,Gold,3);
                Box(d,42,39,16,18,5,Indigo);
                Box(d,44,42,12,7,2,Frost);
                Dot(d,46,53,1.7,1.7,Gold);Dot(d,54,53,1.7,1.7,Gold);
                L(d,"M45 55 L42 60 M55 55 L58 60",Indigo,2.4);
            }
            static void Peach(DrawingContext d)
            {
                P(d,"M45 34 Q47 11 78 8 Q77 36 45 34Z","#ADEB65",Jade);
                P(d,"M49 35 Q19 36 12 13 Q45 10 49 35Z","#B9E66B",Jade);
                L(d,"M25 20 L50 35 66 18",Sea,3);
                P(d,"M50 91 C31 84 9 78 9 55 C9 27 36 21 50 35 C69 18 91 34 91 55 Q91 76 50 91Z","#FFFAE0","#FD87A0");
                L(d,"M49 36 Q58 45 52 61","#D36179",3);
                L(d,"M21 48 Q25 37 35 38",White,5);
                Dot(d,71,45,4,3,White);
                Eyes(d,50,64,17);
                Spark(d,79,71,7,Ivory);
            }
            static void Fire(DrawingContext d)
            {
                P(d,"M25 69 Q8 54 14 39 Q20 49 27 45 C19 24 50 25 43 6 Q70 16 64 43 L77 27 Q93 53 72 69 Q50 87 25 69Z","#FF8450","#E42F36");
                P(d,"M46 31 Q68 41 56 54 Q66 51 68 46 Q76 71 51 73 Q23 69 33 48 Q39 58 43 53 Q53 45 46 31Z",Gold,"#FFEF9C",2.8);
                Spark(d,50,61,10,White);
                Mirror(d,delegate{
                    Band(d,"M17 70 L83 84","#AD653A",13);
                    O(d,17,70,9,10,"#FCC374",3);Dot(d,17,70,4,5,"#B56530");
                });
                O(d,83,84,10,10,"#FFC083",3);Dot(d,83,84,5,5,"#B56530");
                L(d,"M31 70 L43 73 M61 75 L72 73","#FFBB7F",2.6);
                O(d,27,18,4.5,6.5,Gold,2.5);Dot(d,85,20,4,4,Orange);
            }
            static void RoseBloom(DrawingContext d,double x,double y,double size,string baseColor)
            {
                Place(d,x,y,size);
                P(d,"M0 20 Q-24 16 -20 -3 Q-21 -16 -10 -16 Q-1 -27 10 -16 Q25 -15 20 1 Q21 19 0 20Z",baseColor,"#ED3860",3.6);
                L(d,"M-16 -7 Q-14 7 10 11 M15 -10 Q14 4 -7 6 M-10 -6 Q-8 -15 5 -11 Q13 -6 0 0",Shade,3);
                L(d,"M-11 -13 Q-4 -18 2 -16",Ivory,2.9);d.Pop();
            }
            static void Florist(DrawingContext d)
            {
                Band(d,"M19 58 C18 -2 81 -2 81 58","#EAB56A",7);
                Mirror(d,delegate{
                    P(d,"M28 59 Q5 60 4 32 Q25 31 28 59Z","#6FE08E",Sea,3);
                });
                RoseBloom(d,32,40,.91,"#FF6577");
                RoseBloom(d,69,39,.93,"#FFB1C5");
                RoseBloom(d,50,46,1,"#FF7DA0");
                P(d,"M14 56 H86 L78 80 Q77 91 24 86Z","#FFDE8B","#D98138");
                L(d,"M23 71 H77 M29 81 H74 M33 61 L37 81 M50 62 V83 M68 61 L65 82","#AC683D",2.8);
                Box(d,9,54,82,11,5,"#FFCE82",Edge,3.4);
                P(d,"M50 68 Q22 48 27 75 Q32 81 50 72 Q68 81 73 75 Q78 48 50 68Z",Berry,null,2.8);
                O(d,50,69,6.5,7,Gold,2.5);
            }
            static void Maple(DrawingContext d)
            {
                P(d,"M50 35 L47 18 21 19 26 11 6 -8 24 -9 18 -23 43 -15 50 -34 57 -15 82 -23 76 -9 94 -8 74 11 79 19 53 18 52 35Z","#FFB03F","#F13936",4);
                L(d,"M31 -4 L50 11 69 -4 M50 -17 V21","#93273B",3.8);
            }
            static void Swordsman(DrawingContext d)
            {
                P(d,"M49 56 L23 50 C9 29 26 7 50 8 C75 7 93 31 74 50Z","#576386","#221A36");
                L(d,"M29 32 Q32 18 46 16 M61 18 Q72 27 68 44","#9398BB",3.6);
                Band(d,"M35 50 L80 81","#CF3E49",8);
                P(d,"M62 32 L8 64 4 76 67 41Z",Frost,"#8CB3CA",3.2);
                Band(d,"M66 33 L88 20",Indigo,7);
                L(d,"M75 25 L79 31 M81 22 L85 27",Gold,3);
                Band(d,"M59 23 L73 47",Gold,4);
                Pearl(d,89,19,6,Gold,"#EB8039");
                P(d,"M22 61 Q49 45 78 61 L81 81 Q50 90 19 81Z","#AF2638","#580F30");
                L(d,"M24 74 Q50 80 76 74",Gold,4);
                P(d,"M81 36 Q94 48 92 77 L86 68 80 76Z",Berry,null,3);
                Place(d,20,58,.6);Maple(d);d.Pop();
            }
            static void Diver(DrawingContext d)
            {
                Box(d,39,9,22,18,5,"#BF7736",Edge,3.6);
                Box(d,32,8,36,9,4,Gold,Edge,3.2);
                Box(d,4,42,92,26,7,"#BA7732",Edge,3.8);
                O(d,50,49,37,36,"#E79D4F");
                L(d,"M22 40 Q28 23 44 21","#FFE69C",5);
                O(d,50,49,29,29,"#FBD678");
                Pearl(d,50,49,22,"#55E4FF","#275DB4");
                L(d,"M29 49 H71 M50 28 V70","#B87730",4.7);
                L(d,"M29 48 H71 M49 28 V69",Gold,2.2);
                Box(d,17,75,66,11,5,"#FAC267",Edge,3.3);
                for(int i=0;i<4;i++)Dot(d,29+14*i,80,2.3,2.3,DarkGold);
                L(d,"M8 51 H12 M8 59 H12 M88 51 H92 M88 59 H92",Edge,2.7);
            }
            static void Taro(DrawingContext d)
            {
                Band(d,"M58 39 L69 16","#D579CD",9);
                L(d,"M62 22 L71 28 M66 16 L73 21",Frost,3);
                P(d,"M19 34 H81 L73 84 Q73 93 27 88Z","#FFF2EA","#AE8DE9");
                Shape(d,"M25 49 Q37 39 51 48 Q64 54 76 46 L71 82 Q66 88 29 84Z","#AA6AD1");
                int[] xs={34,45,56,67,39,51,63};int[] ys={77,81,77,80,64,67,64};
                for(int i=0;i<xs.Length;i++){
                    Dot(d,xs[i],ys[i],5,5,Edge);Dot(d,xs[i]-1,ys[i]-2,1.7,1.5,"#E2BAF1");
                }
                P(d,"M16 34 Q16 24 27 24 Q28 13 41 18 C47 3 66 11 63 24 Q79 18 84 34Z",Ivory,"#FFD5E6");
                Box(d,12,30,76,11,5,"#D9B5FB",Edge,3.5);
                L(d,"M29 47 L31 60",White,4);
                Spark(d,61,54,7);Spark(d,42,28,6,"#FF9CCA");
            }
            static void Firefighter(DrawingContext d)
            {
                P(d,"M14 66 Q12 20 50 20 Q87 20 86 66Z","#FF8652","#DA243E");
                P(d,"M35 59 Q30 10 50 9 Q70 10 65 59Z","#EC4853");
                L(d,"M21 47 Q50 35 79 47",Gold,7);
                L(d,"M21 60 Q22 29 35 27 M79 60 Q78 29 65 27",Shade,4);
                P(d,"M13 59 Q50 48 87 59 L96 73 Q61 89 4 74Z","#FF7850","#BE192A");
                L(d,"M13 70 Q50 80 87 70","#FFAB57",4.5);
                P(d,"M27 35 Q43 33 50 24 Q57 33 73 35 L69 54 Q67 65 50 72 Q33 65 31 54Z","#FFF385","#FC9B1D",3.3);
                P(d,"M49 35 Q43 44 40 47 Q35 62 50 62 Q68 61 60 44 L56 49Z","#FF643C","#CE1B35",2.5);
                Shape(d,"M49 47 Q40 58 50 59 Q56 58 49 47Z",Ivory);
            }
            static void Rabbit(DrawingContext d)
            {
                Mirror(d,delegate{
                    P(d,"M41 41 Q16 23 25 8 Q38 -2 48 37Z",White,"#FBDFD4");
                    L(d,"M30 14 L38 29",Petal,5);
                });
                Box(d,34,79,32,11,4,"#E55C43",Edge,3.5);
                O(d,50,55,41,30,"#FFAA47");
                O(d,50,55,30,30,"#FFCF60",2.5);
                Pearl(d,50,55,20.5,"#FFF8C7","#FFCE6D");
                Shape(d,"M55 39 Q31 56 57 71 Q37 74 34 54 Q35 41 55 39Z",White);
                Eyes(d,52,55,9);
                Box(d,30,23,40,11,5,"#EB6341",Edge,3.3);
                Spark(d,20,51,7,Ivory);Spark(d,80,60,7,Ivory);
            }
            static void Record(DrawingContext d)
            {
                P(d,"M8 63 H92 L87 80 Q50 88 13 80Z","#EE5CAB","#5942B6");
                O(d,48,44,37,36,"#2C2950");
                O(d,48,44,29,29,null,2.3);
                O(d,48,44,22,22,null,2.3);
                L(d,"M20 42 Q22 23 41 19 M59 70 Q73 62 74 49","#7564A8",4);
                Shape(d,"M17 29 L27 17 48 44Z M63 75 L78 63 48 44Z","#5FD1ED");
                Pearl(d,48,44,16.5,"#FA8DC3","#F02673");
                Dot(d,48,44,5,5,Gold);
                Band(d,"M88 35 L86 61 68 72",Ivory,5);
                O(d,87,32,8,8,Jade,3.2);
                P(d,"M55 69 L69 59 76 72 61 82Z",Gold,null,3);
                L(d,"M13 70 V58 M22 74 V48 M31 77 V63","#FE4CA4",5.7);
                Spark(d,74,16,10,"#4ADEF4");
            }
            static void Nordic(DrawingContext d)
            {
                P(d,"M15 65 Q20 25 50 21 Q80 25 85 65Z","#72E4F9","#395CB6");
                L(d,"M24 48 L33 40 41 49 50 38 59 49 67 40 76 48",Frost,5.6);
                L(d,"M22 55 L78 55","#FF7A89",4);
                Box(d,8,57,84,24,10,"#5FA7D7",Edge,3.5);
                for(int j=0;j<8;j++)Box(d,13+10*j,60,6.4,18,3,j%2==0?"#F8F4ED":"#C7EEFB");
                P(d,"M49 8 C31 -1 20 20 33 28 Q37 39 50 33 Q63 39 67 28 C80 20 69 -1 49 8Z",White,"#A2DDF9");
                L(d,"M36 19 Q38 12 45 15",White,5);
                O(d,69,70,15,15,Indigo);
                P(d,"M57 78 L67 60 72 67 75 65 82 78Z",White,"#B7E2F4",2.4);
            }
            static void Panda(DrawingContext d)
            {
                P(d,"M14 87 Q16 67 9 40 L21 36 Q29 67 26 86Z","#AEE65C","#419347");
                L(d,"M12 53 L24 49 M15 71 L26 67",Sea,4);
                P(d,"M16 49 Q-1 40 5 17 Q25 27 16 49Z",Jade,null,3);
                O(d,36,22,12,12,Ink);O(d,79,22,12,12,Ink);
                O(d,57,40,29,26,White);
                d.PushTransform(new RotateTransform(24,45,37));O(d,45,37,6.8,9.3,Ink,2.7);d.Pop();
                d.PushTransform(new RotateTransform(-24,69,37));O(d,69,37,6.8,9.3,Ink,2.7);d.Pop();
                Dot(d,46,35,2.8,2.8,White);Dot(d,68,35,2.8,2.8,White);
                Dot(d,57,42,4,3,Edge);
                Box(d,29,49,58,44,8,Sea,Edge,3.4);
                Box(d,25,45,57,43,7,Ivory,Edge,3.4);
                O(d,54,66.5,16,16,Jade,2.8);
                O(d,54,66.5,10.4,10.4,Berry,2.4);
                Dot(d,54,66.5,4,4,Gold);
                O(d,29,50,9,8,Ink,3);O(d,82,50,9,8,Ink,3);
            }
            static void Potion(DrawingContext d)
            {
                P(d,"M37 29 L34 8 Q50 4 66 8 L62 29Z","#FFD78E","#BE693A");
                L(d,"M46 9 L47 16 M58 15 L59 11",DarkGold,3);
                P(d,"M36 22 H64 L63 34 C97 44 99 90 51 91 C3 93 4 45 37 34Z","#D4FAFF","#AC98EF");
                P(d,"M21 56 Q33 44 48 54 Q65 64 79 55 C89 90 17 99 21 56Z","#B896FF","#5235B3",2.8);
                Box(d,30,19,40,11,5,"#88C7E8",Edge,3.5);
                L(d,"M30 42 Q21 47 20 55",White,5);
                L(d,"M38 34 Q56 37 66 30",Gold,4.6);
                Pearl(d,61,26,5.5,Gold,"#EE7D2C");
                Spark(d,53,70,10);Spark(d,65,63,4);Dot(d,45,42,4,4,White);
                P(d,"M17 78 Q2 77 6 60 Q23 60 26 76Z",Jade,null,2.8);
                Pearl(d,25,80,13,LilacBlue,Indigo);
                P(d,"M20 83 L26 80 28 75 30 81 36 82 31 86 29 91 25 86Z",Indigo,null,1.9);
                Pearl(d,83,35,7,"#E3F8FF","#B89CF1");
            }
            static void Knight(DrawingContext d)
            {
                P(d,"M42 33 C36 11 70 -8 84 23 Q85 36 74 40 Q77 24 66 23 Q59 23 59 37Z","#FF8098","#CA203A");
                L(d,"M51 20 Q59 11 68 14","#FFD490",3.4);
                P(d,"M18 79 V53 Q23 22 50 24 Q78 21 82 56 L82 79 67 86 Q50 74 33 86Z",White,"#6982AB");
                P(d,"M23 61 Q50 54 77 61 L72 71 50 76 28 71Z","#2A3658");
                L(d,"M35 65 L36 73 M44 64 V73 M56 64 V73 M65 65 L64 73","#9BB8D6",3.8);
                Mirror(d,delegate{
                    P(d,"M34 56 Q31 32 5 29 Q4 45 14 48 Q8 57 24 61 Q24 70 37 65Z",Frost,"#79D5EE",3.4);
                    L(d,"M14 40 L31 55 M17 51 L27 56","#638DB7",2.7);
                    P(d,"M49 54 L10 57 Q13 68 23 71 L27 87 34 80 28 63 50 64Z","#FFE16C","#E8851F",2.8);
                });
                P(d,"M50 21 L59 40 53 80 47 80 41 40Z",Frost,"#73B4DB",2.8);
                P(d,"M50 40 L60 52 50 65 40 52Z",Jade,Sea,3.2);
                Spark(d,49,50,5);
            }
            static void SkyCrown(DrawingContext d)
            {
                Mirror(d,delegate{
                    Band(d,"M44 65 C14 14 4 34 13 45 Q1 60 24 67","#FAAC3F",6);
                    P(d,"M46 59 Q14 43 20 13 Q41 17 46 59Z","#A8F3C9","#0C9284");
                    L(d,"M26 24 Q28 37 42 49",Gold,3.5);
                    L(d,"M14 55 V82",DarkGold,3.9);
                    Pearl(d,14,66,4.2,Ivory,Gold);
                    P(d,"M14 70 Q-1 83 14 92 Q29 83 14 70Z",Frost,"#02C5BB",2.8);
                });
                P(d,"M50 6 Q24 30 50 55 Q76 30 50 6Z","#FFE585","#DF761B");
                P(d,"M50 17 Q36 31 50 41 Q64 31 50 17Z",Berry,"#B22745",2.3);
                P(d,"M12 54 Q28 62 50 48 Q72 62 88 54 L80 80 Q50 86 20 80Z","#FFE67E","#BC5D29");
                Mirror(d,delegate{
                    P(d,"M48 69 Q25 77 26 59 Q31 50 38 58 Q35 67 30 62 Q38 71 46 63Z",Jade,null,2.5);
                    Pearl(d,26,75,4,Ivory,Gold);
                });
                P(d,"M50 46 L65 64 50 89 35 64Z","#FFFC9D","#E38027",3.1);
                Pearl(d,50,64,9,"#FF9F88","#E6213B");
            }
            static void Gear(DrawingContext d,double x,double y,double s)
            {
                Place(d,x,y,s);
                for(int j=0;j<8;j++){
                    d.PushTransform(new RotateTransform(45*j));
                    Box(d,-5,-24,10,14,2,Gold,Edge,3.4);d.Pop();
                }
                O(d,0,0,18,18,"#E78930",3);
                O(d,0,0,11,11,Gold,2.8);Dot(d,0,0,5.3,5.3,"#794A47");
                d.Pop();
            }
            static void Brass(DrawingContext d)
            {
                Band(d,"M71 62 V29 H88","#C38D53",8.5);
                Box(d,83,18,11,21,3,Gold,Edge,3.4);
                Box(d,70,43,17,10,3,"#FFB356",Edge,3.2);
                P(d,"M13 16 Q43 8 73 16 L66 69 Q38 75 21 69Z","#815263","#352942");
                L(d,"M26 22 L32 60","#BC7950",5.3);
                O(d,43,16,30,7,"#AE7041");
                O(d,43,16,20,3,Edge,1.5);
                P(d,"M17 52 Q43 59 70 52 L68 71 19 71Z","#D58534");
                O(d,50,75,46,12,"#7D3D28");
                L(d,"M11 75 Q27 84 68 80","#FFC674",4.2);
                Gear(d,29,57,.95);
                O(d,57,47,20,20,"#FFB659");
                O(d,57,47,15,15,Ivory,2.9);
                L(d,"M46 47 L49 46 M57 36 V39 M64 41 L66 39",Edge,2.6);
                L(d,"M57 49 L65 44",Berry,3.8);Dot(d,57,49,3.3,3.3,Edge);
                Gear(d,73,68,.68);
            }
            static void Angel(DrawingContext d)
            {
                d.DrawEllipse(null,Pen(Edge,11.5),new Point(50,21),30,10);
                d.DrawEllipse(null,Pen(Gold,5.9),new Point(50,21),30,10);
                L(d,"M29 14 Q40 11 47 11",White,3);
                Mirror(d,delegate{
                    P(d,"M46 68 C40 33 19 43 6 22 Q1 39 12 50 Q-1 52 19 65 Q14 71 25 76 Q43 85 49 70Z",White,"#99CAFF");
                    L(d,"M13 46 Q21 57 34 58 M19 63 L31 67","#6D8DBB",3.5);
                    L(d,"M9 27 Q17 43 30 44",Gold,3.2);
                    Pearl(d,24,77,5,Ivory,Gold);
                });
                P(d,"M50 32 L60 51 81 54 65 67 69 87 50 76 31 87 35 67 19 54 40 51Z","#FFF9AA","#F1A421");
                P(d,"M50 45 L56 58 69 59 58 65 60 75 50 69 40 75 42 65 31 59 44 58Z",Frost,"#45BFE6",2.8);
                Spark(d,49,60,6);Spark(d,84,12,7,Gold);
            }
            static void Bridal(DrawingContext d)
            {
                Mirror(d,delegate{
                    L(d,"M13 48 V84",Edge,4);
                    P(d,"M13 65 L21 89 5 89Z","#E83542",null,3);
                    L(d,"M13 73 V88","#FF8C47",2.6);
                    Pearl(d,13,63,5,Gold,"#C87322");
                });
                P(d,"M16 58 H84 L77 78 Q50 86 23 78Z","#DE3B46","#901A39");
                L(d,"M25 74 Q50 80 75 74",Gold,4);
                P(d,"M50 16 Q79 47 95 39 Q94 60 76 59 Q50 66 24 59 Q6 60 5 39 Q21 47 50 16Z","#FF6552","#D81435");
                Mirror(d,delegate{
                    L(d,"M50 21 Q37 45 18 49 M10 50 Q17 57 30 54",Gold,3.4);
                    P(d,"M45 59 L19 71 22 57 34 51Z","#FD5156",null,2.6);
                    P(d,"M50 53 Q17 34 25 60 Q30 68 50 56Z",Berry,null,2.8);
                });
                Pearl(d,50,14,9,"#FFFF86","#F48722");
                Box(d,38,20,24,7,3,Gold,Edge,2.7);
                for(int j=0;j<8;j++){
                    d.PushTransform(new RotateTransform(45*j,50,58));
                    O(d,50,48,7,10,j%2==0?"#F52340":"#FF6353",2.2);d.Pop();
                }
                Pearl(d,50,58,8,Ivory,Gold);
            }
            static void Queen(DrawingContext d)
            {
                P(d,"M28 35 H72 L61 52 Q58 63 74 70 L78 83 Q50 96 22 83 L26 70 Q42 63 39 52Z",Frost,"#8079DB");
                Shape(d,"M41 51 L50 62 32 70 46 70 50 62 66 71 60 61 58 51Z","#6BB3EA");
                L(d,"M50 52 L49 71",White,4);
                Box(d,17,75,66,15,5,Indigo,Edge,3.7);
                for(int j=0;j<6;j++)Box(d,20+j*10,j%2==0?77:82,10,6,1,Frost);
                Box(d,22,67,56,9,4,LilacBlue,Edge,3.2);
                P(d,"M15 19 L36 30 50 11 64 30 85 19 72 45 28 45Z","#B8FFFF","#9663DF");
                Shape(d,"M21 26 L41 39 30 41Z M79 26 L59 39 70 41Z",SkyBlue);
                Pearl(d,15,19,6,Frost,LilacBlue);Pearl(d,85,19,6,Frost,LilacBlue);
                Pearl(d,50,13,8,Frost,"#57C6EE");
                Box(d,25,41,50,10,5,Gold,Edge,3);
                P(d,"M50 24 L62 37 50 52 38 37Z","#FCFFFF","#BB8BFD",2.8);
                Spark(d,50,35,7);Spark(d,81,55,8,"#51D1FF");
            }
            static void Armillary(DrawingContext d)
            {
                P(d,"M39 65 H61 L72 84 Q50 92 28 84Z",Gold,DarkGold);
                Box(d,18,81,64,11,5,Indigo,Edge,3.5);
                L(d,"M28 86 H38 M62 86 H72",Gold,2.6);
                Pearl(d,50,86,5,SkyBlue,Indigo);
                d.PushTransform(new RotateTransform(-27,50,46));
                Band(d,"M50 9 V80",Gold,5.7);
                d.DrawEllipse(null,Pen(Edge,10.5),new Point(50,46),33,32);
                d.DrawEllipse(null,Pen(Gold,5.2),new Point(50,46),33,32);
                Pearl(d,50,46,25,"#BD91FC","#38286E");
                Shape(d,"M56 29 Q38 45 55 59 Q20 44 56 29Z",Ivory);
                Spark(d,61,43,6);Spark(d,38,58,3.5);
                Band(d,"M25 34 C-18 37 14 66 74 56 Q109 48 75 34",Gold,4.6);
                Pearl(d,50,8,5.5,Frost,SkyBlue);d.Pop();
                Pearl(d,86,35,7,"#FF9DB2",Berry);Spark(d,19,17,10,"#F09239");
            }
            static void Dragon(DrawingContext d)
            {
                Mirror(d,delegate{
                    const string horn="M36 58 Q25 38 31 10 M28 38 Q15 32 15 20";
                    Band(d,horn,Gold,7.2);
                    L(d,"M30 13 L29 22 M15 22 L17 26",Ivory,3.1);
                    P(d,"M45 67 Q26 44 4 42 L15 60 5 57 Q12 75 35 76Z","#90FAEF","#0866B2");
                    L(d,"M16 52 L35 67 M16 65 L28 70","#F6ED93",3);
                });
                P(d,"M11 60 Q50 72 89 60 L82 79 Q50 90 18 79Z","#4CFFDB","#097D8A");
                L(d,"M17 68 Q50 77 83 68",Gold,4);
                P(d,"M50 6 C54 18 80 37 61 57 Q50 62 39 57 C20 37 46 18 50 6Z","#9DFFF7","#1581A9");
                Pearl(d,50,43,17.5,"#FFFBD9","#95BEFF");
                Spark(d,55,49,8);Spark(d,48,33,4);
                Mirror(d,delegate{
                    P(d,"M50 63 Q22 42 20 60 Q16 75 36 72 L50 82Z","#FFFC96","#DF7F1E",3);
                    L(d,"M29 63 C26 68 42 68 32 59",DarkGold,3);
                });
                P(d,"M50 55 L61 68 50 88 39 68Z",Petal,"#ED3E49",3.3);
                Spark(d,50,67,6);
            }
            static void Phoenix(DrawingContext d)
            {
                Mirror(d,delegate{
                    P(d,"M50 74 Q33 82 15 69 L24 68 Q10 64 6 44 L18 51 Q7 35 6 10 C29 39 43 25 50 74Z","#FFDB53","#DD221F");
                    P(d,"M42 67 Q19 50 15 27 Q42 29 42 67Z","#FFC940","#FF5829",2.8);
                    P(d,"M46 70 Q31 51 31 15 Q41 26 47 33Z","#DE3038",null,2.6);
                    L(d,"M14 52 Q20 62 32 64 M26 38 Q28 50 37 56","#FFF392",3.4);
                    Pearl(d,19,73,5.6,Ivory,Gold);
                    Pearl(d,26,82,4.3,"#C6FFF2","#00AC97");
                });
                P(d,"M45 79 Q32 65 45 49 Q59 41 44 33 L36 31 Q38 25 44 23 L42 10 50 16 56 5 59 20 69 14 Q69 24 63 29 Q70 48 57 55 L71 52 64 70Z","#FFFFAB","#F2981C",3.3);
                L(d,"M44 30 L35 33 40 35",DarkGold,3);
                Dot(d,51,28,3.5,3.5,Edge);
                L(d,"M56 24 L58 28",Berry,2.5);
                P(d,"M17 67 Q30 71 50 63 Q70 71 83 67 Q71 82 50 84 Q29 82 17 67Z",Gold,"#CD6831",3);
                P(d,"M50 55 L63 69 50 92 37 69Z","#FCFFB5",Gold,2.7);
                Pearl(d,50,70,8.5,"#C4FFF8","#009D9F");
                Spark(d,39,48,6,Ivory);
            }
        }
    }
}
