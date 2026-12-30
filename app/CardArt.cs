using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        static readonly string[] Pips={
            "M45 88 Q49 74 48 63 C30 87 3 72 9 50 Q15 33 34 38 C18 23 30 2 50 2 C70 2 82 23 66 38 Q85 33 91 50 C97 72 70 87 52 63 Q51 74 55 88 L65 96 H35Z",
            "M50 1 L88 50 50 99 12 50Z",
            "M50 94 C40 78 3 58 3 32 C3 7 33 1 50 24 C67 1 97 7 97 32 C97 58 60 78 50 94Z",
            "M50 2 C60 18 95 36 95 58 C95 80 64 87 53 65 Q52 84 66 97 H34 Q48 84 47 65 C36 87 5 80 5 58 C5 36 40 18 50 2Z"
        };
        static readonly Typeface CardTypeface=new Typeface(new FontFamily("Segoe UI, Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
        static void CardLetter(DrawingContext d,string text,double x,double y,double size,string ink)
        {
            var f=new FormattedText(text,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,CardTypeface,size,Art.B(ink),1.0);
            d.DrawText(f,new Point(x-f.Width/2,y-f.Height/2));
        }
        static void Pip(DrawingContext d,int suit,double x,double y,double size,string color)
        {
            Art.Place(d,x-size/2,y-size/2,size/100);
            Art.Shape(d,Pips[suit],color);d.Pop();
        }
        static void PawPrint(DrawingContext d,double x,double y,double size,string color)
        {
            Art.Place(d,x,y,size);
            Art.Shape(d,"M-9 4 Q-6 -3 0 -3 Q6 -3 9 4 C14 15 5 11 0 11 C-5 11 -14 15 -9 4",color);
            Art.Dot(d,-11,-4,3,4,color);Art.Dot(d,11,-4,3,4,color);
            Art.Dot(d,-4,-10,3.2,4.5,color);Art.Dot(d,4,-10,3.2,4.5,color);d.Pop();
        }
        static Artwork CardCoin(Canvas c,double x,double y,double size)
        {
            return A(c,new Artwork(size,size,34,34,d=>{
                Art.Dot(d,17,18,16,16,"#C47828");Art.Dot(d,17,16,15,15,"#FFD969","#FFBC49",1.5);
                Art.Dot(d,17,16,12,12,"#FFA831","#FFF3AE",1.8);PawPrint(d,17,16,.62,"#FFF1AD");
            }),x,y);
        }
        static void ChipArt(DrawingContext d,double x,double y,double size,string color)
        {
            Art.Place(d,x,y,size/42);
            Art.Dot(d,0,3,21,21,"#4023352B");Art.Dot(d,0,0,21,21,color);
            for(int i=0;i<8;i++){
                d.PushTransform(new RotateTransform(45*i));
                Art.Box(d,-3,-20,6,6,1,Cream);d.Pop();
            }
            Art.Dot(d,0,0,13,13,null,Cream,1.4);
            PawPrint(d,0,0,.65,Cream);d.Pop();
        }
        static void CardPaint(DrawingContext d,int id,bool selected,bool compact)
        {
            Art.Box(d,1,3,62,84,8,"#311B332D");
            Art.Box(d,1,1,62,84,7.8,selected?"#FFE6A3":"#FFFEF9",selected?"#FFAA36":"#CBD8CF",selected?2.8:1.3);
            if(id<0){
                Art.Box(d,4,4,56,78,6,"#184563");
                Art.Box(d,7,7,50,72,4,null,"#94DDC1",1.4);
                Art.Shape(d,"M8 43 L32 10 56 43 32 76Z","#246188","#B3E0CC",1.2);
                PawPrint(d,32,43,1,Cream);return;
            }
            int suit=id%4;
            string ink=(id==53||id!=52&&(suit==1||suit==2))?"#D6403A":"#193949";
            if(compact){
                if(id>=52){
                    CardLetter(d,id==52?"小":"大",32,24,29,ink);CardLetter(d,"王",32,59,29,ink);
                }else{
                    CardLetter(d,CardGame.Face(id),32,25,id/4==8?36:39,ink);
                    Pip(d,suit,32,62,25,ink);
                }
                if(selected)Art.Shape(d,"M5 9 L5 3 19 3 5 17Z","#AC5715");
                return;
            }
            if(id>=52){
                CardLetter(d,id==52?"小":"大",15,17,18,ink);CardLetter(d,"王",15,37,18,ink);
                Art.Place(d,23,38,.36);Art.Logo(d);d.Pop();
                Art.Shape(d,"M27 42 L23 32 32 35 38 27 45 35 54 32 51 42Z",id==53?"#F9BE44":"#9BB8CA",ink,1.2);return;
            }
            CardLetter(d,CardGame.Face(id),16,17,id/4==8?21:24,ink);
            Pip(d,suit,16,39,17,ink);
            Pip(d,suit,42,60,31,ink);
            if(selected)Art.Shape(d,"M40 15 L45 20 55 9",null,"#AD571A",3.5);
        }
        static string CardName(int id)
        {
            if(id<0)return "暗牌";
            return (id<52?new[]{"梅花","方块","红桃","黑桃"}[id%4]:"")+CardGame.Face(id);
        }
        static Artwork PlayingCard(Canvas c,int id,double x,double y,double w,bool selected=false,double angle=0,LandInfo land=null,CardLandlord.Declared form=null)
        {
            string badge=CardLandlord.Badge(id,land);
            var image=A(c,new Artwork(w,w*1.375,64,88,d=>{
                if(badge==""){CardPaint(d,id,selected,w<44);return;}
                bool ground=badge=="地";
                string edge=ground?"#187264":"#AB550C",ink=ground?"#0D5349":"#813D0C";
                Art.Box(d,1,2,62,84,8,selected?"#FFDE91":ground?"#DAFAE9":"#FFF2C9",selected?"#E9681F":edge,selected?3:1.7);
                int suit=id%4;
                string rank=form==null?CardGame.Face(id):CardLandlord.FaceOf(form.Faces[id]);
                CardLetter(d,rank,32,24,rank.Length>1?33:38,suit==1||suit==2?"#BC3027":"#123737");
                Art.Box(d,5,47,54,34,6,edge);
                if(form==null){
                    CardLetter(d,badge,21,63,23,White);Pip(d,suit,44,63,17,White);
                }else CardLetter(d,badge+CardGame.Face(id),32,63,CardGame.Face(id)=="10"?18:22,White);
            }),x,y);
            if(angle!=0){image.RenderTransformOrigin=new Point(.5,.88);image.RenderTransform=new RotateTransform(angle);}
            return image;
        }
        static void CardFan(Canvas c,int kind,double x,double y,double zoom=1)
        {
            int[][] hands={new[]{52,53},new[]{47,50},new[]{44,49,51},new[]{38,41,46}};
            int[] ids=hands[kind];
            var art=A(c,C(86,86),x,y);art.RenderTransform=new ScaleTransform(zoom,zoom);art.IsHitTestVisible=false;
            for(int j=0;j<ids.Length;j++){
                double a=j-(ids.Length-1)*.5;
                PlayingCard(art,ids[j],20+a*17,6+Math.Abs(a)*3,48,false,23*a+6);
            }
            if(kind==2||kind==1){
                A(art,new Artwork(70,44,70,44,d=>{
                    ChipArt(d,26,23,32,kind==1?"#DC7251":Green);ChipArt(d,45,22,32,kind==1?"#248866":"#E89342");
                }),25,44);
            }else if(kind==3)CardCoin(art,56,50,34);
        }
        static Border CardFelt(Canvas c,double y,double height)
        {
            var box=Box(c,0,y,400,height,Felt,20);box.Background=Art.Fade("#11473F","#248367",18);
            A(c,new Artwork(400,height,400,height,d=>{
                d.PushClip(new RectangleGeometry(new Rect(0,0,400,height),20,20));
                Art.Dot(d,203,height/2,254,height*.59,"#0E9AFCC3","#24F3D693",1.5);
                Art.Dot(d,203,height/2,246,height*.56,null,"#18F3D693",1.3);
                for(int i=0;i<4;i++)Pip(d,i,118+i*55,height/2,38,"#0FFFFFFF");
                d.Pop();
            }),0,y);
            return box;
        }
        static void CardBanner(Canvas c,int kind,double height)
        {
            CardFelt(c,0,height);
            A(c,new Artwork(400,height,400,106,d=>{
                Art.Dot(d,317,52,44,44,"#FFEEBA");
                Art.Shape(d,"M258 33 Q257 24 250 23 Q257 22 258 13 Q259 22 266 23 Q259 24 258 33 M366 53 Q365 47 360 46 Q365 45 366 39 Q367 45 372 46 Q367 47 366 53",Gold);
                Art.Shape(d,"M231 69 L237 63 243 69 237 75Z M377 25 L381 20 385 25 381 30Z",Sea);
            }),0,0);
            if(kind<0){
                ArtCat(c,317,height/2,height*.88);
                CardCoin(c,253,height-48,38);CardCoin(c,347,height-36,26);
            }else if(CardRules.IsMahjong(kind))MahjongFan(c,kind==5,260,(height-72)/2,1.04);
            else CardFan(c,kind,275,(height-86)/2);
        }
        static void ArtCat(Canvas c,double x,double y,double size)
        {
            A(c,new Artwork(size,size,100,100,Art.Logo),x-size/2,y-size/2);
        }
    }
}
