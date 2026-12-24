using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LaoWuCat
{
    // Used only by the author's "本机演练" button. The listener is loopback-only,
    // has a fresh port per run and serves two exact paths for the duration of the test.
    internal sealed class Rehearsal : IDisposable
    {
        private readonly string root = Path.Combine(Path.GetTempPath(), "LaoWuCat-" + Guid.NewGuid().ToString("N"));
        private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
        private readonly Thread server;
        private readonly string website;
        private readonly string sandbox;
        private readonly string url;
        private string package;
        private string downloaded;
        private volatile bool stopping;

        private Rehearsal()
        {
            website = Path.Combine(root, "public");
            sandbox = Path.Combine(root, "client");
            listener.Start();
            url = "http://127.0.0.1:" + ((IPEndPoint)listener.LocalEndpoint).Port + "/";
            server = new Thread(Serve) { IsBackground = true };
        }

        private void Serve()
        {
            while (!stopping)
            {
                try
                {
                    using (var peer = listener.AcceptTcpClient())
                    using (var stream = peer.GetStream())
                    using (var reader = new StreamReader(stream, Encoding.ASCII))
                    {
                        stream.ReadTimeout = stream.WriteTimeout = 3000;
                        string first = reader.ReadLine();
                        string name = null;
                        if (first == "GET /feed.json HTTP/1.1") name = Protocol.ManifestName;
                        if (package != null && first == "GET /" + package + " HTTP/1.1") name = package;
                        if (name == null) continue;
                        for (int i = 0; i < 64; i++) if (String.IsNullOrEmpty(reader.ReadLine())) break;
                        using (var file = File.OpenRead(Path.Combine(website, name)))
                        {
                            byte[] header = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nConnection: close\r\nContent-Length: " +
                                file.Length + "\r\n\r\n");
                            stream.Write(header, 0, header.Length);
                            file.CopyTo(stream);
                        }
                    }
                }
                catch (SocketException) { }
                catch (IOException) { }
                catch (ObjectDisposedException) { return; }
                catch (UnauthorizedAccessException) { return; }
            }
        }

        internal static async Task<UpdateInfo> RunAsync(Publication form, RSA key, IProgress<int> progress,
            CancellationToken cancellation)
        {
            using (var stage = new Rehearsal())
            {
                bool blank = String.IsNullOrWhiteSpace(form.NoticeTitle) && String.IsNullOrWhiteSpace(form.NoticeBody)
                    && String.IsNullOrWhiteSpace(form.InstallerPath) && String.IsNullOrWhiteSpace(form.Notes);
                var request = new Publication {
                    OutputDirectory = stage.website, Url = stage.url, InstallerPath = form.InstallerPath, Notes = form.Notes,
                    NoticeTitle = blank ? "第一封猫咪来信" : form.NoticeTitle,
                    NoticeBody = blank ? "橘猫已收到消息。现在可以在本机演练发布流程了。" : form.NoticeBody
                };
                var intended = Publisher.Generate(request, key);
                if (intended.Version.Length > 0) stage.package = intended.FileName;
                stage.server.Start();
                string previous = UpdateClient.DataDirectory;
                try
                {
                    UpdateClient.DataDirectory = stage.sandbox;
                    UpdateClient.ImportSource(Path.Combine(stage.website, Protocol.SourceFileName));
                    UpdateInfo actual = await UpdateClient.CheckAsync(cancellation).ConfigureAwait(false);
                    if (intended.NoticeId != actual.NoticeId || intended.ReleaseId != actual.ReleaseId)
                        throw new InvalidDataException("本机接收到的消息与预期不一致。");
                    if (actual.HasUpdate)
                        stage.downloaded = await UpdateClient.DownloadAsync(actual, progress, cancellation).ConfigureAwait(false);
                    else if (actual.Version.Length > 0)
                        await Publisher.VerifyHostAsync(stage.website, stage.url, progress, cancellation).ConfigureAwait(false);
                    return actual;
                }
                finally { UpdateClient.DataDirectory = previous; }
            }
        }

        public void Dispose()
        {
            stopping = true;
            listener.Stop();
            if (server.IsAlive) server.Join(3500);
            Protocol.TryRemove(Path.Combine(sandbox, Protocol.SourceFileName));
            Protocol.TryRemove(Path.Combine(website, Protocol.SourceFileName));
            Protocol.TryRemove(Path.Combine(website, Protocol.ManifestName));
            Protocol.TryRemove(Path.Combine(sandbox, Protocol.HashText(url + Protocol.ManifestName).Substring(0, 24) + ".json"));
            if (package != null) Protocol.TryRemove(Path.Combine(website, package));
            if (downloaded != null && Path.GetFullPath(downloaded).StartsWith(sandbox + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase)) Protocol.TryRemove(downloaded);
            string downloads = Path.Combine(sandbox, "Downloads");
            if (Directory.Exists(downloads))
            {
                foreach (var subfolder in Directory.EnumerateDirectories(downloads))
                    RemoveIfEmpty(subfolder);
                RemoveIfEmpty(downloads);
            }
            foreach (string directory in new[] { sandbox, website, root })
                RemoveIfEmpty(directory);
        }

        private static void RemoveIfEmpty(string directory)
        {
            try { if (Directory.Exists(directory)) Directory.Delete(directory, false); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
