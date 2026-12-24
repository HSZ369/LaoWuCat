using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        static string Percent(int bp){return (bp/100.0).ToString("0.##",CultureInfo.InvariantCulture)+"%";}
        static void CenterScore(Canvas c,int value,int x)
        {
            var t=Num(c,value.ToString(),x,51,28,Ink);t.Width=30;t.TextAlignment=TextAlignment.Center;
        }
        void ArenaMatch(LanDuel d)
        {
            bool ready=d.Phase==DuelPhase.Confirm,finished=d.Phase==DuelPhase.Finished,
                showing=d.Phase==DuelPhase.Result||finished;
            DuelRound last=showing?d.Results[d.Results.Count-1]:null;
            Box(body,0,46,W,225,White,20);
            A(body,new Artwork(W,225,W,225,dc=>{
                dc.PushClip(new RectangleGeometry(new Rect(0,0,W,225),20,20));
                Art.Shape(dc,"M0 0 H218 L179 225 H0Z","#E0F5E9");
                Art.Shape(dc,"M223 0 H404 V225 H184Z","#FFEAD8");
                Art.Dot(dc,95,101,74,74,"#85FFFFFF");
                Art.Dot(dc,309,101,74,74,"#83FFFFFF");
                Art.Dot(dc,95,157,53,5,"#200C5940");
                Art.Dot(dc,309,157,53,5,"#20794523");
                TinyStar(dc,26,72,7,"#72C3A7");TinyStar(dc,380,58,8,"#FAB276");
                TinyStar(dc,160,129,6,White);TinyStar(dc,238,116,5,White);
                dc.Pop();
            }),0,46);
            if(ready){
                Chip(body,51,58,88,d.Ready?"我已准备":"我方",White,Green);
                Chip(body,265,58,88,d.PeerReady?"对方已准备":"对手",White,Alert);
            }else{
                for(int i=0;i<3;i++){
                    FishIcon(body,47+i*32,63,28,i<d.Mine);
                    FishIcon(body,329-i*32,63,28,i<d.Theirs);
                }
                CenterScore(body,d.Mine,155);CenterScore(body,d.Theirs,219);
                Box(body,200,65,4,4,Ink,2);Box(body,200,74,4,4,Ink,2);
            }
            for(int j=0;j<2;j++){
                bool mine=j==0;var side=mine?d.Me:d.Other;
                var pose=ready?6:showing?(last.Won==mine?26:20):mine&&d.Choice>=0?27:5;
                int x=mine?95:309;
                PetArt(body,x-66,79,132,side.Look,pose,s.Paused);
                L(body,(mine?"我 · ":"对方 · ")+side.Name,x-84,210,13,Ink,true,168,true);
                L(body,"战力 "+side.Power,x-73,234,12,mine?Green:Alert,true,146,true);
            }
            Box(body,181,127,42,42,Ink,21);
            var vs=Num(body,"VS",181,136,17,White);vs.TextAlignment=TextAlignment.Center;vs.Width=42;
            if(showing&&!s.Paused)FishFlight(body,last.Won);
            if(ready)MatchConfirm(d);
            else if(finished)MatchFinished(d);
            else if(showing)MatchOutcome(d,last);
            else ChooseMove(d);
        }
        void MatchConfirm(LanDuel d)
        {
            L(body,d.PeerReady?"对方准备好了":"找到对手啦",0,292,18,Ink,true,W,true);
            int baseChance=BattleRules.Chance(d.Me.Power,d.Other.Power,0,0);
            L(body,"双方同招时，你有 "+Percent(baseChance)+" 的机会抢到鱼干。",0,329,13,Sub,false,W,true);
            L(body,"突袭克佯攻     ·     格挡克突袭     ·     佯攻克格挡",0,360,12,Green,true,W,true);
            B(body,0,406,W,47,d.Ready?"等待对方确认…":"准备开战",d.Accept,Ink,White,14,15).IsEnabled=!d.Ready;
            L(body,"双方确认后开局，先拿到 3 条鱼干的一方获胜。",0,473,12,Sub,false,W,true);
        }
        void ChooseMove(LanDuel d)
        {
            bool locked=d.Choice>=0;
            L(body,"第 "+d.Round+" 回合",2,287,17,Ink,true);
            Chip(body,270,287,134,d.PeerLocked?"对方已锁定":"对方正在选招",d.PeerLocked?Mint:Faint,Green);
            for(int i=0;i<3;i++){
                int k=i;
                bool selected=locked&&d.Choice==i;
                var card=C(128,131);
                MovePicture(card,i,35,9,58);
                L(card,BattleRules.Moves[k],0,71,16,selected?White:Ink,true,128,true);
                L(card,selected?"已锁定":"克制"+BattleRules.Moves[(k+2)%3],0,100,12,selected?Mint:MoveInk[i],true,128,true);
                if(selected)I(card,"tick",98,12,17,Mint);
                var b=Tile(body,i*138,328,card,BattleRules.Moves[k],()=>d.Choose(k),selected?Ink:MoveWash[k],17);
                if(locked){b.IsEnabled=selected;b.IsHitTestVisible=false;b.Focusable=false;}
            }
            L(body,locked?"已选「"+BattleRules.Moves[d.Choice]+"」，等双方锁定后亮招。":"选定后不能更改。克制对方，胜率增加 25 个百分点。",0,477,12,Sub,false,W,true);
        }
        void MatchOutcome(LanDuel d,DuelRound last)
        {
            L(body,last.Won?"你抢到了鱼干！":"对方抢到了鱼干",0,285,18,last.Won?Green:Alert,true,W,true);
            Box(body,0,326,W,119,White,17);
            MovePicture(body,last.Mine,54,334,52);MovePicture(body,last.Theirs,298,334,52);
            L(body,"我 · "+BattleRules.Moves[last.Mine],0,394,13,Ink,true,160,true);
            L(body,"对方 · "+BattleRules.Moves[last.Theirs],244,394,13,Ink,true,160,true);
            int edge=BattleRules.Advantage(last.Mine,last.Theirs);
            Chip(body,159,346,86,edge==0?"招式相同":edge>0?"我方克制":"对方克制",edge<0?Peach:Soft,edge<0?Alert:Green);
            L(body,"我的胜率 "+Percent(last.Chance),124,390,12,Sub,false,156,true);
            L(body,"即将进入第 "+(d.Round+1)+" 回合…",0,470,13,Sub,false,W,true);
        }
        void MatchFinished(LanDuel d)
        {
            bool won=d.Mine>d.Theirs;
            L(body,won?"本局胜利！":"惜败，再接再厉",2,282,18,won?Green:Ink,true);
            L(body,"每回合我的胜率",240,287,12,Sub,false,161).TextAlignment=TextAlignment.Right;
            int cnt=d.Results.Count;
            for(int i=0;i<cnt;i++){
                var r=d.Results[i];
                double x=(W-((cnt-1)*81+76))*.5+81*i;
                Box(body,x,319,76,95,r.Won?Soft:Peach,12);
                L(body,"第 "+(i+1)+" 回合",x,325,10.5,Sub,false,76,true);
                L(body,r.Won?"胜":"负",x,341,16,r.Won?Green:Alert,true,76,true);
                L(body,BattleRules.Moves[r.Mine]+"·"+BattleRules.Moves[r.Theirs],x,368,11,Ink,true,76,true);
                L(body,Percent(r.Chance),x,387,11,Sub,false,76,true);
            }
            string note=!d.Active?"对方已离开或房间已到期，战绩已保留。":
                d.PeerReady?"对方想和你再来一局。":"招式从左到右依次为你和对方的选择。";
            L(body,note,0,423,12,Sub,false,W,true);
            if(!d.Active)B(body,0,457,W,45,"回到对战大厅",BackToArena);
            else{
                B(body,0,457,126,45,"离开房间",BackToArena,White,Ink);
                B(body,138,457,266,45,d.Ready?"等待对方同意…":"再来一局",d.Accept,Ink,White,13,14).IsEnabled=!d.Ready;
            }
        }
    }
}
