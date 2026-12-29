using System;
using System.Linq;
using System.Windows.Controls;

namespace LaoWuCat
{
    internal static partial class DerbyChecks
    {
        static void Assert(bool valid,string message)
        {
            if(!valid)throw new InvalidOperationException("Derby: "+message);
        }
        static void Close(decimal x,decimal y,string message)
        {
            Assert(Math.Abs(x-y)<.00000000000000001m,message);
        }
        static void Price(DerbyCard c,int mode,int a,int b)
        {
            decimal p=c.Chance(mode,a,b),rate=c.Rate(mode,a,b)/100m;
            Assert(p>0&&p<1&&rate>1&&rate*p<=.9400000000001m&&rate*p>.934m,"probability and rounded gross return");
            var t=new DerbyTicket{Mode=mode,A=a,B=b,Cost=5000000L};
            Assert(t.Valid()&&t.Return(c)==5000000m*rate&&t.Return(c)<=10000000000L,"bounded maximum stake");
        }
        internal static void Market(DerbyCard c)
        {
            decimal wins=0,places=0,pairs=0;
            for(int i=0;i<6;i++){
                Assert(c.Weight(i)>=64&&c.Weight(i)<=136,"strength bounds");
                wins+=c.Chance(0,i);places+=c.Chance(1,i);
                Price(c,0,i,-1);Price(c,1,i,-1);
                decimal includes=0;
                for(int j=0;j<6;j++)if(i!=j){
                    decimal p=c.Chance(2,i,j);includes+=p;
                    if(j>i){
                        Price(c,2,i,j);pairs+=p;
                        Close(p,c.Chance(2,j,i),"quinella symmetry");
                    }
                }
                Close(includes,c.Chance(1,i),"marginal place rate");
            }
            Close(wins,1,"winner normalization");Close(places,2,"top two normalization");Close(pairs,1,"unordered pair normalization");
        }
        static void CheckTrajectory(DerbyRound r)
        {
            foreach(int lane in r.Order){
                double before=-1;
                for(int frame=0;frame<=180;frame++){
                    double p=Derby.Progress(r,lane,r.Time[lane]*frame/180d);
                    Assert(p>before&&p>=0&&p<=1,"continuous forward motion");
                    before=p;
                }
                Assert(Derby.Progress(r,lane,-1)==0&&Derby.Progress(r,lane,r.Time[lane]-.01)<1&&
                    Derby.Progress(r,lane,r.Time[lane])==1&&Derby.Progress(r,lane,r.Time[lane]+1)==1,"photo finish matches receipt");
            }
        }
        static void CheckSelection()
        {
            var test=new DerbyTicket{A=0,B=1,Cost=100,Mode=2};
            Assert(test.Valid()&&test.Won(new[]{1,0})&&test.Won(new[]{0,1})&&!test.Won(new[]{1,3}),"pair order");
            test.Mode=1;test.B=-1;
            Assert(test.Valid()&&test.Won(new[]{4,0})&&test.Won(new[]{0,1})&&!test.Won(new[]{5,1}),"top 2");
            test.Mode=0;
            Assert(test.Valid()&&test.Won(new[]{0,4})&&!test.Won(new[]{4,0}),"win");
            Assert(Derby.Units.SequenceEqual(new[]{0,100,500,1000,5000,10000,50000,100000,200000,500000,1000000,2000000,5000000}),"complete stake list");
            foreach(long bad in new long[]{-1,1,99,10001,100001,4999999,5000001,int.MaxValue,long.MaxValue}){
                test.Cost=bad;Assert(!test.Valid(),"invalid cost");
            }
            Assert(!Derby.Selection(2,0,0)&&!Derby.Selection(2,1,6)&&!Derby.Selection(1,5,0)&&
                !Derby.Selection(0,6,-1)&&!Derby.Selection(-1,0,-1)&&!Derby.Selection(3,0,-1),"invalid lanes");
        }
        static void ExactOdds(DerbyCard card,DerbyTicket ticket,long expected)
        {
            // Pick the selected lane(s) on each draw's first winning bucket.
            int draw=0;
            var result=Derby.Play(new DerbyBook{Next=card},ticket,delegate(int n){
                int pos=draw++,offset=0;
                int target=pos==0?ticket.A:pos==1?ticket.B:-1;
                for(int j=0;j<target;j++)if(pos==0||j!=ticket.A)offset+=card.Weight(j);
                return offset;
            });
            var replay=DerbyBook.Decode(result.Encode());
            long paid=ticket.Cost/100L*expected;
            Assert(card.Rate(ticket.Mode,ticket.A,ticket.B)==expected&&ticket.Return(card)==paid&&
                result.Results[0].Paid()==paid&&replay!=null&&replay.Results[0].Paid()==paid,
                "exact odds boundary, 5M payout and replay");
        }
        static void Frequency()
        {
            const int count=48000;
            var rng=new Random(815504);
            var book=new DerbyBook{Next=new DerbyCard{Number=1,Track=1,Form=new[]{-2,0,0,2,1,-1}}};
            int[] wins=new int[6],places=new int[6];int[,] pairs=new int[6,6];
            var t=new DerbyTicket{A=0};
            for(int i=0;i<count;i++){
                var r=Derby.Play(book,t,rng.Next).Results[0];var p=r.Order;
                wins[p[0]]++;places[p[0]]++;places[p[1]]++;pairs[p[0],p[1]]++;pairs[p[1],p[0]]++;
                if(i<30)CheckTrajectory(r);
                if(i%500==0)Assert(r.Valid()&&r.Paid()==0,"free race");
            }
            for(int i=0;i<6;i++){
                Assert(Math.Abs((decimal)wins[i]/count-book.Next.Chance(0,i))<.011m,"sample winners");
                Assert(Math.Abs((decimal)places[i]/count-book.Next.Chance(1,i))<.013m,"sample places");
                for(int j=i+1;j<6;j++)Assert(Math.Abs((decimal)pairs[i,j]/count-book.Next.Chance(2,i,j))<.009m,"sample pairs");
            }
        }
        internal static void Run()
        {
            CheckSelection();Frequency();
            // A rounded decimal reciprocal used to quote 5.63 and 18.39 here.
            ExactOdds(new DerbyCard{Number=1,Track=0,Form=new[]{2,0,-2,-2,-2,-2}},
                new DerbyTicket{Mode=0,A=2,Cost=5000000},564);
            ExactOdds(new DerbyCard{Number=1,Track=0,Form=new[]{2,-1,-2,-1,-2,-2}},
                new DerbyTicket{Mode=2,A=1,B=2,Cost=5000000},1840);
            var random=new Random(244689);
            var book=Derby.NewBook(random.Next);
            for(int n=0;n<256;n++){
                var card=book.Next;Market(card);
                int mode=n%3;
                var ticket=new DerbyTicket{Mode=mode,A=n%6,B=mode==2?(n+3)%6:-1,Cost=Derby.Units[n%Derby.Units.Length]};
                var free=new DerbyTicket{A=0};
                Assert(ticket.Valid(),"ticket");
                var same=Derby.Play(book,free,new Random(n).Next);
                var next=Derby.Play(book,ticket,new Random(n).Next);
                ticket.A=-1;
                var r=next.Results[0];
                Assert(next.Valid()&&r.Order.SequenceEqual(same.Results[0].Order)&&
                    r.Time.SequenceEqual(same.Results[0].Time)&&next.Next.Form.SequenceEqual(same.Next.Form),"ticket does not influence race");
                Assert(book.Next==card&&next.Next.Number==n+2&&card.Track!=next.Next.Track&&
                    next.Results.Count==Math.Min(n+1,8),"immutable advance without repeated track");
                if(n%8==0){
                    string raw=next.Encode();book=DerbyBook.Decode(raw);
                    Assert(book!=null&&book.Valid()&&book.Encode()==raw&&book.Results[0].Paid()==r.Paid(),"round-trip receipt");
                }else book=next;
            }
            foreach(string bad in new[]{"","{}","null","{broken","[]","{\"Next\":{},\"Results\":null}",new string('x',16385)})
                Assert(DerbyBook.Decode(bad)==null,"damaged history");
            var badRace=book.Results[0];
            badRace.Time[badRace.Order[1]]=badRace.Time[badRace.Order[0]];
            Assert(!book.Valid(),"reject tied or out-of-order times");
            book=Derby.NewBook(random.Next);book.Next.Number=Derby.MaxNumber;
            var wrapped=Derby.Play(book,new DerbyTicket{A=0},random.Next);
            Assert(wrapped.Next.Number==1&&wrapped.Valid(),"counter wrap");
            var high=HighRace();var race=high.Results[0];
            Assert(race.Paid()>100000000L&&race.Ticket.Cost*race.Card.Rate(2,0,1)>Int32.MaxValue&&
                DerbyBook.Decode(high.Encode()).Results[0].Paid()==race.Paid(),"large 64-bit quote and payout survive reopening");
            string receipt=high.Encode();
            foreach(string bad in new[]{
                receipt.Replace("\"Number\":1","\"Number\":2147483648"),
                receipt.Replace("\"Track\":0","\"Track\":-2147483649"),
                receipt.Replace("\"Cost\":5000000","\"Cost\":9223372036854775808"),
                receipt.Replace("\"Cost\":5000000","\"Cost\":\"-9223372036854775809\""),
                receipt.Replace("\"Cost\":5000000","\"Cost\":\"not-a-number\"")})
                Assert(bad!=receipt&&DerbyBook.Decode(bad)==null,"reject out-of-range JSON receipt safely");
            using(var system=new DerbyRandom())Assert(Derby.Play(Derby.NewBook(system.Below),new DerbyTicket(),system.Below).Valid(),"system random");
            Console.WriteLine("PASS Derby: 48,000 weighted races, 256 full markets, 8 receipts, trajectory, wallet bounds and replay");
        }
        internal static DerbyBook HighRace()
        {
            var card=new DerbyCard{Track=0,Number=1,Form=new[]{-2,-2,2,2,2,2}};
            var ticket=new DerbyTicket{Mode=2,A=0,B=1,Cost=5000000};
            return Derby.Play(new DerbyBook{Next=card},ticket,n=>0);
        }
    }

