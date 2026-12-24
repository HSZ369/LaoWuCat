using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        Canvas chatList,chatAvatar;
        ScrollViewer chatHistory;
        StackPanel chatStack;
        TextBlock chatStatus,chatTitle,chatCount,chatPrompt,chatHint,inboxNote;
        TextBox chatBox;
        Button chatSend,chatJump;
        string inboxKey,chatSkin;
        bool chatComposing,chatScrolling;
        bool ChatAtEnd {get{return chatHistory!=null&&(chatScrolling||chatHistory.ScrollableHeight-chatHistory.VerticalOffset<8);}}

        void ResetChatView()
        {
            chatList=chatAvatar=null;chatHistory=null;chatStack=null;
            chatStatus=chatTitle=chatCount=chatPrompt=chatHint=chatBadgeText=inboxNote=null;
            chatDot=newsDot=null;chatBox=null;chatSend=chatJump=null;
            inboxKey=chatSkin=null;chatComposing=chatScrolling=false;
        }
        void ChatPage()
        {
            if(sub==1&&currentChat!=null){Conversation();return;}
            sub=0;
            L(body,"好友消息",2,3,20,Ink,true);
            B(body,250,1,111,35,"在线好友",()=>Navigate(5),Mint,Ink,12);
            IconButton(body,368,1,35,"settings","消息设置",ChatPreferences,White,Green,17);
            inboxNote=L(body,"",3,46,12,Sub,false,396);
            chatList=Scroll(body,78,386,386);
            I(body,"lock",3,484,14,Sub);
            L(body,"消息仅保留在本次运行中，退出桌宠后清空",24,482,12,Sub,false,378);
            FillInbox();
        }
        void FillInbox()
        {
            if(chatList==null)return;
            var online=Friends.ToDictionary(p=>p.Id,StringComparer.Ordinal);
            var items=chats.All.Where(t=>t.Last!=null||t.Draft.Length>0||t.Muted)
                .OrderByDescending(t=>t.Changed).ToArray();
            string key=(presence==null?"off":"on")+String.Join("|",items.Select(t=>t.Peer.Id+":"+t.Peer.Name+":"+t.Peer.Skin+
                ":"+t.Changed+":"+t.Unread+":"+t.Muted+":"+online.ContainsKey(t.Peer.Id)+":"+(t.Last==null?"":t.Last.State.ToString())));
            inboxNote.Text=presence==null?"已下线  ·  上线后可与同网段好友私聊":
                (UnreadChats>0?UnreadChats+" 条未读":items.Length+" 个会话")+"  ·  "+online.Count+" 位好友在线";
            if(inboxKey==key)return;
            inboxKey=key;
            chatList.Children.Clear();chatList.Height=Math.Max(386,items.Length*82-8);
            if(items.Length==0){
                var c=chatList;
                Box(c,0,0,396,326,White,19);
                Box(c,123,34,150,108,"#F9F2D7",54);
                PetArt(c,99,38,106,new Outfit{Skin="leopard"},5,true);
                PetArt(c,183,42,102,new Outfit{Skin="sun"},5,true);
                Box(c,180,22,40,36,Ink,15);I(c,"chat",190,29,21,Mint);
                L(c,"和小伙伴打个招呼吧",0,160,18,Ink,true,396,true);
                var hint=Paragraph(c,presence==null?"先在「对战」取名上线，再点好友旁的「发消息」。":"打开在线好友，点「发消息」开始私聊。\n双方都要使用 8.3.0 或更新版本。",24,195,348,13,Sub);
                hint.TextAlignment=TextAlignment.Center;
                B(c,106,259,184,42,presence==null?"去上线":"找好友聊天",()=>Navigate(5),Ink,White,14,14);
                return;
            }
            for(int i=0;i<items.Length;i++){
                var t=items[i];var peer=t.Peer;var last=t.Last;
                bool active=online.ContainsKey(peer.Id);
                var row=C(396,74);
                Box(row,11,10,54,54,"#F3F3E4",27);
                A(row,Picture(Catalog.Find(peer.Skin),53),12,10);
                Box(row,50,51,11,11,White,6);Box(row,52,53,7,7,active?"#31B078":"#A8BAB3",4);
                var name=L(row,peer.Name,77,11,14,Ink,true,178);
                name.ToolTip=peer.Name;
                L(row,ShortId(peer.Id)+(t.Muted?"  ·  静音":""),246,14,11,Sub,false,81);
                if(last!=null)L(row,last.Time.ToString("HH:mm",CultureInfo.InvariantCulture),329,12,11.5,Sub,false,53).TextAlignment=TextAlignment.Right;
                string preview=t.Draft.Length>0?"[草稿] "+ChatText.Preview(t.Draft):
                    last==null?"已关闭该好友的消息弹窗":(last.Mine?(last.State==ChatState.Unconfirmed?"[未确认] ":"我 · "):"")+ChatText.Preview(last.Body);
                L(row,preview,77,40,12.5,t.Draft.Length>0||last!=null&&last.State==ChatState.Unconfirmed?Alert:Sub,false,t.Unread>0?257:304);
                if(t.Unread>0)ChatBadge(row,365,48,t.Unread);
                var open=Tile(chatList,0,i*82,row,"打开会话 "+peer.Name,()=>OpenThread(t),White,15);
                open.ToolTip=peer.Name+"  "+ShortId(peer.Id)+(active?"  在线":"  已下线");
            }
        }
        void ChatPreferences()
        {
            var c=Dialog("消息设置",401);
            Action paint=delegate{host.Save();Dismiss();ChatPreferences();};
            B(c,20,57,352,45,"好友消息弹窗     "+(s.ChatPopups?"已开启":"已关闭"),delegate{ToggleChatAlerts();paint();},s.ChatPopups?Mint:Faint,Ink);
            B(c,20,110,352,45,"弹窗显示消息内容     "+(s.ChatPreview?"已开启":"已关闭"),delegate{ToggleChatPreview();paint();},s.ChatPreview?Mint:Faint,Ink);
            Paragraph(c,"关闭弹窗后仍会收消息。默认隐藏弹窗正文，点「回复」才进入会话。",22,168,346,12.5);
            Box(c,20,226,352,104,Soft,14);
            I(c,"lock",33,240,17,Green);
            L(c,"只在可信的局域网使用",56,237,14,Ink,true);
            Paragraph(c,"按在线编号区分同名好友。消息只发给对方，昵称未认证。每个会话保留最近 100 条，退出桌宠后清空。",34,263,324,12,Ink);
            B(c,20,343,352,40,"完成",Dismiss);
        }
        void ChatOptions()
        {
            var t=currentChat;if(t==null)return;
            var c=Dialog("会话设置",338);
            L(c,t.Peer.Name+"  "+ShortId(t.Peer.Id),21,59,15,Green,true,350);
            Paragraph(c,"请核对好友的临时编号。已送达表示对方客户端已收到，不代表已经阅读。",21,91,350,12.5);
            B(c,20,150,352,43,t.Muted?"恢复此会话提醒":"此会话免打扰",delegate{
                t.Muted=!t.Muted;
                if(t.Muted){t.Queued=0;if(popups.ChatPeerId==t.Peer.Id)popups.HideChat();}
                Dismiss();ChatStatus();Toast(t.Muted?"已静音，仍可接收消息":"已取消此会话免打扰");
            },Soft,Green);
            B(c,20,201,352,43,"清空此会话",delegate{
                var last=t.Last;
                if(t.Pending){Toast("请等消息发送完成");return;}
                Ask("清空此会话？","将移除本机的聊天记录和草稿，对方的消息不受影响。","确认清空",delegate{
                    if(t.Last!=last){Toast("刚收到新消息，请重新确认");return;}
                    ReadChat(t);t.Clear();OpenChats();
                });
            },Peach,Alert);
            B(c,20,277,352,40,"返回聊天",Dismiss);
        }

        void Conversation()
        {
            var t=currentChat;
            IconButton(body,0,8,34,"back","返回消息列表",OpenChats,White);
            chatAvatar=A(body,C(44,44),43,3);
            chatTitle=L(body,t.Peer.Name,98,2,16,Ink,true,244);
            chatStatus=L(body,"",98,27,11.5,Green,false,251);
            IconButton(body,368,8,35,"settings","会话设置",ChatOptions,White,Green,17);
            Box(body,0,59,404,323,"#EEF3ED",17);
            chatStack=new StackPanel{Width=382,Margin=new Thickness(2,5,1,5)};
            var scroll=chatHistory=A(body,new ScrollViewer{Content=chatStack,Width=394,Height=305,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
                PanningMode=PanningMode.VerticalOnly,Focusable=false,Template=scrollTemplate},5,68);
            scroll.ScrollChanged+=delegate{if(scroll==chatHistory&&ChatAtEnd)ObserveChat();};
            if(t.Lines.Count==0)ChatWelcome();
            else foreach(var line in t.Lines)chatStack.Children.Add(Bubble(t,line));
            chatJump=B(body,252,338,137,33,"查看新消息 ↓",delegate{ScrollChatEnd();ReadChat(t);},Ink,White,16,12);
            chatJump.Visibility=Visibility.Collapsed;
            Box(body,0,391,404,84,White,15,"#CDE1D3");
            var editor=chatBox=A(body,new TextBox{FontFamily=font,FontSize=14,Foreground=Art.B(Ink),
                Background=Brushes.Transparent,BorderThickness=new Thickness(0),Width=293,Height=66,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
                TextWrapping=TextWrapping.Wrap,AcceptsReturn=true,AcceptsTab=false,MaxLength=1500,Text=t.Draft,
                UndoLimit=24,VerticalContentAlignment=VerticalAlignment.Top},13,400);
            AutomationProperties.SetName(editor,"输入消息");
            chatPrompt=L(body,"输入消息…",16,401,14,"#7D928A");
            chatCount=L(body,"",313,400,11,Sub,false,80,true);
            chatSend=B(body,315,424,78,39,"发送",()=>SendChatLine(null),Ink,White,12,14);
            chatHint=L(body,"",5,484,11.5,Sub,false,396);
            editor.TextChanged+=delegate{
                if(chatBox!=editor)return;
                t.Draft=editor.Text;
                ComposerState();
            };
            TextCompositionManager.AddPreviewTextInputStartHandler(editor,delegate{if(editor==chatBox)chatComposing=true;});
            TextCompositionManager.AddPreviewTextInputHandler(editor,delegate{if(editor==chatBox)chatComposing=false;});
            editor.LostKeyboardFocus+=delegate{if(editor==chatBox)chatComposing=false;};
            editor.PreviewKeyDown+=delegate(object o,KeyEventArgs e){
                if(editor!=chatBox)return;
                if(e.Key==Key.ImeProcessed)return;
                if(e.Key!=Key.Enter||Keyboard.Modifiers!=ModifierKeys.None)return;
                if(chatComposing){chatComposing=false;return;}
                e.Handled=true;
                if(!e.IsRepeat&&chatSend.IsEnabled)SendChatLine(null);
            };
            ChatStatus();ScrollChatEnd();
        }
        void ChatWelcome()
        {
            var c=C(382,282);
            Box(c,144,45,94,94,"#FFF1BD",47);
            A(c,Picture(Catalog.Find(currentChat.Peer.Skin),94),144,45);
            L(c,"发出第一条消息吧",0,152,16,Ink,true,382,true);
            L(c,"只发给这位好友，退出桌宠后清空",0,183,12,Sub,false,382,true);
            chatStack.Children.Add(c);
        }
        void ChatStatus()
        {
            if(chatBox==null||currentChat==null)return;
            var peer=currentChat.Peer;
            bool online=presence!=null&&Friends.Any(v=>v.Id==peer.Id);
            bool ready=online&&ReadyChat(peer.Id);
            chatTitle.Text=peer.Name;
            chatStatus.Text=ShortId(peer.Id)+"   ·   "+(presence==null?"我已下线":!online?"好友已下线":ready?"在线":"暂不能私聊")+
                (currentChat.Muted?"   ·   免打扰":"");
            chatStatus.Foreground=Art.B(ready?Green:Sub);
            if(chatSkin!=peer.Skin){
                chatSkin=peer.Skin;
                chatAvatar.Children.Clear();
                Box(chatAvatar,0,0,44,44,"#FDF0C7",22);
                A(chatAvatar,Picture(Catalog.Find(peer.Skin),44),0,0);
            }
            if(chatBox.IsEnabled!=ready){
                chatBox.IsEnabled=ready;
                foreach(var line in currentChat.Lines.Where(m=>m.State==ChatState.Unconfirmed))UpdateReceipt(line);
            }
            chatPrompt.Text=ready?"输入消息…":"暂时无法发送";
            ComposerState();
        }
        void ComposerState()
        {
            if(chatBox==null)return;
            string text=ChatText.FromInput(chatBox.Text);
            bool valid=ChatText.Valid(text),ready=chatBox.IsEnabled;
            chatPrompt.Visibility=chatBox.Text.Length==0?Visibility.Visible:Visibility.Collapsed;
            chatCount.Text=text.Length+" / "+ChatText.Limit;
            chatCount.Foreground=Art.B(text.Length>ChatText.Limit?Alert:Sub);
            chatSend.IsEnabled=ready&&valid;
            if(!ready)chatHint.Text=presence==null?"你已下线。打开「对战」重新上线后再联系好友。":
                !Friends.Any(v=>v.Id==currentChat.Peer.Id)?"这位好友已下线。重新上线后请从在线好友发起新会话。":
                "暂不能私聊。请确认双方已升级到 8.3.0 并保持在线。";
            else chatHint.Text=text.Length>ChatText.Limit?"消息太长，请缩短到 300 个字符以内。":
                !valid&&text.Length>0?"请移除不可见字符，再试一次。":"Enter 发送   ·   Shift + Enter 换行   ·   退出桌宠后清空";
            chatHint.Foreground=Art.B(!ready||!valid&&text.Length>0?Alert:Sub);
        }
    }
}
