#if TEST
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace LaoWuCat
{
    static partial class Checks
    {
        // TestHost and TestJoin are only built into Review.exe. No LAN
        // interface, DNS request or firewall exception is needed by the tests.
        sealed class LinkProbe
        {
            readonly List<string> log=new List<string>();
            internal LinkProbe(LanLink link)
            {
                link.Connected+=delegate{Add("+");};
                link.Received+=s=>Add(">"+s);
                link.Closed+=s=>Add("-"+s);
            }
            void Add(string value)
            {
                lock(log){log.Add(value);Monitor.PulseAll(log);}
            }
            internal string[] Events {get{lock(log)return log.ToArray();}}
            internal string Wait(int count,int ms=6000)
            {
                var timer=Stopwatch.StartNew();
                lock(log){
                    while(log.Count<count){
                        int left=ms-(int)timer.ElapsedMilliseconds;
                        if(left<=0)throw new Exception("LAN event timeout at "+count+", got "+string.Join(" / ",log));
                        Monitor.Wait(log,left);
                    }
                    return log[count-1];
                }
            }
        }

        static void LinkCheck(bool condition,string label)
        {
            if(!condition)throw new Exception("LAN transport: "+label);
        }
        static void BadInvitation(string candidate)
        {
            try{using(var link=LanLink.TestJoin(candidate)){}}
            catch(ArgumentException){return;}
            throw new Exception("LAN transport accepted malformed invitation");
        }
        static void CheckRoutes()
        {
            Func<string,string,string,bool> valid=LanLink.TestAllows;
            LinkCheck(valid("192.168.7.11","255.255.255.0","192.168.7.250"),"ordinary local pair");
            LinkCheck(valid("172.16.6.10","255.255.254.0","172.16.7.33"),"same /23");
            LinkCheck(valid("10.10.16.1","255.255.255.252","10.10.16.2"),"same /30");
            foreach(var other in new[]{"192.168.7.11","192.168.7.255","192.168.7.0","192.168.6.23",
                "127.0.0.1","0.0.0.0","255.255.255.255","203.0.113.2","224.0.0.1","::1","169.254.2.3"})
                LinkCheck(!valid("192.168.7.11","255.255.255.0",other),"reject non-peer "+other);
            LinkCheck(!valid("172.31.1.7","255.0.0.0","172.32.1.3"),"reject non-private 172 range");
            LinkCheck(!valid("10.1.2.3","0.0.0.0","10.1.2.4"),"reject missing subnet mask");
            LinkCheck(!valid("10.1.2.3","255.0.255.0","10.1.2.4"),"reject invalid subnet mask");
            LinkCheck(!valid("10.1.2.1","255.255.255.128","10.1.2.127"),"reject directed broadcast");
            var codes=new HashSet<string>();
            for(int i=0;i<24;i++){
                using(var room=LanLink.TestHost()){
                    string code=room.Code;
                    LinkCheck(code.Length==27&&codes.Add(code),"unique printable invitations");
                    using(var guest=LanLink.TestJoin(" "+code.ToLowerInvariant().Insert(5,"-").Insert(13," ")+"\r\n"))
                        LinkCheck(guest.Code==code,"case, spaces and separators");
                    BadInvitation(code.Substring(0,26)+(code[26]=='2'?"3":"2"));
                    BadInvitation(code.Substring(0,26));
                    BadInvitation(code+"X");
                    BadInvitation(code.Substring(0,26)+"\u0000");
                }
            }
            BadInvitation(null);BadInvitation("");BadInvitation(new string('x',2048));
            Console.WriteLine("PASS LAN private subnet boundaries, 24 invitation round trips and malformed code rejection");
        }
        static void CheckDuplex()
        {
            using(var host=LanLink.TestHost())
            using(var guest=LanLink.TestJoin(host.Code)){
                string oldCode=host.Code;
                bool bounded=true;
                host.Connected+=delegate{
                    for(int i=0;i<16;i++)bounded&=host.Send("GAME "+i);
                    bounded&=!host.Send("queue overflow");
                };
                var h=new LinkProbe(host);var g=new LinkProbe(guest);
                LinkCheck(!host.Send("not started")&&!guest.Send("not started"),"not ready");
                host.Start();host.Start();guest.Start();guest.Start();
                LinkCheck(h.Wait(1)=="+"&&g.Wait(1)=="+"&&bounded,"single connection and bounded queue");
                foreach(var invalid in new[]{null,"","\u0000","a\nb","汉字",new string('Z',256)})
                    LinkCheck(!guest.Send(invalid),"ASCII envelope");
                var max=new string('R',255);
                LinkCheck(guest.Send(max)&&h.Wait(2)==">"+max,"maximum frame echo");
                for(int i=0;i<16;i++)LinkCheck(g.Wait(2+i)==">GAME "+i,"ordered message "+i);
                using(var spare=LanLink.TestJoin(oldCode)){
                    var s=new LinkProbe(spare);spare.Start();
                    LinkCheck(s.Wait(1,9000).StartsWith("-"),"second guest rejected");
                }
                LinkCheck(guest.Send("READY")&&h.Wait(3)==">READY","original session still connected");
                guest.Dispose();guest.Dispose();
                LinkCheck(h.Wait(4).StartsWith("-")&&!guest.Send("bye")&&!host.Send("bye"),"remote disconnect");
                LinkCheck(h.Events.Length==4&&g.Events.Length==17,"single close, no local disposal event");
            }
            Console.WriteLine("PASS LAN bidirectional real TCP, one-use invitation, bounded queues, 255-byte frames and ordered teardown");
        }
        static void CheckAuthentication()
        {
            using(var host=LanLink.TestHost()){
                var h=new LinkProbe(host);host.Start();
                using(var bad=LanLink.TestJoin(host.Code)){
                    bad.TestWrongInvitation();
                    var denied=new LinkProbe(bad);bad.Start();
                    LinkCheck(denied.Wait(1).StartsWith("-")&&h.Events.Length==0,"incorrect secret is never admitted");
                }
                using(var guest=LanLink.TestJoin(host.Code)){
                    var g=new LinkProbe(guest);guest.Start();
                    LinkCheck(h.Wait(1)=="+"&&g.Wait(1)=="+","valid invite still works after rejection");
                    guest.TestWrongInvitation();
                    LinkCheck(guest.Send("ignored"),"queue test packet with mismatched key");
                    LinkCheck(h.Wait(2).StartsWith("-")&&h.Events.Length==2,"unauthenticated frame never reaches gameplay");
                }
            }
            Console.WriteLine("PASS LAN incorrect invitation secret rejected, valid recovery and corrupt frame rejected");
        }
        static void CheckLinkTimeouts()
        {
            using(var room=LanLink.TestHost()){
                room.TestTimeouts(180,200,3000,120,1000);
                var h=new LinkProbe(room);room.Start();
                LinkCheck(h.Wait(1).Contains("等待超时")&&!room.Send("late"),"unoccupied room expires");
                using(var socket=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp)){
                    socket.ExclusiveAddressUse=true;socket.Bind(room.TestEndpoint);
                }
            }
            using(var host=LanLink.TestHost())
            using(var guest=LanLink.TestJoin(host.Code)){
                host.TestTimeouts(9000,300,950,100,700);
                guest.TestTimeouts(9000,900,3000,100,1200);
                var h=new LinkProbe(host);var g=new LinkProbe(guest);host.Start();
                using(var partial=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp)){
                    partial.ReceiveTimeout=3500;
                    partial.Connect(host.TestEndpoint);
                    var header=new byte[20];int read=0;
                    while(read<header.Length){
                        int n=partial.Receive(header,read,header.Length-read,SocketFlags.None);
                        if(n==0)break;read+=n;
                    }
                    LinkCheck(read==20,"challenge accepted on loopback");
                    partial.Send(new byte[]{(byte)'L'});
                    guest.Start();
                    LinkCheck(h.Wait(1)=="+"&&g.Wait(1)=="+","incomplete handshake cannot occupy the room indefinitely");
                }
                LinkCheck(h.Wait(2).Contains("无操作")&&g.Wait(2).StartsWith("-"),"heartbeats do not prevent idle cleanup");
            }
            using(var host=LanLink.TestHost())
            using(var guest=LanLink.TestJoin(host.Code)){
                host.TestTimeouts(5000,900,5000,80,400);
                guest.TestTimeouts(5000,900,5000,3000,4500);
                var h=new LinkProbe(host);var g=new LinkProbe(guest);host.Start();guest.Start();
                LinkCheck(h.Wait(1)=="+"&&g.Wait(1)=="+","silent peer connected");
                LinkCheck(h.Wait(2).Contains("连接超时")&&g.Wait(2).StartsWith("-"),"lost peer detected");
            }
            Console.WriteLine("PASS LAN room expiry, port release, incomplete handshake, game idle and silent peer timeouts");
        }
        static void LanTransportTests()
        {
            CheckRoutes();
            CheckDuplex();
            CheckAuthentication();
            CheckLinkTimeouts();
        }
    }
}
#endif
