using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Desk
    {
        // Explain only the final public projection, never inspect a room's deck.
        static string BlackjackWhy(int[] cards,int[] dealer,bool split)
        {
            int me=CardBlackjack.Points(cards),d=CardBlackjack.Points(dealer);
            bool natural=!split&&me==21&&cards.Length==2,bank=d==21&&dealer.Length==2;
            if(me>21)return "你 "+me+" 点爆牌";
            if(bank&&natural)return "双方天生 21 点，平局";
            if(bank)return "庄家天生 21 点胜";
            if(natural)return "天生 21 点胜，赔 3 比 2";
            if(d>21)return "庄家爆牌，你 "+me+" 点胜";
            return me==d?"同为 "+me+" 点，平局":"你 "+me+(me>d?" > ":" < ")+"庄 "+d+" 点，"+(me>d?"你赢":"庄赢");
        }
        static string BullHigh(int[] cards)
        {
            var four=cards.GroupBy(CardGame.Rank).FirstOrDefault(g=>g.Count()==4);
            if(four!=null)return "四张"+CardGame.Face(four.First());
            return CardName(cards.OrderByDescending(q=>CardGame.Rank(q)==14?q%4:q+4).First());
        }
        static void CardRuling(CardRoom t,ref int[] board,ref string title,ref string subtitle,ref string caption)
        {
            var v=t.View;var me=v.Seats[t.Me];
            if(t.Kind==0&&v.LastSeat>=0&&v.Trick.Length>0){
                var last=v.Seats[v.LastSeat];
                title=(v.LastSeat+1)+" 号收尾";
                caption=(v.LastSeat+1)+" 号以"+subtitle+"出完手牌，"+last.Role+"方胜  ·  "+v.Detail;
            }else if(t.Kind==1&&board.Length>0&&me.Cards.Length>=2){
                bool split=v.Extra.Length>0;
                var why=BlackjackWhy(me.Cards,board,split);
                caption=split?"左手 "+why+"   ·   右手 "+BlackjackWhy(v.Extra,board,true):why;
            }else if(t.Kind==3&&me.Cards.Length==5){
                int banker=Array.FindIndex(v.Seats,z=>z.Role=="庄家");
                if(banker<0)return;
                int rival=banker==t.Me?Enumerable.Range(0,t.Size).Where(i=>i!=t.Me)
                    .OrderByDescending(i=>v.Seats[i].Delta).First():banker;
                var other=v.Seats[rival];if(other.Cards.Length!=5)return;
                board=other.Cards;title=(rival+1)+" 号"+other.Role;subtitle=other.Label;
                int a=CardBull.Evaluate(me.Cards),b=CardBull.Evaluate(board);
                if(a<0||b<0)return;
                bool win=a>b,tie=a/256==b/256;
                string ours=tie?BullHigh(me.Cards):me.Label,theirs=tie?BullHigh(board):other.Label;
                caption=(tie?"同为"+me.Label+"，":"")+"你 "+ours+(win?" > ":" < ")+theirs+
                    "   ·   "+(win?"胜":"负")+" "+CardBull.Factor(Math.Max(a,b))+" 倍"+(banker==t.Me?"   ·   各家单独结算":"");
            }
        }
        void TexasOpponent(Canvas c,int i,double x,double w,bool turn,bool folded,string bg,string edge,string ink)
        {
            var t=table;var v=t.View;var p=t.People[i];var seat=v.Seats[i];
            var tile=C(w,94);
            bool wins=v.Over&&seat.Delta>0;
            var b=Tile(c,x,36,tile,"查看 "+(i+1)+" 号手牌",()=>{cardPeer=i;CardShow("peer");},wins?"#FFF0C7":bg,12,wins?"#E8BF69":edge);
            b.ToolTip=SeatName(p)+"  ·  "+CardNumbers(seat)+"  ·  "+seat.Label;
            Box(tile,4,4,17,17,turn?"#AD5F1B":folded?"#83948A":Ink,8);
            L(tile,(i+1).ToString(),4,4,11,White,true,17,true);
            L(tile,p.Name,24,4,11.3,ink,true,w-26);
            if(folded)L(tile,"已弃牌",0,32,12,Sub,true,w,true);
            else ReadableCards(tile,seat.Cards.Length==2?seat.Cards:new[]{-1,-1},w/2,23,w-6,25,2,3);
            string role=turn?"行动中":v.Over?HiddenHand(seat,true):seat.Role!=""?seat.Role:p.AI?"AI":"牌友";
            if(v.Over&&!folded)role=seat.Cards.Length==2?seat.Label:"未摊牌";
            if(folded)role=v.Over?"已退出":"不再跟注";
            L(tile,role,1,57,10.7,ink,true,w-2,true);
            string amount=v.Over?CardRules.Signed(seat.Delta-t.Fee):folded?"—":seat.Stack==0?"已全下":seat.Bet>0?"注 "+Short(seat.Bet):"未下注";
            L(tile,amount,1,73,amount.Length>9?10:11.2,v.Over&&seat.Delta<t.Fee?Alert:ink,true,w-2,true);
        }
    }
}
