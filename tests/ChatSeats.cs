#if TEST
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Checks
    {
        // One hidden client per process. Only empty stage markers are shared
        // via disk. All messages and receipts must use the loopback service.
        internal static void ChatSeat(string[] args)
        {
            if((args.Length!=5&&(args.Length!=6||args[5]!="round"))||(args[1]!="host"&&args[1]!="guest")||args[4].Length<1||args[4].Length>48||
                !args[4].All(c=>c>='a'&&c<='z'||c>='A'&&c<='Z'||c>='0'&&c<='9'))
                throw new ArgumentException("chat-seat host|guest localPort remotePort batch");
            new ChatSeatRun().Run(args);
        }

        sealed class ChatSeatRun
        {
            const string Hello="忙完一起去楼下喝杯茶吗？",Answer="好呀，我刚好有空。",
                Meet="那一会儿在电梯口见？",Yes="好，我带上猫咪贴纸！🐱",
                Preview="我在电梯旁边等你，慢慢来。",
                Inactive="今天有新品，你想喝什么？",Draft="我想喝桂花乌龙",
                Lost="那我先替你排队。",NoReceipt="快轮到我们了。",
                First="我买了两杯桂花乌龙。",Second="一杯热的，一杯少冰。",
                Back="我回来了，给你留了个座位。";
            const string Travel="刚才你问周末去哪儿玩，我把上次散步的路线写给你啦。"+"\n"+
                "从地铁口出来往右拐，沿着小河慢慢走，过第一座石桥就能看见那家小面包店。早点去还有刚出炉的海盐卷，店门口有张长椅，可以坐着吃完再出发。"+"\n"+
                "面包店后面有条种满桂花的小路，走到尽头就是公园。湖边几棵大树底下常有猫咪晒太阳，记得上回那只白手套橘猫吗？它现在可喜欢撒娇了。我们带上相机，远远给它拍张照片就好。"+"\n"+
                "下午要是有空，就去桥头的旧书店坐坐。二楼靠窗的位置能看见整条河，旁边还有一排漫画。我借你的那本书也正好可以还给你。"+"\n"+
                "不赶时间的话，等太阳下山我们再坐公交车回来。"+"\n"+
                "要是碰上下雨，就改去隔壁的美术馆看展，附近新开的那家小店也值得试试。你觉得怎么样呢？🐱",
                Older="对了，公园里还有一片小花园。",
                Muted="门口的花店也开门啦。",
                AlertsOff="我还给你留了一张明信片。",
                DuringClear="明信片上画的就是那座石桥。",
                AutoDismiss="等你有空了再回我就好。",
                Stickers="那几张小猫贴纸太可爱了🤣🥰🥹",
                Share="给你留了一套，下次见面带给你🫠🫶🫡🤝";
            string root,role,peerId;
            Desk panel;
            LanPresence service;
            LanPopups cards;
            bool ordered=true,latestPreview=true;

            void Signal(string key){File.WriteAllBytes(Path.Combine(root,key+".ready"),new byte[0]);}
            void Wait(string key)
            {
                string path=Path.Combine(root,key+".ready");
                AwaitDuel(()=>File.Exists(path),"seat waiting for "+key,14000);
            }
            void Shot(Window window,string name)
            {
                Pump(90);
                var view=(FrameworkElement)window.Content;
                view.UpdateLayout();
                Capture(view,Path.Combine(root,role+"-"+name),(int)view.Width,(int)view.Height);
            }
            void Received(string text)
            {
                AwaitDuel(()=>ChatCopies(panel,text)==1,"one message in live thread",10000);
                Check(panel.UnreadChats==0&&!cards.HasChat,"active conversation has no extra alerts");
            }
            void Hide()
            {
                panel.TestChatActive=false;Click(panel,"隐藏到托盘");
                Check(!panel.IsVisible,"client remains in tray");
            }
            void Unread(int n)
            {
                AwaitDuel(()=>cards.HasChat&&cards.ChatPeerId==peerId&&panel.UnreadChats==n,
                    "unread and popup for the exact sender",12000);
            }
            void Compose()
            {
                var box=ChatEditor(panel);
                box.Text=new string('茶',301);
                Check(!ChatAction(panel,"发送")&&TextOn(panel,"消息太长"),"long text rejected without truncation");
                box.Text=Hello;
                // Send only routed events to this invisible WPF editor. Enter
                // confirms an IME candidate while composition is in progress.
                var input=new TextComposition(InputManager.Current,box,"茶");
                var keyboard=Keyboard.PrimaryDevice;
                box.RaiseEvent(new TextCompositionEventArgs(keyboard,input){RoutedEvent=TextCompositionManager.PreviewTextInputStartEvent});
                var enter=new KeyEventArgs(keyboard,PresentationSource.FromVisual(box),Environment.TickCount,Key.Enter)
                    {RoutedEvent=Keyboard.PreviewKeyDownEvent};
                box.RaiseEvent(enter);
                Check(!enter.Handled&&box.Text==Hello&&ChatCopies(panel,Hello)==0,"IME confirmation must not submit");
                box.RaiseEvent(new TextCompositionEventArgs(keyboard,input){RoutedEvent=TextCompositionManager.PreviewTextInputEvent});
                ChatSend(panel,Hello);
            }
            void ExpectTimeout(string body)
            {
                service.TestChatTimeout(1450);
                ChatEditor(panel).Text=body;Click(panel,"发送");
                Check(TextOn(panel,"发送中"),"pending receipt");
                AwaitDuel(()=>TextOn(panel,"未确认")&&ChatAction(panel,"重试"),"recoverable timeout",4500);
                Check(ChatCopies(panel,body)==1,"one unconfirmed bubble");
                service.TestChatTimeout(6000);
            }
            void Retry(string body)
            {
                int before=Elements<TextBlock>(panel).Count(t=>t.Text=="已送达");
                Click(panel,"重试");
                AwaitDuel(()=>Elements<TextBlock>(panel).Count(t=>t.Text=="已送达")==before+1,"confirmed after retry");
                Check(ChatCopies(panel,body)==1&&!TextOn(panel,"未确认")&&!ChatAction(panel,"重试"),"retry updates the original bubble");
            }
            void HostFlow()
            {
                panel.TestChatActive=true;
                Wait("guestHidden");Click(panel,"发消息 山竹");
                Compose();Received(Answer);ChatSend(panel,Meet);Received(Yes);
                Shot(panel,"conversation");
                Console.WriteLine("PASS IME candidate, Chinese roundtrip, emoji, active chat");
                Wait("preview");ChatSend(panel,Preview);
                Wait("inactive");ChatSend(panel,Inactive);
                Wait("drop");
                service.TestChatWire=packet=>null;
                ExpectTimeout(Lost);Shot(panel,"retry");
                service.TestChatWire=null;
                Signal("dropped");Wait("retry");Retry(Lost);
                Wait("noAck");ExpectTimeout(NoReceipt);
                Signal("timedOut");Wait("ackReady");Retry(NoReceipt);Signal("retried");
                Console.WriteLine("PASS dropped message, dropped receipt and both manual retries");

                Wait("order");
                // Lose the first attempt, letting the second message land before
                // the first automatic retry. Do not alter any packet contents.
                int attempts=0;
                service.TestChatWire=packet=>++attempts==1?null:packet;
                int before=Elements<TextBlock>(panel).Count(t=>t.Text=="已送达");
                ChatEditor(panel).Text=First;Click(panel,"发送");
                ChatEditor(panel).Text=Second;Click(panel,"发送");
                AwaitDuel(()=>Elements<TextBlock>(panel).Count(t=>t.Text=="已送达")==before+2,"two late receipts");
                service.TestChatWire=null;
                Check(attempts>=3&&ChatCopies(panel,First)==1&&ChatCopies(panel,Second)==1,"one dropped attempt recovered");
                Shot(panel,"ordered");
                Signal("bothSent");Wait("observed");
                Wait("mini");ChatSend(panel,Travel);
                Wait("older");ChatSend(panel,Older);
                Wait("muted");ChatSend(panel,Muted);
                Wait("alertsOff");ChatSend(panel,AlertsOff);
                Wait("confirm");ChatSend(panel,DuringClear);
                Wait("autoDismiss");ChatSend(panel,AutoDismiss);Wait("expired");
                Wait("emoji");ChatSend(panel,Stickers);Received(Share);Wait("emojiDone");
                Console.WriteLine("PASS newer emoji preserved in received text and delivery receipts");
                Check(ChatCopies(panel,Travel)==1&&ChatCopies(panel,DuringClear)==1,"remote clear leaves sender's history intact");
                AwaitDuel(()=>!service.CanChat(peerId)&&TextOn(panel,"好友已下线"),"peer went offline",9000);
                Check(!ChatEditor(panel).IsEnabled&&!ChatAction(panel,"发送"),"no delivery to an offline peer");
                Hide();Signal("removed");
                AwaitDuel(()=>cards.HasChat&&panel.UnreadChats==1,"new session arrival",14000);
                string fresh=cards.ChatPeerId;
                Check(fresh!=peerId&&service.CanChat(fresh),"fresh session identity");
                ChatReply(panel,fresh,Back);
                Check(ChatCopies(panel,Hello)==0&&ChatCopies(panel,Second)==0,"same name never imports the earlier session");
                Click(panel,"返回消息列表");
                var rows=Elements<Button>(panel).Where(b=>AutomationProperties.GetName(b)=="打开会话 山竹").ToArray();
                Check(rows.Length==2&&Convert.ToString(rows[0].ToolTip).Contains("在线")&&
                    Convert.ToString(rows[1].ToolTip).Contains("已下线"),"newest conversation first despite matching names");
                Shot(panel,"sessions");Signal("done");
                Console.WriteLine("PASS offline status, separate namesake history, recency ordering");
            }
            void QuietArrival(string body)
            {
                AwaitDuel(()=>panel.UnreadChats==1,"muted message arrived");
                panel.SocialPulse(DateTime.Now);Pump(150);
                Check(!cards.HasChat&&!panel.IsVisible,"muting prevents a popup and keeps the window hidden");
                panel.Reveal();Click(panel,"好友消息");Click(panel,"打开会话 桂圆");
                Check(panel.UnreadChats==0&&ChatCopies(panel,body)==1,"opening the thread recovers a silent message");
            }
            void GuestExtras()
            {
                Check(Travel.Length==300,"exact multi-line input boundary with a trailing emoji");
                Click(panel,"迷你计数窗");Signal("mini");Unread(1);
                Check(panel.IsVisible&&ChatAction(panel,"展开小窗")&&!TextOn(panel,"散步的路线"),"mini stays compact and private");
                Shot(panel,"mini");Shot(cards.VisiblePopup,"long-preview");
                Click(cards.VisiblePopup,"回复");panel.TestChatActive=true;
                Check(panel.ChatTestPage(1)&&ChatCopies(panel,Travel)==1&&panel.UnreadChats==0,"reply expands mini and preserves all 300 units");
                var history=Elements<ScrollViewer>(panel).Single(s=>s.Content is StackPanel);
                var message=Elements<TextBlock>(panel).Single(t=>t.Text==Travel);
                Check(message.TextWrapping==TextWrapping.Wrap&&message.TextTrimming==TextTrimming.None&&message.ActualWidth<300&&
                    message.ActualHeight>history.ViewportHeight&&history.ScrollableHeight-history.VerticalOffset<8,
                    "full wrapped body scrolls to the final line");
                Shot(panel,"long-message");
                history.ScrollToTop();Pump(120);
                Check(history.VerticalOffset<1,"reading older messages");
                Signal("older");Unread(1);
                Check(history.VerticalOffset<1&&Elements<Button>(panel).Any(b=>AutomationProperties.GetName(b)=="查看新消息 ↓"&&b.IsVisible),
                    "incoming line preserves scrollback and offers a jump");
                Click(panel,"查看新消息 ↓");Received(Older);
                Check(history.ScrollableHeight-history.VerticalOffset<8,"jump returns to newest text");

                Click(panel,"会话设置");Click(panel,"此会话免打扰");
                Hide();Signal("muted");QuietArrival(Muted);
                Click(panel,"设置");Click(panel,"好友消息弹窗 已开启");
                Click(panel,"好友消息");Click(panel,"打开会话 桂圆");
                Click(panel,"会话设置");Click(panel,"恢复此会话提醒");
                panel.Close();Pump();
                Check(!panel.IsVisible&&panel.TestPresence==service,"closing client window keeps LAN alive");
                Signal("alertsOff");QuietArrival(AlertsOff);
                Click(panel,"设置");Click(panel,"好友消息弹窗 已关闭");panel.SocialPulse(DateTime.Now);
                Check(!cards.HasChat,"resuming notifications does not replay muted messages");
                Click(panel,"好友消息");Click(panel,"打开会话 桂圆");
                Click(panel,"会话设置");Click(panel,"清空此会话");
                Signal("confirm");AwaitDuel(()=>panel.UnreadChats==1,"incoming message during clear confirmation");
                Check(!cards.HasChat,"modal blocks competing popup");
                Click(panel,"确认清空");
                Check(ChatCopies(panel,DuringClear)==1&&ChatCopies(panel,Travel)==1,"stale confirmation cannot erase new messages");
                Click(panel,"会话设置");Click(panel,"清空此会话");Click(panel,"确认清空");
                panel.SocialPulse(DateTime.Now);
                Check(panel.ChatTestPage(0)&&panel.UnreadChats==0&&!cards.HasChat&&!ChatAction(panel,"打开会话 桂圆"),
                    "confirmed local clear removes history and pending badge");
                Hide();Signal("autoDismiss");Unread(1);
                AwaitDuel(()=>!cards.HasChat,"automatic dismissal",12500);
                panel.SocialPulse(DateTime.Now);Pump(160);
                Check(!cards.HasChat&&panel.UnreadChats==1,"expired notification stays dismissed with unread retained");
                Signal("expired");panel.Reveal();Click(panel,"好友消息");Click(panel,"打开会话 桂圆");
                Check(ChatCopies(panel,AutoDismiss)==1&&ChatCopies(panel,Travel)==0,"new message retained after earlier local clear");
                Console.WriteLine("PASS 300 units, mini, scrollback, muted and disabled alerts, user close, clear race, expiry");
                // Old .NET Unicode category tables do not yet know these emoji.
                // Verify the text in both editors, on the wire, and in the bubbles.
                panel.TestChatActive=true;Signal("emoji");Received(Stickers);ChatSend(panel,Share);
                Shot(panel,"new-emoji");Signal("emojiDone");
            }
            void GuestFlow()
            {
                Hide();Signal("guestHidden");Unread(1);
                var w=cards.VisiblePopup;CheckPopupWindow(w);
                Check(!panel.IsVisible&&!TextOn(w,"喝杯茶")&&!w.Title.Contains("喝杯茶")&&
                    Elements<FrameworkElement>(w).All(v=>!AutomationProperties.GetName(v).Contains("喝杯茶")&&
                    !Convert.ToString(v.ToolTip).Contains("喝杯茶")),"no default preview disclosure");
                Shot(w,"private");
                Click(w,"关闭");
                for(int k=0;k<3;k++)panel.SocialPulse(DateTime.Now);
                Check(panel.UnreadChats==1&&!cards.HasChat,"dismissal does not repeat or mark read");
                panel.Reveal();Click(panel,"好友消息");Click(panel,"打开会话 桂圆");panel.TestChatActive=true;
                Received(Hello);ChatSend(panel,Answer);Received(Meet);ChatSend(panel,Yes);
                Shot(panel,"conversation");
                Click(panel,"设置");Click(panel,"弹窗显示消息内容 已关闭");Hide();
                Signal("preview");Unread(1);
                Check(TextOn(cards.VisiblePopup,Preview),"explicit preview opt-in");
                Shot(cards.VisiblePopup,"preview");ChatReply(panel,peerId,Preview);
                ChatEditor(panel).Text=Draft;
                Signal("inactive");Unread(1);
                Check(panel.IsVisible&&ChatEditor(panel).Text==Draft,"unfocused draft preserved");
                Click(cards.VisiblePopup,"关闭");
                panel.SocialPulse(DateTime.Now);
                Check(panel.UnreadChats==1&&!cards.HasChat,"inactive thread remains unread");
                panel.TestChatActive=true;panel.SocialPulse(DateTime.Now);
                Received(Inactive);
                Check(ChatEditor(panel).Text==Draft,"returning to the thread preserves draft");
                ChatEditor(panel).Clear();
                Console.WriteLine("PASS hidden receipt, preview opt-in, focus, draft and badge lifetime");

                Signal("drop");Wait("dropped");
                Check(ChatCopies(panel,Lost)==0,"dropped message did not arrive");
                Signal("retry");Received(Lost);
                Hide();service.TestChatWire=packet=>null;
                Signal("noAck");Unread(1);Click(cards.VisiblePopup,"关闭");
                Wait("timedOut");
                service.TestChatWire=null;Signal("ackReady");Wait("retried");Pump(120);
                Check(!cards.HasChat&&panel.UnreadChats==1,"lost receipt never redisplays the same notification");
                panel.Reveal();Click(panel,"好友消息");Click(panel,"打开会话 桂圆");
                Check(ChatCopies(panel,NoReceipt)==1&&panel.UnreadChats==0,"one bubble after automatic and manual retries");
                Console.WriteLine("PASS lost ACK exact-once UI");

                Hide();Signal("order");Wait("bothSent");Unread(2);
                latestPreview=TextOn(cards.VisiblePopup,Second);
                Shot(cards.VisiblePopup,"late-preview");
                ChatReply(panel,peerId,Second,2);
                var texts=Elements<TextBlock>(panel).Select(t=>t.Text).ToArray();
                ordered=Array.IndexOf(texts,First)>=0&&Array.IndexOf(texts,First)<Array.IndexOf(texts,Second);
                Console.WriteLine("OBSERVATION sender-order="+ordered+" preview-latest="+latestPreview);
                Shot(panel,"late-order");Signal("observed");
                GuestExtras();
                Click(panel,"对战");Click(panel,"下线");Wait("removed");
                Click(panel,"局域网上线");Click(panel,"保存并上线");
                AwaitDuel(()=>panel.TestPresence!=null&&panel.TestPresence.CanChat(peerId)&&ChatAction(panel,"发消息 桂圆"),
                    "reconnect ability",12000);
                Click(panel,"发消息 桂圆");ChatSend(panel,Back);Wait("done");
            }
            internal void Run(string[] args)
            {
                Console.OutputEncoding=new System.Text.UTF8Encoding(false);
                role=args[1];bool guest=role=="guest";
                root=Path.GetFullPath("work/flow830/seats/"+args[4]);
                Directory.CreateDirectory(root);
                string dir=Path.Combine(root,role);
                UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
                var host=ArenaSeat(dir,guest);panel=host.Panel;
                var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
                try{
                    host.S.LanEnabled=true;host.S.RankPopups=false;
                    if(args.Contains("round"))host.S.Skin="round";
                    panel.TestLocalPort=int.Parse(args[2]);panel.TestRemotePort=int.Parse(args[3]);
                    Check(!host.Counter.Active&&!host.S.AutoCheck&&panel.Opacity==0&&!panel.ShowActivated,"isolated invisible client");
                    panel.StartSocial();panel.Navigate(5);
                    service=panel.TestPresence;cards=panel.TestPopups;
                    service.TestTimeouts(12000,12000,350);
                    timer.Tick+=delegate{panel.SocialPulse(DateTime.Now);};timer.Start();
                    AwaitDuel(()=>service.Peers.Length==1&&service.CanChat(service.Peers[0].Id),"cross-process capability",13000);
                    peerId=service.Peers[0].Id;
                    Console.WriteLine("READY "+role+" pid="+Process.GetCurrentProcess().Id+" port="+args[2]);
                    if(guest)GuestFlow();else HostFlow();
                    host.Save();
                    var files=Directory.GetFiles(dir,"home-v8.json*");
                    Check(files.Length>0&&files.All(f=>!File.ReadAllText(f).Contains("桂花乌龙")&&!File.ReadAllText(f).Contains("喝杯茶")),
                        "no conversation text in either profile or backups");
                    Check(ordered&&latestPreview,"sender order and latest preview after packet loss");
                    Console.WriteLine("PASS "+role+" "+Assertions+" independent WPF checks");
                }finally{timer.Stop();host.Cleanup();}
            }
        }
    }
}
#endif
