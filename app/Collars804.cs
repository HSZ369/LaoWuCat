using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // n40 through n69. Each index is shared by the four pieces in that theme.
        internal static class CollarDrop804
        {
            internal static readonly string[] Names = {
                "茶芽小杯结", "格纹侦探巾", "橙汽瓶盖", "雨滴小斗篷", "荷花流苏", "浪花救生圈",
                "调色盘胸针", "栗子围兜", "地铁通行证", "蜜桃奶油结", "松林营地巾", "丝绒玫瑰",
                "枫火剑穗", "深潜呼吸阀", "芋圆奶茶杯", "烈焰消防盾", "玉兔宫灯", "霓虹唱片",
                "雪峰针织巾", "红中竹结", "星莓药水", "秘银护喉", "飞天彩绸", "齿轮领夹",
                "圣光羽领", "锦绣同心结", "晶棋礼领", "旋星测盘", "龙宫流珠", "凤羽朝阳"
            };

            // y coordinates of each attachment line on its 100-unit tile.
            // CatVisual rotates the whole piece about the jaw, not the ornament.
            static readonly byte[] seam = {
                34, 28, 23, 27, 25, 24,   28, 25, 24, 34, 27, 30,
                28, 27, 24, 26, 22, 31,   30, 23, 23, 26, 29, 34,
                29, 27, 26, 23, 29, 28
            };

            internal static double Drop(int index)
            {
                return index>=Season833.SetStart?CollarDrop833.Drop(index-Season833.SetStart):(50-seam[index])*.01;
            }

            const string Edge="#432D3A", Milk="#FFF7E0", Sun="#FFCD4D", Coral="#F14B5B",
                         Sea="#39BDAA", LilacBlue="#8E87ED", Wine="#8F2446", Navy="#293960";

            static void LineArt(DrawingContext d,string path,string color=Edge,double width=3.2)
            {
                Shape(d,path,null,color,width);
            }
            static void Cut(DrawingContext d,string path,string fill,double width=3.4)
            {
                Shape(d,path,fill,Edge,width);
            }
            static void Silk(DrawingContext d,string path,string light,string deep,double tilt=90,double width=3.5)
            {
                d.DrawGeometry(Fade(light,deep,tilt),Pen(Edge,width),G(path));
            }
            static void Oval(DrawingContext d,double x,double y,double rx,double ry,string color,double width=3.2)
            {
                Dot(d,x,y,rx,ry,color,Edge,width);
            }
            static void ShineAt(DrawingContext d,double x,double y,double radius,string color=White)
            {
                Place(d,x,y,radius);
                Shape(d,"M-1 0 Q-.12 -.15 0 -1 Q.12 -.15 1 0 Q.12 .15 0 1 Q-.12 .15 -1 0Z",color);
                d.Pop();
            }
            static void Pair(DrawingContext d,Action paint)
            {
                paint();
                d.PushTransform(new ScaleTransform(-1,1,50,50));
                paint();
                d.Pop();
            }
            static void Cord(DrawingContext d,string path,string color,double width=7)
            {
                LineArt(d,path,Edge,width+5.5);
                LineArt(d,path,color,width);
            }
            static void Pin(DrawingContext d,double x,double y,double r,string color)
            {
                Oval(d,x,y,r,r,color,2.7);
                Dot(d,x-r*.32,y-r*.32,r*.3,r*.24,White);
            }

            internal static void Paint(DrawingContext d,int index)
            {
                switch(index) {
                    case 0: Tea(d);break;
                    case 1: Detective(d);break;
                    case 2: Citrus(d);break;
                    case 3: Rain(d);break;
                    case 4: Lotus(d);break;
                    case 5: Lifebuoy(d);break;
                    case 6: Palette(d);break;
                    case 7: Chestnut(d);break;
                    case 8: Transit(d);break;
                    case 9: Peach(d);break;
                    case 10: Pines(d);break;
                    case 11: RoseBud(d);break;
                    case 12: Maple(d);break;
                    case 13: Diving(d);break;
                    case 14: MilkTea(d);break;
                    case 15: Fire(d);break;
                    case 16: Rabbit(d);break;
                    case 17: Vinyl(d);break;
                    case 18: Knit(d);break;
                    case 19: TileKnot(d);break;
                    case 20: Potion(d);break;
                    case 21: Armor(d);break;
                    case 22: SilkDance(d);break;
                    case 23: Clockwork(d);break;
                    case 24: Angel(d);break;
                    case 25: Wedding(d);break;
                    case 26: Chess(d);break;
                    case 27: Stars(d);break;
                    case 28: SeaPearl(d);break;
                    case 29: Phoenix(d);break;
                    default: throw new ArgumentOutOfRangeException("index");
                }
            }

            static void Tea(DrawingContext d)
            {
                Pair(d,delegate {
                    Cut(d,"M46 46 L43 80 32 73 17 80 27 47Z","#4EAC6C");
                    LineArt(d,"M26 67 L35 49","#C9F58D",4);
                    Silk(d,"M49 43 Q31 17 8 16 Q-3 60 40 59Z","#D1F479","#67BA59",70);
                    LineArt(d,"M15 28 Q23 36 41 46 M26 37 L25 28 M28 39 L18 43","#2B8052",3.1);
                });
                Oval(d,71,59,10,10,Milk);
                Oval(d,71,59,4,4,"#84CB78",2.3);
                Silk(d,"M30 50 H69 Q69 79 50 79 Q31 79 30 50Z",White,"#F4C684");
                Oval(d,49.5,50,19.5,7,"#66AA45");
                LineArt(d,"M38 49 Q45 46 57 48","#CFF6A3",3);
                LineArt(d,"M40 62 Q42 69 48 70",White,4);
                Box(d,31,76,39,7,4,"#FFEBAC",Edge,3);
            }

            static void Detective(DrawingContext d)
            {
                const string plaid="M5 23 Q50 43 95 23 L85 66 50 86 15 66Z";
                Silk(d,plaid,"#FDCC7D","#BF764B");
                d.PushClip(G(plaid));
                LineArt(d,"M10 6 L35 95 M47 6 L72 95 M-3 51 L108 25 M7 79 L118 53","#835042",9);
                LineArt(d,"M19 4 L44 93 M56 4 L81 93 M-3 60 L108 34 M7 88 L118 62","#FFE5A5",3.1);
                d.Pop();
                LineArt(d,plaid,Edge,3.4);
                Cut(d,"M9 15 Q50 31 91 15 L95 28 Q50 45 5 28Z","#75433C");
                Cord(d,"M56 61 L78 83","#8A5142",8);
                Oval(d,45,49,20,20,Sun);
                Oval(d,45,49,14,14,"#A7E2F5",2.7);
                LineArt(d,"M37 49 Q38 43 44 42",White,4);
            }

            static void Citrus(DrawingContext d)
            {
                Cord(d,"M9 17 Q50 54 91 17","#3ACECF",9);
                LineArt(d,"M11 15 Q50 50 89 15","#A0FFDD",2.7);
                for(int i=0;i<2;i++) {
                    Pin(d,i==0?23:77,28,5,Milk);
                }
                Cut(d,"M50 30 L58 35 68 35 72 43 80 48 79 57 83 65 77 72 75 81 66 83 60 90 50 88 40 90 34 83 25 81 23 72 17 65 21 57 20 48 28 43 32 35 42 35Z","#FF9538");
                Dot(d,50,60,22,22,"#FFBC2C",Milk,4);
                for(int i=0;i<6;i++){
                    d.PushTransform(new RotateTransform(i*60,50,60));
                    LineArt(d,"M50 60 V40",Milk,3);
                    d.Pop();
                }
                Dot(d,50,60,4.5,4.5,Milk);
                Dot(d,78,45,7,7,"#8FEAFB",Edge,2.8);
                Dot(d,79,43,2.6,2.6,White);
                Dot(d,87,33,3.8,3.8,"#51CCEF",Edge,2.2);
            }

            static void Rain(DrawingContext d)
            {
                Pair(d,delegate {
                    Silk(d,"M50 32 L16 21 Q11 40 4 66 Q10 79 24 72 Q36 87 50 76Z","#FFE975","#FFA019");
                    Cut(d,"M17 13 L50 30 40 48 7 27Z","#FFF191");
                    LineArt(d,"M11 63 Q16 69 23 63 Q30 72 40 68",Milk,4);
                });
                LineArt(d,"M50 39 V76","#CF6725",3.2);
                Pin(d,50,68,4.6,Milk);
                Silk(d,"M50 25 Q23 55 50 59 Q77 55 50 25Z","#B5FFFF","#379DE3");
                LineArt(d,"M45 44 Q41 49 46 52",White,3.7);
            }

            static void Lotus(DrawingContext d)
            {
                Cord(d,"M8 17 Q50 63 92 17","#25AE88",6.7);
                Pair(d,delegate {
                    Pin(d,21,29,6,"#91EFC7");
                    Pin(d,33,36,4.7,Sun);
                    Cut(d,"M48 62 Q26 83 10 59 Q29 50 48 62Z","#53C595");
                });
                Cut(d,"M50 64 Q40 76 41 91 L50 87 59 91 Q60 76 50 64Z",Coral);
                LineArt(d,"M50 76 V86",Sun,3.2);
                Silk(d,"M50 66 Q28 51 50 23 Q72 51 50 66Z","#FFE5D3","#F34E86");
                Pair(d,delegate {
                    Silk(d,"M50 65 Q27 70 19 38 Q44 38 50 65Z","#FFA8BD","#DF427D");
                    LineArt(d,"M26 44 Q34 45 37 49",Milk,2.8);
                });
                Pin(d,50,66,7,Sun);
            }

            static void Lifebuoy(DrawingContext d)
            {
                Pair(d,delegate {
                    Cut(d,"M6 15 L40 25 32 53 15 51Z",Navy);
                    LineArt(d,"M13 23 L19 45 30 48 M18 26 L23 40 31 42",White,3.2);
                });
                // Open centre keeps the cat's fur visible through the float.
                Dot(d,50,58,24,24,null,Edge,22);
                Dot(d,50,58,24,24,null,Milk,15);
                for(int i=0;i<4;i++){
                    d.PushTransform(new RotateTransform(i*90,50,58));
                    Shape(d,"M39 28 Q50 24 61 28 L56 43 Q50 41 44 43Z","#FA564C");
                    d.Pop();
                }
                LineArt(d,"M23 53 Q24 47 30 40 M40 32 L46 30",White,3.9);
            }

            static void Palette(DrawingContext d)
            {
                Silk(d,"M7 15 Q49 38 93 15 Q98 42 81 53 L88 76 62 68 57 82 46 58 Q7 59 7 15Z","#C29CFB","#7856C5");
                LineArt(d,"M14 26 Q34 40 50 37 M61 48 L76 63","#E0CDFF",4.5);
                Silk(d,"M63 57 C90 83 33 97 22 69 C8 36 63 18 74 42 Q81 55 67 51 Q59 51 63 57Z","#FFE99A","#FFAC54");
                Oval(d,54,63,5,6,"#A05047",2.8);
                Dot(d,33,52,6,6,"#FF526B");Dot(d,32,67,6,6,"#4180FC");
                Dot(d,46,74,5,5,"#3BB27A");Dot(d,47,45,5,5,"#9058E7");
                Cord(d,"M56 51 L77 21","#F7B264",4);
                Cut(d,"M71 26 Q71 11 88 11 Q80 17 84 22 Q82 31 71 26Z","#48E1BF",3);
                LineArt(d,"M69 24 L76 29",Milk,3);
            }

            static void Chestnut(DrawingContext d)
            {
                Silk(d,"M9 16 Q50 39 91 16 L88 47 Q94 64 79 69 Q78 83 63 82 Q50 97 37 82 Q22 83 21 69 Q6 64 12 47Z","#FFE57C","#F69135");
                Pair(d,delegate{
                    Cut(d,"M13 12 Q30 21 50 23 Q43 48 26 42 Q14 39 13 12Z",Milk);
                    Dot(d,20,54,3.2,3.2,Milk);
                    Dot(d,31,73,3.2,3.2,Milk);
                });
                Silk(d,"M50 32 C49 41 25 39 27 60 C29 84 71 84 73 60 Q75 43 50 32Z","#C97746","#87392A");
                Cut(d,"M28 64 Q50 60 72 64 Q70 76 50 77 Q30 76 28 64Z","#FFCF98",2.5);
                LineArt(d,"M35 50 Q36 46 41 45","#FFD7A0",3.4);
                Dot(d,42,55,3.1,3.5,Edge);Dot(d,58,55,3.1,3.5,Edge);
                LineArt(d,"M46 65 Q50 70 54 65",Edge,2.4);
            }

            static void Transit(DrawingContext d)
            {
                Pair(d,delegate {
                    Cut(d,"M8 15 L24 10 57 40 46 53Z","#388DAF");
                    LineArt(d,"M19 18 L44 41","#A5FFF4",3.4);
                });
                Box(d,40,28,20,20,5,Sun,Edge,3.2);
                Box(d,13,38,74,51,8,"#57DACB",Edge,3.5);
                Box(d,19,44,62,39,5,Milk);
                Box(d,39,36,22,7,3,Navy,Edge,2.8);
                Box(d,26,48,29,26,6,Coral,Edge,3);
                Box(d,30,52,21,10,2,"#B5F7FF",Edge,2);
                LineArt(d,"M40 53 V62 M35 74 L31 79 M46 74 L50 79",Edge,2.8);
                Dot(d,33,68,2.4,2.4,Sun);Dot(d,48,68,2.4,2.4,Sun);
                LineArt(d,"M62 53 H75 M62 61 H72",Navy,3.7);
                LineArt(d,"M62 72 H75 M71 68 L75 72 71 76",Coral,3.5);
            }

            static void Peach(DrawingContext d)
            {
                Pair(d,delegate {
                    Cut(d,"M50 50 L34 85 26 76 11 78 28 42Z","#F680A2");
                    Silk(d,"M44 43 Q24 12 10 24 Q0 39 10 61 Q20 72 46 55Z","#FFF0DD","#FFB7BB");
                    LineArt(d,"M19 32 Q23 39 35 45 M17 54 L30 51","#EB6599",3);
                    Dot(d,13,42,3.3,3.3,White);Dot(d,24,57,3,3,White);
                    Cut(d,"M50 42 Q39 43 27 22 Q47 19 50 42Z","#80DA7E",2.8);
                });
                Silk(d,"M50 37 C26 29 21 58 50 73 C79 58 74 29 50 37Z","#FFD1BD","#F34A79");
                LineArt(d,"M50 38 Q56 45 53 53","#E86886",3);
                LineArt(d,"M38 48 Q38 43 43 43",White,4);
            }

            static void Pines(DrawingContext d)
            {
                Silk(d,"M6 22 Q50 44 94 22 Q85 60 50 90 Q15 60 6 22Z","#54C09B","#1C615E");
                Cut(d,"M10 12 Q50 28 90 12 Q96 17 94 28 Q50 45 6 28 Q4 17 10 12Z","#FFB34D");
                LineArt(d,"M15 20 Q50 33 85 20","#FFE796",4);
                LineArt(d,"M17 37 Q28 60 50 80 Q72 60 83 37","#8BDBAB",3);
                Shape(d,"M29 57 L48 35 67 57Z",Milk);
                Shape(d,"M34 54 L42 45 47 49 51 44 61 54Z","#78BAAB");
                Pin(d,61,40,5.2,Sun);
                Cut(d,"M50 40 L61 54 56 54 65 65 H35 L44 54 39 54Z","#29915D",2.8);
                LineArt(d,"M50 62 V70",Edge,4);
            }

            static void RoseBud(DrawingContext d)
            {
                Silk(d,"M6 19 Q50 43 94 19 V49 Q50 68 6 49Z","#B23258","#590F38");
                LineArt(d,"M11 26 Q50 46 89 26 M11 44 Q50 61 89 44","#F3B565",3.4);
                Pair(d,delegate {
                    Cut(d,"M43 60 Q22 46 6 67 Q23 86 43 60Z","#30A77F");
                    LineArt(d,"M18 66 L36 61","#A4E695",3.3);
                });
                Silk(d,"M50 81 Q30 87 24 68 Q11 50 27 41 Q29 22 48 27 Q63 15 72 32 Q91 38 79 57 Q82 76 64 75 Q60 85 50 81Z","#FF8977","#BF1346");
                Cut(d,"M33 40 Q60 22 66 49 Q74 67 49 70 Q36 66 33 40Z","#ED345C",3.1);
                LineArt(d,"M26 44 Q30 63 53 65 M76 42 Q58 42 58 58 Q37 53 43 43 Q47 38 53 44 M47 79 Q66 69 69 58",Wine,3.4);
                LineArt(d,"M36 32 Q41 30 46 32 M29 57 L34 62","#FFB5A1",3.3);
            }

            static void Maple(DrawingContext d)
            {
                Cut(d,"M52 43 Q75 38 92 46 L81 54 95 65 Q71 66 49 54Z",Wine);
                Silk(d,"M11 13 Q38 26 86 14 L93 31 Q72 50 42 53 Q13 48 5 33Z","#FF7458",Wine);
                LineArt(d,"M17 23 Q50 38 84 23 M11 34 Q35 47 56 40","#FFBA51",3.5);
                LineArt(d,"M61 41 Q74 37 84 31","#7F2445",3.5);
                Cut(d,"M50 55 Q34 75 37 91 L50 87 63 91 Q66 75 50 55Z","#DF3D4D",3.1);
                LineArt(d,"M46 71 L43 84 M54 71 L57 84","#FFA745",2.8);
                Cut(d,"M50 61 L27 49 35 45 28 31 42 37 50 19 58 37 72 31 65 45 73 49Z",Sun,3.1);
                LineArt(d,"M50 56 V35 M50 53 L40 44 M50 53 L60 44","#EC603A",3.4);
                Pin(d,50,63,7,Sun);
            }

            static void Diving(DrawingContext d)
            {
                Pair(d,delegate {
                    Cord(d,"M13 16 C3 57 18 71 45 57","#1F6F8A",11);
                    LineArt(d,"M7 29 L17 30 M8 40 L19 39 M12 51 L21 46 M18 59 L24 51","#9CDEEB",3.1);
                    Box(d,6,13,17,13,4,"#FF9B32",Edge,3);
                });
                Oval(d,50,53,30,30,"#FF853D");
                Oval(d,50,53,23,23,Navy,3.2);
                Dot(d,50,51,18,17,"#33BBD7");
                LineArt(d,"M38 49 Q41 39 54 40","#B7F6FF",4.4);
                Box(d,33,59,34,18,6,"#7990A2",Edge,3.4);
                LineArt(d,"M40 65 V71 M47 65 V71 M54 65 V71 M61 65 V71",Navy,3);
                Pin(d,74,30,7,"#A4F4FF");
                Pin(d,62,17,4.5,"#A4F4FF");
            }

            static void MilkTea(DrawingContext d)
            {
                Cord(d,"M9 15 Q50 51 91 15",LilacBlue,6);
                Pair(d,delegate {
                    Pin(d,16,21,7,"#FFBDE3");
                    Pin(d,29,28,7.3,"#D3C4FF");
                });
                Cut(d,"M49 46 L60 11 72 14 60 46Z","#F16C93");
                Silk(d,"M25 46 H75 L68 85 Q67 90 50 90 Q33 90 32 85Z","#F1D6F7","#A676DC");
                Shape(d,"M29 52 Q41 61 50 54 Q60 47 71 55 L69 64 Q56 59 48 65 Q38 69 31 62Z","#FFE7D0");
                Box(d,20,34,60,15,7,Milk,Edge,3.5);
                LineArt(d,"M30 42 H51","#FFC39A",4);
                Dot(d,40,79,4.6,4.6,Edge);Dot(d,51,81,4.6,4.6,Edge);Dot(d,61,75,4.6,4.6,Edge);
                Dot(d,48,70,4.6,4.6,Edge);
                LineArt(d,"M33 55 L35 66",White,3.5);
            }

            static void Fire(DrawingContext d)
            {
                Pair(d,delegate {
                    Cut(d,"M9 13 L48 31 45 54 5 40Z","#E13C46");
                    LineArt(d,"M11 24 L38 36","#FDFF87",7);
                    LineArt(d,"M11 24 L38 36",White,2.6);
                });
                Silk(d,"M50 22 Q68 33 85 31 L81 55 Q78 78 50 91 Q22 78 19 55 L15 31 Q32 33 50 22Z","#FFD468","#F49B31");
                Cut(d,"M50 31 Q62 38 75 39 Q76 69 50 81 Q24 69 25 39 Q38 38 50 31Z",Navy,2.9);
                Shape(d,"M49 38 Q49 48 40 53 L37 47 Q25 69 49 74 Q73 69 63 46 L58 53 Q57 43 49 38Z","#FF6052");
                Shape(d,"M51 53 Q31 72 50 73 Q66 70 51 53Z","#FFEF70");
                ShineAt(d,23,35,6);
            }

            static void Rabbit(DrawingContext d)
            {
                Cord(d,"M9 15 Q50 51 91 15","#D53E45",8);
                LineArt(d,"M10 12 Q50 47 90 12",Sun,2.7);
                LineArt(d,"M50 73 L50 93 M50 82 L42 93 M50 82 L58 93","#A62743",4);
                Box(d,37,70,26,12,4,Sun,Edge,3);
                Silk(d,"M50 33 Q82 30 82 55 Q82 80 50 77 Q18 80 18 55 Q18 30 50 33Z","#FF9263","#D51F46");
                Pair(d,delegate{
                    LineArt(d,"M40 35 Q21 54 40 74",Wine,3);
                    Cut(d,"M41 49 C23 18 38 5 46 30 L49 47Z",Milk,3);
                    LineArt(d,"M39 27 L43 39","#FD939F",3.4);
                });
                Oval(d,50,55,19,16,Milk,3);
                Dot(d,43,53,2.8,3.4,Edge);Dot(d,57,53,2.8,3.4,Edge);
                LineArt(d,"M47 59 L50 61 53 59",Coral,2.9);
                Dot(d,37,59,3,2,"#FF95A0");Dot(d,63,59,3,2,"#FF95A0");
                ShineAt(d,19,47,7,"#FFE486");
            }

            static void Vinyl(DrawingContext d)
            {
                Pair(d,delegate {
                    Cut(d,"M7 20 L44 33 43 75 8 60Z",Navy);
                    LineArt(d,"M15 39 V54 M23 32 V60","#4BEBED",5.6);
                    LineArt(d,"M31 36 V58 M39 44 V64","#FF6DAE",5.6);
                    LineArt(d,"M12 26 L31 32",LilacBlue,3.2);
                });
                Oval(d,50,55,30,30,"#322A53",3.8);
                Dot(d,50,55,24,24,null,"#655582",2.6);
                Dot(d,50,55,19,19,null,"#9579BF",2.4);
                Shape(d,"M26 42 Q31 30 44 29 L48 43 39 50Z M56 67 L61 59 76 67 Q72 76 62 79Z","#B1CEF9");
                Oval(d,50,55,13.5,13.5,"#FE599A",3);
                Dot(d,50,55,4.3,4.3,Milk);
                LineArt(d,"M80 25 L70 46",Edge,9);
                LineArt(d,"M80 25 L70 46",Milk,4.5);
                Pin(d,80,25,7,Sun);
                Box(d,61,42,12,13,3,"#73F6F6",Edge,3);
            }

            static void Knit(DrawingContext d)
            {
                LineArt(d,"M61 79 L65 92 M70 76 L76 89 M80 72 L85 85","#BF3354",4.5);
                Silk(d,"M44 49 L74 38 90 78 58 87Z","#2C96D0","#0F579B");
                LineArt(d,"M59 78 L83 70 M54 67 L79 59",Milk,5);
                LineArt(d,"M56 72 L81 64",Coral,4.4);
                Silk(d,"M12 14 Q49 25 88 14 Q97 16 94 31 Q100 53 86 59 Q51 71 14 59 Q0 53 6 31 Q3 16 12 14Z","#6DE9F4","#2586CC");
                LineArt(d,"M10 32 Q50 44 90 32","#176CA5",3.1);
                LineArt(d,"M12 43 L21 52 30 45 40 56 50 47 60 56 70 45 79 52 88 43",White,5.8);
                Cut(d,"M8 14 Q50 26 92 14 Q99 22 92 31 Q50 42 8 31 Q1 22 8 14Z",Coral,3.3);
                LineArt(d,"M17 20 V26 M29 23 V29 M43 25 V31 M57 25 V31 M71 23 V29 M83 20 V26",Milk,3.8);
            }

            static void TileKnot(DrawingContext d)
            {
                Pair(d,delegate{
                    Cord(d,"M9 20 Q34 17 50 42","#208E6F",9);
                    LineArt(d,"M18 15 L16 25 M30 18 L26 29 M41 25 L34 34","#A2E282",3.2);
                    Cut(d,"M48 28 C8 0 23 61 48 34Z",Coral,3);
                    LineArt(d,"M42 29 L34 25",Sun,3);
                });
                LineArt(d,"M50 79 V94 M50 84 L43 93 M50 84 L57 93","#D54045",4.3);
                Box(d,26,31,48,54,8,"#2DA46B",Edge,3.6);
                Box(d,26,31,48,47,8,"#FFFCDA",Edge,3.3);
                LineArt(d,"M37 46 H63 V61 H37Z M50 39 V69","#E43145",5.3);
                Pin(d,50,30,6,Sun);
                ShineAt(d,65,38,6);
            }

            static void Potion(DrawingContext d)
            {
                Silk(d,"M7 15 L38 24 50 38 62 24 93 15 Q97 37 82 55 L58 42 50 51 42 42 18 55 Q3 37 7 15Z","#6F70CD","#382F79");
                LineArt(d,"M12 24 Q14 39 21 45 L34 38 M88 24 Q86 39 79 45 L66 38",Sun,3.1);
                ShineAt(d,24,32,6);ShineAt(d,76,32,6);
                Box(d,40,19,20,19,5,"#CC7342",Edge,3.2);
                Silk(d,"M38 36 H62 V45 Q83 56 73 78 Q67 92 50 92 Q33 92 27 78 Q17 56 38 45Z","#95F9FF","#47A8DD");
                Cut(d,"M30 61 C45 69 49 54 70 60 Q77 85 50 86 Q24 85 30 61Z","#974CDC",2.4);
                LineArt(d,"M33 60 Q48 66 65 59","#FF96DB",3.5);
                Box(d,34,30,32,11,5,Sun,Edge,3.2);
                Pin(d,50,36,5.7,"#6754A6");
                Dot(d,57,49,3.2,3.2,White);
                Dot(d,38,72,2.8,2.8,"#F9C2FF");
                ShineAt(d,53,73,9,"#FFF797");ShineAt(d,34,54,6);
            }

            static void Armor(DrawingContext d)
            {
                Silk(d,"M5 19 Q50 38 95 19 L89 53 50 89 11 53Z","#35456A","#182345");
                Pair(d,delegate{
                    Silk(d,"M7 14 Q26 23 50 25 L44 56 8 42Z",White,"#7494BE");
                    LineArt(d,"M11 22 L42 32",Navy,3.2);
                    Silk(d,"M6 34 Q31 46 50 43 L46 68 15 57Z","#E9FAFF","#6D83B0");
                    Silk(d,"M16 48 L50 55 V88 L26 72Z","#AECDE3","#6179AE");
                    LineArt(d,"M16 44 L34 52","#F8FDFF",3.3);
                    Pin(d,18,34,4,Sun);
                });
                Cut(d,"M50 26 L72 40 65 66 50 81 35 66 28 40Z",Sun);
                Silk(d,"M50 35 L63 45 58 62 50 70 42 62 37 45Z","#67E4FF","#185ACC",45,2.9);
                Shape(d,"M50 36 V66 L40 46Z","#ADEEFF");
                ShineAt(d,46,44,6.5);
            }

            static void SilkDance(DrawingContext d)
            {
                // Overlapping sashes with independent folds and gold edging.
                Silk(d,"M43 38 Q31 39 12 57 Q-1 76 22 89 Q14 70 39 71 Q58 70 63 51Z","#91F5DB","#139D9D",33);
                LineArt(d,"M16 75 Q14 58 42 58","#FFE279",3.5);
                Silk(d,"M58 41 Q89 44 93 65 Q96 82 72 87 Q86 77 72 70 Q45 65 39 54Z","#FFBD64","#E84752",41);
                LineArt(d,"M84 75 Q89 66 76 60 L60 55","#FFE279",3.5);
                Silk(d,"M6 15 Q27 32 53 33 Q74 33 94 15 Q96 44 72 48 Q43 59 14 39Z","#F9D27C","#E65742");
                Silk(d,"M9 27 Q51 44 88 12 L93 34 Q48 60 12 40Z","#8FF6D7","#29B9BE");
                LineArt(d,"M17 36 Q53 48 88 25","#FFE792",3.5);
                Pin(d,50,46,13,Sun);
                Pin(d,50,46,7,"#D93357");
                Silk(d,"M50 59 Q30 78 50 87 Q70 78 50 59Z","#FFED86","#F48F29");
            }

            static void Clockwork(DrawingContext d)
            {
                Pair(d,delegate{
                    Silk(d,"M45 40 Q2 8 6 30 V68 Q6 81 45 61Z","#CC7E4C","#664036",30);
                    Cut(d,"M8 25 L28 34 26 64 8 71Z","#905235",2.8);
                    LineArt(d,"M16 33 V62","#FFA957",3.5);
                    Pin(d,16,44,4.5,"#F8B65B");
                    LineArt(d,"M22 49 L42 55",Edge,4);
                });
                for(int i=0;i<8;i++) {
                    d.PushTransform(new RotateTransform(i*45,50,51));
                    Cut(d,"M43 30 V19 H57 V30Z","#FEB04A",3.2);
                    d.Pop();
                }
                Oval(d,50,51,25,25,"#FFCB68",3.8);
                Oval(d,50,51,18,18,"#965037",3.3);
                Oval(d,50,51,12,12,"#42B9B6",2.9);
                LineArt(d,"M41 30 Q50 26 56 30","#FFF8AE",3.5);
                ShineAt(d,47,47,6);
                Dot(d,55,56,2.5,2.5,"#167980");
            }

            static void Angel(DrawingContext d)
            {
                Pair(d,delegate{
                    Silk(d,"M49 44 Q32 34 6 14 Q-1 32 14 43 Q4 47 21 58 Q16 67 41 72 L49 61Z",White,"#9DD9FF");
                    LineArt(d,"M13 31 Q18 43 35 48 M18 46 L34 56 M25 60 L38 65","#669DCF",3.3);
                    LineArt(d,"M17 28 Q27 36 41 41",Milk,4.2);
                    Pin(d,31,36,4.4,Sun);
                });
                Oval(d,50,28,19,7,null,7);
                Dot(d,50,28,19,7,null,Sun,3.3);
                Silk(d,"M50 81 C4 49 37 30 50 44 C63 30 96 49 50 81Z","#FFF3A0","#EA922F");
                Silk(d,"M50 71 C23 50 42 43 50 52 C58 43 77 50 50 71Z","#FBB7D6","#EC4581",48,2.8);
                ShineAt(d,43,55,5.4);
                Pin(d,50,84,6,"#F2FAFF");
            }

            static void Wedding(DrawingContext d)
            {
                Pair(d,delegate{
                    Silk(d,"M40 37 Q16 50 15 86 L29 78 37 91 50 56Z","#FF7760","#BE1437",44);
                    LineArt(d,"M24 73 L40 47 M34 76 L44 53",Sun,3.1);
                    Silk(d,"M50 28 Q23 7 9 18 Q0 37 22 53 Q35 61 50 50Z","#FF6054","#AF164A",57);
                    LineArt(d,"M40 34 Q20 19 17 27 Q14 42 39 45",Sun,3.5);
                    Cut(d,"M26 43 Q5 47 15 61 Q31 72 43 48Z","#CE1C49",3);
                    LineArt(d,"M20 54 Q22 59 31 53",Sun,3.1);
                });
                Cut(d,"M50 18 L61 30 73 42 50 66 27 42Z",Sun);
                LineArt(d,"M50 27 L65 42 50 57 35 42Z",Wine,3.3);
                Pin(d,50,42,8,"#E63348");
                LineArt(d,"M50 60 V77",Edge,7);
                LineArt(d,"M50 60 V77",Sun,3.2);
                Pin(d,50,76,7,Sun);
                ShineAt(d,62,32,6,White);
            }

            static void Chess(DrawingContext d)
            {
                Pair(d,delegate{
                    const string side="M46 38 L8 13 6 53 34 78 48 63Z";
                    Cut(d,side,"#FFF5F6");
                    d.PushClip(G(side));
                    Shape(d,"M3 10 H21 V29 H3Z M21 29 H38 V46 H21Z M3 46 H21 V63 H3Z M21 63 H38 V80 H21Z M38 10 H55 V29 H38Z M38 46 H55 V63 H38Z",Navy);
                    d.Pop();
                    LineArt(d,side,Edge,3.4);
                    Silk(d,"M9 13 L28 12 50 29 37 47Z","#EDDEFF","#A389EF",49);
                    LineArt(d,"M21 20 L36 37",White,3.3);
                });
                Silk(d,"M49 32 L73 48 67 74 50 90 33 74 27 48Z","#B9B8FF","#7552C0",23);
                Cut(d,"M39 70 Q47 55 40 47 L60 47 Q53 55 61 70Z",Milk,3.1);
                Pin(d,50,42,9,Milk);
                Box(d,35,67,30,9,4,Milk,Edge,3);
                ShineAt(d,66,55,6);
            }

            static void Stars(DrawingContext d)
            {
                Silk(d,"M8 12 Q50 33 92 12 L94 36 52 56 6 36Z","#715AAA","#302459");
                Pair(d,delegate {
                    LineArt(d,"M10 18 L34 29 M10 32 L25 39",Sun,3);
                    ShineAt(d,19,28,5.5);
                });
                Oval(d,50,57,33,33,"#F4B956",3.8);
                Oval(d,50,57,26,26,Navy,3.2);
                for(int i=0;i<8;i++){
                    d.PushTransform(new RotateTransform(i*45,50,57));
                    LineArt(d,"M50 28 V33","#FDF4B9",2.8);
                    d.Pop();
                }
                d.DrawEllipse(Fade("#C693FF","#5A45CA",27),Pen("#AD8AFF",2),new Point(50,57),16,16);
                LineArt(d,"M28 49 C-9 104 119 26 73 46",Edge,8);
                LineArt(d,"M28 49 C-9 104 119 26 73 46","#FFE17F",4.6);
                ShineAt(d,48,54,13,White);
                ShineAt(d,63,43,6,Sun);
                Pin(d,77,47,5,"#74EFF0");
                Pin(d,50,87,5,"#77F1FF");
            }

            static void SeaPearl(DrawingContext d)
            {
                Silk(d,"M6 18 Q50 44 94 18 L89 41 Q76 73 50 83 Q24 73 11 41Z","#268799","#164576");
                Pair(d,delegate {
                    Silk(d,"M50 45 Q26 43 16 17 Q-5 24 18 46 Q8 46 4 39 Q10 71 50 63Z","#ADFFE5","#1FB499",70);
                    LineArt(d,"M12 28 Q20 42 34 45 M15 53 Q21 61 36 57","#FFE198",3.7);
                    Cut(d,"M43 69 C14 68 12 43 29 43 Q44 43 36 55 Q32 50 27 54 Q29 61 44 57Z","#B5F7FC",2.8);
                    Pin(d,28,33,5.6,Sun);
                });
                Cut(d,"M50 19 L62 36 50 53 38 36Z",Sun);
                Shape(d,"M50 26 L56 36 50 45 44 36Z","#D8394D");
                d.DrawEllipse(Fade("#FFFFEF","#92C5F7",61),Pen(Edge,3.7),new Point(50,57),16,16);
                ShineAt(d,45,51,7.6,White);
                Silk(d,"M50 72 Q33 87 50 94 Q67 87 50 72Z","#A0FEF1","#20A3B7",60,2.9);
                LineArt(d,"M20 66 Q50 84 80 66",Sun,3.2);
            }

            static void Phoenix(DrawingContext d)
            {
                Pair(d,delegate {
                    Silk(d,"M50 35 Q27 35 8 10 Q-1 43 41 52Z","#FFE07E","#ED392B",65);
                    Silk(d,"M48 47 Q16 43 6 29 Q2 61 42 63Z","#FFAB34","#BF2144",90);
                    Silk(d,"M44 56 Q19 58 12 45 Q13 75 48 72Z","#FF7947","#AE1945");
                    LineArt(d,"M13 23 Q16 30 27 34 M13 41 Q18 48 31 50 M21 58 Q27 64 35 64","#FFEE8E",3.1);
                    Pin(d,30,41,4.8,"#FFCF51");
                    Silk(d,"M50 64 Q23 69 23 84 Q40 81 50 72Z","#F69733","#D12F54",65,2.9);
                });
                Silk(d,"M50 17 Q76 43 63 66 Q58 74 50 74 Q42 74 37 66 Q24 43 50 17Z","#FFF999","#FF942D");
                Silk(d,"M50 31 Q70 51 55 64 Q50 68 45 64 Q30 51 50 31Z","#FF7360","#AF0D43",54,3.2);
                LineArt(d,"M47 43 L45 50","#FFD987",4.2);
                ShineAt(d,58,38,6.6);
                Silk(d,"M50 70 Q33 85 50 94 Q67 85 50 70Z","#FEF79C","#F08624",43,3);
                Dot(d,48,82,2.8,3.4,Milk);
            }
        }
    }
}
