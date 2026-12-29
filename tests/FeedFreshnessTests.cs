using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace LaoWuCat
{
    // Real public signatures with a fake HTTP transport. No live requests,
    // writes, account access, subscription changes or test signing keys.
    internal static class FeedFreshnessTests
    {
        static byte[] Fixture(string version)
        {
            string path=Path.Combine("assets","release-"+version+".json");
            if(!File.Exists(path))path=Path.Combine("work","feed-"+version+".json");
            byte[] data=Protocol.ReadSmall(path,Protocol.ManifestLimit);
            Check(Verify(data).Version==version,"signed fixture "+version);
            return data;
        }
        static SignedPayload Verify(byte[] data)
        {
            return Protocol.Verify(data,Protocol.FeedKind,Protocol.PublicFeed);
        }
        static void Check(bool ok,string name)
        {
            if(!ok)throw new Exception("Feed check failed: "+name);
        }
        sealed class Routes:HttpMessageHandler
        {
            readonly byte[][] data;
            internal readonly int[] Calls=new int[3],Delay=new int[3],Status={200,200,200};
            internal int Stopped;
            internal Routes(byte[] pages,byte[] raw,byte[] api){data=new[]{pages,raw,api};}
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)
            {
                string url=request.RequestUri.AbsoluteUri;
                int index=url==Protocol.PublicFeed?0:url==Protocol.RawFeed?1:url==Protocol.ApiFeed?2:-1;
                Check(index>=0&&request.Method==HttpMethod.Get&&request.Content==null,"pinned feed GET");
                Check(index!=2||request.Headers.Accept.ToString()=="application/vnd.github.raw+json","raw API media type");
                Check(Interlocked.Increment(ref Calls[index])==1,"one GET per route");
                try{
                    if(Delay[index]!=0)await Task.Delay(Delay[index],token).ConfigureAwait(false);
                    token.ThrowIfCancellationRequested();
                    return new HttpResponseMessage((HttpStatusCode)Status[index]){Content=new ByteArrayContent(data[index])};
                }catch(OperationCanceledException){Interlocked.Increment(ref Stopped);throw;}
            }
        }
        static byte[] Read(Routes routes,SignedPayload previous,bool manual,CancellationToken token=default(CancellationToken))
        {
            using(var client=new HttpClient(routes)){
                // Preserve the original three-argument call for scheduled checks.
                var pending=manual?UpdateClient.BestFeedAsync(client,previous,token,true):
                    UpdateClient.BestFeedAsync(client,previous,token);
                return pending.GetAwaiter().GetResult();
            }
        }
        static void Refused(Routes routes,SignedPayload previous,string expected)
        {
            try{Read(routes,previous,true);}
            catch(IOException ex){
                Check(UpdateClient.DescribeFailure(ex).Contains(expected),"failure reason "+expected);
                Check(routes.Calls.All(n=>n==1),"no duplicate fallback");
                return;
            }
            throw new Exception("Accepted invalid feed: "+expected);
        }

        internal static void Run()
        {
            var old=Fixture("8.4.1");
            var latest=Fixture("8.4.2");
            var prior=Verify(old);var current=Verify(latest);
            Check(current.Issued>prior.Issued,"signed issuance order");
            var stale=new Routes(old,old,latest);
            stale.Delay[2]=1375; // Arrives after the background grace period.
            Check(Read(stale,prior,true).SequenceEqual(latest)&&stale.Calls.All(n=>n==1),
                "manual check finds a newer signed revision behind two cached edges");
            var poll=new Routes(old,old,latest);
            Check(Read(poll,prior,false).SequenceEqual(old)&&poll.Calls.SequenceEqual(new[]{1,1,0}),
                "successful polling uses no anonymous API quota");
            var fallback=new Routes(old,old,latest);
            Check(Read(fallback,current,false).SequenceEqual(latest)&&fallback.Calls.All(n=>n==1),
                "scheduled stale mirrors keep their API fallback");
            var freshEdge=new Routes(old,latest,old);
            freshEdge.Delay[1]=40;
            Check(Read(freshEdge,null,true).SequenceEqual(latest),"a newer valid mirror beats a faster API");
            var limit=new Routes(latest,old,old);
            limit.Status[2]=429;
            Check(Read(limit,prior,true).SequenceEqual(latest),"API rate limit cannot suppress verified upgrade");
            var corrupt=Protocol.Serializer().Deserialize<SignedEnvelope>(Protocol.Utf8.GetString(latest).TrimStart('\uFEFF'));
            corrupt.Signature=Convert.ToBase64String(new byte[Convert.FromBase64String(corrupt.Signature).Length]);
            var damaged=Protocol.Utf8.GetBytes(Protocol.Serializer().Serialize(corrupt));
            Check(Read(new Routes(old,old,damaged),prior,true).SequenceEqual(old),"reject forged API data");
            Check(Read(new Routes(damaged,damaged,latest),null,true).SequenceEqual(latest),"recover via verified API");
            Refused(new Routes(old,old,old),current,"旧版清单");
            Refused(new Routes(damaged,damaged,damaged),null,"签名");
            var slow=new Routes(latest,old,old);
            slow.Delay[1]=slow.Delay[2]=Timeout.Infinite;
            var clock=System.Diagnostics.Stopwatch.StartNew();
            Check(Read(slow,prior,true).SequenceEqual(latest)&&slow.Stopped==2&&clock.ElapsedMilliseconds<6000,
                "two unavailable routes share one bounded wait");
            using(var stop=new CancellationTokenSource()){
                var never=new Routes(old,old,old);stop.Cancel();
                try{Read(never,null,true,stop.Token);throw new Exception("ignored cancellation");}
                catch(OperationCanceledException){Check(never.Calls.Sum()==0,"no GET after cancellation");}
            }
            using(var stop=new CancellationTokenSource()){
                var during=new Routes(old,old,latest);during.Delay[2]=Timeout.Infinite;
                stop.CancelAfter(150);
                try{Read(during,prior,true,stop.Token);throw new Exception("accepted a partial result after cancellation");}
                catch(OperationCanceledException){Check(during.Stopped==1,"pending API request cancelled");}
            }
            Console.WriteLine("PASS manual official feed freshness, background quota, signature, rollback, slow routes and cancellation");
        }
    }
}
