using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        readonly ChatBook chats=new ChatBook();
        ChatThread currentChat;
        Border chatDot,newsDot;
        TextBlock chatBadgeText;
        internal int UnreadChats {get{return chats.Unread;}}
#if TEST
        internal bool TestChatActive;
#endif
        bool ViewingChat {get{return !host.Closed&&page==6&&!s.Mini&&IsVisible&&WindowState!=WindowState.Minimized;}}
        bool ReadingChat {get{
            if(!ViewingChat||sub!=1||modal||currentChat==null)return false;
#if TEST
            return TestChatActive;
#else
            return IsActive;
#endif
        }}
        bool ReadyChat(string id){return presence!=null&&presence.CanChat(id);}
        int PeerUnread(string id){var t=chats.Find(id);return t==null?0:t.Unread;}
        void ChatShortcut()
        {
            IconButton(root,237,11,34,"chat","好友消息",OpenChats,page==6?Mint:null,Ink,19);
            chatDot=Box(root,259,9,17,16,Alert,8);
            chatBadgeText=L(root,"",259,9,10,White,true,17,true);
            chatDot.IsHitTestVisible=false;
            RefreshChatBadge();
        }
        static string CompactUnread(int n){return n>99?"99+":n.ToString();}
        static void ChatBadge(Canvas c,double right,double y,int n)
        {
            string text=CompactUnread(n);double w=12+text.Length*6;
            Box(c,right-w/2,y-8,w,17,Alert,9).IsHitTestVisible=false;
            L(c,text,right-w/2,y-7,10.5,White,true,w,true);
        }
        void RefreshChatBadge()
        {
            int n=UnreadChats;
            s.UnreadChatCount=n;
            if(chatDot==null)return;
            chatDot.Visibility=n>0?Visibility.Visible:Visibility.Collapsed;
            if(chatBadgeText!=null){
                chatBadgeText.Text=CompactUnread(n);
                chatBadgeText.Visibility=chatDot.Visibility;
                chatDot.Width=chatBadgeText.Width=12+chatBadgeText.Text.Length*6;
                Canvas.SetLeft(chatDot,277-chatDot.Width);Canvas.SetLeft(chatBadgeText,277-chatDot.Width);
            }
        }
        internal void OpenChats()
        {
            if(host.Closed)return;
            if(popups.HasChat)popups.HideChat();
            foreach(var t in chats.All)t.Queued=0;
            host.Open(6,0);
        }
        void ContactFriend(string id)
        {
            var peer=Friends.FirstOrDefault(p=>p.Id==id);
            if(peer==null){Toast("好友已下线，请稍后再试");return;}
            var t=chats.Get(peer,currentChat);
            if(t!=null)OpenThread(t);
        }
        void OpenThread(ChatThread t)
        {
            if(host.Closed||t==null||chats.Find(t.Peer.Id)!=t)return;
            currentChat=t;
            ReadChat(t);
            host.Open(6,1);
            FocusComposer();
        }
        void FocusComposer()
        {
            var box=chatBox;
            if(box==null)return;
            Dispatcher.BeginInvoke(new Action(delegate{
                if(box!=chatBox||!ViewingChat||modal||!box.IsEnabled||!IsActive)return;
                box.Focus();box.CaretIndex=box.Text.Length;
            }),DispatcherPriority.Input);
        }
        void ReadChat(ChatThread t)
        {
            t.Read();
            if(popups.ChatPeerId==t.Peer.Id)popups.HideChat();
            RefreshChatBadge();
            if(t==currentChat&&chatJump!=null)chatJump.Visibility=Visibility.Collapsed;
        }
        void ObserveChat()
        {
            if(ReadingChat&&ChatAtEnd&&currentChat.Unread>0)ReadChat(currentChat);
        }
        void ReceiveChat(LanPlayer peer,string id,string text)
        {
            if(host.Closed||presence==null||!s.LanEnabled||peer==null)return;
            var line=chats.Incoming(peer,id,text,currentChat);
            if(line==null)return;
            var t=chats.Find(peer.Id);
            bool open=page==6&&sub==1&&t==currentChat&&chatStack!=null;
            bool tail=open&&ChatAtEnd;
            if(open)AppendBubble(t,line,tail);
            if(ReadingChat&&tail)ReadChat(t);
            else{
                if(s.ChatPopups&&!t.Muted&&t.Queued==0)t.Queued=line.Order;
                RefreshChatBadge();
                if(open)ShowJump();
                DeliverChatPopup();
            }
            if(ViewingArena&&sub==0&&!modal)UpdateFriends();
            if(ViewingChat&&sub==0&&!modal)FillInbox();
        }
        void ConfirmChat(string peerId,string id,bool success)
        {
            if(host.Closed)return;
            var line=chats.Confirm(peerId,id,success);
            if(line==null)return;
            if(currentChat!=null&&currentChat.Peer.Id==peerId)UpdateReceipt(line);
            if(ViewingChat&&sub==0&&!modal)FillInbox();
        }
        void SendChatLine(ChatLine retry)
        {
            var t=currentChat;
            if(host.Closed||chatBox==null||t==null||modal||!ReadyChat(t.Peer.Id))return;
            if(retry!=null&&(!t.Lines.Contains(retry)||retry.State!=ChatState.Unconfirmed))return;
            string text=retry==null?ChatText.FromInput(chatBox.Text):retry.Body;
            if(!ChatText.Valid(text))return;
            string id=retry==null?Guid.NewGuid().ToString("N"):retry.Id;
            if(!presence.SendChat(t.Peer.Id,id,text)){
                ChatStatus();
                Toast("暂时无法发送，请稍后重试");return;
            }
            if(retry==null){
                var m=chats.Sent(t,id,text);
                chatBox.Clear();ReadChat(t);
                AppendBubble(t,m,true);
            }else{
                retry.State=ChatState.Sending;
                UpdateReceipt(retry);
            }
            FocusComposer();
        }
        void HoldChat()
        {
            if(!popups.HasChat)return;
            var t=chats.Find(popups.ChatPeerId);
            if(t!=null&&t.Unread>0&&t.Last!=null)t.Queued=t.Last.Order;
            popups.HideChat();
        }
        void DeliverChatPopup()
        {
            if(host.Closed||!s.ChatPopups||presence==null||!s.LanEnabled||CardsPlaying||OnBattlefield||RpsLive||Updating||choosingUpdate||
                HasInvitation||popups.HasInvite||popups.HasRank||popups.HasRelease||IsVisible&&modal)return;
            var t=popups.HasChat?chats.Find(popups.ChatPeerId):
                chats.All.Where(v=>v.Queued>0).OrderBy(v=>v.Queued).FirstOrDefault();
            if(t==null||t.Queued==0||t.Muted||t.Unread==0)return;
            // Let an existing card expire if another sender is waiting. Otherwise
            // a busy conversation could renew its nine-second window forever.
            if(popups.HasChat&&chats.All.Any(other=>other!=t&&other.Queued>0))return;
            var line=t.Lines.LastOrDefault(m=>!m.Mine);
            if(line==null){t.Queued=0;return;}
            if(popups.ShowChat(t.Peer,line.Body,t.Unread,s.ChatPreview,()=>OpenThread(t)))t.Queued=0;
        }
        void ChatPulse()
        {
            ObserveChat();DeliverChatPopup();
            if(ViewingChat&&!modal){
                if(sub==1)ChatStatus();else FillInbox();
            }
        }
        void RefreshChatRoster()
        {
            if(!chats.All.Any())return;
            foreach(var peer in Friends){var t=chats.Find(peer.Id);if(t!=null)t.Peer=peer;}
            if(ViewingChat&&!modal){
                if(sub==0)FillInbox();else ChatStatus();
            }
        }
        void DisconnectChats()
        {
            popups.HideChat();chats.Disconnect();
            if(chatStack!=null&&currentChat!=null){
                foreach(var line in currentChat.Lines.Where(m=>m.State==ChatState.Unconfirmed))UpdateReceipt(line);
                ChatStatus();
            }
        }
        void ForgetChats()
        {
            ResetChatView();chats.Clear();currentChat=null;s.UnreadChatCount=0;
        }
        void ToggleChatAlerts()
        {
            s.ChatPopups=!s.ChatPopups;
            if(s.ChatPopups)return;
            popups.HideChat();
            foreach(var t in chats.All)t.Queued=0;
        }
        void ToggleChatPreview()
        {
            s.ChatPreview=!s.ChatPreview;
            if(!s.ChatPreview)popups.HideChat();
        }
    }
}
