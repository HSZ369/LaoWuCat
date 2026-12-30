using System;
using System.Linq;
using System.Collections.Generic;

namespace LaoWuCat
{
    // A decision uses the up-card and the player's own two hands. Only the
    // dealer's natural has been ruled out by the time a player can act.
    internal sealed class BlackjackPolicy
    {
        readonly int[] stock={0,4,4,4,4,4,4,4,4,4,16};
        readonly double[] dealer=new double[23],draw=new double[11];
        readonly double[,] continuation=new double[2,22];
        readonly bool[,] known=new bool[2,22];

        static int Score(int low,bool ace){return ace&&low<=11?low+10:low;}
        BlackjackPolicy(IEnumerable<int> visible,int up)
        {
            foreach(int card in visible)stock[CardBlackjack.Value(card)]--;
            stock[up]--;
            int count=stock.Sum(),blocked=up==1?10:up==10?1:0,valid=count-stock[blocked];
            for(int v=1;v<=10;v++)if(stock[v]>0){
                double hole=v==blocked?0:stock[v]/(double)valid;
                // Marginal probability of the next draw after the dealer peek.
                draw[v]=(stock[v]-hole)/(count-1);
                if(hole==0)continue;
                stock[v]--;
                Dealer(up+v,up==1||v==1,count-1,hole);
                stock[v]++;
            }
        }
        // Exact dealer distribution, without replacement. Nobody's actual
        // face-down cards or future draw sequence are inputs to this search.
        void Dealer(int low,bool ace,int left,double p)
        {
            int total=Score(low,ace);
            if(total>=17){dealer[Math.Min(total,22)]+=p;return;}
            for(int v=1;v<=10;v++)if(stock[v]>0){
                double next=p*stock[v]/left;
                stock[v]--;Dealer(low+v,ace||v==1,left-1,next);stock[v]++;
            }
        }
        double Stand(int points)
        {
            if(points>21)return -1;
            double gain=dealer[22];
            for(int d=17;d<=21;d++)gain+=dealer[d]*Math.Sign(points-d);
            return gain;
        }
        // For hypothetical subsequent hits, use the current conditional draw
        // distribution. Recompute it from the actual hand at every real turn.
        double Next(int low,bool ace,bool stop)
        {
            double gain=0;
            for(int v=1;v<=10;v++)if(draw[v]>0){
                int n=low+v;bool soft=ace||v==1;
                gain+=draw[v]*(stop?Stand(Score(n,soft)):Continue(n,soft));
            }
            return gain;
        }
        double Continue(int low,bool ace)
        {
            int points=Score(low,ace);
            if(points>=21)return Stand(points);
            int a=ace?1:0;
            if(!known[a,low]){
                continuation[a,low]=Math.Max(Stand(points),Next(low,ace,false));
                known[a,low]=true;
            }
            return continuation[a,low];
        }
        double Split(int pair,bool canDouble)
        {
            double gain=0;
            for(int v=1;v<=10;v++)if(draw[v]>0){
                int low=pair+v;bool ace=pair==1||v==1;
                double best=pair==1?Stand(Score(low,true)):Continue(low,ace);
                if(pair!=1&&canDouble&&Score(low,ace)<21)best=Math.Max(best,2*Next(low,ace,true));
                gain+=draw[v]*best;
            }
            return gain;
        }
        internal static CardMove Choose(IList<int> hand,IList<int> other,int upCard,bool canDouble,bool canSplit,long spareBets)
        {
            var p=new BlackjackPolicy(hand.Concat(other),CardBlackjack.Value(upCard));
            int low=hand.Sum(c=>CardBlackjack.Value(c));
            bool ace=hand.Any(c=>CardBlackjack.Value(c)==1);
            string id="stand";double value=p.Stand(Score(low,ace));
            double hit=p.Next(low,ace,false);
            if(hit>value){id="hit";value=hit;}
            if(canDouble){
                double twice=2*p.Next(low,ace,true);
                if(twice>value){id="double";value=twice;}
            }
            if(canSplit){
                int pair=CardBlackjack.Value(hand[0]);
                double split=p.Split(pair,spareBets>=2)+p.Split(pair,spareBets>=3);
                if(split>value)id="split";
            }
            return new CardMove(id);
        }
    }
}
