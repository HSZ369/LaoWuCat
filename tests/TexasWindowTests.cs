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
        internal void TestProjectTexas(CardView v)
        {
            // Swap only the display fields in this isolated UI fixture.
            var a=table.View;
            a.Seats=v.Seats;a.Board=v.Board;a.Trick=v.Trick;a.Over=v.Over;a.Turn=v.Turn;
            a.Note=v.Note;a.Stage=v.Stage;a.Pot=v.Pot;a.History=v.History;a.Detail=v.Detail;
            texasTableView=false;texasPage=0;cardSheet="";CardBuild();
        }
    }
    partial class Checks
    {
        static CardView DisplayAllIn(long[] risk,int seed,bool fold)
        {
            var game=new CardTexas(100000,risk,3,seed);
            for(int j=0;j<40&&!game.Over;j++){
                var v=game.View(game.Turn);
                string id=fold?"fold":v.Actions.Any(a=>a.Id=="allin")?"allin":v.Actions.Any(a=>a.Id=="call")?"call":"check";
                Check(game.Apply(game.Turn,new CardMove(id)),"drive reference table");
            }
            Check(game.Over,"settled six");
            return game.View(0);
        }
        static void TexasWindowTests()
        {
            string dir=Path.GetFullPath("work/v850/qa/texas-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory("work/v850/proof");
            string before=UpdateClient.DataDirectory;
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var a=ArenaSeat(dir,false);var p=a.Panel;
            try{
                a.S.Total=8300000;a.S.Nickname="海风与甜甜圈";a.Save();
                Click(p,"棋牌");var w=p.TestCardWindow;p.StaticTable();
                Click(w,"德州扑克");Click(w,"6 人");Click(w,"100,000 币");p.ArcadeSample("six-setup");
                Click(w,"创建好友桌");p.StaticTable();p.ShowCardSheet("");
                var t=p.TestTable;
                Check(t.Size==6&&t.People.Length==6&&t.People.Count(x=>x.AI)==5,"five bot seats");
                p.ArcadeSample("six-lobby");
                Click(w,"减少 1 个 AI 席位");Check(t.Size==5,"resize 5");
                p.ArcadeSample("five-lobby");Click(w,"增加 1 个 AI 席位");Check(t.Size==6,"resize 6");
                Click(w,"开始游戏");Check(t.Playing&&t.View.Seats.Skip(1).All(i=>i.Cards.Length==0),"six initial hidden");
                p.ArcadeSample("six-play");Click(w,"查看 6 号手牌");p.ArcadeSample("six-private");Click(w,"返回牌桌");
                var even=Enumerable.Repeat(4000000L,6).ToArray();
                var mixed=new long[]{400000,800000,1600000,3200000,4000000,4000000};
                var pots=DisplayAllIn(mixed,353,false);var r=Desk.PotReview.Read(pots);
                Check(r!=null&&r.Pots.Length==5&&r.Show&&r.Pots.Sum(q=>q.Sum())==pots.Pot,"five exact layers");
                p.TestProjectTexas(pots);p.ArcadeSample("six-split");
                Click(w,"分池明细  ·  5 池  ›");p.ArcadeSample("six-pots");
                Click(w,"查看边池 4牌面");Check(TextOn(w,"额外下注另成边池"),"short stack ineligible");
                p.ArcadeSample("six-side");Click(w,"回看原牌桌");p.ArcadeSample("six-board");Click(w,"看牌局解析");
                var hidden=DisplayAllIn(even,77,true);p.TestProjectTexas(hidden);
                Check(Desk.PotReview.Read(hidden)!=null&&TextOn(w,"无需摊牌")&&hidden.Seats.Skip(1).All(q=>q.Cards.Length==0),"foldout stays private");
                p.ArcadeSample("six-fold");
                bool lost=false,tied=false,won=false,kicker=false;
                for(int i=0;i<7000&&!(lost&&tied&&won&&kicker);i++){
                    var v=DisplayAllIn(even,i,false);
                    var review=Desk.PotReview.Read(v);Check(review!=null&&review.Show&&review.Pots.Length==1,"all-in recap");
                    var winners=review.Winners(0);
                    if(winners.Contains(0)){
                        if(winners.Length>1&&!tied){
                            p.TestProjectTexas(v);Check(TextOn(w,"平局"),"visible tiebreak");
                            p.ArcadeSample("six-tie");tied=true;
                        }else if(winners.Length==1&&!won){
                            p.TestProjectTexas(v);Check(TextOn(w,"胜过"),"winner's reason");
                            p.ArcadeSample("six-win");won=true;
                        }
                    }else if(winners.Length==1){
                        var foe=review.Hands[winners[0]];var mine=review.Hands[0];
                        if(!lost&&foe.Name!=mine.Name){
                            p.TestProjectTexas(v);Check(TextOn(w,foe.Title)&&TextOn(w,mine.Title)&&TextOn(w,"胜过"),"best hands and reason");
                            p.ArcadeSample("six-loss");lost=true;
                        }
                        if(!kicker&&TexasShowdown.Compare(foe,mine).Contains("踢脚")){
                            p.TestProjectTexas(v);Check(TextOn(w,"踢脚"),"break tie by kicker");
                            p.ArcadeSample("six-kicker");kicker=true;
                        }
                    }
                }
                Check(tied&&lost&&won&&kicker,"six winners and tie fixtures");
                Check(a.S.CardCoins==8300000&&a.S.CardRounds==0,"display tests do not settle");
                p.TestLeave();
                Console.WriteLine("PASS six-player actual UI, 5/6 lobby, 5 pots, chips, best hands, ties, kicker, foldout privacy, no mutation");
            }finally{a.Cleanup();UpdateClient.DataDirectory=before;}
        }
    }
}
