using System;
using System.Collections.Generic;

namespace LaoWuCat
{
    internal sealed partial class GardenGame
    {
        void Opening()
        {
            for(int i=0;i<64;i++){
                char c=StageInfo.Layout[i];
                Board[i]=new GardenTile{
                    Color=-1,Dew=c=='o'?1:c=='O'?2:0,Box=c=='x'?1:c=='X'?2:0,
                    Special=c=='-'?1:c=='|'?2:c=='*'?3:c=='@'?4:0
                };
            }
            Deal(!Endless&&Level==1);
            if(!HasMove())Deal(true);
        }

        // The top two rows never contain a crate. Even for a pathological
        // shuffle with no possible arrangement we can build a legal starter
        // without removing a special or changing the fixed terrain.
        void Deal(bool guided)
        {
            for(int i=0;i<64;i++)Board[i].Color=-1;
            for(int i=0;i<64;i++){
                if(Board[i].Box!=0||Board[i].Special==4)continue;
                if(guided&&(i==0||i==1||i==3||i==10)){Board[i].Color=0;continue;}
                if(guided&&i==2){Board[i].Color=1;continue;}
                if(guided&&(i==9||i==11)){Board[i].Color=2+Pick(StageInfo.Colors-2);continue;}
                int x=i%8;
                int left=x>=2&&Board[i-2].Color==Board[i-1].Color?Board[i-1].Color:-1;
                int up=i>=16&&Board[i-16].Color==Board[i-8].Color?Board[i-8].Color:-1;
                // Reserve the first teaching move as exactly a horizontal
                // four, never a cross, a five-run, or a second orange match.
                int reserved=guided&&(i==4||i==8)?0:guided&&i==18?1:-1;
                int n=Pick(StageInfo.Colors-(left>=0?1:0)-(up>=0&&up!=left?1:0)
                    -(reserved>=0&&reserved!=left&&reserved!=up?1:0));
                for(int color=0;color<StageInfo.Colors;color++){
                    if(color==left||color==up||color==reserved)continue;
                    if(n--==0){Board[i].Color=color;break;}
                }
            }
        }

        bool TripleAtEnd(int i,int color)
        {
            return color>=0&&((i%8>=2&&Board[i-2].Color==color&&Board[i-1].Color==color)||
                (i>=16&&Board[i-16].Color==color&&Board[i-8].Color==color));
        }

        // A bounded constructive shuffle avoids the very low acceptance
        // rate of a blind permutation on a four-colour board.
        int[] Mix()
        {
            var before=(GardenTile[])Board.Clone();
            int[] from=(int[])identity.Clone();
            int[] positions=new int[64];
            int n=0;
            for(int i=0;i<64;i++)if(before[i].Box==0)positions[n++]=i;
            int[] pool=new int[n];
            for(int attempt=0;attempt<96;attempt++){
                Array.Copy(positions,pool,n);
                int k=0;
                bool changed=false;
                for(;k<n;k++){
                    int to=positions[k],j;
                    for(j=n-1;j>=k;j--){
                        int p=k+Pick(j+1-k);
                        int tmp=pool[p];pool[p]=pool[j];pool[j]=tmp;
                        if(!TripleAtEnd(to,before[tmp].Color))break;
                    }
                    if(j<k)break;
                    int chosen=pool[j];pool[j]=pool[k];pool[k]=chosen;
                    from[to]=chosen;
                    Board[to].Color=before[chosen].Color;Board[to].Special=before[chosen].Special;
                    if(before[to].Color!=Board[to].Color||before[to].Special!=Board[to].Special)changed=true;
                }
                if(k==n&&changed&&HasMove())return from;
            }
            Board=before;
            Deal(true);
            return (int[])identity.Clone();
        }

