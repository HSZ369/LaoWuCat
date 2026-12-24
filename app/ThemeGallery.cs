using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        static readonly string[] GalleryColors={
            "#DDF3D7","#F7E6CE","#FFE7C1","#E2EDFF","#D8F3EC","#D4F4FC",
            "#FFE4EC","#FFE7CB","#DDF1FC","#FFE1DB","#D6EDDA","#FBE0E9",
            "#FFE2CE","#D0F2F3","#EEE0FF","#FFE3DD","#FEEDC6","#EBE0FF",
            "#DCEBFF","#D7EFE2","#EFE1FF","#E1E9FA","#FFE8CB","#F7E3CB",
            "#FFEFCB","#FFDEDA","#E6E4FF","#E1DFFA","#D2F2ED","#FFE2BE"
        };
        static int FavoriteSet(PetState owner,int tier)
        {
            return Enumerable.Range(0,Catalog.Sets.Length)
                .Where(i=>tier<0||Catalog.Sets[i][0].Rank==tier)
                .OrderByDescending(i=>Catalog.Sets[i].Count(p=>owner.Get(p.Group)==p.Id))
                .ThenByDescending(i=>Catalog.Sets[i].Count(owner.Owns)).First();
        }
        internal static bool EquipSet(PetState state,int number)
        {
            if(number<0||number>=Catalog.Sets.Length)return false;
            var items=Catalog.Sets[number];
            if(!items.All(state.Owns))return false;
            foreach(var p in items){state.Set(p.Group,p.Id);state.NewItems.Remove(p.Id);}
            return true;
        }
        void SetGallery(int number)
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
            L(c,"挑选主题",17,327,14,Ink,true);
            L(c,"点上方单件可单独试穿",165,329,11,Sub,false,208,true).TextAlignment=TextAlignment.Right;
            Segments(c,Item.Tiers,rank,k=>SetGallery(FavoriteSet(s,k)),354,364,14);
            var candidates=Enumerable.Range(0,Catalog.Sets.Length).Where(i=>Catalog.Sets[i][0].Rank==rank).ToArray();
            // Fit the five rarity groups into the same two rows. The shorter
            // lists have enough room for a full outfit on the user's cat.
            bool full=candidates.Length<=4,tall=candidates.Length==2;
            int columns=Math.Max(2,(candidates.Length+1)/2);
            double gap=6,width=(364+gap)/columns-gap,height=tall?170:82;
            for(int i=0;i<candidates.Length;i++){
                int id=candidates[i];
                var group=Catalog.Sets[id];var tile=C(width,height);
                int count=group.Count(s.Owns);
                string progress=count==4?"已集齐":count+" / 4";
                string accent=count==4||id==selected?Green:Sub;
                if(full){
                    var look=s.Copy();
                    foreach(var p in group)look.Set(p.Group,p.Id);
                    double size=tall?121:76;
                    double left=tall?(width-size)*.5:3;
                    Box(tile,left+size*.08,6,size*.84,size*.84,GalleryColors[id],size*.42);
                    PetArt(tile,left,3,size,look,5,true);
                    double tx=tall?0:79;
                    L(tile,Catalog.Themes[id],tx,tall?123:20,tall?14:13,Ink,true,width-tx,true);
                    L(tile,progress,tx,tall?145:44,11,accent,true,width-tx,true);
                }else{
                    if(columns==3){
                        A(tile,Picture(group[0],41),width*.5-44,3);
                        A(tile,Picture(group[3],41),width*.5+3,3);
                    }else A(tile,Picture(group[0],41),(width-41)*.5,3);
                    L(tile,Catalog.Themes[id],1,45,columns==5?11:12,Ink,true,width-2,true);
                    L(tile,progress,0,62,10.5,accent,true,width,true);
                }
                if(count==4)I(tile,"tick",width-17,4,13,Green);
                Tile(c,14+i%columns*(width+gap),403+i/columns*(height+gap),tile,
                    "整套试穿"+Catalog.Themes[id],()=>SetGallery(id),
                    id==selected?(full?Soft:GalleryColors[id]):White,12,id==selected?Green:Faint);
            }
        }
    }
}
