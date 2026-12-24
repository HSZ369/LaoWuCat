using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        void ScrollChatEnd()
        {
            var scroll=chatHistory;
            if(scroll==null)return;
            chatScrolling=true;
            scroll.ScrollToBottom();
            Dispatcher.BeginInvoke(new Action(delegate{
                if(scroll!=chatHistory)return;
                scroll.UpdateLayout();
                scroll.ScrollToEnd();
                scroll.UpdateLayout();
                chatScrolling=false;
                ObserveChat();
            }),DispatcherPriority.Loaded);
        }
        void ShowJump()
        {
            if(chatJump!=null&&!ChatAtEnd)chatJump.Visibility=Visibility.Visible;
        }
        void AppendBubble(ChatThread t,ChatLine line,bool follow)
        {
            if(chatStack==null||t!=currentChat)return;
            var children=chatStack.Children;
            if(t.Lines.Count==1)children.Clear();
            double shift=0;
            while(children.Count>0&&children[0] is FrameworkElement&&!t.Lines.Contains(((FrameworkElement)children[0]).Tag as ChatLine)){
                shift+=((FrameworkElement)children[0]).ActualHeight;
                children.RemoveAt(0);
            }
            children.Add(Bubble(t,line));
            if(follow)ScrollChatEnd();
            else if(shift>0)chatHistory.ScrollToVerticalOffset(Math.Max(0,chatHistory.VerticalOffset-shift));
        }
        void UpdateReceipt(ChatLine line)
        {
            if(chatStack==null||currentChat==null)return;
            var children=chatStack.Children;
            for(int k=0;k<children.Count;k++){
                var row=children[k] as FrameworkElement;
                if(row==null||row.Tag!=line)continue;
                var updated=Bubble(currentChat,line);
                children.RemoveAt(k);children.Insert(k,updated);
                return;
            }
        }
        FrameworkElement Bubble(ChatThread t,ChatLine line)
        {
            bool mine=line.Mine;
            var panel=new StackPanel{Width=382,Tag=line};
            var group=new StackPanel{Margin=new Thickness(7,4,7,5),
                HorizontalAlignment=mine?HorizontalAlignment.Right:HorizontalAlignment.Left};
            var text=Txt(line.Body,14,Ink);
            text.TextWrapping=TextWrapping.Wrap;text.TextTrimming=TextTrimming.None;
            text.LineHeight=21;
            var bubble=new Border{Background=Art.B(mine?"#BCF0D2":White),MaxWidth=294,
                CornerRadius=mine?new CornerRadius(14,5,14,14):new CornerRadius(5,14,14,14),
                HorizontalAlignment=mine?HorizontalAlignment.Right:HorizontalAlignment.Left,
                Padding=new Thickness(13,8,13,9),Child=text};
            var info=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(4,3,4,0),Height=20,
                HorizontalAlignment=mine?HorizontalAlignment.Right:HorizontalAlignment.Left};
            var time=Txt(line.Time.ToString(line.Time.Date==DateTime.Today?"HH:mm":"MM-dd HH:mm",CultureInfo.InvariantCulture),10.5,Sub);
            time.VerticalAlignment=VerticalAlignment.Center;info.Children.Add(time);
            if(mine){
                string label=line.State==ChatState.Delivered?"已送达":line.State==ChatState.Sending?"发送中":"未确认";
                var state=Txt(label,10.5,line.State==ChatState.Unconfirmed?Alert:Sub);
                state.Margin=new Thickness(7,0,0,0);state.VerticalAlignment=VerticalAlignment.Center;info.Children.Add(state);
                if(line.State==ChatState.Unconfirmed){
                    var retry=C(52,20);
                    var button=B(retry,6,0,46,20,"重试",delegate{
                        if(t==currentChat&&chatStack==panel.Parent)SendChatLine(line);
                    },Peach,Alert,7,11);
                    button.IsEnabled=ReadyChat(t.Peer.Id);
                    button.ToolTip="暂未收到对方确认，点击重试同一条消息";
                    info.Children.Add(retry);
                }
            }
            group.Children.Add(bubble);group.Children.Add(info);
            panel.Children.Add(group);
            return panel;
        }
    }
}
