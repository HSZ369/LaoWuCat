using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    // Five independently stopped, cyclic strips. A window is three consecutive
    // positions of one strip. Each stop is equally likely, not each symbol.
    internal static class ReelMachine
    {
        internal const int Wild=7, Moon=8;
        internal static readonly string[] Names={"招财猫","红鲷鱼","紫水晶","金铃铛","幸运草","毛线球","樱桃","百搭爪","月亮"};
        internal static readonly int[] Weights={6,10,11,13,15,17,19,5,4};
        internal static readonly int[,] Pays={
            {60,200,1000},{25,90,400},{18,60,240},{12,40,150},
            {8,25,90},{5,18,60},{4,12,40}
        };
        internal static readonly int[] Stakes={100,500,1000,2000,5000,10000,20000,50000,100000,200000,500000,1000000,2000000,5000000};
        internal const long MaxFreeReturn=5000000L*1000*2;
        internal static readonly int[] LineCounts={5,10,20};
        // Digits denote top, middle and bottom from left to right.
        internal static readonly string[] Paths={
            "11111","00000","22222","01210","21012",
            "00100","22122","11011","11211","01110",
            "21112","10001","12221","01010","21212",
            "10101","12121","00122","22100","10121"
        };
        internal static readonly string[] Strips={
            "3645648346754375146253204625634620640134512415738260132863546540361465125615625621873563461356450725",
            "6847507416281653642637062514356346513546245612647245345830152861405630264236415620513563563456274351",
            "0647146516432631547523541526852614620143621537856476345365234623063526453286531540736014654186405625",
            "1564164384524653256423674584674534536213046056356473564152653214217302865041523126036531685461067256",
            "4270253642654715426516401324016534526851642365863256837405486146025635637561534051436421634623561357"
        };
        internal static int SymbolAt(int column,int position)
        {
            return Strips[column][(position%100+100)%100]-'0';
        }
        internal static int[] NewStops()
        {
            var stops=new int[5];var bytes=new byte[24];
            using(var random=RandomNumberGenerator.Create()){
                int n=0;
                do {
                    random.GetBytes(bytes);
                    // Discard the incomplete third hundred.
                    for(int i=0;i<bytes.Length&&n<5;i++)if(bytes[i]<200)stops[n++]=bytes[i]%100;
                }while(n<5);
            }
            return stops;
        }
        internal static bool Valid(int stake,int lines,int[] stops)
        {
            if(Array.IndexOf(Stakes,stake)<0||Array.IndexOf(LineCounts,lines)<0||stops==null||stops.Length!=5)return false;
            for(int x=0;x<5;x++)if(stops[x]<0||stops[x]>=100)return false;
            return true;
        }
        internal static ReelWin PayLine(int[] symbols,int line)
        {
            ReelWin best=new ReelWin{Line=line};
            string path=Paths[line];
            int first=symbols[path[0]-'0'];
            if(first==Moon)return best;
            // A leading wild may form a more valuable shorter combination.
            // Pay the largest value on each path once, longer on equal value.
            int from=first==Wild?0:first,through=first==Wild?Wild-1:first;
            for(int symbol=from;symbol<=through;symbol++){
                int n=0;
                for(;n<5;n++){
                    int p=symbols[n*3+path[n]-'0'];
                    if(p!=symbol&&p!=Wild)break;
                }
                if(n<3)continue;
                int mult=Pays[symbol,n-3];
                if(mult>best.Factor||mult==best.Factor&&n>best.Count){
                    best.Factor=mult;best.Symbol=symbol;best.Count=n;
                }
            }
            return best;
        }
        internal static ReelResult Evaluate(int stake,int lines,int[] stops,ReelResult previous)
        {
            if(!Valid(stake,lines,stops))throw new ArgumentException("转轮档位或停点无效");
            bool free=previous!=null&&previous.Left>0;
            if(free&&(previous.Stake!=stake||previous.Lines!=lines))throw new ArgumentException("免费转保留原档位");
            var result=new ReelResult{
                Stake=stake,Lines=lines,Stops=(int[])stops.Clone(),Free=free,
                Left=free?previous.Left-1:0,Extended=free&&previous.Extended
            };
            for(int x=0;x<5;x++)for(int y=0;y<3;y++){
                int symbol=SymbolAt(x,stops[x]+y);result.Grid[x*3+y]=symbol;
                if(symbol==Moon)result.Moons++;
            }
            if(result.Moons>=3&&!result.Extended){
                result.Added=free?3:(result.Moons-1)*3;
                result.Extended=free;result.Left+=result.Added;
            }
            for(int i=0;i<lines;i++){
                var win=PayLine(result.Grid,i);
                if(win.Factor==0)continue;
                win.Coins=(long)win.Factor*(stake/lines)*(free?2:1);
                result.Wins.Add(win);result.Paid+=win.Coins;
            }
            return result;
        }
    }
    internal struct ReelWin
    {
        internal int Line,Factor,Symbol,Count;
        internal long Coins;
    }
    internal sealed class ReelResult
    {
        internal int Stake,Lines,Moons,Added,Left;
        internal bool Free,Extended;
        internal long Paid;
        internal int[] Stops,Grid=new int[15];
        internal readonly List<ReelWin> Wins=new List<ReelWin>();
        internal int Cost {get{return Free?0:Stake;}}
        internal long Net {get{return Paid-Cost;}}
        internal int Pages {get{return Wins.Count+(Added>0?1:0);}}
        internal string Note {
            get {return (Free?"免费双倍":"转轮")+ " · "+Lines+" 线 · "+(Wins.Count>0?"中 "+Wins.Count+" 线":"未连线")+(Added>0?" · 赠 "+Added+" 转":"");}
        }
    }
    // Store only original stakes and stop positions. Bonus rights and displayed
    // wins are replayed from the same round calculator, never from client odds.
    internal sealed class ReelReceipt
    {
        public int Stake,Lines;
        public int[] Stops;
    }
    internal sealed class ReelBook
    {
        const int MaxReceipts=32;
        internal readonly List<ReelResult> Turns=new List<ReelResult>();
        internal ReelResult Latest {get{return Turns.Count==0?null:Turns[Turns.Count-1];}}
        internal static ReelBook Load(string raw)
        {
            var book=new ReelBook();
            if(String.IsNullOrEmpty(raw))return book;
            if(raw.Length>6000)return null;
            try{
                var js=new JavaScriptSerializer{MaxJsonLength=6000,RecursionLimit=6};
                var entries=js.Deserialize<ReelReceipt[]>(raw);
                if(entries==null||entries.Length>MaxReceipts)return null;
                foreach(var e in entries){
                    if(e==null||!ReelMachine.Valid(e.Stake,e.Lines,e.Stops))return null;
                    book.Turns.Add(ReelMachine.Evaluate(e.Stake,e.Lines,e.Stops,book.Latest));
                }
                return book;
            }catch(ArgumentException){}catch(InvalidOperationException){}catch(FormatException){}catch(OverflowException){}catch(InvalidCastException){}
            catch(Exception e){
                // Some framework versions wrap out-of-range JSON numbers.
                var cause=e.GetBaseException();
                if(!(cause is ArgumentException||cause is OverflowException||cause is FormatException||cause is InvalidCastException))throw;
            }
            return null;
        }
        internal ReelResult Turn(int stake,int lines,int[] stops)
        {
            var last=Latest;
            if(last!=null&&last.Left>0){stake=last.Stake;lines=last.Lines;}
            var result=ReelMachine.Evaluate(stake,lines,stops,last);
            Turns.Add(result);
            // Always retain a complete chain. 1 base + 12 free + 3 extension
            // means pruning never removes any of the latest 12 receipts.
            if(Turns.Count>MaxReceipts){
                int count=1;while(count<Turns.Count&&Turns[count].Free)count++;
                Turns.RemoveRange(0,count);
            }
            return result;
        }
        internal string Save()
        {
            var entries=new List<ReelReceipt>();
            foreach(var r in Turns)entries.Add(new ReelReceipt{Stake=r.Stake,Lines=r.Lines,Stops=r.Stops});
            return new JavaScriptSerializer().Serialize(entries);
        }
    }
}
