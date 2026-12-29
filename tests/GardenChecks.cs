using System;
using System.Linq;
using System.Collections.Generic;

namespace LaoWuCat
{
    internal static class GardenChecks
    {
        static int checks;
        static void Check(bool ok,string name)
        {
            if(!ok)throw new Exception("消消乐 / "+name);
            checks++;
        }

        // A recorded winning seed for each stage. The solver only sees the
        // first wave. It gets no tools and no look-ahead into the refill.
        static readonly int[] witnesses={
            1,1,1,2,0,0,0,3,0,1,1,0,
            0,2,2,3,4,0,0,0,3,0,7,7,
            1,2,2,4,0,1,0,0,1,0,0,3,
            5,3,2,2,0,3,2,4,3,3,2,1,
            1,2,1,1,4,3,0,11,1,3,5,3,
            7,1,1,9,6,4,0,8,5,0,7,14,
        };

        internal static void Run()
        {
            checks=0;
            StagesAndProgress();
            SpecialShapes();
            PairsAndTools();
            Recovery();
            EndlessRounds();
            Console.WriteLine("PASS Garden "+checks+" checks, 72 three-star wins, unlimited rounds, combinations, recovery");
        }

        static bool Same(GardenTile a,GardenTile b)
        {
            return a.Color==b.Color&&a.Special==b.Special&&a.Dew==b.Dew&&a.Box==b.Box;
        }
        static bool Same(GardenTile[] a,GardenTile[] b)
        {
            if(a.Length!=b.Length)return false;
            for(int i=0;i<a.Length;i++)if(!Same(a[i],b[i]))return false;
            return true;
        }
        static void ValidBoard(GardenGame g)
        {
            int dew=0,box=0;
            for(int i=0;i<64;i++){
                GardenTile t=g.Board[i];int c=t.Color;
                Check(t.Box>=0&&t.Box<=2&&t.Dew>=0&&t.Dew<=2&&t.Box*t.Dew==0&&t.Special>=0&&t.Special<=4,"格子范围");
                Check(t.Box>0?t.Color==-1&&t.Special==0:t.Special==4?t.Color==-1:c>=0&&c<g.StageInfo.Colors,"棋子范围");
                Check(c<0||i%8<2||g.Board[i-1].Color!=c||g.Board[i-2].Color!=c,"静态棋盘无横三");
                Check(c<0||i<16||g.Board[i-8].Color!=c||g.Board[i-16].Color!=c,"静态棋盘无竖三");
                dew+=t.Dew;box+=t.Box;
            }
            foreach(var z in g.Goals){
                Check(z.Left>=0&&z.Left<=z.Target,"目标进度范围");
                if(z.Kind==6)Check(z.Left==dew,"剩余露珠层数");
                if(z.Kind==7)Check(z.Left==box,"剩余木箱层数");
                if(z.Kind==9)Check(z.Left==Math.Max(0,z.Target-g.Score),"积分目标");
            }
            Check(g.Won==g.Goals.All(z=>z.Left==0),"通关状态");
            Check(g.Over==(g.Won||!g.Endless&&g.Moves==0),"结束状态");
            Check(g.Endless?g.Stars==0:(g.Stars>0)==g.Won&&g.Stars<=3,"通关星级");
        }

