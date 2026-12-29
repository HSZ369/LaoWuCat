using System;
using System.Collections.Generic;

namespace LaoWuCat
{
    internal sealed partial class GardenGame
    {
        // A wave resolves all simultaneous lines and every powered jewel
        // reached by them. No square can be damaged or triggered twice.
        sealed class Blast
        {
            internal readonly List<int> Hit=new List<int>();
            internal readonly List<int> Fired=new List<int>();
            readonly bool[] marked=new bool[64];
            internal readonly bool[] Spent=new bool[64];
            internal readonly int[] New=new int[64];

            internal void Add(int i)
            {
                if(marked[i])return;
                marked[i]=true;Hit.Add(i);
            }
            internal void Trigger(int i)
            {
                if(Spent[i])return;
                Spent[i]=true;Fired.Add(i);Add(i);
            }
            internal void Row(int y)
            {
                if(y<0||y>=8)return;
                for(int i=0;i<8;i++)Add(y*8+i);
            }
            internal void Column(int x)
            {
                if(x<0||x>=8)return;
                for(int i=0;i<64;i+=8)Add(i+x);
            }
            internal void Cross(int p,int radius)
            {
                for(int j=-radius;j<=radius;j++){Row(p/8+j);Column(p%8+j);}
            }
            internal void Square(int p,int radius)
            {
                for(int y=Math.Max(0,p/8-radius);y<=Math.Min(7,p/8+radius);y++)
                    for(int x=Math.Max(0,p%8-radius);x<=Math.Min(7,p%8+radius);x++)Add(y*8+x);
            }
        }

        static int Root(int[] groups,int i)
        {
            while(groups[i]!=i)i=groups[i];
            return i;
        }

        // Unite intersecting runs, not merely neighbouring cells. Two
        // parallel matches of the same colour each earn their own special.
        Blast Matches(int a=-1,int b=-1)
        {
            int first=0;
            while(first<64&&!TripleAtEnd(first,Board[first].Color))first++;
            if(first==64)return null;
            var w=new Blast();
            int[] groups=(int[])identity.Clone();
            var horizontal=new int[64];var vertical=new int[64];
            for(int axis=0;axis<2;axis++){
                int step=axis==0?1:8;
                int[] lengths=axis==0?horizontal:vertical;
                for(int line=0;line<8;line++){
                    int start=axis==0?8*line:line;
                    int end=start+step*8;
                    for(int i=start;i<end;){
                        int color=Board[i].Color,j=i+step;
                        while(j<end&&Board[j].Color==color)j+=step;
                        int count=(j-i)/step;
                        if(color>=0&&count>=3){
                            int root=Root(groups,i);
                            for(int k=i;k<j;k+=step){
                                groups[Root(groups,k)]=root;
                                lengths[k]=count;
                                w.Add(k);
                            }
                        }
                        i=j;
                    }
                }
            }
            int[] best=new int[64],where=new int[64];
            foreach(int k in w.Hit){
                int h=horizontal[k],v=vertical[k],r=Root(groups,k);
                int sp=h>=5||v>=5?4:h>0&&v>0?3:h==4?1:v==4?2:0;
                if(sp==0)continue;
                int merit=sp*100+(k==b?45:k==a?35:0)+(Board[k].Special==0?10:0)
                    -Math.Abs(k%8*2-7)/2-Math.Abs(k/8*2-7)/2;
                if(merit<=best[r])continue;
                best[r]=merit;where[r]=k;
            }
            for(int i=0;i<64;i++)if(best[i]>0){
                int k=where[i],h=horizontal[k],v=vertical[k];
                w.New[k]=h>=5||v>=5?4:h>0&&v>0?3:h==4?1:2;
            }
            return w;
        }

        void Power(Blast w,int at,int kind)
        {
            switch(kind){
                case 1:w.Row(at/8);break;
                case 2:w.Column(at%8);break;
                case 3:w.Square(at,1);break;
                case 4:
                    int[] counts=new int[6];
                    for(int i=0;i<64;i++)if(Board[i].Color>=0)counts[Board[i].Color]++;
                    int preferred=0;
                    for(int i=1;i<6;i++)if(counts[i]>counts[preferred])preferred=i;
                    for(int i=0;i<64;i++)if(Board[i].Color==preferred)w.Add(i);
                    break;
            }
        }
        Blast Combine(int a,int b)
        {
            var w=new Blast();
            int p=Board[a].Special,q=Board[b].Special;
            if(p==4&&q==4){
                w.Trigger(a);w.Trigger(b);
                for(int i=0;i<64;i++)w.Add(i);
            }else if(p==4||q==4){
                int rainbow=p==4?a:b,target=p==4?b:a;
                w.Trigger(rainbow);
                int color=Board[target].Color,power=Board[target].Special;
                for(int i=0;i<64;i++){
                    if(Board[i].Color!=color)continue;
                    w.Add(i);
                    if(power>0&&Board[i].Special==0){
                        w.Trigger(i);
                        Power(w,i,power);
                    }
                }
            }else{
                w.Trigger(a);w.Trigger(b);
                if(p==3&&q==3)w.Square(b,2);
                else w.Cross(b,p==3||q==3?1:0);
            }
            return w;
        }

        void Collect(int kind,int number)
        {
            for(int i=0;i<Goals.Length;i++)if(Goals[i].Kind==kind)
                Goals[i].Left=Math.Max(0,Goals[i].Left-number);
        }
        int Clear(Blast w,int chain)
        {
            // Expand the complete blast before changing the board, so chain
            // reactions do not depend on whether iteration was left to right.
            for(int k=0;k<w.Hit.Count;k++){
                int i=w.Hit[k];
                if(Board[i].Box>0)continue;
                if(i%8>0&&Board[i-1].Box>0)w.Add(i-1);
                if(i%8<7&&Board[i+1].Box>0)w.Add(i+1);
                if(i>=8&&Board[i-8].Box>0)w.Add(i-8);
                if(i<56&&Board[i+8].Box>0)w.Add(i+8);
                if(Board[i].Special>0&&!w.Spent[i]){
                    w.Trigger(i);
                    Power(w,i,Board[i].Special);
                }
            }
            int points=w.Fired.Count*30;
            foreach(int i in w.Hit){
                if(Board[i].Box>0){
                    Board[i].Box--;Collect(7,1);points+=35;
                    continue;
                }
                if(Board[i].Dew>0){Board[i].Dew--;Collect(6,1);points+=20;}
                if(Board[i].Color>=0)Collect(Board[i].Color,1);
                points+=10;
                Board[i].Special=w.New[i];
                if(w.New[i]!=0){Collect(8,1);points+=60;}
                if(w.New[i]==0||w.New[i]==4)Board[i].Color=-1;
            }
            points=points*Math.Min(chain+1,6)/2;
            // A single endless board has no action limit. Never wrap a
            // positive score, or report more than the applied points.
            points=Math.Min(points,Int32.MaxValue-Score);
            Score+=points;
            Collect(9,points);
            return points;
        }
    }
}
