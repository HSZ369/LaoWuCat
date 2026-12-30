using System;
using System.Collections.Generic;

namespace LaoWuCat
{
    internal sealed class MahjongHu
    {
        public int Big;
        public bool Seven,FourRed;
        public string Name;
        public string[] Names;
        // Only closed tiles. Pair first, otherwise seven pairs or a special
        // win without a conventional decomposition. A wildcard stays 27.
        public int[][] Groups;
    }

    internal sealed class MahjongWait
    {
        public int Tile,Left;
        public MahjongHu Hu;
    }

    // Tile faces only. Exposed triples/runs contain three faces. A kong has
    // four and a concealed kong encodes ONLY its first tile as ~face.
    // Caller supplies just this seat's hand and public information. Visible
    // counts omit this seat's hand and melds, and never include hidden kongs.
    internal static class MahjongSolver
    {
        const int Plain=1, Pongs=2, Pure=4, Jiang=8, AllOpen=16, Pairs=32, Dragons=64, Luxury=128;
        static readonly int[][] EmptyGroups=new int[0][];
        static readonly MahjongWait[] EmptyWaits=new MahjongWait[0];
        static readonly string[] EmptyNames=new string[0];
        static readonly string[] PairsNames={"七小对","豪华七小对","双豪华七小对","三豪华七小对"};
        static bool Eye(int t){return t%3==1;}

        sealed class Hand
        {
            internal readonly int[] Closed=new int[28],Fixed=new int[28],Out=new int[28];
            internal bool Red,AllTriples=true,OnlyEyes=true,Open=true;
            internal int Count,Limit,FixedSuits;

            internal int Left(int face)
            {
                return Math.Max(0,4-Closed[face]-Fixed[face]-Out[face]);
            }
            internal bool AddMeld(int[] g)
            {
                if(g==null||(g.Length!=3&&g.Length!=4)||Count>=4)return false;
                bool concealed=g[0]<0;
                if(concealed&&g.Length!=4)return false;
                int first=concealed?~g[0]:g[0],low=first,high=first;
                bool same=true;
                for(int j=0;j<g.Length;j++){
                    int t=j==0?first:g[j];
                    if(t<0||t>=27||++Fixed[t]+Closed[t]>4)return false;
                    if(t!=first)same=false;
                    if(!Eye(t))OnlyEyes=false;
                    low=Math.Min(low,t);high=Math.Max(high,t);
                }
                if(!same){
                    if(Red||g.Length!=3||high-low!=2||low/9!=high/9||
                       low*3+3!=first+g[1]+g[2])return false;
                    AllTriples=false;
                }
                if(concealed)Open=false;
                FixedSuits|=1<<(first/9);
                Count++;
                return true;
            }
        }

        static Hand Read(bool red,int[] hand,int[][] melds,int[] visible,int required)
        {
            int n=melds==null?0:melds.Length;
            if(hand==null||n>4||hand.Length!=required-3*n)return null;
            var h=new Hand{Red=red,Limit=red?28:27};
            for(int i=0;i<hand.Length;i++){
                int t=hand[i];
                if(t<0||t>=h.Limit||++h.Closed[t]>4)return null;
            }
            for(int i=0;i<n;i++)if(!h.AddMeld(melds[i]))return null;
            if(visible!=null)
                for(int i=0;i<Math.Min(h.Limit,visible.Length);i++)h.Out[i]=Math.Max(0,Math.Min(4,visible[i]));
            return h;
        }

