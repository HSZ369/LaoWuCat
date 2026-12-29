using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace LaoWuCat
{
    internal static partial class ReelChecks
    {
        static void Assert(bool ok,string hint)
        {
            if(!ok)throw new InvalidOperationException("Reel test: "+hint);
        }
        internal static int[] Seek(string middle)
        {
            var stops=new int[5];
            for(int i=0;i<5;i++)stops[i]=(ReelMachine.Strips[i].IndexOf(middle[i])+99)%100;
            return stops;
        }
        static ReelWin Line(string symbols)
        {
            var grid=new int[15];for(int i=0;i<5;i++)grid[i*3+1]=symbols[i]-'0';
            return ReelMachine.PayLine(grid,0);
        }
        internal static void Run()
        {
            for(int k=0;k<5;k++){
                var strip=ReelMachine.Strips[k];
                Assert(strip.Length==100,"100 reel positions");
                for(int p=0;p<9;p++)Assert(strip.Count(t=>t-'0'==p)==ReelMachine.Weights[p],"reel weights");
                for(int i=0;i<strip.Length;i++){
                    for(int j=1;j<=2;j++)Assert(strip[i]!=strip[(i+j)%100],"no adjacent duplicates");
                }
            }
            Assert(ReelMachine.Paths.Distinct().Count()==20&&ReelMachine.Paths.All(p=>p.Length==5&&p.All(c=>c>='0'&&c<='2')),"20 valid paths");
            Assert(Line("00708").Count==4&&Line("00708").Factor==200,"wild substitution");
            Assert(Line("77766").Factor==60&&Line("77766").Count==3,"shorter pays best");
            Assert(Line("77777").Factor==1000&&Line("77777").Symbol==0,"all wild");
            Assert(Line("88777").Factor==0&&Line("48888").Factor==0&&Line("18000").Factor==0&&Line("12222").Factor==0,"no moon / right-only awards");
            Assert(Line("66666").Factor==40&&Line("76660").Factor==12,"normal and leading wild");
            Assert(ReelMachine.Stakes.SequenceEqual(new[]{100,500,1000,2000,5000,10000,20000,50000,100000,200000,500000,1000000,2000000,5000000}),"old and new total stakes");
            Assert(!ReelMachine.Valid(5000001,20,Seek("00000")),"reject over ceiling");
            foreach(int stake in ReelMachine.Stakes)foreach(int lines in ReelMachine.LineCounts){
                Assert(stake%lines==0,"no fraction");
                var b=ReelMachine.Evaluate(stake,lines,Seek("77777"),null);
                Assert(b.Cost==stake&&b.Wins.Count>0&&b.Paid==b.Wins.Sum(w=>w.Coins)&&b.Paid<=ReelMachine.MaxFreeReturn/2,"stacked pay bound");
                Assert(b.Wins.All(w=>w.Line<lines&&w.Coins==(long)stake/lines*w.Factor),"per-line pay");
            }
            Assert(ReelBook.Load("")!=null&&ReelBook.Load("null")==null&&ReelBook.Load("[{}]")==null&&ReelBook.Load("[") ==null,"malformed receipt rejected");
            Assert(ReelBook.Load("[{\"Stake\":100,\"Lines\":20,\"Stops\":[-1,45,48,0,9]}]")==null,"invalid stop");
            Assert(ReelBook.Load("[{\"Stake\":7,\"Lines\":20,\"Stops\":[3,45,48,0,9]}]")==null,"invalid stake");
            Assert(ReelBook.Load("[{\"Stake\":4294967296,\"Lines\":5,\"Stops\":[3,45,48,0,9]}]")==null,"oversized JSON number");
            Assert(ReelBook.Load("[{\"Stake\":100,\"Lines\":7,\"Stops\":[3,45,48,0,9]}]")==null,"invalid line count");
            for(int k=3;k<=5;k++){
                int[] scatter=Seek("88888");
                for(int x=k;x<5;x++)scatter[x]=ReelMachine.Strips[x].IndexOf('0');
                for(int x=k;x<5;x++)while(Enumerable.Range(0,3).Any(y=>ReelMachine.SymbolAt(x,scatter[x]+y)==ReelMachine.Moon))scatter[x]=(scatter[x]+1)%100;
                var book=new ReelBook();
                var start=book.Turn(5000,10,scatter);
                int initial=(k-1)*3;
                Assert(start.Left==initial&&start.Added==initial&&start.Moons==k,"scatter base award");
                for(int n=1;n<=initial+3;n++){
                    book=ReelBook.Load(book.Save());
                    var free=book.Turn(100,5,Seek("88888"));
                    Assert(free.Free&&free.Cost==0&&free.Stake==5000&&free.Lines==10&&free.Extended&&free.Left==initial+3-n,"only one extension and locked stake");
                }
                var next=book.Turn(20000,20,Seek("77777"));
                Assert(!next.Free&&next.Cost==20000,"revert to paid spin after full chain");
            }
            var high=new ReelBook();
            int[] stacked={96,4,80,67,2};
            var maximum=high.Turn(5000000,5,stacked);
            Assert(maximum.Paid==2240000000L&&maximum.Net==2235000000L,"actual 64-bit high total");
            high.Turn(5000000,5,Seek("88888"));
            high=ReelBook.Load(high.Save());
            var doubled=high.Turn(100,20,stacked);
            Assert(doubled.Cost==0&&doubled.Stake==5000000&&doubled.Lines==5&&doubled.Paid==4480000000L&&doubled.Paid<=ReelMachine.MaxFreeReturn,"actual 64-bit high free turn");
            Assert(ReelMachine.MaxFreeReturn==10000000000L&&ReelBook.Load(high.Save()).Latest.Paid==4480000000L,"free high total survives serialization");
            var chain=new ReelBook();
            var moon=chain.Turn(100000,5,Seek("88888"));
            var bonus=chain.Turn(100,20,Seek("77777"));
            Assert(moon.Added==12&&bonus.Free&&bonus.Cost==0&&bonus.Wins[0].Coins==40000000&&bonus.Paid<=200000000,"2x line multiplier");
            for(int k=0;k<120;k++){
                var r=chain.Turn(500,20,k%17==0?Seek("88888"):Seek("14032"));
                string raw=chain.Save();Assert(raw.Length<6000,"small persisted receipt");
                var restored=ReelBook.Load(raw);
                Assert(restored!=null&&!restored.Turns[0].Free&&restored.Turns.Count<=32,"retain complete chains");
                Assert(restored.Latest.Left==r.Left&&restored.Latest.Paid==r.Paid&&restored.Latest.Free==r.Free,"reload deterministic");
                chain=restored;
            }
            for(int n=0;n<100;n++)Assert(ReelMachine.Valid(100,20,ReelMachine.NewStops()),"fresh random stop");
            ExactExpectation();
        }
        static void ExactExpectation()
        {
            // Evaluate all 9^5 line configurations. Every path has the same
            // marginal distribution because the five strips stop independently.
            var grid=new int[15];double line=0;
            for(int code=0;code<59049;code++){
                int v=code;double probability=1;
                for(int i=0;i<5;i++){
                    int symbol=v%9;v/=9;grid[i*3+1]=symbol;
                    probability*=ReelMachine.Weights[symbol]/100.0;
                }
                line+=probability*ReelMachine.PayLine(grid,0).Factor;
            }
            double m=3*ReelMachine.Weights[8]/100.0;
            var match=new[]{10*Math.Pow(m,3)*Math.Pow(1-m,2),5*Math.Pow(m,4)*(1-m),Math.Pow(m,5)};
            double hit=match.Sum(),free=0;
            for(int i=0;i<match.Length;i++){
                int n=6+i*3;
                free+=match[i]*(n+3*(1-Math.Pow(1-hit,n)));
            }
            double expected=(1+2*free)*line;
            Assert(Math.Abs(expected-.95070608533576)<.000000001&&Math.Abs(hit-.0143188992)<.000000001,"help sheet probability accuracy");
            Console.WriteLine("PASS 5 reel strips / 20 paylines / 14 stakes, 5M high positions and 64-bit awards / 59,049 combinations / 3-5 moons, bonus, replay and restart. Free rate {0:P4}, expected return {1:P4}.",hit,expected);
        }
    }
    partial class Desk
    {
        internal void ReelPreviewForTest(Canvas c,int sample)
        {
            ReelStop();string saved=reelTraining;bool practice=reelPractice;
            reelPractice=true;
            try{
                var book=new ReelBook();
                if(sample==1||sample==2||sample==3||sample==6||sample==9){
                    if(sample==3){
                        foreach(string row in new[]{"14032","47444","00857","00052","66666","01017","83516"})book.Turn(500,20,ReelChecks.Seek(row));
                    }
                    book.Turn(500,20,ReelChecks.Seek(sample==2?"86031":"47444"));
                }
                reelTraining=book.Save();if(book.Latest!=null)reelStake=book.Latest.Stake;
                if(sample==3)reelPage=ReelPage.List;
                if(sample==4||sample==5||sample==8){
                    reelRuleTab=sample==8?2:sample-4;ReelRules(c);return;
                }
                if(sample==7){reelStake=5000000;reelPage=ReelPage.Confirm;reelPractice=false;ReelConfirm(c,reelEpoch);return;}
                if(sample==9)reelPage=ReelPage.Detail;
                if(sample==10)reelPage=ReelPage.Stake;
                ReelRender(c);
                if(sample==6){
                    c.Children.Remove(reelBoard);
                    A(c,new Artwork(360,162,360,162,d=>ReelWheel.Draw(d,book.Latest,0,920)),20,48);
                }
            }finally{ReelStop();reelPractice=practice;reelTraining=saved;}
        }
    }
}
