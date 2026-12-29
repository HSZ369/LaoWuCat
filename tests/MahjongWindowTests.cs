#if TEST
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Interop;

namespace LaoWuCat
{
    internal sealed partial class CardRoom
    {
        internal void FixtureTiles(int seed,int dealer=0)
        {
            if(!TilesGame||!Playing||!Hosting||Humans!=1)throw new InvalidOperationException();
            button=dealer;game=CardRules.Create(Kind,Unit,People.Select(p=>p.Budget).ToArray(),button,seed);
            journal=new MahjongJournal(round,(CardMahjong)game,Kind==5);
            Clock();Broadcast();
        }
    }
    partial class Desk
    {
        internal void TileShot(string name)
        {
            string prefix="work/v860/proof/";
            Directory.CreateDirectory(prefix);
            cardWindow.UpdateLayout();
            double width=cardStage.Width,height=cardStage.Height;
            var restore=cardStage.LayoutTransform;
            cardStage.LayoutTransform=null;
            Checks.Capture(cardStage,prefix+name,(int)width,(int)height);
            cardStage.LayoutTransform=restore;cardWindow.UpdateLayout();
        }
        internal void UiSay(string text)
        {
            talkDraft.Text=text;
            SubmitTableChat(null);
        }
        internal void TestTableDraft(string text){talkDraft.Text=text;}
        internal string TableDraft{get{return talkDraft==null?null:talkDraft.Text;}}
        internal bool TalkClear{get{return speech.Count==0&&talkDraft==null;}}
        internal bool TestSpeechVisible(string text)
        {
            cardWindow.UpdateLayout();
            return talkBubbles!=null&&Checks.Elements<TextBlock>(talkBubbles).Any(t=>t.Text==text);
        }
        internal void ClearTestSpeech(){TableChatTick(DateTime.UtcNow.AddMinutes(2));}
        internal void CheckChatAnchor()
        {
            if(talkBubbles==null)throw new Exception("缺少同桌气泡层");
            cardWindow.UpdateLayout();
            var b=talkBubbles.Children.OfType<Canvas>().ToArray();
            Checks.Check(!talkBubbles.IsHitTestVisible&&b.All(x=>Canvas.GetLeft(x)>=0&&Canvas.GetTop(x)>=0&&
                Canvas.GetLeft(x)+x.Width<=talkBubbles.Width&&Canvas.GetTop(x)+x.Height<=talkBubbles.Height),"message bounds and input passthrough");
        }
        internal void QuickSceneChat()
        {
            for(int i=0;i<table.Size;i++)
                OnTableChat(new CardChatLine(i,table.People[i].Name,i==table.Me?"再来一局？":i%3==0?"厉害！":i%3==1?"等我一下～":"好手气！",i+1));
        }
        internal void TableScene(CardView view)
        {
            var old=table.View;
            old.Seats=view.Seats;old.Mahjong=view.Mahjong;old.Turn=view.Turn;old.LastSeat=view.LastSeat;
            old.Over=view.Over;old.Actions=view.Actions;old.Stage=view.Stage;old.Note=view.Note;old.Detail=view.Detail;
            old.History=view.History;old.Hint=view.Hint;
            cardSheet="";mjIndex=-1;mjTable=false;mjReplay=-1;CardBuild();
        }
        internal void VerifyTileWindow()
        {
            var r=SystemParameters.WorkArea;
            Checks.Check(cardWindow.Left>=r.Left-1&&cardWindow.Top>=r.Top-1&&
                cardWindow.Left+cardWindow.Width<=r.Right+1&&cardWindow.Top+cardWindow.Height<=r.Bottom+1,"on-screen table");
        }
    }

