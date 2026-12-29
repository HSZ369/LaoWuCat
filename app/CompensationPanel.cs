using System;
using System.Windows.Automation;

namespace LaoWuCat
{
    partial class Desk
    {
        void ShowCardGift(bool current)
        {
            bool priorUnread=current&&s.CardGift842&&!s.CardGift842Seen;
            var c=Dialog("棋牌升级礼",325);
            Chip(c,134,17,64,current?"8.5.1":"8.4.2",Mint,Green);
            CardFeltGift(c,current?s.CardGift851Value:s.CardGift842Value);
            L(c,current?"升级礼已自动存入钱包，原有余额已保留。":"已存入你的棋牌钱包，可以直接开局。",14,196,14,Ink,true,364,true);
            L(c,priorUnread?"之前的 8.4.2 奖励已保留，两笔可在明细中查看。":current?"每份旧存档仅领一次，可在棋牌明细中查看。":"奖励单独记账，不增加敲键次数和抽奖券。",14,224,12,Sub,false,364,true);
            B(c,20,266,116,41,"知道了",Dismiss,Soft,Green,12,14);
            B(c,145,266,227,41,current?"查看棋牌钱包":"去看新牌桌",delegate{
                Dismiss();OpenCards();
                if(current&&cardWindow!=null&&cardWindow.IsVisible&&!CardSeated&&!ArcadeOpen)CardShow("wallet");
            });
            if(current)s.CardGift851Seen=true;
            if(!current||priorUnread)s.CardGift842Seen=true;
            host.Save();
            if(!host.Data.Failed)host.Save();
        }
        void CardFeltGift(System.Windows.Controls.Canvas c,long amount)
        {
            var box=Box(c,20,58,352,122,Felt,17);
            box.Background=Art.Fade("#103F37","#247F64",17);
            L(c,"本次更新赠送棋牌币",39,77,13,Sea,true);
            CardCoin(c,38,112,33);
            Num(c,"+"+F(amount),79,106,25,Gold);
            CardFan(c,2,251,73,.96);
        }
        string[] compensation;
        internal void QueueCompensation(string[] ids)
        {
            if(ids!=null&&ids.Length==2)compensation=ids;
        }

        // Startup in the tray stays quiet. Offer the gift once, on the first
        // normal home view, without covering chat, an invitation or a match.
        internal void ShowCompensation()
        {
            if(!IsVisible||s.Mini||page!=0||modal||host.Closed||HasInvitation||CardSeated||ArcadeOpen||GamesBlocked||
                Updating||ArenaLive||WindowState==System.Windows.WindowState.Minimized)return;
            if(s.CardGift851&&!s.CardGift851Seen){
                ShowCardGift(true);
                return;
            }
            if(s.CardGift842&&!s.CardGift842Seen){
                ShowCardGift(false);
                return;
            }
            if(compensation==null)return;
            var ids=compensation;compensation=null;
            var c=Dialog("联机修复补偿",405);
            Chip(c,159,17,63,"8.3.2",Mint,Green);
            L(c,"谢谢你的反馈，两款猫咪已经放进衣橱。",20,57,14,Sub,false,352);
            for(int i=0;i<2;i++){
                var item=Catalog.Find(ids[i]);int x=20+i*182;
                Box(c,x,92,170,221,Item.Wash[item.Rank],18);
                Box(c,x+31,102,108,108,"#9FFFFFFF",54);
                A(c,Picture(item,116),x+27,98);
                L(c,item.Name,x+3,211,15,Ink,true,164,true);
                L(c,item.Tier+"   ·   获得 1 份",x+4,234,12,Item.Inks[item.Rank],true,162,true);
                var b=B(c,x+12,263,146,37,"换上这款",delegate{
                    if(!s.Owns(item))return;
                    Dismiss();s.Set(0,item.Id);s.NewItems.Remove(item.Id);
                    host.Change();host.Save();Build();Toast("已换上"+item.Name);
                },White,Ink,12,13);
                AutomationProperties.SetName(b,"换上"+item.Name);
            }
            L(c,"不消耗抽奖券，重复皮肤可用于融合。",20,321,12,Sub,false,352,true);
            B(c,20,348,352,39,"收好啦",Dismiss);
            Compensation832.Acknowledge(host.Data,s);
        }
    }
}
