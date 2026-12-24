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
        internal void ChatScenario(LanPlayer p,string text)
        {
            ReceiveChat(p,Guid.NewGuid().ToString("N"),text);
        }
    }
    partial class Checks
    {
        static LanPlayer SampleFriend(int index)
        {
            return new LanPlayer{Id=index.ToString("D4")+"T",Name="猫友"+index,Skin="orange",Day=PetState.Key(DateTime.Today),Power=111};
        }
        internal static void ChatDetails()
        {
            int first=Assertions;
            var book=new ChatBook();var p=SampleFriend(1);var q=SampleFriend(2);q.Name=p.Name;
            string id=Guid.NewGuid().ToString("N");
            Check(ChatText.FromInput(" \r\n开会吗？\r\n下午三点\t半 ")=="开会吗？\n下午三点 半","input normalization");
            foreach(string invalid in new[]{null,"","  ","\n","\0","\u202eabc","a\u2067","abc\u0004","\ud83d","\ude00","a\r\nb","\u200d\ufe0f",new string('猫',301)})
                Check(!ChatText.Valid(invalid),"invalid Unicode or overlong input");
            foreach(string valid in new[]{"你好！🐱","👩‍💻", "🍋\n📎","a|b<>#&","🤣🥰🥹🫠🫶🫡🤝","收到🤣","𠮷","👨‍👩‍👧",new string('猫',300)})
                Check(ChatText.Valid(valid),"valid text or emoji");
            Check(book.Incoming(p,id,"第一条",null)!=null&&book.Incoming(p,id,"第一条",null)==null,"deduplication by ID");
            var one=book.Find(p.Id);
            var outbound=book.Sent(one,id,"同一消息编号不同方向");
            Check(book.Confirm(q.Id,id,true)==null&&outbound.State==ChatState.Sending,"unrelated receipt ignored");
            Check(book.Confirm(p.Id,id,true)==outbound&&book.Confirm(p.Id,id,false)==null,"delivery never regresses");
            Check(book.Incoming(q,id,"同名不串消息",null)!=null&&book.Find(q.Id)!=one&&book.Unread==2,"two namesakes");
            one.Draft="输入中";
            for(int i=0;i<113;i++)book.Incoming(p,Guid.NewGuid().ToString("N"),"消息"+i,null);
            Check(one.Lines.Count==100&&one.Unread==100&&one.Lines[0].Body=="消息13"&&one.Draft=="输入中","bounded inbox and draft");
            one.Read();Check(book.Unread==1,"read one only");
            for(int i=3;i<200;i++)book.Get(SampleFriend(i),one);
            Check(book.All.Count()==ChatBook.Capacity&&book.Find(p.Id)==one&&book.Find(q.Id)!=null,"bounded sessions, unread and active chat retained");
            var line=book.Sent(one,"send1","待发送");
            book.Disconnect();Check(line.State==ChatState.Unconfirmed&&one.Draft=="输入中","offline pending to retry");
            book.Clear();Check(book.Unread==0&&!book.All.Any(),"shutdown clears inbox");

            var root=Path.GetFullPath("work/chat-controls-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string previous=UpdateClient.DataDirectory;UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            var h=ArenaSeat(root,false);var panel=h.Panel;
            try{
                var ports=PresencePorts();panel.TestLocalPort=ports[0];panel.TestRemotePort=ports[1];
                h.S.LanEnabled=true;h.S.RankPopups=false;
                panel.StartSocial();panel.TestRoster=new[]{p,q};
                h.TrayCommand("chat");Pump(90);
                Check(panel.ChatTestPage(0),"tray inbox");
                panel.DeskTestShot("chat-empty");
                Click(panel,"消息设置");
                panel.DeskTestShot("chat-preferences");Click(panel,"完成");
                Click(panel,"隐藏到托盘");
                panel.ChatScenario(p,"一起来看看这只猫吧！");
                panel.ChatScenario(q,"收到，马上来。");
                Check(panel.TestPopups.ChatPeerId==p.Id&&panel.UnreadChats==2,"other sender queued");
                Click(panel.TestPopups.VisiblePopup,"关闭");panel.SocialPulse(DateTime.Today.AddHours(7));
                Check(panel.TestPopups.ChatPeerId==q.Id&&panel.UnreadChats==2,"second sender receives a turn");
                Click(panel.TestPopups.VisiblePopup,"回复");
                Check(panel.UnreadChats==1&&ChatCopies(panel,"收到，马上来。")==1&&!TextOn(panel,"一起来看看"),"reply targets exact peer");
                Click(panel,"会话设置");panel.DeskTestShot("chat-options");
                Click(panel,"此会话免打扰");Click(panel,"隐藏到托盘");
                panel.ChatScenario(q,"静音中收到的消息");panel.SocialPulse(DateTime.Today.AddHours(7));
                Check(!panel.TestPopups.HasChat&&panel.UnreadChats==2,"mute affects alerts only");
                panel.ChatScenario(p,"今天的榜单看了吗？");
                Check(panel.TestPopups.ChatPeerId==p.Id&&panel.UnreadChats==3,"mute isolated");
                Click(panel.TestPopups.VisiblePopup,"回复");
                Check(panel.UnreadChats==1&&ChatCopies(panel,"今天的榜单看了吗？")==1,"reply clears one peer only");
                Click(panel,"会话设置");Click(panel,"清空此会话");
                panel.ChatScenario(p,"刚发来");Click(panel,"确认清空");
                Check(ChatCopies(panel,"刚发来")==1,"new arrivals protected from stale clear confirmation");
                Click(panel,"会话设置");Click(panel,"清空此会话");Click(panel,"确认清空");
                Check(panel.ChatTestPage(0)&&panel.UnreadChats==1&&!TextOn(panel,"刚发来"),"clear a single conversation");
                panel.TestChatActive=true;Click(panel,"打开会话 "+q.Name);
                Check(panel.UnreadChats==0&&ChatCopies(panel,"静音中收到的消息")==1,"muted conversation kept");
                for(int i=0;i<12;i++)panel.ChatScenario(q,"第 "+(i+1)+" 条");
                Pump(120);
                var scroll=Elements<ScrollViewer>(panel).Single(s=>s.Content is StackPanel);
                Check(scroll.ScrollableHeight>100&&scroll.VerticalOffset>100,"new messages follow at bottom");
                scroll.ScrollToHome();Pump(100);
                panel.ChatScenario(q,"阅读时收到下一条");Pump(100);
                Check(scroll.VerticalOffset<2&&panel.UnreadChats==1&&TextOn(panel,"查看新消息"),"older reading position kept");
                Click(panel,"查看新消息 ↓");Pump(90);
                Check(panel.UnreadChats==0&&scroll.VerticalOffset>=scroll.ScrollableHeight-1,"jump to latest");
                h.Save();
                string stored=File.ReadAllText(Directory.GetFiles(root,"home-v8.json").Single());
                Check(!stored.Contains("静音中收到")&&!stored.Contains(q.Id)&&!stored.Contains("UnreadChatCount"),"ephemeral metadata absent from save");
            }finally{h.Cleanup();UpdateClient.DataDirectory=previous;}
            Console.WriteLine("PASS chat details "+(Assertions-first)+" checks for Unicode, bounds, exact recipients, delayed notifications, mute, clear, scrolling and privacy");
        }
    }
}
#endif
