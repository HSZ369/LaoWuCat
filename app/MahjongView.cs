using System;

namespace LaoWuCat
{
    // Tile values are 0..8 万, 9..17 筒, 18..26 条, 27 红中.
    // An opponent's concealed kong has no public face before settlement.
    internal sealed class MahjongMeld
    {
        public string Kind="";
        public int From=-1,Tile=-1;
        public int[] Tiles=new int[0];
        internal bool Concealed {get{return Kind=="an"||Kind=="anbu";}}
        internal MahjongMeld Project(bool owner)
        {
            bool hide=Concealed&&!owner;
            return new MahjongMeld{Kind=Kind,From=From,Tile=hide?-1:Tile,
                Tiles=hide?new[]{-1,-1,-1,-1}:(int[])Tiles.Clone()};
        }
    }

    // Each viewer receives their own projection, including only their own
    // decision support. The replay transcript is never part of this DTO.
    internal sealed class MahjongView
    {
        public bool Red,Capped;
        public int Dealer,NextDealer=-1,Left,Draw=-1,From=-1,Tile=-1,Advice=-1;
        public string Phase="",Tip="";
        public int[][] Rivers=new int[4][],Reveal=new int[4][];
        public MahjongMeld[][] Melds=new MahjongMeld[4][];
        public bool[] Locked=new bool[4];
        public string[] Openings=new string[4],Lines=new string[4],Details=new string[0];
        public int[] Focus=new int[0],Waits=new int[0],Outs=new int[0];
        // One entry per bird. Hits is the target seat for Changsha, or 1/0
        // for red-dragon games. Winners and WonTiles are parallel.
        public int[] Birds=new int[0],Hits=new int[0],Winners=new int[0],WonTiles=new int[0];
        // Winner decomposition by seat, empty until the hand has settled.
        public int[][][] Groups=new int[4][][];
        internal static string Face(int tile)
        {
            if(tile<0||tile>27)return "暗牌";
            return tile==27?"红中":(tile%9+1).ToString()+"万筒条"[tile/9];
        }
    }
}