    partial class Desk
    {
        // Deterministic previews for offline rendering only. Never submit an
        // entry or start a timer while taking a preview.
        internal void DerbySample(Canvas c,int view)
        {
            int a=derbyA,b=derbyB,m=derbyMode,cost=derbyCost;
            bool replay=derbyReplay,large=derbyLarge;
            try{
                var rng=new Random(850);
                var book=Derby.NewBook(rng.Next);
                for(int i=0;i<8;i++){
                    var entry=new DerbyTicket{Mode=i%3,A=i%6,B=i%3==2?(i+1)%6:-1,Cost=Derby.Units[i]};
                    book=Derby.Play(book,entry,rng.Next);
                }
                var r=book.Results[0];
                r.Ticket.A=r.Order[0];r.Ticket.Cost=1000;derbyMode=0;derbyA=0;derbyB=-1;derbyCost=0;derbyReplay=false;derbyLarge=false;
                if(view>=9){
                    book=DerbyChecks.HighRace();r=book.Results[0];derbyMode=2;derbyA=0;derbyB=1;derbyLarge=true;derbyCost=5000000;
                }
                switch(view){
                    case 0: DerbyEntry(c,book.Next);break;
                    case 1: DerbyConfirm(c,r.Card,r.Ticket,9300000L);break;
                    case 2: DerbyRunView(c,r,true);break;
                    case 3: DerbyResults(c,r);break;
                    case 4: DerbyHistory(c,book);break;
                    case 5: DerbyRules(c);break;
                    case 6: derbyMode=2;derbyA=4;derbyB=2;derbyCost=100000;DerbyEntry(c,book.Next);break;
                    case 7: DerbyAnalysis(c,book);break;
                    case 8: derbyMode=2;derbyA=-1;derbyB=-1;DerbyEntry(c,book.Next);break;
                    case 9: DerbyEntry(c,r.Card);break;
                    case 10: DerbyConfirm(c,r.Card,r.Ticket,9300000L);break;
                    case 11: DerbyResults(c,r);break;
                    case 12: DerbyHistory(c,book);break;
                    default: throw new ArgumentOutOfRangeException("view");
                }
            }finally{derbyA=a;derbyB=b;derbyMode=m;derbyCost=cost;derbyReplay=replay;derbyLarge=large;}
        }
    }
}
