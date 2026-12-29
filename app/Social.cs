using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    // One profile, one presence. Nothing binds a discovery socket until the
    // player explicitly chooses to go online. Hiding the panel keeps it alive.
    partial class Desk
    {
        LanPresence presence;
        readonly LanPopups popups=new LanPopups();
        bool promptName,refreshQueued;
        string invitedBy,opponentId;
        LanDuel rematchPrompt;
        int rankTab;
        static readonly LanPlayer[] Nobody=new LanPlayer[0];
        bool ViewingArena {get{return IsVisible&&!s.Mini&&page==5&&WindowState!=WindowState.Minimized;}}
        bool GamesBlocked {get{return RequiredPending||RequiredLocked;}}
        bool BusyHere {get{return GamesBlocked||ArenaLive||CardSeated||ArcadeOpen||Updating||choosingUpdate||host.Closed;}}
        // Results are enqueued on the socket worker. Give the final messages
        // time to leave before disconnecting the table or a finished duel.
        readonly System.Diagnostics.Stopwatch resultDelivery=new System.Diagnostics.Stopwatch();
        internal bool RequiredMatchActive {get{
            return CardsPlaying||ArcadeBusy||room!=null&&room.Phase==DuelPhase.Fighting||
                rps!=null&&(rps.Phase==RpsPhase.Choosing||rps.Phase==RpsPhase.Revealing)||
                resultDelivery.IsRunning&&resultDelivery.ElapsedMilliseconds<2000;
        }}
        internal void FinishBeforeRequired()
        {
            if(host.Closed||!RequiredLocked||RequiredMatchActive)return;
            ClearRematch();
            DisconnectLobby();
            if(table!=null)LeaveCards();
            if(cardWindow!=null)HideCards();
            CloseArena();
        }
        bool HasInvitation {get{return presence!=null&&(presence.IsPairing||presence.Incoming!=null||presence.Outgoing!=null);}}
        string MyId {get{return presence==null?"local":presence.Id;}}
        LanPlayer[] Friends {get{
#if TEST
            if(TestRoster!=null)return TestRoster;
#endif
            return presence==null?Nobody:presence.Peers;
        }} 
        string ServiceError {get{return presence==null?"":presence.Status??"";}}
#if TEST
        internal int TestLocalPort,TestRemotePort;
        internal int[] TestCardPorts;
        internal LanPlayer[] TestRoster;
        internal LanPresence TestPresence {get{return presence;}}
        internal LanPopups TestPopups {get{return popups;}}
#endif
        internal void StartSocial()
        {
            promptName=string.IsNullOrEmpty(s.Nickname);
            if(!promptName&&s.LanEnabled)ConnectLobby();
        }
        internal void StopSocial()
        {
            DisconnectLobby();
            ForgetChats();popups.Dispose();
        }
        void PromptNickname()
        {
            if(!promptName||s.Mini||modal||!IsVisible||host.Closed)return;
            promptName=false;
            if(string.IsNullOrEmpty(s.Nickname))EditNickname();
        }
        void ConnectLobby()
        {
            if(GamesBlocked||PreparingRestart||presence!=null||host.Closed||!s.LanEnabled||string.IsNullOrEmpty(Leaderboard.CleanName(s.Nickname)))return;
#if TEST
            if(TestLocalPort<=0||TestRemotePort<=0)return;
            presence=TestCardPorts==null?new LanPresence(Dispatcher,TestLocalPort,TestRemotePort):new LanPresence(Dispatcher,TestLocalPort,TestCardPorts);
#elif SANDBOX
            return;
#else
            presence=new LanPresence(Dispatcher);
#endif
            presence.Changed+=PresenceChanged;
            presence.Notice+=SocialNote;
            presence.Matched+=PlayFriend;
            presence.CardMatched+=MeetCards;
            presence.ChatReceived+=ReceiveChat;
            presence.ChatDelivered+=ConfirmChat;
            RefreshPresence();
        }
        void DisconnectLobby()
        {
            var old=presence;presence=null;
            invitedBy=null;popups.HideInvite();popups.HideRank();
            if(old==null)return;
            old.Changed-=PresenceChanged;
            old.Notice-=SocialNote;
            old.Matched-=PlayFriend;
            old.CardMatched-=MeetCards;
            old.ChatReceived-=ReceiveChat;
            old.ChatDelivered-=ConfirmChat;
            DisconnectChats();
            old.Dispose();
        }
        void SignOut()
        {
            if(CardSeated){OpenCards();CardToast("请先离开牌桌再下线");return;}
            s.LanEnabled=false;
            DisconnectLobby();host.Save();Build();
        }
        void SocialNote(string text)
        {
            if(host.Closed||string.IsNullOrWhiteSpace(text))return;
            if(CardSeated&&cardWindow!=null&&cardWindow.IsVisible)CardToast(text);
            else if(IsVisible&&!s.Mini&&WindowState!=WindowState.Minimized)Toast(text);
            else popups.Message(text);
        }
        LanPlayer Snapshot(DateTime now)
        {
            var local=Leaderboard.Local(s,MyId,BattleRules.Power(s).Total,BusyHere,now);
            if(local.Name.Length==0)local.Name="我";
            return local;
        }
        RankRow[] RankRows(int tab)
        {
            var now=DateTime.Now;
            return Leaderboard.Sort(Friends.Concat(new[]{Snapshot(now)}),tab,now);
        }
        internal void OpenRanks(int tab)
        {
            if(host.Closed)return;
            popups.HideRank();rankTab=tab;
            host.Open(5,1);
        }
        void ToggleRankReminders()
        {
            s.RankPopups=!s.RankPopups;
            if(!s.RankPopups)popups.HideRank();
        }
        void RefreshPresence()
        {
            if(presence!=null&&!host.Closed)presence.Tick(Snapshot(DateTime.Now));
        }
        internal void SocialPulse(DateTime now)
        {
            if(host.Closed)return;
            if(GamesBlocked&&HasInvitation)presence.Cancel();
            RefreshPresence();
            ShowRematchIfNeeded();
            // A pending invitation, update or fight gets precedence. Retrying
            // here covers a suspended desktop without replaying a day's alerts.
            if(presence!=null&&!HasInvitation&&!BusyHere&&
                Leaderboard.ClaimReminder(s,now)){
                HoldChat();PostponeDuringPlay();host.Save();
                popups.ShowRank(MyId,RankRows,OpenRanks);
            }
            ChatPulse();
            if(ViewingArena&&!modal){
                UpdateLobbyStatus();
                if(sub==1)UpdateBoard();
                else if(sub==0||sub==3)UpdateFriends();
            }
        }
        void PresenceChanged()
        {
            if(host.Closed||presence==null)return;
            RefreshChatRoster();
            var p=presence;
            var request=p.Incoming;
            if(request==null){
                if(invitedBy!=null){invitedBy=null;popups.HideInvite();}
            }else if(BusyHere){
                p.Answer(false);
            }else if(invitedBy!=request.Id){
                HoldChat();PostponeDuringPlay();invitedBy=request.Id;
                popups.ShowInvite(request,delegate(bool yes){
                    if(host.Closed||presence!=p||p.Incoming==null||p.Incoming.Id!=request.Id)return;
                    p.Answer(yes&&!BusyHere);
                },false,p.RpsInvitation,p.CardKind,p.CardUnit);
            }
            // Coalesce bursts of peer changes. Don't rebuild the window, close
            // a dialog or replace the button that is under the user's mouse.
            if(!ViewingArena||modal||refreshQueued)return;
            refreshQueued=true;
            Dispatcher.BeginInvoke(new Action(delegate{
                refreshQueued=false;
                if(!host.Closed&&ViewingArena&&!modal){
                    UpdateLobbyStatus();
                    if(sub==0||sub==3)UpdateFriends();
                    else if(sub==1)UpdateBoard();
                }
            }),DispatcherPriority.Background);
        }
        void SendInvitation(string id,bool guess=false)
        {
            var p=presence;
            if(p==null||BusyHere||host.Closed)return;
            if(p.Outgoing!=null&&p.Outgoing.Id==id){p.Cancel();return;}
            if(HasInvitation){Toast("当前已有邀请，请先处理。");return;}
            var peer=p.Peers.FirstOrDefault(v=>v.Id==id);
            if(peer==null||peer.Busy){Toast("好友已离线或正在忙。");return;}
            if(guess)p.InviteRps(id);else p.Invite(id);
            UpdateFriends();
        }
        void PlayFriend(LanLink link,bool hosting,LanPlayer peer)
        {
            if(host.Closed||presence==null||BusyHere){link.Dispose();return;}
            if(room!=null||rps!=null)CloseArena();
            popups.HideInvite();invitedBy=null;
            if(page==5&&modal)Dismiss();
            if(link.IsRps){BeginRps(link,hosting,peer);return;}
            opponentId=peer.Id;
            var game=new LanDuel(Dispatcher,link,hosting,s,peer.Name);
            AttachRoom(game);
        }

        void ClearRematch()
        {
            if(rematchPrompt==null)return;
            rematchPrompt=null;
            popups.HideInvite();
        }
        void ShowRematchIfNeeded()
        {
            var d=room;
            if(GamesBlocked||host.Closed||d==null||!d.DirectInvite||!d.Active||d.Phase!=DuelPhase.Finished||d.Ready||!d.PeerReady){
                ClearRematch();return;
            }
            if(rematchPrompt==d||(ViewingArena&&sub==0))return;
            HoldChat();rematchPrompt=d;
            var other=new LanPlayer{Id=opponentId,Name=d.Other.Name,Skin=d.Other.Look.Skin,Power=d.Other.Power};
            popups.ShowInvite(other,delegate(bool yes){
                if(GamesBlocked||host.Closed||d!=room||rematchPrompt!=d)return;
                rematchPrompt=null;
                if(yes)d.Accept();
                else{
                    CloseArena();
                    if(ViewingArena)Build();
                }
            },true);
        }

        void EditNickname()
        {
            if(host.Closed||s.Mini)return;
            if(CardSeated){OpenCards();CardToast("请先离开牌桌再改名");return;}
            if(HasInvitation){Toast("请先处理当前邀请，再修改昵称。");return;}
            bool named=!string.IsNullOrEmpty(s.Nickname),online=s.LanEnabled;
            var c=Dialog(named?"我的局域网名片":"给自己取个昵称",450);
            Box(c,20,59,352,82,Mint,15);
            Box(c,31,66,68,68,"#FFF5CD",34);
            PetArt(c,27,62,76,s,5,true);
            L(c,named?s.Nickname:"让好友一眼认出你",112,72,16,Ink,true,248);
            L(c,"私聊、对战和敲键榜都用这个名字",112,102,12,Green);
            L(c,"玩家昵称",21,159,13,Ink,true);
            var length=L(c,"",285,159,12,Sub,false,83);
            length.TextAlignment=TextAlignment.Right;
            Box(c,20,185,352,46,White,12,"#9BCDAD");
            var name=A(c,new TextBox{FontFamily=font,FontSize=16,Foreground=Art.B(Ink),
                Background=Brushes.Transparent,BorderThickness=new Thickness(0),Width=328,Height=38,
                VerticalContentAlignment=VerticalAlignment.Center,MaxLength=32,Text=s.Nickname??""},32,189);
            AutomationProperties.SetName(name,"玩家昵称");
            var hint=Paragraph(c,"",21,237,352,12);
            Action validate=delegate{
                length.Text=name.Text.Trim(' ').Length+" / 12";
                bool bad=name.Text.Length!=0&&Leaderboard.CleanName(name.Text)=="";
                hint.Foreground=Art.B(bad?Alert:Sub);
                hint.Text=bad?"请用 1 到 12 个字，至少含一个汉字、字母或数字。":"支持汉字、字母、数字、空格和 - _ ·";
            };
            name.TextChanged+=delegate{validate();};validate();
            name.Loaded+=delegate{name.Focus();name.SelectAll();};
            Box(c,20,270,352,99,Soft,12);
            I(c,"info",32,282,16,Green);
            L(c,"只在可信的局域网上线",55,280,13,Green,true);
            Paragraph(c,"同网段可见名片、战力、忙闲和敲键次数，可收发私聊。不会分享按键内容。下次启动自动上线，可在对战页下线。",33,303,327,12,Ink);
            Action<bool> apply=delegate(bool join){
                var chosen=Leaderboard.CleanName(name.Text);
                if(chosen.Length==0){
                    hint.Text="请填写有效昵称，长度为 1 到 12 个字。";
                    hint.Foreground=Art.B(Alert);name.Focus();return;
                }
                if(HasInvitation){Toast("请先处理当前对战邀请。");return;}
                promptName=false;s.Nickname=chosen;s.LanEnabled=join;
                Dismiss();host.Save();
                if(join){ConnectLobby();RefreshPresence();}else DisconnectLobby();
                if(join&&page==0){Navigate(5);return;}
                Build();
            };
            if(online){
                B(c,20,386,114,43,"取消",Dismiss,Faint,Ink);
                B(c,144,386,228,43,"保存昵称",()=>apply(true));
            }else{
                B(c,20,386,142,43,"仅保存昵称",()=>apply(false),Faint,Ink);
                B(c,172,386,200,43,"保存并上线",()=>apply(true));
            }
        }
    }
}
