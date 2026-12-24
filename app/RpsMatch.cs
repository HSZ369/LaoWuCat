using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Threading;

namespace LaoWuCat
{
    internal enum RpsHand { None,Rock,Scissors,Paper }
    internal enum RpsPhase { Connecting,Choosing,Revealing,Finished,Closed }

    internal sealed class RpsTurn
    {
        internal readonly RpsHand MyHand,TheirHand;
        internal readonly bool MyAuto,TheirAuto;
        internal readonly int Outcome;
        internal RpsTurn(RpsHand mine,RpsHand theirs,bool auto,bool peerAuto)
        {
            MyHand=mine;TheirHand=theirs;MyAuto=auto;TheirAuto=peerAuto;
            Outcome=mine==theirs?0:((int)mine%3+1==(int)theirs?1:-1);
        }
    }

    // A stand-alone match. No player stats, key counts or saves are exchanged.
    internal sealed class RpsMatch : IDisposable
    {
        readonly Dispatcher ui;
        readonly LanLink link;
        readonly bool host;
        readonly DispatcherTimer timer;
        readonly Stopwatch clock=new Stopwatch();
        readonly Random random;
        bool started,connected,disposed,localShown,peerShown,confirmed;
        int chooseMs=5000,revealMs=1700,duration=15000;
        long finishAt;
        string pledge,opening,receipt;
        RpsHand predicted,theirPending;
        bool autoPending;

        internal event Action Changed;
        internal readonly List<RpsTurn> History=new List<RpsTurn>(15);
        internal bool Practice {get{return link==null;}}
        internal RpsPhase Phase {get;private set;}
        internal int Round {get;private set;}
        internal int Mine {get;private set;}
        internal int Theirs {get;private set;}
        internal int Seconds {get;private set;}
        internal double Remaining {get{return duration<=0?0:Math.Max(0,1-clock.Elapsed.TotalMilliseconds/duration);}}
        internal RpsHand MyHand {get;private set;}
        internal RpsHand TheirHand {get;private set;}
        internal bool MyAuto {get;private set;}
        internal bool TheirAuto {get;private set;}
        internal string Notice {get;private set;}
        internal int Outcome {get;private set;}
        string Tag {get{return Round.ToString(CultureInfo.InvariantCulture);}}
        bool Last {get{return Mine>=3||Theirs>=3||Round>=15;}}

