using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Windows.Controls.Primitives;

namespace LaoWuCat
{
    partial class Desk
    {
        readonly string[] navNames={"陪伴","衣橱","扭蛋","图鉴","设置","对战"};
        // Two centre actions. Page 6 stays reserved for chats.
        const int CardShortcut=-1,OrchardPage=7;
        static readonly int[] NavOrder={0,1,2,CardShortcut,OrchardPage,5,3,4};
        readonly string[] navIcons={"home","closet","play","gift","settings","duel"};
        TextBlock miniTotal,homeCount,homeAll,homeProgress,homeLevel,drawBalance,drawGap;
        CatVisual homeCat;
        Border homeBar;
        readonly DispatcherTimer pawTimer=new DispatcherTimer();
        bool initialized;
        bool pending;
        public Desk(Host owner)
        {
            host=owner;s=host.S;
            Title="老吴的猫";WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
            WindowStartupLocation=WindowStartupLocation.Manual;AllowsTransparency=true;Background=Brushes.Transparent;
            FontFamily=font;Foreground=Art.B(Ink);FontSize=13;
            UseLayoutRounding=true;TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
            Resources[typeof(ScrollBar)]=ScrollStyle();
            Content=Frame;
            messageTimer.Interval=TimeSpan.FromSeconds(2.4);
            messageTimer.Tick+=delegate{messageTimer.Stop();if(message!=null)Frame.Children.Remove(message);message=null;};
            pawTimer.Interval=TimeSpan.FromMilliseconds(170);
            pawTimer.Tick+=delegate{pawTimer.Stop();if(homeCat!=null)homeCat.Dress(s,5);};
            Closing+=delegate(object o,System.ComponentModel.CancelEventArgs e){
                if(host.Closed)return;
                e.Cancel=true;
                if(RequiredLocked)Dispatcher.BeginInvoke(new Action(QuitRequired));
                else Conceal();
            };
            PreviewKeyDown+=delegate(object o,KeyEventArgs e){if(OrchardKey(e))return;if(e.Key==Key.Escape){if(!RequiredLocked){if(modal)Dismiss();else Conceal();}e.Handled=true;}};
            IsVisibleChanged+=delegate{if(!IsVisible){StopOrchard();pawTimer.Stop();if(homeCat!=null)homeCat.Dress(s);}};
            Activated+=delegate{if(!RequiredLocked)ObserveChat();};
            news=UpdateClient.ReadCached();
        }
        void LayoutWindow()
        {
            double w=s.Mini?278:444,h=s.Mini?78:642;
            var bounds=SystemParameters.WorkArea;
            double scale=Math.Min(1,Math.Min((bounds.Height-4)/(h+24),(bounds.Width-4)/(w+24)));
            Frame.Width=w+24;Frame.Height=h+24;
            Frame.LayoutTransform=new ScaleTransform(scale,scale);
            Width=Frame.Width*scale;Height=Frame.Height*scale;
            Topmost=s.Mini;
            if(!initialized){
                Left=s.PanelX??(bounds.Right-Width-42);Top=s.PanelY??(bounds.Top+(bounds.Height-Height)*.46);
                initialized=true;
            }
            var screen=SafeArea();
            Left=Math.Max(screen.Left-8,Math.Min(screen.Right-Width+8,Left));Top=Math.Max(screen.Top-8,Math.Min(screen.Bottom-Height+8,Top));
        }
        Rect SafeArea()
        {
            if(!double.IsNaN(Left)&&!double.IsNaN(Top)){
                var desk=new PetDesktop();
                if(PresentationSource.FromVisual(this)!=null)desk.ReadScale(this);
                return desk.Where(new Point(Left+Width/2,Top+Height/2));
            }
            return SystemParameters.WorkArea;
        }
        void DragPanel(object sender,MouseButtonEventArgs e)
        {
            if(e.LeftButton==MouseButtonState.Pressed){
                try{DragMove();}catch(InvalidOperationException){}
                s.PanelX=Left;s.PanelY=Top;host.Save();
            }
        }
        public void Reveal()
        {
            if(RequiredLocked){BringRequired(true);return;}
            returnAfterFight=false;
            if(!IsVisible){if(page==4&&sub==1&&!s.Mini)MarkRead();Build();Show();}else if(s.Mini){Mini();}
            if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;
            if(ShowActivated){Activate();Focus();}
            PromptNickname();
            ShowCompensation();
            if(page==6&&sub==1&&!s.Mini&&!modal)ObserveChat();
        }
        void Conceal(){Hide();host.Save();}
        public void Navigate(int p,int tab=0)
        {
            if(RequiredLocked){BringRequired(true);return;}
            if(p!=OrchardPage||page!=p)ClearOrchardView();
            page=p;sub=tab;offset=0;scroller=null;modal=false;
            if(page==1){choice=null;onlyOwned=onlyLatest=scrollToChoice=false;rankFilter=-1;}
            if(page==2){prizes=null;slots.Clear();if(tab==1)PickRank();}
            if(page==3)giftIndex=-1;
            if(page==4&&tab==1)MarkRead();
            Build();
        }
        void Mini(){s.Mini=!s.Mini;Build();host.Save();PromptNickname();}
        internal void Build(bool restore=false)
        {
            if(drawing)return;
            drawing=true;
            try{
                if(root!=null){root.IsEnabled=true;}
                if(restore&&scroller!=null)offset=scroller.VerticalOffset;else if(!restore)offset=0;
                StopOrchard();ResetArenaView();ResetChatView();
                scroller=null;homeCat=null;homeCount=homeAll=miniTotal=homeProgress=homeLevel=drawBalance=drawGap=null;
                homeBar=null;modal=false;mask=null;pending=false;
                Frame.Children.Clear();
                if(RequiredLocked){RequiredPage();return;}
                LayoutWindow();
                double w=Frame.Width-24,h=Frame.Height-24;
                Box(Frame,12,12,w,h,Paper,s.Mini?22:24,"#DBE5DD").Effect=Shadow(18,2,.20);
                root=A(Frame,C(w,h),12,12);
                if(s.Mini){Compact();return;}
                var bar=Box(root,6,3,w-12,52,"#01000000",20);bar.MouseLeftButtonDown+=DragPanel;
                A(root,new Artwork(32,32,100,100,Art.Logo),19,12);
                L(root,"老吴的猫",59,16,17,Ink,true);
                ChatShortcut();
                IconButton(root,275,11,34,"bell","版本与公告",()=>Navigate(4,1),null,Ink,18);
                newsDot=Box(root,298,16,7,7,Orange,4);newsDot.IsHitTestVisible=false;
                newsDot.Visibility=Unread?Visibility.Visible:Visibility.Collapsed;
                IconButton(root,312,11,34,"mini","迷你计数窗",Mini,null,Ink,18);
                Box(root,354,20,1,16,"#D7DFD9",0);
                IconButton(root,360,11,34,"min","最小化",()=>WindowState=WindowState.Minimized);
                IconButton(root,396,11,34,"close","隐藏到托盘",Conceal);
                Box(root,1,573,442,68,White,22);
                Box(root,1,573,442,30,White,0);
                Box(root,1,573,442,1,Faint,0);
                for(int pos=0;pos<NavOrder.Length;pos++){
                    int k=NavOrder[pos];double x=2+55*pos+(pos>=4?1:0);
                    if(k==OrchardPage){OrchardNavButton(x);continue;}
                    if(k==CardShortcut){CardNavButton(x);continue;}
                    bool on=page==k;
                    var nav=C(54,56);
                    if(on)Box(nav,5,1,44,29,Mint,15);
                    I(nav,navIcons[k],16.5,5,21,on?Ink:Sub);
                    L(nav,navNames[k],0,32,12,on?Ink:Sub,on,54,true);
                    bool badge=k==1&&s.NewItems.Any(id=>Catalog.Find(id)!=null&&Catalog.Find(id).Group!=5)
                        ||k==3&&s.NewItems.Any(id=>id.StartsWith("g"))||k==5&&ArenaLive&&!on;
                    if(badge)Box(nav,39,4,7,7,Orange,4);
                    Tile(root,x,581,nav,navNames[k],()=>Navigate(k),null);
                }
                body=A(root,C(W,H),20,57);
                switch(page){
                    case 0: HomePage();break;case 1: Closet();break;
                    case 2: Games();break;case 3: Album();break;
                    case 4: if(sub==1)NewsPage();else Settings();break;
                    case 5: ArenaPage();break;
                    case 6: ChatPage();break;
                    case OrchardPage: OrchardDraw();break;
                }
            }finally{drawing=false;}
        }
        void CardNavButton(double x)
        {
            var nav=C(54,56);
            Box(nav,1,1,52,54,"#EFA03F",17);
            Box(nav,1,0,52,53,Gold,17,"#F1B34C").Background=Art.Fade("#FFEBA3","#FFBE50",90);
            A(nav,new Artwork(44,31,44,31,d=>{
                d.PushTransform(new RotateTransform(-16,17,17));
                Art.Box(d,8,5,17,22,3.5,Felt,Ink,1.3);
                Pip(d,3,16.5,15,10,White);
                d.Pop();
                d.PushTransform(new RotateTransform(12,27,17));
                Art.Box(d,18,4,17,23,3.5,White,Ink,1.45);
                Pip(d,2,26.5,15.5,11,"#DF5235");
                d.Pop();
                Art.Shape(d,"M39 2 Q39 6 43 6 Q39 6 39 10 Q39 6 35 6 Q39 6 39 2",White);
            }),5,1);
            L(nav,"棋牌",0,30,13,Ink,true,54,true);
            Tile(root,x,579,nav,"棋牌",OpenCards,null,17).ToolTip="打开棋牌小窗 · 好友牌局、老虎机、赛马";
        }
        void Compact()
        {
            var bar=Box(root,1,1,276,76,Mint,21);bar.MouseLeftButtonDown+=DragPanel;
            homeCat=PetArt(root,5,0,78,s);homeCat.IsHitTestVisible=false;
            Box(root,88,13,6,6,host.CounterUnavailable?Alert:Green,3);
            L(root,"今日敲键",100,7,11,Green,true);
            miniTotal=Num(root,"",86,19,27);
            SetCount(miniTotal,s.Today,96,27);
            L(root,host.CounterUnavailable?"计数不可用":"退出桌宠即停止",88,54,10.5,host.CounterUnavailable?Alert:Green);
            IconButton(root,187,20,35,"mini","展开小窗",Mini,White);
            chatDot=Box(root,214,20,8,8,Orange,4);
            chatDot.IsHitTestVisible=false;RefreshChatBadge();
            IconButton(root,229,20,35,"close","隐藏到托盘",Conceal);
        }
        public void FromPet()
        {
            if(host.Closed||RequiredLocked||drawing||pending||!IsVisible||modal)return;
            if(page==OrchardPage&&!s.Mini){
                if(newsDot!=null)newsDot.Visibility=Unread?Visibility.Visible:Visibility.Collapsed;
                return;
            }
            // Background refreshes must not disrupt composition in the chat box.
            if(page==6&&!s.Mini&&sub==1){
                if(newsDot!=null)newsDot.Visibility=Unread?Visibility.Visible:Visibility.Collapsed;
                ChatStatus();return;
            }
            pending=true;Dispatcher.BeginInvoke(new Action(delegate{pending=false;if(IsVisible&&!RequiredLocked&&!modal&&!host.Closed&&!(page==6&&!s.Mini&&sub==1))Build(true);}),DispatcherPriority.Background);
        }
        public void OnCount(bool ticket,Item gift)
        {
            if(RequiredLocked||!IsVisible||WindowState==WindowState.Minimized)return;
            if(!s.Paused&&homeCat!=null){homeCat.Dress(s,s.Total%2==0?26:27);pawTimer.Stop();pawTimer.Start();}
            if(miniTotal!=null)SetCount(miniTotal,s.Today,96,27);
            if(homeCount!=null)UpdateHome();
            if(page==5&&!s.Mini)RefreshPower();
            if(page==3&&sub==1&&!modal&&!s.Mini)UpdateJournal();
            if(drawBalance!=null){drawBalance.Text=Short(s.Tickets);drawGap.Text=TicketGap();}
            if((ticket||gift!=null)&&!modal&&!s.Mini){
                bool refresh=page==3||page==2&&sub==0&&prizes==null;
                if(refresh)FromPet();
                if(s.UnlockAlert){
                    string notice=gift!=null?"解锁礼物  ·  "+gift.Name+(ticket?"  ·  抽奖券 +1":""):"获得 1 张抽奖券";
                    // A refresh rebuilds the frame. Queue the notice after it so a
                    // simultaneous ticket and gift remain visible together.
                    if(refresh)Dispatcher.BeginInvoke(new Action(delegate{
                        if(IsVisible&&!host.Closed&&!modal&&!s.Mini&&s.UnlockAlert)Toast(notice);
                    }),DispatcherPriority.Background);
                    else Toast(notice);
                }
            }
        }
        internal void Toast(string note)
        {
            if(!IsVisible)return;
            if(message!=null)Frame.Children.Remove(message);
            var t=Txt(note,12,White,true);t.TextWrapping=TextWrapping.Wrap;t.MaxWidth=s.Mini?220:360;
            message=new Border{Background=Art.B(Ink),Padding=new Thickness(16,10,16,10),CornerRadius=new CornerRadius(16),Child=t,IsHitTestVisible=false,Effect=Shadow()};
            message.Measure(new Size(400,180));A(Frame,message,(Frame.Width-message.DesiredSize.Width)/2,Frame.Height-(s.Mini?26:98)-message.DesiredSize.Height);
            messageTimer.Stop();messageTimer.Start();
        }
        Canvas Dialog(string title,double height)
        {
            if(mask!=null)root.Children.Remove(mask);
            foreach(FrameworkElement e in root.Children)e.IsEnabled=false;
            mask=A(root,C(444,642),0,0);modal=true;
            var cover=Box(mask,0,0,444,642,"#65092825",24);cover.MouseLeftButtonDown+=delegate{Dismiss();};
            double y=(642-height)/2;
            Box(mask,26,y,392,height,Paper,22).Effect=Shadow();
            var c=A(mask,C(392,height),26,y);c.Background=Brushes.Transparent;
            L(c,title,19,16,18,Ink,true);
            IconButton(c,342,11,34,"close","关闭",Dismiss);
            return c;
        }
        void Dismiss(){if(mask!=null)root.Children.Remove(mask);mask=null;modal=false;
            foreach(FrameworkElement e in root.Children)e.IsEnabled=true;
            if(rps!=null&&ViewingArena&&sub!=1)RpsChanged();}
        void Ask(string title,string note,string accept,Action yes)
        {
            var c=Dialog(title,218);
            Paragraph(c,note,20,59,352,13);
            B(c,20,159,125,40,"取消",Dismiss,Faint,Ink);
            B(c,155,159,217,40,accept,delegate{Dismiss();yes();});
        }
    }
}
