using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        internal static readonly string[] Series806={"自然伙伴","甜点工坊","东方绮梦"};
        internal static readonly string[] Moves806={"坐下","走动","站立","拍爪","睡觉"};
        static readonly string[] SkinStories=new[]{
            "晒过太阳的杏色背毛，四只白爪像踩着棉花。",
            "一身黑礼服，抬爪时才看清雪白的小袜子。",
            "耳尖朝后打了个卷，听见动静就歪头。",
            "从耳朵到尾巴，全是焦糖色的小卷儿。",
            "抹茶绿的圆脸上，嵌着两颗琥珀糖。",
            "软绵绵的香芋奶盖，藏着一双蓝眼睛。",
            "蓝莓色的蓬松尾巴，轻轻扫过奶油白的小爪。",
            "从头顶到尾尖，都淋上了浓浓的焦糖。",
            "雪白的毛上开出青花，连尾巴也绕着蓝纹。",
            "秋日的暖光，从蓬松的大尾巴烧到耳尖。",
            "一身水墨晕出远山，眼里映着两汪碧潭。",
            "黑夜披在身上，尾尖还留着一束金光。",
        }.Concat(Season833.Skins.Select(x=>x.Story)).Concat(new[]{
            "耳朵一藏，板起小圆脸。再看一眼，它也在看你。"
        }).ToArray();
        static readonly int[] MatchingSet=new[]{2,1,5,7,0,14,20,9,28,12,4,29}.Concat(Season833.Skins.Select(x=>x.Match)).ToArray();
        static readonly string[] SkinPaper=new[]{"#FFE4BB","#CCE8E1","#DCEAD6","#FAE0C5",
            "#DBEBC9","#E7DDF9","#DDE2FA","#FCE5C4","#D5E9FA","#FFDAC4","#DBEDE8","#F4E1B6"}.Concat(
                Season833.Skins.Select(x=>Season833.Looks[x.Match-Season833.SetStart].Paper)).Concat(new[]{"#FFE3AC"}).ToArray();
        static readonly string[] SeriesInk={"#2D6A4E","#85507A","#355C88",
            "#814530","#694879","#2A6752","#26637D","#A34063","#523F88"};
        internal static readonly string[] AllSeries=Series806.Concat(Season833.Series).ToArray();
        static readonly int[][] MotionFrames={
            new[]{5,20,5,6,5,19},new[]{8,9,10,11},new[]{4},new[]{26,27,26,27,5},new[]{16}
        };
        static readonly int[][] MotionDelays={
            new[]{1420,165,1070,680,1380,350},new[]{170,170,170,170},new[]{0},new[]{190,190,190,190,870},new[]{0}
        };

        // The timer belongs to one visible preview. Closing, hiding or switching
        // the dialog detaches it, even if the desktop pet is still running.
        internal sealed class SkinMotion
        {
            readonly CatVisual view;
            readonly Outfit look;
            readonly int move;
            readonly DispatcherTimer timer;
            readonly bool play;
            int index;
            internal int Frame {get{return MotionFrames[move][index];}}
            internal bool Running {get{return timer.IsEnabled;}}
            internal SkinMotion(CatVisual target,Outfit sample,int action,bool animate)
            {
                view=target;look=sample;move=action;play=animate;
                timer=new DispatcherTimer(DispatcherPriority.Background,view.Dispatcher);
                timer.Tick+=Step;
                view.IsVisibleChanged+=delegate{Sync();};
                view.Loaded+=delegate{Sync();};
                view.Unloaded+=delegate{timer.Stop();};
                view.Dress(look,Frame);
                Sync();
            }
            void Sync()
            {
                timer.Stop();
                if(!play||!view.IsLoaded||!view.IsVisible||MotionFrames[move].Length<2)return;
                timer.Interval=TimeSpan.FromMilliseconds(MotionDelays[move][index]);
                timer.Start();
            }
            void Step(object sender,EventArgs e)
            {
                index=(index+1)%MotionFrames[move].Length;
                view.Dress(look,Frame);
                Sync();
            }
        }

        static Artwork SkinStage(int selected)
        {
            int group=selected/4;
            return new Artwork(364,174,364,174,d=>{
                d.DrawRoundedRectangle(Art.Fade(SkinPaper[selected],"#FFFDF9",15),null,new Rect(0,0,364,174),18,18);
                Art.Dot(d,93,86,77,77,"#B4FFFFFF");
                Art.Dot(d,93,86,71,71,null,"#B7FFFFFF",1);
                if(group==0){
                    Art.Shape(d,"M16 48 Q5 24 31 22 Q33 43 16 48M31 49 Q40 30 50 42 Q43 54 31 49","#83BF8E");
                    Art.Shape(d,"M17 54 Q17 39 28 29 M20 50 Q30 48 40 44",null,"#598666",1.6);
                }else if(group==1){
                    Art.Shape(d,"M20 39 Q4 25 18 22 Q25 21 26 28 Q37 16 40 29 Q40 36 22 45Z","#F1A7AB");
                    Art.Dot(d,42,50,4,4,"#E6B761");
                    Art.Dot(d,15,58,3,3,"#BF88B7");
                }else if(group==2){
                    Art.Dot(d,30,34,15,15,"#FCE3A3");
                    Art.Shape(d,"M9 47 H36 Q46 47 46 42 C46 35 35 35 35 41 M19 54 H56",null,"#FDFCF8",3);
                }else if(selected<MatchingSet.Length){
                    // The badge also appears on the matching set in the wardrobe.
                    Art.Wear(d,Catalog.Sets[MatchingSet[selected]][2],27,28,29,-13);
                }
                Art.Shape(d,"M157 22 Q157 31 165 32 Q157 33 157 42 Q156 33 148 32 Q156 31 157 22Z","#D9FFFFFF");
                Art.Dot(d,166,20,2.6,2.6,"#E6FFFFFF");
                Art.Dot(d,93,158,52,5,"#21233F34");
            });
        }

        internal void OpenSkinGallery(Item first)
        {
            int start=Array.IndexOf(Catalog.RecentCats,first);
            SkinGallery(start<0?Series806.Length*4:start);
        }
        void SkinGallery(int selected,int move=0,bool themed=false,int expression=-1)
        {
            var cats=Catalog.RecentCats;
            var cat=cats[selected];bool free=cat.IsFreeSkin;
            int series=selected/4,theme=free?-1:MatchingSet[selected];
            if(free)themed=false;
            bool have=s.Owns(cat),active=s.Skin==cat.Id;
            var look=new Outfit{Skin=cat.Id};
            if(themed)foreach(var part in Catalog.Sets[theme])look.Set(part.Group,part.Id);
            var c=Dialog("新皮肤",594);
            Chip(c,214,17,120,"本期 "+cats.Count(q=>Season833.Latest(q)&&s.Owns(q))+" / "+Season833.Skins.Length,Mint,Green);
            // Two rows keep all series and the permanent gift reachable
            // without narrow text or a horizontally scrolling control.
            int[] order={3,4,5,6,7,8,0,1,2,-1};
            Box(c,14,50,364,70,"#EAEFE9",15);
            for(int j=0;j<order.Length;j++){
                int target=order[j];
                bool on=free?target<0:target==series;
                string label=target<0?"免费赠送":AllSeries[target];
                B(c,18+j%5*71.2,54+j/5*32,71,30,label,
                    ()=>SkinGallery(target<0?Catalog.AddedCats.Length:target*4+(free?0:selected%4),move,themed),
                    on?Ink:null,on?White:target<0?Alert:Sub,11,12,on);
            }
            A(c,SkinStage(selected),14,128);
            var big=PetArt(c,22,126,170,look,MotionFrames[move][0],s.Paused);
            int[] faces={6,21,19,1};
            string[] labels={"歪头","眯眼","舔鼻","哈气"};
            if(free&&expression>=0)big.Dress(look,faces[expression]);
            else big.Tag=new SkinMotion(big,look,move,!s.Paused);
            L(c,cat.Name,206,137,19,Ink,true,157);
            Rarity(c,cat,206,169,45);
            L(c,active?"已穿戴":free?"已拥有":have?"拥有 × "+s.Qty(cat.Id):"未获得",259,171,12,have?Green:Sub,true,100);
            Paragraph(c,SkinStories[selected],206,198,157,12,Ink);
            if(free){
                Chip(c,206,252,155,"已放入衣橱",Mint,Green);
            }else B(c,206,251,155,35,themed?"查看原貌":"试搭  ·  "+Catalog.Themes[theme],
                ()=>SkinGallery(selected,move,!themed),themed?Ink:White,themed?White:SeriesInk[series],11,12)
                .ToolTip="搭配预览不消耗物品，换上皮肤时保留你自己的装饰";
            Segments(c,Moves806,expression<0?move:-1,k=>SkinGallery(selected,k,themed),311,364,14);
            for(int i=0;i<4;i++){
                if(free){
                    int index=i;
                    var card=C(86,126);
                    Box(card,6,7,74,74,SkinPaper[selected],37);
                    PetArt(card,2,0,82,look,faces[i],true);
                    L(card,labels[i],0,91,13,Ink,true,86,true);
                    Tile(c,14+i*93,360,card,"预览"+labels[i],()=>SkinGallery(selected,move,false,index),
                        expression==i?"#FFF3D9":White,14,expression==i?Green:"#E3E9E4");
                    continue;
                }
                int n=4*series+i;var part=cats[n];bool owned=s.Owns(part);
                var tile=C(86,126);
                Box(tile,6,6,74,74,SkinPaper[n],37);
                A(tile,Picture(part,81),2.5,0);
                Box(tile,62,5,19,19,"#E6FFFFFF",10);
                I(tile,owned?"tick":"lock",65,8,13,owned?Green:Sub);
                L(tile,part.Name,0,82,12,Ink,true,86,true);
                L(tile,part.Tier+(owned?"  ×"+s.Qty(part.Id):""),0,102,11,Item.Inks[part.Rank],true,86,true);
                Tile(c,14+i*93,360,tile,"预览"+part.Name,()=>SkinGallery(n,move,themed),
                    n==selected?"#FFFEF8":White,14,n==selected?Green:"#E3E9E4")
                    .ToolTip=part.Name+"  ·  "+part.Tier+"  ·  "+(owned?"已获得 "+s.Qty(part.Id)+" 份":"未获得");
            }
            string hint=free?"不消耗抽奖券，熔炉也不会选中这只猫":have?"换上皮肤会保留你当前的装饰":cat.Rank==0?
                "可从扭蛋中抽取  ·  同款皮肤可累计":"可以抽奖获得，也可以用三份"+Item.Tiers[cat.Rank-1]+"重复皮肤随机融合";
            L(c,hint,10,497,12,Sub,false,372,true);
            B(c,14,531,146,44,"衣橱试穿",()=>ItemJump(cat),Mint,Ink,14,14);
            B(c,169,531,209,44,active?"当前皮肤":have?"换上皮肤":"去抽奖",delegate{
                if(!s.Owns(cat)){Navigate(2,0);return;}
                s.Skin=cat.Id;s.NewItems.Remove(cat.Id);host.Change();host.Save();ItemJump(cat);
                Toast("已换上「"+cat.Name+"」");
            },Ink,White,14,14).IsEnabled=!active;
        }
    }
}
