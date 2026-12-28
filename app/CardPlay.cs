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
            case 1:return "已下 "+player.Bet;
            case 2:return (player.Role!=""?player.Role+" ":"")+"余 "+player.Stack;
            default:return player.Role+"  注 "+player.Bet;
            }
        }
        void CardOpponent(Canvas c,int i,double x,double w)
        {
            var t=table;var v=t.View;var p=t.People[i];var seat=v.Seats[i];
            bool turn=i==v.Turn;
            var chip=Box(c,x,48,w,72,turn?"#FFF0BC":"#86203E39",14,turn?"#FFCF6F":"#38BCE1D3");
            chip.ToolTip=SeatName(p)+"  ·  "+CardNumbers(seat)+"  "+seat.Label;
            Box(c,x+6,54,30,30,turn?White:"#FFEBC9",15);
            PetArt(c,x+5,52,32,new Outfit{Skin=p.Skin},5,true).IsHitTestVisible=false;
            string ink=turn?Ink:White;
            L(c,(i+1)+" · "+p.Name,x+41,51,12,ink,true,w-46);
            string detail=v.Over&&t.Kind!=0?seat.Label:CardNumbers(seat).Trim();
            L(c,detail,x+41,69,detail.Length>9?9.5:10.7,turn?Green:Sea,true,w-45);
            string label=v.Over?CardResult(seat,t.Unit):seat.Folded?"已弃牌":turn?"正在行动":seat.Label;
            if(label=="")label=cardChoice==2?"下注 "+seat.Bet:"等待";
            L(c,(p.AI?"AI  ·  ":"")+label,x+3,91,label.Length>9?10.5:11.5,turn?Ink:v.Over&&seat.Delta>t.Fee?Gold:White,true,w-6,true);
        }
        void CardCenter(Canvas c)
        {
            var t=table;var v=t.View;int k=t.Kind;
            CardFelt(c,36,198);
            var other=Enumerable.Range(1,t.Size-1).Select(i=>(i+t.Me)%t.Size).ToArray();
            if(k==0){
                CardOpponent(c,other[0],10,135);CardOpponent(c,other[1],255,135);
                L(c,"底牌",150,47,11,Sea,true,100,true);
                CardStrip(c,v.Board.Length==0?new[]{-1,-1,-1}:v.Board,200,68,98,30);
            }else{
                double step=other.Length==1?186:384.0/other.Length;
                for(int i=0;i<other.Length;i++)CardOpponent(c,other[i],200-step*other.Length/2+i*step+3,step-6);
            }
            int before=c.Children.Count;
            if(k==0){
                if(v.Trick.Length>0)CardStrip(c,v.Trick,200,135,374,45);
                else {
                    L(c,v.Board.Length==0?"等待叫分":"自由出牌",0,150,17,White,true,400,true);
                    L(c,v.Board.Length==0?"最高 3 分 · 拿走三张底牌":"本轮可选择任意有效牌型",0,177,11,Sea,false,400,true);
                }
            }else if(k==1){
                if(v.Board.Length==0)L(c,"先下注，再发牌",0,151,16,White,true,400,true);
                else {
                    int[] board=v.Over?v.Board:v.Board.Concat(new[]{-1}).ToArray();
                    L(c,"电脑庄家",17,146,12,Sea,true,83,true);
                    L(c,v.Over?CardBlackjack.Points(board)+" 点":"暗牌待开",17,165,12,Gold,true,83,true);
                    CardStrip(c,board,215,130,220,49);
                }
            }else if(k==2){
                var community=v.Board.Concat(Enumerable.Repeat(-1,Math.Max(0,5-v.Board.Length))).ToArray();
                CardStrip(c,community,200,129,301,50);
            }else{
                if(v.Trick.Length>0)CardStrip(c,v.Trick,200,129,289,50);
                else L(c,v.Stage=="抢庄"?"谁来坐庄？":v.Stage=="下注"?"闲家选择注额":"请亮出五张牌",0,151,16,White,true,400,true);
            }
            var hint=L(c,v.Note,8,205,12,White,true,384,true);
            string key=k+"/"+v.Stage+"/"+String.Join(",",v.Board)+"/"+String.Join(",",v.Trick);
            if(priorCardFrame!=key&&SystemParameters.ClientAreaAnimation&&cardWindow.ShowActivated){
                for(int i=before;i<c.Children.Count-1;i++){
                    var tile=c.Children[i] as Artwork;
                    if(tile!=null)Arrive(tile,(i-before)*1.8-6,v.LastSeat==t.Me?13:-11,150+Math.Min(5,i-before)*17);
                }
                Arrive(hint,0,5,160);
            }
            priorCardFrame=key;
        }
        void CardHand(Canvas c,int[] ids,double center,double y,double width,double max,bool interactive,bool accent)
        {
            if(ids.Length==0)return;
            double w=Math.Min(max,width/(1+.53*(ids.Length-1)));
            double gap=ids.Length==1?0:Math.Min(w+5,(width-w)/(ids.Length-1));
            double left=center-(w+(ids.Length-1)*gap)/2;
            if(accent)Box(c,center-width/2-3,y-4,width+6,w*1.375+9,"#CCF3DE",10,"#55B18D");
            for(int j=0;j<ids.Length;j++){
                int id=ids[j];double x=left+j*gap;
                if(!interactive){PlayingCard(c,id,x,y,w);continue;}
                var tile=A(c,C(w,w*1.375+8),x,y-8);tile.Background=Brushes.Transparent;tile.Cursor=Cursors.Hand;
                tile.ToolTip=CardName(id);ToolTipService.SetInitialShowDelay(tile,750);AutomationProperties.SetName(tile,CardName(id));
                var normal=PlayingCard(tile,id,0,8,w);var active=PlayingCard(tile,id,0,0,w,true);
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
            if(t.Kind==0&&v.Board.Length==0){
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
            string label=(t.Me+1)+" 号 · 我    "+CardNumbers(me);
            L(c,label,2,242,12,Ink,true,190);
            string right=t.Kind==2?"本轮下注 "+me.Bet:t.Kind==0?v.Detail:me.Label;
            if(t.Kind==2&&v.Board.Length>=3&&cards.Length==2)
                right=CardTexas.HandName(CardTexas.Evaluate(cards.Concat(v.Board).ToArray()))+" · "+right;
            if(t.Kind==1&&v.Extra.Length>0&&!v.Over)right=v.Second?"当前为右手":t.Me==v.Turn?"当前为左手":me.Label;
            if(v.Over)right=(t.Kind==0?"":me.Label+" · ")+CardResult(me,t.Unit);
            L(c,right,192,241,13,v.Over&&me.Delta<t.Fee?Alert:Green,true,206).TextAlignment=TextAlignment.Right;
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
                    CardHand(c,cards.Take(split).ToArray(),200,266,390,37,choose,false);
                    CardHand(c,cards.Skip(split).ToArray(),200,322,390,37,choose,false);
                }else CardHand(c,cards,200,278,390,62,choose,false);
            }else if(t.Kind==1&&v.Extra.Length>0){
                CardHand(c,cards,98,282,182,55,false,!v.Over&&v.Turn==t.Me&&!v.Second);
                CardHand(c,v.Extra,302,282,182,55,false,!v.Over&&v.Turn==t.Me&&v.Second);
            }else CardHand(c,cards,200,271,390,70,t.Kind==3&&v.Stage=="亮牌"&&!v.Over,false);
            cardHelp=L(c,v.Detail,1,374,12,Sub,true,398,true);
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
            L(c,v.Stage,1,5,14,Ink,true,73);
            L(c,t.Kind==2?"底池 "+F(v.Pot):CardRules.Stakes(t.Unit),76,7,12,Green,true,105);
            bool mine=v.Turn==t.Me&&!t.Pending;
            Box(c,180,1,133,28,mine?"#FFE4A9":Soft,11);
            cardClock=L(c,CardCountdown(),180,6,12,mine?"#894816":Green,true,133,true);
            B(c,322,1,78,28,"记录  ›",()=>CardShow("record"),White,Ink,10,12);
            CardCenter(c);CardMyHand(c);
            if(v.Over){
                if(t.Hosting){
                    B(c,0,397,126,41,"回到房间",t.Lobby,Soft,Ink);
                    B(c,135,397,265,41,t.CanStart?"再来一局":t.Stake==0?"余额不足":"等好友准备",
                        ()=>{if(!t.Begin())CardToast("好友仍在准备");},Ink,White,13,13).IsEnabled=t.CanStart;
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
            for(int j=0;j<t.Size;j++){
                var person=t.People[j];var seat=v.Seats[j];
                int[] faces=j==t.Me?seat.Cards.Concat(v.Extra).ToArray():seat.Cards;
                double h=faces.Length==0?59:112;
                Box(list,0,y,326,h,j==t.Me?"#E0F4E8":White,12);
                L(list,(j+1)+" · "+SeatName(person),12,y+6,13,Ink,true,195);
                L(list,v.Over?CardResult(seat,t.Unit):"下注 "+F(seat.Bet),196,y+6,13,seat.Delta<t.Fee?Alert:Green,true,116).TextAlignment=TextAlignment.Right;
                L(list,seat.Role+"   "+seat.Label,12,y+30,12,Sub,false,296);
                if(faces.Length>0)CardStrip(list,faces,162,y+54,302,38);
                y+=h+6;
            }
            L(list,"最近行动",2,y+9,14,Green,true);y+=42;
            foreach(string line in v.History.Reverse()){L(list,line,4,y,12,Sub,false,320);y+=25;}
            list.Height=y+4;
            B(c,16,374,336,41,"返回牌桌",()=>CardShow(""));
        }
    }
}
