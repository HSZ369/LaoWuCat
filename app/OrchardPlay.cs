using System;
using System.Linq;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        TextBlock orchardMoves,orchardCaption,orchardPoints;
        Canvas orchardMeters,orchardStarMeter;
        Button[] orchardTools;
        string orchardLabel;
        void OrchardPlay()
        {
            var g=orchardGame;
            var c=body;
            orchardBanked=s.Play.EndlessScore;
            orchardLabel=g.Endless?"无限  ·  第 "+OrchardNumber(g.Wave)+" 轮":orchardDaily?"每日挑战":("第 "+g.Level+" 关  "+g.StageInfo.Name);
            var board=new OrchardBoard(this,g);fruitBoard=board;
            IconButton(c,0,0,32,"back","回到地图",OrchardMap,Soft,Ink,18);
            orchardCaption=L(c,orchardLabel,40,5,14,Ink,true,145);
            orchardStarMeter=A(c,C(62,30),185,1);
            orchardPoints=L(c,"",246,6,13,Green,true,80);
            orchardPoints.TextAlignment=TextAlignment.Right;
            IconButton(c,334,0,32,"info","消消乐玩法",()=>{if(!board.Animating)OrchardHelp(0);},White,Ink,17);
            IconButton(c,372,0,32,"pause","暂停游戏",OrchardPause,Soft,Green,16);
            Box(c,0,37,404,47,White,15,Faint);
            Box(c,0,37,89,47,OrchardInk.Woods[g.StageInfo.Chapter-1],15);
            orchardMoves=L(c,g.Moves.ToString(),4,42,23,White,true,46,true);
            L(c,"步",51,51,13,White,true);
            orchardMeters=A(c,C(306,46),94,37);
            A(c,board,18,89);
            orchardTools=new Button[4];
            string[] names={"小铲","重排","十字","提示"};
            for(int pos=0;pos<4;pos++){
                int i=pos;
                var tile=C(95,47);
                A(tile,new Artwork(27,27,40,40,d=>OrchardInk.Tool(d,i)),8,10);
                L(tile,names[i],39,14,13,Ink,true);
                if(i<3){
                    var badge=Box(tile,70,7,18,18,"#EDF5EC",9);
                    badge.Child=Txt(g.Tools[i].ToString(),11,Green,true);
                    ((TextBlock)badge.Child).TextAlignment=TextAlignment.Center;
                    ((TextBlock)badge.Child).VerticalAlignment=VerticalAlignment.Center;
                }else I(tile,"right",67,17,13,Green);
                var btn=Tile(c,pos*103,462,tile,names[i],()=>board.PickTool(i),White,14);
                btn.ToolTip=new[]{"选中一个格子清除棋子或一层箱子","重新排列棋子","清一行和一列","显示一组可交换的棋子，不消耗步数"}[i];
                orchardTools[i]=btn;
            }
            OrchardHud(g.Goals,g.Score);
            board.Prepare();
        }
        void OrchardHud(GardenGoal[] goals,int score)
        {
            var g=orchardGame;
            orchardMoves.Text=g.Endless?"∞":g.Moves.ToString();
            orchardMoves.Foreground=Art.B(!g.Endless&&g.Moves<=3?"#FFD570":White);
            long total=g.Endless?OrchardAdd(orchardBanked,score):score;
            orchardPoints.Text=OrchardNumber(total)+" 分";
            orchardPoints.ToolTip=(g.Endless?"无限累计 ":"")+F(total)+" 分"+(g.Endless?"   ·   本轮 "+F(score)+" 分":"");
            orchardStarMeter.Children.Clear();
            if(g.Endless){
                L(orchardStarMeter,"累计",0,5,13,Sub,true,62,true);
                orchardStarMeter.ToolTip="本轮 "+F(score)+" 分  ·  最佳 "+s.Play.EndlessChain+" 连锁";
            }else{
            int rating=g.Won?g.Stars:score>=g.StageInfo.ThreeStars?3:score>=g.StageInfo.TwoStars?2:1;
            OrchardStars(orchardStarMeter,score==0?0:rating,4,3.5,17);
            Bar(orchardStarMeter,6,23,49,3,(double)score/g.StageInfo.ThreeStars,"#ECA837","#DCE7DA");
            orchardStarMeter.ToolTip="达成目标后获得一星，二星 "+F(g.StageInfo.TwoStars)+" 分，三星 "+F(g.StageInfo.ThreeStars)+" 分";
            }
            orchardStarMeter.Background=Brushes.Transparent;
            var c=orchardMeters;c.Children.Clear();
            double w=306.0/goals.Length;
            for(int i=0;i<goals.Length;i++){
                var target=goals[i];double left=i*w;
                if(i!=0)Box(c,left,7,1,32,Faint,0);
                double x=left+(w-(goals.Length==1?164:goals.Length==2?128:91))/2;
                A(c,OrchardSymbol(target.Kind,31),x,8);
                if(goals.Length<3){
                    string title=OrchardInk.Names[target.Kind];
                    L(c,title,x+35,14,12,Sub,true,46);
                }
                string text=target.Left==0?"完成":target.Left.ToString();
                double valX=x+(goals.Length==1?83:goals.Length==2?76:34);
                L(c,text,valX,11,text.Length>=4?14:16,target.Left==0?Green:Ink,true,goals.Length==1?76:54,true);
            }
            c.ToolTip=String.Join("   ",goals.Select(p=>OrchardInk.Names[p.Kind]+" "+(p.Target-p.Left)+"/"+p.Target));
            for(int i=0;i<4;i++){
                var b=orchardTools[i];
                b.Background=Art.B(fruitBoard.Tool==i?Gold:i==3?Soft:White);
                bool used=i<3&&g.Tools[i]==0;
                if(i<3){
                    var t=(TextBlock)((Canvas)b.Content).Children.OfType<Border>().First().Child;
                    t.Text=g.Tools[i].ToString();
                }
                b.IsEnabled=!g.Over&&!used;
            }
        }
        void OrchardFeedback(string note,string tone=null)
        {
            if(fruitBoard==null)return;
            orchardCaption.Text=String.IsNullOrEmpty(note)?orchardLabel:note;
            orchardCaption.Foreground=Art.B(tone??Ink);
        }
        GardenTurn OrchardAction(int tool,int a,int b)
        {
            if(orchardGame==null||GamesBlocked||host.Closed||modal||page!=OrchardPage||s.Mini||!IsVisible||Updating)return null;
            if(orchardDaily&&orchardDate!=OrchardToday){
                OrchardMap();Toast("已到新的一天，每日挑战已换题");return null;
            }
            var previous=orchardGame.Save();
            var result=tool<0?orchardGame.Swap(a,b):orchardGame.Use(tool,a);
            if(result.Valid&&!OrchardSave()){
                orchardGame=GardenGame.Load(previous);
                Build();Toast("本步未保存，已回到上一步");return null;
            }
            return result;
        }
        sealed class OrchardBoard:FrameworkElement
        {
            const int Side=44;
            readonly Desk owner;
            readonly GardenGame game;
            readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Render);
            readonly Stopwatch clock=new Stopwatch();
            int startCell,endCell;
            int at=-1,press=-1,pick=-1,cursor=-1,failA=-1,failB=-1,frameIndex,shownScore;
            Point origin;
            bool gone,freeHint;
            int[] hint=new int[0];
            GardenTurn turn;
            GardenTile[] old;
            double phase;
            internal bool Animating{get{return turn!=null||failA>=0;}}
            internal int Tool{get{return pick;}}
            internal OrchardBoard(Desk desk,GardenGame g)
            {
                owner=desk;game=g;
                Width=Height=368;
                Cursor=Cursors.Hand;Focusable=true;FocusVisualStyle=null;
                AutomationProperties.SetName(this,"花园棋盘");
                timer.Tick+=Tick;
                IsVisibleChanged+=delegate{
                    if(!IsVisible)timer.Stop();
                    else if(!gone){
                        if(Animating){timer.Interval=TimeSpan.FromMilliseconds(16);timer.Start();}
                        else Rest();
                    }
                };
            }
            internal void Prepare()
            {
                if(!game.Endless&&game.Level==1&&game.Moves==game.StageInfo.Moves&&game.Tools.Sum()==3&&game.Score==0){
                    hint=new[]{10,2};freeHint=true;
                    owner.OrchardFeedback("把草莓向上推一格",Green);
                }
                Rest();
            }
            bool Ready{get{return !gone&&this==owner.fruitBoard&&!owner.modal&&!game.Over&&owner.page==OrchardPage&&!owner.GamesBlocked;}}
            internal void Stop()
            {
                gone=true;timer.Stop();timer.Tick-=Tick;clock.Stop();
                if(IsMouseCaptured)ReleaseMouseCapture();
                turn=null;old=null;
            }
            void Rest()
            {
                timer.Stop();
                if(gone||game.Over)return;
                timer.Interval=TimeSpan.FromMilliseconds(7400);
                timer.Start();
            }
            void Prompt()
            {
                pick=at=-1;hint=game.Hint();freeHint=false;
                owner.OrchardFeedback("沿箭头方向交换",Green);
                owner.OrchardHud(game.Goals,game.Score);
                InvalidateVisual();timer.Stop();
            }
            internal void PickTool(int k)
            {
                if(!Ready||Animating||k<0||k>3)return;
                if(k==3){Prompt();return;}
                if(game.Tools[k]==0)return;
                if(k==1){
                    owner.Ask("重新排列棋子？","每局可重排一次，不消耗步数。木箱和露珠保留原位。","使用重排",()=>Move(1,0,-1));
                    return;
                }
                at=-1;hint=new int[0];pick=pick==k?-1:k;
                owner.OrchardFeedback(pick<0?"":pick==0?"小铲 · 选一个格子":"十字 · 选一个中心",pick<0?Ink:Green);
                owner.OrchardHud(game.Goals,game.Score);InvalidateVisual();
                Rest();
            }
            void Tick(object sender,EventArgs e)
            {
                if(gone||!IsVisible){timer.Stop();return;}
                if(!Animating){
                    if(owner.modal)return;
                    timer.Stop();
                    if(Ready&&press<0&&pick<0&&at<0&&hint.Length==0)Prompt();
                    return;
                }
                double dur=failA>=0?200:Duration(turn.Frames[frameIndex]);
                phase=Math.Min(1,clock.Elapsed.TotalMilliseconds/dur);
                if(phase>=1){
                    if(failA>=0||frameIndex>=turn.Frames.Length-1){Snap();return;}
                    frameIndex++;StartFrame();
                }
                InvalidateVisual();
            }
            double Duration(GardenFrame f)
            {
                double ms=f.Kind==0?145:f.Kind==1?205:f.Kind==2?235:290;
                if(turn!=null&&turn.Frames.Length>10&&frameIndex>5)ms*=.67;
                return ms*(owner.s.Play.FastDrops?.48:1);
            }
            void StartFrame()
            {
                phase=0;clock.Restart();var f=turn.Frames[frameIndex];
                if(f.Kind==1){
                    owner.Cue(f.Fired.Length==0&&f.Chain<2?PlayEffects.Bubble:PlayEffects.Splash);
                    shownScore+=f.Points;
                    owner.OrchardHud(f.Goals,shownScore);
                    owner.OrchardFeedback((f.Chain<2?"消除":f.Chain+" 连锁")+"   +"+F(f.Points),Green);
                }else if(f.Kind==3)owner.OrchardFeedback("重新排列中",Green);
            }
            internal void Snap()
            {
                if(gone||!Animating)return;
                clock.Stop();timer.Stop();
                var done=turn;
                turn=null;old=null;failA=failB=-1;phase=0;
                if(game.Over){owner.Build();return;}
                owner.OrchardHud(game.Goals,game.Score);
                if(done!=null){
                    if(done.Shuffled&&done.Chain>=1)owner.OrchardFeedback("无解，已免费重排",Green);
                    else if(done.Chain>1)owner.OrchardFeedback(done.Chain+" 连锁   +"+F(done.Points),Green);
                    else owner.OrchardFeedback("");
                }
                InvalidateVisual();Rest();
            }
            static int PointAt(Point p)
            {
                if(p.X<8||p.X>=360||p.Y<8||p.Y>=360)return -1;
                return (int)((p.Y-8)/Side)*8+(int)((p.X-8)/Side);
            }
            static bool Touching(int a,int b){return a>=0&&b>=0&&Math.Abs(a%8-b%8)+Math.Abs(a/8-b/8)==1;}
            protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
            {
                base.OnMouseLeftButtonDown(e);e.Handled=true;
                if(!Ready||Animating)return;
                origin=e.GetPosition(this);press=PointAt(origin);
                if(press<0)return;
                cursor=-1;Focus();CaptureMouse();timer.Stop();InvalidateVisual();
            }
            protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
            {
                base.OnMouseLeftButtonUp(e);e.Handled=true;
                int first=press;press=-1;
                if(IsMouseCaptured)ReleaseMouseCapture();
                if(!Ready||Animating||first<0)return;
                Gesture(origin,e.GetPosition(this));
            }
            internal void Gesture(Point start,Point p)
            {
                int first=PointAt(start);if(!Ready||Animating||first<0)return;
                var shift=p-start;
                int last=PointAt(p);
                if(last<0){Rest();InvalidateVisual();return;}
                if(pick>=0){Take(last);return;}
                if(Touching(first,last)){Move(-1,first,last);return;}
                if(shift.Length>=16){
                    int to=first+(Math.Abs(shift.X)>=Math.Abs(shift.Y)?Math.Sign(shift.X):Math.Sign(shift.Y)*8);
                    if(to>=0&&to<64&&Touching(first,to)){Move(-1,first,to);return;}
                }
                Take(first);
            }
            protected override void OnLostMouseCapture(MouseEventArgs e)
            {
                base.OnLostMouseCapture(e);
                if(press>=0){press=-1;if(!Animating)Rest();InvalidateVisual();}
            }
            protected override void OnMouseRightButtonDown(MouseButtonEventArgs e)
            {
                if(!Ready||Animating)return;
                pick=at=-1;hint=new int[0];owner.OrchardHud(game.Goals,game.Score);owner.OrchardFeedback("");
                InvalidateVisual();Rest();e.Handled=true;
            }
            void Take(int n)
            {
                if(!Ready||Animating||n<0||n>=64)return;
                if(pick>=0){Move(pick,n,-1);return;}
                if(Touching(at,n)){Move(-1,at,n);return;}
                if(game.Board[n].Box>0){owner.OrchardFeedback("在木箱旁消除",Alert);at=-1;}
                else{at=at==n?-1:n;owner.OrchardFeedback(at<0?"":"再点相邻棋子",Green);}
                if(!freeHint||at!=10)hint=new int[0];
                InvalidateVisual();Rest();
            }
            internal bool Handle(Key key)
            {
                if(!Ready||Keyboard.Modifiers!=ModifierKeys.None)return false;
                if(key==Key.H){PickTool(3);return true;}
                if(!IsKeyboardFocusWithin&&key!=Key.Left&&key!=Key.Right&&key!=Key.Up&&key!=Key.Down)return false;
                if(Animating)return key==Key.Space||key==Key.Return;
                if(cursor<0)cursor=at>=0?at:0;
                if(key==Key.Space||key==Key.Return){Take(cursor);return true;}
                int diff=key==Key.Up?-8:key==Key.Down?8:key==Key.Left?-1:key==Key.Right?1:0;
                if(diff==0)return false;
                Focus();int j=cursor+diff;
                if(j>=0&&j<64&&Touching(cursor,j))cursor=j;
                var piece=game.Board[cursor];
                string what=piece.Box>0?"木箱":piece.Special==4?"彩虹":piece.Color>=0?OrchardInk.Names[piece.Color]:"空";
                AutomationProperties.SetName(this,"花园棋盘 第 "+(cursor/8+1)+" 行 第 "+(cursor%8+1)+" 列 "+what);
                InvalidateVisual();return true;
            }
            void Move(int tool,int a,int b)
            {
                if(!Ready||Animating)return;
                startCell=tool<0?a:-1;endCell=tool<0?b:-1;
                timer.Stop();old=(GardenTile[])game.Board.Clone();shownScore=game.Score;
                var next=owner.OrchardAction(tool,a,b);
                if(gone)return;
                if(next==null){Rest();return;}
                pick=at=-1;freeHint=false;hint=new int[0];
                if(!next.Valid){
                    if(tool>=0){Rest();return;}
                    owner.OrchardFeedback("未消除，不扣步",Alert);
                    owner.Cue(PlayEffects.Tap);
                    failA=a;failB=b;phase=0;clock.Restart();
                }else{
                    turn=next;frameIndex=0;
                    owner.OrchardHud(turn.Frames[0].Goals,shownScore);
                    StartFrame();
                }
                timer.Interval=TimeSpan.FromMilliseconds(16);timer.Start();InvalidateVisual();
            }
            internal static double X(int i){return 30+i%8*Side;}
            internal static double Y(int i){return 30+i/8*Side;}
            static void Paint(DrawingContext d,GardenTile t,double x,double y,double size)
            {
                if(t.Empty||size<.1)return;
                OrchardInk.Piece(d,t.Color,x,y,size,t.Special,t.Box);
            }
            void HintArt(DrawingContext d)
            {
                if(hint.Length!=2)return;
                int from=hint[0],to=hint[1];
                double x=(X(from)+X(to))/2,y=(Y(from)+Y(to))/2;
                foreach(int i in hint)Art.Box(d,X(i)-20,Y(i)-20,40,40,10,null,"#FFF78D",2.6);
                Art.Place(d,x,y,1,Math.Atan2(Y(to)-Y(from),X(to)-X(from))*180/Math.PI);
                Art.Dot(d,0,0,12,12,"#FFF487","#643830",1.5);
                Art.Shape(d,"M-6 0 H6 M0 -6 L6 0 0 6",null,"#63301C",2.9);
                d.Pop();
            }
            static double Ease(double value){return value*value*(3-2*value);}
            static void Burst(DrawingContext d,GardenTile t,int i,double p)
            {
                double x=X(i),y=Y(i);
                string color=t.Color<0?Gold:OrchardInk.Hues[t.Color];
                d.PushOpacity(1-p);
                Art.Dot(d,x,y,8+p*17,8+p*17,"#8FFFF8A4","#FFF7CA",2.1);
                for(int k=0;k<6;k++){
                    double theta=k*1.047+i*1.713;
                    double range=11+22*p;
                    double offX=x+range*Math.Cos(theta),offY=y+range*Math.Sin(theta)+p*p*8;
                    if(k%2==0)OrchardInk.Star(d,offX,offY,10-6*p,true);
                    else Art.Dot(d,offX,offY,3.7-2*p,3.7-2*p,color,White,1.2);
                }
                d.Pop();
            }
            void Beam(DrawingContext d,int pos,GardenTile tile,double t)
            {
                d.PushOpacity(Math.Sin(Math.PI*t)*.85);
                double x=X(pos),y=Y(pos);
                if(tile.Special==1||tile.Special==2){
                    for(int k=0;k<2;k++){
                        if(tile.Special==1)Art.Box(d,6,y-(k==0?7:2.5),356,k==0?14:5,3,k==0?Gold:White);
                        else Art.Box(d,x-(k==0?7:2.5),6,k==0?14:5,356,3,k==0?Gold:White);
                    }
                }else{
                    double r=tile.Special==4?223:65;
                    Art.Dot(d,x,y,r*t,r*t,"#35FFF68A",White,4);
                    Art.Dot(d,x,y,r*t*.8,r*t*.8,null,"#FFFFB7",3);
                }
                d.Pop();
            }
            protected override void OnRender(DrawingContext d)
            {
                int chapter=game.StageInfo.Chapter-1;
                string border=OrchardInk.Woods[chapter];
                Art.Box(d,0,1,368,367,18,border);
                Art.Box(d,0,0,368,365,18,border);
                d.PushClip(new RectangleGeometry(new Rect(7,7,354,354),11,11));
                GardenFrame frame=turn==null?null:turn.Frames[frameIndex];
                var source=frame==null?game.Board:frameIndex==0?old:turn.Frames[frameIndex-1].Board;
                var target=frame==null?game.Board:frame.Board;
                bool hit=frame!=null&&frame.Kind==1;
                double t=Ease(phase);
                for(int i=0;i<64;i++){
                    double x=X(i),y=Y(i);var tile=hit&&phase<.5?source[i]:target[i];
                    string ground=(i%8+i/8)%2==0?"#F3F4E5":"#E2EEE0";
                    if(tile.Dew>0)ground=tile.Dew==2?"#88DDF0":"#B4EBF3";
                    Art.Box(d,x-21.6,y-21.6,43.2,43.2,6.5,ground);
                    if(tile.Dew>0){
                        Art.Box(d,x-20,y-20,40,40,6,null,tile.Dew==1?"#23A2C2":"#1876AE",2.5);
                        if(tile.Dew==2)Art.Box(d,x-16.5,y-16.5,33,33,6,null,"#E9FFFA",2.2);
                        Art.Dot(d,x-15,y-15,2,2,White);
                    }
                }
                for(int i=0;i<64;i++){
                    var tile=target[i];double x=X(i),y=Y(i),size=42;
                    bool clipped=false;
                    if(frame==null){
                        if(i==failA||i==failB){
                            int j=i==failA?failB:failA;
                            double w=.35*Math.Sin(phase*Math.PI);
                            x+=(X(j)-x)*w;y+=(Y(j)-y)*w;
                        }
                        if(i==at||i==press){
                            Art.Box(d,x-20,y-20,40,40,9,"#FFF4B9","#E97E2A",2.9);
                            size=i==press?36:45;
                        }
                    }else if(hit){
                        if(frame.Hit.Contains(i)){
                            if(source[i].Box>0&&phase<.5){Paint(d,source[i],x+Math.Sin(phase*25)*1.9,y,42);continue;}
                            if(!source[i].Empty&&source[i].Box==0)
                                Paint(d,source[i],x,y,42*Math.Max(0,1.1-t*1.5));
                            size*=tile.Box>0?1-.15*Math.Sin(Math.PI*phase):t;
                        }
                    }else{
                        int pos=frame.From[i];
                        double a=frame.Kind==2?phase*phase*(2.55-1.55*phase):t;
                        if(pos>=0){
                            x+=(X(pos)-x)*(1-a);y+=(Y(pos)-y)*(1-a);
                        }else{
                            int top=i;while(top>=8&&target[top-8].Box==0)top-=8;
                            y+=(Y(top)+Side*pos-y)*(1-a);
                            d.PushClip(new RectangleGeometry(new Rect(X(i)-22,Y(top)-22,44,352)));
                            clipped=true;
                        }
                        if(frame.Kind==3)size*=1-Math.Sin(phase*Math.PI)*.35;
                    }
                    Paint(d,tile,x,y,size);
                    if(clipped)d.Pop();
                }
                if(frame==null&&!Animating){
                    HintArt(d);
                    if(cursor>=0&&IsKeyboardFocusWithin)Art.Box(d,X(cursor)-19,Y(cursor)-19,38,38,9,null,Ink,2.8);
                }
                if(hit){
                    int u=frameIndex==1&&startCell>=0?source[startCell].Special:0;
                    int v=frameIndex==1&&endCell>=0?source[endCell].Special:0;
                    bool couple=u>0&&u<4&&v>0&&v<4;
                    if(couple){
                        if(u==3&&v==3){
                            d.PushOpacity(.68*Math.Sin(Math.PI*phase));
                            Art.Box(d,X(endCell)-110,Y(endCell)-110,220,220,8,"#A8FFEA6F",White,4);d.Pop();
                        }else{
                            int radius=u==3||v==3?1:0;
                            for(int j=-radius;j<=radius;j++){
                                if(endCell/8+j>=0&&endCell/8+j<8)Beam(d,endCell+j*8,new GardenTile{Special=1},phase);
                                if(endCell%8+j>=0&&endCell%8+j<8)Beam(d,endCell+j,new GardenTile{Special=2},phase);
                            }
                        }
                    }
                    foreach(int i in frame.Fired){
                        if(couple&&(i==startCell||i==endCell))continue;
                        var real=source[i];
                        if(real.Special==0)real.Special=u==4?v:v==4?u:0;
                        if(real.Special>0)Beam(d,i,real,phase);
                    }
                    foreach(int i in frame.Hit)Burst(d,source[i],i,phase);
                }
                d.Pop();
            }
        }
    }
}
