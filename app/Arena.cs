using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        LanDuel room;
        TextBlock arenaClock,arenaTotal,arenaKeys,arenaGap,arenaHistory;
        Border typingMeter;
        int lastBalance=-1;
        bool ArenaLive {get{return room!=null&&room.Active;}}
#if TEST
        internal bool LoopbackArena;
        internal LanDuel CurrentRoom {get{return room;}}
#endif
        internal void CloseArena()
        {
            var old=room;room=null;
            if(old!=null)old.Dispose();
            ResetArenaView();
        }
        void ResetArenaView()
        {
            arenaClock=arenaTotal=arenaKeys=arenaGap=arenaHistory=null;
            typingMeter=null;lastBalance=-1;
        }
        void BackToArena(){CloseArena();Navigate(5);}
        void ExitArena()
        {
            if(ArenaLive&&(room.Phase==DuelPhase.Choosing||room.Phase==DuelPhase.Result)){
                Ask("离开对战？","现在离开，双方会断开连接。这局不计胜负，也不会消耗皮肤或抽奖券。","退出对战",BackToArena);
            }else BackToArena();
        }
        void ArenaPage()
        {
            var d=room;
            if(d==null){ArenaLobby();return;}
            bool closed=d.Phase==DuelPhase.Closed;
            IconButton(body,0,1,33,"back","离开房间",ExitArena,White);
            L(body,closed?"连接已结束":d.Phase==DuelPhase.Waiting?"邀请好友":d.Phase==DuelPhase.Connecting?"加入房间":"抢鱼干",43,3,19,Ink,true);
            if(!closed&&d.Active&&d.Phase!=DuelPhase.Result){
                Box(body,235,6,66,24,Soft,12);
                arenaClock=L(body,"",235,8,13,Green,true,66,true);TickRoom(d.Seconds);
            }
            B(body,310,2,94,31,closed||d.Phase==DuelPhase.Finished?"返回大厅":d.Hosting?"关闭房间":"退出房间",ExitArena,White,Ink,11,12);
            if(d.Phase==DuelPhase.Waiting||d.Phase==DuelPhase.Connecting||closed)WaitingRoom(d);
            else ArenaMatch(d);
        }
        void TickRoom(int seconds)
        {
            if(arenaClock==null)return;
            arenaClock.Text=(seconds/60).ToString("00")+":"+(seconds%60).ToString("00");
            arenaClock.Foreground=Art.B(seconds<=10?Alert:Green);
        }
        void RefreshPower()
        {
            if(arenaTotal==null||room!=null)return;
            var stats=BattleRules.Power(s);
            if(lastBalance!=stats.Total){
                lastBalance=stats.Total;
                arenaTotal.Text=stats.Total.ToString();
                arenaKeys.Text="+"+stats.Typing;
                typingMeter.Width=146.0*stats.Typing/BattleRules.BonusCap;
            }
            arenaGap.Text=stats.NextTyping;
            arenaHistory.Text="累计 "+Short(s.Total)+" 次";
        }
        void ArenaLobby()
        {
            var stats=BattleRules.Power(s);
            L(body,"局域网对战",2,3,19,Ink,true);
            B(body,310,2,94,31,"玩法说明",ArenaHelp,White,Green,11,12);
            ArenaBanner(body,45);
            Chip(body,20,64,88,"抢鱼干  ·  1 对 1","#D5F3D6",Ink);
            L(body,"我的战力   ·   "+Catalog.NameOf(s.Skin),22,94,12.5,"#D4F6E1",true,187);
            arenaTotal=Num(body,"",19,104,46,White);
            L(body,"基础 100    ·    上限 1,000",22,171,11.5,"#C7E6D9");
            PetArt(body,222,42,154,s,6,s.Paused);
            Box(body,0,214,W,136,White,18);
            Box(body,201,235,1,93,Faint,0);
            for(int i=0;i<2;i++){
                int x=20+202*i;
                var fg=i==0?Green:Alert;
                I(body,i==0?"closet":"key",x,233,18,fg);
                L(body,i==0?"皮肤战力":"打字战力",x+24,232,13,Ink,true);
                var v=L(body,"+"+stats.Collection,x+99,230,16,fg,true,61);
                v.TextAlignment=TextAlignment.Right;
                var fill=Bar(body,x,266,146,6,stats.Collection/(double)BattleRules.BonusCap,i==0?"#44B482":Orange,Faint);
                if(i==1){arenaKeys=v;typingMeter=fill;}
            }
            L(body,"已收藏 "+stats.Skins+" / "+Catalog.Cats.Length+" 款",20,285,12,Ink,true);
            L(body,"同款只计一次",20,308,11.5,Sub);
            arenaHistory=L(body,"",222,285,12,Ink,true,168);
            arenaGap=L(body,"",222,308,11.5,Sub,false,170);
            RefreshPower();
            I(body,"duel",3,369,19,Green);
            L(body,"我的战绩",28,369,13,Ink,true);
            L(body,Short(s.DuelWins)+" 胜   "+Short(s.DuelLosses)+" 负",101,369,13,Green,true,175);
            L(body,"五局三胜",301,369,12,Sub,false,100).TextAlignment=TextAlignment.Right;
            B(body,0,404,196,49,"创建房间",CreateRoom,Ink,White,14,15);
            B(body,208,404,196,49,"加入房间",JoinRoom,Mint,Ink,14,15);
            L(body,"两台电脑需在同一网段，使用前请确认公司允许设备互连。",0,466,11.5,Sub,false,W,true);
            L(body,"对战只交换造型、战力和对局数据，不发送按键记录。",0,487,11.5,Sub,false,W,true);
        }
        void ArenaHelp()
        {
            var help=Dialog("抢鱼干怎么玩",536);
            L(help,"先拿到 3 条鱼干就赢了",20,58,15,Green,true);
            Paragraph(help,"双方确认后开始。每回合有 60 秒，选定后无法修改。双方都锁定后同时亮招，每回合只发 1 条鱼干。",20,86,350);
            for(int i=0;i<3;i++){
                double x=20+119*i;
                Box(help,x,142,112,80,MoveWash[i],13);
                MovePicture(help,i,x+36,149,40);
                L(help,BattleRules.Moves[i]+" 克 "+BattleRules.Moves[(i+2)%3],x,193,12,Ink,true,112,true);
            }
            Paragraph(help,"同战力、同招式时，各有 50% 机会获胜。克制对方时加 25 个百分点，被克制时减 25 个百分点。战力差最多影响 8 个百分点。",20,235,352);
            L(help,"战力怎么算",20,315,15,Green,true);
            Paragraph(help,"基础 100 分。除初始三款外，每种猫按普通到传说分别加 7、8、11、14、17 分，重复和装饰不计。累计敲键越多，打字战力越高，前期提升更快。两项各封顶 450 分。",20,343,352,12.5);
            L(help,"进房时固定战力与造型。胜负只记战绩，不消耗收藏。",20,442,12,Green,true);
            B(help,20,476,352,41,"知道了",Dismiss);
        }
        bool CanOpenRoom()
        {
            if(Updating){Toast("更新完成后再创建或加入房间。");return false;}
            return room==null&&!host.Closed;
        }
        void CreateRoom()
        {
            if(!CanOpenRoom())return;
            string[] addresses;
            try{
#if TEST
                if(LoopbackArena)addresses=new[]{"127.0.0.1"};else
#endif
                addresses=LanLink.Addresses();
            }catch{addresses=new string[0];}
            int height=addresses.Length==0?334:244+Math.Min(2,addresses.Length-1)*45;
            var c=Dialog("选择局域网",height);
            Paragraph(c,"选择与好友相连的本机 IPv4 地址，点击后开放一个双人房间。邀请码包含这个地址，只发给可信的好友。",20,58,352);
            if(addresses.Length==0){
                Box(c,20,126,352,78,Peach);
                Paragraph(c,"没有可用的局域网地址。请先接入允许设备互连的有线网络或 Wi-Fi。",34,140,321,13,Alert);
                B(c,20,219,352,38,"重新检测",CreateRoom);
            }else{
                int area=height-190;
                var view=A(c,C(352,area),20,118);
                var list=Scroll(view,0,area,addresses.Length*50-6,false,352);
                for(int i=0;i<addresses.Length;i++){
                    string address=addresses[i];
                    var row=C(344,43);
                    I(row,"duel",13,12,19,Mint);L(row,address,41,10,15,White,true);
                    L(row,"在此建房",247,12,12,Mint,true);
                    I(row,"right",312,14,16,Mint);
                    Tile(list,0,50*i,row,"在此建房 "+address,()=>OpenRoom(true,address),Ink,12);
                }
            }
            Paragraph(c,"只有所选网卡会等待连接，3 分钟无人加入就关闭。请遵守公司网络规定，客户端不会修改防火墙。",20,height-63,352,12);
        }
        void JoinRoom()
        {
            if(!CanOpenRoom())return;
            var c=Dialog("加入好友的房间",306);
            Paragraph(c,"粘贴好友发来的 27 位邀请码。请确保两台电脑在同一网段，只加入你信任的房间。",20,58,352);
            Box(c,20,119,352,47,White,12,"#A7D5C0");
            var code=A(c,new TextBox{FontFamily=new FontFamily("Consolas"),FontSize=17,FontWeight=FontWeights.Bold,Width=328,Height=36,
                VerticalContentAlignment=VerticalAlignment.Center,MaxLength=64,CharacterCasing=CharacterCasing.Upper,Background=Brushes.Transparent,
                BorderThickness=new Thickness(0),Foreground=Art.B(Ink),IsUndoEnabled=false},32,124);
            InputMethod.SetIsInputMethodEnabled(code,false);
            AutomationProperties.SetName(code,"房间邀请码");
            var warning=Paragraph(c,"可用 Ctrl + V 粘贴，不区分大小写。",20,176,352,12);
            Action enter=delegate{
                string error=OpenRoom(false,code.Text);
                if(error!=null){warning.Text=error;warning.Foreground=Art.B(Alert);code.SelectAll();code.Focus();}
            };
            code.KeyDown+=delegate(object o,KeyEventArgs e){if(e.Key==Key.Enter){e.Handled=true;enter();}};
            B(c,20,241,352,44,"连接好友",enter);
            code.Loaded+=delegate{code.Focus();};
        }
        string OpenRoom(bool hosting,string value)
        {
            if(!CanOpenRoom())return "房间正在使用中。";
            LanLink link=null;
            LanDuel d;
            try{
#if TEST
                if(LoopbackArena)link=hosting?LanLink.TestHost():LanLink.TestJoin(value);else
#endif
                link=hosting?LanLink.Host(value):LanLink.Join(value);
                d=new LanDuel(Dispatcher,link,hosting,s);
            }catch(Exception ex){
                if(link!=null)link.Dispose();
                string message=(ex is ArgumentException||ex is InvalidOperationException)?ex.Message:"未能连接，请检查当前局域网是否可用。";
                if(hosting)Toast(message);
                return message;
            }
            Dismiss();room=d;
            DuelPhase previous=d.Phase;
            d.Changed+=delegate{
                if(room!=d||host.Closed)return;
                bool needsAttention=d.Phase==DuelPhase.Confirm&&previous!=d.Phase;
                previous=d.Phase;
                if(page==5&&!s.Mini)Build();
                if(needsAttention&&(page!=5||!IsVisible||s.Mini||WindowState==WindowState.Minimized)){
                    if(IsVisible&&!s.Mini&&WindowState!=WindowState.Minimized)Toast("好友已加入，请到「对战」确认开局");
                    else host.ArenaAlert();
                }
            };
            d.Countdown+=TickRoom;
            d.Completed+=delegate(bool won){if(room==d&&!host.Closed){s.RecordDuel(won);host.Save();}};
            Build();d.Start();
            return null;
        }
        void WaitingRoom(LanDuel d)
        {
            bool waiting=d.Phase==DuelPhase.Waiting,closed=d.Phase==DuelPhase.Closed;
            Box(body,0,46,W,349,White,20);
            Box(body,130,65,144,144,closed?Peach:Soft,72);
            PetArt(body,123,57,158,d.Me.Look,closed?15:6,s.Paused);
            L(body,closed?"暂时无法继续":waiting?"等待好友加入…":"正在连接好友…",0,221,19,Ink,true,W,true);
            if(waiting){
                L(body,"把下方的一次性邀请码发给好友",0,260,13,Sub,false,W,true);
                string code=d.Code;
                if(code.Length==27)code=code.Substring(0,9)+"  "+code.Substring(9,9)+"  "+code.Substring(18);
                Box(body,17,296,370,58,Soft,14);
                var label=L(body,code,18,313,18,Green,true,368,true);label.FontFamily=new FontFamily("Consolas");
                L(body,"仅对本房间有效，有人加入后立即失效。",0,364,11.5,Sub,false,W,true);
                B(body,0,412,W,46,"复制邀请码",delegate{
                    if(room!=d||d.Code.Length!=27)return;
                    try{Clipboard.SetText(d.Code);Toast("已复制，发给同一网段的好友即可");}
                    catch{Toast("剪贴板忙，请重试或手动输入邀请码");}
                });
            }else{
                string note=closed?d.Notice:"请保持房间开启。连接后双方都同意才会开始对战。";
                var para=Paragraph(body,note,36,267,332,13,closed?Alert:Sub);para.TextAlignment=TextAlignment.Center;
                B(body,0,412,W,46,closed?"回到对战大厅":"取消连接",BackToArena);
            }
            L(body,"请遵守公司网络规定，不要向陌生人分享邀请码。",0,475,12,Sub,false,W,true);
        }
    }
}