        internal static string[] Opening(bool red,int[] hand)
        {
            if(hand==null||(hand.Length!=13&&hand.Length!=14))return EmptyNames;
            var h=Read(red,hand,null,null,hand.Length);
            if(h==null)return EmptyNames;
            if(red)return h.Closed[27]==4?new[]{"四红中"}:EmptyNames;
            int suits=0,pongs=0;
            bool four=false,hasEye=false;
            for(int i=0;i<27;i++)if(h.Closed[i]>0){
                suits|=1<<(i/9);
                if(h.Closed[i]>=3)pongs++;
                if(h.Closed[i]==4)four=true;
                if(Eye(i))hasEye=true;
            }
            var names=new List<string>(5);
            if(four)names.Add("四喜");
            if(!hasEye)names.Add("板板胡");
            if(suits!=7)names.Add("缺一色");
            if(pongs>=2)names.Add("六六顺");
            for(int i=0;i<9;i++)
                if(h.Closed[i]>=2&&h.Closed[i+9]>=2&&h.Closed[i+18]>=2){names.Add("三同");break;}
            return names.ToArray();
        }

        internal static MahjongHu Win(bool red,int[] hand,int[][] melds,bool freeEyes=false)
        {
            bool initial=red&&hand!=null&&hand.Length==13&&(melds==null||melds.Length==0);
            var h=Read(red,hand,melds,null,initial?13:14);
            if(h==null||(initial&&h.Closed[27]!=4))return null;
            int kind=Shape(h,freeEyes);
            return kind==0?null:Describe(h,kind,freeEyes);
        }

        // Every independent pattern contributes once. A luxury seven-pairs
        // variant replaces the normal seven-pairs entry rather than stacking it.
        static int Shape(Hand h,bool freeEyes)
        {
            int[] c=h.Closed;
            if(h.Red&&c[27]==4)return Dragons;
            int odd=0,quads=0,suits=h.FixedSuits;
            bool jiang=h.OnlyEyes,triple=h.AllTriples;
            int doubles=0;
            for(int t=0;t<27;t++){
                int count=c[t];
                if(count==0)continue;
                suits|=1<<(t/9);
                if(!Eye(t))jiang=false;
                odd+=count&1;
                if(count==4)quads++;
                if(count==2)doubles++;
                else if(count!=3)triple=false;
            }
            bool seven=h.Count==0&&odd<=c[27];
            if(h.Red){
                if(seven)return Pairs;
                return Standard(c,true,null)?Plain:0;
            }
            int shape=0;
            if((suits&(suits-1))==0)shape|=Pure;
            if(jiang)shape|=Jiang;
            if(h.Open&&h.Count==4)shape|=AllOpen;
            if(seven)shape|=Pairs+quads*Luxury;
            if(triple&&doubles==1)shape|=Pongs;
            // All 2/5/8 is a special win in its own right, even when no
            // combination of four melds and an eye fits the hand.
            if((shape&(Jiang|Pairs|Pongs))!=0)return shape;
            return Standard(c,freeEyes||shape!=0,null)?(shape==0?Plain:shape):0;
        }

        static int Value(int shape)
        {
            int n=shape/Luxury;
            for(int mask=shape&(Pongs|Pure|Jiang|AllOpen|Pairs);mask!=0;mask&=mask-1)n++;
            return n;
        }
        static MahjongHu Describe(Hand h,int shape,bool freeEyes)
        {
            var hu=new MahjongHu{Big=h.Red?0:Value(shape),Seven=(shape&Pairs)!=0,FourRed=shape==Dragons};
            var names=new List<string>(4);
            if(h.Red)names.Add(hu.FourRed?"四红中":hu.Seven?"七对":"普通胡");
            else{
                if(hu.Seven)names.Add(PairsNames[shape/Luxury]);
                if((shape&Pongs)!=0)names.Add("碰碰胡");
                if((shape&Pure)!=0)names.Add("清一色");
                if((shape&Jiang)!=0)names.Add("将将胡");
                if((shape&AllOpen)!=0)names.Add("全求人");
                if(names.Count==0)names.Add("平胡");
            }
            hu.Names=names.ToArray();hu.Name=String.Join(" · ",hu.Names);
            int[] c=h.Closed;
            hu.Groups=EmptyGroups;
            if(hu.FourRed)return hu;
            if(hu.Seven){
                var groups=new int[7][];
                int k=0;
                for(int t=0;t<27;t++){
                    for(int n=0;n<c[t]/2;n++)groups[k++]=new[]{t,t};
                    if((c[t]&1)!=0)groups[k++]=new[]{t,27};
                }
                while(k<7)groups[k++]=new[]{27,27};
                hu.Groups=groups;
            }else{
                var groups=new int[5-h.Count][];
                if((shape&Pongs)!=0){
                    int j=1;
                    for(int t=0;t<27;t++){
                        if(c[t]==2)groups[0]=new[]{t,t};
                        if(c[t]==3)groups[j++]=new[]{t,t,t};
                    }
                    hu.Groups=groups;
                }else if(Standard(c,h.Red||freeEyes||hu.Big>0,groups))hu.Groups=groups;
            }
            return hu;
        }