        static void Frames(GardenGame game,GardenTile[] before,GardenTurn turn)
        {
            int chain=0,points=0;
            Check(turn.Valid&&turn.Frames.Length>0,"动作包含动画帧");
            foreach(var f in turn.Frames){
                Check(f.Board.Length==64&&f.From.Length==64&&f.Goals.Length==game.Goals.Length,"完整帧");
                Check(f.Hit.Distinct().Count()==f.Hit.Length&&f.Fired.Distinct().Count()==f.Fired.Length,"每波只命中一次");
                Check(f.Fired.All(i=>f.Hit.Contains(i)),"特效位置");
                for(int i=0;i<64;i++){
                    var tile=f.Board[i];
                    if(f.Kind==1){
                        if(!f.Hit.Contains(i))Check(Same(tile,before[i]),"消除不碰别处");
                        else{
                            Check(tile.Dew==Math.Max(0,before[i].Dew-1),"露珠最多一层");
                            Check(tile.Box==Math.Max(0,before[i].Box-1),"木箱最多一层");
                        }
                    }else{
                        Check(tile.Dew==before[i].Dew&&tile.Box==before[i].Box,"地板固定");
                        int j=f.From[i];
                        if(j>=0){
                            Check(j<64&&tile.Color==before[j].Color&&tile.Special==before[j].Special,"移动来源");
                            if(f.Kind==2){
                                Check(j<=i&&j%8==i%8,"垂直重力");
                                for(int k=j;k<i;k+=8)Check(before[k].Box==0,"不穿箱");
                            }
                        }else Check(f.Kind==2&&tile.Color>=0&&tile.Special==0,"新棋填充");
                    }
                }
                if(f.Kind==1)chain++;
                Check(f.Chain==chain,"连锁帧序");
                points+=f.Points;before=f.Board;
            }
            Check(Same(game.Board,before)&&game.Board!=before,"尾帧与终盘独立一致");
            Check(chain==turn.Chain&&points==turn.Points,"分数和连锁合计");
        }

        static void StagesAndProgress()
        {
            var names=new HashSet<string>();
            int completed=0,played=0;
            for(int level=1;level<=GardenGame.Count;level++){
                var s=GardenGame.Stage(level);
                Check(names.Add(s.Name)&&s.Chapter==(level-1)/12+1&&s.Level==level&&s.Theme.Length>0,"章节与唯一关卡名");
                Check(s.Layout.Length==64&&s.Layout.Substring(0,16).IndexOfAny(new[]{'x','X'})<0,"合法开局空间");
                Check(s.Colors>=4&&s.Colors<=6&&s.Moves>0&&s.TwoStars>0&&s.ThreeStars>s.TwoStars,"步数与评分");
                Check(s.Goals.Length>=1&&s.Goals.Length<=3&&s.Goals.Select(z=>z.Kind).Distinct().Count()==s.Goals.Length,"目标种数");
                foreach(var z in s.Goals)
                    Check(z.Target>0&&z.Target==z.Left&&z.Kind>=0&&z.Kind<=9&&(z.Kind>=6||z.Kind<s.Colors),"目标可达");
                var g=GardenGame.New(level,witnesses[level-1]);
                Check(!g.Endless&&g.Wave==0,"主线关卡保留原有计步");
                ValidBoard(g);
                while(!g.Over){
                    var start=(GardenTile[])g.Board.Clone();
                    int score=g.Score,moves=g.Moves;
                    var h=g.Hint();
                    Check(Same(g.Board,start)&&h.Length==2&&g.CanSwap(h[0],h[1]),"推荐合法且不改盘");
                    Check(g.CanSwap(h[1],h[0]),"交换合法性对称");
                    GardenTurn turn=g.Swap(h[0],h[1]);
                    Check(g.Moves==moves-1&&g.Score==score+turn.Points&&g.BestChain>=turn.Chain,"消耗一步且得分");
                    Frames(g,start,turn);
                    ValidBoard(g);
                    played++;
                }
                Check(g.Won&&g.Stars==3&&g.Tools.All(n=>n==1),"三星见证关卡 "+level);
                string end=g.Save();var loaded=GardenGame.Load(end);
                Check(loaded!=null&&loaded.Save()==end&&loaded.Over&&loaded.Won&&loaded.Id==g.Id,"过关存档");
                Check(g.Hint().Length==0&&!g.Swap(0,1).Valid&&!g.Use(1).Valid&&g.Save()==end,"终局不可重复操作");
                completed++;
            }
            Check(completed==72&&played>=completed,"全部关卡覆盖");
        }

