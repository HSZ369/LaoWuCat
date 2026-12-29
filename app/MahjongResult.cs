using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        void MahjongReturnResult()
        {
            mjPlaying=mjTable=false;mjReplay=-1;mjIndex=-1;
            CardShow("");
        }
        void MahjongReplayStep(int index)
        {
            if(table.Review==null||table.Review.Count==0)return;
            mjPlaying=false;mjTable=false;mjIndex=-1;
            mjReplay=Math.Max(0,Math.Min(index,table.Review.Count-1));
            CardShow("");
        }
        void MahjongReviewBar(Canvas c)
        {
            int end=table.Review.Count-1;
            B(c,23,585,111,42,"返回结算",MahjongReturnResult,Ink,White,12,14);
            B(c,146,585,60,42,"开局",()=>MahjongReplayStep(0),Soft,Green,10,13).IsEnabled=mjReplay!=0;
            B(c,212,585,77,42,"上一步",()=>MahjongReplayStep(mjReplay-1),Mint,Ink,11,13).IsEnabled=mjReplay>0;
            B(c,295,585,76,42,mjPlaying?"暂停回放":"播放",delegate{
                if(mjReplay==end)mjReplay=0;
                mjPlaying=!mjPlaying;mjNextStep=DateTime.UtcNow.AddMilliseconds(1020);CardBuild();
            },Sand,Amber,11,13);
            B(c,377,585,77,42,"下一步",()=>MahjongReplayStep(mjReplay+1),Mint,Ink,11,13).IsEnabled=mjReplay<end;
            var bar=A(c,C(290,38),471,587);
            Bar(bar,0,15,290,7,mjReplay/(double)Math.Max(1,end),Green,"#D4E8DD");
            Box(bar,Math.Round(278.0*mjReplay/Math.Max(1,end)),12,13,13,Jade,7);
            bar.Background=Brushes.Transparent;bar.Cursor=Cursors.Hand;
            bar.ToolTip="点进度条跳到对应的一步";
            bar.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){
                MahjongReplayStep((int)Math.Round(e.GetPosition(bar).X*end/bar.Width));e.Handled=true;
            };
            L(c,mjReplay+" / "+end,766,594,14,Ink,true,68,true);
            B(c,839,585,81,42,"结尾",()=>MahjongReplayStep(end),Soft,Green,11,13).IsEnabled=mjReplay<end;
        }
        static string MjCombination(int[] group,bool seven,bool win)
        {
            if(group.Length>3)return "手牌";
            int j=Array.FindIndex(group,f=>f!=27);
            if(j<0)return group.Length==2?"百搭对":"百搭组";
            bool same=group.All(f=>f==27||f==group[j]);
            string type=group.Length==2?(seven?"对子":"将"):same?"刻子":"顺子";
            int[] represented=Enumerable.Range(0,group.Length).Where(i=>group[i]==27)
                .Select(i=>same?group[j]:group[j]-j+i).Distinct().ToArray();
            if(represented.Length>0)return (win?"胡 · ":"")+"中代"+string.Join("、",represented.Select(t=>MahjongView.Face(t)));
            return type+(win?" · 胡":"");
        }
        // Show each exposed group separately from the winner's concealed
        // decomposition. One physical instance of the winning face is marked.
        void MahjongFinalHand(Canvas c,CardView v,int seat,double x,double y,double width,double max,bool detail)
        {
            var m=v.Mahjong;var hand=v.Seats[seat].Cards;
            int winner=Array.IndexOf(m.Winners,seat);
            int target=winner<0?-1:m.WonTiles[winner];
            var groups=new List<int[]>();
            int exposed=m.Melds[seat].Length;
            groups.AddRange(m.Melds[seat].Select(a=>a.Tiles));
            if(m.Groups[seat].Length!=0)groups.AddRange(m.Groups[seat]);
            else if(hand.Length>0){
                if(winner>=0&&target>=0&&hand.Length%3==1&&hand.Count(f=>f==target)<4)
                    groups.Add(hand.Concat(new[]{target}).ToArray());
                else groups.Add(hand);
            }
            int count=groups.Sum(a=>a.Length);if(count==0)return;
            double margin=detail?10:7,gap=1;
            double size=Math.Min(max,Math.Floor((width-gap*(count-1)-margin*(groups.Count-1))/count));
            bool lit=false;
            for(int j=0;j<groups.Count;j++){
                var g=groups[j];double start=x;bool thisOne=false;
                foreach(int tile in g){
                    bool mark=!lit&&j>=exposed&&tile==target;
                    MjTile(c,tile,x,y,size,mark);
                    if(mark){lit=true;thisOne=true;}
                    x+=size+gap;
                }
                if(detail){
                    string title=j<exposed?MjMeldName(m.Melds[seat][j].Kind):winner<0?"手牌":MjCombination(g,m.Groups[seat].Length==7,thisOne);
                    L(c,title,start,y+size*1.36+4,12,thisOne?Sand:Ice,true,x-start,true);
                }
                x+=margin;
            }
        }
        void MahjongResult(Canvas c)
        {
            var t=table;var v=t.View;var m=v.Mahjong;int me=t.Me;
            var end=v.Seats[me];long net=end.Delta-t.Fee;
            var banner=Box(c,14,1,916,98,Jade,18);banner.Background=Art.Fade("#0E4941","#207965",22);
            A(c,new Artwork(916,98,916,98,d=>{
                d.PushClip(new RectangleGeometry(new Rect(0,0,916,98),18,18));
                Art.Dot(d,799,30,134,134,"#0BDAFFE7","#27D9FADF",1);
                Art.Dot(d,799,30,113,113,null,"#27D9FADF",1);
                Art.Dot(d,799,30,92,92,null,"#27D9FADF",1);d.Pop();
            }){IsHitTestVisible=false},14,1);
            L(c,m.Winners.Length==0?"本局流局":m.Winners.Length>1?"一炮多响":m.Winners[0]==me?"你胡牌了":(m.Winners[0]+1)+" 号胡牌",33,13,23,Sand,true,202);
            L(c,v.Note,34,55,14,White,true,406);
            Chip(c,233,21,81,m.Capped?"40 底封顶":t.Unit==0?"友谊局":"本局净额",m.Capped?Sand:Mint,Ink);
            L(c,CardResult(end,t.Unit),321,15,20,net>=0?Sand:"#FFD4C2",true,165);
            double bx=499;
            if(m.Birds.Length==0)L(c,"本局未翻鸟",bx,37,13,Ice,true);
            else{
                L(c,m.Red?"抓鸟":"扎鸟",bx,37,14,Ice,true);
                for(int i=0;i<m.Birds.Length;i++){
                    int tile=m.Birds[i];int hit=m.Hits[i];
                    double left=bx+48+63*i;
                    MjTile(c,tile,left,11,37,m.Red&&hit==1);
                    L(c,m.Red?(hit>0?"中鸟":"未中"):(hit+1)+" 号",left-10,65,12,m.Red&&hit==0?Ice:Sand,true,58,true);
                }
            }
            B(c,727,26,178,44,"计分明细  ›",()=>CardShow("mj-bill"),Sand,Amber,12,15);
            var order=m.Winners.Concat(Enumerable.Range(0,4).Where(i=>!m.Winners.Contains(i))).ToArray();
            for(int row=0;row<4;row++){
                int i=order[row];var person=t.People[i];var a=v.Seats[i];double y=108+row*100;
                bool win=m.Winners.Contains(i),mine=i==me;
                var tile=C(915,92);
                Box(tile,11,17,51,51,win?"#FFE2A5":"#E0F0E3",26);
                PetArt(tile,11,16,51,new Outfit{Skin=person.Skin},5,true).IsHitTestVisible=false;
                L(tile,(i+1)+" 号 · "+(mine?"我":MjRelative(i)),71,12,14,Ink,true,91);
                L(tile,SeatName(person),71,34,12.5,Sub,true,91);
                if(win)Chip(tile,71,58,65,i==m.Dealer?"庄 · 胡":"胡牌",Sand,Amber);
                else if(i==m.Dealer)Chip(tile,71,58,46,"庄家",Mint,Jade);
                MahjongFinalHand(tile,v,i,175,8,551,39,false);
                string title=a.Label;
                if(win){
                    int f=m.WonTiles[Array.IndexOf(m.Winners,i)];
                    if(f>=0)title+="  ·  胡 "+MjWord(f);
                }
                var label=L(tile,title,175,65,13,win?Amber:Green,true,548);
                label.ToolTip=title;
                L(tile,CardRules.Signed(a.Delta)+StakeSuffix(t.Unit),731,21,16,a.Delta<0?Alert:Green,true,151).TextAlignment=TextAlignment.Right;
                L(tile,m.NextDealer==i?"下局坐庄":"查看牌面",736,49,12,m.NextDealer==i?Amber:Sub,true,146).TextAlignment=TextAlignment.Right;
                I(tile,"right",886,37,17,Green);
                Tile(c,14.5,y,tile,"查看 "+(i+1)+" 号结算牌面",()=>{mjSeat=i;CardShow("mj-seat");},
                    win?"#FFF3D2":mine?"#E3F5E9":White,14,win?"#F0BB64":mine?"#9BD9BF":Faint);
            }
            L(c,t.Unit==0?"友谊局不扣币，不计战绩。":("我的牌局 "+CardRules.Signed(end.Delta)+" 币  ·  入场费 −"+F(t.Fee)+" 币  ·  余额 "+F(s.CardCoins)+" 币"),22,514,13.5,Ink,true,569);
            L(c,"金色标记胡牌  ·  各家数字未扣入场费",565,515,12,Sub,false,354).TextAlignment=TextAlignment.Right;
            string state=t.LockedForUpdate?"请先更新桌宠，再开始下一局":t.Stake==0?"余额不足，可返回后选择较低底注或友谊局":
                t.Humans==1?"本局已结束，回放可逐步查看自己的操作。":"同桌还在房间里，准备后就能再来一局。";
            L(c,state,22,541,12.5,Sub,false,887);
            B(c,19,577,166,48,"回看牌桌",delegate{mjTable=true;CardBuild();},Mint,Ink,13,14);
            B(c,196,577,165,48,"逐步回放",()=>MahjongReplayStep(0),Mint,Ink,13,14);
            if(t.Hosting){
                B(c,411,577,207,48,"回到房间",t.Lobby,Soft,Ink,13,14);
                B(c,628,577,295,48,t.CanStart?"再来一局":t.Stake==0?"余额不足":"等好友准备",
                    ()=>{if(!t.Begin())CardToast("请先确认所有人已准备");},Ink,White,13,15).IsEnabled=t.CanStart;
            }else{
                B(c,411,577,207,48,"离开牌桌",CardBack,Soft,Ink,13,14);
                CardReadyButton(c,628,577,295,48,true);
            }
        }
        void MahjongBill(Canvas c)
        {
            var t=table;var v=t.View;var m=v.Mahjong;
            string baseText=t.Unit==0?"1 底 = 2 分，友谊局不扣币":"1 底 = "+F(t.Unit)+" 币  ·  每人另付 "+F(t.Fee)+" 币";
            L(c,baseText,23,55,14,Green,true,692);
            string birds=m.Red?"抓到 1、5、9、红中，每只中鸟让每家多付 1 底。":"鸟从庄家数，中收付任一方该笔翻倍。小胡自摸在翻倍后加 1 底。";
            L(c,birds,23,81,12.5,Sub,false,690);
            double y=111;
            var host=A(c,C(689,270),21,y);
            var list=Scroll(host,0,270,m.Details.Length*38+3,false,689);
            foreach(var p in m.Details.Select((title,i)=>new{title,i})){
                Box(list,1,p.i*38,674,35,p.i%2==0?"#E2F1E9":White,9);
                var line=L(list,p.title,12,7+p.i*38,p.title.Length>44?12.3:13.5,Ink,true,653);
                line.IsHitTestVisible=true;line.ToolTip=p.title;
            }
            for(int i=0;i<4;i++){
                double x=23+(i%2)*345,z=393+i/2*36;
                Box(c,x,z,336,32,i==t.Me?Mint:Soft,8);
                var l=L(c,(i+1)+" 号  "+m.Lines[i],x+8,z+6,12.5,Ink,true,318);
                l.IsHitTestVisible=true;l.ToolTip=l.Text;
            }
            L(c,m.Capped?"净输赢最多 40 底，超额按比例分摊。":"每人输赢按净额显示，上限 40 底。",24,481,12.5,Sub,false,423);
            B(c,500,471,205,42,"返回结算",()=>CardShow(""),Ink,White,12,14);
        }
    }
}
