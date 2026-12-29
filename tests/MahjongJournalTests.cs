#if TEST
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    internal static class MahjongJournalTests
    {
        static readonly JavaScriptSerializer Json=new JavaScriptSerializer{MaxJsonLength=16384,RecursionLimit=12};
        static void Check(bool ok,string why){if(!ok)throw new Exception("Mahjong journal: "+why);}
        static CardPacket Copy(CardPacket packet){return Json.Deserialize<CardPacket>(Json.Serialize(packet));}
        // A desktop CLR can enumerate the same fields in different orders.
        // Deliberately reverse JSON member order, including nested melds, but
        // never reverse the arrays that represent hands, rivers and actions.
        static object Reorder(object value)
        {
            var fields=value as Dictionary<string,object>;
            if(fields!=null)return fields.Reverse().ToDictionary(p=>p.Key,p=>Reorder(p.Value));
            var array=value as object[];
            return array==null?value:array.Select(Reorder).ToArray();
        }
        static void InvalidResults(MahjongJournal reader,CardPacket valid)
        {
            var bad=Copy(valid);
            bad.View.Mahjong.Details[0]+=" · 错";
            Check(MahjongJournal.Shape(bad)&&!reader.Receive(bad),"altered receipt");
            bad=Copy(valid);
            var h=bad.View.Seats.Select(x=>x.Cards).First(a=>a.Distinct().Count()>1);
            int k=Array.FindIndex(h,t=>t!=h[0]),first=h[0];h[0]=h[k];h[k]=first;
            Check(MahjongJournal.Shape(bad)&&!reader.Receive(bad),"altered hand order");
            bad=Copy(valid);bad.View.Mahjong.Groups[0]=Enumerable.Range(0,8).Select(i=>new[]{0,1,2}).ToArray();
            Check(!MahjongJournal.Shape(bad),"too many groups");
            bad=Copy(valid);bad.Replay+=",pass";
            Check(!reader.Receive(bad),"extra replay move");
            bad=Copy(valid);bad.View.Mahjong.NextDealer=(bad.View.Mahjong.NextDealer+1)%4;
            Check(MahjongJournal.Shape(bad)&&!reader.Receive(bad),"altered next dealer");
        }
        static int Game(bool red,int seed,int unit)
        {
            int u=CardRules.Base(unit);
            var g=new CardMahjong(u,Enumerable.Repeat(40L*u,4).ToArray(),seed%4,seed,red);
            string id=Guid.NewGuid().ToString("N");
            var writer=new MahjongJournal(id,g,red);
            var readers=new MahjongJournal[4];
            var cultures=new[]{"zh-CN","fr-FR","en-US","de-DE"}.Select(c=>new CultureInfo(c)).ToArray();
            for(int step=0;step<=360;step++){
                for(int seat=0;seat<4;seat++){
                    Thread.CurrentThread.CurrentCulture=cultures[0];
                    var p=new CardPacket{Type="table",Kind=red?5:4,Unit=unit,Size=4,Me=seat,Round=id,View=g.View(seat)};
                    writer.Write(p);
                    Check(p.Ply==step&&p.View.Over==!String.IsNullOrEmpty(p.Replay),"proof only at settlement");
                    string original=Json.Serialize(p);
                    Thread.CurrentThread.CurrentCulture=cultures[seat];
                    string reordered=Json.Serialize(Reorder(Json.DeserializeObject(original)));
                    var copy=Json.Deserialize<CardPacket>(reordered);
                    Check(original!=reordered&&MahjongJournal.Shape(copy),"permuted object members");
                    if(step==0){
                        readers[seat]=new MahjongJournal(copy);
                        var bad=Copy(p);var hand=p.View.Seats[seat].Cards;
                        bad.View.Mahjong.Draw=Enumerable.Range(0,27).First(t=>!hand.Contains(t));
                        Check(!MahjongJournal.Shape(bad),"hidden draw outside own hand");
                        bad.View.Hint=new[]{bad.View.Mahjong.Draw};bad.View.Mahjong.Draw=p.View.Mahjong.Draw;
                        Check(!MahjongJournal.Shape(bad),"invalid hint");
                    }
                    if(g.Over)InvalidResults(readers[seat],copy);
                    Check(readers[seat].Receive(copy)&&readers[seat].Receive(p)&&readers[seat].Step==step,
                        "verified replay and duplicate, seat "+seat+" step "+step);
                }
                Thread.CurrentThread.CurrentCulture=cultures[0];
                if(g.Over)return (step+1)*4;
                var action=g.Bot(g.Turn);
                Check(g.Apply(g.Turn,action),"legal move");
                writer.Log(action);
            }
            throw new Exception("Mahjong journal turn limit");
        }
        internal static void Run()
        {
            var previous=Thread.CurrentThread.CurrentCulture;
            try{
                int frames=Game(false,861019,100000)+Game(false,863001,0)+Game(true,862025,50000);
                Console.WriteLine("PASS Mahjong proof, four locales, unordered fields, ordered tiles and receipt integrity, "+frames+" frames");
            }finally{Thread.CurrentThread.CurrentCulture=previous;}
        }
    }
}
#endif