        static bool Standard(int[] c,bool relaxed,int[][] groups)
        {
            int wild=c[27];
            for(int t=0;t<27;t++){
                if(c[t]==0||(!relaxed&&!Eye(t)))continue;
                int use=c[t]>=2?2:1;
                if(2-use>wild)continue;
                c[t]-=use;
                bool ok=Sets(c,wild+use-2,0,groups,1);
                c[t]+=use;
                if(ok){
                    if(groups!=null)groups[0]=new[]{t,use==2?t:27};
                    return true;
                }
            }
            if(wild>=2&&Sets(c,wild-2,0,groups,1)){
                if(groups!=null)groups[0]=new[]{27,27};
                return true;
            }
            return false;
        }

        // Consume the lowest remaining natural face. If it forms a run, that
        // face may be in the middle or at the end when lower tiles are wild.
        // A real tile always takes precedence over a wildcard of the same face:
        // any solution saving it can swap those two roles.
        static bool Sets(int[] c,int wild,int start,int[][] groups,int at)
        {
            while(start<27&&c[start]==0)start++;
            if(start==27){
                if(wild%3!=0)return false;
                if(groups!=null&&wild==3)groups[at]=new[]{27,27,27};
                return true;
            }
            int used=Math.Min(c[start],3);
            if(used+wild>=3){
                c[start]-=used;
                bool ok=Sets(c,wild+used-3,start,groups,at+1);
                c[start]+=used;
                if(ok){
                    if(groups!=null)groups[at]=new[]{start,used>=2?start:27,used==3?start:27};
                    return true;
                }
            }
            int suit=start-start%9;
            int min=Math.Max(suit,start-Math.Min(2,wild));
            for(int i=Math.Min(start,suit+6);i>=min;i--){
                int a=c[i]>0?1:0,b=c[i+1]>0?1:0,d=c[i+2]>0?1:0;
                int need=3-a-b-d;
                if(need>wild)continue;
                c[i]-=a;c[i+1]-=b;c[i+2]-=d;
                bool ok=Sets(c,wild-need,start,groups,at+1);
                c[i]+=a;c[i+1]+=b;c[i+2]+=d;
                if(ok){
                    if(groups!=null)groups[at]=new[]{a>0?i:27,b>0?i+1:27,d>0?i+2:27};
                    return true;
                }
            }
            return false;
        }

        // Left is an upper bound from seen tiles, not a look at the wall.
        // A dead wait is shown with zero remaining, never a fifth physical tile.
        internal static MahjongWait[] Waits(bool red,int[] hand,int[][] melds,int[] visible=null,bool freeEyes=false)
        {
            var h=Read(red,hand,melds,visible,13);
            return h==null?EmptyWaits:WaitList(h,freeEyes);
        }
        internal static MahjongWait[] Advice(bool red,int[] hand,int[][] melds,int tile,int[] visible=null,bool freeEyes=false)
        {
            var h=Read(red,hand,melds,visible,14);
            if(h==null||tile<0||tile>=h.Limit||h.Closed[tile]==0)return EmptyWaits;
            h.Closed[tile]--;h.Out[tile]++;
            return WaitList(h,freeEyes);
        }
        static MahjongWait[] WaitList(Hand h,bool freeEyes)
        {
            // A 13-tile non-dealer opening with all four dragons wins before
            // anyone draws. It does not mean the entire wall is a live wait.
            if(h.Closed[27]==4)return EmptyWaits;
            List<MahjongWait> waits=null;
            for(int t=0;t<h.Limit;t++){
                if(h.Fixed[t]+h.Closed[t]>=4)continue;
                int left=h.Left(t);
                h.Closed[t]++;
                int kind=Shape(h,freeEyes);
                if(kind!=0){
                    if(waits==null)waits=new List<MahjongWait>(5);
                    waits.Add(new MahjongWait{Tile=t,Left=left,Hu=Describe(h,kind,freeEyes)});
                }
                h.Closed[t]--;
            }
            return waits==null?EmptyWaits:waits.ToArray();
        }

