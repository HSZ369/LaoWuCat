using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    // A printable catalogue using the same textures as the actual client.
    partial class Desk
    {
        internal static void Collection806()
        {
            const int w=1344,h=1496;
            var page=C(w,h);
            page.Background=Art.B("#F7F6F0");
            page.Language=System.Windows.Markup.XmlLanguage.GetLanguage("zh-CN");
            page.SetValue(System.Windows.Documents.TextElement.FontFamilyProperty,new FontFamily("Microsoft YaHei UI, Microsoft YaHei"));
            Box(page,36,34,1272,139,Ink,34);
            Box(page,65,59,90,90,"#FFF8DA",45);
            A(page,new Artwork(77,77,100,100,Art.Logo),71,66);
            L(page,"老吴的猫    /    8.0.6",183,52,21,Mint,true);
            L(page,"新皮肤图鉴",180,81,45,White,true);
            L(page,"12 款新猫咪",820,55,34,"#FFE3A5",true,445).TextAlignment=TextAlignment.Right;
            L(page,"打开「衣橱 → 新皮肤」看动作、试搭装饰",675,110,21,White,false,590).TextAlignment=TextAlignment.Right;
            for(int i=0;i<Catalog.AddedCats.Length;i++){
                int row=i/4,col=i%4;
                var cat=Catalog.AddedCats[i];int rank=cat.Rank;
                int top=192+row*402;
                if(col==0){
                    L(page,(row+1).ToString("00"),43,top+6,22,SeriesInk[row],true);
                    L(page,Series806[row],92,top,30,Ink,true);
                    Box(page,234,top+21,1074,2,"#D7DFD9",1);
                }
                var c=A(page,C(306,329),36+col*322,top+57);
                Box(c,0,4,306,329,"#113B5540",24);
                Box(c,0,0,306,329,White,24);
                Box(c,6,6,294,252,SkinPaper[i],20);
                Box(c,40,17,226,226,"#88FFFFFF",113);
                Box(c,86,233,134,12,"#25273E30",6);
                PetArt(c,25,0,256,new Outfit{Skin=cat.Id},5,true);
                Box(c,18,18,58,27,White,14);
                L(c,cat.Tier,18,20,16,Item.Inks[rank],true,58,true);
                L(c,cat.Name,0,273,26,Ink,true,306,true);
            }
            Box(page,36,1410,1272,53,"#E1EFE3",20);
            L(page,"累计 "+PetState.TicketCost+" 次按键获 1 张抽奖券     ·     同款可累计     ·     3 份同等级重复皮肤可随机融合为高一档猫咪",36,1423,19,Ink,true,1272,true);
            Checks.Capture(page,"work/collection806",w,h);
        }
    }
}
