using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Checks
    {
        public static int Assertions;
        internal static void Check(bool ok,string label){Assertions++;if(!ok)throw new Exception("FAIL "+label);}
        internal static void Pump(int milliseconds=50)
        {
            var frame=new DispatcherFrame();
            var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(milliseconds)};
            timer.Tick+=delegate{timer.Stop();frame.Continue=false;};
            timer.Start();Dispatcher.PushFrame(frame);
        }
        static void LegacyCounterFixture(string dir,bool hadSeenConsent)
        {
            Directory.CreateDirectory(dir);
            string today=PetState.Key(DateTime.Today);
            string json="{\"CountEnabled\":false,\"ConsentSeen\":"+(hadSeenConsent?"true":"false")+
                ",\"Total\":99,\"Today\":42,\"Day\":\""+today+"\",\"Days\":{\""+today+"\":42},"+
                "\"Draws\":1,\"Paused\":true,\"ShowCounter\":false,\"Hidden\":true}";
            File.WriteAllText(Path.Combine(dir,"home-v8.json"),json);
        }
        static void CounterUpgrade(string root)
        {
            foreach(bool seen in new[]{false,true}){
                string dir=Path.Combine(root,seen?"old-paused":"old-first-start");
                LegacyCounterFixture(dir,seen);
                var profile=new Profile(dir);
                var old=profile.Load();
                Check(old.Today==42&&old.Total==99&&old.Tickets==2,"legacy totals retained");
                Check(old.Hidden&&old.Paused&&!old.ShowCounter,"display preferences retained");
                DateTime midnight=DateTime.Today.AddDays(1);
                old.Press(midnight.AddTicks(-1));
                Check(old.Today==43&&old.Total==100&&old.Tickets==3&&old.UntilTicket==100&&old.TicketProgress==0,
                    "100 awards a ticket even with the counter hidden");
                old.Press(midnight);
                Check(old.Today==1&&old.Total==101&&old.Days.Count==2&&old.Tickets==3&&old.UntilTicket==99,
                    "first release at midnight retains lifetime ticket progress");
                Check(old.Days[PetState.Key(midnight.AddDays(-1))]==43,"previous daily total retained");
                Check(!old.RollDay(midnight.AddSeconds(1))&&old.Today==1,"timer cannot double reset");
                Check(old.RollDay(midnight.AddDays(1))&&old.Today==0&&old.Total==101,"midnight with no strokes");
                Check(old.Days.Keys.All(x=>x.Length==10),"calendar dates only");
                Check(profile.Save(old),"save upgraded profile");
                string clean=File.ReadAllText(Path.Combine(dir,"home-v8.json"));
                Check(!clean.Contains("CountEnabled")&&!clean.Contains("ConsentSeen"),"obsolete flags dropped");
            }
            Console.WriteLine("PASS disabled profile upgrades, day rollover, tickets and date-only aggregates");
        }
        static void TicketUpgrade(string root)
        {
            var day=DateTime.Today;
            foreach(long total in new long[]{0,1,98,99,100,101,450,999,1000,1100,1999,3200,84573}){
                string dir=Path.Combine(root,"ticket-v801-"+total);
                Directory.CreateDirectory(dir);
                string file=Path.Combine(dir,"home-v8.json");
                long oldEarned=3+total/100;
                long draws=Math.Min(oldEarned,11);
                var json="{\"Total\":"+total+",\"Draws\":"+draws+",\"Pity\":2,"+
                    "\"Recent\":[\"h1\",\"blue\"],\"Inventory\":{\"orange\":1,\"blue\":3,\"h1\":1}}";
                File.WriteAllText(file,json);
                var profile=new Profile(dir);
                var state=profile.Load();
                long original=oldEarned-draws;
                Check(state.Tickets==original&&state.Total==total&&state.Draws==draws,"retained legacy ticket balance "+total);
                Check(state.Pity==2&&state.Recent.SequenceEqual(new[]{"h1","blue"})&&state.Qty("blue")==3,
                    "pity, history and inventory survived migration");
                long need=100-total%100;
                Check(state.UntilTicket==need&&state.TicketProgress==total%100,"next absolute ticket milestone");
                Check(profile.Save(state),"write migration");
                state=profile.Load();
                Check(state.Tickets==original&&state.UntilTicket==need,"reload never reissues old credit");
                for(long i=1;i<need;i++)state.Press(day);
                Check(state.Tickets==original&&state.UntilTicket==1,"no reward before the next hundred");
                state.Press(day);
                Check(state.Tickets==original+1&&state.UntilTicket==100&&state.TicketProgress==0,
                    "one new ticket on the next hundred from "+total);
                var game=new Rewards(state,new Random(91));
                Check(game.Draw(1).Length==1&&state.Tickets==original&&state.Draws==draws+1,"new ticket spends normally");
                for(int i=0;i<1000;i++)state.Press(day);
                Check(state.Tickets==original+10,"another thousand keys earn ten tickets");
                Check(profile.Save(state),"save later balance");
                var again=profile.Load();
                Check(again.Tickets==state.Tickets&&again.Draws==state.Draws&&again.Pity==state.Pity&&
                    again.Recent.SequenceEqual(state.Recent),"reload preserves spending and draw history");
            }
            var fresh=new PetState{Total=84573,Draws=1};
            var current=new Profile(Path.Combine(root,"ticket-v830"));
            Check(fresh.Tickets==847&&current.Save(fresh)&&current.Load().Tickets==847,
                "new 8.3 profile always earns the full hundred-key rate");
            Console.WriteLine("PASS new profiles and direct 8.0.1 upgrades, history, hundred-key boundaries and reload");
        }
        static void TicketUpgrade820(string root)
        {
            // Write the old schema, never the new PetState migration marker.
            // Each row specifies lifetime keys, legacy credit, spent tickets and
            // the independently expected opening balance. Credit can include
            // partial thousands already rewarded by an earlier 8.0.1 upgrade.
            var samples=new long[,]{
                {0,0,0,3},{99,0,3,0},{100,0,3,1},{199,0,0,4},
                {999,0,0,12},{999,9,3,9},{1000,0,0,4},{1099,9,0,13},
                {1100,0,4,1},{1499,13,5,12},{1500,13,5,13},{1999,9,0,22},
                {2000,9,0,14},{2001,18,0,23},{19234,9,16,17},{183210,0,112,76},
                {999999999999L,0,0,1000000011L},{999999999999L,8999999991L,0,10000000002L}
            };
            var json=new System.Web.Script.Serialization.JavaScriptSerializer();
            var day=DateTime.Today;
            for(int i=0;i<samples.GetLength(0);i++){
                long total=samples[i,0],credit=samples[i,1],expected=samples[i,3];
                int draws=(int)samples[i,2];
                string dir=Path.Combine(root,"ticket-v820-"+i);
                Directory.CreateDirectory(dir);
                var old=new {Total=total,LegacyTicketCredit=credit,Draws=draws,Pity=7,Nickname="山竹",
                    DuelWins=5,DuelLosses=3,LanEnabled=true,RankPopups=false,Skin="ink",
                    Recent=new[]{"ink","h1"},Inventory=new Dictionary<string,int>{{"ink",4},{"h1",2}}};
                File.WriteAllText(Path.Combine(dir,"home-v8.json"),json.Serialize(old));
                var profile=new Profile(dir);
                var state=profile.Load();
                for(int pass=0;pass<2;pass++){
                    Check(state.Total==total&&state.Draws==draws&&state.Tickets==expected&&
                        state.TicketProgress==total%100&&state.UntilTicket==100-total%100,
                        "8.2 opening balance and remainder "+i+" pass "+pass);
                    Check(state.Pity==7&&state.Skin=="ink"&&state.Qty("ink")==4&&state.Qty("h1")==2&&
                        state.Recent.SequenceEqual(old.Recent)&&state.Nickname=="山竹"&&state.DuelWins==5&&
                        state.DuelLosses==3&&state.LanEnabled&&!state.RankPopups,"8.2 inventory and LAN data intact");
                    Check(profile.Save(state),"8.2 save after conversion");state=profile.Load();
                }
                if(total==PetState.MaxTotal){
                    state.Press(day);
                    Check(state.Total==total&&state.Tickets==expected,"capped counter cannot keep granting tickets");
                    continue;
                }
                // Pass a new thousand, save, restart, then pass another hundred.
                // Recalculating the historical deduction at either point loses tickets.
                int boundary=1000-(int)(total%1000);
                for(int n=1;n<=boundary+100;n++){
                    state.Press(day);
                    if(n==boundary||n==boundary+100){
                        Check(profile.Save(state),"8.3 crossing save");state=profile.Load();
                    }
                    Check(state.Total==total+n&&state.Tickets==expected+(total%100+n)/100&&
                        state.UntilTicket==100-(total+n)%100,"8.2 migration is applied once "+i);
                }
            }
            Console.WriteLine("PASS 18 old-rate profiles, partial and full previous credit, no repeat conversion, 64-bit totals");
        }
        static void BonusTicketBalance(string root)
        {
            var profile=new Profile(Path.Combine(root,"ticket-bonus"));
            var s=profile.Load();
            Check(s.BonusTickets==0 && s.Tickets==3,"no grant by default");
            s.Total=7999;s.PriorTicketGap=54;s.Draws=28;s.Pity=1;
            Check(s.Tickets==0,"spent ordinary balance");
            s.BonusTickets=1000;
            Check(profile.Save(s),"save grant");
            s=profile.Load();
            Check(s.Tickets==1000 && s.Total==7999 && s.Draws==28 && s.Pity==1,"grant is separate");
            var rewards=new Rewards(s,new Random(193));
            for(int i=0;i<99;i++)Check(rewards.Draw(10).Length==10,"bonus tens");
            Check(rewards.Draw(1).Length==1 && s.Tickets==9 && s.BonusTickets==9,"bonus single");
            Check(rewards.Draw(10).Length==0 && s.Tickets==9,"insufficient leaves balance intact");
            Check(profile.Save(s),"save partial use");
            s=profile.Load();
            Check(s.Tickets==9 && s.Total==7999 && s.Draws==28,"no second grant on restart");
            s.Press(DateTime.Today);
            Check(s.Tickets==10 && s.BonusTickets==9,"typing still earns normally");
            Check(new Rewards(s,new Random(194)).Draw(10).Length==10,"mixed payment");
            Check(s.BonusTickets==0 && s.Draws==29 && s.Tickets==0,"no ordinary debt");
            Check(profile.Save(s) && profile.Load().Tickets==0,"exhausted balance persists");
            Console.WriteLine("PASS bonus single, tens, mixed spending, persistence and key totals");
        }
        static void TicketTenAcrossMidnight(string root)
        {
            var day=DateTime.Today;
            foreach(bool upgrade in new[]{false,true}){
                string dir=Path.Combine(root,upgrade?"ten-v820":"ten-v830");
                Directory.CreateDirectory(dir);
                var profile=new Profile(dir);
                if(upgrade)File.WriteAllText(Path.Combine(dir,"home-v8.json"),
                    "{\"Total\":6999,\"LegacyTicketCredit\":0,\"Draws\":9,\"Pity\":9}");
                var state=profile.Load();
                if(!upgrade)for(int i=0;i<699;i++)state.Press(day);
                int spent=state.Draws,pity=state.Pity;
                long start=state.Total;
                var game=new Rewards(state,new Random(830));
                Check(state.Tickets==9&&state.UntilTicket==1&&game.Draw(10).Length==0&&state.Draws==spent&&
                    state.Pity==pity&&state.Recent.Count==0,"nine tickets cannot partially pay for ten draws");
                Check(profile.Save(state),"save one key short of ten tickets");state=profile.Load();
                state.Press(day.AddDays(1));
                Check(state.Today==1&&state.Total==start+1&&state.Tickets==10&&state.TicketProgress==0&&
                    state.UntilTicket==100,"one key across midnight completes a ten-draw balance");
                game=new Rewards(state,new Random(830));
                var prizes=game.Draw(10);
                Check(prizes.Length==10&&(!upgrade||prizes[0].Rank>=2)&&state.Draws==spent+10&&state.Tickets==0&&
                    state.Recent.SequenceEqual(prizes.Reverse().Select(p=>p.Id)),"ten draws spend exactly ten and preserve pity");
                Check(profile.Save(state),"persist ten draws");
                var read=profile.Load();
                Check(read.Tickets==0&&read.Total==start+1&&read.Draws==spent+10&&read.Pity==state.Pity&&
                    read.Recent.SequenceEqual(state.Recent)&&state.Inventory.All(p=>read.Qty(p.Key)==p.Value)&&
                    new Rewards(read,new Random(830)).Draw(1).Length==0,"reload never refunds the ten draws");
                for(int i=0;i<99;i++)read.Press(day.AddDays(1));
                Check(read.Tickets==0&&read.UntilTicket==1,"still empty at 99 keys after a ten-draw");
                read.Press(day.AddDays(1));
                Check(read.Tickets==1&&profile.Save(read)&&profile.Load().Tickets==1,"next hundred after spending survives restart");
            }
            Console.WriteLine("PASS nine-to-ten ticket boundary, midnight, ten-draw and restart on fresh and migrated profiles");
        }
        static void ExpandedCatalog(string root)
        {
            string[] oldIds="orange blue cow rag calico siam black snow silver gold forest cream leopard cocoa elf smoke red".Split(' ');
            string[] newIds="apricot tux curl selkirk matcha taro berry pudding qinghua maple ink sun somali chart khao orient burm toyger birman laperm panda ginkgo fern crane lagoon reef whale nacre melon yuzu mintchip pitaya ruby frost volta circuit".Split(' ');
            string[] previousIds="lihua havana van snowshoe devon mau exotic bobtail chinchilla sakura aurora koi galaxy".Split(' ');
            int[] oldTiers={0,0,0,0,0,1,1,1,1,2,2,2,3,3,3,4,4};
            int[] counts={15,14,15,13,9};
            int[] totals={67,136,130,124,150,36},oldTotals={67,46,40,34,60,36};
            string[] prefixes={"","h","n","e","p","g"};
            Check(Catalog.Pool.Length==606&&Catalog.All.Count==643&&Catalog.Gifts.Length==36,
                "66 draw cats, 1 gifted cat, 540 accessories, 36 gifts outside the lottery");
            Check(Catalog.All.Select(i=>i.Id).Distinct().Count()==Catalog.All.Count&&
                Catalog.All.All(i=>Catalog.Find(i.Id)==i),"all catalog IDs are unique and resolvable");
            Check(Catalog.Pool.SequenceEqual(Catalog.All.Where(i=>i.Group<5&&!i.IsFreeSkin))&&
                Catalog.Gifts.SequenceEqual(Catalog.All.Where(i=>i.Group==5)),"only cats and accessories enter the lottery");
            var oldInventory=new Dictionary<string,int>();
            for(int group=0;group<totals.Length;group++){
                var items=Catalog.All.Where(i=>i.Group==group).ToArray();
                Check(items.Length==totals[group]&&items.Select(i=>i.Number).SequenceEqual(Enumerable.Range(0,totals[group])),
                    "stable numbering in group "+group);
                Check(items.All(i=>i.IsNew==(i.Number>=oldTotals[group])&&i.IsNewCat==(group==0&&i.Number>=30&&i.Number!=42)),
                    "correct release badges in group "+group);
                Check(items.All(i=>!string.IsNullOrWhiteSpace(i.Name))&&items.Select(i=>i.Name).Distinct().Count()==items.Length,
                    "unique display names in group "+group);
                if(group==0)continue;
                Check(items.All(i=>i.Id==prefixes[group]+i.Number),"unchanged ID scheme in group "+group);
                if(group<5)foreach(var it in items.Take(oldTotals[group]))oldInventory.Add(it.Id,1);
            }
            Check(oldInventory.Count==180&&Catalog.Pool.Count(i=>i.IsNew&&i.Group>0)==360,
                "preserved 180 old accessories plus 360 new ones");
            Check(Catalog.AddedCats.Select(c=>c.Id).SequenceEqual(newIds),"36 non-starter additions in release order");
            Check(Catalog.Cats.Where(c=>c.IsNewCat).SequenceEqual(Catalog.AddedCats),"new cat flags match the release");
            Check(Catalog.Pool.Where(i=>i.Group==0).SequenceEqual(Catalog.DrawCats)&&Catalog.DrawCats.Length==66,"all 66 skins stay in the lottery");
            Check(Catalog.Cats.Select(i=>i.Id).Distinct().Count()==67,"distinct skin IDs");
            for(int r=0;r<counts.Length;r++)
                Check(Catalog.DrawCats.Count(i=>i.Rank==r)==counts[r],"skin count in tier "+r);
            for(int i=0;i<oldIds.Length;i++){
                oldInventory.Add(oldIds[i],i+1);
                var cat=Catalog.Find(oldIds[i]);
                Check(cat!=null&&cat.Number==i&&cat.Rank==oldTiers[i]&&!cat.IsNewCat,"unchanged old cat "+oldIds[i]);
            }
            var starter=new PetState();
            Check(starter.Qty("lihua")==1&&starter.Qty("orange")==1&&starter.Qty("blue")==1&&starter.Inventory.Count==4&&starter.Qty("round")==1&&starter.NewItems.Count(id=>id=="round")==1,
                "four starter cats, including Li Hua and round");
            Check(starter.NewItems.Count(x=>x=="lihua")==1&&starter.Draws==0&&starter.Recent.Count==0&&starter.Tickets==3,
                "starter cat is a free gift, not a draw");

            // Write the old schema directly. Constructing a current PetState would already grant Li Hua.
            string dir=Path.Combine(root,"catalog-v802");
            Directory.CreateDirectory(dir);
            var recent=new[]{"elf","cow","blue","gold","h1"};
            var legacy=new {
                Total=19234,Draws=16,Pity=6,LegacyTicketCredit=9,Skin="elf",Hat="h27",Effect="e21",Inventory=oldInventory,
                Recent=recent,NewItems=new[]{"cow","h1"},Looks=new[]{new Outfit{Skin="leopard",Neck="n21",Prop="p35"}}
            };
            var serializer=new System.Web.Script.Serialization.JavaScriptSerializer();
            File.WriteAllText(Path.Combine(dir,"home-v8.json"),serializer.Serialize(legacy));
            var profile=new Profile(dir);
            var state=profile.Load();
            Check(oldInventory.All(pair=>state.Qty(pair.Key)==pair.Value),"upgrade preserves every old stack");
            Check(state.Qty("lihua")==1&&state.NewItems.Count(id=>id=="lihua")==1&&
                state.NewItems.Contains("cow")&&state.NewItems.Contains("h1"),"one free cat and existing unread markers");
            Check(Catalog.Pool.Where(it=>it.IsNew||it.IsNewCat).Count(state.Owns)==0&&state.Inventory.Count==oldInventory.Count+2&&state.Qty("round")==1,
                "remaining skins and all 360 themed accessories require a reward");
            Check(state.Skin=="elf"&&state.Hat=="h27"&&state.Effect=="e21"&&state.Looks.Count==1&&
                state.Looks[0].Skin=="leopard"&&state.Looks[0].Neck=="n21"&&state.Looks[0].Prop=="p35",
                "outfit and preset retain the previous last item in every accessory group");
            Check(state.Total==19234&&state.Draws==16&&state.Tickets==17&&state.Pity==6&&state.Recent.SequenceEqual(recent),
                "19234 with nine old credits retains fifteen tickets and converts two more");
            state.NewItems.Remove("lihua");state.NewItems.Remove("round");
            Check(profile.Save(state),"save dismissed Li Hua badge");
            state=profile.Load();
            Check(state.Qty("round")==1&&!state.NewItems.Contains("round")&&state.Qty("lihua")==1&&!state.NewItems.Contains("lihua"),"no second starter or repeated badge after reload");
            state.Give(Catalog.Find("lihua"));state.Give(Catalog.Find("lihua"));
            Check(profile.Save(state),"save duplicate copies of Li Hua");
            state=profile.Load();
            Check(state.Qty("lihua")==3&&!state.NewItems.Contains("lihua"),"upgrade never resets copies or read state");
            Console.WriteLine("PASS preserved 17 legacy skins and Li Hua migration without issuing set pieces");
            int[] previousTiers={0,0,1,1,2,2,2,3,3,3,4,4,4};
            for(int i=0;i<previousIds.Length;i++){
                var cat=Catalog.Find(previousIds[i]);
                Check(cat.Number==17+i&&cat.Rank==previousTiers[i]&&!cat.IsNewCat,"8.0.5 stable ID and rank "+cat.Id);
                oldInventory[cat.Id]=4;
            }
            Check(Catalog.AddedCats.Select(c=>c.Rank).SequenceEqual(new[]{0,0,1,1,2,2,3,2,3,3,4,4,0,0,2,1,0,2,1,1,1,0,2,3,1,2,3,4,0,0,1,2,2,3,3,4}),"new cat tiers");
            string previous=Path.Combine(root,"catalog-v803");
            Directory.CreateDirectory(previous);
            var last=new Outfit{Skin="galaxy",Hat="h45",Neck="n39",Effect="e33",Prop="p59"};
            var found=new[]{"lihua","h45","n39","e33","p59"};
            var original=new {
                Total=183210,Draws=112,Pity=7,LegacyTicketCredit=0,Skin=last.Skin,Hat=last.Hat,Neck=last.Neck,
                Effect=last.Effect,Prop=last.Prop,Inventory=oldInventory,Recent=found,NewItems=found,Looks=new[]{last}
            };
            File.WriteAllText(Path.Combine(previous,"home-v8.json"),serializer.Serialize(original));
            var prior=new Profile(previous);var stable=prior.Load();
            Check(oldInventory.Count==210&&stable.Inventory.Count==211&&stable.Qty("round")==1&&oldInventory.All(p=>stable.Qty(p.Key)==p.Value),
                "8.0.3 preserves all 180 original accessories and all 30 skin stacks");
            Check(stable.Tickets==76&&stable.Pity==7&&stable.Recent.SequenceEqual(found)&&stable.NewItems.SequenceEqual(found.Concat(new[]{"round"})),
                "183210 preserves 74 tickets plus two for the remainder, pity, history and badges");
            Check(Enumerable.Range(0,5).All(g=>stable.Get(g)==last.Get(g)&&stable.Looks[0].Get(g)==last.Get(g)),
                "8.0.3 keeps equipment and saved looks");
            string latest=Path.Combine(root,"catalog-v805");
            Directory.CreateDirectory(latest);
            foreach(var decoration in Catalog.Pool.Where(i=>i.IsNew&&i.Theme<30))oldInventory[decoration.Id]=1;
            last.Hat="h75";last.Neck="n69";last.Effect="e63";last.Prop="p89";
            var saved=new {
                Total=183210,Draws=112,Pity=7,LegacyTicketCredit=0,Skin=last.Skin,Hat=last.Hat,Neck=last.Neck,
                Effect=last.Effect,Prop=last.Prop,Inventory=oldInventory,Recent=found,NewItems=found,Looks=new[]{last}
            };
            File.WriteAllText(Path.Combine(latest,"home-v8.json"),serializer.Serialize(saved));
            var latestProfile=new Profile(latest);
            var upgraded=latestProfile.Load();
            for(int turn=0;turn<2;turn++){
                Check(oldInventory.Count==330&&upgraded.Inventory.Count==331&&upgraded.Qty("round")==1&&oldInventory.All(p=>upgraded.Qty(p.Key)==p.Value),
                    "8.0.5 stack quantities unchanged including all four decoration types");
                Check(!Catalog.AddedCats.Any(upgraded.Owns)&&upgraded.Total==183210&&upgraded.Tickets==76&&upgraded.Pity==7&&
                    upgraded.Recent.SequenceEqual(found)&&upgraded.NewItems.SequenceEqual(found.Concat(new[]{"round"})),"8.0.5 progress and unread markers");
                Check(Enumerable.Range(0,5).All(g=>upgraded.Get(g)==last.Get(g)&&upgraded.Looks[0].Get(g)==last.Get(g)),
                    "8.0.5 equipment and saved looks");
                Check(latestProfile.Save(upgraded),"save migrated 8.0.5");upgraded=latestProfile.Load();
            }
            foreach(var it in Catalog.AddedCats){upgraded.Give(it);upgraded.Give(it);}
            Check(latestProfile.Save(upgraded)&&Catalog.AddedCats.All(it=>latestProfile.Load().Qty(it.Id)==2),"new stack round trip");
            Console.WriteLine("PASS 8.0.5 migration, 330 original stacks, saved outfit, 36 new double stacks");
            Check(Catalog.Themes.Length==90&&Catalog.Themes.Distinct().Count()==90&&Catalog.Sets.Length==90,
                "90 distinct set names");
            Check(Catalog.Sets.SelectMany(p=>p).Distinct().Count()==360,"360 exclusive slots");
            int[] perTier={29,26,18,10,7};
            for(int r=0;r<5;r++)Check(Catalog.Sets.Count(p=>p[0].Rank==r)==perTier[r],"sets per tier "+r);
            for(int t=0;t<Catalog.Sets.Length;t++){
                var parts=Catalog.Sets[t];var wearer=new PetState();
                Check(parts.Length==4&&parts.All(p=>p.Rank==parts[0].Rank&&p.IsNew&&p.Theme==t)&&
                    parts.Select(p=>p.Group).SequenceEqual(new[]{1,2,3,4}),"all slots and common rank "+t);
                for(int missing=0;missing<4;missing++){
                    Check(!Desk.EquipSet(wearer,t)&&wearer.Hat==""&&wearer.Neck==""&&wearer.Effect==""&&wearer.Prop=="",
                        "partial set cannot be equipped "+t+" count "+missing);
                    wearer.Give(parts[missing]);
                }
                Check(Desk.EquipSet(wearer,t)&&parts.All(p=>wearer.Get(p.Group)==p.Id&&wearer.Qty(p.Id)==1)&&
                    wearer.Skin=="orange"&&wearer.Tickets==3&&wearer.NewItems.SequenceEqual(new[]{"lihua","round"}),"whole set no cost "+t);
            }
            Check(!Desk.EquipSet(stable,90)&&!Desk.EquipSet(stable,-1),"out of range set ignored");
            Console.WriteLine("PASS 8.0.3 saves with 210 original items, 90 themed sets, 360 individually collectible pieces");
        }
        static void CatMaterials()
        {
            foreach(var cat in Catalog.Cats){
                var state=new PetState{Skin=cat.Id,Total=12345,Pity=3,Draws=2};
                var rewards=new Rewards(state,new Random(803+cat.Number));
                state.Inventory[cat.Id]=4;
                var material=new[]{cat,cat,cat};
                var picked=rewards.Fill(cat.Rank,new[]{cat});
                if(cat.IsFreeSkin){
                    Check(rewards.Available(cat.Rank)==0&&picked.Count==0&&rewards.Fuse(material)==null&&
                        state.Qty(cat.Id)==4&&!Catalog.Pool.Contains(cat)&&!Catalog.DrawCats.Contains(cat),
                        "free round cat never enters the draw pool or furnace");
                    continue;
                }
                if(cat.Rank==4){
                    Check(rewards.Available(4)==0&&picked.Count==0&&rewards.Fuse(material)==null&&state.Qty(cat.Id)==4,
                        "legendary skin cannot be consumed "+cat.Id);
                    continue;
                }
                Check(rewards.Available(cat.Rank)==3&&picked.SequenceEqual(material),"fill all spare copies "+cat.Id);
                var result=rewards.Fuse(picked);
                Check(result!=null&&result.Rank==cat.Rank+1&&state.Qty(result.Id)==1&&state.Recent.Single()==result.Id,
                    "grants next tier for "+cat.Id);
                Check(state.Qty(cat.Id)==1&&state.Skin==cat.Id&&state.Tickets==124&&state.Pity==3&&state.Draws==2,
                    "equipped final copy and draw accounting protected "+cat.Id);
                Check(rewards.Fuse(material)==null&&rewards.Available(cat.Rank)==0&&rewards.Fill(cat.Rank,material).Count==0,
                    "cannot consume last copy via fill or direct fusion "+cat.Id);
            }
            Console.WriteLine("PASS all 57 eligible skins as materials, including new cats; all 9 legendary skins protected");
        }
        static void Functional()
        {
            string root=Path.GetFullPath("work/tests-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);File.WriteAllText(Path.Combine(root,"friend.txt"),"62\n11\n");
            CounterUpgrade(root);
            TicketUpgrade(root);
            TicketUpgrade820(root);
            BonusTicketBalance(root);
            TicketTenAcrossMidnight(root);
            ExpandedCatalog(root);
            CatMaterials();
            var profile=new Profile(root);
            var s=profile.Load();var day=DateTime.Today;
            Check(s.Love==62&&s.GiftCount()==3&&s.Gifts==11,"v7 saved progress");
            var expectedGifts=Catalog.Gifts.Where(g=>!s.Owns(g)).Select(g=>g.Id).ToArray();
            Check(s.Tickets==3&&s.Inventory.Count==4&&s.Qty("round")==1&&s.Qty("lihua")==1,"v7 import receives three free tickets and four cats");
            var game=new Rewards(s,new Random(2026));
            Check(game.Draw(10).Length==0&&s.Draws==0,"reject overspend");
            for(int i=0;i<99;i++)s.Press(day);
            Check(s.Tickets==3&&s.TicketProgress==99&&s.UntilTicket==1,"first 99 keys");
            s.Press(day);
            Check(s.Today==100&&s.Total==100&&s.Tickets==4&&s.UntilTicket==100,"first ticket at 100 keystrokes");
            for(int i=100;i<999;i++)s.Press(day);
            Check(s.Tickets==12&&s.UntilTicket==1,"one keystroke left");
            var milestone=s.Press(day.AddDays(1));
            Check(s.Today==1&&s.Total==1000&&s.Tickets==13&&s.UntilTicket==100&&milestone==Catalog.At[1000],
                "ticket and gift together across midnight");
            s.RollDay(day);Check(s.Today==999,"daily resume across date changes");
            for(int i=0;i<850000;i++)s.Press(day);
            var newGifts=s.NewItems.Where(id=>Catalog.Find(id).Group==5).ToArray();
            Check(s.GiftCount()==Catalog.Gifts.Length&&newGifts.SequenceEqual(expectedGifts),"unlocked only missing gifts, once each");
            long before=s.Tickets;
            Check(before==8513&&s.Total==851000,"exact ticket count after many milestones");
            var all=new HashSet<string>();
            for(int k=0;k<80;k++){
                int unluck=s.Pity;
                var batch=game.Draw(10);
                Check(batch.Length==10,"ten draw");
                foreach(var it in batch){
                    if(it.Group!=0)Check(all.Add(it.Id),"no repeated accessory");
                    unluck=it.Rank>=2?0:unluck+1;Check(unluck<10,"tenth guarantee");
                }
                Check(unluck==s.Pity,"tracked guarantee");
            }
            var decorations=Catalog.Pool.Where(i=>i.Group>0).ToArray();
            Console.WriteLine("PASS 800 draws, unlocked decorations "+all.Count+"/"+decorations.Length);
            Check(s.Tickets==before-800&&s.Total==851000,"ticket spend only");
            Check(profile.Save(s),"save1");
            var read=profile.Load();
            Check(read.Total==s.Total && read.Tickets==s.Tickets && read.Pity==s.Pity && read.Inventory.Count==s.Inventory.Count,"restored counts");
            read.Skin="blue";read.Hat="h1";read.Looks.Add(read.Copy());
            Check(profile.Save(read),"save2");
            Check(profile.Load().Looks.Count==1,"outfit save");
            File.WriteAllText(Path.Combine(root,"home-v8.json"),"broken");
            Check(profile.Load().Total==s.Total,"backup recovery");
            Check(File.ReadAllText(Path.Combine(root,"friend.txt"))=="62\n11\n","legacy unchanged");
            int[] rates=new int[5];s.Total=100000000;
            game=new Rewards(s,new Random(12));
            var rolledCats=new HashSet<string>();
            for(int j=0;j<30000;j++){
                s.Pity=0;
                var result=game.Draw(1)[0];
                rates[result.Rank]++;
                if(result.Group==0)rolledCats.Add(result.Id);
                else Check(all.Add(result.Id),"no repeated accessory during extended sampling");
            }
            Check(rolledCats.SetEquals(Catalog.DrawCats.Select(c=>c.Id))&&s.Qty("round")==1,"actual random rolls include all 66, including the starters");
            Check(all.SetEquals(decorations.Select(i=>i.Id))&&decorations.All(i=>s.Qty(i.Id)==1),
                "actual rolls award every accessory once, including all new styles");
            Check(decorations.All(i=>s.NewItems.Count(id=>id==i.Id)==1),"each newly collected accessory has exactly one unread badge");
            Console.WriteLine("PASS "+all.Count+"/"+decorations.Length+" accessories drawn without repeats");
            Console.WriteLine("PASS 66/66 cat skins drawn with seed 12, including all 24 additions");
            for(int k=0;k<5;k++)Check(Math.Abs(rates[k]/300.0-gameDefault[k])<1.4,"probability "+k);
            Console.WriteLine("PASS 30,000 base-tier rolls "+string.Join("/",rates)+" (guarantee reset for sample)");
            foreach(var it in Catalog.Pool)Check(s.Owns(it),"reachable "+it.Id);
            s.Hat="h75";s.Neck="n69";s.Effect="e63";s.Prop="p89";s.Looks.Add(s.Copy());
            Check(profile.Save(s),"save 8.0.4 outfit");
            var restored=profile.Load();
            for(int group=1;group<=4;group++)
                Check(restored.Get(group)==s.Get(group)&&restored.Looks.Last().Get(group)==s.Get(group),
                    "equipped item and preset keep newest style in group "+group);
            s=new PetState();game=new Rewards(s,new Random(12));
            Check(game.Fill(0,new Item[0]).Count==0,"last copies safe");
            var blue=Catalog.Find("blue");var orange=Catalog.Find("orange");var high=Catalog.Cats.First(x=>x.Rank==4);
            Check(game.Fuse(new[]{blue,blue,orange})==null,"insufficient rejected");
            s.Inventory["blue"]=3;s.Inventory["orange"]=2;
            var fill=game.Fill(0,new[]{orange});
            Check(fill.Count==3&&fill[0]==orange,"fill preserves manual choice");
            Check(game.Fuse(fill).Rank==1&&s.Qty("blue")==1&&s.Qty("orange")==1,"3 to 1 preserve minimum");
            Check(game.Fuse(fill)==null,"cannot double spend");
            s.Inventory[high.Id]=5;
            Check(game.Fuse(new[]{high,high,high})==null&&game.Available(4)==0,"max level blocked");
            for(int rank=0;rank<4;rank++){
                var cat=Catalog.Cats.First(c=>c.Rank==rank);
                s.Inventory[cat.Id]=301;
                var outcomes=new HashSet<string>();
                for(int i=0;i<100;i++){
                    var upgrade=game.Fuse(new[]{cat,cat,cat});Check(upgrade.Rank==rank+1,"tier up");outcomes.Add(upgrade.Id);
                }
                Check(outcomes.SetEquals(Catalog.Cats.Where(c=>c.Rank==rank+1).Select(c=>c.Id)),"all next-tier skins reachable");
                Check(s.Qty(cat.Id)==1,"retained final copy");
            }
            Console.WriteLine("PASS 400 fusions incl. mixed, last copy, auto-fill, empty and max-rank blocks");
            Console.WriteLine("PASS legacy, reload, malformed recovery, tickets, calendar, gifts; assertions "+Assertions);
        }
        static readonly int[] gameDefault={50,25,15,8,2};

        [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]static extern uint SendInput(uint count,IntPtr input,int size);
        // Only a non-text function key, while a blank, dedicated test window owns focus.
        static void PulseKey(IntPtr owner,bool up)
        {
            if(owner==IntPtr.Zero||GetForegroundWindow()!=owner)throw new Exception("Test input window not foreground. No test key sent.");
            int size=IntPtr.Size==8?40:28;
            var p=Marshal.AllocHGlobal(size);
            try{
                for(int i=0;i<size;i+=4)Marshal.WriteInt32(p,i,0);
                Marshal.WriteInt32(p,1);int off=IntPtr.Size==8?8:4;
                Marshal.WriteInt16(p,off,0x87); // F24
                Marshal.WriteInt32(p,off+4,up?2:0);
                Check(SendInput(1,p,size)==1,"F24 input sent to test window");
            }finally{Marshal.FreeHGlobal(p);}
        }
        static void NativeInput()
        {
            var folder=Path.GetFullPath("work/native-"+Guid.NewGuid().ToString("N"));
            LegacyCounterFixture(folder,true);
            UpdateClient.DataDirectory=Path.Combine(folder,"Updates");
            var h=new Host(folder);
            var test=new Window{Width=230,Height=88,Title="老吴的猫 · 键盘计数测试",ShowInTaskbar=false,WindowStartupLocation=WindowStartupLocation.CenterScreen,Content=new TextBlock{Text="F24 计数验证",Margin=new Thickness(20)}};
            try{
                h.Start(true);Pump(180);
                Check(!h.Panel.IsVisible&&!h.Pet.IsVisible&&h.Counter.Active,"startup registers on old disabled profile");
                test.Show();test.Activate();test.Focus();Pump(180);
                IntPtr hwnd=new WindowInteropHelper(test).Handle;
                long start=h.S.Total;
                PulseKey(hwnd,false);PulseKey(hwnd,false);PulseKey(hwnd,false);PulseKey(hwnd,true);
                Pump(100);Check(h.S.Total==start+1&&h.S.Tickets==3&&h.Data.Load().Tickets==3,
                    "key repeat counts once and the hundredth key persists the ticket while hidden");
                for(int i=0;i<6;i++){PulseKey(hwnd,false);PulseKey(hwnd,true);}
                Pump(120);Check(h.S.Total==start+7,"hidden counts six taps");
                h.Cleanup();
                Check(!h.Counter.Active,"exit releases the counter");
                h.OnKey();Check(h.S.Total==start+7,"no callbacks after exit");
                Console.WriteLine("PASS automatic startup, hold, 6 taps with both windows hidden, stop on exit");
            }finally{test.Close();h.Cleanup();}
        }
    }
}
