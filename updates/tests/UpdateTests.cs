using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LaoWuCat
{
    // Ephemeral public key for this test assembly. Never compiled with PublisherKey.cs.
    internal static class PublisherKey { internal static string Xml; }

    internal sealed class ProgressRecorder : IProgress<int>
    {
        internal readonly List<int> Ticks = new List<int>();
        public void Report(int value) { Ticks.Add(value); }
    }

    internal sealed class LocalOrigin : IDisposable
    {
        private readonly TcpListener listener;
        private readonly string folder;
        private volatile bool stopped;
        private readonly Thread thread;
        internal string Url { get; private set; }
        internal volatile int Status = 200, Stall = 0;
        internal volatile byte[] Forced;
        internal readonly List<string> Requests = new List<string>();

        internal LocalOrigin(string path)
        {
            folder = path;
            listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            Url = "http://127.0.0.1:" + ((IPEndPoint)listener.LocalEndpoint).Port + "/cats/";
            thread = new Thread(Accept) { IsBackground = true };
            thread.Start();
        }

        private void Accept()
        {
            while (!stopped)
            {
                try
                {
                    TcpClient socket = listener.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(Serve, socket);
                }
                catch (SocketException) { if (!stopped) throw; }
                catch (ObjectDisposedException) { if (!stopped) throw; }
            }
        }

        private void Serve(object value)
        {
            try
            {
                using (var socket = (TcpClient)value)
                using (var network = socket.GetStream())
                using (var reader = new StreamReader(network, Encoding.ASCII))
                {
                    network.ReadTimeout = 3000;
                    var line = reader.ReadLine();
                    if (line == null) return;
                    lock (Requests) Requests.Add(line);
                    for (int i = 0; i < 64; ++i) if (String.IsNullOrEmpty(reader.ReadLine())) break;
                    if (!line.StartsWith("GET /cats/", StringComparison.Ordinal)) return;
                    string name = line.Split(' ')[1].Substring(6);
                    if (name != "feed.json" && !System.Text.RegularExpressions.Regex.IsMatch(name,
                        @"\ALaoWuCat-Setup-[0-9]+\.[0-9]+\.[0-9]+\.exe\z")) return;
                    string path = Path.Combine(folder, name);
                    int status = Status;
                    byte[] bytes = Forced;
                    if (bytes == null && File.Exists(path)) bytes = File.ReadAllBytes(path);
                    if (bytes == null) { status = 404; bytes = new byte[] { 0 }; }
                    byte[] headers = Encoding.ASCII.GetBytes("HTTP/1.1 " + status + " test\r\n" +
                        "Location: /cats/feed.json\r\nContent-Length: " + bytes.Length + "\r\nConnection: close\r\n\r\n");
                    network.Write(headers, 0, headers.Length);
                    if (Stall > 0) Thread.Sleep(Stall);
                    network.Write(bytes, 0, bytes.Length);
                }
            }
            catch (IOException) { }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
        }

        public void Dispose() { stopped = true; listener.Stop(); thread.Join(2000); }
    }

    internal static class UpdateTests
    {
        private static int passed;
        private static string root;

        private static void Assert(bool ok, string name)
        {
            if (!ok) throw new Exception("FAILED: " + name);
            Console.WriteLine("PASS " + name);
            ++passed;
        }

        private static void Reject<T>(Action action, string name) where T : Exception
        {
            try { action(); }
            catch (T) { Assert(true, name); return; }
            throw new Exception("Expected rejection: " + name);
        }

        private static void Roundtrip(RSACryptoServiceProvider key)
        {
            string first = Path.Combine(root, "original.dpapi"), second = Path.Combine(root, "restored.dpapi");
            string backup = Path.Combine(root, "backup.pfx"), pass = Guid.NewGuid().ToString("N") + "猫";
            PublisherCredentials.Store(first, key);
            Reject<IOException>(() => PublisherCredentials.Store(first, key), "private key never overwritten");
            PublisherCredentials.ExportBackup(first, PublisherKey.Xml, backup, pass);
            Reject<InvalidOperationException>(() => PublisherCredentials.RestoreBackup(second, PublisherKey.Xml, backup, "wrong"),
                "incorrect backup password rejected");
            Reject<InvalidOperationException>(() => PublisherCredentials.RestoreBackup(second, "wrong public key", backup, pass),
                "backup for another client rejected");
            Assert(!File.Exists(second), "failed restore leaves no file");
            PublisherCredentials.RestoreBackup(second, PublisherKey.Xml, backup, pass);
            using (var restored = PublisherCredentials.Open(second, PublisherKey.Xml))
            {
                var payload = new SignedPayload { Kind = Protocol.SourceKind, Url = "https://example.org/feed.json",
                    Issued = DateTime.UtcNow.Ticks };
                Assert(Protocol.Verify(Publisher.Sign(payload, restored), Protocol.SourceKind, payload.Url).Url == payload.Url,
                    "restored DPAPI key signs with the same identity");
            }
            PublisherCredentials.ExportBackup(second, PublisherKey.Xml, backup + ".pfx", pass);
            Assert(File.Exists(backup + ".pfx"), "restored key can be backed up again");
            Reject<InvalidOperationException>(() => PublisherCredentials.RestoreBackup(first, PublisherKey.Xml, backup, pass),
                "restore never overwrites the active key");
        }

        private static byte[] Modified(byte[] original)
        {
            var envelope = Protocol.Serializer().Deserialize<SignedEnvelope>(Protocol.Utf8.GetString(original));
            byte[] bytes = Convert.FromBase64String(envelope.Payload);
            bytes[bytes.Length / 2] ^= 1;
            envelope.Payload = Convert.ToBase64String(bytes);
            return Protocol.Utf8.GetBytes(Protocol.Serializer().Serialize(envelope));
        }

        private static void RequiredPolicy(RSA key)
        {
            string directory = Path.Combine(root, "policy");
            var input = new Publication { OutputDirectory = directory, Url = Protocol.PublicFeed,
                InstallerPath = Path.Combine(root, "1", "LaoWuCatSetup.exe") };
            var ordinary = Publisher.Generate(input, key);
            Assert(!ordinary.PublishedRequired && !ordinary.IsRequired, "ordinary release by default");
            input.InstallerPath = null;
            input.Required = true;
            var changed = Publisher.Generate(input, key);
            var required = Publisher.Existing(directory);
            Assert(changed.PublishedRequired && !changed.IsRequired && changed.ReleaseId == ordinary.ReleaseId &&
                new UpdateInfo(required, true).IsRequired, "signed policy changes without changing package identity");
            string profile = UpdateClient.DataDirectory;
            try
            {
                UpdateClient.DataDirectory = Path.Combine(root, "policy-client");
                UpdateClient.ImportSource(Path.Combine(directory, Protocol.SourceFileName));
                string cache = Path.Combine(UpdateClient.DataDirectory, Protocol.HashText(input.Url).Substring(0, 24) + ".json");
                File.Copy(Path.Combine(directory, Protocol.ManifestName), cache);
                var imported = UpdateClient.ReadCached();
                Assert(imported != null && imported.HasUpdate && !imported.IsRequired,
                    "import alone cannot require an update in a build without the embedded official channel");
                UpdateClient.RestoreDefaultSource();
            }
            finally { UpdateClient.DataDirectory = profile; }
            var serializer = Protocol.Serializer();
            var fields = serializer.Deserialize<Dictionary<string, object>>(serializer.Serialize(required));
            fields.Remove("Required");
            var missing = serializer.Deserialize<SignedPayload>(serializer.Serialize(fields));
            Assert(!missing.Required && !new UpdateInfo(missing, true).IsRequired, "old v1 manifests remain optional");
            var invalid = serializer.Deserialize<SignedPayload>(serializer.Serialize(required));
            invalid.Version = UpdateClient.CurrentVersion;
            Assert(!new UpdateInfo(invalid, true).IsRequired, "current version never asks for a required reinstall");
            invalid.Version = "7.9.9";
            Assert(!new UpdateInfo(invalid, true).IsRequired, "older version cannot be required");
            invalid.Url = "https://example.org/feed.json";
            invalid.Version = required.Version;
            Assert(!new UpdateInfo(invalid, true).IsRequired, "only exact official feed can require an update");
            Reject<InvalidDataException>(() => Publisher.Sign(invalid, key), "custom feed cannot publish a required version");
            invalid.Url = Protocol.PublicFeed;
            invalid.Kind = Protocol.SourceKind;
            Reject<InvalidDataException>(() => Publisher.Sign(invalid, key), "subscription cannot carry a policy");
            invalid.Kind = Protocol.FeedKind;
            invalid.Version = null; invalid.Size = 0; invalid.Sha256 = null;
            invalid.NoticeId = Guid.NewGuid().ToString("N"); invalid.NoticeTitle = "通知"; invalid.NoticeBody = "消息";
            Reject<InvalidDataException>(() => Publisher.Sign(invalid, key), "notice alone cannot require an update");

            input.NoticeTitle = "公告"; input.NoticeBody = "新的说明"; input.Required = null;
            var notice = Publisher.Generate(input, key);
            Assert(notice.PublishedRequired && notice.HasNotice && notice.ReleaseId == ordinary.ReleaseId,
                "notice-only edit keeps same-version update policy");
            input.Required = false;
            var withdrawn = Publisher.Generate(input, key);
            var latest = Publisher.Existing(directory);
            Protocol.RejectRollback(required, latest);
            Assert(!withdrawn.PublishedRequired && !new UpdateInfo(latest, true).IsRequired &&
                withdrawn.PublishedUtc > notice.PublishedUtc && withdrawn.ReleaseId == ordinary.ReleaseId,
                "newer same-version signature withdraws requirement");
            Reject<InvalidDataException>(() => Protocol.RejectRollback(latest, required),
                "stale signature cannot restore required policy");
            required.Issued = latest.Issued;
            Reject<InvalidDataException>(() => Protocol.RejectRollback(latest, required),
                "conflicting policy needs a later timestamp");
            input.Required = true;
            Publisher.Generate(input, key);
            input.InstallerPath = Path.Combine(root, "2", "LaoWuCatSetup.exe");
            input.Required = null;
            Assert(!Publisher.Generate(input, key).PublishedRequired, "new version does not inherit required policy");
            // Keep the loopback source as the only source for the existing embedded-channel fixture.
            File.Delete(Path.Combine(directory, Protocol.SourceFileName));
        }

        private static void Exercise(RSACryptoServiceProvider key)
        {
            string folder = Path.Combine(root, "公开 文件夹");
            string source = Path.Combine(folder, Protocol.SourceFileName);
            string manifest = Path.Combine(folder, Protocol.ManifestName);
            string setup0 = Path.Combine(root, "0", "LaoWuCatSetup.exe");
            string setup1 = Path.Combine(root, "1", "LaoWuCatSetup.exe");
            string setup2 = Path.Combine(root, "2", "LaoWuCatSetup.exe");
            string bad = Path.Combine(root, "wrong.lwsource");
            UpdateClient.DataDirectory = Path.Combine(root, "client");
            Assert(UpdateClient.CurrentVersion == "8.0.0", "assembly version");
            Assert(!UpdateClient.IsConfigured && !UpdateClient.HasImportedSource, "offline on first launch");
            Assert(UpdateClient.ReadCached() == null, "empty cache on first launch");
            Reject<InvalidOperationException>(() => UpdateClient.CheckAsync().GetAwaiter().GetResult(), "no request without source");
            Reject<InvalidDataException>(() => Protocol.NormalizeUrl("http://example.org/cats/"), "HTTP blocked outside loopback");
            Reject<InvalidDataException>(() => Protocol.NormalizeUrl("file:///C:/cats/"), "file URL blocked");
            Reject<InvalidDataException>(() => Protocol.NormalizeUrl("https://u:p@example.org/"), "no embedded credentials");
            Reject<InvalidDataException>(() => Protocol.NormalizeUrl("https://example.org/?id=5"), "no query or tracking identifiers");
            Assert(Protocol.NormalizeUrl("https://example.org/cats") == "https://example.org/cats/feed.json",
                "canonical manifest address");
            Assert(Protocol.PackageUri(Protocol.PublicFeed, "8.0.1").AbsoluteUri ==
                "https://github.com/HSZ369/LaoWuCat-Updates/releases/download/v8.0.1/LaoWuCat-Setup-8.0.1.exe",
                "Pages channel uses exact release tag and asset name");
            Assert(Protocol.PackageUri("https://example.org/cats/feed.json", "8.0.1").AbsoluteUri ==
                "https://example.org/cats/LaoWuCat-Setup-8.0.1.exe", "other origins remain direct");
            Reject<InvalidDataException>(() => Protocol.PackageUri(Protocol.PublicFeed, "../asset"),
                "invalid version cannot select a download URL");
            const string assetHost = "release-assets.githubusercontent.com";
            const string assetPath = "/github-production-release-asset/1508564460/file";
            Assert(Protocol.AllowedAsset(new Uri("https://" + assetHost + assetPath + "?signed=1")), "GitHub asset allowed");
            Assert(!Protocol.AllowedAsset(null) && !Protocol.AllowedAsset(new Uri("/next", UriKind.Relative)),
                "missing and relative redirect refused");
            Assert(!Protocol.AllowedAsset(new Uri("http://" + assetHost + assetPath)) &&
                !Protocol.AllowedAsset(new Uri("https://" + assetHost + ":444" + assetPath)) &&
                !Protocol.AllowedAsset(new Uri("https://name@" + assetHost + assetPath)), "HTTPS without user info, default port only");
            Assert(!Protocol.AllowedAsset(new Uri("https://" + assetHost + ".example.org" + assetPath)) &&
                !Protocol.AllowedAsset(new Uri("https://" + assetHost + "/github-production-release-asset/15085644601/file")) &&
                !Protocol.AllowedAsset(new Uri("https://" + assetHost + assetPath + "#fragment")), "other hosts or projects refused");
            Reject<InvalidDataException>(() => Publisher.ReadVersion(typeof(UpdateClient).Assembly.Location), "wrong executable blocked");
            Assert(Publisher.ReadVersion(setup1) == "8.0.1", "installer metadata detected");
            var beforeRun = UpdateClient.DataDirectory;
            Assert(Rehearsal.RunAsync(new Publication(), key, null, CancellationToken.None).GetAwaiter().GetResult().HasNotice,
                "author local rehearsal with default notice");
            Assert(Rehearsal.RunAsync(new Publication { InstallerPath = setup0 }, key, null, CancellationToken.None)
                .GetAwaiter().GetResult().Version == "8.0.0", "author rehearsal verifies full current-version setup");
            Assert(Rehearsal.RunAsync(new Publication { InstallerPath = setup1 }, key, null, CancellationToken.None)
                .GetAwaiter().GetResult().HasUpdate, "author rehearsal downloads a new version as the desktop client");
            Assert(UpdateClient.DataDirectory == beforeRun && !UpdateClient.IsConfigured,
                "rehearsal leaves original subscription untouched");
            using (var site = new LocalOrigin(folder))
            {
                var input = new Publication { OutputDirectory = folder, Url = site.Url, NoticeTitle = "欢迎回家",
                    NoticeBody = "橘猫已登场。\r\n🐾 新配饰等你解锁。" };
                var notice = Publisher.Generate(input, key);
                Assert(File.Exists(source) && File.Exists(manifest), "notice-only publishing");
                byte[] sourceBytes = File.ReadAllBytes(source);
                File.WriteAllBytes(bad, Modified(sourceBytes));
                Reject<InvalidDataException>(() => UpdateClient.ImportSource(bad), "tampered channel rejected");
                Assert(!UpdateClient.IsConfigured && site.Requests.Count == 0, "bad channel made no request");
                File.WriteAllBytes(bad, new byte[Protocol.SourceLimit + 1]);
                Reject<InvalidDataException>(() => UpdateClient.ImportSource(bad), "oversized channel rejected");
                UpdateClient.ImportSource(source);
                Assert(UpdateClient.HasImportedSource && UpdateClient.SourceUrl == site.Url + "feed.json", "signed source persisted");
                var first = UpdateClient.CheckAsync().GetAwaiter().GetResult();
                Assert(!first.HasUpdate && first.HasNotice && first.NoticeId == notice.NoticeId &&
                    first.NoticeBody.Contains("🐾") && first.Version == "", "independent Unicode notice delivered");
                Assert(site.Requests.Count == 1 && site.Requests[0] == "GET /cats/feed.json HTTP/1.1", "plain GET, no user data");
                Assert(UpdateClient.ReadCached().NoticeId == notice.NoticeId && site.Requests.Count == 1, "signed offline notice");
                string cacheFile = Directory.EnumerateFiles(UpdateClient.DataDirectory, "*.json").Single();
                File.WriteAllBytes(cacheFile, Modified(File.ReadAllBytes(cacheFile)));
                Assert(UpdateClient.ReadCached() == null, "damaged local manifest never shown");
                Assert(UpdateClient.CheckAsync().GetAwaiter().GetResult().NoticeId == notice.NoticeId &&
                    UpdateClient.ReadCached().NoticeId == notice.NoticeId, "fresh trusted response restores damaged cache");
                Publisher.VerifyHostAsync(folder, input.Url, null, CancellationToken.None).GetAwaiter().GetResult();
                Assert(true, "author online verification of a notice");

                input.InstallerPath = setup0;
                input.Notes = "原版";
                Publisher.Generate(input, key);
                var same = UpdateClient.CheckAsync().GetAwaiter().GetResult();
                Assert(!same.HasUpdate && same.Version == "8.0.0" && same.NoticeId == first.NoticeId,
                    "same version ignored, same notice ID retained");
                Reject<InvalidOperationException>(() => UpdateClient.DownloadAsync(same).GetAwaiter().GetResult(),
                    "same version cannot be installed");
                byte[] earlier = File.ReadAllBytes(manifest);
                input.InstallerPath = setup1;
                input.Notes = "新猫和配饰";
                input.NoticeTitle = "新公告";
                var released = Publisher.Generate(input, key);
                Assert(sourceBytes.SequenceEqual(File.ReadAllBytes(source)), "fixed subscription survives releases");
                var next = UpdateClient.CheckAsync().GetAwaiter().GetResult();
                Assert(next.HasUpdate && next.NoticeId != first.NoticeId && next.ReleaseId == released.ReleaseId &&
                    next.Notes == input.Notes && next.Version == "8.0.1", "new release and notice delivered together");
                input.InstallerPath = null;
                input.NoticeBody = "今天只更新公告";
                input.Notes = null;
                Publisher.Generate(input, key);
                var keep = UpdateClient.CheckAsync().GetAwaiter().GetResult();
                Assert(keep.NoticeId != next.NoticeId && keep.ReleaseId == next.ReleaseId && keep.Notes == next.Notes,
                    "posting a notice preserves package and release notes");
                site.Forced = earlier;
                Reject<InvalidDataException>(() => UpdateClient.CheckAsync().GetAwaiter().GetResult(), "replayed older signed feed blocked");
                site.Forced = Modified(File.ReadAllBytes(manifest));
                Reject<InvalidDataException>(() => UpdateClient.CheckAsync().GetAwaiter().GetResult(), "tampered manifest blocked");
                site.Forced = new byte[Protocol.ManifestLimit + 1];
                Reject<InvalidDataException>(() => UpdateClient.CheckAsync().GetAwaiter().GetResult(), "oversized manifest blocked");
                site.Forced = null;
                site.Status = 302;
                Reject<InvalidDataException>(() => UpdateClient.CheckAsync().GetAwaiter().GetResult(), "redirect blocked");
                site.Status = 404;
                Reject<InvalidDataException>(() => UpdateClient.CheckAsync().GetAwaiter().GetResult(), "not found handled");
                site.Status = 200;
                site.Stall = 1800;
                using (var token = new CancellationTokenSource(120))
                {
                    var timer = System.Diagnostics.Stopwatch.StartNew();
                    Reject<OperationCanceledException>(() => UpdateClient.CheckAsync(token.Token).GetAwaiter().GetResult(),
                        "cancellation while waiting for response body");
                    Assert(timer.ElapsedMilliseconds < 1500, "cancellation is prompt");
                }
                site.Stall = 0;
                byte[] altered = File.ReadAllBytes(setup1);
                altered[altered.Length - 1] ^= 1;
                site.Forced = altered;
                Reject<InvalidDataException>(() => UpdateClient.DownloadAsync(next).GetAwaiter().GetResult(),
                    "same-size damaged download rejected");
                site.Forced = new byte[33];
                Reject<InvalidDataException>(() => UpdateClient.DownloadAsync(next).GetAwaiter().GetResult(),
                    "wrong-length download rejected");
                Assert(!Directory.EnumerateFiles(UpdateClient.DataDirectory, "*.partial", SearchOption.AllDirectories).Any(),
                    "temporary download removed after failure");
                site.Forced = null;
                var progress = new ProgressRecorder();
                string path = UpdateClient.DownloadAsync(next, progress).GetAwaiter().GetResult();
                Assert(File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(setup1)) && progress.Ticks.Count > 1 &&
                    progress.Ticks.Last() == 100, "download, full digest and progress");
                int beforeCache = site.Requests.Count;
                Assert(UpdateClient.DownloadAsync(next).GetAwaiter().GetResult() == path && site.Requests.Count == beforeCache,
                    "verified local installer reused without a request");
                Assert(path.EndsWith(".lwupdate") && UpdateClient.ReadVerifiedUpdate(next, path).SequenceEqual(File.ReadAllBytes(setup1)),
                    "in-app release cached as data and verified again before use");
                Reject<InvalidDataException>(() => UpdateClient.ReadVerifiedUpdate(next, setup1),
                    "alternate update path blocked");
                File.WriteAllBytes(path, altered);
                Reject<InvalidDataException>(() => UpdateClient.ReadVerifiedUpdate(next, path),
                    "alteration after download blocked before update");
                UpdateClient.DownloadAsync(next).GetAwaiter().GetResult();
                Assert(File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(setup1)), "damaged local cache recovered");
                Publisher.VerifyHostAsync(folder, input.Url, null, CancellationToken.None).GetAwaiter().GetResult();
                Assert(true, "author online verification of the entire installer");
                input.InstallerPath = setup0;
                Reject<InvalidDataException>(() => Publisher.Generate(input, key), "publishing a lower version rejected");
                input.InstallerPath = setup2;
                input.NoticeBody = "";
                input.NoticeTitle = "";
                Publisher.Generate(input, key);
                var newer = UpdateClient.CheckAsync().GetAwaiter().GetResult();
                Assert(newer.HasUpdate && newer.Version == "8.0.2" && !newer.HasNotice, "version-only release and removed notice");
                Reject<InvalidOperationException>(() => UpdateClient.DownloadAsync(next).GetAwaiter().GetResult(),
                    "outdated download request rejected");
                File.WriteAllBytes(bad, Modified(sourceBytes));
                Reject<InvalidDataException>(() => UpdateClient.ImportSource(bad), "failed import leaves trusted source intact");
                Assert(UpdateClient.SourceUrl == site.Url + "feed.json", "active source unchanged");
                Assert(UpdateClient.RestoreDefaultSource() == "" && !UpdateClient.HasImportedSource, "remove subscription");
                Assert(UpdateClient.ReadCached() == null, "no old notice displayed after source removal");
                Reject<InvalidOperationException>(() => UpdateClient.DownloadAsync(newer).GetAwaiter().GetResult(),
                    "inactive source cannot install packages");
                Assert(!Directory.EnumerateFiles(folder).Any(f => f.EndsWith(".pfx") || f.EndsWith(".dpapi")),
                    "hosting directory contains no key material");
            }
        }

        internal static int Main(string[] args)
        {
            try
            {
                root = args[0];
                if (args.Length == 1)
                {
                    using (var key = PublisherCredentials.NewRsa())
                    {
                        PublisherKey.Xml = key.ToXmlString(false);
                        passed += DeliveryTests.Run(key,root);
                        Roundtrip(key);
                        Exercise(key);
                        RequiredPolicy(key);
                    }
                }
                else
                {
                    using (var key = PublisherCredentials.Open(Path.Combine(root, "restored.dpapi"), null))
                        PublisherKey.Xml = key.ToXmlString(false);
                    UpdateClient.DataDirectory = Path.Combine(root, "second-profile");
                    Assert(UpdateClient.IsConfigured && !UpdateClient.HasImportedSource &&
                        UpdateClient.SourceUrl.StartsWith("http://127.0.0.1:", StringComparison.Ordinal),
                        "embedded default signed channel");
                }
                Console.WriteLine("Passed " + passed + " tests.");
                return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
        }
    }
}