        // Suit DP for the bot. For each number of complete sets (0..4) and
        // whether the head is reserved, retain all possible partial-set counts
        // (0..4). Lower ranks are base-5 digits; each physical count is 0..4.
        static readonly int[] Powers={1,5,25,125,625,3125,15625,78125,390625};
        static readonly int[] Highest={-1,0,1,1,2,2,2,2,3,3,3,3,3,3,3,3,
                                      4,4,4,4,4,4,4,4,4,4,4,4,4,4,4,4};
        const ulong First=(1UL<<25)-1;
        const ulong Incomplete=(1UL<<4)|(1UL<<9)|(1UL<<14)|(1UL<<19)|(1UL<<24);
        const ulong CanExtend=(First^Incomplete)|((First^Incomplete)<<25);
        const ulong CanMake=((1UL<<20)-1)|(((1UL<<20)-1)<<25);
        [ThreadStatic]static Dictionary<int,ulong> suitMemo;
        static ulong Suit(int code,bool anyEyes)
        {
            if(code==0)return 1UL;
            int key=code+(anyEyes?2097152:0);
            ulong result;
            if(suitMemo.TryGetValue(key,out result))return result;
            int index=0,v=code;
            while(v%5==0){v/=5;index++;}
            int n=v%5,unit=Powers[index];
            int rest=code-unit;
            result=Suit(rest,anyEyes);
            if(n>=2){
                ulong pair=Suit(rest-unit,anyEyes);
                result|=(pair&CanExtend)<<1;
                if(anyEyes||Eye(index))result|=(pair&First)<<25;
                if(n>=3)result|=(Suit(rest-unit-unit,anyEyes)&CanMake)<<5;
            }
            bool neighbour=index<8&&v/5%5>0;
            if(neighbour)result|=(Suit(rest-unit*5,anyEyes)&CanExtend)<<1;
            if(index<7&&v/25%5>0){
                result|=(Suit(rest-unit*25,anyEyes)&CanExtend)<<1;
                if(neighbour)result|=(Suit(rest-unit*30,anyEyes)&CanMake)<<5;
            }
            suitMemo[key]=result;
            return result;
        }
        static ulong Join(ulong a,ulong b)
        {
            if(a==1)return b;
            if(b==1)return a;
            ulong result=0;
            for(int i=0;a!=0;a>>=5,i++){
                int left=Highest[(int)(a&31)];
                if(left<0)continue;
                ulong part=b;
                for(int j=0;part!=0&&i+j<10;part>>=5,j++){
                    if((i%5)+(j%5)>4)continue;
                    int right=Highest[(int)(part&31)];
                    if(right>=0)result|=1UL<<(5*(i+j)+Math.Min(4,left+right));
                }
            }
            return result;
        }
        static int Distance(Hand h)
        {
            int[] c=h.Closed;
            int suits=h.FixedSuits,nonEyes=0,pairs=0,doubles=0,sets=h.Count;
            int a=0,b=0,d=0;
            for(int j=0;j<9;j++){
                a+=Powers[j]*c[j];b+=Powers[j]*c[j+9];d+=Powers[j]*c[j+18];
            }
            if(a>0)suits|=1;if(b>0)suits|=2;if(d>0)suits|=4;
            for(int t=0;t<27;t++)if(c[t]>0){
                pairs+=c[t]/2;
                if(c[t]==2)doubles++;
                if(c[t]>=3)sets++;
                if(!Eye(t))nonEyes+=c[t];
            }
            bool relaxed=h.Red||(suits&(suits-1))==0||h.Open&&h.Count==4;
            ulong alternatives=Join(Join(Suit(a,relaxed),Suit(b,relaxed)),Suit(d,relaxed));
            int best=8;
            for(int i=0;alternatives!=0;alternatives>>=5,i++){
                int partial=Highest[(int)(alternatives&31)],m=h.Count+i%5;
                if(partial<0||m>4)continue;
                best=Math.Min(best,8-2*m-i/5-Math.Min(4-m,partial));
            }
            if(h.Count==0)best=Math.Min(best,6-pairs);
            if(!h.Red){
                if(h.OnlyEyes)best=Math.Min(best,nonEyes);
                if(h.AllTriples)best=Math.Min(best,8-2*sets-Math.Min(5-sets,doubles));
            }
            return Math.Max(-1,best-c[27]);
        }

