using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        enum ReelPage { Play, Stake, Confirm, List, Detail }
        const string ReelBlue="#192E4B",ReelViolet="#474184",ReelHoney="#FFDE82",ReelIce="#CCE4FA";
        ReelPage reelPage;
        int reelStake=100,reelLines=20,reelIndex,reelOffset,reelPageNum,reelEpoch,reelRuleTab;
        bool reelPractice,reelSaving;
        string reelTraining="";
        DispatcherTimer reelTimer;
        readonly Stopwatch reelTime=new Stopwatch();
        Artwork reelBoard;
        TextBlock reelBeforeCoin,reelAfterCoin;
        void ReelBalanceChanged()
        {
            if(reelPage!=ReelPage.Confirm||ReelBusy||reelBeforeCoin==null||reelAfterCoin==null)return;
            long balance=s.CardCoins;
            reelBeforeCoin.Text=F(balance)+" 币";
            reelAfterCoin.Text=balance<reelStake?"余额不足":F(balance-reelStake)+" 币";
        }
        bool ReelBusy {get{return reelSaving||reelTime.IsRunning;}}
        string ReelUnit {get{return reelPractice?"分":"币";}}
        string ReelRaw {get{return reelPractice?reelTraining:ArcadeData;}}
        void ReelStop()
        {
            ++reelEpoch;
            reelBeforeCoin=reelAfterCoin=null;
            ReelStopMotion();
            reelPage=ReelPage.Play;reelIndex=reelPageNum=reelOffset=reelRuleTab=0;
            reelStake=100;reelLines=20;
        }
        void ReelStopMotion()
        {
            reelTime.Reset();reelBoard=null;
            if(reelTimer!=null){reelTimer.Stop();reelTimer.Tick-=ReelTick;reelTimer=null;}
        }
        void ReelTick(object sender,EventArgs args)
        {
            if(!reelTime.IsRunning||sender!=reelTimer)return;
            if(reelTime.ElapsedMilliseconds>=ReelWheel.Duration){ReelFinish();return;}
            if(reelBoard!=null&&reelBoard.IsVisible)reelBoard.InvalidateVisual();
        }
        void ReelFinish()
        {
            if(!reelTime.IsRunning)return;
            ReelStopMotion();Cue(PlayEffects.Latch);ArcadeRefresh();
        }
        void ReelAnimate()
        {
            ReelStopMotion();
            reelTimer=new DispatcherTimer(DispatcherPriority.Render);
            reelTimer.Interval=TimeSpan.FromMilliseconds(20);reelTimer.Tick+=ReelTick;
            reelTime.Restart();Cue(PlayEffects.Whirr);reelTimer.Start();ArcadeRefresh();
        }
        void ReelNavigate(ReelPage page)
        {
            if(ReelBusy)return;
            reelPage=page;reelIndex=0;ArcadeRefresh();
        }
        void ReelMode(bool practice)
        {
            if(ReelBusy||reelPractice==practice)return;
            reelPractice=practice;reelStake=100;reelLines=20;
            ReelNavigate(ReelPage.Play);
        }
        void ReelSpin(int epoch,bool confirm)
        {
            if(epoch!=reelEpoch||ReelBusy||reelPage!=(confirm?ReelPage.Confirm:ReelPage.Play))return;
            var ledger=ReelBook.Load(ReelRaw);
            if(ledger==null){CardToast("未能读取上次转轮，未扣款");return;}
            bool free=ledger.Latest!=null&&ledger.Latest.Left>0;
            if(!free&&!reelPractice){
                if(s.CardCoins<reelStake){
                    reelPage=ReelPage.Play;ArcadeRefresh();
                    CardToast("余额不足，可降低总额或切换练习");return;
                }
                if(reelStake>=10000&&!confirm){ReelNavigate(ReelPage.Confirm);return;}
            }
            // Preflight every possible outcome before drawing the five stops.
            long limit=free?ledger.Latest.Stake*2000L:reelStake*999L;
            if(!reelPractice&&s.CardNet>PetState.MaxTotal-limit){
                reelPage=ReelPage.Play;ArcadeRefresh();
                CardToast("接近记账上限，已暂停计币，可切换练习");return;
            }
            bool committed=false;
            reelSaving=true;
            try{
                var turn=ledger.Turn(reelStake,reelLines,ReelMachine.NewStops());
                var next=ledger.Save();
                // The local receipt and all bonus rights commit together,
                // before the animation. Replays and practice never touch coins.
                if(reelPractice){reelTraining=next;committed=true;}
                else committed=ArcadeSettle(Guid.NewGuid().ToString("N"),turn.Cost,turn.Paid,turn.Note,next);
            }finally{reelSaving=false;}
            // The host uses ReelBusy to hide its balance and disable wallet
            // navigation. Refresh a failed commit only after clearing this flag.
            reelPage=ReelPage.Play;
            if(!committed){
                ArcadeRefresh();CardToast("未能保存，本局未扣币，请稍后重试");return;
            }
            reelIndex=0;ReelAnimate();
        }
        static string ReelSigned(long v){return (v>0?"+":"")+F(v);}
        void ReelRender(Canvas c)
        {
            int epoch=++reelEpoch;
            reelBeforeCoin=reelAfterCoin=null;reelBoard=null;
            var ledger=ReelBook.Load(ReelRaw);
            if(ledger==null){
                Box(c,0,0,400,438,White,20,Faint);
                A(c,new Artwork(82,82,100,100,Art.Logo),159,74);
                L(c,"暂时无法读取转轮记录",8,177,18,Ink,true,384,true);
                L(c,"原记录已保留。可以先玩练习场，不使用棋牌币。",8,216,13,Sub,false,384,true);
                B(c,60,302,280,46,"进入练习场",()=>ReelMode(true));return;
            }
            var last=ledger.Latest;
            bool free=last!=null&&last.Left>0;
            int stake=free?last.Stake:reelStake,lines=free?last.Lines:reelLines;
            switch(reelPage){
                case ReelPage.List: ReelList(c,ledger);return;
                case ReelPage.Stake: if(!free){ReelChooseStake(c);return;}break;
                case ReelPage.Confirm:
                    if(!free&&!reelPractice&&reelStake>=10000){ReelConfirm(c,epoch);return;}break;
                case ReelPage.Detail:
                    if(reelOffset>=0&&reelOffset<Math.Min(ledger.Turns.Count,12)){
                        var replay=ledger.Turns[ledger.Turns.Count-1-reelOffset];
                        ReelGame(c,replay,replay.Stake,replay.Lines,true,epoch);return;
                    }
                    break;
                default:break;
            }
            reelPage=ReelPage.Play;
            ReelGame(c,last,stake,lines,false,epoch);
        }
        void ReelGame(Canvas c,ReelResult shown,int stake,int lines,bool replay,int epoch)
        {
            bool running=reelTime.IsRunning;
            bool free=shown!=null&&shown.Left>0;
            Box(c,0,0,400,262,ReelBlue,19).Background=Art.Fade("#3C3C7D","#102F47",78);
            A(c,new Artwork(400,262,400,262,d=>{
                ReelArt.Star(d,18,21,11,ReelHoney);ReelArt.Star(d,30,14,7,White);
                ReelArt.Star(d,149,16,7,ReelHoney);ReelArt.Star(d,160,27,11,ReelIce);
                for(int j=0;j<6;j++){
                    double top=58+j*28;
                    Art.Dot(d,7.5,top,2,2,j%2==0?ReelHoney:"#5A80BA");
                    Art.Dot(d,392.5,top,2,2,j%2==0?ReelHoney:"#5A80BA");
                }
            }),0,0);
            if(replay){
                L(c,"转轮复盘",34,9,17,ReelHoney,true);
                L(c,"最近第 "+(reelOffset+1)+" 局",175,13,12,White,true,108,true);
                B(c,290,7,98,29,"返回列表",()=>ReelNavigate(ReelPage.List),"#37FFFFFF",White,10,12).IsEnabled=!running;
            }else{
                L(c,"星港夜航",37,8,18,ReelHoney,true);
                Box(c,182,7,126,29,"#7C0E163B",11);
                for(int i=0;i<2;i++){
                    bool practice=i==1,on=practice==reelPractice;
                    var mode=B(c,185+60*i,9,60,25,practice?"练习":"计币",()=>ReelMode(practice),on?White:null,on?ReelBlue:ReelIce,9,12);
                    mode.IsEnabled=!running;
                }
                var list=B(c,316,7,72,29,"复盘  ›",delegate{reelPageNum=0;ReelNavigate(ReelPage.List);},"#37FFFFFF",White,10,12);
                AutomationProperties.SetName(list,"复盘");list.IsEnabled=!running;
            }
            Box(c,14,42,372,174,"#14182F",12,"#E2AD54");
            reelBoard=A(c,new Artwork(360,162,360,162,d=>ReelWheel.Draw(d,shown,reelIndex,
                running?reelTime.Elapsed.TotalMilliseconds:-1)),20,48);
            ReelDetail(c,shown,running);
            if(running){
                L(c,replay?"重播中 · 不改变余额":reelPractice?"练习中 · 不改变余额":shown.Free?
                    "免费转 · 本次连线奖励双倍":"本次投入 "+F(shown.Cost)+" 币",5,280,15,Ink,true,390,true);
                L(c,"跳过动画不影响本次结果",5,314,12,Sub,false,390,true);
                B(c,0,367,400,48,"跳过动画",ReelFinish,ReelBlue,White,14,16);return;
            }
            ReelScores(c,shown,replay);
            if(replay){
                string desc=(shown.Free?"免费转 · 奖励 ×2":"普通转")+"   /   "+shown.Lines+" 线   /   每线 "+F(shown.Stake/shown.Lines)+ReelUnit;
                L(c,desc,0,328,13,Ink,true,400,true);
                B(c,0,364,173,48,"重播本局",delegate{reelIndex=0;ReelAnimate();},Soft,Green,14,14);
                B(c,182,364,218,48,"回到转轮",()=>ReelNavigate(ReelPage.Play),Ink,White,14,14);
                L(c,"复盘只展示原结果，不改变余额和剩余次数",5,419,11,Sub,false,390,true);
                return;
            }
            if(free){
                Box(c,0,321,400,39,"#F1EAFE",12);
                A(c,new Artwork(31,31,100,100,d=>ReelArt.Put(d,8,50,50,99)),7,325);
                L(c,"免费转剩 "+shown.Left+" 次",44,329,14,ReelViolet,true,157);
                L(c,lines+" 线 × "+F(stake/lines)+" "+ReelUnit+"   双倍奖励",172,331,12,ReelViolet,true,214).TextAlignment=TextAlignment.Right;
            }else{
                Box(c,0,321,176,39,"#E6EEE9",12);
                for(int k=0;k<3;k++){
                    int n=ReelMachine.LineCounts[k];
                    B(c,3+57*k,324,56,33,n+" 线",()=>{reelLines=n;ArcadeRefresh();},n==lines?White:null,n==lines?Green:Sub,10,12);
                }
                B(c,184,321,216,39,"总额   "+F(stake)+" "+ReelUnit+"    ▾",()=>ReelNavigate(ReelPage.Stake),"#FFECCA","#844411",12,13);
            }
            string spin=free?"免费转一次":reelPractice?"练习转一次":"转一次   ·   "+F(stake)+" 币";
            if(reelPractice&&free)spin="练习免费转一次";
            B(c,0,367,400,48,spin,()=>ReelSpin(epoch,false),free?ReelViolet:reelPractice?ReelBlue:Ink,White,14,16);
            string tip=free?(shown.Extended?"本组已续转 · 保留原总额和线数":"再集齐 3 枚月亮可额外续 3 转一次"):
                reelPractice?"练习只记分，不扣币也不发币":"每线 "+F(stake/lines)+" 币 · 3 枚月亮起送免费转";
            L(c,tip,2,419,11,Sub,false,396,true);
        }
        void ReelDetail(Canvas c,ReelResult shown,bool running)
        {
            int pages=shown==null?0:shown.Pages;
            if(reelIndex<0||reelIndex>=pages)reelIndex=0;
            string msg="从最左列起，沿线路连出 3 个相同图案";
            if(running)msg="转轮依次停下，连线奖励可叠加";
            else if(shown!=null){
                if(shown.Added>0&&reelIndex==0)msg=shown.Moons+" 枚月亮  ·  "+(shown.Free?"再赠":"获得")+" "+shown.Added+" 次免费转";
                else if(shown.Wins.Count>0){
                    var win=shown.Wins[reelIndex-(shown.Added>0?1:0)];
                    msg="第 "+(win.Line+1)+" 线   "+ReelMachine.Names[win.Symbol]+" ×"+win.Count+"    +"+F(win.Coins);
                }else if(shown.Free&&shown.Moons>=3&&shown.Extended)msg="本组已续转过，本次未连线";
                else msg="本次未连线 · 月亮 "+shown.Moons+" 枚";
            }
            bool nav=!running&&pages>1;
            if(nav){
                IconButton(c,13,223,29,"back","上一条获奖线",delegate{reelIndex=(reelIndex+pages-1)%pages;ArcadeRefresh();},"#30FFFFFF",White,16);
                IconButton(c,358,223,29,"right","下一条获奖线",delegate{reelIndex=(reelIndex+1)%pages;ArcadeRefresh();},"#30FFFFFF",White,16);
                msg=(reelIndex+1)+"/"+pages+"    "+msg;
            }
            L(c,msg,nav?43:7,228,msg.Length>31?11.5:nav?12.5:13,pages>0&&!running?ReelHoney:ReelIce,true,nav?314:386,true);
        }
        void ReelScores(Canvas c,ReelResult shown,bool replay)
        {
            int cost=shown==null?0:shown.Cost;
            long paid=shown==null?0:shown.Paid;
            string[] values={F(cost),F(paid),ReelSigned(paid-cost)};
            string[] labels={reelPractice?"练习投入":replay?"本局投入":"上局投入",reelPractice?"练习返分":"总返还",reelPractice?"分数变化":"净变化"};
            if(shown!=null&&shown.Free)labels[0]="免费转 ×2";
            for(int i=0;i<3;i++){
                if(i>0)Box(c,133*i,277,1,31,"#DBE6DC",0);
                L(c,labels[i],i*133,267,11,Sub,false,133,true);
                string ink=i!=2?Ink:paid-cost<0?Alert:paid-cost>0?Green:Ink;
                L(c,shown==null?"—":values[i],i*133,283,values[i].Length>12?13:values[i].Length>10?15:18,ink,true,133,true);
            }
        }
        void ReelChooseStake(Canvas c)
        {
            L(c,"选择本局总额",2,1,18,Ink,true);
            L(c,"当前 "+reelLines+" 线，格子上方是整局总额，下方是每条线的金额。",2,28,12,Sub);
            for(int i=0;i<ReelMachine.Stakes.Length;i++){
                int value=ReelMachine.Stakes[i];bool on=value==reelStake;
                int inRow=Math.Min(3,ReelMachine.Stakes.Length-i/3*3);
                double width=(400-(inRow-1)*8.0)/inRow;
                var tile=C(width-4,52);
                bool high=value>=200000;
                L(tile,"总额 "+F(value),0,5,13.5,on?White:high?"#814118":Ink,true,tile.Width,true);
                L(tile,"每线 "+F(value/reelLines)+" "+ReelUnit,0,27,11.5,on?ReelIce:high?"#8B5733":Sub,false,tile.Width,true);
                var button=Tile(c,i%3*(width+8),54+i/3*59,tile,"总额 "+F(value)+ReelUnit,()=>{reelStake=value;ReelNavigate(ReelPage.Play);},
                    on?Ink:high?"#FFF0D7":White,11,on?Ink:high?"#F4DBB2":Faint);
                button.Width=width;button.Height=54;
            }
            L(c,reelPractice?"练习只计分，不使用棋牌币":"单局最高 500 万币 · 1 万币起，每次转动须单独确认",0,354,12,Sub,true,400,true);
            B(c,0,383,400,49,"返回转轮",()=>ReelNavigate(ReelPage.Play),Ink,White,14,15);
        }
        void ReelConfirm(Canvas c,int epoch)
        {
            Box(c,0,0,400,438,White,19,Faint);
            A(c,new Artwork(60,51,80,68,ReelArt.Cabinet),170,12);
            L(c,"确认本次大额转动",0,69,18,Ink,true,400,true);
            L(c,"本局总投入",0,105,13,Sub,true,400,true);
            L(c,F(reelStake)+" 币",10,124,29,Alert,true,380,true);
            L(c,reelLines+" 线  ×  每线 "+F(reelStake/reelLines)+" 币",0,171,13,Sub,true,400,true);
            Box(c,19,207,362,100,"#FFF0D8",13);
            L(c,"当前余额",32,221,13,Ink,true);
            reelBeforeCoin=L(c,"",138,219,15,Ink,true,227);reelBeforeCoin.TextAlignment=TextAlignment.Right;
            Box(c,32,255,333,1,"#F2D7AF",0);
            L(c,"扣除后余额",32,270,13,"#874B1E",true);
            reelAfterCoin=L(c,"",138,267,16,"#874B1E",true,227);reelAfterCoin.TextAlignment=TextAlignment.Right;
            ReelBalanceChanged();
            L(c,"上方余额未含本局返还。确认后立即结算，关窗仍保留结果。",12,322,12,Sub,false,376,true);
            B(c,18,363,147,49,"取消",()=>ReelNavigate(ReelPage.Play),Soft,Ink,13,15);
            B(c,175,363,207,49,"确认转一次",()=>ReelSpin(epoch,true),Ink,White,13,15);
        }
        void ReelList(Canvas c,ReelBook ledger)
        {
            int count=Math.Min(12,ledger.Turns.Count);
            int pages=Math.Max(1,(count+5)/6);
            reelPageNum=Math.Max(0,Math.Min(pages-1,reelPageNum));
            L(c,reelPractice?"练习复盘":"计币复盘",2,0,18,Ink,true);
            L(c,"最近 12 局 · 点击查看连线",164,5,12,Sub,false,234).TextAlignment=TextAlignment.Right;
            if(count==0){
                A(c,new Artwork(100,85,80,68,ReelArt.Cabinet),150,129);
                L(c,"完成第一局后，就能在这里逐线回看",0,233,14,Sub,true,400,true);
            }
            int start=reelPageNum*6;
            for(int i=0;i<6&&start+i<count;i++){
                int pos=start+i;
                var r=ledger.Turns[ledger.Turns.Count-1-pos];
                var tile=C(399,46);
                int icon=r.Added>0?ReelMachine.Moon:r.Wins.Count>0?r.Wins[0].Symbol:r.Grid[4];
                A(tile,new Artwork(34,34,100,100,d=>ReelArt.Put(d,icon,50,50,95)),8,6);
                L(tile,(r.Free?"免费转 ×2":F(r.Cost)+" "+ReelUnit)+"   ·   "+r.Lines+" 线",51,4,12.5,Ink,true,179);
                string subline="返还 "+F(r.Paid)+(r.Added>0?"  ·  赠 "+r.Added+" 转":"");
                L(tile,subline,51,24,11,Sub,false,208);
                L(tile,ReelSigned(r.Net),243,13,14,r.Net>0?Green:r.Net<0?Alert:Sub,true,122).TextAlignment=TextAlignment.Right;
                I(tile,"right",373,15,16,Sub);
                Tile(c,0,35+i*50,tile,"复盘最近第 "+(pos+1)+" 局",()=>{reelOffset=pos;ReelNavigate(ReelPage.Detail);},White,12,Faint);
            }
            if(pages>1){
                IconButton(c,132,339,31,"back","上一页复盘",()=>{--reelPageNum;ArcadeRefresh();},Soft).IsEnabled=reelPageNum>0;
                IconButton(c,237,339,31,"right","下一页复盘",()=>{++reelPageNum;ArcadeRefresh();},Soft).IsEnabled=reelPageNum+1<pages;
                L(c,(reelPageNum+1)+" / "+pages,164,345,13,Ink,true,72,true);
            }
            B(c,0,383,400,49,"回到转轮",()=>ReelNavigate(ReelPage.Play),Ink,White,14,15);
        }
    }
}
