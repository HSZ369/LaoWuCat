using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    // Deterministic, offline route tests. No application or live subscription is opened.
    internal static class DeliveryTests
    {
        static readonly CancellationToken None=CancellationToken.None;
        static string installed;
        static byte[] bytes;
        static UpdateInfo info;
        static int passed;
        static void Check(bool ok,string name)
        {
            if(!ok) throw new Exception("Delivery assertion failed: "+name);
            Console.WriteLine("PASS "+name);
            passed++;
        }
        static void Fails<T>(Action action,string name) where T:Exception
        {
            try { action(); } catch(T) { Check(true,name);return; }
            Check(false,name);
        }
        sealed class Status : IProgress<string>
        {
            internal readonly List<string> Items=new List<string>();
            public void Report(string item) {Items.Add(item);}
        }
        static HttpResponseMessage Reply(byte[] body,int status=200)
        {
            return new HttpResponseMessage((HttpStatusCode)status) {Content=new ByteArrayContent(body)};
        }
        static HttpResponseMessage Error() {return Reply(new byte[0],503);}
        static byte[] Encode(string s){return Protocol.Utf8.GetBytes(s);}
        sealed class Fake : HttpMessageHandler
        {
            internal Func<HttpRequestMessage,HttpResponseMessage> Serve;
            internal string Stall;
            internal int ApiCalls;
            internal readonly List<string> Hits=new List<string>();
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,CancellationToken token)
            {
                string url=req.RequestUri.AbsoluteUri;
                lock(Hits)Hits.Add(url);
                if(req.Method!=HttpMethod.Get)throw new Exception("Only GET allowed");
                if(url==Protocol.ApiFeed) {
                    if(req.Headers.Accept.ToString()!="application/vnd.github.raw+json")throw new Exception("Wrong Accept");
                    ++ApiCalls;
                }
                if(Stall==url)await Task.Delay(-1,token);
                token.ThrowIfCancellationRequested();
                return Serve(req);
            }
        }
        static byte[] Read(Fake f,SignedPayload previous=null)
        {
            using(var client=new HttpClient(f))
                return UpdateClient.BestFeedAsync(client,previous,None).GetAwaiter().GetResult();
        }
        static byte[] Metadata(long id=375,long length=-1,string target=null,string tag=null,
            string state="uploaded",bool duplicate=false,bool draft=false,bool pre=false,string digest=null)
        {
            var file=new{id=id,name=info.FileName,state=state,size=length<0?info.SizeBytes:length,
                digest=digest??"sha256:"+info.Sha256.ToLowerInvariant(),
                browser_download_url=target??Protocol.PackageUri(info.FeedUrl,info.Version).AbsoluteUri};
            return Encode(new JavaScriptSerializer().Serialize(new{tag_name=tag??"v"+info.Version,draft=draft,
                prerelease=pre,assets=duplicate?new[]{file,file}:new[]{file}}));
        }
        static HttpResponseMessage Range(HttpRequestMessage r,bool corrupt=false,bool wrongRange=false)
        {
            var asked=r.Headers.Range.Ranges.Single();
            int start=(int)asked.From.Value,end=(int)asked.To.Value;
            byte[] part=new byte[end-start+1];
            Buffer.BlockCopy(bytes,start,part,0,part.Length);
            if(corrupt)part[0]^=1;
            var res=Reply(part,206);
            res.Content.Headers.ContentRange=new ContentRangeHeaderValue(start,end,bytes.Length+(wrongRange?1:0));
            return res;
        }
        static HttpResponseMessage Redirect(bool valid)
        {
            var res=Reply(new byte[0],302);
            res.Headers.Location=new Uri(valid?"https://release-assets.githubusercontent.com/github-production-release-asset/1508564460/ok":
                "https://example.invalid/github-production-release-asset/1508564460/bad");
            return res;
        }
        static void Fetch(Fake f,string path,Status label=null,ProgressRecorder ticks=null,CancellationToken token=default(CancellationToken))
        {
            using(var client=new HttpClient(f))
            using(var stream=new MemoryStream()){
                UpdateClient.ReceiveReleaseAsync(client,info,stream,path,ticks,label,token).GetAwaiter().GetResult();
                stream.Position=0;UpdateClient.VerifyPackage(stream,info);
            }
        }
        internal static int Run(RSA key,string root)
        {
            int start=65532,length=AtlasBlock.MinSpan+777;
            bytes=new byte[start+length+2255];
            new Random(903).NextBytes(bytes);
            BitConverter.GetBytes(length).CopyTo(bytes,start-4);
            new byte[]{137,80,78,71,13,10,26,10,0,0,0,13,73,72,68,82}.CopyTo(bytes,start);
            new byte[]{73,69,78,68,174,66,96,130}.CopyTo(bytes,start+length-8);
            installed=Path.Combine(root,"old.bin");
            File.WriteAllBytes(installed,bytes.Skip(91).ToArray());
            var feed=new SignedPayload {Url=Protocol.PublicFeed,Kind=Protocol.FeedKind,
                Size=bytes.Length,Issued=DateTime.UtcNow.AddMinutes(-30).Ticks,Version="23.4.4"};
            using(var s=new MemoryStream(bytes)){
                feed.Sha256=Protocol.Hash(s);s.Position=7;
                AtlasBlock.Describe(s,feed);
                Check(feed.AtlasOffset==start&&feed.AtlasSize==length&&s.Position==7,"installer atlas spanning scanner boundary");
            }
            Protocol.Validate(feed,Protocol.FeedKind,Protocol.PublicFeed);
            info=new UpdateInfo(feed);
            feed.AtlasOffset=long.MaxValue;
            Fails<InvalidDataException>(()=>Protocol.Validate(feed,Protocol.FeedKind,feed.Url),"reject overflow in asset hints");
            feed.AtlasOffset=start;
            feed.Url="https://example.invalid/feed.json";
            Fails<InvalidDataException>(()=>Protocol.Validate(feed,Protocol.FeedKind,feed.Url),"custom sources cannot change delivery");
            feed.Url=Protocol.PublicFeed;
            var old=Publisher.Sign(feed,key);
            feed.Issued+=1000;feed.Version="23.4.5";
            var latest=Publisher.Sign(feed,key);
            var past=new Fake{Serve=r=>Reply(r.RequestUri.AbsoluteUri==Protocol.PublicFeed?old:latest)};
            Check(Read(past).SequenceEqual(latest)&&past.ApiCalls==0,"newest verified feed wins without API quota");
            var damaged=new Fake{Serve=r=>Reply(r.RequestUri.AbsoluteUri==Protocol.PublicFeed?new byte[]{0xFF}:latest)};
            Check(Read(damaged).SequenceEqual(latest)&&damaged.ApiCalls==0,"ignore damaged primary feed");
            var stale=new Fake{Serve=r=>Reply(r.RequestUri.AbsoluteUri==Protocol.ApiFeed?latest:old)};
            Check(Read(stale,feed).SequenceEqual(latest)&&stale.ApiCalls==1,"old CDN responses rejected before API fallback");
            var slow=new Fake{Stall=Protocol.PublicFeed,Serve=r=>Reply(latest)};
            var watch=System.Diagnostics.Stopwatch.StartNew();
            Check(Read(slow).SequenceEqual(latest)&&watch.ElapsedMilliseconds<5000&&slow.ApiCalls==0,"slow Pages does not delay a good mirror");
            var bad=new Fake{Serve=r=>Reply(Encode("{}"))};
            Fails<IOException>(()=>Read(bad),"three invalid signatures stop check");
            using(var cts=new CancellationTokenSource())
            using(var c=new HttpClient(new Fake{Serve=r=>Error()})){
                cts.Cancel();
                Fails<OperationCanceledException>(()=>UpdateClient.BestFeedAsync(c,null,cts.Token).GetAwaiter().GetResult(),"cancel before feed check");
            }
            Check(UpdateClient.ParseAsset(Metadata(),info).AbsoluteUri==Protocol.ApiRepo+"/releases/assets/375","asset endpoint is pinned to this public repository");
            int invalid=0;
            foreach(byte[] b in new[]{Metadata(0),Metadata(length:71),Metadata(target:"https://example.invalid/"),
                Metadata(tag:"v23.4.6"),Metadata(state:"pending"),Metadata(duplicate:true),Metadata(draft:true),
                Metadata(pre:true),Metadata(digest:"sha256:0"),new byte[]{0xFF},Encode("{"),Encode("{\"assets\":\"?\"}")}){
                try {UpdateClient.ParseAsset(b,info);}catch(InvalidDataException){invalid++;}
            }
            Check(invalid==12,"reject 12 malformed or mismatched asset responses");
            Func<HttpRequestMessage,bool> tag=r=>r.RequestUri.AbsolutePath.Contains("/releases/tags/");
            Func<HttpRequestMessage,bool> api=r=>r.RequestUri.Host=="api.github.com";
            var original=info;
            var assetInfo=Protocol.Verify(old,Protocol.FeedKind,Protocol.PublicFeed);
            byte[] compact;
            using(var q=new MemoryStream(bytes))compact=AtlasBlock.Pack(q,assetInfo);
            var live=Publisher.Sign(assetInfo,key);
            info=new UpdateInfo(Protocol.Verify(live,Protocol.FeedKind,Protocol.PublicFeed));
            Check(info.DeltaSize==compact.LongLength&&info.DeltaSha256!=null,"compressed update digest in author signature");
            assetInfo.DeltaSize=long.MaxValue;
            Fails<InvalidDataException>(()=>Protocol.Validate(assetInfo,Protocol.FeedKind,assetInfo.Url),"oversize compressed payload");
            var direct=new Fake{Serve=r=>Reply(compact)};
            Fetch(direct,installed);
            Check(direct.Hits.Count==1&&direct.Hits.Single()=="https://hsz369.github.io/LaoWuCat-Updates/update.lwdelta?v=23.4.4",
                "one static file suffices without API, GitHub web or release hosts");
            var retry=new Fake{Serve=r=>r.RequestUri.Host=="raw.githubusercontent.com"?Reply(compact):Reply(new byte[compact.Length])};
            Fetch(retry,installed);
            Check(retry.Hits.Count==2&&retry.Hits.Last().StartsWith("https://raw.githubusercontent.com/HSZ369/LaoWuCat-Updates/main/"),
                "wrong signed compact digest never unpacked, raw source completes upgrade");
            var bothFail=new Fake{Serve=r=>tag(r)?Reply(Metadata()):api(r)?Range(r):Error()};
            Fetch(bothFail,installed);
            Check(bothFail.Hits.Count==5&&bothFail.Hits.Last().StartsWith(Protocol.ApiRepo),
                "static routes offline then exact API ranges");
            info=original;
            var seen=new List<string>();
            var two=new Fake{ Serve=r=>{
                if(tag(r))return Reply(Metadata());
                if(api(r)&&r.Headers.Accept.ToString()=="application/octet-stream")return Redirect(true);
                if(r.RequestUri.Host!="release-assets.githubusercontent.com")return Error();
                seen.Add(r.Headers.Range.ToString());
                return Range(r);
            }};
            var progress=new ProgressRecorder();
            Fetch(two,installed,null,progress);
            Check(seen.SequenceEqual(new[]{"bytes=0-"+(start-1),"bytes="+(start+length)+"-"+(bytes.Length-1)})&&
                progress.Ticks.Last()==99&&progress.Ticks.SequenceEqual(progress.Ticks.OrderBy(n=>n))&&two.Hits.Count==5,
                "two ranges across redirect plus local unchanged content reconstruct exact installer");
            var status=new Status();
            var corrupt=new Fake{Serve=r=>tag(r)?Reply(Metadata()):Range(r,api(r))};
            Fetch(corrupt,installed,status);
            Check(status.Items.Last().StartsWith("线路二")&&corrupt.Hits.Count==5,"corruption fails full hash and switches download route");
            var rejected=new Fake{Serve=r=>tag(r)?Reply(Metadata()):r.Headers.Range==null?Reply(bytes):
                api(r)?Range(r,false,true):Reply(bytes)};
            status=new Status();
            Fetch(rejected,installed,status);
            Check(status.Items.Last().Contains("完整下载")&&rejected.Hits.Count==4,"bad Content-Range and ignored Range both fall back to full transfer");
            var blocked=new Fake{Serve=r=>tag(r)?Reply(Metadata()):api(r)?Redirect(false):Reply(bytes)};
            Fetch(blocked,null);
            Check(blocked.Hits.Count==3&&!blocked.Hits.Any(u=>u.Contains("example.invalid")),"unapproved host never contacted");
            var missing=new Fake{Serve=r=>api(r)?Error():Reply(bytes)};
            Fetch(missing,installed+".missing");
            Check(missing.Hits.Count==2,"API offline uses original full file without local atlas");
            using(var file=File.OpenWrite(installed)){file.Position=start;file.WriteByte((byte)(bytes[start+91]^1));}
            var mismatch=new Fake{Serve=r=>tag(r)?Reply(Metadata()):r.Headers.Range==null?Reply(bytes):Error()};
            Fetch(mismatch,installed);
            Check(mismatch.Hits.Count==2,"changed atlas skips range requests");
            var broken=new Fake{Serve=r=>tag(r)?Reply(Metadata()):Reply(new byte[]{1})};
            Fails<IOException>(()=>Fetch(broken,null),"truncated responses on both paths fail closed");
            using(var cts=new CancellationTokenSource()){
                var quit=new Fake{Serve=r=>{if(tag(r))return Reply(Metadata());cts.Cancel();return Error();}};
                Fails<OperationCanceledException>(()=>Fetch(quit,null,null,null,cts.Token),"cancel pending download");
                Check(quit.Hits.Count==2,"user cancellation never starts another route");
            }
            return passed;
        }
    }
}
