using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // These are frozen by Decoration() and reused at each of the five
        // moving anchors. Keep silhouettes inside the same 100-unit tile.
        static void ExtraParticle(DrawingContext d,int n)
        {
            switch(n){
                case 22: CometTrail(d);break;
                case 23: SeaFoam(d);break;
                case 24: SwimmingKoi(d);break;
                case 25: WindFeather(d);break;
                case 26: VioletPrism(d);break;
                case 27: GinkgoLeaf(d);break;
                case 28: FireworkBurst(d);break;
                case 29: SummerChime(d);break;
                case 30: AuroraVeil(d);break;
                case 31: BerrySwirl(d);break;
                case 32: ThunderPulse(d);break;
                case 33: MoonJelly(d);break;
            }
        }
        static void FxFill(DrawingContext d,string path,string start,string end,string edge,double w=3.8,double angle=90)
        {
            d.DrawGeometry(Fade(start,end,angle),Pen(edge,w),G(path));
        }
        static void FxSpark(DrawingContext d,double x,double y,double radius,string fill,string edge=null)
        {
            Place(d,x,y,radius/10);
            Shape(d,"M0 -12 Q1 -2 10 0 Q1 2 0 12 Q-1 2 -10 0 Q-1 -2 0 -12Z",fill,edge,2);
            d.Pop();
        }
        static void CometTrail(DrawingContext d)
        {
            FxFill(d,"M17 57 Q28 19 92 7 Q74 18 59 35 L92 24 Q72 53 45 72Z",
                "#FC82B7","#FF9945","#AF456C",3.5);
            Shape(d,"M26 56 Q45 31 70 22 Q56 36 49 46 L72 38 Q57 56 32 66Z","#FFE784");
            Stroke(d,"M16 35 Q24 24 38 19 M62 72 L78 58","#F99456",5);
            FxFill(d,"M28 40 Q31 35 34 40 L42 54 58 56 Q63 57 60 62 L49 73 51 88 Q52 95 45 92 L31 85 16 92 Q11 94 12 87 L14 73 4 62 Q1 57 7 56 L22 54Z",
                "#FFFBB3","#FFBF32","#B35722",4);
            Stroke(d,"M22 62 L27 61 31 53",White,5);
            FxSpark(d,79,83,9,"#FFDF58","#D47229");
        }
        static void SeaFoam(DrawingContext d)
        {
            const string edge="#206298";
            FxFill(d,"M6 73 C33 67 28 23 59 21 C77 17 94 29 93 49 Q78 33 67 48 Q55 67 90 76 C74 93 30 96 6 73Z",
                "#8AF8EF","#379AE8",edge,4.5);
            Shape(d,"M13 75 Q38 78 46 50 Q50 71 79 78 Q51 94 13 75Z","#4F7BDF");
            Outline(d,"M29 48 Q29 36 39 34 Q44 16 57 20 C80 6 99 28 92 49 Q86 57 80 46 Q74 40 64 48 Q62 38 55 40 Q43 40 40 51 Q31 58 29 48Z",
                "#F9FFFE",edge,3.6);
            Stroke(d,"M36 77 Q50 71 52 56 M60 77 Q57 73 56 67","#ACFFEC",4);
            O(d,16,42,6,6,"#76DAFE",edge,3);
            O(d,28,19,5,5,"#C3FFFF",edge,3);
        }
        static void SwimmingKoi(DrawingContext d)
        {
            const string edge="#A44033";
            Stroke(d,"M11 38 Q23 8 58 9 M84 54 Q81 82 49 87","#6BC7EA",5);
            Dot(d,74,12,4,4,"#8AE9EC");
            Dot(d,25,89,5,5,"#64BADF");
            FxFill(d,"M28 57 Q66 62 55 94 Q41 90 39 77 Q24 89 8 79 Q17 66 28 57Z",
                "#FFF8D6","#FF7047",edge);
            Outline(d,"M49 37 Q23 14 16 46 L41 51 M61 43 Q80 68 49 69 L44 48Z","#FFA655",edge);
            FxFill(d,"M27 66 C26 33 54 14 78 21 C104 27 90 53 68 53 Q45 51 34 68Z",
                "#FFFFEF","#FFDCBF",edge,4.3);
            Shape(d,"M58 23 Q74 18 82 25 Q70 31 75 49 Q57 55 57 41 Q46 31 58 23Z","#F1523F");
            Shape(d,"M32 52 Q34 44 40 39 Q54 42 48 54 L39 61Z","#F97840");
            Dot(d,79,32,4.4,4.4,"#502D3A");
            Dot(d,80,30,1.6,1.6,White);
        }
        static void WindFeather(DrawingContext d)
        {
            const string edge="#505997";
            Stroke(d,"M11 54 Q12 33 31 20 M55 86 Q78 80 87 63","#8ADACF",5);
            FxFill(d,"M22 77 Q16 57 34 36 L35 48 41 27 Q60 10 91 7 Q91 31 78 49 L63 51 73 56 Q61 69 44 71 L51 75 Q39 83 22 77Z",
                "#A0F9E0","#9F8AF6",edge,4.3);
            Shape(d,"M26 72 L83 15 Q68 41 51 55 L58 56 Q43 69 26 72Z","#F4FCFF");
            Stroke(d,"M9 92 Q21 73 66 34",edge,6.7);
            Stroke(d,"M9 92 L30 68","#FFDF78",3.7);
            FxSpark(d,22,15,8,"#FFF7C5","#C58D4A");
        }
        static void VioletPrism(DrawingContext d)
        {
            const string edge="#633C99";
            FxFill(d,"M54 5 L84 35 65 81 37 95 16 64 27 25Z","#EBD7FF","#8260FF",edge,4.4);
            Shape(d,"M18 64 L29 26 40 40 33 67Z","#C19CFC");
            Shape(d,"M54 8 L65 39 40 40Z","#FDF3FF");
            Shape(d,"M54 8 L81 35 65 39Z","#B397FC");
            Shape(d,"M40 40 L65 39 50 71 33 67Z","#80D5FC");
            Shape(d,"M50 71 L65 39 81 35 64 79Z","#9161E6");
            Shape(d,"M33 67 L50 71 37 91Z","#EBBAFE");
            Stroke(d,"M28 26 L40 40 65 39 82 35 M40 40 L33 67 50 71 65 39 M50 71 L37 92",
                "#DDF8FF",2.6);
            FxSpark(d,16,27,10,"#FFFCDE",edge);
            FxSpark(d,83,74,10,"#FFE178",edge);
            FxSpark(d,50,42,11,White);
        }
        static void GinkgoLeaf(DrawingContext d)
        {
            const string edge="#AD5A29";
            Stroke(d,"M33 93 Q51 81 51 56",edge,7.5);
            Stroke(d,"M33 93 Q51 81 51 56","#FFD663",3);
            FxFill(d,"M50 72 C40 51 12 56 5 39 Q5 32 13 28 Q11 19 23 18 Q28 6 41 13 L50 42 56 12 Q68 4 76 18 Q87 14 90 28 Q99 32 94 42 C80 58 63 48 50 72Z",
                "#FFEE77","#FF933B",edge,4.3);
            Stroke(d,"M45 60 Q38 40 21 32 M47 55 Q43 33 34 23 M54 55 Q60 33 68 22 M56 60 Q65 41 82 32",
                "#E18537",3.1);
            Stroke(d,"M20 26 L25 23 M65 16 L68 17",Cream,4.5);
            FxSpark(d,76,72,8,"#FFE349","#CF862C");
        }
        static void FireworkBurst(DrawingContext d)
        {
            string[] colors={"#FF527D","#FCA339","#9269E8","#27CDBB"};
            for(int i=0;i<8;i++){
                d.PushTransform(new RotateTransform(i*45,50,50));
                string color=colors[i%4];
                Stroke(d,"M50 33 Q47 26 50 18",color,6.5);
                Dot(d,52,8,4.8,4.8,color);
                Dot(d,64,21,3.5,3.5,colors[(i+2)%4]);
                d.Pop();
            }
            FxSpark(d,50,50,16,"#FFDE5F","#D67C2F");
            Dot(d,50,50,4.3,4.3,White);
        }
        static void SummerChime(DrawingContext d)
        {
            const string edge="#256F87";
            O(d,50,13,7,8,null,edge,4);
            Stroke(d,"M50 47 V70",edge,4.8);
            FxFill(d,"M39 64 L59 65 Q60 80 73 83 L56 95 Q41 88 39 64Z",
                "#FFBAD7","#FF7585","#AA405F",3.4);
            Stroke(d,"M48 72 L52 80","#FFFCDA",4);
            O(d,50,56,7,8,Honey,"#A76C39",3.6);
            FxFill(d,"M16 54 Q16 17 49 15 Q83 16 84 54 Q50 63 16 54Z",
                "#E9FFFE","#65D5E4",edge,4);
            Stroke(d,"M27 38 Q29 31 36 28",White,5);
            Stroke(d,"M18 53 Q50 49 82 53",edge,3.5);
            Place(d,61,37,.31);
            for(int i=0;i<5;i++){
                d.PushTransform(new RotateTransform(72*i));
                Dot(d,0,-22,14,21,"#FF7792");
                d.Pop();
            }
            Dot(d,0,0,13,13,"#FFF3A0");
            d.Pop();
            FxSpark(d,12,30,7,"#FFE677","#D89036");
        }
        static void AuroraVeil(DrawingContext d)
        {
            FxFill(d,"M6 32 C31 83 48 15 70 15 Q83 14 94 42 L86 72 Q70 43 49 72 C29 97 14 84 6 32Z",
                "#57F6D3","#9773F1","#4D5BB1",4);
            Shape(d,"M10 44 Q26 71 50 41 Q72 14 89 47 Q67 23 50 54 Q19 88 10 44Z","#C1FFF9");
            Shape(d,"M23 68 Q35 76 56 51 Q78 32 88 61 Q69 46 53 65 Q34 87 23 68Z","#74DAFB");
            Stroke(d,"M36 51 L38 72 M46 43 L49 62 M61 27 L65 49 M72 22 L75 44","#AAFFFFFF",3.4);
            FxSpark(d,25,28,12,"#FFF09B","#8D66C6");
            FxSpark(d,70,76,11,"#FFF3AB","#8566BA");
            Dot(d,43,17,3.8,3.8,"#AF8CF3");
        }
        static void BerrySwirl(DrawingContext d)
        {
            const string edge="#B54062";
            FxFill(d,"M28 62 L8 53 Q3 52 5 63 L10 72 9 84 Q9 90 17 87 L39 77Z M67 31 L83 13 Q89 8 91 16 L90 28 95 38 Q98 45 91 45 L71 48Z",
                "#FAB7DD","#F96F8D",edge,3.8);
            Stroke(d,"M17 71 L27 69 M75 35 L84 29",edge,4);
            O(d,50,50,30,30,"#FFF7DE",edge,4.5);
            Stroke(d,"M49 51 C49 39 66 45 61 57 C55 74 29 66 32 46 C35 21 69 22 75 46",
                "#FA5274",8);
            Stroke(d,"M31 33 L27 39",White,4.5);
            Outline(d,"M44 29 Q26 25 24 13 Q35 11 42 15 Q48 3 58 6 L56 16 Q68 11 72 22 Q59 32 44 29Z",
                "#72D19D","#286F61",3.3);
            Dot(d,58,38,2.3,2.3,White);
        }
        static void ThunderPulse(DrawingContext d)
        {
            Stroke(d,"M27 27 Q4 46 24 69 M75 29 Q95 50 74 72","#5AF5EE",10);
            Stroke(d,"M27 27 Q4 46 24 69 M75 29 Q95 50 74 72","#398ABA",4);
            FxFill(d,"M52 6 L76 6 57 38 79 38 32 94 42 57 21 57Z",
                "#FFF899","#FFAC28","#9F592D",4.7);
            Stroke(d,"M56 15 L36 47 46 47",White,4.8);
            FxSpark(d,17,17,8,"#83FAFB","#338FAC");
            FxSpark(d,82,84,9,"#83FAFB","#338FAC");
        }
        static void MoonJelly(DrawingContext d)
        {
            const string edge="#754B9E";
            const string arms="M30 51 C8 65 44 73 23 83 M50 51 C34 70 67 76 49 91 M69 51 C58 66 88 66 74 82";
            Stroke(d,arms,edge,10);
            Stroke(d,arms,"#FFB5DD",5);
            FxFill(d,"M12 42 Q13 9 48 8 Q82 7 86 40 Q90 60 67 54 Q51 68 34 56 Q9 63 12 42Z",
                "#A0F0FF","#E89BFF",edge,4);
            Stroke(d,"M25 30 Q28 22 39 20",White,5.6);
            Dot(d,34,40,4,5,"#593E82");
            Dot(d,64,40,4,5,"#593E82");
            Dot(d,26,47,5,3,"#FC87B4");
            Dot(d,72,47,5,3,"#FC87B4");
            Stroke(d,"M44 45 Q49 50 54 45",edge,3.4);
            Dot(d,88,17,5,5,"#BEF8FF","#5382C6",2.6);
        }
    }
}
