using System;
using System.Linq;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        static readonly string[] GalleryColors=new[]{
            "#DDF3D7","#F7E6CE","#FFE7C1","#E2EDFF","#D8F3EC","#D4F4FC",
            "#FFE4EC","#FFE7CB","#DDF1FC","#FFE1DB","#D6EDDA","#FBE0E9",
            "#FFE2CE","#D0F2F3","#EEE0FF","#FFE3DD","#FEEDC6","#EBE0FF",
            "#DCEBFF","#D7EFE2","#EFE1FF","#E1E9FA","#FFE8CB","#F7E3CB",
            "#FFEFCB","#FFDEDA","#E6E4FF","#E1DFFA","#D2F2ED","#FFE2BE"
        }.Concat(Season833.Looks.Select(x=>x.Paper)).ToArray();
        static int FavoriteSet(PetState owner,int tier)
        {
            return Enumerable.Range(0,Catalog.Sets.Length)
                .Where(i=>tier<0||Catalog.Sets[i][0].Rank==tier)
                .OrderByDescending(i=>Catalog.Sets[i].Count(p=>owner.Get(p.Group)==p.Id))
                .ThenByDescending(i=>Catalog.Sets[i].Count(owner.Owns))
                .ThenByDescending(i=>i>=Season833.SetStart).First();
        }
        internal static bool EquipSet(PetState state,int number)
        {
            if(number<0||number>=Catalog.Sets.Length)return false;
            var items=Catalog.Sets[number];
            if(!items.All(state.Owns))return false;
            foreach(var p in items){state.Set(p.Group,p.Id);state.NewItems.Remove(p.Id);}
            return true;
        }
        void SetGallery(int number,bool bySeries=false,double restoreY=-1)
        {
            int selected=number<0?FavoriteSet(s,-1):number;
            var parts=Catalog.Sets[selected];
            var outfit=s.Copy();
            foreach(var p in parts)outfit.Set(p.Group,p.Id);
            int rank=parts[0].Rank,owned=parts.Count(s.Owns);
            bool worn=parts.All(p=>s.Get(p.Group)==p.Id);
            int complete=Catalog.Sets.Count(set=>set.All(s.Owns));
            var c=Dialog("主题套装",592);
            Chip(c,225,17,108,"已集齐 "+complete+" / "+Catalog.Sets.Length+" 套",Mint,Green);
            Box(c,14,54,364,164,GalleryColors[selected],18);
            Box(c,28,63,144,144,"#A8FFFFFF",72);
            Box(c,43,194,112,9,"#242C6151",5);
            PetArt(c,18,53,163,outfit,5,s.Paused);
            L(c,Catalog.Themes[selected],188,67,19,Ink,true,179);
            Rarity(c,parts[0],188,99,46);
            L(c,"已收集 "+owned+" / 4",245,101,12,Ink,true,113);
            for(int i=0;i<4;i++)Box(c,189+43*i,131,39,6,i<owned?Green:"#A5FFFFFF",3);
            var action=B(c,188,151,168,39,worn?"整套已穿戴":owned==4?"换上整套":"去抽奖",delegate{
                if(owned<4){Navigate(2,0);return;}
                if(!EquipSet(s,selected)){Toast("请先收集齐四件装饰");return;}
                choice=null;onlyLatest=onlyOwned=false;rankFilter=-1;
                host.Change();host.Save();Build();Toast("已换上「"+Catalog.Themes[selected]+"」");
            },Ink,White,12,13);
            action.IsEnabled=!worn;
            L(c,owned<4?"集齐四件后可一键换上":"已集齐，可自由混搭",185,194,11,Sub,false,173,true);

            for(int i=0;i<4;i++){
                var part=parts[i];var tile=C(86,85);bool have=s.Owns(part);
                A(tile,Picture(part,44),21,5);
                I(tile,have?"tick":"lock",65,5,14,have?Green:Sub);
                L(tile,part.Name,1,48,11.5,Ink,true,84,true);
                L(tile,Item.Groups[part.Group],1,65,10.5,Sub,false,84,true);
                Tile(c,15+92*i,227,tile,"试穿"+part.Name,delegate{ItemJump(part);},
                    have?"#E4F5E8":White,13,Faint).ToolTip="去衣橱单件试穿  ·  "+part.Name;
            }
            // The top preview stays in place while the chooser scrolls.
            // Retain the current tab and offset when a tile is selected.
            int family=selected<Season833.SetStart?6:(selected-Season833.SetStart)/10;
            var candidates=Enumerable.Range(0,Catalog.Sets.Length)
                .Where(i=>bySeries?(family==6?i<Season833.SetStart:i>=Season833.SetStart&&(i-Season833.SetStart)/10==family)
                    :Catalog.Sets[i][0].Rank==rank)
                .OrderByDescending(i=>i>=Season833.SetStart).ToArray();
            B(c,14,321,71,29,"按等级",()=>SetGallery(selected),bySeries?Faint:Ink,bySeries?Sub:White,10,12);
            B(c,89,321,71,29,"按系列",()=>SetGallery(selected,true),bySeries?Ink:Faint,bySeries?White:Sub,10,12);
            string caption=bySeries?(family==6?"经典收藏":Season833.Collections[family]):Item.Tiers[rank];
            L(c,caption+"  ·  "+candidates.Length+" 套",172,326,12,Sub,true,200,true).TextAlignment=TextAlignment.Right;
            if(bySeries){
                Segments(c,new[]{"甜味","森林","海岛","城市","岁时","星际","经典"},family,
                    k=>SetGallery(k==6?0:Season833.SetStart+k*10,true),355,364,14);
            }else Segments(c,Item.Tiers,rank,k=>SetGallery(FavoriteSet(s,k)),355,364,14);

            const int columns=4;
            const double width=84,gap=6,step=87;
            var panel=A(c,C(365,177),14,403);
            var grid=Scroll(panel,0,177,((candidates.Length+columns-1)/columns)*step-4,false,365);
            var scroll=(ScrollViewer)panel.Children[0];
            int focus=Array.IndexOf(candidates,selected)/columns;
            scroll.ScrollToVerticalOffset(restoreY>=0?restoreY:Math.Max(0,focus-1)*step);
            for(int i=0;i<candidates.Length;i++){
                int id=candidates[i];
                var group=Catalog.Sets[id];var tile=C(width,81);
                int count=group.Count(s.Owns);
                string progress=count==4?"已集齐":count+" / 4";
                string accent=count==4||id==selected?Green:Sub;
                Box(tile,9,4,66,37,GalleryColors[id],18);
                A(tile,Picture(group[0],38),6,3);
                A(tile,Picture(group[3],34),44,6);
                L(tile,Catalog.Themes[id],1,42,11.5,Ink,true,width-2,true);
                L(tile,bySeries?group[0].Tier+" "+progress:progress,0,60,10.5,accent,true,width,true);
                if(count==4)I(tile,"tick",width-17,4,13,Green);
                else if(id>=Season833.SetStart)Box(tile,5,5,6,6,Orange,3);
                Tile(grid,i%columns*(width+gap),i/columns*step,tile,
                    "整套试穿"+Catalog.Themes[id],()=>SetGallery(id,bySeries,scroll.VerticalOffset),
                    id==selected?GalleryColors[id]:White,12,id==selected?Green:Faint)
                    .ToolTip=Catalog.Themes[id]+"  ·  "+group[0].Tier+"  ·  "+progress;
            }
        }
    }
}
