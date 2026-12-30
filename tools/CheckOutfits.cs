// Release QA. Run only with a locally built installer whose SHA-256 is known.
// The embedded app is inspected in-process. No entry point is invoked.
using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Security.Cryptography;

static class CheckOutfits
{
    static Type visual;
    static MethodInfo pose,prop;
    static int runs,displayed,concealed,checkedCollars;
    static double minContact=1;
    static string weakest="";
    static byte[] Paint(FrameworkElement cat,string skin,int edge,bool flip,string hat,string neck,int frame,string effect="",string toy="")
    {
        prop.Invoke(cat,new object[]{toy});
        pose.Invoke(cat,new object[]{skin,frame,flip,hat,neck,effect});
        cat.Measure(new Size(edge,edge));cat.Arrange(new Rect(0,0,edge,edge));cat.UpdateLayout();
        var rt=new RenderTargetBitmap(edge,edge,96,96,PixelFormats.Pbgra32);
        rt.Render(cat);
        var data=new byte[edge*edge*4];rt.CopyPixels(data,4*edge,0);
        rt.Clear();runs++;
        return data;
    }
    static double CheckClover(FrameworkElement cat,string skin,int edge,bool flip)
    {
        byte[] plain=Paint(cat,skin,edge,flip,"","",5);
        byte[] worn=Paint(cat,skin,edge,flip,"","n8",5);
        double xSum=0,ySum=0,head=0;int rows=0,greens=0;
        for(int y=0;y<edge;y++){
            int left=edge,right=-1;
            for(int x=0;x<edge;x++){
                int k=(y*edge+x)*4;
                if(plain[k+3]>160){left=Math.Min(x,left);right=Math.Max(x,right);}
                if(worn[k+3]<160||worn[k+1]<worn[k+2]+25||worn[k+1]<worn[k]+25)continue;
                if(Math.Abs(worn[k+1]-plain[k+1])+Math.Abs(worn[k+2]-plain[k+2])<40)continue;
                xSum+=x;ySum+=y;greens++;
            }
            if(y>=edge*.275&&y<edge*.34&&right>left){head+=(left+right)*.5;rows++;}
        }
        if(rows<3||greens<8||ySum/greens<edge*.39||ySum/greens>edge*.72)
            throw new Exception("Missing clover or head "+skin+" "+edge);
        double delta=Math.Abs(xSum/greens-head/rows);
        if(delta>edge*.022+1)throw new Exception("Misplaced clover "+skin+" "+edge+" delta "+delta);
        return delta;
    }
    static void CheckPair(FrameworkElement cat,string skin,int f,string hat,string neck)
    {
        // Compare both orientations using the actual WPF output, including
        // the active accessories. Allow a small rasterisation difference.
        const int edge=128;
        byte[] a=Paint(cat,skin,edge,false,hat,neck,f),b=Paint(cat,skin,edge,true,hat,neck,f);
        long weight=0,error=0;
        for(int y=0;y<edge;y++)for(int x=0;x<edge;x++){
            int k=4*(edge*y+x),m=4*(edge*y+edge-1-x);
            for(int c=0;c<4;c++){
                weight+=a[k+c];
                error+=Math.Abs(a[k+c]-b[m+c]);
            }
        }
        if(weight<100000||error>weight*.05)throw new Exception("Visibility/mirroring "+skin+" "+f+" "+error+"/"+weight);
    }
    // Compare a dressed pose to the exact same pose without accessories.
    // Count paint over the cat silhouette, independently of the placement data.
    static void CheckCatalog(FrameworkElement cat,string skin,string[] accessories)
    {
        const int edge=128;
        foreach(int f in new[]{0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,104,135}){
            var plain=Paint(cat,skin,edge,false,"","",f);
            foreach(string item in accessories){
                char kind=item[0];
                if((kind=='e'||kind=='p')&&f!=5)continue;
                var dress=Paint(cat,skin,edge,false,kind=='h'?item:"",kind=='n'?item:"",f,
                    kind=='e'?item:"",kind=='p'?item:"");
                int visible=0,touching=0;
                for(int k=0;k<plain.Length;k+=4){
                    int change=Math.Abs(plain[k]-dress[k])+Math.Abs(plain[k+1]-dress[k+1])+
                        Math.Abs(plain[k+2]-dress[k+2])+Math.Abs(plain[k+3]-dress[k+3]);
                    if(change<45)continue;
                    visible++;
                    if(plain[k+3]>150)touching++;
                }
                bool hidden=kind=='n'&&(f>=16&&f<=18||f>=22&&f<=25||f>=100);
                if(hidden){
                    if(visible>0)throw new Exception("Collar obstructs face "+skin+" frame "+f+" "+item);
                    concealed++;continue;
                }
                if(visible<8)throw new Exception("Not visible "+skin+" frame "+f+" "+item);
                displayed++;
                if(kind=='n'){
                    checkedCollars++;
                    double ratio=touching/(double)visible;
                    if(ratio<minContact){minContact=ratio;weakest=skin+" frame "+f+" "+item;}
                    if(touching==0)throw new Exception("Detached collar "+skin+" frame "+f+" "+item);
                }
            }
        }
        Console.WriteLine("PASS "+skin+" all "+accessories.Length+" decorations, 30 poses with hats and collars");
    }
    static object Field(object o,string key){return o.GetType().GetField(key).GetValue(o);}
    static string ItemId(object o){return (string)Field(o,"Id");}
    static Dictionary<string,object> Index(Assembly app){
        return ((System.Collections.IEnumerable)app.GetType("LaoWuCat.Catalog",true)
            .GetField("All").GetValue(null)).Cast<object>().ToDictionary(ItemId);
    }
    static Assembly OpenPackage(string path,string expected)
    {
        using(var input=File.OpenRead(path))using(var alg=SHA256.Create())
            if(!String.Equals(BitConverter.ToString(alg.ComputeHash(input)).Replace("-",""),expected,StringComparison.OrdinalIgnoreCase))
                throw new Exception("Only a matching local installer is accepted");
        var setup=Assembly.LoadFile(path);
        using(var source=setup.GetManifestResourceStream("App.exe"))
        using(var image=new MemoryStream()){source.CopyTo(image);return Assembly.Load(image.ToArray());}
    }
    static object ProfileFor(Assembly app,string folder)
    {
        return Activator.CreateInstance(app.GetType("LaoWuCat.Profile",true),new object[]{folder});
    }
    static object ReadState(Assembly app,string folder)
    {
        var profile=ProfileFor(app,folder);
        return profile.GetType().GetMethod("Load").Invoke(profile,null);
    }
    static void WriteState(Assembly app,string folder,object state)
    {
        var profile=ProfileFor(app,folder);
        if(!(bool)profile.GetType().GetMethod("Save").Invoke(profile,new[]{state}))throw new Exception("Profile save failed");
    }
    static long Amount(object state,string name)
    {
        return (long)state.GetType().GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)
            .GetValue(state,null);
    }
    static int TicketRate(Assembly app)
    {
        // 8.3.0 existed with two rates. Only its later model persists the gap.
        var model=app.GetType("LaoWuCat.PetState",true);
        var version=app.GetName().Version;
        bool modern=version>=new Version(8,3,1)||
            (version.ToString(3)=="8.3.0"&&model.GetProperty("PriorTicketGap")!=null);
        int rate=modern?100:1000;
        if((int)model.GetField("TicketCost").GetRawConstantValue()!=rate)
            throw new Exception("Unexpected ticket rate in "+version);
        return rate;
    }
    static void CheckBalance(object state,int rate,long expected,long progress,string phase)
    {
        long actual=Amount(state,"Tickets"),earned=Amount(state,"TicketProgress");
        if((int)state.GetType().GetField("TicketCost").GetRawConstantValue()!=rate||
            actual!=expected||earned!=progress||Amount(state,"UntilTicket")!=rate-progress)
            throw new Exception(phase+" got "+actual+" tickets, progress "+earned+"; expected "+expected+" and "+progress+"/"+rate);
        Console.WriteLine("PASS "+phase+" "+expected+" tickets, "+progress+"/"+rate+" keys");
    }
    static void CheckEarlierCredit(Assembly previous,Assembly app,string root)
    {
        int priorRate=TicketRate(previous);
        string target=app.GetName().Version.ToString(3);
        foreach(string route in new[]{"fresh","direct","already-paid","mixed"}){
            string folder=Path.Combine(root,route);
            Directory.CreateDirectory(folder);
            bool via=route=="already-paid"||route=="mixed",mixed=route=="mixed";
            // A pre-8.0.2 save had no credit. If the previous package already
            // runs the new rule, give it an earlier 1000-key record to convert.
            if(route!="fresh"){
                string data=via&&priorRate==100?
                    "{\"Total\":"+(mixed?6299:4219)+",\"Draws\":1,\"LegacyTicketCredit\":38}":
                    "{\"Total\":4219,\"Draws\":1}";
                File.WriteAllText(Path.Combine(folder,"home-v8.json"),data);
            }
            if(via){
                var old=ReadState(previous,folder);
                if(Amount(old,"LegacyTicketCredit")!=38)throw new Exception("Missing original 100-key credit");
                if(priorRate==1000){
                    CheckBalance(old,1000,44,219,"8.0.1 credit in "+previous.GetName().Version);
                    if(mixed)old.GetType().GetField("Total").SetValue(old,6299L);
                }
                WriteState(previous,folder,old);
                CheckBalance(ReadState(previous,folder),priorRate,mixed?(priorRate==100?48:46):44,
                    (mixed?6299:4219)%priorRate,"previous "+route);
            }
            var state=ReadState(app,folder);
            if(route=="fresh"){
                state.GetType().GetField("Total").SetValue(state,4219L);
                state.GetType().GetField("Draws").SetValue(state,1);
            }
            CheckBalance(state,100,mixed?48:44,mixed?99:19,target+" "+route);
            if(app.GetName().Version>=new Version(8,3,1))CheckRound(state,1,true);
            WriteState(app,folder,state);
            state=ReadState(app,folder);
            CheckBalance(state,100,mixed?48:44,mixed?99:19,target+" reopened "+route);
            if(app.GetName().Version>=new Version(8,3,1))CheckRound(state,1,true);
            if(Amount(state,"PriorTicketGap")!=(mixed?16:0)||Amount(state,"LegacyTicketCredit")!=(via?38:0))
                throw new Exception("Historical conversion changed for "+route);
            if(!mixed)continue;
            state.GetType().GetField("Total").SetValue(state,7000L);
            WriteState(app,folder,state);
            var again=ReadState(app,folder);
            CheckBalance(again,100,56,0,"previous credit fixed across another thousand");
            if(Amount(again,"PriorTicketGap")!=16)throw new Exception("Gap changed on later restart");
        }
    }
    static void CheckRound(object state,int count,bool unread)
    {
        var items=(Dictionary<string,int>)Field(state,"Inventory");
        var badges=(List<string>)Field(state,"NewItems");
        if(!items.ContainsKey("round")||items["round"]!=count||badges.Count(id=>id=="round")!=(unread?1:0))
            throw new Exception("Unexpected round stack or badge");
    }
    static void CheckFreeCat(Assembly app,Type catalog,Array cats,Array pool)
    {
        var all=Index(app);
        var free=all["round"];
        var drawCats=((Array)catalog.GetField("DrawCats").GetValue(null)).Cast<object>().Select(ItemId).ToArray();
        var gifts=((Array)catalog.GetField("Gifts").GetValue(null)).Cast<object>().Select(ItemId).ToArray();
        bool expanded=app.GetName().Version>=new Version(8,3,3);
        if(all.Count!=(expanded?643:379)||cats.Length!=(expanded?67:43)||ItemId(cats.GetValue(42))!="round"||
            (int)Field(free,"Group")!=0||(int)Field(free,"Number")!=42||(bool)Field(free,"IsNewCat")||
            (int)free.GetType().GetProperty("Rank").GetValue(free,null)!=0||
            !(bool)free.GetType().GetProperty("IsFreeSkin").GetValue(free,null))
            throw new Exception("Missing free ordinary 43rd cat");
        if(drawCats.Length!=cats.Length-1||!cats.Cast<object>().Select(ItemId).Where(i=>i!="round").SequenceEqual(drawCats)||
            !pool.Cast<object>().Where(i=>(int)Field(i,"Group")==0).Select(ItemId).SequenceEqual(drawCats)||
            gifts.Length!=36||!new HashSet<string>(pool.Cast<object>().Select(ItemId).Concat(gifts))
                .SetEquals(all.Keys.Where(id=>id!="round")))
            throw new Exception("Unexpected cat, accessory or gift pool");
        var state=Activator.CreateInstance(app.GetType("LaoWuCat.PetState",true));
        CheckRound(state,1,true);
        if((long)Amount(state,"Tickets")!=3||(int)Field(state,"Draws")!=0||(int)Field(state,"Pity")!=0)
            throw new Exception("New starter cost tickets or changed pity");
        var stock=(Dictionary<string,int>)Field(state,"Inventory");
        stock["round"]=4;
        var rewards=app.GetType("LaoWuCat.Rewards",true);
        var game=Activator.CreateInstance(rewards,new object[]{state,new Random(831)});
        var slots=Array.CreateInstance(free.GetType(),3);
        for(int i=0;i<3;i++)slots.SetValue(free,i);
        var fill=(System.Collections.IList)rewards.GetMethod("Fill").Invoke(game,new object[]{0,slots});
        if((int)rewards.GetMethod("Available").Invoke(game,new object[]{0})!=0||fill.Count!=0||
            rewards.GetMethod("Fuse").Invoke(game,new object[]{slots})!=null||stock["round"]!=4)
            throw new Exception("A free cat entered fusion");
        // A completed accessory album forces the actual random fallback to cats.
        foreach(var item in pool)if((int)Field(item,"Group")!=0)stock[ItemId(item)]=1;
        state.GetType().GetField("Total").SetValue(state,1000000L);
        var seen=new HashSet<string>();
        var draw=rewards.GetMethod("Draw");
        for(int i=0;i<400;i++){
            var prizes=(Array)draw.Invoke(game,new object[]{10});
            if(prizes.Length!=10)throw new Exception("Unexpected ticket balance in release draw test");
            foreach(var item in prizes)seen.Add(ItemId(item));
        }
        if(!seen.SetEquals(drawCats)||stock["round"]!=4)throw new Exception("Real lottery does not match its advertised cats");
        Console.WriteLine("PASS "+cats.Length+" cats, "+(pool.Length-drawCats.Length)+" accessories and 36 gifts; 4000 draws reached exactly "+drawCats.Length+" cats; round excluded from fusion");
    }
    static void CheckCollector(Assembly app,string oldPath,string oldHash)
    {
        var previous=OpenPackage(Path.GetFullPath(oldPath),oldHash);
        var old=Index(previous);var current=Index(app);
        bool duel=app.GetName().Version>=new Version(8,1,0);
        bool round=app.GetName().Version>=new Version(8,3,1);
        bool skins=app.GetName().Version.ToString(3)=="8.0.6";
        bool expanded=app.GetName().Version>=new Version(8,3,3);
        int expectedOld=duel?378:skins?366:246,retainedCount=duel?342:skins?330:210,expectedNew=round?1:duel?0:skins?12:120;
        if(expanded){expectedOld=379;retainedCount=343;expectedNew=264;}
        if(old.Count!=expectedOld||current.Count!=expectedOld+expectedNew)throw new Exception("Unexpected catalog length");
        if(round&&!expanded&&!current.Keys.Except(old.Keys).SequenceEqual(new[]{"round"}))throw new Exception("Unexpected new item ID");
        if(expanded){
            var additions=current.Keys.Except(old.Keys).Select(k=>current[k]).ToList();
            int[][] tiers={new[]{6,6,6,4,2},new[]{19,18,12,6,5}};
            for(int g=0;g<5;g++){
                var entries=additions.Where(i=>(int)Field(i,"Group")==g).ToList();
                int[] counts=Enumerable.Range(0,5).Select(n=>entries.Count(o=>
                    (int)o.GetType().GetProperty("Rank").GetValue(o,null)==n)).ToArray();
                Console.WriteLine("New group "+g+" = "+String.Join("/",counts));
                if(!counts.SequenceEqual(tiers[g==0?0:1]))throw new Exception("Unexpected 8.3.3 rarity split");
            }
        }
        foreach(var oldItem in old.Values){
            var entry=current[ItemId(oldItem)];
            foreach(var key in new[]{"Group","Number","Name","At"})
                if(!Equals(Field(oldItem,key),Field(entry,key)))throw new Exception(ItemId(entry)+" changed "+key);
            if(!Equals(oldItem.GetType().GetProperty("Rank").GetValue(oldItem,null),
                       entry.GetType().GetProperty("Rank").GetValue(entry,null)))
                throw new Exception("Rank changed "+ItemId(entry));
        }
        Console.WriteLine("PASS "+expectedOld+" previous IDs, category indices, names, levels and gift thresholds match the two real installers");
        var folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"collector-"+app.GetName().Version+"-"+Guid.NewGuid().ToString("N"));
        var prior=ReadState(previous,folder);
        var inventory=(Dictionary<string,int>)Field(prior,"Inventory");
        foreach(var part in old.Values){
            int kind=(int)Field(part,"Group");if(kind>4)continue;
            inventory[ItemId(part)]=kind==0?5:1;
        }
        ((List<string>)Field(prior,"NewItems")).Clear();
        prior.GetType().GetField("Total").SetValue(prior,9500123L);
        if(round){
            prior.GetType().GetField("DuelWins").SetValue(prior,14);
            prior.GetType().GetField("DuelLosses").SetValue(prior,6);
            prior.GetType().GetField("Pity").SetValue(prior,8);
            prior.GetType().GetField("Skin").SetValue(prior,"sun");
        }
        WriteState(previous,folder,prior);
        int oldRate=TicketRate(previous),rate=TicketRate(app);
        CheckBalance(ReadState(previous,folder),oldRate,3+9500123L/oldRate,9500123%oldRate,"real "+previous.GetName().Version+" save");
        var owner=ReadState(app,folder);
        long gap=rate==100&&oldRate==1000?85500:0;
        long initial=3+9500123L/rate-gap;
        CheckBalance(owner,rate,initial,9500123%rate,"real "+app.GetName().Version+" first load");
        if(rate==100&&Amount(owner,"PriorTicketGap")!=gap)throw new Exception("Incorrect historical ticket gap");
        var retained=(Dictionary<string,int>)Field(owner,"Inventory");
        var badges=(List<string>)Field(owner,"NewItems");
        int granted=round&&!expanded?1:0;
        if(badges.Count!=granted||retained.Count!=retainedCount+granted||inventory.Any(p=>retained[p.Key]!=p.Value))
            throw new Exception("Prior inventory or badge changed");
        if(round)CheckRound(owner,expanded?5:1,!expanded);
        if(expanded&&((int)Field(owner,"Draws")!=0||(int)Field(owner,"Pity")!=8))throw new Exception("Missed pity on upgrade");
        var pool=Activator.CreateInstance(app.GetType("LaoWuCat.Rewards",true),new object[]{owner,new Random(804)});
        var draw=pool.GetType().GetMethod("Draw");
        var missing=new HashSet<string>(current.Keys.Except(old.Keys).Where(id=>id!="round"));
        int tickets=0;
        while(missing.Count!=0&&tickets<8000){
            var item=((Array)draw.Invoke(pool,new object[]{1})).GetValue(0);tickets++;
            if((int)Field(item,"Group")==0){
                if(skins||expanded)missing.Remove(ItemId(item));
                continue;
            }
            if(!missing.Remove(ItemId(item)))throw new Exception("Already owned accessory reissued");
        }
        if(missing.Count!=0||retained.Count!=retainedCount+expectedNew||badges.Distinct().Count()!=expectedNew||badges.Count!=expectedNew)
            throw new Exception("New collector state mismatch");
        WriteState(app,folder,owner);
        var restored=ReadState(app,folder);
        var saved=(Dictionary<string,int>)Field(restored,"Inventory");
        if(saved.Count!=retainedCount+expectedNew||retained.Any(pair=>saved[pair.Key]!=pair.Value))
            throw new Exception("Counts changed on reopen");
        CheckBalance(restored,rate,initial-tickets,9500123%rate,"real collector restart");
        if(round){
            CheckRound(restored,expanded?5:1,!expanded);
            ((List<string>)Field(restored,"NewItems")).Remove("round");
            WriteState(app,folder,restored);
            var seen=ReadState(app,folder);
            CheckRound(seen,expanded?5:1,false);
            if((int)Field(seen,"Draws")!=tickets||!Equals(Field(seen,"Pity"),Field(owner,"Pity"))||(string)Field(seen,"Skin")!="sun"||
                (int)Field(seen,"DuelWins")!=14||(int)Field(seen,"DuelLosses")!=6)
                throw new Exception("Round changed draws, pity, worn skin or duel history");
            ((Dictionary<string,int>)Field(seen,"Inventory"))["round"]=4;
            WriteState(app,folder,seen);
            CheckRound(ReadState(app,folder),4,false);
            Console.WriteLine("PASS free round granted once, badge dismissal and pre-existing copies retained");
        }
        if(rate==100)CheckEarlierCredit(previous,app,folder);
        Console.WriteLine("PASS fully collected "+previous.GetName().Version+" save, "+granted+" free, "+tickets+" rolls, "+saved.Count+" stacks persisted");
    }
    [STAThread]static int Main(string[] args)
    {
        try{
            string path=Path.GetFullPath(args[0]);
            Assembly app=OpenPackage(path,args[1]);
            if(args.Length>4&&args[2]=="collector")CheckCollector(app,args[3],args[4]);
            var assets=app.GetManifestResourceNames();
            if(assets.Any(file=>file.EndsWith(".cs")||file.Contains("dpapi")||file.EndsWith(".pfx")||file.Contains("Publisher.exe")))
                throw new Exception("Unexpected author resource");
            var catalog=app.GetType("LaoWuCat.Catalog",true);
            var cats=(Array)catalog.GetField("Cats").GetValue(null);
            var items=(Array)catalog.GetField("Pool").GetValue(null);
            var it=app.GetType("LaoWuCat.Item",true);
            var group=it.GetField("Group");
            var id=it.GetField("Id");
            var sizes=items.Cast<object>().GroupBy(i=>(int)group.GetValue(i)).OrderBy(g=>g.Key).Select(g=>g.Count()).ToArray();
            Console.WriteLine("Client "+app.GetName().Version+" catalog "+string.Join("/",sizes));
            var version=app.GetName().Version.ToString(3);
            if(!new[]{"8.0.3","8.0.4","8.0.5","8.0.6","8.1.0","8.1.1","8.2.0","8.3.0","8.3.1","8.3.2","8.3.3","8.4.0","8.4.1","8.4.2","8.5.0","8.5.1","8.6.0","8.7.0"}.Contains(version))
                throw new Exception("Unexpected release "+version);
            var expected=(version=="8.3.3"||version=="8.4.0"||version=="8.4.1"||version=="8.4.2"||version=="8.5.0"||version=="8.5.1"||version=="8.6.0"||version=="8.7.0")?new[]{66,136,130,124,150}:version=="8.0.3"?new[]{30,46,40,34,60}:new[]{app.GetName().Version>=new Version(8,0,6)?42:30,76,70,64,90};
            if(!sizes.SequenceEqual(expected))throw new Exception("Release catalog mismatch");
            if(app.GetName().Version>=new Version(8,3,1))CheckFreeCat(app,catalog,cats,items);
            visual=app.GetType("LaoWuCat.CatVisual",true);
            pose=visual.GetMethod("Pose");
            prop=visual.GetMethod("SetProp");
            if(args.Length>2&&args[2]=="all-accessories"){
                var accessories=items.Cast<object>().Where(i=>(int)group.GetValue(i)!=0).Select(i=>(string)id.GetValue(i)).ToArray();
                foreach(object entry in cats)CheckCatalog((FrameworkElement)Activator.CreateInstance(visual),(string)id.GetValue(entry),accessories);
                Console.WriteLine("PASS "+displayed+" visible, "+concealed+" intentionally hidden collars, "+checkedCollars+" collar contact checks");
                Console.WriteLine("Minimum on-silhouette fraction for a visible collar "+minContact.ToString("P1")+" on "+weakest);
                Console.WriteLine("PASS "+runs+" WPF renders of the shipped executable");
                return 0;
            }
            double[] max={0,0,0};int[] px={72,180,480};int n=0;
            foreach(object entry in cats){
                string skin=(string)id.GetValue(entry);
                var cat=(FrameworkElement)Activator.CreateInstance(visual);
                for(int i=0;i<3;i++)foreach(bool flip in new[]{false,true})
                    max[i]=Math.Max(max[i],CheckClover(cat,skin,px[i],flip));
                foreach(int frame in new[]{0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,104,135}){
                    CheckPair(cat,skin,frame,"h"+(n%sizes[1]),"n"+(n%sizes[2]));n++;
                }
            }
            for(int i=0;i<px.Length;i++)Console.WriteLine("PASS "+cats.Length+" skins both ways at "+px[i]+" px; max clover offset "+max[i].ToString("F2")+" px");
            Console.WriteLine("PASS "+n+" pose pairs, "+runs+" WPF renders of the shipped executable");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}
    }
}
