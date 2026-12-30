using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Threading;

namespace LaoWuCat
{
    internal sealed partial class LanPresence
    {
        internal event Action<LanLink,bool,LanPlayer,int,int> CardMatched;
        internal bool CardInvitation {get{return offer!=null&&offer.Mode==Mode.Cards;}}
        internal int CardKind {get{return CardInvitation?offer.Game:-1;}}
        internal int CardUnit {get{return CardInvitation?offer.Unit:0;}}
        internal bool CanCards(string peerId)
        {
            return CanChat(peerId)&&Now<peers[peerId].CardsUntil;
        }
        internal void InviteCards(string peerId,int game,int unit)
        {
            Invite(peerId,Mode.Cards,game,unit);
        }
        sealed class Seat
        {
            internal LanLink Link;
            internal string Id;
            internal bool Hosting;
            internal int Game,Unit;
        }
        // The room owns links after transfer. These references only prevent
        // conflicting invites before the next UI update marks us busy.
        readonly List<Seat> seats=new List<Seat>(CardRules.Max(2)-1);
        void AddSeat(Offer pair,bool hosting)
        {
            seats.RemoveAll(s=>s.Link.IsStopped);
            seats.Add(new Seat{Link=pair.Link,Id=pair.Peer.Card.Id,Hosting=hosting,Game=pair.Game,Unit=pair.Unit});
        }
        bool Busy {get{return me.Busy||Now<reserved||seats.Any(s=>!s.Link.IsStopped);}}
        bool InvitingToTable {get{return CardInvitation&&offer.Initiator;}}
        static bool ValidCards(int game,int unit)
        {
            return CardRules.Valid(game,unit);
        }
        bool CanInviteCards(string id,int game,int unit)
        {
            if(!ValidCards(game,unit)){Notify("牌桌设置无效，请重新选择。");return false;}
            if(!CanCards(id)){Notify("对方暂不支持棋牌，请确认双方已升级到 8.4.0。");return false;}
            if(CardRules.IsMahjong(game)&&!CanMahjong(id)){Notify("邀请打麻将需要双方升级到 8.6.0。");return false;}
            if(CardRules.Advanced(game)&&!CanWild(id)){Notify("癞子或不封倍场需要双方升级到 8.7.0。");return false;}
            seats.RemoveAll(s=>s.Link.IsStopped);
            if(Now<reserved||seats.Any(s=>!s.Hosting||s.Game!=game||s.Unit!=unit)){
                Notify("请先离开当前房间。");return false;
            }
            if(seats.Any(s=>s.Id==id)){Notify("好友已在牌桌中。");return false;}
            if(seats.Count>=CardRules.Max(game)-1){Notify("牌桌已满。");return false;}
            if(seats.Count>=3&&(!CanSixCards(id)||seats.Any(s=>!CanSixCards(s.Id)))){
                Notify("五人及以上德州牌桌需要所有人升级到 8.5.0。");return false;
            }
            return true;
        }
        void RequestCards(Peer peer,string key,string[] f)
        {
            int game,unit;
            if(f.Length!=7||!Int32.TryParse(f[5],System.Globalization.NumberStyles.None,Inv,out game)||
                !Int32.TryParse(f[6],System.Globalization.NumberStyles.None,Inv,out unit)||
                !ValidCards(game,unit)||CardRules.IsMahjong(game)&&!CanMahjong(peer.Card.Id)||CardRules.Advanced(game)&&!CanWild(peer.Card.Id)||
                f[5]!=game.ToString(Inv)||f[6]!=unit.ToString(Inv))return;
            Request(peer,key,Mode.Cards,game,unit);
        }

        // The guest signs in to this table with an encrypted approval before
        // any socket is allocated. The host answers with an encrypted code.
        // Both fit the original UDP size limit and cover the same terms and
        // invitation. The proof used for K is not exposed until this exchange.
        static string Terms(Offer pair)
        {
            return "P1|"+pair.Game.ToString(Inv)+"|"+pair.Unit.ToString(Inv)+"|"+pair.Key+"|";
        }
        bool CurrentCardStep(Offer pair)
        {
            if(offer!=pair)return false;
            if(!Expired())return true;
            Drop("T","邀请已超时。");Flush();return false;
        }
        void SealCardEnvelope()
        {
            var pair=offer;
            var p=pair.Peer;
            var target=p.Card.Id;var publicKey=p.Chat.Key;
            var body=Encoding.ASCII.GetBytes(Terms(pair)+pair.Reply+(pair.Initiator?"|"+pair.Link.Code:""));
            pair.Step=Step.Sealing;pair.Packet=null;pair.Until=Now+9000;dirty=true;
            if(!OnWorker(p,()=>crypto.Seal(publicKey,target,body),packet=>{
                if(!CurrentCardStep(pair))return;
                if(packet==null)PairError();
                else Advance(pair.Initiator?Step.Hosting:Step.Accepted,pair.Initiator?"M":"A","|"+Convert.ToBase64String(packet));
                Flush();
            }))PairError();
        }
        void OpenCardEnvelope(string envelope)
        {
            var pair=offer;
            var p=pair.Peer;
            var sender=p.Card.Id;var publicKey=p.Chat.Key;
            string terms=Terms(pair)+(pair.Initiator?"":pair.Reply+"|");
            byte[] packet;
            try{packet=Convert.FromBase64String(envelope);}
            catch(FormatException){return;}
            if(packet.Length!=LanChatCrypto.Header+terms.Length+(pair.Initiator?24:27)||
                Encoding.ASCII.GetString(packet,0,52)!="LWC3"+sender+Id)return;
            pair.Step=Step.Opening;pair.Packet=null;pair.Until=Now+9000;dirty=true;
            if(!OnWorker(p,()=>crypto.Open(publicKey,sender,packet),body=>{
                if(!CurrentCardStep(pair))return;
                string text=body==null?"":Encoding.ASCII.GetString(body);
                if(!text.StartsWith(terms,StringComparison.Ordinal)){PairError();Flush();return;}
                string value=text.Substring(terms.Length);
                if(pair.Initiator){
                    if(ValidToken(value))HostAfterApproval(value);else PairError();
                }else{
                    try{pair.Link=LanLink.PairedJoin(route,p.Address.Address,value);}
                    catch(ArgumentException){}
                    catch(InvalidOperationException){}
                    if(pair.Link==null)PairError();
                    else Advance(Step.Joining,"K","|"+pair.Reply);
                }
                Flush();
            }))PairError();
        }
    }

