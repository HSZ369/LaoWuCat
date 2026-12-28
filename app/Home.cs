using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;
namespace LaoWuCat
{
    partial class Desk
    {
        internal const string CountNotice="运行时只累计按键次数，退出即停止";
        // Keep the exact number visible even on the narrow compact panel.
        static void SetCount(TextBlock label,long value,double width,double maxSize)
        {
            string text=F(value);
            label.FontSize=Math.Min(maxSize,Math.Floor(width*1.6/text.Length));
            label.Text=text;
        }
        static Artwork Meadow(double width,double height)
        {
            return new Artwork(width,height,404,209,d=>{
                d.PushClip(new RectangleGeometry(new Rect(0,0,404,209),21,21));
                d.DrawRectangle(Art.Fade("#C6EEE1","#ECF7DA"),null,new Rect(0,0,404,209));
                Art.Dot(d,316,95,82,82,"#FFF2BE");
                Art.Shape(d,"M184 47 Q184 39 197 39 Q206 17 226 34 Q238 32 241 45 Z M342 73 Q339 62 353 62 Q369 29 392 55 Q408 53 414 74Z","#EEFFFEEC");
                Art.Shape(d,"M0 156 Q91 140 153 153 Q221 79 273 121 Q360 159 404 88 V230 H0Z","#A2DAC3");
                Art.Shape(d,"M0 145 Q80 117 157 155 Q250 172 322 138 Q370 110 406 128 V209 H0Z","#8ACCAC");
                Art.Shape(d,"M0 159 Q75 132 141 165 Q228 117 333 151 Q368 165 405 152 V215 H0Z","#B6DD9E");
                Art.Shape(d,"M0 156 Q80 143 171 174 Q231 184 273 171 Q361 150 410 180 L408 212 H0Z","#D5EAAC");
                Art.Shape(d,"M-5 191 Q15 174 58 181 Q109 189 153 176 Q226 162 300 194 Q374 169 410 164 V218 H-5Z","#ACD78C");
                Art.Shape(d,"M10 210 Q-8 191 16 170 Q27 179 23 196 Q49 163 53 201 L60 212Z M383 211 Q356 190 366 162 Q380 159 389 181 Q397 147 415 155 V212Z","#4A9B75");
                Art.Shape(d,"M130 178 Q126 164 119 165 Q118 171 130 178 M130 178 Q134 156 141 158 Q145 171 130 178 M216 199 Q211 189 201 188 Q207 201 216 199 M216 199 Q218 185 225 186 Q225 197 216 199","#6AB584");
                Art.Dot(d,292,184,79,10,"#370F6755");
                int[] px={44,76,160,204,365,385},py={191,181,191,164,180,148};
                for(int i=0;i<px.Length;i++){
                    for(int j=0;j<5;j++){double a=j*1.256;Art.Dot(d,px[i]+Math.Cos(a)*3,py[i]+Math.Sin(a)*3,2.8,2.8,White);}
                    Art.Dot(d,px[i],py[i],2.1,2.1,"#FFAB35");
                }
                Art.Shape(d,"M186 83 Q188 93 196 94 Q188 95 186 105 Q184 95 176 94 Q184 93 186 83 M357 20 Q358 27 365 28 Q358 29 357 37 Q355 29 349 28 Q355 27 357 20",White);
                Art.Shape(d,"M160 49 L164 47 168 49 M169 41 L173 39 177 41",null,"#67AC90",2);
                d.Pop();
            });
        }
        string TicketGap(){return "再敲 "+s.UntilTicket+" 次获得下一张券";}
        string NextGift()
        {
            var g=Catalog.Next(s.Total);
            if(g!=null&&s.Owns(g))g=Catalog.Gifts.FirstOrDefault(i=>!s.Owns(i));
            return g==null?"已集齐全部礼物":g.Name+"  ·  还差 "+F(g.At-s.Total)+" 次";
        }
        void UpdateHome()
        {
            SetCount(homeCount,s.Today,175,46);
            homeAll.Text="累计  "+F(s.Total)+"  次";
            homeProgress.Text=TicketGap();
            homeLevel.Text=F(s.Tickets)+" 张券";
            homeBar.Width=235.0*s.TicketProgress/PetState.TicketCost;
        }
        void HomePage()
        {
            A(body,Meadow(404,209),0,0);
            I(body,"key",22,22,18,Green);L(body,"今日敲键",47,20,14,Ink,true);
            homeCount=Num(body,"0",19,34,46);
            homeAll=L(body,"",23,101,13,Green,true,173);
            var hero=C(182,190);
            homeCat=PetArt(hero,-3,-2,194,s);
            Tile(body,200,3,hero,"点击更换猫咪皮肤",()=>Navigate(1,0),null);
            var name=C(123,32);L(name,Catalog.NameOf(s.Skin),4,6.5,13,Ink,true,95,true);I(name,"right",98,9,14);
            Tile(body,22,135,name,"换一只猫",()=>Navigate(1,0),"#EEFFFFFF",16);
            IconButton(body,361,12,32,s.Hidden?"seek":"eye",s.Hidden?"显示桌宠":"隐藏桌宠",host.TogglePet,"#CFFFFFFF",Ink,17);
            if(s.Hidden)L(body,"已隐藏",356,46,11,Ink,true);
            else if(s.Paused)Chip(body,324,51,71,"动作暂停",White,Ink);
            Box(body,0,221,404,94,White,17,Faint);
            I(body,"ticket",17,235,19,Alert);L(body,"扭蛋抽奖",44,233,15,Ink,true);
            homeLevel=L(body,"",128,235,12,Alert,true,128);
            homeBar=Bar(body,18,265,235,7,0,Orange,"#F2EEE6");
            homeProgress=L(body,"",18,280,12,Sub,false,245);
            B(body,273,244,113,45,"去抽奖  ›",()=>Navigate(2,0),Ink,White,14,14);
            L(body,"陪它玩",1,333,17,Ink,true);
            B(body,83,324,128,36,"棋牌小窗",OpenCards,Ink,White,13,13);
            I(body,"heart",279,338,15,"#EB735D",true);
            L(body,"好感度  "+s.Love+" / 100",299,336,12,Sub,true,106);
            string[] labels={"摸摸头","喂小鱼干","追光点","找礼物"};
            string[] actions={"pat","feed","laser","gift"};
            string[] colors={"#FBE5E2","#FCEDD2","#DFEFEA","#EDE6F8"};
            int[] pic={7,12,0,3};
            for(int i=0;i<4;i++){
                int k=i;var card=C(94,82);
                var icon=new Artwork(39,39,100,100,d=>{
                    if(k==1)Art.Decoration(d,Catalog.Find("n12"));
                    else if(k==3)Art.Prop(d,17);
                    else if(k==2)Art.Prop(d,1);
                    else Art.Decoration(d,Catalog.Find("e"+pic[k]));
                });
                A(card,icon,27,9);L(card,labels[i],0,52,13,Ink,true,94,true);
                Tile(body,i*103,367,card,labels[i],()=>host.Action(actions[k]),colors[i],15);
            }
            bool failed=host.CounterUnavailable;
            Box(body,0,461,404,46,failed?"#FFF0DA":"#E9F3EC",14);
            I(body,failed?"info":"lock",14,475,18,failed?Alert:Green);
            L(body,failed?"计数不可用，请退出后重新启动":CountNotice,40,475,12.5,failed?Alert:Ink,true,244);
            B(body,291,468,105,32,"打字记录  ›",()=>Navigate(3,1),White,Green,10,12);
            UpdateHome();
        }
    }
}
