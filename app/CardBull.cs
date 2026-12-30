using System;
using System.Linq;

namespace LaoWuCat
{
    // The high byte of a score is the category. A is low. Ties use the
    // highest physical card (or the four-of-a-kind rank for a bomb).
    internal sealed class CardBull:CardGame
    {
        readonly bool[] wants,revealed;
        readonly int[] scores;
        int banker=-1,done;
        internal CardBull(int unit,long[] risk,int button,int seed):base(unit,risk,button,seed,false)
        {
            if(Risk.Any(r=>r<12L*unit*(N-1)))throw new ArgumentException("庄家余额不足");
            wants=new bool[N];revealed=new bool[N];scores=new int[N];
            Turn=button;Stage="抢庄";Say("多人抢庄时抽签，都不抢由首位坐庄");
        }
        static int Low(int c){return Rank(c)==14?1:Rank(c);}
        internal static int CountPoint(int c){return Math.Min(Low(c),10);}
        internal static int[] Find(int[] h)
        {
            for(int i=0;i<h.Length-2;i++)for(int j=i+1;j<h.Length-1;j++)for(int k=j+1;k<h.Length;k++)
                if((CountPoint(h[i])+CountPoint(h[j])+CountPoint(h[k]))%10==0)return new[]{h[i],h[j],h[k]};
            return new int[0];
        }
        internal static int Evaluate(int[] h)
        {
            if(h==null||h.Length!=5||h.Distinct().Count()!=5||h.Any(c=>c<0||c>51))return -1;
            int total=h.Sum(c=>CountPoint(c)),high=h.Max(c=>Low(c)*4+c%4),kind=0;
            var bomb=h.GroupBy(Low).FirstOrDefault(g=>g.Count()==4);
            if(total<=10&&h.All(c=>Low(c)<5))kind=13;
            else if(bomb!=null){kind=12;high=bomb.Key;}
            else if(h.All(c=>Low(c)>10))kind=11;
            else if(Find(h).Length!=0)kind=total%10==0?10:total%10;
            return kind*256+high;
        }
        internal static string Caption(int score)
        {
            int k=score/256;
            return k==13?"五小牛":k==12?"炸弹牛":k==11?"五花牛":k==10?"牛牛":k==0?"无牛":"牛"+k;
        }
        internal static int Factor(int score){int k=score/256;return k>=11?4:k==10?3:k>=7?2:1;}
        void Deal()
        {
            for(int i=0;i<N;i++){
                Hands[i].AddRange(Draw(5));scores[i]=Evaluate(Hands[i].ToArray());Labels[i]="待亮牌";
            }
            Stage="亮牌";Turn=(banker+1)%N;done=0;Say("任选三张凑整十，或直接亮牌");
        }
        void Result()
        {
            for(int i=0;i<N;i++)if(i!=banker){
                Delta[i]=scores[i]>scores[banker]?Bets[i]*Factor(scores[i]):-Bets[i]*Factor(scores[banker]);
                Delta[banker]-=Delta[i];
            }
            Stage="结算";Finish((banker+1)+"号庄家 · "+Caption(scores[banker])+" · "+Factor(scores[banker])+" 倍");
        }
        internal override bool Apply(int i,CardMove m)
        {
            if(Over||i!=Turn||m==null||m.Amount!=0)return false;
            int[] selected=m.Cards??new int[0];
            if(selected.Length!=0&&m.Id!="show")return false;
            string who=(i+1)+"号";
            if(Stage=="抢庄"){
                if(m.Id!="grab"&&m.Id!="wait")return false;
                wants[i]=m.Id=="grab";Labels[i]=wants[i]?"抢庄":"不抢";Say(who+Labels[i]);Turn=(i+1)%N;
                if(++done==N){
                    var ids=Enumerable.Range(0,N).Where(x=>wants[x]).ToArray();
                    banker=ids.Length==0?Button:ids[Rng.Next(ids.Length)];
                    Stage="下注";Turn=(banker+1)%N;done=0;
                    for(int j=0;j<N;j++)Labels[j]=j==banker?"坐庄":"待下注";
                    Say((banker+1)+"号坐庄 · 闲家选倍数");
                }
            }else if(Stage=="下注"){
                int n=m.Id=="bet1"?1:m.Id=="bet2"?2:m.Id=="bet3"?3:0;
                if(n==0)return false;
                Bets[i]=n*Unit;Bets[banker]+=Bets[i];Labels[i]=n+" 倍";Say(who+"下注 "+Bets[i]);
                Turn=(i+1)%N;if(++done==N-1)Deal();
            }else{
                if(m.Id!="show"||selected.Length!=0&&(selected.Length!=3||selected.Distinct().Count()!=3||
                    selected.Any(x=>!Hands[i].Contains(x))||selected.Sum(c=>CountPoint(c))%10!=0))return false;
                if(selected.Length==3){
                    var tail=Hands[i].Except(selected).ToArray();
                    Hands[i].Clear();Hands[i].AddRange(selected);Hands[i].AddRange(tail);
                }
                revealed[i]=true;Trick=Hands[i].ToArray();Labels[i]=Caption(scores[i]);
                Say(who+Labels[i]+" · "+Factor(scores[i])+" 倍");Turn=(i+1)%N;if(++done==N)Result();
            }
            LastSeat=i;return true;
        }
        internal override CardMove Bot(int i)
        {
            if(Over||Turn!=i)return null;
            if(Stage=="亮牌")return new CardMove("show",0,Find(Hands[i].ToArray()));
            // Cards have not been dealt yet. Price the worst case (4x),
            // rotate the risk preference and avoid piling onto a large bank.
            int style=(i+N-Button)%N;
            if(Stage=="抢庄"){
                int rivals=wants.Count(x=>x);
                bool backed=Risk[i]>=12L*Unit*(N-1);
                bool grab=backed&&rivals<2&&(style==0||style==2&&rivals==0||
                    done==N-1&&rivals==0||rivals==1&&Rng.Next(4)==0);
                return new CardMove(grab?"grab":"wait");
            }
            long total=Bets[banker]/Unit;
            long budget=Risk[i]/(style==1?2:style==2?3:4);
            int count=(int)Math.Max(1L,Math.Min(3L,budget/(4L*Unit)));
            if(done>0&&total>=2L*done)count=Math.Max(1,count-1);
            return new CardMove("bet"+count);
        }
        protected override void Fill(CardView v,int seat)
        {
            v.Pot=banker>=0?Bets[banker]:0;
            for(int i=0;i<N;i++){
                v.Seats[i].Role=banker<0?"候庄":i==banker?"庄家":"闲家";
                if(revealed[i])v.Seats[i].Cards=Hands[i].ToArray();
            }
            v.Detail=banker<0?"抢庄后下注 · 最后发五张牌":Stage=="下注"?"庄家与每位闲家单独比牌":
                Over?"我的牌 · "+Caption(scores[seat])+" ×"+Factor(scores[seat]):"A 记 1 点，J、Q、K 都记 10 点";
            if(Over||seat!=Turn)return;
            if(Stage=="抢庄"){
                v.Actions.Add(new CardOption("grab","抢庄"));v.Actions.Add(new CardOption("wait","不抢"));
            }else if(Stage=="下注"){
                for(int n=1;n<=3;n++)v.Actions.Add(new CardOption("bet"+n,n+" 倍 · "+n*Unit));
            }else{
                v.Hint=Find(Hands[seat].ToArray());v.Actions.Add(new CardOption("show","亮牌"));
            }
        }
    }
}
