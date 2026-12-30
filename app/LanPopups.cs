using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace LaoWuCat
{
    // One small, independent window. An invitation must not depend on a visible
    // control panel or take keyboard focus away from another application.
    internal sealed partial class LanPopups : IDisposable
    {
        const string Ink=Art.Ink,Green=Art.Green,Sub=Art.Sub,White=Art.White;
        const double W=340;
        sealed class Card : Window
        {
            readonly PetDesktop screen=new PetDesktop();
            readonly Canvas surface=new Canvas();
            readonly Point anchor;
            internal readonly Canvas Body;
            internal DispatcherTimer AutoClose;
            bool queued;
            internal Card(string title,double h)
            {
                Title="老吴的猫 · "+title;
                WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
                WindowStartupLocation=WindowStartupLocation.Manual;
                AllowsTransparency=true;ShowActivated=false;ShowInTaskbar=false;
                Focusable=false;Topmost=true;Background=null;
#if TEST
                Opacity=0;
#endif
                FontFamily=new FontFamily("Microsoft YaHei UI, Microsoft YaHei, Segoe UI");
                surface.Width=W+24;surface.Height=h+24;
                var back=Box(surface,12,12,W,h,20,"#FFFEFB");
                back.Effect=new DropShadowEffect{Color=Art.B(Ink).Color,BlurRadius=16,ShadowDepth=3,Opacity=.23,Direction=270};
                back.BorderBrush=Art.B("#DDE8DE");back.BorderThickness=new Thickness(1);
                Body=At(surface,new Canvas{Width=W,Height=h},12,12);
                Content=surface;
                var area=screen.Current();
                anchor=new Point(area.Left+area.Width/2,area.Top+area.Height/2);
                Fit();
            }
            void Fit()
            {
                queued=false;
                screen.ReadScale(this);
                var area=screen.Where(anchor);
                double scale=Math.Min(1,Math.Min(area.Width/surface.Width,area.Height/surface.Height));
                surface.LayoutTransform=new ScaleTransform(scale,scale);
                Width=surface.Width*scale;Height=surface.Height*scale;
                Left=area.Right-Width;Top=area.Bottom-Height;
            }
            protected override void OnSourceInitialized(EventArgs e)
            {
                base.OnSourceInitialized(e);
                PetDesktop.Configure(this,false);
                var source=PresentationSource.FromVisual(this) as HwndSource;
                if(source!=null)source.AddHook(Messages);
                Fit();
            }
            IntPtr Messages(IntPtr handle,int message,IntPtr w,IntPtr l,ref bool handled)
            {
                if(message==0x21){handled=true;return new IntPtr(3);} // MA_NOACTIVATE, still deliver the click
                if(!queued&&IsVisible&&(message==0x7e||message==0x2e0||message==0x1a)){
                    queued=true;
                    Dispatcher.BeginInvoke(new Action(()=>{if(IsVisible)Fit();}));
                }
                return IntPtr.Zero;
            }
        }

        Card card;
        Action<bool> answer;
        bool disposed;
        internal bool HasInvite {get{return answer!=null;}}
        internal bool HasRank {get;private set;}
#if TEST
        internal Window VisiblePopup {get{return card;}}
#endif
        void ClearPopup()
        {
            card=null;answer=null;HasRank=false;HasRelease=false;ChatPeerId=null;
        }
        void Close(bool? result)
        {
            var old=card;
            if(old==null)return;
            var reply=answer;
            // Clear state first. A reply may immediately open the next window.
            ClearPopup();
            old.Close();
            if(reply!=null&&result.HasValue)reply(result.Value);
        }
        internal void HideAll(){Close(null);}
        internal void HideInvite(){if(HasInvite)Close(null);}
        internal void HideRank(){if(HasRank)Close(null);}
        public void Dispose(){disposed=true;Close(null);}
        void Present(Card view,int seconds,Action<bool> reply=null)
        {
            card=view;answer=reply;
            var quit=ButtonAt(view.Body,W-42,view.Body.Height<100?(view.Body.Height-30)/2:10,30,30,
                "关闭",()=>Close(false),null,Sub);
            quit.Content=new Artwork(16,16,16,16,d=>Art.Shape(d,"M3 3 L13 13 M13 3 L3 13",null,Sub,1.7));
            if(reply!=null)quit.ToolTip="关闭并拒绝";
            // Consecutive messages from one sender refresh the same native
            // window, without registering another timer or another close hook.
            if(view.AutoClose!=null){
                view.AutoClose.Stop();view.AutoClose.Start();
                return;
            }
            DispatcherTimer timer=null;
            if(seconds>0){
                timer=view.AutoClose=new DispatcherTimer{Interval=TimeSpan.FromSeconds(seconds)};
                timer.Tick+=delegate{timer.Stop();if(card==view)Close(null);};
            }
            view.Closed+=delegate{
                if(timer!=null)timer.Stop();
                if(view!=card)return;
                ClearPopup();
                if(reply!=null)reply(false);
            };
            view.Show();
            if(view==card&&timer!=null)timer.Start();
        }

        static T At<T>(Canvas c,T element,double x,double y) where T:FrameworkElement
        {
            Canvas.SetLeft(element,x);Canvas.SetTop(element,y);c.Children.Add(element);return element;
        }
        static Border Box(Canvas c,double x,double y,double w,double h,double r,string fill)
        {
            return At(c,new Border{Width=w,Height=h,Background=Art.B(fill),CornerRadius=new CornerRadius(r)},x,y);
        }
        static TextBlock Text(Canvas c,string text,double x,double y,double w,double size,string ink=Ink,
            bool bold=false,TextAlignment align=TextAlignment.Left)
        {
            return At(c,new TextBlock{Text=text,Width=w,FontSize=size,Foreground=Art.B(ink),TextAlignment=align,
                TextTrimming=TextTrimming.CharacterEllipsis,FontWeight=bold?FontWeights.Bold:FontWeights.Normal},x,y);
        }
        static readonly ControlTemplate Template=(ControlTemplate)XamlReader.Parse(@"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>
              <Border Background='{TemplateBinding Background}' CornerRadius='10'>
                <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
              </Border>
              <ControlTemplate.Triggers>
                <Trigger Property='IsMouseOver' Value='True'><Setter Property='Opacity' Value='.77'/></Trigger>
                <Trigger Property='IsPressed' Value='True'><Setter Property='Opacity' Value='.55'/></Trigger>
              </ControlTemplate.Triggers>
            </ControlTemplate>");
        Button ButtonAt(Canvas c,double x,double y,double w,double h,string title,Action command,string bg=Ink,string fg=White)
        {
            var owner=card;
            var b=new Button{Width=w,Height=h,Focusable=false,IsTabStop=false,Cursor=Cursors.Hand,Template=Template,
                Content=title,FontWeight=FontWeights.Bold,FontSize=13,Foreground=Art.B(fg),Background=Art.B(bg)??Brushes.Transparent};
            AutomationProperties.SetName(b,title);
            b.Click+=delegate{if(card==owner&&b.Parent==c)command();};
            return At(c,b,x,y);
        }
        static string NameOf(LanPlayer p)
        {
            var name=Leaderboard.CleanName(p.Name);
            return name.Length==0?"猫友":name;
        }
        static string ShortId(LanPlayer p)
        {
            string id=p.Id??"";
            return id.Length==0?"":"#"+id.Substring(0,Math.Min(4,id.Length)).ToUpperInvariant();
        }
        static double FitLine(Canvas c,TextBlock text,double x,double center,double maxWidth,double height,bool right)
        {
            text.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
            double width=Math.Min(maxWidth,Math.Ceiling(text.DesiredSize.Width)+1);
            double left=right?x-width:x;
            At(c,new Viewbox{Width=width,Height=height,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly,
                Child=text},left,center-height/2);
            return left;
        }
        static void Portrait(Canvas c,LanPlayer p,double x,double y,double size,string fill)
        {
            var item=Catalog.Find(p.Skin);
            var skin=item!=null&&item.Group==0?item.Id:"orange";
            var photo=Atlas.Sprite(CatVisual.Key(skin,5));
            var circle=At(c,new Canvas{Width=size,Height=size,Background=Art.B(fill),
                Clip=new EllipseGeometry(new Rect(0,0,size,size))},x,y);
            double w=Math.Min(size*1.08,size*1.65*photo.PixelWidth/photo.PixelHeight);
            var image=At(circle,new Image{Source=photo,Width=w},(size-w)/2,size*.075);
            RenderOptions.SetBitmapScalingMode(image,BitmapScalingMode.HighQuality);
        }
        static void Header(Canvas c,string title,bool rank)
        {
            At(c,new Artwork(26,26,100,100,d=>{
                if(!rank){Art.Logo(d);return;}
                Art.Shape(d,"M24 21 H6 Q8 54 34 51 M76 21 H94 Q92 54 66 51",null,"#CB742C",6);
                Art.Shape(d,"M44 57 H56 V78 H70 L76 89 H24 L30 78 H44Z","#F39E40","#A95C27",4);
                Art.Shape(d,"M20 11 H80 Q79 66 50 66 Q21 66 20 11Z","#FFCF5B","#A95C27",4);
                Art.Shape(d,"M50 20 L55 31 67 32 58 41 60 52 50 46 40 52 42 41 33 32 45 31Z","#FFFADE");
            }),16,12);
            Text(c,title,50,12,234,16,Ink,true);
        }
        internal void ShowInvite(LanPlayer player,Action<bool> reply,bool rematch=false,bool rps=false,int cardKind=-1,int cardUnit=0)
        {
            if(reply==null)throw new ArgumentNullException("reply");
            if(disposed||HasInvite||player==null){reply(false);return;}
            Close(null);
            bool cards=CardRules.Valid(cardKind,cardUnit);
            card=new Card(cards?"棋牌邀请":rps?"猜拳邀请":"好友约战",224);
            var c=card.Body;
            Header(c,cards?"好友邀你玩"+CardRules.GameName(cardKind):rps?"好友邀你猜拳":rematch?"好友想再来一局":"好友约战",false);
            Box(c,16,48,308,84,15,null).Background=Art.Fade("#123E3A","#23795F",12);
            At(c,new Artwork(308,84,308,84,d=>{
                d.PushClip(new RectangleGeometry(new Rect(0,0,308,84),15,15));
                Art.Dot(d,46,42,50,50,"#1CFFFFFF","#2CFFFFFF",1.2);
                Art.Dot(d,46,42,39,39,"#1CFFFFFF");
                Art.Shape(d,"M190 93 Q245 47 326 58 V90Z","#1C94F6B3");
                Art.Shape(d,"M282 11 Q284 20 290 21 Q284 22 282 31 Q280 22 274 21 Q280 20 282 11Z","#FFDD81");
                Art.Shape(d,"M264 33 Q265 39 270 40 Q265 41 264 47 Q263 41 258 40 Q263 39 264 33Z","#BDEFCC");
                Art.Shape(d,"M107 47 H114 L108 54 H114 L103 66 105 57 H99Z","#FFDB76");
                d.Pop();
            }),16,48);
            Portrait(c,player,29,57,66,"#FFEAB8");
            FitLine(c,new TextBlock{Text=NameOf(player),FontFamily=card.FontFamily,Foreground=Art.B(White),
                FontSize=18,FontWeight=FontWeights.Bold},115,75,162,30,false);
            Text(c,cards?(cardUnit==0?"友谊局":"底注 "+(cardUnit>=10000?cardUnit/10000+"万":cardUnit.ToString(CultureInfo.InvariantCulture))):rps?"先得 3 分":"战力 "+player.Power.ToString(CultureInfo.InvariantCulture),135,94,74,13,"#FFEDAE",true);
            if(!string.IsNullOrEmpty(player.Id)){
                Box(c,208,98,1,12,0,"#55FFFFFF");
                Text(c,ShortId(player),221,94,90,13,"#C7F3D8",true);
            }
            Text(c,cards?(cardUnit==0?"友谊局不扣游戏币，入座后点准备开玩。":"入场费 "+CardRules.Fee(cardUnit).ToString("N0",CultureInfo.InvariantCulture)+(CardRules.Uncapped(cardKind)?" 币，入座后确认带入额。":" 币，入座后确认准备。")):rps?"每轮 5 秒，来不及选会由 AI 代出。":"同意后，两只猫会在桌面自动开打。",18,143,304,13,Sub);
            ButtonAt(c,16,172,104,36,"拒绝",()=>Close(false),"#EDF2EE",Ink);
            ButtonAt(c,130,172,194,36,"同意",()=>Close(true));
            Present(card,0,reply);
        }
        static double Amount(Canvas c,long n,double y,string ink)
        {
            var number=new TextBlock{Text=n.ToString("N0",CultureInfo.InvariantCulture),FontFamily=new FontFamily("Segoe UI"),
                Foreground=Art.B(ink),FontSize=15,FontWeight=FontWeights.Bold};
            Text(c,"次",288,y-8,17,11,Sub);
            return FitLine(c,number,282,y,118,23,true);
        }
        static void RankLines(Canvas list,RankRow[] rows,string myId)
        {
            var ordered=(rows??new RankRow[0]).Where(r=>r!=null&&r.Player!=null).ToArray();
            for(int i=0;i<Math.Min(3,ordered.Length);i++){
                var row=ordered[i];
                double cy=20+i*41;
                int medal=Math.Max(0,Math.Min(2,row.Place-1));
                string fill=new[]{"#FFE6A8","#E4ECEF","#FBE0CE"}[medal];
                string ink=new[]{"#885516","#48656F","#96542C"}[medal];
                Box(list,5,cy-10,21,21,8,fill);
                Text(list,row.Place.ToString(),5,cy-8,21,12,ink,true,TextAlignment.Center);
                Portrait(list,row.Player,36,cy-15,30,"#E9F2E9");
                double left=Amount(list,row.Count,cy,Ink);
                string name=NameOf(row.Player);
                Text(list,name,76,cy-9,left-85,13,row.Player.Id==myId?Green:Ink,true).ToolTip=name+"  "+ShortId(row.Player);
                if(i<2&&i+1<ordered.Length)Box(list,76,cy+20,225,1,0,"#EEF1EA");
            }
            if(ordered.Length==0)Text(list,"暂无敲键记录",0,47,308,14,Sub,false,TextAlignment.Center);
            else if(ordered.Length==1)Text(list,"好友上线后，就能一起比拼手速了",0,76,308,12,Sub,false,TextAlignment.Center);
            var mine=ordered.FirstOrDefault(r=>r.Player.Id==myId);
            Box(list,0,129,308,39,11,"#E1F5E9");
            Text(list,"我的名次",12,139,62,12,Green,true);
            Text(list,mine==null?"暂未上榜":"第 "+mine.Place+" 名",76,138,94,13,Ink,true);
            if(mine!=null)Amount(list,mine.Count,148,Green);
        }
        internal void ShowRank(string myId,Func<int,RankRow[]> rows,Action<int> open)
        {
            if(disposed||HasInvite)return;
            Close(null);
            var view=card=new Card("敲键排行榜",322);
            var c=card.Body;
            Header(c,"敲键排行榜",true);
            Box(c,16,48,308,34,12,"#EAF0EB");
            var list=At(c,new Canvas{Width=308,Height=168},16,88);
            int current=0;
            var tabs=new Button[3];
            Action update=()=>{
                var latest=rows(current);
                if(card!=view)return;
                list.Children.Clear();
                RankLines(list,latest,myId);
            };
            Action<int> select=tab=>{
                current=tab;
                for(int j=0;j<tabs.Length;j++){
                    tabs[j].Background=j==tab?Art.B(White):Brushes.Transparent;
                    tabs[j].Foreground=Art.B(j==tab?Ink:Sub);
                }
                update();
            };
            for(int i=0;i<3;i++){
                int tab=i;
                tabs[i]=ButtonAt(c,20+100*i,51,100,28,new[]{"日榜","周榜","总榜"}[i],()=>select(tab));
            }
            select(0);
            if(card!=view)return;
            ButtonAt(c,16,268,308,38,"查看完整排行榜",()=>{Close(null);open(current);});
            var refresh=new DispatcherTimer(DispatcherPriority.Background,view.Dispatcher){Interval=TimeSpan.FromMilliseconds(1500)};
            refresh.Tick+=delegate{if(view==card)update();};
            view.Closed+=delegate{refresh.Stop();};
            HasRank=true;
            Present(view,20);
            if(view==card)refresh.Start();
        }
        internal void Message(string text)
        {
            if(disposed||HasInvite||HasRank||HasRelease||HasChat||string.IsNullOrWhiteSpace(text))return;
            Close(null);
            card=new Card("联机提醒",72);
            var c=card.Body;
            At(c,new Artwork(32,32,100,100,Art.Logo),16,20);
            var t=Text(c,text,60,0,234,13,Ink,true);
            t.TextWrapping=TextWrapping.Wrap;t.MaxHeight=44;t.LineHeight=20;
            t.Measure(new Size(t.Width,44));Canvas.SetTop(t,(72-t.DesiredSize.Height)/2);
            Present(card,4);
        }
    }
}
