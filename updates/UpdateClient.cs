// Compiled into the desktop client and the author's separate release tool.
// Only GETs to the signed site or its pinned GitHub distribution endpoints.
// No input data, device ID, username or local configuration is sent.
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    public sealed class UpdateInfo
    {
        public string Version { get; private set; }
        public string Notes { get; private set; }
        public long SizeBytes { get; private set; }
        public string NoticeId { get; private set; }
        public string NoticeTitle { get; private set; }
        public string NoticeBody { get; private set; }
        public bool HasUpdate { get; private set; }
        public bool IsRequired { get; private set; }
        public bool HasNotice { get { return NoticeId.Length > 0; } }
        public string ReleaseId { get; private set; }
        public string Sha256 { get; private set; }
        public DateTime PublishedUtc { get; private set; }
        internal string FeedUrl { get; private set; }
        internal bool PublishedRequired { get; private set; }
        internal long AtlasOffset { get; private set; }
        internal long AtlasSize { get; private set; }
        internal string AtlasSha256 { get; private set; }
        internal long DeltaSize { get; private set; }
        internal string DeltaSha256 { get; private set; }
        internal long ChangeBytes { get { return SizeBytes-AtlasSize; } }
        internal string FileName { get { return Protocol.PackageName(Version); } }

        internal UpdateInfo(SignedPayload payload) : this(payload, false) { }

        // A package descriptor alone cannot opt in. The subscription reader
        // verifies the embedded channel as well as the signed feed.
        internal UpdateInfo(SignedPayload payload, bool builtIn)
        {
            FeedUrl = payload.Url;
            if (FeedUrl == Protocol.PublicFeed) {
                AtlasOffset = payload.AtlasOffset;
                AtlasSize = payload.AtlasSize;
                AtlasSha256 = payload.AtlasSha256;
                DeltaSize = payload.DeltaSize;
                DeltaSha256 = payload.DeltaSha256;
            }
            Version = payload.Version ?? "";
            Notes = payload.Notes ?? "";
            SizeBytes = payload.Size;
            Sha256 = payload.Sha256 ?? "";
            NoticeId = payload.NoticeId ?? "";
            NoticeTitle = payload.NoticeTitle ?? "";
            NoticeBody = payload.NoticeBody ?? "";
            PublishedUtc = new DateTime(payload.Issued, DateTimeKind.Utc);
            HasUpdate = Version.Length > 0 && new System.Version(Version) > new System.Version(UpdateClient.CurrentVersion);
            PublishedRequired = payload.Required;
            IsRequired = HasUpdate && builtIn && PublishedRequired &&
                payload.Kind == Protocol.FeedKind && FeedUrl == Protocol.PublicFeed;
            ReleaseId = Version.Length == 0 ? "" : Version + "-" + Sha256.Substring(0, 12);
        }
    }

    internal sealed class SignedEnvelope
    {
        public string Payload { get; set; }
        public string Signature { get; set; }
    }

    internal sealed class SignedPayload
    {
        public string Kind { get; set; }
        public string Url { get; set; }
        public long Issued { get; set; }
        public string Version { get; set; }
        public long Size { get; set; }
        // Optional in v1. Older clients ignore these fields and verify the full file.
        public bool Required { get; set; }
        public long AtlasOffset { get; set; }
        public long AtlasSize { get; set; }
        public string AtlasSha256 { get; set; }
        public long DeltaSize { get; set; }
        public string DeltaSha256 { get; set; }
        public string Sha256 { get; set; }
        public string Notes { get; set; }
        public string NoticeId { get; set; }
        public string NoticeTitle { get; set; }
        public string NoticeBody { get; set; }
    }

    internal static class Protocol
    {
        internal const string SourceKind = "LaoWuCat.source.v1";
        internal const string FeedKind = "LaoWuCat.feed.v1";
        internal const string SourceFileName = "LaoWuCat.lwsource";
        internal const string DeltaName = "update.lwdelta";
        internal const int DeltaLimit = 8 * 1024 * 1024;
        internal const string ManifestName = "feed.json";
        internal const string PublicFeed = "https://hsz369.github.io/LaoWuCat-Updates/feed.json";
        internal const string RawFeed = "https://raw.githubusercontent.com/HSZ369/LaoWuCat-Updates/main/feed.json";
        internal const string ApiRepo = "https://api.github.com/repos/HSZ369/LaoWuCat-Updates";
        internal const string ApiFeed = ApiRepo + "/contents/feed.json?ref=main";
        internal const string Repo = "https://github.com/HSZ369/LaoWuCat-Updates";
        internal const int SourceLimit = 16384;
        internal const int ManifestLimit = 65536;
        internal const long SetupLimit = 512L * 1024 * 1024;
        internal const int TitleLimit = 50, BodyLimit = 800, NotesLimit = 1000;
        internal static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        internal static string PackageName(string version) { return "LaoWuCat-Setup-" + version + ".exe"; }
        internal static Uri PackageUri(string feedUrl, string version)
        {
            if (!IsVersion(version)) throw new InvalidDataException("安装包版本格式错误。");
            if (feedUrl == PublicFeed)
                return new Uri(Repo + "/releases/download/v" + version + "/" + PackageName(version));
            return new Uri(new Uri(feedUrl), PackageName(version));
        }

        // GitHub sends a short-lived, signed asset URL. Accept a single redirect
        // only from our versioned release and only to this repository's asset path.
        internal static bool AllowedAsset(Uri uri)
        {
            if (uri == null || !uri.IsAbsoluteUri || uri.Scheme != Uri.UriSchemeHttps ||
                !uri.IsDefaultPort || uri.UserInfo.Length > 0 || uri.Fragment.Length > 0) return false;
            return (uri.Host == "release-assets.githubusercontent.com" ||
                    uri.Host == "objects.githubusercontent.com" ||
                    uri.Host == "github-releases.githubusercontent.com") &&
                uri.AbsolutePath.StartsWith("/github-production-release-asset/1508564460/", StringComparison.Ordinal);
        }
        internal static string Hex(byte[] bytes) { return BitConverter.ToString(bytes).Replace("-", ""); }

        internal static string Hash(Stream input)
        {
            using (var hash = SHA256.Create()) return Hex(hash.ComputeHash(input));
        }

        internal static string HashText(string text)
        {
            using (var hash = SHA256.Create()) return Hex(hash.ComputeHash(Utf8.GetBytes(text)));
        }

        internal static bool IsLocal(Uri uri)
        {
            return uri.Host == "127.0.0.1" || uri.Host == "[::1]";
        }

        internal static string NormalizeUrl(string address)
        {
            Uri uri;
            address = (address ?? "").Trim();
            if (address.Length == 0 || address.Length > 1024 || address.IndexOfAny(
                new[] { '\\', '\r', '\n', '\t', '#', '?' }) >= 0 ||
                !Uri.TryCreate(address, UriKind.Absolute, out uri) || uri.UserInfo.Length != 0 ||
                (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && IsLocal(uri))))
                throw new InvalidDataException("请填 HTTPS 目录直链，不含账号、参数或片段。本机测试可用 http://127.0.0.1:端口/。");
            string url = uri.AbsoluteUri;
            if (url.EndsWith("/" + ManifestName, StringComparison.Ordinal)) return url;
            return url.TrimEnd('/') + "/" + ManifestName;
        }

        internal static bool IsVersion(string version)
        {
            return Regex.IsMatch(version ?? "", @"\A(0|[1-9][0-9]{0,4})\.(0|[1-9][0-9]{0,4})\.(0|[1-9][0-9]{0,4})\z",
                RegexOptions.CultureInvariant);
        }

        private static void CheckText(string value, int length, bool multiline)
        {
            if (value == null) return;
            if (value.Length > length)
                throw new InvalidDataException("内容太长，请缩短公告或更新说明。");
            foreach (char c in value)
                if ((Char.IsControl(c) && !(multiline && (c == '\r' || c == '\n'))) ||
                    (c >= '\u202A' && c <= '\u202E') || (c >= '\u2066' && c <= '\u2069'))
                    throw new InvalidDataException("内容有异常控制字符，请使用纯文本。");
        }

        internal static void Validate(SignedPayload value, string kind, string expectedUrl)
        {
            if (value == null || value.Kind != kind || NormalizeUrl(value.Url) != value.Url ||
                (expectedUrl != null && value.Url != expectedUrl))
                throw new InvalidDataException("发布文件与当前更新源不匹配。");
            if (value.Issued < new DateTime(2020, 1, 1).Ticks || value.Issued > DateTime.UtcNow.AddDays(1).Ticks)
                throw new InvalidDataException("发布时间异常，请核对系统日期。");
            if (value.Required && (kind != FeedKind || value.Url != PublicFeed || String.IsNullOrEmpty(value.Version)))
                throw new InvalidDataException("仅官方更新源的安装包可以设为必须更新。");
            if (kind == SourceKind) return;
            if (String.IsNullOrEmpty(value.Version))
            {
                if (value.Size != 0 || !String.IsNullOrEmpty(value.Sha256) || !String.IsNullOrEmpty(value.Notes))
                    throw new InvalidDataException("版本信息不完整。");
            }
            else if (!IsVersion(value.Version) || value.Size <= 0 || value.Size > SetupLimit ||
                !Regex.IsMatch(value.Sha256 ?? "", @"\A[A-F0-9]{64}\z"))
                throw new InvalidDataException("版本、文件大小或安装包摘要异常。");
            if (value.AtlasOffset != 0 || value.AtlasSize != 0 || !String.IsNullOrEmpty(value.AtlasSha256)) {
                if (value.Url != PublicFeed || value.AtlasOffset < 1 || value.AtlasOffset >= value.Size ||
                    value.AtlasSize < AtlasBlock.MinSpan || value.AtlasSize >= value.Size-value.AtlasOffset ||
                    !Regex.IsMatch(value.AtlasSha256 ?? "", @"\A[A-F0-9]{64}\z"))
                    throw new InvalidDataException("更新包中的素材范围不正确。");
            }
            if (value.DeltaSize != 0 || !String.IsNullOrEmpty(value.DeltaSha256)) {
                if (value.AtlasSize < AtlasBlock.MinSpan || value.Size - value.AtlasSize > DeltaLimit ||
                    value.DeltaSize <= 0 || value.DeltaSize > DeltaLimit ||
                    !Regex.IsMatch(value.DeltaSha256 ?? "", @"\A[A-F0-9]{64}\z"))
                    throw new InvalidDataException("增量文件信息不正确。");
            }
            if (String.IsNullOrEmpty(value.NoticeId))
            {
                if (!String.IsNullOrEmpty(value.NoticeTitle) || !String.IsNullOrEmpty(value.NoticeBody))
                    throw new InvalidDataException("公告缺少编号。");
                if (String.IsNullOrEmpty(value.Version))
                    throw new InvalidDataException("请至少提供一个安装包或一条公告。");
            }
            else if (!Regex.IsMatch(value.NoticeId, @"\A[a-f0-9]{32}\z") ||
                String.IsNullOrWhiteSpace(value.NoticeTitle) || String.IsNullOrWhiteSpace(value.NoticeBody))
                throw new InvalidDataException("请同时填写公告标题和正文。");
            CheckText(value.NoticeTitle, TitleLimit, false);
            CheckText(value.NoticeBody, BodyLimit, true);
            CheckText(value.Notes, NotesLimit, true);
        }

        internal static JavaScriptSerializer Serializer()
        {
            return new JavaScriptSerializer { MaxJsonLength = ManifestLimit, RecursionLimit = 5 };
        }

        internal static SignedPayload Verify(byte[] data, string kind, string expectedUrl)
        {
            try
            {
                int limit = kind == SourceKind ? SourceLimit : ManifestLimit;
                if (data == null || data.Length == 0 || data.Length > limit)
                    throw new InvalidDataException("发布文件过大或为空。");
                var serializer = Serializer();
                var envelope = serializer.Deserialize<SignedEnvelope>(Utf8.GetString(data).TrimStart('\uFEFF'));
                if (envelope == null || String.IsNullOrEmpty(envelope.Payload) || String.IsNullOrEmpty(envelope.Signature))
                    throw new InvalidDataException("发布文件缺少签名。");
                byte[] body = Convert.FromBase64String(envelope.Payload);
                byte[] signature = Convert.FromBase64String(envelope.Signature);
                var parameters = new CspParameters(24) { Flags = CspProviderFlags.CreateEphemeralKey };
                using (var key = new RSACryptoServiceProvider(parameters))
                {
                    key.PersistKeyInCsp = false;
                    key.FromXmlString(PublisherKey.Xml);
                    if (signature.Length != key.KeySize / 8 || !key.VerifyData(body, "SHA256", signature))
                        throw new InvalidDataException("作者签名验证失败，已拒绝该文件。");
                }
                var result = serializer.Deserialize<SignedPayload>(Utf8.GetString(body));
                Validate(result, kind, expectedUrl);
                return result;
            }
            catch (InvalidDataException) { throw; }
            catch (Exception ex)
            {
                throw new InvalidDataException("发布文件格式或签名无效，请使用作者发布工具生成的原文件。", ex);
            }
        }

        internal static byte[] ReadSmall(Stream stream, int limit)
        {
            if (stream.Length <= 0 || stream.Length > limit)
                throw new InvalidDataException("发布文件过大或为空。");
            var data = new byte[(int)stream.Length];
            int offset = 0;
            while (offset < data.Length)
            {
                int count = stream.Read(data, offset, data.Length - offset);
                if (count <= 0) throw new InvalidDataException("发布文件读取不完整。");
                offset += count;
            }
            return data;
        }

        internal static byte[] ReadSmall(string path, int limit)
        {
            using (var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                return ReadSmall(input, limit);
        }

        internal static void Commit(string temp, string file)
        {
            if (File.Exists(file)) File.Replace(temp, file, null);
            else File.Move(temp, file);
        }

        internal static void WriteAtomic(string path, byte[] bytes)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    output.Write(bytes, 0, bytes.Length);
                    output.Flush(true);
                }
                Commit(temp, path);
            }
            finally { TryRemove(temp); }
        }

        internal static void TryRemove(string path)
        {
            try { File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        internal static void RejectRollback(SignedPayload previous, SignedPayload next)
        {
            if (next.Issued < previous.Issued)
                throw new InvalidDataException("服务器返回了较早的清单，请刷新托管缓存后再试。");
            if (next.Issued == previous.Issued && previous.Required != next.Required)
                throw new InvalidDataException("更新要求有变，请发布签发时间更晚的清单。");
            if (String.IsNullOrEmpty(previous.Version)) return;
            if (String.IsNullOrEmpty(next.Version) || new Version(next.Version) < new Version(previous.Version))
                throw new InvalidDataException("清单中的版本已回退。发布公告时请保留现有安装包。");
            if (previous.Version == next.Version && (previous.Sha256 != next.Sha256 || previous.Size != next.Size))
                throw new InvalidDataException("同一版本对应了不同安装包，请提高版本号再发布。");
        }
    }

    public static partial class UpdateClient
    {
        // The host can point the entire subsystem at an isolated test profile before first use.
        internal static string DataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LaoWuCat", "Updates");
        private const string DefaultResource = "LaoWuCat.Default.lwsource";
        private static readonly object Gate = new object();
        private static readonly SemaphoreSlim DownloadGate = new SemaphoreSlim(1, 1);
        private static string SourcePath { get { return Path.Combine(DataDirectory, Protocol.SourceFileName); } }

        public static string CurrentVersion
        {
            get
            {
                Version version = typeof(UpdateClient).Assembly.GetName().Version;
                return version == null || version.Major <= 0 ? "8.0.0" : version.ToString(3);
            }
        }

        private static string LoadSource(bool useImported)
        {
            lock (Gate)
            {
                byte[] bytes;
                if (useImported && File.Exists(SourcePath)) bytes = Protocol.ReadSmall(SourcePath, Protocol.SourceLimit);
                else
                {
                    using (Stream embedded = typeof(UpdateClient).Assembly.GetManifestResourceStream(DefaultResource))
                    {
                        if (embedded == null) return "";
                        bytes = Protocol.ReadSmall(embedded, Protocol.SourceLimit);
                    }
                }
                return Protocol.Verify(bytes, Protocol.SourceKind, null).Url;
            }
        }

        public static string SourceUrl
        {
            get { try { return LoadSource(true); } catch (Exception) { return ""; } }
        }

        public static bool IsConfigured { get { return SourceUrl.Length > 0; } }
        public static bool HasImportedSource { get { return File.Exists(SourcePath); } }

        public static string ImportSource(string path)
        {
            if (!String.Equals(Path.GetExtension(path), ".lwsource", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("请选择作者提供的 .lwsource 更新源文件。");
            byte[] bytes = Protocol.ReadSmall(path, Protocol.SourceLimit);
            SignedPayload source = Protocol.Verify(bytes, Protocol.SourceKind, null);
            lock (Gate) Protocol.WriteAtomic(SourcePath, bytes);
            return source.Url;
        }

        public static string RestoreDefaultSource()
        {
            lock (Gate)
            {
                string original = LoadSource(false);
                if (File.Exists(SourcePath)) File.Delete(SourcePath);
                return original;
            }
        }

        private static string FeedCache(string url)
        {
            return Path.Combine(DataDirectory, Protocol.HashText(url).Substring(0, 24) + ".json");
        }

        private static SignedPayload ReadCacheFile(string source)
        {
            string cache = FeedCache(source);
            if (!File.Exists(cache)) return null;
            try { return Protocol.Verify(Protocol.ReadSmall(cache, Protocol.ManifestLimit), Protocol.FeedKind, source); }
            catch (InvalidDataException) { return null; }
            catch (FileNotFoundException) { return null; }
        }

        private static bool HasBuiltInPublicSource()
        {
            // Importing the same signed URL must work for early subscribers.
            // An import alone cannot grant this capability to another build.
            try { return LoadSource(false) == Protocol.PublicFeed; }
            catch (InvalidDataException) { return false; }
        }

        private static UpdateInfo FromVerifiedFeed(SignedPayload value)
        {
            return new UpdateInfo(value, value.Required && value.Url == Protocol.PublicFeed && HasBuiltInPublicSource());
        }

        // An offline read never initiates a request, and never returns unverified text.
        public static UpdateInfo ReadCached()
        {
            lock (Gate)
            {
                try
                {
                    string source = LoadSource(true);
                    if (source.Length == 0) return null;
                    var value = ReadCacheFile(source);
                    return value == null ? null : FromVerifiedFeed(value);
                }
                catch (Exception) { return null; }
            }
        }

        private static HttpClient MakeHttpClient(bool local)
        {
            var handler = new HttpClientHandler {
                AllowAutoRedirect = false,
                UseCookies = false,
                UseDefaultCredentials = false,
                UseProxy = !local,
                // Older .NET host processes can default to SSL 3.0 and TLS 1.0.
                // Keep OS negotiation on modern hosts. Support GitHub with TLS 1.2
                // even if the updater was invoked by a legacy host process.
                SslProtocols = ServicePointManager.SecurityProtocol == SecurityProtocolType.SystemDefault
                    ? System.Security.Authentication.SslProtocols.None
                    : System.Security.Authentication.SslProtocols.Tls12
            };
            var client = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
            client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue { NoCache = true, NoStore = true };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("LaoWuCat");
            return client;
        }

        private static readonly Lazy<HttpClient> PublicHttp = new Lazy<HttpClient>(() => MakeHttpClient(false));
        private static readonly Lazy<HttpClient> LocalHttp = new Lazy<HttpClient>(() => MakeHttpClient(true));

        private static async Task<HttpResponseMessage> RequestAsync(HttpClient client, Uri uri, string accept,
            long offset, long count, CancellationToken token)
        {
            using (var request=new HttpRequestMessage(HttpMethod.Get,uri)) {
                if (accept!=null) request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(accept));
                if (offset>=0) request.Headers.Range=new RangeHeaderValue(offset,checked(offset+count-1));
                return await client.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,token).ConfigureAwait(false);
            }
        }

        private static async Task<HttpResponseMessage> OpenAsync(HttpClient client, Uri uri, bool githubRelease,
            string accept,long offset,long count,CancellationToken token)
        {
            var response=await RequestAsync(client,uri,accept,offset,count,token).ConfigureAwait(false);
            if (!githubRelease || (response.StatusCode != HttpStatusCode.Found && (int)response.StatusCode != 307))
                return response;
            Uri link;
            using (response) link = response.Headers.Location;
            if (!Protocol.AllowedAsset(link))
                throw new InvalidDataException("安装包没有指向本项目的 GitHub 下载地址，已停止下载。");
            return await RequestAsync(client,link,null,offset,count,token).ConfigureAwait(false);
        }

        // Keep the reason when switching routes. A later generic transport
        // failure should not hide a more specific reply or a bad signature.
        enum Fault { Network, Service, Timeout, Missing, Rejected, Integrity, Stale, Local }
        sealed class TransferFailure : IOException
        {
            internal readonly Fault Reason;
            internal TransferFailure(Fault reason,string message,Exception inner=null) : base(message,inner)
            {
                Reason=reason;
            }
        }

        static string StorageIssue(Exception ex)
        {
            for(var e=ex;e!=null;e=e.InnerException){
                var failure=e as TransferFailure;
                if(failure!=null)return failure.Reason==Fault.Local?failure.Message:null;
                if(e is UnauthorizedAccessException||e is System.Security.SecurityException)
                    return "没有更新目录的写入权限，请联系管理员检查当前账户权限。";
                if(!(e is IOException)||(e.HResult & unchecked((int)0xffff0000))!=unchecked((int)0x80070000))continue;
                switch(e.HResult & 0xffff){
                    case 39: case 112: case 1295:
                        return "更新目录所在磁盘的可用空间或配额不足，请清理后重试。";
                    case 5: case 19:
                        return "更新目录不可写，请联系管理员检查当前账户权限。";
                    case 32: case 33:
                        return "更新文件正在被占用，请稍后重试。";
                }
            }
            return null;
        }

        internal static string DescribeFailure(Exception ex)
        {
            if(ex==null)return "无法确认更新状态，请重新检查更新。";
            var aggregate=ex as AggregateException;
            if(aggregate!=null){
                var errors=aggregate.Flatten().InnerExceptions;
                return DescribeFailure(errors.Count==0?null:errors[0]);
            }
            string storage=StorageIssue(ex);
            if(storage!=null)return storage;
            if(ex is OperationCanceledException)return "已取消本次更新。";
            if(ex is TimeoutException)return "连接超时，请在网络稳定后重试。";
            if(ex is HttpRequestException||ex is WebException||ex is SocketException)
                return TransportIssue(ex,false).Message;
            return ex.Message;
        }

        static TransferFailure TransportIssue(Exception ex,bool expired)
        {
            for(var e=ex;e!=null;e=e.InnerException){
                var web=e as WebException;
                var socket=e as SocketException;
                if(e is System.Security.Authentication.AuthenticationException||
                    (web!=null&&(web.Status==WebExceptionStatus.SecureChannelFailure||web.Status==WebExceptionStatus.TrustFailure)))
                    return new TransferFailure(Fault.Rejected,"无法验证 HTTPS 连接，请核对系统日期或联系网络管理员。",ex);
                if(web!=null&&web.Status==WebExceptionStatus.ProxyNameResolutionFailure)
                    return new TransferFailure(Fault.Rejected,"无法连接系统代理，请联系网络管理员。",ex);
                if(web!=null&&web.Status==WebExceptionStatus.NameResolutionFailure||
                    socket!=null&&socket.SocketErrorCode==SocketError.HostNotFound)
                    return new TransferFailure(Fault.Network,"无法解析更新站域名，请检查网络或联系网络管理员。",ex);
                if(socket!=null&&socket.SocketErrorCode==SocketError.AccessDenied)
                    return new TransferFailure(Fault.Rejected,"系统拒绝了网络连接，请联系网络管理员。",ex);
                if(e is TimeoutException||e is OperationCanceledException||web!=null&&web.Status==WebExceptionStatus.Timeout||
                    socket!=null&&socket.SocketErrorCode==SocketError.TimedOut)
                    expired=true;
            }
            return expired?new TransferFailure(Fault.Timeout,"连接超时，请在网络稳定后重试。",ex):
                new TransferFailure(Fault.Network,"无法连接更新服务或下载已中断，请检查网络后重试。",ex);
        }

        static Exception HttpFailure(int code,bool binary,bool official)
        {
            var kind=Fault.Service;
            string subject=binary?"更新文件":"版本信息";
            string message;
            switch(code){
                case 404: case 410:
                    kind=Fault.Missing;message="找不到"+subject+"，请重新检查更新，待发布同步后重试。";break;
                case 401: case 403:
                    kind=Fault.Rejected;message="更新请求被拒绝，请稍后重试或联系网络管理员。";break;
                case 407:
                    kind=Fault.Rejected;message="系统代理要求身份验证，请联系网络管理员。";break;
                case 408: case 504:
                    kind=Fault.Timeout;message="更新服务响应超时，请稍后重试。";break;
                case 429:
                    message="更新请求过于频繁，请稍后重试。";break;
                default:
                    message="更新服务暂时不可用，请稍后重试。";break;
            }
            message="HTTP "+code+" · "+message;
            // Keep the established contract for imported HTTPS channels.
            if(!official)return new InvalidDataException(message);
            return new TransferFailure(kind,message);
        }

        private static async Task ReceiveAsync(Uri uri, Stream output, long limit, bool exactSize,
            IProgress<int> progress, CancellationToken cancellation, bool githubRelease = false,
            string accept=null,long offset=-1,long fullSize=0,HttpClient via=null)
        {
            // Only binary transfers pinned to the official signed release
            // support continuation. Never carry a prefix across downloads.
            bool resumable=via!=null&&exactSize&&output.CanSeek;
            long initial=resumable?output.Position:0;
            try {
                await ReceiveOnceAsync(uri,output,limit,exactSize,progress,cancellation,githubRelease,
                    accept,offset,fullSize,via).ConfigureAwait(false);
                return;
            }catch(TransferFailure ex){
                cancellation.ThrowIfCancellationRequested();
                if(!resumable||(ex.Reason!=Fault.Network&&ex.Reason!=Fault.Timeout)||
                    output.Position<=initial||output.Position-initial>=limit)throw;
            }
            // Retry once from the exact byte written. Re-open the original
            // endpoint to obtain a fresh signed redirect, never a cached URL.
            long done=output.Position-initial;
            long from=(offset<0?0:offset)+done;
            cancellation.ThrowIfCancellationRequested();
            await ReceiveOnceAsync(uri,output,limit-done,true,new SegmentProgress(progress,done,limit-done,limit),
                cancellation,githubRelease,accept,from,offset<0?limit:fullSize,via).ConfigureAwait(false);
        }

        private static async Task ReceiveOnceAsync(Uri uri,Stream output,long limit,bool exactSize,
            IProgress<int> progress,CancellationToken cancellation,bool githubRelease,
            string accept,long offset,long fullSize,HttpClient via)
        {
            bool local = Protocol.IsLocal(uri);
            if (uri.Scheme != Uri.UriSchemeHttps && !(local && uri.Scheme == Uri.UriSchemeHttp))
                throw new InvalidDataException("更新需要 HTTPS 直链。");
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation))
            {
                // The full package includes all animation atlases. A slow
                // connection may need longer than ten minutes to receive it.
                int idleSeconds = githubRelease ? 45 : via != null && exactSize ? 25 : 0;
                timeout.CancelAfter(TimeSpan.FromSeconds(githubRelease ? 15 : via!=null ? 8 : exactSize ? 1800 : 20));
                var token = timeout.Token;
                try
                {
                    var client = via ?? (local ? LocalHttp.Value : PublicHttp.Value);
                    using (var response = await OpenAsync(client,uri,githubRelease,accept,offset,limit,token).ConfigureAwait(false))
                    {
                        if (idleSeconds > 0) timeout.CancelAfter(TimeSpan.FromSeconds(idleSeconds));
                        if(response.StatusCode!=(offset>=0?HttpStatusCode.PartialContent:HttpStatusCode.OK)){
                            if(offset>=0&&response.StatusCode==HttpStatusCode.OK)
                                throw new InvalidDataException("服务器不支持分段续传，请在网络稳定后重试。");
                            throw HttpFailure((int)response.StatusCode,exactSize,via!=null);
                        }
                        if(response.Content==null)throw new InvalidDataException("更新服务返回空文件。");
                        if (offset>=0) {
                            var range=response.Content.Headers.ContentRange;
                            if (range==null ||
                                !String.Equals(range.Unit,"bytes",StringComparison.OrdinalIgnoreCase) ||
                                range.From!=offset || range.To!=offset+limit-1 || range.Length!=fullSize ||
                                response.Content.Headers.ContentEncoding.Count!=0)
                                throw new InvalidDataException("下载区间校验失败，请重新检查更新。");
                        }
                        long? size = response.Content.Headers.ContentLength;
                        if (size.HasValue && (size <= 0 || size > limit || (exactSize && size != limit)))
                            throw new InvalidDataException("服务器返回的文件大小不正确。");
                        using (Stream stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                        using (token.Register(() =>
                        {
                            try { stream.Dispose(); }
                            catch (IOException) { }
                            catch (ObjectDisposedException) { }
                        }))
                        {
                            byte[] buffer = new byte[65536];
                            long total = 0;
                            int count, last = -1;
                            while ((count = await stream.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false)) > 0)
                            {
                                if (idleSeconds > 0) timeout.CancelAfter(TimeSpan.FromSeconds(idleSeconds));
                                total += count;
                                if (total > limit) throw new InvalidDataException("下载内容超过了允许的大小。");
                                try { await output.WriteAsync(buffer, 0, count, token).ConfigureAwait(false); }
                                catch(Exception writeError){
                                    if(!(writeError is IOException||writeError is UnauthorizedAccessException))throw;
                                    throw new TransferFailure(Fault.Local,StorageIssue(writeError)??
                                        "无法写入本机更新目录，请检查磁盘和目录权限。",writeError);
                                }
                                int tick = (int)(total * 99 / limit);
                                if (progress != null && tick > last)
                                {
                                    progress.Report(tick);
                                    last = tick;
                                }
                            }
                            token.ThrowIfCancellationRequested();
                            if (total == 0 || (exactSize && total != limit) || (size.HasValue && total != size)){
                                if(via!=null&&exactSize)
                                    throw new TransferFailure(Fault.Network,"下载中断，未收到完整的更新文件，请重试。");
                                throw new InvalidDataException("下载不完整，请稍后重试。");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (cancellation.IsCancellationRequested)
                        throw new OperationCanceledException("已取消本次操作。", ex, cancellation);
                    if (ex is TransferFailure || ex is InvalidDataException || ex is UnauthorizedAccessException) throw;
                    if (!token.IsCancellationRequested && !(ex is HttpRequestException||ex is IOException||
                        ex is WebException||ex is TimeoutException||ex is OperationCanceledException||
                        ex is SocketException||ex is System.Security.Authentication.AuthenticationException))throw;
                    throw TransportIssue(ex,token.IsCancellationRequested);
                }
            }
        }

        private static async Task<byte[]> ReadManifestAsync(string source, CancellationToken cancellation)
        {
            using (var memory = new MemoryStream())
            {
                await ReceiveAsync(new Uri(source), memory, Protocol.ManifestLimit, false, null, cancellation)
                    .ConfigureAwait(false);
                return memory.ToArray();
            }
        }

        internal static async Task<byte[]> FetchManifestAsync(string source, CancellationToken cancellation,
            bool manual = false)
        {
            if (source!=Protocol.PublicFeed)
                return await ReadManifestAsync(source,cancellation).ConfigureAwait(false);
            SignedPayload previous=null;
            lock (Gate) { if (LoadSource(true)==source)previous=ReadCacheFile(source); }
            return await BestFeedAsync(PublicHttp.Value,previous,cancellation,manual && HasBuiltInPublicSource())
                .ConfigureAwait(false);
        }

        public static Task<UpdateInfo> CheckAsync() { return CheckAsync(CancellationToken.None); }

        public static Task<UpdateInfo> CheckAsync(CancellationToken cancellation)
        {
            return CheckAsync(cancellation, false);
        }

        internal static async Task<UpdateInfo> CheckAsync(CancellationToken cancellation, bool manual)
        {
            string source = LoadSource(true);
            if (source.Length == 0)
                throw new InvalidOperationException("尚未配置更新源，请导入作者提供的 .lwsource 文件。");
            byte[] bytes = await FetchManifestAsync(source, cancellation, manual).ConfigureAwait(false);
            var feed = Protocol.Verify(bytes, Protocol.FeedKind, source);
            lock (Gate)
            {
                cancellation.ThrowIfCancellationRequested();
                if (source != LoadSource(true)) throw new InvalidOperationException("更新源已切换，请重新检查。");
                string cache = FeedCache(source);
                var previous = ReadCacheFile(source);
                if (previous != null)
                {
                    Protocol.RejectRollback(previous, feed);
                    if (previous.Issued == feed.Issued) return FromVerifiedFeed(previous);
                }
                Protocol.WriteAtomic(cache, bytes);
                return FromVerifiedFeed(feed);
            }
        }

        internal static void VerifyPackage(Stream stream, UpdateInfo info)
        {
            if (stream.Length != info.SizeBytes || Protocol.Hash(stream) != info.Sha256)
                throw new InvalidDataException("安装包与作者签名的摘要不符，已停止操作。");
        }

        internal static string VerifiedPath(UpdateInfo info)
        {
            lock (Gate)
            {
                if (info == null || !info.HasUpdate || info.FeedUrl != LoadSource(true))
                    throw new InvalidOperationException("没有可用的新版本，请重新检查更新。");
                var feed = Protocol.Verify(Protocol.ReadSmall(FeedCache(info.FeedUrl), Protocol.ManifestLimit),
                    Protocol.FeedKind, info.FeedUrl);
                if (feed.Version != info.Version || feed.Sha256 != info.Sha256 || feed.Size != info.SizeBytes)
                    throw new InvalidOperationException("已有更新的安装包，请重新检查更新。");
                return Path.GetFullPath(Path.Combine(DataDirectory, "Downloads", info.Sha256.Substring(0, 24), "release.lwupdate"));
            }
        }

        internal static async Task FetchPackageAsync(UpdateInfo info, string destination,
            IProgress<int> progress, CancellationToken cancellation, IProgress<string> status=null, bool checkFull=false)
        {
            string partial = destination + "." + Guid.NewGuid().ToString("N") + ".partial";
            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            try
            {
                using (var file = new FileStream(partial, FileMode.CreateNew, FileAccess.ReadWrite,
                    FileShare.None, 65536, FileOptions.Asynchronous | FileOptions.SequentialScan))
                {
                    if(info.FeedUrl==Protocol.PublicFeed) {
                        string installed=checkFull?null:typeof(UpdateClient).Assembly.Location;
                        await Task.Run(()=>ReceiveReleaseAsync(PublicHttp.Value,info,file,installed,progress,status,cancellation),
                            cancellation).ConfigureAwait(false);
                    } else await ReceiveAsync(Protocol.PackageUri(info.FeedUrl, info.Version),file,
                        info.SizeBytes,true,progress,cancellation).ConfigureAwait(false);
                    file.Flush(true);
                    file.Position = 0;
                    VerifyPackage(file, info);
                }
                cancellation.ThrowIfCancellationRequested();
                Protocol.Commit(partial, destination);
            }
            finally { Protocol.TryRemove(partial); }
        }

        public static Task<string> DownloadAsync(UpdateInfo info, IProgress<int> progress = null)
        {
            return DownloadAsync(info, progress, CancellationToken.None);
        }

        public static Task<string> DownloadAsync(UpdateInfo info, IProgress<int> progress, CancellationToken cancellation)
        {
            return DownloadWithStatusAsync(info,progress,cancellation,null);
        }

        internal static async Task<string> DownloadWithStatusAsync(UpdateInfo info,IProgress<int> progress,
            CancellationToken cancellation,IProgress<string> status)
        {
            await DownloadGate.WaitAsync(cancellation).ConfigureAwait(false);
            try
            {
                string destination = VerifiedPath(info);
                bool valid = false;
                if (File.Exists(destination))
                {
                    valid = await Task.Run(() =>
                    {
                        try
                        {
                            using (var file = File.OpenRead(destination)) VerifyPackage(file, info);
                            return true;
                        }
                        catch (InvalidDataException) { return false; }
                    }, cancellation).ConfigureAwait(false);
                }
                if (!valid)
                    await FetchPackageAsync(info, destination, progress, cancellation, status).ConfigureAwait(false);
                cancellation.ThrowIfCancellationRequested();
                VerifiedPath(info);
                if (progress != null) progress.Report(100);
                return destination;
            }
            finally { DownloadGate.Release(); }
        }

        // A downloaded release is data. The desktop app and its updater never
        // execute the downloaded installer or invoke its entry point.
        internal static byte[] ReadVerifiedUpdate(UpdateInfo info, string path)
        {
            lock (Gate)
            {
                string expected = VerifiedPath(info);
                if (!String.Equals(Path.GetFullPath(path), expected, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("更新文件路径不符。");
                if ((File.GetAttributes(expected) & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("更新文件不能是链接。");
                using (var input = new FileStream(expected, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (input.Length != info.SizeBytes) throw new InvalidDataException("更新文件不完整。");
                    var data = new byte[checked((int)input.Length)];
                    int n = 0;
                    while (n < data.Length)
                    {
                        int read = input.Read(data, n, data.Length - n);
                        if (read == 0) throw new InvalidDataException("下载已中断。");
                        n += read;
                    }
                    using (var memory = new MemoryStream(data, false)) VerifyPackage(memory, info);
                    return data;
                }
            }
        }
    }
}
