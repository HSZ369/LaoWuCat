using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    // Only public facts and the current seat's suggested declaration cross
    // the wire. Rank indexes follow the existing 3..A,2,small/big joker order.
    internal sealed class LandInfo
    {
        public int Mode,Sky=-1,Earth=-1,Landlord=-1,Score,Multiplier,Bombs,Deal,Lead,Hint;
        public bool Open;
        public string Spring="";
    }

    internal sealed partial class CardLandlord
    {
        readonly int variant;
        readonly bool uncapped;
        int sky=-1,earth=-1;
        static readonly string[] faces={"3","4","5","6","7","8","9","10","J","Q","K","A","2","小王","大王"};
        internal static string FaceOf(int v){return v>=0&&v<15?faces[v]:"待定";}
        internal static string WildLabel(int mode,int sky,int earth)
        {
            if(mode==0)return "经典";
            if(mode==1)return sky<0?"定地主后揭晓":"癞子 "+FaceOf(sky);
            return "天 "+FaceOf(sky)+" · 地 "+(earth<0?"?":FaceOf(earth));
        }
        internal static string Badge(int c,LandInfo w)
        {
            if(w==null||w.Mode==0||c<0||c>=52)return "";
            int rank=Value(c);
            return rank==w.Sky?(w.Mode==2?"天":"癞"):rank==w.Earth?"地":"";
        }
        internal static string Describe(Play p)
        {
            if(p.Type==Kind.Bomb){
                if(p.Grade==4)return "纯癞炸 "+FaceOf(p.High);
                if(p.Grade==3)return p.Size+" 张全癞炸";
                return (p.Grade==2?"硬炸 ":p.Size+" 张软炸 ")+FaceOf(p.High);
            }
            if(p.Type==Kind.Rocket||p.Type==Kind.None)return names[(int)p.Type];
            string high=FaceOf(p.High);
            int run=p.Type==Kind.Pairs?p.Size/2:p.Type==Kind.Straight?p.Size:p.Type==Kind.Plane?p.Size/3:
                p.Type==Kind.Wings?p.Size/4:p.Type==Kind.Twins?p.Size/5:1;
            return names[(int)p.Type]+" "+(run>1?FaceOf(p.High-run+1)+"–":"")+high;
        }
        internal sealed class Declared
        {
            internal Play Form;
            internal readonly int[] Faces;
            internal readonly string Mapping,Pattern;
            internal Declared(Play form,int[] original,int[] final)
            {
                Form=form;
                Faces=Enumerable.Repeat(-1,54).ToArray();
                var remain=(int[])final.Clone();
                var changes=new List<string>();
                foreach(int c in original){
                    int v=Value(c);
                    if(remain[v]>0){Faces[c]=v;remain[v]--;}
                }
                foreach(int c in original.OrderBy(x=>x)){
                    if(Faces[c]>=0)continue;
                    int v=Array.FindIndex(remain,n=>n>0);
                    Faces[c]=v;remain[v]--;
                    changes.Add(FaceOf(Value(c))+"→"+FaceOf(v));
                }
                Mapping=string.Join(" ",changes);
                Pattern=string.Join(" ",Enumerable.Range(0,15).Where(i=>final[i]>0)
                    .Select(i=>string.Concat(Enumerable.Repeat(FaceOf(i),final[i]))));
            }
        }
        // Enumerate bodies, never the 13^8 assignments of wildcard faces.
        // A shape fixes all competition-relevant values, including length.
        sealed class Shape
        {
            internal readonly int Lo,Copies,Width,Wings;
            internal readonly Play Power;
            internal Shape(Kind k,int lo,int hi,int copies,int width=0,int wings=0)
            {
                Lo=lo;Copies=copies;Width=width;Wings=wings;
                Power=new Play(k,hi,(hi-lo+1)*copies+width*wings);
            }
            internal bool Body(int v){return v>=Lo&&v<=Power.High;}
        }
        static readonly List<Shape>[] shapes=MakeShapes();
        static List<Shape>[] MakeShapes()
        {
            var bySize=Enumerable.Range(0,21).Select(_=>new List<Shape>()).ToArray();
            Action<Shape> add=s=>{if(s.Power.Size<=20)bySize[s.Power.Size].Add(s);};
            for(int i=0;i<15;i++){
                add(new Shape(Kind.Single,i,i,1));
                if(i>=13)continue;
                add(new Shape(Kind.Pair,i,i,2));add(new Shape(Kind.Three,i,i,3));
                add(new Shape(Kind.ThreeOne,i,i,3,1,1));add(new Shape(Kind.ThreeTwo,i,i,3,2,1));
                add(new Shape(Kind.FourTwo,i,i,4,1,2));add(new Shape(Kind.FourPairs,i,i,4,2,2));
                for(int j=i+1;j<12;j++){
                    int len=j-i+1;
                    if(len>=5)add(new Shape(Kind.Straight,i,j,1));
                    if(len>=3)add(new Shape(Kind.Pairs,i,j,2));
                    add(new Shape(Kind.Plane,i,j,3));add(new Shape(Kind.Wings,i,j,3,1,len));
                    add(new Shape(Kind.Twins,i,j,3,2,len));
                }
            }
            return bySize;
        }
        static bool IsWild(int v,int first,int second){return v==first||v==second;}
        static bool Counts(int[] cards,out int[] stock)
        {
            stock=new int[15];
            if(cards==null||cards.Length<1||cards.Length>20)return false;
            long mask=0;
            foreach(int c in cards){
                if(c<0||c>53||(mask&(1L<<c))!=0)return false;
                mask|=1L<<c;stock[Value(c)]++;
            }
            return true;
        }
        static bool FillShape(Shape s,int[] held,int[] result,int wild,int first,int second)
        {
            int distinct=0;
            for(int v=0;v<15;v++){
                int have=IsWild(v,first,second)?0:held[v];
                if(s.Body(v)){
                    if(have>s.Copies||v>=13&&have!=s.Copies)return false;
                    result[v]=s.Copies;wild-=s.Copies-have;
                }else{
                    result[v]=have;
                    if(have==0)continue;
                    if(s.Width==0)return false;
                    if(s.Width==2){
                        if(have>2||v>=13||++distinct>s.Wings)return false;
                        result[v]=2;wild-=2-have;
                    }
                }
                if(wild<0)return false;
            }
            if(wild==0)return true;
            if(s.Width==0)return false;
            // Prefer the wilds' printed ranks as wings. Suits and alternate
            // wings with the same body do not create separate strength choices.
            for(int phase=0;phase<2&&wild>0;phase++)for(int v=0;v<=12&&wild>0;v++){
                if(s.Body(v)||IsWild(v,first,second)!=(phase==0))continue;
                if(s.Width==2){
                    if(result[v]!=0||wild<2)continue;
                    result[v]=2;wild-=2;
                }else{
                    int n=Math.Min(wild,(phase==0?held[v]:4)-result[v]);
                    result[v]+=n;wild-=n;
                }
            }
            // Both printed ranks can be part of the body. Remaining single
            // wings may repeat a different rank, but never make a fifth copy.
            if(wild>0&&s.Width==1)for(int v=0;v<=12&&wild>0;v++){
                if(s.Body(v))continue;
                int n=Math.Min(wild,4-result[v]);result[v]+=n;wild-=n;
            }
            return wild==0;
        }
        static int Order(Play a,Play b)
        {
            if(a.Bomb!=b.Bomb)return a.Bomb?1:-1;
            if(a.Bomb)return a.Beats(b)?1:b.Beats(a)?-1:0;
            return a.Type!=b.Type?(int)a.Type-(int)b.Type:a.High-b.High;
        }
        internal static List<Declared> Resolved(int[] cards,int first,int second)
        {
            var result=new List<Declared>();int[] held;
            if(!Counts(cards,out held)||first<0||first>=13||second< -1||second>=13||first==second)return result;
            Enumerate(held,cards.Length,first,second,new int[15],(p,goal)=>result.Add(new Declared(p,cards,goal)));
            result.Sort((a,b)=>Order(a.Form,b.Form));return result;
        }
        // The UI and endgame search must use exactly the same declarations.
        // The receiver consumes the scratch buffer immediately.
        static void Enumerate(int[] held,int n,int first,int second,int[] goal,Action<Play,int[]> accept)
        {
            int wild=held[first]+(second<0?0:held[second]);
            int fixedRanks=n-wild-held[13]-held[14];
            if(fixedRanks==0){
                if(n==wild&&wild>=4){
                    int pure=held[first]==4?first:second;
                    bool same=wild==4&&pure>=0&&held[pure]==4;
                    accept(new Play(Kind.Bomb,same?pure:0,n,same?4:3),held);
                }else{
                    var basic=Identify(held,n);
                    if(basic.Type!=Kind.None)accept(basic,held);
                }
                return;
            }
            foreach(var shape in shapes[n])if(FillShape(shape,held,goal,wild,first,second))
                accept(shape.Power,goal);
            if(n>=4&&(n==4||second>=0&&n<=12)&&n==wild+fixedRanks){
                for(int v=0;v<=12;v++)if(!IsWild(v,first,second)&&held[v]==fixedRanks){
                    Array.Clear(goal,0,15);goal[v]=n;
                    accept(new Play(Kind.Bomb,v,n,wild==0?2:1),goal);break;
                }
            }
        }
        internal static Declared LeadOf(CardView view)
        {
            var land=view.Land;
            if(land==null||land.Mode==0||land.Lead==0||view.Trick==null||view.Trick.Length==0)return null;
            return Resolved(view.Trick,land.Sky,land.Earth).FirstOrDefault(d=>d.Form.Code==land.Lead);
        }
        internal static List<Declared> Choices(int[] cards,CardView v)
        {
            var info=v.Land;var prior=LeadOf(v);
            if(info!=null&&info.Mode==0&&info.Landlord>=0){
                var plain=new List<Declared>();int[] counts;
                if(Counts(cards,out counts)&&CanBeat(cards,v.Trick))plain.Add(new Declared(Read(cards),cards,counts));
                return plain;
            }
            if(info==null||info.Mode==0||info.Landlord<0||v.Trick.Length>0&&prior==null)return new List<Declared>();
            var all=Resolved(cards,info.Sky,info.Earth);
            return prior==null?all:all.Where(x=>x.Form.Beats(prior.Form)).ToList();
        }
    }
}
