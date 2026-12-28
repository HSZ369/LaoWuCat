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
            Check(start.Total==100&&start.Collection==0&&start.Typing==0&&start.Skins==4&&
                start.NextTyping=="再敲 5 次 +1","starter skins counted once with no power bonus");
            s.Skin="round";s.Inventory["round"]=int.MaxValue;
            Check(BattleRules.Power(s).Total==100&&BattleRules.Power(s).Skins==4,
                "wearing or stacking the free round skin adds no power");
            foreach(var part in Catalog.All.Where(i=>i.Group!=0))s.Inventory[part.Id]=1;
            s.Inventory["unknown"]=1;s.Inventory["orange"]=int.MaxValue;
            s.Inventory["ink"]=-1;s.Inventory["sun"]=0;
            s.Today=700000;s.LegacyTicketCredit=750;s.Draws=92;s.Love=100;s.Gifts=15;
            Check(BattleRules.Power(s).Total==100,"only collected skins and lifetime count contribute");
            int sum=0,skins=4;
            foreach(var cat in Catalog.Cats.Where(i=>!s.Owns(i))){
                s.Give(cat);
                int points=new[]{7,8,11,14,17}[cat.Rank];
                sum+=points;skins++;
                var p=BattleRules.Power(s);
                Check(p.Skins==skins&&p.Collection==Math.Min(450,sum)&&p.Total==100+Math.Min(450,sum),"new skin value "+cat.Id);
                s.Skin=cat.Id;s.Give(cat);
                Check(BattleRules.Power(s).Total==p.Total,"duplicates and equipment "+cat.Id);
            }
            Check(sum==696&&skins==67&&BattleRules.Power(s).Total==550,"63 non-starters retain the 450 collection cap");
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
            Check(start.Total==100&&start.Skins==4,"pre-match power is immutable");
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
            Console.WriteLine("PASS 450 typing thresholds, 67 skin IDs, 500 draws and "+fusions+" fusions");
        }

        internal static void BattleRuleTests()
        {
            BattlePowerChecks();
            RejectBattleInput(()=>BattleRules.CollectionPoints(5));
        }
    }
}
