using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Automation;
using System.Windows.Media.Effects;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk:Window
    {
        const string Ink=Art.Ink,Green=Art.Green,Sub=Art.Sub,Paper=Art.Paper,White=Art.White,Mint=Art.Mint,Orange=Art.Orange,
            Faint="#E8EEE9",Alert="#BB5326",Peach="#FFE8D5",Soft="#EDF6F0";
        const int W=404,H=510;
        readonly Host host;
        readonly PetState s;
        int page,sub;
        bool modal,drawing;
        internal readonly Canvas Frame=new Canvas();
        internal Canvas root,body,mask;
        readonly DispatcherTimer messageTimer=new DispatcherTimer();
        readonly FontFamily font=new FontFamily("Microsoft YaHei UI, Microsoft YaHei, Segoe UI");
        Border message;
        readonly ControlTemplate control=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>
            <Border x:Name='surface' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='{Binding Tag, RelativeSource={RelativeSource TemplatedParent}}'>
                <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='surface' Property='Opacity' Value='.79'/></Trigger>
              <Trigger Property='IsPressed' Value='True'><Setter TargetName='surface' Property='Opacity' Value='.56'/></Trigger>
              <Trigger Property='IsEnabled' Value='False'><Setter TargetName='surface' Property='Opacity' Value='.48'/></Trigger>
            </ControlTemplate.Triggers></ControlTemplate>");
        const string Icons=@"home|M3 11 L12 3 21 11 V19 Q21 21 19 21 H15 V14 H9 V21 H5 Q3 21 3 19Z
closet|M8 3 L2 6 3 12 6 11 6 21 18 21 18 11 21 12 22 6 16 3 Q12 10 8 3Z
play|M5 14 A9 9 0 1 1 19 14 M5 14 H19 L21 21 H3Z M11 17 H13 M7 9 L8 9 M14 6 L15 6 M15 11 L16 11
duel|M12 2 L21 6 V11 Q21 18 12 22 Q3 18 3 11 V6Z M5 12 Q10 6 15.5 12 Q10 18 5 12Z M15.5 12 L18 9 V15Z M9 11.5 V12
gift|M3 8 H21 V12 H3Z M5 12 V21 H19 V12 M12 8 V21 M12 8 C1 8 6 -3 12 8 C18 -3 23 8 12 8
settings|M9 4 L10 2 H14 L15 4 18 5 20 5 22 9 20 11 V13 L22 15 20 19 17 18 15 20 14 22 H10 L9 20 6 18 4 19 2 15 4 13 V11 L2 9 4 5 6 5Z M8.5 12 A3.5 3.5 0 1 0 15.5 12 A3.5 3.5 0 1 0 8.5 12
chat|M6 18 H5 Q2 18 2 15 V7 Q2 4 5 4 H19 Q22 4 22 7 V15 Q22 18 19 18 H12 L6 22 Z M7 10 H7.2 M12 10 H12.2 M17 10 H17.2
bell|M4 17 Q6 14 6 10 A6 6 0 1 1 18 10 Q18 14 20 17Z M10 20 Q12 23 14 20 M12 2 V4
mini|M4 4 H20 Q22 4 22 6 V18 Q22 20 20 20 H4 Q2 20 2 18 V6 Q2 4 4 4Z M12 11 H19 V17 H12Z
close|M5 5 L19 19 M5 19 L19 5
min|M4 12 H20
back|M18 12 H5 M12 5 L5 12 12 19
right|M9 5 L16 12 9 19
heart|M12 21 C8 17 2 13 2 8 A5.4 5.4 0 0 1 12 6 A5.4 5.4 0 0 1 22 8 Q22 13 12 21Z
key|M3 5 H21 Q23 5 23 7 V17 Q23 19 21 19 H3 Q1 19 1 17 V7 Q1 5 3 5Z M5 9 H5.5 M9.5 9 H10 M14 9 H14.5 M18.5 9 H19 M5 12 H5.5 M9.5 12 H10 M14 12 H14.5 M18.5 12 H19 M8 15.5 H16
lock|M7 10 V7 A5 5 0 0 1 17 7 V10 M5 10 H19 V21 H5Z M12 14 V17
tick|M4 12 L10 18 20 6
book|M5 3 H19 V22 L12 17 5 22Z
plus|M12 4 V20 M4 12 H20
chart|M5 20 V12 M12 20 V4 M19 20 V8
ticket|M2 6 H22 V10 A2 2 0 1 0 22 14 V18 H2 V14 A2 2 0 1 0 2 10Z M15 6 V8 M15 11 V13 M15 16 V18
eye|M1 12 Q12 -4 23 12 Q12 28 1 12Z M9 12 A3 3 0 1 0 15 12 A3 3 0 1 0 9 12
seek|M12 2 V6 M12 18 V22 M2 12 H6 M18 12 H22 M4 12 A8 8 0 1 1 20 12 A8 8 0 1 1 4 12 M11 12 H13
redo|M3 5 V11 H9 M4 10 A8.5 8.5 0 1 1 6 18
up|M6 15 L12 9 18 15
down|M6 9 L12 15 18 9
pause|M8 5 V19 M16 5 V19
start|M7 4 L20 12 7 20Z
info|M2 12 A10 10 0 1 1 22 12 A10 10 0 1 1 2 12 M12 11 V17 M12 7 V7.2";
        static readonly Dictionary<string,string> iconData=Icons.Split('\n').ToDictionary(l=>l.Split('|')[0],l=>l.Split('|')[1]);
        static T A<T>(Canvas c,T e,double x,double y) where T:FrameworkElement
        {
            Canvas.SetLeft(e,x);Canvas.SetTop(e,y);c.Children.Add(e);return e;
        }
        static Canvas C(double w,double h){return new Canvas{Width=w,Height=h};}
        static Border Box(Canvas c,double x,double y,double w,double h,string color,double r=14,string line=null)
        {
            return A(c,new Border{Background=Art.B(color),Width=w,Height=h,CornerRadius=new CornerRadius(r),
                BorderBrush=Art.B(line),BorderThickness=new Thickness(line==null?0:1)},x,y);
        }
        static TextBlock Txt(string label,double size,string color=Ink,bool bold=false){
            return new TextBlock{Text=label,FontSize=size,Foreground=Art.B(color),FontWeight=bold?FontWeights.Bold:FontWeights.Normal,IsHitTestVisible=false,TextTrimming=TextTrimming.CharacterEllipsis};
        }
        static TextBlock L(Canvas c,string text,double x,double y,double size=13,string color=Ink,bool bold=false,double w=0,bool center=false)
        {
            var t=Txt(text,size,color,bold);if(w>0)t.Width=w;
            if(center)t.TextAlignment=TextAlignment.Center;return A(c,t,x,y);
        }
        static TextBlock Paragraph(Canvas c,string text,double x,double y,double width,double size=13,string color=Sub)
        {
            var t=L(c,text,x,y,size,color,false,width);t.TextWrapping=TextWrapping.Wrap;t.LineHeight=size*1.6;return t;
        }
        static TextBlock Num(Canvas c,string text,double x,double y,double size,string color=Ink)
        {
            var t=L(c,text,x,y,size,color,true);t.FontFamily=new FontFamily("Segoe UI");return t;
        }
        static string F(long n){return n.ToString("N0",CultureInfo.InvariantCulture);}
        static string Short(long n){return n>=1000000?(n/10000.0).ToString("0.#")+"万":F(n);}
        static Artwork Symbol(string name,double size,string color=Ink,bool fill=false)
        {
            return new Artwork(size,size,24,24,d=>Art.Shape(d,iconData[name],fill?color:null,color,1.85));
        }
        static Artwork I(Canvas c,string name,double x,double y,double size=18,string color=Ink,bool fill=false)
        {return A(c,Symbol(name,size,color,fill),x,y);}
        Button B(Canvas c,double x,double y,double w,double h,string label,Action click,string bg=Ink,string fg=White,double r=11,double size=13,bool bold=true)
        {
            var b=new Button{Content=Txt(label,size,fg,bold),Background=Art.B(bg)??Brushes.Transparent,Width=w,Height=h,Template=control,Tag=new CornerRadius(r),Cursor=Cursors.Hand,Padding=new Thickness(0),BorderThickness=new Thickness(0)};
            AutomationProperties.SetName(b,label);b.Click+=delegate{if(!drawing)click();};return A(c,b,x,y);
        }
        Button IconButton(Canvas c,double x,double y,double size,string name,string hint,Action action,string bg=null,string color=Ink,double ico=17)
        {
            var b=B(c,x,y,size,size,hint,action,bg,color,size/2);b.Content=Symbol(name,ico,color);b.ToolTip=hint;return b;
        }
        Button Tile(Canvas c,double x,double y,Canvas content,string hint,Action click,string bg=White,double radius=14,string edge=null)
        {
            var b=B(c,x,y,content.Width,content.Height,hint,click,bg,Ink,radius);
            b.Content=content;
            if(edge!=null){b.BorderBrush=Art.B(edge);b.BorderThickness=new Thickness(1.5);}
            return b;
        }
        static Border Bar(Canvas c,double x,double y,double width,double h,double value,string fg=Green,string bg=Faint)
        {
            Box(c,x,y,width,h,bg,h*.5);
            return Box(c,x,y,Math.Max(0,Math.Min(1,value))*width,h,fg,h*.5);
        }
        static void Chip(Canvas c,double x,double y,double w,string title,string bg,string fg)
        {
            Box(c,x,y,w,21,bg,10.5);L(c,title,x,y+2.5,11,fg,true,w,true);
        }
        static void Rarity(Canvas c,Item it,double x,double y,double w=41)
        {
            Chip(c,x,y,w,it.Tier,Item.Wash[it.Rank],Item.Inks[it.Rank]);
        }
        static FrameworkElement Picture(Item it,double size)
        {
            if(it.Group==0){
                var cat=new CatVisual{Width=size,Height=size,Still=true,IsHitTestVisible=false};cat.Pose(it.Id,5,false,"","","");return cat;
            }
            return new Artwork(size,size,100,100,d=>{if(it.Group==5)Art.GiftIcon(d,it.Number);else Art.Decoration(d,it);});
        }
        static CatVisual PetArt(Canvas c,double x,double y,double size,Outfit outfit,int pose=5,bool still=false)
        {
            var cat=new CatVisual{Width=size,Height=size,Still=still};cat.Dress(outfit,pose);return A(c,cat,x,y);
        }
        void Segments(Canvas c,string[] labels,int selected,Action<int> change,double y=0,double width=W,double x=0)
        {
            Box(c,x,y,width,40,"#EAEFE9",13);
            double step=(width-8)/labels.Length;
            for(int i=0;i<labels.Length;i++){
                int j=i;B(c,x+4+i*step,y+4,step,32,labels[i],()=>change(j),i==selected?White:null,i==selected?Ink:Sub,10,13,i==selected);
            }
        }
        static DropShadowEffect Shadow(double blur=20,double depth=4,double opacity=.16)
        {
            return new DropShadowEffect{BlurRadius=blur,ShadowDepth=depth,Direction=270,Color=Art.B(Ink).Color,Opacity=opacity};
        }
        ScrollViewer scroller;
        double offset;
        Canvas Scroll(Canvas pageRoot,double y,double height,double total,bool restore=true,double width=W)
        {
            var list=C(width-8,Math.Max(total,height));
            var sc=new ScrollViewer{Content=list,Height=height,Width=width,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,PanningMode=PanningMode.VerticalOnly,Focusable=false};
            sc.Template=scrollTemplate;
            A(pageRoot,sc,0,y);
            if(restore){scroller=sc;sc.ScrollToVerticalOffset(offset);}
            return list;
        }
        static readonly ControlTemplate scrollTemplate=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ScrollViewer'>
            <Grid Background='Transparent'>
             <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
             <ScrollContentPresenter x:Name='PART_ScrollContentPresenter' Content='{TemplateBinding Content}' ContentTemplate='{TemplateBinding ContentTemplate}' CanContentScroll='False'/>
             <ScrollBar Grid.Column='1' Width='7' MinWidth='7' MaxWidth='7' x:Name='PART_VerticalScrollBar' Orientation='Vertical' Maximum='{TemplateBinding ScrollableHeight}' ViewportSize='{TemplateBinding ViewportHeight}' Value='{TemplateBinding VerticalOffset}' Visibility='{TemplateBinding ComputedVerticalScrollBarVisibility}'/>
            </Grid></ControlTemplate>");
        static Style ScrollStyle()
        {
            return (Style)XamlReader.Parse(@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ScrollBar'>
                <Setter Property='Width' Value='7'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ScrollBar'>
                <Track Width='7' x:Name='PART_Track' IsDirectionReversed='True' Orientation='Vertical'>
                <Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageUpCommand' Opacity='0'/></Track.DecreaseRepeatButton>
                <Track.IncreaseRepeatButton><RepeatButton Command='ScrollBar.PageDownCommand' Opacity='0'/></Track.IncreaseRepeatButton>
                <Track.Thumb><Thumb><Thumb.Template>
                <ControlTemplate TargetType='Thumb'><Border Background='#BACCC2' CornerRadius='3' Margin='2,1,0,1'/></ControlTemplate>
                </Thumb.Template></Thumb></Track.Thumb></Track></ControlTemplate></Setter.Value></Setter></Style>");
        }
    }
}
