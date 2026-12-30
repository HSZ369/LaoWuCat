using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;

namespace LaoWuCat
{
    // The server advances one decision at a time. A wall and legal moves are
    // sufficient to reconstruct every state. Projection never consumes entropy.
    internal sealed class CardMahjong : CardGame
    {
        sealed class Option
        {
            internal string Id,Title,Kind;
            internal int Tile;
            internal int[] Tiles;
            internal Option(string id,string title,string kind="",int tile=-1,int[] tiles=null)
            {Id=id;Title=title;Kind=kind;Tile=tile;Tiles=tiles;}
        }
        sealed class Award
        {
            internal int Seat,Tile,Big;
            internal string Name;
            internal MahjongHu Shape;
        }
        sealed class Bid
        {
            internal int Seat;
            internal Award Win;
            internal List<Option> Options;
        }
        sealed class Hint
        {
            internal int Advice=-1;
            internal int[] Waits=new int[0],Outs=new int[0];
            internal string Tip="";
        }
        sealed class Payment
        {
            internal int From,To,Points;
            internal string Reason;
        }
        readonly bool red;
        readonly int[] wall;
        int head,tail;
        internal int[] InitialWall { get {return (int[])wall.Clone();} }
        internal int NextDealer {get;private set;}
        int Left {get{return tail-head;}}
        readonly List<int>[] rivers=new List<int>[4];
        readonly List<MahjongMeld>[] sets=new List<MahjongMeld>[4];
        readonly int[][] reveal=new int[4][];
        readonly string[][] initial=new string[4][];
        readonly string[] openings=new string[4],lines=new string[4];
        readonly bool[] locked=new bool[4];
        readonly int[] passed={-1,-1,-1,-1};
        readonly bool[,] declined=new bool[4,28];
        readonly Hint[] advice=new Hint[4];
        readonly int[][] waits=new int[4][];
        readonly List<Option> choices=new List<Option>();
        readonly Queue<Bid> queue=new Queue<Bid>();
        readonly List<Award> winners=new List<Award>();
        readonly List<Payment> payments=new List<Payment>();
        readonly List<string> details=new List<string>();
        int[] birds=new int[0],hits=new int[0],focus=new int[0];
        string phase="",claim="";
        int draw=-1,drawer=-1,source=-1,seatOnKong=-1,oldSource=-1;
        int openAt,seaStart=-1,seaTaker=-1,seaTile=-1,seaAsked;
        bool pristine=true,seaDraw,afterBu,capped;
        Option pendingKong;
        Award offered;
        static string Who(int i){return (i+1)+"号";}
        static string F(int tile){return MahjongView.Face(tile);}
        // A replay must compare identically on clients using different Windows
        // number formats (comma, nonbreaking space, etc.).
        static string Signed(long value){return (value>0?"+":"")+value.ToString("N0",CultureInfo.InvariantCulture);}
        static int Next(int i){return (i+1)%4;}
        static int[] Clone(int[] a){return (int[])a.Clone();}

