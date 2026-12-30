using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    internal sealed partial class CardLandlord
    {
        CardMove WildMove(int seat,bool hint)
        {
            int next=(seat+1)%3,prev=(seat+2)%3;
            int danger=seat==owner?Math.Min(Hands[next].Count,Hands[prev].Count):Hands[owner].Count;
            bool allyLed=seat!=owner&&LastSeat>=0&&LastSeat!=owner;
            int partner=seat==owner?0:Hands[3-owner-seat].Count;
            return new WildPlanner(Hands[seat],sky,earth,lead,danger,partner,allyLed,next==owner,hint).Pick();
        }

        // Only the player's cards and public counts enter the planner.
        // Reserve real cards first. Wild deficits are filled in rank order.
        sealed class WildPlanner
        {
            readonly int[] held=new int[15],take=new int[15],left=new int[15],picked=new int[15],goal=new int[15];
            readonly List<int> hand;
            readonly int a,b,danger,partner,total;
            readonly Play target;
            readonly bool ally,ownerNext,hint,leading;
            Play best;
            int cost=Int32.MaxValue;
            internal WildPlanner(List<int> own,int sky,int earth,Play lead,int danger,int partner,bool ally,bool ownerNext,bool hint)
            {
                hand=own;a=sky;b=earth;target=lead;leading=lead.Type==Kind.None;
                this.danger=danger;this.partner=partner;this.ally=ally;this.ownerNext=ownerNext;this.hint=hint;
                foreach(int c in own)held[Value(c)]++;
                total=held[a]+(b<0?0:held[b]);
            }
            int[] ChosenCards(int[] counts)
            {
                var cards=new List<int>();
                foreach(int c in hand){int v=Value(c);if(counts[v]>0){cards.Add(c);counts[v]--;}}
                return cards.ToArray();
            }
            static CardMove Move(int[] ids,Play play){return new CardMove("play",0,ids){Declaration=play.Code};}
            internal CardMove Pick()
            {
                var all=hand.ToArray();
                var finish=Resolved(all,a,b).Where(x=>x.Form.Beats(target)).ToList();
                if(finish.Count>0)return Move(all,(hint?finish.First():finish.Last()).Form);
                if(!hint&&ally&&(!ownerNext||target.Size>2||target.High>=10||partner<=2&&danger>2))return new CardMove("pass");
                for(int n=1;n<hand.Count;n++){
                    if(!leading&&(n!=target.Size||target.Bomb))continue;
                    foreach(var shape in shapes[n]){
                        if(!shape.Power.Beats(target))continue;
                        Build(shape);
                    }
                }
                if(held[13]>0&&held[14]>0){
                    Array.Clear(take,0,15);take[13]=take[14]=1;Score(new Play(Kind.Rocket,14,2));
                }
                for(int v=0;v<13;v++){
                    if(IsWild(v,a,b)||held[v]==0)continue;
                    for(int n=4;n<=Math.Min(b<0?4:12,held[v]+total);n++){
                        int natural=Math.Min(n,held[v]);
                        Array.Clear(take,0,15);take[v]=natural;UseWild(n-natural);
                        Score(new Play(Kind.Bomb,v,n,natural==n?2:1));
                    }
                }
                for(int na=0;na<=held[a];na++)for(int nb=0;nb<=(b<0?0:held[b]);nb++){
                    if(na+nb<4)continue;
                    Array.Clear(take,0,15);take[a]=na;if(b>=0)take[b]=nb;
                    bool same=na==0||nb==0;
                    Score(new Play(Kind.Bomb,same?(na==0?b:a):0,na+nb,same?4:3));
                }
                if(cost==Int32.MaxValue){
                    if(!leading)return new CardMove("pass");
                    int card=hand[hand.Count-1];return Move(new[]{card},new Play(Kind.Single,Value(card),1));
                }
                return Move(ChosenCards(picked),best);
            }
            void UseWild(int n)
            {
                int count=Math.Min(n,held[a]-take[a]);take[a]+=count;
                if(n>count&&b>=0)take[b]+=n-count;
            }
            void Build(Shape s)
            {
                Array.Clear(take,0,15);
                int missing=0,regular=0;
                for(int v=s.Lo;v<=s.Power.High;v++){
                    if(v>=13&&held[v]==0)return;
                    int used=take[v]=Math.Min(s.Copies,held[v]);
                    if(!IsWild(v,a,b)&&v<=12)regular+=used;
                    missing+=s.Copies-used;
                }
                int pool=total-take[a]-(b<0?0:take[b]);
                if(missing>pool)return;
                pool-=missing;
                for(int wi=0;wi<s.Wings;wi++){
                    int rank=-1,low=Int32.MaxValue;
                    for(int r=0;r<15;r++){
                        if(IsWild(r,a,b)||s.Body(r)||take[r]>0&&s.Width==2||r>=13&&s.Width==2)continue;
                        int stock=held[r]-take[r];
                        if(stock<=0||stock+pool<s.Width)continue;
                        int price=(stock<s.Width?65:0)+(stock>s.Width?(stock-s.Width)*10:0)+r;
                        if(r>=13)price+=held[13]+held[14]==2?150:25;
                        if(held[r]==4)price+=70;
                        if(price<low){low=price;rank=r;}
                    }
                    if(rank<0){
                        if(pool<s.Width)return;
                        missing+=s.Width;pool-=s.Width;continue;
                    }
                    int have=Math.Min(s.Width,held[rank]-take[rank]);
                    take[rank]+=have;missing+=s.Width-have;pool-=s.Width-have;
                    if(rank<13)regular+=have;
                }
                UseWild(missing);
                int count=take[a]+(b<0?0:take[b]);
                if(regular==0){
                    if(s.Power.Size==count&&count>=4)return;
                    var natural=Identify(take,s.Power.Size);
                    if(natural.Code!=s.Power.Code)return;
                }else if(!FillShape(s,take,goal,count,a,b))return;
                Score(s.Power);
            }
            void Score(Play play)
            {
                if(!play.Beats(target))return;
                if(!hint&&ally&&(play.Bomb||play.High<8)&&danger>2)return;
                int penalty=0;
                for(int v=0;v<15;v++){
                    left[v]=held[v]-take[v];
                    if(left[v]>0&&take[v]>0&&!IsWild(v,a,b))penalty+=held[v]==4?115:held[v]==3?21:9;
                }
                if(held[13]+held[14]==2&&take[13]+take[14]==1)penalty+=125;
                int used=take[a]+(b<0?0:take[b]);
                int turns=Planner.RemainingTurns(left);
                int score=turns*76+penalty+play.High*3-play.Size*4+used*16;
                if(play.Bomb){
                    if(!hint&&!leading&&!target.Bomb&&danger>4&&turns>2&&hand.Count>9)return;
                    score+=(turns<=1?35:220)+play.Size*10+play.Grade*5+(play.Type==Kind.Rocket?80:0);
                    if(!leading&&!target.Bomb&&hint)score+=600;
                }
                if(leading){
                    if(danger<=2&&play.Size==danger)score+=325-play.High*12;
                    if(!ownerNext&&partner>0&&partner<=2&&play.Size==partner)score-=365-play.High*16;
                }else if(!play.Bomb&&(danger<=2||ownerNext&&target.Size<=2))score-=play.High*15;
                if(score<cost){cost=score;best=play;Array.Copy(take,picked,15);}
            }
        }
    }
}
