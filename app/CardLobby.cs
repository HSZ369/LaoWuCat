using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;

namespace LaoWuCat
{
    partial class Desk
    {
        static readonly string[] CardTag={"叫分 · 组队出牌","要牌 · 挑战庄家","看牌 · 加注博弈","抢庄 · 五张亮牛","258 将 · 扎两鸟","红中赖子 · 抓两鸟"};
        static readonly string[] CardAbout={"固定 3 人","2 – 4 人 + 庄家","2 – 6 人","2 – 4 人","四人 · 108 张","四人 · 112 张"};
        void CardMenu(Canvas c)
        {
            CardBanner(c,-1,82);
            L(c,"我的游戏币",16,8,12,Sea,true);
            CardCoin(c,15,30,25);
            cardFunds=Num(c,"",48,21,26,Gold);SetCount(cardFunds,s.CardCoins,155,26);
            L(c,"每敲 1 次赚 20 币",17,59,11.5,White,true);
            B(c,149,51,70,29,"明细  ›",()=>CardShow("wallet"),"#3732D2A3",White,11,11.5);
            L(c,"选择玩法",2,90,16,Ink,true);
            L(c,"六种好友牌局  ·  两种单人游戏",160,93,12,Sub,false,238).TextAlignment=TextAlignment.Right;
            MahjongEntry(c);
            string[] tint={"#FFE7D2","#DDF4E4","#DBEBFA","#F0E5FC","#FFE0DA","#FFF0C2"};
            string[] ink={"#8F401F","#155A46","#205375","#69408E","#9B342D","#7F431B"};
            for(int k=0;k<6;k++){
                int id=k;
                string title=k<4?CardRules.Names[k]:k==4?"老虎机":"赛马";
                var t=C(195,61);
                L(t,title,13,7,16,ink[k],true);
                L(t,k==0?"经典 · 单癞 · 天地":k<4?CardAbout[k]:k==4?"多线 · 免费转":"六马 · 看台实况",13,34,11.5,ink[k],true);
                if(k<4)CardFan(t,k,118,5,.58);
                else{
                    var icon=A(t,C(80,68),117,3);icon.IsHitTestVisible=false;
                    icon.RenderTransform=new ScaleTransform(.83,.83);
                    if(k==4)ReelIcon(icon);else DerbyIcon(icon);
                }
                Tile(c,(k%2)*205,187+k/2*68,t,title,delegate{if(id<4)ChooseCards(id);else SelectArcade(id-4);},tint[k],16);
            }
            bool online=presence!=null;
            Box(c,0,394,400,44,White,13,Faint);
            Box(c,14,412,8,8,online?Green:"#A0ABA4",4);
            L(c,online?"局域网在线 · "+Friends.Length+" 位好友":"未上线 · 可以直接和 AI 玩",31,407,12,Sub,true,234);
            B(c,271,400,121,32,online?"好友在线  ›":"局域网上线",()=>{if(online)CardShow("peers");else CardShow("name");},Soft,Green,10,12);
        }
        void CardSetup(Canvas c)
        {
            int k=cardChoice;
            CardBanner(c,k,86);
            L(c,CardRules.Names[k],17,10,21,White,true);
            L(c,CardTag[k]+"   /   "+CardAbout[k],18,38,12,Sea,true);
            B(c,16,56,78,24,"玩法说明",()=>CardShow("rules"),"#27FFFFFF",White,8,11);
            if(k==0)LandSetup(c);
            else{
                L(c,"整桌人数",1,94,14,Ink,true);
                L(c,CardRules.IsMahjong(k)?"好友入座后自动替换 AI":"包含自己、好友和 AI",123,96,12,Sub,false,275).TextAlignment=TextAlignment.Right;
                if(CardRules.IsMahjong(k)){
                    Box(c,0,118,400,36,Sea,12);L(c,"固定四人桌   ·   空位由 AI 补齐",0,127,13,Ink,true,400,true);
                }else Segments(c,k==2?new[]{"2 人","3 人","4 人","5 人","6 人"}:new[]{"2 人","3 人","4 人"},cardSize-2,i=>{cardSize=i+2;CardBuild();},116,400);
            }
            L(c,"选择底注",1,162,14,Ink,true);
            int recommended=CardRules.Recommend(SelectedGame,cardSize,s.CardCoins);
            L(c,recommended==0?"当前推荐友谊局":"按余额推荐 "+F(recommended)+" 币",133,164,12,Green,true,264).TextAlignment=TextAlignment.Right;
            for(int j=0;j<CardRules.Units.Length;j++){
                int value=CardRules.Units[j];bool on=value==cardUnit;
                B(c,(j%4)*101.5,187+j/4*35,95.5,30,value==0?"友谊局":F(value)+" 币",()=>{cardUnit=value;CardBuild();},
                    on?Ink:value>CardRules.MaxRecommendedUnit?"#FCE8C6":White,on?White:value>CardRules.MaxRecommendedUnit?"#8D4F19":Ink,10,12).ToolTip=value==0?"不扣币、不记战绩":"每人另付 "+F(CardRules.Fee(value))+" 币 · 至少需 "+F(CardRules.Need(SelectedGame,value,cardSize))+" 币";
            }
            Box(c,0,295,400,65,cardUnit==0?"#E4F3E9":"#FFF0D6",15);
            cardInfo=L(c,"",12,304,13.4,Ink,true,376);
            L(c,cardUnit==0?"以 2 分为底注，输赢不影响游戏币和战绩。":
                "至少需 "+F(CardRules.Need(SelectedGame,cardUnit,cardSize))+" 币 · "+(CardRules.Uncapped(SelectedGame)?"开局前选带入额，未结算免收。":"平局也收费，未结算免收。"),12,331,12,Sub,false,376);
            RefreshCardLimit();
            L(c,CardRules.Advanced(SelectedGame)?(landOpen?"不封倍 · 实收实付以三方带入为限":"普通场 · 每份最多 12 倍")+" · 需 8.7.0":CardRules.IsMahjong(k)?"每次行动 30 秒 · 四人同桌需 8.6.0 或更新版":cardSize>4?"5 至 6 人桌需全员使用 8.5.0 或更新版，空位由 AI 补齐":cardUnit>CardRules.MaxRecommendedUnit?"大额桌需 8.4.2 或更新版 · 每次行动限时 30 秒":"每次行动限时 30 秒，超时由 AI 接手这一步",1,368,12,cardUnit>CardRules.MaxRecommendedUnit?"#8A4917":Sub,true,398,true);
            bool able=CardRules.Budget(SelectedGame,cardUnit,cardSize,s.CardCoins,PetState.MaxTotal-s.CardNet)!=0;
            B(c,0,394,178,44,"和 AI 玩",()=>CardStart(true),Mint,Ink,14,14).IsEnabled=able;
            B(c,188,394,212,44,"创建好友桌",delegate{
                CardStart(false);
                if(CardSeated)CardShow(presence==null?"name":"invite");
            },Ink,White,14,14).IsEnabled=able;
        }
        void RefreshCardLimit()
        {
            if(cardInfo==null||cardChoice<0)return;
            int need=CardRules.Need(SelectedGame,cardUnit,cardSize);
            long stake=CardSeated?table.Stake:CardRules.Budget(SelectedGame,cardUnit,cardSize,s.CardCoins,PetState.MaxTotal-s.CardNet);
            int fee=CardRules.Fee(cardUnit);
            cardInfo.Text=cardUnit==0?"友谊局 · 不计币":stake==0&&s.CardCoins>=need?"接近记账上限，可选友谊局":stake==0?"还差 "+F(need-s.CardCoins)+" 币 · 入场费 "+F(fee)+" 币":
                "入场费 "+F(fee)+" 币 · "+(CardRules.Uncapped(SelectedGame)?CardSeated&&!table.Hosting&&table.Ready?"已带入 "+F(stake):"可带入 "+F(stake):"含费上限 "+F(stake+fee))+" 币";
            cardInfo.Foreground=Art.B(stake==0?Alert:Ink);
        }
        static string SeatName(CardPerson p){return (p.AI?"AI · ":"")+p.Name;}
        void CardSeats(Canvas c)
        {
            var t=table;
            if(t.People.Length==0){
                CardBanner(c,cardChoice,112);
                L(c,"正在连接好友",21,26,17,White,true);L(c,"请稍候…",21,64,13,Sea);
                B(c,90,359,220,42,"取消连接",delegate{LeaveCards();CardBuild();});return;
            }
            Box(c,0,0,400,66,Mint,16);
            L(c,CardRules.Stakes(cardUnit)+"   ·   "+t.Size+" 人桌",15,9,14,Green,true);
            cardInfo=L(c,"",15,34,12,Ink,true,278);RefreshCardLimit();
            if(t.Hosting&&cardChoice!=0&&!t.TilesGame){
                IconButton(c,298,15,35,"min","减少 1 个 AI 席位",()=>t.Resize(t.Size-1),White).IsEnabled=t.Size>Math.Max(2,t.Humans)&&!HasInvitation;
                IconButton(c,348,15,35,"plus","增加 1 个 AI 席位",delegate{
                    if(!t.Resize(t.Size+1))CardToast(t.Size>=4?"扩桌需要所有好友升级到 8.5.0 并保持在线":"暂时无法增加席位");
                },White).IsEnabled=t.Size<CardRules.Max(t.Kind)&&!HasInvitation;
            }
            L(c,"牌桌成员",1,78,14,Ink,true);
            L(c,"真人 "+t.Humans+"   /   AI "+(t.Size-t.Humans),212,79,12,Sub,true,186).TextAlignment=TextAlignment.Right;
            if(t.Size>4)TexasSeats(c);
            else for(int j=0;j<t.Size;j++){
                int i=j;var person=t.People[i];double y=106+j*56;
                Box(c,0,y,400,51,i==t.Me?"#E5F2E8":White,13,Faint);
                Box(c,9,y+5,41,41,person.AI?Soft:"#FFEDBF",21);
                PetArt(c,8,y+3,43,new Outfit{Skin=person.Skin},5,true);
                L(c,SeatName(person)+(i==t.Me?"（我）":""),60,y+6,13,Ink,true,210);
                L(c,(i+1)+" 号  ·  "+(i==0?"房主":person.AI?"自动补位":person.Ready?"已准备":"等待准备"),60,y+26,11,Sub,false,185);
                if(t.Hosting&&person.AI)B(c,279,y+8,111,35,"邀请好友",CardInvitePage,Soft,Green,10,12).IsEnabled=t.Connected&&!HasInvitation;
                else L(c,person.AI?"AI":i==0?"房主":person.Ready?"已准备":"未准备",273,y+15,12,person.Ready?Green:Alert,true,113,true);
            }
            if(t.Size<4){
                double y=110+t.Size*56;
                Paragraph(c,cardChoice==0?"邀请两位好友一起玩，也可以留一个位置给 AI。":
                    "好友入座会替换 AI。调整座位数后，请所有人重新确认准备。",12,y,375,12);
            }
            L(c,HasInvitation?"邀请已送达后等待好友确认":t.Status,0,338,12,Sub,false,400,true);
            L(c,t.Hosting?"房主发牌，好友都准备好后即可开局":"确认准备后，房主可以发牌。每局需重新准备。",0,360,11.5,Sub,false,400,true);
            if(t.Hosting){
                bool pending=presence!=null&&presence.CardInvitation;
                B(c,0,394,160,44,pending?"取消邀请":"邀请好友",delegate{
                    if(pending){presence.Cancel();CardBuild();}else CardInvitePage();
                },Mint,Ink,14,13).IsEnabled=pending||t.CanInvite;
                B(c,170,394,230,44,t.CanStart?"开始游戏":"等待准备",()=>BeginConfirmed(t),Ink,White,14,14).IsEnabled=t.CanStart&&!HasInvitation;
            }else{
                B(c,0,394,126,44,"离开牌桌",CardBack,Soft,Ink,14,13);
                CardReadyButton(c,136,394,264,44,false);
            }
        }
        void CardReadyButton(Canvas c,double x,double y,double w,double h,bool again)
        {
            var t=table;
            B(c,x,y,w,h,t.Pending?"同步中…":t.Ready?"取消准备":again?"准备下一局":"我准备好了",
                ()=>{if(!t.Ready&&t.OpenLand&&t.Unit>0){LandStakeAsk(2);return;}if(!t.ToggleReady())CardToast("无法准备，请确认连接和余额");},
                t.Ready?Mint:Ink,t.Ready?Ink:White,13,13).IsEnabled=!t.LockedForUpdate&&t.Connected&&!t.Pending&&(t.Ready||t.Stake>0);
        }
        void TexasSeats(Canvas c)
        {
            var t=table;
            for(int i=0;i<t.Size;i++){
                var p=t.People[i];int x=i%2*204,y=106+i/2*76;
                bool myself=i==t.Me;
                Box(c,x,y,196,69,myself?"#DDF4E8":White,14,myself?"#82C6AB":Faint);
                Box(c,x+7,y+12,45,45,p.AI?Soft:"#FFEDBF",23);
                PetArt(c,x+7,y+11,45,new Outfit{Skin=p.Skin},5,true).IsHitTestVisible=false;
                Box(c,x+4,y+6,19,19,myself?Ink:p.AI?"#607873":"#C47930",10);
                L(c,(i+1).ToString(),x+4,y+7,11,White,true,19,true);
                var line=L(c,(myself?"我 · ":p.AI?"AI · ":"")+p.Name,x+57,y+8,12.6,Ink,true,133);
                line.ToolTip=SeatName(p);
                if(t.Hosting&&p.AI)B(c,x+57,y+31,124,30,"邀请好友",CardInvitePage,Soft,Green,10,12).IsEnabled=t.Connected&&!HasInvitation;
                else L(c,i==0?"房主":p.AI?"自动补位":p.Ready?"已准备":"等待准备",x+58,y+36,12,p.Ready?Green:Sub,true,123);
            }
            if(t.Size==5){
                Box(c,204,258,196,69,Soft,14);
                L(c,"5 人桌",208,270,13,Green,true,188,true);
                L(c,t.Hosting?"点右上角 ＋ 增至 6 人":"房主可以调整人数",208,293,11,Sub,false,188,true);
            }
        }
        void CardInvitePage(){CardShow(presence==null?"name":"invite");}
        string CardFriendKey()
        {
            if(presence==null)return "";
            return (presence.Outgoing==null?"":presence.Outgoing.Id)+"|"+ServiceError+"|"+
                string.Join(";",Friends.Select(p=>p.Id+p.Name+p.Skin+p.Busy+presence.CanCards(p.Id)+presence.CanSixCards(p.Id)+presence.CanMahjong(p.Id)+presence.CanWild(p.Id)));
        }
        void CardFriends(Canvas c,bool inviting)
        {
            cardPeers=CardFriendKey();
            var peers=Friends.Where(p=>!inviting||!table.Has(p.Id)).OrderBy(p=>p.Busy).ThenBy(p=>p.Name).ToArray();
            bool outgoing=presence!=null&&presence.Outgoing!=null;
            L(c,outgoing?"邀请中 · "+presence.Outgoing.Name:"同一局域网   ·   "+peers.Length+" 位好友",18,55,13,Green,true,228);
            if(outgoing&&inviting)B(c,249,48,103,29,"取消邀请",delegate{presence.Cancel();CardBuild();},Peach,Alert,10,12);
            if(peers.Length==0){
                ArtCat(c,184,158,86);
                L(c,"暂无可邀请的好友",10,221,16,Ink,true,348,true);
                Paragraph(c,ServiceError!=""?ServiceError:inviting&&table.TilesGame?"请好友升级到 8.6.0，在同一局域网内上线。等待期间可先和 AI 玩。":"请好友在同一局域网内上线。等待期间可先和 AI 玩。",42,259,285,13);
            }else{
                var scroll=A(c,new ScrollViewer{Height=278,Width=342,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Template=scrollTemplate},14,85);
                var list=C(330,Math.Max(278,peers.Length*61));scroll.Content=list;
                int i=0;
                foreach(var who in peers){
                    var p=who;double y=i++*61;
                    bool extended=inviting&&table.Size>4;
                    bool six=presence!=null&&presence.CanSixCards(p.Id);
                    bool needsTiles=inviting&&table.TilesGame;
                    bool hasTiles=presence!=null&&presence.CanMahjong(p.Id);
                    bool needsWild=inviting&&CardRules.Advanced(table.GameCode);
                    bool hasWild=presence!=null&&presence.CanWild(p.Id);
                    bool enabled=presence!=null&&presence.CanCards(p.Id)&&(!extended||six)&&(!needsTiles||hasTiles)&&(!needsWild||hasWild);
                    bool sent=outgoing&&presence.Outgoing.Id==p.Id;
                    Box(list,0,y,329,55,Soft,13);PetArt(list,7,y+3,48,new Outfit{Skin=p.Skin},5,true);
                    L(list,p.Name,64,y+7,13,Ink,true,157);L(list,p.Busy?"忙碌中":!enabled?(needsWild?"需 8.7.0 · 待确认":needsTiles?"需 8.6.0 · 待确认":extended?"需 8.5.0 · 等待确认":"等待连接或升级"):needsWild?"支持新版斗地主":hasTiles?"支持麻将":six?"支持 6 人德州":"可邀请",64,y+28,11,enabled?Green:Sub,true,152);
                    if(inviting){
                        B(list,224,y+10,95,35,sent?"取消邀请":"邀请",delegate{
                            if(presence==null||!CardSeated)return;
                            if(sent)presence.Cancel();
                            else if(table.TilesGame&&!presence.CanMahjong(p.Id))CardToast("请好友升级到 8.6.0 并保持在线");
                            else if(table.Size>4&&!presence.CanSixCards(p.Id))CardToast("请好友升级到 8.5.0 并保持在线");
                            else if(table.CanInvite&&!HasInvitation)presence.InviteCards(p.Id,table.GameCode,cardUnit);
                            CardBuild();
                        },sent?Peach:Ink,sent?Alert:White,10,12).IsEnabled=sent||!HasInvitation&&enabled&&!p.Busy&&table.CanInvite;
                    }else L(list,enabled?"支持棋牌":"待确认",227,y+17,12,Sub,true,96,true);
                }
            }
            B(c,16,375,336,40,inviting?"回到牌桌":"选择玩法",()=>CardShow(""));
        }
        void CardNameSheet(Canvas c)
        {
            L(c,"你的局域网昵称",20,74,14,Ink,true);
            Box(c,18,105,332,47,White,12,"#9BCDAD");
            var name=A(c,new TextBox{FontSize=15,Foreground=Art.B(Ink),Background=Brushes.Transparent,BorderThickness=new Thickness(0),
                Width=310,Height=38,VerticalContentAlignment=VerticalAlignment.Center,MaxLength=24,Text=s.Nickname??""},28,109);
            AutomationProperties.SetName(name,"棋牌昵称");
            name.Loaded+=delegate{name.Focus();name.SelectAll();};
            var hint=Paragraph(c,"1 至 12 个字符，支持汉字、字母、数字和 - _ ·",20,161,326,12);
            Box(c,17,217,334,116,Soft,15);
            I(c,"info",31,232,16,Green);L(c,"只在可信的局域网上线",54,230,13,Green,true);
            Paragraph(c,"同网段会显示你的昵称、战力、忙闲和敲键次数，不会发送按键内容。下次启动自动上线，可在对战页下线。",32,257,302,12,Ink);
            Action join=delegate{
                string clean=Leaderboard.CleanName(name.Text);
                if(clean==""){hint.Text="需要有效昵称，至少含一个汉字、字母或数字。";hint.Foreground=Art.B(Alert);name.Focus();return;}
                if(HasInvitation){CardToast("请先处理当前邀请");return;}
                promptName=false;s.Nickname=clean;s.LanEnabled=true;host.Save();ConnectLobby();RefreshPresence();
                if(CardSeated)table.Rename(clean);
                if(IsVisible&&!modal)Build();
                if(presence==null){CardShow("");CardToast("局域网暂时不可用，可以先玩 AI 局");return;}
                CardShow(CardSeated?"invite":"peers");
            };
            name.KeyDown+=delegate(object o,KeyEventArgs e){if(e.Key==Key.Enter){e.Handled=true;join();}};
            B(c,16,374,118,41,"稍后",()=>CardShow(""),Soft,Ink);
            B(c,144,374,208,41,"保存并上线",join);
        }
        void CardOverlay(Canvas win)
        {
            string sheet=cardSheet;
            Box(win,0,0,win.Width,win.Height,"#90102D29",23);
            var c=A(win,C(368,432),(win.Width-368)/2,(win.Height-432)/2);Box(c,0,0,368,432,Paper,19);
            string title=sheet=="arcade-log"?"老虎机与赛马明细":sheet=="wallet"?"游戏币明细":sheet=="rules"?"玩法说明 · "+(cardChoice==MahjongPicker?"麻将":CardRules.Names[cardChoice]):
                sheet=="land-play"?"选择这手牌的出法":sheet=="land-stake"?"不封倍场 · 确认带入":sheet=="name"?"局域网上线":sheet=="invite"?"邀请好友":sheet=="peers"?"在线好友":sheet=="leave"?"离开牌桌":
                sheet=="pots"?"底池分配":sheet=="peer"?"查看玩家手牌":sheet=="record"?"本局记录":sheet=="raise"?"调整下注":"牌局详情";
            L(c,title,18,14,17,Ink,true,297);
            IconButton(c,321,9,34,"close","返回牌桌",()=>CardShow(""),Soft);
            if(sheet=="land-play"){LandPickSheet(c);return;}
            if(sheet=="land-stake"){LandStakeSheet(c);return;}
            if(sheet=="name"){CardNameSheet(c);return;}
            if(sheet=="invite"||sheet=="peers"){CardFriends(c,sheet=="invite");return;}
            if(sheet=="leave"){
                ArtCat(c,184,127,117);bool live=CardsPlaying;
                L(c,live?"这局还没结束":"要离开当前牌桌吗？",12,202,18,Ink,true,344,true);
                Paragraph(c,live?"现在离开，整桌本局作废，不结算游戏币。想暂时收起窗口，可以最小化，超时会由 AI 帮你行动。":
                    table.Hosting?"离开会关闭房间，下一局需要重新邀请好友。":"离开后其他玩家可以继续组桌。",32,246,301,13);
                B(c,16,374,163,41,"离开牌桌",delegate{
                    LeaveCards();
                    if(!cardBackHome)HideCards();else CardBuild();
                },Peach,Alert);
                B(c,189,374,163,41,"继续留在牌桌",()=>CardShow(""));
                return;
            }
            if(sheet=="wallet"){ArcadeWallet(c);return;}
            if(sheet=="pots"){TexasPots(c);return;}
            if(sheet=="arcade-log"){ArcadeHistory(c);return;}
            if(sheet=="rules"){
                if(cardChoice==0){LandRulesSheet(c);return;}
                if(CardRules.IsMahjong(cardChoice)||cardChoice==MahjongPicker){MahjongGuide(c);return;}
                Paragraph(c,CardRules.Explain(cardChoice),19,57,329,13,Ink);
                Paragraph(c,"每次行动限时 30 秒。超时由 AI 代行一步，断线前未结算的牌局作废。",19,323,329,12,Green);
            }else if(sheet=="peer"){CardPeerDetails(c);return;}
            else if(sheet=="record"){CardRecord(c);return;}
            else if(sheet=="raise"){CardRaise(c);return;}
            B(c,16,374,336,41,"知道了",()=>CardShow(""));
        }
    }
}
