using System;

namespace LaoWuCat
{
    // Use only the supplied visible cards and the same ranking as settlement.
    internal sealed class TexasShowdown
    {
        static readonly string[] Names={"高牌","一对","两对","三条","顺子","同花","葫芦","四条","同花顺"};
        // Each digit indexes a rank in CardTexas's ordered tie-break fields.
        static readonly string[] Slots={"01234","00123","00112","00012","","01234","00011","00001",""};
        internal readonly int[] Five=new int[5];
        internal readonly long Value;
        internal readonly string Name,Title;
        int Kind{get{return (int)(Value>>20);}}
        int Rank(int i){return (int)(Value>>(16-4*i))&15;}
        string Face(int i){return CardGame.Face((Rank(i)-2)*4);}

        TexasShowdown(int score)
        {
            Value=score;
            string high=Face(0);
            Name=Kind==8&&Rank(0)==14?"皇家同花顺":Names[Kind];
            switch(Kind){
                case 0:Title=high+" 高牌";break;
                case 2:Title=high+"、"+Face(1)+" 两对";break;
                case 4:case 5:case 8:Title=Rank(0)==14&&Kind==8?Name:high+" 高"+Name;break;
                case 6:Title=high+" 葫芦带 "+Face(1);break;
                default:Title=Name+" "+high;break;
            }
        }

        internal static TexasShowdown Best(int[] holes,int[] board)
        {
            if(holes==null||holes.Length!=2||board==null||board.Length<3||board.Length>5)return null;
            // Board first: when a rank has several equally good representatives,
            // use as many community cards as possible, including a board-only tie.
            int[] pool=new int[board.Length+2];
            board.CopyTo(pool,0);holes.CopyTo(pool,board.Length);
            int score;
            try{score=CardTexas.Evaluate(pool);}catch(ArgumentException){return null;}
            var hand=new TexasShowdown(score);
            int kind=hand.Kind,suit=-1;
            if(kind==5||kind==8){
                int[] counts=new int[4];
                foreach(int c in pool)if(++counts[c&3]==5)suit=c&3;
            }
            for(int i=0;i<5;i++){
                int rank=kind==4||kind==8?hand.Rank(0)-i:hand.Rank(Slots[kind][i]-'0');
                if(rank==1)rank=14; // In a five-high straight, the ace comes last.
                int j=0;
                while(j<pool.Length&&(pool[j]<0||CardGame.Rank(pool[j])!=rank||suit>=0&&(pool[j]&3)!=suit))j++;
                if(j==pool.Length)return null;
                hand.Five[i]=pool[j];pool[j]=-1;
            }
            return hand;
        }

        internal static string Compare(TexasShowdown winner,TexasShowdown me)
        {
            if(winner==null||me==null)return "亮牌不足，无法比较";
            if(winner.Value==me.Value)return "同为"+me.Title+"，最佳五张牌力相同，平局";
            bool mine=me.Value>winner.Value;
            var high=mine?me:winner;
            var low=mine?winner:me;
            string a=mine?"你":"对方",b=mine?"对方":"你";
            if(high.Kind!=low.Kind||high.Name!=low.Name)
                return a+"的"+high.Title+"胜过"+b+"的"+low.Title;
            int i=0;
            while(high.Rank(i)==low.Rank(i))i++;
            string part;
            switch(high.Kind){
                case 0:case 5:part="第 "+(i+1)+" 张牌";break;
                case 4:case 8:part="最高牌";break;
                case 6:part=i==0?"三条":"对子";break;
                case 2:part=i==0?"大对子":i==1?"小对子":"踢脚";break;
                default:part=i==0?(high.Kind==1?"对子":high.Name):high.Kind==7?"踢脚":"第 "+i+" 张踢脚";break;
            }
            string common=high.Title==low.Title?high.Title:high.Name;
            return "同为"+common+"，"+a+"的"+part+" "+high.Face(i)+" 胜过"+b+"的 "+low.Face(i);
        }
    }
}
