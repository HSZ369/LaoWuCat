using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Automation;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LaoWuCat
{
    partial class Desk
    {
        bool cardSweep,cardSelecting;
        string priorCardFrame="";
        void Arrive(UIElement element,double x,double y,int ms)
        {
            var transform=new TranslateTransform();
            element.RenderTransform=transform;
            var dx=new DoubleAnimation(x,0,TimeSpan.FromMilliseconds(ms)){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut},FillBehavior=FillBehavior.Stop};
            var dy=new DoubleAnimation(y,0,TimeSpan.FromMilliseconds(ms)){EasingFunction=dx.EasingFunction,FillBehavior=FillBehavior.Stop};
            transform.BeginAnimation(TranslateTransform.XProperty,dx);
            transform.BeginAnimation(TranslateTransform.YProperty,dy);
        }
        readonly Dictionary<int,Action> cardFaces=new Dictionary<int,Action>();
        string CardCountdown()
        {
            var t=table;var v=t.View;
            if(v.Over)return "本局结束";
            if(t.Pending)return "同步中…";
            bool mine=v.Turn==t.Me;
            return (mine?"轮到我":(v.Turn+1)+" 号行动")+(t.People[v.Turn].AI?" · AI":" · "+t.Seconds+" 秒");
        }
        static string StakeSuffix(int unit){return unit==0?" 分":" 币";}
        static string CardResult(CardSeatView me,int unit)
        {
            long net=me.Delta-CardRules.Fee(unit);
            return net==0?"收支持平":CardRules.Signed(net)+StakeSuffix(unit);
        }
        static void CardStrip(Canvas c,int[] ids,double center,double top,double width,double max)
        {
            if(ids==null||ids.Length==0)return;
            double w=Math.Min(max,width/(1+.48*(ids.Length-1)));
            double gap=ids.Length==1?0:Math.Min(w+4,(width-w)/(ids.Length-1));
            double left=center-(w+gap*(ids.Length-1))/2;
            for(int i=0;i<ids.Length;i++)PlayingCard(c,ids[i],left+i*gap,top,w);
        }
        string CardNumbers(CardSeatView player)
        {
            switch(cardChoice){
            case 0:return player.Role+"  "+player.Count+" 张";
            case 1:return "已下 "+F(player.Bet);
            case 2:return (player.Role!=""?player.Role+" ":"")+"余 "+F(player.Stack);
            default:return player.Role+"  注 "+F(player.Bet);
            }
        }
        int cardPeer=-1;
        static string SeatMark(CardView v,int me,int i,int kind)
        {
            if(i==me)return "我";
            var a=v.Seats[i];
            if(kind==1)return "牌友";
            if(kind==0){
                if(a.Role=="农民"&&v.Seats[me].Role=="农民")return "队友";
                if(a.Role=="地主")return "地主";
                if(a.Role=="农民")return "农民";
                if(a.Role=="")return "玩家";
            }
            if(kind==3&&a.Role=="庄家")return "庄家";
            return "对手";
        }
        static string HiddenHand(CardSeatView seat,bool over)
        {
            if(seat.Folded)return "已弃牌";
            if(seat.Count==0)return over?"已出完":"等待发牌";
            return over?"未摊牌":"未亮牌";
        }
        static void ReadableCards(Canvas c,int[] ids,double center,double y,double width,double max,int columns,double gap,LandInfo land=null,CardLandlord.Declared form=null)
        {
            if(ids.Length==0)return;
            int rows=(ids.Length+columns-1)/columns;
            int per=(ids.Length+rows-1)/rows;
            double w=Math.Min(max,(width-(per-1)*gap)/per);
            for(int row=0;row<rows;row++){
                int count=Math.Min(per,ids.Length-row*per);
                double x=center-(count*(w+gap)-gap)*.5;
                for(int j=0;j<count;j++)PlayingCard(c,ids[row*per+j],x+j*(w+gap),y+row*(w*1.375+3),w,false,0,land,form);
            }
        }
        void CardOpponent(Canvas c,int i,double x,double w)
        {
            var t=table;var v=t.View;var p=t.People[i];var seat=v.Seats[i];
            bool turn=!v.Over&&i==v.Turn,folded=seat.Folded;
            string role=SeatMark(v,t.Me,i,t.Kind),who=(i+1)+" 号 · "+p.Name;
            string bg=turn?"#FFF0C7":folded?"#F0F1EE":"#E6F2EC";
            string edge=turn?"#E9A53C":folded?"#DFE5DE":"#CDE5D8";
            string ink=turn?"#874113":folded?"#63756C":Ink;
            if(t.Kind==2&&t.Size>4){
                TexasOpponent(c,i,x,w,turn,folded,bg,edge,ink);return;
            }
            var tile=C(w,94);
            var button=Tile(c,x,36,tile,"查看 "+(i+1)+" 号手牌",()=>{cardPeer=i;CardShow("peer");},bg,14,edge);
            button.ToolTip=who+"  ·  "+CardNumbers(seat).Trim()+"  ·  点开查看";
            Box(tile,6,4,24,24,White,12);
            PetArt(tile,5,3,26,new Outfit{Skin=p.Skin},5,true).IsHitTestVisible=false;
            L(tile,who,34,8,11.7,ink,true,w-(p.AI?62:40));
            if(p.AI){
                Box(tile,w-26,7,21,16,turn?"#FBD792":"#D2E6DC",5);
                L(tile,"AI",w-26,8,10.4,ink,true,21,true);
            }
            int[] visible=seat.Cards;
            bool clear=visible.Length>0&&!folded;
            if(clear&&visible.Length<=5){
                ReadableCards(tile,visible,w/2,31,w-10,27,5,1);
            }else if(folded||seat.Count==0){
                L(tile,HiddenHand(seat,v.Over),3,40,13,ink,true,w-6,true);
            }else{
                double at=w/2-51;
                int n=Math.Min(3,seat.Count);
                for(int j=0;j<n;j++)PlayingCard(tile,clear?visible[j]:-1,at+(3-n)*5+j*10,32,25);
                L(tile,(t.Kind==0?"余 ":"")+seat.Count+" 张",w/2-4,39,13,ink,true,58,true);
            }
            string info=turn?"行动中":folded?"不再跟注":seat.Label;
            if(v.Over)info=CardResult(seat,t.Unit);
            else if(!turn&&!folded){
                if(info==""||info=="等待"||info=="待亮牌")info=t.Kind==0?"等待":seat.Bet>0?"注 "+F(seat.Bet):"等待";
                if(t.Kind==2&&seat.Bet>0)info="注 "+F(seat.Bet);
            }
            string line=role+" · "+info;
            if(v.Over&&clear&&visible.Length>5)line="看牌 › "+info;
            if(!v.Over&&t.Kind==2&&!turn&&seat.Role!=""&&!folded)line=seat.Role+" · "+info;
            if(!v.Over&&folded)line="退出本轮";
            L(tile,line,2,71,line.Length>11?10.6:11.8,v.Over&&seat.Delta<t.Fee?Alert:ink,true,w-4,true);
        }
        void CardPeerDetails(Canvas c)
        {
            var t=table;var v=t.View;int i=cardPeer;
            if(v==null||i<0||i>=v.Seats.Length||i==t.Me)return;
            var a=v.Seats[i];var p=t.People[i];bool open=a.Cards.Length!=0&&!a.Folded;
            Box(c,16,55,336,67,"#E4F2E9",14);
            PetArt(c,27,60,55,new Outfit{Skin=p.Skin},5,true).IsHitTestVisible=false;
            L(c,(i+1)+" 号 · "+SeatName(p),91,64,15,Ink,true,250);
            L(c,CardNumbers(a).Trim()+"   "+(v.Over?CardResult(a,t.Unit):a.Label),91,92,12,Green,true,250);
            Box(c,16,132,336,186,Felt,15);
            L(c,(open?"公开手牌":HiddenHand(a,v.Over))+"  ·  "+a.Count+" 张",24,144,14,White,true,320,true);
            if(open){
                int columns=a.Cards.Length<=5?5:(a.Cards.Length+1)/2;
                double max=a.Cards.Length<=5?62:46;
                double y=a.Cards.Length<=5?197:176;
                ReadableCards(c,a.Cards,184,y,314,max,columns,2,v.Land);
            }else if(a.Count>0&&!a.Folded){
                int n=Math.Min(5,a.Count);
                CardStrip(c,Enumerable.Repeat(-1,n).ToArray(),184,186,284,62);
            }else L(c,a.Folded?"弃牌不展示底牌":a.Count==0&&v.Over?"这位玩家已出完手牌":"还没有发牌",21,217,15,Sea,true,326,true);
            string reason=open?"这里展示对方已经公开的牌":a.Folded?"本局这位玩家已弃牌":a.Count==0?(v.Over?"本局已结束":"等待本局发牌"):v.Over?"本局无需摊牌，底牌不公开":"牌背只表示持牌，张数以上方数字为准";
            L(c,reason,10,335,12.3,Sub,true,348,true);
            B(c,16,374,336,41,"返回牌桌",()=>CardShow(""));
        }
        void CardCenter(Canvas c)
        {
            var t=table;var v=t.View;int k=t.Kind;
            var declared=CardLandlord.LeadOf(v);
            var other=Enumerable.Range(1,t.Size-1).Select(i=>(i+t.Me)%t.Size).ToArray();
            if(k==0){
                CardOpponent(c,other[0],0,143);CardOpponent(c,other[1],257,143);
                Box(c,149,36,102,94,"#FFF4DD",14,"#F0DEC0");
                L(c,"地主底牌",149,44,12,"#81481C",true,102,true);
                ReadableCards(c,v.Board.Length==0?new[]{-1,-1,-1}:v.Board,200,65,94,29,3,2,v.Land);
                string marks=v.Land!=null&&v.Land.Mode>0?CardLandlord.WildLabel(v.Land.Mode,v.Land.Sky,v.Land.Earth):v.Board.Length==0?"待揭晓":"已公开";
                L(c,marks,149,108,11.4,"#81481C",true,102,true);
            }else{
                double step=406.0/other.Length;
                for(int i=0;i<other.Length;i++)CardOpponent(c,other[i],i*step,step-6);
            }
            CardFelt(c,136,96);
            string title="",subtitle="",empty="",caption=v.Note;
            int[] board=new int[0];int owner=v.LastSeat;
            if(k==0){
                if(v.Trick.Length>0){
                    title=owner==t.Me?"我出的牌":(owner+1)+" 号出牌";
                    subtitle=declared==null?CardLandlord.Combination(v.Trick):CardLandlord.Describe(declared.Form);
                    board=declared==null?v.Trick:v.Trick.OrderByDescending(x=>declared.Faces[x]).ToArray();
                    if(declared!=null&&declared.Mapping!=""&&v.Turn==(owner+1)%3)
                        caption=declared.Mapping+" · "+(declared.Form.Bomb?"炸弹 · "+v.Land.Multiplier+" 倍":"下方为原牌，上方为变牌");
                }else{
                    title=v.Board.Length==0?"叫分区":"本轮首出";
                    subtitle=v.Board.Length==0?"最高 3 分":"自由出牌";
                    empty=v.Board.Length==0?"最高分获得三张底牌":v.Turn==t.Me?"轮到我，任选有效牌型":"等 "+(v.Turn+1)+" 号先出牌";
                }
            }else if(k==1){
                title="电脑庄家";
                if(v.Board.Length==0){subtitle="庄家手牌";empty="先下注，再发牌";}
                else{
                    board=v.Over?v.Board:v.Board.Concat(new[]{-1}).ToArray();
                    subtitle=v.Over?CardBlackjack.Points(board)+" 点":"1 张暗牌";
                }
            }else if(k==2){
                title="公共牌";subtitle="已开 "+v.Board.Length+" / 5";
                board=v.Board;
            }else{
                if(v.Trick.Length>0){
                    int idx=Array.FindIndex(v.Seats,a=>a.Cards.SequenceEqual(v.Trick));
                    if(idx>=0)owner=idx;
                    title=owner==t.Me?"我亮的牌":(owner+1)+" 号亮牌";
                    subtitle=owner>=0&&owner<v.Seats.Length?v.Seats[owner].Label:"已公开";
                    board=v.Trick;
                }else{
                    bool grab=v.Stage=="抢庄",bet=v.Stage=="下注";
                    title=grab?"抢庄区":bet?"下注区":"亮牌区";
                    subtitle=grab?"抽签定庄":bet?"闲家下注":"每人 5 张";
                    empty=grab?"选择是否坐庄":bet?"选择下注倍数":"等待首位玩家亮牌";
                }
            }
            if(v.Over&&k!=2)CardRuling(t,ref board,ref title,ref subtitle,ref caption);
            L(c,title,2,157,14,White,true,96,true);
            L(c,subtitle,1,181,subtitle.Length>7?10.4:12,Gold,true,97,true);
            Box(c,98,152,1,46,"#55DDECE3",0);
            int before=c.Children.Count;
            if(k==2){
                for(int j=0;j<5;j++){
                    double x=112+56*j;
                    if(j<board.Length)PlayingCard(c,board[j],x,143,46);
                    else{
                        Box(c,x,143,46,62,"#40113430",7,"#819DD4BC");
                        L(c,j<3?"翻牌":j==3?"转牌":"河牌",x,165,11,"#C2E4D6",true,46,true);
                    }
                }
            }else if(board.Length==0)L(c,empty,103,164,15,White,true,286,true);
            else{
                int rows=board.Length>10?2:1;
                int per=(board.Length+rows-1)/rows;
                double w=Math.Min(rows==2?22:46,(282-(per-1)*2.0)/per);
                ReadableCards(c,board,248,174-(rows*w*1.375+(rows-1)*3)/2,282,w,10,2,v.Land,declared);
            }
            var hint=L(c,caption,8,209,11.8,White,true,384,true);
            string key=k+"/"+v.Stage+"/"+owner+"/"+String.Join(",",v.Board)+"/"+String.Join(",",v.Trick);
            if(priorCardFrame!=key&&SystemParameters.ClientAreaAnimation&&cardWindow.ShowActivated){
                for(int i=before;i<c.Children.Count-1;i++){
                    var tile=c.Children[i] as Artwork;
                    if(tile!=null)Arrive(tile,(i-before)*1.8-6,owner==t.Me?10:-9,150+Math.Min(5,i-before)*17);
                }
                Arrive(hint,0,5,160);
            }
            priorCardFrame=key;
        }
        void CardHand(Canvas c,int[] ids,double center,double y,double width,double max,bool interactive,bool accent)
        {
            if(ids.Length==0)return;
            double w=Math.Min(max,(width-2*(ids.Length-1))/ids.Length);
            double lift=w<44?6:8;
            double gap=ids.Length==1?0:Math.Min(w+5,(width-w)/(ids.Length-1));
            double left=center-(w+(ids.Length-1)*gap)/2;
            if(accent)Box(c,center-width/2-3,y-4,width+6,w*1.375+9,"#CCF3DE",10,"#55B18D");
            for(int j=0;j<ids.Length;j++){
                int id=ids[j];double x=left+j*gap;
                var land=table.View.Land;
                if(!interactive){PlayingCard(c,id,x,y,w,false,0,land);continue;}
                var tile=A(c,C(w,w*1.375+lift),x,y-lift);tile.Background=Brushes.Transparent;tile.Cursor=Cursors.Hand;
                tile.ToolTip=CardName(id);ToolTipService.SetInitialShowDelay(tile,750);AutomationProperties.SetName(tile,CardName(id));
                string tag=CardLandlord.Badge(id,land);
                if(tag!="")tile.ToolTip=CardName(id)+" · "+(tag=="癞"?"癞子":tag+"癞子");
                var normal=PlayingCard(tile,id,0,lift,w,false,0,land);var active=PlayingCard(tile,id,0,0,w,true,0,land);
                Action update=delegate{
                    bool on=cardSelected.Contains(id);
                    normal.Visibility=on?Visibility.Hidden:Visibility.Visible;
                    active.Visibility=on?Visibility.Visible:Visibility.Hidden;
                };
                cardFaces[id]=update;update();
                Action pick=delegate{
                    if(cardSelecting){
                        if(cardChoice!=3||cardSelected.Count<3)cardSelected.Add(id);
                    }else cardSelected.Remove(id);
                    update();CardSelection();
                };
                tile.MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e){
                    cardSweep=true;cardSelecting=!cardSelected.Contains(id);pick();e.Handled=true;
                };
                tile.MouseEnter+=delegate{
                    if(cardSweep&&Mouse.LeftButton==MouseButtonState.Pressed)pick();
                    else cardSweep=false;
                };
            }
        }
        void CardSelection()
        {
            if(cardHelp==null||!CardsPlaying)return;
            var t=table;var v=t.View;int[] ids=cardSelected.ToArray();int n=ids.Length;
            bool mine=t.Me==v.Turn;
            string note=v.Detail;
            if(v.Land!=null){
                note=LandSelection(v,ids,mine);
            }else if(t.Kind==0&&v.Board.Length==0){
                note="叫分越高，底注倍数越高，最高 3 分";
            }else if(t.Kind==0&&v.Board.Length>0){
                string label=CardLandlord.Combination(ids);
                note=n==0?(mine?"点击或划过手牌，选择后点出牌":"等待时也可以先选好要出的牌"):
                    "已选 "+n+" 张  ·  "+(label.Length==0?"还不是有效牌型":label+(v.Trick.Length!=0&&mine&&!CardLandlord.CanBeat(ids,v.Trick)?"，压不过上一手":""));
            }else if(t.Kind==3&&v.Stage=="亮牌"){
                int points=ids.Sum(x=>CardBull.CountPoint(x));
                note=n==0?"选三张凑整十，也可以直接亮牌":"已选 "+n+" 张 · 共 "+points+" 点"+(n==3?(points%10==0?" · 有牛":" · 请重选"):"");
            }
            cardHelp.Text=note;
        }
        void MarkCards(IEnumerable<int> ids)
        {
            cardSelected.Clear();foreach(int i in ids)cardSelected.Add(i);
            foreach(var f in cardFaces.Values)f();CardSelection();
        }
        void CardMyHand(Canvas c)
        {
            var t=table;var v=t.View;var me=v.Seats[t.Me];int[] cards=me.Cards;
            cardSelected.RemoveWhere(id=>!cards.Contains(id));
            bool mine=!v.Over&&v.Turn==t.Me&&!t.Pending;
            Box(c,0,238,400,154,mine?"#FFF5DB":"#EAF3ED",15,mine?"#E9B558":"#CFE5D9");
            Box(c,7,243,74,21,mine?"#995216":Ink,8);
            L(c,"我的手牌",7,245,12,White,true,74,true);
            string label=(t.Me+1)+" 号"+(me.Role==""?"":" · "+me.Role);
            if(t.Kind==0)label+=" "+me.Count+" 张";
            if(t.Kind==2)label+=" 余 "+F(me.Stack);
            L(c,label,87,245,11.8,Ink,true,134);
            string right=t.Kind==2?"下注 "+F(me.Bet):t.Kind==0?v.Detail:me.Label;
            if(t.Kind==2&&v.Board.Length>=3&&cards.Length==2)
                right=CardTexas.HandName(CardTexas.Evaluate(cards.Concat(v.Board).ToArray()))+" · "+right;
            if(t.Kind==1&&v.Extra.Length>0&&!v.Over)right=v.Second?"当前为右手":t.Me==v.Turn?"当前为左手":me.Label;
            if(t.Kind==3&&me.Bet>0&&!v.Over)right=me.Label+"  注 "+F(me.Bet);
            if(v.Over)right=(t.Kind==0?"":me.Label+" · ")+CardResult(me,t.Unit);
            L(c,right,219,244,right.Length>14?11:12.6,v.Over&&me.Delta<t.Fee?Alert:Green,true,172).TextAlignment=TextAlignment.Right;
            if(cards.Length==0){
                if(v.Over){
                    ArtCat(c,200,295,64);
                    L(c,me.Delta>0?"赢下本局":"本局已结算",0,334,16,Green,true,400,true);
                }else{
                    CardStrip(c,Enumerable.Repeat(-1,t.Kind==3?5:2).ToArray(),200,272,370,48);
                    L(c,"等待发牌",0,346,12,Sub,true,400,true);
                }
            }else if(t.Kind==0){
                bool choose=!v.Over&&v.Board.Length>0;
                if(cards.Length>11){
                    int split=(cards.Length+1)/2;
                    CardHand(c,cards.Take(split).ToArray(),200,272,386,34,choose,false);
                    CardHand(c,cards.Skip(split).ToArray(),200,325,386,34,choose,false);
                }else CardHand(c,cards,200,cards.Length>7?317-Math.Min(62,388.0/cards.Length-2)*.6875:280,386,62,choose,false);
            }else if(t.Kind==1&&v.Extra.Length>0){
                L(c,"左手 · "+CardBlackjack.Points(cards)+" 点",6,267,11,Green,true,185,true);
                L(c,"右手 · "+CardBlackjack.Points(v.Extra)+" 点",209,267,11,Green,true,185,true);
                CardHand(c,cards,99,288,178,55,false,!v.Over&&v.Turn==t.Me&&!v.Second);
                CardHand(c,v.Extra,301,288,178,55,false,!v.Over&&v.Turn==t.Me&&v.Second);
            }else CardHand(c,cards,200,274,386,68,t.Kind==3&&v.Stage=="亮牌"&&!v.Over,false);
            cardHelp=L(c,v.Detail,5,374,11.7,Ink,true,390,true);
            if(!v.Over)CardSelection();
            else if(t.Unit>0)cardHelp.Text=CardReceipt();
            else cardHelp.Text="友谊局不计币 · 点「记录」查看明细";
        }
        string CardReceipt()
        {
            var t=table;var me=t.View.Seats[t.Me];
            string raw=me.Delta==0?"平局":"牌局 "+CardRules.Signed(me.Delta);
            return raw+"   ·   入场费 −"+F(t.Fee)+(t.Stake>0?"   ·   下局含费上限 "+F(t.Stake+t.Fee):"   ·   余额不足，可选友谊局");
        }
        void CardPlay(Canvas c)
        {
            var t=table;var v=t.View;
            cardFaces.Clear();
            L(c,v.Stage,1,5,14,Ink,true,63);
            L(c,t.Kind==2?"底池 "+F(v.Pot):CardRules.Stakes(t.Unit),64,7,v.Pot>999999?11.5:12,Green,true,114);
            bool mine=v.Turn==t.Me&&!t.Pending;
            bool texas=t.Kind==2&&v.Over;
            if(texas){
                B(c,180,1,133,28,texasTableView?"看牌局解析":"回看原牌桌",()=>{texasTableView=!texasTableView;CardBuild();},texasTableView?Gold:Mint,Ink,11,12);
            }else{
                Box(c,180,1,133,28,mine?"#FFE4A9":Soft,11);
                cardClock=L(c,CardCountdown(),180,6,12,mine?"#894816":Green,true,133,true);
            }
            B(c,322,1,78,28,"记录  ›",()=>CardShow("record"),White,Ink,10,12);
            if(texas&&!texasTableView)TexasRecap(c);
            else {CardCenter(c);CardMyHand(c);}
            if(v.Over){
                if(t.Hosting){
                    B(c,0,397,126,41,"回到房间",t.Lobby,Soft,Ink);
                    B(c,135,397,265,41,t.CanStart?"再来一局":t.Stake==0?"余额不足":"等好友准备",
                        ()=>BeginConfirmed(t),Ink,White,13,13).IsEnabled=t.CanStart;
                }else{
                    B(c,0,397,126,41,"离开牌桌",CardBack,Soft,Ink);
                    CardReadyButton(c,135,397,265,41,true);
                }
                return;
            }
            if(!mine){
                Box(c,0,397,400,41,Soft,13);
                L(c,t.Pending?"等待房主确认…":"等待 "+SeatName(t.People[v.Turn])+" · "+v.Stage,0,408,13,Green,true,400,true);return;
            }
            var choices=v.Actions.ToList();
            if(choices.Any(a=>a.Id=="play"||a.Id=="show")){
                choices.Insert(0,new CardOption("clear","重选"));
                choices.Insert(1,new CardOption("hint",t.Kind==0?"提示":"找牛"));
                choices=choices.OrderBy(a=>a.Id=="play"||a.Id=="show"?1:0).ToList();
            }
            double step=406.0/Math.Max(1,choices.Count);
            for(int j=0;j<choices.Count;j++){
                var a=choices[j];
                bool light=a.Id=="clear"||a.Id=="fold"||a.Id=="bid0"||a.Id=="pass"||a.Id=="wait";
                bool hot=a.Id=="allin"||a.Id=="double";
                bool main=a.Id=="play"||a.Id=="show"||a.Id=="grab"||a.Id=="raise"||a.Id=="hit"||a.Id=="bid3"||a.Id=="bet1";
                var b=B(c,j*step,397,step-6,41,a.Title,()=>CardChoose(a),hot?Peach:light?Faint:main?Ink:Mint,
                    hot?Alert:main?White:Ink,12,a.Title.Length>6?11.5:13);
                if(a.Title.Length>=8&&step<135){
                    int split=a.Title.LastIndexOf(' ');
                    if(split>0){
                        var stack=C(step-8,37);
                        L(stack,a.Title.Substring(0,split),0,0,11,hot?Alert:main?White:Ink,true,step-8,true);
                        L(stack,a.Title.Substring(split+1),0,16,12.5,hot?Alert:main?White:Ink,true,step-8,true);
                        b.Content=stack;
                    }
                }
                if(a.Id=="hint"&&v.Hint.Length==0)b.ToolTip=t.Kind==0?"没有可以压过的牌":"无整十组合，可直接亮牌";
            }
        }
        void CardChoose(CardOption a)
        {
            if(!CardsPlaying||table.Pending||table.View.Turn!=table.Me)return;
            var v=table.View;
            if(a.Id=="clear"){MarkCards(new int[0]);return;}
            if(a.Id=="hint"){
                MarkCards(v.Hint);
                if(v.Hint.Length==0)CardToast(table.Kind==0?"无牌可压，可以选择不出":"无整十组合，可直接亮牌");
                return;
            }
            if(a.Id=="raise"){CardShow("raise");return;}
            var picked=cardSelected.ToArray();
            if(a.Id=="play"&&v.Land!=null){LandChoose(v,picked);return;}
            if(a.Id=="play"&&(picked.Length==0||!CardLandlord.CanBeat(picked,v.Trick))){
                CardToast(picked.Length==0?"请先选牌，或点提示":CardLandlord.Combination(picked)==""?"无法组成有效牌型":"需要压过上一手牌");return;
            }
            if(a.Id=="show"&&picked.Length!=0&&(picked.Length!=3||picked.Sum(x=>CardBull.CountPoint(x))%10!=0)){
                CardToast("请选择三张凑整十，或重选后直接亮牌");return;
            }
            cardSelected.Clear();
            if(!table.Act(new CardMove(a.Id,0,a.Id=="play"||a.Id=="show"?picked:null))){
                MarkCards(picked);CardToast("当前无法执行，请重新选择");
            }
        }
        static readonly ControlTemplate cardBetTrack=(ControlTemplate)System.Windows.Markup.XamlReader.Parse(
            @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
            xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'>
              <Grid Background='Transparent'>
               <Border CornerRadius='4' Height='7' Background='#D8E8DE'/>
               <Track x:Name='PART_Track'>
                <Track.DecreaseRepeatButton>
                 <RepeatButton Command='Slider.DecreaseLarge'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'>
                  <Grid Background='Transparent'><Border Background='#22785D' Height='7' Margin='0,0,-10,0' CornerRadius='4'/></Grid>
                 </ControlTemplate></RepeatButton.Template></RepeatButton>
                </Track.DecreaseRepeatButton>
                <Track.IncreaseRepeatButton>
                 <RepeatButton Command='Slider.IncreaseLarge'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'>
                  <Border Background='Transparent'/></ControlTemplate></RepeatButton.Template></RepeatButton>
                </Track.IncreaseRepeatButton>
                <Track.Thumb><Thumb Width='22' Height='22' Cursor='Hand'><Thumb.Template><ControlTemplate TargetType='Thumb'>
                  <Ellipse Fill='#FFCF73' Stroke='#173F39' StrokeThickness='2.5'/>
                </ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
               </Track>
              </Grid>
            </ControlTemplate>");
        void CardRaise(Canvas c)
        {
            var t=table;var a=t.View.Actions.FirstOrDefault(x=>x.Id=="raise");
            if(a==null){B(c,16,374,336,41,"返回",()=>CardShow(""));return;}
            L(c,"本轮下注总额",0,63,14,Green,true,368,true);
            var amount=L(c,"",0,94,32,Ink,true,368,true);
            var slider=A(c,new Slider{Minimum=a.Min,Maximum=a.Max,SmallChange=1,LargeChange=CardRules.Base(t.Unit),
                TickFrequency=1,IsSnapToTickEnabled=true,IsMoveToPointEnabled=true,
                Template=cardBetTrack,Width=229,Height=32,Value=a.Min},69,160);
            AutomationProperties.SetName(slider,"加注后的总额");
            IconButton(c,17,158,36,"min","减 1",()=>slider.Value--,Mint);
            IconButton(c,315,158,36,"plus","加 1",()=>slider.Value++,Mint);
            L(c,"最少 "+a.Min,20,202,12,Sub);L(c,"最高 "+a.Max,157,202,12,Sub,false,189).TextAlignment=TextAlignment.Right;
            long owed=t.View.Seats[t.Me].Bet;
            for(int i=0;i<3;i++){
                int opt=i;long proposed=i==0?a.Min:i==1?Math.Max(a.Min,owed+t.View.Pot/2):a.Max;
                B(c,16+115*i,241,105,38,new[]{"最低","半池","最高"}[opt],()=>slider.Value=Math.Min(a.Max,proposed),Soft,Green);
            }
            var more=L(c,"",0,310,13,Sub,true,368,true);
            var btn=B(c,16,374,336,41,"确认下注",delegate{
                var m=new CardMove("raise",(long)slider.Value);
                cardSheet="";if(!t.Act(m)){CardBuild();CardToast("下注范围已变，请重试");}
            });
            Action update=delegate{
                long value=(long)slider.Value;
                amount.Text=F(value)+StakeSuffix(t.Unit);
                more.Text="本轮已下 "+owed+" · 还需投入 "+(value-owed);
                btn.Content=Txt("确认"+a.Title+" "+value,14,White,true);
            };
            slider.ValueChanged+=delegate{update();};update();
        }
        void CardRecord(Canvas c)
        {
            var t=table;var v=t.View;
            var sc=A(c,new ScrollViewer{Width=340,Height=304,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Template=scrollTemplate},15,55);
            var list=C(328,345);sc.Content=list;
            double y=0;
            if(t.Unit>0){
                L(list,v.Over?"以下为扣费后输赢，已扣每人 "+F(t.Fee)+" 币入场费。":"本局每人预留入场费 "+F(t.Fee)+" 币，结算时扣除。",1,1,12,Sub,true,324);
                y=27;
            }
            if(v.Land!=null){
                L(list,CardRules.GameName(t.GameCode)+" · "+CardLandlord.WildLabel(v.Land.Mode,v.Land.Sky,v.Land.Earth),2,y,13,Green,true,323);y+=24;
                if(v.Board.Length!=0){
                    L(list,"实际每份 "+F(v.Pot/2)+StakeSuffix(t.Unit)+"  ·  "+v.Land.Multiplier+" 倍"+((long)CardRules.Base(t.Unit)*v.Land.Multiplier>v.Pot/2?" · 按带入结算":""),2,y,12,Ink,true,326);y+=25;
                }
            }
            for(int j=0;j<t.Size;j++){
                var person=t.People[j];var seat=v.Seats[j];
                int[] faces=j==t.Me?seat.Cards.Concat(v.Extra).ToArray():seat.Cards;
                double h=faces.Length==0?59:faces.Length>10?146:112;
                Box(list,0,y,326,h,j==t.Me?"#E0F4E8":White,12);
                L(list,(j+1)+" 号 "+SeatMark(v,t.Me,j,t.Kind)+" · "+SeatName(person),12,y+6,12.5,Ink,true,180);
                L(list,v.Over?CardResult(seat,t.Unit):"下注 "+F(seat.Bet),196,y+6,13,seat.Delta<t.Fee?Alert:Green,true,116).TextAlignment=TextAlignment.Right;
                L(list,seat.Role+"  "+seat.Label+(faces.Length==0?"   "+HiddenHand(seat,v.Over)+(seat.Count>0?" · "+seat.Count+" 张":""):""),12,y+30,12,Sub,false,296);
                if(faces.Length>0)ReadableCards(list,faces,162,y+54,302,faces.Length>10?29:38,10,1,v.Land);
                y+=h+6;
            }
            L(list,"最近行动",2,y+9,14,Green,true);y+=42;
            foreach(string line in v.History.Reverse()){L(list,line,4,y,12,Sub,false,320);y+=25;}
            list.Height=y+4;
            B(c,16,374,336,41,"返回牌桌",()=>CardShow(""));
        }
    }
}
