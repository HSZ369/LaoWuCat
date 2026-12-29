#if TEST
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Input;

namespace LaoWuCat
{
    internal sealed partial class CardRoom
    {
        internal void KeepDrawing()
        {
            CardMove move;
            if(game.View(game.Turn).Actions.Any(o=>o.Id=="pass"))move=new CardMove("pass");
            else if(game.View(game.Turn).Actions.Any(o=>o.Id=="discard"))move=new CardMove("discard",game.Hands[game.Turn].Last());
            else move=game.Bot(game.Turn);
            if(!Play(game.Turn,move))throw new Exception("invalid long hand");
        }
    }
    partial class Desk
    {
        internal void VerifyRivers()
        {
            var x=MjView.Mahjong;
            int count=0;
            foreach(var img in Checks.Elements<Image>(cardPage)){
                var p=img.TranslatePoint(new Point(),cardPage);
                Checks.Check(p.X>=-1&&p.X+img.ActualWidth<=MahjongWidth+1&&p.Y>=-1&&p.Y+img.ActualHeight<=MahjongHeight-50,"every tile remains on the table");
                count++;
            }
            Checks.Check(count>=x.Rivers.Sum(r=>r.Length)+MjView.Seats[table.Me].Cards.Length,"no discarded tile omitted");
        }
    }
    partial class Checks
    {
        static void FrameFor(CardRoom t,string key,Func<CardView,bool> accept)
        {
            for(int seed=316;seed<800;seed++){
                var g=CardRules.Create(t.Kind,t.Unit,t.People.Select(i=>i.Budget).ToArray(),0,seed);
                int turn=0;
                while(!g.Over&&turn<165){
                    if(g.Turn==0&&accept(g.View(0))){
                        t.FixtureTiles(seed);
                        for(int j=0;j<turn;j++)t.TestStep();
                        Check(accept(t.View),"consistent replay "+key);
                        Console.WriteLine("PASS "+key+" seed "+seed+" decision "+turn);return;
                    }
                    Check(g.Apply(g.Turn,g.Bot(g.Turn)),"legal fixture");turn++;
                }
            }
            throw new Exception("No representative scene for "+key);
        }
        static void MahjongVisual()
        {
            string dir=Path.GetFullPath("work/v860/qa/vis-"+Guid.NewGuid().ToString("N"));
            string before=UpdateClient.DataDirectory;UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var h=ArenaSeat(dir,false);var p=h.Panel;
            try{
                h.S.Nickname="月下桂圆";h.S.Total=6293840;
                Click(p,"棋牌");p.StaticTable();
                var w=p.TestCardWindow;
                foreach(bool red in new[]{false,true}){
                    string prefix=red?"hz":"cs";
                    Click(w,"麻将");Click(w,red?"红中麻将":"长沙麻将");Click(w,"5,000 币");Click(w,"和 AI 玩");
                    var t=p.TestTable;p.StaticTable();
                    FrameFor(t,prefix+"-table",v=>v.Mahjong.Rivers.Sum(a=>a.Length)>=24&&
                        v.Mahjong.Melds.Sum(a=>a.Length)>=(red?1:3)&&v.Actions.Any(a=>a.Id=="discard")&&
                        (!red||v.Seats[0].Cards.Contains(27)));
                    p.TileShot(prefix+"-table");p.VerifyRivers();
                    Click(w,"查看下家牌面");p.TileShot(prefix+"-public");Click(w,"收起牌面");
                    FrameFor(t,prefix+"-wait",v=>v.Mahjong.Waits.Length>=2&&v.Mahjong.Advice>=0&&!v.Actions.Any(a=>a.Id=="hu"));
                    Click(w,"提示");p.TileShot(prefix+"-ready");p.VerifyRivers();
                    Click(w,"查看听牌");p.TileShot(prefix+"-waits");Click(w,"收起听牌");
                    string first=Elements<Button>(w).Where(b=>AutomationProperties.GetName(b).StartsWith("手牌 ",StringComparison.Ordinal))
                        .Select(b=>AutomationProperties.GetName(b)).First();
                    if(t.View.Mahjong.Advice==t.View.Seats[0].Cards[0])first=Elements<Button>(w).Where(b=>AutomationProperties.GetName(b).StartsWith("手牌 ",StringComparison.Ordinal))
                        .Select(b=>AutomationProperties.GetName(b)).Last(b=>!b.EndsWith(first.Split(' ')[2]));
                    var old=t.View;
                    Click(w,first);Check(t.View==old,"selection does not discard");
                    Click(w,first);Check(t.View!=old,"second press discards");
                    if(!red){
                        FrameFor(t,"three-way chi",v=>v.Actions.Count(a=>a.Id.StartsWith("chi"))==3);
                        Click(w,"吃 · 3 种");p.TileShot("cs-choice");
                        var option=t.View.Actions.First(a=>a.Id.StartsWith("chi"));
                        Click(w,"选择 "+option.Title);Check(t.View.Mahjong.Melds[0].Any(m=>m.Kind=="chi"),"chi confirmed");
                        FrameFor(t,"opening",v=>v.Actions.Any(a=>a.Id=="show"));
                        p.TileShot("cs-opening");Click(w,"亮牌计分");Click(w,"查看我牌面");p.TileShot("cs-exposed");Click(w,"收起牌面");
                    }
                    FrameFor(t,prefix+"-win",v=>v.Actions.Any(a=>a.Id=="hu")&&v.Actions.Any(a=>a.Id=="discard"));
                    p.TileShot(prefix+"-hu");
                    Click(w,"提示");var decline=Elements<Button>(w).First(b=>AutomationProperties.GetName(b).StartsWith("打出 ",StringComparison.Ordinal));
                    Click(w,AutomationProperties.GetName(decline));Check(t.Playing&&t.Paused,"hold prior to declining a win");
                    p.TileShot(prefix+"-confirm");Click(w,"返回看牌");Check(t.Playing&&!t.Paused,"resume after choice");
                    Click(w,t.View.Actions.First(a=>a.Id=="hu").Title);Check(t.View.Over,"confirm win");
                    p.TileShot(prefix+"-win");Click(w,"查看 1 号结算牌面");p.TileShot(prefix+"-combo");Click(w,"收起牌面");
                    Click(w,"再来一局");t.FixtureTiles(red?416:414);
                    bool shot=false;
                    for(int j=0;t.Playing&&j<210;j++){
                        if(t.View.Mahjong.Left<=1&&!shot){
                            p.TileShot(prefix+"-full");p.VerifyRivers();
                            Click(w,"查看对家牌面");p.TileShot(prefix+"-dense");Click(w,"收起牌面");shot=true;
                        }
                        t.KeepDrawing();
                    }
                    Check(shot&&!t.Playing&&t.View.Over,"table handles full rivers and draw");
                    p.TileShot(prefix+"-draw");p.TestLeave();
                }
                Console.WriteLine("PASS win confirmation, show, discard, chi, kongs, all four dense rivers, enlarged view and settlement");
            }finally{h.Cleanup();UpdateClient.DataDirectory=before;}
        }
    }
}
#endif
