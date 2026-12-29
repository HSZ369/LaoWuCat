using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        enum DerbyView{Entry,Confirm,Track,Results,History,Analysis}
        DerbyView derbyView;
        DerbyBook derbyBook;
        string derbyLoaded;
        int derbyMode,derbyA,derbyB=-1,derbyCost,derbyGeneration;
        bool derbyWriting,derbyReplay,derbyLarge;
        TextBlock derbyAfter;
        long derbyDebit;
        void DerbyBalanceChanged()
        {
            if(derbyView==DerbyView.Confirm&&derbyAfter!=null)
                derbyAfter.Text=DerbyBalanceText(s.CardCoins,derbyDebit);
        }
        static string DerbyBalanceText(long available,long debit)
        {
            return available<debit?"余额不足":F(available-debit)+" 币";
        }
        DerbyRound derbyCurrent;
        DispatcherTimer derbyTimer;
        readonly Stopwatch derbyClock=new Stopwatch();
        double derbyOffset,derbyScale;
        Action<double> derbyFrame;
        bool DerbyBusy{get{return derbyWriting||derbyView==DerbyView.Track;}}

        void DerbyIcon(Canvas c)
        {
            A(c,new Artwork(80,68,80,68,d=>{
                Art.Dot(d,41,32,30,30,"#FFDF95");
                Art.Shape(d,"M20 16 H3 L8 21 L3 26 H20Z","#EB7455");
                Art.Shape(d,"M20 15 V39",null,"#975B4D",2.2);
                Art.Dot(d,20,14,2.7,2.7,"#F6BD62");
                Art.Dot(d,42,60,31,4,"#32483229");
                DerbyArt.Horse(d,0,5,4,.67,.26,.88);
                Art.Shape(d,"M62 19 Q67 19 67 12 Q68 19 73 19 Q68 20 67 26 Q67 20 62 19","#FFFDF7");
            }),0,0);
        }

        void DerbyRender(Canvas c)
        {
            derbyAfter=null;
            if(derbyBook==null||derbyLoaded!=ArcadeData){
                DerbyStop();
                derbyLoaded=ArcadeData;
                derbyBook=DerbyBook.Decode(derbyLoaded);
                if(derbyBook==null)using(var rng=new DerbyRandom())derbyBook=Derby.NewBook(rng.Below);
                derbyView=DerbyView.Entry;derbyCurrent=null;
                derbyCost=0;derbyMode=0;derbyA=0;derbyB=-1;
            }
            derbyGeneration++;
            switch(derbyView){
                case DerbyView.Confirm: DerbyConfirm(c,derbyBook.Next,DerbyPick());break;
                case DerbyView.Track: DerbyRunView(c,derbyCurrent,false);break;
                case DerbyView.Results: DerbyResults(c,derbyCurrent);break;
                case DerbyView.History: DerbyHistory(c,derbyBook);break;
                case DerbyView.Analysis: DerbyAnalysis(c,derbyBook);break;
                default: DerbyEntry(c,derbyBook.Next);break;
            }
        }
        void DerbyEndTimer()
        {
            derbyClock.Reset();
            if(derbyTimer!=null){
                derbyTimer.Stop();derbyTimer.Tick-=DerbyTick;derbyTimer=null;
            }
            derbyFrame=null;
        }
        void DerbyStop()
        {
            derbyGeneration++;
            DerbyEndTimer();
            if(derbyView==DerbyView.Track)derbyView=DerbyView.Results;
            if(derbyView==DerbyView.Confirm)derbyView=DerbyView.Entry;
            derbyCost=0;derbyLarge=false;derbyAfter=null;
        }
        static string DerbyOdds(long hundredths){return (hundredths/100m).ToString("0.00",CultureInfo.InvariantCulture)+"×";}
        static string DerbyProb(decimal p){return (100*p).ToString("0.0",CultureInfo.InvariantCulture)+"%";}
        static string DerbyName(int i){return (i+1)+" 号"+Derby.Horse[i];}
        static string DerbyChoice(DerbyTicket t)
        {
            return t.Mode==2?(t.A+1)+" 号 + "+(t.B+1)+" 号":DerbyName(t.A);
        }
        static string DerbyTitle(DerbyCard card)
        {
            int k=card.Track;
            return Derby.Weather[k]+" · "+(Derby.Turf[k]?"草地":"沙地")+" · "+Derby.Metres[k]+" 米";
        }
        static string DerbyStamp(int t)
        {
            return (t/6000)+":"+(t%6000/100).ToString("00")+"."+(t%100).ToString("00");
        }
        static string DerbyGain(long n){return n>0?"+"+F(n):F(n);}
        static TextBlock DerbyRight(Canvas c,string text,double x,double y,double w,double size,string color,bool bold=false)
        {
            var label=L(c,text,x,y,size,color,bold,w);
            label.TextAlignment=System.Windows.TextAlignment.Right;return label;
        }
        static void DerbyNumber(Canvas c,int i,double x,double y,int size)
        {
            Box(c,x,y,size,size,DerbyArt.Silk[i],size/2.0);
            L(c,(i+1).ToString(),x,y+size*.07,size*.6,White,true,size,true);
        }
        Action DerbyGuard(Action action)
        {
            int generation=derbyGeneration;
            return delegate{if(generation==derbyGeneration&&!derbyWriting)action();};
        }
        void DerbyGo(DerbyView next)
        {
            if(derbyWriting)return;
            if(next!=DerbyView.Track)DerbyEndTimer();
            if(derbyView==DerbyView.Track&&next==DerbyView.Results)Cue(PlayEffects.Latch);
            derbyView=next;ArcadeRefresh();
        }
        DerbyTicket DerbyPick(){return new DerbyTicket{A=derbyA,B=derbyB,Mode=derbyMode,Cost=derbyCost};}
        void DerbySwitch(int mode)
        {
            if(derbyMode!=mode){
                derbyMode=mode;derbyB=-1;derbyA=mode==2?-1:Math.Max(0,derbyA);ArcadeRefresh();
            }
        }
        void DerbySelect(int i)
        {
            if(derbyMode!=2||derbyA<0)derbyA=i;
            else if(i==derbyA){
                derbyA=derbyB;derbyB=-1;
            }else derbyB=derbyB==i?-1:i;
            ArcadeRefresh();
        }

        void DerbyBanner(Canvas c,DerbyCard card)
        {
            A(c,new Artwork(400,66,400,66,d=>{
                d.PushClip(new RectangleGeometry(new System.Windows.Rect(0,0,400,66),15,15));
                DerbyArt.Panorama(d,card.Track,66,0);
                d.DrawRectangle(Art.Fade("#FF123F3C","#00123F3C",7),null,new System.Windows.Rect(0,0,400,66));
                DerbyArt.Horse(d,card.Track%2==0?0:5,202,3,.72,.3,.98);d.Pop();
            }),0,0);
            L(c,Derby.Course[card.Track],14,8,18,White,true);
            L(c,"第 "+card.Number+" 场",100,13,11,"#FFF1AC",true,98);
            L(c,DerbyTitle(card),14,36,12.5,White,true);
            B(c,307,5,81,26,"赛前分析",DerbyGuard(()=>DerbyGo(DerbyView.Analysis)),"#EDFFFFFF",Ink,9,12);
            B(c,307,35,81,26,"赛果记录",DerbyGuard(()=>DerbyGo(DerbyView.History)),"#DB163C38",White,9,12);
        }
        void DerbyAnalysis(Canvas c,DerbyBook book)
        {
            var card=book.Next;
            L(c,"赛前分析",1,1,16,Ink,true);
            DerbyRight(c,Derby.Course[card.Track]+"  ·  "+DerbyTitle(card),88,5,310,12,Green,true);
            string[] labels={"赛马","场地","距离","状态","实力","近三场"};
            int[] x={4,89,142,195,249,304};
            Box(c,0,33,400,32,Ink,10);
            for(int i=0;i<6;i++)L(c,labels[i],x[i],40,12,White,true,i==0?82:i==5?91:49,true);
            for(int i=0;i<6;i++){
                double y=70+i*40;
                Box(c,0,y,400,36,White,11,Faint);
                DerbyNumber(c,i,9,y+7,21);
                L(c,Derby.Horse[i],39,y+8,13,Ink,true);
                int[] changes={card.Going(i),card.Distance(i),card.Condition(i)};
                for(int j=0;j<3;j++){
                    int delta=changes[j];
                    L(c,DerbyGain(delta),x[j+1],y+9,12.5,delta>0?Green:delta<0?Alert:Sub,true,49,true);
                }
                Box(c,252,y+6,43,24,DerbyArt.Wash[i],8);
                L(c,card.Weight(i).ToString(),249,y+8,13,DerbyArt.Silk[i],true,49,true);
                for(int j=0;j<3;j++){
                    int place=book.Results.Count>j?1+Array.IndexOf(book.Results[j].Order,i):0;
                    if(place==1)Box(c,310+j*27,y+7,22,22,"#FFE5A5",11);
                    L(c,place==0?"–":place.ToString(),310+j*27,y+8,12.5,place==1?"#8C520C":Sub,place==1,22,true);
                }
            }
            L(c,"基础 100 分加三项修正。实力越高，夺冠概率越大。",3,319,12.5,Ink,true);
            L(c,"近三场从左到右由近及远，往绩不影响本场结果。",3,346,12.5,Sub);
            B(c,0,383,400,48,"回到赛场",DerbyGuard(()=>DerbyGo(DerbyView.Entry)),Ink,White,14,14);
        }
        void DerbyEntry(Canvas c,DerbyCard card)
        {
            DerbyBanner(c,card);
            Box(c,0,72,400,38,"#E7EEE9",13);
            for(int m=0;m<3;m++){
                int j=m;
                B(c,4+131*m,76,130,30,Derby.Modes[m],DerbyGuard(()=>DerbySwitch(j)),
                    m==derbyMode?White:null,m==derbyMode?Green:Sub,10,13);
            }
            L(c,Derby.Tips[derbyMode],3,114,12,Ink,true,211);
            DerbyRight(c,derbyMode!=2?"命中率  /  含本金倍数":derbyA<0?"先看单马进前二概率":"选择搭档  /  组合倍数",210,115,187,11,Sub);
            var entry=DerbyPick();
            for(int i=0;i<6;i++){
                int lane=i;
                bool selected=i==derbyA||i==derbyB;
                var tile=C(195,54);
                A(tile,new Artwork(62,48,110,85,d=>DerbyArt.Horse(d,lane,3,0,.96,.05,.13)),1,3);
                DerbyNumber(tile,i,5,4,17);
                L(tile,Derby.Horse[i],66,6,14,Ink,true);
                L(tile,Derby.FormName[card.Form[i]+2],100,8,11,card.Form[i]>0?Alert:Sub,true);
                L(tile,(Derby.Grass[i]?"草":"沙")+" · "+Derby.StyleName[Derby.Style[i]+1],66,29,11.5,Sub);
                int partner=derbyMode==2?(i==derbyA?derbyB:derbyA):-1;
                if(derbyMode==2&&derbyA<0){
                    DerbyRight(tile,DerbyProb(card.Chance(1,i)),123,6,63,13,DerbyArt.Silk[i],true);
                    DerbyRight(tile,"进前二",123,29,63,11,Sub);
                }else if(derbyMode==2&&partner<0)DerbyRight(tile,"已选",130,15,54,12,Green,true);
                else{
                    DerbyRight(tile,DerbyOdds(card.Rate(derbyMode,i,partner)),121,5,65,13.5,DerbyArt.Silk[i],true);
                    DerbyRight(tile,DerbyProb(card.Chance(derbyMode,i,partner)),128,29,58,11.5,Sub);
                }
                string hint=DerbyName(i)+" · "+(Derby.Grass[i]?"草地":"沙地")+" · "+Derby.StyleName[Derby.Style[i]+1]+" · "+Derby.FormName[card.Form[i]+2];
                var button=Tile(c,i%2*205,136+i/2*59,tile,hint,DerbyGuard(()=>DerbySelect(lane)),selected?DerbyArt.Wash[i]:White,13,selected?DerbyArt.Silk[i]:Faint);
                button.ToolTip=hint+" · 实力 "+card.Weight(i)+(selected?" · 已选":"");
            }
            bool ready=entry.Valid();
            string pick=ready?DerbyChoice(entry)+"  "+DerbyOdds(card.Rate(entry.Mode,entry.A,entry.B)):
                derbyA<0?"先挑第一匹马":DerbyName(derbyA)+" · 再选一匹";
            L(c,pick,2,312,12,Ink,true,195);
            DerbyRight(c,ready&&entry.Cost!=0?"命中返还 "+F(entry.Return(card))+" 币":entry.Cost==0?"练习不扣币，不发币":"双马不分先后",184,312,213,12,Green,true);
            string[] units={"免费","100","500","1千","5千","1万","5万","10万","20万","50万","100万","200万","500万"};
            B(c,0,334,53,32,derbyLarge?"‹ 常规":"大额 ›",DerbyGuard(()=>{
                derbyLarge=!derbyLarge;derbyCost=0;ArcadeRefresh();
            }),derbyLarge?Soft:"#FFE8BD",derbyLarge?Green:"#8C4D13",9,12);
            double step=346.0/(derbyLarge?6:8);
            for(int option=0;option<(derbyLarge?6:8);option++){
                int k=derbyLarge&&option>0?option+7:option;
                int cost=Derby.Units[k];bool selected=cost==entry.Cost;
                var button=B(c,57+option*step,334,step-3,32,units[k],DerbyGuard(()=>{derbyCost=cost;ArcadeRefresh();}),
                    selected?Ink:derbyLarge&&cost!=0?"#FFF1D7":"#E7F0E9",selected?White:Ink,9,12);
                string label=cost==0?"免费练习":cost+" 币";
                AutomationProperties.SetName(button,label);
                button.ToolTip=label+(cost>s.CardCoins?" · 余额不足":"");
            }
            L(c,entry.Cost==0?"免费练习":"本场投入 "+F(entry.Cost)+" 币",2,378,14,entry.Cost>100000?Alert:Ink,true,184);
            L(c,entry.Cost==0?"单场结算 · 无额外费用":"需再次确认 · 无额外费用",2,401,11.5,Sub,false,187);
            string action=entry.Cost==0?"免费开跑":"核对选择";
            B(c,191,376,209,55,!ready?(derbyA<0?"请选择两匹马":"请选择搭档"):action,DerbyGuard(()=>{
                if(derbyView!=DerbyView.Entry||!entry.Valid())return;
                if(entry.Cost==0)DerbyStart(card,entry);
                else if(s.CardCoins>=entry.Cost)DerbyGo(DerbyView.Confirm);
                else CardToast("游戏币不足，请选择免费练习或调低金额");
            }),Green,White,15,15).IsEnabled=ready;
        }
        void DerbyConfirm(Canvas c,DerbyCard card,DerbyTicket entry,long? sampleBalance=null)
        {
            Box(c,0,0,400,98,Ink,16);
            L(c,entry.Cost>100000?"大额参赛确认":"核对本场选择",17,13,18,entry.Cost>100000?Gold:White,true);
            L(c,Derby.Course[card.Track]+"  ·  第 "+card.Number+" 场",18,42,12.5,Mint,true,233);
            L(c,DerbyTitle(card),18,65,12,White);
            A(c,new Artwork(158,94,158,94,d=>{
                Art.Dot(d,92,47,44,44,"#FFDF95");
                if(entry.Mode==2){
                    DerbyArt.Horse(d,entry.B,8,0,.82,.18,1);
                    DerbyArt.Horse(d,entry.A,56,22,.85,.3,1);
                }else DerbyArt.Horse(d,entry.A,30,3,1.08,.25,1);
            }),233,2);
            Box(c,0,110,400,196,White,17,Faint);
            long gross=entry.Return(card);
            string[] keys={"选择","命中率","返还倍数","本场投入","扣除后余额","命中总返还","未中净变化"};
            string[] vals={Derby.Modes[entry.Mode]+" · "+DerbyChoice(entry),
                DerbyProb(card.Chance(entry.Mode,entry.A,entry.B)),
                DerbyOdds(card.Rate(entry.Mode,entry.A,entry.B))+"（含本金）",
                F(entry.Cost)+" 币",DerbyBalanceText(sampleBalance??s.CardCoins,entry.Cost),
                F(gross)+" 币","−"+F(entry.Cost)+" 币"};
            for(int n=0;n<keys.Length;n++){
                L(c,keys[n],16,120+26*n,13,Sub);
                var field=DerbyRight(c,vals[n],119,119+26*n,263,13.5,n==5?Green:n==3||n==6?Alert:Ink,true);
                if(n==4&&!sampleBalance.HasValue){derbyDebit=entry.Cost;derbyAfter=field;}
            }
            L(c,"游戏币仅用于娱乐，不可购买或兑换。",3,318,12,Sub);
            L(c,"确认后立即结算，退出或跳过动画不会改变赛果。",3,341,12,Alert,true);
            B(c,0,379,142,52,"返回修改",DerbyGuard(()=>DerbyGo(DerbyView.Entry)),Soft,Green,14,14);
            B(c,152,379,248,52,"确认参赛",DerbyGuard(()=>DerbyStart(card,entry)),Ink,White,14,15);
        }
        void DerbyStart(DerbyCard card,DerbyTicket ticket)
        {
            if(derbyWriting||derbyView!=(ticket.Cost==0?DerbyView.Entry:DerbyView.Confirm)||
               derbyBook.Next!=card||!ticket.Valid()||derbyLoaded!=ArcadeData)return;
            if(ticket.Cost>s.CardCoins){CardToast("余额不足，请返回调整");return;}
            if(ticket.Cost>0&&s.CardNet>PetState.MaxTotal-(ticket.Return(card)-ticket.Cost)){
                CardToast("接近记账上限，请返回选择练习或较低档位");return;
            }
            derbyWriting=true;
            try{
                DerbyBook next;
                using(var rng=new DerbyRandom())next=Derby.Play(derbyBook,ticket,rng.Below);
                var result=next.Results[0];
                string encoded=next.Encode();
                string detail="第"+card.Number+"场 "+Derby.Modes[ticket.Mode]+" "+(ticket.A+1)+(ticket.Mode==2?"+"+(ticket.B+1):"")+"号 "+
                    (ticket.Cost==0?"练习":"")+(ticket.Won(result.Order)?"命中":"未中");
                if(!ArcadeSettle(Guid.NewGuid().ToString("N"),checked((int)ticket.Cost),result.Paid(),detail,encoded)){
                    CardToast("本场未能保存，未扣币。请稍后重试。");return;
                }
                derbyBook=next;derbyLoaded=encoded;derbyCurrent=result;
                derbyCost=0;derbyLarge=false;
            }finally{derbyWriting=false;}
            DerbyAnimate(false);
        }

        double hoofTime;
        void DerbyAnimate(bool replay)
        {
            DerbyEndTimer();
            derbyReplay=replay;derbyScale=1;derbyOffset=0;
            derbyTimer=new DispatcherTimer(DispatcherPriority.Render){Interval=TimeSpan.FromMilliseconds(33)};
            derbyTimer.Tick+=DerbyTick;derbyClock.Start();
            hoofTime=.74;derbyTimer.Start();DerbyGo(DerbyView.Track);
        }
        double DerbyElapsed(){return derbyOffset+derbyScale*derbyClock.Elapsed.TotalSeconds;}
        void DerbyTick(object sender,EventArgs args)
        {
            if(derbyView!=DerbyView.Track||derbyCurrent==null){DerbyEndTimer();return;}
            double elapsed=DerbyElapsed();
            if(elapsed>=hoofTime&&elapsed<DerbyFinish(derbyCurrent)&&cardWindow!=null&&cardWindow.WindowState!=System.Windows.WindowState.Minimized){
                Cue(PlayEffects.Hooves);hoofTime=elapsed+.76*derbyScale;
            }
            if(elapsed>=DerbyFinish(derbyCurrent)+.94)DerbyGo(DerbyView.Results);
            else if(derbyFrame!=null)derbyFrame(elapsed);
        }
        static double DerbyFinish(DerbyRound round)
        {
            return .74+round.Time[round.Order[5]]/100.0/13;
        }
        void DerbyRunView(Canvas c,DerbyRound round,bool sample)
        {
            var card=round.Card;
            L(c,Derby.Course[card.Track]+" · "+(derbyReplay?"回放":"第 "+card.Number+" 场"),1,1,15,Ink,true,205);
            TextBlock distance=DerbyRight(c,"",190,2,208,13,Green,true);
            double clock=0,tick=0;
            bool finish=false;
            var scene=A(c,new Artwork(400,254,400,254,d=>DerbyArt.Track(d,round,clock,tick,finish)),0,30);
            Box(c,8,37,187,25,"#DD173F39",10);
            var call=L(c,"",8,41,11.5,White,true,187,true);
            Box(c,0,293,400,73,Ink,14);
            var live=L(c,"",14,302,14,White,true,375);
            var mine=L(c,"",14,330,12.5,Mint,true,375);
            int[] positions=new int[6];
            double[] progress=new double[6];
            int lastMeter=-1,leader=-1;double passed=-2;
            string lastTop="",lastRank="",lastCall="";
            Action<double> draw=delegate(double elapsed){
                tick=elapsed;
                clock=(elapsed-.74)*1300;
                finish=elapsed>=DerbyFinish(round);
                int n=0;
                for(int lane=0;lane<6;lane++){
                    double p=Derby.Progress(round,lane,clock);
                    progress[lane]=p;
                    int j=n++;
                    while(j>0&&(progress[positions[j-1]]<p||
                        p>=1&&progress[positions[j-1]]>=1&&round.Time[positions[j-1]]>round.Time[lane])){
                        positions[j]=positions[j-1];j--;
                    }
                    positions[j]=lane;
                }
                int metres=(int)Math.Ceiling((1-progress[positions[0]])*Derby.Metres[card.Track]);
                if(clock>0&&positions[0]!=leader){
                    if(leader!=-1&&elapsed>1.1)passed=elapsed;
                    leader=positions[0];
                }
                string phrase=clock<=0?"等待发令":DerbyName(leader)+(metres==0?"  ·  夺冠 "+DerbyStamp(round.Time[leader]):
                    elapsed-passed<.85?"  ·  完成反超":metres<250?"  ·  全速冲线":
                    elapsed<1.95?"  ·  抢占先机":"  ·  保持领先");
                if(phrase!=lastCall)call.Text=lastCall=phrase;
                if(metres!=lastMeter){
                    lastMeter=metres;
                    distance.Text=metres==0?"冲线 · 官方计时":Derby.Metres[card.Track]+" 米  /  剩 "+metres+" 米";
                }
                string top=clock<=0?"各就各位  ·  即将开闸":(metres==0?"冲线":metres<250?"冲刺":"领先")+"     ① "+DerbyName(positions[0])+"    ② "+DerbyName(positions[1])+"    ③ "+DerbyName(positions[2]);
                if(top!=lastTop)live.Text=lastTop=top;
                DerbyTicket t=round.Ticket;
                string rank=clock<=0?Derby.Modes[t.Mode]+"   "+DerbyChoice(t):"我的"+Derby.Modes[t.Mode]+"    "+DerbyName(t.A)+" · 第 "+(1+Array.IndexOf(positions,t.A))+" 名"+
                    (t.Mode==2?"    "+DerbyName(t.B)+" · 第 "+(1+Array.IndexOf(positions,t.B))+" 名":"");
                if(rank!=lastRank)mine.Text=lastRank=rank;
                scene.InvalidateVisual();
            };
            if(!sample)derbyFrame=draw;
            draw(sample?DerbyFinish(round)*.71:DerbyElapsed());
            B(c,0,380,126,50,derbyScale==2?"恢复原速":"2 倍速",DerbyGuard(()=>{
                derbyOffset=DerbyElapsed();derbyClock.Restart();derbyScale=derbyScale==2?1:2;ArcadeRefresh();
            }),Soft,Green,13,14);
            B(c,137,380,263,50,"跳过动画",DerbyGuard(()=>DerbyGo(DerbyView.Results)),Ink,White,13,14);
        }

        void DerbyResults(Canvas c,DerbyRound r)
        {
            var t=r.Ticket;
            int winner=r.Order[0];
            bool win=t.Won(r.Order);long gross=r.Paid();
            Box(c,0,0,400,98,win?"#155645":Ink,16);
            L(c,(t.Cost==0?"练习 · ":"")+(win?"命中":"未命中"),15,11,17,win?Gold:White,true,150);
            L(c,Derby.Course[r.Card.Track]+"  ·  第 "+r.Card.Number+" 场",15,39,12,Mint,true,218);
            L(c,Derby.Modes[t.Mode]+"  "+DerbyChoice(t)+"  "+DerbyOdds(r.Card.Rate(t.Mode,t.A,t.B)),15,65,12,White,true,237);
            DerbyRight(c,"本场净变化",229,16,155,11,Mint,true);
            DerbyRight(c,t.Cost==0?"免费练习":DerbyGain(gross-t.Cost),197,35,187,t.Cost==0?19:22,win?Gold:White,true);
            L(c,"最终名次",2,110,14,Ink,true);
            DerbyRight(c,DerbyTitle(r.Card),110,112,288,11.5,Sub);
            for(int i=0;i<6;i++){
                int lane=r.Order[i];bool mine=lane==t.A||lane==t.B;double y=136+31*i;
                Box(c,0,y,400,29,mine?DerbyArt.Wash[lane]:White,8,mine?DerbyArt.Silk[lane]:Faint);
                L(c,i==0?"冠军":"第 "+(i+1),9,y+5,12,i==0?"#A45814":Sub,true,42);
                DerbyNumber(c,lane,57,y+4,21);L(c,Derby.Horse[lane],89,y+4,13,Ink,true);
                if(mine)L(c,"我的选择",138,y+6,11.5,DerbyArt.Silk[lane],true,84);
                DerbyRight(c,DerbyStamp(r.Time[lane]),213,y+4,86,13,Ink,true);
                DerbyRight(c,i==0?"率先冲线":"+"+((r.Time[lane]-r.Time[winner])/100.0).ToString("0.00",CultureInfo.InvariantCulture)+" 秒",305,y+5,83,11.5,Sub);
            }
            L(c,t.Cost==0?"练习不扣币，也不发币":"扣除 "+F(t.Cost)+" 币  ·  返还 "+F(gross)+" 币",2,331,13,Ink,true,398);
            L(c,"已记录赛果，回放不重复结算。",2,354,11.5,Sub);
            B(c,0,383,99,48,"赛果记录",DerbyGuard(()=>DerbyGo(DerbyView.History)),Soft,Green,13,13);
            B(c,107,383,104,48,"回放比赛",DerbyGuard(()=>DerbyAnimate(true)),Mint,Ink,13,13);
            B(c,219,383,181,48,"再选一场",DerbyGuard(()=>{derbyCost=0;derbyLarge=false;derbyB=-1;if(derbyMode==2)derbyA=-1;DerbyGo(DerbyView.Entry);}),Green,White,13,14);
        }
        void DerbyHistory(Canvas c,DerbyBook book)
        {
            L(c,"赛果记录",1,0,17,Ink,true);
            DerbyRight(c,"本机最近 8 场  ·  点开可回放",102,5,295,12,Sub);
            if(book.Results.Count==0){
                A(c,new Artwork(168,130,110,85,d=>DerbyArt.Horse(d,0,4,0,.95,.26,1)),115,81);
                L(c,"还没有赛果",0,234,16,Ink,true,400,true);
                L(c,"完成一场免费练习，来这里看回放",0,266,13,Sub,false,400,true);
            }
            for(int i=0;i<book.Results.Count;i++){
                var race=book.Results[i];var t=race.Ticket;
                var tile=C(400,40);int winner=race.Order[0];
                bool won=t.Won(race.Order);
                L(tile,"第 "+race.Card.Number+" 场",12,10,12,Sub,true,81);
                DerbyNumber(tile,winner,97,9,22);
                L(tile,"冠军 · "+Derby.Horse[winner],126,10,12,Ink,true,88);
                L(tile,Derby.Modes[t.Mode],221,10,12,Sub);
                DerbyRight(tile,t.Cost==0?(won?"练习命中":"免费练习"):DerbyGain(race.Paid()-t.Cost),256,9,112,13,won?Green:Sub,true);
                I(tile,"right",373,13,14,Sub);
                Tile(c,0,32+43*i,tile,"查看第 "+race.Card.Number+" 场",DerbyGuard(()=>{derbyCurrent=race;DerbyGo(DerbyView.Results);}),White,12,Faint);
            }
            B(c,0,385,400,46,"回到赛场",DerbyGuard(()=>DerbyGo(DerbyView.Entry)),Ink,White,14,14);
        }
        void DerbyRules(Canvas c)
        {
            Box(c,0,0,400,72,Ink,16);
            L(c,"赛马怎么玩",15,9,18,White,true);
            L(c,"默认免费练习。常规 100 到 10 万，大额 20 万到 500 万。",15,40,12.5,Mint);
            string[] rows={"冠军   要选中第 1 名","前二   选的一匹马进入前 2 名","双马   选中前两匹马，顺序不限"};
            for(int i=0;i<3;i++){
                Box(c,0,81+i*34,400,31,White,10,Faint);
                DerbyNumber(c,i,10,86+i*34,21);L(c,rows[i],42,87+i*34,12.5,Ink,true);
            }
            L(c,"怎样看实力",1,194,14,Ink,true);
            Paragraph(c,"每匹马以 100 为基础。偏好场地相符加 8，否则减 8。先行利短程、后追利长程，按距离修正 −12 至 +12，均衡不变。五档状态从休整到火热，每档相差 8，平稳为 0。",1,219,394,12,Sub);
            L(c,"名次与返还",1,289,14,Ink,true);
            Paragraph(c,"按实力占比逐匹抽出名次，抽中过的马移出。返还倍数为 0.94 除以命中概率，向下取两位，含本金。命中率显示到 0.1%。计币局确认即结算，未中扣本场金额，不加收费用。",1,314,395,12,Sub);
            Box(c,0,389,400,44,Soft,12);
            L(c,"免费局与计币局使用相同规则，游戏币不能购买或兑现。",1,402,12,Green,true,398,true);
        }
    }
}
