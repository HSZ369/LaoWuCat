using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    public static partial class UpdateClient
    {
        // Each address transports the same author-signed bytes. Never import
        // a different subscription or trust URLs in a server response.
        const string Octets="application/octet-stream";
        const string GitRaw="application/vnd.github.raw+json";
        const int MetadataLimit=256*1024;
        sealed class FeedResult
        {
            internal SignedPayload Payload;
            internal byte[] Bytes;
            internal TransferFailure Error;
        }
        static async Task<FeedResult> TryFeedAsync(HttpClient client,string url,SignedPayload previous,
            CancellationToken token)
        {
            try {
                using(var stream=new MemoryStream()) {
                    await ReceiveAsync(new Uri(url),stream,Protocol.ManifestLimit,false,null,token,
                        false,url==Protocol.ApiFeed?GitRaw:null,-1,0,client).ConfigureAwait(false);
                    byte[] bytes=stream.ToArray();
                    var signed=Protocol.Verify(bytes,Protocol.FeedKind,Protocol.PublicFeed);
                    if(previous!=null){
                        try{Protocol.RejectRollback(previous,signed);}
                        catch(InvalidDataException ex){
                            if(signed.Issued>=previous.Issued&&signed.Version==previous.Version)throw;
                            throw new TransferFailure(Fault.Stale,"服务器仍返回旧版清单，请稍后重新检查更新。",ex);
                        }
                    }
                    return new FeedResult{Payload=signed,Bytes=bytes};
                }
            } catch(Exception ex) {
                if(ex is OperationCanceledException&&token.IsCancellationRequested)return new FeedResult();
                if(!Recoverable(ex))throw;
                return new FeedResult{Error=PreferFailure(null,ex)};
            }
        }
        internal static async Task<byte[]> BestFeedAsync(HttpClient client,SignedPayload previous,
            CancellationToken cancellation,bool manual=false)
        {
            cancellation.ThrowIfCancellationRequested();
            FeedResult best=null;
            TransferFailure failure=null;
            using(var routes=CancellationTokenSource.CreateLinkedTokenSource(cancellation)) {
                var pending=new List<Task<FeedResult>>(3){
                    TryFeedAsync(client,Protocol.PublicFeed,previous,routes.Token),
                    TryFeedAsync(client,Protocol.RawFeed,previous,routes.Token)
                };
                // On demand, check the repository even if both CDN edges
                // successfully return the very same cached, signed release.
                if(manual)pending.Add(TryFeedAsync(client,Protocol.ApiFeed,previous,routes.Token));
                while(pending.Count>0){
                    var done=await Task.WhenAny(pending).ConfigureAwait(false);
                    pending.Remove(done);
                    var result=await done.ConfigureAwait(false);
                    cancellation.ThrowIfCancellationRequested();
                    failure=PreferFailure(failure,result.Error);
                    if(result.Payload==null)continue;
                    // Start the grace period only once, after a valid result.
                    // Failed routes never shorten the only working route's timeout.
                    if(best==null)routes.CancelAfter(TimeSpan.FromMilliseconds(manual?3000:1250));
                    if(best==null||result.Payload.Issued>best.Payload.Issued)best=result;
                }
            }
            cancellation.ThrowIfCancellationRequested();
            // Polling shares an anonymous API quota. Use it only on failure,
            // and never spend it twice on the same manual check.
            if(best==null&&!manual){
                best=await TryFeedAsync(client,Protocol.ApiFeed,previous,cancellation).ConfigureAwait(false);
                cancellation.ThrowIfCancellationRequested();
                failure=PreferFailure(failure,best.Error);
            }
            if(best!=null&&best.Payload!=null)return best.Bytes;
            throw failure??new IOException("未取得可验证的版本信息，请稍后重新检查更新。");
        }

        // These DTOs intentionally contain only the few fields we compare.
        // The only untrusted value used to construct a URI is a positive ID.
        sealed class ReleaseData
        {
            public string tag_name {get;set;}
            public bool? draft {get;set;}
            public bool? prerelease {get;set;}
            public AssetData[] assets {get;set;}
        }
        sealed class AssetData
        {
            public long id {get;set;}
            public string name {get;set;}
            public string state {get;set;}
            public long size {get;set;}
            public string digest {get;set;}
            public string browser_download_url {get;set;}
        }
        internal static Uri ParseAsset(byte[] bytes,UpdateInfo info)
        {
            if(bytes==null||bytes.Length==0||bytes.Length>MetadataLimit||info.FeedUrl!=Protocol.PublicFeed||
                !Protocol.IsVersion(info.Version))throw new InvalidDataException("版本信息不正确。");
            ReleaseData version;
            try {
                var json=new JavaScriptSerializer{MaxJsonLength=MetadataLimit,RecursionLimit=16};
                version=json.Deserialize<ReleaseData>(Protocol.Utf8.GetString(bytes));
            }catch(Exception ex){
                if(!(ex is ArgumentException||ex is InvalidOperationException||ex is FormatException||
                    ex is OverflowException||ex is InvalidCastException||ex is System.Runtime.Serialization.SerializationException))throw;
                throw new InvalidDataException("发行信息格式无效。",ex);
            }
            if(version==null||version.tag_name!="v"+info.Version||version.draft!=false||
                version.prerelease!=false||version.assets==null)throw new InvalidDataException("未找到对应的正式版本。");
            string web=Protocol.PackageUri(info.FeedUrl,info.Version).AbsoluteUri;
            long id=0;
            foreach(var asset in version.assets) {
                if(asset==null||asset.name!=info.FileName)continue;
                if(id!=0||asset.id<=0||asset.state!="uploaded"||asset.size!=info.SizeBytes||
                    asset.browser_download_url!=web||(!String.IsNullOrEmpty(asset.digest)&&
                    !String.Equals(asset.digest,"sha256:"+info.Sha256,StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidDataException("发行附件与已签名的清单不一致。");
                id=asset.id;
            }
            if(id==0)throw new TransferFailure(Fault.Missing,"此版本缺少安装包，请稍后重新检查更新。");
            return new Uri(Protocol.ApiRepo+"/releases/assets/"+id.ToString(CultureInfo.InvariantCulture));
        }
        static async Task<Uri> LocateAsync(HttpClient client,UpdateInfo info,CancellationToken token)
        {
            using(var buffer=new MemoryStream()){
                var endpoint=new Uri(Protocol.ApiRepo+"/releases/tags/v"+info.Version);
                await ReceiveAsync(endpoint,buffer,MetadataLimit,false,null,token,
                    false,"application/vnd.github+json",-1,0,client).ConfigureAwait(false);
                return ParseAsset(buffer.ToArray(),info);
            }
        }
        static bool Recoverable(Exception ex)
        {
            // Another route cannot solve a full disk or a locked file.
            return StorageIssue(ex)==null&&(ex is IOException||ex is InvalidDataException||ex is HttpRequestException);
        }
        static TransferFailure PreferFailure(TransferFailure previous,Exception ex)
        {
            if(ex==null)return previous;
            var issue=ex as TransferFailure;
            if(issue==null)issue=ex is InvalidDataException?
                new TransferFailure(Fault.Integrity,ex.Message,ex):TransportIssue(ex,false);
            return previous!=null&&previous.Reason>issue.Reason?previous:issue;
        }
        sealed class SegmentProgress:IProgress<int>
        {
            readonly IProgress<int> receiver;
            readonly long start,count,total;
            internal SegmentProgress(IProgress<int> target,long before,long length,long size)
            {
                receiver=target;start=before;count=length;total=size;
            }
            public void Report(int value)
            {
                if(receiver!=null)receiver.Report((int)((start*99+count*value)/total));
            }
        }
        static void Report(IProgress<string> label,string text) { if(label!=null)label.Report(text); }

        static async Task ReadDeltaAsync(HttpClient client,UpdateInfo info,string origin,MemoryStream segment,
            IProgress<int> progress,CancellationToken token)
        {
            if(info.FeedUrl!=Protocol.PublicFeed||info.DeltaSize<=0||info.DeltaSize>Protocol.DeltaLimit||
                (origin!=Protocol.PublicFeed&&origin!=Protocol.RawFeed)||!Protocol.IsVersion(info.Version))
                throw new InvalidDataException("增量更新地址或大小不正确。");
            var file=new Uri(new Uri(origin),Protocol.DeltaName+"?v="+info.Version);
            await ReceiveAsync(file,segment,info.DeltaSize,true,progress,token,false,null,-1,0,client).ConfigureAwait(false);
            segment.Position=0;
            if(Protocol.Hash(segment)!=info.DeltaSha256)
                throw new TransferFailure(Fault.Integrity,"增量文件校验失败，请重新检查更新。");
            segment.Position=0;
        }
        internal static async Task VerifyPublishedDeltaAsync(UpdateInfo info,CancellationToken token)
        {
            Exception failure=null;
            foreach(string origin in new[]{Protocol.PublicFeed,Protocol.RawFeed}) {
                token.ThrowIfCancellationRequested();
                try {
                    using(var delta=new MemoryStream())
                        await ReadDeltaAsync(PublicHttp.Value,info,origin,delta,null,token).ConfigureAwait(false);
                    return;
                } catch(Exception ex){if(!Recoverable(ex))throw;failure=ex;}
            }
            throw new IOException("未核对到本次增量文件。请确认 update.lwdelta 已和 feed.json 一起提交。",failure);
        }
        static async Task ReceivePartsAsync(HttpClient client,UpdateInfo info,Stream output,Stream source,
            AtlasBlock block,Uri url,string media,IProgress<int> progress,CancellationToken token)
        {
            long before=info.AtlasOffset,after=info.ChangeBytes-before;
            await ReceiveAsync(url,output,before,true,new SegmentProgress(progress,0,before,info.ChangeBytes),
                token,true,media,0,info.SizeBytes,client).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            block.Copy(source,output,token);
            await ReceiveAsync(url,output,after,true,new SegmentProgress(progress,before,after,info.ChangeBytes),
                token,true,media,info.SizeBytes-after,info.SizeBytes,client).ConfigureAwait(false);
        }
        static void VerifyTransfer(Stream output,UpdateInfo info)
        {
            output.Flush();
            output.Position=0;
            try { VerifyPackage(output,info); }
            catch(InvalidDataException ex){throw new TransferFailure(Fault.Integrity,ex.Message,ex);}
        }
        internal static async Task ReceiveReleaseAsync(HttpClient client,UpdateInfo info,Stream output,string installed,
            IProgress<int> progress,IProgress<string> status,CancellationToken token)
        {
            if(info.FeedUrl!=Protocol.PublicFeed||!Protocol.IsVersion(info.Version))
                throw new InvalidDataException("仅内置订阅可使用此下载方式。");
            token.ThrowIfCancellationRequested();
            Uri web=Protocol.PackageUri(Protocol.PublicFeed,info.Version);
            Stream source=null;
            AtlasBlock block=null;
            TransferFailure failure=null;
            try {
                if(info.AtlasSize>0&&!String.IsNullOrEmpty(installed)){
                    Report(status,"正在核对本机素材");
                    try{
                        source=new FileStream(installed,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete);
                        var span=AtlasBlock.Find(source,token);
                        if(span!=null&&span.Length==info.AtlasSize&&span.Digest(source,token)==info.AtlasSha256)block=span;
                    }catch(Exception ex){
                        if(!(ex is IOException||ex is UnauthorizedAccessException||ex is NotSupportedException))throw;
                    }
                }
                // Most upgrades need only the project site. These two
                // addresses work independently from the release asset service.
                if(block!=null&&info.DeltaSize>0) {
                    foreach(string origin in new[]{Protocol.PublicFeed,Protocol.RawFeed}) {
                        token.ThrowIfCancellationRequested();
                        Report(status,origin==Protocol.PublicFeed?"更新站 · 增量下载":"备用站 · 增量下载");
                        if(progress!=null)progress.Report(0);
                        try {
                            using(var segment=new MemoryStream((int)info.DeltaSize)){
                                await ReadDeltaAsync(client,info,origin,segment,progress,token).ConfigureAwait(false);
                                token.ThrowIfCancellationRequested();
                                output.SetLength(0);output.Position=0;
                                block.Expand(segment,info,source,output,token);
                                VerifyTransfer(output,info);
                                return;
                            }
                        } catch(Exception ex) {
                            token.ThrowIfCancellationRequested();
                            if(!Recoverable(ex))throw;
                            var reason=ex as TransferFailure;
                            if(reason!=null&&reason.Reason==Fault.Integrity)failure=reason;
                        }
                    }
                }
                Uri api=null;
                Report(status,"正在连接更新服务");
                try { api=await LocateAsync(client,info,token).ConfigureAwait(false); }
                catch(Exception ex){
                    if(!Recoverable(ex))throw;
                    // A missing tag may explain a stale notification. API-only
                    // quota and metadata errors must not mask a web download error.
                    var reason=ex as TransferFailure;
                    if(reason!=null&&reason.Reason==Fault.Missing)failure=PreferFailure(failure,reason);
                }
                // Both official paths can supply ranges. If the installed
                // atlas differs, skip the optimization and fetch the full file.
                for(int mode=block==null?1:0;mode<=1;mode++){
                    foreach(Uri url in new[]{api,web}){
                        if(url==null)continue;
                        token.ThrowIfCancellationRequested();
                        string method=mode==0?"增量下载":"完整下载";
                        string label=(url==api?"线路一":"线路二");
                        Report(status,label+" · "+method);
                        if(progress!=null)progress.Report(0);
                        output.SetLength(0);output.Position=0;
                        try {
                            if(mode==0)await ReceivePartsAsync(client,info,output,source,block,url,
                                url==api?Octets:null,progress,token).ConfigureAwait(false);
                            else await ReceiveAsync(url,output,info.SizeBytes,true,progress,token,true,
                                url==api?Octets:null,-1,0,client).ConfigureAwait(false);
                            token.ThrowIfCancellationRequested();
                            VerifyTransfer(output,info);
                            return;
                        }catch(Exception ex){
                            token.ThrowIfCancellationRequested();
                            if(!Recoverable(ex))throw;
                            // Unsupported ranges are expected on some CDNs.
                            // Report the full-transfer error, not that fallback.
                            var reason=ex as TransferFailure;
                            if(mode==1||reason!=null&&reason.Reason==Fault.Integrity)
                                failure=PreferFailure(failure,ex);
                        }
                    }
                }
                throw failure??new IOException("无法下载更新，请重新检查更新。");
            }finally{if(source!=null)source.Dispose();}
        }
    }
}
