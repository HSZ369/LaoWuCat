using System;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        // Local games never extend the four-game LAN protocol. A selected
        // game and a network room cannot own the wallet at the same time.
        int arcade=-1;
        bool savingPlay;
        int receiptPage;
        bool ArcadeOpen {get{return arcade==0||arcade==1;}}
        bool ArcadeBusy {get{return arcade==0?ReelBusy:arcade==1&&DerbyBusy;}}
        string ArcadeName {get{return arcade==0?"老虎机":"赛马";}}
        string ArcadeData {get{return arcade==0?s.Play.ReelsState:arcade==1?s.Play.RacesState:"";}}
        bool CommitPlay(PlayBook next,long net)
        {
            if(savingPlay||host.Closed||PreparingRestart||next==null||net>PetState.MaxTotal||
                net< -s.CardKeyIncome-s.CardGiftValue)return false;
            var before=s.Play;long old=s.CardNet;
            savingPlay=true;
            try{
                s.CardNet=net;s.Play=next;
                if(!host.SaveForUpdate()){
                    s.Play=before;s.CardNet=old;
                    return false;
                }
                // The main file is committed. Rotate that same transaction
                // into recovery, including credit, free turns and outcome.
                host.Save();
                return true;
            }finally{savingPlay=false;}
        }
        bool ArcadeSettle(string id,int cost,long payout,string detail,string nextState)
        {
            Guid token;
            if(!ArcadeOpen||cardSheet!=""||GamesBlocked||CardSeated||ArenaLive||Updating||choosingUpdate||
                host.Closed||savingPlay||!Guid.TryParseExact(id,"N",out token)||token==Guid.Empty||
                cost<0||cost>PlayBook.MaxStake||payout<0||payout>PlayBook.MaxReturn||s.CardCoins<cost||
                (nextState!=null&&nextState.Length>16384))return false;
            id=token.ToString("N");
            if(s.Play.Recent.Any(r=>r.Id==id))return false;
            var next=s.Play.Copy();
            long delta=payout-cost;
            if(arcade==0){next.Reels+=delta;next.ReelsState=nextState??"";}
            else{next.Races+=delta;next.RacesState=nextState??"";}
            string note=new string((detail??"").Where(ch=>!char.IsControl(ch)).Take(50).ToArray());
            next.Recent.Insert(0,new PlayReceipt{Kind=arcade,Id=id,Note=note,Cost=cost,Returned=payout,When=DateTime.Now.Ticks});
            if(next.Recent.Count>24)next.Recent.RemoveRange(24,next.Recent.Count-24);
            if(!CommitPlay(next,s.CardNet+delta))return false;
            HoldChat();PostponeDuringPlay();
            return true;
        }
        void ArcadeRefresh()
        {
            if(!ArcadeOpen||host.Closed||cardWindow==null||!cardWindow.IsVisible||cardSheet!="")return;
            CardBuild();
        }
        void SelectArcade(int n)
        {
            if(n<0||n>1||ArcadeOpen||CardSeated||GamesBlocked||host.Closed||Updating||choosingUpdate||
                ArenaLive||HasInvitation){CardToast("请先处理邀请或离开当前房间");return;}
            arcade=n;cardChoice=-1;cardSheet="";
            RefreshPresence();CardBuild();
        }
        void EndArcade()
        {
            if(!ArcadeOpen)return;
            int prev=arcade;arcade=-1;cardSheet="";
            if(prev==0)ReelStop();else DerbyStop();
            if(!host.Closed&&!RequiredLocked)RefreshPresence();
        }
        void ArcadeContent(Canvas c)
        {
            if(cardSheet=="rules"){
                if(arcade==0)ReelRules(c);else DerbyRules(c);
            }else if(arcade==0)ReelRender(c);else DerbyRender(c);
        }
        void ArcadeHistory(Canvas c)
        {
            var list=s.Play.Recent;
            int pages=Math.Max(1,(list.Count+4)/5);
            receiptPage=Math.Max(0,Math.Min(pages-1,receiptPage));
            L(c,"保留最近 24 条记录，金额为本局净变化",18,52,12,Sub);
            int i=0;
            foreach(var item in list.Skip(receiptPage*5).Take(5)){
                double y=77+i++*53;
                long delta=item.Returned-item.Cost;
                Box(c,16,y,336,49,White,11,Faint);
                L(c,(item.Kind==0?"老虎机":"赛马")+"   "+new DateTime(item.When).ToString("MM/dd  HH:mm",CultureInfo.InvariantCulture),27,y+4,12,Ink,true,190);
                var gain=L(c,CardRules.Signed(delta),191,y+3,Math.Abs(delta)>=1000000000?11.5:13,delta>0?Green:delta<0?Alert:Sub,true,149);
                gain.TextAlignment=TextAlignment.Right;
                string full="投入 "+F(item.Cost)+"   返还 "+F(item.Returned)+(item.Note.Length==0?"":"  ·  "+item.Note);
                var line=L(c,full,27,y+24,11,Sub,false,313);
                line.IsHitTestVisible=true;line.ToolTip=full;
            }
            if(list.Count==0){
                ArtCat(c,184,165,112);
                L(c,"玩一局老虎机或赛马后，明细会显示在这里",14,240,13,Sub,true,340,true);
            }
            IconButton(c,116,341,29,"back","上一页记录",()=>{receiptPage--;CardBuild();},Soft).IsEnabled=receiptPage>0;
            L(c,(receiptPage+1)+" / "+pages,149,347,12,Ink,true,70,true);
            IconButton(c,223,341,29,"right","下一页记录",()=>{receiptPage++;CardBuild();},Soft).IsEnabled=receiptPage+1<pages;
            B(c,16,377,336,39,"回到明细",()=>CardShow("wallet"));
        }
        void ArcadeWallet(Canvas c)
        {
            Box(c,17,53,334,78,Ink,15);
            L(c,CardsPlaying&&table.Fee>0?"可用余额 · 预留入场费 "+F(table.Fee)+" 币":"当前可用",34,62,12,Sea,true);
            CardCoin(c,32,88,27);Num(c,F(VisibleCoins),70,79,VisibleCoins>999999999?21:27,Gold);
            string[] fields={"敲键收入","8.4.2 更新奖励","8.5.1 更新奖励","其他余额调整","牌局输赢","已付入场费","老虎机净额","赛马净额","计币局战绩"};
            string[] vals={"+"+F(s.CardKeyIncome),"+"+F(s.CardGift842Value),"+"+F(s.CardGift851Value),CardRules.Signed(s.CardAdjustment),
                CardRules.Signed(s.CardNet+s.CardFees-s.CardAdjustment-s.Play.Reels-s.Play.Races),
                CardRules.Signed(-s.CardFees),CardRules.Signed(s.Play.Reels),CardRules.Signed(s.Play.Races),
                F(s.CardRounds)+" 局  /  "+F(s.CardWins)+" 胜"};
            int row=0;
            for(int i=0;i<fields.Length;i++){
                if((i==1&&!s.CardGift842)||(i==2&&!s.CardGift851)||(i==3&&s.CardAdjustment==0))continue;
                L(c,fields[i],21,138+18*row,12,Sub);
                L(c,vals[i],131,137.5+18*row,12.5,vals[i].StartsWith("+")?Green:Ink,true,214).TextAlignment=TextAlignment.Right;
                row++;
            }
            Paragraph(c,"每敲 1 次赚 20 币。计币牌局另收半个底注，友谊局和作废局免费。虚拟币不支持充值、转让或提现。",21,306,325,11.8);
            B(c,16,374,177,41,"老虎机与赛马明细",()=>{receiptPage=0;CardShow("arcade-log");},Soft,Green);
            B(c,202,374,150,41,"知道了",()=>CardShow(""));
        }
    }
}
