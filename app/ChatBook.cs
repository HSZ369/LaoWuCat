using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    internal enum ChatState { Received, Sending, Delivered, Unconfirmed }

    internal sealed class ChatLine
    {
        internal string Id,Body;
        internal ChatState State;
        internal long Order;
        internal DateTime Time;
        internal bool Mine {get{return State!=ChatState.Received;}}
    }

    // Only in memory. A nickname is neither unique nor stable. Never reuse
    // another session's messages or draft after the peer signs in again.
    internal sealed class ChatThread
    {
        internal const int Limit=100;
        internal LanPlayer Peer;
        internal string Draft="";
        internal bool Muted;
        internal long Changed,Queued;
        internal int Unread;
        internal readonly List<ChatLine> Lines=new List<ChatLine>();
        internal ChatLine Last {get{return Lines.Count==0?null:Lines[Lines.Count-1];}}
        internal bool Pending {get{return Lines.Any(m=>m.State==ChatState.Sending);}}
        internal void Read(){Unread=0;Queued=0;}
        internal void Clear(){Lines.Clear();Draft="";Read();}
        internal void Add(ChatLine line)
        {
            if(Lines.Count>=Limit){
                int i=Lines.FindIndex(m=>m.State!=ChatState.Sending);
                if(i<0)i=0;
                Lines.RemoveAt(i);
            }
            Lines.Add(line);
            Changed=line.Order;
            if(!line.Mine)Unread=Math.Min(Unread+1,Lines.Count(m=>!m.Mine));
        }
    }

    internal sealed class ChatBook
    {
        // The presence roster has at most 96 active peers.
        internal const int Capacity=160;
        readonly Dictionary<string,ChatThread> threads=new Dictionary<string,ChatThread>(StringComparer.Ordinal);
        long order;
        internal IEnumerable<ChatThread> All {get{return threads.Values;}}
        internal int Unread {get{return All.Sum(t=>t.Unread);}}
        internal ChatThread Find(string id)
        {
            ChatThread t;
            return id!=null&&threads.TryGetValue(id,out t)?t:null;
        }
        internal ChatThread Get(LanPlayer peer,ChatThread keep)
        {
            var item=Find(peer.Id);
            if(item==null){
                if(threads.Count>=Capacity){
                    var oldest=All.Where(t=>t!=keep&&!t.Pending)
                        .OrderBy(t=>t.Unread>0).ThenBy(t=>t.Draft.Length>0).ThenBy(t=>t.Changed).FirstOrDefault();
                    if(oldest==null)return null;
                    threads.Remove(oldest.Peer.Id);
                }
                threads[peer.Id]=item=new ChatThread{Changed=++order};
            }
            item.Peer=peer;
            return item;
        }
        internal ChatLine Incoming(LanPlayer peer,string id,string text,ChatThread keep)
        {
            if(!ChatText.Valid(text))return null;
            var t=Get(peer,keep);
            if(t==null||t.Lines.Any(l=>!l.Mine&&l.Id==id))return null;
            var line=new ChatLine{Id=id,Body=text,State=ChatState.Received,Time=DateTime.Now,Order=++order};
            t.Add(line);
            return line;
        }
        internal ChatLine Sent(ChatThread t,string id,string text)
        {
            var line=new ChatLine{Id=id,Body=text,State=ChatState.Sending,Time=DateTime.Now,Order=++order};
            t.Add(line);
            return line;
        }
        internal ChatLine Confirm(string peer,string id,bool success)
        {
            var t=Find(peer);
            var m=t==null?null:t.Lines.FirstOrDefault(l=>l.Mine&&l.Id==id);
            if(m==null||m.State==ChatState.Delivered||(!success&&m.State==ChatState.Unconfirmed))return null;
            m.State=success?ChatState.Delivered:ChatState.Unconfirmed;
            return m;
        }
        internal void Disconnect()
        {
            foreach(var thread in All){
                thread.Queued=0;
                foreach(var m in thread.Lines)if(m.State==ChatState.Sending)m.State=ChatState.Unconfirmed;
            }
        }
        internal void Clear(){threads.Clear();}
    }
}
