#if TEST
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;

namespace LaoWuCat
{
    partial class Desk
    {
        internal void WildShot(string name)
        {
            cardWindow.UpdateLayout();
            Directory.CreateDirectory("work/v870/proof");
            Checks.Capture(cardStage,"work/v870/proof/"+name,452,TableChatStrip?576:524);
        }
        internal void WildRedraw(){CardBuild();}
    }
    partial class CardRoom
    {
        internal void TestWildHand(int[] hand)
        {
            if(!Hosting||guests.Count>0||Unit!=0||GameCode!=7)throw new Exception("solo test only");
            for(int i=0;i<5000;i++){
                game=CardRules.Create(7,0,new long[]{48,48,48},0,i);
                if(game.View(1).Land.Sky!=4)continue;
                game.Apply(0,new CardMove("bid3"));if(game.View(1).Land.Earth!=9)continue;
                game.Hands[0].Clear();game.Hands[0].AddRange(hand);
                game.Board=hand.Take(3).ToArray();int j=0;
                for(int s=1;s<=2;s++)game.Hands[s].Clear();
                foreach(int c in Enumerable.Range(0,54).Except(hand).Take(34))game.Hands[1+j++%2].Add(c);
                Clock();Broadcast();return;
            }
            throw new Exception("missing seed");
        }
    }
    partial class Checks
    {
        internal static void WildWindows()
        {
            string dir=Path.GetFullPath("work/wild-ui-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var a=ArenaSeat(dir,false);var p=a.Panel;
            try{
                a.S.Nickname="小橘";a.S.Total=1600000;a.S.CardNet=0;
                p.OpenCards();p.StaticTable();var w=p.TestCardWindow;
                p.WildShot("menu");Click(w,"斗地主");Click(w,"天地癞子");Click(w,"不封倍场");Click(w,"1,000 币");
                p.WildShot("select");
                Click(w,"玩法说明");
                foreach(string label in new[]{"基础","癞子","炸弹","算分"}){Click(w,label);p.WildShot("rules-"+label);}
                Click(w,"知道了");Click(w,"和 AI 玩");
                WCheck(p.TestTable==null&&TextOn(w,"确认带入"),"no round before consent");
                Click(w,"取消");WCheck(p.TestTable==null,"cancel before deal");
                Click(w,"和 AI 玩");Click(w,"最高可带");p.WildShot("carry");
                long max=a.S.CardCoins-500;a.OnKey();Click(w,"确认带入并开局");
                var table=p.TestTable;var game=table.TestGame;
                WCheck(table.GameCode==10&&game.Risk[0]==max,"new keystroke not silently added");
                p.WildShot("auction");
                for(int i=0;i<200&&table.Playing;i++){
                    if(table.View.Board.Length>0&&table.Me==table.View.Turn&&table.View.Hint.Length>0){
                        Click(w,"提示");p.WildShot("hand");Click(w,"重选");break;
                    }
                    table.TestStep();
                }
                for(int i=0;i<200&&table.Playing;i++)table.TestStep();
                WCheck(table.View.Over&&a.S.CardRounds==1&&a.S.CardFees==500,"single receipt");
                p.WildShot("result");Click(w,"记录  ›");p.WildShot("record");Click(w,"返回牌桌");
                Click(w,"再来一局");WCheck(TextOn(w,"确认带入")&&!table.Playing,"manual confirmation every round");Click(w,"取消");
                p.TestLeave();Click(w,"斗地主");Click(w,"天地癞子");Click(w,"友谊局");Click(w,"和 AI 玩");
                table=p.TestTable;
                var ids=LandCards("8887Q");table.TestWildHand(ids);
                foreach(int id in ids)p.TestTap(id);
                p.WildShot("picked");Click(w,"出牌");p.WildShot("multi");
                WCheck(TextOn(w,"三带一对")&&TextOn(w,"软炸")&&table.Playing,"two declarations");
                Click(w,"返回选牌");Click(w,"出牌");Click(w,"打出5 张软炸 8");
                WCheck(table.View.Over&&table.View.Land.Bombs==1&&a.S.CardRounds==1,"explicit play and friendly settlement");
                p.WildShot("ending");p.TestLeave();
                Click(w,"斗地主");Click(w,"单癞子");Click(w,"友谊局");Click(w,"和 AI 玩");
                table=p.TestTable;
                while(table.View.Board.Length==0)table.TestStep();
                p.WildShot("single");
                WCheck(table.GameCode==6&&table.View.Land.Sky>=0&&table.View.Land.Earth==-1,"single wild");
                p.TestLeave();
                Console.WriteLine("PASS WPF: selector, three rule switches, entry lock, one receipt, rematch, hints, 8887Q selection, final bomb, 3 formats");
            }finally{a.Cleanup();}
        }
        internal static void WildInvites()
        {
            string dir=Path.GetFullPath("work/wild-invite-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var a=ArenaSeat(Path.Combine(dir,"a"),false);var b=ArenaSeat(Path.Combine(dir,"b"),true);
            var p=a.Panel;var q=b.Panel;var ports=PresencePorts();
            try{
                p.TestLocalPort=q.TestRemotePort=ports[0];p.TestRemotePort=q.TestLocalPort=ports[1];
                a.S.LanEnabled=b.S.LanEnabled=true;a.S.RankPopups=b.S.RankPopups=false;
                p.StartSocial();q.StartSocial();q.Hide();
                var x=p.TestPresence;var y=q.TestPresence;
                AwaitDuel(()=>x.CanWild(y.Id)&&y.CanWild(x.Id),"新版能力",14000);
                p.OpenCards();var w=p.TestCardWindow;
                Click(w,"斗地主");Click(w,"天地癞子");Click(w,"不封倍场");Click(w,"10 币");Click(w,"创建好友桌");
                Click(w,"邀请");AwaitDuel(()=>q.TestPopups.HasInvite,"邀请弹出",8500);
                WCheck(TextOn(q.TestPopups.VisiblePopup,"天地癞子不封倍")&&TextOn(q.TestPopups.VisiblePopup,"底注 10"),"offer terms");
                Click(q.TestPopups.VisiblePopup,"同意");
                AwaitDuel(()=>q.TestTable!=null&&q.TestTable.Connected&&p.TestTable.Humans==2,"房间连接",10000);
                var t=p.TestTable;var r=q.TestTable;
                WCheck(r.GameCode==10&&r.Kind==0&&r.OpenLand&&!t.CanStart,"guest mode");
                Click(q.TestCardWindow,"我准备好了");Click(q.TestCardWindow,"24 倍底注");
                WCheck(!r.Ready,"guest confirmation");
                Click(q.TestCardWindow,"确认带入并准备");AwaitDuel(()=>t.CanStart,"ready");
                Click(w,"开始游戏");Click(w,"确认带入并开局");AwaitDuel(()=>t.Playing&&r.Playing,"deal");
                p.StaticTable();q.StaticTable();
                WCheck(t.TestGame.Risk[1]==240,"guest budget honoured");
                AwaitDuel(()=>t.CanChat&&r.CanChat,"table chat enabled");
                for(int i=0;t.Playing&&i<200;i++){
                    var before=t.View;
                    if(before.Turn==1){
                        AwaitDuel(()=>r.View.Turn==1&&!r.Pending,"guest turn");
                        var m=t.TestGame.Bot(1);
                        WCheck(r.Act(m),"networked decision");
                        AwaitDuel(()=>t.View!=before,"guest move");
                    }else t.TestStep();
                    Pump(18);
                }
                AwaitDuel(()=>r.View!=null&&r.View.Over,"end");
                WCheck(t.View.Over&&a.S.CardRounds==1&&b.S.CardRounds==1&&t.View.Seats[1].Delta==r.View.Seats[1].Delta,"one payment");
                q.WildShot("guest");
                Click(q.TestCardWindow,"准备下一局");Click(q.TestCardWindow,"确认带入并准备");AwaitDuel(()=>t.CanStart,"ready again");
                Click(w,"再来一局");Click(w,"确认带入并开局");AwaitDuel(()=>t.Playing&&r.Playing,"new round");long beforeLeave=a.S.CardCoins;
                q.TestLeave();AwaitDuel(()=>!t.Playing&&t.Humans==1,"disconnect");
                WCheck(a.S.CardCoins==beforeLeave&&a.S.CardRounds==1,"disconnect");
                Console.WriteLine("PASS 8.7.0 invitation, terms, budget confirmation, peer + AI, chat, remote declarations, rematch and disconnect.");
            }finally{a.Cleanup();b.Cleanup();}
        }
    }
}
#endif
