// The probe does not change Windows networking, install anything, or run
// downloaded code. All HTTP goes through a handler with UseProxy=false.
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

namespace LaoWuCat
{
    sealed class DirectSmoke:DelegatingHandler
    {
        internal bool ForceApi;
        internal string StaticOnly;
        // A stalled 206 may advertise more bytes than the client received.
        // Validate each new range at the actual next output byte and allow a
        // single continuation per segment, just like the shipping downloader.
        internal sealed class RangeAudit
        {
            readonly long prefixEnd,tailStart,length;
            int prefixRequests,tailRequests;
            internal RangeAudit(long first,long images,long size)
            {
                if(first<=0||images<=0||first+images>=size)throw new ArgumentException("layout");
                prefixEnd=first-1;tailStart=first+images;length=size;
            }
            internal void Add(long position,long from,long to,long size,long declared)
            {
                if(from!=position||from<0||from>to||to>=length||size!=length||declared!=to-from+1)
                    throw new InvalidDataException("range does not match the actual output cursor");
                if(to==prefixEnd&&tailRequests==0&&prefixRequests<2&&(from==0)==(prefixRequests==0)){
                    prefixRequests++;return;
                }
                if(to==length-1&&from>=tailStart&&prefixRequests>0&&tailRequests<2&&(from==tailStart)==(tailRequests==0)){
                    tailRequests++;return;
                }
                throw new InvalidDataException("extra, overlapping or unexpected range");
            }
            internal int Finish()
            {
                if(prefixRequests==0||tailRequests==0)throw new InvalidDataException("missing segment");
                return prefixRequests+tailRequests-2;
            }
        }
        RangeAudit audit;
        MemoryStream cursor;
        static void AuditChecks()
        {
            Func<RangeAudit> fresh=()=>new RangeAudit(10,100,130);
            var full=fresh();full.Add(0,0,9,130,10);full.Add(110,110,129,130,20);
            Require(full.Finish()==0,"normal prefix and suffix");
            var resumed=fresh();resumed.Add(0,0,9,130,10);resumed.Add(4,4,9,130,6);
            resumed.Add(110,110,129,130,20);resumed.Add(117,117,129,130,13);
            Require(resumed.Finish()==2,"one continuation per segment after partial reads");
            Action<Action> invalid=body=>{
                try{body();}catch(InvalidDataException){return;}
                throw new Exception("range check accepted an invalid transfer");
            };
            invalid(()=>resumed.Add(124,124,129,130,6));
            invalid(()=>fresh().Add(0,1,9,130,9));
            invalid(()=>fresh().Add(0,0,10,130,11));
            invalid(()=>fresh().Add(0,0,9,131,10));
            invalid(()=>fresh().Add(0,0,9,130,9));
            invalid(()=>fresh().Add(110,110,129,130,20));
            invalid(()=>fresh().Finish());
            var gap=fresh();gap.Add(0,0,9,130,10);
            invalid(()=>gap.Add(5,4,9,130,6));
            invalid(()=>gap.Add(5,6,9,130,4));
            invalid(()=>gap.Add(0,0,9,130,10));
            invalid(()=>gap.Finish());
            Require(true,"gaps, overlaps, duplicate requests, wrong bounds, missing parts and mismatched lengths rejected");
        }
        internal DirectSmoke():base(new HttpClientHandler{AllowAutoRedirect=false,UseProxy=false,
            UseDefaultCredentials=false,UseCookies=false}){}
        sealed class Status:IProgress<string>
        {
            public void Report(string label){Console.WriteLine("Route "+label);}
        }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)
        {
            var uri=request.RequestUri;
            if(StaticOnly!=null&&uri.Host!=StaticOnly)
                throw new HttpRequestException("Only the chosen static host is available.");
            if(ForceApi&&(uri.Host=="hsz369.github.io"||uri.Host=="raw.githubusercontent.com"||uri.Host=="github.com"))
                throw new HttpRequestException("Forced outage for this probe.");
            // A range-only check must not spend another full download if
            // a server drops the connection. Host tests cover whole files.
            if(ForceApi&&uri.AbsolutePath.Contains("/releases/assets/")&&request.Headers.Range==null)
                throw new HttpRequestException("Range check did not complete.");
            var response=await base.SendAsync(request,token).ConfigureAwait(false);
            Console.WriteLine("Direct "+uri.Host+" "+(int)response.StatusCode+" "+request.Headers.Range+" length="+response.Content.Headers.ContentLength);
            if(ForceApi&&response.StatusCode==HttpStatusCode.PartialContent){
                var range=response.Content.Headers.ContentRange;
                if(audit==null||cursor==null||range==null||range.Unit!="bytes"){
                    response.Dispose();throw new InvalidDataException("unexpected partial response");
                }
                try{audit.Add(cursor.Position,range.From??-1,range.To??-1,range.Length??-1,
                    response.Content.Headers.ContentLength??-1);}
                catch{response.Dispose();throw;}
            }
            return response;
        }
        static void Require(bool ok,string name)
        {
            if(!ok)throw new Exception(name);
            Console.WriteLine("PASS "+name);
        }
        static int Main(string[] args)
        {
            try{
                AuditChecks();
                if(args.Length==1&&args[0]=="audit")return 0;
                var watch=Stopwatch.StartNew();
                var local=Protocol.Verify(Protocol.ReadSmall(args[0],Protocol.ManifestLimit),Protocol.FeedKind,Protocol.PublicFeed);
                var token=CancellationToken.None;
                var probe=new DirectSmoke();
                using(var client=new HttpClient(probe){Timeout=Timeout.InfiniteTimeSpan}){
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("LaoWuCat");
                    client.DefaultRequestHeaders.CacheControl=new System.Net.Http.Headers.CacheControlHeaderValue{NoCache=true,NoStore=true};
                    bool assetOnly=args.Length>3&&args[3]=="asset";
                    var payload=local;
                    if(!assetOnly){
                        payload=Protocol.Verify(UpdateClient.BestFeedAsync(client,null,token).GetAwaiter().GetResult(),
                            Protocol.FeedKind,Protocol.PublicFeed);
                        Require(local.Sha256==payload.Sha256&&local.Issued==payload.Issued&&local.Version==payload.Version,"direct public feed "+payload.Version);
                        probe.ForceApi=true;
                        var api=Protocol.Verify(UpdateClient.BestFeedAsync(client,local,token).GetAwaiter().GetResult(),Protocol.FeedKind,Protocol.PublicFeed);
                        Require(api.Sha256==local.Sha256&&api.Issued==local.Issued,"direct API fallback when both web sources are down");
                    }
                    probe.ForceApi=true;
                    // Archived releases predate optional asset layout fields.
                    // Derive their offsets from an authenticated local installer
                    // only when explicitly requested by the legacy fixture.
                    if(args.Length>3&&args[3]=="derive"){
                        using(var original=File.OpenRead(args[1])){
                            UpdateClient.VerifyPackage(original,new UpdateInfo(payload));
                            AtlasBlock.Describe(original,payload);
                        }
                        Console.WriteLine("Legacy test fixture derived layout from verified "+payload.Version);
                    }
                    var info=new UpdateInfo(payload);
                    Require(info.AtlasSize>0,"asset block "+info.AtlasSize+" bytes; transfer "+info.ChangeBytes+" bytes");
                    if(info.DeltaSize>0&&!assetOnly){
                        probe.ForceApi=false;
                        foreach(string host in new[]{"hsz369.github.io","raw.githubusercontent.com"}){
                            probe.StaticOnly=host;
                            using(var result=new MemoryStream((int)info.SizeBytes)){
                                UpdateClient.ReceiveReleaseAsync(client,info,result,args[2],null,new Status(),token).GetAwaiter().GetResult();
                                result.Position=0;UpdateClient.VerifyPackage(result,info);
                                Require(result.Length==info.SizeBytes,"only "+host+" for "+info.DeltaSize+" compressed bytes; signed full file matches");
                            }
                        }
                        probe.StaticOnly=null;
                        probe.ForceApi=true;
                    }
                    if(args.Length>3&&args[3]=="static"){
                        Require(info.DeltaSize>0,"both direct static downloads completed in "+watch.Elapsed.TotalSeconds.ToString("F1")+"s");
                        return 0;
                    }
                    using(var stream=new MemoryStream((int)info.SizeBytes)){
                        probe.audit=new RangeAudit(info.AtlasOffset,info.AtlasSize,info.SizeBytes);
                        probe.cursor=stream;
                        UpdateClient.ReceiveReleaseAsync(client,info,stream,args[2],null,new Status(),token).GetAwaiter().GetResult();
                        stream.Position=0;
                        UpdateClient.VerifyPackage(stream,info);
                        Console.WriteLine("PASS full result matches signed "+info.Sha256);
                        int resumes=probe.audit.Finish();
                        Require(stream.Length==info.SizeBytes,"two verified segments, "+resumes+" continuations, "+info.ChangeBytes+" network bytes without GitHub web or system proxy");
                    }
                }
                Console.WriteLine("Elapsed "+watch.Elapsed.TotalSeconds.ToString("F1")+"s");
                return 0;
            }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
        }
    }
}
