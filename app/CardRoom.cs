using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    internal sealed class CardPerson
    {
        public string Name,Skin;
        public bool AI,Ready;
        public long Budget;
    }
    internal sealed class CardPacket
    {
        public string Type,Round,Note;
        public int Kind,Unit,Size,Me,Seconds;
        public long Revision,Budget,Receipt;
        public CardPerson[] People;
        public CardView View;
        public CardMove Move;
        public int Ply;
        public string Seal,Replay;
    }

    // The room is confined to the UI dispatcher. A socket is permanently tied
    // to one guest. Guests submit decisions, never seat numbers or results.
    internal sealed partial class CardRoom:IDisposable
    {
        sealed class Guest
        {
            internal CardWire Wire;
            internal string Id;
            internal CardPerson Person;
            internal bool Online;
            internal DateTime Heard=DateTime.UtcNow;
            internal int Queue;
            internal long Receipt;
            internal DateTime Window=DateTime.UtcNow;
        }
        const int Timeout=30;
        readonly PetState state;
        readonly Action save;
        readonly List<Guest> guests=new List<Guest>();
        readonly CardPerson mine;
        readonly JavaScriptSerializer serializer=new JavaScriptSerializer{MaxJsonLength=16384,RecursionLimit=12};
        DateTime next,heartbeat=DateTime.UtcNow.AddSeconds(15);
        long revision,approved,sent;
        int button=-1;
        string round="",lastPaid="";
        bool waiting;
        CardGame game;
        MahjongJournal journal;
        LandReview landReview;
        internal bool TilesGame{get{return CardRules.IsMahjong(Kind);}}
        internal IList<CardView> Review{get{return journal!=null&&View!=null&&View.Over?journal.Frames:null;}}
        internal int TileStep{get{return journal==null?-1:journal.Step;}}
        internal bool Paused{get;private set;}
        internal bool FastBots;
        internal bool AutoTiles{get;private set;}
        DateTime assistAt;
        internal void ToggleTilesAI()
        {
            if(!TilesGame||!Playing||Disposed)return;
            AutoTiles=!AutoTiles;ScheduleAssist();Change();
        }
        void ScheduleAssist()
        {
            if(!Playing)AutoTiles=false;
            assistAt=DateTime.UtcNow.AddMilliseconds(FastBots&&Humans==1?420:1150);
        }
        DateTime stopped;
        internal void PauseTiles(bool pause)
        {
            if(!TilesGame||!Hosting||!Playing||Humans!=1||Paused==pause)return;
            if(pause)stopped=DateTime.UtcNow;
            else next+=DateTime.UtcNow-stopped;
            Paused=pause;Change();
        }
        internal readonly bool Hosting;
        internal readonly int Kind,Unit,GameCode;
        internal bool OpenLand{get{return CardRules.Uncapped(GameCode);}}
        internal int Size{get;private set;}
        internal int Me{get;private set;}
        internal bool Disposed{get;private set;}
        internal string Status{get;private set;}
        internal bool Playing{get{return View!=null&&!View.Over;}}
        internal bool Pending{get{return waiting;}}
        internal int Humans{get{return People.Count(x=>!x.AI);}}
        internal bool Connected{get{return !Disposed&&(Hosting||People.Length>0)&&guests.All(x=>x.Online);}}
        internal bool Ready{get{return Connected&&Me<People.Length&&People[Me].Ready;}}
        internal Func<bool> BlockNewRounds {private get;set;}
        internal Func<string,bool> AllowsSix {private get;set;}
        internal Func<string,bool> AllowsMahjong {private get;set;}
        internal Func<string,bool> AllowsWild {private get;set;}
        bool SupportsSix(string id){return AllowsSix==null||AllowsSix(id);}
        internal bool LockedForUpdate{get{return BlockNewRounds!=null&&BlockNewRounds();}}
        internal bool CanStart{get{return !LockedForUpdate&&Hosting&&Connected&&!Playing&&guests.All(x=>x.Person.Ready)&&Stake>0;}}
        internal bool CanInvite{get{return !LockedForUpdate&&Hosting&&Connected&&!Playing&&guests.Count+1<Size&&
            (Size<=4||guests.All(x=>SupportsSix(x.Id)));}}
        internal int Fee{get{return CardRules.Fee(Unit);}}
        internal long Stake{get{return !Hosting&&Ready&&approved>0?approved:CardRules.Budget(GameCode,Unit,Size,state.CardCoins,PetState.MaxTotal-state.CardNet);}}
        internal CardView View{get;private set;}
        internal CardPerson[] People{get;private set;}
        internal event Action Changed;
        internal bool Has(string id){return guests.Any(x=>x.Id==id);}
        internal int Seconds{get{return Math.Max(0,Math.Min(Timeout,(int)Math.Ceiling((next-(Paused?stopped:DateTime.UtcNow)).TotalSeconds)));}}
#if TEST
        internal CardGame TestGame{get{return game;}}
        internal void TestStep(){if(Hosting&&Playing)Step(true);}
        internal void TestTimeout(){next=DateTime.UtcNow.AddSeconds(-1);Step(false);}
#endif
        internal CardRoom(PetState s,Action persist,bool hosting,int kind,int unit,int size)
        {
            if(!CardRules.Valid(kind,unit)||s==null||persist==null)throw new ArgumentException();
            Hosting=hosting;GameCode=kind;Kind=CardRules.Family(kind);Unit=unit;state=s;save=persist;
            Size=Math.Max(CardRules.Min(kind),Math.Min(CardRules.Max(kind),size));Me=0;
            mine=new CardPerson{Name=Leaderboard.CleanName(s.Nickname),Skin=s.Skin,Ready=true};
            if(string.IsNullOrEmpty(mine.Name))mine.Name="我";
            Status=hosting?"等待好友入座，空位会由 AI 补齐":"正在连接牌桌…";
            People=new CardPerson[0];
            if(hosting)Roster();
        }
        void Change(){if(Changed!=null)Changed();}
        void Roster()
        {
            mine.Budget=OpenLand&&Unit!=0?0:Stake;
            var all=new List<CardPerson>{mine};
            all.AddRange(guests.Select(x=>x.Person));
            string[] cats={"blue","orange","lihua","apricot","round"},names={"年糕","栗子","布丁","杏仁","团子"};
            while(all.Count<Size){
                int index=all.Count-1;
                all.Add(new CardPerson{Name=names[index],Skin=cats[index],AI=true,Ready=true,Budget=CardRules.Exposure(GameCode,Unit,Size)});
            }
            People=all.ToArray();
        }
        internal void Add(CardWire wire,LanPlayer peer)
        {
            if(wire==null)throw new ArgumentNullException("wire");
            if(Disposed||peer==null||Has(peer.Id)||CardRules.Advanced(GameCode)&&AllowsWild!=null&&!AllowsWild(peer.Id)||
                TilesGame&&AllowsMahjong!=null&&!AllowsMahjong(peer.Id)||Hosting&&(!CanInvite||Size>4&&!SupportsSix(peer.Id))||!Hosting&&guests.Count>0){
                wire.Dispose();return;
            }
            if(Hosting&&View!=null)Reset("新朋友入座，请重新准备");
            var guest=new Guest{Id=peer.Id,Wire=wire,Person=new CardPerson{Name=peer.Name,Skin=peer.Skin}};
            guests.Add(guest);ChatJoin(guest);
            wire.Connected+=delegate{
                if(Disposed||!guests.Contains(guest))return;
                guest.Online=true;guest.Heard=DateTime.UtcNow;
                if(Hosting){Status=guest.Person.Name+" 已入座";Broadcast();}else Change();
            };
            wire.Closed+=reason=>Drop(guest,reason);
            wire.Received+=text=>Receive(guest,text);
            wire.Start();Change();
        }
        void Drop(Guest g,string reason)
        {
            if(Disposed||!guests.Remove(g))return;
            ChatLeave(g);g.Wire.Dispose();bool cancelled=Playing;
            if(!Hosting){
                Status=cancelled?"连接中断，本局未结算":"房主已离开牌桌";
                Dispose();Change();return;
            }
            Reset(g.Person.Name+" 已离开"+(cancelled?"，本局作废，不扣币":""));
            Broadcast();
        }
        void Reset(string note)
        {
            game=null;journal=null;Paused=AutoTiles=false;View=null;round="";Status=note;
            foreach(var x in guests){x.Person.Ready=false;x.Person.Budget=0;}
            Roster();
        }
        internal void Rename(string name)
        {
            if(Hosting&&!Playing&&guests.Count==0&&Leaderboard.CleanName(name)!="")mine.Name=name;
        }
        internal void Lobby()
        {
            if(!Hosting||Disposed||Playing||View==null)return;
            Reset("已回到房间，请准备下一局");Broadcast();
        }
        internal bool CanResize(int size)
        {
            return Hosting&&Connected&&!Playing&&size!=Size&&size>=Humans&&size>=CardRules.Min(Kind)&&
                size<=CardRules.Max(Kind)&&(size<=4||size<Size||guests.All(x=>SupportsSix(x.Id)));
        }
        internal bool Resize(int size)
        {
            if(!CanResize(size))return false;
            Size=size;button=-1;Reset("人数已调整，请重新准备");Broadcast();return true;
        }
        bool Send(Guest peer,CardPacket msg)
        {
            if(Disposed||!peer.Online)return false;
            try{return peer.Wire.Send(serializer.Serialize(msg));}
            catch(InvalidOperationException){return false;}
            catch(ArgumentException){return false;}
        }
        void Broadcast()
        {
            if(Disposed||!Hosting)return;
            revision++;
            if(game==null)Roster();
            View=game==null?null:game.View(0);
            if(journal!=null){journal.AddHost(View);ScheduleAssist();}
            if(View!=null&&View.Over&&lastPaid!=round){
                Settle();button=TilesGame?View.Mahjong.NextDealer:(game.Button+1)%Size;
                foreach(var guest in guests){guest.Person.Ready=false;guest.Person.Budget=0;}
            }
            for(int i=0;i<guests.Count;i++){
                var peer=guests[i];if(!peer.Online)continue;
                var packet=new CardPacket{Type="table",Kind=GameCode,Unit=Unit,Me=i+1,Size=Size,Revision=revision,
                    People=People,Note=Status,Round=round,Seconds=Seconds,Receipt=peer.Receipt,View=game==null?null:game.View(i+1)};
                if(journal!=null)journal.Write(packet);
                if(!Send(peer,packet)){
                    Drop(peer,"发送失败");return;
                }
            }
            ChatPublish();Change();
        }
        // For a non-cash practice game no balance or stats are written. For
        // a coin game a single terminal result is committed in the same save as
        // the last round ID. Disconnect before a result simply releases risk.
        void Settle()
        {
            if(round==""||lastPaid==round)return;
            lastPaid=round;
            if(Unit!=0){
                long delta=View.Seats[Me].Delta;
                if(!state.RecordCards(round,delta,approved,Fee,Kind==2?Size:0,OpenLand?Unit:0))Status="未能核对本局余额";
                else save();
            }
            approved=0;
        }
        internal bool Begin(){return Begin(Stake);}
        internal bool Begin(long confirmed)
        {
            if(!CanStart||confirmed<=0||confirmed>Stake||!CardRules.Fits(GameCode,Unit,Size,confirmed))return false;
            Roster();
            mine.Budget=confirmed;
            var risk=People.Select(p=>p.Budget).ToArray();
            if(risk.Any(x=>!CardRules.Fits(GameCode,Unit,Size,x)))return false;
            if(button<0)button=CardRules.OpeningSeat(Size);
            game=CardRules.Create(GameCode,Unit,risk,button);approved=risk[0];
            round=Guid.NewGuid().ToString("N");Status="";Paused=false;
            journal=TilesGame?new MahjongJournal(round,(CardMahjong)game,Kind==5):null;
            Clock();Broadcast();return true;
        }
        internal bool ToggleReady(){return ToggleReady(Stake);}
        internal bool ToggleReady(long confirmed)
        {
            if(LockedForUpdate||Hosting||!Connected||Playing||waiting||(!Ready&&Stake==0))return false;
            long amount=Ready?0:confirmed;
            if(!Ready&&(confirmed<=0||confirmed>Stake||!CardRules.Fits(GameCode,Unit,Size,confirmed)))return false;
            if(!Send(guests[0],new CardPacket{Type="ready",Size=Size,Round=round,Budget=amount,Receipt=sent+1}))return false;
            sent++;waiting=true;if(amount!=0)approved=amount;Change();return true;
        }
        internal bool Act(CardMove move)
        {
            if(!Connected||waiting||Paused||!Playing||View.Turn!=Me||move==null||move.Amount<0||move.Amount>approved)return false;
            if(Hosting)return Play(0,move);
            if(!Send(guests[0],new CardPacket{Type="move",Revision=revision,Round=round,Move=move}))return false;
            waiting=true;Change();return true;
        }
        bool Play(int seat,CardMove move)
        {
            if(!Hosting||Paused||!Playing||game.Turn!=seat||move==null)return false;
            if(TilesGame&&move.Id=="assist")move=game.Bot(seat);
            if(move==null||!game.Apply(seat,move))return false;
            if(journal!=null)journal.Log(move);
            Clock();Broadcast();return true;
        }
        void Clock()
        {
            next=DateTime.UtcNow.AddMilliseconds(game.Over?0:People[game.Turn].AI?(TilesGame?(FastBots&&Humans==1?320:900):Kind==0?760:900):Timeout*1000);
        }
        void Step(bool testing)
        {
            if(!Hosting||Paused||!Playing||!testing&&DateTime.UtcNow<next)return;
            int i=game.Turn;
            var move=game.Bot(i);
            // Never make a large discretionary bet for an absent human.
            if(!testing&&!TilesGame&&!People[i].AI){
                var opts=game.View(i).Actions;
                string id=new[]{"check","fold","bet1","wait","stand","bid0","pass"}.FirstOrDefault(x=>opts.Any(o=>o.Id==x));
                if(id!=null)move=new CardMove(id);
                else if(Kind==0&&move!=null&&move.Id=="play"&&
                    ((CardLandlord)game).WouldDouble(move)){
                    var hand=game.Hands[i];
                    move=new CardMove("play",0,new[]{hand[hand.Count-1]});
                }
            }
            if(!Play(i,move)){Reset("牌局无法继续，本局未扣币");Broadcast();}
        }
        internal void Pulse(DateTime utc)
        {
            if(Disposed)return;
            foreach(var g in guests.ToArray()){
                if((utc-g.Heard).TotalSeconds>(g.Online?65:20)){Drop(g,"连接超时");continue;}
                if(g.Online&&utc>=heartbeat&&!Send(g,new CardPacket{Type="alive"}))Drop(g,"发送失败");
            }
            if(utc>=heartbeat)heartbeat=utc.AddSeconds(15);
            if(AutoTiles&&Playing&&!Paused&&View.Turn==Me&&!waiting&&utc>=assistAt){
                ScheduleAssist();
                Act(new CardMove("assist"));return;
            }
            if(Hosting&&Playing&&utc>=next)Step(false);
        }
        void Receive(Guest g,string text)
        {
            if(Disposed||!g.Online||!guests.Contains(g))return;
            var now=DateTime.UtcNow;g.Heard=now;
            if(ReceiveChat(g,text))return;
            if((now-g.Window).TotalSeconds>=2){g.Queue=0;g.Window=now;}
            if(++g.Queue>90||text==null||text.Length>16384||text.IndexOf("__type",StringComparison.OrdinalIgnoreCase)>=0){Drop(g,"无效数据");return;}
            CardPacket p;
            try{p=serializer.Deserialize<CardPacket>(text);}
            catch(Exception){Drop(g,"无效数据");return;}
            if(p==null){Drop(g,"无效数据");return;}
            if(p.Type=="alive")return;
            if(Hosting){
                if(p.Type=="ready"){
                    if(p.Receipt!=g.Receipt+1)return;
                    g.Receipt=p.Receipt;
                    if(!Playing&&p.Size==Size&&p.Round==round&&(p.Budget==0||CardRules.Fits(GameCode,Unit,Size,p.Budget))){
                        g.Person.Budget=p.Budget;g.Person.Ready=p.Budget>0;
                    }
                    Broadcast();return;
                }
                if(p.Type=="move"){
                    if(!Playing||p.Revision!=revision||p.Round!=round)return;
                    if(p.Move!=null&&Text(p.Move.Id,12)&&p.Move.Amount>=0&&p.Move.Amount<=g.Person.Budget&&
                        (Kind==0||p.Move.Declaration==0)&&(TilesGame?p.Move.Cards!=null&&p.Move.Cards.Length==0&&p.Move.Amount<28:Cards(p.Move.Cards,20))&&Play(guests.IndexOf(g)+1,p.Move))return;
                    Broadcast();return;
                }
                Drop(g,"意外操作");return;
            }
            if(!Accept(p)){Drop(g,"牌桌状态无法核对");return;}
            bool newRound=p.View!=null&&round!=p.Round;
            if(p.View==null){
                journal=null;landReview=null;
                if(!p.People[p.Me].Ready&&p.Receipt==sent)approved=0;
            }else if(newRound&&!p.View.Over)approved=p.People[p.Me].Budget;
            People=p.People;View=p.View;Me=p.Me;Size=p.Size;revision=p.Revision;round=p.Round;
            next=DateTime.UtcNow.AddSeconds(p.Seconds);Status=p.Note;waiting=p.Receipt<sent;
            if(View!=null&&View.Over)Settle();
            if(TilesGame)ScheduleAssist();
            Change();
        }
        static bool Text(string s,int max)
        {return s!=null&&s.Length<=max&&!s.Any(char.IsControl);}
        static bool Cards(int[] cards,int max)
        {return cards!=null&&cards.Length<=max&&cards.All(c=>c>=0&&c<=53)&&cards.Distinct().Count()==cards.Length;}
        bool Accept(CardPacket p)
        {
            if(p.Type!="table"||p.Kind!=GameCode||p.Unit!=Unit||p.Size<CardRules.Min(Kind)||p.Size>CardRules.Max(Kind)||
                p.Me<=0||p.Me>=p.Size||p.Revision<=revision||p.Receipt<0||p.Receipt>sent||p.Seconds<0||p.Seconds>Timeout||
                p.People==null||p.People.Length!=p.Size||!Text(p.Note,120)||p.Round==null)return false;
            foreach(var person in p.People){
                if(person==null||Leaderboard.CleanName(person.Name).Length==0||!Text(person.Skin,64)||
                   person.Budget<0||person.Budget>CardRules.Exposure(GameCode,Unit,p.Size))return false;
                var cat=Catalog.Find(person.Skin);
                if(cat==null||cat.Group!=0)person.Skin="orange";
            }
            var me=p.People[p.Me];
            if(me.AI||p.People[0].AI||me.Ready&&(approved<=0||me.Budget!=approved))return false;
            var v=p.View;
            if(v==null)return p.Round=="";
            Guid id;
            bool fresh=p.Round!=round;
            if(!Guid.TryParseExact(p.Round,"N",out id)||fresh&&(LockedForUpdate||approved==0||v.Over||Playing||p.Round==state.LastCardRound||p.Round==lastPaid||p.Size!=Size)||
                !fresh&&(p.Me!=Me||p.Size!=Size||View==null||View.Over&&!v.Over)||
                !v.Over&&(!me.Ready||me.Budget!=approved))return false;
            long cap=CardRules.Exposure(GameCode,Unit,p.Size);
            if(v.Seats==null||v.Seats.Length!=p.Size||v.Turn< -1||v.Turn>=p.Size||v.Over!=(v.Turn==-1)||
                v.LastSeat< -1||v.LastSeat>=p.Size||!Cards(v.Board,20)||!Cards(v.Trick,20)||!Cards(v.Extra,16)||
                !Cards(v.Hint,20)||!Text(v.Stage,20)||!Text(v.Note,120)||!Text(v.Detail,120)||v.Pot<0||v.Pot>cap*p.Size||
                v.History==null||v.History.Length>10||v.History.Any(t=>!Text(t,120))||
                v.Actions==null||v.Actions.Count>(TilesGame?14:6)||(v.Actions.Count!=0)!=(v.Turn==p.Me))return false;
            if((v.Land!=null)!=CardRules.Advanced(GameCode))return false;
            if(TilesGame){
                if(!MahjongJournal.Shape(p)||p.Size!=4||!v.Over&&p.People.Any(z=>z.Budget!=cap)||
                    v.Over&&p.Round!=lastPaid&&(approved!=cap||v.Seats[p.Me].Delta< -approved))return false;
                var log=fresh?new MahjongJournal(p):journal;
                if(log==null||!log.Receive(p))return false;
                journal=log;
                return true;
            }
            if(v.Mahjong!=null)return false;
            foreach(var a in v.Actions)if(a==null||!Text(a.Id,12)||!Text(a.Title,20)||a.Min<0||a.Min>a.Max||a.Max>cap||a.Step<1||a.Step>cap)return false;
            foreach(var x in v.Seats)if(x==null||!Cards(x.Cards,24)||x.Count<0||x.Count>24||
                !Text(x.Label,80)||!Text(x.Role,30)||x.Bet<0||x.Bet>cap||x.Stack<0||x.Stack>(Kind==2&&v.Over?cap*p.Size:cap)||
                x.Delta< -cap||x.Delta>cap*(p.Size-1)||!v.Over&&x.Delta!=0)return false;
            // Avoid handing an inconsistent remote board to the local rank
            // evaluator. A landlord's exposed bottom cards are intentionally
            // also in a hand, so that game has a separate check.
            var own=v.Seats[p.Me];var known=v.Seats.SelectMany(x=>x.Cards).Concat(v.Extra).ToArray();
            if(Kind==0){
                if(v.Board.Length!=0&&v.Board.Length!=3||own.Cards.Length>20)return false;
                if(CardRules.Advanced(GameCode)&&p.Round==lastPaid){
                    if(!LandReview.Paid(v,View))return false;
                }else if(CardRules.Advanced(GameCode)){
                    var review=fresh?new LandReview():landReview;
                    if(review==null||!review.Verify(p,fresh?null:View))return false;
                    landReview=review;
                }
            }else{
                if(!Cards(known.Concat(v.Board).ToArray(),52)||known.Concat(v.Board).Any(c=>c>=52))return false;
                if(Kind==2){
                    if(own.Cards.Length!=2||v.Board.Length>5||v.Board.Length!=0&&v.Board.Length<3)return false;
                    // Verify public hand history and every side pot after checking card IDs,
                    // lengths and numeric ranges. A rematch readiness packet can repeat a
                    // paid result with new budgets; it must never settle a second time.
                    if(p.Round!=lastPaid){
                        var budgets=(fresh?p.People:People).Select(x=>x.Budget).ToArray();
                        if(budgets.Any(x=>!CardRules.Fits(Kind,Unit,p.Size,x))||
                           !v.Over&&p.People.Where((x,i)=>x.Budget!=budgets[i]).Any()||
                           !CardTexas.VerifyView(v,p.Me,fresh?null:View,budgets,CardRules.Base(Unit)))return false;
                    }
                }
                if(Kind==3&&(own.Cards.Length!=0&&own.Cards.Length!=5||v.Board.Length>0))return false;
                if(Kind!=1&&v.Extra.Length>0)return false;
            }
            if(v.Hint.Any(x=>!own.Cards.Contains(x)))return false;
            long change=own.Delta;
            long downside=Kind==3?4*own.Bet:own.Bet;
            if(v.Over&&p.Round!=lastPaid&&(approved<=0||own.Bet>approved||change< -Math.Min(downside,approved)||
                change>(Kind==1?own.Bet*3/2:own.Bet*(Kind==2?p.Size-1:Kind==3?4:1))||
                Kind!=1&&v.Seats.Sum(x=>x.Delta)!=0))return false;
            return true;
        }
        public void Dispose()
        {
            if(Disposed)return;
            Disposed=true;CloseChat();
            foreach(var g in guests.ToArray())g.Wire.Dispose();
            guests.Clear();View=null;game=null;journal=null;landReview=null;Paused=false;approved=0;
        }
    }
}
