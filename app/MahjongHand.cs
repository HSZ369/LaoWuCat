using System;
using System.Collections.Generic;
using System.Globalization;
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
        static bool MahjongAllowed(CardOption discard,int[] hand,int index)
        {
            if(discard==null||index<0||index>=hand.Length||hand[index]<discard.Min||hand[index]>discard.Max)return false;
            return discard.Min!=discard.Max||index==hand.Length-1;
        }
        MahjongWait[] MahjongListening(CardView v,int drop)
        {
            var m=v.Mahjong;
            int me=table.Me;
            var hand=v.Seats[me].Cards;
            var fixedSets=m.Melds[me].Select(g=>{
                var copy=(int[])g.Tiles.Clone();
                if(g.Concealed)copy[0]=~copy[0];
                return copy;
            }).ToArray();
            var known=new int[28];
            for(int i=0;i<4;i++){
                foreach(int tile in m.Rivers[i])known[tile]++;
                if(i==me)continue;
                foreach(var set in m.Melds[i])if(!set.Concealed)foreach(int f in set.Tiles)if(f>=0)known[f]++;
            }
            return drop>=0?MahjongSolver.Advice(m.Red,hand,fixedSets,drop,known):MahjongSolver.Waits(m.Red,hand,fixedSets,known);
        }
        void MahjongPick(int index)
        {
            if(!MjActive||cardSheet!="")return;
            var v=table.View;var hand=v.Seats[table.Me].Cards;
            var option=v.Actions.FirstOrDefault(a=>a.Id=="discard");
            if(!MahjongAllowed(option,hand,index))return;
            if(mjIndex==index){MahjongDiscard();return;}
            mjIndex=index;CardBuild();
        }
        void MahjongRecommend()
        {
            if(!MjActive||cardSheet!="")return;
            var v=table.View;
            int i=Array.LastIndexOf(v.Seats[table.Me].Cards,v.Mahjong.Advice);
            if(i<0)return;
            mjIndex=i;CardBuild();
        }
        void MahjongDiscard()
        {
            if(!MjActive||cardSheet!="")return;
            var v=table.View;
            var option=v.Actions.FirstOrDefault(a=>a.Id=="discard");
            if(!MahjongAllowed(option,v.Seats[table.Me].Cards,mjIndex)){CardToast("请先点选一张可以打出的手牌");return;}
            // Protect against throwing away a winning hand by accident.
            if(v.Actions.Any(a=>a.Id=="hu")){CardShow("mj-skip");return;}
            MahjongSend(new CardMove("discard",MjChosen));
        }
        void MahjongSend(CardMove move)
        {
            if(!MjActive)return;
            int before=table.TileStep;
            cardSheet="";mjIndex=-1;
            if(!table.Act(move)){CardBuild();CardToast("牌桌刚有变化，请重新选择");}
            else if(CardSeated&&table.TileStep==before)CardBuild();
        }
        void MahjongRack(Canvas c)
        {
            var v=MjView;var m=v.Mahjong;
            var hand=v.Seats[table.Me].Cards;
            var discard=v.Actions.FirstOrDefault(a=>a.Id=="discard");
            bool can=MjActive&&discard!=null&&!MjReplay;
            bool draw=m.Draw>=0&&hand.Length>0&&hand[hand.Length-1]==m.Draw;
            if(mjIndex>=hand.Length)mjIndex=-1;
            L(c,"我的手牌",25,441,16,Ink,true);
            Chip(c,105,443,59,hand.Length+" 张",Mint,Jade);
            if(m.Dealer==table.Me)Chip(c,171,443,42,"庄家",Sand,Amber);
            var drop=MjChosen;
            var listen=!v.Over&&drop>=0?MahjongListening(v,drop):new MahjongWait[0];
            bool hu=v.Actions.Any(a=>a.Id=="hu");
            string hint="";
            if(hu)hint=m.Tip;
            else if(drop>=0)hint=MjWord(drop)+"  ·  "+(listen.Length==0?"再点此牌或按回车打出":"打出可听 "+listen.Length+" 种，未见 "+listen.Sum(t=>t.Left)+" 张");
            else if(v.Over)hint="本局已结束";
            else if(table.Paused)hint="对局已暂停";
            else if(table.AutoTiles)hint="AI 正在托管本局，点上方按钮随时接手";
            else if(m.Tip!="")hint=m.Tip;
            else hint=m.Red?"红中可代替任意牌成胡":"平胡需要 2、5、8 作将";
            L(c,hint,223,442,13.5,hu?Alert:Green,true,484,true);
            var desc=L(c,draw?"最右侧为新摸的牌":m.Locked[table.Me]?"已锁手":"",717,443,12,Sub,true,201);
            desc.TextAlignment=TextAlignment.Right;
            double gap=3,space=draw?14:0;
            double w=Math.Min(59,(888+gap-space)/Math.Max(1,hand.Length)-gap);
            double sx=(MahjongWidth-(w*hand.Length+gap*(hand.Length-1)+space))*.5;
            for(int j=0;j<hand.Length;j++){
                int i=j,f=hand[i];bool fresh=draw&&i==hand.Length-1;
                double x=sx+(w+gap)*j+(fresh?space:0);
                bool selected=mjIndex==i,allowed=can&&MahjongAllowed(discard,hand,i);
                double y=selected?466:472;
                var tile=C(w,Math.Ceiling(w*1.36)+(selected?6:0));
                if(fresh||selected)Box(tile,-1,-1,w+2,w*1.36+2,selected?"#E99A37":"#63B498",8);
                var face=MjTile(tile,f,0,0,w,selected);
                if(fresh&&mjAnimate)Arrive(face,6,-4,155);
                if(allowed){
                    var b=Tile(c,x,y,tile,"手牌 "+(i+1)+" "+MjWord(f),()=>MahjongPick(i),null,7);
                    b.ToolTip=selected?"再次点选，打出 "+MjWord(f):"选择 "+MjWord(f)+(fresh?" · 本轮摸牌":"");
                    b.Focusable=false;
                    if(!selected)b.MouseEnter+=delegate{tile.RenderTransform=new TranslateTransform(0,-3);};
                    b.MouseLeave+=delegate{tile.RenderTransform=null;};
                }else{
                    tile.ToolTip=MjWord(f)+(f==27?" · 可当百搭":"");
                    A(c,tile,x,y);
                }
                if(mjNames){
                    L(c,MjWord(f),x,554,13,selected?Amber:MjSuitInk(f),true,w,true);
                }
                if(selected)Box(c,x+6,574,w-12,3,"#FFAB38",2);
            }
        }
        void MahjongActions(Canvas c)
        {
            var v=table.View;var m=v.Mahjong;
            bool turn=MjActive;
            bool discard=turn&&v.Actions.Any(a=>a.Id=="discard");
            int f=MjChosen;
            double y=584;
            double left=24;
            if(discard){
                B(c,left,y,85,42,"提示",MahjongRecommend,Mint,Jade,12,14).IsEnabled=m.Advice>=0;
                left+=93;
            }
            var actions=turn?v.Actions.Where(a=>a.Id!="discard").ToList():new List<CardOption>();
            var groups=actions.GroupBy(a=>MahjongFamily(a.Id)).OrderBy(a=>a.Key=="pass"?0:a.Key=="hu"?2:1).ToList();
            int n=groups.Count+(discard?1:0);
            double buttons=Math.Min(610,n*(n<=2?152:n<=4?132:110));
            double edge=921-buttons;
            if(!table.Paused){
                int review=f<0?m.Advice:f;
                var waits=MahjongListening(v,review);
                if(waits.Length>0&&edge-left>90){
                    double w=Math.Max(80,Math.Min(358,edge-left-7));
                    var ready=C(w,42);
                    Box(ready,0,0,w,42,"#E2F2E9",12);
                    int take=Math.Min(waits.Length,Math.Max(0,(int)((w-86)/48)));
                    for(int i=0;i<take;i++){
                        MjTile(ready,waits[i].Tile,41+i*48,5,23);
                        L(ready,"×"+waits[i].Left,65+i*48,12,12.5,waits[i].Left==0?Sub:Jade,true);
                    }
                    L(ready,"听",11,9,16,Jade,true);
                    if(take<waits.Length)L(ready,take==0?waits.Length+" 种":"+"+(waits.Length-take),take==0?32:40+take*48,12,12,Green,true);
                    I(ready,"right",w-22,14,14,Green);
                    string msg=(review>=0?"打 "+MjWord(review)+" 后":"当前")+"听口，点击放大";
                    Tile(c,left,y,ready,"查看听牌",()=>CardShow("mj-waits"),null,12).ToolTip=msg;
                    left+=w+9;
                }
            }
            if(!turn){
                string status=table.Pending?"正在等待房主确认…":table.Paused?"暂停中":table.AutoTiles?"本局托管中":v.Turn==table.Me?"等待操作":"等待 "+SeatName(table.People[v.Turn])+" · "+v.Stage;
                if(left<600)L(c,status,left+3,y+10,14,Sub,true,670-left,left<60);
                B(c,729,y,190,42,table.AutoTiles?"现在接手":"本局记录",()=>{if(table.AutoTiles)table.ToggleTilesAI();else CardShow("mj-log");},Mint,Ink,11,14);
                return;
            }
            if(edge-left>151){
                string text=discard?(f>=0?"已选 "+MjWord(f):"点选手牌，再点一次打出"):m.Phase=="opening"?"可亮牌或跳过":m.Phase=="sea"?"海底最后一张":v.Stage;
                L(c,text,left+3,y+10,13,Sub,true,edge-left-8);
            }
            double step=n==0?0:buttons/n;
            foreach(var group in groups){
                string key=group.Key;
                var arr=group.ToArray();var first=arr[0];
                bool pass=key=="pass",hot=key=="hu"||key=="show",primary=key=="kong"||key=="peng";
                string label=arr.Length>1?(key=="chi"?"吃":key=="kong"?"杠":"补")+" · "+arr.Length+" 种":first.Title;
                Action act=delegate{
                    if(arr.Length>1){mjFamily=key;CardShow("mj-pick");}
                    else if(pass&&v.Actions.Any(a=>a.Id=="hu"))CardShow("mj-skip");
                    else MahjongSend(new CardMove(first.Id));
                };
                var button=B(c,edge+3,y,step-6,42,label,act,pass?"#E7EEEA":hot?Sand:primary?Ink:Mint,
                    pass?Sub:hot?Amber:primary?White:Ink,12,label.Length>=7?12.5:15);
                if(!m.Red&&key=="kong")button.ToolTip="开杠后翻两张并锁手，只能打出新摸到的牌";
                else if(key=="bu")button.ToolTip="从牌尾补一张，之后仍可自由出牌";
                else if(key=="show")button.ToolTip="按起手胡计分并公开本次手牌，继续这一局";
                else if(key=="pass")button.ToolTip="放弃本次响应";
                edge+=step;
            }
            if(discard){
                var go=B(c,edge+3,y,step-6,42,f>=0?"打出 "+MjWord(f):"出牌",MahjongDiscard,Ink,White,12,15);
                go.IsEnabled=f>=0;
            }
        }
        static string MahjongFamily(string id)
        {
            if(id.StartsWith("chi",StringComparison.Ordinal))return "chi";
            if(id.StartsWith("kong",StringComparison.Ordinal))return "kong";
            if(id.StartsWith("bu",StringComparison.Ordinal))return "bu";
            return id;
        }
        void MahjongPicks(Canvas c)
        {
            var v=table.View;
            var list=v.Actions.Where(a=>MahjongFamily(a.Id)==mjFamily).ToArray();
            var host=A(c,C(349,300),12,55);
            var scroll=Scroll(host,0,300,Math.Max(300,list.Length*88),false,349);
            for(int i=0;i<list.Length;i++){
                var option=list[i];
                int tile;
                if(!Int32.TryParse(option.Id.Substring(mjFamily.Length),NumberStyles.None,CultureInfo.InvariantCulture,out tile)||tile<0||tile>26)continue;
                var btn=C(328,78);
                for(int j=0;j<(mjFamily=="chi"?3:4);j++){
                    int f=tile+(mjFamily=="chi"?j:0);
                    MjTile(btn,f,11+j*44,10,42,mjFamily=="chi"&&v.Mahjong.Tile==f);
                }
                L(btn,option.Title,194,26,15,Ink,true,109,true);
                I(btn,"right",299,30,16,Green);
                Tile(scroll,5,i*88,btn,"选择 "+option.Title,()=>MahjongSend(new CardMove(option.Id)),Mint,13);
            }
        }
    }
}
