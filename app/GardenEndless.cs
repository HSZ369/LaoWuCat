using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace LaoWuCat
{
    internal sealed partial class GardenGame
    {
        internal bool Endless {get{return Wave>0;}}
        internal long Wave {get;private set;}

        internal static GardenGame EndlessNew(long wave,int seed)
        {
            return EndlessBoard(wave,seed,Guid.NewGuid().ToString("N"));
        }

        static GardenGame EndlessBoard(long wave,int seed,string id)
        {
            if(wave<1)throw new ArgumentOutOfRangeException("wave");
            // Fold both halves of the counter into the stream. Only the
            // intensity plateaus, not the round number or the variations.
            var game=new GardenGame{
                Wave=wave,seed=seed,Id=id,Board=new GardenTile[64],Tools=new[]{1,1,1},
                random=unchecked(0xCA79642Bu+(uint)seed*0x85EBCA6Bu+
                    (uint)wave*0x9E3779B9u+(uint)(wave>>32)*0xC2B2AE35u)
            };
            if(game.random==0)game.random=0xE1763CC1u;
            game.StageInfo=game.EndlessStage();
            game.Goals=(GardenGoal[])game.StageInfo.Goals.Clone();
            game.Opening();
            return game;
        }

        // Revisit a different season every round. Template, challenge type,
        // palette and reflections rotate on different schedules. Target
        // counts for the terrain always come from the actual placed layers.
        static readonly string[] challenges={
            "露田采摘","木匣寻香","三色果篮","晨曦烟花","木栅冲分","花间寻果",
            "双果花火","花房冲分","木桥花灯","露水双果","满园锦绣"
        };
        GardenStage EndlessStage()
        {
            long n=Wave-1;
            int tier=(int)Math.Min(10L,n/4),kind=(int)(n%challenges.Length);
            int season=(int)(n%6);
            int shape=(int)((n/6%10*7+season*3+n/60%10)%10);
            var stage=Stage(12*season+3+shape);
            stage.Name=challenges[kind];
            stage.Moves=stage.TwoStars=stage.ThreeStars=0;
            stage.Colors=kind==6&&n/11%2==0?4:n<6||n%5==0?5:6;
            bool box=kind==1||kind==4||kind==5||kind==7||kind==8||kind==10;
            bool dew=kind==0||kind==3||kind==5||kind==7||kind==9||kind==10;
            var layout=new string('.',64).ToCharArray();
            // Keep the top two rows crate-free and both edges open for
            // vertical moves. Randomise the order before selecting cells.
            var cells=new List<int>();
            for(int y=1;y<=6;y++)for(int x=1;x<=6;x++)cells.Add(y*8+x);
            for(int i=cells.Count-1;i>0;i--){
                int j=Pick(i+1),p=cells[i];cells[i]=cells[j];cells[j]=p;
            }
            bool mirror=Pick(2)>0,flip=Pick(2)>0;
            string template=stage.Layout;
            if(kind==2||kind==6){
                int at=8*(2+Pick(3))+2+Pick(3);
                layout[at]=kind==2?'-':'*';
                layout[at+(Pick(2)==0?1:8)]=kind==2?'|':'*';
            }else if(n%7==3)layout[11]='@';
            int[] cols=new int[8],rows=new int[8];
            var goals=new List<GardenGoal>();
            for(int terrain=0;terrain<2;terrain++){
                bool wood=terrain==0;
                if(!(wood?box:dew))continue;
                int left=(wood?6:9)+tier/2+Pick(3),layers=0;
                // Prefer the template's native terrain, then the other
                // terrain, then fill unused cells, without overfilling rows.
                for(int pass=0;pass<3&&left>0;pass++){
                    foreach(int cell in cells){
                        int x=cell%8,y=cell/8;
                        if(layout[cell]!='.'||wood&&(y<2||rows[y]>=4||cols[x]>=4))continue;
                        char orig=template[(flip?7-y:y)*8+(mirror?7-x:x)];
                        int match=orig=='x'||orig=='X'?0:orig=='o'||orig=='O'?1:-1;
                        if(pass!=(match==terrain?0:match>=0?1:2))continue;
                        bool thick=Pick(20)<tier;
                        layout[cell]=wood?(thick?'X':'x'):(thick?'O':'o');
                        layers+=thick?2:1;
                        if(wood){cols[x]++;rows[y]++;}
                        if(--left==0)break;
                    }
                }
                goals.Add(new GardenGoal(wood?7:6,layers));
            }
            int[] colors=Enumerable.Range(0,stage.Colors).ToArray();
            int total=kind==2?3:kind==6||kind==9?2:kind==0||kind==1||kind==5?1:0;
            for(int i=0;i<total;i++){
                int j=i+Pick(colors.Length-i),color=colors[j];
                colors[j]=colors[i];colors[i]=color;
                int need=12+Pick(5)+tier+(stage.Colors==4?15:0);
                goals.Add(new GardenGoal(color,need));
            }
            if(kind==3||kind==6||kind==8||kind==10)
                goals.Add(new GardenGoal(8,(stage.Colors==4?10:4)+tier/3+Pick(2)));
            if(kind==4||kind==7)goals.Add(new GardenGoal(9,1400+180*tier+100*Pick(4)));
            stage.Layout=new string(layout);
            stage.Goals=goals.ToArray();
            return stage;
        }

        // A round can last indefinitely. Its checkpoint never includes a
        // move history and does not contain cumulative campaign rewards.
        sealed class EndlessRecord
        {
            public int Version {get;set;}
            public int Seed {get;set;}
            public int Score {get;set;}
            public int Chain {get;set;}
            public int Stream {get;set;}
            public long Wave {get;set;}
            public string Id {get;set;}
            public string Check {get;set;}
            public int[] Tools {get;set;}
            public int[] Left {get;set;}
            public int[] Cells {get;set;}
            public EndlessRecord(){}
        }

        string SaveEndless()
        {
            // Reflection may return members in a different order once a
            // serializer has loaded other saves. Keep a canonical key order.
            var cells=new int[64];
            var snapshot=new SortedDictionary<string,object>(StringComparer.Ordinal){
                {"Version",2},{"Wave",Wave},{"Seed",seed},{"Id",Id},{"Score",Score},{"Chain",BestChain},
                {"Stream",unchecked((int)random)},{"Tools",Tools},{"Left",Goals.Select(z=>z.Left).ToArray()},{"Cells",cells}
            };
            for(int i=0;i<64;i++){
                var t=Board[i];
                cells[i]=t.Color+1+8*t.Special+64*t.Box+256*t.Dew;
            }
            var writer=Serializer();
            // Detect accidental damage. This checksum is not authorisation
            // to modify any account, wallet, score book or unlocked chapter.
            using(var hash=SHA256.Create()){
                byte[] bytes=Encoding.UTF8.GetBytes(writer.Serialize(snapshot));
                snapshot["Check"]=Convert.ToBase64String(hash.ComputeHash(bytes));
            }
            return writer.Serialize(snapshot);
        }

        static GardenGame LoadEndless(string json)
        {
            var r=Serializer().Deserialize<EndlessRecord>(json);
            Guid id;
            if(r==null||r.Version!=2||r.Wave<1||r.Stream==0||r.Score<0||r.Chain<0||r.Chain>48||
                !Guid.TryParseExact(r.Id,"N",out id)||id==Guid.Empty||id.ToString("N")!=r.Id||
                r.Cells==null||r.Cells.Length!=64||r.Tools==null||r.Tools.Length!=3||
                r.Tools.Any(x=>x<0||x>1)||r.Left==null||r.Left.Length<1||r.Left.Length>3||
                String.IsNullOrEmpty(r.Check)||r.Check.Length!=44)return null;
            var g=EndlessBoard(r.Wave,r.Seed,r.Id);
            if(r.Left.Length!=g.Goals.Length)return null;
            if(r.Score==0){
                // The only non-scoring action is a single manual shuffle.
                if(r.Tools[1]==0)g.Use(1);
                return g.SaveEndless()==json?g:null;
            }
            if(r.Chain<1||r.Score<10+30*(r.Chain-1))return null;
            int dew=0,boxes=0;
            for(int i=0;i<64;i++){
                int code=r.Cells[i];
                if(code<0||code>1023)return null;
                var t=new GardenTile{Color=(code&7)-1,Special=(code>>3)&7,Box=(code>>6)&3,Dew=(code>>8)&3};
                if(t.Dew>g.Board[i].Dew||t.Box>g.Board[i].Box||t.Special>4||t.Color>=g.StageInfo.Colors||
                    t.Box>0&&t.Special!=0||(t.Box>0||t.Special==4)!=(t.Color<0)||g.TripleAtEnd(i,t.Color))return null;
                g.Board[i]=t;
                dew+=t.Dew;boxes+=t.Box;
            }
            int minimum=0;
            for(int i=0;i<g.Goals.Length;i++){
                int kind=g.Goals[i].Kind,left=r.Left[i],target=g.Goals[i].Target;
                if(left<0||left>target||kind==6&&left!=dew||kind==7&&left!=boxes||
                    kind==9&&left!=Math.Max(0,target-r.Score))return null;
                minimum+=(target-left)*(kind==6?20:kind==7?35:kind==8?60:kind==9?0:10);
                g.Goals[i].Left=left;
            }
            if(r.Score<minimum)return null;
            g.Score=r.Score;g.BestChain=r.Chain;g.random=unchecked((uint)r.Stream);g.Tools=r.Tools;
            g.Won=g.Goals.All(z=>z.Left==0);
            if(!g.Won&&!g.HasMove())return null;
            // Require a canonical checkpoint, including every field, the
            // original seed and the integrity check over the entire round.
            return g.SaveEndless()==json?g:null;
        }
    }
}
