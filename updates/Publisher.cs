// Author-only. Signing and publication never run in the desktop client.
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace LaoWuCat
{
    internal sealed class Publication
    {
        public string OutputDirectory { get; set; }
        public string Url { get; set; }
        public string InstallerPath { get; set; }
        // Omission preserves this version's policy; a new version is optional by default.
        public bool? Required { get; set; }
        public string Notes { get; set; }
        public string NoticeTitle { get; set; }
        public string NoticeBody { get; set; }
    }

    internal static class Publisher
    {
        internal static string ReadVersion(string path)
        {
            if (!File.Exists(path) || !Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("请选择「老吴的猫」安装程序。");
            var file = FileVersionInfo.GetVersionInfo(path);
            if (file.ProductName != "老吴的猫" || file.FileDescription != "老吴的猫安装程序" ||
                !String.Equals(file.OriginalFilename, "LaoWuCatSetup.exe", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("请选择 LaoWuCat-Setup 安装程序，请勿选择桌宠主程序或卸载器。");
            var name = AssemblyName.GetAssemblyName(path);
            if (name.Name != "LaoWuCatSetup" || name.Version == null || name.Version.Revision > 0 ||
                name.Version.Major < 8 || name.Version.Major != file.FileMajorPart ||
                name.Version.Minor != file.FileMinorPart || name.Version.Build != file.FileBuildPart)
                throw new InvalidDataException("安装包版本不一致，请用本项目的构建脚本生成三段式版本。");
            return name.Version.ToString(3);
        }

        internal static byte[] Sign(SignedPayload value, RSA key)
        {
            Protocol.Validate(value, value.Kind, value.Url);
            var serializer = Protocol.Serializer();
            byte[] raw = Protocol.Utf8.GetBytes(serializer.Serialize(value));
            byte[] signature = key.SignData(raw, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            var envelope = new SignedEnvelope {
                Payload = Convert.ToBase64String(raw),
                Signature = Convert.ToBase64String(signature)
            };
            byte[] encoded = Protocol.Utf8.GetBytes(serializer.Serialize(envelope));
            Protocol.Verify(encoded, value.Kind, value.Url);
            return encoded;
        }

        internal static SignedPayload Existing(string directory)
        {
            string file = Path.Combine(directory, Protocol.ManifestName);
            if (!File.Exists(file)) return null;
            return Protocol.Verify(Protocol.ReadSmall(file, Protocol.ManifestLimit), Protocol.FeedKind, null);
        }

        private static string Clean(string text)
        {
            return (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Trim();
        }

        private static void ValidateDirectory(string directory)
        {
            if (!Directory.Exists(directory)) return;
            // The directory is intended for public hosting. Avoid mixing the result with
            // backup files, source trees or unrelated documents.
            foreach (string item in Directory.EnumerateFileSystemEntries(directory))
            {
                string name = Path.GetFileName(item);
                if ((File.GetAttributes(item) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0 ||
                    !(name == Protocol.SourceFileName || name == Protocol.ManifestName || name == Protocol.DeltaName ||
                    Regex.IsMatch(name, @"\ALaoWuCat-Setup-[0-9]{1,5}\.[0-9]{1,5}\.[0-9]{1,5}\.exe\z")))
                    throw new InvalidOperationException("发布目录里有其他文件。请使用专用空目录，以免把私有文件上传。");
            }
        }

        internal static UpdateInfo Generate(Publication input)
        {
            using (var key = PublisherCredentials.Open(PublisherCredentials.KeyPath, PublisherKey.Xml))
                return Generate(input, key);
        }

        internal static UpdateInfo Generate(Publication input, RSA key)
        {
            string url = Protocol.NormalizeUrl(input.Url);
            if (String.IsNullOrWhiteSpace(input.OutputDirectory))
                throw new InvalidOperationException("请指定一处专用发布目录。");
            string folder = Path.GetFullPath(input.OutputDirectory);
            if (folder.Length > 195)
                throw new InvalidOperationException("目录路径太长，请选择更短的路径。");
            ValidateDirectory(folder);
            var previous = Existing(folder);
            string sourcePath = Path.Combine(folder, Protocol.SourceFileName);
            SignedPayload existingSource = File.Exists(sourcePath)
                ? Protocol.Verify(Protocol.ReadSmall(sourcePath, Protocol.SourceLimit), Protocol.SourceKind, null) : null;
            if ((existingSource != null && existingSource.Url != url) || (previous != null && previous.Url != url))
                throw new InvalidOperationException("此目录已用于另一个更新地址，请为新地址选择空目录。");
            string title = Clean(input.NoticeTitle ?? (previous == null ? null : previous.NoticeTitle));
            string body = Clean(input.NoticeBody ?? (previous == null ? null : previous.NoticeBody));
            if ((title.Length == 0) != (body.Length == 0))
                throw new InvalidOperationException("公告标题和正文需要同时填写，也可以一起留空。");

            var feed = new SignedPayload {
                Kind = Protocol.FeedKind,
                Url = url,
                Issued = Math.Max(DateTime.UtcNow.Ticks, previous == null ? 0 : previous.Issued + 1),
                NoticeTitle = title, NoticeBody = body
            };
            if (title.Length > 0)
                feed.NoticeId = previous != null && previous.NoticeTitle == title && previous.NoticeBody == body
                    ? previous.NoticeId : Guid.NewGuid().ToString("N");

            string candidate = input.InstallerPath;
            if (String.IsNullOrWhiteSpace(candidate) && previous != null && !String.IsNullOrEmpty(previous.Version))
            {
                candidate = Path.Combine(folder, Protocol.PackageName(previous.Version));
                if (!File.Exists(candidate))
                    throw new InvalidOperationException("上次的安装包缺失，请重新选择该安装包或更高版本。");
            }

            byte[] delta = null;
            string temp = null, package = null;
            try
            {
                if (!String.IsNullOrWhiteSpace(candidate))
                {
                    candidate = Path.GetFullPath(candidate);
                    using (var inputFile = new FileStream(candidate, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        if (inputFile.Length <= 0 || inputFile.Length > Protocol.SetupLimit)
                            throw new InvalidDataException("安装程序大小需要在 512 MB 以内。");
                        feed.Version = ReadVersion(candidate);
                        feed.Size = inputFile.Length;
                        feed.Sha256 = Protocol.Hash(inputFile);
                        if(url==Protocol.PublicFeed){
                            AtlasBlock.Describe(inputFile,feed);
                            delta=AtlasBlock.Pack(inputFile,feed);
                        }
                        package = Path.Combine(folder, Protocol.PackageName(feed.Version));
                        if (File.Exists(package))
                        {
                            using (var stored = File.OpenRead(package))
                                if (stored.Length != feed.Size || Protocol.Hash(stored) != feed.Sha256)
                                    throw new InvalidOperationException("目录中已有同版本的不同安装包，请提升版本号后重建。");
                        }
                        else
                        {
                            Directory.CreateDirectory(folder);
                            temp = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
                            inputFile.Position = 0;
                            using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                            {
                                inputFile.CopyTo(output);
                                output.Flush(true);
                            }
                        }
                    }
                }
                bool sameVersion = previous != null && previous.Version == feed.Version;
                feed.Required = input.Required ?? (sameVersion && previous.Required);
                feed.Notes = Clean(input.Notes ?? (sameVersion ? previous.Notes : null));
                if (String.IsNullOrEmpty(feed.Version) && !String.IsNullOrEmpty(feed.Notes))
                    throw new InvalidOperationException("填写了版本说明，请先选择安装包。只发公告时请清空版本说明。");
                if (previous != null) Protocol.RejectRollback(previous, feed);
                byte[] manifest = Sign(feed, key);
                byte[] source = existingSource == null ? Sign(new SignedPayload {
                    Kind = Protocol.SourceKind, Url = url, Issued = feed.Issued
                }, key) : null;
                var info = new UpdateInfo(feed);
                if (temp != null)
                {
                    using (var staged = File.OpenRead(temp)) UpdateClient.VerifyPackage(staged, info);
                    File.Move(temp, package);
                }
                if (source != null) Protocol.WriteAtomic(sourcePath, source);
                if (delta != null) Protocol.WriteAtomic(Path.Combine(folder, Protocol.DeltaName), delta);
                Protocol.WriteAtomic(Path.Combine(folder, Protocol.ManifestName), manifest);
                return info;
            }
            finally { if (temp != null) Protocol.TryRemove(temp); }
        }

        // Optional author check. No installation, no import into the user's running desktop pet.
        internal static async Task<UpdateInfo> VerifyHostAsync(string directory, string address,
            IProgress<int> progress, CancellationToken cancellation)
        {
            var local = Existing(directory);
            if (local == null) throw new InvalidOperationException("请先生成发布文件，再上传并核对。");
            if (Protocol.NormalizeUrl(address) != local.Url)
                throw new InvalidOperationException("地址和已生成的文件不一致，请核实后再试。");
            byte[] remote = await UpdateClient.FetchManifestAsync(local.Url, cancellation).ConfigureAwait(false);
            var payload = Protocol.Verify(remote, Protocol.FeedKind, local.Url);
            var serializer = Protocol.Serializer();
            if (serializer.Serialize(local) != serializer.Serialize(payload))
                throw new InvalidOperationException("线上清单与本地不同。请核对上传位置或刷新缓存后重试。");
            var info = new UpdateInfo(payload);
            if (info.Version.Length > 0)
            {
                if(info.DeltaSize>0)
                    await UpdateClient.VerifyPublishedDeltaAsync(info,cancellation).ConfigureAwait(false);
                string output = Path.Combine(Path.GetTempPath(), "LaoWuCat-" + Guid.NewGuid().ToString("N") + ".tmp");
                try { await UpdateClient.FetchPackageAsync(info, output, progress, cancellation, null, true).ConfigureAwait(false); }
                finally { Protocol.TryRemove(output); }
            }
            if (progress != null) progress.Report(100);
            return info;
        }
    }
}
