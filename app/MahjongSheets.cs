using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        Canvas MahjongModal(Canvas win,string title,double width,double height)
        {
            var veil=Box(win,0,0,MahjongWidth,MahjongHeight,"#9D0B302D",23);
            var c=A(win,C(width,height),Math.Round((MahjongWidth-width)*.5),Math.Round((MahjongHeight-height)*.5));
            Box(c,0,0,width,height,Paper,20).Effect=Shadow(20,3,.21);
            L(c,title,21,14,18,Ink,true,width-84);
            Action close=()=>{if(cardSheet=="mj-break")ResumeMahjong();else CardShow("");};
            IconButton(c,width-49,9,35,"close","返回牌桌",close,Soft);
            veil.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){e.Handled=true;close();};
            return c;
        }
        void MahjongOverlay(Canvas win)
        {
            if(!cardSheet.StartsWith("mj-",StringComparison.Ordinal)&&cardSheet!="rules"){CardOverlay(win);return;}
            if(cardSheet=="mj-bill"){MahjongBill(MahjongModal(win,"计分明细",730,533));return;}
            if(cardSheet=="mj-seat"){
                if(mjSeat>=0&&mjSeat<4)MahjongInspect(MahjongModal(win,MjWho(mjSeat)+"   "+SeatName(table.People[mjSeat]),836,586),mjSeat);
                return;
            }
            if(cardSheet=="rules"){
                var rules=MahjongModal(win,CardRules.Names[cardChoice]+" · 本桌规则",664,574);
                var list=MahjongRuleList(600,cardChoice==5);
                var sv=A(rules,new ScrollViewer{Width=619,Height=447,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Template=scrollTemplate,Content=list},21,56);
                sv.Focusable=true;
                L(rules,table.Paused?"单人局已暂停，关闭后继续":table.Playing?"联机牌局仍在计时":"本局已结算",24,525,13,Sub,true,370);
                B(rules,430,515,211,42,"知道了",()=>CardShow(""),Ink,White,12,14);
                return;
            }
            if(cardSheet=="mj-waits"){
                int total=MahjongListening(MjView,MjChosen>=0?MjChosen:MjView.Mahjong.Advice).Length;
                MahjongAllWaits(MahjongModal(win,"听牌详情",670,Math.Min(486,192+Math.Max(1,(total+2)/3)*80)));return;
            }
            if(cardSheet=="mj-log"){
                var log=MahjongModal(win,"本局记录",540,504);
                int i=0;
                foreach(string note in MjView.History.Reverse()){
                    Box(log,21,57+i*37,497,33,i==0?Mint:i%2==0?Soft:White,8);
                    var s=L(log,(i==0?"刚刚  ":"")+note,33,63+i*37,13.5,Ink,i==0,476);
                    s.IsHitTestVisible=true;s.ToolTip=note;i++;
                }
                L(log,"显示最近十条公开动作",23,452,13,Sub,false);
                B(log,306,440,210,43,"知道了",()=>CardShow(""));return;
            }
            if(cardSheet=="mj-pick"){
                var pick=MahjongModal(win,mjFamily=="chi"?"选择吃牌组合":mjFamily=="kong"?"选择开杠":"选择补张",368,432);
                MahjongPicks(pick);B(pick,18,372,332,41,"暂不选择",()=>CardShow(""),Soft,Green);return;
            }
            if(cardSheet=="mj-skip"){
                var ask=MahjongModal(win,"这一步可以胡牌",451,212);
                Paragraph(ask,"你可以胡牌。选择放弃后，可能要等下一次摸牌才能再胡同样的牌。",24,58,396,14,Ink);
                B(ask,23,147,187,43,"放弃这张",delegate{
                    int f=MjChosen;
                    CardShow("");
                    MahjongSend(f<0?new CardMove("pass"):new CardMove("discard",f));
                },Peach,Alert);
                B(ask,222,147,205,43,"返回看牌",()=>CardShow(""));return;
            }
            if(cardSheet=="mj-break"){
                var pause=MahjongModal(win,"单人牌局已暂停",390,283);
                ArtCat(pause,195,103,95);
                L(pause,"暂停期间手牌和倒计时保持不变。",15,166,14,Sub,true,360,true);
                B(pause,23,214,344,46,"继续游戏",ResumeMahjong,Ink,White,13,15);
            }
        }
        void MahjongInspect(Canvas c,int seat)
        {
            var v=MjView;var m=v.Mahjong;var a=v.Seats[seat];
            bool closed=seat!=table.Me&&!v.Over;
            string status=v.Over?a.Label:closed?"手牌未公开":a.Count+" 张手牌";
            L(c,status+(m.Locked[seat]?" · 已锁手":""),407,16,14,Green,true,358).TextAlignment=TextAlignment.Right;
            Box(c,18,54,800,120,Jade,14);
            if(!closed){
                MahjongFinalHand(c,v,seat,37,64,760,56,true);
            }else{
                MjBacks(c,a.Count,34,77,181,25);
                L(c,"暗手 "+a.Count+" 张",35,121,13.5,Ice,true,175);
                double x=231;
                foreach(var meld in m.Melds[seat]){
                    double size=meld.Tiles.Length==4?31:39;
                    int i=0;
                    foreach(int f in meld.Tiles)MjTile(c,f,x+i++*size,73,size);
                    string label=MjMeldName(meld.Kind)+(meld.Concealed?"":meld.From>=0?" · 来自 "+(meld.From+1)+" 号":"");
                    L(c,label,x,132,12.8,Ice,true,size*meld.Tiles.Length,true);
                    x+=142;
                }
                if(m.Melds[seat].Length==0)L(c,"还没有公开的吃、碰或杠",284,100,15,Ice,true,447,true);
            }
            bool opening=m.Reveal[seat].Length>0;
            if(opening){
                Box(c,18,183,800,86,"#FFF0D2",13);
                L(c,"起手亮牌",33,193,15,Amber,true);
                var note=L(c,m.Openings[seat],33,218,12.5,Amber,true,183);
                note.IsHitTestVisible=true;note.ToolTip=note.Text;
                double width=Math.Min(43,563.0/m.Reveal[seat].Length-2);
                for(int j=0;j<m.Reveal[seat].Length;j++)MjTile(c,m.Reveal[seat][j],231+j*(width+2),196,width);
            }
            double top=opening?277:187;
            L(c,"牌河 · "+m.Rivers[seat].Length+" 张",22,top,16,Ink,true);
            L(c,"从左到右按出牌顺序排列，已吃碰的牌归入副露",253,top+1,13,Sub,false,560).TextAlignment=TextAlignment.Right;
            Box(c,18,top+31,800,492-top,Jade,15);
            MahjongRiver(c,seat,26,top+38,784,478-top,52,true);
            L(c,table.Paused?"单人局暂停中":table.Playing?"牌局仍在计时，请留意自己的回合":"金色标记本轮胡牌或最后一张弃牌",22,541,13,Sub,false,474);
            B(c,619,532,200,40,"收起牌面",()=>CardShow(""),Ink,White,12,14);
        }
        void MahjongAllWaits(Canvas c)
        {
            var v=MjView;int f=MjChosen>=0?MjChosen:v.Mahjong.Advice;
            var waits=MahjongListening(v,f);
            L(c,(f>=0?"打出 "+MjWord(f)+" 后  ·  ":"当前  ·  ")+waits.Length+" 种听口，共 "+waits.Sum(w=>w.Left)+" 张未见",23,55,15,Green,true,610);
            var host=A(c,C(635,c.Height-187),20,92);
            var list=Scroll(host,0,c.Height-187,Math.Max(c.Height-187,((waits.Length+2)/3)*80),false,635);
            for(int i=0;i<waits.Length;i++){
                var t=waits[i];
                double x=(i%3)*209,y=(i/3)*80;
                Box(list,x,y,201,73,t.Left==0?"#EAEDE8":"#E2F3E8",13);
                MjTile(list,t.Tile,x+9,y+8,42);
                L(list,MjWord(t.Tile)+"  × "+t.Left,x+61,y+12,15,t.Left==0?Sub:Ink,true,133);
                var line=L(list,t.Hu.Name,x+61,y+40,12,Green,true,132);line.IsHitTestVisible=true;line.ToolTip=t.Hu.Name;
            }
            Paragraph(c,"未见张数是上限。对手手里或暗杠里的牌也可能算在内。不会读取别人的暗牌。",23,c.Height-79,380,13,Sub);
            B(c,454,c.Height-70,193,43,"收起听牌",()=>CardShow(""),Ink,White,12,14);
        }
    }
}
