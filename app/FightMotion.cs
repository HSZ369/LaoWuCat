using System;
using System.Windows;

namespace LaoWuCat
{
    // A monitor's frame rate may change or a rendering callback may be skipped.
    // Sample from the shared clock. Never advance combat by a count of frames.
    internal sealed class FightMotion
    {
        internal const int Width=900,Height=400,Floor=358,Size=182;
        internal struct Actor
        {
            internal double X,Height,Lean,Speed;
            internal int Pose;
            internal Actor(double x,int pose){X=x;Pose=pose;Height=Lean=Speed=0;}
        }
        struct Mark
        {
            internal readonly double Left,Right;
            internal Mark(double centre,double gap){Left=centre-gap/2;Right=centre+gap/2;}
        }
        readonly Mark[] marks;
        readonly int[] starts;
        internal readonly AutoFight Fight;
        internal readonly int End,Length;
        internal Actor Left,Right;
        internal int LeftHP,RightHP,Damage,Beat,Elapsed;
        internal double LeftTrail,RightTrail,ContactX,ContactY,ImpactAge,Progress,Opacity,ReturnAge;
        internal FightBeat Current;
        internal bool Opening {get{return Elapsed<LanDuel.IntroMs;}}
        internal bool Finale {get{return Elapsed>=End;}}
        internal bool Reversal {get{return Current!=null&&Current.Defense==FightDefense.Counter;}}
        internal bool HurtLeft {get{return Current!=null&&Current.LeftAttacks==Reversal;}}
        internal bool LeftOnTop {get{return Current!=null&&(Current.LeftAttacks^(Reversal&&ReturnAge>=0));}}
        internal static double Sat(double x){return x<=0?0:x>=1?1:x;}
        internal static double Unit(double x,double a,double b){return Sat((x-a)/(b-a));}
        internal static double Ease(double t){return t*t*(3-2*t);}
        static double Curve(double t,double a,double b){return Ease(Unit(t,a,b));}
        static double Lerp(double a,double b,double u){return a+(b-a)*u;}
        static double Leap(double t){return 4*t*(1-t);}
        static int Run(double dist){return 8+((int)(Math.Abs(dist)/29)%4);}
        internal FightMotion(AutoFight fight)
        {
            Fight=fight;
            var beats=fight.Beats;
            marks=new Mark[beats.Length+1];
            starts=new int[beats.Length+1];
            marks[0]=new Mark(450,376);
            starts[0]=LanDuel.IntroMs;
            // Each pair of marks is shared by adjacent exchanges, including
            // misses and ripostes. Momentum changes both the gap and the lane.
            double shift=0;
            for(int i=0;i<beats.Length;i++){
                FightBeat b=beats[i];
                double dir=b.LeftAttacks?1:-1;
                if(b.Defense==FightDefense.Counter)dir=-dir;
                bool far=b.Defense!=FightDefense.Hit||b.Move==FightMove.Pounce;
                shift=Math.Max(-112,Math.Min(112,.56*shift+dir*(far?73:56)));
                marks[i+1]=new Mark(450+shift,(far?316:240)+i%3*17);
                starts[i+1]=starts[i]+b.DurationMs;
            }
            End=starts[beats.Length];Length=End+LanDuel.OutroMs;
            Seek(0);
        }
        internal void Seek(int ms)
        {
            Elapsed=Math.Min(Length,Math.Max(0,ms));
            Opacity=Math.Min(Unit(Elapsed,0,170),Unit(Length-Elapsed,0,300));
            Current=null;Damage=0;ImpactAge=ReturnAge=-1;Beat=0;
            LeftHP=RightHP=100;LeftTrail=RightTrail=100;
            if(Opening){
                Progress=Elapsed/(double)LanDuel.IntroMs;
                double q=Curve(Progress,0,.55);
                var actor=new Actor(Lerp(92,marks[0].Left,q),q<1?Run(170*q):Progress<.79?0:1);
                actor.Height=q<1?Math.Abs(Math.Sin(q*Math.PI*3))*4:0;
                actor.Speed=4*q*(1-q);
                Left=actor;Right=actor;Right.X=Width-actor.X;
                return;
            }
            int i=0;
            while(i<Fight.Beats.Length&&ms>=starts[i+1])i++;
            Beat=i;
            if(i>0){
                LeftHP=Fight.Beats[i-1].LeftHp;
                RightHP=Fight.Beats[i-1].RightHp;
                LeftTrail=LeftHP;RightTrail=RightHP;
            }
            if(Finale){
                Progress=Unit(ms,End,Length);
                Left=Finish(marks[i].Left,true,LeftHP>0);
                Right=Finish(marks[i].Right,false,RightHP>0);
                return;
            }
            var b=Current=Fight.Beats[i];
            Progress=(ms-starts[i])/(double)b.DurationMs;
            ImpactAge=(Progress-.48)*b.DurationMs;
            if(Reversal)ReturnAge=(Progress-.68)*b.DurationMs;
            double age=Reversal?ReturnAge:ImpactAge;
            Damage=LeftHP+RightHP-b.LeftHp-b.RightHp;
            if(age>=0){
                double trail=Curve(age,70,380);
                LeftTrail=Lerp(LeftHP,b.LeftHp,trail);RightTrail=Lerp(RightHP,b.RightHp,trail);
                LeftHP=b.LeftHp;RightHP=b.RightHp;
            }
            Exchange(b,marks[i],marks[i+1],i);
        }
        Actor Finish(double x,bool left,bool won)
        {
            var t=Progress;
            var cat=new Actor(x,won?(t<.10?0:t<.41?26:t<.66?27:6):(t<.18?15:16));
            if(won){
                cat.Height=39*Leap(Unit(t,.08,.33))+17*Leap(Unit(t,.34,.535));
                cat.Lean=(left?1:-1)*Math.Sin(10*t)*3.5;
            }
            return cat;
        }
        void Exchange(FightBeat beat,Mark start,Mark end,int index)
        {
            bool left=beat.LeftAttacks;
            double sign=left?1:-1;
            // Work in a local coordinate system increasing in the attack direction.
            double a0=left?start.Left:Width-start.Right, b0=left?start.Right:Width-start.Left;
            double a1=left?end.Left:Width-end.Right, b1=left?end.Right:Width-end.Left;
            bool miss=beat.Defense==FightDefense.Dodge,guard=beat.Defense==FightDefense.Guard;
            bool leap=beat.Move==FightMove.Pounce,rush=beat.Move==FightMove.Rush,bluff=beat.Move==FightMove.Feint;
            double t=Progress;
            double reach=leap?139:rush?146:114;
            double bAt=Math.Min(663,b0-20-(b0-a0)*.13),aAt=bAt-reach;
            double startRun=bluff?.245:rush?.18:.13;
            double wind=Curve(t,0,startRun);
            double push=Unit(t,startRun,.48);
            double aim=Lerp(a0-17*wind,aAt,Ease(push));
            double lift=Unit(t,.195,.558);
            double jump=leap?83*Leap(lift):rush?10*Leap(push):24*Leap(push);
            if(bluff)aim+=55*Leap(Unit(t,.012,.278));
            double x1=aim;
            double x2=Lerp(b0,bAt,Curve(t,.065,.37));
            double returnT=Reversal?.708:.541;
            double retreat=Unit(t,returnT,.965);
            double evade=Unit(t,.30,.645);
            double strike=Unit(t,.50,.68);
            double pushback=Unit(t,Reversal?.699:.513,Reversal?.89:.75);
            double flinch=Leap(pushback);
            if(miss)x2+=87*Ease(evade);
            if(Reversal){
                x1-=28*Ease(strike);
                x2-=((bAt-aAt)-104+31)*Ease(strike);
            }
            // Use a short hold on contact, then a quick recoil and a longer settle.
            double fast=1-Math.Pow(1-retreat,2.7);
            x1=Lerp(x1,a1,Reversal?fast:Ease(retreat));
            x2=Lerp(x2,b1,Reversal||miss?Ease(retreat):fast);
            if(!miss){
                if(Reversal)x1-=29*flinch;
                else x2+=(guard?11:33)*flinch;
            }
            var a=new Actor(x1,1);
            var b=new Actor(x2,1);
            if(push>0&&t<.43)a.Pose=Run(aim-a0);
            if(bluff&&t<.245)a.Pose=t<.12?26:14;
            if(leap&&t<.17||rush&&t<.15)a.Pose=14;
            if(t>=.426&&t<(Reversal?.587:.605))a.Pose=rush||leap?8:26;
            if(t>=.605&&t<.90)a.Pose=Run(x1-a1);
            if(t<.26)b.Pose=Run(b0-x2);
            a.Height=jump;
            a.Lean=leap?(-15+32*lift)*Leap(lift):7*Leap(push);
            if(t>=.419&&t<.61)a.Lean+=(rush?2:leap?4:13)*Leap(Unit(t,.419,.61));
            a.Speed=(rush?1.25:.82)*Leap(push);
            if(miss){
                b.Height=63*Leap(evade);b.Lean=-15*Leap(evade);b.Speed=-Leap(evade);
                if(t>.30&&t<.82)b.Pose=Run(x2-bAt);
                a.Lean+=11*Leap(Unit(t,.50,.74));
            }else if(Reversal){
                if(t>.358&&t<.565)b.Pose=14;
                if(t>=.565&&t<.79)b.Pose=26;
                b.Height=26*Leap(Unit(t,.54,.746));
                b.Lean=14*Leap(Unit(t,.57,.79));b.Speed=Leap(strike);
                if(t>.68){a.Lean=-17*flinch;a.Height+=24*flinch;if(t<.83)a.Pose=1;}
            }else{
                if(guard&&t>.29&&t<.70)b.Pose=14;
                b.Lean=-(guard?5:17)*flinch;b.Height=(guard?4:leap?30:19)*flinch;
                if(!guard&&t>.61&&t<.84)b.Pose=Run(b1-x2);
            }
            if(t>.93&&index==Fight.Beats.Length-1){
                if(Reversal)a.Pose=15;else b.Pose=15;
            }
            // Keep both shadows on the same ground line when either cat jumps.
            ContactX=Reversal&&ImpactAge>.2*beat.DurationMs-95?aAt+22:(aAt+bAt)*.5+(rush&&!Reversal?17:0);
            ContactY=Floor-(guard?46:leap&&!Reversal?66:rush&&!Reversal?38:54);
            a.Lean*=sign;b.Lean*=-sign;
            if(a.Pose==1&&index%3==0)a.Pose=2;
            if(b.Pose==1&&index%3==1)b.Pose=2;
            if(!left){a.X=Width-a.X;b.X=Width-b.X;ContactX=Width-ContactX;}
            Left=left?a:b;Right=left?b:a;
        }
    }
}
