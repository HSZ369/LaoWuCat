using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // The theme position is shared with the matching hat, collar and particles.
        // Keep each miniature inside the 100-unit artboard. Art.Decoration caches it.
        internal static class PropDrop804
        {
            internal static readonly string[] Names = {
                "玉露茶壶", "爪印放大镜", "橘子贩卖机", "小鸭雨靴", "荷花水灯", "贝壳沙堡",
                "彩虹画架", "纸袋板栗", "薄荷地铁", "蜜桃竹篮", "篝火棉花糖", "玫瑰花铺",
                "枫林藏剑", "金鱼潜艇", "芋泥波波杯", "救援云梯车", "玉兔捧月", "霓虹唱机",
                "滑雪雪貂", "熊猫雀牌", "蓝莓魔药瓶", "银翼圣盾", "飞天琵琶", "齿轮汽炉",
                "云海竖琴", "锦绣花轿", "水晶战马", "星云天仪", "龙宫明珠", "朝阳凤鸟"
            };

            internal static void Paint(DrawingContext d, int index)
            {
                switch (index) {
                    case 0: Teapot(d); break;
                    case 1: Sleuth(d); break;
                    case 2: Vending(d); break;
                    case 3: Boots(d); break;
                    case 4: Lotus(d); break;
                    case 5: Sandcastle(d); break;
                    case 6: Easel(d); break;
                    case 7: Chestnuts(d); break;
                    case 8: Metro(d); break;
                    case 9: Peaches(d); break;
                    case 10: Bonfire(d); break;
                    case 11: Florist(d); break;
                    case 12: Blade(d); break;
                    case 13: Submarine(d); break;
                    case 14: Boba(d); break;
                    case 15: FireEngine(d); break;
                    case 16: MoonBunny(d); break;
                    case 17: Turntable(d); break;
                    case 18: Skier(d); break;
                    case 19: Mahjong(d); break;
                    case 20: Potion(d); break;
                    case 21: Shield(d); break;
                    case 22: Pipa(d); break;
                    case 23: Boiler(d); break;
                    case 24: Harp(d); break;
                    case 25: Sedan(d); break;
                    case 26: Knight(d); break;
                    case 27: Orrery(d); break;
                    case 28: Dragon(d); break;
                    case 29: Phoenix(d); break;
                }
            }

            const string Edge="#253F42", Cream="#FFF4D3", Ice="#FFFEF8",
                Pink="#FF819F", Red="#F44C61", Leaf="#42BA84", Minty="#77E9C8",
                Sky="#66CDF9", Teal="#199A9A", Cobalt="#426ED7", Night="#38345C",
                Lilac="#AE8BFC", Plum="#7851B0", Corn="#FFE872", Gold="#FFBE38",
                Tangerine="#FF8742", Rust="#BA5534", Bronze="#AF7037";

            static void S(DrawingContext d,string p,string fill,double w=3.5) { Shape(d,p,fill,Edge,w); }
            static void F(DrawingContext d,string p,string fill) { Shape(d,p,fill); }
            static void L(DrawingContext d,string p,string c=Edge,double w=3) { Shape(d,p,null,c,w); }
            static void O(DrawingContext d,double x,double y,double a,double b,string c,double w=3.5)
            { Dot(d,x,y,a,b,c,Edge,w); }
            static void R(DrawingContext d,double x,double y,double w,double h,double r,string c,double pen=3.5)
            { Box(d,x,y,w,h,r,c,Edge,pen); }
            static void Tube(DrawingContext d,string p,string c,double w=5)
            { L(d,p,Edge,w+5.6); L(d,p,c,w); }
            static void Gloss(DrawingContext d,string p,string from,string to,double width=3.5,double angle=90)
            { d.DrawGeometry(Fade(from,to,angle),Pen(Edge,width),G(p)); }
            static void Spark(DrawingContext d,double x,double y,double r,string color=Ice)
            {
                Place(d,x,y,r/10);
                F(d,"M0 -10 Q1 -1 9 0 Q1 1 0 10 Q-1 1 -9 0 Q-1 -1 0 -10Z",color);
                d.Pop();
            }
            static void Eye(DrawingContext d,double x,double y,double a=3.4)
            { Dot(d,x,y,a,a*1.18,Edge); Dot(d,x-.28*a,y-.38*a,.35*a,.35*a,Ice); }
            static void Flip(DrawingContext d,int side)
            { d.PushTransform(new ScaleTransform(side==0?1:-1,1,50,50)); }
            static void Petal(DrawingContext d,double x,double y,double r,string color)
            {
                Place(d,x,y,r/10);
                for(int i=0;i<5;i++){
                    d.PushTransform(new RotateTransform(i*72));
                    Dot(d,0,-5.2,4.3,5.3,color);
                    d.Pop();
                }
                Dot(d,0,0,3.5,3.5,Gold);
                d.Pop();
            }

            static void Teapot(DrawingContext d)
            {
                Tube(d,"M29 46 C15 0 89 -7 78 49","#E59D43",6);
                L(d,"M36 14 L40 19 M44 10 L47 16 M53 8 V15 M63 10 L60 16 M72 15 L68 20",Bronze,2.7);
                O(d,53,85,25,8,Teal);
                Gloss(d,"M33 42 Q53 30 77 42 C101 53 95 89 59 89 Q28 92 21 70 Q9 63 5 42 Q3 34 15 37 Q21 50 29 49Z","#C8F4AF","#55B987");
                F(d,"M25 65 Q32 84 62 81 Q83 79 90 62 Q87 86 58 87 Q30 89 25 65Z","#2D9F78");
                O(d,10,39,6,3,"#23756A",2.3);
                S(d,"M28 44 Q28 33 52 32 Q76 30 80 44 Q55 52 28 44Z",Minty);
                O(d,54,31,7.4,5,Gold,2.9);
                L(d,"M38 40 L46 38 M33 53 Q29 58 31 62",Ice,4);
                Petal(d,53,64,11,Ice);
                F(d,"M65 60 Q68 47 81 52 Q77 62 65 60 M63 65 Q74 61 77 74 Q66 75 63 65Z","#23756A");
                Dot(d,44,77,2.6,2.6,Ice);
            }

            static void Sleuth(DrawingContext d)
            {
                S(d,"M10 23 L32 19 41 25 67 20 Q73 19 74 26 L84 72 19 83Z",Tangerine);
                S(d,"M16 33 L64 23 74 75 26 84Z",Ice,2.8);
                L(d,"M23 40 L54 33 M24 47 L42 43","#82A4B7",3.8);
                S(d,"M7 56 Q6 50 12 49 L70 40 Q77 38 77 45 L77 77 16 89 Q11 89 11 85Z",Gold,3.1);
                L(d,"M15 55 L31 52",Cream,4);
                Tube(d,"M62 60 L87 84",Edge,10);
                Tube(d,"M72 70 L88 86",Rust,10);
                L(d,"M74 68 L88 82","#FFA675",3.4);
                O(d,56,46,30,30,Bronze);
                O(d,56,45,24,24,"#B4F0FB",3);
                F(d,"M35 46 Q42 65 64 61 L76 54 Q70 68 54 67 Q38 66 35 46Z",Sky);
                O(d,57,49,9.3,7.8,"#674A64",1.5);
                Dot(d,43,45,3.6,4,Night); Dot(d,51,36,4.2,5,Night);
                Dot(d,62,35,4,5,Night); Dot(d,70,43,3.6,4.5,Night);
                L(d,"M38 39 Q40 32 49 29",Ice,3.8);
                Spark(d,83,15,9,Gold);
            }

            static void Vending(DrawingContext d)
            {
                R(d,17,83,14,11,3,Teal); R(d,69,83,14,11,3,Teal);
                R(d,14,18,75,71,7,Tangerine);
                R(d,10,16,70,73,7,"#FFB33D");
                R(d,17,27,55,28,4,"#D3F6FE",3);
                for(int i=0;i<3;i++){
                    string c=i==1?Minty:Red;
                    Place(d,22+i*17,32,1);
                    Box(d,2,0,8,5,2,Edge);
                    R(d,0,3,12,17,3,c,2.4);
                    Dot(d,6,11,3,3,Ice);
                    d.Pop();
                }
                R(d,19,72,43,10,4,Edge,2.6);
                L(d,"M23 76 H57","#587777",3);
                L(d,"M65 62 H71",Edge,4);
                for(int k=0;k<3;k++)O(d,28+k*16,62,3.7,3.7,k==1?Pink:Ice,2);
                O(d,44,17,15,12,"#FF8721",3);
                S(d,"M44 10 Q51 1 63 5 Q58 16 44 10Z",Leaf,2.6);
                Eye(d,38,17,2); Eye(d,50,17,2);
                L(d,"M41 21 Q44 24 47 21",Edge,2.2);
                L(d,"M15 22 H23 M84 31 V55",Cream,3.2);
            }

            static void Boots(DrawingContext d)
            {
                O(d,50,84,45,10,Sky,2.7);
                L(d,"M16 87 L27 88 M77 87 L86 85",Ice,2.8);
                Place(d,2,11,.8);
                S(d,"M17 39 L58 31 64 85 7 86 Q1 66 20 65Z",Gold,4);
                R(d,5,80,62,12,5,Tangerine,4);
                S(d,"M9 30 L56 22 60 37 12 45Z",Red,4);
                L(d,"M20 50 L21 60 M12 73 L18 70",Cream,4);
                d.Pop();
                Gloss(d,"M40 29 L79 36 75 58 Q96 62 93 76 L91 85 H34Z",Corn,Gold);
                S(d,"M36 22 Q35 16 41 17 L80 22 Q86 23 85 29 L83 37 34 30Z",Red);
                R(d,31,78,64,12,5,Tangerine);
                L(d,"M44 23 L62 25 M40 42 L38 65",Cream,4);
                S(d,"M72 53 Q93 50 94 59 Q91 65 73 62 L72 59Z",Tangerine,2.7);
                Eye(d,64,50,3.6);
                Dot(d,64,59,5.5,3.5,Pink);
                S(d,"M42 59 Q57 56 59 68 Q46 73 42 59Z","#FFAC35",2.6);
                S(d,"M20 5 Q36 19 23 24 Q12 24 20 5Z",Sky,2.6);
                S(d,"M84 5 Q79 20 90 17 Q97 13 84 5Z",Sky,2.6);
            }

            static void Lotus(DrawingContext d)
            {
                O(d,50,82,45,11,"#6AE0D8",2.8);
                S(d,"M33 71 C-8 70 5 97 45 89 L48 79 56 89 C106 89 101 66 67 71Z",Leaf,2.8);
                L(d,"M17 81 L35 79 M65 79 L79 84",Minty,3);
                S(d,"M51 7 C51 19 29 22 41 38 Q53 49 61 33 Q65 23 51 7Z",Gold,3);
                F(d,"M50 22 Q39 38 51 37 Q60 32 50 22Z",Corn);
                O(d,50,48,15,11,Corn,2.7);
                for(int i=0;i<2;i++){
                    Flip(d,i);
                    Gloss(d,"M23 30 Q56 39 49 74 Q20 66 23 30Z","#FFE2EE",Pink,2.8);
                    Gloss(d,"M6 50 Q28 47 48 76 Q20 85 6 50Z","#FFBCC6",Red,3);
                    L(d,"M15 56 L21 60",Ice,3);
                    d.Pop();
                }
                Gloss(d,"M50 39 Q78 65 50 83 Q21 67 50 39Z","#FFE0EF","#FB729F",3.3);
                L(d,"M48 52 Q42 60 44 67",Ice,3.5);
                Spark(d,80,17,10,Gold); Spark(d,13,27,7,Gold);
            }

            static void Sandcastle(DrawingContext d)
            {
                L(d,"M47 38 V7",Edge,4);
                S(d,"M48 7 Q60 2 76 16 L48 23Z",Red,2.8);
                S(d,"M30 70 L35 41 32 40 32 29 H41 V34 H47 V29 H55 V34 H62 V29 H69 V41 L65 44 71 78Z","#FFC16C");
                L(d,"M39 43 H59",Bronze,3.3);
                S(d,"M44 57 V53 A6 6 0 0 1 56 53 V57Z",Bronze,2.6);
                for(int i=0;i<2;i++){
                    Flip(d,i);
                    S(d,"M11 82 L15 58 10 56 V44 H18 V50 H23 V44 H31 V50 H36 V44 H43 V56 L39 60 43 82Z","#FFDB89",3.2);
                    F(d,"M27 61 H37 L40 81 H27Z","#E69246");
                    L(d,"M17 59 H36 M24 66 V72",Bronze,3.4);
                    d.Pop();
                }
                S(d,"M14 81 Q45 65 88 79 Q102 88 86 92 H14 Q0 91 14 81Z","#FFDB89",3);
                S(d,"M38 84 V75 A12 12 0 0 1 62 75 V84Z","#956142",3);
                S(d,"M19 89 Q7 80 14 77 Q13 70 20 70 Q27 65 31 73 Q42 75 30 88Z",Pink,2.5);
                L(d,"M20 75 L24 85 M29 76 L27 85",Cream,2.7);
                Dot(d,74,84,3,3,Bronze); Dot(d,82,87,2,2,Bronze);
            }

            static void Easel(DrawingContext d)
            {
                Tube(d,"M49 9 V55 M30 61 L17 91 M64 61 L75 91","#CC884B",6);
                R(d,9,19,71,52,4,Ice);
                Box(d,15,25,59,39,2,"#ADEAFF");
                Dot(d,63,33,6,6,Corn);
                L(d,"M18 51 Q35 8 59 51",Red,4.6);
                L(d,"M21 54 Q35 15 56 54",Corn,4.3);
                L(d,"M24 57 Q35 23 53 57",Leaf,4);
                F(d,"M15 49 L30 39 49 57 57 47 74 60 V64 H15Z",Teal);
                F(d,"M23 44 L30 39 38 47 30 45 28 47Z",Ice);
                F(d,"M15 62 Q42 47 74 52 V64 H15Z","#99D965");
                R(d,4,69,80,9,4,Gold,3);
                R(d,36,14,18,10,3,Tangerine,3);
                S(d,"M62 86 L80 47 88 52 68 90 Q61 98 62 86Z",Red);
                S(d,"M82 47 Q66 40 90 20 Q102 40 89 49Z",Lilac,3);
                F(d,"M81 43 Q76 38 89 24 L86 36Z",Pink);
                S(d,"M79 43 L92 49 87 59 74 53Z",Corn,2.8);
                L(d,"M64 84 L70 71",Pink,2.7);
            }

            static void Nut(DrawingContext d,double x,double y,double scale,double angle)
            {
                Place(d,x,y,scale,angle);
                Gloss(d,"M0 -18 C3 -11 19 -9 19 6 Q19 21 0 21 Q-20 21 -19 6 C-19 -9 -3 -11 0 -18Z","#F5AE55",Rust,3.4);
                F(d,"M-16 10 Q0 5 16 10 Q14 20 0 19 Q-12 20 -16 10Z","#FFD493");
                L(d,"M-11 -3 L-6 -6",Corn,3.8);
                Eye(d,-7,3,2.6); Eye(d,7,3,2.6);
                L(d,"M-3 6 Q0 10 3 6",Edge,2);
                d.Pop();
            }

            static void Chestnuts(DrawingContext d)
            {
                S(d,"M11 42 L26 29 80 29 91 42 78 86 23 86Z","#AA6541");
                Nut(d,27,35,.86,-25); Nut(d,74,35,.86,25);
                Nut(d,50,27,1.28,0);
                S(d,"M11 42 L21 48 30 43 39 50 50 44 60 49 69 42 82 47 90 42 76 92 H24Z","#FEC271");
                F(d,"M13 45 L24 51 33 90 H25Z M81 50 L88 45 75 90 H63Z","#E28D42");
                L(d,"M23 57 L28 74",Cream,3.3);
                O(d,49,69,15.5,15.5,Red,2.6);
                F(d,"M49 57 Q50 61 55 66 L54 61 Q64 69 55 77 Q45 83 41 75 Q37 70 43 65 L43 69 Q47 65 49 57Z",Corn);
                L(d,"M10 30 Q6 27 9 21 M87 23 Q82 15 88 11","#D79A62",3.4);
            }

            static void Metro(DrawingContext d)
            {
                L(d,"M15 90 H84 M26 80 L11 95 M73 80 L89 95",Edge,5.5);
                S(d,"M33 20 L44 6 67 6 56 20Z","#A8BBD4");
                R(d,20,11,60,15,6,Teal);
                R(d,15,15,70,69,15,Minty,4);
                Box(d,17,53,66,20,7,Ice);
                R(d,22,31,56,24,6,"#45688B",3);
                F(d,"M26 50 L43 33 H53 L34 53 H26Z M56 53 L76 35 V42 L65 53Z","#8ECBDB");
                L(d,"M50 32 V53 M28 63 H36 M64 63 H72",Edge,6);
                L(d,"M28 63 H36 M64 63 H72",Corn,3.6);
                Dot(d,50,64,6.8,6.8,Red);
                L(d,"M47 64 H53",Ice,2.7);
                Box(d,33,21,34,6,3,Edge);
                L(d,"M39 24 H48 M54 24 H60",Corn,2.3);
                R(d,32,76,36,11,4,"#658B98",3);
                L(d,"M40 81 H60 M5 55 H10 M90 55 H95",Edge,3.5);
                L(d,"M5 40 H10 M90 40 H95",Teal,4);
            }

            static void Peach(DrawingContext d,double x,double y,double scale,double angle)
            {
                Place(d,x,y,scale,angle);
                Gloss(d,"M0 -14 C9 -24 24 -15 21 -2 Q17 13 0 19 Q-17 14 -21 -2 C-24 -14 -11 -24 0 -14Z","#FFDEB9","#F96E95",3.2);
                S(d,"M0 -14 Q-6 -16 -7 -30 Q8 -27 0 -14Z",Leaf,2.4);
                L(d,"M0 -12 Q8 -5 2 4","#E36671",2.8);
                L(d,"M-13 -6 Q-13 -11 -8 -11",Ice,3.4);
                d.Pop();
            }

            static void Peaches(DrawingContext d)
            {
                Tube(d,"M20 54 C17 -6 82 -6 80 54","#D78E43",7);
                L(d,"M31 25 L25 21 M70 25 L76 21",Bronze,3.5);
                Peach(d,49,39,.95,8); Peach(d,28,51,.98,-16); Peach(d,72,51,.98,18);
                S(d,"M12 57 H88 L79 85 Q78 92 69 92 H30 Q22 91 21 85Z","#FBB24A");
                L(d,"M22 70 H76 M25 81 H73",Bronze,3);
                L(d,"M30 67 L36 88 M43 67 L46 89 M57 67 L54 89 M70 67 L64 88",Cream,3.3);
                R(d,7,54,86,11,5,Gold,3.2);
                L(d,"M16 59 H36 M65 59 H77",Ice,2.8);
                S(d,"M47 61 Q30 44 32 62 L35 70 49 65 Q67 76 67 63 Q68 48 53 60Z",Red,2.8);
                O(d,50,62,5,5,Pink,2.3);
            }

            static void Bonfire(DrawingContext d)
            {
                for(int i=0;i<2;i++){
                    Flip(d,i);
                    Tube(d,"M9 57 L29 14","#E0934D",3.2);
                    Place(d,25,19,1,22);
                    R(d,-10,-10,20,22,6,Cream,3);
                    F(d,"M-8 2 Q-3 8 8 5 Q10 11 4 11 H-5 Q-8 11 -8 7Z","#F0A962");
                    L(d,"M-4 -2 L-2 -5",Ice,4);
                    d.Pop();
                    d.Pop();
                }
                S(d,"M50 9 C59 18 71 31 65 47 Q74 44 77 32 C98 58 72 85 48 80 C10 83 11 45 30 31 Q28 43 35 47 Q36 31 46 26 Q52 19 50 9Z",Red);
                F(d,"M55 29 C62 41 54 44 64 59 Q72 55 75 49 Q77 76 49 77 Q25 75 24 51 Q31 59 39 56 Q39 40 55 29Z",Tangerine);
                F(d,"M49 44 Q64 55 60 71 L37 73 Q32 61 44 53Z",Corn);
                for(int i=0;i<2;i++){
                    Flip(d,i);
                    S(d,"M13 78 L76 65 Q86 73 82 81 L23 93Z","#BD7442",3);
                    L(d,"M25 82 L71 72","#FBB35C",3.6);
                    O(d,18,85,8,9,"#FFD58E",3);
                    Dot(d,18,85,3,3,Bronze);
                    d.Pop();
                }
                Spark(d,8,23,5,Gold); Spark(d,91,38,6,Tangerine);
            }

            static void Rose(DrawingContext d,double x,double y,double size,string color)
            {
                Place(d,x,y,size/12);
                S(d,"M-12 1 Q-16 -6 -8 -8 Q-4 -15 2 -11 Q12 -12 12 -3 Q17 7 6 10 Q-2 15 -7 9 Q-14 7 -12 1Z",color,2.8);
                L(d,"M-7 6 Q-10 -2 1 -6 Q9 -6 7 1 Q6 6 1 5 Q-5 4 0 0","#BD344F",2.8);
                L(d,"M-9 -3 L-6 -6",Cream,2.8);
                d.Pop();
            }

            static void Florist(DrawingContext d)
            {
                R(d,13,28,74,63,5,Minty);
                R(d,21,36,58,43,3,Teal,2.7);
                S(d,"M6 31 L18 12 Q20 9 27 9 H76 Q81 9 84 15 L94 31Z",Pink);
                F(d,"M32 11 H43 L41 30 H24Z M57 11 H69 L76 30 H60Z",Ice);
                for(int j=0;j<5;j++){
                    Place(d,6+j*17.6,30,1);
                    S(d,"M0 0 H17.6 V4 A8.8 8.8 0 0 1 0 4Z",j%2==0?Red:Ice,2.7);
                    d.Pop();
                }
                L(d,"M31 74 L17 48 M65 76 L84 47 M49 77 L41 55","#77DF91",6);
                Rose(d,30,58,11,"#FF9BAA"); Rose(d,68,57,11,Red); Rose(d,49,51,12,Pink);
                S(d,"M15 65 H85 L77 91 H23Z",Cream,3.2);
                S(d,"M29 66 H67 L72 90 H25Z",Red,2.8);
                S(d,"M49 86 Q29 70 42 69 Q47 68 49 74 Q58 63 61 74 Q61 80 49 86Z",Ice,2.1);
                L(d,"M29 72 L28 78 M73 72 L74 78","#FFCC7E",3.4);
            }


            static void Maple(DrawingContext d,double x,double y,double scale,double angle)
            {
                Place(d,x,y,scale,angle);
                S(d,"M0 -14 L4 -4 10 -8 8 0 14 1 5 9 H-5 L-14 1 -8 0 -10 -8 -4 -4Z",Tangerine,2.5);
                L(d,"M0 2 V13",Rust,2.5); d.Pop();
            }

            static void Blade(DrawingContext d)
            {
                S(d,"M6 91 L11 77 36 61 60 66 79 64 94 91Z","#84A1B5");
                F(d,"M9 89 L14 78 35 65 28 80 49 89Z M55 69 L79 67 81 74 58 80Z","#C4D9D9");
                F(d,"M51 81 L83 74 91 89 H39Z","#527589");
                L(d,"M23 89 L41 73 52 75 64 89 M43 76 L36 85",Edge,3);
                S(d,"M46 28 L63 34 45 75 31 72Z",Ice);
                F(d,"M58 34 L46 71 H39 L54 32Z",Sky);
                S(d,"M51 27 L60 8 70 12 61 33Z",Red);
                L(d,"M59 16 L66 19 M56 23 L63 26",Cream,2.8);
                O(d,66,10,7,5.5,Gold,2.7);
                L(d,"M71 11 Q89 12 85 31 Q83 45 91 49",Red,5.5);
                S(d,"M36 20 Q49 30 56 26 Q60 32 76 36 L71 44 54 37 32 29Z",Gold,3.1);
                O(d,55,32,6.5,6.5,Red,2.6);
                Spark(d,39,43,8,Corn);
                Maple(d,19,44,.95,-21); Maple(d,80,78,.85,18); Maple(d,20,82,.65,33);
            }

            static void Submarine(DrawingContext d)
            {
                S(d,"M69 57 Q75 41 92 39 Q86 57 95 74 Q80 74 69 64Z",Tangerine);
                L(d,"M79 57 H86",Rust,2.5);
                Tube(d,"M45 37 V16 H32",Teal,7);
                R(d,24,8,12,16,4,Gold,2.8);
                R(d,35,29,23,12,3,Tangerine);
                Gloss(d,"M6 59 Q6 35 40 35 H51 Q77 37 80 60 Q78 83 43 85 Q6 84 6 59Z",Corn,Gold);
                F(d,"M9 63 Q16 78 38 77 Q66 77 77 60 Q74 83 43 83 Q14 82 9 63Z",Tangerine);
                O(d,36,59,19,19,Teal);
                O(d,36,59,14,14,"#A3F5FF",2.7);
                F(d,"M26 59 Q32 50 41 58 L47 54 46 63 41 60 Q33 67 26 59Z",Red);
                Dot(d,32,58,1.8,1.8,Edge);
                L(d,"M31 50 Q34 48 37 49 M62 44 L68 48",Ice,3);
                R(d,56,61,20,8,4,Tangerine,2.6);
                Dot(d,61,53,2.1,2.1,Edge); Dot(d,68,54,2.1,2.1,Edge);
                O(d,12,27,6,6,"#A3EFFF",2.5); O(d,72,15,4,4,Sky,2);
                Tube(d,"M67 91 V83 L61 79 V74 M67 84 L76 80 V71 M76 78 L84 76",Pink,3.4);
            }

            static void Boba(DrawingContext d)
            {
                S(d,"M22 31 H79 L73 83 Q72 93 64 93 H36 Q27 93 26 83Z",Cream);
                F(d,"M25 52 C39 32 42 61 56 53 Q68 44 75 46 L71 83 Q70 91 62 91 H36 Q29 90 28 82Z","#B592EF");
                F(d,"M26 61 Q35 57 46 64 Q64 72 74 56 L73 67 Q65 79 47 72 L27 67Z","#E7D8FF");
                L(d,"M32 41 L34 61",Ice,4.6);
                for(int j=0;j<5;j++){
                    int x=35+j*7;
                    int y=j%2==0?83:74;
                    Dot(d,x,y,5.1,5.1,Night);
                    Dot(d,x-1.6,y-2,1.6,1.4,"#D6B3FF");
                }
                S(d,"M49 28 L59 5 72 9 61 32Z",Pink,3.1);
                L(d,"M58 11 L67 19",Ice,4);
                R(d,18,24,64,13,5,"#D9CBFF");
                S(d,"M36 22 Q21 21 28 12 Q36 3 42 13 Q49 11 50 18 L49 23Z",Ice,2.8);
                L(d,"M24 29 H37",Ice,3.2);
                S(d,"M52 62 C46 57 35 48 43 43 Q50 39 52 46 Q59 37 65 44 Q70 50 52 62Z",Pink,2.7);
                Spark(d,87,51,8,Gold); Spark(d,11,65,6,Lilac);
            }

            static void Wheel(DrawingContext d,double x,double y)
            {
                O(d,x,y,11.5,11.5,"#3B5261",3.4);
                Dot(d,x,y,6,6,Ice); Dot(d,x,y,3,3,Teal);
            }

            static void FireEngine(DrawingContext d)
            {
                R(d,40,42,52,36,4,Red);
                R(d,55,49,29,22,3,"#D6EEF3",2.8);
                L(d,"M59 56 H80 M59 62 H80","#6293A2",3.3);
                S(d,"M8 57 L17 34 Q18 29 23 29 H42 Q47 29 47 34 V78 H9Z",Red);
                S(d,"M14 54 L21 36 H39 V54Z","#A7EEFF",2.9);
                F(d,"M20 52 L32 38 H37 L25 52Z",Ice);
                L(d,"M12 62 H46",Cream,4);
                R(d,5,70,90,11,4,"#A6BCC4",3.2);
                R(d,22,17,15,12,5,Gold,3);
                L(d,"M15 13 L12 9 M28 10 V5 M41 13 L44 9",Tangerine,3.9);
                Place(d,43,29,1,-19);
                R(d,0,0,50,14,3,Gold,3);
                for(int k=0;k<5;k++)Box(d,3+9*k,3,6,8,1,Edge);
                d.Pop();
                O(d,46,41,7,7,Cream,3);
                Dot(d,46,41,3,3,Teal);
                Wheel(d,25,79); Wheel(d,75,79);
                R(d,5,59,8,8,3,Gold,2.5);
            }

            static void MoonBunny(DrawingContext d)
            {
                Gloss(d,"M57 10 C12 4 0 73 47 80 Q79 87 90 50 C54 78 20 32 57 10Z",Corn,Gold);
                S(d,"M44 72 C37 59 49 49 73 53 Q87 57 82 70 L74 79 47 79Z",Ice,3);
                S(d,"M47 31 C36 5 53 0 60 25 C70 -7 89 8 74 31 C92 43 79 61 62 59 C35 60 27 42 47 31Z",Ice);
                L(d,"M50 16 L54 25 M71 25 L76 14",Pink,4);
                Eye(d,49,42,3); Eye(d,69,42,3);
                L(d,"M55 48 Q58 52 62 48",Edge,2.4);
                Dot(d,43,48,3.6,2.4,Pink); Dot(d,75,48,3.6,2.4,Pink);
                S(d,"M24 60 Q44 79 71 61 Q77 65 70 72 Q49 88 28 77Z",Gold,2.8);
                O(d,43,62,6,7,Ice,2.6); O(d,65,62,6,7,Ice,2.6);
                S(d,"M18 91 Q6 91 7 82 Q7 75 16 74 Q17 66 29 68 Q36 68 40 78 Q51 70 61 78 Q79 66 84 79 Q95 78 93 87 Q91 92 83 92Z","#B1E7FF",3.1);
                L(d,"M18 82 Q24 74 30 82 M74 84 Q79 80 84 85",Ice,3.6);
                Spark(d,16,24,8,Gold); Spark(d,89,33,6,Gold);
            }

            static void Turntable(DrawingContext d)
            {
                R(d,7,36,86,52,9,"#725495");
                R(d,7,28,86,52,8,Lilac);
                O(d,43,48,30,24,Night);
                L(d,"M22 41 Q29 30 43 31 M63 55 Q59 65 42 66","#93A5DF",3.3);
                L(d,"M27 55 Q25 48 28 44 M56 38 L60 42","#7176BF",2.5);
                O(d,43,48,11,9,Red,2.7);
                Dot(d,43,48,3.8,3.3,Corn);
                O(d,79,40,8.5,8.5,Teal,3);
                Tube(d,"M79 39 L77 58 66 64",Cream,3.4);
                S(d,"M61 60 L69 63 66 71 57 67Z",Gold,2.8);
                Dot(d,16,70,4,4,Minty,Edge,2.4);
                L(d,"M22 70 H32 M79 70 H84",Edge,3);
                L(d,"M13 82 H46",Pink,2.5);
                L(d,"M21 23 V9 L35 5 V17",Teal,4.3);
                O(d,16,22,6,4.8,Minty,2.5); O(d,31,17,5.5,4.5,Minty,2.4);
                L(d,"M73 18 V5 L82 11",Red,4.2);
                O(d,69,18,6,4.5,Pink,2.4);
                Spark(d,50,12,7,Gold);
            }


            static void Skier(DrawingContext d)
            {
                Tube(d,"M10 80 Q10 86 20 85 L76 77 M19 88 Q25 93 34 91 L88 82",Sky,4.3);
                S(d,"M62 65 C65 51 95 50 92 65 Q94 81 65 75Z",Ice);
                F(d,"M82 57 Q89 57 91 65 Q91 72 82 73 Q86 65 82 57Z",Edge);
                S(d,"M34 50 Q20 64 34 79 L59 82 Q69 77 67 65 L53 45Z",Ice);
                O(d,31,76,10,6,Teal,3); O(d,54,82,10,6,Teal,3);
                S(d,"M46 49 C63 46 69 35 87 41 L79 45 87 50 Q68 47 58 58Z",Red);
                R(d,28,49,33,11,6,Red,3);
                L(d,"M37 53 H43",Cream,2.5);
                O(d,23,22,8,9,Cream,3); O(d,62,19,8,9,Cream,3);
                O(d,43,34,28,20,Ice,3.3);
                S(d,"M16 27 Q37 20 68 24 Q74 29 65 36 L52 38 42 33 31 39 Q13 40 16 27Z",Cobalt,3);
                L(d,"M22 34 L29 27 M51 34 L59 27",Sky,4);
                Dot(d,41,42,4,2.8,Edge);
                Dot(d,29,45,4,2.4,Pink); Dot(d,54,43,4,2.4,Pink);
                Tube(d,"M18 52 L9 75 M58 64 L78 84",Gold,2.5);
                O(d,22,55,6,6,Ice,2.6); O(d,58,65,6,6,Ice,2.6);
                Spark(d,79,18,8,Sky);
            }

            static void Mahjong(DrawingContext d)
            {
                Place(d,50,8,.99,10);
                R(d,4,0,42,63,6,Leaf);
                R(d,0,0,40,57,6,Cream);
                L(d,"M9 15 H31 V32 H9Z M20 6 V45",Red,5.6);
                L(d,"M7 7 H12",Ice,4);
                d.Pop();
                Place(d,8,31,.94,-9);
                R(d,2,4,51,64,7,Teal);
                R(d,0,0,47,60,7,Ice);
                Box(d,5,6,37,48,4,"#D8F6E6");
                O(d,13,19,7,7,Edge,2); O(d,35,19,7,7,Edge,2);
                O(d,24,32,18,15,Ice,2.8);
                Dot(d,16,31,5.5,6.5,Edge); Dot(d,32,31,5.5,6.5,Edge);
                Dot(d,18,29,2,2,Ice); Dot(d,30,29,2,2,Ice);
                Dot(d,24,39,3,2.5,Edge);
                d.Pop();
                O(d,77,86,16,6,Gold,2.9);
                L(d,"M66 85 H86",Corn,3.2);
                Spark(d,24,12,9,Gold);
            }

            static void Berry(DrawingContext d,double x,double y,double r)
            {
                Place(d,x,y,r/10);
                O(d,0,0,10,10,Cobalt,2.7);
                F(d,"M0 -6 L2 -3 6 -3 3 0 4 4 0 2 -4 4 -3 0 -6 -3 -2 -3Z",Night);
                Dot(d,-5,-5,1.6,1.6,Ice);
                d.Pop();
            }

            static void Potion(DrawingContext d)
            {
                S(d,"M36 8 L64 8 60 26 H40Z","#C57944");
                L(d,"M44 13 H53","#FBD589",3);
                Gloss(d,"M33 22 H67 L62 43 C74 31 97 43 90 63 Q86 78 54 92 Q50 94 46 92 C33 86 9 76 9 57 Q12 33 37 43Z","#EDF9FF","#87DFFF");
                F(d,"M15 56 Q29 49 48 57 Q72 65 85 54 C91 71 61 84 50 88 Q13 73 15 56Z","#8352CE");
                F(d,"M22 67 Q34 73 51 74 Q69 75 82 63 Q75 77 50 88 Q30 77 22 67Z","#AF8BDD");
                L(d,"M16 53 Q27 48 49 56 Q66 63 85 53",Pink,3.9);
                R(d,32,19,36,10,5,Lilac,3);
                S(d,"M40 25 Q25 25 22 12 Q40 10 40 25Z",Minty,2.7);
                Berry(d,32,32,10); Berry(d,45,34,9);
                L(d,"M19 62 L25 68 M74 45 L79 47",Ice,3.8);
                Spark(d,58,70,10); Spark(d,42,62,5,Corn);
                Dot(d,33,73,3,3,"#85EFFC");
                Spark(d,82,18,10,Gold); Spark(d,10,32,7,Lilac);
            }

            static void Wing(DrawingContext d)
            {
                Gloss(d,"M37 38 Q19 36 6 18 Q2 37 16 46 L8 43 Q7 55 23 61 L14 61 Q15 75 35 76Z",Ice,"#91CEFA",3.2);
                L(d,"M15 35 Q20 42 31 44 M16 50 Q23 55 33 56 M23 66 L29 68","#619CD7",3);
            }

            static void Shield(DrawingContext d)
            {
                for(int i=0;i<2;i++){
                    Flip(d,i); Wing(d); d.Pop();
                }
                S(d,"M50 6 L65 20 79 24 76 55 Q72 80 50 93 Q27 80 24 55 L21 24 35 20Z",Gold,3.5);
                Gloss(d,"M50 16 Q61 28 72 30 L69 56 Q65 74 50 85 Q34 72 31 56 L28 30 Q39 28 50 16Z","#388CED",Night,2.9);
                F(d,"M50 20 L50 82 Q34 69 32 51 L31 32 Q42 29 50 20Z","#5BA8EB");
                S(d,"M50 28 L56 43 69 48 56 54 50 73 44 54 31 48 44 43Z",Corn,2.6);
                S(d,"M50 38 L57 48 50 59 43 48Z",Minty,2.4);
                Dot(d,48,46,2.3,2.3,Ice);
                L(d,"M27 29 L29 42 M55 81 L62 73",Ice,3);
                Spark(d,79,12,8,Corn); Spark(d,16,81,6,Gold);
            }

            static void Pipa(DrawingContext d)
            {
                Gloss(d,"M34 69 Q3 65 14 36 C17 27 34 21 17 10 Q49 18 30 41 Q19 56 42 54Z",Pink,Red,3.1);
                F(d,"M18 55 Q12 41 26 32 Q21 43 18 55Z",Cream);
                Gloss(d,"M60 60 Q93 49 79 31 L91 34 C104 59 62 62 78 77 L89 73 Q86 87 68 90 Q49 74 60 60Z",Minty,Teal,3.1);
                L(d,"M76 56 Q86 52 88 45",Cream,2.8);
                Place(d,44,63,1,24);
                S(d,"M-9 -53 Q0 -62 9 -53 L6 -21 C8 -11 23 -11 23 10 C24 39 -23 40 -23 10 C-23 -10 -9 -11 -6 -21Z",Tangerine);
                S(d,"M-4 -22 Q-2 -12 -16 0 C-32 35 30 36 17 0 Q5 -12 4 -22Z",Cream,2.5);
                Tube(d,"M-11 -48 H9 M-10 -38 H12",Gold,3);
                L(d,"M-3 -43 V14 M3 -43 V14",Bronze,2.4);
                L(d,"M-9 14 H9 M-5 -25 H5 M-6 -18 H6 M-8 -12 H8",Rust,3);
                O(d,0,2,7,7,Red,2.4);
                Petal(d,0,2,5.5,Ice);
                d.Pop();
                Spark(d,88,16,8,Gold); Spark(d,11,79,8,Corn);
            }

            static void Gear(DrawingContext d,double x,double y,double r)
            {
                Place(d,x,y,r/18);
                for(int i=0;i<8;i++){
                    d.PushTransform(new RotateTransform(i*45));
                    R(d,-3.7,-18,7.4,10,1,Gold,2.6);
                    d.Pop();
                }
                O(d,0,0,13,13,Gold,2.4); O(d,0,0,6,6,Rust,2.5);
                L(d,"M-9 -5 L-6 -8",Corn,3);
                d.Pop();
            }

            static void Boiler(DrawingContext d)
            {
                Tube(d,"M62 69 Q87 75 85 56 V30","#DA8753",6);
                R(d,77,24,16,10,3,Gold,3);
                S(d,"M70 22 C61 25 53 14 62 12 Q65 1 77 8 Q92 6 92 16 Q90 23 80 21Z","#DEF4FF",2.7);
                R(d,17,83,56,9,3,Rust,3);
                R(d,31,14,17,22,4,Bronze,3);
                R(d,24,10,31,10,4,Gold);
                Gloss(d,"M13 47 Q14 30 30 28 H56 Q74 30 75 47 V84 H13Z","#F8B25A",Rust,3.4);
                R(d,10,43,68,10,3,Gold,3);
                R(d,10,77,68,9,3,Gold,3);
                R(d,22,57,32,20,6,Night,3);
                F(d,"M27 74 Q21 67 34 60 L35 66 43 59 Q52 64 47 74Z",Tangerine);
                F(d,"M31 75 L39 66 44 75Z",Corn);
                O(d,43,39,15,15,Teal,3); O(d,43,39,11,11,Cream,2.3);
                L(d,"M43 41 L49 34",Red,3.4);
                Dot(d,43,41,2.7,2.7,Edge);
                L(d,"M37 35 L36 33 M43 33 V31",Edge,2.4);
                Gear(d,72,73,21);
                L(d,"M21 35 L24 33 M31 14 H40",Cream,2.7);
            }


            static void Harp(DrawingContext d)
            {
                Place(d,0,10,.93,-5); Wing(d); d.Pop();
                for(int j=0;j<5;j++) {
                    Place(d,34+7*j,0,1);
                    L(d,"M0 27 V74",j%2==0?Bronze:"#DE8A54",2.8);
                    d.Pop();
                }
                Gloss(d,"M29 15 Q37 9 44 14 C57 23 61 12 73 12 Q89 12 83 31 L77 29 C80 17 67 22 61 25 Q51 30 43 26 Q18 43 53 73 L43 82 Q1 49 29 15Z",Corn,"#EBA24A");
                R(d,64,24,12,54,4,Gold,3.2);
                R(d,60,24,20,8,3,Corn,2.7);
                L(d,"M69 37 V65 M26 35 Q22 47 29 56",Ice,3);
                S(d,"M27 79 L68 61 Q79 57 84 78 L86 84 H27Z",Gold,3.1);
                S(d,"M14 93 Q1 87 13 78 Q17 64 34 73 Q39 69 46 74 Q57 69 64 81 Q74 69 83 78 Q96 75 95 87 Q93 93 84 93Z","#CDF0FF",3.1);
                L(d,"M17 82 Q21 73 29 79 M74 83 Q82 81 84 87",Ice,3.4);
                O(d,34,22,8,8,Minty,3);
                Spark(d,34,22,6); Spark(d,90,46,8,Gold); Spark(d,56,8,5,Tangerine);
            }

            static void Sedan(DrawingContext d)
            {
                R(d,23,77,12,16,4,Bronze); R(d,65,77,12,16,4,Bronze);
                R(d,19,31,62,52,4,Red);
                R(d,28,37,44,39,2,Gold,2.8);
                R(d,35,39,30,36,2,"#843757",2.9);
                for(int i=0;i<2;i++){
                    Flip(d,i);
                    S(d,"M30 38 H50 Q48 55 34 57 Q44 62 43 77 H29Z","#FF7B66",2.8);
                    L(d,"M29 56 L39 59 M33 49 L38 43",Corn,3.5);
                    L(d,"M13 31 V49",Edge,3);
                    R(d,8,43,10,19,4,Gold,2.6);
                    L(d,"M13 50 V58",Red,2.8);
                    d.Pop();
                }
                O(d,50,11,7,7,Gold,3);
                S(d,"M7 23 C19 30 30 14 50 14 C69 14 80 30 93 23 L87 35 Q51 44 13 35Z",Red,3.4);
                L(d,"M17 31 Q50 36 83 31 M33 30 L41 20 M67 30 L59 20",Gold,3.1);
                R(d,15,74,70,11,4,Red,3);
                Tube(d,"M8 80 H92",Gold,3.8);
                L(d,"M35 6 Q42 12 33 18 M65 6 Q58 12 67 18",Red,3.5);
                Rose(d,50,34,12,"#FF9BA0");
                S(d,"M50 50 L57 58 50 66 43 58Z",Corn,2.6);
            }

            static void Knight(DrawingContext d)
            {
                // A prismatic chess knight carved out of alternating cool facets.
                S(d,"M24 74 L46 52 33 50 19 56 10 43 28 23 37 6 44 15 56 7 58 17 75 26 86 46 79 70 69 80 27 80Z",Lilac,3.7);
                F(d,"M12 43 L30 24 38 10 42 23 22 44Z","#CCFFFF");
                F(d,"M23 44 L42 23 57 19 44 36Z","#88E2FF");
                F(d,"M24 44 L44 36 36 48 19 54Z","#6CB7ED");
                F(d,"M44 36 L56 19 66 40 48 52 35 48Z",Cobalt);
                F(d,"M56 19 L73 27 82 45 65 40Z","#C5AEFF");
                F(d,"M65 40 L83 46 77 67 68 74Z",Plum);
                F(d,"M47 53 L65 40 59 66 28 73Z","#8DEAFC");
                F(d,"M48 70 L59 66 65 40 68 74Z","#7188ED");
                L(d,"M55 19 L65 40 47 53 M28 73 L59 66 65 40","#D7FEFF",2.6);
                S(d,"M28 33 L43 27 37 36Z",Night,2.2);
                Dot(d,19,43,2.8,2.8,Edge);
                R(d,24,72,51,10,3,Corn,3);
                S(d,"M22 81 H78 L85 92 H15Z","#6292ED",3.6);
                F(d,"M24 83 H45 L37 90 H19Z M69 83 H75 L80 90 H63Z","#ACE8FC");
                S(d,"M50 72 L58 81 50 90 42 81Z",Pink,2.7);
                Spark(d,75,11,8,Gold); Spark(d,20,66,7,Teal); Spark(d,54,33,6);
            }

            static void Orrery(DrawingContext d)
            {
                R(d,42,67,16,19,5,Bronze);
                S(d,"M22 91 Q28 79 40 79 H60 Q72 79 78 91Z",Gold);
                O(d,50,46,36,36,Night,3.5);
                Dot(d,50,46,32,32,Plum,Gold,3);
                F(d,"M24 51 Q21 23 51 23 Q80 23 79 51 Q58 76 24 51Z",Night);
                L(d,"M36 30 L55 10 M58 74 L68 65",Cream,2.5);
                d.PushTransform(new RotateTransform(32,50,46));
                O(d,50,46,16,39,null,5.5);
                Dot(d,50,46,16,39,null,Gold,2.5);
                d.Pop();
                d.PushTransform(new RotateTransform(-24,50,46));
                O(d,50,46,46,13,null,6.4);
                Dot(d,50,46,46,13,null,Corn,3.5);
                d.Pop();
                O(d,50,46,13,13,Tangerine,2.7);
                Dot(d,48,42,9,8,Corn); Spark(d,46,39,6);
                O(d,24,65,9,9,Sky,2.8);
                L(d,"M19 63 Q21 59 24 60",Ice,2.5);
                O(d,82,24,7,7,Red,3);
                Dot(d,80,22,2.5,2.5,Ice);
                Dot(d,50,86,3.5,3.5,Teal);
                Spark(d,12,20,8,Gold); Spark(d,86,74,8,Tangerine);
                Spark(d,64,55,4);
            }

            static void Dragon(DrawingContext d)
            {
                // Bronze antlers and a golden whisker frame the luminous pearl.
                S(d,"M38 65 C57 35 77 72 84 45 C98 53 97 80 75 87 Q31 102 23 80Z",Teal,3.5);
                S(d,"M48 71 Q75 90 89 61 Q89 88 60 89 L44 81Z",Minty,2.8);
                L(d,"M73 79 L76 85 M80 73 L84 77",Teal,3);
                Tube(d,"M31 32 L23 20 22 9 M22 21 L12 16 M57 31 L66 18 V8 M67 18 L78 12",Gold,4.5);
                S(d,"M19 43 L7 32 23 31 30 24 37 15 48 22 58 15 60 25 73 25 70 36 82 42 71 48 77 61 60 60Z",Leaf,3);
                Gloss(d,"M15 38 Q21 22 44 26 Q64 24 67 44 Q72 47 66 58 L60 68 36 68 18 55Z","#B3F9CF","#50C9AE",3.2);
                Eye(d,29,40,4); Eye(d,52,39,4);
                O(d,37,52,21,10.5,Cream,2.9);
                Dot(d,32,49,2.2,2.2,Teal); Dot(d,42,49,2.2,2.2,Teal);
                L(d,"M30 55 Q36 60 43 54",Edge,2.4);
                L(d,"M18 51 Q4 41 6 56 Q7 62 13 59 M56 48 Q84 29 91 37 Q95 45 86 46",Gold,3.6);
                O(d,46,75,19,19,"#8DE5F9",3);
                Dot(d,46,73,16,15,"#D9F5FF");
                Dot(d,48,78,11,11,"#E5C6FF");
                Spark(d,41,68,10); Spark(d,52,78,6);
                O(d,25,72,8,10,Minty,3); O(d,64,68,8,9,Minty,3);
                L(d,"M24 76 V81 M65 70 V75",Teal,2.4);
                Spark(d,88,15,8,Gold); Spark(d,13,80,6,Sky);
            }

            static void Phoenix(DrawingContext d)
            {
                O(d,50,35,29,29,Gold,3.2);
                Dot(d,50,35,24,24,Corn);
                for(int i=0;i<2;i++){
                    Flip(d,i);
                    Gloss(d,"M46 55 C35 32 19 44 7 13 Q5 37 16 43 L5 36 Q6 54 23 58 L10 57 Q18 74 35 68 L51 63Z",Gold,Red,3.1);
                    F(d,"M38 52 Q21 47 12 31 Q15 47 38 52 M31 58 Q16 56 10 46 Q14 58 31 58Z",Corn);
                    L(d,"M21 63 Q30 67 40 60","#FFAA46",2.8);
                    S(d,"M47 57 Q38 70 26 73 Q14 74 10 87 Q24 81 33 84 Q45 82 49 73Z",Red,3);
                    F(d,"M40 72 Q30 80 19 79 Q38 83 40 72Z",Gold);
                    d.Pop();
                }
                S(d,"M44 61 Q39 76 50 94 Q66 82 56 61Z",Gold,3.1);
                F(d,"M50 68 Q43 73 51 87 Q59 76 50 68Z",Teal);
                Gloss(d,"M51 72 C29 62 43 50 43 41 L36 32 Q37 25 47 25 Q62 22 60 38 Q59 44 66 52 Q68 64 51 72Z",Tangerine,Red);
                S(d,"M40 32 L29 38 42 42Z",Gold,2.3);
                S(d,"M50 24 Q50 12 39 13 Q44 19 43 25 M52 25 Q54 11 66 14 Q59 18 58 28Z",Red,2.5);
                Eye(d,47,32,3.7);
                F(d,"M46 43 Q46 58 51 67 Q63 55 60 49 Q51 54 46 43Z",Corn);
                Spark(d,23,17,8,Ice); Spark(d,77,23,8,Ice);
                Dot(d,50,59,3,4,Teal);
            }
        }
    }
}