        // Controlled boards isolate each first-wave shape without requiring
        // chance alignments, and allow checking the snapshots before gravity.
        static GardenGame Plain(int seed=1)
        {
            var g=GardenGame.New(37,seed);
            for(int i=0;i<64;i++)g.Board[i]=new GardenTile{Color=1+(i%8+i/8*2)%4};
            return g;
        }
        static GardenFrame Shape(params int[] reds)
        {
            var g=Plain();
            foreach(int i in reds)g.Board[i].Color=0;
            var t=g.Swap(35,27);
            Check(t.Valid&&t.Frames[0].Kind==0&&t.Frames[1].Kind==1,"造型合法");
            return t.Frames[1];
        }
        static void SpecialShapes()
        {
            var f=Shape(35,26,28);
            Check(f.Hit.Length==3&&f.Board[27].Empty,"普通横三");
            f=Shape(35,26,28,29);
            Check(f.Hit.Length==4&&f.Board[27].Special==1,"横四");
            f=Shape(35,19,11,28,29);
            Check(f.Hit.Length==5&&f.Board[27].Special==3,"转角炸弹");
            f=Shape(35,19,11,26,28);
            Check(f.Hit.Length==5&&f.Board[27].Special==3,"T形炸弹");
            f=Shape(35,25,26,28,29);
            Check(f.Hit.Length==5&&f.Board[27].Special==4&&f.Board[27].Color==-1,"五连彩虹");
            f=Shape(35,25,26,28,29,19,11);
            Check(f.Hit.Length==7&&f.Board[27].Special==4,"长线优先");
            var g=Plain();
            foreach(int i in new[]{26,11,19,35})g.Board[i].Color=0;
            f=g.Swap(26,27).Frames[1];
            Check(f.Hit.Length==4&&f.Board[27].Special==2,"竖四");
            g=Plain();foreach(int i in new[]{26,11,19,35,43})g.Board[i].Color=0;
            f=g.Swap(26,27).Frames[1];
            Check(f.Hit.Length==5&&f.Board[27].Special==4,"竖五");
            for(int seed=-32;seed<32;seed++){
                g=GardenGame.New(1,seed);
                var h=g.Hint();
                Check(h[0]==10&&h[1]==2,"首关教程提示");
                f=g.Swap(h[0],h[1]).Frames[1];
                Check(f.Hit.Length==4&&f.Board[2].Special==1,"首关稳定作出横线");
            }
        }

