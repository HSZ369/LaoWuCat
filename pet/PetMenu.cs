using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace LaoWuCat
{
    // Keep native menu semantics (outside click, keyboard, auto placement at
    // monitor edges), while drawing the rows in the same palette as the panel.
    internal sealed class PetMenu
    {
        private const string Windows = "M2,3 L22,3 22,21 2,21Z M2,9 L22,9 M9,9 L9,21";
        private const string Shirt = "M8 3 L3 5 1 11 5 12 6 10 6 21 18 21 18 10 19 12 23 11 21 5 16 3 Q12 10 8 3Z";
        private const string CatHead = "M4 10 L4 3 10 7 Q12 6 14 7 L20 3 20 10 Q25 21 12 21 Q-1 21 4 10Z M8 12 L8 13 M16 12 L16 13 M11 16 Q12 17 13 16";
        private const string Deck = "M10,5 L21,5 21,21 10,21 Z M15.5,9 L18,13 15.5,17 13,13 Z M7,18 L5,19 1,4 13,1 13,2";
        private const string Fish = "M2,12 C8,4 14,4 19,12 C14,20 8,20 2,12 Z M18,12 L23,7 23,17Z M8,11 L8,12";
        private const string Gift = "M2,8 L22,8 22,13 2,13Z M4,13 L4,21 20,21 20,13 M12,8 L12,21 M12,8 C-1,9 7,-5 12,8 C17,-5 25,9 12,8";
        private const string Pin = "M6,2 L18,2 M8,2 L8,10 4,14 4,15 20,15 20,14 16,10 16,2 M12,15 L12,23";
        private const string Location = "M12,22 C4,14 4,10 4,9 A8,8 0 1 1 20,9 C20,12 17,17 12,22 Z M9,9 A3,3 0 1 1 15,9 A3,3 0 1 1 9,9 Z";
        private const string Quiet = "M3,8 L7,8 13,3 13,21 7,16 3,16 Z M17,9 L23,15 M23,9 L17,15";
        private const string Exit = "M3,3 L21,21 M3,21 L21,3";
        private const string Size = "M3,10 L3,3 10,3 M3,3 L10,10 M14,14 L21,21 M14,21 L21,21 21,14";
        private const string Check = "M2,11 L9,18 22,5";
        private const string Moon = "M10,2 C-3,4 1,25 15,22 C18,21 21,19 22,15 C11,18 5,8 10,2Z";
        private const string Pointer = "M4,3 L10,22 13,13 22,10Z";
        private const string Dot = "M2,12 L7,12 M12,2 L12,7 M12,17 L12,22 M17,12 L22,12 M8,12 A4,4 0 1 1 16,12 A4,4 0 1 1 8,12Z";
        private const string Spark = "M12,1 Q13,11 23,12 Q13,13 12,23 Q11,13 1,12 Q11,11 12,1Z";
        private const string Chat = "M6,18 H5 Q2,18 2,15 V7 Q2,4 5,4 H19 Q22,4 22,7 V15 Q22,18 19,18 H12 L6,22 Z M6,10 H18 M6,14 H14";
        private const string Chart = "M4,14 L4,21 M12,9 L12,21 M20,3 L20,21";

        internal readonly ContextMenu Menu;
        private readonly PetState data;
        private readonly Action<string> run;
        private readonly ControlTemplate row;
        private readonly ControlTemplate divider;
        private readonly int[] sizes = { 72, 120, 180, 240, 320, 400, 480 };
        private const string Preamble =
            @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
              xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' ";
        private const string Panel =
            @"<Border MaxHeight='{TemplateBinding MaxHeight}' CornerRadius='16' BorderThickness='1' BorderBrush='#E3EAE6' Background='White' Padding='6' Margin='6'>
              <Border.Effect><DropShadowEffect BlurRadius='9' Direction='270' ShadowDepth='2' Color='#173F39' Opacity='0.21'/></Border.Effect>
              <ScrollViewer VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled' Focusable='False'>
                <ItemsPresenter KeyboardNavigation.DirectionalNavigation='Cycle'/>
              </ScrollViewer></Border>";

        internal PetMenu(PetState state, Action<string> action)
        {
            data = state;
            run = action;
            Menu = new ContextMenu
            {
                FontFamily = PetChrome.Typeface, Foreground = PetChrome.Ink, Background = Brushes.Transparent,
                HasDropShadow = false, Placement = PlacementMode.MousePoint,
                Template = (ControlTemplate)XamlReader.Parse(Preamble + "TargetType='ContextMenu'>" + Panel + "</ControlTemplate>")
            };
            divider = (ControlTemplate)XamlReader.Parse(Preamble +
              @"TargetType='Separator'><Border Height='1' Background='#EAF0EC' Margin='8,4'/></ControlTemplate>");
            row = (ControlTemplate)XamlReader.Parse(Preamble +
              @"TargetType='MenuItem'>
                 <Grid>
                  <Border x:Name='button' Background='Transparent' CornerRadius='9' Padding='11,0'>
                   <ContentPresenter ContentSource='Header' HorizontalAlignment='Stretch' VerticalAlignment='Center'/>
                  </Border>
                  <Popup x:Name='PART_Popup' Focusable='False' IsOpen='{Binding IsSubmenuOpen, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}'
                    Placement='Right' HorizontalOffset='-6' VerticalOffset='-8' AllowsTransparency='True' PopupAnimation='Fade'>" + Panel +
                 @"</Popup></Grid>
                <ControlTemplate.Triggers>
                 <Trigger Property='IsHighlighted' Value='True'><Setter TargetName='button' Property='Background' Value='#EAF8F0'/></Trigger>
                 <Trigger Property='IsSubmenuOpen' Value='True'><Setter TargetName='button' Property='Background' Value='#EAF8F0'/></Trigger>
                 <Trigger Property='IsEnabled' Value='False'><Setter TargetName='button' Property='Opacity' Value='.39'/></Trigger>
                </ControlTemplate.Triggers></ControlTemplate>");
        }

        private static TextBlock Text(string text, double size, Brush color)
        {
            return new TextBlock
            {
                FontFamily = PetChrome.Typeface, Text = text, Foreground = color,
                FontSize = size, VerticalAlignment = VerticalAlignment.Center
            };
        }

        private MenuItem Add(ItemsControl parent, string symbol, string title, string hint, string command, bool selected)
        {
            bool major = command == "panel" || symbol == CatHead || symbol == Shirt;
            var item = new MenuItem
            {
                Template = row, Height = major ? 39 : 33, Width = parent == Menu ? 237 : 181,
                // The submenu is a separate popup. Bound its scroll viewport
                // independently of the visible parent row's fixed height.
                MaxHeight = Math.Min(480, Menu.MaxHeight - 12),
                Cursor = Cursors.Hand, Focusable = true
            };
            var head = new DockPanel { LastChildFill = true };
            bool fill = symbol == PetChrome.Paw || symbol == PetChrome.Play;
            var path = PetChrome.Icon(symbol, 15, selected || major ? PetChrome.Tangerine : PetChrome.Ink, fill);
            path.Margin = new Thickness(0, 0, 10, 0);
            head.Children.Add(path);
            var value = Text(hint, 11, selected ? PetChrome.Ink : PetChrome.Quiet);
            DockPanel.SetDock(value, Dock.Right);
            head.Children.Add(value);
            var label = Text(title, major ? 14 : 13, PetChrome.Ink);
            label.FontWeight = major || selected ? FontWeights.SemiBold : FontWeights.Normal;
            head.Children.Add(label);
            item.Header = head;
            AutomationProperties.SetName(item, title + " " + hint);
            if (command != null) item.Click += delegate { run(command); };
            parent.Items.Add(item);
            return item;
        }

        private void Divider(ItemsControl target)
        {
            target.Items.Add(new Separator { Template = divider, Focusable = false, IsHitTestVisible = false });
        }

        private void Toggle(string glyph, string title, string command, bool value)
        {
            Add(Menu, glyph, title, value ? "已开启" : "已关闭", command, value);
        }

        internal void Tray(Rect area)
        {
            Menu.Items.Clear();
            Menu.MaxHeight=Math.Max(144,area.Height-22);
            Add(Menu,Windows,"打开小窗","老吴的猫","panel",false);
            Add(Menu,CatHead,"切换猫咪皮肤",Catalog.NameOf(data.Skin),"skins",false);
            Add(Menu,Spark,"新皮肤","上新 "+Season833.Skins.Length+" 款","new-skins",false);
            Add(Menu,Shirt,"装饰衣橱","试戴 · 搭配","closet",false);
            Divider(Menu);
            Add(Menu,PetChrome.Paw,"AI 对练","单机开打","practice",false);
            Add(Menu,Deck,"棋牌小窗","好友 / AI","cards",false);
            Add(Menu,Fish,"局域网对战",data.LanEnabled?"在线好友":"邀请对战","duel",false);
            Add(Menu,Chat,"好友消息",data.UnreadChatCount>0?data.UnreadChatCount+" 条未读":"局域网私聊","chat",data.UnreadChatCount>0);
            Add(Menu,Chart,"敲键排行榜","日 · 周 · 总","rank",false);
            Add(Menu,Spark,"扭蛋抽奖",data.Tickets+" 张券","draw",false);
            Add(Menu,Gift,"皮肤熔炉","3 合 1","furnace",false);
            Add(Menu,Gift,"礼物图鉴",data.GiftCount()+" / "+Art.GiftNames.Length,"album",false);
            Divider(Menu);
            Add(Menu,Chart,"打字记录","今日 "+data.Today.ToString("N0")+" 次","journal",false);
            Add(Menu,PetChrome.Paw,data.Hidden?"显示桌宠":"隐藏桌宠","","toggle",false);
            Add(Menu,Location,"找回猫咪","屏幕右下角","home",false);
            Add(Menu,Size,"设置","大小 · 自启动","settings",false);
            Divider(Menu);
            Add(Menu,Exit,"退出桌宠","","quit",false);
        }

        internal void Build(Rect area)
        {
            Menu.Items.Clear();
            Menu.MaxHeight = Math.Max(144, area.Height - 20);
            Add(Menu, Windows, "打开小窗", "双击猫咪", "panel", false);
            var skins=Add(Menu,CatHead,"切换猫咪皮肤",Catalog.NameOf(data.Skin)+"  ›",null,false);
            Add(skins,Shirt,"进入皮肤衣橱","试穿","skins",false);
            Add(skins,Spark,"新皮肤","上新 "+Season833.Skins.Length+" 款","new-skins",false);
            Divider(skins);
            foreach(var cat in Catalog.Cats.Where(data.Owns)
                .OrderByDescending(c=>c.Id==data.Skin).ThenByDescending(c=>c.IsFreeSkin).ThenByDescending(Season833.Latest).ThenByDescending(c=>c.IsNewCat))
            {
                bool worn=data.Skin==cat.Id;
                Add(skins,worn?Check:CatHead,cat.Name,worn?"当前":cat.IsFreeSkin?"免费":"×"+data.Qty(cat.Id),"skin:"+cat.Id,worn);
            }
            Add(Menu,Shirt,"装饰衣橱","试戴 · 搭配","closet",false);
            Add(Menu,PetChrome.Paw,"AI 对练","单机开打","practice",false);
            Add(Menu,Deck,"棋牌小窗","好友 / AI","cards",false);
            Add(Menu,Fish,"局域网对战",data.LanEnabled?"在线好友":"邀请对战","duel",false);
            Add(Menu,Chat,"好友消息",data.UnreadChatCount>0?data.UnreadChatCount+" 条未读":"局域网私聊","chat",data.UnreadChatCount>0);
            Add(Menu,Chart,"敲键排行榜","日 · 周 · 总","rank",false);
            Add(Menu,Spark,"扭蛋抽奖",data.Tickets+" 张券","draw",false);
            Add(Menu,Gift,"皮肤熔炉","3 合 1","furnace",false);
            Divider(Menu);
            Add(Menu, Fish, "喂小鱼干", "好感 +5", "feed", false);
            Add(Menu, PetChrome.Heart, "摸摸头", "长按  +3", "pat", false);
            Add(Menu, Gift, "礼物图鉴", data.GiftCount() + " / " + Art.GiftNames.Length + "    打开", "album", false);
            Add(Menu, Spark, "去找礼物", "经典 4 款", "gift", false);

            var play = Add(Menu, PetChrome.Paw, "陪它玩", "›", null, false);
            Add(play, Dot, "追小红点", "20 秒", "laser", false);
            Add(play, Pointer, "跟随鼠标", "30 秒", "follow", false);
            Add(play, Moon, "睡个懒觉", "1 分钟", "sleep", false);
            Add(play, PetChrome.Paw, "走一走", "", "walk", false);
            Add(play, Spark, "吴一把？", "彩蛋", "ask", false);
            Add(play, Location, "停在这里", "", "rest", false);

            Divider(Menu);
            var scale = Add(Menu, Size, "桌宠大小", data.Size + " px    ›", null, false);
            foreach (int s in sizes)
            {
                bool active = data.Size == s;
                string name = s == PetLayout.DefaultSize ? "还原默认" : s == 72 ? "迷你" :
                    s == 120 ? "小巧" : s == 240 ? "舒展" : s == 320 ? "大号" :
                    s == 400 ? "特大" : "最大";
                Add(scale, active ? Check : Size, name, s + " px", "size" + s, active);
            }
            scale.ToolTip = "按住 Ctrl，滚动鼠标滚轮缩放";
            Add(Menu, data.Paused ? PetChrome.Play : PetChrome.Pause, data.Paused ? "继续活动" : "暂停动作", "", "pause", data.Paused);
            Toggle(Location, "原地待着", "stay", data.Stay);
            Toggle(Chart, "显示计数牌", "counter", data.ShowCounter);
            Toggle(Quiet, "静音", "mute", data.Muted);
            Toggle(Pin, "始终置顶", "top", data.OnTop);
            Divider(Menu);
            Add(Menu, Exit, "退出桌宠", "", "quit", false);
        }
    }
}
