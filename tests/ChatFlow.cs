#if TEST
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Desk
    {
        internal bool ChatTestPage(int tab){return page==6&&sub==tab&&!s.Mini&&IsVisible;}
    }

    partial class Checks
    {
        static bool ChatAction(Desk panel,string label)
        {
            return Elements<Button>(panel).Any(b=>AutomationProperties.GetName(b)==label&&b.IsEnabled);
        }
        static TextBox ChatEditor(Desk panel)
        {
            return Elements<TextBox>(panel).Single(t=>AutomationProperties.GetName(t)=="输入消息");
        }
        static int ChatCopies(Desk panel,string text)
        {
            string expected=text.Replace("\r\n","\n");
            return Elements<TextBlock>(panel).Count(t=>t.Text.Replace("\r\n","\n")==expected);
        }
        static void ChatSend(Desk from,string body)
        {
            Check(from.ChatTestPage(1),"send from the private thread");
            int before=Elements<TextBlock>(from).Count(t=>t.Text.Contains("已送达"));
            ChatEditor(from).Text=body;
            Click(from,"发送");
            AwaitDuel(()=>ChatCopies(from,body)==1&&Elements<TextBlock>(from).Count(t=>t.Text.Contains("已送达"))==before+1,
                "one outgoing bubble and one more delivery receipt",8000);
            Check(ChatEditor(from).Text.Length==0&&!TextOn(from,"未确认"),"successful send clears composer");
        }
        static void ChatReply(Desk to,string peerId,string body,int unread=1)
        {
            var cards=to.TestPopups;
            to.SocialPulse(DateTime.Today.AddHours(8));
            AwaitDuel(()=>cards.HasChat&&cards.ChatPeerId==peerId&&to.UnreadChats==unread,"correct pending chat and unread count");
            Check(!to.IsVisible,"notification does not reveal the client");
            Click(cards.VisiblePopup,"回复");
            AwaitDuel(()=>to.ChatTestPage(1)&&to.UnreadChats==0&&!cards.HasChat&&ChatCopies(to,body)==1,
                "intentional reply opens the correct thread and clears unread");
        }
        static void ChatCapture(Window window,string name)
        {
            var view=(FrameworkElement)window.Content;
            view.UpdateLayout();
            Capture(view,"work/flow830/"+name,(int)view.Width,(int)view.Height);
        }
        static void ChatPriority(Host sender,Host recipient)
        {
            var p=sender.Panel;var q=recipient.Panel;var cards=q.TestPopups;
            string id=p.TestPresence.Id;
            q.TestChatActive=false;
            Click(q,"隐藏到托盘");
            q.SocialPulse(DateTime.Today.AddHours(9.5));Pump();
            var rank=cards.VisiblePopup;
            Check(cards.HasRank,"existing ranking");
            const string duringRank="排行榜上看到你了！";
            ChatSend(p,duringRank);
            Check(q.UnreadChats==1&&cards.HasRank&&!cards.HasChat&&cards.VisiblePopup==rank,"chat waits behind an active leaderboard");
            Click(rank,"关闭");ChatReply(q,id,duringRank);

            Click(q,"隐藏到托盘");
            // Local sample only. No subscription, worker, or download request.
            recipient.S.AutoCheck=true;
            q.TestNotices(new UpdateInfo(new SignedPayload{Version="90.3.0",Url="https://preview.invalid/",
                Notes="本地通知测试",Size=80500000,Sha256=new string('D',64)}));
            q.RemindUpdate(DateTime.UtcNow);Pump();
            var release=cards.VisiblePopup;
            Check(cards.HasRelease,"existing update notice");
            const string duringUpdate="下班再更新也可以。";
            ChatSend(p,duringUpdate);
            Check(q.UnreadChats==1&&!cards.HasChat&&cards.HasRelease&&cards.VisiblePopup==release,"chat leaves update controls in place");
            Click(release,"关闭");recipient.S.AutoCheck=false;
            ChatReply(q,id,duringUpdate);

            Click(q,"隐藏到托盘");Click(p,"对战");Click(p,"邀请 "+recipient.S.Nickname);
            AwaitDuel(()=>cards.HasInvite,"existing invitation");
            var invite=cards.VisiblePopup;
            Click(p,"好友消息");Click(p,"打开会话 "+recipient.S.Nickname);
            const string duringInvite="约战等一等，先喝杯水。";
            ChatSend(p,duringInvite);
            Check(q.UnreadChats==1&&!cards.HasChat&&cards.HasInvite&&cards.VisiblePopup==invite,"invite retains priority");
            Click(invite,"拒绝");
            AwaitDuel(()=>p.TestPresence.Outgoing==null&&q.TestPresence.Incoming==null,"decline while chat waits");
            ChatReply(q,id,duringInvite);
            Check(p.CurrentRoom==null&&q.CurrentRoom==null,"chat never consents to a match");
        }

        // Two never-started hosts on separate loopback endpoints. No tray,
        // keyboard listener, real profile, update service or external network.
        internal static void ChatFlowTests()
        {
            string root=Path.GetFullPath("work/flow830/run-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string previous=UpdateClient.DataDirectory;
            UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            Host a=null,b=null;
            try{
                int[] ports=PresencePorts();
                a=ArenaSeat(Path.Combine(root,"left"),false);b=ArenaSeat(Path.Combine(root,"right"),true);
                var p=a.Panel;var q=b.Panel;
                p.TestLocalPort=q.TestRemotePort=ports[0];p.TestRemotePort=q.TestLocalPort=ports[1];
                a.S.LanEnabled=b.S.LanEnabled=true;
                p.StartSocial();q.StartSocial();p.Navigate(5);q.Navigate(5);
                var left=p.TestPresence;var right=q.TestPresence;
                Check(left!=null&&right!=null&&left.Id!=right.Id&&!a.Counter.Active&&!b.Counter.Active,"two private, non-capturing clients");
                left.TestTimeouts(12000,6500,400);right.TestTimeouts(12000,6500,400);
                AwaitDuel(()=>left.CanChat(right.Id)&&right.CanChat(left.Id)&&ChatAction(p,"发消息 山竹"),"two chat-capable peers",10000);
                Check(b.S.ChatPopups&&!b.S.ChatPreview&&q.UnreadChats==0,"new profiles hide message previews");
                p.TestChatActive=true;q.TestChatActive=false;
                Click(q,"隐藏到托盘");Click(p,"发消息 山竹");
                Check(p.ChatTestPage(1)&&TextOn(p,"山竹"),"online friend action");
                ChatEditor(p).Text="   ";
                if(ChatAction(p,"发送"))Click(p,"发送");
                Pump(180);
                Check(q.UnreadChats==0&&!q.TestPopups.HasChat,"blank input not transmitted");
                const string greeting="M830Secret 山竹，午后一起吃小鱼干吗？🐾";
                ChatSend(p,greeting);
                q.SocialPulse(DateTime.Today.AddHours(8));
                AwaitDuel(()=>q.TestPopups.HasChat,"hidden recipient gets a card");
                var incoming=q.TestPopups.VisiblePopup;
                CheckPopupWindow(incoming);
                Check(TextOn(incoming,"桂圆")&&!TextOn(incoming,"M830Secret")&&!incoming.Title.Contains("M830Secret")&&
                    !Elements<FrameworkElement>(incoming).Any(e=>AutomationProperties.GetName(e).Contains("M830Secret")||
                    Convert.ToString(e.ToolTip).Contains("M830Secret")),"private body absent even in tooltips and accessibility text");
                ChatCapture(incoming,"hidden-body");ChatReply(q,left.Id,greeting);
                q.TestChatActive=true;
                const string response="好呀🐱\r\n下班见！";
                ChatSend(q,response);
                AwaitDuel(()=>ChatCopies(p,response)==1,"Chinese, emoji and line break roundtrip");
                Check(p.UnreadChats==0&&!p.TestPopups.HasChat,"active thread does not notify");
                const string draft="暂时还没发出去的草稿";
                ChatEditor(p).Text=draft;p.TestChatActive=false;
                const string inactive="窗口在后台，也别忘了回我。";
                ChatSend(q,inactive);p.SocialPulse(DateTime.Today.AddHours(8));
                AwaitDuel(()=>p.UnreadChats==1&&p.TestPopups.HasChat,"unfocused thread keeps unread");
                Check(ChatEditor(p).Text==draft,"incoming message does not erase draft");
                Click(p.TestPopups.VisiblePopup,"关闭");p.SocialPulse(DateTime.Today.AddHours(8));
                Check(p.UnreadChats==1&&!p.TestPopups.HasChat,"closing the card neither reads nor repeats it");
                Click(p,"好友消息");Check(p.ChatTestPage(0)&&p.UnreadChats==1,"recent list keeps unread");
                ChatCapture(p,"recent");
                Click(p,"打开会话 山竹");p.TestChatActive=true;
                Check(p.UnreadChats==0&&ChatCopies(p,inactive)==1,"manual thread selection marks as read");
                string maximum=new string('猫',298)+"🐟";
                ChatSend(p,maximum);
                AwaitDuel(()=>ChatCopies(q,maximum)==1,"full 300 UTF-16 units including a trailing surrogate pair");
                ChatCapture(q,"long-message");
                Click(q,"返回消息列表");Check(q.ChatTestPage(0),"conversation back action");
                Click(q,"在线好友");Click(q,"改名");NickField(q).Text=a.S.Nickname;Click(q,"保存昵称");
                AwaitDuel(()=>left.Peers.Any(v=>v.Id==right.Id&&v.Name==a.S.Nickname),"same name but stable peer id");
                Click(p,"对战");Click(p,"发消息 桂圆");
                Check(ChatCopies(p,greeting)==1,"rename retains this exact conversation");
                ChatPriority(a,b);

                Click(q,"设置");Click(q,"弹窗显示消息内容 已关闭");
                Check(b.Data.Load().ChatPreview,"opt-in preview saved");
                Click(q,"隐藏到托盘");
                ChatSend(p,"第一条提醒");
                ChatSend(p,"第二条提醒🐱");
                q.SocialPulse(DateTime.Today.AddHours(8));
                AwaitDuel(()=>q.TestPopups.HasChat&&TextOn(q.TestPopups.VisiblePopup,"第二条提醒"),"preview opt-in and grouped notifications");
                ChatCapture(q.TestPopups.VisiblePopup,"preview");ChatReply(q,left.Id,"第二条提醒🐱",2);
                Click(q,"设置");Click(q,"好友消息弹窗 已开启");Click(q,"隐藏到托盘");
                const string quiet="安静收件，稍后查看";
                ChatSend(p,quiet);q.SocialPulse(DateTime.Today.AddHours(8));
                Check(q.UnreadChats==1&&!q.TestPopups.HasChat&&!b.Data.Load().ChatPopups,"silent mode receives messages without a popup");
                q.Reveal();Click(q,"好友消息");Click(q,"打开会话 桂圆");
                Check(ChatCopies(q,quiet)==1&&q.UnreadChats==0,"quiet message recoverable in conversation");

                Click(q,"对战");Click(q,"下线");
                AwaitDuel(()=>q.TestPresence==null&&!left.CanChat(right.Id)&&left.Peers.Length==0,"offline chat capability removed",9000);
                Click(q,"好友消息");Click(q,"打开会话 桂圆");
                Check(ChatCopies(q,quiet)==1,"session history remains available offline");
                var editor=Elements<TextBox>(q).FirstOrDefault(t=>AutomationProperties.GetName(t)=="输入消息");
                if(editor!=null)editor.Text="离线消息";
                Check(!ChatAction(q,"发送"),"offline sender disabled");
                Click(q,"对战");Click(q,"局域网上线");Click(q,"保存并上线");
                AwaitDuel(()=>q.TestPresence!=null&&left.CanChat(q.TestPresence.Id),"reconnect");
                Check(q.TestPresence.Id!=right.Id,"fresh identity even with the same nickname");
                Click(p,"对战");Click(p,"发消息 桂圆");
                Check(ChatCopies(p,greeting)==0&&ChatCopies(p,quiet)==0,"fresh peer cannot inherit a namesake's private history");
                a.Save();b.Save();
                var saves=Directory.GetFiles(root,"home-v8.json*",SearchOption.AllDirectories);
                Check(saves.Count(f=>Path.GetFileName(f)=="home-v8.json")==2&&saves.All(f=>!File.ReadAllText(f).Contains("M830Secret")),
                    "private message absent from primary and backup profiles");
                Console.WriteLine("PASS two loopback WPF clients, chat receipts, Unicode, privacy, focus, popup priority, preferences, namesakes and offline history");
            }finally{
                if(a!=null)a.Cleanup();
                if(b!=null)b.Cleanup();
                UpdateClient.DataDirectory=previous;
            }
        }
    }
}
#endif