        static GardenFrame Pair(int p,int q,int a=26,int b=27)
        {
            var g=Plain();
            g.Board[a].Special=p;g.Board[b].Special=q;
            if(p==4)g.Board[a].Color=-1;
            if(q==4)g.Board[b].Color=-1;
            var t=g.Swap(a,b);
            Check(t.Valid&&t.Frames[1].Fired.Contains(b),"双特效主动交换");
            return t.Frames[1];
        }
        static void PairsAndTools()
        {
            Check(Pair(1,1).Hit.Length==15&&Pair(2,1).Hit.Length==15,"线与线");
            Check(Pair(1,3).Hit.Length==39&&Pair(3,2).Hit.Length==39,"线与炸弹");
            Check(Pair(3,3).Hit.Length==25&&Pair(3,3,0,1).Hit.Length==12,"双炸弹与边界");
            Check(Pair(4,4).Hit.Length==64,"双彩虹全清");
            Check(Pair(4,0).Hit.Length==17,"彩虹消同色");
            Check(Pair(4,1).Fired.Length==17&&Pair(4,3).Fired.Length==17,"彩虹传播特效");
            var g=Plain();
            g.Board[27]=new GardenTile{Box=2,Color=-1};g.Board[26].Dew=2;
            g.Board[29].Special=2;g.Board[37].Special=3;g.Board[38]=new GardenTile{Color=-1,Special=4};
            var starting=(GardenTile[])g.Board.Clone();
            var t=g.Use(2,27);var f=t.Frames[0];
            Check(t.Valid&&g.Moves==g.StageInfo.Moves&&g.Tools[2]==0&&!g.Use(2,27).Valid,"十字一次且不耗步");
            Check(f.Hit.Length>15&&f.Fired.Length==3&&f.Board[27].Box==1&&f.Board[26].Dew==1,"连环引爆且只损一层");
            Frames(g,starting,t);
            Check(g.Use(0,27).Valid&&g.Tools[0]==0&&!g.Use(0,25).Valid,"铲子一次");
            g=Plain();g.Board[0].Special=1;g.Board[3].Special=2;g.Board[35].Special=3;
            f=g.Use(0,0).Frames[0];
            Check(f.Fired.Length==3&&f.Hit.Contains(43),"小铲连锁");
            g=Plain();g.Board[26]=new GardenTile{Color=-1,Box=2};
            f=g.Use(0,26).Frames[0];
            Check(f.Hit.Length==1&&f.Board[26].Box==1,"小铲敲箱");
            g=Plain();g.Board[26]=new GardenTile{Color=-1,Box=2};g.Board[27].Dew=2;g.Board[12].Special=3;
            starting=(GardenTile[])g.Board.Clone();
            t=g.Use(1);
            Check(t.Valid&&t.Shuffled&&t.Points==0&&t.Chain==0&&g.Moves==g.StageInfo.Moves&&!g.Use(1).Valid,"重排不耗步不刷分");
            Check(g.Board[26].Box==2&&g.Board[27].Dew==2&&g.Board.Count(a=>a.Special==3)==1,"地形与特效保留");
            Check(g.Hint().Length==2&&!Same(g.Board,starting),"重排后有路可走");
            Frames(g,starting,t);
            bool auto=false;
            for(int seed=0;!auto&&seed<64;seed++){
                g=Plain(seed);
                t=g.Use(0,0);
                if(!t.Shuffled)continue;
                auto=true;
                Check(t.Frames.Last().Kind==3&&g.Tools[1]==1&&g.Hint().Length==2,"死局自动重排不消耗道具");
            }
            Check(auto,"覆盖死局重排");
        }


