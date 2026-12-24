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
        internal static void DuelTests()
        {
            var ui=Dispatcher.CurrentDispatcher;
            var a=Veteran();var b=new PetState{Skin="blue"};
            var card=new DuelPlayer(a).Card();
            Check(card=="P|1|1000|sun|h75|n8|e12|p72"&&!card.Contains(a.Total.ToString()),"only outfit and power");
            foreach(string bad in new[]{"","P","P|2|300|blue||||","P|1|1001|blue||||","P|1|-3|blue||||",
                "P|1|150|blue|g1|||","P|1|150|blue|h10000|||","P|1|145|notacat||||","P|1|200|blue|||||extra"})
                Check(DuelPlayer.Parse(bad.Split('|'))==null,"invalid opponent card");
            int played=0;bool firstWon=false;long tickets=a.Tickets;
            var host=LanLink.TestHost();string invitation=host.Code;var guest=LanLink.TestJoin(invitation);
            using(var x=new LanDuel(ui,host,true,a))
            using(var y=new LanDuel(ui,guest,false,b)){
                x.Completed+=win=>{played++;firstWon=win;a.RecordDuel(win);};
                y.Completed+=win=>b.RecordDuel(win);
                x.Start();y.Start();
                AwaitDuel(()=>x.Phase==DuelPhase.Confirm&&y.Phase==x.Phase,"connected peers");
                Check(x.Me.Power==1000&&y.Me.Power==100&&y.Other.Look.Neck=="n8","snapshot transferred");
                b.Total=2000000;b.Skin="orange";
                Check(y.Me.Power==100&&y.Me.Look.Skin=="blue"&&x.Other.Power==100,"locked card throughout room");
                for(int m=1;m<=2;m++){
                    y.Accept();y.Accept();
                    AwaitDuel(()=>x.PeerReady,"one player ready");
                    x.Choose(1);Check(x.Choice==-1||x.Phase==DuelPhase.Finished,"one ready cannot start");
                    x.Accept();x.Accept();
                    AwaitDuel(()=>x.Phase==DuelPhase.Choosing&&y.Phase==x.Phase,"mutual consent");
                    Check(x.Match==m&&x.Round==1&&y.Round==1&&x.Results.Count==0,"fresh match");
                    for(int n=1;n<=5;n++){
                        int f=x.Round%3,g=(f+1)%3;
                        Check(x.Round==n&&y.Round==n,"same round");
                        x.Choose(-1);x.Choose(3);Check(x.Choice<0,"invalid button ignored");
                        var early=n%2==0?x:y;var later=early==x?y:x;
                        early.Choose(f);early.Choose(g);
                        AwaitDuel(()=>later.PeerLocked,"peer committed");
                        Check(early.Choice==f&&later.Choice<0&&later.Results.Count==n-1,"sealed simultaneous choices");
                        later.Choose(g);
                        AwaitDuel(()=>x.Results.Count==n&&y.Results.Count==n,"revealed choices");
                        var local=x.Results.Last();var remote=y.Results.Last();
                        Check(local.Mine==remote.Theirs&&local.Theirs==remote.Mine&&local.Won!=remote.Won&&
                            local.Chance+remote.Chance==10000&&x.Mine==y.Theirs&&x.Theirs==y.Mine&&x.Mine+x.Theirs==n,
                            "consistent outcome and chances from opposing seats");
                        if(x.Phase==DuelPhase.Finished)break;
                        AwaitDuel(()=>x.Phase==DuelPhase.Choosing&&y.Phase==x.Phase,"both agree on next round",7200);
                    }
                    Check(x.Phase==DuelPhase.Finished&&y.Phase==x.Phase&&played==m&&Math.Max(x.Mine,x.Theirs)==3&&
                        x.Results.Count>=3&&x.Results.Count<=5&&firstWon==(x.Mine>y.Mine),"first to three");
                }
                Check(a.DuelWins==b.DuelLosses&&a.DuelLosses==b.DuelWins&&a.DuelWins+a.DuelLosses==2,"one record per match");
                x.Accept();y.Accept();AwaitDuel(()=>x.Phase==DuelPhase.Choosing&&x.Match==3,"third match");
                y.Dispose();AwaitDuel(()=>x.Phase==DuelPhase.Closed&&!x.Active,"disconnect ends room");
                Check(played==2&&a.Tickets==tickets&&a.Inventory.Count==342&&a.Total==50987123&&a.Pity==0&&a.Draws==0,"interrupted match no penalty");
            }
            var folder=Path.GetFullPath("work/duel-"+Guid.NewGuid().ToString("N"));
            var profile=new Profile(folder);
            Check(profile.Save(a),"write local match counters");
            var saved=profile.Load();
            Check(saved.DuelWins==a.DuelWins&&saved.DuelLosses==a.DuelLosses&&!File.ReadAllText(Path.Combine(folder,"home-v8.json")).Contains(invitation),"no invite in save");
            var gate=LanLink.TestHost();
            using(var target=new LanDuel(ui,gate,true,b))
            using(var fake=LanLink.TestJoin(gate.Code)){
                fake.Connected+=delegate{fake.Send("P|1|999999|orange||||");};
                target.Start();fake.Start();
                AwaitDuel(()=>!target.Active,"reject out of range power");
                Check(target.Phase==DuelPhase.Closed&&target.Results.Count==0,"invalid peer rejected");
            }
            gate=LanLink.TestHost();
            using(var target=new LanDuel(ui,gate,true,b))
            using(var fake=LanLink.TestJoin(gate.Code)){
                fake.Connected+=delegate{fake.Send(card);fake.Send("R|1");};
                target.Start();fake.Start();
                AwaitDuel(()=>target.PeerReady,"fake player confirmed");target.Accept();
                fake.Send("C|1|1|"+Convert.ToBase64String(new byte[32]));
                AwaitDuel(()=>target.PeerLocked,"sealed commitment");
                target.Choose(1);fake.Send("D|1|1|2|"+Convert.ToBase64String(new byte[18]));
                AwaitDuel(()=>!target.Active,"incorrect opening rejected");
                Check(target.Phase==DuelPhase.Closed&&target.Results.Count==0,"mismatched move not scored");
            }
            Console.WriteLine("PASS two peers, sealed simultaneous moves, results, double rematch, disconnect, no inventory loss, invalid cards and openings, private save");
        }
    }
}
