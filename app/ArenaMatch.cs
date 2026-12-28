using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        void ArenaMatch(LanDuel d)
        {
            bool finished=d.Phase==DuelPhase.Finished;
            var beats=d.Fight.Beats;
            var last=beats[beats.Length-1];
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
            for(int j=0;j<2;j++){
                bool left=j==0,mine=d.Hosting==left;
                var side=mine?d.Me:d.Other;
                int x=left?95:309;
                int hp=left?last.LeftHp:last.RightHp;
                Chip(body,x-48,59,96,finished?"剩余生命  "+hp:mine?"我的猫":d.IsPractice?"陪练":"好友",White,left?Green:Alert);
                var look=side.Look;
                var cat=PetArt(body,x-66,79,132,look,5,s.Paused);
                cat.Pose(look.Skin,finished?(hp>0?26:16):1,left,look.Hat,look.Neck,look.Effect);
                L(body,(mine?"我 · ":d.IsPractice?"陪练 · ":"好友 · ")+side.Name,x-86,211,13,Ink,true,172,true);
                L(body,"战力 "+side.Power,x-73,234,12,left?Green:Alert,true,146,true);
            }
            Box(body,181,127,42,42,Ink,21);
            var vs=Num(body,"VS",181,136,17,White);vs.TextAlignment=TextAlignment.Center;vs.Width=42;
            if(!finished){
                L(body,"两只猫正在桌面交手",0,300,19,Ink,true,W,true);
                L(body,"猫咪会自己出招。你可以继续打字、点击和切换窗口。",0,341,12.5,Sub,false,W,true);
                B(body,0,394,W,48,"回到桌面观战",WatchFight,Ink,White,14,15);
                L(body,d.IsPractice?"本次对练不计入联机战绩。":"双方都看完后自动结算。中途退出不计战绩。",0,464,12,Green,false,W,true);
                return;
            }
            L(body,d.Won?"你的猫赢了！":"惜败，下次再战",1,284,18,d.Won?Green:Ink,true);
            int millis=0,hit=0,dodge=0,reply=0,block=0;
            foreach(var beat in beats){
                millis+=beat.DurationMs;
                if(beat.LeftAttacks!=d.Hosting){
                    if(beat.Defense==FightDefense.Dodge)dodge++;
                    if(beat.Defense==FightDefense.Counter)reply++;
                    if(beat.Defense==FightDefense.Guard)block++;
                }else if(beat.Defense==FightDefense.Hit||beat.Defense==FightDefense.Guard)hit++;
            }
            L(body,beats.Length+" 次交锋  ·  "+(millis/1000.0).ToString("0.0")+" 秒",208,289,12,Sub,false,193).TextAlignment=TextAlignment.Right;
            Box(body,0,323,W,83,White,15);
            string[] labels={"命中","格挡","闪避","反击"};
            int[] values={hit,block,dodge,reply};
            for(int j=0;j<4;j++){
                if(j>0)Box(body,101*j,343,1,43,Faint,0);
                L(body,"我方"+labels[j],101*j,334,12,Sub,false,101,true);
                L(body,values[j].ToString(),101*j,355,21,Ink,true,101,true);
            }
            string note=d.IsPractice?"单机对练不计战绩。再来一局会换一只猫。":
                !d.Active?"房间已关闭，本局战绩已保留。":d.PeerReady?"好友想再来一局。":"已记录战绩。双方同意后可再来一局。";
            L(body,note,0,419,12,Sub,false,W,true);
            if(!d.Active)B(body,0,455,W,45,"回到对战大厅",BackToArena);
            else{
                B(body,0,455,126,45,d.IsPractice?"结束对练":"离开房间",BackToArena,White,Ink);
                B(body,138,455,266,45,d.Ready?"等待好友同意…":"再来一局",delegate{
                    if(!GamesBlocked&&room==d)d.Accept();
                },Ink,White,13,14).IsEnabled=!GamesBlocked&&!d.Ready;
            }
        }
    }
}