        static void EndlessRounds()
        {
            foreach(long invalid in new[]{Int64.MinValue,-1L,0L}){
                try{GardenGame.EndlessNew(invalid,0);Check(false,"轮次必须为正");}
                catch(ArgumentOutOfRangeException){}
            }
            var types=new HashSet<string>();
            var terrains=new HashSet<string>();
            var goals=new HashSet<int>();
            var colors=new HashSet<int>();
            long[] extremes={Int32.MaxValue,1L<<32,(1L<<32)+1,Int64.MaxValue-1,Int64.MaxValue};
            foreach(long wave in Enumerable.Range(1,66).Select(n=>(long)n).Concat(extremes)){
                int seed=wave%2==0?Int32.MinValue:Int32.MaxValue;
                var g=GardenGame.EndlessNew(wave,seed);
                var replay=GardenGame.EndlessNew(wave,seed);
                Check(g.Endless&&g.Wave==wave&&!g.Over&&g.Moves==0&&g.Tools.All(t=>t==1),"无限轮初始化");
                Check(g.StageInfo.Chapter>=1&&g.StageInfo.Chapter<=6&&g.StageInfo.Colors>=4&&g.StageInfo.Colors<=6,
                    "无限轮图案范围");
                Check(Same(g.Board,replay.Board)&&g.Id!=replay.Id,"同种子盘面复现，局号独立");
                Check(g.Goals.Length>=2&&g.Goals.Length<=3&&g.Goals.Select(z=>z.Kind).Distinct().Count()==g.Goals.Length,
                    "无限轮混合目标");
                types.Add(g.StageInfo.Name);terrains.Add(g.StageInfo.Layout);colors.Add(g.StageInfo.Colors);
                foreach(var z in g.Goals){
                    goals.Add(z.Kind);
                    Check(z.Target>0&&(z.Kind>=6||z.Kind<g.StageInfo.Colors),"无限轮目标对应实际图案");
                }
                ValidBoard(g);
                int turns=0;
                while(!g.Over){
                    if(turns<=2||turns%12==0){
                        string snapshot=g.Save();
                        var restored=GardenGame.Load(snapshot);
                        Check(snapshot.Length<=1024&&restored!=null&&restored.Save()==snapshot&&restored.Wave==wave,
                            "无限轮定长恢复 "+wave+" "+turns);
                        int[] h=g.Hint();
                        Check(h.SequenceEqual(restored.Hint()),"无限轮恢复提示");
                        g=restored;
                    }
                    int[] hint=g.Hint();int score=g.Score;
                    Check(hint.Length==2&&g.CanSwap(hint[0],hint[1]),"无限轮有合法走法");
                    var turn=turns==0&&wave%3==1?g.Use(1):turns==1&&wave%3==2?g.Use(2,hint[0]):
                        turns==2&&wave%3==0?g.Use(0,hint[0]):g.Swap(hint[0],hint[1]);
                    Check(turn.Valid&&g.Moves==0&&g.Score==score+turn.Points&&turn.Points==turn.Frames.Sum(f=>f.Points),
                        "无限轮不计步");
                    ValidBoard(g);
                    Check(++turns<=500,"无限轮样本可完成");
                }
                string end=g.Save();var winner=GardenGame.Load(end);
                Check(winner!=null&&winner.Won&&winner.Endless&&winner.Over&&winner.Stars==0&&winner.Score==g.Score&&
                    !winner.Use(1).Valid&&!winner.Swap(0,1).Valid&&winner.Save()==end,"无限轮通关保留，不重复结算");
            }
            Check(types.Count==11&&goals.Count==10&&colors.Count==3&&terrains.Count>=50,"无限轮版型和目标多样性");
            var longGame=GardenGame.EndlessNew(1,7);
            // A deliberately circuitous player avoids the final objective.
            // The old replay log would overflow long before 2,048 moves.
            for(int turn=0;turn<2048;turn++){
                string s=longGame.Save();
                Check(s.Length<=1024,"超长局体积恒定");
                bool done=false;
                for(int i=0;i<64&&!done;i++)for(int step=1;step<=8;step+=7){
                    if(!longGame.CanSwap(i,i+step))continue;
                    Check(longGame.Swap(i,i+step).Valid,"超长局合法交换");
                    if(!longGame.Over){done=true;break;}
                    longGame=GardenGame.Load(s);
                }
                Check(done,"超长局继续可玩");
            }
            string checkpoint=longGame.Save();
            var after=GardenGame.Load(checkpoint);
            Check(after!=null&&!after.Over&&after.Hint().SequenceEqual(longGame.Hint()),"超长局恢复");
            foreach(string changed in new[]{
                checkpoint.Replace("\"Wave\":1","\"Wave\":-1"),
                checkpoint.Replace("\"Wave\":1","\"Wave\":9223372036854775808"),
                checkpoint.Replace("\"Tools\":[1","\"Tools\":[9"),
                checkpoint.Replace("\"Left\":[","\"Left\":[-1,"),
                checkpoint.Replace("\"Cells\":[","\"Cells\":[9999,"),
                checkpoint.Replace("\"Check\":\"","\"Check\":\"x"),
                checkpoint.TrimEnd('}')+",\"Extra\":1}"}){
                Check(changed!=checkpoint&&GardenGame.Load(changed)==null,"无限轮异常快照拒绝");
            }
            // Place only this in-memory fixture near the integer limit.
            var cap=GardenGame.EndlessNew(Int64.MaxValue,0);
            typeof(GardenGame).GetProperty("Score",System.Reflection.BindingFlags.NonPublic|
                System.Reflection.BindingFlags.Instance).SetValue(cap,Int32.MaxValue-3,null);
            int[] move=cap.Hint();var last=cap.Swap(move[0],move[1]);
            Check(last.Valid&&last.Points==3&&cap.Score==Int32.MaxValue&&last.Frames.Sum(f=>f.Points)==3,"无限轮积分饱和");
        }

