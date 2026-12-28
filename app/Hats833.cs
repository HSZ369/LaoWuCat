using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Each style draws into the 100-unit wardrobe square. Art.Decoration
        // freezes and reuses the result, so a painter lives for one cache fill.
        internal sealed class HatDrop833
        {
            const string Edge="#462E3B",Milk="#FFF7DE",Gold="#FFD052",Amber="#E59430",
                Red="#F94D5F",LeafGreen="#62C16D",Pine="#268064",Sky="#72D9FF",
                Navy="#314579",Blue="#508BE2",Blush="#FF92A1",Ice="#ECFEFF";
            readonly DrawingContext d;
            readonly string Main,Accent,Pale;

            HatDrop833(DrawingContext context,string main,string accent,string pale)
            {
                d=context;Main=main;Accent=accent;Pale=pale;
            }

            // The head meets the artwork at y = 50 + 100 * lift. Tassels,
            // cheek guards and ear pads are intentionally below this line.
            static readonly double[] lifts={
                .290,.280,.245,.290,.276,.280,.290,.235,.250,.270,
                .225,.168,.260,.238,.228,.263,.253,.290,.206,.261,
                .235,.280,.220,.247,.216,.247,.241,.256,.250,.250,
                .257,.255,.208,.240,.252,.209,.252,.270,.234,.273,
                .220,.270,.215,.176,.202,.271,.250,.216,.245,.226,
                .215,.151,.230,.178,.256,.217,.230,.236,.165,.262
            };
            internal static double Lift(int i){return lifts[i];}

            internal static void Paint(DrawingContext d,int i)
            {
                switch(i){
                    case 0: new HatDrop833(d,"#F9B733","#AF5025","#FFF0BC").Pancakes();break; // 黄油松饼帽
                    case 1: new HatDrop833(d,"#F3B15E","#AD5131","#FFE1BE").SteamBun();break; // 包子折边帽
                    case 2: new HatDrop833(d,"#FA5368","#228168","#D3F5DD").Watermelon();break; // 瓜皮遮阳帽
                    case 3: new HatDrop833(d,"#FFC836","#479658","#FFF0AE").Yuzu();break; // 青叶柚子帽
                    case 4: new HatDrop833(d,"#5BE2BB","#603B36","#C9F6E6").IceCream();break; // 薄荷双球筒
                    case 5: new HatDrop833(d,"#FD6783","#A73747","#FFD9E6").Frosting();break; // 奶油裱花帽
                    case 6: new HatDrop833(d,"#FFB039","#DE4D36","#FFE6CA").Ramen();break; // 温泉蛋汤帽
                    case 7: new HatDrop833(d,"#CB794B","#653847","#F9DDC5").Barista();break; // 咖啡师小帽
                    case 8: new HatDrop833(d,"#F95299","#5C9F43","#FCD7EB").Pitaya();break; // 火龙果绒冠
                    case 9: new HatDrop833(d,"#FC92C8","#9264D2","#FFDBF1").Confection();break; // 糖霜高礼帽
                    case 10: new HatDrop833(d,"#F65450","#338B57","#D7F2DC").Ladybird();break; // 红点瓢虫帽
                    case 11: new HatDrop833(d,"#FFD245","#448652","#FEF0BB").Daisies();break; // 雏菊花环
                    case 12: new HatDrop833(d,"#C68C4F","#84402D","#F4DEC5").Acorn();break; // 橡果小贝帽
                    case 13: new HatDrop833(d,"#8CC961","#334640","#DBEDCD").Panda();break; // 黑耳熊猫帽
                    case 14: new HatDrop833(d,"#FFBA23","#B66724","#FFECBA").Ginkgo();break; // 金扇发夹
                    case 15: new HatDrop833(d,"#65CB85","#196E65","#D5F8DD").Fern();break; // 蕨芽绒帽
                    case 16: new HatDrop833(d,"#F67E3B","#893D37","#FFE2C8").FoxPost();break; // 狐耳邮差帽
                    case 17: new HatDrop833(d,"#F99C6F","#637DAD","#FCE0D4").Snail();break; // 蜗壳小圆帽
                    case 18: new HatDrop833(d,"#CC8C4D","#557043","#E7EBC9").Antlers();break; // 苔花鹿角
                    case 19: new HatDrop833(d,"#F05645","#35556E","#FCE3DB").Crane();break; // 丹顶羽冠
                    case 20: new HatDrop833(d,"#60BEE9","#2D609B","#D7F0FF").PaperBoat();break; // 纸船水手帽
                    case 21: new HatDrop833(d,"#F3634E","#3975A3","#D7EBFF").Lighthouse();break; // 红白塔尖帽
                    case 22: new HatDrop833(d,"#FF8950","#B13448","#FFE4D6").Crab();break; // 小蟹钳帽
                    case 23: new HatDrop833(d,"#B77D5E","#337C92","#DBF3F2").Otter();break; // 圆耳海獭帽
                    case 24: new HatDrop833(d,"#AF89ED","#347CCD","#E8DEFF").Medusa();break; // 流光水母伞
                    case 25: new HatDrop833(d,"#57C0EB","#233D65","#D4F1FE").Penguin();break; // 企鹅绒绒帽
                    case 26: new HatDrop833(d,"#FF806E","#388FAB","#FFE1DA").Coral();break; // 绯红珊瑚簪
                    case 27: new HatDrop833(d,"#4584DC","#273784","#DCE6FF").Admiral();break; // 鲸尾船长帽
                    case 28: new HatDrop833(d,"#E79ADA","#7667B9","#F5E2FF").Scallop();break; // 珠贝王冠
                    case 29: new HatDrop833(d,"#AF62DD","#443D9A","#EAD5FF").Kraken();break; // 深渊章鱼盔
                    case 30: new HatDrop833(d,"#44B89A","#29605F","#CDEFE7").Postman();break; // 绿檐邮帽
                    case 31: new HatDrop833(d,"#FF9F59","#A4474D","#FFE8CE").Alarm();break; // 双铃闹钟帽
                    case 32: new HatDrop833(d,"#669AE6","#50468F","#DBE9FF").Scholar();break; // 翻页学士帽
                    case 33: new HatDrop833(d,"#FF88A1","#4364A0","#FFE0E7").Camera();break; // 镜头贝雷帽
                    case 34: new HatDrop833(d,"#835CEE","#31346D","#E4DAFF").Arcade();break; // 摇杆游戏帽
                    case 35: new HatDrop833(d,"#ED595E","#344976","#FFDDDC").Batter();break; // 球缝护耳帽
                    case 36: new HatDrop833(d,"#D08A44","#7A344D","#FADBC5").Violin();break; // 小提琴礼帽
                    case 37: new HatDrop833(d,"#37B7AA","#344866","#D9F1EC").Engine();break; // 火车烟囱帽
                    case 38: new HatDrop833(d,"#35D9DA","#8240A1","#DAF3FF").Racer();break; // 护目骑士盔
                    case 39: new HatDrop833(d,"#F65571","#753A91","#FFDFE5").Theatre();break; // 幕布绅士帽
                    case 40: new HatDrop833(d,"#56C9C0","#B64856","#D6F2EA").Kite();break; // 燕子风筝帽
                    case 41: new HatDrop833(d,"#79B843","#377344","#DDF2CD").Dumpling();break; // 竹叶粽帽
                    case 42: new HatDrop833(d,"#F4AC2B","#75813B","#FFEFC5").Osmanthus();break; // 桂花团簪
                    case 43: new HatDrop833(d,"#EA6657","#723D45","#FFE3D9").Earmuffs();break; // 毛球护耳
                    case 44: new HatDrop833(d,"#F1483F","#AE282E","#FFE3C5").Lantern();break; // 流苏宫灯帽
                    case 45: new HatDrop833(d,"#56BCAB","#2D737B","#D7F3EF").Celadon();break; // 青瓷盖碗帽
                    case 46: new HatDrop833(d,"#8CAEB0","#2E4359","#DBE6E4").JadeCap();break; // 白玉书生冠
                    case 47: new HatDrop833(d,"#EB6648","#30699C","#F8E7CF").Carp();break; // 风鲤小兜帽
                    case 48: new HatDrop833(d,"#F8C553","#6963BD","#F6E5C9").Moon();break; // 桂枝明月冠
                    case 49: new HatDrop833(d,"#E2B343","#1D887C","#FFF0C1").Qilin();break; // 麒麟独角冠
                    case 50: new HatDrop833(d,"#FF855E","#447DC1","#FFE4CF").Balloon();break; // 彩条飞行帽
                    case 51: new HatDrop833(d,"#F05D6D","#2766BF","#DCE4FF").Magnet();break; // 磁铁发箍
                    case 52: new HatDrop833(d,"#8397E8","#384984","#DDE6FF").Satellite();break; // 卫星天线帽
                    case 53: new HatDrop833(d,"#EC644F","#53749D","#DAF0FF").Pilot();break; // 飞翼护目帽
                    case 54: new HatDrop833(d,"#56BFEF","#3A418A","#D9E5FF").Astronaut();break; // 舷窗宇航盔
                    case 55: new HatDrop833(d,"#FF6935","#97264F","#FFDBBA").Volcano();break; // 火山岩角盔
                    case 56: new HatDrop833(d,"#8FE3FF","#3E76CA","#D9F6FF").Snowflake();break; // 六芒冰晶冠
                    case 57: new HatDrop833(d,"#AC78FF","#5335B5","#EBDAFF").Thunder();break; // 闪电魔法冠
                    case 58: new HatDrop833(d,"#44E2D9","#354E83","#C8F7F4").Circuit();break; // 量子机械耳
                    case 59: new HatDrop833(d,"#AE87FF","#51369D","#EAE2FF").Hourglass();break; // 沙漏星轨冠
                    default:throw new ArgumentOutOfRangeException("i");
                }
            }

            void P(string path,string top,string bottom=null,double w=3.6)
            {
                if(bottom==null)Shape(d,path,top,Edge,w);
                else d.DrawGeometry(Fade(top,bottom),Pen(Edge,w),G(path));
            }
            void F(string path,string top,string bottom=null)
            {
                if(bottom==null)Shape(d,path,top);
                else d.DrawGeometry(Fade(top,bottom),null,G(path));
            }
            void L(string path,string color=Edge,double w=3.2){Shape(d,path,null,color,w);}
            void Band(string path,string color,double w)
            {
                L(path,Edge,w+6.4);L(path,color,w);
            }
            void R(double x,double y,double w,double h,double radius,string c,double stroke=3.4)
            {
                Box(d,x,y,w,h,radius,c,Edge,stroke);
            }
            void O(double x,double y,double rx,double ry,string top,string bottom=null,double w=3.4)
            {
                if(bottom==null)Dot(d,x,y,rx,ry,top,Edge,w);
                else d.DrawEllipse(Fade(top,bottom,75),Pen(Edge,w),new Point(x,y),rx,ry);
            }
            void D(double x,double y,double r,string c){Dot(d,x,y,r,r,c);}
            void D(double x,double y,double rx,double ry,string c){Dot(d,x,y,rx,ry,c);}
            void Twin(Action draw)
            {
                draw();d.PushTransform(new MatrixTransform(-1,0,0,1,100,0));draw();d.Pop();
            }
            void Spark(double x,double y,double r,string c=White)
            {
                Place(d,x,y,r);
                F("M0 -1 Q.15 -.15 1 0 Q.15 .15 0 1 Q-.15 .15 -1 0 Q-.15 -.15 0 -1Z",c);d.Pop();
            }
            void Pearl(double x,double y,double r,string top,string bottom)
            {
                O(x,y,r,r,top,bottom,2.9);
                D(x-r*.31,y-r*.34,r*.27,r*.21,White);
            }
            void Star(double x,double y,double scale,string c=Gold,double angle=0)
            {
                Place(d,x,y,scale,angle);
                P("M0 -13 L4 -5 13 -4 7 3 8 12 0 8 -8 12 -7 3 -13 -4 -4 -5Z",Milk,c,2.9);
                D(-2,-3,1.7,White);d.Pop();
            }
            void Gem(double x,double y,double scale,string top,string bottom)
            {
                Place(d,x,y,scale);
                P("M0 -15 L11 -1 0 14 -11 -1Z",top,bottom,3.2);
                F("M0 -12 L0 2 -8 -1Z",White);F("M0 2 L8 -1 0 11Z",top);d.Pop();
            }
            void Leaflet(double x,double y,double scale,double angle,string tip=LeafGreen,string baseColor=Pine)
            {
                Place(d,x,y,scale,angle);
                P("M0 0 Q-20 -13 0 -34 Q20 -13 0 0Z",tip,baseColor,3.2);
                L("M0 -3 V-19",Milk,2.2);d.Pop();
            }
            void Blossom(double x,double y,double scale,string petals,string heart,int count=5,double angle=0)
            {
                Place(d,x,y,scale,angle);
                for(int k=0;k<count;k++){
                    d.PushTransform(new RotateTransform(k*360.0/count));
                    O(0,-10, count>6?5.4:7.6,10,petals,null,2.4);d.Pop();
                }
                O(0,0,7.7,7.7,Milk,heart,2.7);D(-2,-2,2,White);d.Pop();
            }
            void Smile(double x,double y,double gap)
            {
                D(x-gap,y,3.5,4.5,Edge);D(x+gap,y,3.5,4.5,Edge);
                D(x-gap-5,y+6,4.1,2.6,Blush);D(x+gap+5,y+6,4.1,2.6,Blush);
                Place(d,x,y,1);L("M-5 3 Q0 9 5 3",Edge,2.6);d.Pop();
            }

            // Breakfast and sweets
            void Pancakes()
            {
                O(50,74,43,14,"#FFE0A0",Main);
                O(50,63,43,15,Main,"#D57A26");
                O(50,51,43,16,"#FFE9A4",Main);
                O(50,41,42,16,Pale,"#FFD773");
                P("M17 41 C25 28 48 33 57 27 Q75 27 77 37 Q90 45 76 50 V63 C76 73 65 74 65 63 L65 53 Q55 58 44 52 V59 Q41 69 34 62 L33 51 Q15 53 17 41Z","#F8AB2D","#BA5420",3);
                L("M20 68 Q36 75 53 73 M19 80 Q34 86 52 84",Pale,2.8);
                P("M28 27 L55 17 70 29 V39 L44 48 28 38Z",Gold,"#FFB329",3);
                P("M28 27 L54 16 70 29 45 38Z","#FFFFD4","#FFEB7A",2.6);
                Pearl(71,22,10,"#7BB6FA",Navy);Pearl(83,31,7,"#A6A0F2",Navy);
                L("M18 44 L24 41 M49 44 L57 41",Milk,3);
                Spark(18,19,9,Main);
            }

            void SteamBun()
            {
                L("M33 24 C26 16 38 14 34 8 M65 23 C58 15 69 14 66 9","#C98D6A",4.4);
                P("M10 65 Q7 43 31 32 L40 22 49 25 59 21 68 32 Q94 43 90 63 Q83 86 50 83 Q15 86 10 65Z","#FFFDF1",Pale);
                L("M36 32 Q24 41 24 53 M44 32 Q37 41 38 48 M53 31 L59 46 M62 32 Q76 45 75 51","#CE8764",3);
                L("M41 25 Q50 33 59 24",Accent,3);
                Smile(50,58,16);
                P("M8 64 Q44 81 92 64 L88 79 Q50 95 12 79Z",Main,"#DC7A36");
                L("M23 74 V79 M37 77 V83 M51 78 V85 M66 77 V83 M79 73 V78",Accent,3);
                L("M15 70 L28 74 M51 76 L62 75",Pale,2.6);
            }

            void Watermelon()
            {
                O(48,20,8,6,Accent);
                P("M11 63 Q16 19 49 21 Q86 19 90 63Z","#79D68C",Accent);
                L("M31 55 Q28 39 43 26 M70 56 Q75 39 58 26 M50 25 V48",Accent,6.5);
                P("M9 63 Q19 24 49 29 Q75 26 85 59 Q47 81 9 63Z",Pale);
                P("M16 58 Q28 32 48 34 Q72 33 78 57 Q51 72 16 58Z","#FF8E90",Main,2.4);
                F("M31 47 Q25 56 33 55 Q37 53 31 47Z M46 42 Q39 53 46 52 Q52 51 46 42Z M62 45 Q55 56 64 55 Q68 53 62 45Z",Edge);
                P("M10 60 Q45 69 83 55 L94 66 Q78 90 25 79 Q5 76 10 60Z","#92E786",Accent);
                L("M24 68 Q45 75 81 63",Pale,3.7);
                L("M24 47 Q30 37 39 35",Milk,3);
                D(16,35,3.5,Milk);
            }

            void Yuzu()
            {
                P("M50 35 Q18 35 12 15 Q36 5 50 27 Q60 10 82 15 Q83 33 50 35Z","#ADE977",Accent);
                L("M24 19 L50 32 72 20","#347A47",3.3);
                P("M42 26 Q49 20 58 26 C82 28 93 46 89 64 C84 85 65 91 50 88 C20 94 7 73 11 51 Q13 32 42 26Z",Pale,Main);
                L("M24 47 Q26 38 38 36",White,5);
                D(22,53,2.4,White);
                D(64,77,2.4,Amber);D(70,72,2.6,Amber);D(76,68,1.9,Amber);
                Smile(47,60,14);
                Blossom(76,33,.77,White,Amber,5,12);
            }

            void IceCream()
            {
                Band("M58 43 L78 19",Milk,8);
                L("M72 21 L78 26 M66 29 L73 34",Accent,4);
                P("M25 51 H75 L59 86 Q50 96 41 86Z","#FFDA86","#DE8537");
                L("M33 59 L56 83 M45 56 L63 74 M40 76 L58 57 M46 85 L66 63","#A45A32",2.6);
                O(58,45,26,21,"#9A6256",Accent);
                P("M13 47 Q15 25 37 28 Q60 26 65 46 L76 45 Q85 47 81 56 Q78 62 68 59 Q59 69 49 58 Q36 66 28 57 Q16 63 12 56Z",Pale,Main);
                O(43,30,23,20,Pale,Main);
                L("M26 27 Q30 17 40 17",White,4);
                L("M48 21 L54 24 M33 36 L38 39 M48 44 L55 39 M22 49 L28 48 M67 47 L71 52",Accent,4);
                D(63,36,2.6,White);Spark(17,17,8,Gold);
            }

            void Frosting()
            {
                P("M17 54 Q10 84 30 84 Q48 95 72 83 Q91 83 84 55Z",Main,Accent);
                L("M28 66 L32 80 M42 69 V85 M57 68 V85 M71 64 L68 81",Pale,3.5);
                P("M11 51 C2 43 18 35 30 40 Q16 29 40 22 Q49 19 46 10 Q70 15 66 31 Q83 31 78 45 Q97 46 91 60 Q87 70 73 64 Q67 73 55 65 Q44 74 31 65 Q18 72 10 63 Q6 58 11 51Z",Milk,"#FFD9EC");
                L("M43 28 Q58 32 65 29 M24 39 Q48 49 72 39 M12 52 Q33 60 50 53",Blush,3.5);
                P("M77 64 Q60 63 56 51 Q54 37 67 35 Q79 24 90 39 Q94 49 77 64Z","#FF899C",Main,3.2);
                P("M61 36 L60 25 68 29 75 22 77 31 87 31 78 39Z",LeafGreen,Pine,2.8);
                D(64,46,2.2,Milk);D(77,45,2.2,Milk);D(73,54,2,Milk);
                L("M21 46 L25 48 M40 34 L43 36",Blue,3.4);
                Pearl(27,25,5.5,Pale,Main);
            }

            void Ramen()
            {
                Band("M33 49 L78 17",Accent,3.5);Band("M40 53 L89 25","#9E4824",3.6);
                R(31,77,38,11,5,Accent);
                P("M7 49 Q11 82 50 83 Q88 82 93 49Z",Milk,Main);
                O(50,48,43,15,Pale);
                D(50,49,38,10,"#DE712D");
                P("M14 48 L20 21 42 24 39 50Z",Pine,"#195853",3);
                L("M23 42 L25 29 M32 43 L34 29","#90CC7D",3);
                L("M28 50 Q40 42 51 51 T71 48 M37 56 Q44 50 51 54 T65 55",Gold,3);
                P("M46 45 C38 34 47 18 61 21 C72 19 85 25 83 37 Q83 53 65 51 Q53 54 46 45Z",White,Pale,3.1);
                O(65,36,11,10,Gold,"#FA811A",2.6);
                D(62,32,3.5,2.2,Milk);D(34,44,4,LeafGreen);D(42,40,3,LeafGreen);
                L("M18 62 Q50 76 82 62",Accent,4.4);
                L("M32 71 L35 75 39 73 M61 73 L65 75 68 71",Accent,2.8);
            }

            void Barista()
            {
                Band("M45 32 Q44 21 37 13",Accent,5.5);
                P("M13 62 C-1 48 10 31 36 24 Q73 9 91 41 Q101 56 77 67Z","#F3B37A",Main);
                L("M18 47 Q22 36 38 32 M46 29 L51 28",Pale,4);
                P("M16 59 Q49 67 84 53 L84 72 Q51 89 16 75Z",Main,Accent);
                L("M23 69 Q40 75 60 68",Pale,3);
                d.PushTransform(new RotateTransform(-38,67,49));
                O(67,49,19,23,Milk,"#E4A05D",3.4);
                O(67,49,13,17,"#B86238",Accent,2.7);
                L("M66 34 C56 48 77 50 66 63",Pale,3.4);
                d.Pop();
                L("M24 55 L34 57 M38 55 L43 55",Accent,3);
            }

            void Pitaya()
            {
                Twin(delegate{
                    P("M41 77 Q13 78 8 47 Q17 50 22 47 Q12 34 20 20 Q37 30 45 44Z","#B5E975",Accent);
                });
                P("M32 41 Q27 21 51 8 Q72 20 65 40Z","#BCF27D",Accent);
                P("M14 58 Q10 33 29 20 Q32 36 48 29 Q66 31 72 19 Q91 38 86 57 L75 75 Q48 96 24 78Z","#FF8ABA",Main);
                P("M19 63 Q25 41 51 43 Q74 41 81 63 Q71 85 50 85 Q29 85 19 63Z",White,Pale,3.4);
                L("M33 59 L34 61 M41 68 L42 70 M49 52 V55 M51 63 V66 M62 69 L63 67 M69 59 L68 61",Edge,3.6);
                Twin(delegate{
                    P("M32 79 Q11 78 9 62 Q23 67 31 63 Q43 76 51 81 Q43 88 32 79Z","#FF82BD",Main,3);
                });
                Twin(delegate{F("M13 65 Q20 70 29 65 L23 73Z",Accent);});
                Spark(37,37,7);
            }

            void Confection()
            {
                Band("M28 57 L15 24 Q10 10 22 11 Q30 11 29 20",Milk,7);
                L("M14 20 L20 16 M15 30 L21 26 M20 40 L25 35",Red,4);
                P("M25 30 H78 L74 73 Q50 85 27 74Z",Main,Accent);
                L("M38 40 L40 66 M54 40 V66 M67 39 L66 64",Pale,4);
                P("M20 25 Q50 12 81 24 L83 35 Q80 44 70 39 Q65 53 57 45 L56 38 Q47 36 46 44 Q41 53 34 45 L32 37 Q17 42 20 25Z",White,Pale);
                P("M11 70 Q50 79 89 68 Q97 69 92 78 Q50 96 8 79 Q4 70 11 70Z",Main,Accent);
                P("M26 59 Q52 64 75 58 L75 71 Q49 81 26 71Z",Gold,"#F3993A",3);
                Pearl(75,22,12,Milk,Main);
                L("M67 20 Q77 10 81 19 Q85 29 74 28 Q69 26 74 22",Accent,3);
                Star(51,67,.97,Main);
                D(35,25,3,Red);D(49,24,3,Sky);D(63,28,3,Gold);
            }

            // Forest and garden
            void Ladybird()
            {
                P("M8 63 Q17 43 52 47 Q82 49 93 70 Q78 90 48 85 Q20 84 8 63Z",Pale,Accent);
                L("M15 67 Q44 69 71 80 M70 78 L82 68 M30 71 L27 78",Pine,3);
                Twin(delegate{
                    L("M43 32 Q36 15 22 14",Edge,4.6);
                    O(22,14,5.2,5.2,Navy);
                });
                P("M12 55 C11 10 86 7 88 53 Q85 76 51 75 Q18 78 12 55Z","#FF9180",Main);
                L("M50 23 V62",Edge,3.5);
                Twin(delegate{
                    D(36,37,6,Edge);D(25,53,6.7,Edge);D(40,57,4.5,Edge);
                });
                L("M20 42 Q22 34 29 31",White,3.5);
                P("M31 72 Q31 54 51 54 Q69 54 69 72 Q51 83 31 72Z","#594356",Edge,3.2);
                D(43,66,3,4,White);D(57,66,3,4,White);
            }

            void Daisies()
            {
                O(50,56,39,17,"#BDE17E",Accent);
                F("M19 49 Q49 29 81 49 Q51 61 19 49Z",Accent);
                Twin(delegate{
                    Leaflet(30,51,1.05,-35,"#C4E46E",Accent);
                    Leaflet(43,64,1.08,-103,"#C4E46E",Accent);
                    Leaflet(49,48,.92,-15,LeafGreen,Accent);
                    Blossom(21,52,.81,White,Main,7);
                    Blossom(36,36,.73,Pale,Main,6);
                });
                Blossom(50,55,1.21,White,Main,8,20);
                D(49,54,4.8,Main);
                Twin(delegate{D(26,73,3.4,Gold);D(34,74,2,Milk);});
            }

            void Acorn()
            {
                d.PushTransform(new RotateTransform(-16,50,50));
                P("M20 43 Q17 73 38 82 L46 85 51 91 57 85 Q83 80 81 43Z","#EFAF57",Main);
                L("M30 52 Q27 63 36 70",Pale,4.5);
                L("M65 66 Q62 73 55 76",Accent,3.1);
                Band("M50 33 Q48 16 62 12",Accent,6);
                P("M10 45 Q15 20 46 20 Q80 18 90 46 Q95 61 50 54 Q5 62 10 45Z","#C97948",Accent);
                L("M24 33 L40 50 M40 26 L63 50 M60 27 L79 46 M21 49 L40 27 M41 50 L60 27 M63 49 L76 37",Main,3);
                P("M12 45 Q47 38 88 45 L86 56 Q50 49 14 56Z",Pale,Main,3);
                d.Pop();
                P("M53 25 Q48 9 32 13 Q21 5 12 17 Q21 34 36 28 Q47 32 53 25Z","#B0D878",Pine,3);
                L("M23 18 L49 24",Pine,2.6);
            }

            void Panda()
            {
                Twin(delegate{
                    O(20,32,14,15,"#48675C",Accent);
                    D(20,32,7.2,Edge);
                });
                P("M10 69 Q7 49 21 35 C35 18 64 15 82 37 Q94 50 89 70 Q72 88 50 84 Q22 88 10 69Z",White,Pale);
                Twin(delegate{
                    d.PushTransform(new RotateTransform(29,30,53));
                    O(30,53,10,13,Accent,Edge,2.8);
                    D(31,50,3,White);d.Pop();
                    D(25,69,5,3.1,Blush);
                });
                F("M44 59 Q50 55 56 59 Q55 63 50 64 Q45 63 44 59Z",Edge);
                L("M50 63 Q46 69 42 65 M50 63 Q54 69 58 65",Edge,2.6);
                P("M11 72 Q48 82 89 71 L85 80 Q50 90 15 80Z",Main,Accent,3);
                P("M55 28 Q67 10 83 16 Q76 30 55 28Z M53 28 Q46 11 62 10 Q68 14 53 28Z","#BAEC66",Main,2.8);
                L("M49 33 L72 21",Accent,2.6);
            }

            void Ginkgo()
            {
                Band("M14 81 Q41 52 84 34",Accent,8);
                L("M13 80 L25 69 M72 40 L81 36",Gold,3.2);
                P("M46 62 Q38 47 12 37 L6 25 Q20 13 35 14 L42 20 43 11 Q58 8 67 20 L61 32 Q47 39 46 62Z",Pale,Main);
                L("M19 26 L42 50 M30 23 L43 46 M53 20 Q45 32 44 49",Amber,2.6);
                P("M43 65 Q59 55 66 31 Q81 26 91 35 L85 43 94 44 Q95 56 86 67 Q64 60 43 65Z","#FFE379","#EE871C");
                L("M53 60 L78 39 M58 60 L83 53",Pale,3);
                Band("M50 62 V80",Accent,3);
                Pearl(50,81,8,Pale,Gold);
                Pearl(46,61,10,Milk,"#63DFBA");Spark(76,19,8,Gold);
            }

            void Fern()
            {
                Band("M46 51 C62 32 58 12 41 12 C23 12 22 32 35 32 Q44 32 40 24",Main,9);
                L("M29 21 Q32 13 41 14",Pale,2.8);
                Leaflet(57,43,1,38,"#CAF887",Accent);
                Leaflet(61,46,.87,69,"#D5F871",Accent);
                P("M10 64 Q9 50 20 49 Q22 34 39 38 Q53 26 65 42 Q79 34 85 52 Q95 57 86 71 Q66 84 15 76Z","#A3E888",Accent);
                P("M10 70 Q47 61 90 70 L87 81 Q50 90 13 81Z",Main,Accent);
                L("M22 71 L24 80 M34 69 L36 81 M48 70 V82 M62 70 V81 M75 72 L73 81",Pale,3.3);
                L("M17 59 L24 56 M34 47 L40 53 46 47 M53 54 L59 59 65 53",Pale,3.4);
                Pearl(78,62,11,Ice,"#43B3DC");Pearl(17,41,6,Milk,Main);
            }

            void FoxPost()
            {
                Twin(delegate{
                    P("M14 53 Q7 30 18 15 Q36 19 44 36Z",Main,Accent);
                    P("M18 40 L22 24 Q31 29 34 37Z",Milk,Blush,2.6);
                    F("M15 27 L19 17 28 22 20 21Z",Edge);
                });
                P("M10 60 Q9 28 49 28 Q88 26 90 60 Q67 73 50 69 Q23 72 10 60Z","#FFB751",Main);
                L("M27 42 Q40 31 60 35",Pale,4);
                P("M10 54 Q29 64 53 62 Q74 61 90 54 L87 69 Q51 78 13 69Z",Accent);
                P("M13 67 Q47 74 87 67 Q79 83 52 84 Q21 84 13 67Z",Main,Accent);
                L("M24 74 Q45 85 70 76",Gold,3);
                R(33,43,34,23,4,Milk,3);
                L("M35 46 L50 56 65 46 M35 63 L45 54 M65 63 L55 54",Accent,2.6);
                O(50,56,5,5,Red,null,2.4);
            }

            void Snail()
            {
                Band("M23 66 Q9 59 18 38 M23 65 Q27 50 36 41",Accent,4);
                O(17,35,6.4,7,Ice);O(37,39,6,6.5,Ice);D(18,35,3,Edge);D(37,39,3,Edge);
                P("M34 70 C25 51 27 17 57 12 C90 9 96 39 84 64 Q79 81 44 79Z",Pale,Main);
                L("M42 63 C25 39 47 15 68 24 C90 34 77 61 59 57 Q43 53 49 40 Q54 31 63 39 Q67 43 61 46","#A7474C",5.2);
                L("M42 28 Q47 19 60 18",White,3.6);
                P("M6 66 Q6 52 23 54 Q35 55 37 68 L72 67 90 62 Q96 62 92 71 Q82 85 53 85 Q9 92 6 66Z",Ice,"#93B9EB");
                L("M14 65 Q21 73 27 65 M50 77 Q63 79 76 74",Accent,3.1);
                D(28,62,3.8,2.2,Blush);
                Blossom(78,28,.62,Milk,Gold);
            }

            void Antlers()
            {
                Twin(delegate{
                    Band("M40 67 Q22 49 24 20 M24 40 Q12 38 11 24 M26 49 Q38 38 37 31","#BF7541",7.7);
                    L("M23 34 V21 M12 26 Q13 34 19 35",Gold,2.5);
                    P("M34 74 Q9 73 7 52 Q30 51 34 74Z",Pale,Main);
                    L("M15 58 L29 69",Accent,3);
                    Leaflet(41,69,.8,-14,"#BDE98C",Accent);
                });
                P("M16 71 Q50 60 84 71 Q77 82 50 81 Q23 82 16 71Z","#AECC74",Accent);
                Twin(delegate{
                    Blossom(32,65,.59,Milk,Amber);
                    D(15,44,3.4,Gold);
                });
                Blossom(50,65,.81,"#FFA790",Gold);
                Pearl(50,81,6,White,Gold);
                Spark(50,20,8,Gold);
            }

            void Crane()
            {
                Twin(delegate{
                    P("M44 72 Q16 70 9 53 L17 54 Q6 43 6 32 L16 37 Q10 24 13 14 Q36 24 46 55Z",Ice,"#9DD5E7");
                    F("M11 24 Q14 41 32 50 L20 33Z M8 36 Q16 54 30 55Z M13 56 Q18 63 30 64Z",Accent);
                    L("M22 31 Q27 44 37 48 M26 51 L37 57",White,3.1);
                });
                P("M48 71 Q37 68 39 57 Q41 49 51 43 Q61 35 51 29 Q43 37 35 26 Q32 17 42 13 Q60 7 66 29 Q70 41 57 52 Q54 62 64 65Z",White,"#ABD7E4");
                P("M40 21 Q34 13 44 10 Q55 6 58 17Z",Main,"#D33449",2.9);
                P("M37 20 L18 28 38 27Z",Gold,Amber,2.6);
                D(42,23,2.3,Edge);
                L("M49 28 Q65 37 47 49 Q41 54 45 60",Accent,4);
                P("M11 75 Q11 65 22 66 Q25 56 38 63 Q53 52 64 64 Q76 59 79 69 Q93 63 91 78 Q52 93 11 79Z",Ice,Accent);
                L("M19 74 Q25 79 33 74 Q45 66 34 66 M78 75 Q60 82 63 69 Q68 65 71 70",Sky,2.8);
                Gem(50,74,1,Gold,Main);
            }

            // At sea
            void PaperBoat()
            {
                L("M49 52 V11",Edge,4);
                P("M49 11 L78 18 50 29Z",Red,"#C93653",3);
                P("M16 59 L46 28 Q49 25 53 28 L85 59Z",White,Pale);
                F("M50 29 L78 58 51 59Z",Main);
                L("M48 32 L28 61",White,3);
                P("M6 44 L50 61 94 44 77 78 Q50 86 23 78Z",White,Main);
                P("M6 44 L37 57 19 68Z M94 44 L63 57 81 68Z",Main,Accent,2.8);
                L("M24 72 Q50 81 76 72",Accent,4.2);
                D(49,61,13,Accent);O(49,55,3.5,3.5,Pale,null,2);
                L("M49 59 V68 M41 63 Q49 73 57 63",Milk,2.5);
                Spark(21,29,7,Main);
            }

            void Lighthouse()
            {
                F("M8 31 L40 35 40 41 5 46Z M92 31 L60 35 60 41 95 46Z",Gold,"#FFF6B8");
                P("M36 38 H64 L73 81 H27Z",White,Pale);
                F("M37 42 L62 40 65 52 33 62Z M31 70 L66 60 69 73 30 80Z",Main,"#D23D45");
                R(34,22,32,21,2,Gold,3.1);
                R(29,38,42,7,3,Accent,2.8);
                L("M42 25 V36 M58 25 V36",Edge,2.6);
                Spark(50,31,6);
                P("M27 25 Q31 16 45 14 L50 7 55 14 Q69 16 73 25Z",Main,"#B73F4A",3.4);
                O(50,62,6.2,7,Accent);
                L("M48 60 L50 58",White,2.5);
                P("M6 78 Q14 64 27 73 Q34 81 44 74 Q57 66 68 76 Q77 82 92 70 Q99 85 76 88 L22 88 Q7 88 6 78Z",Ice,Accent);
                L("M14 79 Q21 75 26 80 T42 81 M54 77 Q61 76 66 81",Sky,3);
            }

            void Crab()
            {
                Twin(delegate{
                    Band("M31 62 Q13 63 17 40",Accent,5);
                    Band("M28 69 L15 73 11 80",Main,4.6);
                    P("M20 47 C-2 43 6 14 19 13 L18 28 30 17 Q42 34 20 47Z","#FFB953",Main);
                    L("M11 29 Q9 36 15 39",Milk,3.4);
                    L("M40 51 L37 34",Edge,5);
                    O(37,36,8.5,9.5,White);D(39,36,3.8,Edge);D(40,34,1.3,White);
                });
                P("M18 66 C16 38 84 38 82 66 Q82 84 50 84 Q18 84 18 66Z","#FFBF75",Main);
                L("M28 59 Q45 50 57 54",Pale,3);
                L("M42 66 Q50 76 58 66",Accent,3.4);
                D(31,67,6,3.8,"#F8705D");D(69,67,6,3.8,"#F8705D");
                L("M43 78 Q50 80 57 78",Pale,2.8);
            }

            void Otter()
            {
                Twin(delegate{O(20,32,13,14,"#E9AD76",Main);D(20,32,7,"#854F40");});
                P("M8 65 Q7 21 51 21 Q91 19 92 64 Q88 85 50 83 Q14 85 8 65Z","#E2AB75",Main);
                P("M17 61 Q18 37 41 40 Q51 42 60 40 Q83 37 84 61 Q80 80 50 77 Q18 81 17 61Z",Milk,"#F2D6B5",2.8);
                Twin(delegate{
                    D(33,52,4,4.6,Edge);D(32,51,1.5,White);D(26,61,4.2,3,Blush);
                    L("M20 62 L8 58 M20 65 L10 69",Edge,2.5);
                });
                F("M43 54 Q50 50 57 54 Q58 60 50 61 Q42 60 43 54Z",Edge);
                L("M43 63 Q46 68 50 61 Q54 68 57 63",Edge,2.7);
                P("M12 69 Q50 79 88 69 L83 81 Q50 92 17 81Z",Sky,Accent,3.1);
                P("M50 87 L39 76 Q38 69 44 71 Q50 65 56 71 Q63 69 61 76Z",Pale,Sky,2.7);
                L("M46 74 L49 81 M54 74 L51 81",Accent,1.8);
            }

            void Medusa()
            {
                Twin(delegate{
                    Band("M17 52 C14 66 11 68 21 78 Q25 84 18 87",Sky,4.6);
                    Band("M39 60 C23 68 44 74 34 83",Main,6);
                    Pearl(18,87,5.5,Ice,Sky);
                });
                P("M7 56 C9 25 34 12 49 13 C68 10 90 29 93 56 Q91 68 78 63 Q68 76 53 66 Q43 75 34 68 Q21 74 17 63 Q5 67 7 56Z",Pale,Main);
                F("M18 49 C16 29 42 15 51 18 Q24 27 28 46Z M72 47 Q65 20 56 18 Q79 26 83 49Z","#FAF6FF");
                L("M11 54 Q23 62 32 52 Q43 61 54 53 Q67 61 77 53 L89 55",Accent,4);
                D(31,38,3.4,White);D(42,29,2.8,White);Spark(57,34,11);Spark(67,44,5);
                L("M21 62 Q24 67 28 63 M36 61 Q43 68 49 62 M58 62 Q67 68 74 61",Ice,2.9);
                Gem(51,70,.7,Milk,Sky);
            }

            void Penguin()
            {
                P("M13 70 Q7 30 37 21 L34 12 Q47 10 52 18 Q60 9 69 14 L64 23 Q94 32 86 70 Q71 82 51 81 Q29 83 13 70Z","#45668D",Accent);
                P("M22 69 C12 45 28 20 50 39 C73 20 89 45 78 69 Q45 86 22 69Z",White,Pale,3.3);
                Twin(delegate{
                    D(35,49,4,5,Edge);D(34,47,1.5,White);
                    D(29,57,6,3,Blush);
                    P("M11 52 Q16 43 22 54 L27 75 Q22 91 10 80 Q1 69 11 52Z",Ice,Main,3.1);
                    L("M13 62 V72",White,3);
                });
                P("M41 55 Q50 48 59 55 Q59 62 50 65 Q41 62 41 55Z",Gold,"#FD8A32",2.8);
                R(19,68,62,16,8,Main);
                L("M28 73 V79 M38 73 V79 M62 73 V79 M72 73 V79",Pale,3);
                Spark(50,76,7);
            }

            void Coral()
            {
                Band("M21 86 L74 36 M37 87 L80 41",Gold,4);
                string coral="M35 70 Q54 50 44 14 M47 39 Q25 41 24 19 M26 32 L12 29 M46 29 L58 20 58 13 M47 53 Q75 51 74 19 M69 39 L87 32 88 25";
                Band(coral,Main,9.2);
                L("M24 22 Q24 37 37 38 M44 15 L45 31 M72 27 Q74 42 60 46",Pale,2.8);
                P("M18 73 Q8 66 9 53 Q29 55 35 69 Q43 48 56 54 Q53 74 33 79Z",Pale,Accent,3.2);
                P("M56 77 Q67 52 91 53 Q85 71 56 77Z",Sky,Accent,3.2);
                Pearl(34,70,12,White,"#F4AEC5");
                Star(58,65,1.16,Gold,15);
                Pearl(74,59,6.6,Ice,Pale);Spark(85,76,8,Main);
            }

            void Admiral()
            {
                P("M17 63 Q-3 44 12 34 Q44 18 83 31 Q104 39 83 63Z",White,Pale);
                P("M17 56 Q50 49 83 56 L82 72 Q50 77 18 72Z",Main,Accent);
                P("M11 68 Q50 75 89 68 Q79 87 50 86 Q21 87 11 68Z",Navy,Accent);
                L("M22 75 Q49 85 78 75",Gold,3.1);
                Twin(delegate{
                    P("M44 49 L20 39 Q21 55 43 55Z",Milk,Gold,2.8);
                    D(23,63,3.2,Gold);
                });
                P("M42 52 Q44 38 31 31 Q20 24 23 10 Q39 10 50 23 Q61 10 77 10 Q80 24 69 31 Q56 38 58 52Z",Sky,Main);
                L("M30 16 Q36 29 47 31 M70 16 Q64 29 53 31",Pale,3);
                O(50,54,12,12,Gold,Amber,2.8);
                L("M50 47 V60 M43 55 Q50 65 57 55",Accent,3);D(50,48,2,Milk);
            }

            void Scallop()
            {
                P("M28 71 Q6 50 9 35 Q11 26 23 26 Q26 15 38 18 C42 6 58 6 62 18 Q74 15 77 26 Q89 26 91 35 Q94 50 72 71Z",Pale,Main);
                Twin(delegate{
                    F("M12 37 Q13 30 23 29 L45 66Z M27 26 Q30 17 39 22 L45 54Z",Milk,"#FF97BD");
                    L("M23 28 Q29 45 45 62 M38 19 L45 50",Accent,2.8);
                    P("M44 70 Q17 69 6 51 Q7 78 30 82 L45 82Z",Gold,Accent,3);
                });
                P("M20 72 Q50 86 80 72 L75 82 Q50 94 25 82Z",Gold,Amber,3);
                Twin(delegate{Pearl(20,69,6.5,White,Pale);});
                L("M50 16 V38",White,4);
                O(50,60,22,22,Gold,Main);Pearl(50,59,17.7,White,"#B7CDFF");
                Spark(43,51,9);Spark(74,23,8);D(56,67,3,Milk);
            }

            void Kraken()
            {
                Twin(delegate{
                    string arm="M41 58 Q35 94 18 78 Q5 66 18 55 Q26 51 27 61";
                    Band(arm,Main,9);
                    L("M15 68 Q14 58 19 58 M22 78 L28 79",Pale,3.1);
                    D(32,77,2.4,Milk);
                });
                P("M18 56 C4 9 97 -2 83 56 Q77 76 52 70 Q21 73 18 56Z",Main,Accent);
                L("M25 38 Q32 20 48 19","#D690FF",4.5);
                Twin(delegate{
                    P("M46 55 Q28 61 23 40 Q33 40 46 55Z",Gold,"#FA683D",2.8);
                    P("M17 33 L37 38 50 48 44 56 Q20 43 17 33Z",Pale,Main,2.7);
                    Band("M40 65 Q27 83 39 87",Main,7);
                });
                P("M50 30 L63 44 57 61 50 77 43 61 37 44Z",Accent,"#2A234F",3);
                Gem(50,44,.95,Ice,"#30E3CF");
                Pearl(50,66,8,Gold,Amber);D(50,66,3.8,Edge);
                Spark(77,19,8,Gold);
            }

            // Around town
            void Postman()
            {
                P("M14 59 Q0 45 15 35 L51 16 Q55 13 62 17 L89 29 Q98 33 89 46 L82 58Z","#83E5B0",Main);
                L("M18 42 L47 26 M55 23 L59 23",Pale,3.5);
                P("M15 55 Q47 47 83 54 L82 72 Q51 80 16 68Z",Main,Accent);
                P("M16 67 Q53 65 81 60 Q95 63 94 73 Q70 88 32 81 Q23 79 16 67Z",Main,Accent);
                L("M30 74 Q54 81 85 70",Gold,3.4);
                Band("M21 60 Q45 68 75 58",Gold,3.5);
                O(21,59,4.8,5,Gold,null,2.4);O(76,57,4.8,5,Gold,null,2.4);
                P("M27 34 L57 31 59 50 29 54Z",Milk,Gold,3);
                L("M29 36 L44 43 56 33 M31 52 L40 42 M57 49 L49 41",Accent,2.4);
                D(44,43,3.6,Red);
                L("M67 38 L81 36 M66 44 L76 43",Accent,3.4);
            }

            void Alarm()
            {
                Twin(delegate{
                    Band("M34 65 L26 82",Accent,5);
                    Band("M33 36 L23 23",Accent,5);
                    P("M7 32 Q6 17 19 12 Q30 7 37 17 L12 38Z",Gold,Main);
                    L("M13 24 L20 17",Pale,3);
                });
                Band("M50 29 V13",Accent,4);
                R(43,9,14,7,3,Main,3);
                O(50,52,34,34,"#FFDB83",Main);
                O(50,52,27,27,White,Pale,3);
                for(int j=0;j<12;j++){
                    d.PushTransform(new RotateTransform(j*30,50,52));
                    D(50,30,j%3==0?2.5:1.35,Accent);d.Pop();
                }
                L("M38 40 L50 52 66 41",Edge,5.3);
                L("M50 52 L56 69",Red,2.2);
                O(50,52,4.8,4.8,Main,null,2.4);
                Spark(82,59,7.5,Milk);
            }

            void Scholar()
            {
                Band("M17 32 V67",Gold,4.2);
                P("M17 58 Q5 70 9 85 L25 85 Q30 71 17 58Z",Gold,Amber,3.1);
                L("M15 70 L14 80 M19 72 L21 80",Milk,2.1);
                P("M24 41 H78 L77 71 Q48 84 23 71Z",Main,Accent);
                L("M30 68 Q49 78 70 68",Gold,3.3);
                P("M6 35 L51 14 94 35 50 58Z",Main,Accent);
                P("M12 34 L31 21 Q40 21 49 27 Q55 20 69 20 L89 33 52 47 46 47Z",Milk,Pale,3);
                P("M16 29 L33 13 Q42 13 49 26 Q56 11 69 12 L85 28 Q61 27 50 42 Q38 29 16 29Z",White,Milk,3);
                L("M49 26 L50 40 M28 24 Q37 23 43 29 M59 27 L69 21",Main,2.5);
                P("M61 37 L68 34 73 49 67 47 64 53Z",Red,null,2.6);
            }

            void Camera()
            {
                Band("M63 26 L69 13",Accent,5.5);
                P("M12 66 C-3 44 20 17 54 21 Q87 25 93 45 Q100 62 73 66Z","#FFC3C5",Main);
                L("M19 43 Q23 33 39 31",Milk,4.5);
                R(20,61,63,18,7,Accent,3.6);
                L("M29 73 H70",Pale,3.1);
                R(29,37,40,27,4,Milk,3);
                P("M47 38 L52 31 H68 L74 38Z",Accent,null,2.6);
                R(24,42,58,27,5,Main,3.1);
                R(28,48,13,8,2,Gold,2.6);
                D(75,49,2.8,Red);
                O(57,54,19,19,Milk,Pale);
                O(57,54,13.4,13.4,Sky,Accent,3);
                D(58,56,8.1,Edge);D(53,49,4,White);Spark(64,59,4.5);
            }

            void Arcade()
            {
                Band("M37 49 L30 25",Pale,7.3);
                Pearl(28,23,14,"#FF97AC","#EB3E58");
                P("M9 54 L24 41 H78 L92 55 89 77 Q51 90 11 77Z",Main,Accent);
                P("M9 54 L24 41 H77 L92 55 Q52 69 9 54Z",Pale,Main,3.2);
                O(37,49,12,4.5,Accent,null,2.8);
                O(59,48,6.2,4.4,Gold,null,2.6);O(76,51,6.4,4.6,Red,null,2.6);
                P("M17 63 H25 V57 H32 V63 H39 V70 H32 V77 H25 V70 H17Z",Milk,null,2.4);
                R(54,66,27,8,4,Accent,2.4);
                D(61,70,2.7,Sky);D(68,70,2.7,Red);D(75,70,2.7,Gold);
                P("M58 15 H68 V20 H74 V15 H84 V21 H90 V30 H84 V36 H78 V41 H65 V36 H59 V30 H53 V21 H58Z","#FF7D9D",Red,3.3);
                F("M60 21 H67 V25 H64 V28 H60Z",Milk);
            }

            void Batter()
            {
                O(45,19,8,6,Main);
                P("M12 64 Q10 21 43 20 Q79 18 84 60Z",White,Pale);
                P("M11 63 Q7 33 33 22 Q41 45 27 67Z",Main,Accent,3.3);
                P("M68 62 Q55 40 62 24 Q85 35 85 60Z",Main,Accent,3.3);
                P("M21 57 Q63 50 90 64 Q101 70 87 76 Q44 78 24 69Z",Main,Accent);
                L("M38 64 Q61 72 88 69",Milk,3.3);
                P("M12 53 Q27 48 32 61 L32 79 Q15 92 10 74Z",Accent,Main,3.2);
                O(20,69,5.7,6.9,Edge,null,2.7);
                d.PushTransform(new RotateTransform(-22,48,40));
                O(48,40,15,15,White,Milk,2.9);
                L("M39 31 Q51 40 40 49 M55 29 Q44 40 56 51 M39 37 L44 35 M39 43 L44 44 M52 36 L56 38 M51 44 L55 43",Main,2.25);d.Pop();
            }

            void Violin()
            {
                P("M22 25 Q46 18 75 28 L68 73 H28Z","#A65757",Accent);
                O(48,25,27,8,Main);
                P("M9 71 Q50 80 86 62 Q96 65 90 75 Q50 96 11 81Z",Accent,"#451F3B");
                P("M25 56 Q48 63 72 56 L70 70 Q46 76 26 69Z",Gold,Main,3);
                L("M32 39 H56 M30 45 H54 M30 51 H50",Pale,2);
                D(36,49,4,Milk);D(49,43,4,Milk);L("M39 49 V37 L52 31 V43",Milk,3.1);
                Band("M65 27 L90 73",Pale,2.8);
                d.PushTransform(new RotateTransform(30,66,48));
                Band("M65 47 V12",Main,5.5);
                L("M57 14 H72 M57 21 H72",Edge,4.4);
                P("M50 64 Q48 55 56 51 Q58 47 54 43 Q49 32 64 32 Q82 31 76 44 Q72 47 74 51 Q84 57 79 67 Q68 78 54 70Z","#FEC267","#B35428",3.3);
                L("M65 23 V65 M59 57 H71",Accent,2.7);
                F("M60 61 H70 L66 71 H63Z",Edge);
                L("M57 54 Q54 57 55 61 M74 56 L75 61",Milk,2.5);d.Pop();
            }

            void Engine()
            {
                P("M52 37 C42 24 57 14 69 18 Q76 5 87 14 Q98 23 86 29 Q82 39 70 35 L65 44Z",White,Pale,3.1);
                P("M30 53 L25 28 19 19 H52 L47 28 43 53Z","#577994",Accent);
                R(16,15,39,11,4,Main);R(24,34,23,8,2,Gold,3);
                R(54,35,26,25,5,Accent);R(60,41,13,13,4,Pale,2.7);
                R(10,50,78,28,10,Main);
                R(6,69,88,14,6,Accent);L("M15 76 H82",Gold,3.3);
                Twin(delegate{
                    R(15,57,13,7,2,Accent,2.4);
                    O(23,77,8.6,8.6,Main,null,3);D(23,77,3.6,Milk);
                });
                O(48,60,17.7,17.7,Accent);
                Pearl(48,60,12.2,Milk,Gold);Spark(50,61,8);
                L("M68 23 L76 22",White,4);
            }

            void Racer()
            {
                P("M13 65 Q5 20 44 18 C66 12 90 34 88 66 L80 82 21 82Z",Main,Accent);
                P("M18 43 L27 27 64 12 55 29 79 21 66 49Z",Pale,Main,3);
                F("M34 32 L55 19 45 36 59 32 48 48 32 50Z",Accent);
                P("M8 48 Q48 35 92 48 L87 69 Q82 82 59 74 L50 67 43 74 Q21 82 12 69Z",Navy,Edge);
                Twin(delegate{
                    P("M15 53 Q30 48 46 52 Q45 72 27 71 Q17 71 15 53Z",Main,"#4777CE",2.8);
                    L("M21 65 L29 54 M30 67 L39 55",Pale,3);
                    R(5,53,9,14,3,Gold,2.8);
                });
                R(37,76,26,10,3,Accent,3);
                L("M42 80 L45 83 M49 80 L52 83 M56 80 L59 83",Sky,2);
            }

            void Theatre()
            {
                Band("M50 35 V19",Gold,5);
                Twin(delegate{
                    O(40,17,10,9,Gold);D(40,17,4.2,Accent);
                });
                P("M22 33 H78 V74 Q49 84 22 74Z",Accent,"#241948");
                P("M8 71 Q50 82 92 71 V80 Q53 96 8 80Z",Main,Accent);
                Twin(delegate{
                    P("M22 32 H49 Q46 48 32 54 Q46 67 41 77 L21 74 Q13 60 23 54 Q13 44 22 32Z","#FF9D88",Main,3.1);
                    L("M26 38 Q27 46 30 48 M29 62 L31 73",Pale,2.7);
                    Band("M21 54 L32 56",Gold,3.1);
                });
                P("M16 26 Q50 20 84 26 V38 Q76 44 67 39 Q49 50 33 39 Q22 44 16 38Z",Main,Accent,3.2);
                L("M21 30 Q47 26 76 30",Gold,3);
                Star(50,59,.98,Gold);D(50,35,3.8,Gold);
                L("M29 81 Q49 86 71 81",Pale,2.8);
            }

            // Seasonal festivals
            void Kite()
            {
                Twin(delegate{
                    Band("M41 56 Q44 75 22 80",Main,3);
                    P("M21 76 L27 84 15 87 11 77Z",Accent,null,2.7);
                });
                P("M50 34 C31 31 17 25 9 17 Q3 40 33 57 L20 70 Q39 67 50 56 Q62 67 80 70 L67 57 Q97 40 91 17 Q83 25 50 34Z",Main,"#187A80");
                Twin(delegate{
                    F("M13 25 L32 38 20 36 Q25 46 39 51 L36 39Z",Pale);
                    L("M17 25 L34 33",Gold,3);
                    Blossom(27,40,.41,Red,Gold,5);
                });
                P("M38 34 Q32 10 50 12 Q68 10 62 34 C72 51 62 66 50 76 C38 66 28 51 38 34Z",Navy,Accent,3.3);
                P("M37 45 Q48 35 63 45 Q61 63 50 73 Q40 64 37 45Z",Milk,Pale,2.6);
                Twin(delegate{D(44,24,3.2,Milk);D(44,25,1.8,Edge);});
                P("M43 31 L50 37 57 31 50 28Z",Gold,null,2.3);
                L("M50 46 V67",Accent,2.4);D(50,56,4.4,Gold);
            }

            void Dumpling()
            {
                P("M11 68 L39 19 Q49 4 61 19 L89 67 Q95 81 80 83 Q51 92 19 83 Q6 81 11 68Z","#B3DE61",Accent);
                P("M9 28 Q47 27 90 70 L84 82 Q32 74 9 28Z",Pale,Main,3.2);
                L("M21 35 L53 60 M37 46 L68 66",Accent,2.7);
                P("M15 77 Q70 56 84 16 Q95 63 74 81 Q42 92 15 83Z",Main,Accent,3.4);
                L("M37 80 Q65 70 81 39",Pale,3);
                Band("M23 49 Q50 59 82 50",Red,3.8);
                P("M50 56 Q20 33 30 59 Q36 66 50 59 Q64 66 70 59 Q80 33 50 56Z",Red,"#B8314C",2.8);
                L("M44 60 L37 70 M55 61 L63 72",Red,4);
                Pearl(50,57,6.8,Milk,Gold);
            }

            void Osmanthus()
            {
                Band("M15 81 L81 32",Gold,6);
                Band("M63 52 L77 74",Accent,4);
                Pearl(79,78,8,Pale,Main);
                P("M37 71 Q4 69 8 42 Q25 42 37 58 Q20 39 26 17 Q49 20 47 53 Q47 34 80 19 Q83 50 56 60 Q80 43 92 57 Q78 75 37 71Z","#CAE96F",Accent);
                L("M17 52 L33 65 M32 27 L42 53 M73 29 L58 48 M80 57 L66 64",Pale,2.5);
                Blossom(46,31,.86,Main,Amber,4,24);
                Blossom(28,52,.9,Gold,Main,4,9);
                Blossom(64,49,1.06,Main,Amber,4,22);
                Blossom(47,64,.92,"#FFE06C",Main,4,36);
                Pearl(84,28,8,Pale,"#93C9AE");Spark(68,15,7,Main);
            }

            void Earmuffs()
            {
                Band("M15 62 C6 4 94 4 85 62",Main,11);
                L("M19 45 Q23 24 44 23 M56 23 Q67 24 73 33",Pale,3.1);
                Twin(delegate{
                    L("M20 31 L29 38 M31 22 L36 30",Accent,3);
                    d.PushTransform(new MatrixTransform(.86,0,0,.88,.6,7));
                    P("M7 70 Q2 55 13 52 Q22 41 32 49 Q46 51 43 67 Q48 77 36 83 Q31 93 19 86 Q4 86 7 70Z",Pale,Main);
                    O(25,67,12.5,13.5,Milk,"#FFA59D",2.8);
                    L("M25 59 V75 M18 63 L32 71 M18 71 L32 63",Accent,2.6);d.Pop();
                });
                P("M50 26 Q42 18 42 13 Q45 6 51 11 Q60 5 60 16Z",Red,null,2.6);
            }

            void Lantern()
            {
                Twin(delegate{
                    Band("M21 60 V77",Gold,3);
                    P("M13 86 Q13 75 21 73 Q30 75 29 86 L21 91Z",Main,Accent,2.9);
                    L("M21 79 V86",Gold,2.3);
                });
                P("M16 37 L84 37 77 67 Q51 76 23 67Z",Gold,Main);
                P("M33 35 H67 L63 71 H37Z",Milk,Gold,3.1);
                R(24,64,52,11,4,Accent,3);
                P("M8 37 Q23 35 32 21 L47 17 50 9 53 17 68 21 Q77 35 92 37 Q76 47 50 40 Q23 47 8 37Z",Main,Accent);
                L("M17 37 Q27 42 36 36 Q50 41 64 36 Q73 42 83 37",Gold,2.9);
                L("M38 25 L35 33 M50 22 V33 M62 25 L65 33",Pale,2.4);
                P("M50 44 L59 53 50 63 41 53Z",Main,Accent,2.6);
                Spark(50,53,5);D(50,69,3,Gold);
            }

            void Celadon()
            {
                O(50,75,43,12,Pale,Main);
                P("M9 45 Q17 79 50 79 Q83 79 91 45Z",Milk,Main);
                L("M19 58 Q51 72 81 58",Accent,3);
                L("M25 68 Q51 79 75 68",White,2.8);
                O(50,44,42,11,"#FFF1BE",Accent,3.1);
                P("M12 41 Q23 18 48 23 Q78 21 88 41 Q48 55 12 41Z",Ice,Main,3.4);
                L("M22 39 Q52 46 78 39",Accent,2.9);
                R(37,14,26,13,6,Main);
                L("M42 19 H58",Pale,3.1);
                L("M20 48 Q48 56 79 48",Gold,2.8);
                Blossom(49,62,.57,White,Gold,5);
                D(42,79,2.3,White);
            }

            void JadeCap()
            {
                P("M22 70 Q3 45 22 25 Q39 8 55 19 Q77 13 85 35 Q92 59 69 78Z","#536780",Accent);
                L("M17 46 Q17 30 33 26 M47 22 Q30 30 32 55 M71 27 L76 46",Main,3.6);
                Band("M10 58 L85 31",Gold,5.3);
                Pearl(86,30,7.6,Ice,"#75DCB9");
                P("M31 70 Q30 45 38 16 L49 9 65 17 73 70Z",White,Main);
                P("M42 66 L46 19 51 15 56 20 61 66Z",Pale,Main,2.6);
                P("M17 64 Q48 52 81 64 L80 78 Q51 89 19 78Z",Pale,Main);
                L("M27 73 Q50 80 73 73",Accent,3.4);
                Gem(50,66,1.03,Milk,Pine);
                L("M69 69 L76 75",Milk,2.3);
            }

            void Carp()
            {
                P("M59 34 Q79 22 79 9 Q88 22 84 33 L94 34 Q92 50 68 55Z",Main,Accent);
                L("M76 34 L80 24 M78 43 L87 39",Pale,2.8);
                P("M10 71 Q7 32 48 27 Q76 23 88 65 Q76 82 57 79 L20 78Z","#FFA159",Main);
                P("M17 38 Q26 31 33 30 L33 21 Q58 14 70 24 L64 31 Q39 31 17 45Z",Pale,Accent,3);
                L("M43 23 L41 29 M54 22 L53 28",Milk,2.6);
                P("M36 36 Q45 56 37 76 L72 71 87 63 Q84 44 67 33 Q52 28 36 36Z",Pale,"#FFA365",2.8);
                L("M41 44 Q54 53 56 37 M57 37 Q68 51 73 44 M45 56 Q55 68 64 53 M65 53 Q72 61 79 53",Accent,3);
                O(26,51,12,12,Milk);D(25,51,7,Edge);D(22,48,2.7,White);
                P("M7 69 Q19 64 44 67 Q70 71 85 61 L92 74 Q84 87 63 82 Q18 76 11 84Z",Sky,Accent,3.5);
                L("M16 75 Q44 70 62 76",Milk,3);
            }

            void Moon()
            {
                O(50,44,34,34,Pale,Main);
                P("M55 11 C23 19 27 71 74 64 C32 102 -1 24 55 11Z",Milk,Gold,3);
                D(65,25,5.1,"#EBAC40");D(73,36,3,"#F2B449");
                P("M9 76 Q4 65 22 63 Q27 51 43 61 Q55 55 66 66 Q88 53 92 75 Q85 89 49 87 Q21 89 9 76Z","#B3A8FB",Accent);
                L("M15 72 C33 88 40 68 29 67 Q24 67 24 72 M85 72 Q68 84 68 71 L74 69",Pale,3.1);
                P("M40 67 Q39 50 49 48 Q38 32 46 28 Q52 26 56 46 Q59 29 66 34 Q70 36 62 50 Q72 64 60 68Z",White,Milk,2.8);
                D(49,54,2.4,Edge);D(50,60,3,1.8,Blush);
                Band("M12 58 Q20 37 13 26","#AF6442",3);
                Blossom(15,32,.53,Gold,Amber,4);
                Blossom(22,49,.63,Milk,Main,4,25);Star(50,75,.85);Spark(80,18,7,Milk);
            }

            void Qilin()
            {
                Twin(delegate{
                    P("M32 52 Q11 51 9 20 L32 31 30 15 Q48 31 45 53Z",Gold,Main);
                    F("M28 47 Q17 40 16 29 L33 40 36 31 41 47Z",Accent);
                });
                P("M15 68 Q13 33 49 36 Q84 34 84 68 L74 76 50 84 27 76Z","#6DE1CC",Accent);
                P("M37 44 L46 12 52 6 61 44 50 54Z",Milk,Gold);
                L("M46 22 L54 18 M42 32 L56 26 M41 42 L59 35","#B66B25",2.7);
                Twin(delegate{
                    P("M49 61 Q22 60 8 40 Q5 57 17 65 Q9 69 11 77 L44 75Z",Milk,Main,3);
                    P("M42 62 Q29 57 23 53 Q21 76 42 67Z",White,Ice,2.8);
                    D(32,63,4.6,Edge);D(30,61,1.5,White);
                    P("M6 74 Q11 64 19 69 Q22 75 34 72 L46 84 Q26 89 15 81 Q6 81 6 74Z",Pale,Accent,3.1);
                    L("M11 75 Q25 82 25 75",Ice,2.5);
                });
                Gem(50,55,.93,Milk,Red);
                P("M34 74 Q50 65 66 74 Q71 85 50 87 Q29 85 34 74Z",Milk,Gold,3);
                D(44,78,2.7,3.4,Edge);D(56,78,2.7,3.4,Edge);
            }

            // Flight and fantasy
            void Balloon()
            {
                P("M14 64 Q7 18 48 15 Q93 14 86 63 L74 77 26 77Z","#FFAC64",Main);
                P("M20 67 Q9 28 44 16 Q29 40 39 68Z M62 67 Q74 38 54 16 Q91 26 80 68Z",Pale,"#FFFDFA",3);
                F("M15 56 Q8 23 40 20 Q21 26 24 57Z M77 57 Q79 29 61 20 Q87 27 85 58Z",Accent);
                R(38,12,24,8,4,Accent,3);
                Twin(delegate{
                    P("M11 54 L23 58 25 77 Q23 91 11 85 Q4 77 11 54Z","#7DA6E2",Accent);
                    D(16,75,3.7,Milk);
                });
                P("M11 51 Q46 66 89 51 L88 65 Q52 85 12 65Z",Gold,Main);
                L("M22 62 Q47 75 78 62",Pale,2.8);
                P("M36 61 H64 L59 81 Q50 86 41 81Z","#D99750","#986042",3);
                L("M44 67 L47 78 M56 67 L53 78 M41 72 H60",Gold,2.5);
                R(35,58,30,7,3,Accent,2.8);
            }

            void Magnet()
            {
                Band("M12 80 Q15 43 50 48 Q85 43 88 80",Accent,9.6);
                L("M13 76 Q17 61 28 57 M74 59 Q86 67 86 77",Pale,3.3);
                Twin(delegate{R(6,74,15,13,5,Main,3.1);});
                P("M23 13 H41 V43 Q41 56 50 56 Q60 56 60 43 V13 H78 V44 Q78 73 50 73 Q23 73 23 44Z",Main,"#C53657");
                F("M62 20 H76 V43 Q76 70 50 71 V58 Q62 58 62 43Z",Blue,Accent);
                R(22,12,20,15,2,White,3.2);
                R(59,12,20,15,2,Pale,3.2);
                L("M29 32 V43 M67 36 V43",Milk,3);
                L("M27 19 H36 M63 19 H73 M68 15 V23",Accent,2.6);
                P("M52 29 L43 43 H49 L46 52 58 37 H52Z",Gold,null,2.2);
                Spark(12,30,7,Gold);Spark(88,35,7,Sky);
            }

            void Satellite()
            {
                P("M39 59 L38 34 70 49 63 62Z",Pale,Main);
                P("M24 18 Q10 60 71 55Z",Pale,Main);
                d.PushTransform(new RotateTransform(34,48,36));
                O(48,36,31,10.5,Main,Accent);
                L("M28 32 Q46 28 61 32",Pale,2.8);d.Pop();
                Band("M47 37 L63 16",Pale,3.8);
                Pearl(64,16,6.8,Gold,Amber);
                L("M72 21 Q81 22 79 33 M77 13 Q91 16 89 33",Accent,3.8);
                Twin(delegate{
                    P("M7 53 L32 59 29 81 5 73Z",Blue,Accent,3);
                    L("M11 63 L30 69 M16 58 L13 72 M24 58 L21 76",Sky,2.1);
                });
                R(30,55,40,30,7,Main);
                R(34,62,32,15,6,Accent,2.7);
                D(43,69,3.3,Ice);D(57,69,3.3,Ice);
                L("M43 81 H56",Pale,2.2);
            }

            void Pilot()
            {
                P("M17 64 Q12 18 50 17 Q89 16 83 64Z","#FBA16A",Main);
                P("M41 50 Q34 31 43 18 Q51 14 58 18 Q67 30 59 50Z",Milk,"#FFDCAB",2.8);
                P("M19 43 Q41 35 81 43 L77 74 Q52 88 22 74Z","#BC7640","#81443E");
                Twin(delegate{
                    P("M24 55 Q13 56 6 33 Q13 32 25 38 L33 45Z",White,Pale);
                    P("M25 68 Q9 66 7 49 L28 53Z",White,Pale,3);
                    L("M12 42 L21 47 M14 56 L21 60",Accent,2.5);
                });
                Band("M39 55 H61",Amber,6);
                Twin(delegate{
                    O(33,55,16.5,17,Gold);
                    O(33,55,11.4,12.4,Sky,Accent,2.5);
                    L("M27 57 L33 49 M31 62 L38 52",Ice,2.9);
                });
                L("M35 74 Q50 80 65 74",Pale,2.4);
            }

            void Astronaut()
            {
                R(7,36,86,30,9,Main);
                R(44,10,13,14,4,Gold);
                O(50,46,37,35,White,Pale);
                L("M24 36 Q31 19 48 19",Main,4);
                O(50,51,31,27,Main,Accent);
                O(50,51,26,22,"#25305C",Accent,2.7);
                d.PushTransform(new RotateTransform(-25,53,50));
                O(53,50,12.5,12.5,"#FF9B95","#F87155",2.4);
                L("M41 48 Q21 52 53 53 Q84 52 64 48",Gold,3.1);d.Pop();
                L("M30 46 Q34 36 44 36",Pale,3.7);Spark(65,40,5);Spark(38,59,4,Sky);D(59,64,1.8,Milk);
                P("M18 69 Q49 85 82 69 L84 81 Q50 93 16 81Z",White,Main,3.3);
                R(39,77,22,9,4,Accent,2.8);L("M45 81 H55",Sky,2.5);
                L("M11 47 V58 M89 47 V58",Accent,2.9);
            }

            void Volcano()
            {
                Twin(delegate{
                    P("M30 64 Q4 56 9 21 L19 15 Q15 40 37 43Z","#FFC547",Main);
                    F("M17 19 L17 31 11 28 11 22Z",Accent);
                    L("M13 36 L21 32 M17 47 L28 42","#FFE15D",3);
                });
                P("M20 66 L19 46 33 34 39 23 50 31 66 18 72 38 84 49 80 71 Q50 84 20 66Z","#614456","#241938");
                F("M34 36 L46 39 50 55 60 44 59 37 66 30 65 41 72 47 64 47 55 58 49 70 42 47Z",Main,Gold);
                P("M8 65 L23 54 45 68 50 63 57 68 77 54 92 65 81 81 51 79 22 81Z",Accent,Edge);
                Twin(delegate{
                    P("M20 63 L42 71 25 74Z",Gold,Main,2.5);
                });
                P("M52 55 L63 68 56 82 44 82 38 68Z",Main,Accent,3.3);
                F("M48 66 L54 74 49 78 44 75Z",Gold);
                Spark(49,15,7,Main);
            }

            void Snowflake()
            {
                Twin(delegate{
                    P("M39 79 L17 74 7 41 24 48 30 29 45 64Z",Ice,Main);
                    F("M15 51 L34 70 22 68Z M30 36 L29 57 40 65Z",Accent);
                });
                P("M14 65 Q50 77 86 65 L81 81 Q50 92 19 81Z",Main,Accent);
                L("M24 74 Q49 84 76 74",Pale,3.2);
                for(int layer=0;layer<3;layer++){
                    for(int k=0;k<6;k++){
                        d.PushTransform(new RotateTransform(k*60,50,41));
                        L("M50 41 V10 M41 18 L50 26 59 18",layer==0?Edge:layer==1?Main:White,layer==0?10.2:layer==1?5.6:2.1);
                        d.Pop();
                    }
                }
                P("M50 27 L62 34 62 48 50 55 38 48 38 34Z",Ice,Accent,3);
                Gem(50,41,.74,White,Sky);Gem(50,75,.74,Pale,Main);
                Spark(13,29,7,White);
            }

            void Thunder()
            {
                P("M13 75 L9 31 28 48 36 15 52 35 76 17 75 46 93 27 84 74Z",Main,Accent);
                Twin(delegate{
                    F("M15 43 L32 60 18 54Z",Pale);
                    P("M25 74 L8 59 20 60 16 49 35 67Z",Milk,Gold,2.6);
                });
                P("M20 67 Q50 59 80 67 L78 79 Q50 89 22 79Z",Main,Accent);
                L("M25 72 Q45 81 75 72",Gold,3);
                P("M49 14 L68 12 57 35 73 31 42 74 46 48 29 54Z",Milk,Gold,3.5);
                F("M51 19 L62 17 48 38 52 25 39 44Z",White);
                Gem(51,72,.91,Ice,"#75D8FF");
                Spark(19,22,7,Gold);Spark(85,20,5,Pale);
            }

            void Circuit()
            {
                Band("M18 63 Q50 40 82 63",Accent,9.8);
                L("M30 55 Q51 47 70 55",Main,3);
                Twin(delegate{
                    P("M12 63 L9 22 15 12 24 13 44 42 39 63Z","#5773A8",Accent);
                    P("M18 49 L17 22 34 45Z",Pale,Main,2.7);
                    F("M22 42 L20 30 28 41Z",White);
                    P("M11 47 L20 40 34 47 40 63 32 76 21 80 8 71Z",Main,Accent,3.6);
                    O(23,61,12,12,Accent,null,2.7);
                    O(23,61,7.6,7.6,Ice,Main,2.4);
                    L("M17 76 L22 84 H33",Edge,4);
                    D(34,84,3.8,Main);
                    D(23,61,2.6,White);
                    D(12,37,2.3,Gold);
                });
                R(39,42,22,16,4,Accent,3);
                L("M44 47 V52 M50 47 V52 M56 47 V52",Main,2.6);
                Spark(50,23,7,Main);
            }

            void Hourglass()
            {
                d.PushTransform(new RotateTransform(-26,50,50));
                O(50,50,46,20,Accent,Main,3.2);
                O(50,50,39,14,Navy,Accent,2.4);d.Pop();
                O(50,49,34,34,Main,Accent,3.2);
                O(50,49,29,29,"#342360","#7752D4",2.6);
                Twin(delegate{
                    Spark(26,48,5.3,Gold);D(24,57,1.9,White);
                    Band("M31 25 V74",Gold,2.5);
                });
                P("M34 24 H66 Q66 40 54 48 Q66 58 66 73 H34 Q34 59 46 48 Q34 40 34 24Z",Ice,Main,3.2);
                F("M39 34 L61 31 Q59 40 50 45 Q42 41 39 34Z",Gold,Amber);
                F("M37 71 Q42 62 50 60 Q59 62 63 71Z",Gold,Amber);
                L("M50 45 V54 M50 57 V58",Gold,2.5);
                R(28,16,44,10,5,Gold);R(27,70,46,11,5,Gold);
                L("M35 20 H55 M34 74 H48",Milk,2.6);
                Gem(50,20,.74,Pale,Main);Gem(50,76,.84,Ice,Accent);
                Band("M9 63 Q5 85 45 70 Q82 57 91 34",Gold,2.4);
                Pearl(21,74,8,White,Main);
                Pearl(86,40,6.6,Ice,Sky);
                Spark(17,20,9,Gold);Spark(78,77,8,Main);
            }
        }
    }
}
