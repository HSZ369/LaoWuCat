using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Threading;

namespace LaoWuCat
{
    internal enum DuelPhase { Waiting, Connecting, Confirm, Choosing, Result, Finished, Closed }

    // Nothing in a participant card identifies a Windows account, workstation,
    // saved collection, or typing history. Never deserialize a peer's profile.
    internal sealed class DuelPlayer
    {
        internal readonly Outfit Look;
        internal readonly int Power;
        internal string Name {get{return Catalog.NameOf(Look.Skin);}}
        internal DuelPlayer(PetState owner)
        {
            Look=owner.Copy();
            Look.ValidateOutfit(owner);
            Power=BattleRules.Power(owner).Total;
        }
        DuelPlayer(Outfit outfit,int power){Look=outfit;Power=power;}
        internal string Card()
        {
            return "P|1|"+Power.ToString(CultureInfo.InvariantCulture)+"|"+Look.Skin+"|"+Look.Hat+"|"+Look.Neck+"|"+Look.Effect+"|"+Look.Prop;
        }
        internal static DuelPlayer Parse(string[] fields)
        {
            int power;
            if(fields.Length!=8||fields[0]!="P"||fields[1]!="1"||
               !Int32.TryParse(fields[2],NumberStyles.None,CultureInfo.InvariantCulture,out power)||
               power<BattleRules.Base||power>BattleRules.MaxPower)return null;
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

    internal sealed class DuelRound
    {
        internal readonly int Mine,Theirs,Chance;
        internal readonly bool Won;
        internal DuelRound(int mine,int theirs,int chance,bool won)
        {Mine=mine;Theirs=theirs;Chance=chance;Won=won;}
    }

    // Only the UI dispatcher mutates the match. Timers and delayed link callbacks
    // cannot advance a session that was replaced, closed or timed out.
    internal sealed class LanDuel : IDisposable
    {
        readonly LanLink link;
        readonly Dispatcher dispatcher;
        readonly DispatcherTimer timer;
        readonly Stopwatch clock=new Stopwatch();
        int duration;
        bool connected,disposed,shown,peerShown;
        string pledge,secret;
        int contribution;
        internal readonly bool Hosting;
        internal readonly DuelPlayer Me;
        internal DuelPlayer Other {get;private set;}
        internal readonly List<DuelRound> Results=new List<DuelRound>(5);
        internal DuelPhase Phase {get;private set;}
        internal int Match {get;private set;}
        internal int Round {get;private set;}
        internal int Mine {get;private set;}
        internal int Theirs {get;private set;}
        internal int Choice {get;private set;}
        internal bool Ready {get;private set;}
        internal bool PeerReady {get;private set;}
        internal bool PeerLocked {get{return pledge!=null;}}
        internal bool Active {get{return !disposed;}}
        internal string Notice {get;private set;}
        internal int Seconds {get;private set;}
        internal string Code {get{return Hosting&&Phase==DuelPhase.Waiting?link.Code:"";}}
        internal event Action Changed;
        internal event Action<int> Countdown;
        internal event Action<bool> Completed;

        internal LanDuel(Dispatcher ui,LanLink transport,bool hosting,PetState data)
        {
            dispatcher=ui;link=transport;Hosting=hosting;
            Me=new DuelPlayer(data);Choice=-1;Notice="";
            timer=new DispatcherTimer(DispatcherPriority.Background,ui);
            timer.Interval=TimeSpan.FromMilliseconds(150);timer.Tick+=Tick;
            link.Connected+=Connected;
            link.Received+=Received;
            link.Closed+=Lost;
            SetPhase(hosting?DuelPhase.Waiting:DuelPhase.Connecting,hosting?180:18);
        }
        bool started;
        internal void Start()
        {
            if(disposed||started)return;
            started=true;
            clock.Restart();timer.Start();
            try{link.Start();}catch{End("房间未能启动，请检查当前网络后重试。");}
        }
        void Post(Action action)
        {
            if(dispatcher.HasShutdownStarted)return;
            dispatcher.BeginInvoke(new Action(delegate{
                if(disposed)return;
                if(Expired())return;
                action();
            }),DispatcherPriority.Normal);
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
        void Lost(string message){Post(()=>End(String.IsNullOrWhiteSpace(message)?"对方已离开房间。":message));}
        void Redraw(){if(Changed!=null)Changed();}
        void SetPhase(DuelPhase phase,int seconds)
        {
            Phase=phase;Seconds=seconds;duration=seconds;clock.Restart();
        }
        bool Expired()
        {
            if(disposed)return true;
            if(clock.ElapsedMilliseconds<duration*1000L)return false;
            End(Phase==DuelPhase.Waiting?"邀请码已过期，请重新创建房间。":
                Phase==DuelPhase.Connecting?"连接超时，请确认两台电脑在同一网段，房间仍然开放。":
                Phase==DuelPhase.Finished?"房间已到期，本局战绩已保存。":"等待超时，已关闭房间。本局不计胜负。");
            return true;
        }
        void Tick(object sender,EventArgs e)
        {
            if(Expired())return;
            if(Phase==DuelPhase.Result&&!shown&&clock.ElapsedMilliseconds>=2850){
                shown=true;
                if(Send("N|"+Tag()))Advance();
                return;
            }
            int next=duration-(int)(clock.ElapsedMilliseconds/1000);
            if(next!=Seconds){Seconds=next;if(Countdown!=null)Countdown(next);}
        }
        string Tag(){return Match.ToString(CultureInfo.InvariantCulture)+"|"+Round.ToString(CultureInfo.InvariantCulture);}
        string Next(){return (Match+1).ToString(CultureInfo.InvariantCulture);}
        internal void Accept()
        {
            if(Expired()||Ready||Other==null||(Phase!=DuelPhase.Confirm&&Phase!=DuelPhase.Finished))return;
            Ready=true;
            if(Send("R|"+Next()))CheckReady();
        }
        void CheckReady()
        {
            if(Ready&&PeerReady){
                Match++;Round=Mine=Theirs=0;Results.Clear();
                Ready=PeerReady=false;
                BeginTurn();
            }
            Redraw();
        }
        void BeginTurn()
        {
            Round++;Choice=-1;pledge=secret=null;shown=peerShown=false;
            SetPhase(DuelPhase.Choosing,60);
        }
        void Advance()
        {
            if(!peerShown||!shown)return;
            BeginTurn();Redraw();
        }

        // Simultaneous choices. Both peers first commit to their move and a
        // fresh random contribution. Neither can change it after seeing the
        // other's move. Both independently calculate the host's result.
        string Commit(bool host,string move,string token)
        {
            string plain="LWC-DUEL-1|"+(host?"H":"G")+"|"+Tag()+"|"+move+"|"+token;
            using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(Encoding.ASCII.GetBytes(plain)));
        }
        static int ReadRoll(byte[] bytes){return bytes[0]*256+bytes[1];}
        internal void Choose(int move)
        {
            if(Expired()||Phase!=DuelPhase.Choosing||Choice>=0||move<0||move>2)return;
            var bytes=new byte[18];
            using(var random=RandomNumberGenerator.Create()){
                do{random.GetBytes(bytes);}while(ReadRoll(bytes)>=60000);
            }
            contribution=ReadRoll(bytes)%10000;
            Choice=move;secret=Convert.ToBase64String(bytes);
            if(!Send("C|"+Tag()+"|"+Commit(Hosting,move.ToString(CultureInfo.InvariantCulture),secret)))return;
            Reveal();
        }
        void Reveal()
        {
            if(Choice>=0&&PeerLocked&&!Send("D|"+Tag()+"|"+Choice.ToString(CultureInfo.InvariantCulture)+"|"+secret))return;
            Redraw();
        }
        static byte[] Decode(string value,int length)
        {
            try{
                var bytes=Convert.FromBase64String(value);
                return bytes.Length==length&&Convert.ToBase64String(bytes)==value?bytes:null;
            }catch(FormatException){return null;}
        }
        void Handle(string message)
        {
            if(!connected||String.IsNullOrEmpty(message)||message.Length>255){Invalid();return;}
            var f=message.Split('|');
            if(Other==null){
                if(Phase!=DuelPhase.Connecting||(Other=DuelPlayer.Parse(f))==null){Invalid();return;}
                SetPhase(DuelPhase.Confirm,90);Redraw();return;
            }
            if((Phase==DuelPhase.Confirm||Phase==DuelPhase.Finished)&&!PeerReady&&message=="R|"+Next()){
                PeerReady=true;CheckReady();return;
            }
            if(Phase==DuelPhase.Result&&!peerShown&&message=="N|"+Tag()){
                peerShown=true;Advance();return;
            }
            if(Phase!=DuelPhase.Choosing||f.Length<4||f[1]+"|"+f[2]!=Tag()){Invalid();return;}
            if(f[0]=="C"&&f.Length==4&&!PeerLocked&&Decode(f[3],32)!=null){
                pledge=f[3];Reveal();return;
            }
            if(f[0]=="D"&&f.Length==5&&PeerLocked&&Choice>=0&&f[3].Length==1&&
                f[3][0]>='0'&&f[3][0]<='2'&&Commit(!Hosting,f[3],f[4])==pledge){
                byte[] roll=Decode(f[4],18);
                if(roll==null||ReadRoll(roll)>=60000){Invalid();return;}
                Resolve(f[3][0]-'0',(contribution+ReadRoll(roll))%10000);return;
            }
            Invalid();
        }
        void Resolve(int theirs,int roll)
        {
            int chance=BattleRules.Chance(Me.Power,Other.Power,Choice,theirs);
            bool take=BattleRules.Wins(Me.Power,Other.Power,Choice,theirs,Hosting?roll:9999-roll);
            Results.Add(new DuelRound(Choice,theirs,chance,take));
            if(take)Mine++;else Theirs++;
            secret=pledge=null;
            if(Math.Max(Mine,Theirs)==BattleRules.TargetWins){
                SetPhase(DuelPhase.Finished,90);
                if(Completed!=null)Completed(Mine>Theirs);
            }else SetPhase(DuelPhase.Result,20);
            Redraw();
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
            link.Connected-=Connected;link.Received-=Received;link.Closed-=Lost;
            link.Dispose();
        }
    }
}
