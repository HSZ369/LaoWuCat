using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LaoWuCat
{
    partial class Desk
    {
        Item[] prizes;
        readonly List<Item> slots=new List<Item>();
        int fuelRank;
        
        bool wasForge;
        void PickRank()
        {
            fuelRank=Enumerable.Range(0,4).OrderByDescending(i=>host.Game.Available(i)>=3)
                .ThenByDescending(i=>host.Game.Available(i)>0).ThenBy(i=>i).First();
        }
        void Games()
        {
            Segments(body,new[]{"扭蛋抽奖","皮肤熔炉"},sub,i=>Navigate(2,i));
            if(prizes!=null){Results();return;}
            if(sub==0)Lottery();else Furnace();
        }
        void Lottery()
        {
            Box(body,0,52,W,185,"#DDF5E8",19);
            A(body,new Artwork(178,178,200,200,d=>Art.Machine(d,false)),1,55);
            I(body,"ticket",194,71,20,Green);L(body,"我的抽奖券",221,70,14,Ink,true);
            drawBalance=Num(body,Short(s.Tickets),192,88,36);
            drawGap=L(body,TicketGap(),194,143,12,Green,false,201);
            B(body,192,176,89,37,"抽 1 次",()=>DrawNow(1),Ink,White,11,13).IsEnabled=s.Tickets>=1;
            B(body,288,176,99,37,"抽 10 次",()=>DrawNow(10),"#FFBB75",Ink,11,13).IsEnabled=s.Tickets>=10;
            L(body,"下一抽概率",1,253,16,Ink,true);
            B(body,162,249,143,30,"猫咪奖池  ·  "+Catalog.DrawCats.Length+" 款  ›",()=>CatPool(0),Peach,Alert,12,12);
            B(body,313,249,91,30,"规则说明  ›",Rules,Soft,Green,12,12);
            int[] weight=host.Game.Chances();
            for(int i=0;i<5;i++){
                Box(body,i*82,290,76,63,Item.Wash[i],14);
                L(body,Item.Tiers[i],i*82,299,12,Item.Inks[i],true,76,true);
                L(body,(weight[i]*100/weight.Sum())+"%",i*82,318,17,Item.Inks[i],true,76,true);
            }
            int due=10-s.Pity;
            Box(body,0,364,W,50,White,13,Faint);
            L(body,due==1?"下一抽必得稀有及以上":"最多再抽 "+due+" 次，必得稀有及以上",13,380,13,Ink,true);
            for(int k=0;k<10;k++) Box(body,261+k*13,381,9,16,k<s.Pity?Orange:Faint,4);
            L(body,"最近获得",1,429,14,Ink,true);
            if(s.Recent.Count==0) {
                L(body,"首次赠送 "+PetState.StartingTickets+" 张券，累计每敲 "+PetState.TicketCost+" 次再得 1 张。",1,464,13,Sub);
            }else{
                B(body,309,423,95,30,"查看记录  ›",History,null,Green,9,12);
                int i=0;
                foreach(string id in s.Recent.Take(7)){
                    var item=Catalog.Find(id);var tile=C(51,51);
                    A(tile,Picture(item,43),4,3);
                    Tile(body,i*58,455,tile,item.Name,()=>ItemJump(item),Item.Wash[item.Rank]).ToolTip=item.Name+"  ·  "+item.Tier;
                    i++;
                }
            }
        }
        void DrawNow(int count)
        {
            if(s.Tickets<count){Toast("抽奖券还不够");return;}
            prizes=host.Game.Draw(count);wasForge=false;CommitGame();
        }
        void Rules()
        {
            var c=Dialog("扭蛋规则",400);
            L(c,"累计每敲 "+PetState.TicketCost+" 次，获得 1 张抽奖券",20,60,15,Green,true);
            Paragraph(c,"首次赠送 "+PetState.StartingTickets+" 张券。单抽花 1 张，十连花 10 张。敲键进度跨天累计，已得的券永久保留。",20,92,350);
            L(c,"每次独立确定等级",20,151,15,Green,true);
            Paragraph(c,"初始概率依次为 50%、25%、15%、8%、2%。连续 9 抽未出稀有及以上，下一抽的稀有、史诗、传说概率为 60%、32%、8%。命中后重新计数，十连逐抽计算。",20,180,350);
            Paragraph(c,"在抽中的等级里，40% 概率获得猫咪，60% 获得未拥有的装饰。该级装饰集齐后只出猫咪。同类同级等概率，重复猫咪可投入熔炉。",20,267,350);
            B(c,20,344,352,39,"知道了",Dismiss);
        }
        void History()
        {
            var c=Dialog("最近 30 次获得",488);
            L(c,"点击前往衣橱",242,21,12,Sub);
            var list=Scroll(c,58,410,s.Recent.Count*55,false,382);
            for(int i=0;i<s.Recent.Count;i++){
                var it=Catalog.Find(s.Recent[i]);
                var row=C(354,49);
                A(row,Picture(it,45),6,2);
                L(row,it.Name,59,14,14,Ink,true,126);
                L(row,Item.Groups[it.Group],203,16,12,Sub);
                Rarity(row,it,260,14,47);
                I(row,"right",325,16,17,Sub);
                Tile(list,17,i*55,row,it.Name,()=>ItemJump(it),White,12);
            }
        }
        void CommitGame()
        {
            if(prizes==null||prizes.Length==0){prizes=null;Toast("没有符合条件的材料");return;}
            host.Save();Build();
            // The inventory is committed before the short reveal, so closing is safe.
            Celebrate(prizes.Max(it=>it.Rank));
        }
        void Celebrate(int rank)
        {
            if(!SystemParameters.ClientAreaAnimation)return;
            var burst=C(W,H);burst.IsHitTestVisible=false;A(body,burst,0,0);
            string[] colors={Orange,Green,"#F9C447","#66BED9",Item.Inks[rank],"#EC8F93"};
            for(int n=0;n<24;n++){
                int i=n;double speed=.5+.5*Math.Sin(i*6.968);
                var spark=new Artwork(11+speed*6,11+speed*6,20,20,d=>{
                    if(i%3==0)Art.Shape(d,"M10 0 Q11 9 20 10 Q11 11 10 20 Q9 11 0 10 Q9 9 10 0",colors[i%colors.Length]);
                    else Art.Box(d,6,2,7,13,2,colors[i%colors.Length]);
                });
                var transforms=new TransformGroup();
                var rot=new RotateTransform(0);var shift=new TranslateTransform();
                transforms.Children.Add(rot);transforms.Children.Add(shift);
                spark.RenderTransform=transforms;spark.RenderTransformOrigin=new Point(.5,.5);
                double pos=(i%2==0?1:-1);
                A(burst,spark,196+pos*53,232);
                var dur=TimeSpan.FromMilliseconds(650+speed*410);
                var tx=new DoubleAnimation(0,pos*(58+speed*74),dur){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}};
                shift.BeginAnimation(TranslateTransform.XProperty,tx);
                var ty=new DoubleAnimationUsingKeyFrames();
                ty.KeyFrames.Add(new LinearDoubleKeyFrame(0,KeyTime.FromTimeSpan(TimeSpan.Zero)));
                ty.KeyFrames.Add(new EasingDoubleKeyFrame(-76-90*speed,KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(260+speed*75)),new QuadraticEase{EasingMode=EasingMode.EaseOut}));
                ty.KeyFrames.Add(new EasingDoubleKeyFrame(157,KeyTime.FromTimeSpan(dur),new QuadraticEase{EasingMode=EasingMode.EaseIn}));
                shift.BeginAnimation(TranslateTransform.YProperty,ty);
                rot.BeginAnimation(RotateTransform.AngleProperty,new DoubleAnimation(i*41,i*41+240,dur));
                var fade=new DoubleAnimation(1,0,dur){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseIn}};
                spark.BeginAnimation(OpacityProperty,fade);
            }
        }
        void ItemJump(Item item)
        {
            if(item.Group>4)return;
            page=1;sub=item.Group;choice=item;rankFilter=-1;onlyOwned=onlyLatest=false;scrollToChoice=true;
            s.NewItems.Remove(item.Id);Build();
        }
        void Results()
        {
            L(body,wasForge?"融合成功":"扭蛋已开启",0,54,20,Ink,true,W,true);
            L(body,wasForge?"恭喜获得更高一级的皮肤":"已放入衣橱  ·  剩余 "+F(s.Tickets)+" 张券",0,88,13,Sub,false,W,true);
            if(prizes.Length==1){
                var item=prizes[0];
                Box(body,56,122,292,265,Item.Wash[item.Rank],26);
                var pic=Picture(item,161);A(body,pic,121,140);Pop(pic,0);
                if(Season833.Latest(item))Chip(body,69,137,71,"本期上新",White,Alert);
                L(body,item.Name,56,309,20,Ink,true,292,true);
                L(body,item.Tier+"  ·  "+Item.Groups[item.Group]+"  × "+s.Qty(item.Id),56,344,14,Item.Inks[item.Rank],true,292,true);
                B(body,56,401,292,41,"去衣橱试穿",()=>ItemJump(item),Ink,White);
            }else{
                int i=0;
                foreach(var item in prizes){
                    int row=i/5,col=i%5;
                    var c=C(76,121);var pic=Picture(item,57);A(c,pic,9.5,9);
                    if(Season833.Latest(item))Chip(c,3,3,22,"新",White,Alert);
                    L(c,item.Name,1,69,12,Ink,true,74,true);
                    L(c,item.Tier,1,91,11,Item.Inks[item.Rank],true,74,true);
                    var b=Tile(body,col*82,131+row*132,c,item.Name,()=>ItemJump(item),Item.Wash[item.Rank]);
                    b.ToolTip=item.Name+"  ·  "+item.Tier+"  ·  已拥有 ×"+s.Qty(item.Id);Pop(b,i*43);i++;
                }
                L(body,"点任意物品，去衣橱查看或试穿",0,407,12,Sub,false,W,true);
            }
            B(body,56,456,292,42,wasForge?"返回熔炉":"返回扭蛋机",()=>Navigate(2,sub),Mint,Ink);
        }
        static void Pop(FrameworkElement v,int delay)
        {
            if(!SystemParameters.ClientAreaAnimation)return;
            var scale=new ScaleTransform(1,1);v.RenderTransformOrigin=new Point(.5,.5);v.RenderTransform=scale;
            var a=new DoubleAnimation(.1,1,TimeSpan.FromMilliseconds(360)){BeginTime=TimeSpan.FromMilliseconds(delay),FillBehavior=FillBehavior.Stop,EasingFunction=new BackEase{EasingMode=EasingMode.EaseOut,Amplitude=.35}};
            scale.ScaleX=scale.ScaleY=.1;
            a.FillBehavior=FillBehavior.HoldEnd;
            scale.BeginAnimation(ScaleTransform.ScaleXProperty,a);scale.BeginAnimation(ScaleTransform.ScaleYProperty,a);
        }
        void Furnace()
        {
            Box(body,0,51,W,104,"#FFF0D7",18);
            A(body,new Artwork(102,102,200,200,d=>Art.Machine(d,true)),10,52);
            L(body,"3 份重复皮肤升一档",124,60,17,Ink,true);
            L(body,"每款保留 1 只，仅消耗多余份数",124,87,12,Sub);
            B(body,123,112,117,31,"查看可得皮肤  ›",ShowOptions,White,Ink,10,12);
            L(body,"随机获得 1 只"+Item.Tiers[fuelRank+1]+"猫咪",250,118,12,Item.Inks[fuelRank+1],true);
            for(int r=0;r<=3;r++){
                int k=r;
                B(body,r*103,164,95,32,Item.Tiers[r]+"  "+host.Game.Available(r),delegate{slots.Clear();fuelRank=k;Build();},r==fuelRank?Ink:Item.Wash[r],r==fuelRank?White:Item.Inks[r],11,13);
            }
            for(int i=0;i<3;i++){
                int ix=i;var slot=C(83,62);bool filled=i<slots.Count;
                if(filled){A(slot,Picture(slots[i],43),20,0);L(slot,slots[i].Name,0,42,11,Ink,true,83,true);}
                else I(slot,"plus",31,20,21,"#829D8F");
                Tile(body,i*93,205,slot,filled?"移除此材料":"选择材料",delegate{if(filled){slots.RemoveAt(ix);Build(true);}else Toast("点下方重复皮肤加入材料");},filled?Item.Wash[fuelRank]:White,13,"#D7E3DB");
            }
            B(body,282,205,122,29,"一键填充",delegate{
                var filled=host.Game.Fill(fuelRank,slots);slots.Clear();slots.AddRange(filled);Build(true);
                if(slots.Count<3)Toast("该等级还差 "+(3-slots.Count)+" 份重复皮肤");
            },Mint,Ink);
            B(body,282,238,122,29,"清空",delegate{slots.Clear();Build(true);},Faint,Sub);
            int n=host.Game.Available(fuelRank)-slots.Count;
            L(body,"剩余材料  ·  "+n+" 份",1,274,14,Ink,true);
            L(body,"点下方添加，点上方移除",247,276,12,Sub);
            var cats=Catalog.DrawCats.Where(c=>c.Rank==fuelRank)
                .OrderByDescending(c=>s.Qty(c.Id)>1).ThenByDescending(Season833.Latest).ToList();
            // Keep the slots and fusion button in view. Extra materials are
            // listed first, with a stable order as the three slots are filled.
            const int columns=4;
            const double gap=6;
            double width=(W-8+gap)/columns-gap;
            var materials=Scroll(body,299,151,((cats.Count+columns-1)/columns)*77-6);
            for(int i=0;i<cats.Count;i++){
                var cat=cats[i];
                int row=i/columns,perRow=Math.Min(columns,cats.Count-row*columns);
                double x=((columns-perRow)*.5+i%columns)*(width+gap);
                int held=s.Qty(cat.Id),chosen=slots.Count(v=>v==cat),free=Math.Max(0,held-1-chosen);
                var c=C(width,71);
                var image=Picture(cat,46);A(c,image,4,1);
                if(free==0)image.Opacity=.55;
                string amount=free>0?(free>999?"999+":"×"+free):chosen>0?"已选":held>0?"保留":"未有";
                L(c,amount,49,16,free>0?12:11,free>0?Green:Sub,true,40,true);
                L(c,cat.Name,1,48,12,free>0?Ink:Sub,true,width-2,true);
                var tile=Tile(materials,x,row*77,c,cat.Name,delegate{
                    if(free==0){Toast(held==0?"尚未获得这款猫咪":chosen>0?"多余份数已全部选中":"每款至少保留一只");return;}
                    if(slots.Count>=3){Toast("已放满 3 份，可以开始融合");return;}
                    slots.Add(cat);Build(true);
                },White,13,chosen>0?Green:null);
                tile.ToolTip=cat.Name+"  ·  持有 "+held+" 只  ·  可添加 "+free+" 份";
            }
            B(body,0,458,W,45,"开始融合    "+slots.Count+" / 3",FuseAsk,Ink,White,14,14).IsEnabled=slots.Count==3;
        }
        void CatPool(int rank)
        {
            var c=Dialog("猫咪奖池  ·  "+Catalog.DrawCats.Length+" 款",511);
            Segments(c,Item.Tiers,rank,CatPool,54,352,20);
            CatChoices(c,rank,104,318,ItemJump);
            L(c,"同档猫咪机会相同  ·  点击前往衣橱试穿",0,427,12,Sub,false,392,true);
            B(c,20,458,352,37,"返回",Dismiss);
        }
        void CatChoices(Canvas c,int rank,double top,double height,Action<Item> pick)
        {
            var options=Catalog.DrawCats.Where(i=>i.Rank==rank).OrderByDescending(Season833.Latest).ToArray();
            int rows=(options.Length+2)/3;
            double step=Math.Max(87,height/rows),h=step-7,size=Math.Min(96,h-31);
            var panel=A(c,C(366,height),16,top);
            var choiceGrid=Scroll(panel,0,height,step*rows-7,false,366);
            for(int i=0;i<options.Length;i++){
                var it=options[i];int row=i/3,count=Math.Min(3,options.Length-row*3);
                double x=3+(i%3+(3-count)*.5)*120;
                var tile=C(112,h);
                A(tile,Picture(it,size),(112-size)*.5,(h-24-size)*.5);
                if(Season833.Latest(it))Chip(tile,5,5,23,"新",White,Alert);
                if(s.NewItems.Contains(it.Id))Box(tile,10,Season833.Latest(it)?29:10,7,7,Orange,4);
                if(s.Owns(it))I(tile,"tick",91,7,15,Green);
                L(tile,it.Name,3,h-24,12,Ink,true,106,true);
                Tile(choiceGrid,x,row*step,tile,it.Name,()=>pick(it),Item.Wash[rank],13)
                    .ToolTip=it.Name+"  ·  "+(s.Owns(it)?"已拥有 ×"+s.Qty(it.Id):"尚未获得");
            }
        }
        void ShowOptions()
        {
            var c=Dialog("可获得的"+Item.Tiers[fuelRank+1]+"皮肤",392);
            CatChoices(c,fuelRank+1,57,248,PreviewFusionCat);
            L(c,"点击放大预览  ·  随机获得一款，同款数量累计",0,309,12,Sub,false,392,true);
            B(c,20,340,352,37,"返回",Dismiss);
        }
        void PreviewFusionCat(Item cat)
        {
            var c=Dialog(cat.Name,392);
            Box(c,20,57,352,219,Item.Wash[cat.Rank],16);
            A(c,Picture(cat,212),90,60);
            Rarity(c,cat,33,69,49);
            string collection=s.Owns(cat)?"已拥有 ×"+s.Qty(cat.Id):"尚未获得";
            L(c,collection+"  ·  本次融合随机抽取",0,295,13,Sub,true,392,true);
            B(c,20,340,352,37,"返回列表",ShowOptions);
        }
        void FuseAsk()
        {
            if(slots.Count!=3)return;
            string label=String.Join("、",slots.GroupBy(c=>c).Select(g=>g.Key.Name+" ×"+g.Count()));
            Ask("确认融合", "消耗 "+label+"。每款至少保留 1 只。将随机获得 1 只"+Item.Tiers[fuelRank+1]+"猫咪，融合后无法撤销。","确认融合",delegate{
                var result=host.Game.Fuse(slots);
                if(result==null){Toast("请重新选择 3 份同等级的重复皮肤");return;}
                slots.Clear();wasForge=true;prizes=new[]{result};CommitGame();
            });
        }
    }
}