        // Exact live winning tiles dominate heuristics. Otherwise compare how
        // close each discard is to ready, then the unseen improving draws.
        static int Future(Hand h)
        {
            int[] c=h.Closed;
            int dist=Math.Max(1,Distance(h)),moves=0,live=0,weighted=0,outs=0;
            for(int i=0;i<h.Limit;i++){
                int n=h.Left(i);
                if(n==0)continue;
                c[i]++;
                int kind=Shape(h,false);
                if(kind!=0){
                    live+=n;outs++;
                    int big=h.Red?0:Value(kind);
                    weighted+=n*(100+Math.Min(4,big)*145);
                }else if(live==0&&Distance(h)<dist)moves+=n;
                c[i]--;
            }
            if(live!=0)return 1000000+weighted*10+live*15+outs*12;
            return 200000-dist*18000+moves*120;
        }
        static void BeginAdvice()
        {
            if(suitMemo==null)suitMemo=new Dictionary<int,ulong>(1024);
            else if(suitMemo.Count>64000)suitMemo.Clear();
        }
        static int Keep(Hand h,int t,int stage)
        {
            if(t==27)return 100000;
            int lo=t-t%9,hi=lo+8;
            int score=Math.Min(t-lo,hi-t)*5;
            if(h.Closed[t]>=2)score+=26;
            if(h.Closed[t]>=3)score+=23;
            if(!h.Red&&Eye(t))score+=15;
            if(t>lo&&h.Closed[t-1]>0)score+=18;
            if(t<hi&&h.Closed[t+1]>0)score+=18;
            if(t>lo+1&&h.Closed[t-2]>0)score+=9;
            if(t<hi-1&&h.Closed[t+2]>0)score+=9;
            // Late in a Changsha hand, an already exhausted or frequently
            // discarded face is generally safer to release than a fresh one.
            if(!h.Red)score-=Math.Min(4,stage/13)*Math.Min(h.Out[t],3)*13;
            return score;
        }
        // When one improvement away from ready, distinguish moves that open
        // a broad, live wait from those that leave only an exhausted pair.
        static int Routes(Hand h)
        {
            if(Distance(h)!=1)return 0;
            int routes=0;
            for(int t=0;t<h.Limit;t++){
                int n=h.Left(t);if(n==0)continue;
                h.Closed[t]++;
                if(Distance(h)<=0){
                    int best=0;
                    for(int d=0;d<27;d++)if(d!=t&&h.Closed[d]>0){
                        h.Closed[d]--;h.Out[d]++;
                        if(Distance(h)<=0){
                            int outs=0;
                            for(int j=0;j<h.Limit;j++){
                                int live=h.Left(j);if(live==0)continue;
                                h.Closed[j]++;
                                int kind=Shape(h,false);
                                if(kind!=0)outs+=live*(h.Red?1:1+Math.Min(2,Value(kind)));
                                h.Closed[j]--;
                            }
                            best=Math.Max(best,outs);
                        }
                        h.Closed[d]++;h.Out[d]--;
                    }
                    routes+=n*Math.Min(best,20);
                }
                h.Closed[t]--;
            }
            return routes;
        }
        static int Best(Hand h,out int score,int[] danger=null,bool plan=false)
        {
            int stage=0;
            for(int i=0;i<h.Limit;i++)stage+=h.Out[i];
            int chosen=-1;
            score=Int32.MinValue;
            int[] scores=plan?new int[h.Limit]:null;
            for(int t=0;t<h.Limit;t++)if(h.Closed[t]>0){
                if(t==27&&chosen>=0)continue;
                int cost=Keep(h,t,stage);
                h.Closed[t]--;h.Out[t]++;
                int value=Future(h)-cost;
                h.Closed[t]++;h.Out[t]--;
                if(danger!=null&&t<danger.Length)value-=danger[t];
                if(plan)scores[t]=value;
                if(value>score){chosen=t;score=value;}
            }
            if(plan&&score>=169000&&score<1000000){
                int floor=score-1400;
                for(int t=0;t<27;t++)if(scores[t]>=floor){
                    h.Closed[t]--;h.Out[t]++;
                    int value=scores[t]+Routes(h)*6;
                    h.Closed[t]++;h.Out[t]--;
                    if(value>score){chosen=t;score=value;}
                }
            }
            return chosen;
        }
        internal static int Discard(bool red,int[] hand,int[][] melds,int[] visible=null,int[] danger=null)
        {
            Hand h=Read(red,hand,melds,visible,14);
            if(h==null)return -1;
            BeginAdvice();
            int score;
            return Best(h,out score,danger,true);
        }
        // The score before replacing a tile and after forming a kong is on
        // the same scale as a pass or the best available discard.
        internal static int Position(bool red,int[] hand,int[][] melds,int[] visible)
        {
            bool full=hand.Length%3==2;
            Hand h=Read(red,hand,melds,visible,full?14:13);
            if(h==null)return -10000000;
            BeginAdvice();
            if(!full)return Future(h);
            int score;Best(h,out score);return score;
        }