        static void Recovery()
        {
            var g=GardenGame.New(72,Int32.MinValue);
            string start=g.Save();
            Check(!g.Swap(7,8).Valid&&!g.Swap(5,5).Valid&&!g.Swap(8,17).Valid&&!g.Swap(-1,0).Valid&&
                !g.Swap(64,63).Valid&&!g.Swap(Int32.MaxValue,0).Valid,"拒绝不相邻与越界操作");
            int box=Array.FindIndex(g.Board,t=>t.Box>0);
            Check(box>=0&&!g.Swap(box,box+1).Valid,"木箱不可移动");
            Check(!g.Use(-1,1).Valid&&!g.Use(3,0).Valid&&!g.Use(0,-1).Valid&&!g.Use(2,64).Valid,"道具越界");
            Check(start==g.Save()&&g.Tools.All(x=>x==1),"错误操作无副作用");
            int bad=Enumerable.Range(0,63).First(i=>i%8!=7&&g.Board[i].Box==0&&g.Board[i+1].Box==0&&!g.CanSwap(i,i+1));
            Check(!g.Swap(bad,bad+1).Valid&&start==g.Save(),"没有连线不扣步");
            Check(g.Use(1).Valid&&g.Use(2,26).Valid&&g.Use(0,57).Valid,"回放含道具");
            for(int i=0;i<12&&!g.Over;i++){
                string state=g.Save();
                Check(state.Length<=1024,"快照体积");
                var copy=GardenGame.Load(state);
                Check(copy!=null&&copy.Save()==state&&copy.Id==g.Id&&copy.Tools.SequenceEqual(g.Tools),"中途恢复");
                int[] hint=g.Hint();
                Check(hint.SequenceEqual(copy.Hint()),"恢复后提示一致");
                var t1=g.Swap(hint[0],hint[1]);var t2=copy.Swap(hint[0],hint[1]);
                Check(t1.Valid&&t2.Valid&&t1.Points==t2.Points&&t1.Chain==t2.Chain&&g.Save()==copy.Save(),"恢复后掉落与结算一致");
            }
            Check(GardenGame.Load(null)==null&&GardenGame.Load("")==null&&GardenGame.Load(new String('a',8192))==null,"空与过长记录");
            Check(GardenGame.Load("{}")==null&&GardenGame.Load("{x:1")==null&&GardenGame.Load("null")==null,"破损记录");
            Check(GardenGame.Load(start.Replace("\"State\":[","\"State\":[999,"))==null,"篡改棋盘");
            Check(GardenGame.Load(start.Replace("\"Actions\":[]","\"Actions\":[1,1,1]"))==null,"篡改动作");
            Check(GardenGame.Load(start.Replace("\"Version\":1","\"Version\":2"))==null,"未知版本");
            bool lost=false;
            for(int seed=0;!lost&&seed<32;seed++){
                g=GardenGame.New(72,seed);
                while(!g.Over){var h=g.Hint();g.Swap(h[0],h[1]);}
                if(g.Won)continue;
                lost=true;
                var snapshot=g.Save();var restored=GardenGame.Load(snapshot);
                Check(g.Moves==0&&g.Stars==0&&restored!=null&&restored.Over&&!restored.Won,"零步未达标");
                Check(!g.Use(2,5).Valid&&!g.Swap(0,1).Valid&&g.Hint().Length==0&&g.Save()==snapshot,"失败后不能继续");
            }
            Check(lost,"覆盖步数用完");
        }
    }
}
