using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        GardenGame orchardGame;
        OrchardBoard fruitBoard;
        bool orchardDaily;
        string orchardDate;
        int orchardChapter=-1;
        readonly Random orchardSeeds=new Random();
        static string OrchardToday {get{return PetState.Key(DateTime.Today);}}
        static int OrchardDayNumber {get{return (DateTime.Today-new DateTime(2026,1,1)).Days;}}
        static int TrialStage {get{return 5+Math.Abs(OrchardDayNumber*17)%28;}}
        static string OrchardCount(int value){return value.ToString("00",CultureInfo.InvariantCulture);}
        static Artwork OrchardSymbol(int k,double w,int special=0)
        {
            return new Artwork(w,w,48,48,d=>OrchardInk.Piece(d,k,24,24,48,special));
        }
        static void OrchardStars(Canvas c,int value,double x,double y,double side)
        {
            A(c,new Artwork(side*3,side,3,1,d=>{
                for(int j=0;j<3;j++)OrchardInk.Star(d,j+.5,.5,.95,j<value);
            }),x,y);
        }
        void OrchardNavButton(double x)
        {
            var nav=C(54,56);
            bool active=page==OrchardPage;
            Box(nav,1,1,52,54,active?"#237B61":"#72C69D",17);
            Box(nav,1,0,52,53,Mint,17,active?"#228664":"#8AD5AD").Background=Art.Fade(active?"#C8F7C8":"#E1FFCC",active?"#6CD5AA":"#A9EDCB");
            A(nav,new Artwork(44,31,44,31,d=>{
                OrchardInk.Piece(d,3,30,11,23);
                OrchardInk.Piece(d,0,14,17,25);
                OrchardInk.Piece(d,2,31,21,21);
                OrchardInk.Star(d,5,5,8,true);
            }),5,1);
            L(nav,"消消乐",0,31,12.2,Ink,true,54,true);
            Tile(root,x,579,nav,"消消乐",delegate{
                if(page==OrchardPage&&orchardGame!=null)OrchardMap();else Navigate(OrchardPage);
            },null,17).ToolTip="猫咪花园 · 72 关、每日挑战与无限模式";
        }
        internal void StopOrchard()
        {
            if(fruitBoard!=null){fruitBoard.Stop();fruitBoard=null;}
        }
        void ClearOrchardView()
        {
            StopOrchard();orchardGame=null;orchardChapter=-1;orchardDaily=false;
        }
        bool OrchardKey(KeyEventArgs e)
        {
            if(page!=OrchardPage||s.Mini||RequiredLocked||modal)return false;
            if(e.Key==Key.Escape&&orchardGame!=null){
                e.Handled=true;
                if(orchardGame.Over)OrchardMap();else OrchardPause();
                return true;
            }
            if(fruitBoard!=null&&fruitBoard.Handle(e.Key)){e.Handled=true;return true;}
            return false;
        }
        void OrchardMap()
        {
            StopOrchard();orchardGame=null;orchardDaily=false;Build();
        }
        void OrchardDraw()
        {
            if(orchardDaily&&orchardDate!=OrchardToday){orchardDaily=false;orchardGame=null;}
            if(orchardGame!=null){
                if(orchardGame.Over)OrchardResult();else OrchardPlay();
                return;
            }
            var book=s.Play;
            var saved=GardenGame.Load(book.Orchard);
            if(saved!=null&&(saved.Endless||saved.Over||saved.Level>book.Available))saved=null;
            if(orchardChapter<0)orchardChapter=((saved==null?book.Available:saved.Level)-1)/12;
            int ch=orchardChapter,start=ch*12;
            string wood=OrchardInk.Woods[ch];
            var stage=GardenGame.Stage(start+1);
            var c=body;
            A(c,new Artwork(404,114,404,114,d=>OrchardInk.Landscape(d,ch)),0,0);
            L(c,"消消乐   /   第 "+(ch+1)+" 章",18,12,12,"#C8F9D8",true);
            L(c,stage.Theme,17,33,23,White,true);
            int chapterStars=book.Stars.Skip(start).Take(12).Sum();
            A(c,OrchardSymbol(9,20),17,76);
            L(c,chapterStars+" / 36",43,75,14,"#FFF2A5",true);
            Bar(c,107,83,45,5,chapterStars/36.0,Gold,"#40FFFFFF");
            SoundSwitch(c,195,11);
            IconButton(c,360,10,33,"info","消消乐玩法",()=>OrchardHelp(0),"#E6FFFFFF",Ink,18);
            IconButton(c,0,121,33,"back","上一章",()=>{orchardChapter--;Build();},Soft).IsEnabled=ch>0;
            for(int j=0;j<6;j++){
                int chapter=j;
                var tab=C(48,30);bool on=j==ch;
                if(j*12>=book.Available)I(tab,"lock",7,8,13,on?White:Sub);
                else A(tab,OrchardSymbol(new[]{0,1,2,5,4,10}[j],18),5,6);
                L(tab,(j+1).ToString(),23,5,13,on?White:Ink,true,19,true);
                Tile(c,40+j*55,123,tab,"第 "+(j+1)+" 章",()=>{orchardChapter=chapter;Build();},on?wood:White,10);
            }
            IconButton(c,371,121,33,"right","下一章",()=>{orchardChapter++;Build();},Soft).IsEnabled=ch<5;
            var field=A(c,C(404,228),0,162);
            Box(field,0,0,404,228,White,19,Faint).Background=Art.Fade("#FFFDF6",OrchardInk.Sky[ch],76);
            int[] xs={49,148,249,350,350,249,148,49,49,148,249,350};
            int[] ys={37,42,37,42,111,105,111,105,180,175,180,175};
            A(field,new Artwork(404,228,404,228,d=>{
                var pen=Art.Pen("#ADFFFFFF",13);
                for(int j=0;j<11;j++){
                    var a=new Point(xs[j],ys[j]);var b=new Point(xs[j+1],ys[j+1]);
                    d.DrawLine(pen,a,b);
                    for(int h=1;h<11;h++)Art.Dot(d,(a.X*(11-h)+b.X*h)/11,(a.Y*(11-h)+b.Y*h)/11,2.5,2.5,
                        book.Stars[start+j]>0?wood:"#ABCABB");
                }
                d.PushOpacity(.68);
                OrchardInk.Piece(d,3,113,80,21);OrchardInk.Piece(d,3,286,148,21);
                foreach(var pos in new[]{new Point(351,139),new Point(48,80),new Point(210,210)}){
                    for(int i=0;i<5;i++){
                        double angle=i*Math.PI*.4;
                        Art.Dot(d,pos.X+Math.Sin(angle)*4,pos.Y+Math.Cos(angle)*4,3.2,3.2,"#EFFFFFFF");
                    }
                    Art.Dot(d,pos.X,pos.Y,2.75,2.75,"#F3A736");
                }
                d.Pop();
            }),0,0);
            for(int j=0;j<12;j++){
                int n=start+j+1;bool locked=n>book.Available,resume=saved!=null&&n==saved.Level;
                int stars=book.Stars[n-1];bool focus=resume||n==book.Available&&stars==0;
                var chip=C(64,64);
                if(focus)Box(chip,6,0,52,51,"#82FFF0A8",26,"#F4B63C");
                Box(chip,11,7,42,42,locked?"#AAC5BA":focus?"#BD7E28":wood,21);
                Box(chip,11,4,42,42,locked?"#E9F1E9":focus?Gold:White,21,locked?"#C2D4CE":focus?"#FFE78B":wood);
                if(locked){
                    I(chip,"lock",16,18,13,"#6A857C");
                    L(chip,n.ToString(),29,16,12,Sub,true,21,true);
                }else L(chip,n.ToString(),10,11,19,focus?"#713815":wood,true,44,true);
                if(stars!=0)OrchardStars(chip,stars,8,45,16);
                else if(focus){
                    Box(chip,11,44,42,18,wood,9);
                    L(chip,resume?"继续":"闯关",0,45,10.5,White,true,64,true);
                }
                var btn=Tile(field,xs[j]-32,ys[j]-26,chip,"第 "+n+" 关",()=>OrchardOffer(n,false),null,18);
                btn.ToolTip=locked?"先通过第 "+(n-1)+" 关":GardenGame.Stage(n).Name+"  ·  最佳 "+F(book.Scores[n-1])+" 分";
                if(locked){
                    // Keep the painted path opaque and the level readable, even though the button is unavailable.
                    btn.Content=null;A(field,chip,xs[j]-32,ys[j]-26);chip.IsHitTestVisible=false;
                    btn.IsEnabled=false;ToolTipService.SetShowOnDisabled(btn,true);
                }
            }
            bool done=book.DailyDate==OrchardToday&&book.DailyStars>0;
            var pending=book.DailyDate==OrchardToday?GardenGame.Load(book.DailyBoard):null;
            bool trialResume=pending!=null&&!pending.Endless&&!pending.Over&&pending.Level==TrialStage;
            B(c,0,396,138,44,trialResume?"每日挑战  ·  继续":done?"每日挑战  ·  "+book.DailyStars+" 星":"每日挑战  ·  开局",
                ()=>OrchardOffer(TrialStage,true),"#FFF1CE","#80511D",13,13);
            B(c,145,396,109,44,"花园手册",OrchardJournal,White,Green,13,13).ToolTip="已获 "+book.Stars.Sum()+" / 216 星";
            OrchardEndlessButton(c,book);
            if(saved==null&&book.UnlockedEndless){
                B(c,0,449,404,59,"无限模式    ·    第 "+OrchardNumber(OrchardNextWave(book))+" 轮    ›",OrchardEndlessOffer,Ink,White,18,16);
                return;
            }
            int next=saved==null?book.Available:saved.Level;
            string action=saved==null?("开始第 "+next+" 关"):"继续第 "+next+" 关";
            B(c,0,449,404,59,action+"   ·   "+GardenGame.Stage(next).Name+"    ›",()=>OrchardOffer(next,false),Ink,White,18,16);
        }
        void OrchardJournal()
        {
            var c=Dialog("花园手册",470);
            L(c,"通关 "+s.Play.Stars.Count(n=>n>0)+" / 72      满星 "+s.Play.Stars.Count(n=>n==3)+" 关      每日连胜 "+OrchardStreak()+" 天",20,61,13,Green,true);
            for(int i=0;i<6;i++){
                int n=i,stars=s.Play.Stars.Skip(12*i).Take(12).Sum(),won=s.Play.Stars.Skip(12*i).Take(12).Count(v=>v>0);
                double y=97+i*51;
                var row=C(352,46);
                A(row,OrchardSymbol(new[]{0,1,2,5,4,10}[i],32),8,7);
                L(row,GardenGame.Stage(1+12*i).Theme,49,6,13,Ink,true);
                Bar(row,49,30,159,5,stars/36.0,OrchardInk.Woods[i],Faint);
                L(row,stars+" / 36",218,13,12,Ink,true,60,true);
                Chip(row,280,12,62,stars==36?"满星":won==12?"通关":won+" / 12",won==12?Mint:Soft,Green);
                Tile(c,20,y,row,"前往第 "+(i+1)+" 章",()=>{Dismiss();orchardChapter=n;Build();},White,11);
            }
            B(c,20,413,352,39,"知道了",Dismiss);
        }
        int OrchardStreak()
        {
            return s.Play.LastBloom==OrchardToday||s.Play.LastBloom==PetState.Key(DateTime.Today.AddDays(-1))?s.Play.Streak:0;
        }
        static string OrchardTip(GardenStage stage)
        {
            if(stage.Level==1)return "把第 2 行第 3 列的草莓向上推，连成四颗就能造出横向特效。";
            if(stage.Goals.Any(g=>g.Kind==7))return "在木箱旁消除，或用特效穿过箱子。交叉木板代表两层，每次能拆一层。";
            if(stage.Goals.Any(g=>g.Kind==6))return "消除有蓝色边框的格子上的棋子，可以抹去露珠。两道边框需要消两次。";
            if(stage.Goals.Any(g=>g.Kind==8))return "连成四颗、五颗，或拼成 T、L、十字形来制造特效。两个特效可以直接互换。";
            if(stage.Goals.Any(g=>g.Kind==9))return "达到目标分数才算过关。利用特效和连续消除可以提高得分。";
            return "点击两颗相邻棋子或拖动交换。尝试在底部消除，落下的棋子更容易组成连锁。";
        }
        void OrchardGoals(Canvas c,GardenGoal[] goals,double top)
        {
            double cell=348.0/goals.Length;
            for(int i=0;i<goals.Length;i++){
                var g=goals[i];double x=22+cell*i;
                Box(c,x+2,top,cell-4,72,g.Left==0?Mint:White,13,Faint);
                A(c,OrchardSymbol(g.Kind,32),x+(cell-32)/2,top+4);
                L(c,g.Left==0?"已完成":OrchardInk.Names[g.Kind]+" × "+g.Left,x,top+39,12.3,g.Left==0?Green:Ink,true,cell,true);
            }
        }
        void OrchardOffer(int n,bool daily)
        {
            if(GamesBlocked||host.Closed||n<1||n>GardenGame.Count||!daily&&n>s.Play.Available)return;
            var stage=GardenGame.Stage(n);
            bool today=s.Play.DailyDate==OrchardToday;
            var saved=GardenGame.Load(daily?(today?s.Play.DailyBoard:""):s.Play.Orchard);
            if(saved!=null&&(saved.Endless||saved.Over||daily&&saved.Level!=n||!daily&&saved.Level>s.Play.Available))saved=null;
            bool resume=saved!=null&&saved.Level==n;
            var c=Dialog(daily?"每日挑战":"第 "+n+" 关",421);
            Chip(c,129,18,85,daily?DateTime.Today.ToString("M 月 d 日"):stage.Theme,Soft,Green);
            L(c,stage.Name,20,58,22,Ink,true);
            int best=daily?(today?s.Play.DailyScore:0):s.Play.Scores[n-1];
            OrchardStars(c,daily?(today?s.Play.DailyStars:0):s.Play.Stars[n-1],264,58,30);
            L(c,(resume?"剩余 "+saved.Moves+" 步":stage.Moves+" 步")+"    ·    最高 "+F(best)+" 分    ·    三星 "+F(stage.ThreeStars)+" 分",21,98,13,Sub,true,351);
            OrchardGoals(c,resume?saved.Goals:stage.Goals,136);
            Box(c,22,221,348,79,"#E4F4E6",12);
            Paragraph(c,OrchardTip(stage),36,237,317,13,Ink);
            L(c,daily?"每天开局相同，主线单独保存。每天零点换题。":resume?"每步自动保存，可以从上次的位置继续。":"没有体力限制，未形成消除的交换不扣步数。",20,315,12,Sub,false,352,true);
            Action begin=delegate{
                Dismiss();
                if(saved!=null&&!saved.Over){
                    Ask(resume?"重新开始这一关？":"切换关卡？","会替换未完成的第 "+saved.Level+" 关进度。已拿到的星星和最高分都会保留。","开始新一局",()=>OrchardStart(n,daily,null));
                }else OrchardStart(n,daily,null);
            };
            B(c,20,357,122,44,resume?"重新开始":"返回",resume?begin:(Action)Dismiss,Soft,Green,13,14);
            B(c,151,357,221,44,resume?"继续游戏":"开始游戏",resume?(Action)delegate{Dismiss();OrchardStart(n,daily,saved);}:begin,Ink,White,13,15);
        }
        void OrchardStart(int n,bool daily,GardenGame resume)
        {
            if(GamesBlocked||host.Closed||!daily&&(n<1||n>s.Play.Available)||resume!=null&&(resume.Endless||resume.Over||resume.Level!=n))return;
            if(daily&&n!=TrialStage){OrchardMap();Toast("每日挑战已换题，点每日挑战查看今天的题目");return;}
            orchardDaily=daily;orchardDate=OrchardToday;
            if(!daily)orchardChapter=(n-1)/12;
            orchardGame=resume??GardenGame.New(n,daily?unchecked(OrchardDayNumber*2957+85001):orchardSeeds.Next());
            if(!OrchardSave()){OrchardMap();Toast("无法保存这局，原有进度已保留");return;}
            Build();
        }
        bool OrchardSave()
        {
            if(orchardGame==null||host.Closed||GamesBlocked)return false;
            var g=orchardGame;var p=s.Play.Copy();
            var snapshot=g.Over?"":g.Save();
            if(g.Endless){
                if(orchardDaily||!OrchardRecordEndless(p,g,snapshot))return false;
            }else if(orchardDaily){
                if(p.DailyDate!=orchardDate){p.DailyStars=p.DailyScore=0;p.DailyDate=orchardDate;}
                p.DailyBoard=snapshot;
                if(g.Won){
                    p.DailyScore=Math.Max(p.DailyScore,g.Score);p.DailyStars=Math.Max(p.DailyStars,g.Stars);
                    if(p.LastBloom!=orchardDate){
                        DateTime date;
                        bool next=DateTime.TryParseExact(orchardDate,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out date)
                            &&p.LastBloom==PetState.Key(date.AddDays(-1));
                        p.Streak=next?Math.Min(99999,p.Streak+1):1;p.LastBloom=orchardDate;
                    }
                }
            }else{
                p.Orchard=snapshot;
                if(g.Won){
                    int i=g.Level-1;
                    p.Scores[i]=Math.Max(p.Scores[i],g.Score);p.Stars[i]=Math.Max(p.Stars[i],g.Stars);
                }
            }
            return CommitPlay(p,s.CardNet);
        }
        void OrchardPause()
        {
            if(orchardGame==null)return;
            if(fruitBoard!=null)fruitBoard.Snap();
            if(orchardGame==null||orchardGame.Over)return;
            var c=Dialog("休息一下",323);
            int n=orchardGame.Level;bool daily=orchardDaily;
            SoundSwitch(c,298,12);
            bool endless=orchardGame.Endless;
            L(c,(endless?"无限  ·  第 "+OrchardNumber(orchardGame.Wave)+" 轮":daily?"每日挑战":"第 "+n+" 关")+"    "+orchardGame.StageInfo.Name,21,64,17,Ink,true,352);
            L(c,endless?"已保存  ·  步数不限    本轮 "+F(orchardGame.Score)+" 分    最佳 "+s.Play.EndlessChain+" 连锁":"已保存  ·  剩余 "+orchardGame.Moves+" 步   ·   二星 "+F(orchardGame.StageInfo.TwoStars)+"   三星 "+F(orchardGame.StageInfo.ThreeStars)+" 分",21,99,12.5,Sub,true,352);
            B(c,20,140,172,40,"玩法说明",()=>OrchardHelp(0),White,Green);
            B(c,200,140,172,40,s.Play.FastDrops?"动画速度  ·  快":"动画速度  ·  标准",delegate{
                s.Play.FastDrops=!s.Play.FastDrops;host.Save();OrchardPause();
            },White,Green);
            if(endless)B(c,20,190,172,40,"更换本轮",OrchardReroll,Peach,Alert);
            else B(c,20,190,172,40,"重新开始",()=>Ask("重新开始？","会替换本局进度，最高分与星级会保留。","重新开始",()=>OrchardStart(n,daily,null)),Peach,Alert);
            B(c,200,190,172,40,"回到地图",()=>{Dismiss();OrchardMap();},Mint,Green);
            B(c,20,253,352,49,"继续游戏",Dismiss,Ink,White,14,15);
        }
        void OrchardResult()
        {
            var g=orchardGame;bool won=g.Won;int n=g.Level;
            if(g.Endless){OrchardEndlessResult(g);return;}
            bool unlock=won&&n==72&&!orchardDaily&&s.Play.UnlockedEndless;
            var c=body;
            Box(c,0,0,404,510,White,20,Faint);
            A(c,new Artwork(404,114,404,114,d=>OrchardInk.Landscape(d,(n-1)/12)),0,0);
            L(c,(orchardDaily?"每日挑战":"第 "+n+" 关")+"  ·  "+g.StageInfo.Name,16,18,12,White,true,150);
            L(c,won?(n==72&&!orchardDaily?"花园通关":"庭院盛放"):"步数用完",16,40,23,White,true);
            L(c,won?"进度已保存":"再挑战一次吧",17,80,12,"#D0F5DB",true);
            OrchardStars(c,g.Stars,127,126,50);
            L(c,F(g.Score)+" 分",17,178,25,Ink,true,370,true);
            L(c,"最高 "+g.BestChain+" 连锁     ·     "+(won?"剩余 "+g.Moves+" 步，含 "+g.Moves*50+" 分奖励":"还差以下目标"),10,216,13,Sub,true,384,true);
            var goals=A(c,C(392,73),6,249);OrchardGoals(goals,g.Goals,0);
            string note=!won?"试试工具栏的小铲、重排和十字，都不占用步数。":
                orchardDaily?"每日挑战已完成，连续点亮 "+OrchardStreak()+" 天。":
                unlock?"六章通关，已解锁无限模式！步数不限，每轮换题。":g.Stars==3?"满星通关！":g.Stars==2?"三星需要 "+F(g.StageInfo.ThreeStars)+" 分。":"二星需要 "+F(g.StageInfo.TwoStars)+" 分。";
            L(c,note,16,339,12.7,Green,true,372,true);
            B(c,18,389,177,39,"回到地图",OrchardMap,Soft,Ink);
            B(c,206,389,180,39,"花园手册",delegate{OrchardMap();OrchardJournal();},Soft,Ink);
            bool next=won&&n<72&&!orchardDaily;
            if(unlock){B(c,18,439,368,53,"进入无限模式",OrchardEndlessOffer,Ink,White,15,16);return;}
            B(c,18,439,368,53,next?"下一关   ·   "+GardenGame.Stage(n+1).Name:won?"再玩一次":"再试一次",delegate{
                if(next)OrchardStart(n+1,false,null);
                else OrchardStart(orchardDaily?TrialStage:n,orchardDaily,null);
            },Ink,White,15,16);
        }
        void OrchardHelp(int p)
        {
            var c=Dialog("消消乐玩法",493);
            Segments(c,new[]{"入门","特效组合","道具与挑战"},p,OrchardHelp,56,354,19);
            var titles=p==0?new[]{"相邻交换","完成目标","露珠与木箱","三星闯关"}:
                p==1?new[]{"四连与五连","转角交会","双特效连击","彩虹组合"}:
                new[]{"小铲","重排","十字","每日与无限"};
            var text=p==0?new[]{
                "点两颗相邻棋子，或向相邻格拖动。横竖连成三颗即可消除，无效交换不扣步。",
                "上方数字是还差的数量。收集指定棋子、制造特效或获得目标分数。连锁能加分。",
                "清掉蓝框上的棋子可擦去露珠，在木箱旁消除能拆箱。双层需要命中两次。",
                "全部目标达成就能过关，剩余每步加 50 分。每步自动保存，可反复挑战最高星级。"}:
                p==1?new[]{
                "四连生成横线或竖线，再消它清整行或整列。五连造彩虹，交换后清除同色。",
                "T 形、L 形或十字消除会生成炸弹。再消掉炸弹，能同时波及周围的棋子。",
                "两条线合成十字，线与炸弹清三行三列，双炸弹清 5 × 5。范围以交换终点为中心。",
                "彩虹与特效交换引爆同色，双彩虹能清全盘。被特效引爆的彩虹会清掉最多的颜色。"}:
                new[]{
                "点小铲再点棋盘，能消一枚棋子、引爆特效或敲掉一层木箱。再次点工具可取消。",
                "打乱棋子，寻找新的机会。如果全盘没有能交换的组合，就会自动免费重排。",
                "点十字再选一格，清除整行与整列。三件道具每局各一次，都不扣步。提示不限次数。",
                "每日挑战零点换题。主线 72 关全通后开启无限模式，不限步数，三种模式分别保存。"};
            for(int i=0;i<4;i++){
                int n=i;double y=106+80*i;
                Box(c,19,y,354,75,White,12);
                if(p==0)A(c,OrchardSymbol(new[]{0,1,7,9}[i],40),30,y+17);
                else if(p==1)A(c,OrchardSymbol(new[]{0,3,4,10}[i],40,new[]{1,3,2,4}[i]),30,y+17);
                else A(c,new Artwork(35,35,40,40,d=>OrchardInk.Tool(d,n)),32,y+19);
                L(c,titles[i],80,y+6,13,Ink,true);
                var line=Paragraph(c,text[i],80,y+27,282,11.9,Sub);
                line.LineHeight=18.5;
            }
            B(c,19,437,354,39,"知道了",Dismiss);
        }
    }
}
