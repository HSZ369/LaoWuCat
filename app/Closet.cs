using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        Item choice;
        // The release filter is reset by both navigation and prize links.
        bool onlyOwned,onlyLatest,scrollToChoice;
        int rankFilter=-1,giftIndex=-1;
        void Closet()
        {
            var all=Catalog.All.Where(i=>i.Group==sub)
                .OrderByDescending(i=>s.NewItems.Contains(i.Id)).ThenByDescending(i=>i.IsFreeSkin).ThenByDescending(Season833.Latest)
                .ThenByDescending(i=>s.Owns(i)).ThenBy(i=>i.Rank).ThenBy(i=>i.Number).ToArray();
            var added=all.Where(Season833.Latest).ToArray();
            var group=onlyLatest?added:all;
            var rows=group.Where(i=>(!onlyOwned||s.Owns(i))&&(rankFilter<0||i.Rank==rankFilter)).ToArray();
            if(choice!=null&&!rows.Contains(choice))choice=rows.FirstOrDefault();
            var item=choice??(onlyLatest?null:Catalog.Find(s.Get(sub)));
            var outfit=s.Copy();
            if(item!=null)outfit.Set(sub,item.Id);
            Box(body,0,0,W,150,"#DDF3E5",19);
            Box(body,15,9,132,132,"#FFF3CB",66);
            Box(body,30,130,104,9,"#262D6740",6);
            PetArt(body,7,-2,150,outfit);
            bool active=item!=null&&s.Get(sub)==item.Id;
            bool owned=s.Owns(item);
            L(body,item==null?Catalog.NameOf(s.Skin):item.Name,159,11,18,Ink,true,233);
            if(item!=null){
                Rarity(body,item,159,40,45);
                L(body,owned?item.IsFreeSkin?(active?"免费  ·  已穿戴":"免费  ·  已赠送"):(active?"已穿戴":"已拥有")+"  × "+s.Qty(item.Id):"试穿中  ·  扭蛋获得",212,42,12,Green,true,182);
            }else L(body,"选择下方"+Item.Groups[sub]+"试穿",159,41,13,Sub);
            int theme=item==null?-1:item.Theme;
            if(sub==0){
                var spot=C(233,27);
                L(spot,"新皮肤",11,4,12,Alert,true);
                L(spot,added.Count(s.Owns)+" / "+added.Length,59,4,12,Alert,true);
                L(spot,"看动作   ›",139,4,12,Ink,true,94,true);
                Tile(body,159,63,spot,"新皮肤",()=>OpenSkinGallery(item),"#FFF1D8",10)
                    .ToolTip="24 款新猫咪可看动作、试搭套装，也可免费换上圆头耄耋";
            }else if(theme>=0){
                var parts=Catalog.Sets[theme];
                L(body,Catalog.Themes[theme]+"  ·  已集 "+parts.Count(s.Owns)+" / 4",159,67,12,Sub,false,228);
            }else L(body,Catalog.Themes.Length+" 套主题  ·  未集齐也能试穿",159,67,12,Sub,false,228);
            B(body,159,96,73,38,item==null?"前往抽奖":!owned?"去抽奖":active&&sub!=0?"取下":active?"当前皮肤":"换上",delegate{
                if(!owned){Navigate(2,0);return;}
                if(active&&sub!=0){s.Set(sub,"");choice=null;}
                else {s.Set(sub,item.Id);s.NewItems.Remove(item.Id);}
                host.Change();host.Save();Build(true);
            },Ink,White,11,12).IsEnabled=!(active&&sub==0);
            B(body,238,96,75,38,"主题套装",()=>SetGallery(theme),Peach,Alert,11,12).ToolTip=
                theme>=0?"试穿整套"+Catalog.Themes[theme]:"共 "+Catalog.Themes.Length+" 套，可按系列和等级试穿";
            B(body,319,96,73,38,"我的搭配",Looks,White,Ink,11,12);
            Segments(body,new[]{"猫咪","头饰","领饰","特效","摆件"},sub,k=>{
                if(k==sub)return;
                // Stay on the same theme when moving across the four tabs.
                if(onlyLatest&&sub>0&&k>0){
                    choice=theme>=0?Catalog.Sets[theme][k-1]:Catalog.Sets[Season833.SetStart][k-1];scrollToChoice=true;
                }else{choice=null;onlyLatest=false;}
                sub=k;Build();
            },161);
            L(body,"已收集 "+group.Count(s.Owns)+" / "+group.Length,2,217,12,Ink,true,104);
            if(added.Length>0){
                B(body,108,209,92,33,sub==0?"近期猫咪":"本期上新",delegate{
                    onlyLatest=!onlyLatest;
                    // Open the full release even from a restrictive filter.
                    if(onlyLatest){onlyOwned=false;rankFilter=-1;}
                    choice=onlyLatest?added[0]:null;
                    Build();
                },onlyLatest?Ink:Peach,onlyLatest?White:Alert,12,12).ToolTip=onlyLatest?"取消上新筛选":
                    "查看最近加入的 "+added.Length+" 款"+Item.Groups[sub]+"，未拥有也能试穿";
            }
            B(body,207,209,85,33,onlyOwned?"✓  已拥有":"只看拥有",delegate{onlyOwned=!onlyOwned;Build();},onlyOwned?Mint:Faint,Ink,12,12);
            B(body,299,209,105,33,(rankFilter<0?"全部等级":Item.Tiers[rankFilter])+"   ⌄",Filter,White,Ink,12,12);
            var list=Scroll(body,250,258,(rows.Length+2)/3*128);
            if(rows.Length==0){
                if(onlyLatest){
                    L(list,"没有符合筛选条件的"+Item.Groups[sub],0,61,15,Sub,true,396,true);
                    B(list,121,110,154,40,"查看全部上新",delegate{onlyOwned=false;rankFilter=-1;choice=added[0];Build();});
                }else{
                    L(list,"这个分类还没有收藏",0,61,15,Sub,true,396,true);
                    B(list,121,110,154,40,"去扭蛋抽奖",()=>Navigate(2,0));
                }
            }
            for(int i=0;i<rows.Length;i++){
                Item it=rows[i];bool have=s.Owns(it);
                var card=C(125,119);
                var pic=Picture(it,sub==0?76:60);
                A(card,pic,(125-pic.Width)/2,sub==0?-2:10);
                if(!have)I(card,"lock",99,9,15,Sub);
                else if(s.Get(sub)==it.Id){Box(card,97,8,20,20,Green,10);I(card,"tick",100,11,14,White);}
                bool showNew=Season833.Latest(it)&&!onlyLatest;
                if(it.IsFreeSkin)Chip(card,4,5,36,"免费",Mint,Green);
                else if(showNew)Chip(card,6,6,24,"新",Peach,Alert);
                if(s.NewItems.Contains(it.Id))Box(card,it.IsFreeSkin?6:showNew?14:10,showNew||it.IsFreeSkin?32:10,8,8,Orange,4);
                L(card,it.Name,0,73,13,Ink,true,125,true);
                L(card,it.IsFreeSkin?"已赠送":it.Tier+(have&&sub==0?"   ×"+s.Qty(it.Id):""),0,94,11,Item.Inks[it.Rank],true,125,true);
                var tile=Tile(list,i%3*134,i/3*128,card,it.Name,delegate{choice=it;s.NewItems.Remove(it.Id);Build(true);},Item.Wash[it.Rank],15,it==item?Green:null);
                if(it.Theme>=0)tile.ToolTip=Catalog.Themes[it.Theme]+"  ·  "+it.Name+"  ·  "+it.Tier;
                if(scrollToChoice&&choice==it)scroller.ScrollToVerticalOffset(i/3*128);
            }
            scrollToChoice=false;
        }
        void Filter()
        {
            var c=Dialog("按等级筛选",248);
            for(int i=-1;i<=4;i++){
                int k=i,idx=k+1;B(c,20+idx%3*119,62+idx/3*54,112,46,k<0?"全部等级":Item.Tiers[k],delegate{rankFilter=k;Build();},
                    k==rankFilter?Ink:k<0?Faint:Item.Wash[k],k==rankFilter?White:k<0?Ink:Item.Inks[k]);
            }
            B(c,20,182,352,43,"返回",Dismiss,Faint,Ink);
        }
        void Looks()
        {
            var c=Dialog("我的搭配",463);
            L(c,"保存桌宠当前穿戴的整套造型，最多 6 套。",20,54,13,Sub);
            for(int i=0;i<6;i++){
                int k=i;var tile=C(111,137);
                if(k<s.Looks.Count){
                    var look=s.Looks[k];
                    PetArt(tile,4,1,103,look,5,true);L(tile,Catalog.NameOf(look.Skin),0,108,12,Ink,true,111,true);
                    Tile(c,20+121*(i%3),85+146*(i/3),tile,"换上搭配",delegate{s.Assign(look);choice=null;host.Change();host.Save();Build();},Soft);
                    IconButton(c,103+121*(i%3),88+146*(i/3),24,"close","移除这套搭配",delegate{
                        Ask("删除搭配","将删除这套搭配记录，已获得的猫咪和装饰会保留。","移除搭配",delegate{s.Looks.RemoveAt(k);host.Save();Looks();});
                    },White,Sub,13);
                }else{
                    I(tile,"plus",44,40,22,Green);L(tile,"保存当前",0,78,12,Sub,true,111,true);
                    Tile(c,20+121*(i%3),85+146*(i/3),tile,"保存当前搭配",delegate{
                        if(!s.Looks.Any(v=>Enumerable.Range(0,5).All(g=>v.Get(g)==s.Get(g)))){s.Looks.Add(s.Copy());host.Save();Looks();}
                        else Toast("这套搭配已经保存");
                    },White);
                }
            }
            B(c,20,396,352,44,"取下所有装饰",delegate{s.Hat=s.Neck=s.Effect=s.Prop="";choice=null;host.Change();host.Save();Build(true);},Ink,White);
        }
        void Album()
        {
            Segments(body,new[]{"礼物图鉴","打字记录"},sub,i=>Navigate(3,i));
            if(sub==1){Journal();return;}
            var item=giftIndex<0?Catalog.Gifts.FirstOrDefault(g=>!s.Owns(g))??Catalog.Gifts.Last():Catalog.Gifts[giftIndex];
            bool collected=s.Owns(item);
            Box(body,0,52,W,115,"#FDEBCE",16);
            Box(body,14,63,92,92,"#FFF9E8",46);
            A(body,Picture(item,77),21,71);
            L(body,item.Name,117,63,16,Ink,true,149);
            L(body,"已收集 "+s.GiftCount()+" / 36",276,65,13,Sub,true);
            L(body,collected?"已获得  ·  "+item.Tier:"还差 "+F(item.At-s.Total)+" 次敲键"+(item.Number<4?"，也可以寻礼获得":""),117,93,12,Sub);
            B(body,117,120,121,33,collected?"让它叼来":"寻找经典礼物",()=>host.Action(collected?"gift"+item.Number:"gift"),Ink,White,10,12);
            B(body,246,120,133,33,"查看打字进度",()=>Navigate(3,1),White,Ink,10,12);
            var list=Scroll(body,180,328,9*106);
            for(int i=0;i<Catalog.Gifts.Length;i++){
                var g=Catalog.Gifts[i];bool owned=s.Owns(g);
                var card=C(93,99);var pic=Picture(g,53);A(card,pic,20,6);
                if(!owned){pic.Opacity=.55;I(card,"lock",72,7,13,Sub);}
                if(s.NewItems.Contains(g.Id))Box(card,9,8,7,7,Orange,4);
                L(card,g.Name,0,60,11.5,Ink,true,93,true);
                L(card,owned?"已获得":F(g.At)+" 次",0,77,11,owned?Green:Sub,owned,93,true);
                Tile(list,101*(i%4),i/4*106,card,g.Name,delegate{giftIndex=g.Number;s.NewItems.Remove(g.Id);host.Save();Build(true);},owned?Item.Wash[g.Rank]:White,13,g==item?Green:null);
            }
        }
        TextBlock dayLabel,totalLabel,giftLabel,weekLabel,journalTicket;
        readonly long[] week=new long[7];
        readonly Border[] weekBars=new Border[7];
        readonly TextBlock[] weekValues=new TextBlock[7],weekDates=new TextBlock[7];
        DateTime weekEnd;
        void UpdateJournal()
        {
            if(dayLabel==null)return;
            SetCount(dayLabel,s.Today,179,28);
            SetCount(totalLabel,s.Total,174,28);
            giftLabel.Text=NextGift();
            journalTicket.Text=TicketGap();
            // Refresh the six completed days only when the local day changes.
            // Updating the existing bars keeps the live view still while typing.
            var today=DateTime.Today;
            if(weekEnd!=today){
                weekEnd=today;
                for(int i=0;i<6;i++){
                    DateTime day=today.AddDays(i-6);
                    s.Days.TryGetValue(PetState.Key(day),out week[i]);
                    weekDates[i].Text=day.ToString("MM/dd");
                }
            }
            week[6]=s.Today;
            weekLabel.Text="合计  "+F(week.Sum())+"  次";
            long peak=Math.Max(1,week.Max());
            for(int i=0;i<7;i++){
                double height=Math.Max(4,111.0*week[i]/peak);
                weekBars[i].Height=height;
                Canvas.SetTop(weekBars[i],370-height);
                Canvas.SetTop(weekValues[i],349-height);
                weekValues[i].Text=Short(week[i]);
            }
        }
        void Journal()
        {
            Box(body,0,52,404,123,"#DDF3E5",18);
            L(body,"今日敲键",18,68,13,Green,true);L(body,"累计敲键",217,68,13,Green,true);
            dayLabel=Num(body,"",16,88,28);totalLabel=Num(body,"",216,88,28);
            L(body,"长按算 1 次，今日次数零点重置",18,139,12,Sub);
            journalTicket=L(body,"",217,139,12,Green,true,181);
            Box(body,0,187,404,236,White,17,Faint);
            L(body,"近 7 天",17,204,16,Ink,true);
            weekLabel=L(body,"",189,206,12,Sub,true,199,true);
            weekEnd=DateTime.MinValue;
            for(int i=0;i<7;i++){
                double x=11+i*54;
                weekBars[i]=Box(body,x+15,366,24,4,i==6?Orange:Mint,7);
                weekValues[i]=L(body,"",x-2,345,10,Ink,true,58,true);
                weekDates[i]=L(body,i==6?"今天":"",x,384,11,Sub,false,54,true);
            }
            Box(body,0,436,404,67,"#F4EBDD",14);
            L(body,"下一份礼物",16,446,13,Ink,true);giftLabel=L(body,"",16,469,12,Sub);
            B(body,289,451,100,36,"去图鉴",()=>Navigate(3,0),White,Ink);
            UpdateJournal();
        }
    }
}
