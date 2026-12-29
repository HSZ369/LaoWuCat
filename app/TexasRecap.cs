using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        bool texasTableView;
        int texasPage;

        // Reconstruct each public pot from the final bets, not the amounts
        // players won overall. A side-pot winner can still lose on the hand.
        internal sealed class PotReview
        {
            internal TexasShowdown[] Hands;
            internal long[][] Pots;
            internal long[] Caps;
            internal bool Show;
            internal int[] Players;
            internal string Name(int page){return Pots.Length==1?"底池":page==0?"主池":"边池 "+page;}
            internal int[] Winners(int page){return Players.Where(i=>Pots[page][i]>0).ToArray();}
            internal int[] Eligible(int page,CardView v){return Players.Where(i=>!v.Seats[i].Folded&&v.Seats[i].Bet>=Caps[page]).ToArray();}
            internal static PotReview Read(CardView v)
            {
                if(v==null||!v.Over)return null;
                var r=new PotReview();
                var seats=v.Seats;
                r.Players=Enumerable.Range(0,seats.Length).ToArray();
                var live=r.Players.Where(i=>!seats[i].Folded).ToArray();
                r.Hands=seats.Select(a=>a.Folded?null:TexasShowdown.Best(a.Cards,v.Board)).ToArray();
                if(live.Length==1){
                    r.Caps=new long[]{0};
                    var share=new long[seats.Length];share[live[0]]=v.Pot;
                    r.Pots=new[]{share};return r;
                }
                if(live.Length<2||v.Board.Length!=5||live.Any(i=>r.Hands[i]==null))return null;
                int dealer=Array.FindIndex(seats,x=>x.Role!=null&&x.Role.StartsWith("庄",StringComparison.Ordinal));
                if(dealer<0)return null;
                r.Caps=live.Select(i=>seats[i].Bet).Where(b=>b>0).Distinct().OrderBy(b=>b).ToArray();
                if(r.Caps.Length==0)return null;
                r.Pots=CardTexas.Divide(seats.Select(x=>x.Bet).ToArray(),seats.Select(x=>x.Folded).ToArray(),
                    r.Hands.Select(h=>h==null?0:(int)h.Value).ToArray(),dealer).ToArray();
                if(r.Pots.Length!=r.Caps.Length||r.Players.Any(i=>r.Pots.Sum(x=>x[i])!=seats[i].Bet+seats[i].Delta))return null;
                r.Show=true;return r;
            }
        }
        void TexasRow(Canvas c,PotReview r,int seat,int y,bool top,string role,int pivot)
        {
            var t=table;var s0=t.View.Seats[seat];var p=t.People[seat];
            var best=r.Show?r.Hands[seat]:null;
            string ink=top?"#773E0D":Ink;
            Box(c,0,y,400,88,top?"#FFF0CF":"#E2F3EB",14,top?"#F3CC81":"#BDDFCF");
            string name=seat==t.Me?role=="我的牌"?"":"我":p.Name;
            L(c,role+"  ·  "+(seat+1)+" 号 "+name,11,y+9,11.8,ink,true,155);
            L(c,best!=null?best.Title:s0.Folded?"已弃牌":r.Show?"未摊牌":"无需摊牌",10,y+30,16,ink,true,161);
            string tag=best!=null?"最佳五张":s0.Folded?"未参与比牌":"其余玩家弃牌";
            if(r.Show&&best!=null&&seat==t.Me&&s0.Bet<r.Caps[texasPage])tag="未参与本池";
            L(c,tag,11,y+58,11.3,ink,true,149);
            if(best==null){
                var shown=seat==t.Me&&s0.Cards.Length==2?s0.Cards:new[]{-1,-1};
                ReadableCards(c,shown,280,y+11,194,46,2,6);
                return;
            }
            for(int j=0;j<5;j++){
                var a=best.Five[j];bool hole=s0.Cards.Contains(a);
                int x=168+j*45;
                var card=PlayingCard(c,a,x,y+11,41,hole);
                card.ToolTip=CardName(a)+(hole?" · 底牌":" · 公共牌");
                if(hole)Box(c,x+8,y+72,25,4,"#C0801E",2);
                if(j==pivot){
                    Box(c,x-1,y+9,43,61,"#00FFFFFF",7,"#C44B28").BorderThickness=new Thickness(2);
                    Box(c,x+17,y+5,9,9,"#C44B28",5);
                }
            }
        }
        string TexasReason(PotReview r,int first,int other,int[] eligible)
        {
            int me=table.Me;
            if(!r.Show)return first==me?"其余玩家全部弃牌，你直接赢得底池。":"其余玩家弃牌，"+(first+1)+" 号直接获胜，无需比较牌型。";
            if(table.View.Seats[me].Folded)return "你已弃牌，不能分池。上方为本池获胜牌型。";
            if(!eligible.Contains(me))return "你全下后的额外下注另成边池，你不参与这一池。";
            if(eligible.Length==1)return "其余参与者弃牌，剩余一人赢得此池。";
            return TexasShowdown.Compare(r.Hands[first==me?other:first],r.Hands[me]);
        }
        void TexasRecap(Canvas c)
        {
            var t=table;var v=t.View;int me=t.Me;
            var r=PotReview.Read(v);
            if(r==null){
                CardCenter(c);CardMyHand(c);return;
            }
            int page=texasPage=Math.Max(0,Math.Min(texasPage,r.Pots.Length-1));
            var winners=r.Winners(page);
            if(winners.Length==0){CardCenter(c);CardMyHand(c);return;}
            var eligible=r.Eligible(page,v);
            int first=winners.FirstOrDefault(i=>i!=me);
            if(!winners.Any(i=>i!=me))first=winners[0];
            int other=me;
            if(first==me){
                other=r.Players.Where(i=>i!=me).OrderByDescending(i=>eligible.Contains(i)).ThenByDescending(i=>r.Hands[i]==null?-1:r.Hands[i].Value).First();
            }
            int pivot=-1;
            if(r.Show&&eligible.Contains(first)&&eligible.Contains(other)){
                var a=r.Hands[first];var b=r.Hands[other];
                if(a.Name==b.Name&&a.Value!=b.Value)
                    for(int j=0;j<5;j++)if(CardGame.Rank(a.Five[j])!=CardGame.Rank(b.Five[j])){pivot=j;break;}
            }
            Box(c,0,35,400,58,Ink,14);
            L(c,"公共牌",12,42,13,White,true);
            L(c,r.Show?(pivot>=0?"金线标底牌  ·  红框比大小":"金线标记底牌"):"未公开的牌保留暗面",12,65,11,Sea,true,171);
            for(int j=0;j<5;j++){
                int x=193+j*41;
                if(j<v.Board.Length)PlayingCard(c,v.Board[j],x,41,33);
                else Box(c,x,41,33,45,"#30FFFFFF",6,"#88D0E9DC");
            }
            TexasRow(c,r,first,99,true,winners.Length>1?"平分":r.Name(page)+"赢家",pivot);
            TexasRow(c,r,other,192,false,other==me?"我的牌":eligible.Contains(other)?"对手":"其他玩家",pivot);
            string explain=TexasReason(r,first,other,eligible);
            Box(c,0,285,400,54,White,12,Faint);
            L(c,explain,5,290,explain.Length>26?11.7:13,Ink,true,390,true);
            string names=String.Join("、",winners.Select(n=>(n+1).ToString()));
            L(c,names+" 号"+(winners.Length>1?"平分":"赢得")+r.Name(page)+" "+F(r.Pots[page].Sum())+
                (t.Unit==0?" 分   ·   友谊局":" 币   ·   入场费 "+F(t.Fee)+" 币"),4,313,11.7,Green,true,392,true);
            string mine=CardResult(v.Seats[me],t.Unit);
            L(c,"本局净额  "+mine,3,352,13,v.Seats[me].Delta<t.Fee?Alert:Green,true,230);
            B(c,233,345,167,42,r.Pots.Length>1?"分池明细  ·  "+r.Pots.Length+" 池  ›":"底池明细   ›",()=>CardShow("pots"),r.Pots.Length>1?Gold:Mint,Ink,12,13);
        }
        void TexasPots(Canvas c)
        {
            var t=table;
            if(t==null||t.Kind!=2||t.View==null)return;
            var v=t.View;var r=PotReview.Read(v);if(r==null)return;
            L(c,"无人跟注的部分退回。每一池只在有资格的玩家中比较。",16,53,11.6,Sub,true,337);
            var sc=A(c,new ScrollViewer{Width=342,Height=281,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Template=scrollTemplate},14,79);
            var list=C(329,281);sc.Content=list;
            int y=0;
            for(int k=0;k<r.Pots.Length;k++){
                var winners=r.Winners(k);int page=k;
                int height=72+23*winners.Length;
                Box(list,0,y,328,height,White,13,Faint);
                L(list,r.Name(k)+"   "+F(r.Pots[k].Sum())+StakeSuffix(t.Unit),12,y+10,14,Ink,true,193);
                B(list,204,y+6,114,31,"查看"+r.Name(k)+"牌面",delegate{texasPage=page;texasTableView=false;CardShow("");},Mint,Green,10,12);
                L(list,"可分池座位    "+String.Join("、",r.Eligible(k,v).Select(i=>(i+1)+" 号")),12,y+40,11.7,Sub,false,305);
                int row=0;
                foreach(int i in winners){
                    int top=y+63+23*row++;
                    L(list,(i+1)+" 号 "+t.People[i].Name+"  ·  "+(r.Show?r.Hands[i].Title:"无需摊牌"),12,top,12,Ink,true,210);
                    L(list,"+"+F(r.Pots[k][i]),221,top,12.2,Green,true,94).TextAlignment=TextAlignment.Right;
                }
                y+=height+7;
            }
            Paragraph(list,"平分有余数时，从庄家之后依次分配。上方列的是各池分得金额，净额还需减去投入及入场费。",8,y+5,316,12,Sub);
            list.Height=Math.Max(281,y+65);
            B(c,16,374,336,41,"返回解析",()=>CardShow(""));
        }
    }
}
