using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    // Single rules text for both the room preview and the in-game reference.
    internal static class MahjongRules
    {
        internal static string Summary(bool red)
        {
            return red?"112 张 · 红中作百搭 · 能碰杠，不能吃。自摸或抢加杠胡，抓两鸟。":
                "108 张 · 只吃上家，能碰杠补。小胡要 2、5、8 作将，大胡不限，扎两鸟。";
        }
        internal static string[][] Guide(bool red)
        {
            string[][] play={
                new[]{"选牌和出牌","点一张牌选中，再点这张或按出牌按钮确认。也可用左右键选牌，回车打出。F2 查看最近的动作。摸来的牌单放在右侧。选牌后金色标记会帮你在牌河里找同一张牌。"},
                new[]{"看牌和听口","点任意一家放大看牌河与副露。听牌的未见张数会扣掉自己和桌面已知的牌，仍可能在对手手里。"},
                new[]{"行动与托管","每步 30 秒。时间用尽由 AI 代走一步，点「托管」可以交给 AI 打完本局。独自对战 AI 时可以暂停或加速。"},
                new[]{"结算与重开","看明细可以核对鸟牌、每笔收付和费用。回放仅限本局，可逐步回看自己当时的视角。下一局需要每位好友重新准备。"}
            };
            string[][] changsha={
                new[]{"长沙 · 108 张","只用万、筒、条。庄家 14 张先出，其余每家 13 张。吃只限上家。先问所有能胡的人，再问碰、杠，最后问吃。可一炮多响。"},
                new[]{"平胡与大胡","四副顺子或刻子加一对将。平胡须用 2、5、8 做将。清一色、碰碰胡、全求人、将将胡、七小对算大胡，不限将。七对里每组四张相同的牌再加一个大胡。全求人要四副都明摆，手里只剩一张单钓。"},
                new[]{"起手亮牌","四张相同算四喜，手里没有 2、5、8 算板板胡，少一种花色算缺一色。两副刻子算六六顺，三门同点数各有一对算三同。每种亮牌后按小胡自摸计一次，继续打完本局。过胡后，过手前只能再胡更大的牌。"},
                new[]{"补张和开杠","补张从牌尾补一张，仍可换牌。开杠须杠后能听，锁手并翻牌尾两张，先看自己能否杠上开花，再问其余三家。暗杠不可抢。"},
                new[]{"特殊胡法","天胡、地胡、抢杠、杠上花、杠上炮、海底捞月与海底炮按大胡计。牌本身也要能胡。最后一张依次问要不要，拿到不能胡只能打回。"},
                new[]{"计分与扎鸟","小胡 1 底，每项大胡 6 底，涉及庄家再加 1 底。翻两张，从庄家起按点数轮数座位。每中收付任一家，该笔翻倍。小胡自摸最后再加 1 底。海底以海底牌作鸟。"},
                new[]{"下一局庄家","首局随机。胡家坐庄，多响取放炮者下家方向第一位胡家。流局由取海底者、起问者或原庄下家接庄。"}
            };
            string[][] hunan={
                new[]{"湖南红中 · 112 张","万、筒、条各 36 张，再加 4 张红中。红中在暗手中是百搭，可替任意牌，不能拿来碰杠。可以打出红中。"},
                new[]{"胡牌方式","四副顺子或刻子加任意将，也能胡七对。红中麻将胡牌不另外叠加大胡倍数。凑齐四张红中可直接胡。普通弃牌不能接胡，可自摸，也可抢别人加到碰牌上的第四张。允许多人抢同一杠。"},
                new[]{"只碰杠，不吃","过碰后到下次摸牌前不能再碰同一张。牌墙只剩 4 张时停碰，剩 1 张时停杠。每次成杠从尾部补一张。"},
                new[]{"杠分","暗杠其余每家付 2 底。加杠每家付 1 底。明杠由放杠者付 3 底。被抢的加杠不计分，已经成立的杠分流局仍保留。"},
                new[]{"抓鸟与支付","胡牌后从牌尾抓两张，1、5、9 或红中算中鸟，不足两张按实际张数。自摸每家付 2 底加中鸟数。抢杠由被抢者包三家，多人胡共用同一批鸟。"},
                new[]{"下一局庄家","首局随机。胡家坐庄，多人抢杠由先胡者接庄，流局连庄。"}
            };
            string[][] common={
                new[]{"友谊局与游戏币","友谊局 1 底为 2 分，不动余额和战绩。计币局每人另付半个底注入场费，流局也收。每人净输赢最多 40 底，超额按比例分摊，余数按小数部分从大到小分配。"},
                new[]{"同桌与离开","同桌聊天会发给房内玩家。只有开局时主动亮出的牌和公开区域对别人可见，结算时亮出四家手牌。中途有人断开或离开，未完成的牌局作废，不扣币。"}
            };
            return (red?hunan:changsha).Concat(play).Concat(common).ToArray();
        }
    }

    partial class Desk
    {
        const int MahjongPicker=-2;
        bool mahjongGuideRed;
        static void MahjongFan(Canvas parent,bool red,double x,double y,double scale)
        {
            var box=A(parent,C(110,72),x,y);
            box.IsHitTestVisible=false;box.RenderTransform=new ScaleTransform(scale,scale);
            var faces=red?new[]{13,18,27}:new[]{1,13,25};
            for(int j=0;j<3;j++){
                var tile=A(box,MahjongArt.Tile(faces[j],42,false,red&&j==2),j*30+4,j==1?2:9);
                tile.RenderTransformOrigin=new Point(.5,.81);
                tile.RenderTransform=new RotateTransform((j-1)*14);
            }
        }
        void MahjongEntry(Canvas c)
        {
            var banner=C(400,61);
            var field=Box(banner,0,0,400,61,Ink,16);field.Background=Art.Fade("#124C43","#247F67",8);
            A(banner,new Artwork(400,61,400,61,d=>{
                d.PushClip(new RectangleGeometry(new Rect(0,0,400,61),16,16));
                Art.Dot(d,309,13,68,68,"#0EFFFFFF","#26FFEDBA",1);
                Art.Dot(d,309,13,49,49,null,"#22FFE4AC",1);
                Art.Shape(d,"M225 9 Q226 16 231 16 Q226 17 225 23 Q224 17 219 16 Q224 16 225 9Z",Gold);
                d.Pop();
            }),0,0);
            L(banner,"麻将",15,8,18,White,true);
            Chip(banner,66,11,65,"四人桌",Gold,"#6C4217");
            L(banner,"长沙麻将  ·  红中麻将",16,35,12,Sea,true);
            MahjongFan(banner,true,252,3,.79);
            IconButtonDecor(banner,357,15);
            Tile(c,0,118,banner,"麻将",delegate{cardChoice=MahjongPicker;mahjongGuideRed=false;CardShow("");},null,15);
        }
        static void IconButtonDecor(Canvas c,double x,double y)
        {
            Box(c,x,y,31,31,"#25FFFFFF",16);
            I(c,"right",x+6,y+6,19,White);
        }
        void MahjongChoose(Canvas c)
        {
            L(c,"选择麻将模式",2,5,21,Ink,true);
            L(c,"四人桌  ·  邀请同事或和 AI 玩",170,13,12,Sub,true,226).TextAlignment=TextAlignment.Right;
            for(int i=0;i<2;i++){
                int kind=4+i;bool red=i==1;
                var card=C(400,148);string fg=red?"#973D26":"#155B4B";
                var bg=Box(card,0,0,400,148,red?"#FFEBDA":Mint,19);
                bg.Background=red?Art.Fade("#FFF0DF","#FADCBE",25):Art.Fade("#DFF6ED","#B7E5CA",20);
                A(card,new Artwork(400,148,400,148,d=>{
                    d.PushClip(new RectangleGeometry(new Rect(0,0,400,148),19,19));
                    Art.Dot(d,318,71,92,92,"#24FFFFFF","#62FFFFFF",1);
                    Art.Dot(d,318,71,74,74,"#50FFFFFF","#A0FFFFFF",1);
                    d.Pop();
                }),0,0);
                L(card,CardRules.Names[kind],19,12,22,fg,true);
                Chip(card,128,18,67,red?"112 张":"108 张",red?"#FFF9E9":"#F3FFF7",fg);
                L(card,red?"红中百搭，能碰杠不能吃":"小胡 258 将，起手可亮牌",20,51,13,fg,true,214);
                L(card,red?"自摸或抢杠  ·  抓两鸟":"吃碰杠补  ·  一炮多响  ·  扎鸟",20,75,12.5,fg,false,215);
                Box(card,19,105,127,30,fg,10);
                L(card,"选底注与牌友",28,111,12.5,White,true,93,true);
                I(card,"right",122,113,15,White);
                MahjongFan(card,red,249,32,1.24);
                Tile(c,0,46+159*i,card,CardRules.Names[kind],()=>ChooseCards(kind),null,19);
            }
            Box(c,0,365,400,73,White,15,Faint);
            I(c,"info",15,379,18,Green);
            L(c,"刚上手可以先玩友谊局",43,377,14,Ink,true);
            L(c,"不扣游戏币，支持选牌提示和逐步回放。",43,403,12,Sub);
            B(c,296,382,91,37,"看规则",()=>CardShow("rules"),Soft,Green,10,12.5);
        }
        void MahjongGuide(Canvas c)
        {
            bool both=cardChoice==MahjongPicker;
            if(both)Segments(c,new[]{"长沙麻将","红中麻将"},mahjongGuideRed?1:0,i=>{mahjongGuideRed=i==1;CardBuild();},49,336,16);
            bool red=both?mahjongGuideRed:cardChoice==5;
            var list=MahjongRuleList(330,red);
            var reader=new ScrollViewer{Content=list,Width=342,Height=both?266:307,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Template=scrollTemplate};
            A(c,reader,16,both?96:55);
            B(c,16,374,336,41,"知道了",()=>CardShow(""));
        }
        static Canvas MahjongRuleList(double width,bool red)
        {
            var list=C(width,0);double top=0;
            foreach(var p in MahjongRules.Guide(red)){
                L(list,p[0],5,top+1,14,Green,true);
                var line=Paragraph(list,p[1],5,top+25,width-12,13,Ink);
                line.Measure(new Size(width-12,double.PositiveInfinity));
                top+=line.DesiredSize.Height+40;
            }
            list.Height=top;return list;
        }
    }
}
