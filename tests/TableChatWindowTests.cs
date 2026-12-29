#if TEST
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        // Exercise the real tunnelling key handler in a hidden isolated window.
        internal bool EnterFromTableBox(Key key)
        {
            var e=new KeyEventArgs(Keyboard.PrimaryDevice,PresentationSource.FromVisual(talkDraft),Environment.TickCount,key){
                RoutedEvent=Keyboard.PreviewKeyDownEvent
            };
            talkDraft.RaiseEvent(e);
            return e.Handled;
        }
        internal void VerifyBubbles(int count)
        {
            CheckChatAnchor();
            var all=talkBubbles.Children.OfType<Canvas>().Select(q=>new Rect(Canvas.GetLeft(q),Canvas.GetTop(q),q.Width,q.Height)).ToList();
            Checks.Check(all.Count==count,"all bubbles visible "+all.Count+"/"+count);
            for(int i=0;i<all.Count;i++)
                for(int j=i+1;j<all.Count;j++)Checks.Check(!all[i].IntersectsWith(all[j]),"simultaneous bubbles separated");
        }
    }
    partial class Checks
    {
        static void TableChatWindows()
        {
            string root=Path.GetFullPath("work/v860/qa/lanui-"+Guid.NewGuid().ToString("N"));
            string prior=UpdateClient.DataDirectory;UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            Directory.CreateDirectory("work/v860/proof");
            foreach(int kind in new[]{4,5,2,0,1,3}){
                var ports=PresencePorts();
                var a=ArenaSeat(Path.Combine(root,kind+"-a"),false);var b=ArenaSeat(Path.Combine(root,kind+"-b"),true);
                var p=a.Panel;var q=b.Panel;
                try{
                    p.TestLocalPort=q.TestRemotePort=ports[0];p.TestRemotePort=q.TestLocalPort=ports[1];
                    a.S.LanEnabled=b.S.LanEnabled=true;a.S.RankPopups=b.S.RankPopups=false;
                    p.StartSocial();q.StartSocial();q.Hide();
                    var x=p.TestPresence;var y=q.TestPresence;
                    AwaitDuel(()=>x.CanTableChat(y.Id)&&y.CanTableChat(x.Id)&&x.CanMahjong(y.Id)&&y.CanMahjong(x.Id)&&x.CanSixCards(y.Id),"all room capabilities",13000);
                    p.OpenCards();var w=p.TestCardWindow;
                    if(kind>=4)Click(w,"麻将");
                    Click(w,CardRules.Names[kind]);
                    if(kind==2)Click(w,"6 人");
                    Click(w,"友谊局");Click(w,"创建好友桌");
                    if(kind==4)p.TileShot("friends");
                    Click(w,"邀请");AwaitDuel(()=>q.TestPopups.HasInvite,"real invite",8500);
                    if(kind==4){
                        var popup=(FrameworkElement)q.TestPopups.VisiblePopup.Content;
                        Capture(popup,"work/v860/proof/invite",(int)popup.Width,(int)popup.Height);
                    }
                    Check(TextOn(q.TestPopups.VisiblePopup,CardRules.Names[kind])&&TextOn(q.TestPopups.VisiblePopup,"友谊局"),"variant stated");
                    Click(q.TestPopups.VisiblePopup,"同意");
                    AwaitDuel(()=>q.TestTable!=null&&q.TestTable.Connected&&p.TestTable.Humans==2&&p.TestTable.CanChat&&q.TestTable.CanChat,"room and chat",12000);
                    var t=p.TestTable;var r=q.TestTable;var guest=q.TestCardWindow;
                    Check(!t.CanStart&&!r.Ready&&r.Me==1,"preparation needed");
                    if(kind==4)p.TileShot("waiting");
                    q.TestTableDraft("可以开始了！");
                    Check(q.EnterFromTableBox(Key.Return),"return handled by guest chat only");
                    AwaitDuel(()=>t.ChatHistory.Length==1&&r.ChatHistory.Length==1,"message reaches both parties");
                    Check(!r.Ready&&!t.CanStart&&p.TestSpeechVisible("可以开始了！")&&q.TableDraft=="","no accidental ready");
                    Click(guest,"我准备好了");AwaitDuel(()=>t.CanStart,"ready");Click(w,"开始游戏");
                    AwaitDuel(()=>t.Playing&&r.Playing,"matched and running");
                    p.StaticTable();q.StaticTable();Pump(120);
                    var turn=t.View;long coins=a.S.CardCoins,other=b.S.CardCoins;
                    p.TestTableDraft("这局加油！");
                    Check(!p.EnterFromTableBox(Key.Left)&&t.View==turn,"editing a draft never plays");
                    Check(p.EnterFromTableBox(Key.Return),"return sends once");
                    AwaitDuel(()=>t.ChatHistory.Length==2&&r.ChatHistory.Length==2,"host echo");
                    Pump(180);
                    Check(t.View==turn&&t.ChatHistory.Last().Name==a.S.Nickname&&r.ChatHistory.Last().Seat==0&&
                        q.TestSpeechVisible("这局加油！")&&p.TableDraft=="","bubble on the real sender");
                    p.VerifyBubbles(2);q.VerifyBubbles(2);
                    if(kind==4){q.TileShot("chat-lan");p.TileShot("chat-host");}
                    else if(kind==2)q.TileShot("chat-texas");
                    q.TestTableDraft("我想一下");
                    Click(w,"牌桌聊天记录");Check(TextOn(w,"可以开始了！")&&TextOn(w,"这局加油！"),"history from both seats");
                    if(kind==4)p.TileShot("chat-record");
                    Click(w,"暂时收起气泡");Click(w,"收起牌桌聊天");
                    Pump(870);q.EnterFromTableBox(Key.Return);
                    AwaitDuel(()=>t.ChatHistory.Length==3&&r.ChatHistory.Length==3,"third chat");
                    Check(!p.TestSpeechVisible("我想一下")&&q.TestSpeechVisible("我想一下"),"local bubble preference");
                    Click(w,"牌桌聊天记录");Click(w,"恢复聊天气泡");Click(w,"收起牌桌聊天");
                    Click(w,"快捷");if(kind==4)p.TileShot("chat-quick");Click(w,"打得漂亮！");
                    AwaitDuel(()=>r.ChatHistory.Length==4&&t.ChatHistory.Length==4,"preset reaches guest");
                    Check(r.ChatHistory.Last().Text=="打得漂亮！"&&t.View==turn,"no side effect of preset");
                    p.TestTableDraft("未来的牌友不应该看到这段");
                    q.TestTableDraft("换房前的草稿");
                    if(kind>=4){
                        Click(guest,"托管");
                        int moves=0;
                        while(t.Playing&&moves++<200){
                            AwaitDuel(()=>r.View!=null&&r.TileStep==t.TileStep&&!r.Pending,"sync before move",6000);
                            var priorView=t.View;
                            if(priorView.Turn==r.Me)r.Pulse(DateTime.UtcNow.AddSeconds(2));
                            else t.TestStep();
                            AwaitDuel(()=>t.View!=priorView&&r.View!=null&&t.TileStep==r.TileStep,"guest auto or host move",6000);
                        }
                        Check(t.View!=null&&t.View.Over&&r.View.Over&&!r.AutoTiles,"synchronized ending");
                        Check(t.Review.Count==r.Review.Count&&r.ChatHistory.Length==4&&r.People.Length==4,"same hand length");
                        Check(q.TableDraft=="换房前的草稿","whole-game draft preservation");
                        Click(guest,"准备下一局");AwaitDuel(()=>t.CanStart,"new consent");
                        Click(w,"再来一局");AwaitDuel(()=>r.Playing,"rematch");
                    }
                    q.TestLeave();
                    AwaitDuel(()=>t.Humans==1&&!t.Playing,"disconnect");
                    Check(t.ChatHistory.Length==0&&p.TableDraft==""&&q.TalkClear&&a.S.CardCoins==coins&&b.S.CardCoins==other,"no leaked history or coin effect");
                    Console.WriteLine("PASS "+CardRules.Names[kind]+" live UI / discovery / invitation / 2-way chat / enter / mute / presets / draft & privacy");
                }finally{a.Cleanup();b.Cleanup();}
            }
            UpdateClient.DataDirectory=prior;
        }
    }
}
#endif
