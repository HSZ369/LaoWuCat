using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Threading;

namespace LaoWuCat
{
    internal enum DuelPhase { Waiting, Connecting, Fighting, Finished, Closed }

    // Cards contain the equipped catalogue IDs and a capped power snapshot.
    // No Windows account, saved collection or typing history leaves the device.
    internal sealed class DuelPlayer
    {
        internal readonly Outfit Look;
        internal readonly int Power;
        internal string Alias;
        internal string Name {get{return string.IsNullOrEmpty(Alias)?Catalog.NameOf(Look.Skin):Alias;}}
        internal DuelPlayer(PetState owner)
        {
            Look=owner.Copy();Alias=Leaderboard.CleanName(owner.Nickname);
            Look.ValidateOutfit(owner);
            Power=BattleRules.Power(owner).Total;
        }
        DuelPlayer(Outfit outfit,int power){Look=outfit;Power=power;}
        internal static DuelPlayer Sparring(DuelPlayer me,DuelPlayer previous,Random random)
        {
            var cats=Catalog.Cats.Where(c=>c.Id!=me.Look.Skin&&(previous==null||c.Id!=previous.Look.Skin)).ToArray();
            int power=random.Next(Math.Max(BattleRules.Base,me.Power-80),Math.Min(BattleRules.MaxPower,me.Power+80)+1);
            return new DuelPlayer(new Outfit{Skin=cats[random.Next(cats.Length)].Id},power);
        }
        internal string Card()
        {
            // The exact same compatible card is sent and used to seed every
            // match, including rematches. Only the rendered skin may differ.
            string skin=Look.Skin=="round"||Season833.Latest(Catalog.Find(Look.Skin))?"orange":Look.Skin;
            return "P|2|"+Power.ToString(CultureInfo.InvariantCulture)+"|"+skin+"|"+
                String.Join("|",Enumerable.Range(1,4).Select(i=>Look.Get(i))
                    .Select(id=>Season833.Latest(Catalog.Find(id))?"":id));
        }
        internal string Appearance()
        {
            return "W|1|"+String.Join("|",Enumerable.Range(0,5).Select(Look.Get));
        }
        internal bool RestoreAppearance(string[] fields)
        {
            if(fields.Length!=7||fields[0]!="W"||fields[1]!="1")return false;
            var card=new[]{"P","2",Power.ToString(CultureInfo.InvariantCulture)}.Concat(fields.Skip(2)).ToArray();
            var exact=Parse(card);
            if(exact==null||exact.Card()!=Card())return false;
            Look.Assign(exact.Look);
            return true;
        }
        internal static DuelPlayer Parse(string[] fields)
        {
            int power;
            if(fields.Length!=8||fields[0]!="P"||fields[1]!="2"||
               !Int32.TryParse(fields[2],NumberStyles.None,CultureInfo.InvariantCulture,out power)||
               power<BattleRules.Base||power>BattleRules.MaxPower||fields[2]!=power.ToString(CultureInfo.InvariantCulture))return null;
            var look=new Outfit();
            for(int group=0;group<5;group++){
                string id=fields[group+3];
                if(id.Length==0&&group!=0)continue;
                var item=Catalog.Find(id);
                if(item==null||item.Group!=group)return null;
                look.Set(group,id);
            }
            return new DuelPlayer(look,power);
        }
    }

