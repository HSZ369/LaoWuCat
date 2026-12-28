using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Store only the 100-unit drawing in the shared frozen cache. Position,
        // angle and opacity follow the pet's existing clock and pause with it.
        internal static class EffectDrop804
        {
            internal static readonly string[] Names="茶芽清露 追踪爪印 橙花气泡 小伞飘飘 荷塘蜻蜓 旋转海星 斑斓墨点 开口甜栗 车票纷飞 桃瓣翩翩 松果漫落 蔷薇花雨 枫刃回旋 珊瑚小丑鱼 芋圆弹跳 水花喷泉 月下流灯 黑胶律动 冰川雪钻 竹叶幺鸡 魔法蒸雾 银翼流光 飞天莲纹 发条齿轮 天使光羽 同心窗花 水晶棋子 璀璨星云 龙鳞潮汐 流火凤羽".Split(' ');
            enum Motion { Flutter, Step, Rise, Hover, Spin, Pop, Bounce, Sweep, Fountain, Wing, Glow, Gear }
            static readonly Motion[] Paths={
                Motion.Flutter,Motion.Step,Motion.Rise,Motion.Flutter,Motion.Hover,Motion.Spin,
                Motion.Pop,Motion.Bounce,Motion.Flutter,Motion.Flutter,Motion.Spin,Motion.Flutter,
                Motion.Sweep,Motion.Hover,Motion.Bounce,Motion.Fountain,Motion.Rise,Motion.Spin,
                Motion.Glow,Motion.Wing,Motion.Rise,Motion.Wing,Motion.Glow,Motion.Gear,
                Motion.Wing,Motion.Flutter,Motion.Step,Motion.Spin,Motion.Sweep,Motion.Fountain
            };
            static readonly double[] Height={62,38,19,58,30};
            internal static void Animate(DrawingContext d,Item item,double phase)
            {
                int n=item.Theme;
                if(n>=Season833.SetStart){EffectDrop833.Animate(d,item,phase);return;}
                Motion motion=Paths[n];
                for(int i=0;i<5;i++){
                    double sign=i%2==0?-1:1;
                    double t=(phase/(2*Math.PI)+i*.2+.13)%1;
                    double a=2*Math.PI*t, pulse=Math.Sin(Math.PI*t),wave=Math.Sin(a);
                    double x=50+sign*(33+3*wave),y=Height[i],z=9.2+1.5*Math.Cos(2*a),turn=13*wave;
                    double alpha=.87;
                    switch(motion){
                        case Motion.Flutter:
                            y=10+64*t; x+=6*Math.Sin(2*a+n);turn=sign*(25*Math.Cos(a)+13);alpha*=pulse;
                            break;
                        case Motion.Step:
                            y=16+(i*37%58);turn=sign*21;z=7+6*pulse;
                            alpha*=Math.Max(0,Math.Min(1,Math.Sin(a)*1.8+.28));
                            break;
                        case Motion.Rise:
                            x+=3*Math.Cos(2*a);y=77-67*t;z=8+6*pulse;alpha*=pulse;
                            break;
                        case Motion.Hover:
                            x-=sign*(3-6*Math.Cos(a));y+=8*Math.Cos(2*a+i);turn=18*wave;z=12.3+wave;
                            break;
                        case Motion.Spin:
                            y+=6*Math.Cos(a);x+=3*Math.Cos(a);turn=360*t*sign;
                            break;
                        case Motion.Pop:
                            x=50+sign*(21+17*t); y-=10*pulse;turn=sign*(58*t-21);z=6+9*pulse;alpha*=pulse;
                            break;
                        case Motion.Bounce:
                            y+=11-22*Math.Abs(Math.Sin(a));turn=20*wave;z=10+2*Math.Cos(2*a);
                            break;
                        case Motion.Sweep:
                            x=50+sign*(24+13*wave);y=48+30*Math.Cos(a);turn=sign*(360*t-80);
                            break;
                        case Motion.Fountain:
                            x=50+sign*(23+16*t);y=76-60*4*t*(1-t);turn=sign*(130*t-18);z=10+3*pulse;alpha*=pulse;
                            break;
                        case Motion.Wing:
                            x+=4*Math.Sin(2*a);y+=6*Math.Cos(a);turn=sign*(26*Math.Sin(a*3)+10);z=11+1.5*wave;
                            break;
                        case Motion.Glow:
                            z=9+4*Math.Sin(2*a);alpha=.68+.3*Math.Sin(2*a);y+=6*wave;
                            break;
                        case Motion.Gear:
                            turn=sign*360*t;y+=3*wave;z=i%2==0?12:9.5;
                            break;
                    }
                    if(alpha<.025)continue;
                    x=Math.Max(10,Math.Min(90,x));
                    y=Math.Max(10,Math.Min(87,y));
                    // Make the two sides face inward, keeping the face clear.
                    d.PushOpacity(alpha);
                    bool flip=sign>0&&(motion==Motion.Wing||motion==Motion.Hover);
                    if(flip)d.PushTransform(new ScaleTransform(-1,1,x,y));
                    Wear(d,item,x,y,z,turn);
                    if(flip)d.Pop();
                    d.Pop();
                }
            }

            const string Bark="#623D37",Lake="#1F6064",Plum="#583E75",Sun="#FFCB43",Light="#FFFAEA";
            static void Inlay(DrawingContext d,string path,string a,string b,string ink=Bark,double weight=4.2)
            {
                d.DrawGeometry(Fade(a,b,74),Pen(ink,weight),G(path));
            }
            static void Ray(DrawingContext d,string line,string ink,double width=5){
                Shape(d,line,null,ink,width);
            }
            static void Shine4(DrawingContext d,double x,double y,double r,string color){
                d.PushTransform(new TranslateTransform(x,y));
                d.PushTransform(new ScaleTransform(r/20,r/20));
                Shape(d,"M0 -20 Q2 -3 18 0 Q2 3 0 20 Q-3 3 -18 0 Q-3 -3 0 -20Z",color);
                d.Pop();d.Pop();
            }
            static void Turn(DrawingContext d,double angle){d.PushTransform(new RotateTransform(angle,50,50));}
            internal static void Paint(DrawingContext d,int index)
            {
                switch(index){
                case 0: // fresh tea leaf, jade ribs and dew
                    Inlay(d,"M20 78 Q5 35 44 24 Q67 18 83 7 Q95 80 20 78Z","#D5F76A","#43B06D",Lake);
                    Ray(d,"M11 90 Q28 60 70 31 M45 51 L42 36 M34 63 L55 62",Lake,4);
                    Dot(d,74,71,13,14,"#76E1DB",Lake,3.5);Dot(d,70,66,4,4,White);
                    break;
                case 1: // magnifying glass around a clue
                    Ray(d,"M59 62 L84 87",Bark,18); Ray(d,"M59 62 L84 87","#C37A42",9);
                    Dot(d,40,39,33,33,"#C1EAF7",Bark,5);
                    Shape(d,"M22 50 Q29 31 38 36 Q49 35 56 49 Q56 60 40 56 Q20 63 22 50Z",Bark);
                    Dot(d,22,32,5,7,Bark);Dot(d,35,24,5.5,7,Bark);Dot(d,49,26,5,7,Bark);Dot(d,59,37,5,6,Bark);
                    Ray(d,"M16 21 Q20 14 31 12",White,4);break;
                case 2: // floating orange wedge and fizz
                    Turn(d,-22);
                    Inlay(d,"M9 42 H91 A41 41 0 0 1 9 42Z","#FFDF50","#FF8A26","#BB501D");
                    Ray(d,"M15 47 H85 A35 33 0 0 1 15 47 M50 48 V77 M50 48 L27 68 M50 48 L73 68",Light,4.6);
                    d.Pop();
                    Dot(d,31,25,10,10,"#A3EFFF",Lake,3); Dot(d,27,21,3,3,White);
                    Dot(d,55,13,6,6,"#FFDC58",Bark,2.8);break;
                case 3: // umbrella with scalloped edge
                    Ray(d,"M51 10 V81 Q50 99 35 87",Plum,7);
                    Inlay(d,"M5 58 C8 4 90 2 95 58 Q80 47 66 59 Q50 48 34 59 Q21 46 5 58Z","#FFC86D","#FB5872",Plum);
                    Inlay(d,"M33 57 Q33 28 51 17 Q67 30 67 57 Q50 47 33 57Z","#FFFBD3","#FFCC65",Plum,3.1);
                    Shape(d,"M17 64 Q1 84 18 84 Q30 83 17 64 M80 62 Q65 85 80 84 Q94 84 80 62","#48B3ED");break;
                case 4: // dragonfly, four separate wings
                    Inlay(d,"M45 48 C-25 62 9 -9 45 48 M48 47 C50 -9 105 5 48 47Z","#FAFEE2","#75E6CF",Lake,3.8);
                    Inlay(d,"M45 54 C-11 98 0 37 45 54 M48 52 C74 22 120 61 48 52Z","#DAFCFF","#67CED9",Lake,3.6);
                    Ray(d,"M40 37 L65 86",Lake,12);Ray(d,"M40 37 L65 86","#FF735B",6);
                    Dot(d,37,30,10,10,Sun,Lake,4);Dot(d,34,27,3,3,White);break;
                case 5:
                    Inlay(d,"M48 7 Q55 -1 63 32 L87 29 Q103 30 73 55 Q91 92 76 86 L50 69 Q12 100 21 76 L30 53 Q-4 30 11 29 L39 33Z","#FFB780","#FF516E","#953D47");
                    Ray(d,"M51 19 L51 26 M25 38 L33 42 M74 39 L68 43 M31 73 L36 65 M73 75 L67 66",Light,4.4);
                    Dot(d,42,48,3.5,4,Bark);Dot(d,60,48,3.5,4,Bark);
                    Ray(d,"M47 55 Q51 60 55 55",Bark,3);break;
                case 6:
                    Inlay(d,"M35 26 Q9 35 32 43 Q-16 57 26 64 C4 99 39 90 43 75 Q63 109 65 72 C105 91 91 60 76 58 Q113 31 68 41 C87 -10 45 16 48 33Z","#FCCE3F","#FF7345",Bark,3.5);
                    Shape(d,"M27 60 Q18 37 49 41 Q78 45 66 64 Q53 87 27 60Z","#FF508B");
                    Dot(d,13,21,9,9,"#74DDD4",Lake,3);Dot(d,85,15,7,7,"#A27AE2",Plum,3);Shine4(d,44,48,11,Light);break;
                case 7:
                    Inlay(d,"M47 9 Q53 7 55 13 C64 32 91 26 89 60 Q91 89 53 89 Q11 91 11 61 Q9 39 29 29Z","#F0954F","#973333",Bark);
                    Inlay(d,"M12 65 Q47 54 89 65 Q90 89 49 89 Q17 88 12 65Z","#FFD776","#F7AD54",Bark,3.5);
                    Ray(d,"M48 17 L42 38 L52 48 L45 61",Sun,6);Ray(d,"M24 51 Q25 44 31 41",Light,5);
                    Ray(d,"M22 12 L27 20 M76 12 L71 20",Bark,4.5);break;
                case 8:
                    Turn(d,-28);
                    Inlay(d,"M9 25 H91 V43 C79 43 79 58 91 58 V75 H9 V58 C21 58 21 43 9 43Z","#A6F3E1","#52CACA",Lake);
                    Ray(d,"M66 28 V37 M66 45 V54 M66 62 V72",Lake,4);
                    Box(d,26,32,28,28,7,Light,Lake,3);Box(d,30,36,20,11,2,"#5CBBEB");Ray(d,"M33 59 L28 66 M47 59 L52 66",Lake,4);d.Pop();break;
                case 9:
                    Inlay(d,"M23 78 Q-1 21 51 20 L55 38 L71 18 Q104 73 23 78Z","#FFE4EB","#FF7097","#AF456B");
                    Ray(d,"M30 73 Q57 58 63 42","#CF4F77",4);Ray(d,"M19 85 L12 93","#7A9843",6);
                    Dot(d,17,22,7,7,"#FD8EA5");Shine4(d,81,80,15,"#FFAC39");break;
                case 10:
                    Turn(d,22);
                    Inlay(d,"M47 22 Q73 9 79 39 Q89 66 52 92 Q13 70 22 36 Q27 23 47 22Z","#E99A49","#A55532",Bark);
                    Ray(d,"M23 39 Q36 52 50 40 Q63 50 78 36 M24 56 Q37 68 51 56 Q64 67 77 55 M33 72 Q50 86 68 70",Bark,4);
                    Shape(d,"M47 26 Q18 32 11 12 Q45 4 47 26 Q56 4 87 9 Q74 32 47 26Z","#70CA72",Lake,3.5);
                    d.Pop();break;
                case 11:
                    Shape(d,"M48 70 Q21 58 7 68 Q20 97 51 84 Q75 100 94 65 Q64 58 48 70Z","#69C28F",Lake,4);
                    Inlay(d,"M13 42 Q2 14 35 19 Q54 -4 70 20 Q101 19 87 47 C81 93 19 92 13 42Z","#FF9EA8","#D92D60","#942A57");
                    Ray(d,"M15 37 C38 34 34 64 65 47 Q83 30 59 24 C41 17 28 37 51 40 Q59 41 56 32 M41 73 Q58 54 83 45","#FFF0BD",4.2);break;
                case 12: // leaf carried in a sword arc
                    Inlay(d,"M9 80 Q64 64 86 9 Q81 73 9 80Z","#FFF0B9","#F24325","#9C3620",3);
                    Inlay(d,"M42 8 L45 24 64 20 52 36 56 46 41 43 33 62 28 44 10 42 24 30 21 14 35 24Z","#FFB92C","#EB451F","#9C3620",3);
                    Shine4(d,76,76,18,Sun);break;
                case 13:
                    Inlay(d,"M64 27 Q99 4 89 50 Q99 94 64 69Z","#FFB542","#FF5935",Lake,4);
                    Inlay(d,"M11 51 Q-1 25 45 20 Q68 16 80 44 Q75 79 47 78 Q19 76 11 51Z","#FFCA52","#FF642F",Lake,4.5);
                    Shape(d,"M32 24 Q50 53 31 73 L44 77 Q63 54 46 20Z M61 23 L70 29 Q78 55 59 74 L49 77 Q70 49 61 23",Light);
                    Dot(d,25,44,6,7,Bark);Dot(d,23,42,2,2,White);
                    Ray(d,"M14 59 Q24 62 25 57",Bark,3.2);break;
                case 14:
                    Dot(d,67,36,25,24,"#BE94F3",Plum,4.5);
                    Dot(d,59,27,5,5,White);Dot(d,58,72,17,17,"#6A354A",Plum,4);
                    Inlay(d,"M8 49 C7 31 20 20 35 28 C49 32 55 55 48 66 Q41 81 19 73 Q6 68 8 49Z","#FFE8A7","#FFAD5C",Plum,4);
                    Ray(d,"M17 46 Q19 35 30 35",White,5);Shine4(d,82,72,12,Sun);break;
                case 15:
                    Inlay(d,"M47 89 C53 50 28 33 4 36 Q38 12 54 54 C50 25 79 16 95 34 Q64 30 62 75 Q86 53 94 70 Q67 71 64 91Z","#B4F4FF","#3B9EF4",Lake,3.6);
                    Dot(d,17,57,9,8,"#66C6FF",Lake,4);Dot(d,43,12,7,7,Aqua,Lake,3);Dot(d,86,50,5,5,"#7ADFEE");Ray(d,"M49 54 L55 78",Light,5);break;
                case 16:
                    Box(d,42,4,16,91,7,Sun,"#AD5123",3.5);
                    Inlay(d,"M32 19 Q50 8 68 19 C102 34 83 77 56 78 H44 C17 78 -1 39 32 19Z","#FFF299","#FF6D46","#993A43");
                    Ray(d,"M39 20 C23 40 27 67 40 76 M60 20 Q80 49 60 75","#D34A3A",3.2);
                    Box(d,30,12,40,10,5,"#DF4F35",Bark,3);Box(d,30,72,40,10,5,"#F38335",Bark,3);
                    Shine4(d,50,46,17,Light);break;
                case 17:
                    Dot(d,50,50,40,40,"#413461","#2E204B",5);
                    Ray(d,"M20 52 A30 30 0 0 1 48 20 M52 80 A30 30 0 0 0 80 51","#6FD9E8",5);
                    Ray(d,"M29 50 Q31 32 46 29 M52 71 Q69 68 71 51","#CC95F9",3);
                    Dot(d,50,50,15,15,"#FF6987",Light,3);Dot(d,50,50,4,4,Plum);
                    Shine4(d,82,18,15,Sun);break;
                case 18:
                    Inlay(d,"M50 4 L82 40 50 94 18 40Z","#E1FDFF","#4C9BFF","#23679C");
                    Shape(d,"M20 40 H81 L50 48Z M50 5 V46 L30 40Z M50 94 L49 48 69 43Z",White);
                    Shine4(d,13,70,11,"#32B8EC");Shine4(d,78,20,14,"#76DCFF");break;
                case 19: // bamboo sparrow on a mahjong tile
                    Turn(d,12);
                    Box(d,19,10,62,82,10,"#30C39D",Lake,4);Box(d,19,7,62,76,10,Light,Lake,4);
                    Inlay(d,"M33 69 Q39 58 36 40 C26 12 65 15 63 34 L71 39 61 42 Q62 62 33 69Z","#AFD448","#2BAF81",Lake,3);
                    Shape(d,"M36 49 Q44 41 56 42 L42 58Z",Lake);Dot(d,52,29,3,3,Ink);
                    Ray(d,"M53 60 L60 68 M46 70 H66","#E83B3E",4);d.Pop();break;
                case 20:
                    Inlay(d,"M45 86 C0 75 8 36 33 40 C11 16 46 1 57 25 C65 0 92 27 76 39 C105 56 74 83 61 72 L45 86Z","#CCA9FF","#805AF0",Plum);
                    Ray(d,"M31 61 C23 48 59 35 58 55 C55 68 42 59 47 54 M67 39 L73 29",Light,5);
                    Dot(d,80,84,7,7,Aqua,Plum,3);Shine4(d,13,23,12,"#E4A03F");break;
                case 21:
                    Inlay(d,"M5 16 Q24 30 53 20 Q81 15 94 48 L77 82 C57 93 34 71 31 66 L42 62 Q13 52 15 41 L28 43 Q8 35 5 16Z","#FAFFFF","#83B0E1","#2B558E");
                    Ray(d,"M23 42 L56 50 M40 63 L56 65","#5C89CB",4);
                    Inlay(d,"M73 29 L93 41 L76 77 54 57Z","#FFF9B4","#FFB228","#93603B",3.4);
                    Shape(d,"M74 39 L82 45 75 63 65 54Z","#317BC2");break;
                case 22:
                    for(int i=0;i<8;i++){
                        Turn(d,45*i);
                        Inlay(d,"M50 45 Q22 31 50 5 Q76 29 50 45Z",i%2==0?"#FFF195":"#91E5C7",i%2==0?"#E57035":"#139480","#85492B",3.2);d.Pop();
                    }
                    Dot(d,50,50,18,18,"#EB5043","#873929",4);Shine4(d,50,50,14,Sun);break;
                case 23:
                    for(int i=0;i<8;i++){
                        Turn(d,i*45);Box(d,41,5,18,25,3,"#EB9945",Bark,4);d.Pop();
                    }
                    Dot(d,50,50,34,34,"#FAC555",Bark,4);Dot(d,50,50,18,18,"#B26129",Bark,3.5);
                    Dot(d,50,50,10,10,Light,Bark,3);Ray(d,"M29 41 Q33 28 46 27",Light,5);break;
                case 24:
                    Inlay(d,"M18 24 Q24 43 55 41 Q87 40 85 68 Q82 79 60 84 Q35 90 29 72 L42 68 Q8 64 12 47 L26 50 Q13 42 18 24Z","#FFFEFC","#FFE296","#B97834");
                    Ray(d,"M18 50 Q38 64 60 59 M34 71 L56 70","#DC9951",3.5);
                    Turn(d,12);Dot(d,53,19,31,10,"#22FFE38D","#C08939",9);Dot(d,53,19,31,10,null,"#FFEC64",5);d.Pop();
                    Shine4(d,83,37,12,Light);break;
                case 25:
                    // Interlocking red paper knots and hanging golden tassels.
                    Inlay(d,"M50 7 L90 47 50 86 10 47Z","#FF6868","#D91643","#8D1F32");
                    Ray(d,"M23 46 L50 18 77 46 50 73Z",Sun,3.5);
                    Ray(d,"M36 34 L36 58 64 34 64 58Z M50 29 V63",Light,4.2);
                    Dot(d,50,46,5,5,Sun);Ray(d,"M43 83 L40 92 M50 87 V95 M57 83 L60 92","#EB8921",4.8);break;
                case 26:
                    Inlay(d,"M28 78 Q43 63 39 48 H61 Q57 63 72 78Z","#FCFAFF","#A17BE8",Plum);
                    Inlay(d,"M28 43 H72 L77 51 69 56 H31 L23 51Z M26 75 H74 Q83 75 83 89 H17 Q17 75 26 75Z","#D8FFF8","#8693F6",Plum);
                    Dot(d,50,27,20,20,"#ACB4FF",Plum,4);Shine4(d,44,22,12,White);Shine4(d,82,18,11,"#C978EF");break;
                case 27:
                    Dot(d,50,50,41,41,"#4F62B7FD");
                    Inlay(d,"M12 64 C-7 30 44 6 61 14 Q16 28 31 57 Q62 94 92 35 C112 64 58 99 26 80 Q74 90 71 44 Q43 1 12 64Z","#66ECFC","#C17BFF","#6146B1",3.8);
                    Dot(d,51,49,17,17,"#D6C0FF","#7754DD",3.2);
                    Shine4(d,51,49,23,Light);Shine4(d,85,11,10,Sun);Shine4(d,16,85,10,Aqua);break;
                case 28:
                    Inlay(d,"M5 32 Q40 -13 87 22 Q88 76 21 90 Q50 77 40 53 Q29 38 5 32Z","#92F6ED","#1686BA","#174F74");
                    Ray(d,"M22 27 Q45 16 64 37 Q84 47 57 68 M43 18 Q65 12 77 26",Light,4.4);
                    Inlay(d,"M4 44 Q34 41 33 77 Q5 77 4 44Z","#FFE679","#F29021","#A66129",3.3);
                    Dot(d,82,72,10,10,Light,"#CB9330",3.6);Shine4(d,74,61,11,White);break;
                case 29:
                    Inlay(d,"M16 85 C38 74 13 46 40 28 L41 45 Q63 11 87 6 Q71 23 80 48 L92 39 Q87 82 49 82 Q32 92 16 85Z","#FFE460","#FF3725","#9F3022");
                    Inlay(d,"M9 92 L55 40 C41 20 92 10 75 50 Q67 69 46 55Z","#FFFEBD","#FFAA14","#BF4922",3.4);
                    Dot(d,63,41,10,13,"#D92D28");Dot(d,65,38,4,6,"#FFFFBF");
                    Shine4(d,21,24,16,"#FFA316");Shine4(d,83,79,11,"#FFDA4F");break;
                default: throw new ArgumentOutOfRangeException("index");
                }
            }
        }
    }
}
