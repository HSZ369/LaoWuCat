// Isolated process-level integration test. Not part of a shipping build.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Threading;

namespace LaoWuCat
{
    internal static class PublisherKey
    {
        internal static string Xml { get { return File.ReadAllText(Path.Combine(UpdateClient.DataDirectory,"test-public.xml")); } }
    }

#if INAPP
    internal sealed class InAppSmokeHost : InstallHost
    {
        internal static string Root { get { return Directory.GetParent(UpdateClient.DataDirectory).FullName; } }
        internal InAppSmokeHost() : base("", "", Root, @"Local\LaoWuCat.InAppTest." + Path.GetFileName(Root)) {}
        internal override string ReadStartup() { throw new Exception("Unexpected startup read"); }
        internal override void ChangeStartup(string a,string b) { throw new Exception("Unexpected startup change"); }
        internal override Dictionary<string,object> Read()
        {
            return Protocol.Serializer().Deserialize<Dictionary<string,object>>(File.ReadAllText(Path.Combine(Root,"registration.json")));
        }
        internal override void Write(Dictionary<string,object> values)
        {
            File.WriteAllText(Path.Combine(Root,"registration.json"),Protocol.Serializer().Serialize(values));
        }
    }
#else
    internal static class InAppFlow
    {
        static string root;
        static string Marker(string name){return Path.Combine(root,name);}
        static void Must(bool condition, string name)
        {
            if(!condition)throw new Exception(name);
            File.AppendAllText(Marker("result.log"),"PASS "+name+Environment.NewLine);
        }
        static string Hash(string path){using(var f=File.OpenRead(path))return Protocol.Hash(f);}
        static string SavePath {get{return Path.Combine(Marker("Profile"),"home-v8.json");}}
#if PREVIOUS_MIGRATION
        const string SourceVersion="8.0.2",TargetVersion="8.0.3";
        static readonly bool WithStarter=false;
#else
        const string SourceVersion="8.2.0",TargetVersion="8.3.1";
        static readonly bool WithStarter=true;
#endif
        static void SeedLegacy(PetState state)
        {
            // Both fixtures compile from current sources. Neither historical
            // source had round, and the 8.0.2 profile also predates Li Hua.
            if(WithStarter)state.Inventory["lihua"]=3;
            else state.Inventory.Remove("lihua");
            state.Inventory.Remove("round");
            state.NewItems.RemoveAll(id=>id=="lihua"||id=="round");
            if(WithStarter){state.DuelWins=12;state.DuelLosses=7;}
            state.Inventory["blue"]=4;state.Inventory["n8"]=1;state.Inventory["h1"]=1;
            state.Skin="blue";state.Neck="n8";state.Looks.Add(state.Copy());
            state.NewItems.Add("h1");state.Recent.Add("h1");
            state.Total=4200;state.Today=200;state.Days[state.Day]=state.Today;
            state.Draws=1;state.Pity=1;
        }
        static void CheckProgress(PetState state, bool hasStarter, bool migrated=false)
        {
            Must(state.Total==4219 && state.Draws==1 && state.LegacyTicketCredit==0 &&
                state.Pity==1 && state.Recent.SequenceEqual(new[]{"h1"}),"keystrokes, prior credit, pity and history");
            // Both binaries in this harness are built from current sources.
            // Check the historical ledger from its persisted fields, not the
            // current Tickets getter on a yet-to-be-migrated JSON object.
            if(migrated&&WithStarter){
                Must(state.PriorTicketGap==36&&state.Tickets==8&&state.TicketProgress==19&&state.UntilTicket==81,
                    "8.3.1 keeps 6 prior tickets and converts 219 remaining keys to 2 tickets plus 19 keys");
            }else{
                long old=3+state.Total/1000+state.LegacyTicketCredit-state.Draws;
                Must(old==6&&state.Total%1000==219,
                    "simulated "+(migrated?TargetVersion:SourceVersion)+" save retains 6 tickets and 219/1000 keys");
            }
            Must(state.Skin=="blue" && state.Neck=="n8" && state.Looks.Count==1 &&
                state.Looks[0].Skin=="blue" && state.Looks[0].Neck=="n8","equipped blue cat, n8 collar and preset");
            // Restrict the historical Li Hua regression to its own catalog.
            // The shared test model also performs the later 8.3.1 grant on Load.
            Must(state.Qty("blue")==4 && state.Qty("orange")==1 && state.Qty("n8")==1 && state.Qty("h1")==1 &&
                state.NewItems.Contains("h1") && state.Inventory.Keys.Count(id=>id!="round")==(hasStarter?5:4) &&
                state.Qty("lihua")== (WithStarter?3:hasStarter?1:0),"all original stacks and unread accessory retained");
            if(!migrated)Must(!state.Inventory.ContainsKey("round")&&!state.NewItems.Contains("round"),
                "pre-upgrade snapshot has no round cat or badge");
            if(WithStarter)Must(state.DuelWins==12&&state.DuelLosses==7&&(!migrated||state.Qty("round")==1),
                "duel history retained and only one round granted on upgrade");
        }
        static void CheckRestartedProfile(bool updated)
        {
            // Inspect the on-disk file before Load() can grant the starter.
            var json=new System.Web.Script.Serialization.JavaScriptSerializer();
            string original=File.ReadAllText(SavePath);
            var previous=json.Deserialize<PetState>(original);
            CheckProgress(previous,WithStarter);
            Must(previous.Inventory.ContainsKey("lihua")==WithStarter && !previous.NewItems.Contains("lihua"),
                SourceVersion+" kept starter count and badge state");
            if(!updated){
                // A real 8.0.2 rollback does not run the 8.0.3 migration.
                Must(Hash(SavePath)==File.ReadAllText(Marker("save-before-bad-start")),
                    "rollback retained the "+SourceVersion+" save byte for byte");
                return;
            }
            // Recreate the old schema only after validating the actual handoff.
            // No old version wrote PriorTicketGap; an explicit zero is a new
            // profile and would bypass the very migration under test.
            var historical=json.Deserialize<Dictionary<string,object>>(original);
            Must(historical.ContainsKey("LegacyTicketCredit"),"source snapshot includes its legacy credit");
            historical.Remove("PriorTicketGap");
            File.WriteAllText(SavePath,json.Serialize(historical),new UTF8Encoding(false));
            var profile=new Profile(Marker("Profile"));
            var saved=profile.Load();
            CheckProgress(saved,true,true);
            Must(saved.NewItems.Count(id=>id=="lihua")== (WithStarter?0:1),TargetVersion+" preserved starter and badge state");
            if(WithStarter)Must(saved.NewItems.Count(id=>id=="round")==1,"8.3.1 adds one unread round badge");
            saved.NewItems.Remove("lihua");
            saved.NewItems.Remove("round");
            Must(profile.Save(saved),"save migrated wardrobe and dismissed badge");
            saved=new Profile(Marker("Profile")).Load();
            CheckProgress(saved,true,true);
            Must(!saved.NewItems.Contains("lihua")&&!saved.NewItems.Contains("round"),
                "reload neither duplicates the gifts nor restores their badges");
#if !PREVIOUS_MIGRATION
            // Cross a full thousand before the next restart: recomputing the
            // original gap here would silently take nine earned tickets away.
            for(int i=0;i<781;i++)saved.Press(DateTime.Today);
            Must(saved.Total==5000&&saved.Tickets==16&&saved.TicketProgress==0&&profile.Save(saved),
                "eight more 100-key rewards through 5000 keys, saved");
            var again=new Profile(Marker("Profile")).Load();
            Must(again.Total==5000&&again.PriorTicketGap==36&&again.Draws==1&&again.Tickets==16&&again.UntilTicket==100,
                "later restart keeps the original fixed gap and the new rewards");
            Must(again.Qty("round")==1&&!again.NewItems.Contains("round")&&again.Pity==1&&
                again.DuelWins==12&&again.DuelLosses==7,"second restart preserves one round, dismissed badge and duel history");
#endif
        }
        [STAThread] public static int Main(string[] args)
        {
            root=Path.GetDirectoryName(typeof(InAppFlow).Assembly.Location);
            UpdateClient.DataDirectory=Marker("Updates");
            try
            {
                if(!File.Exists(Marker("TEST-ONLY")))return 8;
                if(args.Length==2 && (args[0]=="--updated"||args[0]=="--update-restored"))
                {
                    if(args[0]=="--updated"&&File.Exists(Marker("simulate-bad-start"))){
                        File.WriteAllText(Marker("save-before-bad-start"),Hash(SavePath));
                        return 9;
                    }
                    string message="";
                    InAppUpdate.ReportRestart(args,delegate(string value){message=value;});
                    Must(message.Length>0,"restart notified");
                    CheckRestartedProfile(args[0]=="--updated");
                    var registration=Protocol.Serializer().Deserialize<Dictionary<string,object>>(File.ReadAllText(Marker("registration.json")));
                    Must((string)registration["DisplayVersion"]==UpdateClient.CurrentVersion &&
                        (string)registration["AppHash"]==Hash(Marker("LaoWuCat.exe")) &&
                        (string)registration["RemoverHash"]==Hash(Marker("LaoWuCatUninstall.exe")),"registration and both files match");
                    File.WriteAllText(Marker("finished"),args[0]+" "+UpdateClient.CurrentVersion);
                    Thread.Sleep(700);
                    return 0;
                }
                if(args.Length!=1)return 8;
                // DeskTestShot writes under ./work. Keep both captures local
                // to this test scenario instead of replacing preview files.
                args[0]=Path.GetFullPath(args[0]);
                Directory.CreateDirectory(Marker("work"));
                Directory.SetCurrentDirectory(root);
                Directory.CreateDirectory(UpdateClient.DataDirectory);
                string exe=Marker("LaoWuCat.exe"),uninst=Marker("LaoWuCatUninstall.exe");
                File.WriteAllText(Marker("registration.json"),Protocol.Serializer().Serialize(new Dictionary<string,object> {
                    {"OwnerId","LaoWuCat.Setup.2634017E-868E-4957-A3D6-363191A68B1D"},
                    {"DisplayName","老吴的猫"},{"InstallLocation",root},{"AppHash",Hash(exe)},
                    {"RemoverHash",Hash(uninst)},{"UninstallString","\""+uninst+"\""},{"DisplayVersion",SourceVersion}
                }));
                var listener=new TcpListener(IPAddress.Loopback,0);
                listener.Start();
                string address="http://127.0.0.1:"+((IPEndPoint)listener.LocalEndpoint).Port+"/";
                string site=Marker("site");
                UpdateInfo info;
                using(var key=new RSACryptoServiceProvider(2048))
                {
                    key.PersistKeyInCsp=false;
                    File.WriteAllText(Path.Combine(UpdateClient.DataDirectory,"test-public.xml"),key.ToXmlString(false));
                    info=Publisher.Generate(new Publication{OutputDirectory=site,Url=address,InstallerPath=args[0],
                        NoticeTitle="桌宠来信",NoticeBody="验证应用内更新。",Notes="修复连接问题，优化打字记录的显示。"},key);
                }
                UpdateClient.ImportSource(Path.Combine(site,Protocol.SourceFileName));
                int downloads=0;
                var server=new Thread(delegate() {
                    while(true){
                        try{
                            using(var peer=listener.AcceptTcpClient())
                            using(var stream=peer.GetStream())
                            using(var reader=new StreamReader(stream,Encoding.ASCII)){
                                stream.ReadTimeout=3000;
                                string request=reader.ReadLine(), name=null;
                                if(request=="GET /feed.json HTTP/1.1")name="feed.json";
                                if(request=="GET /"+info.FileName+" HTTP/1.1")name=info.FileName;
                                if(name==null)continue;
                                for(int i=0;i<80 && !String.IsNullOrEmpty(reader.ReadLine());i++){}
                                var bytes=File.ReadAllBytes(Path.Combine(site,name));
                                var header=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nConnection: close\r\nContent-Length: "+bytes.Length+"\r\n\r\n");
                                stream.Write(header,0,header.Length);
                                if(name==info.FileName){
                                    if(Interlocked.Increment(ref downloads)==1)Thread.Sleep(650);
                                    stream.Write(bytes,0,bytes.Length/2);Thread.Sleep(400);
                                    stream.Write(bytes,bytes.Length/2,bytes.Length-bytes.Length/2);
                                }else stream.Write(bytes,0,bytes.Length);
                            }
                        }catch(IOException){}catch(SocketException){return;}catch(ObjectDisposedException){return;}
                    }
                }){IsBackground=true};
                server.Start();
                var check=UpdateClient.CheckAsync().GetAwaiter().GetResult();
                Must(check.HasUpdate&&check.Version==TargetVersion,"signed "+TargetVersion+" notice received in "+SourceVersion);
                var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
                var host=new Host(Marker("Profile"));
                SeedLegacy(host.S);
                var panel=host.Panel;
                panel.ShowInTaskbar=false;panel.ShowActivated=false;panel.Opacity=0;
                app.Startup+=async delegate{
                    try{
                        // Detect the actual signed release while hidden. Follow the same
                        // notification button that a user clicks, with no Web browser.
                        host.S.AutoCheck=host.S.NewsAlert=true;
                        panel.CheckNews(false);
                        for(int i=0;i<160&&!panel.TestPopups.HasRelease;i++)await Task.Delay(30);
                        Must(!panel.IsVisible&&panel.TestPopups.HasRelease&&downloads==0,
                            "signed version popup while hidden, no automatic download");
                        var popup=panel.TestPopups.VisiblePopup;
                        Must(Checks.Elements<TextBlock>(popup).Any(t=>t.Text.Contains(TargetVersion)),"target version on popup");
                        Checks.Click(popup,"立即更新");
                        Must(panel.IsVisible&&!panel.TestPopups.HasRelease,"popup opens in-app progress");
                        panel.UpdateLayout();
                        Func<string,Button> find=prefix=>Checks.Elements<Button>(panel).FirstOrDefault(
                            b=>(AutomationProperties.GetName(b)??"").StartsWith(prefix)&&b.IsEnabled);
                        Action<string> click=prefix=>{
                            panel.UpdateLayout();
                            var button=find(prefix);
                            if(button==null)throw new Exception("Missing "+prefix);
                            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        };
                        panel.DeskTestShot("update-ready");
                        for(int i=0;i<80 && downloads==0;i++)await Task.Delay(30);
                        Must(downloads==1,"in-window download request");
                        click("取消下载");
                        for(int i=0;i<80 && find("立即更新")==null;i++)await Task.Delay(30);
                        Must(find("立即更新")!=null&&!File.Exists(UpdateClient.VerifiedPath(check)),"cancel stays on old version");
                        bool saveBlocked=File.Exists(Marker("simulate-save-failure"));
                        Must(host.SaveForUpdate(),"baseline "+SourceVersion+" save before last 19 keystrokes");
                        string oldSave=Hash(SavePath);
                        for(int i=0;i<19;i++)host.S.Press(DateTime.Today);
                        string blockedPath=SavePath+".new";
                        if(saveBlocked)Directory.CreateDirectory(blockedPath);
                        bool offline=File.Exists(Marker("simulate-offline"));
                        if(offline){
                            listener.Stop();
                            panel.TestInstallFile(Path.Combine(site,info.FileName));
                            Must(downloads==1,"local data after network disconnected");
                        }else click("立即更新");
                        for(int i=0;!offline && i<110 && !Checks.Elements<TextBlock>(panel).Any(t=>t.Text.Contains("下载  49%")||t.Text.Contains("下载  50%"));i++)await Task.Delay(20);
                        panel.DeskTestShot("update-progress");
                        if(!offline)Must(downloads==2,"retry requested just once");
                        if(saveBlocked){
                            for(int i=0;i<300 && find("立即更新")==null;i++)await Task.Delay(40);
                            Must(!host.Closed && !host.SaveForUpdate() && find("立即更新")!=null &&
                                Checks.Elements<TextBlock>(panel).Any(t=>t.Text.Contains("未能保存进度")),
                                "save failure keeps app open and prevents handoff");
                            CheckProgress(host.S,WithStarter);
                            Must(Hash(SavePath)==oldSave,"failed staging leaves the prior save intact");
                            Directory.Delete(blockedPath);
                            await Task.Delay(500);
                            click("立即更新");
                        }
                        panel.Hide();
                        await Task.Delay(15000);
                        if(!host.Closed)throw new Exception("No handoff. " + String.Join(" ",Checks.Elements<TextBlock>(panel).Select(t=>t.Text).ToArray()));
                    }catch(Exception ex){File.WriteAllText(Marker("failure"),ex.ToString());if(!host.Closed)host.Quit();}
                };
                app.Run();listener.Stop();
                return File.Exists(Marker("failure"))?5:0;
            }
            catch(Exception ex){File.WriteAllText(Marker("failure"),ex.ToString());return 6;}
        }
    }
#endif
}