        internal RpsMatch(Dispatcher ui,LanLink link,bool hosting,PetState state,LanPlayer peer)
        {
            if((link==null)!=(peer==null))throw new ArgumentException("缺少猜拳好友或连接。");
            this.ui=ui;this.link=link;host=hosting;Notice="";
            random=new Random(BitConverter.ToInt32(RandomBytes(4),0));
            Phase=RpsPhase.Connecting;Seconds=15;
            timer=new DispatcherTimer(DispatcherPriority.Normal,ui);
            timer.Interval=TimeSpan.FromMilliseconds(30);timer.Tick+=Tick;
            if(Practice)return;
            link.Connected+=Connected;link.Received+=Received;link.Closed+=Lost;
        }
#if TEST
        internal void TestTimings(int chooseMs,int revealMs)
        {
            this.chooseMs=Math.Max(1,chooseMs);this.revealMs=Math.Max(1,revealMs);
            if(Phase==RpsPhase.Choosing)duration=this.chooseMs;
            if(Phase==RpsPhase.Revealing)duration=this.revealMs;
        }
#endif
        internal void Start()
        {
            if(started||disposed)return;
            started=true;clock.Start();timer.Start();
            if(Practice){Begin();return;}
            try{link.Start();}catch{Close("猜拳连接未能启动，请重新邀请。");return;}
            Refresh();
        }
        void Post(Action action)
        {
            if(!ui.HasShutdownStarted)ui.BeginInvoke(new Action(delegate{if(!Expired())action();}),DispatcherPriority.Normal);
        }
        void Connected()
        {
            Post(delegate{
                if(connected){Invalid();return;}
                connected=true;Send(host?"RPS1|H":"RPS1|G");
            });
        }
        void Received(string text){Post(()=>Handle(text));}
        void Lost(string message)
        {
            Post(delegate{
                if(confirmed)Finish();
                else Close(Phase==RpsPhase.Connecting?"好友未能连接，请重新邀请。":"好友已断开，本局不计胜负。");
            });
        }
        bool Send(string text)
        {
            if(link.Send(text))return true;
            Close("连接已断开，本局不计胜负。");return false;
        }
        void Refresh(){if(Changed!=null)Changed();}
        void Enter(RpsPhase phase,int ms)
        {
            Phase=phase;duration=ms;Seconds=(ms+999)/1000;clock.Restart();
        }
        bool Expired()
        {
            if(disposed)return true;
            if(!Practice&&!confirmed&&clock.ElapsedMilliseconds>=duration+(Phase==RpsPhase.Connecting?0:8000)){
                Close(Phase==RpsPhase.Connecting?"猜拳连接超时，请重新邀请。":"等待好友确认超时，本局不计胜负。");
                return true;
            }
            return false;
        }
        void Tick(object sender,EventArgs args)
        {
            if(Expired())return;
            long elapsed=clock.ElapsedMilliseconds;
            int left=(int)Math.Max(0,(duration-elapsed+999)/1000);
            bool changed=Seconds!=left;Seconds=left;
            if(elapsed>=duration){
                if(Phase==RpsPhase.Choosing&&MyHand==RpsHand.None){Lock(predicted,true);return;}
                if(Phase==RpsPhase.Revealing&&!localShown){
                    localShown=true;
                    if(Practice||Send("N|"+Tag))Advance();
                    if(changed&&Phase==RpsPhase.Revealing)Refresh();
                    return;
                }
                if(confirmed&&elapsed>=finishAt){Finish();return;}
            }
            if(changed)Refresh();
        }

        // Sample recent completed hands only. Both automatic picks are fixed
        // before the current round's buttons become available.
        RpsHand Predict(bool opponent)
        {
            int n=History.Count;
            if(n==0||random.Next(100)<55)return (RpsHand)random.Next(1,4);
            var prior=History[n-1-random.Next(Math.Min(6,n))];
            var likely=opponent?prior.MyHand:prior.TheirHand;
            return likely==RpsHand.Rock?RpsHand.Paper:likely==RpsHand.Paper?RpsHand.Scissors:RpsHand.Rock;
        }
        void Begin()
        {
            Round++;
            MyHand=TheirHand=RpsHand.None;MyAuto=TheirAuto=localShown=peerShown=false;
            predicted=Predict(false);theirPending=Practice?Predict(true):RpsHand.None;autoPending=Practice;
            Enter(RpsPhase.Choosing,chooseMs);Refresh();
        }
        internal void Pick(RpsHand hand)
        {
            if(disposed||Phase!=RpsPhase.Choosing||MyHand!=RpsHand.None||(int)hand<1||(int)hand>3||Expired())return;
            bool late=clock.ElapsedMilliseconds>=chooseMs;
            Lock(late?predicted:hand,late);
        }
        void Lock(RpsHand hand,bool automatic)
        {
            MyHand=hand;MyAuto=automatic;
            if(automatic)Seconds=0;
            if(Practice){ShowHands();return;}
            opening=((int)hand).ToString(CultureInfo.InvariantCulture)+(automatic?"1":"0")+"|"+Convert.ToBase64String(RandomBytes(24));
            if(!Send("C|"+Tag+"|"+Commit(host,opening)))return;
            if(pledge!=null&&!Send("D|"+Tag+"|"+opening))return;
            Refresh();
        }
        static byte[] RandomBytes(int size)
        {
            var result=new byte[size];
            using(var rng=RandomNumberGenerator.Create())rng.GetBytes(result);
            return result;
        }
        static string Digest(string text)
        {
            using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(Encoding.ASCII.GetBytes(text)));
        }
        string Commit(bool hosting,string value){return Digest("LWC-RPS-1|"+Tag+"|"+(hosting?"H|":"G|")+value);}
        static bool Token(string value,int length)
        {
            try{
                var bytes=Convert.FromBase64String(value);
                return bytes.Length==length&&Convert.ToBase64String(bytes)==value;
            }catch(FormatException){return false;}
        }