    // One guest per connection. Only the room owner decides which part of the
    // table a particular player may see. No shared broadcast payload or keys.
    internal sealed class CardWire : IDisposable
    {
        readonly Dispatcher ui;
        readonly LanLink link;
        bool disposed,started;
        int pending;
        internal event Action Connected;
        internal event Action<string> Received,Closed;

        internal CardWire(Dispatcher ui,LanLink link)
        {
            if(ui==null||link==null)throw new ArgumentNullException();
            this.ui=ui;this.link=link;
            link.UseCardFrames();
            link.Connected+=OnConnected;
            link.Received+=OnData;
            link.Closed+=OnClosed;
        }
        internal void Start()
        {
            if(disposed||started)return;
            started=true;
            try{link.Start();}
            catch(InvalidOperationException ex){OnClosed(ex.Message);}
        }
        internal bool Send(string data){return started&&!disposed&&link.Send(data);}
        void Post(Action callback)
        {
            if(ui.HasShutdownStarted){link.Dispose();return;}
            ui.BeginInvoke(DispatcherPriority.Normal,new Action(delegate{if(!disposed)callback();}));
        }
        void OnConnected(){Post(delegate{if(Connected!=null)Connected();});}
        void OnData(string data)
        {
            // A stuck dispatcher cannot accumulate an unbounded message queue.
            if(Interlocked.Increment(ref pending)>32)throw new InvalidDataException();
            Post(delegate{
                Interlocked.Decrement(ref pending);
                if(Received!=null)Received(data);
            });
        }
        void OnClosed(string reason)
        {
            Post(delegate{
                Dispose();
                if(Closed!=null)Closed(reason);
            });
        }
        public void Dispose()
        {
            if(disposed)return;
            disposed=true;
            link.Connected-=OnConnected;
            link.Received-=OnData;
            link.Closed-=OnClosed;
            link.Dispose();
        }
    }

    // Card frames use a distinct handshake and a two-byte length. LanLink
    // authenticates both ephemeral keys in its normal challenge and every
    // ciphertext in sequence. A socket worker alone owns this CNG context.
    internal sealed class CardFrames : IDisposable
    {
        const int MaxBytes=16*1024;
        internal const int MaxWire=MaxBytes+LanChatCrypto.Header;
        static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);
        LanChatCrypto box;
        string peer,key;
        internal byte[] Hello()
        {
            if(box==null)box=new LanChatCrypto();
            return Encoding.ASCII.GetBytes("LCP1"+box.Id+box.PublicKey);
        }
        internal void Identify(byte[] hello)
        {
            if(Encoding.ASCII.GetString(hello,0,4)!="LCP1")throw new InvalidDataException();
            peer=Encoding.ASCII.GetString(hello,4,24);
            key=Encoding.ASCII.GetString(hello,28,96);
            if(peer==box.Id||!LanChatCrypto.Matches(peer,key))throw new InvalidDataException();
        }
        static bool Valid(string text)
        {
            if(string.IsNullOrWhiteSpace(text)||text.Length>MaxBytes)return false;
            foreach(char c in text)if(c<' '&&c!='\n'&&c!='\r'&&c!='\t')return false;
            return true;
        }
        internal static bool Encode(string text,out byte[] bytes)
        {
            bytes=null;
            if(!Valid(text))return false;
            try{
                if(Utf8.GetByteCount(text)>MaxBytes)return false;
                bytes=Utf8.GetBytes(text);return true;
            }catch(EncoderFallbackException){return false;}
        }
        internal byte[] Seal(byte[] bytes){return box.Seal(key,peer,bytes);}
        internal string Open(byte[] packet)
        {
            if(Encoding.ASCII.GetString(packet,0,52)!="LWC3"+peer+box.Id)throw new InvalidDataException();
            string text;
            try{text=Utf8.GetString(box.Open(key,peer,packet));}
            catch(DecoderFallbackException){throw new InvalidDataException();}
            if(!Valid(text))throw new InvalidDataException();
            return text;
        }
        public void Dispose(){if(box!=null)box.Dispose();}
    }
}
