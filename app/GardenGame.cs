using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    // Coordinates count from zero, left to right, then top to bottom.
    // Color -1 is an empty space, a crate or a colourless rainbow.
    internal struct GardenTile
    {
        internal int Color,Special,Box,Dew;
        internal bool Empty { get { return Color<0&&Special==0&&Box==0; } }
    }
    internal struct GardenGoal
    {
        // Kinds 0..5 gather fruit, 6 and 7 count layers, 8 counts new
        // specials, 9 counts points earned before the remaining-move bonus.
        internal int Kind,Target,Left;
        internal GardenGoal(int kind,int n){Kind=kind;Target=Left=n;}
    }
    internal sealed class GardenStage
    {
        internal int Level,Chapter,Moves,Colors,TwoStars,ThreeStars;
        internal string Name,Theme;
        internal GardenGoal[] Goals;
        internal string Layout;
    }
    internal sealed class GardenFrame
    {
        // 0 swap, 1 blast, 2 gravity, 3 rearrange. Snapshots do not alias
        // game state. From[to] < 0 means a refill above the current segment.
        internal int Kind,Points,Chain;
        internal GardenTile[] Board;
        internal int[] Hit,Fired,From;
        internal GardenGoal[] Goals;
    }
    internal sealed class GardenTurn
    {
        internal bool Valid,Shuffled;
        internal string Message="";
        internal int Chain,Points;
        internal GardenFrame[] Frames=new GardenFrame[0];
    }

    internal sealed partial class GardenGame
    {
        internal const int Count=72;
        internal int Level {get{return StageInfo.Level;}}
        internal GardenStage StageInfo {get;private set;}
        internal GardenTile[] Board {get;private set;}
        internal GardenGoal[] Goals {get;private set;}
        internal int[] Tools {get;private set;}
        internal int Moves {get;private set;}
        internal int Score {get;private set;}
        internal int BestChain {get;private set;}
        internal bool Won {get;private set;}
        internal bool Over {get{return Won||!Endless&&Moves==0;}}
        internal int Stars {get{return !Won||Endless?0:Score>=StageInfo.ThreeStars?3:Score>=StageInfo.TwoStars?2:1;}}
        internal string Id {get;private set;}

        int seed;
        uint random;
        bool recording=true;
        readonly List<int> actions=new List<int>();
        static readonly int[] none=new int[0];
        static readonly int[] identity=Enumerable.Range(0,64).ToArray();
        GardenGame(){}

        internal static GardenGame New(int level,int seed)
        {
            return Create(level,seed,Guid.NewGuid().ToString("N"));
        }

        static GardenGame Create(int level,int seed,string id)
        {
            GardenStage stage=Stage(level);
            var game=new GardenGame{
                StageInfo=stage,Moves=stage.Moves,Goals=(GardenGoal[])stage.Goals.Clone(),
                Board=new GardenTile[64],Tools=new[]{1,1,1},seed=seed,Id=id,
                random=unchecked((uint)seed+0x7F4A7C15u+(uint)level*0x9E3779B9u)
            };
            if(game.random==0)game.random=0x79AAF9E3u;
            game.Opening();
            return game;
        }

        // Use a local stream so continuing a game reproduces the same garden.
        int Pick(int size)
        {
            uint x=random;
            x^=x<<13;x^=x>>17;x^=x<<5;
            random=x;
            return (int)(((ulong)x*(uint)size)>>32);
        }

        internal GardenTurn Swap(int a,int b)
        {
            if(Over)return Refuse("本关已结算");
            if(!CanSwap(a,b))return Refuse("相邻交换，连成三个才消除");
            return Play(a,b);
        }
        internal GardenTurn Use(int tool,int at=-1)
        {
            if(Over)return Refuse("本关已结算");
            if(tool<0||tool>=Tools.Length||Tools[tool]<=0)return Refuse("本关道具已用完");
            if(tool==1)at=0;
            if(at<0||at>=64)return Refuse("请在棋盘中选一格");
            return Play(64+tool,at);
        }
        static GardenTurn Refuse(string why){return new GardenTurn{Message=why};}

        // Journal legal actions, including tool use, only once they have
        // resolved completely. Recovery never trusts stored counters or board
        // contents. Invalid or interrupted records fail closed.
        sealed class Record
        {
            public int Version,Level,Seed;
            public string Id;
            public int[] Actions,State;
            public Record(){}
        }
        int[] Signature()
        {
            var values=new List<int>(80){Level,Moves,Score,BestChain,Stars,unchecked((int)random)};
            values.AddRange(Tools);
            foreach(var g in Goals)values.Add(g.Left);
            foreach(var t in Board)values.Add(t.Color+1+8*t.Special+64*t.Box+256*t.Dew);
            return values.ToArray();
        }
        static JavaScriptSerializer Serializer()
        {
            return new JavaScriptSerializer{MaxJsonLength=4096,RecursionLimit=6};
        }
        internal string Save()
        {
            if(Endless)return SaveEndless();
            return Serializer().Serialize(new Record{Version=1,Level=Level,Seed=seed,Id=Id,Actions=actions.ToArray(),State=Signature()});
        }
        internal static GardenGame Load(string json)
        {
            if(String.IsNullOrWhiteSpace(json)||json.Length>4096)return null;
            try{
                Record r=Serializer().Deserialize<Record>(json);
                if(r!=null&&r.Version==2)return LoadEndless(json);
                Guid id;
                if(r==null||r.Version!=1||r.Level<1||r.Level>Count||!Guid.TryParseExact(r.Id,"N",out id)||id==Guid.Empty||
                    r.Actions==null||r.State==null||r.State.Length>80)return null;
                var g=Create(r.Level,r.Seed,r.Id);
                if(r.Actions.Length>g.Moves+g.Tools.Sum())return null;
                g.recording=false;
                foreach(int key in r.Actions){
                    if(key<0||key>=67*64||key/64==65&&key%64!=0)return null;
                    int a=key/64,b=key%64;
                    if(!(a>=64?g.Use(a-64,b):g.Swap(a,b)).Valid)return null;
                }
                g.recording=true;
                return r.State.SequenceEqual(g.Signature())?g:null;
            }catch(ArgumentException){return null;}
            catch(InvalidOperationException){return null;}
            catch(FormatException){return null;}
            catch(OverflowException){return null;}
            catch(InvalidCastException){return null;}
            catch(Exception ex){
                // Framework type converters wrap an out-of-range JSON
                // number inside a plain Exception on some .NET versions.
                var cause=ex.GetBaseException();
                if(cause is OverflowException||cause is FormatException||cause is InvalidCastException||
                    cause is ArgumentException)return null;
                throw;
            }
        }
    }
}
