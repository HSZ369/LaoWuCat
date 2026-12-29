using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LaoWuCat
{
    partial class Desk
    {
        RpsMatch rps;
        Outfit rpsLook,otherLook;
        string rpsName,otherName;
        bool rpsRecorded;
        int paintedRound;
        RpsHand paintedHand;
        RpsPhase paintedPhase;
        TextBlock rpsTimer;
        Border rpsProgress;
        bool RpsLive {get{return rps!=null&&rps.Phase!=RpsPhase.Closed&&rps.Phase!=RpsPhase.Finished;}}
#if TEST
        internal int RpsChooseMs,RpsRevealMs;
        internal RpsMatch CurrentRps {get{return rps;}}
#endif
        void ResetRpsView()
        {
            rpsTimer=null;rpsProgress=null;paintedRound=-1;
        }
        void StopRps()
        {
            var old=rps;rps=null;
            if(old!=null){old.Changed-=RpsChanged;old.Dispose();}
            rpsLook=otherLook=null;rpsName=otherName=null;
            ResetRpsView();
        }
        void LeaveRps()
        {
            StopRps();Navigate(5,3);RefreshPresence();
        }
        void ExitRps()
        {
            if(RpsLive&&!rps.Practice)
                Ask("结束猜拳？","双方将退出本局，未完成的比赛不会计入猜拳战绩。","结束猜拳",LeaveRps);
            else LeaveRps();
        }
        void RpsPractice()
        {
            if(host.Closed)return;
            if(RpsLive){host.Open(5,3);return;}
            if(GamesBlocked)return;
            if(CardSeated||ArcadeOpen){OpenCards();CardToast("请先离开当前游戏");return;}
            if(HasInvitation||ArenaLive||Updating||choosingUpdate){
                Toast(HasInvitation?"请先处理好友邀请":ArenaLive?"请先离开当前房间":"更新完成后再练习");return;
            }
            if(room!=null||rps!=null)CloseArena();
            BeginRps(null,true,null);
        }
        void BeginRps(LanLink link,bool hosting,LanPlayer peer)
        {
            HoldChat();PostponeDuringPlay();popups.HideRank();
            rpsLook=s.Copy();
            otherLook=new Outfit{Skin=peer==null?(s.Skin=="round"?"blue":"round"):peer.Skin};
            rpsName=String.IsNullOrEmpty(s.Nickname)?"我":s.Nickname;
            otherName=peer==null?"AI 陪练":peer.Name;
            rpsRecorded=false;
            var session=new RpsMatch(Dispatcher,link,hosting,s,peer);
            rps=session;
#if TEST
            if(RpsChooseMs>0&&RpsRevealMs>0)session.TestTimings(RpsChooseMs,RpsRevealMs);
#endif
            session.Changed+=RpsChanged;
            session.Start();
            if(rps!=session||host.Closed)return;
            host.Open(5,3);RefreshPresence();
        }
        void RpsChanged()
        {
            var d=rps;
            if(host.Closed||d==null)return;
            bool terminal=!RpsLive;
            if(terminal&&!rpsRecorded){
                rpsRecorded=true;
                if(d.Phase==RpsPhase.Finished&&!d.Practice){s.RecordRps(d.Outcome);host.Save();resultDelivery.Restart();}
                RefreshPresence();
                if(!ViewingArena||sub==1)popups.Message(d.Phase==RpsPhase.Closed?
                    "猜拳已断开，本局不计战绩。":"猜拳结束  ·  "+d.Mine+" 比 "+d.Theirs+"  ·  "+RpsResult(d.Outcome));
            }
            if(!ViewingArena||sub==1||rps!=d||modal&&!terminal)return;
            if(paintedRound!=d.Round||paintedPhase!=d.Phase||paintedHand!=d.MyHand)Build();
            else RpsTick();
        }
        static string RpsResult(int outcome){return outcome>0?"你赢了":outcome<0?"对方获胜":"平局";}
        static string HandName(RpsHand hand)
        {
            return hand==RpsHand.Rock?"石头":hand==RpsHand.Scissors?"剪刀":hand==RpsHand.Paper?"布":"待出拳";
        }
        static Artwork HandIcon(RpsHand hand,double size)
        {
            return new Artwork(size,size,100,100,d=>Art.HandSign(d,hand));
        }
        static readonly RpsHand[] choices={RpsHand.Rock,RpsHand.Scissors,RpsHand.Paper};
        void RpsBanner()
        {
            Box(body,0,95,W,98,null,17).Background=Art.Fade("#133C36","#247764",18);
            L(body,"石头  剪刀  布",17,106,18,White,true,221);
            L(body,"每轮 5 秒   ·   先拿 3 分获胜",18,136,12,"#C4F4DE",true,235);
            L(body,"联机战绩   "+Short(s.RpsWins)+" 胜   "+Short(s.RpsLosses)+" 负   "+Short(s.RpsDraws)+" 平",
                18,160,11.5,"#FFE8AA",false,243);
            for(int i=0;i<3;i++){
                int x=242+i*50,y=i==1?112:130;
                Box(body,x,y,50,50,i==1?"#DAFFDF":"#FFF2CA",25);
                A(body,HandIcon(choices[i],42),x+4,y+4);
            }
        }
        void RpsActions()
        {
            B(body,0,458,254,44,"和 AI 猜拳",RpsPractice,Ink,White,14,14);
            B(body,264,458,140,44,"猜拳规则",RpsRules,Mint,Ink,14,13);
        }
        void RpsRules()
        {
            var c=Dialog("猜拳规则",404);
            var order=new[]{"石头胜剪刀","剪刀胜布","布胜石头"};
            for(int i=0;i<3;i++){
                int x=20+120*i;
                Box(c,x,57,112,103,Item.Wash[i+1],15);
                A(c,HandIcon(choices[i],57),x+27,63);
                L(c,order[i],x,127,13,Ink,true,112,true);
            }
            Paragraph(c,"双方各有 5 秒。选定后不能更改，双方锁定后一起亮拳。来不及选就由 AI 代出，切到别的页面也会继续。",21,175,349,13,Ink);
            Paragraph(c,"赢一轮得 1 分，平局不加分。先到 3 分获胜，最多 15 轮，届时比较得分。战力不影响猜拳。只有完成的好友对局计入猜拳战绩。",21,245,349,13,Sub);
            B(c,20,342,352,42,"知道了",Dismiss);
        }
        void RpsTick()
        {
            if(rpsTimer==null||rps==null||rpsProgress==null)return;
            bool choose=rps.Phase==RpsPhase.Choosing;
            int seconds=Math.Max(0,rps.Seconds);
            rpsTimer.Text=choose&&rps.MyHand!=RpsHand.None?"已锁定":seconds+" 秒";
            string color=choose&&seconds<=2?Alert:Green;
            rpsTimer.Foreground=Art.B(color);
            rpsProgress.Background=Art.B(color);
            double fraction=Math.Min(1,rps.Remaining),length=choose?5000:15000;
#if TEST
            if(RpsChooseMs>0&&choose)length=RpsChooseMs;
#endif
            rpsProgress.BeginAnimation(FrameworkElement.WidthProperty,null);
            rpsProgress.Width=404*fraction;
            if(!s.Paused&&fraction>0&&rps.MyHand==RpsHand.None)
                rpsProgress.BeginAnimation(FrameworkElement.WidthProperty,new DoubleAnimation(0,TimeSpan.FromMilliseconds(length*fraction)));
        }
        static void RpsPop(FrameworkElement e,double dx,double dy,int ms)
        {
            var transform=new TranslateTransform();
            e.RenderTransform=transform;
            var ease=new CubicEase{EasingMode=EasingMode.EaseOut};
            var time=TimeSpan.FromMilliseconds(ms);
            transform.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(dx,0,time){EasingFunction=ease});
            transform.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(dy,0,time){EasingFunction=ease});
        }
        void RpsStage(RpsMatch d)
        {
            bool reveal=d.Phase==RpsPhase.Revealing,done=d.Phase==RpsPhase.Finished;
            bool seen=(reveal||done)&&d.History.Count>0;
            int outcome=done?d.Outcome:seen?d.History[d.History.Count-1].Outcome:0;
            var area=A(body,C(W,209),0,44);
            Box(area,0,0,W,209,null,20).Background=Art.Fade("#103A36","#236D59",15);
            A(area,new Artwork(W,209,W,209,dc=>{
                dc.PushClip(new RectangleGeometry(new Rect(0,0,W,209),20,20));
                Art.Dot(dc,79,119,94,94,"#0FFFFFFF","#15C7FFF0",1);
                Art.Dot(dc,325,119,94,94,"#0FFFFFFF","#15C7FFF0",1);
                Art.Shape(dc,"M0 165 Q96 135 202 163 T404 155 V209H0Z","#1442BB92");
                Art.Shape(dc,"M0 187 Q110 146 202 174 T404 181 V209H0Z","#22051D23");
                Art.Shape(dc,"M141 22 V62 M263 22 V62",null,"#47C4F4DE",1);
                dc.Pop();
            }),0,0);
            string left=rpsName=="我"?"我":rpsName+"（我）";
            L(area,left,7,15,left.Length>9?12:14,"#E1FFF4",true,130,true);
            L(area,otherName,267,15,otherName.Length>9?12:14,"#FFEABB",true,130,true);
            var score=Num(area,d.Mine+"  :  "+d.Theirs,145,14,27,White);
            score.Width=114;score.TextAlignment=TextAlignment.Center;
            L(area,"先得 3 分",146,54,11,"#BAEFD9",true,112,true);
            for(int side=0;side<2;side++){
                bool mine=side==0;
                int wins=mine?d.Mine:d.Theirs,mid=mine?73:331;
                string accent=mine?"#85FFCE":"#FFCE81";
                for(int k=0;k<3;k++)Box(area,mid-22+16*k,41,12,5,k<wins?accent:"#40FFFFFF",3);
                var look=mine?rpsLook:otherLook;
                bool won=outcome!=0&&(mine==(outcome>0));
                int pose=!seen?5:won?(mine?27:26):outcome==0?6:1;
                Box(area,mid-49,151,98,13,"#2C000E12",7);
                var cat=PetArt(area,mid-60,46,120,look,pose,s.Paused);
                if(mine&&pose==1)cat.Pose(look.Skin,pose,mine&&pose==1,look.Hat,look.Neck,look.Effect);
                if(reveal&&!s.Paused)RpsPop(cat,won?(mine?-8:8):0,won?14:-5,260);
                var hand=mine?d.MyHand:seen?d.TheirHand:RpsHand.None;
                bool auto=mine?d.MyAuto:d.TheirAuto;
                int cx=mine?140:264;
                var bubble=A(area,C(63,63),cx-31,87);
                Box(bubble,0,0,63,63,mine?"#E2FFF2":"#FFF1CC",32,accent);
                A(bubble,HandIcon(hand,51),6,5);
                if(!s.Paused&&(reveal||!seen&&mine&&hand!=RpsHand.None))RpsPop(bubble,mine?-20:20,5,226);
                string caption=hand==RpsHand.None?(d.Phase==RpsPhase.Connecting?"连接中":mine?"请选择":"等待亮拳"):
                    auto?(d.Practice&&!mine?"AI · ":"代出 · ")+HandName(hand):HandName(hand);
                L(area,caption,mid-63,174,14,mine?"#C8FFE3":"#FFECB9",true,126,true);
            }
            if(seen){
                var mark=A(area,new Artwork(89,89,100,100,dc=>Art.ClashMark(dc,outcome)),157.5,76);
                if(reveal&&!s.Paused)RpsPop(mark,0,9,260);
            }
            L(area,seen?(outcome==0?"平":outcome>0?"胜":"负"):"VS",178,103,19,
                seen&&outcome<0?"#FFD7AC":White,true,48,true);
        }
        void RpsTrace(RpsMatch d,double y)
        {
            L(body,"本局记录",1,y+2,12,Sub,true,66);
            if(d.History.Count==0){L(body,"出拳后，在这里看每轮结果",79,y+2,12,Sub);return;}
            double step=Math.Min(28,317.0/d.History.Count);
            for(int i=0;i<d.History.Count;i++){
                var pair=d.History[i];
                string tint=pair.Outcome>0?Mint:pair.Outcome<0?Peach:Faint;
                var at=Box(body,78+i*step,y,20,21,tint,7);
                L(body,pair.Outcome>0?"胜":pair.Outcome<0?"负":"平",78+i*step,y+2,11,
                    pair.Outcome>0?Green:pair.Outcome<0?Alert:Sub,true,20,true);
                at.ToolTip="第 "+(i+1)+" 轮    我方 "+HandName(pair.MyHand)+"    对方 "+HandName(pair.TheirHand);
                at.IsHitTestVisible=true;
            }
        }
        void RpsPage()
        {
            var d=rps;paintedRound=d.Round;paintedHand=d.MyHand;paintedPhase=d.Phase;
            bool canPick=d.Phase==RpsPhase.Choosing&&d.MyHand==RpsHand.None;
            bool reveal=d.Phase==RpsPhase.Revealing;
            bool finished=d.Phase==RpsPhase.Finished;
            IconButton(body,0,1,33,"back","离开猜拳",ExitRps,White);
            L(body,d.Practice?"AI 猜拳":"好友猜拳",43,3,19,Ink,true,127);
            if(d.Round>0)Chip(body,163,7,82,"第 "+d.Round+" 轮",Mint,Green);
            B(body,302,2,102,31,RpsLive?"结束猜拳":"返回大厅",ExitRps,White,Ink,11,12);
            RpsStage(d);
            if(!RpsLive){
                L(body,finished?RpsResult(d.Outcome):"连接已结束",0,266,21,finished&&d.Outcome>0?Green:Ink,true,W,true);
                L(body,!finished&&d.Notice.Length>0?d.Notice:!finished?"本局未完成，不计战绩。":
                    d.Practice?"练习不计入联机战绩":"本局已计入猜拳战绩",0,303,13,Sub,false,W,true);
                RpsTrace(d,347);
                B(body,0,397,W,43,"查看出拳记录",RpsReview,White,Green,13,13).IsEnabled=d.History.Count>0;
                if(d.Practice)B(body,0,451,W,49,"再练一局",RpsPractice);
                else B(body,0,451,W,49,"回去邀请好友",LeaveRps);
                return;
            }
            if(reveal&&d.History.Count>0){
                var last=d.History[d.History.Count-1];
                string detail=last.Outcome==0?"双方都出了"+HandName(last.MyHand):
                    HandName(last.Outcome>0?last.MyHand:last.TheirHand)+" 胜 "+HandName(last.Outcome>0?last.TheirHand:last.MyHand);
                L(body,detail,0,267,17,Ink,true,228);
                Chip(body,283,269,121,last.Outcome==0?"平局 · 不加分":last.Outcome>0?"我方 +1 分":"对方 +1 分",
                    last.Outcome>0?Mint:last.Outcome<0?Peach:Faint,last.Outcome<0?Alert:Green);
                Bar(body,0,304,W,6,1,last.Outcome<0?Orange:Green);
            }else{
                bool joining=d.Phase==RpsPhase.Connecting;
                L(body,joining?"正在连接好友…":canPick?"这轮出什么？":"等待好友亮拳…",0,267,17,Ink,true,270);
                rpsTimer=L(body,"",280,268,15,Green,true,122);rpsTimer.TextAlignment=TextAlignment.Right;
                rpsProgress=Bar(body,0,304,W,6,1);RpsTick();
            }
            int round=d.Round;
            for(int i=0;i<choices.Length;i++){
                RpsHand hand=choices[i];bool picked=d.MyHand==hand;
                var card=C(128,105);string title=HandName(hand);
                A(card,HandIcon(hand,63),32,7);
                L(card,title,0,73,15,Ink,true,128,true);
                var play=Tile(body,138*i,327,card,title,delegate{
                    if(rps==d&&d.Round==round&&d.Phase==RpsPhase.Choosing&&d.MyHand==RpsHand.None)d.Pick(hand);
                },picked?Mint:White,16,picked?Green:"#DAE9DF");
                if(!canPick){play.IsHitTestVisible=false;play.IsTabStop=false;play.Focusable=false;play.Opacity=picked?1:.58;}
            }
            RpsTrace(d,448);
            L(body,"未选时 AI 代出   ·   平局不加分   ·   最多 15 轮",0,484,12,Sub,false,W,true);
        }
        void RpsReview()
        {
            var c=Dialog("出拳记录",521);
            string[] labels={"轮次","我的出拳","对方出拳","胜负"};
            for(int i=0;i<4;i++)L(c,labels[i],i==0?13:i==1?65:i==2?191:311,58,12,Sub,true,i==0?51:i==3?62:114,true);
            var list=Scroll(c,85,353,rps.History.Count*55,false,384);
            for(int i=0;i<rps.History.Count;i++){
                int y=i*55;var turn=rps.History[i];
                Box(list,12,y,350,49,White,12);
                L(list,(i+1).ToString(),13,y+15,13,Ink,true,46,true);
                for(int j=0;j<2;j++){
                    int x=58+123*j;var hand=j==0?turn.MyHand:turn.TheirHand;
                    bool automatic=j==0?turn.MyAuto:turn.TheirAuto;
                    A(list,HandIcon(hand,33),x,y+8);
                    L(list,(automatic?"AI · ":"")+HandName(hand),x+37,y+15,12,Ink,true,73);
                }
                Chip(list,302,y+14,51,turn.Outcome>0?"胜":turn.Outcome<0?"负":"平",
                    turn.Outcome>0?Mint:turn.Outcome<0?Peach:Faint,turn.Outcome<0?Alert:Green);
            }
            B(c,20,457,352,43,"返回",Dismiss);
        }
    }
}
