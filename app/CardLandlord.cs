using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    internal sealed partial class CardLandlord : CardGame
    {
        internal enum Kind { None, Single, Pair, Three, ThreeOne, ThreeTwo, Straight, Pairs, Plane, Wings, Twins, FourTwo, FourPairs, Bomb, Rocket }
        static readonly string[] names={"","单张","对子","三张","三带一","三带一对","顺子","连对","飞机","飞机带单","飞机带对","四带二","四带两对","炸弹","王炸"};
        internal struct Play
        {
            internal readonly Kind Type;
            internal readonly int High,Size,Grade;
            internal Play(Kind type,int high,int size,int grade=0){Type=type;High=high;Size=size;Grade=type==Kind.Bomb&&grade==0?2:grade;}
            internal int Code{get{return Type==Kind.None?0:(((int)Type*21+Size)*5+Grade)*16+High;}}
            internal bool Bomb {get{return Type==Kind.Bomb||Type==Kind.Rocket;}}
            internal bool Beats(Play prior)
            {
                if(Type==Kind.None||prior.Type==Kind.Rocket)return false;
                if(prior.Type==Kind.None||Type==Kind.Rocket)return true;
                if(Type==Kind.Bomb&&prior.Type!=Kind.Bomb)return true;
                if(Type==Kind.Bomb&&prior.Type==Kind.Bomb){
                    if(Size!=prior.Size)return Size>prior.Size;
                    if(Grade!=prior.Grade)return Grade>prior.Grade;
                }
                return Type==prior.Type&&Size==prior.Size&&High>prior.High;
            }
        }

        // Strength indices 0..11 are 3 through A. 2 and the jokers are
        // 12, 13 and 14. Only the first twelve may be part of a run.
        static int Value(int c){int r=Rank(c);return r==2?12:r>=15?r-2:r-3;}
        static int Compare(int a,int b)
        {
            int order=Value(b)-Value(a);
            return order==0?b-a:order;
        }
        static string Position(int seat){return (seat+1)+"号";}
        static Play Read(int[] cards)
        {
            if(cards==null||cards.Length<1||cards.Length>20)return new Play();
            var counts=new int[15];long used=0;
            foreach(int c in cards){
                if(c<0||c>53||(used&(1L<<c))!=0)return new Play();
                used|=1L<<c;counts[Value(c)]++;
            }
            return Identify(counts,cards.Length);
        }
        internal static string Combination(int[] cards){return names[(int)Read(cards).Type];}
        internal static bool ValidPlain(int[] cards,int code,out bool bomb)
        {
            var play=Read(cards);bomb=play.Bomb;return play.Type!=Kind.None&&play.Code==code;
        }
        internal static bool CanBeat(int[] cards,int[] prior)
        {
            var target=Read(prior);
            return (prior==null||prior.Length==0||target.Type!=Kind.None)&&Read(cards).Beats(target);
        }

        // Analyze rank multiplicities, independent of suits and selection order.
        // A body cannot donate its own fourth card as a wing. Single wings
        // may share a rank. Pair wings must be distinct pairs.
        static Play Identify(int[] c,int n)
        {
            int first=15,high=-1,pairs=0,triples=0,quad=-1;
            for(int r=0;r<15;r++){
                if(c[r]==0)continue;
                if(r<first)first=r;
                high=r;
                if(c[r]==2)pairs++;
                if(c[r]==3)triples++;
                if(c[r]==4)quad=r;
            }
            if(n==1)return new Play(Kind.Single,high,n);
            if(n==2){
                if(c[13]+c[14]==2)return new Play(Kind.Rocket,14,n);
                if(pairs==1)return new Play(Kind.Pair,high,n);
                return new Play();
            }
            if(quad>=0){
                if(n==4)return new Play(Kind.Bomb,quad,n);
                if(n==6)return new Play(Kind.FourTwo,quad,n);
                if(n==8&&pairs==2)return new Play(Kind.FourPairs,quad,n);
            }
            int span=high-first+1;
            if(high<12){
                if(n>=5&&n==span&&pairs==0&&triples==0&&quad<0)return new Play(Kind.Straight,high,n);
                if(pairs>=3&&pairs==span&&n==pairs*2)return new Play(Kind.Pairs,high,n);
            }
            if(triples==0)return new Play();
            for(int wing=0;wing<=2;wing++){
                int length=n/(3+wing);
                if(length==0||length>triples||length*(3+wing)!=n||wing==2&&pairs!=length)continue;
                int streak=0;
                for(int r=length==1?12:11;r>=0;r--){
                    streak=c[r]==3?streak+1:0;
                    if(streak!=length)continue;
                    Kind kind=length==1?(wing==0?Kind.Three:wing==1?Kind.ThreeOne:Kind.ThreeTwo):
                        (wing==0?Kind.Plane:wing==1?Kind.Wings:Kind.Twins);
                    return new Play(kind,r+length-1,n);
                }
            }
            return new Play();
        }

        int owner=-1,best=-1,points,opening,passes,bids,redeals,bombs;
        readonly int[] played=new int[3];
        readonly int[] spent=new int[15];
        Play lead;
        string spring="";
        internal int Landlord {get{return owner;}}
        internal int Multiplier {get;private set;}
        internal CardLandlord(int unit,long[] risk,int button,int seed,int wild=0,bool unlimited=false):base(unit,risk,button,seed,true,false,unlimited)
        {
            if(wild<0||wild>2||N!=3||risk.Any(v=>v<(unlimited?6L:24L)*Unit))throw new ArgumentException("斗地主需要三位玩家和足够的本局带入。");
            variant=wild;uncapped=unlimited;
            opening=button;
            Deal();
        }
        void Deal()
        {
            sky=variant==2?Rng.Next(13):-1;earth=-1;
            for(int i=0;i<N;i++){
                Hands[i].Clear();Hands[i].AddRange(Draw(17));Hands[i].Sort(Compare);
                Labels[i]="待叫分";
            }
            Stage="叫分";Turn=opening;bids=points=0;best=-1;
            Say((redeals==0?"已发牌，":"无人叫分，重新发牌。")+Position(Turn)+"先叫分。");
        }
        static int BidValue(string id)
        {
            return id=="bid0"?0:id=="bid1"?1:id=="bid2"?2:id=="bid3"?3:-1;
        }
        bool Bid(int seat,string id)
        {
            int score=BidValue(id);
            if(score<0||score!=0&&score<=points)return false;
            if(score>0){best=seat;points=score;}
            Labels[seat]=score==0?"不叫":score+" 分";
            Say(Position(seat)+(score==0?"不叫。":"叫 "+score+" 分。"));
            if(++bids<N&&score<3){Turn=(seat+1)%N;return true;}
            bool forced=best<0;
            if(forced&&++redeals<3){
                Shuffle(true);opening=(opening+1)%N;Deal();return true;
            }
            if(forced){best=opening;points=1;}
            Turn=owner=best;Multiplier=points;Stage="出牌";
            if(variant==1)sky=Rng.Next(13);
            if(variant==2){earth=Rng.Next(12);if(earth>=sky)earth++;}
            Board=Draw(3);Array.Sort(Board,Compare);
            Hands[owner].AddRange(Board);Hands[owner].Sort(Compare);
            for(int i=0;i<N;i++)Labels[i]=i==owner?"先出牌":"等待";
            SetBets();
            Say((forced?"连续三轮无人叫分，":"")+Position(owner)+"以 "+points+" 分当地主，"+(variant==0?"收下三张底牌。":WildLabel(variant,sky,earth)+"。"));
            return true;
        }
        void SetBets()
        {
            long share=(long)Unit*Multiplier;
            if(uncapped)share=CardRules.LandShare(owner,Risk,share);
            for(int i=0;i<N;i++)Bets[i]=(i==owner?2L:1L)*share;
        }
        void Double()
        {
            Multiplier=uncapped?checked(Multiplier*2):Math.Min(12,Multiplier*2);SetBets();
        }
        bool Pass(int seat)
        {
            if(lead.Type==Kind.None)return false;
            Labels[seat]="不出";
            Turn=(seat+1)%N;
            if(++passes==2){
                passes=0;Turn=LastSeat;LastSeat=-1;
                Trick=new int[0];lead=new Play();Labels[Turn]="领出";
                Say(Position(seat)+"不出，"+Position(Turn)+"重新领出。");
            }else Say(Position(seat)+"不出。");
            return true;
        }
        bool Submit(int seat,int[] cards,int declaration)
        {
            var hand=Hands[seat];
            if(cards.Length>hand.Count||!cards.All(hand.Contains))return false;
            Play group;
            string change="";
            if(variant==0){
                if(declaration!=0)return false;
                group=Read(cards);
            }else{
                var options=Resolved(cards,sky,earth).Where(x=>x.Form.Beats(lead)).ToList();
                var chosen=declaration==0&&options.Count==1?options[0]:options.FirstOrDefault(x=>x.Form.Code==declaration);
                if(chosen==null)return false;
                group=chosen.Form;change=chosen.Mapping;
            }
            if(!group.Beats(lead))return false;
            Trick=(int[])cards.Clone();Array.Sort(Trick,Compare);
            foreach(int c in Trick){hand.Remove(c);spent[Value(c)]++;}
            if(group.Bomb){bombs++;Double();}
            LastSeat=seat;lead=group;passes=0;played[seat]++;
            string kind=variant==0?names[(int)group.Type]:Describe(group);
            Labels[seat]=kind;
            Say(Position(seat)+"打出"+kind+(change==""?"":" · "+change)+(group.Bomb?"，当前 "+Multiplier+" 倍":"")+"。");
            if(hand.Count==0)Settle(seat);
            else Turn=(seat+1)%N;
            return true;
        }
        void Settle(int seat)
        {
            bool solo=seat==owner;
            if(solo&&played[(owner+1)%3]+played[(owner+2)%3]==0)spring="春天";
            if(!solo&&played[owner]==1)spring="反春天";
            if(spring!="")Double();
            for(int i=0;i<N;i++)Delta[i]=((i==owner)==solo)?Bets[i]:-Bets[i];
            Stage="结算";Labels[seat]="率先出完";
            Finish(Position(seat)+"出完，"+(solo?"地主":"农民")+"获胜"+(spring==""?"":" · "+spring)+" · "+Multiplier+" 倍。");
        }
        internal override bool Apply(int seat,CardMove move)
        {
            if(Over||seat!=Turn||move==null||move.Amount!=0||move.Declaration!=0&&move.Id!="play")return false;
            bool empty=move.Cards==null||move.Cards.Length==0;
            if(owner<0)return empty&&Bid(seat,move.Id);
            if(move.Id=="pass")return empty&&Pass(seat);
            return move.Id=="play"&&!empty&&Submit(seat,move.Cards,move.Declaration);
        }

        protected override void Fill(CardView v,int seat)
        {
            if(variant!=0||uncapped)v.Land=new LandInfo{Mode=variant,Sky=sky,Earth=earth,Open=uncapped,Lead=lead.Code,
                Landlord=owner,Multiplier=Multiplier,Score=points,Bombs=bombs,Deal= Math.Min(3,redeals+1),Spring=spring};
            if(owner<0){
                v.Detail=(redeals>0?"第 "+(redeals+1)+" 次发牌 · ":"")+(points==0?"尚未叫分":"最高 "+points+" 分")+(uncapped?" · 不封倍":" · 每份上限 12 倍");
                if(seat!=Turn)return;
                v.Actions.Add(new CardOption("bid0","不叫"));
                for(int n=points+1;n<=3;n++)v.Actions.Add(new CardOption("bid"+n,n+" 分"));
                return;
            }
            v.Pot=Bets[owner];
            v.Detail=points+" 分 · "+bombs+" 炸"+(spring==""?"":" · "+spring)+" · "+Multiplier+" 倍"+(!uncapped&&Multiplier==12?"（封顶）":"");
            for(int i=0;i<N;i++){
                v.Seats[i].Role=i==owner?"地主":"农民";
                if(Over)v.Seats[i].Cards=Hands[i].ToArray();
            }
            if(Over||seat!=Turn)return;
            v.Actions.Add(new CardOption("play","出牌"));
            if(lead.Type!=Kind.None)v.Actions.Add(new CardOption("pass","不出"));
            var close=Endgame(seat,true);
            if(close!=null){
                v.Hint=close.Cards;if(v.Land!=null)v.Land.Hint=close.Declaration;
            }else if(variant==0)v.Hint=Choose(seat,true);
            else{
                var move=WildMove(seat,true);
                v.Hint=move.Cards;v.Land.Hint=move.Declaration;
            }
        }

        internal override CardMove Bot(int seat)
        {
            if(Over||seat!=Turn)return null;
            if(owner<0){
                int bid=Strength(Hands[seat],sky);
                return new CardMove("bid"+(bid>points?bid:0));
            }
            var close=Endgame(seat,false);
            if(close!=null)return close;
            if(variant!=0)return WildMove(seat,false);
            var choice=Choose(seat,false);
            return choice.Length==0?new CardMove("pass"):new CardMove("play",0,choice);
        }
        static int Strength(List<int> own,int sky)
        {
            var counts=new int[15];
            foreach(int c in own)counts[Value(c)]++;
            int strength=counts[14]*4+counts[13]*3+counts[12]*2+counts[11];
            if(counts[13]+counts[14]==2)strength+=3;
            for(int i=0;i<=12;i++)strength+=counts[i]==4?5:counts[i]==3?1:0;
            if(sky>=0){
                // The second wildcard and the bottom cards are not public yet.
                strength+=counts[sky]*(sky==12?1:sky==11?2:3);
                if(counts[sky]>=2)strength+=2;
            }
            return strength>=15?3:strength>=11?2:strength>=8?1:0;
        }
        int[] Choose(int seat,bool hint)
        {
            // No other seat's card values, hidden bottom cards or shuffle
            // state are available to the planner.
            int next=(seat+1)%3,prev=(seat+2)%3;
            int danger=seat==owner?Math.Min(Hands[next].Count,Hands[prev].Count):Hands[owner].Count;
            bool allyLed=seat!=owner&&LastSeat>=0&&LastSeat!=owner;
            int partner=seat==owner?0:Hands[3-owner-seat].Count;
            return new Planner(Hands[seat],lead,danger,partner,allyLed,next==owner,hint).Pick();
        }

        sealed class Planner
        {
            readonly List<int> hand;
            readonly int[] held=new int[15],take=new int[15],left=new int[15],choice=new int[15];
            readonly Play target;
            readonly int danger,partner;
            readonly bool allyLed,ownerNext,urgent,hint;
            int best=Int32.MaxValue;
            internal Planner(List<int> own,Play lead,int danger,int partner,bool allyLed,bool ownerNext,bool hint)
            {
                hand=own;target=lead;this.danger=danger;this.partner=partner;
                this.allyLed=allyLed;this.ownerNext=ownerNext;this.hint=hint;
                urgent=ownerNext&&danger<=2&&lead.Size==danger&&lead.High<12;
                foreach(int c in hand)held[Value(c)]++;
            }
            internal int[] Pick()
            {
                var all=hand.ToArray();
                if(Read(all).Beats(target))return all;
                // Let a partner close out. Otherwise the farmer immediately
                // before the landlord can protect a low single or pair.
                bool guard=ownerNext&&partner>2&&target.Size<=2&&target.High<9;
                if(!hint&&allyLed&&!urgent&&!guard)return new int[0];
                for(int r=0;r<15;r++){
                    if(held[r]==0)continue;
                    Try(Kind.Single,r,r,1);
                    if(held[r]>=2)Try(Kind.Pair,r,r,2);
                    if(held[r]>=3){
                        Try(Kind.Three,r,r,3);
                        Try(Kind.ThreeOne,r,r,3,1,1);
                        Try(Kind.ThreeTwo,r,r,3,2,1);
                    }
                    if(held[r]==4){
                        Try(Kind.Bomb,r,r,4);
                        Try(Kind.FourTwo,r,r,4,1,2);
                        Try(Kind.FourPairs,r,r,4,2,2);
                    }
                }
                if(held[13]+held[14]==2)Try(Kind.Rocket,13,14,1);
                for(int copies=1;copies<=3;copies++){
                    int min=copies==1?5:copies==2?3:2;
                    for(int lo=0;lo<=12-min;lo++){
                        for(int hi=lo;hi<12&&held[hi]>=copies;hi++){
                            int length=hi-lo+1;
                            if(length<min)continue;
                            if(copies==1)Try(Kind.Straight,lo,hi,copies);
                            else if(copies==2)Try(Kind.Pairs,lo,hi,copies);
                            else{
                                Try(Kind.Plane,lo,hi,3);
                                Try(Kind.Wings,lo,hi,3,1,length);
                                Try(Kind.Twins,lo,hi,3,2,length);
                            }
                        }
                    }
                }
                if(best==Int32.MaxValue)return new int[0];
                var cards=new List<int>();
                foreach(int c in hand){
                    int v=Value(c);
                    if(choice[v]>0){cards.Add(c);choice[v]--;}
                }
                return cards.ToArray();
            }
            bool Wings(int lo,int hi,int width,int amount)
            {
                for(int k=0;k<amount;k++){
                    int pick=-1,least=Int32.MaxValue;
                    for(int i=0;i<15;i++){
                        if(i>=lo&&i<=hi||width==2&&take[i]>0)continue;
                        int stock=held[i]-take[i];
                        if(stock<width)continue;
                        int cost=i+(i>=12?14:0)+(stock-width)*19;
                        if(held[i]==4||i>=13&&held[13]+held[14]==2)cost+=100;
                        // Three identical adjacent wings can turn a 12-card
                        // play into a bare plane. Prefer a mixed third wing.
                        if(width==1&&amount==3&&take[i]==2)cost+=250;
                        if(cost<least){least=cost;pick=i;}
                    }
                    if(pick<0)return false;
                    take[pick]+=width;
                }
                return true;
            }
            void Try(Kind type,int lo,int hi,int copies,int wingWidth=0,int wings=0)
            {
                int size=(hi-lo+1)*copies+wingWidth*wings;
                var play=new Play(type,hi,size);
                if(size>hand.Count||!play.Beats(target))return;
                Array.Clear(take,0,take.Length);
                for(int i=lo;i<=hi;i++)take[i]=copies;
                if(wings>0){
                    if(!Wings(lo,hi,wingWidth,wings))return;
                    // Some long planes also form a different, bare run.
                    play=Identify(take,size);
                    if(!play.Beats(target))return;
                }
                bool leading=target.Type==Kind.None;
                bool block=!leading&&(danger<=2||ownerNext&&target.Size<=2);
                if(!hint&&allyLed&&!urgent&&(play.Bomb||play.High<8))return;
                int penalty=0;
                for(int i=0;i<15;i++){
                    left[i]=held[i]-take[i];
                    if(take[i]==0||left[i]==0)continue;
                    penalty+=held[i]==4?280:held[i]==3?25:12;
                }
                if(held[13]+held[14]==2&&take[13]+take[14]==1)penalty+=140;
                int turns=RemainingTurns(left);
                if(!hint&&play.Bomb&&turns>1&&danger>3&&hand.Count>8&&!leading)return;
                // Prefer short finishes and preserve high cards. When an
                // opponent is almost out, block singles and pairs aggressively.
                int cost=turns*76+penalty+play.High*3-size*2;
                if(play.Bomb)cost+=turns<=1?20:170;
                if(leading){
                    if(danger<=2&&size==danger)cost+=360-play.High*14;
                    if(!ownerNext&&partner>0&&partner<=2&&size==partner)cost-=410-play.High*18;
                }else if(block){
                    if(!play.Bomb)cost-=play.High*17;
                    if(allyLed&&play.High<10&&!play.Bomb)cost+=60;
                }
                if(cost>=best)return;
                best=cost;Array.Copy(take,choice,15);
            }

            // Cheap estimate of future leads. Spend intact bombs first, then
            // maximal triple, double and single runs. Spare sets of three
            // absorb one loose single or pair each.
            internal static int RemainingTurns(int[] left)
            {
                int moves=0;
                if(left[13]+left[14]==2){left[13]=left[14]=0;moves++;}
                for(int i=0;i<=12;i++)if(left[i]==4){moves++;left[i]=0;}
                for(int width=3;width>=1;width--){
                    int min=width==3?2:width==2?3:5;
                    int run=0;
                    for(int r=0;r<=12;r++){
                        if(r<12&&left[r]>=width){run++;continue;}
                        if(run>=min){
                            for(int j=r-run;j<r;j++)left[j]-=width;
                            moves++;
                        }
                        run=0;
                    }
                }
                int loose=0,threes=0;
                for(int i=0;i<15;i++)if(left[i]==3)threes++;else if(left[i]>0)loose++;
                return moves+Math.Max(loose,threes);
            }
        }
    }
}
