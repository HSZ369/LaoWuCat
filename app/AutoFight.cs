using System;
using System.Collections.Generic;

namespace LaoWuCat
{
    internal enum FightMove { Swipe, Pounce, Rush, Feint }
    internal enum FightDefense { Hit, Guard, Dodge, Counter }

    internal sealed class FightBeat
    {
        internal readonly bool LeftAttacks;
        internal readonly int LeftHp,RightHp,DurationMs;
        internal readonly FightMove Move;
        internal readonly FightDefense Defense;

        internal FightBeat(bool left,FightMove move,FightDefense defense,int lh,int rh,int duration)
        {
            LeftAttacks=left;Move=move;Defense=defense;
            LeftHp=lh;RightHp=rh;DurationMs=duration;
        }
    }

    // Both clients use the host as left. Only the agreed seed and two power
    // snapshots affect a match. Animation timing and local inputs cannot alter it.
    internal sealed class AutoFight
    {
        internal readonly FightBeat[] Beats;
        internal bool LeftWon {get{return Beats[Beats.Length-1].LeftHp>0;}}

        sealed class Cat
        {
            internal readonly int Power;
            internal int Hp=100,Energy=74;
            internal FightMove? LastMove;
            internal FightDefense? LastDefense;
            internal Cat(int power){Power=power;}

            internal FightMove Choose(Cat foe,bool far,Random rng)
            {
                // Chase across open space, tap at close range, bait a guard.
                // Exhaustion favours cheaper attacks. A long recovery gives
                // the opponent openings to break a predictable sequence.
                int swipe=far?12:40,pounce=far?42:16,rush=far?32:17,feint=14;
                if(foe.LastDefense==FightDefense.Guard||foe.LastDefense==FightDefense.Counter)feint+=45;
                if(foe.LastDefense==FightDefense.Dodge)rush+=32;
                if(foe.Hp<=25||foe.Energy<25)pounce+=25;
                if(Energy<35){swipe+=36;pounce=0;}
                if(Energy<27)rush=0;
                if(LastMove==FightMove.Swipe)swipe/=2;
                if(LastMove==FightMove.Pounce)pounce/=2;
                if(LastMove==FightMove.Rush)rush/=2;
                if(LastMove==FightMove.Feint)feint/=2;
                int pick=rng.Next(swipe+pounce+rush+feint);
                if(pick<swipe)return FightMove.Swipe;
                if(pick<swipe+pounce)return FightMove.Pounce;
                return pick<swipe+pounce+rush?FightMove.Rush:FightMove.Feint;
            }

            internal FightDefense React(Cat foe,FightMove move,bool canDodge,bool finale,Random rng)
            {
                bool predicted=foe.LastMove==move,low=Energy<30;
                int counter=75+(predicted?65:0)+(move==FightMove.Rush?35:0);
                int dodge=115+(move==FightMove.Pounce?55:0)+(Hp<30?30:0);
                int guard=175+(move==FightMove.Swipe?50:0)+(Hp<=32?65:0);
                if(low){counter/=2;dodge/=2;}
                if(move==FightMove.Feint){counter/=2;guard/=3;}
                if(!canDodge||finale)dodge=0;
                if(finale)guard=0;
                int roll=rng.Next(1000);
                if(roll<counter)return FightDefense.Counter;
                if(roll<counter+dodge)return FightDefense.Dodge;
                if(roll<counter+dodge+guard)return FightDefense.Guard;
                return FightDefense.Hit;
            }
        }

        AutoFight(List<FightBeat> beats)
        {
            // Stretch rare short duels and pick up the pace after a long exchange.
            // Eight to seventeen beats keep each duration inside 1200..2100 ms.
            Beats=beats.ToArray();
            int min=(16000+Beats.Length-1)/Beats.Length,max=26000/Beats.Length;
            for(int i=0;i<Beats.Length;i++){
                FightBeat beat=Beats[i];
                int ms=Math.Max(min,Math.Min(max,beat.DurationMs));
                if(ms!=beat.DurationMs)
                    Beats[i]=new FightBeat(beat.LeftAttacks,beat.Move,beat.Defense,beat.LeftHp,beat.RightHp,ms);
            }
        }

        internal static AutoFight Create(int leftPower,int rightPower,int seed)
        {
            if(leftPower<BattleRules.Base||leftPower>BattleRules.MaxPower)throw new ArgumentOutOfRangeException("leftPower");
            if(rightPower<BattleRules.Base||rightPower>BattleRules.MaxPower)throw new ArgumentOutOfRangeException("rightPower");
            var rng=new Random(seed);
            var left=new Cat(leftPower);var right=new Cat(rightPower);
            var beats=new List<FightBeat>(17);
            // Standalone PRNG per match. Random treats opposite signed seeds as
            // equal, so use the sign to mirror opening initiative. Exchanging
            // unequal powers mirrors the whole fight for the same seed.
            bool leftAttacks=(rng.Next(2)==0)^(seed<0)^(leftPower>rightPower);
            bool far=true,follow=false,canDodge=true;
            for(int i=0;left.Hp>0&&right.Hp>0;i++){
                var a=leftAttacks?left:right;var b=leftAttacks?right:left;
                var move=a.Choose(b,far,rng);
                bool finale=i>=10;
                var defense=b.React(a,move,canDodge,finale,rng);
                bool counter=defense==FightDefense.Counter,miss=defense==FightDefense.Dodge;
                var source=counter?b:a;var target=counter?a:b;
                // A bounded power bonus uses the same units for normal hits
                // and counters. Random rounding lets even small gains matter.
                int difference=source.Power-target.Power;
                const int span=BattleRules.MaxPower-BattleRules.Base;
                int bonus=Math.Sign(difference)*((Math.Abs(difference)*2+rng.Next(span))/span);
                int impact=move==FightMove.Pounce?3:move==FightMove.Rush?2:move==FightMove.Feint?1:0;
                int damage=miss?0:defense==FightDefense.Guard?8+rng.Next(3):
                    (i<5?11:15)+(counter?0:impact)+rng.Next(4)+bonus;
                // At least five of the first ten beats connect for >=8.
                // Both cats then go all in for >=23, ending by beat 17.
                if(finale)damage=Math.Max(23,damage+7);
                // In a very one-sided opening the pressured cat braces, saving
                // enough stamina for the next exchange. No KO before beat 8.
                if(i<7)damage=Math.Min(damage,target.Hp-8*(7-i));
                target.Hp=Math.Max(0,target.Hp-damage);
                a.Energy=Math.Max(0,a.Energy-(move==FightMove.Pounce?35:move==FightMove.Rush?27:move==FightMove.Feint?15:9));
                b.Energy=Math.Min(100,b.Energy+(miss||counter?8:21));
                a.LastMove=move;b.LastDefense=defense;
                int duration=(move==FightMove.Pounce?1740:move==FightMove.Swipe?1380:1550)
                    +rng.Next(-65,66)+(counter?175:0);
                if(finale)duration=Math.Min(1700,duration);
                beats.Add(new FightBeat(leftAttacks,move,defense,left.Hp,right.Hp,duration));
                far=miss||counter||move==FightMove.Pounce||defense==FightDefense.Guard;
                canDodge=!miss;
                follow=!follow&&!miss&&!counter&&a.Energy>30&&rng.Next(100)<(move==FightMove.Rush?42:22);
                if(!follow)leftAttacks=!leftAttacks;
            }
            return new AutoFight(beats);
        }
    }
}
