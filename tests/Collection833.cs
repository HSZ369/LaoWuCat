using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        // Print from exactly the same Item objects, packed texture decoder,
        // fitted anchors and vector assets as the desktop application.
        static Canvas CatalogPage(int w,int h,string title,string count,string note)
        {
            var p=C(w,h);
            p.Background=Art.B("#F6F5EE");
            p.Language=System.Windows.Markup.XmlLanguage.GetLanguage("zh-CN");
            p.SetValue(System.Windows.Documents.TextElement.FontFamilyProperty,new FontFamily("Microsoft YaHei UI, Microsoft YaHei"));
            Box(p,30,28,w-60,122,Ink,30);
            Box(p,52,46,86,86,"#FFEFCD",43);
            A(p,new Artwork(74,74,100,100,Art.Logo),58,52);
            L(p,"老吴的猫   /   8.3.3",159,43,20,Mint,true);
            L(p,title,156,70,40,White,true);
            L(p,count,w-765,48,27,"#FFE4A6",true,700).TextAlignment=TextAlignment.Right;
            L(p,note,w-840,94,19,White,false,775).TextAlignment=TextAlignment.Right;
            return p;
        }
        static void CatalogFooter(Canvas p,string label,string note)
        {
            double y=p.Height-70;
            Box(p,31,y-6,p.Width-62,52,"#E2F0E3",19);
            L(p,label,54,y+6,20,Ink,true);
            L(p,note,240,y+7,18,Green,true,p.Width-300).TextAlignment=TextAlignment.Right;
        }
        static void CatalogChip(Canvas c,int rank,int x,int y)
        {
            Box(c,x,y,58,27,"#F6FFFFFF",13.5);
            L(c,Item.Tiers[rank],x,y+2,16,Item.Inks[rank],true,58,true);
        }
        internal static void Collection833()
        {
            Directory.CreateDirectory("work/v833/preview");
            int w=1356,h=1782;
            var p=CatalogPage(w,h,"新猫咪图鉴","24 款新皮肤   ·   6 个系列",
                "普通 6 款     优良 6 款     稀有 6 款     史诗 4 款     传说 2 款");
            for(int i=0;i<24;i++){
                var item=Catalog.Cats[Season833.SkinStart+i];
                var skin=Season833.Skins[i];int tier=item.Rank;
                var t=A(p,C(310,238),31+i%4*328,172+i/4*255);
                Box(t,0,4,310,238,"#10315441",23);
                Box(t,0,0,310,238,White,23);
                Box(t,5,5,300,180,GalleryColors[skin.Match],20);
                Box(t,76,13,158,158,"#98FFFFFF",79);
                Box(t,100,165,110,9,"#23264B45",5);
                PetArt(t,67,4,176,new Outfit{Skin=item.Id},5,true);
                CatalogChip(t,tier,17,16);
                L(t,(i+1).ToString("00"),247,14,19,"#64505F5A",true,38,true);
                L(t,item.Name,19,193,23,Ink,true,182);
                L(t,Season833.Series[i/4],170,198,16,SeriesInk[3+i/4],true,120).TextAlignment=TextAlignment.Right;
            }
            CatalogFooter(p,"衣橱   /   新皮肤","每敲 100 次获得 1 张抽奖券    ·    3 份同级重复猫咪可随机融合为高一档皮肤");
            Checks.Capture(p,"work/v833/preview/新猫咪图鉴",w,h);
            w=1612;h=2240;
            for(int page=0;page<2;page++){
                var a=CatalogPage(w,h,"主题套装图鉴   "+(page+1)+" / 2",
                    page==0?"甜味食堂   /   森林手帐   /   海岛漫游":"城市日常   /   岁时雅集   /   星际奇旅",
                    "两页共 60 套，240 件饰品。每套依次展示头饰、领饰、特效和摆件。");
                for(int i=0;i<30;i++){
                    int n=i+page*30,id=Season833.SetStart+n;var parts=Catalog.Sets[id];
                    int match=Array.FindIndex(Season833.Skins,s=>s.Match==id);
                    var sample=new Outfit{Skin=Season833.Skins[match>=0?match:(n*7+1)%24].Id};
                    foreach(var x in parts)sample.Set(x.Group,x.Id);
                    if(i%10==0){
                        int y=169+(i/10)*661;
                        L(a,"0"+(n/10+1),35,y+5,20,Green,true);
                        L(a,Season833.Collections[n/10],84,y,26,Ink,true);
                        Box(a,212,y+20,1366,2,"#DADFDA",1);
                    }
                    var t=A(a,C(298,289),31+i%5*313,216+(i/10)*661+(i%10/5)*305);
                    Box(t,0,3,298,289,"#10315441",21);Box(t,0,0,298,289,White,21);
                    Box(t,4,4,290,188,GalleryColors[id],18);
                    Box(t,66,13,166,166,"#AEFFFFFF",83);Box(t,90,171,118,11,"#262B4E3F",6);
                    PetArt(t,54,0,190,sample,5,true);
                    L(t,(n+1).ToString("00"),15,12,17,Ink,true);
                    CatalogChip(t,parts[0].Rank,226,12);
                    L(t,Catalog.Themes[id],0,194,21,Ink,true,298,true);
                    for(int j=0;j<4;j++)A(t,Picture(parts[j],52),23+j*67,228);
                }
                CatalogFooter(a,"衣橱   /   主题套装","可按等级或系列挑选    ·    未集齐也能试穿    ·    四件集齐后可一键换上");
                Checks.Capture(a,"work/v833/preview/主题套装图鉴-"+(page+1),w,h);
            }
            Console.WriteLine("PASS catalogue rendered from the client, 24 cats and 60 sets with 240 pieces");
        }
    }
}
