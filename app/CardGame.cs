using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace LaoWuCat
{
    // Table engines live on the host. Only the viewer-specific projection is serialised.
    internal sealed class CardMove
    {
        public string Id;
        public int Declaration;
        public long Amount;
        public int[] Cards;
        public CardMove() {}
        internal CardMove(string id,long amount=0,int[] cards=null)
        { Id=id; Amount=amount; Cards=cards??new int[0]; }
    }
    internal sealed class CardOption
    {
        public string Id,Title;
        public long Min,Max,Step;
        public CardOption() {}
        internal CardOption(string id,string title,long min=0,long max=0,long step=1)
        { Id=id;Title=title;Min=min;Max=max;Step=step; }
    }
    internal sealed class CardSeatView
    {
        public int[] Cards=new int[0];
        public int Count;
        public string Role="",Label="";
        public long Bet,Delta,Stack,Committed;
        public bool Folded;
    }
    internal sealed class CardView
    {
        public LandInfo Land;
        public CardSeatView[] Seats;
        public MahjongView Mahjong;
        public List<CardOption> Actions=new List<CardOption>();
        public int[] Board=new int[0],Trick=new int[0],Hint=new int[0],Extra=new int[0];
        public int Turn=-1,LastSeat=-1;
        public long Pot;
        public string Stage="",Note="",Detail="";
        public bool Over,Second;
        public string[] History=new string[0];
    }

    internal abstract class CardGame
    {
        internal readonly int Unit,N,Button;
        internal readonly long[] Risk,Delta,Bets;
        internal readonly List<int>[] Hands;
        internal readonly string[] Labels;
        internal int Turn,LastSeat=-1;
        internal int[] Board=new int[0],Trick=new int[0];
        internal string Stage="",Note="";
        internal bool Over;
        protected readonly Random Rng;
        readonly bool live;
        readonly Queue<string> history=new Queue<string>();
        int[] deck;
        int cursor;
        protected CardGame(int unit,long[] risk,int button,int seed,bool jokers,bool texas=false,bool uncapped=false)
        {
            if(risk==null||risk.Length<2||risk.Length>(texas?CardRules.Max(2):4)||unit<1||unit>CardRules.TopUnit||
               risk.Any(r=>r<1||r>(uncapped?CardRules.LandExposure(unit):CardRules.MaxStake))||button<0||button>=risk.Length)throw new ArgumentException("牌桌配置有误");
            N=risk.Length;Unit=unit;Button=button;Risk=(long[])risk.Clone();
            Delta=new long[N];Bets=new long[N];Hands=Enumerable.Range(0,N).Select(i=>new List<int>()).ToArray();
            Labels=Enumerable.Repeat("",N).ToArray();
            live=seed==Int32.MinValue;
            if(live)using(var rng=RandomNumberGenerator.Create()){
                var b=new byte[4];rng.GetBytes(b);seed=BitConverter.ToInt32(b,0);
            }
            Rng=new Random(seed);
            Shuffle(jokers);
        }
        protected void Shuffle(bool jokers)
        {
            deck=Enumerable.Range(0,jokers?54:52).ToArray();cursor=0;
            // The live deck uses fresh OS randomness, independent of the robots.
            // A reproducible seed is used only by the offline test harness.
            using(var rng=live?RandomNumberGenerator.Create():null){
                var bytes=new byte[128];int at=bytes.Length;
                for(int i=deck.Length-1;i>0;i--){
                    int k;
                    if(rng==null)k=Rng.Next(i+1);
                    else{
                        int limit=256/(i+1)*(i+1);
                        do{if(at==bytes.Length){rng.GetBytes(bytes);at=0;}k=bytes[at++];}while(k>=limit);
                        k%=i+1;
                    }
                    int v=deck[i];deck[i]=deck[k];deck[k]=v;
                }
            }
        }
        protected int Draw(){if(cursor>=deck.Length)throw new InvalidOperationException("牌堆已空");return deck[cursor++];}
        protected int[] Draw(int count){var a=new int[count];for(int i=0;i<count;i++)a[i]=Draw();return a;}
        internal static int Rank(int c){return c<52?c/4+2:c-37;}
        internal static string Face(int c){
            if(c==52)return "小王";if(c==53)return "大王";if(c<0||c>53)return "?";
            int r=Rank(c);return r==14?"A":r==13?"K":r==12?"Q":r==11?"J":r.ToString();
        }
        protected void Say(string text){
            Note=text??"";history.Enqueue(Note);while(history.Count>10)history.Dequeue();
        }
        protected void Finish(string text){Turn=-1;Over=true;Say(text);}
        internal abstract bool Apply(int seat,CardMove move);
        internal abstract CardMove Bot(int seat);
        protected abstract void Fill(CardView view,int seat);
        internal CardView View(int seat)
        {
            if(seat<0||seat>=N)throw new ArgumentOutOfRangeException("seat");
            var v=new CardView{Seats=new CardSeatView[N],Turn=Turn,LastSeat=LastSeat,Stage=Stage,Over=Over,
                Note=Note,History=history.ToArray(),Board=(int[])Board.Clone(),Trick=(int[])Trick.Clone()};
            for(int i=0;i<N;i++)v.Seats[i]=new CardSeatView{Count=Hands[i].Count,Label=Labels[i]??"",
                Cards=i==seat?Hands[i].ToArray():new int[0],Bet=Bets[i],Stack=Risk[i]-Bets[i],Delta=Over?Delta[i]:0};
            Fill(v,seat);
            if(Over||Turn!=seat){v.Actions.Clear();v.Hint=new int[0];}
            return v;
        }
    }
}
