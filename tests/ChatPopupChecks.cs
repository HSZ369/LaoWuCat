#if TEST
using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Checks
    {
        internal static void ChatPopupTests()
        {
            var first=new LanPlayer{Id="b7ce136a",Name="奶茶猫今天也在认真敲键盘",Skin="leopard"};
            var other=new LanPlayer{Id="ae1d534e",Name=first.Name,Skin="sun"};
            var update=new UpdateInfo(new SignedPayload{Version="90.1.5",Size=5600000,
                Url="https://preview.invalid/",Sha256=new string('D',64)});
            using(var p=new LanPopups()){
                int replies=0;
                Action reply=()=>{Check(!p.HasChat&&p.ChatPeerId==null&&p.VisiblePopup==null,"close before opening chat");replies++;};
                Func<string,bool> contains=s=>Elements<TextBlock>(p.VisiblePopup).Any(t=>t.Text.Contains(s));
                Func<string,Button> button=name=>Elements<Button>(p.VisiblePopup).Single(b=>AutomationProperties.GetName(b)==name);
                Func<bool> showUpdate=()=>p.ShowRelease(update,"orange",()=>{},()=>{},()=>{});
                Check(!p.ShowChat(null,"无效",1,true,reply)&&!p.ShowChat(first,"无未读",0,true,reply)&&!p.HasChat,
                    "invalid sender or empty inbox does not create a window");
                p.Message("已上线");
                string start="一起开一局吗？🐈";
                string body=start+"\r\n今天的榜单\t有变化！"+new string('喵',220);
                Check(p.ShowChat(first,body,2,true,()=>replies+=100),"show notification over transient status");
                Window card=p.VisiblePopup;
                CheckPopupWindow(card);
                Check(p.HasChat&&p.ChatPeerId==first.Id&&contains(first.Name)&&contains("#B7CE")&&contains("2 条未读")&&
                    Elements<Image>(card).Count()==1,"chat identity, full nickname and visible unread count");
                var preview=Elements<TextBlock>(card).Single(t=>t.Text.StartsWith(start));
                Check(preview.Text.Contains("今天的榜单 有变化")&&preview.Text.IndexOfAny(new[]{'\r','\n','\t'})<0&&
                    preview.ActualHeight<=40.5&&preview.ActualHeight>=39&&preview.ActualWidth<=284.5&&
                    preview.TextTrimming==TextTrimming.CharacterEllipsis,"two-line bounded emoji preview");
                var oldReply=button("回复");var oldQuit=button("关闭");
                const string hidden="不应显示的正文";
                Check(p.ShowChat(first,hidden,3,false,reply)&&card==p.VisiblePopup,"same sender updates in place");
                Pump(40);
                Check(!contains(start)&&!contains(hidden)&&!card.Title.Contains(hidden)&&contains("隐藏")&&contains("3 条未读")&&
                    !Elements<FrameworkElement>(card).Any(e=>AutomationProperties.GetName(e).Contains(hidden)||
                        Convert.ToString(e.ToolTip).Contains(hidden)),"privacy update removes preview and never exposes hidden body");
                oldReply.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                oldQuit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                p.Message("状态提醒");
                Check(!p.ShowChat(other,"另一位",1,true,reply)&&!showUpdate()&&card==p.VisiblePopup&&
                    p.ChatPeerId==first.Id&&replies==0,"stale controls, another sender, status and release cannot replace chat");
                var latest=button("回复");
                Click(card,"回复");
                Check(replies==1&&!p.HasChat,"reply invoked once");
                Check(p.ShowChat(other,"新会话",1,true,reply),"next sender can display");
                latest.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check(replies==1&&p.ChatPeerId==other.Id&&contains("#AE1D"),"old reply cannot act on another conversation");
                Click(p.VisiblePopup,"关闭");
                Check(!p.HasChat&&p.VisiblePopup==null&&replies==1,"close preserves unread state");
                p.ShowChat(first,"测试",1,true,reply);p.VisiblePopup.Close();
                Check(!p.HasChat&&p.ChatPeerId==null&&replies==1,"native close does not open chat");
                p.ShowChat(first,"测试",1,true,reply);p.HideChat();p.HideChat();
                Check(!p.HasChat&&replies==1,"hide chat silently");
                Check(showUpdate()&&!p.ShowChat(first,"消息",1,true,reply)&&p.HasRelease,"active update card is respected");
                p.HideChat();Check(p.HasRelease,"chat hide does not close update");p.HideRelease();
                p.ShowChat(first,"测试",1,true,reply);p.ShowRank(other.Id,i=>new RankRow[0],i=>{});
                Check(!p.HasChat&&p.HasRank&&!p.ShowChat(first,"消息",1,true,reply)&&p.HasRank,"ranking has priority");
                p.HideRank();
                p.ShowChat(first,"测试",1,true,reply);p.ShowInvite(other,yes=>{});
                Check(!p.HasChat&&p.HasInvite&&!p.ShowChat(first,"消息",1,true,reply)&&p.HasInvite,"invitation has priority");
                p.HideInvite();
                p.ShowChat(first,"测试",1,true,reply);p.Dispose();
                Check(!p.HasChat&&p.VisiblePopup==null&&replies==1&&!p.ShowChat(first,"测试",1,true,reply),"dispose cancels chat notification silently");
            }
            Console.WriteLine("PASS chat notifications, identity and privacy, in-place refresh, reply ownership, priorities and cleanup");
        }
    }
}
#endif
