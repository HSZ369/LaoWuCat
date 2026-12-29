using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LaoWuCat
{
    partial class Desk
    {
        // The input and its IME composition live outside the redrawn game
        // surface. A move, a timer tick or a chat bubble cannot eat a draft.
        sealed class TableSpeech
        {
            internal CardChatLine Line;
            internal DateTime Until;
        }
        readonly List<TableSpeech> speech=new List<TableSpeech>();
        Canvas talkStrip,talkBubbles,talkPop;
        TextBox talkDraft;
        TextBlock talkHint,talkUnread;
        Button talkSend,talkQuick;
        CardRoom talkRoom;
        string talkMode="";
        long talkRead;
        bool talkMute;
        double talkWidth;
        void ClearTableChat()
        {
            if(table!=null)table.ChatReceived-=OnTableChat;
            if(cardStage!=null){
                if(talkStrip!=null)cardStage.Children.Remove(talkStrip);
                if(talkBubbles!=null)cardStage.Children.Remove(talkBubbles);
                if(talkPop!=null)cardStage.Children.Remove(talkPop);
            }
            talkRoom=null;talkStrip=talkBubbles=talkPop=null;talkDraft=null;talkHint=talkUnread=null;
            talkSend=talkQuick=null;talkMode="";talkWidth=0;talkRead=0;talkMute=false;
            speech.Clear();
        }
        bool TableChatKey(KeyEventArgs e)
        {
            if(talkRoom==null||!TableChatStrip)return false;
            if(e.Key==Key.Escape&&talkMode!=""){TableChatOpen("");e.Handled=true;return true;}
            if(talkDraft!=null&&(talkDraft.IsKeyboardFocusWithin||e.OriginalSource==talkDraft)){
                if(e.Key==Key.Escape){Keyboard.ClearFocus();e.Handled=true;}
                else if(e.Key==Key.Return){if(!e.IsRepeat)SubmitTableChat(null);e.Handled=true;}
                return true;
            }
            return false;
        }
        void SubmitTableChat(string quick)
        {
            if(table==null||table!=talkRoom||talkDraft==null)return;
            string text=quick??talkDraft.Text,error;
            if(!table.SendChat(text,out error)){
                CardToast(error);
                return;
            }
            if(quick==null)talkDraft.Clear();
            if(quick!=null)TableChatOpen("");
            if(quick==null)talkDraft.Focus();
        }
        void OnTableChat(CardChatLine line)
        {
            if(line==null){
                speech.Clear();talkRead=0;talkMode="";
                if(talkDraft!=null)talkDraft.Clear();
            }else{
                speech.RemoveAll(x=>x.Line.Seat==line.Seat);
                if(!talkMute)speech.Add(new TableSpeech{Line=line,Until=DateTime.UtcNow.AddMilliseconds(Math.Min(8100,4350+line.Text.Length*60))});
                if(talkMode=="history"||line.Seat==table.Me)talkRead=line.Number;
            }
            if(table==null||table!=talkRoom||talkStrip==null)return;
            UpdateTableChatFields();TableBubbles(true);
            if(talkMode=="history"||line==null)TableChatPopup();
        }
        void TableChatTick(DateTime utc)
        {
            if(talkRoom==null||talkRoom!=table||talkStrip==null)return;
            if(speech.RemoveAll(x=>x.Until<=utc)>0)TableBubbles(false);
            if(talkDraft.IsEnabled!=table.CanChat)UpdateTableChatFields();
        }
        void UpdateTableChatFields()
        {
            if(talkDraft==null||talkRoom==null)return;
            bool available=talkRoom.CanChat;
            talkDraft.IsEnabled=available;talkSend.IsEnabled=available;talkQuick.IsEnabled=available;
            var history=talkRoom.ChatHistory;
            long last=history.Length>0?history[history.Length-1].Number:0;
            talkUnread.Visibility=last>talkRead?Visibility.Visible:Visibility.Collapsed;
            talkHint.Text=!available?talkRoom.ChatStatus:talkRoom.Humans==1?"单人桌 · 气泡仅自己可见":
                MahjongPlayingView?"和同桌聊两句，回车发送   ·   仅本桌可见，换人后清空":"发给同桌，回车发送";
            talkDraft.ToolTip=talkRoom.ChatStatus+" · 最多 "+CardRoom.ChatLimit+" 个字符";
            talkHint.Visibility=talkDraft.Text==""?Visibility.Visible:Visibility.Collapsed;
        }
        void SyncTableChat()
        {
            if(cardStage==null)return;
            if(!TableChatStrip){if(talkStrip!=null)ClearTableChat();return;}
            double w=cardStage.Width-20;
            if(talkStrip==null||talkRoom!=table||w!=talkWidth){
                string draft=talkDraft!=null&&table==talkRoom?talkDraft.Text:"";
                int caret=talkDraft==null?0:talkDraft.CaretIndex;
                bool restore=talkDraft!=null&&talkDraft.IsKeyboardFocusWithin&&table==talkRoom;
                if(talkStrip!=null){
                    cardStage.Children.Remove(talkStrip);cardStage.Children.Remove(talkPop);cardStage.Children.Remove(talkBubbles);
                }
                talkRoom=table;talkWidth=w;talkMode="";
                talkBubbles=A(cardStage,C(cardStage.Width,cardFrame.Height),0,0);talkBubbles.IsHitTestVisible=false;
                talkPop=A(cardStage,C(cardStage.Width,cardFrame.Height),0,0);
                talkStrip=A(cardStage,C(w,48),10,cardFrame.Height-5);
                Box(talkStrip,0,0,w,48,Paper,17,"#BCD6C9").Effect=Shadow(9,2,.15);
                IconButton(talkStrip,7,7,34,"chat","牌桌聊天记录",()=>TableChatOpen(talkMode=="history"?"":"history"),Mint,Ink,18);
                talkUnread=L(talkStrip,"●",30,0,13,Alert,true);
                double start=47,end=w-126;
                var box=Box(talkStrip,start,7,end-start,34,White,11,"#D9E7DF");
                talkDraft=A(talkStrip,new TextBox{Background=Brushes.Transparent,Foreground=Art.B(Ink),CaretBrush=Art.B(Green),
                    BorderThickness=new Thickness(0),Width=end-start-19,Height=33,VerticalContentAlignment=VerticalAlignment.Center,
                    FontSize=13.5,MaxLength=CardRoom.ChatLimit,AcceptsReturn=false,AcceptsTab=false,Text=draft,IsUndoEnabled=false,
                    HorizontalScrollBarVisibility=ScrollBarVisibility.Hidden},start+10,7.5);
                talkDraft.CaretIndex=Math.Min(caret,draft.Length);
                AutomationProperties.SetName(talkDraft,"牌桌消息");
                talkHint=L(talkStrip,"",start+12,14,12.5,Sub,false,end-start-20);
                talkDraft.TextChanged+=delegate{if(talkHint!=null)talkHint.Visibility=String.IsNullOrEmpty(talkDraft.Text)?Visibility.Visible:Visibility.Collapsed;};
                talkDraft.GotKeyboardFocus+=delegate{box.BorderBrush=Art.B("#5CB292");};
                talkDraft.LostKeyboardFocus+=delegate{box.BorderBrush=Art.B("#D9E7DF");};
                talkQuick=B(talkStrip,w-120,7,49,34,"快捷",()=>TableChatOpen(talkMode=="quick"?"":"quick"),Soft,Green,10,12.5);
                talkSend=B(talkStrip,w-65,7,58,34,"发送",()=>SubmitTableChat(null),Ink,White,10,13);
                talkSend.ToolTip="发送给同桌所有玩家";
                if(restore)talkDraft.Focus();
            }
            Canvas.SetTop(talkStrip,cardFrame.Height-5);
            if(cardSheet!="")talkMode="";
            UpdateTableChatFields();TableBubbles(false);TableChatPopup();
        }
        void TableChatOpen(string mode)
        {
            if(table==null||talkStrip==null)return;
            if(cardSheet!=""&&mode!=""){CardToast("请先收起当前面板");return;}
            talkMode=mode;
            if(mode=="history"){
                var history=table.ChatHistory;
                if(history.Length>0)talkRead=history[history.Length-1].Number;
            }
            UpdateTableChatFields();TableBubbles(false);TableChatPopup();
        }
        void TableChatPopup()
        {
            if(talkPop==null)return;
            talkPop.Children.Clear();
            if(talkMode==""||table==null)return;
            bool quick=talkMode=="quick";
            double w=quick?316:393,h=quick?230:370;
            double x=quick?cardStage.Width-w-21:20;
            var veil=Box(talkPop,10,10,cardStage.Width-20,cardFrame.Height-20,"#22133731",20);
            veil.MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e){TableChatOpen("");e.Handled=true;};
            var c=A(talkPop,C(w,h),x,cardFrame.Height-h-16);
            Box(c,0,0,w,h,Paper,18,"#BDD6CB").Effect=Shadow(16,3,.24);
            L(c,quick?"快捷消息":"同桌聊天",17,12,16,Ink,true);
            IconButton(c,w-40,7,31,"close","收起牌桌聊天",()=>TableChatOpen(""),Soft,Ink,15);
            if(quick){
                string[] words={"大家好！","好手气！","打得漂亮！","稍等我一下","再来一局？","我先下啦"};
                for(int i=0;i<words.Length;i++){
                    string text=words[i];B(c,15+i%2*146,53+i/2*49,140,42,text,()=>SubmitTableChat(text),i%2==0?Mint:Soft,Ink,12,13);
                }
                L(c,"点一下直接发送给本桌玩家",16,200,11.8,Sub);
                return;
            }
            B(c,227,8,118,30,talkMute?"恢复聊天气泡":"暂时收起气泡",delegate{
                talkMute=!talkMute;speech.Clear();TableChatPopup();
            },talkMute?Sand:Mint,Ink,10,12);
            L(c,"最近 40 条，只保留在本桌，换人或离开后清空。",17,45,12,Sub,false,360);
            var history=table.ChatHistory;
            if(history.Length==0){
                ArtCat(c,196,166,88);L(c,"还没有消息",15,227,16,Green,true,w-30,true);
                L(c,table.ChatStatus,15,255,12.5,Sub,false,w-30,true);return;
            }
            var list=C(351,1);
            double y=2;
            foreach(var item in history){
                bool mine=item.Seat==table.Me;
                var body=Txt(item.Text,13.5,Ink,false);body.Width=300;body.TextWrapping=TextWrapping.Wrap;body.LineHeight=20;
                body.Measure(new Size(300,double.PositiveInfinity));double row=body.DesiredSize.Height+39;
                double left=mine?24:0;
                Box(list,left,y,324,row,mine?"#D7F3E2":White,12);
                L(list,(item.Seat+1)+" 号 · "+(mine?"我":item.Name),left+12,y+7,12,Green,true,209);
                L(list,item.Time.ToString("HH:mm:ss"),left+245,y+7,11.4,Sub,false,72);
                A(list,body,left+12,y+26);y+=row+7;
            }
            list.Height=Math.Max(y,282);
            var scroll=A(c,new ScrollViewer{Width=364,Height=283,Content=list,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Template=scrollTemplate},16,73);
            scroll.ScrollToEnd();
        }
        Point TableChatAnchor(int seat)
        {
            var t=table;
            if(t.View==null){
                if(t.Size>4)return new Point(124+204*(seat%2),192+76*(seat/2));
                return new Point(213,175+seat*56);
            }
            if(t.TilesGame){
                if(MjResult){
                    var m=t.View.Mahjong;
                    var order=m.Winners.Concat(Enumerable.Range(0,4).Where(i=>!m.Winners.Contains(i))).ToArray();
                    return new Point(157,181+Array.IndexOf(order,seat)*100);
                }
                return new[]{new Point(474,500),new Point(817,175),new Point(480,105),new Point(150,175)}[(seat+4-t.Me)%4];
            }
            if(seat==t.Me)return new Point(123,309);
            int rel=(seat+t.Size-t.Me)%t.Size;
            double center=t.Kind==0?(rel==1?98:354):23+(rel-.5)*406/(t.Size-1);
            return new Point(center,111);
        }
        void TableBubbles(bool fresh)
        {
            if(talkBubbles==null)return;
            talkBubbles.Children.Clear();
            if(talkMute||talkMode!=""||cardSheet!=""||table==null)return;
            var zones=new List<Rect>();
            foreach(var pop in speech.OrderByDescending(x=>x.Line.Number)){
                var line=pop.Line;if(line.Seat>=table.People.Length)continue;
                Point a=TableChatAnchor(line.Seat);bool mine=line.Seat==table.Me;
                string bg=mine?"#C7F9DF":"#FFFCF4";
                string title=(line.Seat+1)+" 号 · "+(mine?"我":line.Name);
                var body=Txt(line.Text,13.5,Ink,true);
                body.TextWrapping=TextWrapping.Wrap;body.LineHeight=19;
                body.MaxWidth=table.TilesGame?235:178;
                body.Measure(new Size(body.MaxWidth,double.PositiveInfinity));
                var name=Txt(title,11.3,Green,true);name.Measure(new Size(body.MaxWidth,20));
                double w=Math.Ceiling(Math.Max(78,Math.Max(name.DesiredSize.Width,body.DesiredSize.Width)+36));
                double h=30+Math.Min(38,Math.Ceiling(body.DesiredSize.Height));
                body.Width=w-20;body.Height=h-25;body.LineStackingStrategy=LineStackingStrategy.BlockLineHeight;
                double x=Math.Max(15,Math.Min(cardStage.Width-15-w,a.X-w/2));
                double y=Math.Max(10,a.Y-h-6);
                // Keep simultaneous comments distinct, with newest nearest
                // its seat. All are pointer-transparent, even over the felt.
                for(int round=0;round<10;round++){
                    var rect=new Rect(x,y,w,h+7);
                    if(!zones.Any(r=>r.IntersectsWith(rect)))break;
                    if(!table.TilesGame&&table.View!=null&&line.Seat!=table.Me&&round==0&&y>24){
                        y=Math.Max(9,y-h-9);continue;
                    }
                    if(x+w+12+w<cardStage.Width-12)x+=w+10;
                    else{y+=h+10;x=Math.Max(15,Math.Min(cardStage.Width-15-w,a.X-w/2));}
                }
                if(y+h>cardFrame.Height-40)continue;
                zones.Add(new Rect(x-1,y-1,w+2,h+7));
                var bubble=A(talkBubbles,C(w,h+7),x,y);
                var triangle=new System.Windows.Shapes.Polygon{Fill=Art.B(bg),
                    Points=new PointCollection{new Point(0,0),new Point(17,0),new Point(6,9)}};
                A(bubble,triangle,Math.Max(11,Math.Min(w-28,a.X-x-5)),h-3);
                Box(bubble,0,0,w,h,bg,13,mine?"#81D5AE":"#E8D7AD").Effect=Shadow(10,2,.25);
                A(bubble,name,12,5);A(bubble,body,12,21);
                if(fresh&&line==speech[speech.Count-1].Line){
                    Arrive(bubble,0,6,155);
                    bubble.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(.2,1,TimeSpan.FromMilliseconds(145)));
                }
            }
        }
    }
}
