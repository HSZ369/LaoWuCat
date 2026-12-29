using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace LaoWuCat
{
    // Record the viewer's own snapshots. Only after play ends may a guest
    // receive the wall and deterministic actions needed to check the result.
    internal sealed class MahjongJournal
    {
        const int MaxSteps=360;
        readonly List<CardView> frames=new List<CardView>();
        readonly List<string> moves=new List<string>();
        readonly int dealer,unit;
        readonly bool red;
        readonly string round,stamp;
        readonly int[] wall;
        internal IList<CardView> Frames{get{return frames.AsReadOnly();}}
        internal int Step{get{return frames.Count-1;}}
        static string Commitment(string round,int unit,int dealer,bool red,int[] wall)
        {
            string input=round+"|"+unit.ToString(CultureInfo.InvariantCulture)+"|"+
                dealer.ToString(CultureInfo.InvariantCulture)+(red?"|R|":"|C|")+Pack(wall);
            using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(Encoding.ASCII.GetBytes(input)));
        }
        static string Pack(int[] wall)
        {
            return Convert.ToBase64String(wall.Select(f=>(byte)f).ToArray());
        }
        internal MahjongJournal(string key,CardMahjong game,bool red)
        {
            this.red=red;round=key;unit=game.Unit;dealer=game.Button;
            wall=game.InitialWall;stamp=Commitment(round,unit,dealer,red,wall);
        }
        internal MahjongJournal(CardPacket p)
        {
            this.red=p.Kind==5;round=p.Round;unit=CardRules.Base(p.Unit);
            dealer=p.View.Mahjong.Dealer;stamp=p.Seal;
        }
        internal void Write(CardPacket p)
        {
            p.Ply=moves.Count;p.Seal=stamp;
            if(p.View.Over)p.Replay=Pack(wall)+"|"+string.Join(",",moves);
        }
        internal void Log(CardMove m)
        {
            moves.Add(m.Id=="discard"?"!"+m.Amount.ToString(CultureInfo.InvariantCulture):m.Id);
        }
        internal void AddHost(CardView v)
        {
            if(frames.Count==moves.Count)frames.Add(v);
        }
        static bool Tile(int f,bool red){return f>=0&&f<=(red?27:26);}
        static bool Faces(int[] a,int n,bool red)
        {
            if(a==null||a.Length>n)return false;
            int[] count=new int[28];
            foreach(int f in a)if(!Tile(f,red)||++count[f]>4)return false;
            return true;
        }
        static bool Line(string s,int n){return s!=null&&s.Length<=n&&!s.Any(char.IsControl);}
        static bool Lines(string[] a,int max){return a!=null&&a.Length<=max&&a.All(s=>Line(s,100));}
        static bool Option(CardOption a,bool red)
        {
            if(a==null||!Line(a.Id,12)||a.Id.Length==0||!Line(a.Title,20)||a.Min<0||a.Min>a.Max||a.Max>(red?27:26)||a.Step!=1)return false;
            return a.Id=="discard"||a.Min==0&&a.Max==0&&a.Id.All(c=>c>='a'&&c<='z'||c>='0'&&c<='9');
        }
        // Before a terminal proof exists, also bound the whole projection.
        // No untrusted face index goes into a tile drawing, advice or scoring.
        internal static bool Shape(CardPacket p)
        {
            var v=p.View;
            var x=v.Mahjong;
            bool red=p.Kind==5;
            if(x==null||x.Red!=red||v.Seats==null||v.Seats.Length!=4||p.Me<0||p.Me>3||
                v.Board.Length!=0||v.Trick.Length!=0||v.Extra.Length!=0||!Faces(v.Hint,2,red)||
                x.Dealer<0||x.Dealer>3||x.From< -1||x.From>3||x.Left<0||x.Left>(red?59:55)||
                x.Draw< -1||x.Draw>(red?27:26)||x.Tile< -1||x.Tile>(red?27:26)||
                x.Advice< -1||x.Advice>(red?27:26)||!Line(x.Tip,180)||!Line(x.Phase,16)||
                x.NextDealer< -1||x.NextDealer>3||(x.NextDealer>=0)!=v.Over||
                !Faces(x.Focus,2,red)||!Faces(x.Waits,28,red)||x.Outs==null||x.Outs.Length!=x.Waits.Length||
                x.Outs.Any(i=>i<0||i>4)||!Faces(x.Birds,2,red)||x.Hits==null||x.Hits.Length!=x.Birds.Length||
                x.Hits.Any(z=>z<0||z>(red?1:3))||x.Winners==null||x.Winners.Length>3||
                x.Winners.Distinct().Count()!=x.Winners.Length||x.Winners.Any(i=>i<0||i>3)||
                x.WonTiles==null||x.WonTiles.Length!=x.Winners.Length||x.WonTiles.Any(f=>f< -1||f>(red?27:26))||
                x.Rivers==null||x.Rivers.Length!=4||x.Reveal==null||x.Reveal.Length!=4||
                x.Melds==null||x.Melds.Length!=4||x.Locked==null||x.Locked.Length!=4||
                !Lines(x.Openings,4)||x.Openings.Length!=4||!Lines(x.Lines,4)||x.Lines.Length!=4||
                !Lines(x.Details,32)||x.Groups==null||x.Groups.Length!=4||
                !v.Over&&(x.Winners.Length!=0||x.Birds.Length!=0||x.Capped)||
                v.Actions.Any(a=>!Option(a,red))||v.Actions.Select(a=>a.Id).Distinct().Count()!=v.Actions.Count)return false;
            var limit=40L*CardRules.Base(p.Unit);
            var visible=new int[28];
            int physical=x.Left;
            for(int i=0;i<4;i++){
                var seat=v.Seats[i];var melds=x.Melds[i];
                if(seat==null||seat.Count<0||seat.Count>14||!Faces(seat.Cards,14,red)||
                    seat.Cards.Length!=(v.Over||i==p.Me?seat.Count:0)||!Line(seat.Label,80)||!Line(seat.Role,30)||
                    seat.Bet<0||seat.Bet>limit||seat.Stack<0||seat.Stack>limit||seat.Delta< -limit||seat.Delta>limit||
                    !v.Over&&seat.Delta!=0||!Faces(x.Rivers[i],64,red)||!Faces(x.Reveal[i],14,red)||
                    melds==null||melds.Length>4||x.Groups[i]==null||x.Groups[i].Length>7||
                    x.Groups[i].Any(g=>!Faces(g,14,red))||!v.Over&&x.Groups[i].Length>0)return false;
                physical+=seat.Count+x.Rivers[i].Length;
                foreach(int f in x.Rivers[i].Concat(seat.Cards))if(++visible[f]>4)return false;
                foreach(var m in melds){
                    if(m==null||m.From< -1||m.From>3||m.Tiles==null||
                        !(m.Kind=="chi"||m.Kind=="peng"||m.Kind=="an"||m.Kind=="ming"||m.Kind=="jia"||
                          m.Kind=="anbu"||m.Kind=="bu"||m.Kind=="jiabu")||
                        m.Tiles.Length!=(m.Kind=="chi"||m.Kind=="peng"?3:4))return false;
                    physical+=m.Tiles.Length;
                    if(m.Concealed&&i!=p.Me&&!v.Over){
                        if(m.Tile!=-1||m.Tiles.Any(f=>f!=-1))return false;
                        continue;
                    }
                    if(!Tile(m.Tile,false)||!Faces(m.Tiles,4,false)||!m.Tiles.Contains(m.Tile))return false;
                    if(m.Kind=="chi"){
                        int[] seq=m.Tiles.OrderBy(z=>z).ToArray();
                        if(red||seq[0]/9!=seq[2]/9||seq[0]+1!=seq[1]||seq[1]+1!=seq[2])return false;
                    }else if(m.Tiles.Any(f=>f!=m.Tile))return false;
                    foreach(int f in m.Tiles)if(++visible[f]>4)return false;
                }
            }
            if(physical>(red?112:108)||v.Seats.Sum(s=>s.Delta)!=0)return false;
            var hand=v.Seats[p.Me].Cards;
            return (x.Draw<0||hand.Contains(x.Draw))&&(x.Advice<0||hand.Contains(x.Advice))&&v.Hint.All(f=>hand.Contains(f));
        }
        internal bool Receive(CardPacket p)
        {
            if(p.Seal==null||p.Seal.Length!=44||p.Seal!=stamp||p.Round!=round||
               p.View.Mahjong.Dealer!=dealer||red!=(p.Kind==5)||p.Ply<0||p.Ply>MaxSteps||
               p.Ply<Step||p.Ply>Step+1||p.View.Over!=!string.IsNullOrEmpty(p.Replay))return false;
            try{
                if(p.Ply==Step)return Same(frames[Step],p.View);
                if(p.View.Over&&!Prove(p))return false;
                frames.Add(p.View);
                return true;
            }catch(ArgumentException){return false;}
             catch(FormatException){return false;}
             catch(InvalidOperationException){return false;}
             catch(OverflowException){return false;}
        }
        // Compare typed values, not serialized text. Framework reflection can
        // enumerate public fields in a different order even inside one process.
        static bool Same(CardView a,CardView b)
        {
            if(a.Turn!=b.Turn||a.LastSeat!=b.LastSeat||a.Over!=b.Over||a.Second!=b.Second||
                a.Pot!=b.Pot||a.Stage!=b.Stage||a.Note!=b.Note||a.Detail!=b.Detail||
                !a.Board.SequenceEqual(b.Board)||!a.Trick.SequenceEqual(b.Trick)||!a.Hint.SequenceEqual(b.Hint)||
                !a.Extra.SequenceEqual(b.Extra)||!a.History.SequenceEqual(b.History)||a.Actions.Count!=b.Actions.Count)return false;
            for(int i=0;i<a.Actions.Count;i++){
                var p=a.Actions[i];var q=b.Actions[i];
                if(p.Id!=q.Id||p.Title!=q.Title||p.Min!=q.Min||p.Max!=q.Max||p.Step!=q.Step)return false;
            }
            var x=a.Mahjong;var y=b.Mahjong;
            if(x.Red!=y.Red||x.Capped!=y.Capped||x.Dealer!=y.Dealer||x.NextDealer!=y.NextDealer||
                x.Left!=y.Left||x.Draw!=y.Draw||x.From!=y.From||x.Tile!=y.Tile||x.Advice!=y.Advice||
                x.Phase!=y.Phase||x.Tip!=y.Tip||!x.Focus.SequenceEqual(y.Focus)||!x.Waits.SequenceEqual(y.Waits)||
                !x.Outs.SequenceEqual(y.Outs)||!x.Birds.SequenceEqual(y.Birds)||!x.Hits.SequenceEqual(y.Hits)||
                !x.Winners.SequenceEqual(y.Winners)||!x.WonTiles.SequenceEqual(y.WonTiles)||
                !x.Openings.SequenceEqual(y.Openings)||!x.Lines.SequenceEqual(y.Lines)||
                !x.Details.SequenceEqual(y.Details)||!x.Locked.SequenceEqual(y.Locked))return false;
            for(int i=0;i<4;i++){
                var p=a.Seats[i];var q=b.Seats[i];
                if(p.Count!=q.Count||p.Role!=q.Role||p.Label!=q.Label||p.Bet!=q.Bet||p.Delta!=q.Delta||
                    p.Stack!=q.Stack||p.Folded!=q.Folded||!p.Cards.SequenceEqual(q.Cards)||
                    !x.Rivers[i].SequenceEqual(y.Rivers[i])||!x.Reveal[i].SequenceEqual(y.Reveal[i])||
                    x.Groups[i].Length!=y.Groups[i].Length||x.Melds[i].Length!=y.Melds[i].Length)return false;
                for(int n=0;n<x.Groups[i].Length;n++)if(!x.Groups[i][n].SequenceEqual(y.Groups[i][n]))return false;
                for(int n=0;n<x.Melds[i].Length;n++){
                    var u=x.Melds[i][n];var v=y.Melds[i][n];
                    if(u.Kind!=v.Kind||u.From!=v.From||u.Tile!=v.Tile||!u.Tiles.SequenceEqual(v.Tiles))return false;
                }
            }
            return true;
        }
        bool Prove(CardPacket p)
        {
            if(p.Replay.Length>4800||p.Ply!=frames.Count||p.Ply<1)return false;
            var chunks=p.Replay.Split('|');
            if(chunks.Length!=2||chunks[0].Length>152)return false;
            var tiles=Convert.FromBase64String(chunks[0]).Select(f=>(int)f).ToArray();
            if(tiles.Length!=(red?112:108)||!Faces(tiles,tiles.Length,red)||stamp!=Commitment(round,unit,dealer,red,tiles))return false;
            var turns=chunks[1].Split(',');
            if(turns.Length!=p.Ply)return false;
            var check=new CardMahjong(unit,Enumerable.Repeat(40L*unit,4).ToArray(),dealer,0,red,tiles);
            for(int i=0;i<turns.Length;i++){
                if(check.Over||!Same(frames[i],check.View(p.Me)))return false;
                string code=turns[i];
                if(code.Length<1||code.Length>12)return false;
                CardMove m;
                if(code[0]=='!'){
                    int face;
                    if(!int.TryParse(code.Substring(1),NumberStyles.None,CultureInfo.InvariantCulture,out face)||!Tile(face,red))return false;
                    m=new CardMove("discard",face);
                }else{
                    if(code=="discard"||!code.All(c=>c>='a'&&c<='z'||c>='0'&&c<='9'))return false;
                    m=new CardMove(code);
                }
                if(!check.Apply(check.Turn,m))return false;
            }
            return check.Over&&Same(check.View(p.Me),p.View);
        }
    }
}
