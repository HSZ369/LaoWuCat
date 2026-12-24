#if TEST
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Checks
    {
        static void LegacyChat(Dispatcher ui)
        {
            int[] ports=PresencePorts();
            using(var old=new UdpClient(new IPEndPoint(IPAddress.Loopback,ports[1])))
            using(var local=new LanPresence(ui,ports[0],ports[1]))
            using(var stranger=new LanChatCrypto()){
                var card=PresenceCard("橘猫");
                local.Tick(card);
                string id=new string('X',24);
                string hello="H|"+id+"|1|旧版|blue|"+card.Day+"|23|25|99|111|0";
                PresencePacket(old,ports[0],hello);
                WaitPresence(()=>local.Peers.Length==1,"legacy profile still discovered");
                PresencePacket(old,ports[0],"J|"+id+"|"+local.Id+"|"+stranger.PublicKey);
                Pump(220);
                Check(local.Peers[0].Today==23&&!local.CanChat(id)&&!local.SendChat(id,Guid.NewGuid().ToString("N"),"hello"),
                    "chat capability must match advertised ID");
                local.Invite(id);
                Check(local.Outgoing!=null&&local.Outgoing.Name=="旧版","legacy friend can still duel");
                local.Cancel();
            }
        }
        static void ChatReceiptTests(Dispatcher ui)
        {
            int[] ports=PresencePorts();
            using(var x=new LanPresence(ui,ports[0],ports[1]))
            using(var y=new LanPresence(ui,ports[1],ports[0])){
                var reports=new List<bool>();int displayed=0;
                x.ChatDelivered+=(peer,id,ok)=>reports.Add(ok);
                x.Tick(PresenceCard("发送方"));y.Tick(PresenceCard("接收方"));
                WaitPresence(()=>x.CanChat(y.Id)&&y.CanChat(x.Id),"receipt test discovery");
                x.TestChatTimeout(1150);
                Check(x.SendChat(y.Id,Guid.NewGuid().ToString("N"),"无人接收"),"submit without consumer");
                WaitPresence(()=>reports.Count==1,"unhandled message times out");
                Check(!reports[0],"absence of consumer never confirms");
                string mid=Guid.NewGuid().ToString("N");
                y.ChatReceived+=(p,id,text)=>displayed++;
                y.TestChatWire=b=>{b[64]^=1;return b;};
                Check(x.SendChat(y.Id,mid,"回执校验"),"submit for receipt verification");
                WaitPresence(()=>reports.Count==2,"unauthenticated receipt ignored");
                Check(!reports[1]&&displayed==1,"invalid receipt cannot confirm or redisplay");
                y.TestChatWire=null;
                Check(x.SendChat(y.Id,mid,"回执校验"),"retry after lost acknowledgements");
                WaitPresence(()=>reports.Count==3,"fresh encrypted receipt");
                Check(reports[2]&&displayed==1,"retry confirms without second popup");
            }
        }
        static void MessageOrder(Dispatcher ui)
        {
            int[] ports=PresencePorts();
            using(var a=new LanPresence(ui,ports[0],ports[1]))
            using(var b=new LanPresence(ui,ports[1],ports[0])){
                var inbox=new List<string>();var reports=new List<bool>();
                b.ChatReceived+=(peer,id,text)=>inbox.Add(text);
                a.ChatDelivered+=(peer,id,ok)=>reports.Add(ok);
                a.Tick(PresenceCard("小橘"));b.Tick(PresenceCard("奶牛"));
                WaitPresence(()=>a.CanChat(b.Id)&&b.CanChat(a.Id),"ordered channel ready",5000);
                int writes=0;
                a.TestChatWire=data=>++writes==1?null:data;
                var lines=new[]{"第一条","第二条","第三条","第四条","第五条"};
                foreach(string text in lines)
                    Check(a.SendChat(b.Id,Guid.NewGuid().ToString("N"),text),"accept ordered burst");
                WaitPresence(()=>reports.Count==lines.Length,"five chat acknowledgements",6500);
                Check(inbox.SequenceEqual(lines)&&reports.All(ok=>ok)&&writes>=6,
                    "lost first packet must not reorder chat: "+String.Join(",",inbox));
                Console.WriteLine("PASS five-message burst stays in order after loss of the first packet");
            }
        }
        internal static void ChatTransportTests()
        {
            var ui=Dispatcher.CurrentDispatcher;
            int[] ports=PresencePorts();
            using(var x=new LanPresence(ui,ports[0],ports[1]))
            using(var y=new LanPresence(ui,ports[1],ports[0])){
                bool readyX=false,readyY=false;int recX=0,recY=0;
                var ax=new List<bool>();var ay=new List<bool>();
                string lastX="",lastY="",idX="",idY="";
                x.Changed+=delegate{if(x.CanChat(y.Id))readyX=true;};
                y.Changed+=delegate{if(y.CanChat(x.Id))readyY=true;};
                x.ChatReceived+=(p,id,text)=>{Check(ui.CheckAccess()&&p.Id==y.Id,"receive UI and peer");recX++;lastX=text;idX=id;};
                y.ChatReceived+=(p,id,text)=>{Check(ui.CheckAccess()&&p.Id==x.Id,"receive UI and peer");recY++;lastY=text;idY=id;};
                x.ChatDelivered+=(p,id,ok)=>{Check(ui.CheckAccess()&&p==y.Id,"delivery UI and peer");ax.Add(ok);};
                y.ChatDelivered+=(p,id,ok)=>{Check(ui.CheckAccess()&&p==x.Id,"delivery UI and peer");ay.Add(ok);};
                Check(!x.CanChat(y.Id)&&!y.CanChat(x.Id),"offline chat disabled");
                var round=PresenceCard("小橘");round.Skin="round";
                x.Tick(round);y.Tick(PresenceCard("云朵"));
                WaitPresence(()=>readyX&&readyY,"chat capability signalled on both peers",5000);
                Check(y.Peers.Length==1&&y.Peers[0].Skin=="round","one real avatar for a chat-capable round peer");
                string mid=Guid.NewGuid().ToString("N"),big=new string('猫',300),reply="好友收到 🐈🤣🥰🥹🫠🫶🫡🤝\n第二行 | 你好";
                foreach(var bad in new[]{null,"","   ","x\t","bad\r\n","\ud801",big+"!"})
                    Check(!x.SendChat(y.Id,mid,bad),"reject invalid text");
                Check(!x.SendChat(x.Id,mid,"不能发给自己")&&!x.SendChat(y.Id,mid+"x","坏编号")&&
                    !x.SendChat(y.Id,Guid.Empty.ToString("N"),"空编号"),"invalid routing or ID");
                byte[] firstX=null,firstY=null;
                x.TestChatWire=b=>{if(b.Length>105&&firstX==null)firstX=b;return b;};
                y.TestChatWire=b=>{if(b.Length>105&&firstY==null)firstY=b;return b;};
                Check(x.SendChat(y.Id,mid,big)&&y.SendChat(x.Id,mid,reply)&&!x.SendChat(y.Id,mid,big),
                    "same GUID both directions, pending duplicate blocked");
                Check(ax.Count==0&&ay.Count==0,"no synchronous acknowledgments");
                WaitPresence(()=>ax.Count==1&&ay.Count==1,"bidirectional authenticated receipts");
                Check(ax[0]&&ay[0]&&lastX==reply&&lastY==big&&idX==mid&&idY==mid,"300 Chinese characters and emoji");
                Check(firstX.Length==1005&&!firstX.Skip(52).Take(12).SequenceEqual(firstY.Skip(52).Take(12))&&
                    !Encoding.UTF8.GetString(firstY).Contains("好友收到")&&!Encoding.UTF8.GetString(firstX).Contains(mid),
                    "bounded opaque datagrams, random independent nonces");
                string next=Guid.NewGuid().ToString("N");int acks=0;
                y.TestChatWire=b=>{if(b.Length==105&&++acks==1)return null;return b;};
                Check(x.SendChat(y.Id,next,"丢包重发"),"accept for retry");
                WaitPresence(()=>ax.Count==2,"dropped ACK recovered");
                Check(ax[1]&&recY==2&&acks>=2,"duplicate transport retry acknowledged once");
                Check(x.SendChat(y.Id,next,"丢包重发"),"manual retry accepted");
                WaitPresence(()=>ax.Count==3,"manual retry re-acknowledged");
                Check(ax[2]&&recY==2&&recX==1,"manual retry not redisplayed");
                x.TestChatTimeout(1050);
                x.TestChatWire=b=>{b[64]^=1;return b;};
                Check(x.SendChat(y.Id,Guid.NewGuid().ToString("N"),"被篡改"),"submit altered frame test");
                WaitPresence(()=>ax.Count==4,"authentication failure times out");
                Check(!ax[3]&&recY==2,"invalid tag is neither displayed nor acknowledged");
                x.TestChatWire=b=>null;
                for(int i=0;i<5;i++)Check(x.SendChat(y.Id,Guid.NewGuid().ToString("N"),"未决 "+i),"accept burst");
                Check(!x.SendChat(y.Id,Guid.NewGuid().ToString("N"),"限速"),"burst cap");
                y.Dispose();WaitPresence(()=>ax.Count==9&&!x.CanChat(y.Id),"offline clears pending sends");
                Check(!ax.Skip(4).Any(ok=>ok)&&!x.SendChat(y.Id,mid,"离线"),"exact negative receipts for pending sends");
                Pump(220);Check(ax.Count==9,"no late or duplicate acknowledgements");
            }
            LegacyChat(ui);ChatReceiptTests(ui);MessageOrder(ui);
            Console.WriteLine("PASS LAN chat capability, old peer, same GUID duplex, strict Unicode, AES-GCM, lost ACK, retries, tamper, throttling and offline");
        }
    }
}
#endif
