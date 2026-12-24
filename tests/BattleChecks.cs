using System;
using System.Globalization;
using System.Linq;

namespace LaoWuCat
{
    partial class Checks
    {
        static void RejectBattleInput(Action attempt)
        {
            bool rejected=false;
            try{attempt();}catch(ArgumentOutOfRangeException){rejected=true;}
            Check(rejected,"invalid duel input rejected");
        }

        static void BattlePowerChecks()
        {
            var s=new PetState();
            var start=BattleRules.Power(s);
            Check(start.Total==100&&start.Collection==0&&start.Typing==0&&start.Skins==3&&
                start.NextTyping=="再敲 5 次 +1","starter skins counted once with no power bonus");
            foreach(var part in Catalog.All.Where(i=>i.Group!=0))s.Inventory[part.Id]=1;
            s.Inventory["unknown"]=1;s.Inventory["orange"]=int.MaxValue;
            s.Inventory["ink"]=-1;s.Inventory["sun"]=0;
            s.Today=700000;s.LegacyTicketCredit=750;s.Draws=92;s.Love=100;s.Gifts=15;
            Check(BattleRules.Power(s).Total==100,"only collected skins and lifetime count contribute");
            int sum=0,skins=3;
            foreach(var cat in Catalog.Cats.Where(i=>!s.Owns(i))){
                s.Give(cat);
                int points=new[]{7,8,11,14,17}[cat.Rank];
                sum+=points;skins++;
                var p=BattleRules.Power(s);
                Check(p.Skins==skins&&p.Collection==sum&&p.Total==100+sum,"new skin value "+cat.Id);
                s.Skin=cat.Id;s.Give(cat);
                Check(BattleRules.Power(s).Total==p.Total,"duplicates and equipment "+cat.Id);
            }
            Check(sum==450&&skins==42&&BattleRules.Power(s).Total==550,"all 39 earned skins sum to 450");
            for(int n=1;n<=450;n++){
                s.Total=5*n*n-1;
                var before=BattleRules.Power(s);
                Check(before.Typing==n-1&&before.NextTyping=="再敲 1 次 +1","typing threshold minus one");
                s.Total++;
                var after=BattleRules.Power(s);
                string expected=n==450?"打字战力已满":"再敲 "+(10*n+5).ToString("N0",CultureInfo.InvariantCulture)+" 次 +1";
                Check(after.Typing==n&&after.NextTyping==expected&&after.Total==550+n,"typing threshold");
            }
            s.Total=long.MaxValue;
            Check(BattleRules.Power(s).Total==1000,"cap handles long maximum");
            s.Total=long.MinValue;
            Check(BattleRules.Power(s).Total==550,"negative data has no typing bonus");
            Check(start.Total==100&&start.Skins==3,"pre-match power is immutable");
            s=new PetState{Total=500000};
            var rewards=new Rewards(s,new Random(810));
            int fusions=0;
            for(int draw=0;draw<500;draw++){
                var a=BattleRules.Power(s);
                Check(rewards.Draw(1).Length==1&&BattleRules.Power(s).Total>=a.Total,"draw cannot reduce power");
                for(int rank=0;rank<4;rank++){
                    if(rewards.Available(rank)<3)continue;
                    var b=BattleRules.Power(s);
                    var slot=rewards.Fill(rank,new Item[0]);
                    Check(rewards.Fuse(slot)!=null&&BattleRules.Power(s).Total>=b.Total,"fusion cannot reduce power");
                    fusions++;
                }
            }
            Check(fusions>0,"real duplicate skins fused");
            Console.WriteLine("PASS 450 typing thresholds, 42 skin IDs, 500 draws and "+fusions+" fusions");
        }

        // Random independent moves have equal numbers of counters and losses.
        // For a given round probability p, the winner of a first-to-three duel
        // is the player with >=3 wins in five hypothetical rounds.
        static double DuelWinRate(double p)
        {
            return p*p*p*(10-15*p+6*p*p);
        }

        static double SimulateDuels(int power,int foePower,int games,int seed)
        {
            var random=new Random(seed);
            int wins=0;
            for(int i=0;i<games;i++){
                int left=0,right=0;
                while(left<BattleRules.TargetWins&&right<BattleRules.TargetWins){
                    if(BattleRules.Wins(power,foePower,random.Next(3),random.Next(3),random.Next(10000)))left++;
                    else right++;
                }
                if(left>right)wins++;
            }
            return wins/(double)games;
        }

        internal static void BattleRuleTests()
        {
            BattlePowerChecks();
            Check(BattleRules.Moves.SequenceEqual(new[]{"突袭","格挡","佯攻"})&&BattleRules.TargetWins==3,"duel choices and length");
            int[,] expected={{0,-1,1},{1,0,-1},{-1,1,0}};
            for(int i=0;i<3;i++)for(int j=0;j<3;j++){
                Check(BattleRules.Advantage(i,j)==expected[i,j],"counter matrix");
                Check(BattleRules.Chance(550,550,i,j)==5000+2500*expected[i,j],"equal power matchup");
                int previous=0;
                for(int d=-900;d<=900;d++){
                    int a=100+Math.Max(0,d),b=100+Math.Max(0,-d);
                    int chance=BattleRules.Chance(a,b,i,j);
                    Check(chance>=previous&&chance>=1700&&chance<=8300,"bounded monotone odds");
                    Check(chance+BattleRules.Chance(b,a,j,i)==10000,"symmetric matchup");
                    Check(BattleRules.Wins(a,b,i,j,chance-1)&&!BattleRules.Wins(a,b,i,j,chance),"roll boundary");
                    Check(!BattleRules.Wins(b,a,j,i,10000-chance)&&BattleRules.Wins(b,a,j,i,9999-chance),"mirrored decision");
                    previous=chance;
                }
            }
            RejectBattleInput(()=>BattleRules.Chance(99,100,0,1));
            RejectBattleInput(()=>BattleRules.Chance(100,1001,0,1));
            RejectBattleInput(()=>BattleRules.Chance(int.MaxValue,int.MinValue,0,1));
            RejectBattleInput(()=>BattleRules.Advantage(3,2));
            RejectBattleInput(()=>BattleRules.Advantage(0,-1));
            RejectBattleInput(()=>BattleRules.Wins(100,100,0,1,-1));
            RejectBattleInput(()=>BattleRules.Wins(100,100,0,1,10000));
            RejectBattleInput(()=>BattleRules.CollectionPoints(5));
            Check(BattleRules.Chance(100,1000,1,0)==6700,"countering beats the largest possible power gap");
            Check(DuelWinRate(.58)>.60&&DuelWinRate(.58)<.65,"first-to-three target odds");
            foreach(int power in new[]{100,325,550,775,1000}){
                double mean=BattleRules.Chance(power,100,0,0)/10000.0;
                double theoretical=DuelWinRate(mean);
                double observed=SimulateDuels(power,100,100000,power+810);
                Check(Math.Abs(theoretical-observed)<.006,"seeded duel win rate");
                Console.WriteLine("PASS "+power+" vs 100, 100000 duels: "+observed.ToString("P3")+
                    ", expected "+theoretical.ToString("P3"));
            }
        }
    }
}
