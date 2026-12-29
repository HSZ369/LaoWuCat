using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        static string MjWord(int f)
        {
            return f<0||f>27?"暗牌":f==27?"红中":"一二三四五六七八九"[f%9].ToString()+"万筒条"[f/9];
        }
        static string MjSuitInk(int f)
        {
            return f==27||f<9?"#B52938":f<18?"#25547D":"#0D755C";
        }
        static string MjMeldName(string id)
        {
            switch(id){
                case "chi":return "吃";case "peng":return "碰";case "an":return "暗杠";
                case "jia":return "加杠";case "ming":return "明杠";case "anbu":return "暗补";
                case "jiabu":return "加补";default:return "明补";
            }
        }
        string MjRelative(int seat)
        {
            return new[]{"我","下家","对家","上家"}[(seat+4-table.Me)%4];
        }
        string MjWho(int i)
        {
            return MjRelative(i)+" · "+(i+1)+" 号";
        }
        static FrameworkElement MjTile(Canvas c,int f,double x,double y,double width,bool light=false)
        {
            return A(c,MahjongArt.Tile(f,width,light,f==27),x,y);
        }
        static double MjFit(int count,double width,double height,double gap,double preferred)
        {
            if(count==0)return preferred;
            double best=0;
            for(int cols=1;cols<=count;cols++){
                int rows=(count+cols-1)/cols;
                double w=Math.Min((width+gap)/cols-gap,((height+gap)/rows-gap)/1.36);
                if(w>best)best=w;
            }
            return Math.Min(preferred,Math.Max(1,Math.Floor(best)));
        }
        int MjChosen
        {
            get{
                var hand=MjView.Seats[table.Me].Cards;
                return mjIndex>=0&&mjIndex<hand.Length?hand[mjIndex]:-1;
            }
        }
        void MahjongRiver(Canvas c,int seat,double x,double y,double width,double height,double preferred,bool detail=false)
        {
            var m=MjView.Mahjong;
            int[] row=m.Rivers[seat];
            Box(c,x,y,width,height,"#35233830",10,"#1BCEFFE1");
            if(row.Length==0){
                double mid=x+width/2,cy=y+height/2;
                A(c,new Artwork(40,36,40,36,d=>PawPrint(d,20,19,1.05,"#2FA4ECBF")){IsHitTestVisible=false},mid-20,cy-29);
                L(c,"尚未出牌",x,cy+8,12,"#95C9B7",false,width,true);
                return;
            }
            const double gap=2;
            double w=MjFit(row.Length,width-12,height-10,gap,preferred);
            int cols=Math.Max(1,(int)((width-12+gap)/(w+gap)));
            int rows=(row.Length+cols-1)/cols;
            double sx=x+(width-(cols*(w+gap)-gap))*.5;
            double sy=y+5;
            int chosen=MjChosen;
            if(detail){sy=y+Math.Max(5,(height-((w*1.36+gap)*rows-gap))*.5);if(rows==1)sx=x+(width-(row.Length*(w+gap)-gap))/2;}
            for(int j=0;j<row.Length;j++){
                int f=row[j];double px=sx+(j%cols)*(w+gap),py=sy+(j/cols)*(w*1.36+gap);
                int k=j-row.Length+m.Focus.Length;
                bool recent=m.From==seat&&k>=0&&k<m.Focus.Length&&m.Focus[k]==f&&m.Phase!="rob";
                if(recent)Box(c,px-1.5,py-1.5,w+3,1.36*w+3,"#FFD360",5,"#FFB128");
                var tile=MjTile(c,f,px,py,w,recent||chosen==f);
                if(recent&&mjAnimate&&!detail)Arrive(tile,0,-4,140);
                if(recent){
                    Box(c,px+w-6,py-1,7,7,"#FF7643",4,"#FFF9E4").IsHitTestVisible=false;
                }
                if(detail)tile.ToolTip="第 "+(j+1)+" 张 · "+MjWord(f)+(recent?" · 刚打出":"");
            }
        }
        void MahjongSeatButton(Canvas panel,int seat)
        {
            var b=B(panel,0,0,panel.Width,panel.Height,"查看"+MjRelative(seat)+"牌面",()=>{
                mjSeat=seat;CardShow("mj-seat");
            },null,White,14);
            b.Content=null;b.Background=Brushes.Transparent;
            b.ToolTip=MjWho(seat)+"  "+SeatName(table.People[seat])+"  ·  放大牌河、吃碰杠和亮牌";
        }
        Canvas MahjongPanel(Canvas c,int seat,double x,double y,double width,double height)
        {
            bool mine=seat==table.Me,turn=MjView.Turn==seat;
            var p=A(c,C(width,height),x,y);
            var basePanel=Box(p,0,0,width,height,turn?"#286F5E":mine?"#175D50":"#19584F",15,turn?Sand:mine?"#6CB7A0":"#568F7F");
            basePanel.BorderThickness=new Thickness(turn?2:1);
            if(turn)Box(p,width/2-23,1,46,3,Sand,2);
            return p;
        }
        static void MjBacks(Canvas c,int count,double x,double y,double width,double size)
        {
            if(count<=0)return;
            double step=Math.Min(size+1,(width-size)/Math.Max(1,count-1));
            for(int j=0;j<count;j++)MjTile(c,-1,x+step*j,y,size);
        }
        double MahjongMelds(Canvas c,int seat,double left,double top,double width,double size,int columns)
        {
            var sets=MjView.Mahjong.Melds[seat];
            if(sets.Length==0)return 0;
            double rowHeight=Math.Ceiling(size*1.36)+6;
            double y=top;
            int chosen=MjChosen;
            for(int j=0;j<sets.Length;j+=columns){
                var batch=sets.Skip(j).Take(columns).ToArray();
                double cell=(width+5)/batch.Length-5;
                int n=0;
                foreach(var g in batch){
                    double start=left+n++*(cell+5);
                    double icon=g.Kind=="chi"||g.Kind=="peng"?17:22;
                    double w=Math.Min(size,(cell-icon-4)/g.Tiles.Length);
                    double ty=y+(rowHeight-1.36*w)/2;
                    string mark=MjMeldName(g.Kind);
                    Box(c,start,y+1,cell,rowHeight-2,"#44012623",6);
                    var tag=L(c,mark.Length>1?mark[0]+"\n"+mark[1]:mark,start,y+(rowHeight-(mark.Length>1?24:14))*.5,10.6,Sand,true,icon,true);
                    tag.LineHeight=12;
                    double draw=start+icon+(cell-icon-g.Tiles.Length*w)/2-1;
                    foreach(int f in g.Tiles){
                        MjTile(c,f,draw,ty,w,f>=0&&f==chosen);draw+=w;
                    }
                }
                y+=rowHeight;
            }
            return y-top;
        }
        void MahjongSide(Canvas c,int seat,double x,double y)
        {
            const double width=235,height=414;
            var p=MahjongPanel(c,seat,x,y,width,height);
            var v=MjView;var m=v.Mahjong;var a=v.Seats[seat];var who=table.People[seat];
            bool turn=v.Turn==seat,won=m.Winners.Contains(seat);
            Box(p,12,12,46,46,turn?"#FFDB90":"#D6EDDA",23);
            PetArt(p,12,12,46,new Outfit{Skin=who.Skin},5,true).IsHitTestVisible=false;
            L(p,MjWho(seat),68,10,13,turn?Sand:Ice,true,121);
            L(p,SeatName(who),68,31,15.2,White,true,155);
            if(seat==m.Dealer)Chip(p,178,9,43,"庄",Sand,Amber);
            else if(won)Chip(p,178,9,43,"胡",Sand,Amber);
            else I(p,"right",204,12,16,Ice);
            double top=64;
            if(v.Over){
                double tile=Math.Min(26,210.0/Math.Max(1,a.Cards.Length)-1);
                for(int i=0;i<a.Cards.Length;i++)MjTile(p,a.Cards[i],12+i*(tile+1),top,tile);
                top+=Math.Ceiling(tile*1.36)+4;
            }else{
                MjBacks(p,a.Count,12,top+2,148,13.2);
                L(p,"手牌 "+a.Count,151,top,12.4,Ice,true,70).TextAlignment=TextAlignment.Right;
                top+=27;
            }
            var sets=m.Melds[seat];
            if(sets.Length!=0)top+=MahjongMelds(p,seat,11,top,213,22,2)+3;
            L(p,"牌河  "+m.Rivers[seat].Length,13,top+5,12.5,Ice,true,75);
            string action=turn?"行动中":m.Locked[seat]?"已锁手":m.Openings[seat]!=""?"已亮牌":a.Label==""?"等待出牌":a.Label;
            L(p,action,85,top+5,12.5,turn?Sand:m.Openings[seat]!=""?Sand:"#D4EFE3",true,135).TextAlignment=TextAlignment.Right;
            top+=30;
            MahjongRiver(p,seat,9,top,217,height-top-10,32);
            MahjongSeatButton(p,seat);
        }
        void MahjongAcross(Canvas c,int seat,double x,double y)
        {
            var v=MjView;var m=v.Mahjong;var a=v.Seats[seat];var sets=m.Melds[seat];
            bool mine=seat==table.Me,turn=v.Turn==seat;
            const double width=408,height=167;
            var p=MahjongPanel(c,seat,x,y,width,height);
            Box(p,11,8,26,26,seat==m.Dealer?Sand:Ice,13);
            if(mine)I(p,"home",16,13,16,Jade);
            else PetArt(p,11,8,26,new Outfit{Skin=table.People[seat].Skin},5,true).IsHitTestVisible=false;
            string name=mine?"我的牌河  ·  "+(seat+1)+" 号":MjWho(seat)+"  "+SeatName(table.People[seat]);
            L(p,name,45,10,14,White,true,181);
            double more=mine?163:230;
            if(seat==m.Dealer){Chip(p,more,10,33,"庄",Sand,Amber);more+=36;}
            if(m.Openings[seat]!=""){Chip(p,more,10,48,"亮牌","#B7E5CB",Jade);more+=51;}
            if(m.Locked[seat]&&more<263)Chip(p,more,10,44,"锁手","#FFE3AF",Amber);
            int n=m.Rivers[seat].Length;
            L(p,(mine?"已出 ":"牌河 ")+n+" 张",305,11,12,turn?Sand:Ice,true,71).TextAlignment=TextAlignment.Right;
            I(p,"right",381,13,16,Ice);
            double y0=41;
            if(!mine||sets.Length!=0){
                double mw=Math.Min(sets.Length==4?338:372,sets.Length*100);
                if(!mine){
                    double avail=386-mw;
                    if(!v.Over){
                        if(avail>55){
                            double sz=Math.Min(19,Math.Max(10,(avail-47)/Math.Max(1,a.Count)));
                            MjBacks(p,a.Count,12,57-sz*.68,Math.Max(15,avail-46),sz);
                            double textX=Math.Min(avail-35,18+(sz+1)*a.Count);
                            L(p,a.Count+" 张",textX,48,12,Ice,true,39,true);
                        }else L(p,a.Count+" 张",12,48,12,Ice,true,avail,true);
                    }else if(avail>8&&a.Cards.Length>0){
                        double sz=Math.Min(20,avail/a.Cards.Length-1);
                        if(sz>0)for(int j=0;j<a.Cards.Length;j++)MjTile(p,a.Cards[j],12+j*(sz+1),56-sz*.68,sz);
                    }
                }
                if(sets.Length>0)MahjongMelds(p,seat,mine?11:397-mw,38,mine?Math.Min(386,sets.Length*121):mw,21,4);
                y0=76;
            }
            MahjongRiver(p,seat,9,y0,390,height-y0-8,31);
            MahjongSeatButton(p,seat);
        }
        void MahjongStatus(Canvas c)
        {
            var v=MjView;var m=v.Mahjong;
            var box=A(c,C(408,67),268,184);
            Box(box,0,0,408,67,"#0D3936",15,"#529784");
            Box(box,73,10,1,47,"#4496C3AB",0);
            L(box,"牌墙剩余",1,7,11,Ice,true,70,true);
            L(box,m.Left+"",1,21,26,m.Left<=8?"#FF9875":White,true,70,true);
            int count=m.Focus.Length;
            double x0=83;
            if(count==0){
                ArtCat(box,106,34,39);x0=133;
            }else foreach(int f in m.Focus){MjTile(box,f,x0,7,39,true);x0+=42;}
            if(count>0)x0+=5;
            var log=B(box,0,0,408,67,"牌桌最近动作",()=>CardShow("mj-log"),null,White,15);
            log.Content=null;log.ToolTip="查看最近十条公开动作  ·  F2";
            var status=cardClock=L(box,MahjongTimer(),x0,9,16.1,Sand,true,398-x0);
            if(!MjReplay&&!v.Over&&v.Turn!=table.Me)status.Foreground=Art.B(Ice);
            string detail=v.Note;
            if(!v.Over&&m.Phase=="opening")detail=m.Red?"起手四红中":"起手亮牌 · 计分后继续";
            else if(m.Phase=="sea")detail="最后一张 · 海底漫游";
            else if(m.Phase=="rob")detail="抢杠确认 · "+v.Note;
            else if(!v.Over&&m.Phase=="turn"&&m.Draw>=0&&m.Focus.Length==0&&table.Me==v.Turn)detail="摸到 "+MjWord(m.Draw)+"   ·   "+v.Note;
            var note=L(box,detail,x0,36,13.2,"#DDFAE9",true,398-x0);
            note.IsHitTestVisible=true;note.ToolTip=detail;
        }
    }
}