    partial class Checks
    {
        static Button MjButton(Window w,string label)
        {
            w.UpdateLayout();return Elements<Button>(w).FirstOrDefault(b=>b.IsEnabled&&AutomationProperties.GetName(b)==label);
        }
        static void MjTap(Window w,string label)
        {
            var btn=MjButton(w,label);
            Check(btn!=null,"missing "+label);
            btn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        static void MahjongWindows()
        {
            string root=Path.GetFullPath("work/v860/qa/ui-"+Guid.NewGuid().ToString("N"));
            string old=UpdateClient.DataDirectory;
            UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            var h=ArenaSeat(root,false);var p=h.Panel;
            try{
                var s=h.S;s.Nickname="茶梨与一杯桂花乌龙";s.Total=8361239;h.Save();
                Click(p,"棋牌");var w=p.TestCardWindow;p.StaticTable();
                p.TileShot("lobby");
                Check(MjButton(w,"麻将")!=null&&MjButton(w,"长沙麻将")==null,"category first, variant second");
                Click(w,"麻将");p.TileShot("mahjong");
                Click(w,"看规则");p.TileShot("cs-rules");Click(w,"红中麻将");p.TileShot("hz-rules");Click(w,"知道了");
                foreach(bool red in new[]{false,true}){
                    string name=red?"hz":"cs";
                    string title=red?"红中麻将":"长沙麻将";
                    Click(w,title);
                    Click(w,red?"友谊局":"5,000 币");
                    p.TileShot(name+"-setup");Click(w,"玩法说明");Click(w,"知道了");
                    long coins=s.CardCoins,rounds=s.CardRounds;
                    Click(w,"和 AI 玩");p.StaticTable();var t=p.TestTable;
                    Check(t!=null&&t.Kind==(red?5:4)&&t.Size==4&&t.Humans==1&&t.Playing&&!t.CanResize(3),"four fixed seats and three AI");
                    t.FixtureTiles(red?617:71);
                    p.VerifyTileWindow();p.TileShot(name+"-start");
                    Click(w,"缩小牌桌");p.VerifyTileWindow();
                    Click(w,"放大牌桌");p.VerifyTileWindow();
                    Click(w,"玩法说明");Check(t.Paused,"AI game freezes during help");
                    p.TileShot(name+"-help");Click(w,"知道了");Check(!t.Paused,"continue after closing help");
                    Click(w,"暂停");var first=t.View;t.TestStep();Check(t.Paused&&t.View==first,"pause blocks AI");
                    p.TileShot(name+"-pause");Click(w,"继续游戏");
                    Click(w,"加快节奏");Check(t.FastBots,"speed");
                    Click(w,"托管");Check(t.AutoTiles,"AI control");Click(w,"取消托管");
                    Click(w,"牌名");Click(w,"牌名");
                    var input=Elements<TextBox>(w).Single(e=>AutomationProperties.GetName(e)=="牌桌消息");
                    input.Text="开局大吉！";Click(w,"发送");Pump(220);
                    Check(p.TestSpeechVisible("开局大吉！")&&p.TableDraft==""&&t.View==first,"bubble without playing");
                    p.CheckChatAnchor();p.TileShot(name+"-bubble");
                    Click(w,"牌桌聊天记录");p.TileShot(name+"-history");Click(w,"收起牌桌聊天");p.ClearTestSpeech();
                    Check(!p.TestSpeechVisible("开局大吉！")&&t.ChatHistory.Length==1,"bubble fades and history stays");
                    input.Text="手里的牌真好";input.CaretIndex=3;
                    bool selected=false,active=false,board=false;
                    for(int step=0;step<280&&t.Playing;step++){
                        var v=t.View;var m=v.Mahjong;
                        int rows=m.Rivers.Sum(a=>a.Length);
                        if(!board&&rows>=25&&v.Turn==0){
                            p.TileShot(name+"-table");Click(w,"查看上家牌面");p.TileShot(name+"-inspect");
                            Click(w,"收起牌面");board=true;
                        }
                        if(v.Turn!=0)t.TestStep();
                        else{
                            var bot=t.TestGame.Bot(0);
                            if(bot.Id=="discard"){
                                MjTap(w,"提示");
                                if(!selected){
                                    p.TileShot(name+"-pick");
                                    Check(t.View==v&&MjButton(w,"出牌")==null,"first click only selects and shows face");
                                    selected=true;
                                }
                                var btn=Elements<Button>(w).FirstOrDefault(b=>AutomationProperties.GetName(b).StartsWith("打出 ",StringComparison.Ordinal));
                                Check(btn!=null,"can discard an advised face");
                                MjTap(w,AutomationProperties.GetName(btn));active=true;
                            }else{
                                var option=v.Actions.First(o=>o.Id==bot.Id);
                                var button=MjButton(w,option.Title);
                                if(button==null){
                                    string label=bot.Id.StartsWith("chi")?"吃 · ":bot.Id.StartsWith("kong")?"杠 · ":"补 · ";
                                    var pick=Elements<Button>(w).First(b=>AutomationProperties.GetName(b).StartsWith(label));
                                    MjTap(w,AutomationProperties.GetName(pick));MjTap(w,"选择 "+option.Title);
                                }else MjTap(w,option.Title);
                            }
                        }
                        Check(t.View!=v&&p.TableDraft=="手里的牌真好"&&input.CaretIndex==3&&Elements<TextBox>(w).Contains(input),"draft, caret and input identity are stable");
                    }
                    Check(t.View!=null&&t.View.Over&&active&&selected&&t.Review.Count>=2,"full playable UI and journal");
                    long earned=red?0:t.View.Seats[0].Delta-t.Fee;
                    Check(s.CardCoins==coins+earned&&s.CardRounds==rounds+(red?0:1),"only one terminal settlement");
                    p.TileShot(name+"-result");Click(w,"计分明细  ›");p.TileShot(name+"-bill");Click(w,"返回结算");
                    int chosen=t.View.Mahjong.Winners.DefaultIfEmpty(0).First();
                    Click(w,"查看 "+(chosen+1)+" 号结算牌面");p.TileShot(name+"-winner");Click(w,"收起牌面");
                    Click(w,"回看牌桌");p.TileShot(name+"-endtable");Click(w,"返回结算");
                    Click(w,"逐步回放");Click(w,"下一步");Click(w,"播放");Click(w,"暂停回放");p.TileShot(name+"-replay");
                    Click(w,"结尾");Click(w,"上一步");Click(w,"返回结算");Check(s.CardCoins==coins+earned,"replay read-only");
                    int dealer=t.View.Mahjong.NextDealer;
                    Click(w,"再来一局");Check(t.Playing&&t.TestGame.Button==dealer&&t.ChatHistory.Length==1&&t.Review==null,"next dealer and chat across hand");
                    Click(w,"返回");p.TileShot(name+"-leave");Click(w,"离开牌桌");
                    Check(s.CardCoins==coins+earned&&p.TalkClear,"leave unfinished and forget messages");
                    Click(w,"返回");Check(MjButton(w,"长沙麻将")!=null,"return to mode choice");
                    Console.WriteLine("PASS "+title+" played via real UI, settlement, replay, pause, chat draft, rematch, exit");
                }
                Click(w,"返回");
                Check(MjButton(w,"麻将")!=null,"back to category");
                for(int k=0;k<4;k++){
                    Click(w,CardRules.Names[k]);
                    if(k==2)Click(w,"6 人");
                    Click(w,"友谊局");Click(w,"和 AI 玩");p.StaticTable();
                    p.UiSay("好手气！");Pump(180);
                    Check(p.TestSpeechVisible("好手气！"),"poker bubble "+k);p.CheckChatAnchor();
                    p.TileShot("chat-"+k);p.TestTableDraft("下局再来");p.TestTable.TestStep();
                    Check(p.TableDraft=="下局再来","poker draft "+k);
                    p.QuickSceneChat();Pump(160);p.TileShot("crowd-"+k);p.CheckChatAnchor();
                    p.TestLeave();
                }
                Console.WriteLine("PASS lobby navigation, all six chat inputs, sender bubbles, no seat or wallet side effects");
            }finally{h.Cleanup();UpdateClient.DataDirectory=old;}
        }
    }
}
#endif
