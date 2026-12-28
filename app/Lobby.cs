using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        TextBlock lobbyPower,friendCaption,friendHint,boardScore,boardPlace,boardHeader,lobbyStatus;
        Border lobbyDot;
        Canvas friendList,boardList;
        TextBlock[] boardNumbers;
        string friendKey,boardKey;

        void ResetLobbyView()
        {
            lobbyPower=friendCaption=friendHint=boardScore=boardPlace=boardHeader=null;
            friendList=boardList=null;boardNumbers=null;lobbyStatus=null;lobbyDot=null;
            friendKey=boardKey=null;
        }
        void UpdateLobbyStatus()
        {
            if(lobbyStatus==null)return;
            bool available=presence!=null&&ServiceError.Length==0;
            lobbyDot.Background=lobbyStatus.Foreground=Art.B(available?Green:Alert);
            lobbyStatus.Text=available?"已上线":"重连中";
            lobbyStatus.ToolTip=available?"同网段发现已开启  ·  "+presence.LocalEndpoint:ServiceError;
        }
        void ArenaLobby()
        {
            L(body,"桌面对战",2,3,19,Ink,true);
            if(room!=null||rps!=null){
                B(body,278,2,126,31,rps==null?"返回对战":"返回猜拳",()=>Navigate(5),Ink,White,11,12);
            }else{
                if(s.LanEnabled){
                    lobbyDot=Box(body,98,14,7,7,Green,4);
                    lobbyStatus=L(body,"",111,8,12,Green,true);lobbyStatus.IsHitTestVisible=true;
                    UpdateLobbyStatus();
                    B(body,161,2,63,31,"下线",SignOut,White,Green,11,12);
                }else B(body,119,2,105,31,"局域网上线",EditNickname,Mint,Ink,11,12);
                B(body,231,2,71,31,string.IsNullOrEmpty(s.Nickname)?"取昵称":"改名",EditNickname,White,Green,11,12);
                B(body,309,2,95,31,"玩法说明",ArenaHelp,White,Green,11,12);
            }
            if(room==null&&rps==null){
                int[] tabs={0,3,1,2};
                Segments(body,new[]{"在线好友","猜拳对战","排行榜","我的战力"},Array.IndexOf(tabs,sub),i=>Navigate(5,tabs[i]),43);
            }
            else{
                Box(body,0,43,W,40,Soft,13);
                I(body,"chart",14,54,17,Green);L(body,"敲键排行榜",40,52,14,Green,true);
                L(body,"当前房间保留中",256,54,12,Sub,false,132).TextAlignment=TextAlignment.Right;
            }
            if(sub==2)PowerPage();
            else if(sub==1)BoardPage();
            else FriendsPage();
        }
        void LobbyActions()
        {
            B(body,0,458,102,44,"棋牌小窗",OpenCards,Ink,White,14,13);
            B(body,109,458,104,44,"开始 AI 对练",StartPractice,Mint,Ink,14,12);
            B(body,220,458,89,44,"创建房间",CreateRoom,Mint,Ink,14,13).ToolTip="备用方式，生成一次性邀请码";
            B(body,316,458,88,44,"加入房间",JoinRoom,Mint,Ink,14,13).ToolTip="输入好友分享的邀请码";
        }
        static string ShortId(string id)
        {
            return "#"+id.Substring(0,Math.Min(id.Length,4)).ToUpperInvariant();
        }
        string PowerCaption()
        {
            return "战力 "+BattleRules.Power(s).Total+"     今日 "+Short(s.Today)+" 次";
        }
        static void LobbyBanner(Canvas parent)
        {
            Box(parent,0,95,W,97,Ink,19).Background=Art.Fade("#143D39","#207B65",2);
            A(parent,new Artwork(W,97,W,97,dc=>{
                dc.PushClip(new RectangleGeometry(new Rect(0,0,W,97),19,19));
                Art.Dot(dc,332,45,89,89,"#0EFFFFFF","#1AFFFFFF",1.2);
                Art.Dot(dc,332,45,66,66,"#0BFFFFFF","#27FFFFFF",1.2);
                Art.Dot(dc,332,47,42,42,"#FFEDB2");
                Art.Shape(dc,"M0 107 Q107 72 233 92 Q339 74 409 78 V103Z","#25735F");
                Art.Dot(dc,332,87,35,4,"#45103D33");
                Art.Place(dc,242,66,.46,-23);Fish(dc,true);dc.Pop();
                TinyStar(dc,275,27,7,"#FFD778");TinyStar(dc,390,59,7,"#E6FFD6");
                TinyStar(dc,211,30,4,Mint);TinyStar(dc,373,12,4,"#FFFFE2");
                dc.Pop();
            }),0,95);
        }
        void FriendsPage()
        {
            if(sub==3)RpsBanner();else{
            LobbyBanner(body);
            PetArt(body,283,94,98,s,5,s.Paused);
            L(body,string.IsNullOrEmpty(s.Nickname)?"取昵称，认识在线好友":s.Nickname,18,109,s.Nickname.Length>10?15:18,White,true,231);
            lobbyPower=L(body,PowerCaption(),19,140,12.5,"#DCF9E7",true,228);
            L(body,presence==null?"单机模式  ·  仅自己可见":"我的临时编号  "+ShortId(MyId),19,162,11,"#BDE5D3",false,223);
            }
            friendCaption=L(body,"",2,204,14,Ink,true,165);
            friendHint=L(body,"",166,207,11.5,Sub,false,236);
            friendHint.TextAlignment=TextAlignment.Right;
            friendList=Scroll(body,234,211,211);
            UpdateFriends();
            if(sub==3)RpsActions();else LobbyActions();
        }
        void UpdateFriends()
        {
            if(friendList==null)return;
            var people=Friends.OrderBy(peer=>peer.Name,StringComparer.Ordinal).ThenBy(peer=>peer.Id,StringComparer.Ordinal).ToArray();
            var p=presence;
            bool guess=sub==3;
            var outgoing=p==null?null:p.Outgoing;
            var incoming=p==null?null:p.Incoming;
            string action=outgoing==null?"":outgoing.Id;
            string reply=incoming==null?"":incoming.Id;
            bool pairing=p!=null&&p.IsPairing;
            string error=ServiceError;
            var key=String.Join(";",people.Select(v=>v.Id+"|"+v.Name+"|"+v.Skin+"|"+v.Power+"|"+v.Busy+"|"+PeerUnread(v.Id)+"|"+ReadyChat(v.Id)+"|"+(guess&&p!=null&&p.CanRps(v.Id))))
                +":"+action+":"+reply+":"+pairing+":"+error+":"+(p!=null&&p.RpsInvitation)+":"+(p==null?"":p.LocalEndpoint);
            if(friendKey==key)return;
            friendKey=key;
            friendCaption.Text="在线好友  ·  "+people.Length;
            friendHint.Text=outgoing!=null?(pairing?"正在连接…":p.RpsInvitation?"已邀请猜拳，等待同意":"已发出邀请，等待同意"):
                incoming!=null?"收到邀请，请查看弹窗":p==null?"上线后可自动发现好友":p.OnBackup?"备用端口  ·  双方需 8.3.2+":guess?"双方使用 8.3.1 或更高版本":"同一网段  ·  可私聊、约战";
            friendList.Children.Clear();friendList.Height=Math.Max(211,people.Length*73-8);
            if(people.Length==0){
                EmptyFriends(p==null,error);return;
            }
            foreach(var v in people.Select((value,index)=>new {value,index})){
                var who=v.value;int y=v.index*73;
                bool sent=action==who.Id,asked=reply==who.Id;
                bool duplicate=people.Count(t=>t.Name==who.Name)>1||who.Name==s.Nickname;
                Box(friendList,0,y,396,65,White,15);
                Box(friendList,11,y+7,51,51,"#EFF6ED",26);
                A(friendList,Picture(Catalog.Find(who.Skin),51),11,y+6);
                Box(friendList,49,y+45,12,12,White,6);
                Box(friendList,51,y+47,8,8,who.Busy?Orange:"#36B87B",4);
                int unread=PeerUnread(who.Id);
                var name=L(friendList,who.Name,71,y+9,who.Name.Length>10?12:14,Ink,true,153);
                name.IsHitTestVisible=true;name.ToolTip=who.Name+"  "+ShortId(who.Id);
                L(friendList,"战力 "+who.Power+"   ·   "+(duplicate?ShortId(who.Id):Catalog.NameOf(who.Skin)),71,y+35,12,Sub,false,153);
                bool capable=ReadyChat(who.Id);
                var talk=B(friendList,230,y+15,69,35,"发消息",()=>ContactFriend(who.Id),capable?Ink:Soft,capable?White:Green,11,12);
                talk.ToolTip=capable?"打开一对一会话":"双方需更新至 8.3.0 或以上，并已上线";
                AutomationProperties.SetName(talk,"发消息 "+who.Name);
                if(unread>0)ChatBadge(friendList,294,y+14,unread);
                bool supported=!guess||p!=null&&p.CanRps(who.Id);
                string label=sent?"取消邀请":asked?"待回应":who.Busy?"忙碌中":!supported?"暂不可用":guess?"邀请猜拳":"邀请";
                var b=B(friendList,305,y+15,82,35,label,()=>SendInvitation(who.Id,guess),sent?Peach:Mint,sent?Alert:Ink,11,13);
                b.IsEnabled=sent&&!CardSeated||(supported&&!who.Busy&&!HasInvitation&&!CardSeated);
                if(!supported)b.ToolTip="请确认对方已升级到 8.3.1 并保持在线";
                AutomationProperties.SetName(b,label+" "+who.Name);
            }
        }
        void EmptyFriends(bool offline,string error)
        {
            var c=friendList;
            Box(c,0,0,396,211,White,17);
            Box(c,144,12,108,78,"#F8F1D9",39);
            PetArt(c,127,12,82,new Outfit{Skin="blue"},6,true);
            PetArt(c,192,11,82,new Outfit{Skin="orange"},5,true);
            bool failed=!String.IsNullOrEmpty(error);
            L(c,offline?"和同事的猫来一场对战":failed?"暂时无法发现好友":"正在等小伙伴上线",0,93,16,Ink,true,396,true);
            string reason=offline?"取名上线后，可以互发消息、约战和查看敲键榜。":
                failed?error:presence!=null&&presence.OnBackup?"已自动切换备用端口。请确认好友也升级到 8.3.2。":"双方在同一局域网上线后，好友会自动出现。";
            var msg=Paragraph(c,reason,14,121,368,12,failed?Alert:Sub);msg.TextAlignment=TextAlignment.Center;msg.MaxHeight=40;
            if(offline)B(c,109,158,178,37,string.IsNullOrEmpty(s.Nickname)?"取名并上线":"确认上线",EditNickname,Mint,Ink);
            else B(c,96,164,204,32,"看不到好友？",LanHelp,Soft,Green,11,12);
        }
        void LanHelp()
        {
            var c=Dialog("怎样找到好友",414);
            bool backup=presence!=null&&presence.OnBackup;
            string local=presence==null?"":presence.LocalEndpoint;
            Box(c,20,54,352,46,Mint,12);
            I(c,"info",32,69,17,Green);
            L(c,local.Length==0?"正在连接局域网…":"本机  "+local,57,67,13,Ink,true,310);
            string[] titles={"两台电脑都要上线","检查是否在同一网段","还找不到？试试邀请码"};
            string[] tips={backup?"原端口被占用，已切换到备用端口。两台电脑都升级到 8.3.2 后即可互相发现。":"建议两台电脑都升级到 8.3.2。保存昵称并上线，几秒后就能看到对方。",
                "使用允许设备互连的有线网络或 Wi-Fi。有些公司网络会隔离设备或限制广播。",
                "一方创建房间，把一次性邀请码发给对方。对方点「加入房间」，连接后自动开打。"};
            for(int j=0;j<3;j++){
                int y=117+78*j;Box(c,21,y+1,24,24,Mint,12);L(c,(j+1).ToString(),21,y+3,13,Green,true,24,true);
                L(c,titles[j],56,y,14,Ink,true);Paragraph(c,tips[j],56,y+23,311,12);
            }
            B(c,20,353,352,41,"知道了",Dismiss);
        }

        void BoardPage()
        {
            Segments(body,new[]{"日榜","周榜","总榜"},rankTab,k=>{rankTab=k;Build();},94,220);
            string period=rankTab==0?"每天零点更新":rankTab==1?"周一零点起算":"累计全部敲键";
            L(body,period,225,104,12,Sub,false,141).TextAlignment=TextAlignment.Right;
            IconButton(body,374,99,30,"info","排行榜说明",BoardHelp,White,Green,16);
            var banner=A(body,C(W,97),0,48);
            LobbyBanner(banner);
            PetArt(body,283,142,98,s,26,s.Paused);
            boardPlace=L(body,"",19,156,13,"#D2F2D6",true,244);
            boardScore=Num(body,"",17,174,32,White);
            boardHeader=L(body,"",3,251,12,Sub,true,275);
            L(body,"敲键次数",281,251,12,Sub,true,98).TextAlignment=TextAlignment.Right;
            boardList=Scroll(body,274,183,183);
            UpdateBoard();
            var strip=C(404,38);
            I(strip,"bell",14,10,17,s.RankPopups?Green:Sub);
            L(strip,"每日提醒",38,9,12.5,Ink,true);
            L(strip,"09:30  ·  12:00  ·  18:25",113,10,12.5,Green,true);
            bool on=s.RankPopups;
            Box(strip,345,8,44,22,on?Green:"#BECEC6",11);
            Box(strip,on?369:348,11,16,16,White,8);
            Tile(body,0,467,strip,"榜单提醒 "+(on?"已开启":"已关闭"),delegate{
                ToggleRankReminders();host.Save();Build(true);
                Toast(!s.RankPopups?"已关闭榜单提醒":presence==null?"上线后会按时提醒":"已开启每日三次提醒");
            },Soft,12);
        }
        void UpdateBoard()
        {
            if(boardList==null)return;
            var rows=RankRows(rankTab);
            var mine=rows.FirstOrDefault(v=>v.Player.Id==MyId);
            if(mine==null)return;
            string label=rankTab==0?"今日":rankTab==1?"本周":"累计";
            boardPlace.Text="我的"+label+"敲键   ·   "+(presence==null?"仅自己可见":"第 "+mine.Place+" 名");
            SetCount(boardScore,mine.Count,245,34);
            boardHeader.Text=presence==null?"单机模式  ·  上线后查看好友排名":
                ServiceError.Length!=0?"等待局域网恢复  ·  仅显示自己":"实时排名  ·  "+rows.Length+" 人"+(rows.Length<=Friends.Length?"  ·  部分好友日期不同":"");
            var key=String.Join(";",rows.Select(v=>v.Player.Id+"|"+v.Player.Name+"|"+v.Player.Skin+"|"+v.Place));
            if(boardKey!=key){
                boardKey=key;
                boardList.Children.Clear();boardList.Height=Math.Max(183,rows.Length*47-4);
                boardNumbers=new TextBlock[rows.Length];
                for(int j=0;j<rows.Length;j++)BoardRow(rows[j],j,rows);
            }
            for(int j=0;j<rows.Length;j++){
                var t=boardNumbers[j];string count=F(rows[j].Count);
                if(t.Text==count)continue;
                t.Text=count;t.FontSize=count.Length>12?12:15;
            }
        }
        void BoardRow(RankRow row,int index,RankRow[] rows)
        {
            var c=boardList;int y=index*47;
            var who=row.Player;bool me=who.Id==MyId;
            bool duplicate=rows.Count(v=>v.Player.Name==who.Name)>1;
            Box(c,0,y,396,43,me?"#DDF4E6":White,12);
            int rank=row.Place;
            if(rank<=3){
                string gold=rank==1?"#FFE186":rank==2?"#D9E7EE":"#FFD8B4";
                Box(c,13,y+9,25,25,gold,13);
                L(c,rank.ToString(),13,y+11,13,rank==1?"#82550E":rank==2?"#456179":"#8D4D2F",true,25,true);
            }else L(c,rank.ToString(),6,y+12,12,Sub,true,39,true);
            A(c,Picture(Catalog.Find(who.Skin),40),43,y+1);
            string suffix=duplicate?"  "+ShortId(who.Id):"";
            var title=(me?"我 · ":"")+who.Name;
            var caption=L(c,title,88,y+11,duplicate&&title.Length>10?11.5:13,me?Green:Ink,true,duplicate?129:177);
            if(duplicate)L(c,suffix.Trim(),213,y+13,10.5,Sub,true,49,true);
            caption.IsHitTestVisible=true;caption.ToolTip=presence==null?who.Name:who.Name+"  "+ShortId(who.Id);
            boardNumbers[index]=Num(c,"",267,y+10,15,me?Green:Ink);
            boardNumbers[index].Width=112;boardNumbers[index].TextAlignment=TextAlignment.Right;
        }
        void BoardHelp()
        {
            var c=Dialog("关于敲键榜",409);
            L(c,"谁会上榜？",20,58,15,Green,true);
            Paragraph(c,"同网段内取名上线的玩家，每隔几秒同步一次次数。好友下线后会离榜，再次上线时带回本机进度。数据由各自电脑提供，同分并列。",20,85,352);
            L(c,"次数怎么算？",20,163,15,Green,true);
            Paragraph(c,"日榜从本地零点开始，周榜从周一零点开始，总榜按累计次数排列。日期不同的好友只进总榜。",20,190,352);
            L(c,"什么时候提醒？",20,253,15,Green,true);
            Paragraph(c,"上线后每天 09:30、12:00、18:25 提醒。隐藏到托盘也能收到。错过 5 分钟后不再补发。",20,279,352);
            B(c,20,345,352,43,"知道了",Dismiss);
        }
    }
}
