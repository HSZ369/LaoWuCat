using System;
using System.Linq;

namespace LaoWuCat
{
    partial class Checks
    {
        static void CheckFightTimeline(int a,int b,int seed)
        {
            var first=AutoFight.Create(a,b,seed);
            var mirror=AutoFight.Create(b,a,seed);
            var replay=AutoFight.Create(a,b,seed);
            var beats=first.Beats;
            Check(beats.Length>=8&&beats.Length<=17&&beats.Length==replay.Beats.Length&&
                beats.Length==mirror.Beats.Length,"bounded deterministic beat count");
            int left=100,right=100,total=0;
            for(int i=0;i<beats.Length;i++){
                var x=beats[i];var y=replay.Beats[i];var z=mirror.Beats[i];
                Check(x.Move==y.Move&&x.Defense==y.Defense&&x.DurationMs==y.DurationMs&&
                    x.LeftAttacks==y.LeftAttacks&&x.LeftHp==y.LeftHp&&x.RightHp==y.RightHp,
                    "independent replay identical");
                if(a!=b)Check(x.LeftAttacks!=z.LeftAttacks&&x.LeftHp==z.RightHp&&x.RightHp==z.LeftHp&&
                    x.DurationMs==z.DurationMs&&x.Move==z.Move&&x.Defense==z.Defense,"swapped power symmetry");
                Check(x.DurationMs>=1200&&x.DurationMs<=2100,"beat pacing");
                total+=x.DurationMs;
                Check(left>0&&right>0&&x.LeftHp>=0&&x.RightHp>=0&&x.LeftHp<=left&&x.RightHp<=right,
                    "HP bounded with no beats after defeat");
                bool counter=x.Defense==FightDefense.Counter,dodge=x.Defense==FightDefense.Dodge;
                bool leftHurt=x.LeftAttacks==counter;
                Check((x.LeftHp<left)==(!dodge&&leftHurt)&&(x.RightHp<right)==(!dodge&&!leftHurt),
                    "contact, guard, dodge and counter damage the correct side");
                if((counter||dodge)&&i+1<beats.Length)
                    Check(beats[i+1].LeftAttacks!=x.LeftAttacks,"successful defense earns initiative");
                if(i>=2)Check(x.LeftAttacks!=beats[i-1].LeftAttacks||x.LeftAttacks!=beats[i-2].LeftAttacks,
                    "no three consecutive attacks");
                left=x.LeftHp;right=x.RightHp;
            }
            Check(total>=16000&&total<=26000,"duel pacing");
            Check((left==0)!=(right==0)&&first.LeftWon==(right==0),"single winner");
        }

        internal static void AutoFightTests()
        {
            RejectBattleInput(()=>AutoFight.Create(99,100,0));
            RejectBattleInput(()=>AutoFight.Create(1001,100,0));
            RejectBattleInput(()=>AutoFight.Create(100,int.MinValue,0));
            RejectBattleInput(()=>AutoFight.Create(100,int.MaxValue,0));
            foreach(int seed in new[]{int.MinValue,-1,0,1,int.MaxValue}){
                CheckFightTimeline(100,1000,seed);
                CheckFightTimeline(1000,1000,seed);
            }
            var random=new Random(811);
            for(int n=0;n<2000;n++)CheckFightTimeline(random.Next(100,1001),random.Next(100,1001),random.Next()*(n%2==0?-1:1));
            const int sample=20000;
            int[] actions=new int[4],defenses=new int[4];
            int last=0;
            foreach(int power in new[]{100,325,550,775,1000}){
                int wins=0,starts=0;
                for(int seed=0;seed<sample;seed++){
                    var fight=AutoFight.Create(power,100,seed);
                    if(fight.LeftWon)wins++;
                    if(fight.Beats[0].LeftAttacks==fight.LeftWon)starts++;
                    foreach(var beat in fight.Beats){
                        actions[(int)beat.Move]++;defenses[(int)beat.Defense]++;
                    }
                }
                double rate=wins/(double)sample;
                Check(wins>last,"power progression");
                if(power==100)Check(rate>.48&&rate<.52,"balanced equal power");
                if(power==1000)Check(rate>.65&&rate<.75,"novice retains a chance");
                Check(Math.Abs(starts/(double)sample-.5)<.02,"balanced initiative");
                Console.WriteLine("PASS AI cats {0} vs 100, {1} duels, left {2:P2}, opener {3:P2}",power,sample,rate,starts/(double)sample);
                last=wins;
            }
            Check(actions.All(v=>v>sample)&&defenses.All(v=>v>sample),"all four attacks and defenses in regular use");
        }
    }
}
