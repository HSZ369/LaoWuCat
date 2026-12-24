using System;
using System.Windows.Automation;

namespace LaoWuCat
{
    partial class Desk
    {
        string[] compensation;
        internal void QueueCompensation(string[] ids)
        {
            if(ids!=null&&ids.Length==2)compensation=ids;
        }

        // Startup in the tray stays quiet. Offer the gift once, on the first
        // normal home view, without covering chat, an invitation or a match.
        internal void ShowCompensation()
        {
            if(compensation==null||!IsVisible||s.Mini||page!=0||modal||host.Closed||HasInvitation||
                Updating||ArenaLive||WindowState==System.Windows.WindowState.Minimized)return;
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
