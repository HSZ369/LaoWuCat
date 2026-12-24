#if TEST
using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Checks
    {
        static void WaitRps(Func<bool> ready,string label,int timeout=5000)
        {
            var sw=Stopwatch.StartNew();
            while(!ready()&&sw.ElapsedMilliseconds<timeout)Pump(12);
            Check(ready(),"RPS "+label);
        }
        static void CheckRpsSync(RpsMatch a,RpsMatch b)
        {
            Check(a.Round==b.Round&&a.Mine==b.Theirs&&a.Theirs==b.Mine&&a.History.Count==b.History.Count,"RPS mirrored scores");
            for(int i=0;i<a.History.Count;i++){
                var x=a.History[i];var y=b.History[i];
                Check(x.MyHand==y.TheirHand&&x.TheirHand==y.MyHand&&x.MyAuto==y.TheirAuto&&x.TheirAuto==y.MyAuto&&
                      x.Outcome==-y.Outcome,"RPS mirrored confirmed turn");
            }
        }
        static void RpsPair(int mode,PetState mine)
        {
            var ui=Dispatcher.CurrentDispatcher;
            var h=LanLink.TestHost();var g=LanLink.TestJoin(h.Code);
            using(var x=new RpsMatch(ui,h,true,mine,new LanPlayer{Name="客人",Power=100}))
            using(var y=new RpsMatch(ui,g,false,new PetState(),new LanPlayer{Name="房主",Power=1000})){
                int finished=0;bool dispatcher=true;
                foreach(var match in new[]{x,y}){
                    match.TestTimings(mode==2?240:1200,mode==1?40:165);
                    match.Changed+=delegate{
                        dispatcher&=ui.CheckAccess();
                        if(match.Phase==RpsPhase.Finished)finished++;
                        if(mode==1&&match.Phase==RpsPhase.Choosing&&match.MyHand==RpsHand.None)
                            match.Pick((RpsHand)(match.Round%3+1));
                    };
                }
                x.Start();x.Start();y.Start();
                if(mode==1){
                    WaitRps(()=>finished==2,"round cap",10000);
                    Check(x.Round==15&&x.History.Count==15&&x.Mine==0&&x.Theirs==0&&x.Outcome==0&&y.Outcome==0,"RPS 15 ties");
                    CheckRpsSync(x,y);return;
                }
                WaitRps(()=>x.Phase==RpsPhase.Choosing&&y.Phase==RpsPhase.Choosing,"negotiated mode");
                Check(!x.Practice&&x.Round==1&&x.Seconds>0,"RPS first turn");
                if(mode==2){
                    x.Pick(RpsHand.Rock);
                    WaitRps(()=>x.History.Count==1&&y.History.Count==1,"peer timeout");
                    Check(x.TheirAuto&&!x.MyAuto&&y.MyAuto&&!y.TheirAuto,"RPS automatic flag authenticated");
                    CheckRpsSync(x,y);
                    y.Dispose();y.Dispose();
                    WaitRps(()=>x.Phase==RpsPhase.Closed,"disconnect");
                    Check(finished==0&&x.Outcome==0&&x.Notice.Length>0,"RPS interruption carries no result");
                    return;
                }
                var a=new[]{RpsHand.Rock,RpsHand.Paper,RpsHand.Scissors,RpsHand.Paper,RpsHand.Scissors};
                var b=new[]{RpsHand.Scissors,RpsHand.Scissors,RpsHand.Scissors,RpsHand.Rock,RpsHand.Paper};
                int[] results={1,-1,0,1,1};
                for(int i=0;i<a.Length;i++){
                    WaitRps(()=>x.Phase==RpsPhase.Choosing&&x.Phase==y.Phase&&x.Round==i+1&&y.Round==i+1,"round reset");
                    Check(x.TheirHand==RpsHand.None&&y.TheirHand==RpsHand.None&&x.MyHand==RpsHand.None,"RPS hands reset");
                    if(i==0){
                        x.Pick(RpsHand.None);x.Pick((RpsHand)9);
                        Check(x.MyHand==RpsHand.None,"RPS invalid choices ignored");
                        x.Pick(a[i]);x.Pick(RpsHand.Paper);Pump(110);
                        Check(x.MyHand==a[i]&&y.TheirHand==RpsHand.None&&x.History.Count==0,"RPS locked hidden hand");
                    }
                    y.Pick(b[i]);x.Pick(a[i]);
                    WaitRps(()=>x.History.Count==i+1&&y.History.Count==i+1,"both revealed");
                    Check(x.Phase==RpsPhase.Revealing&&y.Phase==RpsPhase.Revealing&&x.History[i].Outcome==results[i],
                        "RPS score and final reveal hold");
                }
                Check(finished==0,"RPS no early payout");
                WaitRps(()=>finished==2,"final playback receipts");
                Check(x.Mine==3&&x.Theirs==1&&x.Outcome==1&&y.Outcome==-1&&dispatcher,"RPS first to three on UI thread");
                CheckRpsSync(x,y);
            }
        }
        static void RpsReject(bool altered)
        {
            var host=LanLink.TestHost();int pending=0;
            using(var m=new RpsMatch(Dispatcher.CurrentDispatcher,host,true,new PetState(),new LanPlayer()))
            using(var test=LanLink.TestJoin(host.Code)){
                string value="20|"+Convert.ToBase64String(new byte[24]);string hash;
                using(var sha=SHA256.Create())
                    hash=Convert.ToBase64String(sha.ComputeHash(Encoding.ASCII.GetBytes("LWC-RPS-1|1|G|"+value)));
                test.Connected+=delegate{test.Send("RPS1|G");};
                test.Received+=s=>{
                    if(s.StartsWith("C|"))test.Send("C|1|"+hash);
                    if(s.StartsWith("D|"))test.Send("D|1|"+(altered?"30"+value.Substring(2):value));
                    if(s.StartsWith("A|"))Interlocked.Exchange(ref pending,1);
                };
                m.Start();test.Start();
                WaitRps(()=>m.Phase==RpsPhase.Choosing,"test negotiation");
                m.Pick(RpsHand.Rock);
                if(!altered){
                    WaitRps(()=>Interlocked.CompareExchange(ref pending,0,0)==1,"peer withholds confirmation");
                    Check(m.TheirHand==RpsHand.None&&m.Mine==0&&m.History.Count==0,"RPS private until both confirm");
                    test.Send("A|1|incorrect");
                }
                WaitRps(()=>m.Phase==RpsPhase.Closed,"reject invalid opening or confirmation");
                Check(m.History.Count==0&&m.TheirHand==RpsHand.None&&m.Outcome==0,"RPS invalid turn never displayed");
            }
        }
        internal static void RpsMatchTests()
        {
            int[] rules={0,1,-1,-1,0,1,1,-1,0};
            for(int i=0;i<rules.Length;i++)
                Check(new RpsTurn((RpsHand)(i/3+1),(RpsHand)(i%3+1),false,true).Outcome==rules[i],"RPS all nine hand combinations");
            var s=new PetState{Total=51892,DuelWins=7,DuelLosses=5,RpsWins=3,RpsLosses=1,RpsDraws=2};
            long tickets=s.Tickets;
            using(var solo=new RpsMatch(Dispatcher.CurrentDispatcher,null,true,s,null)){
                solo.TestTimings(1150,60);bool countdown=false;
                solo.Changed+=delegate{if(solo.Phase==RpsPhase.Choosing&&solo.Seconds==1)countdown=true;};
                solo.Start();
                Check(solo.Practice&&solo.Seconds==2&&solo.TheirHand==RpsHand.None&&solo.Remaining<=1,"RPS solo start");
                WaitRps(()=>countdown,"whole second UI update");
                solo.Pick(RpsHand.Paper);
                Check(solo.Phase==RpsPhase.Revealing&&solo.TheirHand!=RpsHand.None&&solo.TheirAuto&&!solo.MyAuto,"RPS solo reveal");
                solo.TestTimings(70,40);
                WaitRps(()=>solo.Phase==RpsPhase.Finished,"offline autopilot");
                Check(solo.Round==solo.History.Count&&solo.Round>=3&&solo.Round<=15&&solo.History.Skip(1).All(t=>t.MyAuto&&t.TheirAuto)&&
                      solo.Remaining==0&&solo.Outcome==solo.Mine.CompareTo(solo.Theirs),"RPS bounded AI");
            }
            RpsPair(0,s);RpsPair(1,s);RpsPair(2,s);
            RpsReject(true);RpsReject(false);
            Check(s.DuelWins==7&&s.DuelLosses==5&&s.Total==51892&&s.Tickets==tickets&&
                s.RpsWins==3&&s.RpsLosses==1&&s.RpsDraws==2,"RPS never writes the profile");
            Console.WriteLine("PASS RPS practice, UI countdown, double-lock, confirmed hands, wins/ties/15-round cap, timeouts, disconnect and malformed reveals");
        }
    }
}
#endif
