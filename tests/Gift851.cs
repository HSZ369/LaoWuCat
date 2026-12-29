using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    // Only exercise the actual profile serializer and wallet against disposable data.
    internal static class Gift851
    {
        const long Gift=3000000,Prior=5000000;
        static readonly JavaScriptSerializer Json=new JavaScriptSerializer();
        static int assertions;
        static void Check(bool ok,string label)
        {
            if(!ok)throw new Exception("Gift851: "+label);
            assertions++;
        }
        static string Round(){return Guid.NewGuid().ToString("N");}
        static string FileName(string dir){return Path.Combine(dir,"home-v8.json");}
        static string WithoutGift(PetState s)
        {
            var fields=Json.Deserialize<Dictionary<string,object>>(Json.Serialize(s));
            fields.Remove("CardGift851");fields.Remove("CardGift851Processed");fields.Remove("CardGift851Seen");
            return Json.Serialize(fields);
        }
        static void Copies(string dir,long balance,bool seen)
        {
            foreach(var suffix in new[]{"",".bak"}){
                string file=FileName(dir)+suffix;
                var raw=File.ReadAllText(file);
                var s=Json.Deserialize<PetState>(raw);
                Check(raw.Contains("\"CardGift851Processed\":true")&&s.CardGift851&&s.CardGift851Seen==seen&&
                    s.CardCoins==balance,"receipt and actual wallet in "+Path.GetFileName(file));
            }
        }
        static void Fresh(string dir)
        {
            var p=new Profile(dir);var s=p.Load();
            Check(s.CardGift851Processed&&!s.CardGift851&&!p.ApplyCardGift851(s)&&s.CardCoins==0,"new install");
            DateTime now=DateTime.Today;
            for(int i=0;i<100;i++)s.Press(now);
            Check(s.CardCoins==2000&&s.Total==100&&p.Save(s),"first session typed coins");
            for(int i=0;i<3;i++){
                p=new Profile(dir);s=p.Load();
                Check(!p.ApplyCardGift851(s)&&s.CardGift851Processed&&!s.CardGift851&&
                    s.CardCoins==2000&&p.Save(s),"reinstall and restart remain ineligible");
            }
            Check(p.Save(new PetState{Total=91}),"save before startup");
            s=p.Load();
            Check(!p.ApplyCardGift851(s)&&s.CardCoins==91&&s.CardGift851Processed,"early new-state save");
            File.WriteAllText(FileName(dir),"{");File.WriteAllText(FileName(dir)+".bak","null");
            File.WriteAllText(Path.Combine(dir,"friend.txt"),"25\n0");
            s=p.Load();
            Check(s.Love==25&&!p.ApplyCardGift851(s)&&s.CardGift851Processed&&s.CardCoins==0,"no valid JSON");
            Check(p.Save(s)&&!p.ApplyCardGift851(p.Load()),"fallback state remains ineligible after save");
        }
        static void Upgrade(string dir,bool oldGift,bool oldSeen)
        {
            var fixture=new PetState{
                CardGift842Processed=true,CardGift842=oldGift,CardGift842Seen=oldSeen,
                CardNet=-911,CardFees=100,CardAdjustment=324,CardRounds=18,CardWins=7,LastCardRound=Round(),
                Total=27199,CardTypingBonus=1900,Today=40,Day=PetState.Key(DateTime.Today),
                DuelWins=5,RpsDraws=4,BonusTickets=8,Draws=13,Pity=7,Nickname="Friend",Skin="blue",
                Left=100,Top=200
            };
            fixture.Inventory["blue"]=4;fixture.Play.Reels=-500;fixture.Play.Races=111;
            fixture.Play.Stars[0]=3;fixture.Play.Scores[0]=13579;fixture.Play.RacesState="{\"race\":17}";
            fixture.Play.Recent.Add(new PlayReceipt{Id=Round(),Kind=1,Cost=100,Returned=211,When=DateTime.UtcNow.Ticks,Note="race"});
            string file=FileName(dir),old=WithoutGift(fixture);
            File.WriteAllText(file,old);
            var p=new Profile(dir);var stale=p.Load();var s=p.Load();
            long initial=27199+1900-911+(oldGift?Prior:0),tickets=s.Tickets;
            Check(!s.CardGift851Processed&&!s.CardGift851&&s.CardCoins==initial&&
                File.ReadAllText(file)==old,"inspection cannot mint or write");
            Check(!p.ApplyCardGift851(null)&&!p.ApplyCardGift851(stale)&&!new Profile(dir).ApplyCardGift851(s)&&
                !p.ApplyCardGift851(new PetState{CardGift851Processed=false}),"candidate limited to loading profile and instance");
            Check(p.Save(s),"unrelated save before claim");
            p=new Profile(dir);s=p.Load();
            string baseline=WithoutGift(s);
            Check(p.ApplyCardGift851(s)&&s.CardGift851&&s.CardGift851Processed&&!s.CardGift851Seen&&
                s.CardGift851Value==Gift&&s.CardGiftValue==Gift+(oldGift?Prior:0)&&s.CardCoins==initial+Gift,
                "exact independent upgrade award");
            Check(baseline==WithoutGift(s)&&s.CardNet==-911&&s.CardAdjustment==324&&s.CardGift842Seen==oldSeen&&
                s.CardGift842==oldGift&&s.Tickets==tickets&&s.Play.Recent.Count==1&&s.Play.Stars[0]==3,"legacy and game data preserved");
            Copies(dir,initial+Gift,false);
            Check(!p.ApplyCardGift851(s)&&s.CardCoins==initial+Gift,"repeat claim rejected");
            p=new Profile(dir);s=p.Load();
            Check(!p.ApplyCardGift851(s)&&!s.CardGift851Seen&&baseline==WithoutGift(s)&&s.CardCoins==initial+Gift,
                "unread gift survives relaunch");
            s.CardGift851Seen=true;
            Check(p.Save(s),"dismiss notification");
            s=p.Load();
            Check(s.CardGift851Seen&&!p.ApplyCardGift851(s)&&baseline==WithoutGift(s),"dismissal independent of old gift");
            s.Press(DateTime.Today);
            Check(s.Total==27200&&s.CardCoins==initial+Gift+20&&s.Tickets==tickets+1&&
                s.CardTypingBonus==1919&&s.CardNet==-911&&p.Save(s),"next key grants twenty and crosses ticket boundary");
            s=p.Load();
            Check(s.CardCoins==initial+Gift+20&&!p.ApplyCardGift851(s)&&s.CardGift851Seen,"new income durable");
        }
        static void Spend(string dir,bool prior)
        {
            var p=new Profile(dir);
            File.WriteAllText(FileName(dir),prior?
                "{\"CardGift842\":true,\"CardGift842Seen\":true,\"CardNet\":-5000000,\"Total\":0}":
                "{\"Total\":0}");
            var s=p.Load();
            Check(s.CardCoins==0&&s.CardGift842==prior&&!s.CardGift851Processed,"zero balance older profile");
            // Host.Start closes the expired 8.4.2 promotion before applying 8.5.1.
            s.CardGift842Processed=true;
            Check(p.ApplyCardGift851(s)&&s.CardCoins==Gift&&s.CardGift842==prior&&!p.ApplyCardGift842(s),
                "only new credit when historical award absent or already spent");
            s.CardGift851Seen=true;
            string id=Round();
            Check(!s.RecordCards(id,-Gift,Gift,5)&&s.CardCoins==Gift,"fee must fit");
            Check(s.RecordCards(id,-Gift+5,Gift-5,5)&&s.CardCoins==0&&s.CardNet== -Gift-(prior?Prior:0)&&
                s.CardFees==5&&s.CardRounds==1&&p.Save(s)&&p.Save(s),"spend last coin and mirror");
            Copies(dir,0,true);
            File.WriteAllText(FileName(dir),"{");
            p=new Profile(dir);s=p.Load();
            Check(!p.ApplyCardGift851(s)&&s.CardGift851Seen&&s.CardGift842==prior&&s.LastCardRound==id&&s.CardCoins==0&&
                s.CardNet== -Gift-(prior?Prior:0),"backup does not restore spent funds");
            s.Press(DateTime.Today);
            Check(!s.RecordCards(id,-10,10,5)&&s.CardCoins==20&&s.CardTypingBonus==19&&p.Save(s),"spent wallet next key");
            s=p.Load();
            Check(s.CardCoins==20&&!p.ApplyCardGift851(s)&&s.CardGift851Seen,"spent grant stays spent");
            s.CardNet=Int64.MinValue;s.Validate();
            Check(s.CardNet== -20-Gift-(prior?Prior:0)&&s.CardCoins==0,"corrupt debt clamps to both funded credits");
        }
        static void Retry(string dir,bool backup)
        {
            string file=FileName(dir),old="{\"Total\":123,\"CardGift851Seen\":true,\"CardGift842Processed\":true}";
            File.WriteAllText(file,backup?"{":old);
            File.WriteAllText(file+".bak",backup?old:"{\"Total\":17}");
            string main=File.ReadAllText(file),copy=File.ReadAllText(file+".bak");
            var p=new Profile(dir);var s=p.Load();
            string previous=Json.Serialize(s);
            Directory.CreateDirectory(file+".new");
            Check(!p.ApplyCardGift851(s)&&p.Failed&&previous==Json.Serialize(s)&&
                File.ReadAllText(file)==main&&File.ReadAllText(file+".bak")==copy,"failed commit restores state and both files");
            Directory.Delete(file+".new");
            Check(p.ApplyCardGift851(s)&&!p.Failed&&!s.CardGift851Seen&&s.CardCoins==Gift+123,"same session retry");
            Copies(dir,Gift+123,false);
            File.WriteAllText(file,"null");
            p=new Profile(dir);s=p.Load();
            Check(!p.ApplyCardGift851(s)&&s.CardCoins==Gift+123&&s.CardGift851Processed,"retry from recovery committed once");
        }
        static void Boundaries(string dir)
        {
            string file=FileName(dir);
            File.WriteAllText(file+".bak","{\"Total\":1}");
            var p=new Profile(dir);var s=p.Load();
            Check(!File.Exists(file)&&p.ApplyCardGift851(s)&&s.CardCoins==Gift+1,"missing primary with only a valid old backup");
            Copies(dir,Gift+1,false);
            File.WriteAllText(file,"{\"Total\":1,\"CardGift851\":true,\"CardGift851Processed\":false,\"CardGift851Seen\":true}");
            s=p.Load();
            Check(s.CardGift851Processed&&s.CardGift851Seen&&!p.ApplyCardGift851(s)&&s.CardCoins==Gift+1,"receipt overrides stale eligibility flag");
            File.WriteAllText(file,"{\"Total\":1,\"CardGift851Processed\":true,\"CardGift851\":false}");
            s=p.Load();
            Check(!s.CardGift851&&!p.ApplyCardGift851(s)&&s.CardCoins==1,"explicit ineligibility overrides older backup");
            long limit=PetState.MaxTotal;
            File.WriteAllText(file,WithoutGift(new PetState{Total=limit,CardTypingBonus=19*limit,CardNet=limit,CardGift842=true}));
            s=p.Load();
            Check(p.ApplyCardGift851(s)&&s.CardNet==limit&&s.CardCoins==21*limit+Gift+Prior,"credit at historical net limit");
            s.Press(DateTime.Today);
            Check(s.Total==limit&&s.CardCoins==21*limit+Gift+Prior&&!s.RecordCards(Round(),1,10)&&p.Save(s),"no overflow at cap");
            s=p.Load();
            Check(!p.ApplyCardGift851(s)&&s.CardCoins==21*limit+Gift+Prior,"cap persists");
        }
        static void Case(string root,string name,Action<string> test)
        {
            string dir=Path.Combine(root,name);Directory.CreateDirectory(dir);
            test(dir);
            foreach(string file in new[]{"home-v8.json","home-v8.json.bak","friend.txt"})
                File.Delete(Path.Combine(dir,file));
            Directory.Delete(dir);
            Console.WriteLine("PASS "+name);
        }
        internal static void Run()
        {
            assertions=0;
            Check(PetState.CardGift851Amount==Gift&&PetState.CardGift842Amount==Prior,"reward constants");
            string root=Path.GetFullPath(Path.Combine("work","v851","gifttests","profile-"+Round()));
            Directory.CreateDirectory(root);
            Case(root,"fresh",Fresh);
            Case(root,"upgrade-no-842",d=>Upgrade(d,false,false));
            Case(root,"upgrade-842-unseen",d=>Upgrade(d,true,false));
            Case(root,"upgrade-842-seen",d=>Upgrade(d,true,true));
            Case(root,"spent-no-842",d=>Spend(d,false));
            Case(root,"spent-both",d=>Spend(d,true));
            Case(root,"retry-primary",d=>Retry(d,false));
            Case(root,"retry-backup",d=>Retry(d,true));
            Case(root,"boundaries",Boundaries);
            Directory.Delete(root);
            Console.WriteLine("PASS 8.5.1 profile gift, 9 scenarios, "+assertions+" checks");
        }
#if GIFT851_STANDALONE
        [STAThread] static int Main()
        {
            try{Run();return 0;}
            catch(Exception error){Console.WriteLine(error);return 1;}
        }
#endif
    }
}
