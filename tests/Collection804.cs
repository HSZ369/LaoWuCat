using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;

namespace LaoWuCat
{
    // A printable checklist rendered directly by the app's wardrobe renderer.
    // It lives in the test target and adds no bitmaps or tools to the package.
    partial class Desk
    {
        internal static void Collection804()
        {
            const int w=1570,h=2120;
            var page=C(w,h); page.Background=Art.B("#F7F6F0");
            page.Language=System.Windows.Markup.XmlLanguage.GetLanguage("zh-CN");
            page.SetValue(System.Windows.Documents.TextElement.FontFamilyProperty,new FontFamily("Microsoft YaHei UI, Microsoft YaHei"));
            A(page,new Artwork(82,82,100,100,Art.Logo),39,35);
            L(page,"老吴的猫   /   8.0.4",141,26,23,Green,true);
            L(page,"主题套装图鉴",138,53,47,Ink,true);
            L(page,"30 套主题   ·   120 件新装饰",771,36,31,Ink,true,753).TextAlignment=TextAlignment.Right;
            L(page,"每套从左至右依次是头饰、领饰、特效、摆件",741,82,21,Sub,false,783).TextAlignment=TextAlignment.Right;
            for(int id=0;id<30;id++){
                var row=Catalog.Sets[id];int tier=row[0].Rank;
                var outfit=new Outfit{Skin=Catalog.Cats[id].Id};
                foreach(var piece in row)outfit.Set(piece.Group,piece.Id);
                int left=40+id%5*302,top=144+id/5*318;
                var c=A(page,C(282,300),left,top);
                Box(c,0,3,282,300,"#113B5540",22);
                Box(c,0,0,282,300,White,22);
                Box(c,5,5,272,193,GalleryColors[id],18);
                Box(c,56,14,170,170,"#87FFFFFF",85);
                Box(c,72,173,136,11,"#242F4E3E",6);
                PetArt(c,43.5,2,195,outfit,5,true);
                L(c,(id+1).ToString("00"),16,13,19,Ink,true);
                Box(c,212,15,54,27,"#E6FFFFFF",13.5);
                L(c,row[0].Tier,212,17,16,Item.Inks[tier],true,54,true);
                L(c,Catalog.Themes[id],0,202,23,Ink,true,282,true);
                for(int i=0;i<4;i++){
                    A(c,Picture(row[i],53),21+i*62.5,237);
                }
            }
            L(page,"衣橱  /  主题套装",43,2065,22,Ink,true);
            L(page,"未集齐也能试穿，集齐四件可一键换上。",610,2065,21,Sub,false,918).TextAlignment=TextAlignment.Right;
            Checks.Capture(page,"work/collection804",w,h);
        }
    }
}
