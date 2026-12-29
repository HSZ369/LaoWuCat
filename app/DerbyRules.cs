using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    // All the randomness belongs to the race, not the ticket. There is no
    // second draw for the animation, for paid rounds or for replays.
    internal sealed class DerbyRandom : IDisposable
    {
        readonly RandomNumberGenerator random=RandomNumberGenerator.Create();
        readonly byte[] bytes=new byte[4];
        internal int Below(int n)
        {
            if(n<1)throw new ArgumentOutOfRangeException("n");
            uint limit=uint.MaxValue-uint.MaxValue%(uint)n,v;
            do{random.GetBytes(bytes);v=BitConverter.ToUInt32(bytes,0);}while(v>=limit);
            return (int)(v%n);
        }
        public void Dispose(){random.Dispose();}
    }

    internal class DerbyCard
    {
        public int Number,Track;
        public int[] Form;

        internal bool Valid()
        {
            return Number>=1&&Number<=Derby.MaxNumber&&Track>=0&&Track<Derby.Course.Length&&
                Form!=null&&Form.Length==6&&Form.All(v=>v>=-2&&v<=2);
        }

        // The only determinants of a horse's strength are visible before entry.
        internal int Going(int lane){return Derby.Grass[lane]==Derby.Turf[Track]?8:-8;}
        internal int Distance(int lane){return Derby.Style[lane]*Derby.DistanceBoost[Track];}
        internal int Condition(int lane){return 8*Form[lane];}
        internal int Weight(int lane){return 100+Going(lane)+Distance(lane)+Condition(lane);}
        internal int Sum(){int sum=0;for(int i=0;i<6;i++)sum+=Weight(i);return sum;}

        // Plackett-Luce field: draw a winner, remove it, draw the runner-up, etc.
        // Keep the probability exact until the final display or price division.
        // With six horses total <= 696, so even 94 * total * (total - 64)^5
        // (the largest possible place denominator times 94) fits in Int64.
        void Probability(int mode,int a,int b,out long p,out long q)
        {
            if(!Derby.Selection(mode,a,b))throw new ArgumentException("Invalid horse selection");
            checked{
                long total=Sum(),wa=Weight(a);
                if(mode==0){p=wa;q=total;return;}
                if(mode==1){
                    // wa / total * (1 + sum of w / (total - w) over other horses).
                    p=q=1;
                    for(int i=0;i<6;i++)if(i!=a){
                        long w=Weight(i);
                        p=p*(total-w)+q*w;
                        q*=total-w;
                    }
                    p*=wa;q*=total;
                    return;
                }
                long wb=Weight(b);
                p=wa*wb*(2*total-wa-wb);
                q=total*(total-wa)*(total-wb);
            }
        }
        internal decimal Chance(int mode,int a,int b=-1)
        {
            long p,q;Probability(mode,a,b,out p,out q);
            return (decimal)p/q;
        }
        // An integer count of hundredths keeps displayed and paid odds equal.
        // With a large entry the intermediate product can exceed Int32.
        internal long Rate(int mode,int a,int b=-1)
        {
            long p,q;Probability(mode,a,b,out p,out q);
            return checked(94L*q)/p;
        }
    }

    internal class DerbyTicket
    {
        public int Mode,A,B=-1;
        public long Cost;
        internal bool Valid(){return Derby.Selection(Mode,A,B)&&Cost>=0&&Cost<=Derby.MaxCost&&Array.IndexOf(Derby.Units,(int)Cost)>=0;}
        internal bool Won(int[] order)
        {
            if(Mode==0)return order[0]==A;
            if(Mode==1)return order[0]==A||order[1]==A;
            return order[0]==A&&order[1]==B||order[1]==A&&order[0]==B;
        }
        internal long Return(DerbyCard card)
        {
            return checked(Cost*card.Rate(Mode,A,B))/100L;
        }
    }

    internal class DerbyRound
    {
        public DerbyCard Card;
        public DerbyTicket Ticket;
        // Order contains lanes in finish order. Time is indexed by lane, in centiseconds.
        public int[] Order,Time;
        internal long Paid(){return Ticket.Won(Order)?Ticket.Return(Card):0;}
        internal bool Valid()
        {
            if(Card==null||!Card.Valid()||Ticket==null||!Ticket.Valid()||
               Order==null||Order.Length!=6||Time==null||Time.Length!=6||
               Order.Any(i=>i<0||i>=6)||Order.Distinct().Count()!=6)return false;
            int first=Time[Order[0]];
            if(first<Derby.BaseTime[Card.Track]-90||first>Derby.BaseTime[Card.Track]+90)return false;
            for(int i=1;i<6;i++){
                int gap=Time[Order[i]]-Time[Order[i-1]];
                if(gap<8||gap>125)return false;
            }
            return true;
        }
    }

    internal class DerbyBook
    {
        public DerbyCard Next;
        public List<DerbyRound> Results=new List<DerbyRound>();
        internal bool Valid()
        {
            if(Next==null||!Next.Valid()||Results==null||Results.Count>8)return false;
            int expected=Next.Number;
            foreach(var round in Results){
                expected=expected==1?Derby.MaxNumber:expected-1;
                if(round==null||!round.Valid()||round.Card.Number!=expected)return false;
            }
            return true;
        }
        internal string Encode()
        {
            if(!Valid())throw new InvalidOperationException("Invalid result history");
            return new JavaScriptSerializer{MaxJsonLength=16384,RecursionLimit=12}.Serialize(this);
        }
        internal static DerbyBook Decode(string raw)
        {
            // Replays are strictly read-only. A damaged local history never
            // creates or reverses a wallet effect.
            if(string.IsNullOrEmpty(raw)||raw.Length>16384)return null;
            try{
                var b=new JavaScriptSerializer{MaxJsonLength=16384,RecursionLimit=12}.Deserialize<DerbyBook>(raw);
                if(b!=null&&b.Valid())return b;
            }catch(ArgumentException){}catch(InvalidOperationException){}catch(FormatException){}
            catch(OverflowException){}catch(InvalidCastException){}
            catch(Exception ex){
                // Some .NET Framework numeric converters wrap invalid JSON
                // field values in a plain Exception. Surface unrelated failures.
                var cause=ex.GetBaseException();
                if(cause is OverflowException||cause is FormatException||cause is InvalidCastException||
                    cause is ArgumentException)return null;
                throw;
            }
            return null;
        }
    }

    internal static class Derby
    {
        internal const int MaxNumber=99999;
        internal static readonly string[] Course={"春野牧场","夕照沙湾","薄雾山谷","星河海岸"};
        internal static readonly string[] Weather={"晴","微风","薄雾","夜赛"};
        internal static readonly int[] Metres={1000,1200,1600,1800};
        internal static readonly bool[] Turf={true,false,true,false};
        internal static readonly int[] DistanceBoost={-12,-5,5,12};
        internal static readonly int[] BaseTime={5860,7090,9580,10950};
        internal static readonly string[] Horse={"枫糖","夜航","白露","青团","琥珀","飞雪"};
        internal static readonly int[] Style={-1,1,0,1,0,-1};
        internal static readonly bool[] Grass={false,false,true,true,false,true};
        internal static readonly string[] StyleName={"先行","均衡","后追"};
        internal static readonly string[] FormName={"休整","稍慢","平稳","活跃","火热"};
        internal const int MaxCost=5000000;
        internal static readonly int[] Units={0,100,500,1000,5000,10000,50000,100000,200000,500000,1000000,2000000,MaxCost};
        internal static readonly string[] Modes={"冠军","前二","双马"};
        internal static readonly string[] Tips={"选一匹，猜中冠军","选一匹，进入前二即中","选两匹，包揽前二，不限顺序"};

        internal static bool Selection(int mode,int a,int b)
        {
            return mode>=0&&mode<=2&&a>=0&&a<6&&(mode==2?b>=0&&b<6&&b!=a:b==-1);
        }
        internal static DerbyCard NewCard(int number,int priorTrack,Func<int,int> roll)
        {
            int track=roll(priorTrack<0?4:3);
            if(priorTrack>=0&&track>=priorTrack)track++;
            var card=new DerbyCard{Number=number,Track=track,Form=new int[6]};
            for(int i=0;i<6;i++)card.Form[i]=roll(5)-2;
            return card;
        }
        internal static DerbyBook NewBook(Func<int,int> roll)
        {
            return new DerbyBook{Next=NewCard(1,-1,roll)};
        }
        static DerbyRound Run(DerbyCard card,Func<int,int> roll)
        {
            var round=new DerbyRound{Card=card,Order=new int[6],Time=new int[6]};
            int[] weights=new int[6];
            int remaining=0;
            for(int i=0;i<6;i++){weights[i]=card.Weight(i);remaining+=weights[i];}
            for(int i=0;i<6;i++){
                int bucket=roll(remaining);
                for(int j=0;j<6;j++){
                    bucket-=weights[j];
                    if(bucket>=0)continue;
                    round.Order[i]=j;
                    remaining-=weights[j];
                    weights[j]=0;
                    break;
                }
            }
            int finish=BaseTime[card.Track]-90+roll(181);
            for(int i=0;i<6;i++){
                if(i!=0)finish+=8+roll(118);
                round.Time[round.Order[i]]=finish;
            }
            return round;
        }
        internal static DerbyBook Play(DerbyBook book,DerbyTicket entry,Func<int,int> roll)
        {
            if(book==null||!book.Valid()||entry==null||!entry.Valid())throw new ArgumentException("Invalid entry");
            var result=Run(book.Next,roll);
            result.Ticket=new DerbyTicket{Mode=entry.Mode,A=entry.A,B=entry.B,Cost=entry.Cost};
            var next=new DerbyBook{Next=NewCard(book.Next.Number%MaxNumber+1,book.Next.Track,roll)};
            next.Results.Add(result);next.Results.AddRange(book.Results.Take(7));return next;
        }

        // Progress in [0,1] arrives at 1 exactly at the official finish. The
        // varying early pace and final kick change places, never reverse motion.
        internal static double Progress(DerbyRound round,int lane,double clock)
        {
            double t=clock/round.Time[lane];
            if(t<=0)return 0;
            if(t>=1)return 1;
            double phase=lane*1.9+round.Time[lane]*.051;
            double pace=-.19*Style[lane]+.058*Math.Sin(phase+10*t)+.029*Math.Sin(.73*phase+17*t);
            return t+t*(1-t)*pace;
        }
    }
}
