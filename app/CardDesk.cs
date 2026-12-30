using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        const double CardWidth=432,CardHeight=504;
        const string Felt="#155746",Gold="#FFD37D",Cream="#FFFAEC",Sea="#C4EFDA";
        Window cardWindow;
        Canvas cardFrame,cardPage,cardStage;
        CardRoom table;
        int cardChoice=-1,cardUnit=10,cardSize=3;
        int landMode;
        bool landOpen;
        int SelectedGame{get{return cardChoice==0?CardRules.LandCode(landMode,landOpen):cardChoice;}}
        string cardSheet="",cardPeers="";
        bool cardSmall,cardDrawing,cardBackHome,wasPlayingCards;
        readonly DispatcherTimer cardPulse=new DispatcherTimer(DispatcherPriority.Background);
        readonly HashSet<int> cardSelected=new HashSet<int>();
        TextBlock cardFunds,cardClock,cardLine,cardHelp,cardInfo;
        Border cardHint;
        DateTime cardHintUntil;
        long cardLastFunds=-1;
        bool CardSeated{get{return table!=null&&!table.Disposed;}}
        bool CardsPlaying{get{return CardSeated&&table.Playing;}}
        long VisibleCoins{get{return s.CardCoins-(CardsPlaying?table.Fee:0);}}
        internal void OpenCards()
        {
            if(host.Closed||GamesBlocked&&!CardsPlaying)return;
            if(!CardSeated&&(Updating||choosingUpdate||ArenaLive)){
                if(ArenaLive)host.Open(5,0);
                SocialNote(ArenaLive?"先离开对战房间再入座":"更新结束后再来玩吧");return;
            }
            if(cardWindow==null){
                cardStage=C(CardWidth+20,CardHeight+20);
                cardFrame=A(cardStage,C(CardWidth+20,CardHeight+20),0,0);
                cardWindow=new Window{
                    Title="老吴的猫 · 棋牌小窗",WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.CanMinimize,
                    WindowStartupLocation=WindowStartupLocation.Manual,AllowsTransparency=true,Background=Brushes.Transparent,
                    FontFamily=font,Foreground=Art.B(Ink),FontSize=13,UseLayoutRounding=true,ShowInTaskbar=true,
                    Topmost=true,Content=cardStage
                };
                #if TEST
                if(!ShowActivated){cardWindow.ShowActivated=false;cardWindow.ShowInTaskbar=false;cardWindow.Opacity=0;cardWindow.Topmost=false;}
#endif
                TextOptions.SetTextFormattingMode(cardWindow,TextFormattingMode.Display);
                cardWindow.Resources[typeof(ScrollBar)]=ScrollStyle();
                cardWindow.Closing+=delegate(object o,System.ComponentModel.CancelEventArgs e){
                    if(!host.Closed){e.Cancel=true;HideCards();}
                };
                cardWindow.PreviewKeyDown+=CardKey;
                cardWindow.MouseLeftButtonUp+=delegate{cardSweep=false;};
                cardWindow.Deactivated+=delegate{cardSweep=false;};
                cardPulse.Interval=TimeSpan.FromMilliseconds(180);
                cardPulse.Tick+=CardTick;
                CardPlace();
            }
            if(!cardWindow.IsVisible)CardPlace();
            if(!ArcadeBusy)CardBuild();
            cardPulse.Start();
            if(!cardWindow.IsVisible)cardWindow.Show();
            if(cardWindow.WindowState==WindowState.Minimized)cardWindow.WindowState=WindowState.Normal;
            if(cardWindow.ShowActivated)cardWindow.Activate();
        }
        bool MahjongPlayingView{get{return CardSeated&&table.TilesGame&&table.View!=null;}}
        bool TableChatStrip{get{return CardSeated&&table.People.Length>0;}}
        void CardDimensions()
        {
            bool big=MahjongPlayingView;
            double width=(big?MahjongWidth:CardWidth)+20,height=(big?MahjongHeight:CardHeight)+20;
            double total=height+(TableChatStrip?52:0);
            if(cardStage.Width==width&&cardStage.Height==total&&cardFrame.Height==height)return;
            cardStage.Width=cardFrame.Width=width;
            cardFrame.Height=height;cardStage.Height=total;
            CardPlace(true);
        }
        void CardPlace(bool preserve=false)
        {
            var area=SystemParameters.WorkArea;
            double right=area.Right,bottom=area.Bottom;
            if(preserve&&cardWindow.IsVisible&&cardWindow.WindowState==WindowState.Normal){
                right=cardWindow.Left+cardWindow.Width;bottom=cardWindow.Top+cardWindow.Height;
                var source=PresentationSource.FromVisual(cardWindow);
                var screen=System.Windows.Forms.Screen.FromHandle(new System.Windows.Interop.WindowInteropHelper(cardWindow).Handle).WorkingArea;
                if(source!=null&&source.CompositionTarget!=null){
                    var transform=source.CompositionTarget.TransformFromDevice;
                    area=new Rect(transform.Transform(new Point(screen.Left,screen.Top)),transform.Transform(new Point(screen.Right,screen.Bottom)));
                }
            }
            double wanted=MahjongPlayingView?MahjongZoom:(cardSmall?.84:1);
            double scale=Math.Max(.25,Math.Min(wanted,Math.Min(area.Width/cardStage.Width,area.Height/cardStage.Height)));
            cardStage.LayoutTransform=new ScaleTransform(scale,scale);
            cardWindow.Width=cardStage.Width*scale;cardWindow.Height=cardStage.Height*scale;
            cardWindow.Left=Math.Max(area.Left,Math.Min(area.Right,right)-cardWindow.Width);
            cardWindow.Top=Math.Max(area.Top,Math.Min(area.Bottom,bottom)-cardWindow.Height);
        }
        void CardKey(object sender,KeyEventArgs e)
        {
            if(TableChatKey(e))return;
            if(MahjongPlayingView&&MahjongKey(e))return;
            if(e.Key==Key.Escape){cardBackHome=true;CardBack();e.Handled=true;}
            if(e.Key==Key.F1&&(cardChoice>=0||cardChoice==MahjongPicker||ArcadeOpen)){CardShow(cardSheet=="rules"?"":"rules");e.Handled=true;}
        }
        void CardTick(object sender,EventArgs e)
        {
            var now=DateTime.UtcNow;
            if(CardSeated)table.Pulse(now);
            if(cardWindow==null||!cardWindow.IsVisible||cardWindow.WindowState==WindowState.Minimized)return;
            TableChatTick(now);
            if(MahjongPlayingView)MahjongTick(now);
            if(cardHint!=null&&now>=cardHintUntil){cardFrame.Children.Remove(cardHint);cardHint=null;}
            if(ArcadeOpen){
                if(!ArcadeBusy&&cardLastFunds!=s.CardCoins){
                    cardLastFunds=s.CardCoins;
                    if(cardLine!=null)cardLine.Text=Short(VisibleCoins)+" 币";
                    if(cardSheet=="wallet")CardBuild();
                    else if(cardSheet==""){
                        if(arcade==1)DerbyBalanceChanged();
                        else ReelBalanceChanged();
                    }
                }
                return;
            }
            if(cardLastFunds!=s.CardCoins){
                bool enough=cardLastFunds>=CardRules.Need(SelectedGame,cardUnit,cardSize);
                cardLastFunds=s.CardCoins;
                if(cardFunds!=null)SetCount(cardFunds,s.CardCoins,137,27);
                if(cardLine!=null)cardLine.Text=Short(VisibleCoins)+" 币";
                if(cardSheet=="wallet"||!CardsPlaying&&cardChoice>=0&&enough!=(s.CardCoins>=CardRules.Need(SelectedGame,cardUnit,cardSize)))CardBuild();
                else {
                    RefreshCardLimit();
                    if(CardSeated&&!table.TilesGame&&table.View!=null&&table.View.Over&&cardUnit>0&&cardHelp!=null)cardHelp.Text=CardReceipt();
                }
            }
            if(cardClock!=null&&CardsPlaying)cardClock.Text=MahjongPlayingView?MahjongTimer():CardCountdown();
            if((cardSheet=="invite"||cardSheet=="peers"||cardSheet==""&&(cardChoice<0||CardSeated&&table.View==null))&&CardFriendKey()!=cardPeers)CardBuild();
        }
        void CardShow(string sheet){
            if(ArcadeOpen&&ArcadeBusy){CardToast("本局进行中，结束后可查看");return;}
            if(MahjongPlayingView)MahjongSheetChange(sheet);
            cardSheet=sheet;CardBuild();
        }
        void CardBack()
        {
            if(cardSheet!=""){CardShow(cardSheet=="arcade-log"?"wallet":"");return;}
            if(ArcadeOpen){EndArcade();CardBuild();return;}
            if(CardSeated){
                if(table.Humans>1||CardsPlaying){CardShow("leave");return;}
                LeaveCards();
            }else if(cardChoice==-1){HideCards();return;}
            else if(CardRules.IsMahjong(cardChoice)){mahjongGuideRed=cardChoice==5;cardChoice=MahjongPicker;}
            else cardChoice=-1;
            CardBuild();
        }
        void HideCards()
        {
            if(CardSeated){cardBackHome=false;CardShow("leave");return;}
            EndArcade();
            cardSheet="";cardChoice=-1;cardWindow.Hide();cardPulse.Stop();
        }
        void LeaveCards()
        {
            if(presence!=null&&presence.CardInvitation&&presence.Outgoing!=null)presence.Cancel();
            ClearTableChat();MahjongClear();
            var old=table;table=null;wasPlayingCards=false;
            if(old!=null){old.Changed-=CardChanged;old.Dispose();}
            cardSheet="";cardSelected.Clear();cardFaces.Clear();priorCardFrame="";RefreshPresence();
        }
        internal void StopCards()
        {
            EndArcade();
            cardPulse.Stop();cardPulse.Tick-=CardTick;
            LeaveCards();
            if(cardWindow!=null){cardWindow.Close();cardWindow=null;}
            cardFaces.Clear();cardPage=null;cardFrame=null;cardStage=null;
        }
        void ChooseCards(int kind)
        {
            if(ArcadeOpen||CardSeated||kind<0||kind>=CardRules.Names.Length)return;
            landMode=0;landOpen=false;
            cardChoice=kind;cardSize=kind==0?3:kind==1?2:4;
            cardUnit=CardRules.Recommend(kind,cardSize,s.CardCoins);
            cardSelected.Clear();CardShow("");
        }
        bool OpenTable(bool hosting)
        {
            if(GamesBlocked||ArenaLive||Updating||choosingUpdate||host.Closed||CardSeated||ArcadeOpen||hosting&&HasInvitation)return false;
            HoldChat();PostponeDuringPlay();
            table=new CardRoom(s,host.Save,hosting,SelectedGame,cardUnit,cardSize){BlockNewRounds=()=>GamesBlocked,AllowsSix=id=>presence!=null&&presence.CanSixCards(id),
                AllowsWild=id=>presence!=null&&presence.CanWild(id),
                AllowsMahjong=id=>presence!=null&&presence.CanMahjong(id),
                AllowsTableChat=id=>presence!=null&&presence.CanTableChat(id)};
            table.Changed+=CardChanged;
            table.ChatReceived+=OnTableChat;
            cardSheet="";cardSelected.Clear();RefreshPresence();return true;
        }
        void CardStart(bool solo)
        {
            if(solo&&CardRules.Uncapped(SelectedGame)&&cardUnit!=0){LandStakeAsk(0);return;}
            if(!OpenTable(true)){CardToast("请先处理当前邀请或房间");return;}
            if(solo&&table.Begin())return;
            CardBuild();
        }
        void MeetCards(LanLink link,bool hosting,LanPlayer peer,int kind,int unit)
        {
            if(GamesBlocked||host.Closed||presence==null||!CardRules.Valid(kind,unit)||CardRules.IsMahjong(kind)&&!presence.CanMahjong(peer.Id)||
                CardRules.Advanced(kind)&&!presence.CanWild(peer.Id)){link.Dispose();return;}
            if(hosting){
                if(!CardSeated||table.GameCode!=kind||table.Unit!=unit||!table.CanInvite||table.Has(peer.Id)||table.Size>4&&!presence.CanSixCards(peer.Id)){
                    link.Dispose();return;
                }
            }else{
                if(BusyHere){link.Dispose();return;}
                cardChoice=CardRules.Family(kind);landMode=CardRules.Wild(kind);landOpen=CardRules.Uncapped(kind);
                cardSize=CardRules.Max(kind);cardUnit=unit;
                if(!OpenTable(false)){link.Dispose();return;}
            }
            invitedBy=null;popups.HideInvite();cardSheet="";
            table.Add(new CardWire(Dispatcher,link),peer);
            if(!hosting)OpenCards();else CardBuild();
        }
        void CardChanged()
        {
            if(host.Closed||table==null)return;
            if(table.Disposed){
                string reason=table.Status;LeaveCards();cardChoice=-1;CardBuild();
                if(cardWindow!=null&&cardWindow.IsVisible)CardToast(reason);return;
            }
            if(wasPlayingCards&&table.View!=null&&table.View.Over&&table.Humans>1)resultDelivery.Restart();
            if(table.TilesGame)MahjongChanged();
            cardSize=table.Size;
            if(table.View==null||!table.View.Over){
                texasPage=0;texasTableView=false;
                if(cardSheet=="pots")cardSheet="";
            }
            if(table.View!=null&&(cardSheet=="invite"||table.View.Over&&cardSheet=="raise"))cardSheet="";
            if(table.Playing&&table.View.Turn!=table.Me&&cardSheet=="raise")cardSheet="";
            if(cardSheet=="land-play"&&(!table.Playing||table.View.Turn!=table.Me||!object.ReferenceEquals(landPickView,table.View)))cardSheet="";
            if(cardSheet=="land-stake"&&(table.Playing||table.Ready&&!table.Hosting))cardSheet="";
            if(table.Kind==2&&table.View!=null&&table.View.Over&&wasPlayingCards&&cardSheet!="leave")cardSheet="";
            wasPlayingCards=table.Playing;
            if(cardSheet=="peer"&&(table.View==null||table.View.Over||table.View.Turn==table.Me||cardPeer<0||cardPeer>=table.Size))cardSheet="";
            if(table.View==null||table.View.Over)cardSelected.Clear();
            else if(table.Kind==0)cardSelected.IntersectWith(table.View.Seats[table.Me].Cards);
            CardBuild();
        }
        void CardToast(string text)
        {
            if(cardFrame==null||cardWindow==null)return;
            if(cardHint!=null)cardFrame.Children.Remove(cardHint);
            cardHint=Box(cardFrame,(cardFrame.Width-382)/2,63,382,38,"#F1173F39",12);
            var t=Txt(text,12,White,true);t.TextAlignment=TextAlignment.Center;t.VerticalAlignment=VerticalAlignment.Center;
            t.Margin=new Thickness(8,0,8,0);cardHint.Child=t;cardHint.IsHitTestVisible=false;
            cardHintUntil=DateTime.UtcNow.AddSeconds(2.8);
        }
        void CardBuild()
        {
            if(cardDrawing||cardWindow==null||host.Closed)return;
            cardDrawing=true;
            try{
                cardFrame.Children.Clear();cardHint=null;cardClock=cardFunds=cardLine=cardHelp=cardInfo=null;cardSweep=false;
                cardLastFunds=s.CardCoins;
                cardPeers=cardSheet=="invite"||cardSheet=="peers"||cardChoice<0||CardSeated&&table.View==null?CardFriendKey():"";
                CardDimensions();
                if(MahjongPlayingView){MahjongRender();return;}
                Box(cardFrame,10,10,432,504,Paper,23,"#CDDCD2").Effect=Shadow(15,2,.19);
                var win=A(cardFrame,C(432,504),10,10);
                var drag=Box(win,5,2,303,44,null,10);
                drag.Background=Brushes.Transparent;drag.Cursor=Cursors.SizeAll;
                drag.MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e){
                    if(e.LeftButton==MouseButtonState.Pressed)try{cardWindow.DragMove();}catch(InvalidOperationException){}
                };
                bool menu=cardChoice==-1&&!ArcadeOpen;
                if(menu){
                    A(win,new Artwork(30,30,100,100,Art.Logo){IsHitTestVisible=false},15,10);
                    L(win,"猫咪棋牌",52,13,16,Ink,true);
                }else{
                    IconButton(win,10,9,32,"back","返回",delegate{cardBackHome=true;CardBack();},null,Ink,19);
                    string title=ArcadeOpen?(cardSheet=="rules"?"玩法说明":ArcadeName):cardChoice==MahjongPicker?"麻将":
                        CardSeated&&CardRules.Advanced(table.GameCode)?CardRules.GameName(table.GameCode):CardRules.Names[cardChoice];
                    L(win,title,46,13,title.Length>=7?13.2:16,Ink,true,100);
                    if(ArcadeOpen)SoundSwitch(win,111,10);
                    var bank=C(130,29);CardCoin(bank,3,5,19);
                    cardLine=L(bank,ArcadeBusy?"揭晓中…":Short(VisibleCoins)+" 币",27,5,12,"#925120",true,98);
                    Tile(win,147,11,bank,"我的游戏币",()=>CardShow("wallet"),"#FFF0CE",14).IsEnabled=!ArcadeBusy;
                }
                IconButton(win,279,9,32,menu?"book":"info",menu?"游戏币说明":"玩法说明",()=>CardShow(menu?"wallet":cardSheet=="rules"?"":"rules"),null,Ink,17).IsEnabled=!ArcadeBusy;
                IconButton(win,312,9,32,"mini",cardSmall?"还原大小":"缩小牌桌",delegate{cardSmall=!cardSmall;CardPlace();if(!ArcadeBusy)CardBuild();else{
                    var btn=win.Children.OfType<Button>().SingleOrDefault(b=>Canvas.GetLeft(b)==312);
                    if(btn!=null){string tip=cardSmall?"还原大小":"缩小牌桌";AutomationProperties.SetName(btn,tip);btn.ToolTip=tip;}
                }},null,Ink,16);
                IconButton(win,345,9,32,"min","最小化",()=>cardWindow.WindowState=WindowState.Minimized,null,Ink,17);
                IconButton(win,385,9,32,"close","关闭棋牌小窗",HideCards,null,Ink,16);
                cardPage=A(win,C(400,438),16,50);
                if(ArcadeOpen){
                    if(cardSheet==""||cardSheet=="rules"){ArcadeContent(cardPage);return;}
                    Box(cardPage,0,0,400,438,Soft,15);
                }else if(cardChoice==MahjongPicker)MahjongChoose(cardPage);
                else if(cardChoice<0)CardMenu(cardPage);
                else if(!CardSeated)CardSetup(cardPage);
                else if(table.View==null)CardSeats(cardPage);
                else CardPlay(cardPage);
                if(cardSheet!=""){
                    // Keep the underlying shortcuts out of keyboard focus while
                    // confirming a stake, reading rules or editing a nickname.
                    cardPage.Focusable=false;cardPage.IsEnabled=false;
                    KeyboardNavigation.SetTabNavigation(cardPage,KeyboardNavigationMode.None);
                    CardOverlay(win);
                }
            }finally{cardDrawing=false;SyncTableChat();}
        }
    }
}