        internal CardMahjong(int unit,long[] risk,int button,int seed,bool red)
            :this(unit,risk,button,seed,red,null){}
        internal CardMahjong(int unit,long[] risk,int button,int seed,bool red,int[] wall)
            :base(unit,risk,button,seed,false)
        {
            if(N!=4||Risk.Any(x=>x!=40L*unit))throw new ArgumentException("麻将需四人，各带入四十个底注");
            this.red=red;
            int length=red?112:108;
            if(wall==null)this.wall=MakeWall(red,seed);
            else{
                if(wall.Length!=length||wall.Any(t=>t<0||t>=length/4)||wall.GroupBy(t=>t).Any(g=>g.Count()!=4))
                    throw new ArgumentException("牌墙不完整或牌面重复过多");
                this.wall=Clone(wall);
            }
            tail=length;NextDealer=-1;
            for(int i=0;i<4;i++){
                rivers[i]=new List<int>();sets[i]=new List<MahjongMeld>();
                reveal[i]=new int[0];openings[i]=lines[i]="";Bets[i]=Risk[i];
            }
            for(int pass=0;pass<13;pass++)for(int j=0;j<4;j++)Hands[(Button+j)%4].Add(this.wall[head++]);
            foreach(var h in Hands)h.Sort();
            drawer=Button;draw=this.wall[head++];Hands[Button].Add(draw);
            for(int i=0;i<4;i++)initial[i]=MahjongSolver.Opening(red,Hands[i].ToArray());
            Say((red?"湖南红中":"长沙麻将")+" · "+Who(Button)+"坐庄");
            Opening();
        }
        // Rejection sampling avoids biased reduction of a random byte. Only
        // explicitly seeded test fixtures use a repeatable pseudorandom stream.
        internal static int[] MakeWall(bool red,int seed)
        {
            var a=Enumerable.Range(0,red?112:108).Select(i=>i/4).ToArray();
            var test=seed==Int32.MinValue?null:new Random(seed);
            using(var os=test==null?RandomNumberGenerator.Create():null){
                var b=new byte[192];int at=b.Length;
                for(int i=a.Length-1;i>0;i--){
                    int k;
                    if(os==null)k=test.Next(i+1);
                    else{
                        int limit=256/(i+1)*(i+1);
                        do{if(at==b.Length){os.GetBytes(b);at=0;}k=b[at++];}while(k>=limit);
                        k%=i+1;
                    }
                    int t=a[i];a[i]=a[k];a[k]=t;
                }
            }
            return a;
        }
        static int[] ForSolver(MahjongMeld m)
        {
            var t=Clone(m.Tiles);if(m.Concealed)t[0]=~t[0];return t;
        }
        int[][] Melds(int i){return sets[i].Select(ForSolver).ToArray();}
        void Decide(int seat,string state,string stage)
        {
            Turn=seat;phase=state;Stage=stage;offered=null;choices.Clear();
            Array.Clear(advice,0,4);
        }
        void Add(string id,string title){choices.Add(new Option(id,title));}
        void Offer(Award winner,bool force)
        {
            offered=winner;
            Add("hu",winner.Shape.FourRed?"胡 · 四红中":"胡牌");
            if(!force)Add("pass","过");
        }
        void Opening()
        {
            while(openAt<4){
                int seat=(Button+openAt++)%4;
                if(initial[seat].Length==0)continue;
                Decide(seat,"opening",red?"起手胡牌":"起手亮牌");
                if(red){
                    var shape=MahjongSolver.Win(true,Hands[seat].ToArray(),Melds(seat));
                    Offer(new Award{Seat=seat,Tile=27,Name="四红中",Shape=shape},true);
                }else{Add("show","亮牌计分");Add("pass","过");}
                return;
            }
            Self(Button);
        }
        void ResetPass(int seat,bool drew)
        {
            passed[seat]=-1;
            if(drew)for(int j=0;j<28;j++)declined[seat,j]=false;
        }
        void NewDraw(int seat,bool replacement=false,bool sea=false)
        {
            if(Left==0){End(-1);return;}
            if(!red&&Left==1&&!replacement&&!sea){
                seaStart=seat;seaAsked=0;AskSea();return;
            }
            if(sea)seaTaker=seat;
            ResetPass(seat,true);
            afterBu=replacement&&!red;seaDraw=sea;
            drawer=seat;draw=replacement?wall[--tail]:wall[head++];
            if(sea)seaTile=draw;
            Hands[seat].Sort();Hands[seat].Add(draw);waits[seat]=null;
            Labels[seat]=sea?"海底摸牌":replacement?"补牌":"摸牌";
            Self(seat);
        }
        void AskSea()
        {
            if(seaAsked==4){End(-1);return;}
            int seat=(seaStart+seaAsked++)%4;
            Decide(seat,"sea","海底漫游");
            Add("take","要海底");Add("pass","不要");
        }
        void Self(int seat)
        {
            Decide(seat,"turn",seaDraw?"海底":"出牌");
            if(drawer==seat){
                var hu=MahjongSolver.Win(red,Hands[seat].ToArray(),Melds(seat));
                if(hu!=null){
                    int bonus=!red&&(pristine||seaDraw)?1:0;
                    string why=red&&hu.FourRed?"":pristine&&!red?"天胡":seaDraw?"海底捞月":afterBu?"补张自摸":"自摸";
                    offered=Prize(seat,draw,hu,bonus,why);
                    Add("hu",hu.FourRed?"胡 · 四红中":"胡 · "+(why==""?"自摸":why));
                    if(hu.FourRed)return;
                }
            }
            if(drawer==seat&&!seaDraw&&Left>=2){
                foreach(int t in Hands[seat].Where(x=>x<27).Distinct().OrderBy(x=>x)){
                    if(locked[seat]&&t!=draw)continue;
                    AddOwnKong(choices,seat,t,Hands[seat],false);
                }
            }
            Add("discard","出牌");
        }
        static Award Prize(int seat,int tile,MahjongHu hu,int extra,string cause)
        {
            string shape=hu.Name;
            if(extra>0&&hu.Big==0)shape="";
            string text=shape==""?cause:cause==""?shape:shape+"·"+cause;
            return new Award{Seat=seat,Tile=tile,Shape=hu,Big=hu.Big+extra,Name=text};
        }
        void Discard(int seat,int tile)
        {
            bool earth=pristine&&!red;
            pristine=false;
            bool last=seaDraw;seaDraw=afterBu=false;drawer=draw=-1;
            Hands[seat].Remove(tile);Hands[seat].Sort();waits[seat]=null;
            rivers[seat].Add(tile);
            source=seat;focus=new[]{tile};
            Labels[seat]="打 "+F(tile);Say(Who(seat)+" 打出 "+F(tile));
            StartClaims(last?"last":earth?"earth":"normal");
        }
        void AddOwnKong(List<Option> list,int seat,int t,List<int> hand,bool chained)
        {
            if(t>=27||Left<2)return;
            bool hidden=hand.Count(x=>x==t)==4;
            if(!hidden&&!sets[seat].Any(m=>m.Kind=="peng"&&m.Tile==t))return;
            var four=Enumerable.Repeat(t,4).ToArray();
            if(red||ReadyAfter(seat,hand,t,hidden?"an":"jia"))
                list.Add(new Option("kong"+t,(hidden?"暗杠 ":"加杠 ")+F(t),hidden?"an":"jia",t,four));
            if(!red&&!locked[seat]&&!chained)
                list.Add(new Option("bu"+t,(hidden?"暗补 ":"加补 ")+F(t),hidden?"anbu":"jiabu",t,four));
        }
        bool ReadyAfter(int seat,List<int> hand,int tile,string kind)
        {
            var rest=new List<int>(hand);
            int remove=kind=="jia"?1:kind=="ming"?3:4;
            for(int k=0;k<remove;k++)if(!rest.Remove(tile))return false;
            var m=Melds(seat).ToList();var group=Enumerable.Repeat(tile,4).ToArray();
            if(kind=="an")group[0]=~tile;
            if(kind=="jia")m[sets[seat].FindIndex(x=>x.Kind=="peng"&&x.Tile==tile)]=group;
            else m.Add(group);
            return MahjongSolver.Waits(false,rest.ToArray(),m.ToArray()).Length>0;
        }
        // First ask all players who can win. A pass can still leave a lower
        // priority meld available, but no meld interrupts a second winner.
        Award External(int seat,string kind)
        {
            Award best=null;int matches=0;
            var hand=Hands[seat].ToList();hand.Add(0);
            var melds=Melds(seat);
            foreach(int tile in focus){
                hand[hand.Count-1]=tile;
                var hu=MahjongSolver.Win(red,hand.ToArray(),melds);
                if(hu==null)continue;
                matches++;
                string reason=kind=="rob"?"抢杠胡":kind=="robbu"?"抢补张":kind=="earth"?"地胡":
                    kind=="last"?"海底炮":kind=="double"?"杠上炮":kind=="own"?"杠上开花":"接炮";
                int extra=!red&&kind!="normal"&&kind!="robbu"?1:0;
                var win=Prize(seat,tile,hu,extra,reason);
                if(best==null||best.Big<win.Big)best=win;
            }
            if(matches>1){
                best.Big++;
                best.Name=(best.Shape.Big>0?best.Shape.Name+"·":"")+(kind=="own"?"双杠上花":"双杠上炮");
            }
            return best;
        }
        void StartClaims(string reason)
        {
            claim=reason;queue.Clear();
            if(!red||reason=="rob"){
                for(int j=1;j<4;j++){
                    int seat=(source+j)%4;
                    var win=External(seat,reason);
                    if(win!=null&&win.Big>passed[seat])queue.Enqueue(new Bid{Seat=seat,Win=win});
                }
            }
            if(Left>0&&(reason=="normal"||reason=="earth"))MeldBids();
            Advance();
        }
        void MeldBids()
        {
            int tile=focus[0];
            if(tile==27)return;
            var low=new List<Option>();int next=Next(source);
            if(!red&&!locked[next]){
                for(int start=tile-2;start<=tile;start++){
                    if(start<0||start/9!=tile/9||(start+2)/9!=tile/9)continue;
                    var seq=new[]{start,start+1,start+2};
                    if(seq.All(t=>t==tile||Hands[next].Contains(t)))
                        low.Add(new Option("chi"+start,"吃 "+(start%9+1)+(start%9+2)+F(start+2),"chi",tile,seq));
                }
            }
            for(int j=1;j<4;j++){
                int seat=(source+j)%4;
                int count=Hands[seat].Count(x=>x==tile);
                if(count<2)continue;
                var high=new List<Option>();
                if(count>=3&&Left>=2){
                    var four=Enumerable.Repeat(tile,4).ToArray();
                    if(red||ReadyAfter(seat,Hands[seat],tile,"ming"))
                        high.Add(new Option("kong"+tile,"明杠 "+F(tile),"ming",tile,four));
                    if(!red&&!locked[seat])high.Add(new Option("bu"+tile,"明补 "+F(tile),"bu",tile,four));
                }
                // A locked hand may kong an existing triplet if it is still
                // ready afterwards. Pongs, chows and single replacements are closed.
                if(!locked[seat]&&(!red||Left>4&&!declined[seat,tile]))
                    high.Add(new Option("peng","碰 "+F(tile),"peng",tile,new[]{tile,tile,tile}));
                if(high.Count==0)continue;
                if(seat==next){high.AddRange(low);low.Clear();}
                queue.Enqueue(new Bid{Seat=seat,Options=high});
            }
            if(low.Count>0)queue.Enqueue(new Bid{Seat=next,Options=low});
        }
        void Advance()
        {
            while(queue.Count>0){
                var bid=queue.Dequeue();
                if(bid.Win==null&&winners.Count!=0)break;
                bool rob=claim=="rob"||claim=="robbu";
                Decide(bid.Seat,rob?"rob":"claim",rob?"抢杠":claim=="double"?"杠后响应":claim=="last"?"海底响应":"响应");
                if(bid.Win!=null)Offer(bid.Win,false);
                else{choices.AddRange(bid.Options);Add("pass","过");}
                return;
            }
            if(winners.Count!=0){
                if(pendingKong!=null&&pendingKong.Kind!="ming"){
                    // A robbed added kong leaves the original pong intact.
                    int t=pendingKong.Tile;
                    Hands[source].Remove(t);Hands[source].Sort();rivers[source].Add(t);
                }
                End(source);return;
            }
            if(pendingKong!=null){CommitKong();return;}
            if(claim=="double"&&Left>=2){
                var again=new List<Option>();
                foreach(int tile in focus.Distinct()){
                    var h=new List<int>(Hands[source]){tile};
                    AddOwnKong(again,source,tile,h,true);
                }
                if(again.Count>0){
                    Decide(source,"double","继续开杠");
                    choices.AddRange(again);Add("pass","过");return;
                }
            }
            NewDraw(Next(source));
        }
        void TakeRiver(int i)
        {
            var row=rivers[i];row.RemoveAt(row.Count-1);
        }
        void ClaimSet(int seat,Option o)
        {
            TakeRiver(source);
            int skip=Array.IndexOf(o.Tiles,o.Tile);
            for(int j=0;j<o.Tiles.Length;j++)if(j!=skip)Hands[seat].Remove(o.Tiles[j]);
            sets[seat].Add(new MahjongMeld{Kind=o.Kind,From=source,Tile=o.Tile,Tiles=Clone(o.Tiles)});
            ResetPass(seat,false);waits[seat]=null;
            Labels[seat]=o.Title;Say(Who(seat)+" "+o.Title+" · 来自"+Who(source));
            focus=new int[0];source=-1;queue.Clear();
            Self(seat);
        }
        void Declare(int seat,Option o)
        {
            if(phase=="double"){
                int at=rivers[seat].LastIndexOf(o.Tile);
                rivers[seat].RemoveAt(at);Hands[seat].Add(o.Tile);
            }
            pristine=false;drawer=draw=-1;
            afterBu=seaDraw=false;
            queue.Clear();oldSource=source;seatOnKong=seat;pendingKong=o;
            if(o.Kind=="jia"||o.Kind=="jiabu"||o.Kind=="ming"&&!red){
                source=seat;focus=new[]{o.Tile};
                Say(Who(seat)+" 申请"+o.Title);
                StartClaims(o.Kind=="jiabu"?"robbu":"rob");
            }else CommitKong();
        }
        void CommitKong()
        {
            int seat=seatOnKong;
            var o=pendingKong;pendingKong=null;
            bool hidden=o.Kind=="an"||o.Kind=="anbu";
            bool added=o.Kind=="jia"||o.Kind=="jiabu";
            bool bonus=o.Kind=="bu"||o.Kind=="jiabu"||o.Kind=="anbu";
            if(!added&&!hidden)TakeRiver(oldSource);
            int n=hidden?4:added?1:3;
            for(int j=0;j<n;j++)Hands[seat].Remove(o.Tile);
            if(added){
                var pong=sets[seat].Single(m=>m.Kind=="peng"&&m.Tile==o.Tile);
                pong.Kind=o.Kind;pong.Tiles=Clone(o.Tiles);
            }else sets[seat].Add(new MahjongMeld{Kind=o.Kind,From=hidden?seat:oldSource,Tile=o.Tile,Tiles=Clone(o.Tiles)});
            Hands[seat].Sort();waits[seat]=null;ResetPass(seat,true);
            Labels[seat]=hidden?(bonus?"暗补":"暗杠"):o.Title;
            Say(Who(seat)+" "+Labels[seat]);
            source=seat;focus=new int[0];
            if(red){
                if(!hidden&&!added)Pay(oldSource,seat,3,"放杠 3");
                else for(int i=0;i<4;i++)if(i!=seat)Pay(i,seat,hidden?2:1,hidden?"暗杠 2":"加杠 1");
            }
            if(red||bonus){NewDraw(seat,true);return;}
            locked[seat]=true;
            // The two tail tiles are public. Locking the hand prevents a
            // player from swapping either for a concealed tile later.
            focus=new[]{wall[--tail],wall[--tail]};
            rivers[seat].AddRange(focus);
            Say(Who(seat)+" 开杠翻出 "+F(focus[0])+"、"+F(focus[1]));
            var own=External(seat,"own");
            if(own!=null){
                Decide(seat,"double","杠后双张");Offer(own,false);return;
            }
            StartClaims("double");
        }
        internal override bool Apply(int seat,CardMove move)
        {
            if(Over||Turn!=seat||seat<0||move==null||String.IsNullOrEmpty(move.Id)||
                move.Cards!=null&&move.Cards.Length!=0)return false;
            var chosen=choices.FirstOrDefault(o=>o.Id==move.Id);
            if(chosen==null)return false;
            if(move.Id=="discard"){
                if(move.Amount<0||move.Amount>(red?27:26)||!Hands[seat].Contains((int)move.Amount)||
                    (locked[seat]||seaDraw)&&move.Amount!=draw)return false;
            }else if(move.Amount!=0)return false;
            LastSeat=seat;
            if(move.Id=="hu"){
                winners.Add(offered);
                Labels[seat]="胡牌";
                if(phase=="claim"||phase=="rob"){
                    Say(Who(seat)+" 胡 "+F(offered.Tile));
                    Advance();
                }else{
                    if(phase!="double"){source=seat;focus=new[]{offered.Tile};}
                    End(-1);
                }
            }else if(phase=="opening"){
                if(move.Id=="show"){
                    openings[seat]=String.Join("、",initial[seat]);
                    reveal[seat]=Hands[seat].OrderBy(x=>x).ToArray();
                    Labels[seat]="起手胡";Say(Who(seat)+" 亮牌 · "+openings[seat]);
                }
                Opening();
            }else if(phase=="sea"){
                if(move.Id=="take"){Say(Who(seat)+" 要海底");NewDraw(seat,false,true);}
                else AskSea();
            }else if(move.Id=="pass"){
                if(phase=="double"){
                    if(offered==null)NewDraw(Next(source));
                    else{passed[seat]=Math.Max(passed[seat],offered.Big);StartClaims("double");}
                }else{
                    if(offered!=null)passed[seat]=Math.Max(passed[seat],offered.Big);
                    if(red&&choices.Any(o=>o.Id=="peng"))declined[seat,focus[0]]=true;
                    Advance();
                }
            }else if(move.Id=="discard"){
                if(offered!=null&&!red)passed[seat]=Math.Max(passed[seat],offered.Big);
                Discard(seat,(int)move.Amount);
            }
            else if(chosen.Kind=="chi"||chosen.Kind=="peng")ClaimSet(seat,chosen);
            else Declare(seat,chosen);
            return true;
        }
        void Pay(int from,int to,int points,string reason)
        {
            payments.Add(new Payment{From=from,To=to,Points=points,Reason=reason});
        }
        void Changsha(int from,int to,int big,bool self,string why,int repeats=1)
        {
            int stake=big==0?1:6*big;
            int dealer=(from==Button||to==Button)?1:0;
            int count=hits.Count(i=>i==from||i==to),factor=1<<count;
            int extra=self&&big==0?1:0;
            int points=((stake+dealer)*factor+extra)*repeats;
            string sum=why+" "+stake+(dealer!=0?"＋庄1":"")+(count!=0?" · "+count+"鸟×"+factor:"")+
                (extra!=0?"＋自摸1":"")+(repeats!=1?" · "+repeats+"项":"");
            Pay(from,to,points,sum);
        }
        // Cap each net claim and debit first. If one side is larger than
        // the other, apportion that side by its original weights, freezing
        // capped seats before largest-remainder rounding to individual coins.
        internal static long[] LimitNet(long[] raw,long cap,int dealer)
        {
            if(raw==null||raw.Length!=4||cap<1||cap>CardRules.MaxStake||dealer<0||dealer>=4||
                raw.Any(x=>x< -10000*cap||x>10000*cap)||raw.Sum()!=0)throw new ArgumentException("麻将结算无效");
            long plus=0,minus=0;
            foreach(long x in raw)if(x>0)plus+=Math.Min(cap,x);else minus+=Math.Min(cap,-x);
            var result=new long[4];
            foreach(int sign in new[]{1,-1}){
                long left=Math.Min(plus,minus);
                var side=Enumerable.Range(0,4).Where(i=>sign*raw[i]>0).ToList();
                while(left>0){
                    long weight=side.Sum(i=>sign*raw[i]);
                    int fixedAt=side.FindIndex(i=>sign*raw[i]*left>=weight*cap);
                    if(fixedAt>=0){
                        result[side[fixedAt]]=sign*cap;left-=cap;side.RemoveAt(fixedAt);continue;
                    }
                    long total=left;
                    foreach(int i in side){
                        result[i]=raw[i]*total/weight;
                        left-=Math.Abs(result[i]);
                    }
                    foreach(int i in side.OrderByDescending(i=>sign*raw[i]*total%weight).ThenBy(i=>(i+3-dealer)%4)){
                        if(left==0)break;
                        result[i]+=sign;left--;
                    }
                }
            }
            return result;
        }
        void End(int payer)
        {
            bool won=winners.Count!=0;
            NextDealer=won?winners[0].Seat:red?Button:seaTaker>=0?seaTaker:seaStart>=0?seaStart:Next(Button);
            if(won||!red&&openings.Any(x=>x!="")){
                if(!red&&seaTile>=0)birds=new[]{seaTile};
                else{
                    birds=new int[Math.Min(Left,2)];
                    for(int k=0;k<birds.Length;k++)birds[k]=red?wall[--tail]:wall[head++];
                }
                hits=birds.Select(t=>red?(t==27||t%9==0||t%9==4||t%9==8?1:0):(Button+t%9)%4).ToArray();
            }
            var tags=new string[4];
            if(!red)for(int i=0;i<4;i++)if(openings[i]!=""){
                tags[i]="起手胡 "+initial[i].Length+" 项";
                for(int j=0;j<4;j++)if(i!=j)Changsha(j,i,0,true,openings[i],initial[i].Length);
            }
            foreach(var win in winners){
                int to=win.Seat;
                tags[to]=(tags[to]==null?"":tags[to]+" · ")+win.Name;
                for(int j=0;j<4;j++)if(j!=to&&(payer<0||j==payer)){
                    if(red){
                        int count=hits.Sum(),multiple=payer<0?1:3;
                        Pay(j,to,(2+count)*multiple,win.Name+" 2＋中鸟"+count+(multiple>1?" · 包三家×3":""));
                    }else Changsha(j,to,win.Big,payer<0,win.Name);
                }
            }
            var raw=new long[4];
            foreach(var p in payments){
                raw[p.To]+=p.Points*Unit;raw[p.From]-=p.Points*Unit;
            }
            // A very rare kong-heavy hand may contain more than 28 transfers.
            // Group by direction then, without dropping any points.
            if(payments.Count<=27){
                foreach(var p in payments)
                    details.Add(Who(p.From)+" → "+Who(p.To)+"  "+p.Reason+"＝"+p.Points+"底");
            }else{
                foreach(var g in payments.GroupBy(p=>p.From*4+p.To))
                    details.Add(Who(g.Key/4)+" → "+Who(g.Key%4)+"  "+g.Count()+"笔合计 "+g.Sum(p=>p.Points)+"底");
            }
            var actual=LimitNet(raw,40L*Unit,Button);
            capped=!raw.SequenceEqual(actual);
            if(capped)details.Add("各家净输赢上限 40 底，超额按比例分摊，余数优先给小数部分较大者。");
            if(payments.Count==0)details.Add("本局流局，无需收付。");
            for(int i=0;i<4;i++){
                Delta[i]=actual[i];
                string title=tags[i]??(payer==i?"放炮":raw[i]!=0&&red&&!won?"杠分":!won?"流局":"结算");
                Labels[i]=title;
                lines[i]=title+" · "+(actual[i]!=raw[i]?"原 "+Signed(raw[i])+" → ":"")+Signed(actual[i]);
            }
            queue.Clear();choices.Clear();offered=null;phase="end";Stage=won?"胡牌结算":"流局结算";
            string summary=!won?"流局":String.Join("、",winners.Select(x=>Who(x.Seat)))+
                (winners.Count>1?" 一炮多响":" "+winners[0].Name);
            Finish(summary+" · "+Who(NextDealer)+"下局坐庄");
        }
        int[] Visible(int seat,bool omitClaim=false)
        {
            var visible=new int[28];
            for(int i=0;i<4;i++){
                foreach(int t in rivers[i])visible[t]++;
                if(i!=seat)foreach(var m in sets[i])if(!m.Concealed)foreach(int t in m.Tiles)visible[t]++;
            }
            if(omitClaim&&focus.Length>0&&visible[focus[0]]>0)visible[focus[0]]--;
            return visible;
        }
        int[] Listening(int seat)
        {
            if(waits[seat]==null)waits[seat]=MahjongSolver.Waits(red,Hands[seat].ToArray(),Melds(seat))
                .Select(w=>w.Tile).ToArray();
            return waits[seat];
        }
        Hint Suggest(int seat)
        {
            if(advice[seat]!=null)return advice[seat];
            var help=new Hint();
            var seen=Visible(seat);
            if(Turn==seat&&phase=="turn"&&choices.Any(o=>o.Id=="discard")){
                var hand=Hands[seat].ToArray();var melds=Melds(seat);
                int tile=locked[seat]||seaDraw?draw:MahjongSolver.Discard(red,hand,melds,seen,DiscardRisk(seat,seen));
                if(tile<0||!hand.Contains(tile))tile=hand[hand.Length-1];
                help.Advice=tile;
                var ready=MahjongSolver.Advice(red,hand,melds,tile,seen);
                help.Waits=ready.Select(w=>w.Tile).ToArray();help.Outs=ready.Select(w=>w.Left).ToArray();
                help.Tip=locked[seat]||seaDraw?"只能打摸到的 "+F(tile):"建议打 "+F(tile);
            }else if(Hands[seat].Count%3==1){
                foreach(int t in Hands[seat])seen[t]++;
                foreach(var m in sets[seat])foreach(int t in m.Tiles)seen[t]++;
                help.Waits=Listening(seat);
                help.Outs=help.Waits.Select(t=>Math.Max(0,4-seen[t])).ToArray();
            }
            if(Turn==seat){
                if(offered!=null)help.Tip="可胡 · "+offered.Name;
                else if(phase=="opening")help.Tip=String.Join("、",initial[seat])+" · 亮牌后继续";
                else if(phase=="sea")help.Tip="海底最后一张，不胡只能打回";
                else if(phase=="double")help.Tip="已锁手，可继续开杠";
                else if(phase=="claim")help.Tip=Who(source)+" 打出 "+F(focus[0]);
            }
            if(help.Waits.Length>0&&help.Tip.Length<24)
                help.Tip+=(help.Tip.Length>0?" · ":"")+"听 "+help.Waits.Length+" 种，余 "+help.Outs.Sum()+" 张";
            advice[seat]=help;return help;
        }
        // Red dragon play is self-draw only. In Changsha, public locks and
        // exposed melds can make a fresh discard riskier late in the hand.
        int[] DiscardRisk(int seat,int[] seen)
        {
            if(red)return null;
            int[] risk=new int[27];
            for(int i=0;i<N;i++)if(i!=seat){
                var open=sets[i].Where(x=>!x.Concealed).ToArray();
                int danger=locked[i]?7:open.Length>=3?3:Left<=14?1:0;
                if(danger==0)continue;
                int suit=open.Length>=2&&open.All(x=>x.Tile/9==open[0].Tile/9)?open[0].Tile/9:-1;
                for(int t=0;t<27;t++){
                    int fresh=4-Math.Min(3,seen[t]);
                    int shape=Math.Min(3,Math.Min(t%9,8-t%9));
                    int threat=fresh*(20+shape*6+(suit==t/9?28:0));
                    if(rivers[i].Contains(t))threat/=2;
                    risk[t]+=danger*threat;
                }
            }
            return risk;
        }
        string ChooseKong(int seat,Option[] options)
        {
            var hand=Hands[seat].ToArray();var groups=Melds(seat);
            int best=MahjongSolver.Position(red,hand,groups,Visible(seat));
            string choice=null;
            foreach(var o in options){
                int t=o.Tile;
                var seen=Visible(seat);var rest=new List<int>(hand);
                if(phase=="double"){rest.Add(t);seen[t]=Math.Max(0,seen[t]-1);}
                bool add=o.Kind.StartsWith("jia",StringComparison.Ordinal);
                bool locks=!red&&o.Id.StartsWith("kong",StringComparison.Ordinal);
                var setsAfter=groups.ToList();
                var four=Enumerable.Repeat(t,4).ToArray();
                if(add){
                    int index=sets[seat].FindIndex(m=>m.Kind=="peng"&&m.Tile==t);
                    if(index<0||!rest.Remove(t))continue;
                    setsAfter[index]=four;
                }else{
                    if(rest.RemoveAll(v=>v==t)!=4)continue;
                    four[0]=~t;setsAfter.Add(four);
                }
                int value=MahjongSolver.Position(red,rest.ToArray(),setsAfter.ToArray(),seen);
                // Never lock into a dead wait. A live two-tile draw, a red
                // kong payout and an ordinary replacement have different value.
                if(locks&&value<1000000)continue;
                if(red){
                    // A concealed kong earns six base units immediately,
                    // an added kong earns three but can be robbed.
                    if(best>=1000000&&value<1000000&&best<(add?1004200:1010500))value=best;
                    value+=value>=1000000?(add?4500:11000):(add?19000:38000);
                }else value+=locks?1800:260;
                if(add&&locked.Where((z,i)=>i!=seat&&z).Any())value-=850;
                if(value>best){choice=o.Id;best=value;}
            }
            return choice;
        }
        internal override CardMove Bot(int seat)
        {
            if(Over||seat!=Turn)return null;
            if(offered!=null)return new CardMove("hu");
            if(phase=="opening")return new CardMove("show");
            if(phase=="sea")return new CardMove(Listening(seat).Length>0?"take":"pass");
            if(phase=="claim"){
                var options=choices.Where(x=>x.Tiles!=null).ToArray();
                int best=MahjongSolver.Claim(red,Hands[seat].ToArray(),Melds(seat),focus[0],options.Select(o=>Clone(o.Tiles)).ToArray(),Visible(seat,true));
                if(!red&&best>=0&&options[best].Kind=="ming"){
                    int tile=focus[0];var rest=Hands[seat].ToList();
                    for(int j=0;j<3;j++)rest.Remove(tile);
                    var groups=Melds(seat).Concat(new[]{options[best].Tiles}).ToArray();
                    if(MahjongSolver.Position(false,rest.ToArray(),groups,Visible(seat,true))<1000000){
                        best=Array.FindIndex(options,x=>x.Kind=="bu");
                    }
                }
                return new CardMove(best>=0&&best<options.Length?options[best].Id:"pass");
            }
            var optionsKong=choices.Where(x=>x.Id.StartsWith("kong",StringComparison.Ordinal)||
                x.Id.StartsWith("bu",StringComparison.Ordinal)).ToArray();
            if(optionsKong.Length>0){
                string kong=ChooseKong(seat,optionsKong);
                if(kong!=null)return new CardMove(kong);
            }
            return phase=="turn"?new CardMove("discard",Suggest(seat).Advice):new CardMove("pass");
        }
        protected override void Fill(CardView v,int seat)
        {
            var m=v.Mahjong=new MahjongView{
                Red=red,Dealer=Button,NextDealer=NextDealer,Left=Left,Phase=phase,Capped=capped,
                From=source,Tile=focus.Length>0?focus[0]:-1,Focus=Clone(focus),Draw=drawer==seat?draw:-1,
                Locked=(bool[])locked.Clone(),Openings=(string[])openings.Clone(),Lines=(string[])lines.Clone(),
                Details=details.ToArray(),Birds=Clone(birds),Hits=Clone(hits)
            };
            if(seaDraw&&drawer>=0)m.Locked[drawer]=true;
            for(int i=0;i<4;i++){
                m.Rivers[i]=rivers[i].ToArray();m.Reveal[i]=Clone(reveal[i]);
                m.Melds[i]=sets[i].Select(x=>x.Project(i==seat||Over)).ToArray();
                m.Groups[i]=new int[0][];
                v.Seats[i].Role=i==Button?"庄家":"南西北"[(i+3-Button)%4]+"家";
                if(Over)v.Seats[i].Cards=Hands[i].ToArray();
            }
            if(Over){
                m.Winners=winners.Select(x=>x.Seat).ToArray();
                m.WonTiles=winners.Select(x=>x.Tile).ToArray();
                foreach(var w in winners)m.Groups[w.Seat]=w.Shape.Groups.Select(Clone).ToArray();
                v.Detail=Note;
                return;
            }
            var hint=Suggest(seat);
            m.Advice=hint.Advice;m.Waits=Clone(hint.Waits);m.Outs=Clone(hint.Outs);m.Tip=hint.Tip;
            v.Detail=m.Tip!=""?m.Tip:Who(Turn)+" · "+Stage;
            if(Turn!=seat)return;
            foreach(var o in choices){
                bool play=o.Id=="discard";
                bool forced=play&&m.Locked[seat];
                v.Actions.Add(new CardOption(o.Id,o.Title,forced?draw:0,forced?draw:play?(red?27:26):0));
            }
            if(hint.Advice>=0)v.Hint=new[]{hint.Advice};
        }
    }
}
