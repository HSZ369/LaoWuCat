using System;
using System.Linq;
using System.Collections.Generic;

namespace LaoWuCat
{
    internal sealed partial class CardLandlord
    {
        internal bool WouldDouble(CardMove move)
        {
            if(variant==0)return Read(move.Cards).Bomb;
            return Resolved(move.Cards,sky,earth).Any(x=>x.Form.Code==move.Declaration&&x.Form.Bomb);
        }
        CardMove Endgame(int seat,bool hint)
        {
            if(Hands[seat].Count>9)return null;
            int next=(seat+1)%3,prev=(seat+2)%3;
            int enemy=seat==owner?Math.Min(Hands[next].Count,Hands[prev].Count):Hands[owner].Count;
            int max=seat==owner?Math.Max(Hands[next].Count,Hands[prev].Count):Hands[owner].Count;
            bool ally=seat!=owner&&LastSeat>=0&&LastSeat!=owner;
            int partner=seat==owner?0:Hands[3-owner-seat].Count;
            return new FinishSearch(Hands[seat].ToArray(),spent,sky,earth,lead,enemy,max,partner,ally,next==owner,hint).Pick();
        }

        // Exact minimum lead count for each subset of the last nine cards.
        // Opposing cards are an unknown pool inferred from printed cards that
        // have actually been played. Never read hands, the deck or a deal seed.
        sealed class FinishSearch
        {
            readonly int[] hand,rank,possible=new int[15],held=new int[15],goal=new int[15];
            readonly int[] turns;
            readonly bool[] legal,control;
            readonly int a,b,enemy,largest,partner,all,wild;
            readonly bool ally,ownerNext,hint,leading,rocket,bomb;
            readonly Play target;
            struct Option
            {
                public int Mask;
                public Play Form;
                public bool Strong;
            }
            readonly List<Option> choices=new List<Option>();
            int mask;
            internal FinishSearch(int[] hand,int[] spent,int a,int b,Play target,int enemy,int largest,int partner,
                bool ally,bool ownerNext,bool hint)
            {
                this.hand=hand;this.a=a;this.b=b;this.target=target;this.enemy=enemy;this.largest=largest;
                this.partner=partner;this.ally=ally;this.ownerNext=ownerNext;this.hint=hint;
                leading=target.Type==Kind.None;
                all=(1<<hand.Length)-1;
                legal=new bool[all+1];control=new bool[all+1];turns=new int[all+1];
                rank=new int[hand.Length];
                for(int i=0;i<15;i++)possible[i]=(i<13?4:1)-spent[i];
                for(int j=0;j<hand.Length;j++)possible[rank[j]=Value(hand[j])]--;
                wild=(a<0?0:possible[a])+(b<0?0:possible[b]);
                rocket=largest>=2&&possible[13]>0&&possible[14]>0;
                if(largest>=4)for(int i=0;i<13;i++)
                    if(wild>=4||!IsWild(i,a,b)&&possible[i]+wild>=4)bomb=true;
            }
            // True only if no unseen ordinary hand, bomb or rocket can overtake
            // this play. Conservative for long runs and wildcard bombs.
            bool Safe(Play p)
            {
                if(p.Type==Kind.Rocket)return true;
                if(rocket)return false;
                if(p.Bomb)return !bomb||largest<p.Size;
                if(bomb)return false;
                if(largest<p.Size)return true;
                if(p.Type==Kind.Single){
                    for(int i=p.High+1;i<15;i++)if(possible[i]>0)return false;
                    return true;
                }
                if(p.Type==Kind.Pair||p.Type==Kind.Three||p.Type==Kind.ThreeOne||p.Type==Kind.ThreeTwo){
                    int need=p.Type==Kind.Pair?2:3;
                    for(int i=p.High+1;i<13;i++)
                        if((IsWild(i,a,b)?0:possible[i])+wild>=need)return false;
                    return true;
                }
                return p.High>=(p.Type==Kind.FourPairs||p.Type==Kind.FourTwo?12:11);
            }
            void Accept(Play p,int[] unused)
            {
                if(p.Type==Kind.None)return;
                legal[mask]=true;bool strong=Safe(p);
                control[mask]|=strong;
                if(p.Beats(target))choices.Add(new Option{Mask=mask,Form=p,Strong=strong});
            }
            void Search()
            {
                Action<Play,int[]> visitor=Accept;
                for(mask=1;mask<=all;mask++){
                    int n=0;Array.Clear(held,0,15);
                    for(int j=0;j<hand.Length;j++)if((mask&(1<<j))!=0){held[rank[j]]++;n++;}
                    if(a<0)Accept(Identify(held,n),held);
                    else Enumerate(held,n,a,b,goal,visitor);
                    turns[mask]=legal[mask]?1:n;
                    if(legal[mask]||n<=2)continue;
                    // Each partition has one group containing the lowest bit.
                    int anchor=mask&-mask;
                    for(int s=(mask-1)&mask;s>0;s=(s-1)&mask){
                        if((s&anchor)==0||!legal[s])continue;
                        turns[mask]=Math.Min(turns[mask],1+turns[mask^s]);
                        if(turns[mask]==2)break;
                    }
                }
            }
            CardMove Move(Option o)
            {
                int[] ids=new int[o.Form.Size];int n=0;
                for(int j=0;j<hand.Length;j++)if((o.Mask&(1<<j))!=0)ids[n++]=hand[j];
                return new CardMove("play",0,ids){Declaration=a<0?0:o.Form.Code};
            }
            internal CardMove Pick()
            {
                Search();
                Option best=new Option();int score=Int32.MaxValue;
                bool block=!leading&&enemy<=2&&target.Size==enemy;
                bool guard=ownerNext&&partner>2&&target.Size<=2&&target.High<9;
                bool feed=leading&&!ownerNext&&partner>=1&&partner<=2;
                foreach(var o in choices){
                    var p=o.Form;int tail=all^o.Mask;
                    if(tail==0){
                        // Play out immediately. In an ambiguous hint, let the
                        // human see the cheaper declaration first.
                        int finish=-100000+(hint?1:-1)*(p.Bomb?1000+p.Grade*20+p.High:p.High);
                        if(finish<score){best=o;score=finish;}
                        continue;
                    }
                    int moves=turns[tail];bool close=moves==1&&o.Strong;
                    if(!hint&&ally&&!close){
                        if(!ownerNext||!block&&!guard||p.Bomb&&!block||p.High<8&&!block)continue;
                    }
                    if(!hint&&!leading&&p.Bomb&&!target.Bomb&&enemy>4&&moves>=3)continue;
                    int cost=160*moves+p.High*4-p.Size*3;
                    if(close)cost-=1600;
                    if(p.Bomb){
                        cost+=(moves==1?55:205)+p.Size*5+p.Grade*5;
                        if(hint&&!target.Bomb)cost+=400;
                    }
                    if(o.Strong&&moves>1)cost+=55;
                    if(control[tail]&&moves==1)cost-=35;
                    for(int j=0;j<hand.Length;j++)if((o.Mask&(1<<j))!=0){
                        if(IsWild(rank[j],a,b))cost+=20;
                        if(rank[j]>=13&&p.Type!=Kind.Rocket)cost+=12;
                    }
                    if(leading){
                        if(enemy<=2&&p.Size==enemy&&!o.Strong)cost+=470-p.High*23;
                        if(feed&&p.Size==partner&&!p.Bomb)cost-=670-p.High*25;
                    }else if(!p.Bomb&&(block||guard||ownerNext&&enemy<=3&&p.Size<=2)){
                        cost-=p.High*(block?39:21);
                    }
                    // Prefer a high, nearly unanswerable control when its
                    // complement goes out in one play.
                    if(moves==1&&!feed&&!p.Bomb&&p.High>=11)cost-=p.High*8;
                    if(cost<score){best=o;score=cost;}
                }
                return best.Mask==0?new CardMove("pass"):Move(best);
            }
        }
    }
}
