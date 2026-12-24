using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Checks
    {
        static void AwaitDuel(Func<bool> match,string label,int timeout=6000)
        {
            var sw=Stopwatch.StartNew();
            while(!match()&&sw.ElapsedMilliseconds<timeout)Pump(18);
            Check(match(),label);
        }
        static PetState Veteran()
        {
            var s=new PetState{Total=50987123,Skin="sun",Hat="h75",Neck="n8",Prop="p72",Effect="e12"};
            foreach(var i in Catalog.Pool)s.Inventory[i.Id]=i.Group==0?4:1;
            return s;
        }
        static int ClipTime(LanDuel d){return LanDuel.IntroMs+d.Fight.Beats.Sum(b=>b.DurationMs)+LanDuel.OutroMs;}
        static void RejectDuel(string notice,params string[] messages)
        {
            var gate=LanLink.TestHost();int scores=0;
            using(var target=new LanDuel(Dispatcher.CurrentDispatcher,gate,true,new PetState()))
            using(var fake=LanLink.TestJoin(gate.Code)){
                target.Completed+=win=>scores++;
                fake.Connected+=delegate{foreach(var message in messages)fake.Send(message);};
                target.Start();fake.Start();
                AwaitDuel(()=>!target.Active,"malformed match rejected");
                Check(target.Phase==DuelPhase.Closed&&scores==0&&target.Notice.Contains(notice),"invalid match not scored");
            }
        }
        internal static void DuelTests()
        {
            var ui=Dispatcher.CurrentDispatcher;
            var a=Veteran();var b=new PetState{Skin="round"};
            var card=new DuelPlayer(a).Card();
            Check(card=="P|2|1000|sun|h75|n8|e12|p72"&&!card.Contains(a.Total.ToString()),"only outfit and power");
            Check(new DuelPlayer(b).Card()=="P|2|100|orange||||","round uses the original 8.2 and 8.3.0 wire format");
            foreach(string bad in new[]{"","P","P|1|300|blue||||","P|2|1001|blue||||","P|2|-3|blue||||",
                "P|2|150|blue|g1|||","P|2|150|blue|h10000|||","P|2|145|notacat||||","P|2|200|blue|||||extra"})
                Check(DuelPlayer.Parse(bad.Split('|'))==null,"invalid opponent card");
            int played=0;bool firstWon=false;long tickets=a.Tickets;
            var host=LanLink.TestHost();string invitation=host.Code;var guest=LanLink.TestJoin(invitation);
            using(var x=new LanDuel(ui,host,true,a){TestSpeed=60})
            using(var y=new LanDuel(ui,guest,false,b){TestSpeed=20}){
                x.Completed+=win=>{played++;firstWon=win;a.RecordDuel(win);};
                y.Completed+=win=>b.RecordDuel(win);
                Check(x.Code==invitation&&y.Code==""&&!x.IsPractice,"invitation only on host");
                x.Start();y.Start();
                AwaitDuel(()=>x.Phase==DuelPhase.Fighting&&y.Phase==x.Phase,"auto-play without initial input");
                Check(x.Me.Power==1000&&y.Me.Power==100&&y.Other.Look.Neck=="n8"&&x.Code=="","snapshot transferred");
                b.Total=2000000;b.Skin="orange";
                Check(y.Me.Power==100&&y.Me.Look.Skin=="round"&&x.Other.Look.Skin=="orange"&&
                    x.Other.Card()==y.Me.Card()&&x.Other.Power==100,"manual-room fallback with a locked round skin and identical seed card");
                for(int m=1;m<=2;m++){
                    x.Accept();y.Accept();
                    Check(x.Match==m&&y.Match==m&&!x.Ready&&!x.PeerReady&&x.Won!=y.Won&&x.Won==x.Fight.LeftWon,"opposing seats");
                    var left=x.Fight.Beats;var right=y.Fight.Beats;
                    Check(left.Length==right.Length&&left.Zip(right,(l,r)=>l.LeftAttacks==r.LeftAttacks&&l.Move==r.Move&&
                        l.Defense==r.Defense&&l.LeftHp==r.LeftHp&&l.RightHp==r.RightHp&&l.DurationMs==r.DurationMs).All(v=>v),
                        "identical script, host always left");
                    int duration=ClipTime(x),before=y.ElapsedMs;
                    AwaitDuel(()=>x.ElapsedMs==duration,"host played whole script");
                    Check(y.ElapsedMs>before&&y.ElapsedMs<duration&&played==m-1&&b.DuelWins+b.DuelLosses==m-1,
                        "wait for slower peer before scoring");
                    AwaitDuel(()=>x.Phase==DuelPhase.Finished&&y.Phase==x.Phase,"mutual finish receipt");
                    Check(x.ElapsedMs==duration&&y.ElapsedMs==duration&&played==m&&firstWon==x.Won,"one result after both finish");
                    y.Accept();y.Accept();
                    AwaitDuel(()=>x.PeerReady,"one rematch accepted");
                    Check(x.Phase==DuelPhase.Finished&&y.Phase==x.Phase&&x.Match==m,"one request cannot restart");
                    x.Accept();x.Accept();
                    AwaitDuel(()=>x.Phase==DuelPhase.Fighting&&y.Phase==x.Phase&&x.Match==m+1,"rematch");
                }
                Check(a.DuelWins==b.DuelLosses&&a.DuelLosses==b.DuelWins&&a.DuelWins+a.DuelLosses==2,"one record per match");
                AwaitDuel(()=>x.ElapsedMs==ClipTime(x),"one side finished before disconnect");
                y.Dispose();AwaitDuel(()=>x.Phase==DuelPhase.Closed&&!x.Active,"disconnect ends room");
                Check(played==2&&a.Tickets==tickets&&a.Inventory.Count==343&&a.Qty("round")==1&&a.Total==50987123&&a.Pity==0&&a.Draws==0,"interrupted match no penalty");
            }
            var folder=Path.GetFullPath("work/duel-"+Guid.NewGuid().ToString("N"));
            var profile=new Profile(folder);
            Check(profile.Save(a),"write local match counters");
            var saved=profile.Load();
            Check(saved.DuelWins==a.DuelWins&&saved.DuelLosses==a.DuelLosses&&!File.ReadAllText(Path.Combine(folder,"home-v8.json")).Contains(invitation),"no invite in save");
            using(var solo=LanDuel.Practice(ui,a)){
                solo.TestSpeed=90;solo.Completed+=win=>played++;
                Check(solo.IsPractice&&solo.Hosting&&solo.Code==""&&solo.Fight==null,"practice created offline");
                solo.Start();solo.Start();
                string skin=solo.Other.Look.Skin;
                Check(solo.Phase==DuelPhase.Fighting&&skin!=solo.Me.Look.Skin&&Math.Abs(solo.Me.Power-solo.Other.Power)<=80,"practice opponent");
                AwaitDuel(()=>solo.Phase==DuelPhase.Finished,"practice finished");
                solo.Accept();
                Check(solo.Phase==DuelPhase.Fighting&&solo.Match==2&&skin!=solo.Other.Look.Skin,"fresh offline opponent");
                AwaitDuel(()=>solo.Phase==DuelPhase.Finished,"practice rematch");
                Check(played==2&&solo.ElapsedMs==ClipTime(solo)&&solo.Seconds==0,"practice never scores");
            }
            RejectDuel("升级到同一版本","P|1|150|orange||||");
            RejectDuel("不一致","P|2|999999|orange||||");
            RejectDuel("不一致",card,"R|1");
            RejectDuel("不一致",card,"C|1|"+Convert.ToBase64String(new byte[32]),"D|1|"+Convert.ToBase64String(new byte[24]));
            RejectDuel("不一致",card,"F|1");
            Console.WriteLine("PASS automatic two-peer replay, shared script, rematches, late peer, disconnect, private save, offline practice, invalid cards and openings");
        }
    }
}
