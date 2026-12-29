#if TEST
using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    internal static class MahjongSolverTests
    {
        static int checks;
        static void Check(bool ok,string name)
        {
            if(!ok)throw new Exception("MahjongSolver: "+name);
            checks++;
        }
        static readonly int[][] None=new int[0][];
        static int[] Tiles(string text)
        {
            var result=new List<int>();
            int offset=0;
            foreach(char ch in text){
                if(ch=='m')offset=0;
                else if(ch=='p')offset=9;
                else if(ch=='s')offset=18;
                else if(ch=='r')result.Add(27);
                else if(ch>='1'&&ch<='9')result.Add(offset+ch-'1');
            }
            return result.ToArray();
        }
        static MahjongHu Hu(string text,bool red=false)
        {
            var hand=Tiles(text);
            var win=MahjongSolver.Win(red,hand,None);
            Check(win!=null,text);
            VerifyGroups(win,hand);
            return win;
        }
        static void VerifyGroups(MahjongHu win,int[] closed)
        {
            if(win.Groups.Length==0){
                Check(win.FourRed||win.Names.Contains("将将胡"),"unstructured win");return;
            }
            Check(closed.OrderBy(t=>t).SequenceEqual(win.Groups.SelectMany(g=>g).OrderBy(t=>t)),"physical tiles in proof");
            for(int i=0;i<win.Groups.Length;i++){
                var g=win.Groups[i];
                int[] natural=g.Where(x=>x!=27).ToArray();
                bool same=natural.Distinct().Count()<=1;
                bool line=!same&&natural.Min()/9==natural.Max()/9&&natural.Max()-natural.Min()<=2&&
                    natural.Distinct().Count()==natural.Length;
                Check(win.Seven||i==0?g.Length==2&&same:g.Length==3&&(same||line),"meld proof");
            }
        }
        static void Examples()
        {
            Check(Hu("m123456789p123s55").Big==0,"mixed 258");
            var weak=Tiles("m123456789p123s66");
            Check(MahjongSolver.Win(false,weak,None)==null&&MahjongSolver.Win(false,weak,None,true).Big==0,"situational free eye");
            Check(Hu("m12345678977711").Names.Contains("清一色"),"pure relaxed");
            var dual=Hu("m11122233377799");
            Check(dual.Big==2&&dual.Names.Contains("碰碰胡")&&dual.Names.Contains("清一色"),"best decomposition");
            var dragon=Hu("m11112222333344");
            Check(dragon.Big==5&&dragon.Seven&&dragon.Names.Contains("三豪华七小对"),"quads and pure seven pairs");
            Check(Hu("m11112233p4477s33").Big==2,"luxury seven pairs");
            Check(Hu("m2225558p258s2588").Names.Contains("将将胡"),"unstructured all 258");
            var open=new[]{Tiles("m123"),Tiles("p123"),Tiles("s123"),Tiles("s4444")};
            Check(MahjongSolver.Win(false,Tiles("m44"),open).Name=="全求人","four open calls");
            open[3][0]=~open[3][0];
            Check(MahjongSolver.Win(false,Tiles("m44"),open)==null,"concealed kong not all-open");
            Check(MahjongSolver.Win(false,Tiles("m55"),open).Big==0,"concealed kong normal");
            var starting=MahjongSolver.Opening(false,Tiles("m1111333p666777"));
            Check(starting.Length==4&&starting.Distinct().Count()==4&&starting.Contains("四喜")&&starting.Contains("板板胡")&&
                  starting.Contains("缺一色")&&starting.Contains("六六顺"),"distinct opening patterns");
            Check(MahjongSolver.Opening(false,Tiles("m1122p1122s11223")).Count(n=>n=="三同")==1,"one same-number bonus");
            Check(Hu("m44123p456s12389r",true).Big==0,"wild at low end of 789");
            Check(Hu("m44123p456s12379r",true).Big==0,"middle wild");
            Check(Hu("m123p456s123789rr",true).Big==0,"wild pair");
            Check(Hu("m112233p4455s67rr",true).Seven,"wild pairs");
            Check(Hu("m11223344556677",true).Seven,"prefer seven pairs");
            Check(Hu("m123p47s1523rrrr",true).FourRed&&Hu("m123p47s15234rrrr",true).FourRed,"four dragons at both opening lengths");
            Check(MahjongSolver.Opening(true,Tiles("m123p47s1523rrrr")).SequenceEqual(new[]{"四红中"}),"dragon opening");
            Check(MahjongSolver.Waits(true,Tiles("m123p47s1523rrrr"),None).Length==0,"four dragons already won");
            Check(MahjongSolver.Win(true,Tiles("m123p456s78911"),new[]{Tiles("m456")})==null,"red variant never claims chow");
            Check(MahjongSolver.Win(true,Tiles("m123p456s78911"),new[]{Tiles("rrr")})==null,"never pong a wildcard");
            Check(MahjongSolver.Win(true,Tiles("m123p456s78911"),new[]{Tiles("rrrr")})==null,"never kong a wildcard");
            Check(MahjongSolver.Win(false,Tiles("m123456789p123sr5"),None)==null,"bad face");
            Check(MahjongSolver.Win(false,Tiles("m11111234567899"),None)==null,"fifth physical copy");
            Check(MahjongSolver.Win(false,Tiles("m123p456s78911"),new[]{new[]{7,8,9}})==null,"no suit wrap");
            Check(MahjongSolver.Win(false,Tiles("m123p456s78911"),new[]{new[]{-1,0,0}})==null,"bad closed meld flag");
            Check(MahjongSolver.Win(false,null,null)==null&&MahjongSolver.Waits(true,new int[11],null).Length==0,"bad length");
            Check(MahjongSolver.Win(false,new int[14],None)==null&&MahjongSolver.Win(false,Tiles("m123"),null)==null,"invalid deal");
        }

        static void Recommendations()
        {
            var hand=Tiles("m123456p1239s5567");
            var before=hand.ToArray();
            var seen=new int[28];
            seen[25]=4;
            var waits=MahjongSolver.Advice(false,hand,None,17,seen);
            Check(waits.Any(w=>w.Tile==25&&w.Left==0)&&waits.Any(w=>w.Tile==22&&w.Left==2),"visible depleted wait");
            Check(MahjongSolver.Advice(false,hand,None,9,seen).All(w=>w.Left>=0&&w.Left<=4),"counts bounded");
            Check(MahjongSolver.Advice(false,hand,None,27,seen).Length==0,"cannot discard absent tile");
            int drop=MahjongSolver.Discard(false,hand,None);
            Check(drop==17&&before.SequenceEqual(hand)&&seen.Sum()==4,"prefer live two-sided wait, no mutation");
            var initial=Tiles("m123456789p123s55");
            Check(MahjongSolver.Advice(false,initial,None,22).Single(w=>w.Tile==22).Left==2,"discard itself becomes visible");
            var special=Tiles("m123p456s12389rrr");
            Check(MahjongSolver.Discard(true,special,None)!=27,"keep flexible dragons");
            var one=Tiles("m1145678p123s551");
            Check(MahjongSolver.Claim(false,one,None,0,new[]{Tiles("m111")})==0,"pong to ready");
            var two=Tiles("m1345678p123s551");
            Check(MahjongSolver.Claim(false,two,None,1,new[]{Tiles("m123")})==0,"chow to ready");
            Check(MahjongSolver.Claim(true,two,None,1,new[]{Tiles("m123")})<0,"decline illegal chow");
            Check(MahjongSolver.Claim(true,two,None,27,new[]{Tiles("rrr")})<0,"decline wildcard meld");
            Check(MahjongSolver.Claim(false,Tiles("m113355p2255s227"),None,0,new[]{Tiles("m111")})<0,"preserve waiting seven pairs");
            Check(MahjongSolver.Claim(false,one,None,1,new[]{Tiles("m111")})<0,"choice must use incoming");
        }

        // Independent verifier: assign wildcards to faces first, then test runs
        // by tracking what earlier ranks still owe, not by branching over melds.
        static bool Standard(int[] c,bool relax)
        {
            for(int pair=0;pair<27;pair++){
                if(c[pair]<2||!relax&&pair%9!=1&&pair%9!=4&&pair%9!=7)continue;
                bool yes=true;
                int a=0,b=0;
                for(int t=0;t<27;t++){
                    int count=c[t]-(t==pair?2:0)-a-b;
                    if(count<0||t%9>=7&&count%3!=0){yes=false;break;}
                    a=b;b=count%3;
                }
                if(yes)return true;
            }
            return false;
        }
        static bool Assign(int[] c,int wild,int low)
        {
            if(wild==0)return Standard(c,true);
            for(int t=low;t<27;t++){
                c[t]++;bool ok=Assign(c,wild-1,t);c[t]--;
                if(ok)return true;
            }
            return false;
        }
        static int Reference(int[] hand,int[][] melds,bool red,bool relax)
        {
            int[] c=new int[28];
            foreach(int t in hand)c[t]++;
            bool seven=melds.Length==0&&c.Take(27).Count(n=>n%2==1)<=c[27];
            if(red)return c[27]==4||seven||Assign(c,c[27],0)?0:-1;
            var all=hand.Concat(melds.SelectMany(g=>g).Select(t=>t<0?~t:t)).ToArray();
            bool pure=all.Select(t=>t/9).Distinct().Count()==1;
            bool allEye=all.All(t=>t%9==1||t%9==4||t%9==7);
            bool exposed=melds.Length==4&&melds.All(g=>g[0]>=0);
            bool trip=c.Count(n=>n==2)==1&&c.Count(n=>n==3)+melds.Length==4&&
                      melds.All(g=>g.Length==4||g[0]==g[1]);
            if(!seven&&!allEye&&!Standard(c,relax||pure||exposed||trip))return -1;
            return (pure?1:0)+(exposed?1:0)+(allEye?1:0)+(trip?1:0)+(seven?1+c.Count(n=>n==4):0);
        }

        static int Draw(Random rng,int[] count,int limit)
        {
            int face;
            do{face=rng.Next(limit);}while(count[face]>=4);
            count[face]++;return face;
        }
        internal static int[] Sample(Random rng,bool red,int style,out int[][] melds)
        {
            int[] counts=new int[28];
            int calls=rng.Next(5);
            var result=new List<int>();
            melds=new int[calls][];
            for(int i=0;i<4;i++){
                if(i>=calls&&style==0)break;
                int[] g;
                do{
                    int first=rng.Next(27);
                    if(i<calls&&rng.Next(4)==0)g=new[]{first,first,first,first};
                    else if((!red||i>=calls)&&rng.Next(2)==1){
                        int low=first/9*9+rng.Next(7);
                        g=new[]{low,low+1,low+2};
                    }else g=new[]{first,first,first};
                }while(g.Any(t=>counts[t]+g.Count(x=>x==t)>4));
                foreach(int face in g)counts[face]++;
                if(i<calls){
                    if(g.Length==4&&rng.Next(2)==0)g[0]=~g[0];
                    melds[i]=g;
                }else result.AddRange(g);
            }
            if(style!=0){
                int face;
                do{face=rng.Next(27);}while(counts[face]>2);
                result.Add(face);result.Add(face);counts[face]+=2;
                if(style==2){
                    int at=rng.Next(result.Count);
                    counts[result[at]]--;result[at]=Draw(rng,counts,red?28:27);
                }
                if(red){
                    int n=rng.Next(4);
                    for(int k=0;k<n;k++){
                        int at=rng.Next(result.Count);
                        if(result[at]!=27&&counts[27]<4){
                            counts[result[at]]--;counts[27]++;result[at]=27;
                        }
                    }
                }
            }else while(result.Count<14-calls*3)result.Add(Draw(rng,counts,red?28:27));
            return result.OrderBy(t=>rng.Next()).ToArray();
        }
        internal static void Cross(int samples,int seed)
        {
            var rng=new Random(seed);
            int winners=0,waiting=0;
            for(int i=0;i<samples;i++){
                bool red=(i&1)!=0;
                bool relax=i%7==5;
                int[][] melds;
                int[] hand=Sample(rng,red,i%3,out melds);
                var win=MahjongSolver.Win(red,hand,melds,relax);
                int truth=Reference(hand,melds,red,relax);
                if((win==null?-1:win.Big)!=truth)
                    throw new Exception("reference "+truth+" / "+(win==null?"none":win.Name)+" hand "+String.Join(",",hand)+" sample "+i);
                checks++;
                if(win!=null){winners++;VerifyGroups(win,hand);}
                if(i%17==0){
                    int[] small=hand.Skip(1).ToArray();
                    int[] used=new int[28];
                    foreach(int t in small)used[t]++;
                    foreach(var g in melds)foreach(int t in g)used[t<0?~t:t]++;
                    var waits=MahjongSolver.Waits(red,small,melds,null,relax);
                    var after=MahjongSolver.Advice(red,hand,melds,hand[0],null,relax);
                    Check(waits.Length==after.Length,"advice count");
                    for(int t=0;t<(red?28:27);t++){
                        int score=used[t]==4||used[27]==4?-1:Reference(small.Concat(new[]{t}).ToArray(),melds,red,relax);
                        var w=waits.FirstOrDefault(x=>x.Tile==t);
                        Check((w==null?-1:w.Hu.Big)==score,"wait reference "+t);
                        waiting++;
                        if(w!=null){
                            var a=after.Single(x=>x.Tile==t);
                            Check(w.Left==4-used[t]&&a.Left==w.Left-(t==hand[0]?1:0)&&a.Hu.Name==w.Hu.Name,"visible waits");
                        }
                    }
                }
            }
            Console.WriteLine("PASS independent reference: "+samples+" hands, "+winners+" wins, "+waiting+" candidate draws");
        }
        internal static void Run()
        {
            checks=0;
            Examples();Recommendations();Cross(1800,805117);
            Console.WriteLine("PASS Mahjong solver: "+checks+" checks");
        }
    }
}
#endif