    // Only the UI dispatcher mutates the match. Events from disposed links
    // cannot advance a replacement room.
    internal sealed class LanDuel : IDisposable
    {
        internal const int IntroMs=1900,OutroMs=2600;
        enum Step { Commit, Reveal, Verify, Go, Ack }
        readonly LanLink link;
        readonly Dispatcher dispatcher;
        readonly DispatcherTimer timer;
        readonly Stopwatch clock=new Stopwatch();
        Step step;
        int duration,clipMs,leadMs;
        long sentAt;
        bool started,connected,disposed,shown,peerShown,awaitingAppearance;
        string pledge,secret,fingerprint;
        internal readonly bool Hosting;
        internal readonly DuelPlayer Me;
        readonly string opponent;
        internal bool DirectInvite {get{return !String.IsNullOrEmpty(opponent);}}
        internal string OpponentName {get{return opponent;}}
        internal DuelPlayer Other {get;private set;}
        internal DuelPhase Phase {get;private set;}
        internal int Match {get;private set;}
        internal bool Ready {get;private set;}
        internal bool PeerReady {get;private set;}
        internal bool Active {get{return !disposed;}}
        internal bool IsPractice {get{return link==null;}}
        internal string Notice {get;private set;}
        internal int Seconds {get;private set;}
        internal string Code {get{return Hosting&&!DirectInvite&&Phase==DuelPhase.Waiting?link.Code:"";}}
        internal AutoFight Fight {get;private set;}
        internal bool Won {get{return Fight!=null&&Fight.LeftWon==Hosting;}}
#if TEST
        internal int TestSpeed=1;
        int Speed {get{return Math.Max(1,TestSpeed);}}
#else
        const int Speed=1;
#endif
        internal int ElapsedMs {get{
            if(Phase==DuelPhase.Finished)return clipMs;
            return Phase==DuelPhase.Fighting?(int)Math.Min(clipMs,(clock.ElapsedMilliseconds+leadMs)*Speed):0;
        }}
        internal event Action Changed;
        internal event Action<int> Countdown;
        internal event Action<bool> Completed;

        internal static LanDuel Practice(Dispatcher ui,PetState data){return new LanDuel(ui,null,true,data);}
        internal LanDuel(Dispatcher ui,LanLink transport,bool hosting,PetState data,string friendName=null)
        {
            dispatcher=ui;link=transport;Hosting=hosting;
            opponent=Leaderboard.CleanName(friendName);
            Me=new DuelPlayer(data);Notice="";
            timer=new DispatcherTimer(DispatcherPriority.Background,ui);
            timer.Interval=TimeSpan.FromMilliseconds(60);timer.Tick+=Tick;
            if(!IsPractice){
                link.OfferWardrobe=true;
                link.Connected+=Connected;
                link.Received+=Received;
                link.Closed+=Lost;
            }
            bool waiting=hosting&&!IsPractice;
            SetPhase(waiting?DuelPhase.Waiting:DuelPhase.Connecting,waiting&&!DirectInvite?180:18);
        }
        internal void Start()
        {
            if(disposed||started)return;
            started=true;
            if(IsPractice){BeginMatch();return;}
            clock.Restart();timer.Start();
            try{link.Start();}catch{End("房间未能启动，请检查当前网络后重试。");}
        }
        void Post(Action action)
        {
            if(dispatcher.HasShutdownStarted)return;
            dispatcher.BeginInvoke(new Action(delegate{if(!Expired())action();}),DispatcherPriority.Normal);
        }
        void Connected()
        {
            Post(delegate{
                if(connected){Invalid();return;}
                connected=true;SetPhase(DuelPhase.Connecting,15);
                if(Send(Me.Card()))Redraw();
            });
        }
        void Received(string message){Post(()=>Handle(message));}
        void Lost(string message){Post(()=>End(Phase==DuelPhase.Fighting?"对方已断开，本局不计战绩。":message));}
        void Redraw(){if(Changed!=null)Changed();}
        void SetPhase(DuelPhase phase,int seconds)
        {
            Phase=phase;Seconds=duration=seconds;clock.Restart();
        }
        bool Expired()
        {
            if(disposed)return true;
            if(IsPractice||clock.ElapsedMilliseconds<(duration+(Phase==DuelPhase.Fighting?15:0))*1000L)return false;
            End(Phase==DuelPhase.Waiting?(DirectInvite?"好友未能连接，请重新邀请。":"邀请码已过期，请重新创建房间。"):
                Phase==DuelPhase.Connecting?"连接超时，请确认两台电脑在同一网段，房间仍然开放。":
                Phase==DuelPhase.Finished?"房间已到期，本局战绩已保存。":"等待对方播放超时，本局不计战绩。");
            return true;
        }
        void Tick(object sender,EventArgs e)
        {
            if(Expired())return;
            if(Phase==DuelPhase.Fighting&&!shown&&ElapsedMs>=clipMs){
                shown=true;
                if(IsPractice){Finish();return;}
                if(!Send("N|"+Tag())||!Acknowledge())return;
            }
            int next=Phase==DuelPhase.Fighting?(clipMs-ElapsedMs+999)/1000:duration-(int)(clock.ElapsedMilliseconds/1000);
            if(next!=Seconds){Seconds=next;if(Countdown!=null)Countdown(next);}
        }
        string Tag(){return Match.ToString(CultureInfo.InvariantCulture);}
        string Next(){return (Match+1).ToString(CultureInfo.InvariantCulture);}
        internal void Accept()
        {
            if(Expired()||Ready||Phase!=DuelPhase.Finished)return;
            if(IsPractice){BeginMatch();return;}
            Ready=true;
            if(Send("R|"+Next()))CheckReady();
        }
        void CheckReady(){if(Ready&&PeerReady)BeginMatch();else Redraw();}

