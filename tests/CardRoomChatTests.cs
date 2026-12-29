#if TEST
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Threading;

namespace LaoWuCat
{
    // Test-only observation helpers. Do not expose the wire to the UI.
    internal sealed partial class CardRoom
    {
        internal string ChatTestSession{get{return chatSession;}}
        internal string ChatTestClock
        {
            get{return String.Join(":",round,revision,sent,next.Ticks,waiting,approved,Status);}
        }
        internal void ChatTestAllowNext(){chatSentAt=0;chatLast.Clear();}
        internal void ChatTestDeliver(int index,string frame){Receive(guests[index],frame);}
    }

    internal static class CardRoomChatTests
    {
        static int assertions;
        static void Assert(bool ok,string label)
        {
            if(!ok)throw new InvalidOperationException("Table chat: "+label);
            assertions++;
        }
        static void Pump(int ms)
        {
            var f=new DispatcherFrame();
            var t=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(ms)};
            t.Tick+=delegate{t.Stop();f.Continue=false;};
            t.Start();Dispatcher.PushFrame(f);
        }
        static void Wait(Func<bool> condition,string label)
        {
            var sw=Stopwatch.StartNew();
            while(!condition()&&sw.ElapsedMilliseconds<7500)Pump(8);
            Assert(condition(),"timeout "+label);
        }
        static void Say(CardRoom r,string s)
        {
            string error;
            Assert(r.SendChat(s,out error),"send "+error);
        }
        static PetState StateFor(int seat)
        {
            return new PetState{Nickname="测试"+seat,Skin="orange",Total=30000000+seat};
        }
        static LanPlayer Person(int index)
        {
            return new LanPlayer{Id=Convert.ToBase64String(Enumerable.Repeat((byte)(index+1),18).ToArray()),
                Name="测试"+index,Skin="orange",Total=30000000+index};
        }
        static void Local(int kind)
        {
            var s=StateFor(0);int changes=0,saves=0,lines=0;
            using(var room=new CardRoom(s,()=>saves++,true,kind,0,CardRules.Max(kind))){
                room.Changed+=()=>changes++;
                room.ChatReceived+=line=>{if(line!=null)lines++;};
                Assert(room.CanChat&&room.Humans==1&&room.ChatHistory.Length==0,"AI lobby only");
                string fault;
                foreach(string bad in new[]{null,"","  ","\n","a\rb","a\u2028b","\u202eabc","\u200d","\ud835",
                    "\udc00","ok\u0001","x\t",new string('a',CardRoom.ChatLimit+1)})
                    Assert(!room.SendChat(bad,out fault)&&!String.IsNullOrEmpty(fault),"bad text");
                Say(room,"  中文 🎴 | \"__type\"  ");
                Assert(room.ChatHistory.Single().Text=="中文 🎴 | \"__type\""&&room.ChatHistory[0].Seat==0,"safe literal body");
                Assert(!room.SendChat("太快",out fault)&&fault.Length>0,"rate limit");
                room.ChatTestAllowNext();Say(room,new string('中',CardRoom.ChatLimit));
                for(int n=1;n<=44;n++){room.ChatTestAllowNext();Say(room,"牌局-"+n);}
                var log=room.ChatHistory;
                Assert(log.Length==40&&log.First().Text=="牌局-5"&&log.Last().Text=="牌局-44"&&lines==46,"bounded history");
                log[0]=null;
                Assert(room.ChatHistory[0]!=null&&changes==0&&saves==0,"no mutable history alias or redraw");
                Assert(room.Begin(),"single-player deal");
                int count=changes;
                string stamp=room.ChatTestClock;
                room.ChatTestAllowNext();Say(room,"进行中");
                Assert(changes==count&&stamp==room.ChatTestClock&&saves==0,"local turn unaffected");
                room.Dispose();
                Assert(!room.CanChat&&room.ChatHistory.Length==0&&!room.SendChat("已关闭",out fault),"disposed room");
            }
        }
        sealed class Table : IDisposable
        {
            internal readonly List<CardRoom> Rooms=new List<CardRoom>();
            internal readonly List<PetState> States=new List<PetState>();
            internal readonly List<CardWire> Wires=new List<CardWire>();
            internal readonly HashSet<string> Capabilities=new HashSet<string>();
            internal readonly int Kind,Size;
            internal int Saves,Changes,Resets,Messages,OldFrames;
            internal CardRoom Host{get{return Rooms[0];}}
            internal Table(int kind)
            {
                Kind=kind;Size=CardRules.Max(kind);
                var h=New(0);
                h.AllowsTableChat=id=>Capabilities.Contains(id);
                Wires.Add(null);
            }
            CardRoom New(int slot)
            {
                var state=StateFor(slot);States.Add(state);
                var room=new CardRoom(state,()=>Saves++,slot==0,Kind,5000,Size);
                room.Changed+=()=>Changes++;
                room.ChatReceived+=message=>{if(message==null)Resets++;else Messages++;};
                Rooms.Add(room);return room;
            }
            internal void Add(int slot,bool modern=true)
            {
                var r=New(slot);
                var person=Person(slot);
                if(modern)Capabilities.Add(person.Id);else Capabilities.Remove(person.Id);
                r.AllowsTableChat=id=>modern;
                var ui=Dispatcher.CurrentDispatcher;
                var hostLink=LanLink.TestHost();
                var remote=LanLink.TestJoin(hostLink.Code);
                hostLink.InvitedSkin=remote.InvitedSkin="orange";
                var wire=new CardWire(ui,remote);
                if(!modern)wire.Received+=raw=>{if(raw.StartsWith("CT1|",StringComparison.Ordinal))OldFrames++;};
                Wires.Add(wire);
                Host.Add(new CardWire(ui,hostLink),person);
                r.Add(wire,Person(0));
                Wait(()=>Rooms.All(x=>x.Connected&&x.Humans==Rooms.Count&&x.CanChat==modern&&(!modern||x.ChatTestSession==Host.ChatTestSession)),"new member "+slot);
            }
            internal void Next()
            {
                foreach(var room in Rooms)room.ChatTestAllowNext();
            }
            internal void Remove(int position)
            {
                var leaving=Rooms[position];
                Rooms.RemoveAt(position);Wires.RemoveAt(position);States.RemoveAt(position);
                leaving.Dispose();
                Wait(()=>Rooms.All(r=>r.Humans==Rooms.Count&&r.CanChat&&r.ChatTestSession==Host.ChatTestSession&&r.ChatHistory.Length==0),"roster replacement");
                Assert(leaving.ChatHistory.Length==0&&!leaving.CanChat,"departing client wiped");
            }
            internal void All(int number,int seat,string body)
            {
                Wait(()=>Rooms.All(r=>r.ChatHistory.Length>=number),"line "+number);
                foreach(var r in Rooms){
                    var history=r.ChatHistory;
                    Assert(history.Length==number,"no doubled sender echo");
                    var line=history.Last();
                    Assert(line.Number==number&&line.Seat==seat&&line.Text==body&&line.Name==Host.People[seat].Name,"sender and order");
                }
            }
            internal void Ready()
            {
                foreach(var guest in Rooms.Skip(1))Assert(guest.ToggleReady(),"ready sent");
                Wait(()=>Rooms.Skip(1).All(g=>g.Ready&&!g.Pending)&&Host.CanStart,"ready ack");
            }
            public void Dispose(){foreach(var r in Rooms)r.Dispose();}
        }
        static void Session(int kind)
        {
            using(var table=new Table(kind)){
                var host=table.Host;
                Say(host,"独自练习");
                for(int i=1;i<table.Size;i++)table.Add(i);
                var participants=table.Rooms;
                Assert(participants.All(r=>r.CanChat&&r.ChatHistory.Length==0&&r.Humans==table.Size),"all eligible privacy");
                var stamps=participants.Select(r=>r.ChatTestClock).ToArray();
                int changes=table.Changes,saves=table.Saves,resets=table.Resets;
                string epoch=host.ChatTestSession;
                table.Capabilities.Clear(); // expiry of a discovery beacon is not a seat change
                var last=participants.Last();
                Say(last,"同桌 | 🎴 __type");
                table.All(1,table.Size-1,"同桌 | 🎴 __type");
                Assert(changes==table.Changes&&saves==table.Saves&&stamps.SequenceEqual(participants.Select(r=>r.ChatTestClock)),
                    "no change of revision, timeout, save, status or redraw");
                table.Next();
                foreach(var g in participants.Skip(1))Assert(g.ToggleReady(),"concurrent ready");
                Assert(last.Pending,"waiting for ready confirmation");
                Say(last,"准备好啦");
                Assert(last.Pending,"outgoing chat cannot acknowledge ready");
                Wait(()=>host.CanStart&&participants.Skip(1).All(r=>r.Ready&&!r.Pending),"all ready");
                Assert(host.Begin(),"deal");
                table.All(2,last.Me,"准备好啦");
                Wait(()=>participants.All(r=>r.Playing),"deal received");
                table.Next();
                stamps=participants.Select(r=>r.ChatTestClock).ToArray();
                changes=table.Changes;saves=table.Saves;
                Say(host,"开局");
                table.All(3,0,"开局");
                Assert(changes==table.Changes&&saves==table.Saves&&stamps.SequenceEqual(participants.Select(r=>r.ChatTestClock)),"in-play delivery independent");
                // Alternate sockets must be able to send in the same instant,
                // even when a turn advances while the submissions are in flight.
                table.Next();
                foreach(var r in participants)Say(r,"座位"+r.Me);
                host.TestStep();
                int wanted=3+participants.Count;
                Wait(()=>participants.All(r=>r.ChatHistory.Length==wanted),"simultaneous sends");
                var canonical=host.ChatHistory.Skip(3).ToArray();
                Assert(canonical.Select(l=>l.Seat).Distinct().Count()==participants.Count&&
                       canonical.All(l=>l.Text=="座位"+l.Seat),"identity from live connections");
                foreach(var r in participants)
                    Assert(r.ChatHistory.Skip(3).Select(l=>l.Text).SequenceEqual(canonical.Select(l=>l.Text)),"same order on every peer");
                int steps=1;
                while(host.Playing&&steps++<310){
                    host.TestStep();
                    Pump(28);
                }
                Wait(()=>participants.All(r=>r.View!=null&&r.View.Over),"all received result");
                Assert(steps<310&&table.States.All(s=>s.CardRounds==1),"full hand settled once");
                Assert(host.ChatTestSession==epoch&&resets==table.Resets,"no handshake reset on broadcast");
                table.Next();
                var balances=table.States.Select(s=>s.CardCoins).ToArray();
                saves=table.Saves;changes=table.Changes;
                Say(last,"下局见");
                table.All(wanted+1,last.Me,"下局见");
                Assert(saves==table.Saves&&changes==table.Changes&&balances.SequenceEqual(table.States.Select(s=>s.CardCoins)),"post-game chat cannot settle");
                host.Lobby();
                Wait(()=>participants.All(r=>r.View==null),"back to lobby");
                Assert(participants.All(r=>r.ChatHistory.Length==wanted+1)&&resets==table.Resets,"history for same seats");
                Console.WriteLine("PASS encrypted chat game="+kind+" seats="+table.Size+" hands=1 steps="+steps+
                    " confirmations="+table.Messages);
            }
        }
        static void Compatibility()
        {
            using(var table=new Table(2)){
                table.Add(1);table.Add(2);
                var host=table.Host;var first=table.Rooms[1];var next=table.Rooms[2];
                var session=host.ChatTestSession;
                string fault;
                string forged="CT1|M|"+session+"|1|0|假名字";
                host.ChatTestDeliver(0,forged);
                host.ChatTestDeliver(0,"CT1|R|"+Guid.NewGuid().ToString("N")+"|1");
                host.ChatTestDeliver(0,"CT1|S|"+session+"|"+new string('x',200));
                host.ChatTestDeliver(0,"CT1|S|"+session+"|\u202e伪造");
                host.ChatTestDeliver(0,"CT1|S|obsolete|stale");
                first.ChatTestDeliver(0,"CT1|M|"+session+"|1|5|机器人");
                first.ChatTestDeliver(0,"CT1|M|"+session+"|1|99|空席");
                first.ChatTestDeliver(0,"CT1|S|"+session+"|坏帧");
                first.ChatTestDeliver(0,"CT1|M|"+session+"|1|2|\u200b");
                Assert(host.ChatTestSession==session&&table.Rooms.All(r=>r.ChatHistory.Length==0&&r.CanChat),"bad or spoofed data ignored");
                Say(first,"0|仅是文本");
                table.All(1,1,"0|仅是文本");
                host.ChatTestDeliver(0,"CT1|S|"+session+"|太快");
                first.ChatTestDeliver(0,"CT1|M|"+session+"|1|2|重发");
                first.ChatTestDeliver(0,"CT1|R|"+session+"|1");
                Assert(host.ChatHistory.Length==1&&first.ChatHistory.Length==1,"server pacing and replay");
                table.Remove(1);
                Assert(first.Disposed&&next.Me==1&&next.ChatTestSession!=session,"renumbered cleanly");
                host.ChatTestDeliver(0,"CT1|S|"+session+"|旧消息");
                next.ChatTestDeliver(0,"CT1|M|"+session+"|2|1|旧回声");
                Assert(host.ChatHistory.Length==0&&next.ChatHistory.Length==0,"previous roster cannot bleed into new table");
                Say(next,"换座");table.All(1,1,"换座");
                Assert(host.ChatHistory.Single().Name=="测试2","host assigns fresh identity");
                table.Add(3,false);
                Assert(table.Rooms.All(r=>!r.CanChat&&r.ChatHistory.Length==0),"older peer suspends whole table");
                foreach(var r in table.Rooms)Assert(!r.SendChat("不能发送",out fault)&&fault.Length>0,"no unsupported frames");
                table.Ready();
                Pump(50);
                Assert(table.OldFrames==0&&table.Host.CanStart,"legacy table still operational, zero chat frames");
                table.Remove(2);
                Assert(table.OldFrames==0,"no control packets to old client");
                Say(next,"已恢复");table.All(1,1,"已恢复");
                table.Add(4);
                Assert(table.Rooms.All(r=>r.ChatHistory.Length==0),"joining member gets no prior history");
                host.Dispose();
                Wait(()=>table.Rooms.All(r=>r.Disposed&&r.ChatHistory.Length==0),"disconnect clears everyone");
            }
            using(var table=new Table(2)){
                table.Add(1,false);
                var late=table.Rooms[1];
                Assert(table.OldFrames==0&&!late.CanChat,"no premature handshake");
                table.Capabilities.Add(Person(1).Id);
                Assert(late.ToggleReady(),"ready before reciprocal beacon");
                Wait(()=>table.Host.CanChat&&late.ChatTestSession==table.Host.ChatTestSession&&late.Ready,"late advertisement");
                string fault;
                Assert(!late.SendChat("未确认房主",out fault),"control cannot substitute for advertised capability");
                late.AllowsTableChat=id=>true;
                Assert(late.CanChat,"both independent capability checks now complete");
                Say(late,"已完成协商");table.All(1,1,"已完成协商");
            }
        }
        internal static void Run()
        {
            assertions=0;
            for(int k=0;k<6;k++)Local(k);
            Compatibility();
            for(int k=0;k<6;k++)Session(k);
            Console.WriteLine("PASS table chat language, pacing, roster privacy, old-client gate, ledger isolation, "+assertions+" checks");
        }
    }
}
#endif
