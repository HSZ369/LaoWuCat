using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace LaoWuCat
{
    internal sealed class CardChatLine
    {
        internal readonly int Seat;
        internal readonly string Name,Text;
        internal readonly DateTime Time;
        internal readonly long Number;
        internal CardChatLine(int seat,string name,string text,long number)
        {
            Seat=seat;Name=name;Text=text;Number=number;Time=DateTime.Now;
        }
    }

    internal sealed partial class CardRoom
    {
        // Authenticated CardWire is ordered. This small separate envelope never
        // consumes a play receipt, depends on a turn, or enters a hand replay.
        // R: membership and capability. S: text submitted to host. M: host echo.
        const string ChatPrefix="CT1|";
        internal const int ChatLimit=80;
        const int HistorySize=40;
        static readonly CultureInfo ChatCulture=CultureInfo.InvariantCulture;
        readonly Queue<CardChatLine> chatLines=new Queue<CardChatLine>(HistorySize);
        readonly HashSet<Guest> chatPeers=new HashSet<Guest>();
        readonly Dictionary<Guest,long> chatLast=new Dictionary<Guest,long>();
        string chatSession="";
        bool chatDirty,chatEnabled;
        long chatNumber,chatSentAt;

        internal Func<string,bool> AllowsTableChat {private get;set;}
        // Null means the roster or capability changed. Consumers must also
        // clear any old bubble and unsent draft on a membership boundary.
        internal event Action<CardChatLine> ChatReceived;
        internal CardChatLine[] ChatHistory {get{return chatLines.ToArray();}}
        internal bool CanChat
        {
            get{
                if(!Connected)return false;
                if(Hosting&&guests.Count==0)return true;
                // Discovery and the authenticated connection travel over
                // different transports. The roster can arrive first. Still
                // require BOTH a negotiated host and its table control.
                if(!Hosting&&chatEnabled&&guests.Count==1&&!chatPeers.Contains(guests[0]))
                    ChatCapability(guests[0]);
                return chatEnabled&&!chatDirty&&chatSession.Length==32&&chatPeers.Count==guests.Count;
            }
        }
        internal string ChatStatus
        {
            get{
                if(Disposed)return "牌桌已关闭";
                if(!Connected)return "正在连接牌桌";
                if(!CanChat)return "同桌聊天需要所有人升级至 8.6.0";
                return Hosting&&guests.Count==0?"单人牌桌 · 仅自己可见":"仅本桌可见 · 换人即清空";
            }
        }
        void ClearChat()
        {
            chatLines.Clear();chatNumber=chatSentAt=0;chatLast.Clear();
        }
        void ChatRosterChanged()
        {
            chatDirty=Hosting;
            chatEnabled=false;
            chatSession=Hosting?Guid.NewGuid().ToString("N"):"";
            ClearChat();
            if(ChatReceived!=null)ChatReceived(null);
        }
        void ChatCapability(Guest g)
        {
            // Pin the advertised capability to this connection. Do not rely
            // on recurring discovery beacons remaining fresh throughout play.
            if(!chatPeers.Contains(g)&&AllowsTableChat!=null&&AllowsTableChat(g.Id))chatPeers.Add(g);
        }
        void ChatJoin(Guest g)
        {
            ChatCapability(g);
            ChatRosterChanged();
        }
        void ChatLeave(Guest g)
        {
            chatPeers.Remove(g);
            ChatRosterChanged();
        }
        void CloseChat()
        {
            ClearChat();chatPeers.Clear();
            chatEnabled=chatDirty=false;chatSession="";
            var notify=ChatReceived;ChatReceived=null;
            if(notify!=null)notify(null);
        }
        void ChatPublish()
        {
            if(!Hosting||!Connected)return;
            if(chatPeers.Count<guests.Count){
                int previous=chatPeers.Count;
                foreach(var g in guests)ChatCapability(g);
                // A late capability can enable an otherwise silent room once.
                // Already negotiated tables never rotate on ordinary moves.
                if(!chatDirty&&previous<guests.Count&&chatPeers.Count==guests.Count)
                    ChatRosterChanged();
            }
            if(!chatDirty)return;
            bool all=chatPeers.Count==guests.Count;
            string control=ChatPrefix+"R|"+chatSession+(all?"|1":"|0");
            // No old client ever receives a chat frame, including the control
            // itself. A mixed table pauses the feature for everyone.
            bool ok=true;
            foreach(var peer in guests)if(chatPeers.Contains(peer)&&!peer.Wire.Send(control))ok=false;
            chatDirty=!ok;
            if(!ok)return; // retry on the next normal table update
            chatEnabled=all;
        }

        static bool ChatText(string input,out string text)
        {
            text=null;
            if(String.IsNullOrWhiteSpace(input)||input.Length>ChatLimit)return false;
            bool readable=false;
            for(int i=0;i<input.Length;i++){
                char ch=input[i];
                bool pair=Char.IsSurrogatePair(input,i);
                if(Char.IsSurrogate(ch)&&!pair)return false;
                var kind=Char.GetUnicodeCategory(input,i);
                if(kind==UnicodeCategory.Control||kind==UnicodeCategory.LineSeparator||
                   kind==UnicodeCategory.ParagraphSeparator||kind==UnicodeCategory.Format&&ch!='\u200d')return false;
                if(kind!=UnicodeCategory.SpaceSeparator&&kind!=UnicodeCategory.NonSpacingMark&&
                    kind!=UnicodeCategory.EnclosingMark&&kind!=UnicodeCategory.Format)readable=true;
                if(pair)i++;
            }
            if(!readable)return false;
            text=input.Trim();return true;
        }
        internal bool SendChat(string text,out string error)
        {
            error="";
            if(!CanChat){error=ChatStatus;return false;}
            string clean;
            if(!ChatText(text,out clean)){
                error=text!=null&&text.Length>ChatLimit?"消息最多 "+ChatLimit+" 个字符":"请输入有效的单行消息";
                return false;
            }
            long now=Stopwatch.GetTimestamp();
            if(chatSentAt!=0&&now-chatSentAt<Stopwatch.Frequency*4/5){
                error="发得太快了，请稍等一下";return false;
            }
            if(Hosting){
                chatSentAt=now;
                ChatRelay(0,clean);return true;
            }
            // The host echo is the only source of history, even for the
            // submitting guest. No claimed sender, nickname, or wall clock.
            if(!guests[0].Wire.Send(ChatPrefix+"S|"+chatSession+"|"+clean)){
                error="聊天连接繁忙，请稍后再试";return false;
            }
            chatSentAt=now;return true;
        }
        void ChatRecord(int seat,long number,string body)
        {
            chatNumber=number;
            var line=new CardChatLine(seat,People[seat].Name,body,number);
            if(chatLines.Count>=HistorySize)chatLines.Dequeue();
            chatLines.Enqueue(line);
            if(ChatReceived!=null)ChatReceived(line);
        }
        void ChatRelay(int seat,string body)
        {
            long number=chatNumber+1;
            if(guests.Count!=0){
                string frame=ChatPrefix+"M|"+chatSession+"|"+number.ToString(ChatCulture)+"|"+seat.ToString(ChatCulture)+"|"+body;
                // Chat is best effort. Never abort or resettle a game because a
                // nonessential notification could not enter one peer's queue.
                foreach(var peer in guests)if(peer.Online&&chatPeers.Contains(peer))peer.Wire.Send(frame);
            }
            ChatRecord(seat,number,body);
        }
        static readonly char[] ChatSep={'|'};
        bool ReceiveChat(Guest g,string wire)
        {
            if(wire==null||!wire.StartsWith(ChatPrefix,StringComparison.Ordinal))return false;
            if(wire.Length>160||!Connected)return true;
            // Split a bounded number of fields. Literal pipes, quotes and
            // JSON-looking text are just characters in the last field.
            string content;
            if(Hosting){
                if(!chatPeers.Contains(g)||!CanChat)return true;
                string[] fields=wire.Split(ChatSep,4);
                if(fields.Length!=4||fields[1]!="S"||fields[2]!=chatSession||!ChatText(fields[3],out content))return true;
                long previous,now=Stopwatch.GetTimestamp();
                if(chatLast.TryGetValue(g,out previous)&&now-previous<Stopwatch.Frequency/2)return true;
                int seat=guests.IndexOf(g)+1;
                if(seat<=0||seat>=People.Length||People[seat].AI)return true;
                chatLast[g]=now;
                ChatRelay(seat,content);
                return true;
            }
            string[] f=wire.Split(ChatSep,6);
            if(f.Length==4&&f[1]=="R"){
                Guid session;
                if(!Guid.TryParseExact(f[2],"N",out session)||session==Guid.Empty||(f[3]!="0"&&f[3]!="1"))return true;
                if(chatSession==f[2])return true;
                chatSession=f[2];chatEnabled=f[3]=="1";ClearChat();
                if(ChatReceived!=null)ChatReceived(null);
                return true;
            }
            int sender;long seq;
            if(!CanChat||f.Length!=6||f[1]!="M"||f[2]!=chatSession||
               !Int64.TryParse(f[3],NumberStyles.None,ChatCulture,out seq)||seq<=chatNumber||
               !Int32.TryParse(f[4],NumberStyles.None,ChatCulture,out sender)||sender<0||sender>=People.Length||
               People[sender].AI||!ChatText(f[5],out content))return true;
            ChatRecord(sender,seq,content);
            return true;
        }
    }
}