        void Exchange(int a,int b)
        {
            int c=Board[a].Color,p=Board[a].Special;
            Board[a].Color=Board[b].Color;Board[a].Special=Board[b].Special;
            Board[b].Color=c;Board[b].Special=p;
        }
        bool MatchAt(int i)
        {
            int c=Board[i].Color,x=i%8;
            if(c<0)return false;
            return TripleAtEnd(i,c)||
                x!=0&&x!=7&&Board[i-1].Color==c&&Board[i+1].Color==c||
                x<=5&&Board[i+1].Color==c&&Board[i+2].Color==c||
                i>=8&&i<56&&Board[i-8].Color==c&&Board[i+8].Color==c||
                i<48&&Board[i+8].Color==c&&Board[i+16].Color==c;
        }
        bool Pair(int a,int b)
        {
            int sa=Board[a].Special,sb=Board[b].Special;
            return sa==4||sb==4||sa>0&&sb>0;
        }
        internal bool CanSwap(int a,int b)
        {
            if(Over||a<0||b<0||a>=64||b>=64||Math.Abs(a%8-b%8)+Math.Abs(a/8-b/8)!=1||
                Board[a].Box!=0||Board[b].Box!=0||Board[a].Empty||Board[b].Empty)return false;
            if(Pair(a,b))return true;
            if(Board[a].Color==Board[b].Color)return false;
            Exchange(a,b);
            bool match=MatchAt(a)||MatchAt(b);
            Exchange(a,b);
            return match;
        }
        bool HasMove()
        {
            for(int i=0;i<64;i++)
                if((i%8<7&&CanSwap(i,i+1))||(i<56&&CanSwap(i,i+8)))return true;
            return false;
        }

        // Each vertical run bounded by a crate refills from its own top.
        // Only the jewel and special move. Dew stays on its square.
        int[] Fall()
        {
            int[] from=(int[])identity.Clone();
            for(int x=0;x<8;x++){
                int to=x+56;
                for(int i=to;i>=x-8;i-=8){
                    if(i<0||Board[i].Box>0){
                        int next=-1;
                        while(to>i){
                            Board[to].Color=Pick(StageInfo.Colors);Board[to].Special=0;
                            from[to]=next--;to-=8;
                        }
                        to=i-8;
                    }else if(!Board[i].Empty){
                        from[to]=i;
                        Board[to].Color=Board[i].Color;Board[to].Special=Board[i].Special;
                        to-=8;
                    }
                }
            }
            return from;
        }

        internal int[] Hint()
        {
            if(Over)return none;
            if(!Endless&&Level==1&&actions.Count==0&&CanSwap(10,2))return new[]{10,2};
            int a=-1,b=-1,best=Int32.MinValue;
            for(int i=0;i<64;i++){
                for(int j=1;j<=8;j+=7){
                    int n=i+j;
                    if(!CanSwap(i,n))continue;
                    int r=RankMove(i,n);
                    if(r>best){best=r;a=i;b=n;}
                    // Direction matters when two powered jewels combine.
                    if(Pair(i,n)){
                        r=RankMove(n,i);
                        if(r>best){best=r;a=n;b=i;}
                    }
                }
            }
            return a==-1?none:new[]{a,b};
        }

        // Evaluate only the visible first blast, never future random refills.
        int RankMove(int a,int b)
        {
            var g=(GardenGame)MemberwiseClone();
            g.Board=(GardenTile[])Board.Clone();
            g.Goals=(GardenGoal[])Goals.Clone();
            g.Exchange(a,b);
            Blast w=g.Pair(a,b)?g.Combine(a,b):g.Matches(a,b);
            if(w==null)return -1;
            g.Clear(w,1);
            int rank=g.Score-Score;
            for(int i=0;i<Goals.Length;i++){
                int gain=Goals[i].Left-g.Goals[i].Left;
                if(gain<=0)continue;
                int kind=Goals[i].Kind;
                if(kind==9){rank+=gain/2;continue;}
                int weight=kind==6?150:kind==7?100:kind==8?120:64;
                rank+=gain*weight+(g.Goals[i].Left==0?60:0);
            }
            for(int i=0;i<64;i++)if(w.New[i]>0)rank+=w.New[i]==4?420:w.New[i]==3?160:105;
            return rank;
        }
    }
}
