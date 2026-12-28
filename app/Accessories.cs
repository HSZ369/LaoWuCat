using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        const string Rim="#492F35", Honey="#FFC74A", Scarlet="#F05458", Rose="#FF98B9", Aqua="#68DAB1", Sky="#82C4FD", Lilac="#A397FF", Cream="#FFF4DF";
        static void Outline(DrawingContext d,string data,string fill,string stroke=Rim,double w=3.6){Shape(d,data,fill,stroke,w);}
        static void O(DrawingContext d,double x,double y,double a,double b,string color,string stroke=Rim,double w=3.6){Dot(d,x,y,a,b,color,stroke,w);}
        static void Stroke(DrawingContext d,string path,string stroke=Rim,double w=3.6){Shape(d,path,null,stroke,w);}
        static void Shine(DrawingContext d,double x,double y){Dot(d,x,y,5,3,White);}
        static void Smiley(DrawingContext d,double y)
        {
            Dot(d,38,y,3,4,Rim);Dot(d,62,y,3,4,Rim);
            Stroke(d,"M46 59 Q50 64 54 59",Rim,2.6);
        }
        static void Blossom(DrawingContext d,int count,string color,string center)
        {
            for(int i=0;i<count;i++){d.PushTransform(new RotateTransform(i*360.0/count,50,50));O(d,50,28,14,20,color,Rim,2.5);d.Pop();}
            O(d,50,50,17,17,center,Rim,3);
        }
        static void Ribbon(DrawingContext d,string color,string middle)
        {
            Outline(d,"M50 45 L34 86 25 74 10 75 38 41 M50 45 L66 86 75 74 90 75 62 41",color);
            Outline(d,"M49 43 Q9 -1 7 31 Q4 48 10 65 Q16 77 49 53 Q90 80 92 61 Q98 34 90 22 Q84 10 49 43Z",color);
            Stroke(d,"M25 40 L42 46 27 53 M75 40 L58 46 73 53",Rim,3);
            Box(d,39,33,22,28,8,middle,Rim,3.5);
            Stroke(d,"M16 35 Q14 22 26 30 M46 40 L51 40",White,3.5);
        }
        static void Star(DrawingContext d,string color)
        {
            Outline(d,"M45 11 Q50 3 55 11 L67 34 90 37 Q99 39 91 48 L75 63 79 86 Q80 94 70 90 L50 79 29 90 Q19 94 21 85 L25 63 8 47 Q1 38 11 37 L34 34Z",color);
            Stroke(d,"M40 36 L49 20",White,5);
        }
        static void Heart(DrawingContext d,string color)
        {
            Outline(d,"M50 89 C33 75 3 56 6 31 Q13 1 40 15 L50 25 Q67 3 85 17 C113 46 72 74 50 89Z",color);
            Stroke(d,"M17 36 Q19 24 29 24",White,6);
        }
        static void Hat(DrawingContext d,int n)
        {
            if(n>=28){ExtraHat(d,n);return;}
            switch(n){
            case 0:
                Stroke(d,"M50 88 Q57 58 42 38",Rim,12);Stroke(d,"M50 88 Q57 58 42 38","#76CA60",6);
                Outline(d,"M50 55 Q48 17 6 22 Q2 59 50 55Z","#A4E566");
                Outline(d,"M51 60 Q50 12 94 14 Q96 57 51 60Z","#51C580");Stroke(d,"M28 39 L48 53 M75 34 L53 57","#307251",3);break;
            case 1:
                Outline(d,"M16 81 L6 28 31 49 50 12 69 49 94 28 84 81 Q54 95 16 81Z",Honey);
                Outline(d,"M15 73 Q52 83 85 73 L84 85 Q48 95 16 85Z","#FFA532");Outline(d,"M50 39 L61 54 50 67 39 54Z",Scarlet);
                O(d,8,25,6,6,Honey);O(d,50,11,6,6,Honey);O(d,92,25,6,6,Honey);break;
            case 2:
                Outline(d,"M19 81 L19 47 C-14 26 29 7 50 15 C83 5 109 33 81 47 L81 81 Q82 91 70 91 L30 91 Q19 91 19 81Z","#E1964E");
                Shape(d,"M27 82 L27 42 C4 27 34 18 50 24 Q98 18 73 42 L73 82Z",Cream);
                Smiley(d,50);Dot(d,31,61,5,3,Rose);Dot(d,69,61,5,3,Rose);break;
            case 3:
                Outline(d,"M20 51 C0 2 71 2 60 48 Q76 50 91 40 C98 80 79 90 47 90 Q7 91 10 72 Q11 59 20 51Z","#FFDC54");
                Dot(d,28,34,4,5,Rim);Outline(d,"M16 38 Q-1 39 8 49 Q16 55 25 45Z",Orange);Stroke(d,"M42 61 Q65 79 76 58","#CA782B",4);Shine(d,39,22);break;
            case 4:
                Outline(d,"M48 34 Q45 14 31 14 Q45 8 53 23 Q57 8 72 11 L57 34Z",Aqua);
                Outline(d,"M17 78 Q-4 71 12 48 C31 13 91 20 94 57 Q98 71 82 78Z","#F76472");
                Box(d,15,73,70,13,5,"#BB404A",Rim,3.8);
                Stroke(d,"M30 46 l2 5 M52 40 l2 5 M70 55 l1 5 M42 60 l1 4 M19 60 l1 4",Cream,4);break;
            case 5:case 12:
                if(n==5){
                    O(d,22,54,19,22,"#C58860");O(d,78,54,19,22,"#C58860");
                    O(d,22,54,11,13,"#F6D0B0");O(d,78,54,11,13,"#F6D0B0");
                }else{
                    Outline(d,"M24 79 Q-8 6 18 5 Q40 3 43 74 M58 73 Q63 2 83 6 Q107 12 75 79",Cream);
                    Stroke(d,"M21 25 Q31 45 32 63 M80 25 Q70 44 69 63",Rose,10);
                }
                Stroke(d,"M15 85 Q49 56 85 85",Rim,13);Stroke(d,"M15 85 Q49 56 85 85",n==5?"#C58860":Cream,6.5);break;
            case 6:
                Outline(d,"M19 76 Q33 43 31 17 Q62 0 79 21 L57 24 80 73Z","#604894");
                Outline(d,"M24 62 Q45 69 71 58 L78 73 22 76Z",Orange);
                O(d,50,79,46,10,"#614894");Dot(d,47,39,5,6,Honey);Box(d,43,60,15,14,3,Honey,Rim,3);break;
            case 7:Place(d,0,11,1);Ribbon(d,"#DA385C","#FF8996");d.Pop();break;
            case 8:
                Outline(d,"M10 76 L23 29 Q49 20 77 29 L90 76 Q95 95 50 92 Q5 95 10 76Z","#FFE082");
                Outline(d,"M20 40 L23 27 Q50 15 77 27 L81 46 Q71 48 66 40 Q61 61 49 40 Q29 54 20 40Z","#BC6941");Smiley(d,56);O(d,52,17,11,10,Scarlet);break;
            case 9:
                Outline(d,"M26 79 L47 8 Q50 2 53 8 L74 79Z","#FFD273");Stroke(d,"M39 36 L56 24 M32 57 L62 41 M30 75 L69 56","#C366A6",6);
                O(d,25,80,17,12,Rose);O(d,75,80,17,12,Sky);O(d,50,78,17,15,Lilac);break;
            case 10:
                Outline(d,"M12 80 L49 12 87 80 Q49 94 12 80Z",Sky);Outline(d,"M29 49 L59 31 67 45 16 73Z",Honey);
                Outline(d,"M38 85 L75 59 84 73 66 86Z",Rose);O(d,49,14,10,10,Rose);break;
            case 11:
                Outline(d,"M13 84 L5 52 Q17 54 25 38 Q49 0 75 38 Q80 53 95 52 L87 84 Q50 75 13 84Z","#303B53");
                Stroke(d,"M14 61 L19 76 Q53 70 81 76 L86 61",Honey);O(d,50,44,14,12,White);Box(d,43,51,14,10,2,White);Dot(d,44,43,3,4,Rim);Dot(d,56,43,3,4,Rim);break;
            case 13:
                Stroke(d,"M22 88 L87 13",Rim,8);O(d,31,74,18,18,"#97D283");O(d,50,51,18,18,Cream);O(d,69,28,18,18,Rose);
                Shine(d,25,68);Shine(d,44,45);Shine(d,63,22);break;
            case 14:
                Outline(d,"M7 64 Q8 45 22 40 Q31 14 60 29 Q83 27 88 53 Q104 79 78 83 Q59 79 47 87 Q12 94 7 64Z",White);
                O(d,49,54,21,20,Honey);Shine(d,42,45);break;
            case 15:
                Outline(d,"M25 79 L19 24 Q47 13 81 24 L75 79Z","#344153");O(d,50,24,31,8,"#536275");
                Outline(d,"M24 57 Q53 65 76 57 L75 76 25 76Z",Scarlet);O(d,50,80,45,9,"#273549");break;
            case 16:
                Outline(d,"M12 79 Q16 31 42 17 Q71 4 90 45 L76 51 65 42 80 78Z",Scarlet);
                Box(d,8,68,76,22,11,Cream,Rim,3.6);O(d,84,48,12,12,Cream);Stroke(d,"M24 54 Q29 37 42 30","#FFB3A5",5);break;
            case 17:
                Outline(d,"M10 86 Q4 29 50 29 Q96 29 90 86Z","#88D570");
                O(d,26,32,16,17,"#A3DC77");O(d,74,32,16,17,"#A3DC77");O(d,26,32,10,11,White);O(d,74,32,10,11,White);
                Dot(d,27,33,5,6,Ink);Dot(d,73,33,5,6,Ink);Stroke(d,"M38 62 Q50 75 62 62");Dot(d,25,60,6,4,Rose);Dot(d,75,60,6,4,Rose);break;
            case 18:
                Outline(d,"M45 34 Q49 7 79 10 Q73 31 45 34Z","#6AC971");O(d,50,59,36,31,"#FF9638");Stroke(d,"M41 34 Q52 41 57 33");Shine(d,30,49);break;
            case 19:
                Outline(d,"M10 73 Q12 20 47 23 Q79 23 80 68Z","#5389D1");O(d,46,22,6,5,Sky);
                Stroke(d,"M48 26 Q37 45 39 64","#2B5587",3);Outline(d,"M10 70 Q61 56 93 73 Q99 82 67 84 L10 82Z","#F6F4DB");Dot(d,60,46,8,9,White);break;
            case 20:
                Box(d,30,50,40,41,14,Cream,Rim,3.5);
                Outline(d,"M5 64 Q10 17 50 17 Q90 17 95 64 Q50 75 5 64Z",Scarlet);Dot(d,50,33,12,9,White);Dot(d,25,51,8,7,Cream);Dot(d,76,51,8,7,Cream);break;
            case 21:
                O(d,50,51,39,14,null,"#965422",15);O(d,50,51,39,14,null,Honey,10);Stroke(d,"M21 44 Q30 39 48 38",White,4);Stroke(d,"M79 15 L79 33 M70 24 L88 24",Honey,5);break;
            case 22:
                Box(d,44,38,12,49,6,Honey,Rim,3.6);Outline(d,"M50 43 Q-3 58 6 30 Q11 12 50 43 Q103 22 94 49 Q86 71 50 43Z",Sky);O(d,50,42,10,11,Scarlet);break;
            case 23:
                Outline(d,"M10 17 Q8 54 38 64 L31 87 Q-5 76 10 17Z M90 17 Q92 54 62 64 L69 87 Q105 76 90 17Z","#D94562");Stroke(d,"M14 56 Q18 68 27 71 M86 56 Q82 68 73 71",Rose);break;
            case 24:
                Outline(d,"M9 76 Q34 -19 93 48 Q71 43 67 47 Q76 57 78 76Z","#8D8DDA");
                Stroke(d,"M24 50 L72 61 M37 33 L67 43 M55 24 L71 32",Cream,5);
                O(d,88,48,10,10,Cream);Box(d,8,69,76,20,10,Cream,Rim,3.5);break;
            case 25:
                O(d,50,66,34,19,Lilac);O(d,50,49,26,26,Sky);Shine(d,42,33);
                O(d,50,62,46,13,"#8677D0");for(int i=0;i<5;i++)Dot(d,16+i*17,61+4*Math.Sin(i*.78),4,4,i%2==0?Honey:Aqua);break;
            case 26:
                Stroke(d,"M17 90 L83 25",Rim,9);Stroke(d,"M17 90 L83 25",Honey,4);
                Place(d,23,13,.8);Blossom(d,5,Rose,Cream);d.Pop();O(d,29,48,13,13,"#FB93AA");break;
            case 27:
                Outline(d,"M20 69 Q22 13 35 19 Q49 30 65 19 Q82 14 81 69Z","#CC864E");
                Box(d,21,51,58,17,5,"#804E42",Rim,3.5);
                Outline(d,"M6 53 Q50 85 94 53 Q99 86 50 86 Q1 86 6 53Z","#E3A461");O(d,50,62,8,9,Honey);break;
            }
        }

        static void Leaf(DrawingContext d)
        {
            for(int i=0;i<4;i++){
                d.PushTransform(new RotateTransform(90*i,50,50));Outline(d,"M50 53 Q11 22 31 11 Q42 4 50 16 Q68 -2 77 19 Q79 30 50 53Z",i%2==0?"#6DCF6D":"#89DF7B",Green,3);d.Pop();
            }
            Dot(d,50,50,7,7,Honey);
        }
        static void Lemon(DrawingContext d)
        {
            O(d,50,50,43,43,Honey,"#C97928");O(d,50,50,34,34,"#FFE960",Cream,5);
            for(int i=0;i<8;i++){d.PushTransform(new RotateTransform(i*45,50,50));Stroke(d,"M50 50 L50 15",Cream,4);d.Pop();}
        }
        static void Fishy(DrawingContext d)
        {
            Outline(d,"M6 49 Q30 11 71 46 L94 27 91 72 71 54 Q32 88 6 49Z","#60BCCA");
            Stroke(d,"M35 34 Q44 49 35 66 M49 40 L54 48 M58 45 L63 53");Dot(d,23,46,4,4,Rim);
        }
        static void Neck(DrawingContext d,int n)
        {
            if(n>=22){ExtraNeck(d,n);return;}
            if(n==0||n==4){Ribbon(d,n==0?Scarlet:Aqua,n==0?"#FFAE79":"#B8FFF7");return;}
            if(n==2||n==3){
                Outline(d,"M7 21 Q52 41 93 21 Q90 58 52 89 Q18 61 7 21Z",n==2?"#549DDA":"#203F7C");
                Stroke(d,"M15 29 L51 78 86 29",White,4);
                if(n==3){Outline(d,"M18 20 L50 60 82 20 Q50 33 18 20Z",Cream);Place(d,27,34,.46);Ribbon(d,Scarlet,Honey);d.Pop();}
                else {Dot(d,36,44,4,4,White);Dot(d,58,55,4,4,White);Dot(d,65,37,4,4,White);}
                return;
            }
            if(n==5){Outline(d,"M38 32 L62 32 71 75 50 96 29 75Z","#374B8D");Stroke(d,"M37 57 L63 40 M33 73 L67 52 M47 86 L68 71",Honey,6);Outline(d,"M28 11 Q50 16 72 11 L62 36 38 36Z",Scarlet);return;}
            if(n==6){
                for(int j=-4;j<=4;j++){double x=50+j*10;O(d,x,52-j*j*1.8,8,8,Cream,"#BA815D",2.5);Dot(d,x-2,49-j*j*1.8,3,3,White);}
                O(d,50,70,12,14,Rose);Shine(d,47,66);return;
            }
            if(n==9){Outline(d,"M46 36 L83 40 93 89 65 94Z","#C8463C");Box(d,6,17,88,36,14,"#F76655",Rim,4);Stroke(d,"M20 25 L24 45 M35 29 L39 47 M54 27 L59 45 M70 26 L75 43 M66 64 L83 60 M69 78 L85 74",Cream,5);return;}
            if(n==14){ Ribbon(d,Lilac,Honey);Stroke(d,"M13 38 Q27 27 39 42 M61 42 Q73 27 87 38",Rose,7);Stroke(d,"M13 53 Q26 44 39 52 M61 52 Q76 44 87 53",Aqua,7);return; }
            Stroke(d,"M8 20 Q50 55 92 20",Rim,17);Stroke(d,"M8 20 Q50 55 92 20",n%2==0?Aqua:Scarlet,10);O(d,50,43,7,9,null,"#A5692A",5);
            Place(d,18,31,.64);
            switch(n){
                case 1: O(d,50,51,41,40,Honey,Rim,5);Box(d,5,34,90,14,6,"#FFA23D",Rim,4);Dot(d,50,65,8,8,Rim);Stroke(d,"M50 65 V91",Rim,5);Shine(d,34,23);break;
                case 7: Outline(d,"M39 14 Q50 3 61 14 L93 70 Q102 89 75 89 L25 89 Q-3 89 8 70Z",White,Rim,5);Box(d,33,53,34,37,3,Ink);Smiley(d,45);break;
                case 8: Leaf(d);break;
                case 10: Star(d,Honey);break;
                case 11: Heart(d,Scarlet);break;
                case 12: Fishy(d);break;
                case 13: Box(d,41,5,17,25,5,Green);O(d,50,56,44,34,Orange);O(d,50,56,24,34,"#FFAC34");Shape(d,"M21 52 L32 37 43 52Z M57 52 L68 37 79 52Z M29 61 Q50 71 71 61 Q52 88 29 61",Rim);break;
                case 15: Lemon(d);break;
                case 16: Outline(d,"M11 85 Q-4 20 50 20 Q104 20 89 85 L61 68 Q51 59 39 68Z","#EC973A",Rim,5);Outline(d,"M20 27 L42 71 58 71 80 27 Q50 10 20 27Z",Honey);Stroke(d,"M36 24 L45 69 M64 24 L55 69","#AE6136",4);break;
                case 17: Outline(d,"M6 37 L25 13 75 13 94 37 50 92Z","#6284EC",Rim,5);Outline(d,"M31 37 L50 15 69 37 50 89Z",Sky);Stroke(d,"M12 37 H88 M31 37 L26 16 M69 37 L74 16");break;
                case 18: Box(d,29,11,40,24,6,Rim);Box(d,5,24,90,60,10,"#61677B",Rim,5);O(d,50,53,23,23,Sky,Rim,6);O(d,50,53,14,14,Ink);Dot(d,43,46,6,6,White);Dot(d,83,35,4,4,Scarlet);break;
                case 19: O(d,50,69,34,24,White);O(d,50,36,28,26,White);Box(d,21,49,58,12,6,Scarlet,Rim,3);Dot(d,40,30,4,4,Rim);Dot(d,60,30,4,4,Rim);Shape(d,"M46 38 L73 44 46 48Z",Orange);break;
                case 20: O(d,20,27,15,17,Ink);O(d,80,27,15,17,Ink);O(d,50,54,44,36,Cream);O(d,30,51,11,14,Ink);O(d,70,51,11,14,Ink);Dot(d,33,48,4,4,White);Dot(d,67,48,4,4,White);Dot(d,50,66,5,4,Rim);break;
                case 21: Blossom(d,9,Honey,"#9B613D");break;
            }
            d.Pop();
        }

        static void Particle(DrawingContext d,int n)
        {
            if(n>=22){ExtraParticle(d,n);return;}
            switch(n){
                case 0: Outline(d,"M50 3 Q53 45 95 50 Q53 55 50 97 Q47 55 5 50 Q47 45 50 3Z","#FFDA4B","#C8771D",5);break;
                case 1: Heart(d,"#FF7197");break;
                case 2: O(d,50,50,41,41,"#778BE2FF","#4FB6D6",4);Stroke(d,"M21 43 Q25 23 42 22 M70 74 L77 66",White,8);break;
                case 3: Blossom(d,5,"#FFB8D5","#FFD650");break;
                case 4: Stroke(d,"M34 78 V23 L83 13 V67 M35 38 L83 28","#694F9F",9);O(d,22,78,15,12,Lilac);O(d,72,68,15,12,Lilac);break;
                case 5: for(int k=0;k<6;k++){d.PushTransform(new RotateTransform(k*60,50,50));Stroke(d,"M50 50 L50 7 M33 18 L50 33 67 18","#6CADDA",10);Stroke(d,"M50 50 L50 7 M33 18 L50 33 67 18",White,5);d.Pop();}break;
                case 6: Dot(d,50,50,50,50,"#55E1FF54");Dot(d,50,50,34,34,"#99DDFF88");Dot(d,50,50,22,22,"#FBFF9D",White,5);break;
                case 7: O(d,50,69,29,21,"#F6969C");for(int i=0;i<4;i++)O(d,14+24*i,i==0||i==3?41:24,10,14,Rose);break;
                case 8: Leaf(d);break;
                case 9: Stroke(d,"M10 70 A40 40 0 0 1 90 70",Scarlet,14);Stroke(d,"M22 70 A28 28 0 0 1 78 70",Honey,12);Stroke(d,"M34 70 A16 16 0 0 1 66 70",Aqua,12);O(d,17,73,15,12,White);O(d,83,73,15,12,White);break;
                case 10: Outline(d,"M5 46 L94 10 68 87 43 67 28 84 28 57Z",White);Outline(d,"M28 57 L94 10 43 67 28 84Z",Sky);break;
                case 11: Outline(d,"M71 11 C3 3 5 97 72 85 Q83 82 91 73 Q33 69 71 11Z",Honey);Place(d,57,20,.38);Star(d,Honey);d.Pop();break;
                case 12: Outline(d,"M50 88 V68 L19 74 26 61 4 43 22 39 16 23 38 34 50 5 62 34 84 23 79 39 96 43 74 61 81 74 50 68Z","#FF844C");break;
                case 13: Lemon(d);break;
                case 14: for(int i=0;i<5;i++){d.PushTransform(new RotateTransform(i*72,50,50));Box(d,40,4,18,32,5,i==0?Honey:i%2==0?Aqua:Rose,Rim,2.8);d.Pop();}break;
                case 15: Outline(d,"M46 5 C47 31 -9 62 34 89 C86 113 96 48 76 23 L63 45 Q69 22 46 5Z",Scarlet);Shape(d,"M48 45 Q17 89 52 90 Q81 81 48 45",Honey);break;
                case 16: Outline(d,"M50 5 Q80 45 82 62 A32 32 0 0 1 18 62 Q20 45 50 5Z","#6FD1EA");Stroke(d,"M32 55 Q25 68 38 73",White,7);break;
                case 17: O(d,50,50,33,33,Lilac);Stroke(d,"M17 44 C-50 96 111 50 93 32 Q92 28 79 29",Rim,12);Stroke(d,"M17 44 C-50 96 111 50 93 32 Q92 28 79 29",Honey,6);Shine(d,42,31);break;
                case 18: Outline(d,"M18 75 C-5 67 5 39 24 42 Q43 1 69 35 Q97 28 92 60 Q93 72 75 75Z",White,"#6692B3",4);break;
                case 19: O(d,50,50,38,42,Honey);O(d,50,50,27,30,"#FFA83A","#CC7526");Stroke(d,"M50 34 L50 66",Cream,9);break;
                case 20: Outline(d,"M17 91 Q23 3 72 31 Q107 65 17 91Z",Orange);Outline(d,"M61 30 Q59 1 71 6 L74 22 Q101 2 89 29 Q104 35 78 44Z",Aqua);Stroke(d,"M31 51 L43 56 M52 66 L59 72");break;
                case 21: Outline(d,"M50 49 C-5 -29 -9 61 25 57 C-6 87 33 101 50 63 C67 101 106 87 75 57 C109 61 105 -29 50 49Z",Rose);O(d,50,55,6,23,Lilac);Dot(d,24,38,8,8,Cream);Dot(d,76,38,8,8,Cream);break;
            }
        }
        static readonly Dictionary<string,DrawingGroup> items=new Dictionary<string,DrawingGroup>();
        public static void Decoration(DrawingContext d,Item item)
        {
            if(item==null)return;
            DrawingGroup g;
            if(!items.TryGetValue(item.Id,out g)){
                g=new DrawingGroup();
                using(var p=g.Open()){
                    if(item.Theme>=Season833.SetStart){
                        int index=item.Theme-Season833.SetStart;
                        switch(item.Group){
                            case 1: HatDrop833.Paint(p,index);break;
                            case 2: CollarDrop833.Paint(p,index);break;
                            case 3: EffectDrop833.Paint(p,index);break;
                            case 4: PropDrop833.Paint(p,index);break;
                        }
                    }else if(item.Theme>=0){
                        switch(item.Group){
                            case 1: HatDrop804.Paint(p,item.Theme);break;
                            case 2: CollarDrop804.Paint(p,item.Theme);break;
                            case 3: EffectDrop804.Paint(p,item.Theme);break;
                            case 4: PropDrop804.Paint(p,item.Theme);break;
                        }
                    }else switch(item.Group){
                        case 1: Hat(p,item.Number);break;
                        case 2: Neck(p,item.Number);break;
                        case 3: Particle(p,item.Number);break;
                        case 4: Prop(p,item.Number);break;
                    }
                }
                g.Freeze();items.Add(item.Id,g);
            }
            d.DrawDrawing(g);
        }
        public static void Wear(DrawingContext d,Item it,double x,double y,double size,double angle=0)
        {
            if(it==null)return;
            Place(d,x,y,size/100.0,angle);
            d.PushTransform(new TranslateTransform(-50,-50));Decoration(d,it);d.Pop();d.Pop();
        }
    }
}
