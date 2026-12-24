using System;
using System.IO;
using System.Reflection;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

// Loads just the updater API from a locally built installer. Never runs setup,
// launches a downloaded file, hooks input, or touches the active user's profile.
namespace LaoWuCat
{
    internal static class HostedSmoke
    {
        private static void Require(bool result, string description)
        {
            if (!result) throw new InvalidDataException(description);
            Console.WriteLine("PASS " + description);
        }
        private static void CheckInAppPackage(Type client, object news, string path, UpdateInfo info)
        {
            // Pre-handoff releases downloaded a conventional installer. For newer
            // clients, exercise the reader from the actual deployed assembly.
            var reader = client.GetMethod("ReadVerifiedUpdate", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            if (reader == null)
            {
                Require(client.Assembly.GetName().Version == new Version(8, 0, 1, 0) &&
                    client.GetMethod("LaunchInstaller", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) != null &&
                    String.Equals(Path.GetExtension(path), ".exe", StringComparison.OrdinalIgnoreCase),
                    "8.0.1 uses a conventional installer, without an embedded update helper");
                var verify = client.GetMethod("VerifyPackage", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                using (var saved = File.OpenRead(path)) verify.Invoke(null, new object[] { saved, news });
                Console.WriteLine("PASS Original 8.0.1 client accepts the signed setup for " + info.Version);
                return;
            }
            Require(String.Equals(Path.GetExtension(path), ".lwupdate", StringComparison.OrdinalIgnoreCase),
                "In-app update downloaded as .lwupdate");
            var data = reader.Invoke(null, new object[] { news, path }) as byte[];
            Require(data != null && data.LongLength > 0 && data.LongLength == info.SizeBytes,
                "Deployed ReadVerifiedUpdate returned the signed length " + info.SizeBytes);
            using (var package = new MemoryStream(data, false)) UpdateClient.VerifyPackage(package, info);
        }
        // Only use the helper inside the *previous* signed local delivery.
        // Its production release checks can run without invoking the entry
        // point, starting an installer, or opening the Windows registry.
        private static void CheckPriorWorker(Assembly previous, string temp, string path, UpdateInfo info)
        {
            const BindingFlags hidden = BindingFlags.Static | BindingFlags.NonPublic;
            // CheckInAppPackage verifies the original direct-installer path on 8.0.1.
            if (previous.GetName().Version == new Version(8, 0, 1, 0)) return;
            Assembly worker;
            using (var embedded = previous.GetManifestResourceStream("LaoWuCat.Update.exe"))
            using (var output = new MemoryStream())
            {
                embedded.CopyTo(output);
                worker = Assembly.Load(output.ToArray());
            }
            Require(worker.GetName().Version == previous.GetName().Version,
                "Using original embedded helper " + worker.GetName().Version);
            var updater = worker.GetType("LaoWuCat.UpdateClient",true);
            updater.GetField("DataDirectory",hidden).SetValue(null,temp);
            var news = updater.GetMethod("ReadCached").Invoke(null,null);
            Require(news != null && (bool)news.GetType().GetProperty("HasUpdate").GetValue(news,null) &&
                path == (string)updater.GetMethod("VerifiedPath",hidden).Invoke(null,new[]{news}),
                "Original helper accepts signed update and agrees on package path");
            var bytes = (byte[])updater.GetMethod("ReadVerifiedUpdate",hidden)
                .Invoke(null,new object[]{news,path});
            using(var stream=new MemoryStream(bytes,false)) UpdateClient.VerifyPackage(stream,info);
            var inspect = worker.GetType("InPlace",true);
            var version = new Version(info.Version + ".0");
            var read = inspect.GetMethod("InspectPackage",hidden);
            var image = (Assembly)read.Invoke(null,new object[]{bytes,false,version});
            var constant = inspect.GetMethod("Constant",hidden);
            Func<Assembly,string,string> value = (a,key) => (string)constant.Invoke(null,new object[]{a,key});
            string appHash=value(image,"AppHash"), removeHash=value(image,"RemoveHash");
            var folder=Directory.CreateDirectory(Path.Combine(temp,"inspection")).FullName;
            Func<string,string,string> extract = delegate(string name, string file) {
                var target = Path.Combine(folder,file);
                using (var input = (Stream)inspect.GetMethod("Embedded",hidden).Invoke(null,new object[]{image,name}))
                using (var output = new FileStream(target,FileMode.CreateNew,FileAccess.Write)) input.CopyTo(output);
                return target;
            };
            string app=extract("App.exe","LaoWuCat.exe"), remove=extract("Remove.exe","LaoWuCatUninstall.exe");
            inspect.GetMethod("InspectPair",hidden).Invoke(null,new object[]{app,remove,version,appHash,removeHash});
            var remover=(Assembly)read.Invoke(null,new object[]{File.ReadAllBytes(remove),true,version});
            Require(image.ReflectionOnly && remover.ReflectionOnly && value(remover,"AppHash")==appHash &&
                value(remover,"RemoveHash")=="", "Original helper verifies app and uninstaller for "+info.Version+
                " using metadata and resources only");
        }
        // Invoke the actual implementation inside the signed production setup
        // with one allowed static file only. Never run the installer or modify user data.
        private sealed class StaticOnly : HttpMessageHandler
        {
            internal byte[] Delta;
            internal string Allowed;
            internal int Hits;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
            {
                ct.ThrowIfCancellationRequested();
                Hits++;
                if(request.Method!=HttpMethod.Get||request.RequestUri.AbsoluteUri!=Allowed)
                    throw new HttpRequestException("Route offline for this fixture");
                return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                    {Content=new ByteArrayContent(Delta)});
            }
        }
        private static void CheckRealDelta(string site,string temp,string prior,UpdateInfo info)
        {
            var old=Protocol.Verify(Protocol.ReadSmall(prior,Protocol.ManifestLimit),Protocol.FeedKind,Protocol.PublicFeed);
            string priorName=Path.Combine(Path.GetDirectoryName(site),"release"+old.Version.Replace(".",""),Protocol.PackageName(old.Version));
            using(var oldInstaller=File.OpenRead(priorName))UpdateClient.VerifyPackage(oldInstaller,new UpdateInfo(old));
            string oldClient=Path.Combine(temp,"earlier.exe"),compiled=Path.Combine(temp,"production.exe");
            foreach(var pair in new[]{new[]{priorName,oldClient},new[]{Path.Combine(site,info.FileName),compiled}}){
                var setup=Assembly.LoadFile(Path.GetFullPath(pair[0]));
                using(var input=setup.GetManifestResourceStream("App.exe"))
                using(var save=File.Create(pair[1]))input.CopyTo(save);
            }
            // Run the delivery logic that is already installed on the user's
            // computer as well as the one about to ship. Older production
            // releases prior to 8.0.5 have no static delta transport.
            var engines=new Version(old.Version)>=new Version(8,0,5)?new[]{oldClient,compiled}:new[]{compiled};
            foreach(string executable in engines){
                var engine=Assembly.LoadFile(executable);
                var client=engine.GetType("LaoWuCat.UpdateClient",true);
                string version=engine.GetName().Version.ToString(3);
                const BindingFlags flags=BindingFlags.Static|BindingFlags.NonPublic;
                client.GetField("DataDirectory",flags).SetValue(null,temp);
                File.Copy(Path.Combine(site,Protocol.ManifestName),Path.Combine(temp,Protocol.HashText(Protocol.PublicFeed).Substring(0,24)+".json"),true);
                var news=client.GetMethod("ReadCached").Invoke(null,null);
                Require(news!=null&&news.GetType().GetProperty("Version").GetValue(news,null).ToString()==info.Version,
                    "Production "+version+" reads verified "+info.Version+" metadata");
                foreach(var origin in new[]{Protocol.PublicFeed,Protocol.RawFeed}){
                    var route=new StaticOnly{Allowed=new Uri(new Uri(origin),Protocol.DeltaName+"?v="+info.Version).AbsoluteUri,
                        Delta=File.ReadAllBytes(Path.Combine(site,Protocol.DeltaName))};
                    using(var output=new MemoryStream())
                    using(var http=new HttpClient(route)){
                        var transfer=(Task)client.GetMethod("ReceiveReleaseAsync",flags).Invoke(null,new object[]{
                            http,news,output,oldClient,null,null,CancellationToken.None});
                        transfer.GetAwaiter().GetResult();
                        output.Position=0;UpdateClient.VerifyPackage(output,info);
                        Require(route.Hits==(origin==Protocol.PublicFeed?1:2),"Production "+version+
                            " + local "+old.Version+" images + "+route.Delta.Length+" bytes via "+new Uri(origin).Host+" = "+info.Sha256);
                    }
                }
            }
        }
        [STAThread] private static int Main(string[] args)
        {
            try
            {
                if(args[args.Length-1]=="--direct"){
                    Array.Resize(ref args,args.Length-1);
                    // Only this test host ignores configured proxies.
                    System.Net.WebRequest.DefaultWebProxy=new System.Net.WebProxy();
                    Require(System.Net.WebRequest.DefaultWebProxy.IsBypassed(new Uri(Protocol.PublicFeed))&&
                        System.Net.WebRequest.DefaultWebProxy.IsBypassed(new Uri(Protocol.ApiFeed)),
                        "Process-local direct connection, no system proxy");
                }
                string site = args[0], temp = args[1];
                var expected = Publisher.Existing(site);
                Require(expected != null && expected.Url == Protocol.PublicFeed && !String.IsNullOrEmpty(expected.Version),
                    "Local signed feed for " + Protocol.PublicFeed);
                var info = new UpdateInfo(expected);
                using (var package = File.OpenRead(Path.Combine(site, info.FileName))) UpdateClient.VerifyPackage(package, info);
                if(args[2]=="delta"){
                    CheckRealDelta(site,temp,args[3],info);
                    return 0;
                }
                if (args[2] == "asset")
                {
                    string output = Path.Combine(temp, info.FileName);
                    UpdateClient.FetchPackageAsync(info, output, null, CancellationToken.None, null, true).GetAwaiter().GetResult();
                    using (var download = File.OpenRead(output)) UpdateClient.VerifyPackage(download, info);
                    Console.WriteLine("PASS GitHub Releases " + info.FileName + " " + info.SizeBytes + " SHA256 " + info.Sha256);
                    return 0;
                }
                string installer = Path.GetFullPath(args[2]);
                if(args.Length==5)
                {
                    // Simulate the real transition from a previously signed,
                    // cached release, in an isolated update directory.
                    var prior = Protocol.Verify(Protocol.ReadSmall(args[4],Protocol.ManifestLimit),Protocol.FeedKind,Protocol.PublicFeed);
                    var previous = new UpdateInfo(prior);
                    Require(new Version(previous.Version)<new Version(info.Version),"Earlier signed manifest for "+previous.Version);
                    using(var file=File.OpenRead(installer)) UpdateClient.VerifyPackage(file,previous);
                    File.Copy(args[4],Path.Combine(temp,Protocol.HashText(Protocol.PublicFeed).Substring(0,24)+".json"));
                }
                var setup = Assembly.LoadFile(installer);
                // Delivery uses Assembly.Location to locate the reusable atlases.
                string deployed=Path.Combine(temp,"LaoWuCat.exe");
                using(var source=setup.GetManifestResourceStream("App.exe"))
                using(var file=File.Create(deployed))source.CopyTo(file);
                var binary=Assembly.LoadFile(deployed);
                var framework = (System.Runtime.Versioning.TargetFrameworkAttribute)Attribute.GetCustomAttribute(
                    binary, typeof(System.Runtime.Versioning.TargetFrameworkAttribute));
                if (framework == null)
                    Console.WriteLine("NOTE legacy client hosted with system TLS enabled by the test process.");
                else Require(framework.FrameworkName == AppDomain.CurrentDomain.SetupInformation.TargetFrameworkName,
                    "Test host matches deployed framework " + framework.FrameworkName);
                var client = binary.GetType("LaoWuCat.UpdateClient", true);
                client.GetField("DataDirectory", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, temp);
                string actualVersion = (string)client.GetProperty("CurrentVersion").GetValue(null, null);
                Require(actualVersion == Publisher.ReadVersion(installer), "Embedded client " + actualVersion);
                Require((string)client.GetProperty("SourceUrl").GetValue(null, null) == Protocol.PublicFeed &&
                    !(bool)client.GetProperty("HasImportedSource").GetValue(null, null), "Built-in source without importing a file");
                if(args.Length==5){
                    var prior=client.GetMethod("ReadCached").Invoke(null,null);
                    Require(prior!=null&&(string)prior.GetType().GetProperty("Version").GetValue(prior,null)==actualVersion,
                        "Old client recognises prior cached release "+actualVersion);
                    if(args[3]=="--local-pair"){
                        var cache=Path.Combine(temp,Protocol.HashText(Protocol.PublicFeed).Substring(0,24)+".json");
                        File.Copy(Path.Combine(site,Protocol.ManifestName),cache,true);
                        var local=client.GetMethod("ReadCached").Invoke(null,null);
                        Require(local!=null && (bool)local.GetType().GetProperty("HasUpdate").GetValue(local,null),
                            "Deployed client verifies signed local update");
                        var file=(string)client.GetMethod("VerifiedPath",BindingFlags.Static|BindingFlags.NonPublic)
                            .Invoke(null,new[]{local});
                        Require(Path.GetFullPath(file).StartsWith(Path.GetFullPath(temp)+Path.DirectorySeparatorChar,
                            StringComparison.OrdinalIgnoreCase),"Package confined to test folder");
                        Directory.CreateDirectory(Path.GetDirectoryName(file));
                        File.Copy(Path.Combine(site,info.FileName),file);
                        CheckInAppPackage(client,local,file,info);
                        CheckPriorWorker(binary,temp,file,info);
                        return 0;
                    }
                }
                var request = (Task)client.GetMethod("CheckAsync", Type.EmptyTypes).Invoke(null, null);
                request.GetAwaiter().GetResult();
                object news = request.GetType().GetProperty("Result").GetValue(request, null);
                Func<string,object> read = name => news.GetType().GetProperty(name).GetValue(news, null);
                Require((string)read("Version") == info.Version && (string)read("Sha256") == info.Sha256 &&
                    (long)read("SizeBytes") == info.SizeBytes && (string)read("NoticeId") == info.NoticeId &&
                    (string)read("NoticeBody") == info.NoticeBody && (string)read("Notes") == info.Notes,
                    "Live signed notice and release " + info.Version + " match local publication");
                bool newer = new Version(info.Version) > new Version(actualVersion);
                Require((bool)read("HasUpdate") == newer, newer ? "Update offered" : "Current client does not request reinstallation");
                Require(client.GetMethod("ReadCached").Invoke(null, null) != null, "Verified cached announcement");
                if(args.Length>=4)
                {
                    if ((newer&&args.Length!=5)||!info.HasNotice) throw new InvalidDataException("Window checks require an active notice and a signed manifest for the local build.");
                    if(!newer)using(var file=File.OpenRead(installer))UpdateClient.VerifyPackage(file,info);
                    // Exercise the independent hidden window first. Its checks use a
                    // clean UI profile. Restore the signed prior-client cache for
                    // the actual download after the window has shut down.
                    try { HostedWindow.Run(binary,client,temp,args[3],info); }
                    finally {
                        client.GetField("DataDirectory", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null,temp);
                        SynchronizationContext.SetSynchronizationContext(null);
                    }
                }
                if (newer)
                {
                    var op = client.GetMethod("DownloadAsync", new Type[] { news.GetType(), typeof(IProgress<int>) });
                    var download = (Task<string>)op.Invoke(null, new object[] { news, null });
                    var path = download.GetAwaiter().GetResult();
                    using (var saved = File.OpenRead(path)) UpdateClient.VerifyPackage(saved, info);
                    CheckInAppPackage(client, news, path, info);
                    if(args.Length==5) CheckPriorWorker(binary,temp,path,info);
                    Console.WriteLine("PASS Download by real " + actualVersion + " -> " + info.Version + " SHA256 " + info.Sha256);
                }
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.GetBaseException().GetType().Name + " " + ex.GetBaseException().Message);
                return 1;
            }
        }
    }
}
