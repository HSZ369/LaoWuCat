using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LaoWuCat
{
    partial class Desk
    {
        const double MahjongWidth=944,MahjongHeight=694;
        const string Jade="#104B43",JadeLight="#276F5E",Ice="#D2F9E7",Sand="#FFDA86",Amber="#8B4916";
        double MahjongZoom=1;
        int mjIndex=-1,mjSeat=-1,mjReplay=-1,mjLastStep=-1;
        bool mjResume,mjTable,mjPlaying,mjAnimate,mjNames=true;
        string mjFamily="";
        DateTime mjNextStep;
        CardView MjView
        {
            get{
                if(mjReplay>=0&&table.Review!=null&&mjReplay<table.Review.Count)return table.Review[mjReplay];
                return table.View;
            }
        }
        bool MjReplay{get{return mjReplay>=0&&table.Review!=null;}}
        bool MjActive{get{return table.Playing&&!table.Paused&&!table.Pending&&!table.AutoTiles&&table.View.Turn==table.Me;}}
        bool MjResult{get{return table.View.Over&&!mjTable&&!MjReplay;}}
        void MahjongClear()
        {
            mjIndex=mjSeat=mjReplay=mjLastStep=-1;
            mjResume=mjTable=mjPlaying=mjAnimate=false;mjFamily="";
        }
        void MahjongChanged()
        {
            if(table.View==null){
                MahjongClear();
                if(cardSheet.StartsWith("mj",StringComparison.Ordinal))cardSheet="";
                return;
            }
            if(table.TileStep==mjLastStep&&table.View.Over==!wasPlayingCards)return;
            bool newGame=!wasPlayingCards&&table.Playing;
            if(table.Playing&&(newGame||table.TileStep!=mjLastStep)||table.View.Over&&wasPlayingCards){
                mjIndex=mjReplay=-1;mjPlaying=mjTable=false;mjAnimate=table.Playing&&!table.FastBots;
                if(table.Playing&&table.View.Turn==table.Me&&!table.AutoTiles){
                    if(cardSheet=="mj-log"||cardSheet=="mj-seat"||cardSheet=="rules"||cardSheet=="wallet")cardSheet="";
                    talkMode="";
                }
                if(cardSheet=="mj-pick"||cardSheet=="mj-waits"||cardSheet=="mj-break"||cardSheet=="mj-skip"||
                   (newGame||table.View.Over)&&cardSheet!="leave")cardSheet="";
            }
            if(!table.Playing)mjResume=false;
            mjLastStep=table.TileStep;
        }
        void MahjongSheetChange(string next)
        {
            if(next!="")mjPlaying=false;
            bool automatic=next!=""&&next!="mj-pick"&&next!="mj-break"&&next!="mj-waits";
            if(automatic&&table.Playing&&table.Humans==1&&!table.Paused){
                mjResume=true;table.PauseTiles(true);
            }else if(!automatic&&(mjResume||table.Paused&&next=="")){
                mjResume=false;table.PauseTiles(false);
            }
        }
        void MahjongTick(DateTime now)
        {
            if(!mjPlaying||!MjReplay||now<mjNextStep)return;
            mjNextStep=now.AddMilliseconds(1040);
            if(mjReplay<table.Review.Count-1)mjReplay++;
            if(mjReplay==table.Review.Count-1)mjPlaying=false;
            CardBuild();
        }
        bool MahjongKey(KeyEventArgs e)
        {
            if(e.Key==Key.Escape&&cardSheet==""){
                if(MjReplay||mjTable){MahjongReturnResult();e.Handled=true;return true;}
                if(mjIndex>=0){mjIndex=-1;CardBuild();e.Handled=true;return true;}
            }
            if(e.Key==Key.Escape&&cardSheet=="mj-break"){ResumeMahjong();e.Handled=true;return true;}
            if(cardSheet!=""||e.IsRepeat)return false;
            if(e.Key==Key.F2&&!table.View.Over){CardShow("mj-log");e.Handled=true;return true;}
            if(MjReplay&&(e.Key==Key.Left||e.Key==Key.Right)){
                MahjongReplayStep(mjReplay+(e.Key==Key.Left?-1:1));e.Handled=true;return true;
            }
            if(!MjActive)return false;
            var v=table.View;
            var option=v.Actions.FirstOrDefault(a=>a.Id=="discard");
            if(option==null)return false;
            if((e.Key==Key.Enter||e.Key==Key.Return)&&mjIndex>=0&&!(Keyboard.FocusedElement is Button)){
                MahjongDiscard();e.Handled=true;return true;
            }
            if(e.Key==Key.Left||e.Key==Key.Right){
                var hand=v.Seats[table.Me].Cards;
                int step=e.Key==Key.Left?-1:1;
                int pos=mjIndex<0?(step<0?0:-1):mjIndex;
                for(int n=0;n<hand.Length;n++){
                    pos=(pos+step+hand.Length)%hand.Length;
                    if(MahjongAllowed(option,hand,pos)){mjIndex=pos;CardBuild();break;}
                }
                e.Handled=true;return true;
            }
            return false;
        }
        string MahjongTimer()
        {
            var v=MjView;
            if(MjReplay)return "回放 · 第 "+mjReplay+" 步";
            if(v.Over)return "本局结束";
            return table.Paused?"对局暂停":table.AutoTiles&&v.Turn==table.Me?"AI 托管中":CardCountdown();
        }
        void MahjongResize(double factor)
        {
            double fit=Math.Min(SystemParameters.WorkArea.Width/cardStage.Width,SystemParameters.WorkArea.Height/cardStage.Height);
            MahjongZoom=Math.Min(Math.Max(.6,Math.Min(1.55,fit)),Math.Max(.60,factor));
            CardPlace(true);CardBuild();
        }
        void MahjongRender()
        {
            double w=MahjongWidth,h=MahjongHeight;
            Box(cardFrame,10,10,w,h,Paper,23,"#CDDCD2").Effect=Shadow(15,2,.20);
            var shell=A(cardFrame,C(w,h),10,10);
            MahjongToolbar(shell);
            cardPage=A(shell,C(w,h-51),0,51);
            if(MjResult)MahjongResult(cardPage);
            else MahjongGameSurface(cardPage);
            mjAnimate=false;
            if(cardSheet!=""){
                cardPage.IsEnabled=false;
                KeyboardNavigation.SetTabNavigation(cardPage,KeyboardNavigationMode.None);
                MahjongOverlay(shell);
            }
        }
        void MahjongToolbar(Canvas c)
        {
            var t=table;
            var drag=Box(c,48,3,295,44,null,6);drag.Background=Brushes.Transparent;drag.Cursor=Cursors.SizeAll;
            drag.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){
                if(e.ClickCount==2){MahjongResize(1);return;}
                if(e.LeftButton==MouseButtonState.Pressed)try{cardWindow.DragMove();}catch(InvalidOperationException){}
            };
            IconButton(c,12,9,34,"back","返回",delegate{cardBackHome=true;CardBack();},null,Ink,19);
            L(c,CardRules.Names[t.Kind],51,12,19,Ink,true);
            string stakes=t.Unit==0?"友谊局":"底注 "+F(t.Unit);
            Chip(c,143,16,98,stakes,t.Unit==0?Mint:"#FFEABD",t.Unit==0?Green:Amber);
            var bank=C(129,30);CardCoin(bank,5,5,20);
            cardLine=L(bank,Short(VisibleCoins)+" 币",30,6,12,Amber,true,95);
            Tile(c,252,11,bank,"我的游戏币",()=>CardShow("wallet"),"#FFF0D2",15);
            if(t.Playing){
                var auto=B(c,397,10,84,32,t.AutoTiles?"取消托管":"托管",t.ToggleTilesAI,t.AutoTiles?Sand:Soft,t.AutoTiles?Amber:Jade,10,13);
                auto.ToolTip="托管只到本局结束，随时可收回。";
                if(t.Humans==1){
                    B(c,489,10,74,32,t.FastBots?"恢复原速":"加快节奏",delegate{t.FastBots=!t.FastBots;CardBuild();},t.FastBots?Mint:Soft,Jade,10,12.5).ToolTip="调整 AI 行动速度";
                    IconButton(c,569,9,34,"pause","暂停",delegate{t.PauseTiles(true);CardShow("mj-break");},Soft,Ink,16);
                }else{
                    Chip(c,490,16,104,"真人 "+t.Humans+"  ·  AI "+(4-t.Humans),Soft,Jade);
                }
            }else{
                L(c,MjReplay?"按左右键逐步回看":t.Humans==1?"四人桌 · AI 陪练":"四人桌 · 好友对局",397,16,13,Green,true,198,true);
            }
            B(c,610,10,64,32,"牌名",()=>{mjNames=!mjNames;CardBuild();},mjNames?Mint:Soft,Green,10,12.5).ToolTip="显示或隐藏手牌下方的中文牌名";
            IconButton(c,681,9,34,"info","玩法说明",()=>CardShow(cardSheet=="rules"?"":"rules"),null,Ink,19);
            var fit=SystemParameters.WorkArea;
            double scale=((ScaleTransform)cardStage.LayoutTransform).ScaleX;
            IconButton(c,721,10,32,"min","缩小牌桌",()=>MahjongResize(scale-.1),Soft,Green,16).IsEnabled=scale>.605;
            B(c,754,10,54,32,Math.Round(scale*100)+"%",()=>MahjongResize(1),null,Ink,9,12.5).ToolTip="还原大小";
            IconButton(c,808,10,32,"plus","放大牌桌",()=>MahjongResize(scale+.1),Soft,Green,16).IsEnabled=scale<1.545&&fit.Width>cardStage.Width*(scale+.006)&&fit.Height>cardStage.Height*(scale+.006);
            Box(c,852,15,1,22,"#D8E3DD",0);
            IconButton(c,858,9,34,"min","最小化",()=>cardWindow.WindowState=WindowState.Minimized,null,Ink,17);
            IconButton(c,897,9,34,"close","关闭棋牌小窗",HideCards,null,Ink,17);
        }
        void ResumeMahjong()
        {
            cardSheet="";mjResume=false;if(table.Paused)table.PauseTiles(false);else CardBuild();
        }
        void MahjongGameSurface(Canvas c)
        {
            var field=Box(c,13,1,918,434,Jade,20,"#0B443C");
            field.Background=Art.Fade("#0D423C","#176653",32);
            A(c,new Artwork(918,434,918,434,d=>{
                d.PushClip(new RectangleGeometry(new Rect(0,0,918,434),20,20));
                Art.Dot(d,459,217,343,343,null,"#13D7FFEA",1);
                Art.Dot(d,459,217,328,328,null,"#12F9D996",1.2);
                Art.Dot(d,459,217,237,237,null,"#12F9D996",1);
                Art.Box(d,4,4,910,426,17,null,"#55C7E5B9",1);d.Pop();
            }){IsHitTestVisible=false},13,1);
            MahjongSide(c,(table.Me+3)%4,24,11);
            MahjongSide(c,(table.Me+1)%4,685,11);
            MahjongAcross(c,(table.Me+2)%4,268,11);
            MahjongAcross(c,table.Me,268,258);
            MahjongStatus(c);
            MahjongRack(c);
            if(MjReplay)MahjongReviewBar(c);
            else if(mjTable){
                B(c,25,583,182,43,"返回结算",MahjongReturnResult,Ink,White,12,14);
                L(c,"已摊牌  ·  点任意一家放大查看完整牌面",226,594,14,Green,true,487,true);
                B(c,731,583,188,43,"逐步回放",()=>MahjongReplayStep(0),Mint,Ink,12,14);
            }else MahjongActions(c);
        }
    }
}