        // Choices are complete three/four tile melds, including the incoming
        // discard. Visible must NOT yet include that tile. -1 means pass.
        internal static int Claim(bool red,int[] hand,int[][] melds,int tile,int[][] choices,int[] visible=null)
        {
            if(tile<0||tile>=27||choices==null||choices.Length==0)return -1;
            Hand current=Read(red,hand,melds,visible,13);
            if(current==null||current.Count>=4||current.Left(tile)==0)return -1;
            BeginAdvice();
            current.Out[tile]++;
            int benchmark=Future(current),best=benchmark,selected=-1;
            for(int i=0;i<choices.Length;i++){
                int[] g=choices[i];
                if(g==null||(g.Length!=3&&g.Length!=4)||g[0]<0)continue;
                Hand after=Read(red,hand,melds,visible,13);
                bool used=false,valid=true;
                for(int j=0;j<g.Length;j++){
                    int face=g[j];
                    if(face<0||face>=27){valid=false;break;}
                    if(!used&&face==tile){used=true;continue;}
                    if(after.Closed[face]==0){valid=false;break;}
                    after.Closed[face]--;
                }
                if(!valid||!used||!after.AddMeld(g))continue;
                int value;
                if(g.Length==4){
                    value=Future(after);
                    // In red-dragon play the discarded kong pays three
                    // units even on a draw. Take the sure points and the
                    // replacement unless a broad live wait would be lost.
                    if(red){
                        if(benchmark>=1000000&&value<1000000&&benchmark<1005400)value=benchmark;
                        value+=value>=1000000?5600:19000;
                    }else value+=260;
                }
                else{
                    if(Best(after,out value)<0)continue;
                    value-=red?300:220;
                }
                // Never trade a live wait for a non-ready hand to earn a kong.
                if(benchmark>=1000000&&value<1000000)continue;
                if(value>best){selected=i;best=value;}
            }
            return selected;
        }
    }
}
