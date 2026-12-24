using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Stable IDs. 0..3 correspond to the four bits in the original friend.txt.
        public static readonly string[] GiftNames =
        {
            "毛线球", "小黄鸭", "小粉花", "玩具鼠",
            "爪印来信", "银杏书签", "彩虹弹珠", "幸运橡果",
            "蜂蜜糖果", "鲷鱼烧", "西瓜冰棒", "桃子马卡龙",
            "螺旋海螺", "珊瑚海星", "漂流瓶", "远航纸船",
            "锦鲤旗", "晴空风铃", "流金折扇", "梅花灯笼",
            "口袋游戏机", "夏日磁带", "猫爪键帽", "莓果耳机",
            "紫水晶簇", "远山罗盘", "星光沙漏", "捕梦网",
            "夜行狐面", "千纸鹤", "月桂奖杯", "热气球",
            "星际火箭", "流星碎片", "极光票根", "猫城金钥匙"
        };

        public static void GiftIcon(DrawingContext d, int n)
        {
            if (n < 0 || n >= GiftNames.Length) return;
            d.DrawDrawing(Keepsakes.Get(n));
        }

        // Frozen vector masters are shared by the album and all 36 carry poses.
        private static class Keepsakes
        {
            private static readonly DrawingGroup[] cache = new DrawingGroup[36];
            internal static DrawingGroup Get(int n)
            {
                DrawingGroup art = cache[n];
                if (art != null) return art;
                art = new DrawingGroup();
                using (DrawingContext d = art.Open())
                {
                    switch (n)
                    {
                        case 0: RedYarn(d); break;
                        case 1: Duck(d); break;
                        case 2: Blossom(d); break;
                        case 3: FeltMouse(d); break;
                        case 4: PawLetter(d); break;
                        case 5: Ginkgo(d); break;
                        case 6: Marble(d); break;
                        case 7: Acorn(d); break;
                        case 8: Candy(d); break;
                        case 9: Taiyaki(d); break;
                        case 10: Melon(d); break;
                        case 11: Macaron(d); break;
                        case 12: Conch(d); break;
                        case 13: Starfish(d); break;
                        case 14: Bottle(d); break;
                        case 15: Boat(d); break;
                        case 16: Carp(d); break;
                        case 17: Chime(d); break;
                        case 18: Fan(d); break;
                        case 19: Lantern(d); break;
                        case 20: Console(d); break;
                        case 21: Tape(d); break;
                        case 22: Keycap(d); break;
                        case 23: Headphones(d); break;
                        case 24: Crystal(d); break;
                        case 25: Compass(d); break;
                        case 26: Hourglass(d); break;
                        case 27: Dreamcatcher(d); break;
                        case 28: Fox(d); break;
                        case 29: Crane(d); break;
                        case 30: Trophy(d); break;
                        case 31: Balloon(d); break;
                        case 32: Rocket(d); break;
                        case 33: Meteor(d); break;
                        case 34: Ticket(d); break;
                        case 35: Key(d); break;
                    }
                }
                art.Freeze();
                cache[n] = art;
                return art;
            }

            const string Edge = "#213E43", Milk = "#FFFBEF", Lemon = "#FFCE4A", Honey = "#F09735",
                Red = "#F95865", Plum = "#AE3859", Peach = "#FF90B3", Sky = "#62C7FB",
                Navy = "#426FA6", Minty = "#67DAC8", Leaf = "#259985", Grape = "#AF91FA", Violet = "#7050AB";
            static void P(DrawingContext d, string path, string fill, double sw = 3.8)
            {
                Shape(d, path, fill, Edge, sw);
            }
            static void L(DrawingContext d, string path, string color = Edge, double sw = 2.7)
            {
                Shape(d, path, null, color, sw);
            }
            static void O(DrawingContext d, double x, double y, double w, double h, string color, double sw = 3.6)
            {
                Dot(d, x, y, w, h, color, Edge, sw);
            }
            static void Turn(DrawingContext d, double degrees, double x = 50, double y = 50)
            {
                d.PushTransform(new RotateTransform(degrees, x, y));
            }
            static void Sparkle(DrawingContext d, double x, double y, double r, string color)
            {
                Place(d, x, y, r / 10);
                Shape(d, "M0 -10 Q1 -1 9 0 Q1 1 0 10 Q-1 1 -9 0 Q-1 -1 0 -10Z", color, color, 1.4);
                d.Pop();
            }
            static void PawPrint(DrawingContext d, double x, double y, double scale, string color)
            {
                Place(d, x, y, scale);
                Shape(d, "M-11 5 Q0 -9 11 5 Q18 16 5 14 L0 13 L-5 14 Q-18 16 -11 5Z", color);
                Dot(d,-14,-4,4.1,5.4,color);
                Dot(d,-5.3,-11,4.3,5.7,color);
                Dot(d,5.3,-11,4.3,5.7,color);
                Dot(d,14,-4,4.1,5.4,color);
                d.Pop();
            }
            static void LeafPair(DrawingContext d)
            {
                P(d, "M50 27 C35 29 26 23 26 11 Q44 7 50 27Z", Minty, 3);
                P(d, "M50 27 Q56 7 73 9 Q74 26 50 27Z", "#A5E078", 3);
                L(d, "M50 27 L37 18 M50 27 L62 18", Leaf, 2.5);
            }

            static void RedYarn(DrawingContext d)
            {
                L(d, "M59 72 C78 63 71 95 92 82", Edge, 8);
                L(d, "M59 72 C78 63 71 95 92 82", Red, 3.8);
                O(d, 45, 48, 36, 36, "#EC3D54", 4);
                Shape(d, "M11 49 Q12 19 41 15 Q64 11 77 36 Q69 28 50 42 Q29 30 11 49", "#FF7982");
                Shape(d, "M15 65 Q53 82 78 41 L79 55 Q70 84 41 82 Q21 79 15 65", "#D32D50");
                L(d, "M14 34 Q41 34 71 72 M10 45 Q32 39 62 79 M11 56 Q33 57 48 83 M20 72 Q25 70 35 81 M29 35 Q34 25 54 15 M42 41 Q50 27 68 24 M52 50 Q59 39 77 35 M61 59 Q68 49 80 46 M70 68 L77 61", "#8F2547", 3);
                L(d, "M23 29 L35 29 M40 31 L50 23 M53 38 L63 30 M19 52 L28 53", "#FFB8B3", 3);
                Sparkle(d,83,16,8,Lemon);
            }

            static void Duck(DrawingContext d)
            {
                P(d, "M12 52 Q23 58 31 53 Q19 32 36 18 Q54 3 70 19 Q78 25 78 42 C93 51 88 82 61 87 Q29 94 16 78 Q8 69 12 52Z", Lemon);
                Shape(d, "M17 69 Q33 85 53 79 Q77 75 82 56 Q88 84 54 86 Q27 90 17 69", Honey);
                P(d, "M70 38 Q80 41 90 38 Q97 47 84 52 Q70 55 66 46Z", "#FF8345", 3.2);
                Dot(d,60,30,4.8,6,Edge); Dot(d,61.5,28,1.5,2,Milk);
                Dot(d,53,44,6,3.7,"#FF907C");
                P(d,"M27 59 Q30 68 45 65 Q58 60 62 69 Q48 82 32 73 Q23 69 27 59Z","#FFE779",3);
                L(d,"M37 26 Q42 20 50 20",Milk,4.4);
            }

            static void Blossom(DrawingContext d)
            {
                P(d, "M44 56 Q8 42 8 76 Q32 89 44 56Z", Minty);
                P(d, "M57 53 Q89 42 94 77 Q71 90 57 53Z", "#94D769");
                L(d, "M16 71 L40 60 M84 72 L66 60", Leaf, 3);
                for (int k=0; k<5; ++k)
                {
                    Turn(d, k*72, 50, 46);
                    P(d,"M48 51 C27 39 27 8 42 8 Q47 7 50 13 Q57 4 65 11 Q79 29 52 51Z",k%2==0?"#FFA5C4":"#FF8EB0",3);
                    L(d,"M42 17 Q37 23 41 29","#FFDDE7",4);
                    L(d,"M50 38 L50 28","#EF668F",2.8);
                    d.Pop();
                }
                O(d, 50, 46, 13, 13, Lemon, 3);
                Dot(d,46,42,4,3,Milk);
                Dot(d,55,49,2,2,Honey);
                Dot(d,49,52,2,2,Honey);
            }

            static void FeltMouse(DrawingContext d)
            {
                L(d,"M70 61 C98 69 100 27 83 23 Q72 22 76 34",Edge,7);
                L(d,"M70 61 C98 69 100 27 83 23 Q72 22 76 34",Peach,3.4);
                O(d,31,33,13,14,"#ACB2BE");
                P(d,"M8 61 C15 36 40 27 58 34 C87 40 88 72 65 78 Q33 84 8 65Z","#C6CED7");
                Shape(d,"M15 67 Q52 80 76 59 Q77 75 60 77 Q30 80 15 67", "#9BABB8");
                O(d,48,35,16,17,"#DDE2E4",3.4);
                Dot(d,48,36,10,11,"#FF9DAE");
                O(d,11,63,6,5,Peach,2.9);
                Dot(d,29,52,4.3,5,Edge); Dot(d,30,50,1.5,1.5,Milk);
                L(d,"M18 69 L14 78 M24 69 L22 81 M65 43 L69 48 M71 54 L72 59 M70 66 L67 71",Edge,2.4);
                L(d,"M44 27 Q48 24 53 27",Milk,3);
            }

            static void PawLetter(DrawingContext d)
            {
                Turn(d,-9);
                Box(d,8,22,84,57,7,"#FFF0CF",Edge,4);
                P(d,"M10 72 L43 44 Q50 38 57 44 L90 72 Q88 79 83 79 L17 79 Q11 79 10 72Z","#F8D99D",2.8);
                P(d,"M9 29 Q9 22 16 22 L84 22 Q91 22 91 29 L57 55 Q51 60 44 55Z",Milk,3.5);
                L(d,"M17 31 L34 44 M81 31 L70 40","#D6B077",2.4);
                O(d,50,54,16,15,Red,3.4);
                Dot(d,50,54,12,11,"#D63353");
                PawPrint(d,50,55,.55,"#FFE1B8");
                d.Pop();
                Sparkle(d,83,15,7,Lemon);
            }

            static void Ginkgo(DrawingContext d)
            {
                Turn(d,13);
                L(d,"M51 22 Q45 9 61 7 Q80 7 84 42",Edge,6);
                L(d,"M51 22 Q45 9 61 7 Q80 7 84 42",Honey,2.5);
                P(d,"M24 17 Q24 13 29 13 L61 13 Q66 13 66 17 L66 91 L45 79 L24 91Z",Navy);
                L(d,"M30 24 V80 L45 72 L60 80 V24","#ABD3F1",2.6);
                O(d,45,22,4.2,4.2,Lemon,2.4);
                P(d,"M44 57 Q24 50 31 38 Q34 29 43 33 L45 40 L48 31 Q61 31 60 45 Q58 53 44 57Z",Lemon,2.6);
                L(d,"M37 41 L45 56 L53 39 M45 56 Q46 64 40 67",Honey,2.6);
                P(d,"M82 38 Q70 49 76 69 L89 66 Q92 49 82 38Z",Red,3.1);
                L(d,"M81 48 L81 62 M85 49 L86 62",Plum,2);
                O(d,82,39,5,6,Lemon,2.7);
                d.Pop();
            }

            static void Marble(DrawingContext d)
            {
                O(d,50,51,39,39,"#9AE4FA",4);
                Shape(d,"M14 53 A36 36 0 0 0 85 52 C67 74 45 79 14 53Z",Navy);
                Shape(d,"M17 68 C25 32 60 26 79 31 Q53 42 49 62 Q43 82 28 81Z","#F6567C");
                Shape(d,"M22 74 C28 42 57 34 77 31 Q49 51 49 64 Q42 80 28 81Z",Lemon);
                Shape(d,"M28 80 Q52 41 77 33 Q53 60 52 70 Q46 83 32 82Z",Minty);
                L(d,"M18 44 Q20 28 38 21 M44 19 L51 18",Milk,5);
                L(d,"M79 56 Q74 71 59 79","#BBE6FF",3.4);
                Sparkle(d,66,50,10,Milk); Dot(d,30,33,4.5,4.5,Milk);
                Dot(d,56,34,2,2,Milk); Sparkle(d,83,17,7,Lemon);
            }

            static void Acorn(DrawingContext d)
            {
                Turn(d,-18);
                P(d,"M53 31 Q60 5 85 18 Q79 38 53 31Z","#A4E380",3.4);
                L(d,"M61 28 L76 21",Leaf,3);
                L(d,"M48 31 Q49 16 40 9",Edge,9);
                L(d,"M48 31 Q49 16 40 9","#C87C41",4);
                P(d,"M20 46 C17 74 32 82 48 90 Q50 94 53 89 Q83 72 79 43Z","#E9944E");
                Shape(d,"M72 54 Q77 66 51 85 Q35 76 31 70 Q53 76 72 54", "#B9673A");
                P(d,"M14 47 Q15 23 47 23 Q83 22 85 47 Q85 58 75 57 Q50 52 26 57 Q15 59 14 47Z","#995937");
                L(d,"M23 45 L39 29 M33 49 L54 29 M49 49 L65 34 M64 50 L75 40 M25 35 L36 47 M39 30 L57 47 M54 29 L74 49","#DF9A59",3);
                L(d,"M31 62 Q33 69 40 72","#FFCE8D",4);
                d.Pop();
            }

            static void Candy(DrawingContext d)
            {
                Turn(d,-19);
                P(d,"M29 45 L10 32 L6 41 L11 48 L6 56 L9 69 L30 59Z","#F48EBB");
                P(d,"M71 45 L90 32 L94 41 L89 48 L94 56 L91 69 L70 59Z","#F48EBB");
                L(d,"M14 42 L24 48 M15 59 L22 54 M77 49 L87 42 M77 55 L85 59",Plum);
                O(d,50,51,27,27,Lemon);
                Shape(d,"M28 53 Q39 66 49 65 Q65 65 74 43 Q78 70 53 76 Q31 76 28 53",Honey);
                P(d,"M50 33 L66 42 L66 59 L50 68 L34 59 L34 42Z","#FFE990",2.7);
                Shape(d,"M50 38 Q30 59 50 63 Q68 61 50 38Z","#FC9736");
                L(d,"M46 50 L44 55",Milk,3.3);
                L(d,"M32 38 L39 32",Milk,4);
                d.Pop();
                Sparkle(d,27,21,7,Lemon);
            }

            static void Taiyaki(DrawingContext d)
            {
                Turn(d,-11);
                P(d,"M56 35 Q48 16 32 20 L26 30 L24 36 Q13 17 6 26 L11 49 L7 71 Q18 74 27 63 L39 79 L57 69Z",Honey);
                L(d,"M15 37 L24 47 M14 51 H24 M15 62 L23 55","#A05331",2.8);
                P(d,"M24 49 C32 23 76 18 91 47 Q95 52 90 57 Q75 80 43 70 Q28 63 24 49Z","#FFBF60");
                Shape(d,"M29 56 Q69 75 88 47 Q92 58 73 67 Q44 77 29 56","#E88B3B");
                L(d,"M64 34 Q52 49 64 65 M39 40 Q49 46 39 54 M49 36 Q61 41 49 47 Q60 54 50 61 M35 45 L31 49 M84 54 L90 52","#A35635",2.8);
                O(d,73,44,5.6,5.6,"#FDE39F",2.6);
                Dot(d,73,44,3,3,Edge);
                P(d,"M62 53 Q40 46 46 60 L52 62Z","#FFE397",2.4);
                L(d,"M40 33 Q48 29 55 30","#FFEAAE",3);
                d.Pop();
            }

            static void Melon(DrawingContext d)
            {
                Turn(d,13);
                Box(d,43,55,14,38,7,"#FCC98C",Edge,3.5);
                L(d,"M49 76 V84","#C5854B",2.7);
                P(d,"M43 13 Q50 4 57 13 L87 59 Q54 83 13 59Z",Minty);
                Shape(d,"M45 14 Q50 7 55 14 L82 54 Q49 77 18 54Z","#EAFFBC");
                Shape(d,"M45 14 Q50 7 55 14 L78 49 Q50 68 22 49Z",Red);
                L(d,"M19 60 L26 57 M33 66 L37 62 M50 68 V63 M64 66 L61 62 M79 61 L74 57",Leaf,2.7);
                Dot(d,49,27,2.5,4,Edge);
                Dot(d,38,42,2.4,4,Edge); Dot(d,59,43,2.4,4,Edge);
                Dot(d,49,51,2.2,3.6,Edge);
                L(d,"M35 36 L41 26 M31 43 L29 46","#FFD2CA",3.4);
                d.Pop();
            }

            static void Macaron(DrawingContext d)
            {
                Turn(d,-11);
                P(d,"M13 53 Q6 80 43 86 Q83 90 88 68 L86 53Z","#FF7596");
                L(d,"M27 76 Q44 84 62 78","#DF416F",3);
                Box(d,9,46,82,18,9,"#FFE6AB",Edge,3.2);
                L(d,"M16 56 Q21 62 27 56 Q33 62 39 56 Q45 62 51 56 Q57 62 63 56 Q69 62 75 56 Q81 62 85 56",Milk,4);
                P(d,"M10 48 Q14 21 47 21 Q85 20 90 48 Q92 56 82 55 H20 Q7 55 10 48Z","#FF9FB7");
                LeafPair(d);
                L(d,"M18 48 H24 M29 48 H36 M42 48 H48 M54 48 H62 M69 48 H77 M81 48 H83","#E04E7E",3);
                L(d,"M25 37 Q30 32 39 32",Milk,4.5);
                d.Pop();
            }

            static void Conch(DrawingContext d)
            {
                P(d,"M11 66 Q5 39 30 23 L51 12 L62 19 L76 16 L76 31 L91 37 L82 50 L91 66 L71 70 L57 85 L47 76 Q29 83 11 66Z","#FE9B78");
                Shape(d,"M14 62 Q24 81 46 68 L55 78 L71 65 L85 63 L68 47 Q63 62 52 53 Q34 36 14 62","#F46C6E");
                P(d,"M23 36 C38 13 73 26 71 49 Q70 66 55 65 Q40 71 30 55 Q19 46 23 36Z","#FFCA97",3);
                L(d,"M30 55 C42 74 72 56 58 41 Q50 31 40 41 Q35 52 49 53 Q54 49 49 47","#AD5250",4);
                P(d,"M11 63 C7 44 29 32 40 54 Q47 69 60 78 Q54 90 44 88 Q21 83 11 63Z","#FFE1BD",3.5);
                Shape(d,"M17 60 Q19 42 33 55 Q38 67 48 78 Q25 76 17 60","#DD6170");
                L(d,"M24 35 Q31 27 42 27",Milk,4.1);
                Dot(d,73,44,3,3,Milk); Dot(d,80,39,1.7,1.7,Milk);
            }

            static void Starfish(DrawingContext d)
            {
                Turn(d,11);
                P(d,"M47 10 Q51 4 55 12 L64 36 L88 37 Q98 39 91 46 L71 62 L78 84 Q80 94 70 89 L50 75 L30 89 Q20 94 22 82 L29 61 L9 47 Q1 40 12 37 L36 36Z","#FF8762",4);
                Shape(d,"M22 46 Q47 45 51 17 Q53 41 80 45 Q60 52 68 77 Q50 61 31 77 Q40 52 22 46","#FA5E61");
                for(int k=0;k<5;++k)
                {
                    Turn(d,k*72,50,53);
                    Dot(d,50,24,2.4,2.4,"#FFF0B5");
                    Dot(d,50,33,3,3,"#FFF0B5");
                    Dot(d,50,42,3.3,3.3,"#FFF0B5");
                    d.Pop();
                }
                Dot(d,50,53,4.5,4.5,"#FFDE80");
                d.Pop();
            }

            static void Bottle(DrawingContext d)
            {
                Turn(d,27);
                Box(d,39,7,22,20,3,"#D79657",Edge,3);
                L(d,"M46 13 H49 M53 17 H56","#A2623F",2);
                P(d,"M36 20 H64 V36 Q80 42 80 55 V80 Q80 89 70 89 H30 Q20 89 20 80 V55 Q20 41 36 36Z","#CAF9F7");
                Shape(d,"M23 63 Q35 57 50 62 Q63 70 77 61 L77 79 Q77 87 69 87 L31 87 Q23 87 23 78Z","#66D6E1");
                Turn(d,-48,50,63);
                Box(d,38,42,23,41,5,"#FFE5B9",Edge,2.6);
                O(d,49.5,44,11.5,4.4,Milk,2.3);
                L(d,"M45 45 Q51 43 55 45","#DB924E",2.1);
                Box(d,36,60,27,7,3,Red,Edge,2.5);
                d.Pop();
                Box(d,32,18,36,10,4,Minty,Edge,3.3);
                L(d,"M29 55 Q30 45 40 44 M29 61 V67",Milk,4);
                Sparkle(d,69,49,6,Milk); Dot(d,66,78,3,3,Milk);
                d.Pop();
            }

            static void Boat(DrawingContext d)
            {
                P(d,"M14 64 L48 10 L86 64Z",Milk);
                P(d,"M48 10 L51 62 L84 61Z","#FFC865",3);
                L(d,"M42 32 L32 48","#C6DACF",3);
                P(d,"M6 44 L49 57 L94 44 L78 74 L22 74Z",Sky);
                P(d,"M6 44 L49 57 L75 73 L22 73Z",Minty,3.1);
                L(d,"M32 67 L20 56",Milk,3.6);
                L(d,"M9 82 Q17 88 30 82 Q39 76 49 82 Q60 88 70 82 Q80 76 91 82",Navy,4);
                Sparkle(d,20,22,7,Lemon);
            }

            static void Carp(DrawingContext d)
            {
                Turn(d,15);
                L(d,"M8 79 V21 M7 48 L24 32 M7 48 L24 64",Edge,3.6);
                O(d,8,21,5,5,Lemon,2.7);
                P(d,"M24 32 Q46 23 69 35 L90 29 L83 47 L92 63 L69 58 Q43 75 23 63Z",Red);
                Shape(d,"M28 47 Q57 56 69 43 Q72 55 84 58 L69 56 Q42 72 27 59Z","#E23F58");
                P(d,"M28 31 Q43 25 50 30 Q60 46 50 65 Q37 70 27 64Z",Milk,3);
                Box(d,19,29,10,37,4,Lemon,Edge,3);
                O(d,40,43,8.5,8.5,Sky,2.8);
                Dot(d,40,43,5.4,5.4,Edge); Dot(d,42,41,2.4,2.4,Milk);
                L(d,"M35 56 Q40 60 44 54",Red,2.4);
                L(d,"M57 34 Q66 41 58 47 Q66 53 58 59 M65 38 Q73 43 65 49 Q73 55 65 56",Milk,2.8);
                L(d,"M76 40 L83 36 M76 52 L83 57",Lemon,2.8);
                d.Pop();
            }

            static void Chime(DrawingContext d)
            {
                L(d,"M50 7 V71",Edge,4);
                P(d,"M16 55 Q15 17 50 16 Q85 17 84 55 Q45 67 16 55Z","#A6ECFB");
                Shape(d,"M19 48 Q28 35 42 46 Q51 54 65 45 Q74 39 81 47 L81 53 Q45 64 19 53Z","#45B6E9");
                O(d,50,15,7,5,Red,3);
                O(d,50,55,34,6,"#CDFBFF",3);
                O(d,50,56,7,8,Lemon,3);
                Turn(d,-21,50,64);
                P(d,"M40 63 H60 V90 L50 86 L40 90Z",Red,3.1);
                Sparkle(d,50,75,6,Milk);
                d.Pop();
                L(d,"M27 38 Q30 28 41 26",Milk,4.6);
                Sparkle(d,61,32,8,Milk);
                Dot(d,44,40,3.4,3.4,Milk);
                L(d,"M9 27 L15 33 M83 24 L90 18 M88 33 L95 30",Honey,3.5);
            }

            static void Fan(DrawingContext d)
            {
                P(d,"M6 47 Q17 13 50 13 Q84 13 94 47 L51 82Z",Lemon);
                P(d,"M10 43 Q28 19 50 21 Q76 21 90 43 L66 62 Q52 53 34 62Z",Leaf,2.8);
                Dot(d,50,39,14,14,"#FFB743");
                Shape(d,"M24 48 L38 40 L53 50 L67 35 L81 49 L66 62 Q51 56 34 62Z",Minty);
                Shape(d,"M44 54 L67 35 L75 44 L68 42 L63 48 L60 44Z",Milk);
                for(int k=-2;k<=2;k++)
                {
                    Turn(d,k*18,50,82);
                    L(d,"M50 81 V25","#214747",1.9);
                    L(d,"M50 80 V60","#8D562C",3.5);
                    d.Pop();
                }
                L(d,"M8 49 L50 82 L92 49",Edge,6);
                L(d,"M9 49 L50 82 L91 49","#D68744",2.6);
                O(d,50,82,6,6,Red,3);
            }

            static void Lantern(DrawingContext d)
            {
                L(d,"M50 5 L50 91",Edge,4);
                L(d,"M46 73 L42 92 M49 76 V94 M53 73 L57 92",Red,4);
                O(d,50,45,35,30,Red,4);
                L(d,"M32 24 Q12 42 31 66 M40 20 Q26 44 40 71 M60 20 Q74 44 60 71 M69 24 Q88 42 69 66","#B53652",3);
                Box(d,31,12,38,11,4,Lemon,Edge,3);
                Box(d,31,68,38,11,4,Lemon,Edge,3);
                L(d,"M38 17 H48 M38 73 H49",Milk,2.6);
                for (int i=0; i<5; i++)
                {
                    Turn(d,i*72,50,45);
                    Dot(d,50,36,6,8,Milk);
                    d.Pop();
                }
                O(d,50,45,6,6,Lemon,2.4);
                Dot(d,43,43,1.7,1.7,Honey); Dot(d,57,43,1.7,1.7,Honey);
            }

            static void Console(DrawingContext d)
            {
                Turn(d,9);
                P(d,"M19 15 Q19 8 27 8 H73 Q82 8 82 16 V74 Q82 92 60 92 H27 Q19 92 19 84Z",Grape,4);
                Shape(d,"M21 77 Q49 91 80 66 V73 Q80 90 60 90 H27 Q21 90 21 83Z","#9971E4");
                Box(d,27,15,47,38,6,Edge);
                Box(d,32,20,37,26,2,"#A9E8C4");
                Shape(d,"M40 28 H46 V24 H51 V28 H60 V33 H63 V39 H38 V33 H40Z",Leaf);
                Box(d,44,32,3,3,0,Milk);Box(d,55,32,3,3,0,Milk);
                L(d,"M30 68 H46 M38 60 V76",Edge,7);
                O(d,59,69,5.7,5.7,Red,2.7); O(d,72,62,5.7,5.7,Lemon,2.7);
                L(d,"M49 82 L55 79 M60 82 L66 79",Violet,3);
                L(d,"M34 22 L35 22 M57 22 H65",Milk,2.3);
                d.Pop();
            }

            static void Tape(DrawingContext d)
            {
                Turn(d,-10);
                Box(d,7,21,86,59,8,Minty,Edge,4);
                Box(d,13,28,74,37,5,"#FFE9B7",Edge,2.6);
                Shape(d,"M15 54 H85 V60 Q85 63 82 63 H18 Q15 63 15 60Z",Red);
                L(d,"M19 34 H27 M34 34 H78","#C28857",2.3);
                Box(d,22,40,56,19,9,Navy,Edge,2.7);
                O(d,33,49.5,7,7,Milk,2.6); O(d,67,49.5,7,7,Milk,2.6);
                Dot(d,33,49.5,3,3,Edge); Dot(d,67,49.5,3,3,Edge);
                Box(d,45,46,10,7,2,Sky);
                P(d,"M23 79 L29 68 H71 L77 79Z","#B7F9DB",2.7);
                Dot(d,35,74,2,2,Edge); Dot(d,65,74,2,2,Edge);
                Dot(d,16,72,2,2,Leaf); Dot(d,84,72,2,2,Leaf);
                d.Pop();
                Sparkle(d,83,13,6,Lemon);
            }

            static void Keycap(DrawingContext d)
            {
                P(d,"M13 28 Q14 20 23 18 L68 11 Q78 10 82 17 L92 55 V72 Q92 78 84 80 L33 90 Q24 91 18 85 L9 74 Q7 70 8 63Z",Leaf,4);
                P(d,"M20 42 L33 59 L90 47 L92 65 Q92 69 86 71 L32 82 Q27 83 22 80 L9 65Z",Minty,3.3);
                P(d,"M13 28 Q14 20 23 18 L68 11 Q78 10 82 17 L90 39 Q93 47 86 50 L39 61 Q31 63 26 57Z","#ADFFE0",3.4);
                L(d,"M32 62 L32 80 M21 27 L45 23",Milk,3.3);
                Turn(d,-12,50,36);
                PawPrint(d,51,36,1,Leaf);
                d.Pop();
                L(d,"M68 59 L82 56",Milk,3);
                Sparkle(d,83,85,7,Lemon);
            }

            static void Headphones(DrawingContext d)
            {
                Turn(d,-8);
                L(d,"M15 55 C13 -1 87 -4 85 55",Edge,14);
                L(d,"M15 55 C13 -1 87 -4 85 55",Peach,7);
                L(d,"M21 33 Q26 24 34 21",Milk,3.1);
                Box(d,9,46,28,39,12,Red,Edge,3.6);
                Box(d,63,46,28,39,12,Red,Edge,3.6);
                Box(d,25,42,15,47,7,"#FFD1DC",Edge,3.4);
                Box(d,60,42,15,47,7,"#FFD1DC",Edge,3.4);
                L(d,"M16 56 L20 66 M18 68 L20 73 M84 56 L80 66 M82 68 L80 73","#FFCB95",3);
                Shape(d,"M7 46 L8 36 L15 41 L22 35 L25 49 L15 45Z M75 49 L78 35 L85 41 L92 36 L93 46 L85 45Z",Minty,Edge,2.5);
                L(d,"M47 67 V45 L58 40 V50",Violet,3.5);
                Dot(d,42,67,6,4.5,Violet); Dot(d,54,51,5,4.5,Violet);
                d.Pop();
            }

            static void Crystal(DrawingContext d)
            {
                P(d,"M31 73 L30 28 L49 6 L66 25 L69 76 L48 91Z",Grape);
                Shape(d,"M33 28 L48 10 L52 28 L44 78 L32 71Z","#E3D7FF");
                Shape(d,"M54 30 L65 26 L67 75 L55 84Z",Violet);
                L(d,"M31 28 L50 32 L66 25 M50 32 L49 7 M50 32 V78","#61419E",2.5);
                P(d,"M15 70 L8 43 L27 46 L47 82 L32 88Z","#A8BCFF",3.5);
                Shape(d,"M12 48 L26 55 L39 80 L26 75Z",Sky);
                L(d,"M10 45 L26 55 L28 48 M26 55 L32 86",Navy,2.7);
                P(d,"M52 76 L71 42 L91 32 L89 56 L74 83 L58 90Z","#C987E8",3.6);
                Shape(d,"M57 77 L74 49 L87 37 L79 57 L63 84Z","#FFD2FE");
                L(d,"M71 43 L79 56 L88 56 M79 56 L62 86",Violet,2.7);
                P(d,"M25 87 L36 70 L51 64 L66 88 L45 92Z",Grape,3.3);
                L(d,"M36 70 L44 88 L50 66",Violet,2.5);
                Sparkle(d,79,16,9,Lemon); Sparkle(d,41,31,6,Milk);
            }

            static void Compass(DrawingContext d)
            {
                O(d,50,16,11,11,Honey);
                Dot(d,50,16,5,5,Edge);
                O(d,50,56,38,38,Honey,4);
                O(d,50,56,32,32,"#FFF3C9",3.3);
                for(int i=0;i<12;i++)
                {
                    Turn(d,i*30,50,56);
                    L(d,i%3==0?"M50 28 V34":"M50 28 V31","#9B7848",2.5);
                    d.Pop();
                }
                Turn(d,33,50,56);
                P(d,"M50 28 L59 56 H41Z",Red,2.9);
                P(d,"M50 84 L59 56 H41Z",Minty,2.9);
                O(d,50,56,5,5,Lemon,2);
                d.Pop();
                L(d,"M26 34 Q32 26 42 24",Milk,3.1);
                Sparkle(d,85,18,7,Lemon);
            }

            static void Hourglass(DrawingContext d)
            {
                Turn(d,-10);
                P(d,"M20 17 H80 Q80 37 60 50 Q80 63 80 83 H20 Q20 63 40 50 Q20 37 20 17Z","#D6F6FE");
                Shape(d,"M30 30 H70 Q65 41 50 49 Q35 41 30 30Z",Lemon);
                Shape(d,"M24 79 Q48 55 75 79 V84 H24Z",Lemon);
                L(d,"M50 43 V64 M42 76 Q55 70 66 79",Honey,3.5);
                Box(d,15,10,70,12,5,Violet,Edge,3.6);
                Box(d,15,78,70,12,5,Violet,Edge,3.6);
                L(d,"M21 15 H46 M21 83 H32","#EBCDFF",3);
                Sparkle(d,41,38,5,Milk);
                L(d,"M28 67 L34 59 M69 28 L62 38",Milk,4.2);
                d.Pop();
                Sparkle(d,83,54,10,Lemon);
            }

            static void Dreamcatcher(DrawingContext d)
            {
                L(d,"M27 49 L21 70 M50 61 V82 M73 49 L79 70",Edge,3.4);
                O(d,50,34,28,28,Lemon,3.8);
                O(d,50,34,22,22,"#D6FBF1",2.8);
                for(int k=0;k<6;k++)
                {
                    Turn(d,60*k,50,34);
                    L(d,"M50 12 L59 34 L50 56",Leaf,2);
                    d.Pop();
                }
                O(d,50,34,7,7,Red,2.6);
                Dot(d,48,31,2,2,Milk);
                for(int i=-1;i<=1;i++)
                {
                    double x=50+i*27;
                    Place(d,x,i==0?70:58,.95,-i*23);
                    P(d,"M0 0 Q17 12 0 26 Q-16 12 0 0Z",i==0?Peach:Sky,3.1);
                    L(d,"M0 6 V20 M0 13 L5 10",i==0?Plum:Navy,2.5);
                    O(d,0,0,4.8,4.8,i==0?Lemon:Red,2.4);
                    d.Pop();
                }
                Sparkle(d,85,24,7,Honey);
            }

            static void Fox(DrawingContext d)
            {
                P(d,"M13 42 Q8 30 11 10 Q23 9 36 25 Q50 20 64 25 Q77 9 89 10 Q92 30 87 42 Q99 66 62 83 Q50 95 38 83 Q1 68 13 42Z",Milk,4);
                Shape(d,"M18 18 Q30 22 31 31 L20 40Z M82 18 Q70 22 69 31 L80 40Z M42 31 Q50 36 58 31 L50 44Z",Red);
                Shape(d,"M23 38 Q37 41 42 55 Q37 64 26 55 Q19 48 23 38 M77 38 Q63 41 58 55 Q63 64 74 55 Q81 48 77 38","#EF4F53");
                L(d,"M23 48 Q27 55 38 55 M77 48 Q73 55 62 55",Edge,4.5);
                Shape(d,"M45 65 Q50 62 55 65 L50 70Z",Edge,Edge,2);
                L(d,"M40 72 Q44 78 50 70 Q56 78 60 72",Edge,2.5);
                L(d,"M20 58 L28 65 M28 59 L36 66 M80 58 L72 65 M72 59 L64 66",Red,2.9);
                Dot(d,50,49,3,3,Lemon);
            }

            static void Crane(DrawingContext d)
            {
                P(d,"M40 58 L23 14 L59 43 L80 26 L69 71 L41 79Z","#FFAE6E",3.5);
                P(d,"M40 58 L20 27 L6 33 L23 19 L55 49Z","#FFDA90",3.4);
                P(d,"M37 57 L94 40 L68 72 L40 80Z",Red,3.7);
                P(d,"M40 79 L18 57 L79 26 L67 71Z","#FF8D6E",3.3);
                Shape(d,"M25 57 L73 32 L39 73Z","#FFE8AE");
                L(d,"M38 78 L56 58 L67 69 M56 58 L77 29","#A24952",3);
                Sparkle(d,59,18,8,Lemon);
                Sparkle(d,83,73,7,Minty);
            }

            static void Trophy(DrawingContext d)
            {
                L(d,"M31 45 Q9 51 10 23 H28 M69 45 Q91 51 90 23 H72",Edge,10);
                L(d,"M31 45 Q9 51 10 23 H28 M69 45 Q91 51 90 23 H72",Lemon,4);
                P(d,"M45 51 H55 L59 72 L70 78 H30 L41 72Z",Honey,3.3);
                P(d,"M22 14 Q22 52 50 60 Q78 52 78 14Z",Lemon,3.7);
                Shape(d,"M66 20 Q64 46 46 56 Q72 52 76 20Z",Honey);
                L(d,"M23 14 H77",Edge,8);
                L(d,"M23 14 H77","#FFE797",4);
                L(d,"M30 22 L33 33 M34 38 L37 41",Milk,3.4);
                PawPrint(d,51,36,.70,"#AE652D");
                Box(d,26,75,48,14,4,Navy,Edge,3.3);
                Box(d,40,78,20,7,2,Lemon);
                for(int i=-1;i<=1;i+=2)
                {
                    d.PushTransform(new ScaleTransform(i,1,50,50));
                    L(d,"M71 82 Q86 77 88 57",Edge,2.8);
                    P(d,"M84 74 Q70 75 72 65 Q83 64 84 74Z",Minty,2.1);
                    P(d,"M85 71 Q96 61 98 72 Q90 79 83 75Z","#9DE6A3",2.1);
                    P(d,"M88 63 Q79 60 81 52 Q91 52 88 63Z","#9DE6A3",2.1);
                    P(d,"M88 64 Q90 53 97 55 Q98 63 88 64Z",Minty,2.1);
                    d.Pop();
                }
                Sparkle(d,86,10,6,Lemon);
            }

            static void Balloon(DrawingContext d)
            {
                L(d,"M34 57 L41 78 M66 57 L59 78 M50 62 V78",Edge,3.3);
                P(d,"M40 67 C1 38 17 6 50 6 C82 6 99 38 60 67Z",Red,4);
                P(d,"M42 66 C21 33 36 7 50 7 Q66 7 65 36 Q64 51 58 66Z","#FFE987",3);
                L(d,"M50 9 V64",Honey,3.2);
                P(d,"M20 43 L31 49 L43 43 L56 49 L68 43 L80 48 L74 54 L68 51 L57 57 L43 51 L32 57 L23 51Z","#FFFDF1",2.6);
                Box(d,36,75,28,17,4,Honey,Edge,3.6);
                Box(d,34,73,32,7,3,"#FFD46B",Edge,2.5);
                L(d,"M43 84 V87 M50 84 V87 M57 84 V87","#A7573B",2);
                L(d,"M28 28 Q30 22 35 20",Milk,4.4);
                Sparkle(d,84,66,8,Sky);
            }

            static void Rocket(DrawingContext d)
            {
                Turn(d,35);
                P(d,"M41 63 Q32 83 50 94 Q68 82 59 63Z",Red,3.8);
                Shape(d,"M46 71 Q41 80 50 88 Q58 82 54 71Z",Lemon);
                P(d,"M37 38 C19 41 18 56 18 76 L38 60Z M63 38 C81 41 82 56 82 76 L62 60Z",Sky);
                P(d,"M36 67 Q18 31 50 5 Q82 31 64 67Z",Milk,4);
                P(d,"M34 24 Q40 11 50 5 Q60 11 66 24Z",Red,3);
                Shape(d,"M58 29 Q67 45 57 65 L63 65 Q71 45 65 29Z","#B7D5F5");
                O(d,50,41,11,11,Navy,3.5);Dot(d,50,41,7,7,Sky);
                L(d,"M47 40 L51 37",Milk,3.6);
                Box(d,33,61,34,9,4,Red,Edge,3);
                d.Pop();
                Sparkle(d,21,26,9,Lemon);
                Sparkle(d,78,73,6,Minty);
            }

            static void Meteor(DrawingContext d)
            {
                P(d,"M20 55 Q30 23 60 13 L56 28 L92 7 L76 47 L87 39 Q79 68 49 79Z","#FFA547",3.7);
                Shape(d,"M34 55 L52 35 L51 49 L76 25 L62 57 L74 50 L59 72Z","#FFE681");
                P(d,"M11 58 L26 41 L51 44 L63 64 L55 83 L33 92 L13 81Z",Violet,4);
                Shape(d,"M14 60 L26 44 L49 46 L39 65 L20 75Z",Grape);
                Shape(d,"M26 44 L47 46 L35 53 L17 59Z","#EBC6FF");
                Shape(d,"M43 68 L59 66 L53 80 L33 89Z","#4C417E");
                Dot(d,28,62,6,5,Violet); Dot(d,43,54,4,3,Violet); Dot(d,27,78,4,3,"#493F71");
                Sparkle(d,15,26,8,Lemon); Sparkle(d,80,78,7,Minty);
            }

            static void Ticket(DrawingContext d)
            {
                Turn(d,-20);
                P(d,"M8 23 H92 V40 Q79 47 92 55 V77 H8 V56 Q21 48 8 40Z",Grape,4);
                Shape(d,"M13 26 H66 V73 H13 V59 Q26 47 13 38Z",Navy);
                Shape(d,"M15 54 C24 59 30 25 43 30 Q55 38 65 30 V47 Q55 60 47 52 C32 45 32 72 15 68Z",Minty);
                Shape(d,"M18 56 Q28 56 39 35 Q49 30 56 42 Q60 44 66 39 V48 Q52 55 46 45 Q41 40 37 51 Q27 67 17 62Z","#D2FFAE");
                Shape(d,"M14 71 L30 62 L40 68 L54 58 L64 66 V73 H14Z",Edge);
                L(d,"M67 24 V30 M67 36 V42 M67 48 V54 M67 60 V66 M67 72 V76",Edge,2.5);
                L(d,"M76 31 H84 M76 36 H84 M76 41 H81 M76 47 H80 M76 54 H81 M76 59 H84 M76 64 H84 M76 69 H84",Milk,2.6);
                Sparkle(d,27,36,6,Milk);Sparkle(d,53,52,4,Milk);
                d.Pop();
            }

            static void Key(DrawingContext d)
            {
                Turn(d,41);
                P(d,"M42 38 H58 V68 H72 V80 H60 V90 H43Z",Honey,3.9);
                P(d,"M42 38 H55 V87 H43Z",Lemon,2.9);
                L(d,"M47 55 V81","#FFF6AE",3);
                P(d,"M27 27 Q23 15 27 6 Q36 7 42 15 Q50 13 58 15 Q65 7 73 6 Q77 15 73 27 Q83 49 50 52 Q17 49 27 27Z",Lemon,4);
                PawPrint(d,50,34,.88,"#A6632D");
                L(d,"M32 17 V23 M68 17 V23","#FFF4BD",3.8);
                Box(d,38,48,24,10,4,"#DD8A3C",Edge,2.9);
                O(d,50,53,6,6,Minty,2.7);
                Dot(d,48.5,51.5,1.6,1.6,Milk);
                d.Pop();
                Sparkle(d,21,25,8,Lemon); Sparkle(d,80,75,9,Lemon);
            }
        }
    }
}
