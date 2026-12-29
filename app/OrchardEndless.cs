using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        long orchardBanked;
        static long OrchardNextWave(PlayBook p){return p.EndlessDone==long.MaxValue?long.MaxValue:p.EndlessDone+1;}
        static long OrchardAdd(long banked,int score){return banked>long.MaxValue-score?long.MaxValue:banked+score;}
        static string OrchardNumber(long value)
        {
            if(value<1000000)return F(value);
            if(value<100000000)return (value/10000m).ToString("0.#",CultureInfo.InvariantCulture)+"万";
            if(value<1000000000000L)return (value/100000000m).ToString("0.#",CultureInfo.InvariantCulture)+"亿";
            return value.ToString("0.##E+0",CultureInfo.InvariantCulture);
        }
        static bool OrchardRecordEndless(PlayBook p,GardenGame g,string snapshot)
        {
            if(!p.UnlockedEndless||!g.Endless||g.Wave!=OrchardNextWave(p)||g.Over&&!g.Won)return false;
            // The board and the lifetime totals are committed together. Reopening
            // the results screen must never add a completed round a second time.
            if(g.Won){
                var previous=GardenGame.Load(p.EndlessBoard);
                if(previous==null||previous.Id!=g.Id||previous.Wave!=g.Wave||previous.Over)return false;
                p.EndlessScore=OrchardAdd(p.EndlessScore,g.Score);
                p.EndlessDone=g.Wave;
            }
            p.EndlessBoard=snapshot;
            p.EndlessChain=Math.Max(p.EndlessChain,g.BestChain);
            return true;
        }
        void OrchardEndlessButton(Canvas c,PlayBook p)
        {
            bool open=p.UnlockedEndless;
            var chip=C(143,44);
            if(open)L(chip,"∞",19,4,22,"#FFE7A7",true);
            else I(chip,"lock",21,14,15,"#657771");
            L(chip,"无限模式",44,12,13,open?White:"#53695F",true,76,true);
            Tile(c,261,396,chip,"无限模式",OrchardEndlessOffer,open?"#27675A":"#E8EEE8",13).ToolTip=
                open?"不限步数  ·  第 "+F(OrchardNextWave(p))+" 轮":"通过全部 72 关即可解锁";
        }
        void OrchardEndlessOffer()
        {
            if(GamesBlocked||host.Closed)return;
            var p=s.Play;
            if(!p.UnlockedEndless){
                int passed=p.Stars.Count(x=>x>0);
                var gate=Dialog("无限模式",300);
                Box(gate,20,60,352,103,"#E0F4E6",17);
                L(gate,"通关主线，开启无限花园",37,71,17,Ink,true);
                L(gate,"已通过 "+passed+" / 72 关   ·   每关至少一星",37,104,13,Green,true);
                Bar(gate,37,136,314,7,passed/72.0,Green,"#C2DFD4");
                Paragraph(gate,"步数不限，目标和障碍每轮变化。保留累计得分和最高连锁，随时回来接着玩。",24,176,348,13,Sub);
                B(gate,20,238,352,44,"知道了",Dismiss,Ink,White);
                return;
            }
            long wave=OrchardNextWave(p);
            var g=GardenGame.Load(p.EndlessBoard);
            bool resume=g!=null&&g.Endless&&!g.Over&&g.Wave==wave;
            if(!resume)g=GardenGame.EndlessNew(wave,orchardSeeds.Next());
            var c=Dialog("无限模式",426);
            Chip(c,127,18,81,g.StageInfo.Theme,"#DCF5E7",Green);
            L(c,"第 "+OrchardNumber(wave)+" 轮   "+g.StageInfo.Name,20,60,20,Ink,true,352);
            L(c,(resume?"继续上次的棋盘":"本轮目标")+"    ·    步数不限    ·    每轮补足三件道具",21,100,13,Sub,true,352);
            OrchardGoals(c,g.Goals,135);
            Box(c,21,222,350,80,"#E2F5EA",15);
            string[] values={OrchardNumber(p.EndlessDone),OrchardNumber(OrchardAdd(p.EndlessScore,g.Score)),F(p.EndlessChain)};
            string[] labels={"已过轮数","累计得分","最高连锁"};
            for(int i=0;i<3;i++){
                int left=22+116*i;
                if(i>0)Box(c,left,242,1,40,"#C3E4D0",0);
                L(c,values[i],left,232,18,Ink,true,115,true);
                L(c,labels[i],left,263,12,Green,true,115,true);
            }
            L(c,"每步自动保存，不影响主线、每日挑战或游戏币。",20,318,12,Sub,false,352,true);
            B(c,20,362,116,44,"返回",Dismiss,Soft,Green,13,14);
            B(c,145,362,227,44,resume?"继续本轮":"开始本轮",delegate{Dismiss();OrchardEnterEndless(g);},Ink,White,13,15);
        }
        void OrchardEnterEndless(GardenGame g)
        {
            if(GamesBlocked||host.Closed||g==null||!g.Endless||g.Over||!s.Play.UnlockedEndless||g.Wave!=OrchardNextWave(s.Play))return;
            orchardDaily=false;orchardGame=g;
            if(!OrchardSave()){OrchardMap();Toast("新棋盘未保存，原有进度已保留");return;}
            Build();
        }
        void OrchardReroll()
        {
            long wave=orchardGame.Wave;
            Ask("更换本轮棋盘？","本轮的分数和目标进度将清空。已通过轮次的分数与最高连锁会保留。","确认更换",delegate{
                OrchardEnterEndless(GardenGame.EndlessNew(wave,orchardSeeds.Next()));
            });
        }
        void OrchardEndlessResult(GardenGame g)
        {
            var p=s.Play;var c=body;
            Box(c,0,0,404,510,White,20,Faint);
            A(c,new Artwork(404,114,404,114,d=>OrchardInk.Landscape(d,g.StageInfo.Chapter-1)),0,0);
            L(c,"无限模式   /   "+g.StageInfo.Name,18,16,13,"#C8F9D8",true);
            L(c,"第 "+OrchardNumber(g.Wave)+" 轮完成",16,39,23,White,true,290);
            L(c,"进度已保存",18,80,12,"#D0F5DB",true);
            Box(c,17,133,370,111,"#E4F5E8",17);
            L(c,"本轮  +"+F(g.Score)+" 分",27,146,15,Green,true,350,true);
            L(c,"累计 "+F(p.EndlessScore)+" 分",22,171,p.EndlessScore<1000000000?24:17,Ink,true,360,true);
            L(c,"本轮 "+g.BestChain+" 连锁    ·    历史最高 "+p.EndlessChain+" 连锁",25,211,13,Green,true,354,true);
            var goals=A(c,C(392,73),6,265);OrchardGoals(goals,g.Goals,0);
            L(c,"下一轮会刷新棋盘、目标和道具。步数依然不限。",16,355,13,Sub,true,372,true);
            B(c,17,398,370,39,"回到地图",OrchardMap,Soft,Ink);
            B(c,17,447,370,46,"下一轮   ·   第 "+OrchardNumber(OrchardNextWave(p))+" 轮",delegate{
                OrchardEnterEndless(GardenGame.EndlessNew(OrchardNextWave(p),orchardSeeds.Next()));
            },Ink,White,15,16);
        }
    }
}
