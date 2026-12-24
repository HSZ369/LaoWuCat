using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Draw on the same 100 × 100 grid as the original pieces. Decoration()
        // caches and freezes the completed drawing for all sizes and poses.
        static void Satin(DrawingContext d,string path,string light,string shade,double angle=90,double width=3.6)
        {
            d.DrawGeometry(Fade(light,shade,angle),Pen(Rim,width),G(path));
        }
        static void Glint(DrawingContext d,double x,double y,double r,string color=White)
        {
            Place(d,x,y,r);
            Shape(d,"M0 -1 Q0 0 1 0 Q0 0 0 1 Q0 0 -1 0 Q0 0 0 -1Z",color);
            d.Pop();
        }
        static void ExtraHat(DrawingContext d,int n)
        {
            switch(n){
                case 28: // 竹编斗笠
                    O(d,50,68,46,12,"#AC6037");
                    Satin(d,"M5 65 Q11 59 44 18 Q50 10 56 18 Q89 59 95 65 Q53 83 5 65Z","#FFF4A5","#EFA448");
                    Stroke(d,"M49 21 L18 66 M49 21 L37 69 M51 21 L63 69 M51 21 L82 66","#BB7932",2.3);
                    Stroke(d,"M35 36 Q50 42 65 36 M25 49 Q50 58 75 49 M16 60 Q50 71 84 60","#BD7032",2.2);
                    Outline(d,"M38 24 Q50 7 62 24 L67 31 Q50 38 33 31Z",Scarlet,Rim,3);
                    O(d,50,17,6,5,Honey,Rim,3);
                    Stroke(d,"M78 72 V83",Rim,4);
                    Outline(d,"M72 92 L75 82 81 82 84 92 Q78 95 72 92Z","#E95354",Rim,2.8);
                    O(d,78,80,5,5,Honey,Rim,2.5);
                    break;
                case 29: // 云朵厨师帽
                    Satin(d,"M20 61 C-6 56 0 20 25 25 C32 4 67 4 75 25 C99 19 106 56 80 61 L77 79 H23Z",White,"#CEE5FA");
                    Stroke(d,"M25 26 Q22 32 26 37 M75 26 Q78 32 74 37 M30 46 Q36 53 36 66 M50 42 V68 M70 46 Q64 53 64 66","#8C9DB9",3);
                    Outline(d,"M20 65 Q50 61 80 65 V84 Q50 90 20 84Z",White);
                    Stroke(d,"M23 79 Q50 82 77 79",Scarlet,6);
                    Box(d,40,66,20,19,6,Scarlet,Rim,2.8);
                    Stroke(d,"M46 75 H54 M50 71 V79",Cream,3);
                    break;
                case 30: // 飞行护目镜
                    Outline(d,"M4 41 L21 34 79 34 96 41 V64 L78 68 H22 L4 64Z","#AB563D");
                    Stroke(d,"M8 49 H92",Honey,3);
                    Box(d,39,45,22,14,6,"#AF6745",Rim,3.6);
                    for(int i=0;i<2;i++){
                        int x=29+42*i;
                        O(d,x,52,21,25,"#FAC352");
                        d.DrawEllipse(Fade("#4E64A3","#67F5EB",75),Pen(Rim,3),new Point(x,52),15,18);
                        Place(d,x,52,1);
                        Stroke(d,"M-9 -1 Q-8 -11 1 -12",White,4);
                        Stroke(d,"M2 12 L8 6","#9AFFF4",3);
                        Dot(d,6,-6,2.4,2.4,White);
                        d.Pop();
                    }
                    break;
                case 31: // 珊瑚鹿角
                    for(int i=0;i<2;i++){
                        d.PushTransform(new MatrixTransform(i==0?Matrix.Identity:new Matrix(-1,0,0,1,100,0)));
                        const string branch="M34 77 Q32 48 21 37 L17 15 M24 42 Q12 41 9 29 M30 53 Q39 43 36 29";
                        Stroke(d,branch,Rim,13);Stroke(d,branch,"#FF8C8C",6.5);
                        Stroke(d,"M17 15 L18 22 M9 29 L11 33 M36 30 V35","#FFD39E",5);
                        Dot(d,20,39,2.7,2.7,Cream);
                        d.Pop();
                    }
                    Stroke(d,"M15 84 Q50 60 85 84",Rim,12);Stroke(d,"M15 84 Q50 60 85 84","#FFE4B4",6);
                    O(d,33,73,7,7,White,Rim,2.6);O(d,67,73,7,7,White,Rim,2.6);
                    Outline(d,"M50 54 L56 66 69 66 59 75 61 87 50 81 39 87 41 75 31 66 44 66Z",Honey,Rim,3);
                    break;
                case 32: // 醒狮帽
                    O(d,16,42,12,14,Scarlet);O(d,84,42,12,14,Scarlet);
                    Satin(d,"M11 65 Q11 24 50 21 Q89 24 89 65 L84 81 H16Z","#FF9C38","#DB2645");
                    for(int i=0;i<2;i++){
                        d.PushTransform(new MatrixTransform(i==0?Matrix.Identity:new Matrix(-1,0,0,1,100,0)));
                        O(d,29,48,18,18,Cream,Rim,3);
                        O(d,30,49,12,12,Honey,Rim,3);
                        Dot(d,32,50,8,8,Rim);Dot(d,29,46,3.6,3.6,White);
                        Outline(d,"M10 38 Q7 28 15 27 Q13 17 25 18 Q28 9 37 18 L49 36 Q24 26 10 38Z",Cream,Rim,3);
                        d.Pop();
                    }
                    Outline(d,"M12 66 Q50 74 88 66 Q99 82 81 81 Q77 91 65 85 Q59 95 50 87 Q41 95 35 85 Q23 91 19 81 Q1 82 12 66Z",Cream);
                    Box(d,23,68,54,11,6,"#C83148",Rim,2.5);
                    Stroke(d,"M35 71 V76 M45 71 V76 M55 71 V76 M65 71 V76",Cream,3);
                    Outline(d,"M50 54 Q36 48 37 61 Q42 67 50 68 Q58 67 63 61 Q64 48 50 54Z","#31C597",Rim,3);
                    O(d,50,23,11,12,Honey,Rim,3);O(d,50,23,5,6,"#38BBAF",Rim,2.3);
                    Dot(d,47,20,2.5,2.5,White);
                    break;
                case 33: // 奶酪鼠帽
                    O(d,25,28,16,16,"#9EA6C5");O(d,75,28,16,16,"#9EA6C5");
                    Dot(d,25,28,10,10,Rose);Dot(d,75,28,10,10,Rose);
                    O(d,50,47,29,25,"#B4BED6");
                    Dot(d,37,39,3.5,4.5,Rim);Dot(d,63,39,3.5,4.5,Rim);
                    Dot(d,50,46,5,3.8,"#813B4E");
                    Stroke(d,"M18 42 L29 46 M82 42 L71 46",Rim,2.7);
                    Outline(d,"M7 68 L35 50 93 61 66 76Z","#FFF493");
                    Outline(d,"M7 68 L66 76 V94 L7 84Z","#FFC143");
                    Outline(d,"M66 76 L93 61 V81 L66 94Z","#E98729");
                    Dot(d,20,77,5,4,"#DB8022");Dot(d,50,84,6,4,"#DB8022");Dot(d,60,63,7,3,"#F7AB29");
                    O(d,30,57,7,6,Cream,Rim,2.8);O(d,70,60,7,6,Cream,Rim,2.8);
                    break;
                case 34: // 深海水母
                    for(int i=0;i<4;i++){
                        Place(d,23+18*i,56,i==1||i==2?1:.74);
                        const string curl="M0 0 C12 18 -14 21 0 33";
                        Stroke(d,curl,Rim,11);Stroke(d,curl,i%2==0?"#8AEAFF":"#D2A5FF",5.5);
                        d.Pop();
                    }
                    Satin(d,"M8 52 Q13 10 50 10 Q87 10 92 52 Q94 68 78 59 Q68 72 56 61 Q50 68 44 61 Q32 72 22 59 Q6 68 8 52Z","#A8FBFF","#9F87ED");
                    Stroke(d,"M19 36 Q25 21 43 18",White,5);
                    Dot(d,34,44,3.5,5,Rim);Dot(d,66,44,3.5,5,Rim);
                    Stroke(d,"M44 47 Q50 54 56 47",Rim,3);
                    Dot(d,23,50,5,3,Rose);Dot(d,77,50,5,3,Rose);
                    Glint(d,64,27,10);Glint(d,78,34,5);
                    break;
                case 35: // 果冻章鱼
                    for(int i=0;i<2;i++){
                        d.PushTransform(new MatrixTransform(i==0?Matrix.Identity:new Matrix(-1,0,0,1,100,0)));
                        Outline(d,"M31 65 Q15 65 15 55 C12 43 0 54 7 69 Q14 79 25 75 Q10 86 23 90 Q34 92 41 75Z","#F35C75");
                        Dot(d,13,65,3,3,"#FFE8B1");Dot(d,23,83,3,3,"#FFE8B1");
                        d.Pop();
                    }
                    O(d,40,78,9,13,Rose);O(d,60,78,9,13,Rose);
                    Satin(d,"M50 11 C91 9 96 69 66 74 Q50 79 34 74 C4 69 9 9 50 11Z","#FEB3CF","#FE5667");
                    Stroke(d,"M28 34 Q32 23 45 21",Cream,5);
                    Dot(d,34,46,4,5,Rim);Dot(d,66,46,4,5,Rim);
                    O(d,50,58,11,9,"#FFD5BA",Rim,3);Dot(d,50,58,5,4,"#BE3049");
                    Place(d,51,4,.39);Ribbon(d,Honey,Cream);d.Pop();
                    break;
                case 36: // 蜜蜂触角
                    Stroke(d,"M41 62 Q38 30 20 20 M59 62 Q62 30 80 20",Rim,7);
                    O(d,19,21,12,12,Honey);O(d,81,21,12,12,Honey);
                    Shine(d,16,17);Shine(d,78,17);
                    Stroke(d,"M10 82 Q50 51 90 82",Rim,15);Stroke(d,"M10 82 Q50 51 90 82",Honey,8);
                    Outline(d,"M46 66 C8 69 8 34 28 43 Q40 47 46 66Z M54 66 C92 69 92 34 72 43 Q60 47 54 66Z","#D2F7FF");
                    O(d,50,69,17,21,"#FFCF3D");
                    Shape(d,"M35 60 Q50 67 65 60 L67 67 Q50 75 33 67Z M34 74 Q50 81 66 74 L62 83 Q50 88 38 83Z",Rim);
                    Stroke(d,"M44 55 H50",White,3.7);
                    break;
                case 37: // 冰晶皇冠
                    Outline(d,"M17 74 L6 28 33 43 47 75Z M83 74 L94 28 67 43 53 75Z","#8AABFE");
                    Shape(d,"M9 32 L29 68 18 69Z M91 32 L71 68 82 69Z","#D7F7FF");
                    Outline(d,"M27 72 L21 32 30 18 48 39 52 39 70 18 79 32 73 72Z","#88E1FC");
                    Stroke(d,"M30 22 L36 60 M70 22 L64 60",White,3);
                    Satin(d,"M50 6 L67 34 60 73 H40 L33 34Z",White,"#45C6F6");
                    Shape(d,"M50 10 L50 42 36 34Z M50 42 L64 34 59 69 50 72Z","#4D96DA");
                    Stroke(d,"M36 34 L50 42 64 34",White,2.8);
                    Outline(d,"M13 64 Q50 73 87 64 L82 82 Q50 93 18 82Z","#E8FAFF");
                    Outline(d,"M50 60 L64 76 50 91 36 76Z",Lilac,Rim,3);
                    Glint(d,49,73,9);Dot(d,27,76,4,4,Sky);Dot(d,73,76,4,4,Sky);
                    break;
                case 38: // 向日葵草帽
                    O(d,50,72,46,14,"#FCD779");
                    Satin(d,"M18 67 Q16 24 49 23 Q85 22 82 67 Q50 74 18 67Z","#FFF3AC","#F6BE60");
                    Stroke(d,"M26 41 Q47 46 71 39 M23 49 Q44 54 73 48","#C58A3F",2.4);
                    Outline(d,"M18 53 Q50 61 82 53 L83 67 Q52 79 17 67Z","#48B79B",Rim,3);
                    Outline(d,"M70 53 Q95 37 94 63 Q81 71 70 53Z","#72C57D",Rim,2.8);
                    Place(d,46,18,.49);Blossom(d,9,Honey,"#965235");d.Pop();
                    Dot(d,69,41,2.5,2.5,"#E6A560");
                    Stroke(d,"M14 71 Q28 78 44 78",Cream,3);
                    break;
                case 39: // 糖果风车
                    Box(d,45,42,10,51,5,"#DFA265",Rim,3);
                    for(int i=0;i<4;i++){
                        d.PushTransform(new RotateTransform(i*90,50,45));
                        string color=i==0?"#FB6088":i==1?"#FFBE44":i==2?"#6ADBB9":"#75B9FE";
                        Outline(d,"M50 45 L14 9 H50 Q68 24 50 45Z",color,Rim,3);
                        Stroke(d,"M26 14 L45 33 M41 14 L49 22",Cream,3.5);
                        Outline(d,"M50 45 Q31 38 50 9 Q66 23 50 45Z",color,Rim,2.6);
                        d.Pop();
                    }
                    O(d,50,45,11,11,Honey,Rim,3.5);Shine(d,48,42);
                    break;
                case 40: // 摇滚耳机
                    Stroke(d,"M13 62 C11 0 89 0 87 62",Rim,15);
                    Stroke(d,"M13 62 C11 0 89 0 87 62","#9678F8",8);
                    Stroke(d,"M19 33 Q28 16 51 15","#E5C6FF",3);
                    for(int i=0;i<2;i++){
                        d.PushTransform(new MatrixTransform(i==0?Matrix.Identity:new Matrix(-1,0,0,1,100,0)));
                        Box(d,6,48,23,33,9,"#576281",Rim,3.4);
                        Box(d,18,42,17,44,7,"#AC8CFF",Rim,3.6);
                        Stroke(d,"M25 50 V76","#EBDFFF",3);
                        Dot(d,11,66,3,6,"#69F2E7");
                        d.Pop();
                    }
                    Outline(d,"M41 56 L51 32 H62 L54 47 H65 L44 72 48 56Z",Honey,Rim,3.2);
                    break;
                case 41: // 云端飞艇
                    Outline(d,"M67 42 L77 16 H94 L89 39 95 62 H77Z","#F1695F");
                    Stroke(d,"M33 53 L41 75 M65 54 L59 75",Rim,4);
                    Box(d,33,68,34,16,7,"#D98455",Rim,3.5);
                    Stroke(d,"M40 74 H60","#FFF6AB",4);
                    Satin(d,"M4 43 C4 7 74 10 89 41 C75 69 4 80 4 43Z","#C9FCFF","#61B9F1");
                    Outline(d,"M5 44 Q24 11 87 41 Q28 61 5 44Z",Cream,Rim,2.5);
                    Shape(d,"M14 36 Q43 26 81 41 Q30 41 8 44Z",Scarlet);
                    Outline(d,"M71 41 L95 34 95 48Z","#FFBC46",Rim,2.7);
                    Dot(d,19,54,3,3,White);Dot(d,30,56,3,3,White);Dot(d,41,56,3,3,White);
                    break;
                case 42: // 福气锦鲤
                    Outline(d,"M63 46 Q74 21 95 19 L87 45 96 72 Q72 68 61 56Z",Scarlet);
                    Stroke(d,"M77 39 L85 31 M77 54 L88 62",Honey,3.4);
                    Outline(d,"M27 33 Q54 5 64 21 L58 37 46 61 Q48 87 24 78 L31 59Z","#FFB645");
                    Satin(d,"M5 50 C5 18 51 14 76 50 C55 79 6 82 5 50Z",White,"#FFE2B0");
                    Shape(d,"M10 37 Q31 16 52 31 Q49 50 35 43 Q22 31 10 37 M50 64 Q42 46 61 44 L69 52 Q61 62 50 64Z","#EF4E45");
                    Dot(d,20,46,6,6,Rim);Dot(d,18,44,2.3,2.3,White);
                    Stroke(d,"M8 56 Q16 58 20 54 M29 47 Q33 57 26 65",Rim,2.7);
                    O(d,55,71,15,15,Honey,Rim,3.2);
                    Box(d,50,66,10,10,1,"#D16329",Rim,2.5);
                    Stroke(d,"M45 67 L49 62",White,3);
                    break;
                case 43: // 泡泡浴帽
                    Satin(d,"M12 72 Q-2 61 10 48 Q4 31 24 29 Q28 13 43 18 Q61 5 72 23 Q91 19 89 39 Q103 52 89 66 Q87 81 71 79Z","#EBFFFF","#7BDAD1");
                    Stroke(d,"M15 68 Q50 61 85 69",Rim,18);Stroke(d,"M15 68 Q50 61 85 69","#B2A3FC",11);
                    for(int i=0;i<7;i++){
                        int x=14+i*12,y=76-(3-Math.Abs(3-i))*2;
                        O(d,x,y,7.8,8,White,Rim,2.7);
                    }
                    O(d,29,44,9,9,"#CCA4DBFF","#5A8EAF",2.5);Dot(d,26,41,3,3,White);
                    O(d,42,29,6,6,"#CCFFDDDE","#BB809B",2.3);Dot(d,40,27,2,2,White);
                    Place(d,48,22,.44);Blossom(d,6,"#FF8FAA",Honey);d.Pop();
                    O(d,84,13,7,7,"#DDD6FFFF","#427E9C",2.6);Dot(d,82,11,2.6,2.6,White);
                    break;
                case 44: // 白鸽信使
                    Outline(d,"M23 55 Q21 40 36 33 L57 25 69 41 94 27 89 44 96 47 Q77 62 63 64 Q26 81 23 55Z",White);
                    Outline(d,"M39 46 Q6 34 19 12 Q35 24 50 17 L69 8 Q81 14 72 24 Q82 28 68 37 Q66 51 39 46Z","#FBFEFF");
                    Stroke(d,"M49 30 Q61 30 72 24 M50 40 L68 36","#93B9D7",3);
                    O(d,29,47,17,16,White);Dot(d,23,44,3.5,4,Rim);
                    Outline(d,"M14 46 L4 55 18 56Z",Honey,Rim,2.7);
                    Box(d,11,58,51,32,6,"#FFDAA1",Rim,3.3);
                    Stroke(d,"M15 62 L36 77 58 62 M15 86 L29 73 M58 86 L44 73","#AF603E",2.7);
                    O(d,36,75,7,7,Scarlet,Rim,2.4);Dot(d,34,73,2,2,White);
                    break;
                case 45: // 月桂花环
                    for(int i=0;i<2;i++){
                        d.PushTransform(new MatrixTransform(i==0?Matrix.Identity:new Matrix(-1,0,0,1,100,0)));
                        Stroke(d,"M51 82 Q6 66 19 26",Rim,7);
                        Stroke(d,"M51 82 Q6 66 19 26",Honey,3);
                        Outline(d,"M18 38 Q9 20 30 10 Q33 28 18 38Z M19 59 Q-1 54 5 32 Q23 39 19 59Z M31 75 Q14 82 9 61 Q24 61 31 75Z","#59C191",Rim,3);
                        Outline(d,"M20 49 Q17 31 40 32 Q36 49 20 49Z M26 65 Q24 47 44 50 Q43 66 26 65Z","#B6DE67",Rim,3);
                        Dot(d,26,54,3,3,Cream);Dot(d,24,23,2.5,2.5,Cream);
                        O(d,35,76,6,6,Honey,Rim,2.6);
                        d.Pop();
                    }
                    Place(d,30,54,.40);Blossom(d,5,"#FF90A8",Honey);d.Pop();
                    break;
            }
        }
        static void PendantCord(DrawingContext d,string color,string edge)
        {
            const string curve="M10 17 Q50 49 90 17";
            Stroke(d,curve,Rim,17);Stroke(d,curve,color,11);
            Stroke(d,"M11 14 Q50 44 89 14",edge,2.4);
            O(d,50,37,7,8,null,Rim,7);
            O(d,50,37,7,8,null,Honey,3.2);
        }
        static void ExtraNeck(DrawingContext d,int n)
        {
            switch(n){
                case 22: // 樱桃双果
                    PendantCord(d,"#E5516C","#FFCBBB");
                    Stroke(d,"M31 70 Q46 62 50 39 Q53 58 69 70",Rim,8);
                    Stroke(d,"M31 70 Q46 62 50 39 Q53 58 69 70","#75B660",3.3);
                    Outline(d,"M51 41 Q65 28 84 41 Q75 56 51 41Z","#75C56D",Rim,3);
                    O(d,32,72,18,17,"#DE304B");
                    O(d,67,72,18,17,"#FD586C");
                    Stroke(d,"M21 70 Q23 63 29 63 M56 70 Q58 63 64 63","#FFD5D3",4.4);
                    break;
                case 23: // 月牙宝石
                    PendantCord(d,"#68519E","#9AA6FF");
                    Satin(d,"M53 36 C32 64 55 85 81 68 C66 106 15 88 22 56 Q27 32 53 36Z","#FFF3A0","#FFA22B",45);
                    Stroke(d,"M29 60 Q29 49 38 45",Cream,3.7);
                    Outline(d,"M67 34 L82 49 67 66 53 49Z","#69DAED",Rim,3);
                    Shape(d,"M67 39 V60 L56 49Z",White);
                    Glint(d,34,71,6);
                    break;
                case 24: // 彩釉风铃
                    PendantCord(d,"#1AB9BD","#A7FFDE");
                    Stroke(d,"M50 64 V80",Rim,4);
                    Outline(d,"M42 77 L61 72 67 89 48 94Z","#F66976",Rim,2.8);
                    Stroke(d,"M53 79 L56 87",Cream,3);
                    Satin(d,"M21 67 Q21 36 50 36 Q79 36 79 67 Q49 76 21 67Z","#B7E7FF","#4E8BE2");
                    O(d,50,67,29,5.5,"#9AF6F2",Rim,2.8);
                    O(d,50,69,5,6,Honey,Rim,2.2);
                    Stroke(d,"M31 53 Q34 45 44 44",White,4);
                    Place(d,49,39,.25);Blossom(d,5,"#FFA4BD",Honey);d.Pop();
                    break;
                case 25: // 奶酪徽章
                    PendantCord(d,"#3967A8","#96C9FF");
                    Outline(d,"M17 56 L52 35 Q73 39 83 52 L49 74Z","#FFEE89");
                    Outline(d,"M17 56 L51 67 83 52 V82 L51 94 17 81 V76 Q29 74 17 65Z","#FFC93F");
                    Shape(d,"M53 68 L81 55 V80 L53 91Z","#F79A29");
                    Stroke(d,"M51 68 V92",Rim,3);
                    Dot(d,50,49,6,4,"#ED982D");Dot(d,35,55,4,3,"#EFAB40");
                    Dot(d,37,75,6,7,"#E88B29");Dot(d,66,73,5,6,"#C6631E");
                    Stroke(d,"M32 52 L41 47",White,3);
                    break;
                case 26: // 翡翠平安扣
                    PendantCord(d,"#D9364A","#FFAE66");
                    Stroke(d,"M50 78 V94 M43 93 L48 82 M57 93 L52 82","#A33B31",4.3);
                    O(d,50,59,25,25,"#23A978");
                    O(d,50,57,20,19,"#64DEB4","#3CC798",2);
                    O(d,50,59,9,9,"#F8EDC5","#126C61",3.2);
                    Stroke(d,"M35 54 Q37 44 47 43",White,4);
                    Stroke(d,"M52 75 Q61 74 65 67","#B1FFD2",3.3);
                    Box(d,44,32,12,14,3,"#FFBC46",Rim,2.8);
                    O(d,50,84,5,4,Honey,Rim,2.6);
                    break;
                case 27: // 珍珠贝壳
                    PendantCord(d,"#9171C4","#F3C9FD");
                    Satin(d,"M36 83 Q5 68 16 52 Q15 39 32 41 Q39 25 50 37 Q61 25 68 41 Q85 39 84 52 Q95 68 64 83Z","#FFD3CC","#E867AB");
                    Stroke(d,"M20 55 L39 71 M32 43 L44 66 M50 38 V65 M68 43 L56 66 M80 55 L61 71","#AB477B",3);
                    O(d,50,79,24,10,"#FD80A9",Rim,3);
                    d.DrawEllipse(Fade(White,"#A4D9FB",65),Pen(Rim,3.3),new Point(50,68),15,15);
                    Shine(d,46,62);Glint(d,72,49,6);
                    break;
                case 28: // 珐琅蝴蝶
                    PendantCord(d,"#314E83",Honey);
                    for(int i=0;i<2;i++){
                        d.PushTransform(new MatrixTransform(i==0?Matrix.Identity:new Matrix(-1,0,0,1,100,0)));
                        Satin(d,"M50 63 C19 21 2 39 15 61 L25 68 Q9 86 30 89 Q43 90 50 67Z","#6AF8EA","#5B53C7",65);
                        Stroke(d,"M41 62 L22 58 21 49 M40 69 L30 79",Honey,3.2);
                        Dot(d,29,51,4,4,Cream);Dot(d,28,79,3,3,White);
                        d.Pop();
                    }
                    O(d,50,65,7,18,Honey,Rim,3);O(d,50,48,6,6,"#FFF2B8",Rim,3);
                    break;
                case 29: // 蜜蜂胸针
                    PendantCord(d,"#F49730","#FFEE85");
                    Outline(d,"M38 68 C24 41 1 56 14 74 Q29 87 38 68Z M62 68 C76 41 99 56 86 74 Q71 87 62 68Z","#BAF0FF");
                    Stroke(d,"M40 50 L31 40 M60 50 L69 40",Rim,4.3);
                    Dot(d,30,39,4,4,Rim);Dot(d,70,39,4,4,Rim);
                    O(d,50,66,21,24,Honey);
                    Shape(d,"M29 63 Q50 70 71 63 V71 Q50 78 29 71Z M32 78 Q50 83 68 78 Q63 92 50 93 Q37 91 32 78Z",Rim);
                    Dot(d,42,55,3,4,Rim);Dot(d,58,55,3,4,Rim);
                    Stroke(d,"M47 59 Q50 62 53 59",Rim,2.3);Dot(d,23,64,5,3,White);
                    break;
                case 30: // 柿柿如意
                    PendantCord(d,"#6DBE93","#FFE890");
                    Satin(d,"M17 61 C18 33 81 33 83 61 Q85 90 50 90 Q15 90 17 61Z","#FFB134","#F05436");
                    Stroke(d,"M32 59 Q28 50 40 49 M23 58 L22 65","#FFF0A4",4.5);
                    Outline(d,"M50 42 Q67 29 75 45 L59 49 60 59 49 53 Q39 59 29 55 L38 46 26 41 Q34 30 50 42Z","#75CA72",Rim,3);
                    Stroke(d,"M50 45 L54 37",Rim,5);
                    Glint(d,66,66,7,"#FFF0AF");
                    break;
                case 31: // 小熊饼干
                    PendantCord(d,"#905237","#F7CE8F");
                    O(d,28,48,13,13,"#E39D57");O(d,72,48,13,13,"#E39D57");
                    Dot(d,28,48,7,7,"#B77442");Dot(d,72,48,7,7,"#B77442");
                    O(d,50,66,31,25,"#EAA858");
                    O(d,50,66,26,20,"#FFC978","#C78344",2.5);
                    Dot(d,38,60,3.5,4,Rim);Dot(d,62,60,3.5,4,Rim);
                    Dot(d,50,72,12,9,"#FFF0CA");Dot(d,50,67,5,3.5,Rim);
                    Stroke(d,"M50 68 V73 M43 73 Q46 77 50 73 Q54 77 57 73",Rim,2.4);
                    Dot(d,30,68,3.5,2.5,Scarlet);Dot(d,70,68,3.5,2.5,Scarlet);
                    break;
                case 32: // 猫爪奖牌
                    Outline(d,"M6 17 L26 9 55 42 38 58Z","#E0455B");
                    Outline(d,"M94 17 L74 9 45 42 62 58Z","#4589DF");
                    Stroke(d,"M18 16 L45 46 M82 16 L55 46",White,4);
                    O(d,50,63,31,31,"#FAAD2F");
                    O(d,50,63,24.5,24.5,"#FFE587","#B56725",2.5);
                    Shape(d,"M50 58 C43 57 31 71 40 75 Q44 77 50 74 Q56 77 60 75 C69 71 57 57 50 58Z","#AE572A");
                    for(int j=0;j<4;j++)Dot(d,35+10*j,j==0||j==3?57:51,3.7,4.7,"#AE572A");
                    Glint(d,72,44,8);
                    break;
                case 33: // 学院领结
                    Outline(d,"M10 17 Q50 37 90 17 L96 53 73 75 50 52 27 75 4 53Z","#486997");
                    Outline(d,"M10 17 Q50 37 90 17 L73 50 50 38 27 50Z",White);
                    Stroke(d,"M10 50 L27 66 43 49 M90 50 L73 66 57 49",Honey,3);
                    Outline(d,"M48 49 L26 84 40 82 46 91 53 55 60 91 66 82 78 84 55 49Z","#C53C51",Rim,3);
                    Outline(d,"M49 46 C15 19 16 37 21 60 Q25 68 50 54 Q75 68 79 60 C84 37 85 19 49 46Z","#F55A5F");
                    Stroke(d,"M29 47 L41 50 M71 47 L59 50","#98324A",3.4);
                    Box(d,42,40,16,18,5,Honey,Rim,3.2);
                    Dot(d,50,49,4,4,"#FFFCD9");
                    break;
                case 34: // 星际领巾
                    Satin(d,"M5 23 Q50 36 95 23 Q87 55 50 93 Q13 55 5 23Z","#282C69","#9564D4",65);
                    Outline(d,"M10 13 Q50 27 90 13 Q99 18 95 27 Q50 42 5 27 Q1 18 10 13Z","#6160C9");
                    Stroke(d,"M17 23 Q42 31 70 26","#C5A3FF",3.8);
                    O(d,50,55,15,15,"#EC83BF",Rim,3);
                    Stroke(d,"M38 54 Q14 76 60 55 Q81 44 66 44",Rim,7);
                    Stroke(d,"M38 54 Q14 76 60 55 Q81 44 66 44","#FFDA6A",3.7);
                    Dot(d,47,47,3,3,White);
                    Glint(d,26,42,7);Glint(d,73,37,4);Glint(d,51,78,4);Dot(d,68,59,2.5,2.5,White);
                    break;
                case 35: // 草莓围兜
                    Outline(d,"M12 11 Q50 36 88 11 Q101 18 88 32 Q99 46 86 52 Q94 69 76 73 Q76 89 62 86 Q50 99 38 86 Q24 89 24 73 Q6 69 14 52 Q1 46 12 32 Q-1 18 12 11Z",Cream);
                    Outline(d,"M16 21 Q50 44 84 21 L79 59 Q50 100 21 59Z","#FFB8CD",Rim,2.7);
                    Stroke(d,"M16 30 L23 50 M84 30 L77 50","#FFF1D3",3.2);
                    Outline(d,"M50 44 Q79 34 64 59 L55 72 Q50 78 45 72 L36 59 Q21 34 50 44Z","#F03854",Rim,3);
                    Outline(d,"M50 39 L58 34 59 39 67 40 56 46 50 43 44 46 33 40 41 39 42 34Z","#67BF74",Rim,2.5);
                    Stroke(d,"M41 52 V55 M59 52 V55 M50 60 V64",Cream,3);
                    break;
                case 36: // 冰雪毛领
                    Satin(d,"M8 32 Q-1 16 19 15 Q32 8 39 22 Q50 14 61 22 Q68 8 81 15 Q101 16 92 32 Q104 49 89 55 Q89 70 75 66 Q68 79 56 68 L44 68 Q32 79 25 66 Q11 70 11 55 Q-4 49 8 32Z",White,"#98D5FF");
                    Stroke(d,"M14 40 Q27 36 30 49 Q39 43 43 51 M86 40 Q73 36 70 49 Q61 43 57 51","#80ABCF",3);
                    O(d,50,67,24,24,"#5799E5");
                    for(int i=0;i<6;i++){
                        d.PushTransform(new RotateTransform(i*60,50,67));
                        Stroke(d,"M50 67 V49 M45 53 L50 57 55 53",White,3);
                        d.Pop();
                    }
                    Dot(d,50,67,4.5,4.5,"#BBFCFF");
                    Glint(d,18,28,6,"#75B9EA");Glint(d,82,28,6,"#75B9EA");
                    break;
                case 37: // 黑白琴键
                    Outline(d,"M5 24 Q50 42 95 24 L91 67 Q50 84 9 67Z","#FFFFF8");
                    Stroke(d,"M19 31 L22 70 M34 33 L36 73 M50 35 V74 M66 33 L64 73 M81 31 L78 70",Rim,2.3);
                    Stroke(d,"M19 31 L20 54 M34 33 L35 57 M66 33 L65 57 M81 31 L80 54","#37354D",8);
                    Outline(d,"M5 17 Q50 32 95 17 V27 Q50 42 5 27Z","#383346",Rim,3);
                    Stroke(d,"M55 81 V49 L71 43",Rim,7);
                    Stroke(d,"M55 81 V49 L71 43",Scarlet,3.4);
                    O(d,46,81,11,8,Scarlet,Rim,3.2);Dot(d,43,79,3,2,White);
                    break;
                case 38: // 猫眼怀表
                    PendantCord(d,"#704E57","#EEAF63");
                    Outline(d,"M24 59 L23 31 43 45 57 45 77 31 76 59Z","#FDB454");
                    O(d,50,64,29,29,"#FFBF4A");O(d,50,64,23,23,"#277481",Rim,3);
                    for(int i=0;i<12;i++){
                        d.PushTransform(new RotateTransform(i*30,50,64));
                        Stroke(d,i%3==0?"M50 44 V48":"M50 44 V45",Cream,2.4);
                        d.Pop();
                    }
                    Stroke(d,"M40 56 L50 64 61 52",White,3.7);
                    Dot(d,50,64,4,4,Honey);Glint(d,32,41,7);
                    break;
                case 39: // 如意盘扣
                    Satin(d,"M6 18 Q29 31 50 28 Q71 31 94 18 L91 63 Q68 69 50 89 Q32 69 9 63Z","#F66658","#AA204C");
                    Outline(d,"M9 12 Q31 19 48 34 L51 48 6 27Z M91 12 Q69 19 52 34 L49 48 94 27Z","#EF4553",Rim,3.2);
                    Stroke(d,"M11 23 Q48 36 50 47 Q52 36 89 23 M50 47 V81",Honey,4);
                    for(int i=0;i<2;i++){
                        d.PushTransform(new MatrixTransform(i==0?Matrix.Identity:new Matrix(-1,0,0,1,100,0)));
                        const string loop="M46 53 Q33 32 24 43 Q18 55 46 53 Q33 72 25 63 Q15 52 46 53";
                        Stroke(d,loop,"#982D30",7.5);Stroke(d,loop,"#FFD773",4.5);
                        d.Pop();
                    }
                    O(d,50,53,10,10,Honey,Rim,3);O(d,50,53,6,6,"#47C5A0",Rim,2.2);
                    Dot(d,48,50,2.6,2.6,White);
                    break;
            }
        }
    }
}
