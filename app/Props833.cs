using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // 100-unit artboard. The desktop's oval shadow meets the toy at y = 93.
        // Art.Decoration freezes the result, so only the first draw builds paths.
        internal sealed class PropDrop833
        {
            const string Edge="#253F42", W="#FFFEF7", Cream="#FFF1D1", Gold="#FFB832", Lemon="#FFE96C",
                Orange="#FF853D", Red="#F14D5E", Pink="#FF89A2", Leaf="#4FBF78", Mint="#77E9C8",
                Sky="#64CDF5", Blue="#4172C6", Navy="#303E66", Violet="#8B64CE", Lilac="#CA9EFA",
                Wood="#DA8A47", Brown="#86422E";

            // Main, accent and tint, in the same order as the outfit themes.
            static readonly string[,] Palette={
                {"#F9B733","#AF5025","#FFF0BC"}, // 0 蜂蜜松饼塔
                {"#F3B15E","#AD5131","#FFE1BE"}, // 1 三鲜竹笼
                {"#FA5368","#228168","#D3F5DD"}, // 2 刨冰西瓜船
                {"#FFC836","#479658","#FFF0AE"}, // 3 蜂蜜柚子罐
                {"#5BE2BB","#603B36","#C9F6E6"}, // 4 薄荷高脚杯
                {"#FD6783","#A73747","#FFD9E6"}, // 5 树莓切角糕
                {"#FFB039","#DE4D36","#FFE6CA"}, // 6 豚骨面大碗
                {"#CB794B","#653847","#F9DDC5"}, // 7 手摇磨豆机
                {"#F95299","#5C9F43","#FCD7EB"}, // 8 粉心水果盏
                {"#FC92C8","#9264D2","#FFDBF1"}, // 9 糖果城堡
                {"#F65450","#338B57","#D7F2DC"}, // 10 迷你红喷壶
                {"#FFD245","#448652","#FEF0BB"}, // 11 雏菊铁皮桶
                {"#C68C4F","#84402D","#F4DEC5"}, // 12 松鼠树洞
                {"#8CC961","#334640","#DBEDCD"}, // 13 团子抱竹
                {"#FFBA23","#B66724","#FFECBA"}, // 14 秋日标本册
                {"#65CB85","#196E65","#D5F8DD"}, // 15 蕨叶生态瓶
                {"#F67E3B","#893D37","#FFE2C8"}, // 16 赤狐邮筒
                {"#F99C6F","#637DAD","#FCE0D4"}, // 17 背花蜗牛
                {"#CC8C4D","#557043","#E7EBC9"}, // 18 白斑小鹿
                {"#F05645","#35556E","#FCE3DB"}, // 19 松石丹顶鹤
                {"#60BEE9","#2D609B","#D7F0FF"}, // 20 玻璃信瓶
                {"#F3634E","#3975A3","#D7EBFF"}, // 21 礁石灯塔
                {"#FF8950","#B13448","#FFE4D6"}, // 22 寄居蟹螺屋
                {"#B77D5E","#337C92","#DBF3F2"}, // 23 海獭抱贝
                {"#AF89ED","#347CCD","#E8DEFF"}, // 24 夜光水母灯
                {"#57C0EB","#233D65","#D4F1FE"}, // 25 浮冰企鹅
                {"#FF806E","#388FAB","#FFE1DA"}, // 26 海底珊瑚缸
                {"#4584DC","#273784","#DCE6FF"}, // 27 深蓝鲸船
                {"#E79ADA","#7667B9","#F5E2FF"}, // 28 盛珠海蚌
                {"#AF62DD","#443D9A","#EAD5FF"}, // 29 章鱼藏宝箱
                {"#44B89A","#29605F","#CDEFE7"}, // 30 复古投信箱
                {"#FF9F59","#A4474D","#FFE8CE"}, // 31 机械闹钟
                {"#669AE6","#50468F","#DBE9FF"}, // 32 猫爪书架
                {"#FF88A1","#4364A0","#FFE0E7"}, // 33 粉彩拍立得
                {"#835CEE","#31346D","#E4DAFF"}, // 34 双人街机
                {"#ED595E","#344976","#FFDDDC"}, // 35 手套与球棒
                {"#D08A44","#7A344D","#FADBC5"}, // 36 焦糖小提琴
                {"#37B7AA","#344866","#D9F1EC"}, // 37 蒸汽火车头
                {"#35D9DA","#8240A1","#DAF3FF"}, // 38 薄荷小摩托
                {"#F65571","#753A91","#FFDFE5"}, // 39 发条小木马
                {"#56C9C0","#B64856","#D6F2EA"}, // 40 云纹风筝轮
                {"#79B843","#377344","#DDF2CD"}, // 41 竹篮咸蛋粽
                {"#F4AC2B","#75813B","#FFEFC5"}, // 42 金桂小陶瓮
                {"#EA6657","#723D45","#FFE3D9"}, // 43 红砖壁炉
                {"#F1483F","#AE282E","#FFE3C5"}, // 44 花窗宫灯
                {"#56BCAB","#2D737B","#D7F3EF"}, // 45 青瓷功夫茶
                {"#8CAEB0","#2E4359","#DBE6E4"}, // 46 毛笔小砚台
                {"#EB6648","#30699C","#F8E7CF"}, // 47 三色鲤鱼旗
                {"#F8C553","#6963BD","#F6E5C9"}, // 48 月兔药杵
                {"#E2B343","#1D887C","#FFF0C1"}, // 49 踏云小麒麟
                {"#FF855E","#447DC1","#FFE4CF"}, // 50 云海热气球
                {"#F05D6D","#2766BF","#DCE4FF"}, // 51 悬浮磁铁仪
                {"#8397E8","#384984","#DDE6FF"}, // 52 轨道小卫星
                {"#EC644F","#53749D","#DAF0FF"}, // 53 双翼小飞机
                {"#56BFEF","#3A418A","#D9E5FF"}, // 54 环月飞船
                {"#FF6935","#97264F","#FFDBBA"}, // 55 岩浆小火山
                {"#8FE3FF","#3E76CA","#D9F6FF"}, // 56 冰雪王座
                {"#AC78FF","#5335B5","#EBDAFF"}, // 57 引雷水晶球
                {"#44E2D9","#354E83","#C8F7F4"}, // 58 零号机器人
                {"#AE87FF","#51369D","#EAE2FF"}, // 59 星环时空门
            };
            readonly DrawingContext d;
            readonly string P,Q,T;
            PropDrop833(DrawingContext context,int i)
            {
                d=context;P=Palette[i,0];Q=Palette[i,1];T=Palette[i,2];
            }
            internal static void Paint(DrawingContext d,int i)
            {
                if(i<0||i>=Palette.GetLength(0))return;
                var toy=new PropDrop833(d,i);
                switch(i){
                    case 0: toy.Pancakes();break;
                    case 1: toy.Steamer();break;
                    case 2: toy.Melon();break;
                    case 3: toy.Yuzu();break;
                    case 4: toy.Sundae();break;
                    case 5: toy.Shortcake();break;
                    case 6: toy.Ramen();break;
                    case 7: toy.Grinder();break;
                    case 8: toy.Pitaya();break;
                    case 9: toy.CandyCastle();break;
                    case 10: toy.WateringCan();break;
                    case 11: toy.Daisies();break;
                    case 12: toy.Squirrel();break;
                    case 13: toy.Panda();break;
                    case 14: toy.Ginkgo();break;
                    case 15: toy.Fern();break;
                    case 16: toy.FoxPost();break;
                    case 17: toy.Snail();break;
                    case 18: toy.Fawn();break;
                    case 19: toy.Crane();break;
                    case 20: toy.Message();break;
                    case 21: toy.Lighthouse();break;
                    case 22: toy.Hermit();break;
                    case 23: toy.Otter();break;
                    case 24: toy.Jellyfish();break;
                    case 25: toy.Penguin();break;
                    case 26: toy.Reef();break;
                    case 27: toy.Whale();break;
                    case 28: toy.Pearl();break;
                    case 29: toy.Kraken();break;
                    case 30: toy.Mailbox();break;
                    case 31: toy.Clock();break;
                    case 32: toy.Books();break;
                    case 33: toy.Camera();break;
                    case 34: toy.Arcade();break;
                    case 35: toy.Baseball();break;
                    case 36: toy.Violin();break;
                    case 37: toy.Train();break;
                    case 38: toy.Bike();break;
                    case 39: toy.Carousel();break;
                    case 40: toy.Reel();break;
                    case 41: toy.Dumplings();break;
                    case 42: toy.Osmanthus();break;
                    case 43: toy.Hearth();break;
                    case 44: toy.Lantern();break;
                    case 45: toy.Tea();break;
                    case 46: toy.Inkstone();break;
                    case 47: toy.Koinobori();break;
                    case 48: toy.Rabbit();break;
                    case 49: toy.Qilin();break;
                    case 50: toy.Balloon();break;
                    case 51: toy.Magnet();break;
                    case 52: toy.Satellite();break;
                    case 53: toy.Biplane();break;
                    case 54: toy.Moonship();break;
                    case 55: toy.Volcano();break;
                    case 56: toy.Throne();break;
                    case 57: toy.Lightning();break;
                    case 58: toy.Robot();break;
                    case 59: toy.Portal();break;
                }
            }

            void S(string path,string color,double w=3.6){Shape(d,path,color,Edge,w);}
            void F(string path,string color){Shape(d,path,color);}
            void L(string path,string color=Edge,double w=3){Shape(d,path,null,color,w);}
            void Gloss(string path,string top,string bottom,double w=3.6,double angle=90)
            {d.DrawGeometry(Fade(top,bottom,angle),Pen(Edge,w),G(path));}
            void Tube(string path,string color,double w=5)
            {L(path,Edge,w+5.6);L(path,color,w);}
            void O(double x,double y,double a,double b,string color,double w=3.6)
            {Dot(d,x,y,a,b,color,Edge,w);}
            void D(double x,double y,double a,double b,string color){Dot(d,x,y,a,b,color);}
            void R(double x,double y,double w,double h,double r,string color,double stroke=3.6)
            {Box(d,x,y,w,h,r,color,Edge,stroke);}
            void Rect(double x,double y,double w,double h,double r,string color){Box(d,x,y,w,h,r,color);}
            void Move(double x,double y,double scale=1,double angle=0){Place(d,x,y,scale,angle);}
            void Flip(int i){d.PushTransform(new ScaleTransform(i==0?1:-1,1,50,50));}
            void Pop(){d.Pop();}
            void Eye(double x,double y,double r=3.4)
            {
                D(x,y,r,r*1.17,Edge);D(x-.28*r,y-.34*r,.36*r,.36*r,W);
            }
            void Star(double x,double y,double r,string color=W)
            {
                Move(x,y,r/10);
                F("M0 -10 Q2 -2 9 0 Q2 2 0 10 Q-2 2 -9 0 Q-2 -2 0 -10Z",color);Pop();
            }
            void Flower(double x,double y,double r,string color,string center,int petals=5)
            {
                Move(x,y,r/10);
                for(int i=0;i<petals;i++){
                    Move(0,0,1,i*360.0/petals);D(0,-5.6,petals<6?4.2:2.9,4.9,color);Pop();
                }
                D(0,0,3.8,3.8,center);Pop();
            }
            void Sprig(double x,double y,double scale=1,double angle=0)
            {
                Move(x,y,scale,angle);
                S("M0 0 Q-17 0 -19 -15 Q-3 -17 0 0Z",Leaf,2.8);
                S("M0 0 Q3 -20 22 -17 Q20 -1 0 0Z",Mint,2.8);
                L("M4 -4 L12 -10",Leaf,2.6);Pop();
            }

            void Pancakes()
            {
                O(50,79,44,14,"#93DFDF");D(50,77,39,11,W);
                for(int i=0;i<3;i++){
                    Move(0,-16*i);
                    S("M15 64 Q50 54 85 64 V72 C86 88 14 88 15 72Z",Wood);
                    O(50,64,35,11,T,3);
                    L("M23 73 Q31 77 41 77",Cream,3);Pop();
                }
                S("M19 32 C20 20 77 17 82 32 Q75 35 76 46 Q75 57 68 53 C63 51 68 41 61 42 Q56 42 56 51 V61 C56 71 43 70 44 60 L43 46 Q43 42 39 42 Q34 42 34 49 C33 56 23 54 24 46 Q26 36 19 32Z",P,3);
                L("M48 48 V59 M71 42 V47",Lemon,3);
                S("M33 17 L48 9 65 15 V25 L49 32 33 26Z",Gold,3);
                F("M35 18 L48 12 62 16 49 22Z",W);L("M49 23 V28",Q,2.5);
                Star(80,15,9,Gold);Star(15,22,7,Orange);
            }
            void Steamer()
            {
                L("M30 27 C19 15 39 16 29 7 M52 22 C44 14 58 14 53 6 M73 28 C63 18 78 18 74 11","#A3D4D5",5);
                O(50,51,43,17,Q);
                for(int i=0;i<3;i++){
                    Move(i==0?50:i==1?30:68,i==0?35:48,1);
                    Gloss("M-21 3 Q-22 -6 -9 -14 Q1 -24 11 -13 Q25 -3 20 7 C17 19 -20 18 -21 3Z",W,T,3.2);
                    L("M-9 -10 L-3 -6 -2 -13 M0 -6 L8 -12 M0 -5 L9 -4","#C98759",2.5);
                    Pop();
                }
                Gloss("M7 50 C12 70 88 70 93 50 L90 78 C87 98 13 98 10 78Z",T,P);
                L("M10 72 C25 88 76 88 90 72 M23 66 V77 M48 70 V82 M74 66 V78 M34 82 V89 M61 82 V89",Q,3);
                L("M17 63 L25 66 M31 68 L39 69",W,3);
            }
            void Melon()
            {
                Tube("M63 49 L84 12",Sky,6);O(86,15,8,11,Sky,3);
                Gloss("M17 58 Q12 45 23 39 Q22 28 34 26 Q38 15 48 21 Q60 14 65 30 Q77 29 77 42 Q88 44 85 59Z",W,"#FFACBC");
                F("M28 37 Q29 29 38 30 Q45 20 53 25 Q63 25 64 34 L72 38 Q70 48 63 41 Q57 37 54 47 Q49 58 43 43 Q40 37 31 42Z",P);
                Sprig(44,23,.9,9);
                S("M6 50 Q50 64 94 50 Q88 91 50 92 Q14 91 6 50Z",Q);
                F("M9 53 Q50 66 91 53 Q82 80 50 81 Q18 80 9 53Z",T);
                F("M12 54 Q50 65 88 54 Q77 75 50 76 Q23 75 12 54Z",P);
                L("M30 62 L33 66 M50 64 V69 M70 62 L67 66",Edge,3.6);
                L("M31 80 L36 86 M50 83 V89 M69 80 L64 86",Leaf,3);
            }
            void Yuzu()
            {
                Gloss("M27 28 H73 Q86 34 86 51 V78 Q86 92 71 92 H29 Q14 92 14 78 V51 Q14 34 27 28Z",W,"#FFE49A");
                F("M19 51 Q25 43 43 49 Q64 55 81 46 V76 Q81 87 70 87 H30 Q19 87 19 76Z",P);
                R(21,17,58,16,5,Q);
                L("M29 22 V28 M39 22 V28 M61 22 V28 M71 22 V28",Leaf,3);
                S("M16 36 Q26 27 50 31 Q74 26 84 36 L87 44 Q80 50 72 43 Q65 51 57 44 Q50 50 41 44 Q32 52 24 43 Q17 50 12 43Z",T,3);
                O(49,65,19,18,Orange,3);D(49,65,15,14,T);
                L("M36 65 H62 M43 54 L55 76 M43 76 L55 54",W,3.5);
                Sprig(48,51,.67,-9);Sprig(53,19,.85,9);
                L("M22 52 V65 M25 76 V79 M77 56 V60",W,3.4);
            }
            void Sundae()
            {
                O(50,87,24,6,Sky,3);Tube("M50 68 V84",T,9);
                Tube("M59 47 L76 10",Wood,8);L("M70 13 L77 20 M65 23 L72 30 M61 33 L68 40",Q,3);
                O(35,39,20,20,Q);D(30,33,11,9,Wood);
                O(54,29,18,18,T);Sprig(47,19,.8,7);
                O(63,41,19,19,P);
                L("M57 34 L61 32 M66 43 L70 46 M39 39 L42 42 M49 24 L47 28",Q,4);
                Gloss("M12 46 Q50 51 88 46 C79 83 22 83 12 46Z",T,P);
                R(10,45,80,9,5,W,3);
                L("M25 59 L34 66 M39 59 L43 68 M58 59 L56 68 M73 59 L65 66","#289E93",3.4);
                O(79,32,10,10,Red,2.8);L("M79 23 Q78 10 89 9",Edge,3);D(75,29,3,3,W);
                Star(16,15,8,Sky);
            }
            void Shortcake()
            {
                O(50,81,44,12,"#91DCDE",3);
                S("M12 40 L74 27 89 43 V77 L57 85 12 73Z",Cream);
                F("M14 49 L57 59 87 49 V59 L57 69 14 59Z",P);
                F("M57 69 L87 59 V75 L57 83Z","#F3BC71");
                L("M57 49 V83",Q,2.6);
                Gloss("M12 45 Q6 31 31 24 Q53 16 90 36 V47 Q88 57 79 51 Q69 59 64 52 L63 59 Q58 67 52 58 L51 53 Q44 49 40 51 C30 60 24 46 22 45 Q14 53 12 45Z",W,T);
                L("M15 39 L56 48 86 39","#F7AFBA",3);
                for(int j=0;j<2;j++){
                    Move(35+j*19,23+j*5,1);
                    O(0,0,13,13,Q,2.9);
                    for(int k=0;k<5;k++){
                        Move(0,0,1,72*k);D(0,-7,4.6,4.6,P);Pop();
                    }
                    D(-3,-3,3,3,W);Pop();
                }
                Sprig(63,28,.74,20);D(29,53,3,3,W);D(42,57,3,3,W);
            }
            void Ramen()
            {
                R(34,81,32,12,4,Q,3);O(50,55,44,16,Cream);
                D(50,54,41,12,"#C97942");
                S("M16 49 L12 27 32 22 38 48Z","#347158",3);L("M19 32 L22 43 M25 31 L28 43",Leaf,2.4);
                Tube("M43 25 L88 7 M47 30 L92 19",Brown,3.5);
                L("M43 51 Q36 45 42 35 Q46 24 43 23 M55 50 C46 40 63 32 51 20 M65 50 Q57 45 64 34 Q67 27 59 17",P,5.6);
                O(28,48,13,12,W,2.6);D(28,49,7,7,P);
                O(73,49,12,11,W,2.5);L("M66 48 Q72 40 79 47 Q81 54 74 55 Q69 55 70 49 L74 48",Pink,3);
                L("M41 53 L46 56 M55 55 L60 51",Leaf,4);
                S("M6 54 Q50 66 94 54 Q89 85 50 86 Q11 85 6 54Z",Q);
                F("M10 57 Q50 67 90 57 L87 64 Q50 75 13 64Z",W);
                L("M26 72 L36 76 M63 76 L74 72",Gold,3);
                Flower(50,76,7,Cream,P);
            }
            void Grinder()
            {
                Tube("M48 34 V19 L79 13",Gold,4);
                R(68,7,21,14,7,Q,3);L("M73 12 H79",T,3);
                R(34,29,32,26,5,Gold);
                R(17,49,66,43,6,P);R(12,45,76,11,4,Q);
                Gloss("M19 29 Q49 19 81 29 Q75 49 50 49 Q25 49 19 29Z",Lemon,Wood);
                O(50,29,31,6,Q,3);
                for(int i=0;i<3;i++){
                    Move(35+15*i,27-i%2*4,1,i%2==0?27:-25);
                    O(0,0,8,6,Brown,2.4);L("M-5 0 Q0 3 5 0",Wood,2);Pop();
                }
                R(25,62,50,23,4,T,3);
                O(50,74,10,8,Gold,2.8);D(47,71,3,2,W);
                L("M28 38 L37 42 M31 67 H38",W,3);Star(15,14,8,Gold);
            }
            void Pitaya()
            {
                S("M12 54 Q4 34 11 26 Q28 30 35 42 Q32 17 43 10 Q59 19 60 36 Q78 20 90 21 Q91 44 80 52Z",Q);
                F("M13 30 L28 43 17 40Z M43 15 L51 32 41 29Z M70 38 L86 25 80 38Z",Mint);
                O(33,45,21,18,Orange);O(58,37,19,21,P);
                O(58,37,14,15,T,2.6);
                D(38,46,11,13,Lemon);O(76,48,13,12,Red,2.7);
                O(50,56,43,13,T);D(50,55,38,9,W);
                L("M50 33 L51 34 M58 26 V28 M60 42 L62 41 M67 33 L66 35 M29 54 L31 55 M45 51 V53 M55 56 H57 M67 52 V53",Edge,3.3);
                Gloss("M7 55 Q50 73 93 55 Q86 92 50 92 Q14 92 7 55Z",P,"#C32F7D");
                for(int j=0;j<2;j++){
                    Flip(j);S("M29 85 Q12 86 7 71 Q24 70 29 85Z",Leaf,2.8);Pop();
                }
                S("M49 91 Q37 85 36 74 Q54 76 49 91Z",Q,2.5);
                L("M59 72 L69 70",T,3);Star(76,12,8,Gold);
            }
            void CandyCastle()
            {
                for(int i=0;i<2;i++){
                    Flip(i);
                    R(10,43,24,46,5,T);
                    F("M12 57 L32 47 V57 L12 67Z M12 75 L32 65 V75 L12 85Z",P);
                    S("M6 44 L22 20 38 44Z",Q,3);O(22,21,5,5,Gold,2.7);
                    R(6,42,31,8,4,W,3);Pop();
                }
                R(31,33,38,43,5,Gold);
                S("M25 36 Q35 27 48 10 Q51 6 55 14 L76 36Z",P);
                O(50,11,6,6,Red,2.6);
                S("M25 36 H75 Q78 46 65 44 Q58 51 50 44 Q39 51 34 44 Q22 47 25 36Z",W,3);
                R(21,56,58,36,5,Q);
                S("M21 55 H79 V64 Q72 72 65 63 Q57 71 50 63 Q43 71 35 63 Q28 71 21 64Z",T,3);
                S("M38 91 V80 C38 64 62 64 62 80 V91Z",P,3);
                L("M50 73 V90",W,3);D(29,78,4,4,Mint);D(71,78,4,4,Gold);
                Star(50,29,8,W);Star(83,13,7,Gold);
            }

            void WateringCan()
            {
                Tube("M65 45 C90 20 104 71 72 76",Q,7);
                Tube("M38 43 C31 6 77 6 69 44",P,6);
                S("M39 84 L16 49 24 42 49 57Z",P);
                S("M9 56 L5 48 23 31 30 39 23 52Z",Q,3);
                L("M9 24 L8 31 M18 19 L16 24 M29 16 L26 22",Sky,4.2);
                Gloss("M36 38 H72 Q84 43 80 79 C78 96 33 96 31 79 Q27 52 36 38Z","#FF9775",P);
                O(54,38,22,6,Brown,3);D(54,39,15,2,Edge);
                L("M37 48 Q35 51 36 58",W,3.4);
                O(57,63,16,17,Red,3);L("M57 54 V78",Edge,3);
                D(57,51,9,6,Edge);D(54,50,2,2,W);D(60,50,2,2,W);
                D(49,61,3.1,3.1,Edge);D(65,61,3.1,3.1,Edge);
                D(50,70,2.6,2.6,Edge);D(64,70,2.6,2.6,Edge);
            }
            void Daisies()
            {
                L("M49 65 L27 26 M53 67 L72 35 M50 61 L50 15",Q,5);
                Sprig(63,49,1.18,15);Sprig(34,52,1.18,-24);
                Gloss("M13 44 H87 L77 85 Q49 99 23 85Z","#CCEEE2","#65BCAA");
                L("M21 55 L28 82 M80 55 L74 82","#389388",3.5);
                R(10,41,80,11,5,T);
                Tube("M16 53 C18 92 82 92 84 53",Q,3);
                R(37,75,26,10,4,Wood,2.8);
                for(int i=0;i<3;i++){
                    Move(i==0?49:i==1?26:73,i==0?25:i==1?34:33,i==0?1.08:1);
                    Flower(0,0,18.6,Edge,Edge,7);Flower(0,0,15,W,P,7);
                    O(0,0,7.6,7.6,P,2.5);D(-2,-2,2,2,Lemon);Pop();
                }
            }
            void Squirrel()
            {
                S("M23 19 L71 12 77 35 87 25 94 33 80 50 82 72 92 87 Q74 94 66 88 Q46 97 28 89 Q14 94 6 85 L18 71Z",P);
                L("M25 30 L23 55 M28 69 L21 84 M72 50 L76 74 M67 27 V35",Q,3.8);
                O(47,18,25,10,T);L("M31 18 Q43 12 60 17 Q56 21 44 20",P,3);
                O(48,56,24,28,Q);
                S("M61 82 C88 87 97 48 77 50 C61 51 67 71 78 65 Q78 77 57 72Z",Orange,3);
                O(33,42,7,9,Wood,3);O(57,41,7,9,Wood,3);
                O(45,57,20,17,Orange,3);
                F("M27 55 Q37 53 45 62 Q53 53 63 55 Q62 71 45 72 Q29 71 27 55Z",T);
                Eye(36,54,3);Eye(54,54,3);D(45,61,3,2.5,Edge);
                S("M35 72 Q46 65 57 72 Q57 85 46 88 Q35 84 35 72Z",Wood,2.8);
                R(33,68,26,8,4,Q,2.6);
                O(31,74,6,6,T,2.7);O(60,74,6,6,T,2.7);
                Sprig(74,31,.77,19);
            }
            void Panda()
            {
                O(47,66,31,26,Q);D(46,69,19,19,W);
                O(26,82,13,10,Q);O(66,82,13,10,Q);
                D(24,83,6,4,Pink);D(67,83,6,4,Pink);
                O(21,24,12,12,Q);O(64,22,12,12,Q);
                Gloss("M10 45 C8 27 24 16 44 16 C64 16 79 28 77 45 Q75 62 44 62 Q13 62 10 45Z",W,"#E4EDEB");
                for(int i=0;i<2;i++){
                    Move(i==0?29:57,39,1,i==0?34:-34);
                    D(0,0,8,10,Edge);D(-2,-3,2.6,2.6,W);Pop();
                }
                D(21,49,5,3,Pink);D(65,49,5,3,Pink);
                D(43,45,3.5,2.4,Edge);L("M37 50 Q43 56 49 50",Edge,2.6);
                Tube("M43 79 L82 26",P,9);
                L("M50 61 L61 68 M64 42 L76 50",Q,3.4);
                S("M79 33 Q60 27 73 8 Q85 18 79 33Z M80 33 Q80 15 94 16 Q97 31 80 33Z",P,3);
                O(34,66,11,8,Q,3);O(72,62,10,9,Q,3);
            }
            void Ginkgo()
            {
                S("M9 15 Q33 11 50 23 Q68 10 91 15 L95 86 Q74 84 50 93 Q30 85 5 86Z",Q);
                S("M11 18 Q34 15 50 27 Q65 15 89 18 L91 78 Q69 76 50 87 Q29 76 9 78Z",Cream,3);
                L("M50 27 V85 M18 66 H32 M18 71 H39 M60 64 H76 M60 69 H82",Wood,2.6);
                S("M71 18 L82 16 V40 L76 35 71 40Z",Red,2.7);
                Move(41,58,1,-14);
                S("M0 0 Q-3 -15 -21 -23 Q-25 -36 -10 -38 Q-4 -45 0 -32 Q1 -46 9 -40 Q25 -41 24 -24 Q10 -21 0 0Z",P,3);
                L("M4 7 L0 0 -10 -25 M0 0 L10 -26 M0 -3 V-25",Q,2.4);Pop();
                F("M59 57 Q51 42 64 33 Q77 47 59 57Z M61 59 Q71 42 85 49 Q80 64 61 59Z",Leaf);
                L("M18 50 L29 55 M39 57 L35 62","#FFD47A",5);
                Star(17,11,7,Gold);
            }
            void Fern()
            {
                R(36,8,28,23,6,Wood);L("M44 13 V18 M56 14 V18",Brown,3);
                Gloss("M32 27 H68 V36 C102 61 88 92 66 92 H34 C12 92 -2 61 32 36Z",W,"#A2ECE3");
                R(28,20,44,11,5,T,3);
                F("M17 70 Q31 63 50 75 Q69 65 83 72 Q79 89 64 89 H34 Q20 88 17 70Z",Q);
                D(32,75,12,8,P);D(66,80,11,7,Leaf);
                L("M46 81 Q56 64 52 51 C45 32 23 46 34 56 Q42 62 44 51",Q,5.4);
                L("M46 79 Q56 64 52 50 Q47 36 35 47",P,2.6);
                F("M51 66 Q47 56 32 60 Q34 71 51 66Z M54 60 Q55 43 70 43 Q71 58 54 60Z M51 72 Q58 61 74 61 Q67 75 51 72Z",Leaf);
                L("M21 51 Q15 58 17 64 M71 37 L76 42",W,3.5);
                D(45,82,5,3,T);D(58,82,3,2,Gold);Star(78,20,8,P);
            }
            void FoxPost()
            {
                R(43,59,14,31,3,Wood);R(26,84,48,9,4,Q);
                S("M16 47 L10 11 Q12 5 19 9 L41 23 Q50 20 59 23 L81 9 Q88 5 90 11 L84 47 Q92 68 50 73 Q8 68 16 47Z",P);
                F("M16 15 L31 25 19 31Z M84 15 L69 25 81 31Z",Q);
                F("M18 44 Q35 40 50 54 Q65 40 82 44 Q88 68 50 71 Q12 68 18 44Z",T);
                Eye(31,40);Eye(69,40);D(50,47,4,3,Edge);
                R(26,52,48,10,5,Q,3);
                R(31,56,38,22,3,W,3);L("M33 58 L50 70 67 58",Q,2.8);D(50,68,4,4,Red);
                S("M72 88 Q91 86 88 56 Q72 61 70 75Z",P,3);
                F("M77 65 Q79 62 86 59 L86 74 82 71 78 76Z",W);
            }
            void Snail()
            {
                Tube("M20 57 L12 36 M36 54 L39 31",P,4);
                O(12,33,7,8,W,3);Eye(11,34,3);
                O(39,29,7,8,W,3);Eye(38,30,3);
                Gloss("M11 79 Q4 45 29 46 Q46 47 47 66 Q69 81 92 75 C98 87 83 92 53 92 Q16 95 11 79Z",T,P);
                L("M16 61 Q22 68 28 61",Edge,2.7);D(33,63,5,3,Pink);
                O(63,55,29,28,Q);
                L("M40 53 C39 26 87 25 84 58 C82 84 43 78 48 56 C52 39 73 44 72 57 Q71 66 60 60",T,5.5);
                Sprig(66,33,.98,1);Flower(64,21,15,Edge,Edge);Flower(64,21,12,W,Gold);
                L("M24 82 Q29 85 41 85",W,3);D(74,87,3,2,T);
            }
            void Fawn()
            {
                Tube("M32 32 Q18 21 21 8 M22 21 L10 16 M53 33 Q66 19 64 8 M63 21 L76 15",Wood,4.3);
                S("M72 68 Q89 64 89 51 Q101 66 82 74Z",T,3);
                O(59,72,29,19,P);D(56,79,20,11,Cream);
                L("M70 65 L71 64 M78 72 L79 71 M65 72 L66 72",W,4.4);
                S("M25 46 Q10 47 5 29 Q19 25 30 39Z M58 40 Q70 26 81 32 Q77 46 61 46Z",P,3);
                Gloss("M18 51 C15 21 67 21 67 51 Q68 72 43 72 Q18 72 18 51Z","#E7AC68",P);
                D(42,59,15,11,Cream);Eye(29,49,3.6);Eye(55,49,3.6);
                D(42,55,4,3,Edge);L("M37 61 Q42 65 47 61",Edge,2.3);
                L("M37 37 L37 38 M46 37 L46 38",W,3.4);
                O(31,84,9,8,P,3);O(55,84,9,8,P,3);
                L("M28 88 H34 M52 88 H58",Brown,4);
                Tube("M29 70 Q42 76 54 70",Q,4);O(42,79,6,6,Gold,2.5);
                Flower(68,28,9,W,P);Star(87,13,7,Gold);
            }
            void Crane()
            {
                D(48,38,33,33,"#FFCF68");D(46,35,28,28,"#FFEBA2");
                L("M22 25 H40 M9 34 H30 M75 18 H89",W,4);
                Tube("M43 59 L39 85 M49 63 L59 72 52 84",P,3.5);
                S("M6 92 L13 79 31 77 39 81 55 77 80 78 94 92Z",Q);
                F("M12 84 L29 79 23 89 9 90Z M46 82 L68 78 83 86 57 85Z","#7DC1AE");
                S("M28 53 C32 44 47 42 60 42 L85 36 77 45 91 43 77 54 85 55 Q64 70 41 65Z",Q);
                Gloss("M29 25 C4 36 13 64 40 68 Q58 70 70 53 C56 36 43 50 34 48 C24 46 26 39 35 36 Q51 34 43 25 Q40 19 29 25Z",W,"#CCEAF5",3.3);
                S("M41 27 L65 36 42 34Z",P,2.5);
                F("M26 27 Q34 14 43 24 L43 28Z",P);Eye(36,29,2.6);
                S("M40 54 Q46 32 83 19 Q80 30 74 34 L80 33 Q69 51 54 57Z",W,3);
                L("M52 47 L65 37 M56 51 L68 44","#90B6CD",3);
                Sprig(77,83,.7,14);Star(87,65,6,Gold);
            }

            void Message()
            {
                Move(52,49,1,28);
                R(-11,-43,22,23,4,Wood,3);
                L("M-6 -39 V-34 M3 -41 V-36",Brown,2.4);
                Gloss("M-14 -27 H14 V-18 Q27 -12 27 0 V29 Q27 40 15 40 H-15 Q-27 40 -27 29 V0 Q-27 -12 -14 -18Z",T,P);
                R(-17,-32,34,10,4,W,3);
                F("M-24 7 L24 -12 V29 Q24 37 13 37 H-13 Q-24 37 -24 29Z","#73DACF");
                Move(0,13,.94,-13);
                R(-20,-16,40,32,4,Cream,3.2);L("M-18 -13 L0 2 18 -13",Q,3);
                O(0,1,6,6,Red,2.3);Pop();
                L("M-18 -10 Q-23 -5 -22 7 M20 20 V25",W,3.5);Pop();
                S("M7 90 Q7 68 24 73 Q15 78 29 82 Q39 84 56 75 Q75 63 92 80 Q75 75 77 88 Q45 96 7 90Z",P,3);
                L("M35 88 Q49 87 58 81 M13 83 V86",W,3);
                D(26,29,5,5,P);D(15,44,3,3,Sky);Star(43,17,8,Gold);
            }
            void Lighthouse()
            {
                F("M37 29 L5 11 V41Z M62 29 L95 11 V41Z",Lemon);
                R(34,19,32,22,5,Q);Rect(41,22,18,14,3,Lemon);
                Tube("M50 17 V8",Gold,4);
                S("M28 21 Q50 1 72 21Z",P,3);
                Gloss("M34 39 H66 L75 85 H25Z",W,T);
                F("M32 55 L67 44 69 56 29 68Z M28 77 L70 63 72 73 33 85 27 83Z",P);
                R(26,36,48,8,3,P,3);
                R(43,68,13,18,6,Q,3);
                S("M6 91 L17 74 29 72 37 80 60 81 70 70 82 75 94 91Z",Q);
                F("M12 88 L18 77 28 75 21 88Z M66 79 L70 73 78 76 75 83Z",P);
                L("M19 88 Q28 78 42 86 Q53 91 65 85 Q72 81 83 87",T,4);
                Star(50,28,9,W);
            }
            void Hermit()
            {
                Gloss("M26 68 C15 30 51 3 88 11 L83 26 Q98 40 83 63 Q78 73 64 76Z",Lemon,P);
                L("M80 30 C67 18 42 29 45 45 C48 64 77 59 72 42 C70 34 54 36 60 45",Q,5);
                L("M38 35 Q40 30 48 25",W,4);
                O(40,65,26,18,Q);
                for(int i=0;i<2;i++){
                    Move(i==0?32:52,64);
                    Tube("M0 0 V-12",P,4);
                    O(0,-15,8,9,Cream,2.8);Eye(-1,-15,4);Pop();
                }
                Tube("M29 75 L17 79 13 87 M38 78 L29 85 27 90 M50 77 L55 86 56 91 M60 74 L70 84 70 89",P,4);
                O(42,68,22,13,P,3);L("M36 66 Q42 74 48 66",Edge,2.6);
                S("M24 71 Q1 71 7 48 L15 55 18 43 Q34 57 24 71Z",Red,3);
                S("M65 78 Q61 63 76 59 L78 70 90 63 Q93 85 65 78Z",Red,3);
                D(27,27,4,4,Sky);D(16,17,3,3,Mint);
            }
            void Otter()
            {
                O(50,82,44,11,Mint,3);L("M13 82 H21 M78 86 L87 83",W,3);
                S("M60 70 Q84 80 88 53 Q104 84 63 87Z",P,3);
                O(46,61,28,29,P);D(46,67,19,20,Cream);
                O(24,84,10,7,Brown,3);O(68,84,10,7,Brown,3);
                O(21,22,9,9,P,3);O(69,22,9,9,P,3);
                Gloss("M15 36 Q16 10 45 10 Q74 10 75 36 Q75 58 45 58 Q15 58 15 36Z","#DCA782",P);
                D(45,43,20,13,Cream);Eye(30,32,3.8);Eye(60,32,3.8);
                D(45,38,5,3.5,Edge);L("M37 45 Q41 49 45 45 Q49 49 53 45",Edge,2.5);
                L("M21 40 L29 42 M61 42 L69 40",Brown,2.4);
                S("M42 84 L23 66 Q21 58 31 60 Q33 51 40 55 Q46 47 52 55 Q63 51 63 60 Q73 58 70 67 L51 84Z",T,3);
                L("M33 62 L43 77 M46 58 V77 M59 62 L50 77",Q,2.6);
                O(25,67,8,9,P,3);O(67,67,8,9,P,3);
            }
            void Jellyfish()
            {
                S("M24 91 Q18 81 29 76 H71 Q82 81 76 91Z",Q);R(31,72,38,10,5,Lemon,3);
                Tube("M50 75 V36",T,4);
                Tube("M24 40 C6 53 39 54 23 69 M76 40 C95 54 65 54 78 69",P,4);
                Tube("M39 47 C22 59 47 60 37 72 M61 47 C78 59 53 60 63 72",Sky,4);
                Gloss("M12 39 C17 -5 83 -5 88 39 Q86 51 73 45 Q63 54 50 46 Q37 54 27 45 Q14 51 12 39Z",T,P);
                L("M25 25 Q30 17 40 16",W,4.2);Eye(34,34);Eye(66,34);
                L("M45 39 Q50 44 55 39",Edge,2.6);
                D(25,39,4,2.6,Pink);D(75,39,4,2.6,Pink);
                Star(61,21,8);Star(50,86,5,Mint);
                O(12,15,5,5,Mint,2);D(88,10,4,4,P);
            }
            void Penguin()
            {
                S("M7 73 L26 63 72 62 93 72 88 88 56 93 14 88Z",P);
                F("M10 74 L27 65 69 64 90 73 55 81Z",W);
                L("M55 82 V90 M27 81 L28 87",T,3);
                S("M26 44 Q13 45 7 68 Q18 69 31 58 M74 44 Q87 45 93 68 Q82 69 69 58",Q);
                Gloss("M22 55 Q15 9 50 9 Q85 9 78 55 Q78 77 50 77 Q22 77 22 55Z","#446395",Q);
                F("M50 25 C29 8 23 36 33 47 Q19 72 50 73 Q81 72 67 47 C77 36 71 8 50 25Z",W);
                Eye(39,33,3.6);Eye(61,33,3.6);
                S("M42 39 Q50 33 58 39 L50 46Z",Gold,2.5);
                R(61,48,12,23,4,Red,2.6);R(21,47,58,11,5,Red,3);
                L("M33 51 V54 M46 51 V54 M59 51 V54 M64 65 H70",Cream,3);
                O(35,75,11,5,Gold,2.8);O(65,75,11,5,Gold,2.8);Star(15,21,8,Sky);Star(82,13,7,P);
            }
            void Reef()
            {
                R(12,21,76,68,14,T);
                Rect(15,30,70,52,10,"#87E4E3");F("M14 31 Q34 23 50 31 Q73 39 86 30 V48 H14Z","#87E4E3");
                R(9,14,82,11,5,Q);R(26,8,48,9,4,Sky,3);
                Tube("M36 78 V46 M36 61 Q23 61 23 50 M36 69 Q49 68 49 56",P,5);
                Tube("M67 79 V61 M67 72 L77 64",Violet,4);
                S("M16 76 Q32 70 48 77 Q63 68 84 75 V85 H16Z",Gold,2.8);
                R(9,81,82,11,4,Q);L("M18 86 H46",T,3);
                S("M70 45 L80 37 V54Z",P,2.6);O(60,45,13,9,Orange,2.8);
                L("M63 39 V51",W,4);Eye(54,44,2.3);
                D(39,34,3,3,W);D(29,39,2,2,W);D(57,65,3,3,W);
            }
            void Whale()
            {
                Tube("M45 43 C48 13 28 18 26 26 M45 41 Q54 8 65 20",Sky,4);
                D(32,10,4,5,Sky);D(74,12,3,4,P);
                S("M72 62 Q84 49 70 36 Q83 34 85 41 Q94 29 95 36 Q94 48 87 50 Q88 67 73 75Z",P,3);
                R(26,32,38,22,6,T,3);R(23,29,44,8,4,Q,3);R(48,21,11,11,3,Red,3);
                L("M33 43 H38 M48 43 H53",Q,4);
                Gloss("M7 66 C9 41 48 38 65 53 Q77 63 87 58 Q78 85 45 87 Q4 89 7 66Z",P,"#3158B2");
                F("M9 69 Q35 79 74 71 Q59 86 35 84 Q13 83 9 69Z",T);
                Eye(24,61,4);D(32,66,5,3,Pink);
                S("M43 65 Q59 65 61 79 Q44 78 43 65Z",P,3);
                L("M12 87 Q18 82 30 88 Q41 94 55 88 Q69 82 80 88 Q86 92 92 87",Sky,5.4);
            }
            void Pearl()
            {
                Gloss("M21 70 Q-2 54 13 39 Q7 21 27 22 Q33 7 45 14 Q56 3 66 19 Q82 14 85 32 Q99 41 87 56 L76 72Z",T,P);
                L("M16 43 Q30 50 44 69 M27 24 Q42 44 49 67 M47 16 L51 67 M65 21 L55 64 M82 34 L59 66 M86 51 L69 70",Q,3);
                O(50,71,44,14,Q);D(50,70,39,10,P);
                d.DrawEllipse(Fade(W,"#92D4FF",62),Pen(Edge,3.4),new Point(50,54),23,23);
                D(48,50,18,16,T);D(53,54,13,12,W);
                D(40,44,5.5,5.5,W);D(34,52,2,2,W);Star(57,43,8,"#FFB9DD");
                Gloss("M6 67 Q47 85 94 67 Q91 86 76 85 Q66 95 53 91 Q36 97 28 87 Q12 90 6 67Z",T,P);
                L("M26 77 L30 85 M56 80 L54 89 M77 76 L73 84",Q,3);
                Star(15,15,9,Gold);Star(83,12,7,Sky);
            }
            void Kraken()
            {
                R(15,41,70,34,8,Brown);R(21,49,58,22,4,Q,3);
                Gloss("M28 32 C26 1 75 1 73 32 Q73 44 64 47 Q92 34 92 59 L8 59 Q6 37 35 46 Q28 41 28 32Z",T,P);
                L("M38 18 Q42 15 49 15",W,3);
                Eye(40,31,4);Eye(61,31,4);O(51,39,6,5,Pink,2.8);
                for(int i=0;i<6;i++)O(20+i*12,56-(i%2)*3,8,6,Gold,2.4);
                R(14,58,72,33,5,Wood);R(13,58,74,9,4,Gold,3);
                L("M18 77 H82",Brown,3);
                for(int i=0;i<2;i++){
                    Flip(i);R(21,61,10,30,3,Gold,2.8);
                    Tube("M34 45 C16 41 38 79 13 74 Q7 73 10 65",P,7);
                    Tube("M40 46 Q33 50 36 60",P,6);D(21,71,2.4,2.4,T);
                    Star(13,22,7,Gold);Pop();
                }
                S("M50 61 L61 70 50 84 39 70Z",Mint,3);F("M43 70 L50 64 57 70Z",W);
            }

            void Mailbox()
            {
                R(33,62,34,26,4,Q);R(19,84,62,8,4,P,3);
                Gloss("M20 28 Q21 9 50 9 Q79 9 80 28 V67 Q80 77 67 77 H33 Q20 77 20 67Z",Mint,P);
                R(14,23,72,10,4,Q,3);
                L("M37 16 H51 M27 45 V65",T,3.4);
                R(30,39,40,9,4,Q,3);
                Move(57,62,.95,-13);
                R(-22,-14,44,28,4,Cream,3.4);
                L("M-19 -11 L0 3 19 -11 M-18 10 L-8 0 M18 10 L8 0",Q,2.7);
                O(0,3,6,6,Red,2.6);D(-2,1,2,2,Pink);Pop();
                L("M79 48 V13",Edge,4.2);S("M79 14 H92 L88 21 92 28 H79Z",Red,3);
                Star(15,10,7,Gold);
            }
            void Clock()
            {
                Tube("M32 73 L19 89 M68 73 L81 89",Q,6);
                Tube("M50 20 V11",Gold,4);R(40,6,20,8,4,Q,3);
                for(int i=0;i<2;i++){
                    Flip(i);Tube("M22 24 L35 37",Q,5);
                    S("M8 36 Q4 17 20 11 Q30 7 39 16Z",P);
                    L("M14 26 Q16 18 23 17",W,3.5);Pop();
                }
                O(50,54,36,35,P);O(50,54,29,29,T,3);
                for(int i=0;i<12;i++){
                    Move(50,54,1,30*i);
                    if(i%3==0)L("M0 -24 V-20",Q,4);else D(0,-23,1.7,1.7,Q);
                    Pop();
                }
                L("M37 46 L50 54 65 43",Edge,5.3);L("M50 54 L58 70",Red,2.7);
                O(50,54,4.3,4.3,Gold,2.6);
            }
            void Books()
            {
                R(13,25,74,66,5,P);
                R(20,34,60,21,2,Q,2.7);R(20,63,60,20,2,Q,2.7);
                for(int i=0;i<2;i++){
                    Move(24,35+29*i);
                    Rect(0,0,9,18,2,i==0?Pink:Gold);Rect(11,3,10,15,2,i==0?Gold:T);
                    Move(22,0,1,-17);Rect(0,0,8,20,2,Mint);L("M2 5 H6",Q,2.5);Pop();
                    Rect(37,10,16,8,2,i==0?T:Pink);Rect(34,2,17,7,2,i==0?Leaf:Gold);
                    L("M2 6 H6 M13 13 H18",W,2.4);Pop();
                }
                S("M8 32 V24 Q8 8 21 14 L34 22 H66 L79 14 Q92 8 92 24 V32Z",P);
                O(50,19,19,15,T,3);
                D(50,23,8,6,Q);D(40,16,3,3.5,Q);D(50,11,3.2,3.7,Q);D(60,16,3,3.5,Q);
                L("M18 59 H49",T,3);
            }
            void Camera()
            {
                R(22,10,16,12,4,Q,3);R(49,8,27,18,5,T,3);
                Gloss("M11 35 Q13 19 25 19 H75 Q87 19 89 35 L94 58 Q95 69 84 71 H16 Q5 69 6 58Z",T,P);
                R(12,58,76,16,5,Q);
                R(18,61,64,8,3,Edge,2.4);
                S("M26 65 H74 L81 92 H19Z",W,3);
                F("M29 67 H71 L75 84 H25Z",Sky);F("M25 84 L43 71 51 80 61 74 75 84Z",Leaf);
                D(64,71,4,4,Lemon);
                O(46,39,20,20,W);O(46,39,14,14,Q,3);
                D(47,41,8,8,Edge);D(41,34,5,5,Mint);
                R(69,25,13,9,3,W,2.6);O(18,43,6,6,Red,2.6);
                L("M61 13 H70",P,3);Star(77,47,7,W);
            }
            void Arcade()
            {
                R(16,10,68,82,6,Q);
                Gloss("M12 10 H88 V25 H12Z",Lilac,P,3);
                L("M24 17 H35 M65 17 H76",Mint,3.3);
                R(21,28,58,27,4,Navy,3);
                F("M40 34 H47 V38 H53 V34 H60 V38 H64 V45 H59 V49 H54 V52 H46 V49 H41 V45 H36 V38 H40Z",Pink);
                L("M25 42 H30 M69 42 H74",Sky,3);
                S("M17 55 H83 L92 68 V75 H8 V68Z",P);
                L("M11 68 H89",T,3);
                for(int i=0;i<2;i++){
                    Move(24+i*35,63);L("M0 0 V-10",Edge,5);O(0,-11,5,5,i==0?Red:Mint,2.5);
                    D(10,-2,3.4,3.4,Gold);D(19,-2,3.4,3.4,Pink);Pop();
                }
                R(39,78,22,10,3,T,2.6);L("M46 83 H54",Q,3);
                Star(50,17,6,Lemon);
            }
            void Baseball()
            {
                Tube("M21 85 L83 16",Wood,10);
                Gloss("M46 50 L75 10 C82 1 99 13 89 23 L53 57Z",Cream,Wood,3.2);
                Tube("M15 85 L24 90",Q,4);
                S("M30 83 Q15 75 18 62 Q0 36 12 31 Q18 28 27 40 L22 23 C20 12 33 11 37 21 L43 33 43 21 Q52 10 58 24 L62 44 Q67 35 77 39 Q88 45 81 55 Q75 79 54 89Z",P);
                L("M27 40 L34 53 M43 32 L47 45 M17 62 L28 63",Q,3.5);
                S("M28 77 Q50 83 64 65 L76 78 Q66 93 41 93Z",Q,3);
                L("M45 86 L53 84 M59 82 L65 77",W,3.6);
                O(54,52,20,20,W);
                L("M39 40 C53 45 49 61 40 64 M69 40 C57 50 61 60 67 65",P,3);
                L("M42 48 L48 46 M43 56 L49 57 M61 47 L66 49 M60 58 L66 56",P,2);
            }
            void Violin()
            {
                Tube("M66 87 L89 16",Q,3.5);L("M72 79 L92 20",Wood,2.6);
                Tube("M44 53 L66 15",Q,7);
                L("M51 16 L72 26 M57 9 L76 18",Edge,5.5);
                O(68,13,8,8,P,3);D(68,13,3,3,Q);
                Gloss("M27 52 C21 35 38 25 49 37 Q68 38 61 54 Q50 54 53 64 C67 80 49 100 30 90 C7 86 5 66 21 61 Q29 62 27 52Z",Gold,P);
                L("M61 24 L43 54",Edge,7.6);
                S("M23 85 L31 69 40 73 29 88Z",Q,2.6);
                L("M26 83 L64 18 M34 69 L60 24",T,2);
                L("M29 63 L44 70",Brown,4);
                L("M26 55 Q32 50 34 44 M51 58 Q46 62 47 69",Q,2.8);
                L("M17 72 Q17 68 23 66",W,3);
                Star(14,38,9,Gold);Star(42,15,6,P);
            }
            void Train()
            {
                D(25,23,11,8,"#A5CDCF");D(37,16,13,9,"#BFDFDC");D(51,10,6,5,"#A5CDCF");
                R(55,20,33,52,5,Q);R(49,15,44,10,4,Red,3);
                R(62,30,19,18,3,T,3);L("M71 31 V47",Q,2.8);
                S("M17 48 L14 32 H38 L34 48Z",Q,3.3);R(11,28,30,9,3,Orange,3);
                R(15,44,47,29,9,P);O(23,58,14,15,Q);
                O(23,58,8,8,Gold,2.8);D(20,55,3,3,W);
                L("M45 47 V66 M54 47 V66",T,3.4);
                R(10,67,80,11,4,Red,3);S("M16 76 L5 90 H29 V76Z",Gold,3);
                for(int j=0;j<2;j++){
                    Move(j==0?34:71,j==0?81:75,j==0?.76:1);
                    O(0,0,17,17,Q);O(0,0,11,11,T,3);Pop();
                }
                Tube("M34 82 L71 75",Wood,3);
            }
            void Bike()
            {
                for(int i=0;i<2;i++){
                    Flip(i);O(23,75,17,17,Navy);O(23,75,10,10,T,3);
                    D(23,75,5,5,Q);Pop();
                }
                Tube("M77 74 L66 33",Gold,4);
                Gloss("M23 73 Q11 66 12 55 Q13 44 34 43 Q49 43 46 58 Q48 68 60 63 Q67 53 60 37 L71 36 Q84 57 66 75Z",T,P);
                S("M60 62 Q68 47 83 51 Q91 53 94 64 Q77 59 60 62Z",P,3);
                R(13,37,34,10,5,Q,3);Tube("M65 36 L56 23 H44",Q,4);
                S("M61 29 L74 23 V42 L61 39Z",Q,3);O(75,33,7,10,Lemon,3);
                L("M27 72 H51",Edge,5);R(11,68,31,9,4,Q,3);
                S("M24 61 L33 52 31 58 39 57 27 66 29 60Z",Lemon,2);
                Tube("M49 23 L43 11",Q,2.8);O(41,12,7,6,T,2.5);Star(88,14,7,Gold);
            }
            void Carousel()
            {
                Tube("M50 20 V84",Gold,6);
                R(14,79,72,13,5,P);L("M21 85 H79",Gold,4);
                for(int i=0;i<2;i++){
                    Flip(i);Tube("M28 36 V81",Gold,3.2);
                    S("M27 54 Q36 54 38 60 Q45 59 45 67 L39 65 39 75 33 75 30 67 H24 L20 74 15 72 19 62 16 57 Q5 59 10 50 L15 45 17 39 23 45 Q28 45 27 54Z",T,2.6);
                    L("M25 48 L29 56 H36 L32 62 H28",i==0?Q:P,4);Eye(16,51,1.8);Pop();
                }
                Tube("M50 19 V7",Gold,3);S("M51 6 L68 10 51 15Z",P,2.6);
                Gloss("M8 33 Q32 29 50 14 Q68 29 92 33 V40 H8Z",P,Q);
                F("M16 33 L40 23 33 34Z M43 34 L50 18 57 34Z M67 34 L60 23 84 33Z",T);
                R(6,32,88,10,4,Gold,3);
                for(int i=0;i<6;i++)D(15+14*i,37,3,3,W);
                Star(50,85,8,W);Star(19,16,8,Gold);Star(81,16,8,Gold);
            }

            void Reel()
            {
                L("M70 18 C104 48 49 46 62 71 Q69 83 81 67",Q,3.3);
                S("M69 7 L92 20 81 40 55 23Z",P,3);
                L("M69 9 L80 39 M58 23 L90 20",T,3);
                S("M39 51 Q43 25 56 26 Q62 27 60 44",Q,3);
                O(52,59,35,32,Q);O(40,59,34,33,P);O(40,59,26,25,T,3);
                L("M38 43 Q26 41 24 52 M24 65 Q28 78 38 76 M51 44 Q60 49 58 57",P,4.2);
                S("M21 61 C14 53 22 46 29 49 Q35 35 45 47 Q59 43 61 55 Q66 63 53 67 H28Z",W,2.6);
                L("M29 59 H44 Q51 60 49 54",P,3);
                O(40,59,8,8,Gold,3);
                Tube("M40 59 L61 72",Q,4);O(62,72,7,7,Gold,3);
                L("M11 15 H25 Q33 15 30 10 M17 22 H42",Sky,3.3);
            }
            void Dumplings()
            {
                Tube("M17 60 C8 -9 96 -9 83 60",Wood,6);
                L("M29 22 L33 26 M38 16 L41 22 M49 15 V21 M60 17 L57 22 M71 21 L66 26",Brown,2.6);
                O(50,63,42,17,Brown);
                S("M13 62 L24 27 Q26 22 32 26 L64 61Z",P);
                S("M14 61 L18 41 Q33 48 48 42 L58 63Z",Q,3);
                L("M26 31 L33 61 M18 51 L45 40",T,3.3);
                Gloss("M41 62 L62 26 Q68 18 72 30 L86 64Z",W,T);
                O(65,50,11,11,Orange,2.7);D(62,47,4,4,Gold);
                S("M42 50 Q67 77 85 44 L89 64 H37Z",P,3);
                Gloss("M6 59 Q46 75 94 59 L82 85 Q50 98 18 85Z",Cream,Wood);
                L("M15 73 Q50 84 85 73 M25 69 L30 87 M40 72 L43 89 M58 72 L55 89 M75 69 L70 87",Brown,2.6);
                Tube("M8 61 Q51 76 92 61",Wood,5);
                S("M50 73 Q34 65 37 77 Q40 82 50 75 Q63 83 64 75 Q63 68 50 73Z",Red,2.3);
            }
            void Osmanthus()
            {
                L("M50 43 L33 20 M47 39 L70 20 M51 37 L53 13",Q,4);
                Sprig(32,34,.95,-17);Sprig(67,34,1.03,19);
                for(int i=0;i<3;i++){
                    Move(i==0?48:i==1?29:66,i==0?18:i==1?24:23);
                    Flower(0,0,14,Edge,Edge,4);Flower(0,0,11,i==0?Lemon:P,Brown,4);Pop();
                }
                Gloss("M28 39 H72 V47 C93 54 89 92 66 92 H34 C11 92 7 54 28 47Z",T,Wood);
                R(23,33,54,11,5,Q,3);
                L("M28 38 H45 M26 54 Q20 59 21 67",W,3);
                F("M17 70 Q50 87 83 70 Q81 81 69 88 H31 Q19 81 17 70Z",Q);
                O(50,68,17,17,T,3);
                Flower(50,68,13,P,Brown,4);D(25,76,3,3,Lemon);D(75,76,3,3,Lemon);
            }
            void Hearth()
            {
                R(13,23,74,63,5,P);
                L("M15 43 H85 M15 61 H85 M15 76 H85 M25 30 V41 M43 30 V41 M62 30 V41 M19 62 V75 M79 62 V75",Q,3.3);
                R(8,18,84,12,5,Wood);L("M15 23 H59",T,3.4);
                S("M26 84 V57 Q26 37 50 37 Q74 37 74 57 V84Z",Q);
                F("M35 65 C34 56 42 56 41 51 Q49 54 47 63 Q59 56 54 42 Q70 56 65 68 Q61 81 47 80 Q33 78 35 65Z",Orange);
                F("M43 71 Q49 72 55 59 Q68 75 50 79 Q42 79 43 71Z",Lemon);
                Tube("M34 78 L63 74 M37 74 L66 78",Wood,3.5);
                R(7,82,86,10,4,Q);
                S("M64 19 H80 V36 Q79 46 67 44 L57 43 Q50 40 55 34 L64 32Z",Red,3);
                R(60,16,24,9,4,W,2.6);D(71,34,4,4,Cream);
                R(20,9,20,10,4,Mint,2.6);Star(48,10,6,Gold);
            }
            void Lantern()
            {
                Tube("M50 74 V88",Gold,4);
                S("M41 89 L43 79 H57 L59 89 Q50 96 41 89Z",P,3);
                Tube("M50 12 V20",Q,4);O(50,11,7,6,Gold,2.7);
                S("M18 31 L38 18 H62 L82 31 V62 L63 76 H37 L18 62Z",Q);
                Gloss("M24 35 L39 25 H61 L76 35 V59 L61 69 H39 L24 59Z",Lemon,Orange,3);
                L("M35 28 V66 M65 28 V66 M25 36 H75 M25 58 H75",Q,3.2);
                S("M50 30 L67 47 50 64 33 47Z",P,2.7);
                Flower(50,47,11,T,Gold,5);
                R(29,17,42,10,4,P,3);R(29,68,42,10,4,P,3);
                L("M36 22 H63 M36 73 H63",Gold,3);
                for(int i=0;i<2;i++){
                    Flip(i);Tube("M17 31 L12 63",Gold,3);O(11,67,5,6,P,2.4);
                    L("M10 75 L9 82 M14 75 L14 81",Gold,3);Pop();
                }
            }
            void Tea()
            {
                R(7,74,86,14,5,Brown);L("M18 90 H29 M71 90 H82",Edge,6);
                L("M14 80 H85",Wood,3.3);
                Tube("M61 38 C94 20 98 66 63 63",P,6.4);
                Gloss("M25 34 Q48 24 67 34 Q82 56 69 67 Q53 80 32 68 Q17 61 17 52 L6 39 14 36 24 43Z",W,P);
                O(46,35,23,6,Q,3);S("M24 33 Q30 19 47 22 Q64 20 69 33Z",T,3);
                O(46,21,7,5,P,3);
                F("M31 47 Q42 42 46 55 Q38 56 31 47Z M48 53 Q53 38 63 44 Q61 55 48 53Z",Q);
                L("M27 58 Q40 64 48 61",T,3.4);
                O(72,70,20,5,T,2.6);S("M54 52 H90 Q89 71 72 71 Q55 71 54 52Z",T,3);
                O(72,52,18,5,Gold,2.7);L("M61 61 Q69 66 81 61",Q,3);
                L("M24 21 Q19 17 25 11 M62 16 Q60 10 67 7","#8DC8B6",4);
            }
            void Inkstone()
            {
                S("M12 32 L71 15 84 63 22 82Z",T);
                Tube("M15 39 L10 23 66 9 72 23",Wood,6);
                S("M10 25 L67 11 80 56 24 70Z",Cream,3);
                F("M18 36 L48 25 33 36 41 37 31 47 36 50 19 57 28 48 24 43 35 35Z",Q);
                R(48,21,10,10,2,Red,2);
                R(8,58,73,34,12,Q);
                O(44,62,36,18,P);O(43,62,27,11,Q,2.8);
                L("M22 62 Q27 56 41 56 M21 83 H57",T,3);
                Tube("M55 63 L88 16",Wood,7);
                Tube("M53 64 L63 50",Gold,7);
                S("M41 75 Q48 69 49 60 Q57 57 61 66 Q61 78 41 75Z",W,3);
                F("M42 75 Q48 70 49 68 Q54 67 57 72Z",Edge);
                O(87,16,6,6,Q,2.6);D(83,78,4,4,Q);D(91,72,2,2,P);
            }
            void Koinobori()
            {
                Tube("M18 16 V87",Gold,4);
                O(18,11,7,7,P,3);R(6,84,36,8,3,Q,3);
                for(int i=0;i<3;i++){
                    Move(19,27+22*i,1-i*.104,i==1?-5:0);
                    L("M0 0 L9 -7 M0 0 L9 8",Edge,2.8);
                    S("M9 -9 Q29 -15 55 -5 L74 -11 68 0 74 10 55 5 Q30 15 9 9Z",i==0?Q:i==1?P:Leaf,3.3);
                    O(22,-1,7,7,W,2.4);Eye(21,-1,3);
                    L("M33 -6 Q42 -1 33 6 M44 -4 Q51 0 44 4",T,3);
                    L("M10 -5 V5",Gold,3);Pop();
                }
                Star(77,75,8,Gold);Star(88,64,5,Sky);
            }
            void Rabbit()
            {
                O(48,41,34,34,P,3);D(48,40,30,30,Lemon);
                D(67,30,9,8,P);D(58,19,4,4,P);D(19,47,4,6,P);
                O(36,68,23,23,W);O(13,73,8,8,W,3);
                S("M25 44 Q3 12 17 7 Q28 3 33 34 Q33 3 46 8 Q57 13 41 43Z",W,3.3);
                L("M19 14 L26 31 M43 14 L37 31",Pink,4.2);
                O(36,49,23,17,W);
                Eye(29,47,3);Eye(47,45,3);D(22,53,5,3,Pink);
                L("M36 51 L39 53 42 51",Edge,2.5);
                Tube("M74 65 L49 31",Brown,6);Tube("M63 58 L71 51",Wood,9);
                O(46,64,9,6,W,2.8);O(59,53,6,6,W,2.8);
                Gloss("M45 67 H91 Q91 92 69 92 Q47 92 45 67Z",T,Q,3.4);
                O(68,67,24,6,T,3);O(31,85,13,7,W,3);
                Flower(69,82,7,Lemon,P);Star(86,17,8,Gold);
            }
            void Qilin()
            {
                S("M53 64 Q76 45 75 29 Q88 31 83 47 L92 40 Q99 63 79 71Z",P,3);
                F("M68 64 Q85 56 88 50 Q89 62 74 66Z",Orange);
                Gloss("M41 54 Q63 43 77 59 Q94 80 66 84 L40 80Z",Mint,Q);
                S("M18 43 Q4 36 15 26 Q11 13 32 21 L52 15 Q69 15 61 31 Q77 35 64 49 Q77 62 56 64 Q59 79 40 72Z",Q);
                S("M33 30 L37 6 Q49 11 49 30Z",P,3);
                L("M37 15 L44 18 M36 21 L47 24",Cream,2.6);
                S("M47 37 Q53 19 66 25 Q62 38 47 37Z",T,3);
                O(34,47,23,19,P,3.2);
                D(27,54,17,11,Cream);Eye(22,42,3.7);Eye(42,42,3.7);
                D(20,52,2,2,Brown);D(29,52,2,2,Brown);
                L("M22 57 Q26 61 31 57",Brown,2.4);
                L("M51 65 Q61 65 60 55 M61 70 Q70 68 69 60",P,3);
                R(27,65,13,17,5,P,3);R(66,70,13,13,4,P,3);
                S("M13 91 Q1 82 16 78 Q17 65 31 74 Q38 71 44 81 Q55 68 68 81 Q78 71 85 77 Q100 80 89 91Z",T,3);
                L("M18 84 Q24 77 31 85 M53 86 Q59 79 67 86",Q,2.8);
                Star(81,15,9,Gold);
            }

            void Balloon()
            {
                S("M8 91 Q2 80 16 78 Q17 64 29 70 Q37 64 43 79 H58 Q66 67 73 75 Q87 65 87 80 Q99 82 91 91Z",T,3);
                L("M13 85 Q18 80 24 84 M74 85 Q80 79 86 85",W,3);
                Tube("M32 54 L41 80 M68 54 L59 80",Brown,2.5);
                S("M38 66 C4 42 13 7 50 7 C87 7 96 42 62 66Z",P);
                S("M42 65 C21 41 29 7 50 7 C71 7 79 41 58 65Z",T,2.6);
                F("M47 62 C39 41 44 9 50 8 C56 9 61 41 53 62Z",Q);
                L("M19 39 Q31 50 39 38 Q50 50 61 38 Q69 50 81 39",Edge,3.3);
                D(39,39,4,4,Gold);D(61,39,4,4,Gold);
                R(35,59,30,9,4,Q,3);S("M35 75 H65 L62 91 H38Z",Wood,3);
                L("M41 80 H59",Gold,3);Star(12,24,8,Gold);Star(87,16,6,Sky);
            }
            void Magnet()
            {
                R(12,76,76,16,6,Q);
                O(50,76,36,8,T,3);D(50,76,25,5,Sky);
                L("M25 86 H41",Mint,3.4);
                S("M15 13 H34 V38 C34 58 66 58 66 38 V13 H85 V38 C85 83 15 83 15 38Z",P);
                F("M68 18 H83 V38 Q82 68 50 70 V54 Q68 52 68 38Z",Q);
                R(13,10,23,13,3,T,3);R(64,10,23,13,3,T,3);
                L("M21 29 V39 M27 48 L32 54",T,3);
                S("M51 8 L40 27 48 26 45 42 61 21 52 22 57 8Z",Gold,2.6);
                L("M6 44 Q6 55 15 63 M94 44 Q94 55 85 63",Sky,3.2);
            }
            void Satellite()
            {
                S("M17 91 Q50 60 83 91Z",Q);
                O(50,83,39,9,null,3);Dot(d,50,83,39,9,null,Sky,2.5);
                Tube("M50 82 V53",T,4.4);
                Move(50,47,1,-20);
                Tube("M-37 0 H37",Gold,5);
                for(int i=0;i<2;i++){
                    d.PushTransform(new ScaleTransform(i==0?1:-1,1));
                    R(19,-14,23,28,3,Q,3.3);
                    L("M22 -5 H39 M22 5 H39 M30 -11 V11",P,2.8);Pop();
                }
                R(-14,-19,28,39,6,T,3.5);R(-15,12,30,10,3,Gold,3);
                S("M-20 -28 L20 -28 Q14 -4 0 -10 Q-13 -7 -20 -28Z",P,3);
                Tube("M0 -26 V-35",Q,2.6);O(0,-35,4,4,Orange,2.4);
                O(0,1,8,8,Q,2.6);D(-2,-1,3,3,Sky);Pop();
                Star(81,12,8,Gold);Star(17,31,7,Sky);Star(34,85,5,Mint);
            }
            void Biplane()
            {
                O(35,82,10,10,Q,3);D(35,82,4,4,W);
                Tube("M32 64 L36 77 M75 63 L81 85",Q,4);
                O(81,85,7,7,Q,3);D(81,85,2.6,2.6,W);
                S("M24 45 Q42 40 69 51 L77 36 Q81 28 89 34 L91 56 Q99 62 87 65 L38 72 Q20 71 24 45Z",P);
                S("M33 48 Q37 30 51 40 L55 48Z",Sky,3);
                L("M33 27 L43 66 M62 26 L54 64 M35 29 L61 65",Q,3.6);
                R(19,19,57,12,6,P);R(30,62,48,11,5,P,3);
                L("M28 24 H46 M43 66 H57",T,3);
                R(18,43,14,29,6,Gold,3);
                Tube("M9 34 L17 77",Q,4);
                O(14,56,8,8,T,3);D(14,56,3,3,Red);
                F("M80 39 L86 37 87 51 79 51Z",W);Star(82,16,8,Gold);
                L("M8 24 H12 M71 11 H57",Sky,3.6);
            }
            void Moonship()
            {
                O(43,59,34,33,Q);
                D(41,58,30,30,"#FFD174");D(37,54,26,25,Lemon);
                D(25,61,8,8,Gold);D(32,44,5,5,Gold);D(49,78,4,4,Gold);
                L("M12 50 Q3 79 40 80 Q71 81 91 49",P,5);
                Move(62,39,1,37);
                S("M-8 19 Q-17 30 0 43 Q17 30 8 19Z",Orange,3);
                F("M-4 22 Q-9 30 0 36 Q9 30 4 22Z",Lemon);
                S("M-11 -2 Q-24 3 -23 28 L-8 19Z M11 -2 Q24 3 23 28 L8 19Z",P,3);
                Gloss("M0 -36 Q24 -17 13 22 H-13 Q-24 -17 0 -36Z",W,T);
                S("M-12 -19 Q-7 -31 0 -36 Q7 -31 12 -19Z",Red,3);
                O(0,-3,10,10,Q,2.7);D(0,-4,6,6,P);D(-2,-6,2.5,2.5,W);
                R(-13,16,26,8,3,Q,3);Pop();
                Star(19,18,10,P);Star(84,73,7,Gold);Star(39,17,5,Gold);
            }
            void Volcano()
            {
                S("M6 90 L11 80 24 69 34 36 H66 L74 63 85 72 94 91Z",Navy);
                F("M13 87 L27 72 37 44 47 44 31 79 20 86Z M65 64 L80 79 73 84Z","#77508B");
                Gloss("M33 37 Q32 24 16 23 Q24 13 39 23 Q31 13 42 6 Q50 24 56 16 Q63 3 73 12 Q59 29 72 21 L86 22 Q66 32 66 40Z",Lemon,P);
                S("M32 38 Q50 32 68 38 L75 62 Q68 68 61 56 Q59 52 56 61 L58 73 Q52 86 45 75 L45 55 Q42 49 39 55 L31 69 Q19 72 25 58Z",P,3);
                F("M31 45 Q44 39 65 43 L69 56 Q57 43 53 57 L50 69 49 53 Q43 41 31 58Z",Lemon);
                L("M32 84 L41 79 M68 80 L61 84",P,4);
                O(17,42,5,5,Orange,2.4);O(83,47,6,6,Gold,2.5);D(21,10,4,4,Red);D(81,9,3,3,Orange);
            }
            void Throne()
            {
                for(int i=0;i<2;i++){
                    Flip(i);
                    S("M18 70 L6 31 19 38 21 16 36 34 50 7 50 69Z",P,3.4);
                    F("M10 36 L23 44 20 55Z M23 22 L33 38 27 49Z",W);
                    L("M21 40 L31 58",Q,3);Pop();
                }
                Gloss("M28 63 L30 37 50 16 70 37 72 63Z",Q,Navy);
                S("M25 56 L75 56 84 74 H16Z",T);
                R(16,70,68,16,5,Q);R(10,84,80,8,4,P,3);
                for(int i=0;i<2;i++){
                    Flip(i);R(12,51,17,33,5,P,3.3);
                    S("M9 53 L20 41 32 53 20 65Z",Sky,3);F("M12 53 L20 45 20 56Z",W);
                    L("M17 67 V78",W,3);Pop();
                }
                for(int i=0;i<3;i++){
                    Move(50,39,1,60*i);L("M0 -11 V11",T,3.5);Pop();
                }
                S("M50 64 L60 74 50 84 40 74Z",P,2.8);Star(50,74,7,W);Star(78,12,7,Sky);
            }
            void Lightning()
            {
                R(21,81,58,11,5,Q);
                d.DrawEllipse(Fade(Q,P,55),Pen(Edge,3.6),new Point(50,44),36,36);
                D(54,49,26,25,Violet);
                L("M23 44 L34 39 31 31 43 40 M61 50 L72 55 71 46 80 46 M30 58 L34 54 39 60",T,3);
                S("M51 14 L30 48 H46 L39 70 70 34 55 36 64 14Z",Lemon,3);
                F("M54 17 L39 43 49 40 58 17Z",W);
                L("M25 30 Q30 22 38 20",W,4);
                S("M26 83 L13 61 39 74 50 64 61 74 87 61 74 83Z",Gold);
                S("M50 70 L59 80 50 90 41 80Z",P,2.6);
                Star(14,15,8,Sky);Star(85,17,8,Gold);Star(71,27,5);
            }
            void Robot()
            {
                Tube("M50 29 V12",Q,4);O(50,11,6,6,Gold,3);
                for(int i=0;i<2;i++){
                    Flip(i);
                    R(8,32,16,20,7,P,3);
                    Tube("M35 65 L15 72",Q,6);
                    O(15,72,9,9,T,3);D(15,72,4,4,P);
                    R(24,80,22,12,5,Q);L("M30 85 H39",Mint,3);Pop();
                }
                R(28,54,44,28,7,T);R(38,62,24,13,5,Q,2.7);
                O(50,68,5,6,null,2.4);Dot(d,50,68,5,5,null,P,2.7);
                Gloss("M15 36 Q15 19 30 19 H70 Q85 19 85 36 V46 Q85 60 70 60 H30 Q15 60 15 46Z",T,P);
                R(23,27,54,25,10,Q,3);
                Rect(32,33,8,13,4,P);Rect(60,33,8,13,4,P);
                L("M46 44 Q50 48 54 44",W,2.5);
                D(34,35,2,2,W);D(62,35,2,2,W);Star(83,13,7,Gold);
            }
            void Portal()
            {
                O(50,45,38,37,Q);O(50,45,32,31,P,3);
                O(50,45,26,26,Navy,2.8);
                L("M29 41 C38 20 70 26 64 47 C61 60 43 59 45 46 Q47 40 53 43",P,5.5);
                L("M29 52 Q39 72 61 62",Sky,3.5);
                Star(37,47,6,T);Star(58,36,6,Lemon);Star(50,45,5,W);
                for(int i=0;i<2;i++){
                    Flip(i);
                    S("M17 78 L6 59 16 52 28 70Z",P,3.2);
                    S("M9 48 L16 36 24 48 16 59Z",Mint,3);
                    Star(14,17,8,Gold);Pop();
                }
                Tube("M8 54 C14 82 82 51 92 25",Gold,2.9);
                O(90,27,5,5,Sky,2.6);
                S("M14 91 L20 76 35 70 H65 L80 76 86 91Z",Q);
                L("M25 84 H75",P,4.5);
                S("M50 69 L62 80 50 91 38 80Z",Mint,3);Star(50,79,6,W);
                S("M50 5 L61 15 50 25 39 15Z",Gold,3);F("M43 15 L50 9 57 15Z",W);
            }

        }
    }
}
