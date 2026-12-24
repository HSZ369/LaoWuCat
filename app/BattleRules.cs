using System;
using System.Globalization;

namespace LaoWuCat
{
    // Snapshot for a match. Leaderboard totals are separate from combat stats.
    internal sealed class BattlePower
    {
        internal readonly int Total,Collection,Typing,Skins;
        internal readonly string NextTyping;

        internal BattlePower(int skins,int collection,int typing,int remaining)
        {
            Skins=skins;
            Collection=collection;
            Typing=typing;
            Total=BattleRules.Base+collection+typing;
            NextTyping=remaining==0?"打字战力已满":
                "再敲 "+remaining.ToString("N0",CultureInfo.InvariantCulture)+" 次 +1";
        }
    }

    internal static class BattleRules
    {
        internal const int Base=100,BonusCap=450,MaxPower=Base+2*BonusCap;
        internal const int TypingCap=5*BonusCap*BonusCap;

        // Stable point values keep an existing collection's score intact when
        // the catalogue grows. The 39 non-starters in 8.3.1 add up to 450.
        static readonly int[] SkinPoints={7,8,11,14,17};
        internal static int CollectionPoints(int rank)
        {
            if(rank<0||rank>=SkinPoints.Length)throw new ArgumentOutOfRangeException("rank");
            return SkinPoints[rank];
        }

        internal static BattlePower Power(PetState s)
        {
            if(s==null)throw new ArgumentNullException("s");
            int skins=0,collection=0;
            if(s.Inventory!=null)foreach(var cat in Catalog.Cats){
                if(!s.Owns(cat))continue;
                skins++;
                if(cat.Id=="orange"||cat.Id=="blue"||cat.Id=="lihua"||cat.IsFreeSkin)continue;
                collection+=CollectionPoints(cat.Rank);
            }
            // Point n unlocks at exactly 5*n*n lifetime releases. Bound the
            // input first so the next threshold always fits in a 32-bit int.
            int presses=(int)Math.Max(0L,Math.Min((long)TypingCap,s.Total));
            int typing=(int)Math.Sqrt(presses/5);
            int remaining=typing==BonusCap?0:5*(typing+1)*(typing+1)-presses;
            return new BattlePower(skins,Math.Min(collection,BonusCap),typing,remaining);
        }
    }
}