        void BeginMatch()
        {
            Match++;Ready=PeerReady=shown=peerShown=false;
            Fight=null;clipMs=leadMs=0;
            var bytes=new byte[24];
            using(var rng=RandomNumberGenerator.Create())rng.GetBytes(bytes);
            if(IsPractice){
                var random=new Random(BitConverter.ToInt32(bytes,0));
                Other=DuelPlayer.Sparring(Me,Other,random);
                Prepare(random.Next());Play();return;
            }
            SetPhase(DuelPhase.Connecting,15);step=Step.Commit;
            secret=Convert.ToBase64String(bytes);
            if(Send("C|"+Tag()+"|"+Commit(Hosting,secret)))Redraw();
        }
        static byte[] Hash(string text)
        {
            using(var hash=SHA256.Create())return hash.ComputeHash(Encoding.ASCII.GetBytes(text));
        }
        string Commit(bool host,string token)
        {
            return Convert.ToBase64String(Hash("LWC-AUTO-2|"+Tag()+"|"+(host?"H":"G")+"|"+token));
        }
        static bool ValidToken(string value,int length)
        {
            try{
                var bytes=Convert.FromBase64String(value);
                return bytes.Length==length&&Convert.ToBase64String(bytes)==value;
            }catch(FormatException){return false;}
        }
        void Prepare(int seed)
        {
            Fight=AutoFight.Create(Hosting?Me.Power:Other.Power,Hosting?Other.Power:Me.Power,seed);
            clipMs=IntroMs+OutroMs;
            foreach(var beat in Fight.Beats)clipMs+=beat.DurationMs;
        }
        // Both sides commit before revealing. The host always plays on the
        // left, including on the guest's screen. Verify the entire script
        // before either client starts its animation.
        void Reveal(string theirs)
        {
            string left=Hosting?Me.Card():Other.Card(),right=Hosting?Other.Card():Me.Card();
            var hash=Hash("LWC-SEED-2|"+Tag()+"|"+left+"|"+right+"|"+(Hosting?secret+"|"+theirs:theirs+"|"+secret));
            secret=pledge=null;
            Prepare(BitConverter.ToInt32(hash,0)&Int32.MaxValue);
            var script=new StringBuilder(Convert.ToBase64String(hash));
            foreach(var b in Fight.Beats)script.AppendFormat(CultureInfo.InvariantCulture,
                "|{0},{1},{2},{3},{4},{5}",b.LeftAttacks?1:0,(int)b.Move,(int)b.Defense,b.LeftHp,b.RightHp,b.DurationMs);
            fingerprint=Convert.ToBase64String(Hash(script.ToString()));
            step=Step.Verify;
            Send("A|"+Tag()+"|"+fingerprint);
        }
        void Play()
        {
            SetPhase(DuelPhase.Fighting,(clipMs+999)/1000);timer.Start();Redraw();
        }
        bool Acknowledge(){return !shown||!peerShown||Send("F|"+Tag());}
        void Finish()
        {
            SetPhase(DuelPhase.Finished,IsPractice?0:90);
            if(IsPractice)timer.Stop();
            else if(Completed!=null)Completed(Won);
            Redraw();
        }
        void Handle(string message)
        {
            if(!connected||String.IsNullOrEmpty(message)||message.Length>255){Invalid();return;}
            var f=message.Split('|');
            if(Other==null){
                if(f.Length>=2&&f[0]=="P"&&f[1]!="2"){End("联机版本不同，请双方升级到同一版本后重新开房。");return;}
                if(Phase!=DuelPhase.Connecting||(Other=DuelPlayer.Parse(f))==null){Invalid();return;}
                // The name is the one shown on the accepted invite. Keeping it
                // local preserves the 8.1.1 manual-room wire format and seed.
                Other.Alias=opponent;
                if(link.PeerWardrobe){
                    awaitingAppearance=true;Send(Me.Appearance());return;
                }
                if(link.InvitedSkin=="round"&&Other.Look.Skin=="orange")Other.Look.Skin="round";
                BeginMatch();return;
            }
            if(awaitingAppearance){
                // Only catalogue IDs travel here. The recovered display must
                // map to the exact same compatible card and battle seed.
                if(!Other.RestoreAppearance(f)){Invalid();return;}
                awaitingAppearance=false;BeginMatch();return;
            }
            if(Phase==DuelPhase.Finished&&!PeerReady&&message=="R|"+Next()){
                PeerReady=true;CheckReady();return;
            }
            if(Phase==DuelPhase.Fighting){
                // A completed playback and the peer's receipt are both
                // required. Dropping the connection mid-fight earns nothing.
                if(!peerShown&&message=="N|"+Tag()){peerShown=true;Acknowledge();return;}
                if(shown&&peerShown&&message=="F|"+Tag()){Finish();return;}
            }
            if(Phase!=DuelPhase.Connecting||f.Length<2||f[1]!=Tag()){Invalid();return;}
            if(step==Step.Commit&&f[0]=="C"&&f.Length==3&&ValidToken(f[2],32)){
                pledge=f[2];step=Step.Reveal;Send("D|"+Tag()+"|"+secret);return;
            }
            if(step==Step.Reveal&&f[0]=="D"&&f.Length==3&&ValidToken(f[2],24)&&Commit(!Hosting,f[2])==pledge){
                Reveal(f[2]);return;
            }
            if(step==Step.Verify&&message=="A|"+Tag()+"|"+fingerprint){
                step=Hosting?Step.Ack:Step.Go;
                if(Hosting){sentAt=clock.ElapsedMilliseconds;Send("G|"+Tag());}
                return;
            }
            // Compensate for the acknowledgement's flight time without
            // relying on synchronised Windows clocks.
            if(step==Step.Go&&message=="G|"+Tag()){if(Send("K|"+Tag()))Play();return;}
            if(step==Step.Ack&&message=="K|"+Tag()){
                leadMs=(int)Math.Min(200,(clock.ElapsedMilliseconds-sentAt)/2);
                Play();return;
            }
            Invalid();
        }
        bool Send(string message)
        {
            if(!disposed&&link.Send(message))return true;
            End("连接已断开，请重新创建房间。");return false;
        }
        void Invalid(){End("双方对战数据不一致，请确认版本相同后重新开房。");}
        void End(string message)
        {
            if(disposed)return;
            Notice=message;Dispose();
            if(Phase!=DuelPhase.Finished)Phase=DuelPhase.Closed;
            Redraw();
        }
        public void Dispose()
        {
            if(disposed)return;
            disposed=true;secret=pledge=null;
            timer.Stop();timer.Tick-=Tick;clock.Stop();
            if(IsPractice)return;
            link.Connected-=Connected;link.Received-=Received;link.Closed-=Lost;
            link.Dispose();
        }
    }
}
