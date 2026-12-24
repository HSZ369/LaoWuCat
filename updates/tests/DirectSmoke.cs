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
        internal long Bytes;
        internal int Ranges;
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
            if(response.StatusCode==HttpStatusCode.PartialContent){
                Interlocked.Increment(ref Ranges);
                Interlocked.Add(ref Bytes,response.Content.Headers.ContentLength??0);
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
                        UpdateClient.ReceiveReleaseAsync(client,info,stream,args[2],null,new Status(),token).GetAwaiter().GetResult();
                        stream.Position=0;
                        UpdateClient.VerifyPackage(stream,info);
                        Console.WriteLine("PASS full result matches signed "+info.Sha256);
                        Require(probe.Ranges==2&&probe.Bytes==info.ChangeBytes,"only two verified ranges transferred without GitHub web or system proxy");
                    }
                }
                Console.WriteLine("Elapsed "+watch.Elapsed.TotalSeconds.ToString("F1")+"s");
                return 0;
            }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
        }
    }
}
