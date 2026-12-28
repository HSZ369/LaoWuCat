using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    // One deck, dealer stands on soft 17. A player can split once. A split
    // ace receives just one more card. Only an unsplit natural pays 3:2.
    internal sealed class CardBlackjack:CardGame
    {
        readonly List<int>[] second;
        readonly long[] firstBet;
        readonly List<int> dealer=new List<int>();
        static readonly int[] levels={1,2,5,10};
        int playersDone;
        bool extra;
        internal CardBlackjack(int unit,long[] risk,int button,int seed):base(unit,risk,button,seed,false)
        {
            if((unit&1)!=0||Risk.Any(x=>x<unit||x>40L*unit))throw new ArgumentException("带入数额有误");
            second=Enumerable.Range(0,N).Select(i=>new List<int>()).ToArray();
            firstBet=new long[N];
            Stage="下注";Turn=Button;Say("先选下注额，再发两张牌");
        }
        internal static int Value(int card){return Rank(card)==14?1:Math.Min(10,Rank(card));}
        internal static bool Soft(IList<int> hand){return hand.Any(x=>Value(x)==1)&&hand.Sum(c=>Value(c))<=11;}
        internal static int Points(IList<int> hand){return hand.Sum(c=>Value(c))+(Soft(hand)?10:0);}
        static bool Natural(IList<int> hand){return hand.Count==2&&Points(hand)==21;}
        static string Score(IList<int> hand)
        {
            int p=Points(hand);
            return p>21?"爆牌":(Soft(hand)?"软":"")+p;
        }
        internal static long Pay(int p,int d,bool natural,bool dn,long bet)
        {
            if(p>21)return -bet;
            if(dn)return natural?0:-bet;
            if(natural)return bet*3/2;
            return d>21||p>d?bet:p==d?0:-bet;
        }
        List<int> Active(int seat){return extra?second[seat]:Hands[seat];}
        long CurrentBet(int seat){return extra?Bets[seat]-firstBet[seat]:firstBet[seat];}
        bool CanDouble(int i){return Active(i).Count==2&&Risk[i]-Bets[i]>=CurrentBet(i);}
        bool CanSplit(int i){return !extra&&second[i].Count==0&&CanDouble(i)&&Rank(Hands[i][0])==Rank(Hands[i][1]);}
        void Deal()
        {
            for(int j=0;j<2;j++){
                for(int i=0;i<N;i++)Hands[(Button+i)%N].Add(Draw());
                dealer.Add(Draw());
            }
            Board=new[]{dealer[0]};Stage="要牌";Turn=Button;playersDone=0;
            for(int i=0;i<N;i++)Labels[i]=Natural(Hands[i])?"天生 21 点":Score(Hands[i])+" 点";
            Say("庄家明牌 "+Face(dealer[0])+" · 17 点停牌");
            if(Natural(dealer))Settle();else Advance();
        }
        // Finish the current hand if requested. Skip naturals and forced stands.
        void Advance(bool done=false)
        {
            while(playersDone<N){
                var h=Active(Turn);
                if(!done&&Points(h)<21)return;
                done=false;
                if(!extra&&second[Turn].Count>0)extra=true;
                else {Turn=(Turn+1)%N;playersDone++;extra=false;}
            }
            Settle();
        }
        void Settle()
        {
            bool liveHand=Enumerable.Range(0,N).Any(i=>Points(Hands[i])<=21&&(!Natural(Hands[i])||second[i].Count>0)
                ||second[i].Count>0&&Points(second[i])<=21);
            if(liveHand)while(Points(dealer)<17)dealer.Add(Draw());
            Board=dealer.ToArray();
            int d=Points(dealer);bool dn=Natural(dealer);
            for(int i=0;i<N;i++){
                bool split=second[i].Count>0;
                Delta[i]=Pay(Points(Hands[i]),d,!split&&Natural(Hands[i]),dn,firstBet[i]);
                if(split)Delta[i]+=Pay(Points(second[i]),d,false,dn,Bets[i]-firstBet[i]);
                Labels[i]=split?Score(Hands[i])+" / "+Score(second[i]):Natural(Hands[i])?"天生 21 点":Score(Hands[i])+(Points(Hands[i])<=21?" 点":"");
            }
            Stage="结算";Finish("庄家"+(dn?"天生 21 点":d>21?"爆牌":d+" 点")+" · "+(liveHand?"逐手结算":"无需补牌"));
        }
        internal override bool Apply(int seat,CardMove m)
        {
            if(Over||Turn!=seat||m==null||m.Amount!=0||(m.Cards!=null&&m.Cards.Length!=0))return false;
            string who=(seat+1)+"号";
            if(Stage=="下注"){
                int mult=levels.FirstOrDefault(x=>m.Id=="bet"+x);
                if(mult==0||mult*Unit>Risk[seat])return false;
                Bets[seat]=firstBet[seat]=mult*Unit;Labels[seat]="已下注";LastSeat=seat;
                Say(who+"下注 "+Bets[seat]);Turn=(seat+1)%N;
                if(++playersDone==N)Deal();
                return true;
            }
            var h=Active(seat);bool end=false;string action;
            if(m.Id=="split"&&CanSplit(seat)){
                bool aces=Value(h[0])==1;
                second[seat].Add(h[1]);h.RemoveAt(1);h.Add(Draw());second[seat].Add(Draw());
                Bets[seat]+=firstBet[seat];action=aces?"分 A · 各补一张":"分牌";
                if(aces){extra=true;end=true;}
            }else if(m.Id=="double"&&CanDouble(seat)){
                long more=CurrentBet(seat);Bets[seat]+=more;if(!extra)firstBet[seat]+=more;
                h.Add(Draw());action="加倍";end=true;
            }else if(m.Id=="stand"){action="停牌";end=true;}
            else if(m.Id=="hit"){h.Add(Draw());action="要牌";}
            else return false;
            LastSeat=seat;
            Labels[seat]=Score(Hands[seat])+(second[seat].Count>0?" / "+Score(second[seat]):"");
            Say(who+action+" · "+Labels[seat]);Advance(end);return true;
        }
        internal override CardMove Bot(int i)
        {
            if(Over||Turn!=i)return null;
            if(Stage=="下注")return new CardMove(Risk[i]>=Unit*2&&Rng.Next(3)==0?"bet2":"bet1");
            var h=Active(i);int p=Points(h),up=Value(dealer[0]);if(up==1)up=11;
            int pair=Value(h[0]);
            if(CanSplit(i)&&(pair==1||pair==8||((pair==2||pair==3||pair==7)&&up<=7)||
                (pair==6&&up<=6)||(pair==9&&up<=9&&up!=7)))return new CardMove("split");
            bool soft=Soft(h);
            if(CanDouble(i)&&(soft?(p>=15&&p<=18&&up>=4&&up<=6):(p==11&&up<11||p==10&&up<10||p==9&&up>=3&&up<=6)))return new CardMove("double");
            bool hit=soft?p<18||p==18&&up>8:p<=11||p==12&&up<4||p<17&&up>=7;
            return new CardMove(hit?"hit":"stand");
        }
        protected override void Fill(CardView v,int seat)
        {
            v.Pot=Bets.Sum();v.Extra=second[seat].ToArray();
            if(dealer.Count==0)v.Detail="天生 21 点赔 3 比 2 · 可分一次";
            else v.Detail=Over?"庄家 "+Score(dealer)+" · "+Labels[seat]:
                second[seat].Count==0?"我的手牌 "+Score(Hands[seat])+" · 下注 "+Bets[seat]:
                "左 "+Score(Hands[seat])+"（"+firstBet[seat]+"）   右 "+Score(second[seat])+"（"+(Bets[seat]-firstBet[seat])+"）";
            v.Second=extra&&Turn==seat;
            for(int i=0;i<N;i++){
                v.Seats[i].Count+=second[i].Count;
                if(Over&&i!=seat)v.Seats[i].Cards=Hands[i].Concat(second[i]).ToArray();
                v.Seats[i].Role=second[i].Count>0?"分牌":i==Button?"首位":"玩家";
            }
            if(Over||Turn!=seat)return;
            if(Stage=="下注"){
                foreach(int x in levels)if(x*Unit<=Risk[seat])v.Actions.Add(new CardOption("bet"+x,"下 "+x*Unit));
            }else{
                v.Actions.Add(new CardOption("hit","要牌"));v.Actions.Add(new CardOption("stand","停牌"));
                if(CanDouble(seat))v.Actions.Add(new CardOption("double","加倍"));
                if(CanSplit(seat))v.Actions.Add(new CardOption("split","分牌"));
            }
        }
    }
}
