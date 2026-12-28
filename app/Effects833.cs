using System;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Small silhouettes for the desk, with a second layer of detail for
        // the wardrobe. Geometry is frozen once by Art.Decoration.
        internal static class EffectDrop833
        {
            const string W="#FFFEF5",K="#483344",Y="#FFCE4E",R="#F44C65",M="#45C989",B="#76DBFF";
            static void Cut(DrawingContext d,string path,string fill,double width=4.2){Shape(d,path,fill,K,width);}
            static void Line(DrawingContext d,string path,string edge=K,double width=4.2){Shape(d,path,null,edge,width);}
            static void Gem(DrawingContext d,double x,double y,double a,double b,string fill){Dot(d,x,y,a,b,fill,K,4.2);}
            static void Twinkle(DrawingContext d,int x,int y,double size,string color){
                Place(d,x,y,size*.01);
                Shape(d,"M0 -49 Q7 -6 43 0 Q8 6 0 49 Q-8 6 -43 0 Q-8 -6 0 -49Z",color);
                d.Pop();
            }
            static void Eyes(DrawingContext d,int y,int dx=12){
                Dot(d,50-dx,y,3.6,4.4,K);Dot(d,50+dx,y,3.6,4.4,K);
            }
            static void ShineMark(DrawingContext d,int x,int y){
                Dot(d,x,y,5.6,3.7,W);Dot(d,x+9,y-6,2.5,2.5,W);
            }
            static void Flower(DrawingContext d,int n,string petal,string center,double radius){
                for(int i=0;i<n;i++){
                    d.PushTransform(new RotateTransform(i*360.0/n,50,50));
                    Dot(d,50,31,radius,21,petal,K,3.5);d.Pop();
                }
                Gem(d,50,50,16,16,center);ShineMark(d,45,46);
            }
            internal static void Paint(DrawingContext d,int index)
            {
                var swatch=Season833.Looks[index];
                string a=swatch.Primary,b=swatch.Accent,c=swatch.Paper;
                switch(index){
                    // Breakfast and sweets
                    case 0:
                        Cut(d,"M11 32 L48 13 88 31 89 68 51 89 11 70Z",c);
                        Shape(d,"M51 51 L87 32 87 67 51 87Z",a);
                        Line(d,"M13 33 L51 51 86 33 M51 51 V86",b,3);
                        Cut(d,"M11 32 L49 13 88 31 81 36 Q70 39 68 53 C64 68 53 65 53 53 Q53 45 43 49 Q35 53 29 44Z",a,3.6);
                        Line(d,"M30 30 L48 22",W,5);Dot(d,24,62,3,4,b);
                        break;
                    case 1:
                        Line(d,"M37 27 C43 19 29 17 36 9 M58 24 C65 19 50 15 57 8",b,5);
                        Cut(d,"M41 33 C36 24 45 24 50 31 Q61 23 61 35 C98 45 100 84 52 86 C2 87 1 47 41 33Z","#FFF3D4");
                        Shape(d,"M16 65 Q47 86 84 62 Q78 86 45 83 Q18 80 16 65",a);
                        Line(d,"M46 35 Q34 38 31 47 M51 35 L48 46 M55 34 Q65 37 68 45",b,3.4);
                        Eyes(d,57);Line(d,"M45 63 Q50 68 55 63",K,3);
                        break;
                    case 2:
                        Cut(d,"M9 29 L88 22 Q97 67 62 85Z",b);
                        Shape(d,"M15 32 L82 26 Q86 60 59 77Z",c);
                        Shape(d,"M12 31 L74 27 Q78 54 54 70Z",a);
                        Line(d,"M33 40 l4 2 M56 36 l6 1 M51 54 l3 5",K,5);
                        Dot(d,22,75,4.4,7,K);Dot(d,33,66,3,4.2,b);
                        break;
                    case 3:
                        Cut(d,"M49 52 Q11 50 15 12 Q55 16 49 52Z M54 49 Q52 13 88 14 Q84 49 54 49Z",b);
                        Place(d,13,21,.74);Flower(d,5,W,a,15);d.Pop();
                        Dot(d,18,72,5,8,a);Dot(d,77,85,4,5,a);
                        break;
                    case 4:
                        Cut(d,"M48 8 L81 25 91 61 55 92 18 76 8 38Z",a);
                        Shape(d,"M10 39 L48 11 81 26 49 51Z",c);
                        Shape(d,"M49 51 L82 27 88 59 56 89Z","#2AB9AF");
                        Line(d,"M11 39 L49 51 81 27 M49 51 L55 89",W,3.2);
                        Shape(d,"M36 31 l12 -8 9 6 -5 8Z M20 49 l13 3 -2 13 -9 -2Z M63 56 l10 -10 4 13 -12 10Z",b);
                        Twinkle(d,32,27,22,W);break;
                    case 5:
                        Cut(d,"M50 86 C25 72 3 51 14 32 Q26 12 50 28 Q76 11 87 34 C96 60 64 77 50 86Z",a);
                        Shape(d,"M23 56 Q73 73 86 33 Q92 55 51 83Z",b);
                        Cut(d,"M49 29 Q23 32 23 14 Q42 11 48 20 Q57 7 77 13 Q74 26 54 29 L65 39 47 34 37 41 40 31Z",M,3.6);
                        ShineMark(d,26,42);
                        Line(d,"M47 50 l1 4 M69 39 l-1 4 M62 59 l-1 4 M41 65 l1 3",Y,4);
                        break;
                    case 6:
                        Cut(d,"M50 8 L60 16 74 16 78 29 89 37 86 49 92 61 81 69 76 83 62 84 51 92 39 85 24 84 21 72 9 64 13 50 8 39 20 30 23 17 38 16Z",W);
                        Line(d,"M69 67 C80 55 76 34 60 28 C37 17 19 41 28 60 C39 81 67 65 60 49 Q55 38 45 46 Q40 51 48 55","#FF75A3",8);
                        break;
                    case 7:
                        Cut(d,"M20 82 C-11 54 54 -12 82 17 C113 47 50 112 20 82Z",a);
                        Shape(d,"M18 76 Q45 78 46 52 Q47 20 79 19 Q103 49 58 79 Q34 94 18 76Z",b);
                        Line(d,"M20 80 C76 69 21 32 80 18",K,6);
                        Line(d,"M21 55 Q27 39 43 30",c,5.6);
                        Line(d,"M79 86 Q90 82 90 72 M11 29 Q11 18 23 14",a,4.8);
                        break;
                    case 8:
                        Cut(d,"M50 10 L64 33 91 41 72 61 76 89 50 77 23 89 28 61 8 41 36 34Z",a);
                        Shape(d,"M50 23 L60 42 78 46 63 58 67 77 50 67 33 77 37 58 22 46 42 42Z",W);
                        Dot(d,48,41,2.5,4,K);Dot(d,35,51,3,2.4,K);Dot(d,58,57,3,3.8,K);Dot(d,45,63,3,2.6,K);
                        Shape(d,"M57 29 Q59 9 78 9 Q77 25 57 29",b,K,3.1);
                        break;
                    case 9:
                        Cut(d,"M22 50 Q3 44 12 26 L26 10 35 21 46 16 48 31Z M54 74 L78 47 90 57 83 71 91 78 73 90 58 90Z",b);
                        Cut(d,"M25 48 Q22 27 44 23 Q67 18 76 42 Q85 67 61 76 Q35 86 25 62Z",a);
                        Shape(d,"M27 59 Q32 28 49 24 Q59 24 64 29 Q42 33 41 71Z M48 76 Q56 53 77 48 L76 58 60 74Z",c);
                        ShineMark(d,39,38);break;
                    // Woodland
                    case 10:
                        Line(d,"M41 30 L31 13 M59 30 L69 13",K,5);
                        Dot(d,29,12,5,5,K);Dot(d,71,12,5,5,K);
                        Gem(d,50,38,24,19,K);Eyes(d,30);
                        Dot(d,41,30,3,3,W);Dot(d,59,30,3,3,W);Gem(d,50,60,34,30,a);
                        Line(d,"M50 32 L50 88",K,4);
                        Dot(d,50,42,6,6,K);
                        for(int t=0;t<2;t++){int s=t==0?-1:1;
                            Dot(d,50+17*s,51,5.6,5.6,K);Dot(d,50+24*s,65,4.2,4.2,K);Dot(d,50+12*s,73,4.8,4.8,K);}
                        Line(d,"M26 49 Q28 42 38 40",W,3.8);break;
                    case 11:
                        Flower(d,8,W,a,10);
                        Dot(d,55,56,3,3,"#F49929");
                        break;
                    case 12:
                        Line(d,"M50 33 Q46 20 61 10",K,7);
                        Cut(d,"M21 41 H79 Q78 77 49 89 Q19 79 21 41Z",a);
                        Shape(d,"M61 44 H77 Q76 72 50 86 Q63 73 61 44",b);
                        Cut(d,"M14 44 Q13 23 46 22 Q80 20 86 43 Q78 55 52 52 Q23 56 14 44Z",b);
                        Line(d,"M25 39 L32 32 M40 41 L48 31 M55 41 L64 32 M71 42 L76 37",a,4.6);
                        Line(d,"M32 59 L37 69",c,5);break;
                    case 13:
                        Cut(d,"M15 84 Q17 53 51 9 Q81 50 85 83 Q54 95 15 84Z","#FFF3A2");
                        Cut(d,"M22 61 Q42 62 71 32 Q72 64 56 73Z",M,3.8);
                        Cut(d,"M13 68 Q23 48 25 35 Q42 59 78 73 L73 84 22 84Z",a,3.7);
                        Cut(d,"M15 83 Q69 73 83 51 Q90 74 82 84 Q51 94 15 83Z","#46A678",3.6);
                        Line(d,"M50 10 L61 15 M52 9 L44 19",b,4);
                        break;
                    case 14:
                        Cut(d,"M48 73 Q32 65 12 60 Q5 55 12 42 Q8 30 24 26 Q26 11 43 16 L51 39 56 15 Q70 8 77 23 Q92 23 88 38 Q99 51 87 58 Q64 61 48 73Z",a);
                        Line(d,"M50 70 Q52 81 62 90 M21 42 L48 71 77 37 M34 31 L49 69 63 29",b,3.8);
                        Line(d,"M13 52 Q14 45 20 38",c,4);break;
                    case 15:
                        Line(d,"M31 89 C34 63 11 39 35 21 C68 -3 100 49 69 61 Q49 68 45 48 Q44 33 60 39",K,16.5);
                        Line(d,"M31 89 C34 63 11 39 35 21 C68 -3 100 49 69 61 Q49 68 45 48 Q44 33 60 39",a,9);
                        Cut(d,"M32 81 Q45 60 68 73 Q52 92 32 81Z M31 72 Q7 73 9 52 Q28 50 31 72Z",b,3.3);
                        Line(d,"M43 24 Q54 17 66 27",c,4);break;
                    case 16:
                        Cut(d,"M32 87 Q1 66 25 34 L28 54 Q51 26 41 9 Q72 22 66 51 L81 38 Q99 73 65 88 Q49 95 32 87Z",a);
                        Shape(d,"M23 69 Q30 95 53 63 Q66 53 63 19 Q72 40 65 56 Q82 50 80 41 Q96 73 60 87 Q36 92 23 69",b);
                        Shape(d,"M45 86 Q23 76 48 62 L55 42 Q76 65 59 82Z",Y);
                        Twinkle(d,51,71,28,W);break;
                    case 17:
                        Cut(d,"M50 9 C43 31 14 45 17 64 C21 102 85 99 83 61 Q82 40 50 9Z",B);
                        Line(d,"M28 53 Q46 26 65 45 C83 65 55 87 40 73 C26 59 50 46 54 58",b,6);
                        Line(d,"M30 50 Q41 33 57 40 M39 66 Q49 73 55 65",W,4.6);
                        Dot(d,78,21,6,6,B,K,3);break;
                    case 18:
                        Line(d,"M41 26 Q50 -4 59 26",K,6);
                        Gem(d,50,77,13,13,Y);
                        Cut(d,"M14 73 Q28 60 25 45 Q25 24 50 24 Q75 24 75 45 Q74 61 86 73 Q65 83 14 73Z",Y);
                        Line(d,"M24 63 Q51 68 77 63",a,7);
                        Line(d,"M36 49 Q36 37 47 34",W,5);Cut(d,"M52 26 Q67 7 83 13 Q83 30 52 26Z",b,3);break;
                    case 19:
                        Cut(d,"M39 59 L9 17 Q47 26 51 53 L87 12 80 53 60 68 84 83 54 76 32 89 36 69 11 67 29 54Z",W);
                        Shape(d,"M9 17 L44 39 30 37 26 42Z M86 14 L80 51 74 41 66 50 70 33Z",b);
                        Shape(d,"M42 78 L53 55 61 68 78 80 53 73Z",c);
                        Dot(d,28,57,7,5,a);Line(d,"M24 64 L10 67",K,3);
                        break;
                    // The seashore
                    case 20:
                        Cut(d,"M8 41 L28 43 52 15 75 43 93 41 72 79 28 79Z",W);
                        Shape(d,"M11 44 L50 61 90 44 71 77 29 77Z",a);
                        Shape(d,"M50 18 L49 59 71 44Z",c);
                        Line(d,"M10 42 L50 61 90 42 M31 43 L70 43",b,4);
                        Line(d,"M11 85 Q20 80 29 85 M70 85 Q80 80 89 85",b,3.5);break;
                    case 21:
                        Line(d,"M50 20 V82 M28 40 H72 M14 59 Q50 112 86 59",K,10);
                        Line(d,"M50 22 V80 M28 40 H72 M14 59 Q50 112 86 59",b,4.5);
                        Cut(d,"M8 69 L10 51 27 57Z M73 57 L90 51 92 69Z",b,3);
                        Gem(d,50,18,11,11,Y);Dot(d,50,18,4,4,K);Twinkle(d,76,23,29,a);
                        break;
                    case 22:
                        Line(d,"M27 57 L16 50 15 40 M72 57 L85 50 87 40 M26 63 L14 64 8 72 M30 72 L22 74 16 83 M74 63 L87 64 93 72 M71 72 L78 74 85 83",b,5.8);
                        Cut(d,"M24 17 L20 31 33 25 Q37 46 21 45 Q0 38 10 22Z M76 17 L80 31 67 25 Q63 46 79 45 Q100 38 90 22Z",a);
                        Gem(d,50,59,29,20,a);Gem(d,39,43,8.5,10,W);Gem(d,61,43,8.5,10,W);Eyes(d,44,10);
                        Line(d,"M43 60 Q50 68 57 60",K,3.2);Dot(d,30,59,4,3,R);Dot(d,70,59,4,3,R);
                        break;
                    case 23:
                        Cut(d,"M50 87 Q9 65 8 47 Q6 35 16 32 Q13 18 30 19 Q40 5 51 16 Q68 5 74 22 Q90 18 87 35 Q108 47 50 87Z",c);
                        Shape(d,"M50 82 L19 33 Q15 21 29 21Z M50 82 L50 18 Q56 6 68 18Z M50 82 L86 37 Q98 45 86 56Z",B);
                        Line(d,"M18 35 L50 83 86 35 M32 21 L50 83 72 23 M50 18 L50 82",b,3.8);
                        Gem(d,50,76,13,12,a);ShineMark(d,46,74);break;
                    case 24:
                        Line(d,"M27 54 C19 66 42 70 24 82 M47 56 C37 72 61 74 45 89 M70 56 C60 68 85 75 65 83",b,8);
                        Line(d,"M27 55 C19 66 42 70 24 82 M47 57 C37 72 61 74 45 88 M70 56 C60 68 85 75 65 83",c,3);
                        Cut(d,"M10 52 C13 -3 86 -5 90 52 Q79 68 64 54 Q51 68 36 54 Q22 68 10 52Z",a);
                        Shape(d,"M20 45 C26 13 57 11 72 27 Q39 18 34 49Z",c);
                        Eyes(d,43,11);ShineMark(d,34,26);Dot(d,72,34,4,4,B);break;
                    case 25:
                        Cut(d,"M8 69 Q6 61 23 48 Q25 19 50 18 Q75 19 78 48 Q94 61 92 69 L73 66 Q53 87 28 68Z",b);
                        Gem(d,50,61,21,17,W);Dot(d,40,40,6,7,W);Dot(d,60,40,6,7,W);Eyes(d,40,10);
                        Cut(d,"M41 47 L49 43 60 47 50 55Z",Y,2.4);
                        Line(d,"M28 78 L39 78 M61 78 L72 78",Y,6);
                        Line(d,"M9 82 L20 82 M18 90 L65 90 M70 85 L89 85",a,4);break;
                    case 26:
                        const string coral="M51 87 L50 53 Q43 36 53 14 M50 71 Q18 67 16 37 M48 56 Q25 45 32 23 M51 59 Q81 55 78 28 M60 55 L64 36 M65 72 Q79 72 86 62";
                        Line(d,coral,K,13);Line(d,coral,a,7.3);
                        Dot(d,53,14,3,3,W);Dot(d,16,37,3,3,W);Dot(d,78,28,3,3,W);
                        Dot(d,14,15,6,6,B,b,2);Dot(d,75,10,4,4,c,b,2);break;
                    case 27:
                        Cut(d,"M8 59 Q11 31 39 32 Q58 31 66 54 Q72 64 79 57 Q70 47 75 37 L85 47 92 41 Q96 61 82 65 Q65 90 31 80 Q10 75 8 59Z",a);
                        Shape(d,"M12 60 Q36 77 69 65 Q58 81 29 77 Q17 73 12 60Z",c);
                        Gem(d,27,50,4,4,K);Dot(d,26,48,2,2,W);Line(d,"M12 61 Q25 67 33 59",b,3);
                        Cut(d,"M43 63 Q65 53 64 70 Q51 75 43 63Z",a,3);
                        Line(d,"M38 29 Q28 11 19 23 M40 26 L42 10 M44 29 Q58 10 63 18",B,5.7);
                        break;
                    case 28:
                        Gem(d,49,50,32,33,b);
                        Dot(d,46,46,26,26,a);Dot(d,40,40,21,21,c);Dot(d,35,35,9,8,W);
                        Line(d,"M17 41 Q-2 89 52 71 Q108 53 86 35",K,7);
                        Line(d,"M17 41 Q-2 89 52 71 Q108 53 86 35",Y,3.5);
                        Twinkle(d,76,22,36,W);Twinkle(d,18,74,26,W);Twinkle(d,72,79,27,Y);
                        break;
                    case 29:
                        const string arms="M28 49 Q9 55 11 41 M29 53 Q8 65 16 72 M37 60 Q20 82 30 83 M46 61 Q38 83 45 87 M54 61 Q62 83 55 87 M63 60 Q80 82 70 83 M71 53 Q92 65 84 72 M72 49 Q91 55 89 41";
                        Line(d,arms,b,12);Line(d,arms,a,6.3);
                        Gem(d,50,39,29,27,a);Eyes(d,41,14);
                        Dot(d,50,50,7,6,K);Dot(d,50,50,4,3,R);ShineMark(d,34,27);Dot(d,68,48,4,3,"#FF95DE");
                        break;
                    // The city
                    case 30:
                        Box(d,10,23,80,56,9,c,K,4.7);
                        Shape(d,"M13 28 L50 55 88 28 88 39 50 67 13 40Z",a);
                        Line(d,"M13 74 L40 50 M87 74 L60 50 M13 28 L50 57 87 28",b,4);
                        Cut(d,"M50 70 C15 48 43 33 50 47 C62 30 86 49 50 70Z",R,3.2);Dot(d,42,49,3,2,W);
                        break;
                    case 31:
                        Line(d,"M24 85 L34 67 M76 85 L66 67 M50 27 L50 13",K,7);
                        Cut(d,"M10 33 Q6 10 24 10 Q35 10 40 20 L16 42Z M90 33 Q94 10 76 10 Q65 10 60 20 L84 42Z",a);
                        Gem(d,50,52,34,33,a);Dot(d,50,52,26,26,W,b,3);
                        Line(d,"M50 32 L50 52 65 60",K,5);Dot(d,50,52,5,5,R);
                        Line(d,"M29 52 L33 52 M50 70 L50 73 M68 52 L71 52",b,4.2);break;
                    case 32:
                        Cut(d,"M24 11 H73 Q83 11 83 25 V33 H62 V89 L42 75 21 89 V20 Q21 13 24 11Z",a);
                        Shape(d,"M60 33 V23 Q60 12 72 13 Q81 14 81 25 V31Z",b);
                        Line(d,"M29 21 V68",c,4);
                        Twinkle(d,45,40,31,Y);
                        Line(d,"M11 42 L11 68 M72 47 L72 62 M84 42 L84 50",b,4);break;
                    case 33:
                        Box(d,15,10,70,81,5,W,K,4);
                        Box(d,22,18,56,51,3,c,b,2.5);
                        Dot(d,60,33,9,9,Y);
                        Shape(d,"M23 56 L40 37 59 61 70 49 77 59 V68 H23Z",b);
                        Shape(d,"M23 59 L32 49 50 67 23 67Z",a);
                        Dot(d,39,79,3,3,a);Dot(d,50,79,3,3,a);Dot(d,61,79,3,3,a);break;
                    case 34:
                        Cut(d,"M9 29 H20 V17 H40 V26 H59 V17 H80 V29 H91 V52 H81 V62 H71 V72 H60 V82 H51 V89 H43 V79 H34 V70 H24 V61 H15 V52 H9Z",a);
                        Shape(d,"M16 50 H28 V59 H38 V69 H50 V74 H56 V68 H67 V57 H77 V46 H89 V51 H79 V60 H69 V70 H58 V80 H50 V85 H46 V77 H36 V68 H26 V59 H17Z",b);
                        Shape(d,"M20 32 H27 V25 H36 V34 H29 V42 H20Z",W);
                        Box(d,56,39,11,11,1,"#FF94DD");break;
                    case 35:
                        Gem(d,50,50,38,38,W);
                        Shape(d,"M21 72 Q63 96 83 34 Q94 58 70 79 Q44 95 21 72Z",c);
                        Line(d,"M24 24 Q52 47 25 77 M76 23 Q49 49 75 77",a,4);
                        Line(d,"M25 34 L35 29 M30 45 L40 43 M31 55 L41 57 M26 67 L36 70 M65 29 L76 34 M60 43 L70 45 M60 57 L70 55 M64 70 L74 67",b,3);
                        break;
                    case 36:
                        const string clef="M48 75 Q22 67 30 49 C39 32 72 22 56 12 Q42 8 44 29 L59 76 Q60 93 43 87 L40 83 M46 64 Q38 59 45 52 C64 34 81 65 58 73 Q53 76 48 75";
                        Line(d,clef,b,11);Line(d,clef,Y,6);
                        Gem(d,40,82,6,5,Y);Twinkle(d,79,33,28,a);Twinkle(d,17,21,25,a);
                        break;
                    case 37:
                        Gem(d,50,50,39,39,b);Dot(d,50,50,28,28,c,K,3);
                        for(int i=0;i<6;i++){
                            d.PushTransform(new RotateTransform(i*60,50,50));
                            Line(d,"M50 23 V47",a,7);d.Pop();
                        }
                        Gem(d,50,50,11,11,Y);Line(d,"M23 37 Q30 22 43 20",W,4.2);
                        break;
                    case 38:
                        Line(d,"M18 88 L18 14",K,7);
                        Cut(d,"M19 18 Q37 7 55 17 Q71 27 88 17 V62 Q72 72 54 62 Q37 52 19 63Z",c);
                        Shape(d,"M21 20 L36 15 V30 L21 35Z M36 30 Q45 29 54 32 V47 L36 45Z M54 19 L71 24 V39 L54 32Z M71 39 L86 36 V51 L71 53Z M21 49 L36 45 V58 L21 60Z M54 47 L71 53 V65 L54 60Z",b);
                        Line(d,"M31 78 H65 M52 87 H82",a,5);break;
                    case 39:
                        Cut(d,"M9 24 Q35 19 50 38 Q68 16 91 24 Q92 61 77 71 Q65 80 50 67 Q34 81 19 68 Q10 61 9 24Z",b);
                        Shape(d,"M10 28 Q44 37 50 55 Q66 32 89 28 Q72 42 79 66 Q58 77 50 60 Q32 76 20 63Z",a);
                        Cut(d,"M21 43 Q36 42 42 56 Q24 61 21 43Z M79 43 Q64 42 58 56 Q76 61 79 43Z",W,3);
                        Cut(d,"M50 20 L58 34 50 51 42 34Z",Y,3.2);
                        Twinkle(d,16,21,25,Y);Twinkle(d,82,76,25,Y);
                        break;
                    // Seasons and festivals
                    case 40:
                        Line(d,"M48 61 Q66 77 45 88 M38 59 Q51 82 21 86 M58 55 Q59 68 84 81",b,4);
                        Cut(d,"M11 17 L45 31 50 19 56 32 90 17 76 54 59 50 67 73 50 62 32 73 40 50 25 54Z",a);
                        Shape(d,"M13 19 L46 35 38 49 26 51Z M87 20 L54 35 61 49 75 52Z",b);
                        Line(d,"M25 31 L33 43 M75 31 L67 43",c,4);
                        Cut(d,"M50 24 L58 43 50 63 42 43Z",Y,3);break;
                    case 41:
                        Cut(d,"M14 62 Q24 35 42 15 Q50 7 58 15 Q76 36 86 62 Q94 77 73 82 Q48 91 26 82 Q6 77 14 62Z",W);
                        Dot(d,42,32,3,4,c,b,2);Dot(d,53,23,3,4,c,b,2);Dot(d,64,36,3,4,c,b,2);
                        Cut(d,"M15 60 L26 36 Q44 61 84 62 L84 77 Q60 93 20 79Z",a);
                        Cut(d,"M13 69 Q44 67 75 37 L87 64 Q91 80 58 84 Q12 88 13 69Z",b);
                        Line(d,"M19 52 L82 75 M81 52 L21 77",R,5);
                        Gem(d,50,65,6,6,Y);break;
                    case 42:
                        Cut(d,"M47 53 Q6 61 10 20 Q40 15 47 53Z M56 55 Q54 11 91 20 Q98 54 56 55Z",b);
                        Place(d,12,21,.76,0);Flower(d,4,a,"#BD5E27",20.5);d.Pop();
                        Line(d,"M50 59 L50 47 M50 59 L62 59 M50 59 L37 59 M50 59 L50 72",Y,4);
                        Dot(d,16,75,5,6,a);Dot(d,83,82,4,4,a);break;
                    case 43:
                        Cut(d,"M54 8 Q50 32 68 40 L72 23 Q99 49 72 79 Q43 105 20 72 Q2 47 32 22 L32 44Z",a);
                        Shape(d,"M39 86 Q17 64 40 43 L42 56 58 32 Q54 49 68 61 Q72 84 45 87Z",Y);
                        Shape(d,"M45 84 Q34 76 52 57 Q64 79 45 84Z",W);
                        Dot(d,16,20,5,6,Y);Dot(d,87,73,4,4,a);break;
                    case 44:
                        Line(d,"M50 11 V23 M50 66 V92 M42 73 V86 M58 73 V86",b,5);
                        Gem(d,50,45,36,28,a);
                        Dot(d,50,45,22,27,a,Y,3);
                        Dot(d,50,45,10,26,b,Y,3);
                        Box(d,30,13,40,9,4,Y,K,3.6);Box(d,30,68,40,9,4,Y,K,3.6);
                        Cut(d,"M50 29 L66 45 50 60 34 45Z",Y,2.5);Dot(d,50,45,5,5,R);
                        break;
                    case 45:
                        Line(d,"M28 28 Q23 14 31 10 M51 28 C37 19 57 17 52 8",a,4.8);
                        Line(d,"M66 40 Q94 32 89 53 Q84 66 64 64",K,10);Line(d,"M67 40 Q94 32 89 53 Q84 66 64 64",a,4);
                        Gem(d,49,80,39,8,a);
                        Cut(d,"M13 41 Q15 83 45 81 Q73 82 74 41Z",a);
                        Gem(d,43.5,41,30.5,10,c);Dot(d,44,43,26,6,b);
                        Shape(d,"M23 56 Q58 71 70 52 Q64 78 41 79Z",c);
                        Line(d,"M33 64 Q46 68 53 63",b,3);break;
                    case 46:
                        Shape(d,"M61 7 Q57 38 84 48 Q92 78 63 87 Q35 94 21 70 Q12 50 31 36 L11 56 Q19 34 50 22 L26 32Z",b);
                        Shape(d,"M58 19 Q30 34 35 58 L38 42 35 65 Q14 49 58 19Z M27 70 Q51 91 67 73 L63 81 Q31 87 27 70",c);
                        Dot(d,78,21,6,7,b);Dot(d,11,72,4,4,b);Dot(d,17,23,4,4,a);
                        Box(d,73,69,17,17,1,R);Line(d,"M79 73 V81 H84 V73",W,2);
                        break;
                    case 47:
                        Line(d,"M13 12 L13 89",K,6);Dot(d,13,11,6,6,Y,K,3);
                        Line(d,"M13 34 L25 27 M13 46 L28 60",b,3);
                        Cut(d,"M23 24 Q46 18 70 39 L92 27 85 50 91 72 70 61 Q39 71 23 60Z",a);
                        Shape(d,"M25 49 Q46 60 70 51 L86 64 70 57 26 59Z",c);
                        Gem(d,37,38,9.5,9.5,W);Dot(d,35,38,5,5,K);
                        Line(d,"M54 33 Q68 39 54 46 Q67 50 54 57 M67 40 Q79 46 67 51",b,4);break;
                    case 48:
                        Cut(d,"M84 60 Q48 81 30 51 Q20 29 42 11 Q2 19 11 58 Q21 91 54 89 Q81 87 87 59Z",a);
                        Cut(d,"M44 46 Q29 10 44 9 Q52 6 57 33 L70 11 Q89 5 73 40 Q92 59 68 67 Q41 71 36 56 Q34 49 44 46Z",W,3.5);
                        Dot(d,48,51,3.6,4,b);Dot(d,69,48,3.6,4,b);
                        Line(d,"M47 23 L50 34 M73 22 L66 34 M56 56 L60 57",R,3.3);
                        Twinkle(d,79,79,28,Y);break;
                    case 49:
                        Cut(d,"M9 55 C5 44 13 34 27 35 Q44 1 65 30 Q93 24 90 52 Q95 78 65 77 L30 77 Q11 78 20 62Z",b);
                        const string cloud="M14 54 Q35 57 28 47 Q24 41 16 46 M27 63 Q53 72 65 50 Q73 36 56 31 Q36 27 37 46 Q42 57 53 45 M52 68 Q74 70 80 53";
                        Line(d,cloud,a,7);Line(d,cloud,c,2.3);
                        Twinkle(d,21,20,22,Y);Twinkle(d,82,80,24,Y);break;
                    // Into the sky
                    case 50:
                        Line(d,"M36 56 L43 78 M65 56 L57 78",K,4);
                        Cut(d,"M39 67 C-1 33 23 8 51 9 C83 9 99 41 61 67Z",a);
                        Cut(d,"M47 66 Q21 16 50 10 Q80 16 54 66Z",c,3.2);
                        Shape(d,"M24 46 Q50 60 77 46 L59 65 40 65Z",b);
                        Box(d,37,73,26,17,4,Y,K,4);Line(d,"M42 78 H58",W,3);ShineMark(d,32,24);break;
                    case 51:
                        Cut(d,"M14 14 H36 V52 Q36 70 50 70 Q64 70 64 52 V14 H86 V55 C86 103 14 103 14 55Z",a);
                        Shape(d,"M50 72 Q66 71 66 53 V36 H84 V59 Q81 88 50 89Z",b);
                        Box(d,14,12,22,19,2,c,K,3.5);Box(d,64,12,22,19,2,c,K,3.5);
                        Shape(d,"M50 11 L40 37 49 35 45 55 61 28 52 30 57 11Z",Y,K,2.5);
                        Line(d,"M22 44 V57",W,4);break;
                    case 52:
                        Dot(d,50,77,10,10,a,K,4);
                        const string waves="M13 37 Q50 2 87 37 M24 49 Q50 24 76 49 M35 61 Q50 47 65 61";
                        Line(d,waves,b,13);Line(d,waves,B,6.5);
                        Dot(d,48,74,3,3,W);Twinkle(d,84,70,22,a);Twinkle(d,15,70,18,a);break;
                    case 53:
                        Cut(d,"M10 49 L40 42 31 12 45 11 61 38 Q91 25 92 42 Q92 51 65 56 L52 87 36 90 43 60 16 64 8 43Z",a);
                        Shape(d,"M40 44 L73 37 79 49 43 58Z",W);
                        Cut(d,"M11 55 L9 33 21 38 29 54Z",b,3.6);
                        Line(d,"M40 23 L50 21 M43 78 L53 77",W,4);Line(d,"M83 29 L88 55",b,5);break;
                    case 54:
                        Cut(d,"M37 38 L21 38 8 66 36 60 43 70 41 91 66 76 65 57Z",b);
                        Cut(d,"M25 57 Q37 16 88 11 Q84 63 46 74Z",c);
                        Shape(d,"M62 19 Q79 12 86 13 Q83 33 77 39Z",a);
                        Gem(d,56,42,12,12,a);Dot(d,53,39,4,4,W);
                        Cut(d,"M28 66 Q13 66 9 91 Q31 89 39 76Z",R,3.2);
                        Shape(d,"M26 69 L16 85 33 76Z",Y);break;
                    case 55:
                        Cut(d,"M50 9 L81 27 89 62 67 87 35 87 9 58 21 24Z",b);
                        Shape(d,"M49 11 L33 29 22 26Z M34 31 L52 18 76 29 62 39Z M72 40 L85 59 70 72 61 53Z M12 56 L24 34 37 61 28 71Z",a);
                        Shape(d,"M48 22 L56 50 76 34 66 66 78 62 54 86 36 76 39 57 26 32 46 48Z",Y);
                        Shape(d,"M51 49 L54 64 62 62 50 78 43 69Z",W);
                        Dot(d,80,13,5,6,a);Dot(d,11,19,4,5,R);break;
                    case 56:
                        for(int k=0;k<6;k++){
                            d.PushTransform(new RotateTransform(k*60,50,50));
                            const string twig="M49 10 L50 49 M37 18 L50 31 63 18";
                            Line(d,twig,b,9);Line(d,twig,a,4.5);
                            d.Pop();
                        }
                        Cut(d,"M50 33 L65 41 65 59 50 67 35 59 35 41Z",c,3.4);
                        Twinkle(d,50,50,31,B);break;
                    case 57:
                        Cut(d,"M30 9 H67 L47 38 H66 L18 84 33 52 H13Z",a);
                        Cut(d,"M67 30 L90 30 76 53 88 53 48 91 60 66 47 66Z",Y,3.5);
                        Shape(d,"M35 15 H48 L21 47Z",c);Twinkle(d,79,15,24,a);break;
                    case 58:
                        Box(d,12,24,71,52,11,b,K,4);Box(d,83,40,9,19,3,c,K,4);
                        Box(d,19,31,56,38,6,c);Box(d,21,33,42,34,4,a);
                        Line(d,"M34 35 V65 M49 35 V65",W,4);
                        Cut(d,"M52 12 L32 53 48 53 39 88 73 42 55 42 67 12Z",Y,3.5);
                        break;
                    case 59:
                        Cut(d,"M24 20 H76 Q78 37 56 50 Q78 62 76 82 H24 Q24 62 44 50 Q21 38 24 20Z",c);
                        Shape(d,"M31 32 H69 L52 49 52 64 71 78 H30 L48 64 48 49Z",a);
                        Shape(d,"M38 36 H61 L50 45Z M40 75 L50 64 62 75Z",Y);
                        Line(d,"M24 22 Q31 38 46 46",W,4);
                        Box(d,16,10,68,12,5,b,K,4);Box(d,16,78,68,12,5,b,K,4);
                        Twinkle(d,80,39,29,Y);Twinkle(d,17,60,24,Y);break;
                }
            }

            enum Motion { Drip, Rise, Wheel, Petal, Ice, Pulse, Buzz, Pendulum, Tail, Glide, Sail, Scuttle, Spout, Page, Ring, Rocket, Flicker, Flash }
            static readonly Motion[] Trails={
                Motion.Drip, Motion.Rise, Motion.Wheel, Motion.Petal, Motion.Ice, Motion.Pulse, Motion.Wheel, Motion.Rise, Motion.Tail, Motion.Pendulum,
                Motion.Buzz, Motion.Petal, Motion.Pendulum, Motion.Rise, Motion.Petal, Motion.Tail, Motion.Flicker, Motion.Drip, Motion.Ring, Motion.Glide,
                Motion.Sail, Motion.Pendulum, Motion.Scuttle, Motion.Ice, Motion.Rise, Motion.Glide, Motion.Pulse, Motion.Spout, Motion.Ring, Motion.Buzz,
                Motion.Page, Motion.Ring, Motion.Page, Motion.Petal, Motion.Pulse, Motion.Wheel, Motion.Rise, Motion.Wheel, Motion.Glide, Motion.Pendulum,
                Motion.Sail, Motion.Pendulum, Motion.Petal, Motion.Flicker, Motion.Rise, Motion.Sail, Motion.Drip, Motion.Glide, Motion.Scuttle, Motion.Tail,
                Motion.Rise, Motion.Wheel, Motion.Ring, Motion.Glide, Motion.Rocket, Motion.Flicker, Motion.Ice, Motion.Flash, Motion.Flash, Motion.Wheel
            };
            static readonly double[] Lane={16,30,42,56,68};
            internal static void Animate(DrawingContext d,Item it,double phase)
            {
                int n=it.Theme-Season833.SetStart;
                var path=Trails[n];
                for(int i=0;i<5;i++){
                    int side=(i&1)!=0?1:-1;
                    double t=(phase/(Math.PI*2)+i*.2+n*.047)%1;
                    double theta=t*2*Math.PI,s=Math.Sin(theta),c=Math.Cos(theta),glow=Math.Sin(Math.PI*t);
                    double x=50+side*(34+3*s),y=Lane[i],z=10+1.2*c,rotate=s*12,opacity=.93;
                    double flip=1;
                    switch(path){
                        case Motion.Drip:
                            y=11+65*t*t;x+=2*c;z=8+5*glow;opacity*=glow;rotate=5*c;
                            break;
                        case Motion.Rise:
                            y=75-64*t;x+=3*Math.Sin(theta*2+n);z=8+4*glow;opacity*=glow;
                            break;
                        case Motion.Wheel:
                            y+=5*c;rotate=side*360*t;z+=1.6*s;break;
                        case Motion.Petal:
                            x+=3*Math.Cos(theta*2);y=11+64*t;rotate=side*45+55*c;opacity*=glow;
                            flip=.72+.28*s;
                            break;
                        case Motion.Ice:
                            y=11+60*t;x+=4*c;rotate=side*180*t;opacity*=glow;z+=1.8*s;
                            break;
                        case Motion.Pulse:
                            y+=3*c;z=9+3.5*Math.Sin(theta*2);opacity=.77+.22*s;
                            break;
                        case Motion.Buzz:
                            x+=3*Math.Sin(theta*3);y+=5*Math.Cos(2*theta);
                            rotate=26*c;z+=1.4*s;
                            break;
                        case Motion.Pendulum:
                            y+=3*Math.Sin(theta*2);x+=2*s;rotate=38*s;z+=1.2*c;
                            break;
                        case Motion.Tail:
                            y+=6*s;x+=4*Math.Cos(2*theta);rotate=side*25*c;z+=1.5*s;
                            break;
                        case Motion.Glide:
                            x=50+side*(34+6.5*c);y+=4*s;rotate=side*13*s;
                            flip=n==53?-side:side;z+=1.5*c;break;
                        case Motion.Sail:
                            y+=4*Math.Sin(theta*2);x+=3*c;rotate=17*c;
                            break;
                        case Motion.Scuttle:
                            x+=4*s;y-=3*Math.Abs(Math.Sin(theta*3));rotate=7*Math.Sin(theta*4);
                            z=11+1.3*c;break;
                        case Motion.Spout:
                            y+=5*c;rotate=13*s;z=11+1.5*s;
                            for(int j=0;j<3;j++){
                                double f=(t*2+.12*j)%1;
                                d.PushOpacity(Math.Sin(f*Math.PI));
                                Dot(d,x+(j-1)*4*f,Math.Max(3,y-3-4*f*(1-f)*10),.75,1.25,B);
                                d.Pop();
                            }
                            break;
                        case Motion.Page:
                            y=12+t*60;rotate=side*30+28*c;opacity*=glow;flip=.65+.35*Math.Sin(theta*2);
                            break;
                        case Motion.Ring:
                            rotate=18*Math.Sin(5*theta);y+=4*c;z=10+1.7*s;
                            break;
                        case Motion.Rocket:
                            x=50+side*(39-11*t);y=74-62*t;flip=-side;rotate=side*29;
                            z=8+4*glow;opacity*=glow;break;
                        case Motion.Flicker:
                            y=73-61*t;x+=2.5*Math.Sin(theta*3);
                            z=9.7+1.8*Math.Sin(3*theta);opacity*=glow;rotate=10*c;
                            break;
                        case Motion.Flash:
                            y+=5*c;x+=1.5*Math.Sin(4*theta);rotate=13*Math.Cos(2*theta);
                            z=10+2*c;opacity=.54+.45*Math.Cos(3*theta);
                            break;
                    }
                    d.PushOpacity(opacity);
                    if(flip!=1)d.PushTransform(new ScaleTransform(flip,1,x,y));
                    Wear(d,it,x,y,z,rotate);
                    if(flip!=1)d.Pop();
                    d.Pop();
                }
            }
        }
    }
}
