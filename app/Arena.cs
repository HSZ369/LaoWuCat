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
        DesktopFight battlefield;
        bool returnAfterFight;
        internal bool OnBattlefield {get{return battlefield!=null;}}
        bool ArenaLive {get{return RpsLive||(room!=null&&room.Active&&(!room.IsPractice||room.Phase!=DuelPhase.Finished));}}
#if TEST
        internal bool LoopbackArena;
        internal int ArenaTestSpeed=1;
        internal DesktopFight Stage { get{return battlefield;} }
        internal LanDuel CurrentRoom {get{return room;}}
#endif
        internal void CloseArena()
        {
            StopRps();ClearRematch();opponentId=null;
            var old=room;room=null;
            if(old!=null)old.Dispose();
            StopFight();
            ResetArenaView();
        }
        void ResetArenaView()
        {
            arenaClock=arenaTotal=arenaKeys=arenaGap=arenaHistory=null;
            typingMeter=null;lastBalance=-1;ResetLobbyView();ResetRpsView();
        }
        void BackToArena(){CloseArena();Navigate(5);RefreshPresence();}
        void ExitArena()
        {
            if(room!=null&&ArenaLive&&room.Phase==DuelPhase.Fighting&&!room.IsPractice){
                Ask("离开对战？","现在离开，双方会断开连接。这局不计胜负，也不会消耗皮肤或抽奖券。","退出对战",BackToArena);
            }else BackToArena();
        }
        void ArenaPage()
        {
            if(rps!=null&&sub!=1){RpsPage();return;}
            var d=room;
            if(d==null||sub==1){ArenaLobby();return;}
            bool closed=d.Phase==DuelPhase.Closed;
            IconButton(body,0,1,33,"back","离开房间",ExitArena,White);
            L(body,closed?"连接已结束":d.Phase==DuelPhase.Waiting?(d.DirectInvite?"好友对战":"邀请好友"):d.Phase==DuelPhase.Connecting?"加入房间":d.IsPractice?"AI 对练":"好友对战",43,3,19,Ink,true);
            if(!closed&&d.Active&&(!d.IsPractice||d.Phase==DuelPhase.Fighting)){
                Box(body,235,6,66,24,Soft,12);
                arenaClock=L(body,"",235,8,13,Green,true,66,true);TickRoom(d.Seconds);
            }
            B(body,310,2,94,31,closed||d.Phase==DuelPhase.Finished?"返回大厅":d.IsPractice?"结束对练":d.Hosting?"关闭房间":"退出房间",ExitArena,White,Ink,11,12);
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
            if(lobbyPower!=null)lobbyPower.Text=PowerCaption();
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
        void PowerPage()
        {
            var stats=BattleRules.Power(s);
            // The shared tab strip occupies the top of each lobby page.
            var body=A(this.body,C(W,413),0,51);
            ArenaBanner(body,45);
            Chip(body,20,64,102,"AI 自动对战","#D5F3D6",Ink);
            L(body,"我的战力   ·   "+Catalog.NameOf(s.Skin),22,94,12.5,"#D4F6E1",true,187);
            arenaTotal=Num(body,"",19,104,46,White);
            L(body,"基础 100    ·    上限 1,000",22,171,11.5,"#C7E6D9");
            PetArt(body,222,42,154,s,26,s.Paused);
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
            I(body,"duel",3,365,19,Green);
            L(body,"联机战绩",29,365,13,Ink,true);
            L(body,Short(s.DuelWins)+" 胜   "+Short(s.DuelLosses)+" 负",105,365,13,Green,true,180);
            L(body,"对练不计战绩",293,366,12,Sub,false,109).TextAlignment=TextAlignment.Right;
            LobbyActions();
        }
        void ArenaHelp()
        {
            var help=Dialog("两只猫怎么打",542);
            Box(help,20,59,352,75,Soft,14);
            I(help,"duel",35,83,26,Green);
            L(help,"桌面自动开打，约 20 秒一局",75,71,15,Green,true);
            L(help,"不用选招，打完后桌宠自动归位。",75,99,12,Ink);
            L(help,"看猫咪自己出招",20,153,15,Ink,true);
            Paragraph(help,"两只猫各有 100 点生命。AI 会根据体力、血量和对手的动作决定是挥爪、飞扑、冲刺还是佯攻，也会格挡、闪避和反击。先把对方的生命打到 0 就赢。",20,181,352);
            L(help,"战力怎么算",20,263,15,Ink,true);
            Paragraph(help,"基础 100 分。除四款免费猫外，皮肤从普通到传说每款加 7、8、11、14、17 分，重复和装饰不加分。打字越多，战力越高。皮肤和打字各最多加 450 分。",20,291,352);
            L(help,"和朋友联机",20,370,15,Ink,true);
            Paragraph(help,"双方取名上线，点好友旁的「邀请」，对方同意后自动开打。看不到好友可用邀请码。双方看完才记战绩，不扣皮肤或抽奖券。",20,398,352);
            B(help,20,479,352,42,"知道了",Dismiss);
        }
        bool CanOpenRoom()
        {
            if(GamesBlocked)return false;
            if(CardSeated||ArcadeOpen){OpenCards();CardToast("请先离开当前游戏");return false;}
            if(HasInvitation){Toast("请先处理当前的对战邀请。");return false;}
            if(string.IsNullOrEmpty(s.Nickname)){EditNickname();return false;}
            if(Updating||choosingUpdate){Toast("更新完成后再创建或加入房间。");return false;}
            return room==null&&rps==null&&!host.Closed;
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
            Paragraph(c,"选择和好友处于同一网段的本机地址。邀请码包含此地址，仅发给可信好友。好友加入后自动开打。",20,58,352);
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
            Paragraph(c,"粘贴同一网段好友发来的 27 位邀请码，连接成功后直接在桌面开打。双方需使用相同的对战版本。",20,58,352);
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
            Dismiss();AttachRoom(d);
            return null;
        }
        internal void StartPractice()
        {
            if(GamesBlocked)return;
            if(CardSeated||ArcadeOpen){OpenCards();CardToast("请先离开当前游戏");return;}
            if(host.Closed)return;
            if(HasInvitation){host.Open(5,0);Toast("请先处理当前的对战邀请。");return;}
            if(RpsLive){host.Open(5,3);Toast("正在猜拳，请先完成本局");return;}
            if(rps!=null)StopRps();
            if(room!=null&&(!room.Active||room.IsPractice&&room.Phase==DuelPhase.Finished))CloseArena();
            if(room!=null||Updating){
                host.Open(5,0);
                Toast(Updating?"更新完成后再开始对练":"已在房间中，请先返回大厅");
                return;
            }
            AttachRoom(LanDuel.Practice(Dispatcher,s));
        }
        void AttachRoom(LanDuel d)
        {
            room=d;
            HoldChat();PostponeDuringPlay();popups.HideRank();
            if(page==5)sub=0;
#if TEST
            d.TestSpeed=ArenaTestSpeed;
#endif
            d.Changed+=delegate{
                if(room!=d||host.Closed)return;
                // A previously sent rematch request can be accepted remotely.
                if(GamesBlocked&&d.Phase==DuelPhase.Connecting){CloseArena();return;}
                if(d.Phase==DuelPhase.Fighting){
                    if(battlefield==null){
                        var stage=new DesktopFight(d,host.Pet,this,s.Size);
#if TEST
                        if(LoopbackArena)stage.Opacity=0;
#endif
                        battlefield=stage;
                        if(host.Pet.IsVisible)host.Pet.Hide();
                        if(IsVisible&&page==5&&!s.Mini&&WindowState!=WindowState.Minimized)WatchFight();
                        stage.Show();
                    }
                }else StopFight();
                ShowRematchIfNeeded();
                if(d.DirectInvite&&d.Phase==DuelPhase.Closed&&!ViewingArena)popups.Message(d.Notice);
                if(page==5&&!s.Mini&&IsVisible)Build();
            };
            d.Countdown+=TickRoom;
            d.Completed+=delegate(bool won){
                if(room!=d||host.Closed||d.IsPractice)return;
                s.RecordDuel(won);host.Save();resultDelivery.Restart();
                if(d.DirectInvite&&!returnAfterFight&&!ViewingArena)
                    popups.Message(won?"你的猫赢了！战绩已保存。":"对局结束，惜败一局。战绩已保存。");
            };
            if(!d.IsPractice&&ViewingArena)Build();
            d.Start();
        }
        void WatchFight()
        {
            returnAfterFight=true;
            Hide();
        }
        void StopFight()
        {
            var stage=battlefield;
            if(stage==null)return;
            battlefield=null;stage.Close();
            bool show=returnAfterFight;
            returnAfterFight=false;
            if(host.Closed)return;
            if(!s.Hidden&&!host.Pet.IsVisible){host.Pet.Show();host.Pet.RefreshPet();}
            if(show&&!IsVisible&&room!=null){
                bool activate=ShowActivated;
                try{ShowActivated=false;Show();}finally{ShowActivated=activate;}
            }
        }
        void WaitingRoom(LanDuel d)
        {
            bool waiting=d.Phase==DuelPhase.Waiting,closed=d.Phase==DuelPhase.Closed;
            Box(body,0,46,W,349,White,20);
            Box(body,130,65,144,144,closed?Peach:Soft,72);
            PetArt(body,123,57,158,d.Me.Look,closed?15:6,s.Paused);
            L(body,closed?"暂时无法继续":waiting&&!d.DirectInvite?"等待好友加入…":"正在连接好友…",0,221,19,Ink,true,W,true);
            if(d.DirectInvite&&!closed){
                Paragraph(body,"正在和「"+d.OpponentName+"」同步造型和战力，连接后会在桌面自动开打。",36,267,332,13).TextAlignment=TextAlignment.Center;
                B(body,0,412,W,46,"取消连接",BackToArena);
            }else if(waiting){
                L(body,"把下方的一次性邀请码发给好友",0,260,13,Sub,false,W,true);
                string code=d.Code;
                if(code.Length==27)code=code.Substring(0,9)+"  "+code.Substring(9,9)+"  "+code.Substring(18);
                Box(body,17,296,370,58,Soft,14);
                var label=L(body,code,18,313,18,Green,true,368,true);label.FontFamily=new FontFamily("Consolas");
                L(body,"好友加入后自动开打，邀请码随即失效。",0,364,11.5,Sub,false,W,true);
                B(body,0,412,W,46,"复制邀请码",delegate{
                    if(room!=d||d.Code.Length!=27)return;
                    try{Clipboard.SetText(d.Code);Toast("已复制，发给同一网段的好友即可");}
                    catch{Toast("剪贴板忙，请重试或手动输入邀请码");}
                });
            }else{
                string note=closed?d.Notice:"正在同步双方造型和战力，连接成功后两只猫会在桌面自动开打。";
                var para=Paragraph(body,note,36,267,332,13,closed?Alert:Sub);para.TextAlignment=TextAlignment.Center;
                B(body,0,412,W,46,closed?"回到对战大厅":"取消连接",BackToArena);
            }
            L(body,d.DirectInvite?"请在允许设备互连的局域网内对战。":"请遵守公司网络规定，不要向陌生人分享邀请码。",0,475,12,Sub,false,W,true);
        }
    }
}
