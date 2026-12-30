using System;
using System.Linq;
using System.Security.Cryptography;

namespace LaoWuCat
{
    internal static class CardRules
    {
        internal static readonly string[] Names={"斗地主","21 点","德州扑克","斗牛","长沙麻将","红中麻将"};
        // The six original ids are unchanged. New ids are part of the existing
        // invitation terms, so accepting another mode requires a new invitation.
        internal static int LandCode(int wild,bool uncapped)
        {
            if(wild<0||wild>2)throw new ArgumentOutOfRangeException("wild");
            return uncapped?8+wild:wild==0?0:5+wild;
        }
        internal static bool Advanced(int code){return code>=6&&code<=10;}
        internal static int Family(int code){return Advanced(code)?0:code;}
        internal static int Wild(int code){return code>=8&&code<=10?code-8:code==6?1:code==7?2:0;}
        internal static bool Uncapped(int code){return code>=8&&code<=10;}
        internal static string LandName(int code){return Wild(code)==1?"单癞子":Wild(code)==2?"天地癞子":"经典";}
        internal static string GameName(int code)
        {
            return Advanced(code)?LandName(code)+(Uncapped(code)?"不封倍":"斗地主"):Names[code];
        }
        // There are only thirteen four-card bombs, a rocket and a spring
        // possible in one deck. This is a numeric allocation bound, not a cap
        // on play. Never use 32-bit multiplication for these chip amounts.
        internal const int DeckMultiplier=3*(1<<15);
        internal static long LandExposure(int unit){return 2L*DeckMultiplier*Base(unit);}
        internal static long Exposure(int code,int unit,int size)
        {return Uncapped(code)?LandExposure(unit):Limit(Family(code),unit,size);}
        internal static long LandShare(int owner,long[] funds,long nominal)
        {
            return Math.Min(nominal,Math.Min(funds[owner]/2,Math.Min(funds[(owner+1)%3],funds[(owner+2)%3])));
        }
        internal static bool IsMahjong(int kind){return kind==4||kind==5;}
        internal const int MaxRecommendedUnit=5000,TopUnit=100000,MaxStake=40*TopUnit;
        internal static readonly int[] Units={0,10,50,100,500,1000,2000,MaxRecommendedUnit,10000,20000,50000,TopUnit};
        internal static int Fee(int unit){return unit/2;}
        internal static int Recommend(int kind,int size,long coins)
        {
            int best=0;
            foreach(int u in Units)if(u>0&&u<=MaxRecommendedUnit&&coins>=Need(kind,u,size)&&
                (best==0||coins>=3L*(Limit(kind,u,size)+Fee(u))))best=u;
            return best;
        }
        internal static bool Valid(int kind,int unit){return (kind>=0&&kind<Names.Length||Advanced(kind))&&Units.Contains(unit);}
        internal static int Max(int kind){return Family(kind)==0?3:kind==2?6:4;}
        internal static int Min(int kind){return IsMahjong(kind)?4:Family(kind)==0?3:2;}
        internal static int OpeningSeat(int size)
        {
            if(size<2||size>Max(2))throw new ArgumentOutOfRangeException("size");
            // Reject the high tail so each seat has exactly the same number of outcomes.
            int limit=256/size*size;
            using(var random=RandomNumberGenerator.Create()){
                var sample=new byte[1];
                do{random.GetBytes(sample);}while(sample[0]>=limit);
                return sample[0]%size;
            }
        }
        internal static int Base(int unit){return unit==0?2:unit;}
        internal static string Stakes(int unit){return unit==0?"友谊局":"底注 "+unit+" 币";}
        internal static int Limit(int kind,int unit,int size)
        {return (Family(kind)==0?24:kind==3?12*(size-1):40)*Base(unit);}
        internal static int Need(int kind,int unit,int size)
        {return unit==0?0:Fee(unit)+(Uncapped(kind)?6*unit:kind==1?unit:kind==2?unit*4:Limit(kind,unit,size));}
        internal static long Bring(int kind,int unit,int size,long coins)
        {
            long limit=Exposure(kind,unit,size);
            return unit==0?limit:coins<Need(kind,unit,size)?0:Math.Min(coins-Fee(unit),limit);
        }
        // Check room for the best possible result before a deal. In hold'em
        // all opposing stacks can go to the same player. The other limits
        // already include every counterparty or hand.
        internal static long Budget(int kind,int unit,int size,long coins,long capacity)
        {
            if(Uncapped(kind)&&unit!=0){
                long allowed=Math.Min(Bring(kind,unit,size,coins),capacity+Fee(unit));
                return allowed>=6L*unit?allowed:0L;
            }
            long upside=(kind==2?size-1:1)*(long)Limit(kind,unit,size)-Fee(unit);
            return unit!=0&&capacity<upside?0:Bring(kind,unit,size,coins);
        }
        internal static bool Fits(int kind,int unit,int size,long amount)
        {return amount>0&&Valid(kind,unit)&&size>=Min(kind)&&size<=Max(kind)&&amount<=Exposure(kind,unit,size)&&
                Bring(kind,unit,size,amount+Fee(unit))==amount;}
        internal static CardGame Create(int kind,int unit,long[] risk,int button,int seed=Int32.MinValue)
        {
            if(!Valid(kind,unit)||risk==null||risk.Length<Min(kind)||risk.Length>Max(kind)||
                risk.Any(x=>!Fits(kind,unit,risk.Length,x)))throw new ArgumentException("余额不足或座位数有误");
            int u=Base(unit);
            if(Family(kind)==0)return new CardLandlord(u,risk,button,seed,Wild(kind),Uncapped(kind));
            if(kind==1)return new CardBlackjack(u,risk,button,seed);
            if(kind==2)return new CardTexas(u,risk,button,seed);
            if(IsMahjong(kind))return new CardMahjong(u,risk,button,seed,kind==5);
            return new CardBull(u,risk,button,seed);
        }
        internal static string Signed(long v){return (v>0?"+":"")+v.ToString("N0");}
        internal static string Explain(int kind)
        {
            if(IsMahjong(kind))return MahjongRules.Summary(kind==5);
            switch(kind){
            case 0:return "三人各发 17 张，轮流叫 1 至 3 分，最高者当地主并拿 3 张底牌。地主先出，另两位农民合作。\n\n点击手牌选择或取消，同型同张数才能压过。可出单张、对子、三带、顺子、连对、飞机、四带二、炸弹和王炸等。顺子至少五张，不含 2 和王。连续两人不出时领出新牌。\n\n一位农民先打完，两位农民都赢。每份从底注 × 叫分开始，炸弹、王炸和春天翻倍，最多 12 倍。地主收付两份，农民各一份。";
            case 1:return "每位玩家单独对战电脑庄家。先下注再发牌，尽量接近 21 点，超过就输。A 算 1 或 11，花牌算 10。庄家不足 17 点继续要牌，软 17 停牌。\n\n开局同点对子可分牌一次。分 A 后各补一张即停。两张牌时可加倍并只补一张，余额须足够。分牌后先玩左手，再玩右手。\n\n起手未分牌的 21 点胜出赔 3 比 2，普通胜负按下注额结算，同点退回。双方都是天生 21 点则和局。";
            case 2:return "两张底牌配五张公共牌，任选最佳五张比大小。小盲为底注的一半，大盲为底注。每人最多带入 40 个大盲。翻牌前、翻牌、转牌、河牌各下注一轮。\n\n轮到你时可过牌、跟注、加注、全下或弃牌。加至指本轮下注后的总额。多人全下按边池分别结算。同牌平分，余数从庄位后顺序分配。\n\n从大到小依次为同花顺、四条、葫芦、同花、顺子、三条、两对、一对、高牌。A 可作最小顺子中的 1。";
            default:return "先抢庄。多人抢庄抽签决定，都不抢由首位坐庄。闲家选 1 至 3 倍后每人发 5 张。庄家与每位闲家单独比牌。\n\n点三张凑整十，再看另两张之和的个位，整十为牛牛。A 算 1，J、Q、K 算 10。直接亮牌也会自动找牛。\n\n五小牛、炸弹牛、五花牛依次最大，都是 4 倍。牛牛 3 倍，牛 7 至牛 9 为 2 倍，其他 1 倍。按赢家倍数结算。同型比最高牌，A 最小，黑桃、红桃、方块、梅花依次递减。";
            }
        }
    }
}