        // C commits the role, round, hand, automatic flag and a fresh nonce.
        // D opens only after both C packets. A confirms both checked openings
        // in host/guest order before a hand or score can reach the UI.
        void Handle(string text)
        {
            if(!connected||String.IsNullOrEmpty(text)||text.Length>96){Invalid();return;}
            if(Phase==RpsPhase.Connecting){
                if(text!=(host?"RPS1|G":"RPS1|H")){Invalid();return;}
                Begin();return;
            }
            if(Phase==RpsPhase.Revealing){
                if(text=="N|"+Tag&&!peerShown){peerShown=true;Advance();return;}
                if(text=="F|"+Tag&&Last&&localShown&&peerShown&&!confirmed){
                    confirmed=true;
                    // Leave the outgoing receipt time to drain before returning
                    // the link to the UI, even when the two reveals end together.
                    finishAt=clock.ElapsedMilliseconds+90;return;
                }
                Invalid();return;
            }
            var f=text.Split('|');
            if(f.Length<2||f[1]!=Tag){Invalid();return;}
            if(f[0]=="C"&&f.Length==3&&pledge==null&&Token(f[2],32)){
                pledge=f[2];
                if(opening!=null)Send("D|"+Tag+"|"+opening);
                return;
            }
            if(f[0]=="D"&&f.Length==4&&opening!=null&&pledge!=null&&receipt==null&&
                f[2].Length==2&&f[2][0]>='1'&&f[2][0]<='3'&&(f[2][1]=='0'||f[2][1]=='1')&&Token(f[3],24)){
                string value=f[2]+"|"+f[3];
                if(Commit(!host,value)!=pledge){Invalid();return;}
                theirPending=(RpsHand)(f[2][0]-'0');autoPending=f[2][1]=='1';
                receipt=Digest("LWC-RPS-ACK|"+Tag+"|"+(host?opening+"|"+value:value+"|"+opening));
                Send("A|"+Tag+"|"+receipt);return;
            }
            if(receipt!=null&&text=="A|"+Tag+"|"+receipt){ShowHands();return;}
            Invalid();
        }
        void ShowHands()
        {
            pledge=opening=receipt=null;
            TheirHand=theirPending;TheirAuto=autoPending;
            var turn=new RpsTurn(MyHand,TheirHand,MyAuto,TheirAuto);
            History.Add(turn);
            if(turn.Outcome>0)Mine++;else if(turn.Outcome<0)Theirs++;
            Enter(RpsPhase.Revealing,revealMs);Refresh();
        }
        void Advance()
        {
            if(!Practice&&(!localShown||!peerShown))return;
            if(!Last){Begin();return;}
            if(Practice)Finish();else Send("F|"+Tag);
        }
        void Finish()
        {
            Phase=RpsPhase.Finished;Outcome=Mine.CompareTo(Theirs);Release();Refresh();
        }
        void Invalid(){Close("双方猜拳数据不一致，请确认版本后重新邀请。");}
        void Close(string reason)
        {
            Phase=RpsPhase.Closed;Notice=reason;Release();Refresh();
        }
        void Release()
        {
            disposed=true;pledge=opening=receipt=null;
            duration=Seconds=0;timer.Stop();timer.Tick-=Tick;clock.Stop();
            if(Practice)return;
            link.Connected-=Connected;link.Received-=Received;link.Closed-=Lost;
            link.Dispose();
        }
        public void Dispose()
        {
            if(!disposed){Phase=RpsPhase.Closed;Release();}
            Changed=null;
        }
    }
}
