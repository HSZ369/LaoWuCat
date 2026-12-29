#if TEST
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    internal static class MahjongGameTests
    {
        static readonly int[] Plain={0,1,2,3,4,5,9,10,11,18,19,20,13};
        static readonly int[] NeedFive={3,5,9,10,11,12,13,14,18,19,20,10,10};
        static readonly int[] NeedFiveToo={3,5,0,1,2,21,22,23,24,25,26,19,19};
        static readonly int[] Hidden={0,0,0,0,3,4,5,9,10,11,18,19,20,13};
        static readonly JavaScriptSerializer Json=new JavaScriptSerializer{MaxJsonLength=16384,RecursionLimit=12};
        static int checks,steps,biggest;
        static void Test(bool value,string reason)
        {
            checks++;if(!value)throw new Exception("Mahjong: "+reason);
        }
        static void Bad(Action action)
        {
            try{action();}catch(ArgumentException){checks++;return;}
            throw new Exception("Mahjong invalid fixture accepted");
        }
        static long[] Funds(int u=10){return Enumerable.Repeat(40L*u,4).ToArray();}
        static CardMahjong Set(bool red,int[] east=null,int[] south=null,int[] west=null,int[] north=null,
            int[] draws=null,int[] tail=null,int seed=532)
        {
            var deck=Enumerable.Repeat(-1,red?112:108).ToArray();
            var counts=Enumerable.Repeat(4,deck.Length/4).ToArray();
            Action<int,int> put=(pos,tile)=>{
                if(deck[pos]!=-1||--counts[tile]<0)throw new Exception("invalid test wall "+tile+" at "+pos);
                deck[pos]=tile;
            };
            var seats=new[]{east,south,west,north};
            for(int i=0;i<4;i++)if(seats[i]!=null)
                for(int j=0;j<seats[i].Length;j++)put(4*j+i,seats[i][j]);
            if(draws!=null)for(int i=0;i<draws.Length;i++)put(53+i,draws[i]);
            if(tail!=null)for(int i=0;i<tail.Length;i++)put(deck.Length-1-i,tail[i]);
            var rng=new Random(seed);
            var fill=counts.SelectMany((n,t)=>Enumerable.Repeat(t,n)).OrderBy(x=>rng.Next()).ToArray();
            int k=0;
            for(int p=0;p<deck.Length;p++)if(deck[p]<0)deck[p]=fill[k++];
            var g=new CardMahjong(10,Funds(),0,seed,red,deck);
            deck[0]=-1;
            Test(g.InitialWall[0]>=0&&!g.Over&&g.Hands[0].Count==14&&g.Hands.Skip(1).All(h=>h.Count==13),"wall copy and deal");
            return g;
        }
        static CardView View(CardMahjong g){return g.View(g.Over?0:g.Turn);}
        static bool Has(CardMahjong g,string id){return View(g).Actions.Any(a=>a.Id==id);}
        static void Act(CardMahjong g,string id,int tile=0)
        {
            var v=View(g);
            Test(v.Actions.Any(a=>a.Id==id)&&g.Apply(g.Turn,new CardMove(id,tile)),
                "action "+id+" "+tile+" in "+g.Stage+" at "+g.Turn+" ["+String.Join(",",v.Actions.Select(a=>a.Id))+"]");
            steps++;
        }
        static void Opening(CardMahjong g)
        {
            while(!g.Over&&View(g).Mahjong.Phase=="opening")Act(g,"pass");
        }
        static void Until(CardMahjong g,int seat,string id)
        {
            for(int i=0;i<12&&!g.Over;i++){
                if(g.Turn==seat&&Has(g,id))return;
                if(!Has(g,"pass"))break;
                Act(g,"pass");
            }
            throw new Exception("Mahjong: seat "+seat+" not offered "+id+" at "+g.Stage+" "+g.Turn);
        }
        static void Decline(CardMahjong g)
        {
            while(!g.Over&&Has(g,"pass")&&View(g).Mahjong.Phase!="sea")Act(g,"pass");
        }
        static void Ended(CardMahjong g,params long[] amounts)
        {
            var v=View(g);var x=v.Mahjong;
            Test(g.Over&&v.Turn==-1&&v.Actions.Count==0&&g.Bot(-1)==null&&!g.Apply(-1,new CardMove("hu")),"terminal state");
            Test(g.Delta.SequenceEqual(amounts)&&g.Delta.Sum()==0,"balances "+String.Join(",",g.Delta)+" expected "+String.Join(",",amounts));
            Test(x.Details.Length<=28&&x.Details.All(s=>s.Length<=80)&&x.Lines.All(s=>s.Length>0),"receipts");
        }
        static void Score()
        {
            var hand=Plain.Concat(new[]{13}).ToArray();
            var g=Set(false,hand,draws:new[]{1,2});
            Opening(g);Act(g,"hu");
            Ended(g,350,-140,-140,-70);
            var m=View(g).Mahjong;
            Test(m.Dealer==0&&m.NextDealer==0&&m.Groups[0].Length==5&&m.Lines[0].Contains("天胡")&&m.Birds.SequenceEqual(new[]{1,2}),"heaven and birds");
            g=Set(false,hand,draws:new[]{0,4});Opening(g);Act(g,"hu");
            Ended(g,400,-134,-133,-133);
            Test(View(g).Mahjong.Capped,"net cap and rounding");
            g=Set(false,new[]{13},Plain,Plain,draws:new[]{1,2});
            Opening(g);Act(g,"discard",13);Until(g,1,"hu");Act(g,"hu");
            Until(g,2,"hu");Act(g,"hu");Decline(g);
            Ended(g,-280,140,140,0);m=View(g).Mahjong;
            Test(m.Lines[1].Contains("地胡")&&m.Winners.SequenceEqual(new[]{1,2})&&m.NextDealer==1,"first discard multi-win");
            g=Set(false,new[]{26},Plain,draws:new[]{13,1,2});
            Opening(g);Act(g,"discard",26);Until(g,1,"discard");
            Test(View(g).Mahjong.Draw==13&&View(g).Seats[1].Cards.Last()==13,"private separated draw");
            Act(g,"hu");Ended(g,-50,130,-50,-30);
            Test(View(g).Mahjong.Lines[1].Contains("自摸"),"small self draw after birds");
            g=Set(true,south:new[]{27,27,27,27},tail:new[]{0,4});
            Test(g.Turn==1&&View(g).Actions.Count==1&&g.Bot(1).Id=="hu"&&!g.Apply(1,new CardMove("pass")),"four red opening awaits confirmation");
            Act(g,"hu");Ended(g,-40,120,-40,-40);
            g=Set(true,new[]{0,0,3,3,6,6,9,9,12,12,18,18,20,27},tail:new[]{27,8});
            Act(g,"hu");Ended(g,120,-40,-40,-40);
            Test(View(g).Mahjong.Groups[0].Length==7&&View(g).Mahjong.Hits.SequenceEqual(new[]{1,1}),"seven pairs a red joker and red bird");
        }
        static void Calls()
        {
            var g=Set(false,new[]{0,0,0,0,2,2,2,3,3,3,5,6,8,15});
            Test(g.Turn==0&&Has(g,"show")&&!g.View(1).Mahjong.Reveal[0].Any(),"opening secret until reveal");
            Act(g,"show");Opening(g);
            var v=g.View(1);
            Test(!g.Over&&g.Turn==0&&v.Mahjong.Reveal[0].Length==14&&v.Mahjong.Openings[0].Contains("板板胡")&&
                v.Mahjong.Openings[0].Contains("六六顺")&&v.Mahjong.Openings[0].Contains("缺一色")&&v.Mahjong.Openings[0].Contains("四喜"),
                "optional public opening continues");
            g=Set(false,new[]{4},new[]{3,5},new[]{4,4});
            Opening(g);Act(g,"discard",4);
            while(Has(g,"hu"))Act(g,"pass");
            Test(g.Turn==2&&Has(g,"peng")&&!g.View(1).Actions.Any(),"pong before chow");
            Act(g,"pass");Until(g,1,"chi3");Act(g,"chi3");
            var q=View(g).Mahjong;
            Test(g.Turn==1&&q.Draw==-1&&q.Melds[1].Single().From==0&&q.Melds[1][0].Tiles.SequenceEqual(new[]{3,4,5})&&
                q.Rivers[0].Length==0&&g.Hands[1].Count==11,"chow moved one river tile");
            g=Set(true,new[]{4},new[]{3,5},new[]{4,4});
            Act(g,"discard",4);Test(g.Turn==2&&Has(g,"peng")&&!Has(g,"hu"),"red cannot hu discard");
            Act(g,"pass");Test(g.Turn==1&&Has(g,"discard")&&!Has(g,"chi3"),"no red chow");
            g=Set(false,new[]{4},west:NeedFive,draws:new[]{4,7,4});
            Opening(g);Act(g,"discard",4);Until(g,2,"hu");Act(g,"pass");
            Until(g,1,"discard");Act(g,"discard",4);
            while(!Has(g,"discard")){
                Test(g.Turn!=2||!Has(g,"hu"),"cannot claim lower hand after declining");
                Act(g,"pass");
            }
            Test(g.Turn==2,"decliner finally draws");
            Act(g,"discard",7);Until(g,3,"discard");Act(g,"discard",4);Until(g,2,"hu");
        }
        static void Kongs()
        {
            var g=Set(false,Hidden,tail:new[]{13,13});
            Opening(g);Test(Has(g,"kong0")&&Has(g,"bu0"),"listening offers both");
            Act(g,"kong0");
            var mine=g.View(0).Mahjong;var other=g.View(1).Mahjong;
            Test(mine.Locked[0]&&mine.Focus.SequenceEqual(new[]{13,13})&&mine.Melds[0][0].Tiles.All(t=>t==0)&&
                other.Melds[0][0].Tile==-1&&other.Melds[0][0].Tiles.All(t=>t==-1),"concealed kong masks and double reveal");
            Act(g,"hu");
            Test(View(g).Mahjong.Lines[0].Contains("双杠上花")&&g.Delta[0]>0,"double kong win");
            g=Set(false,Hidden,tail:new[]{13});Opening(g);Act(g,"bu0");
            Test(!View(g).Mahjong.Locked[0]&&View(g).Mahjong.Draw==13&&Has(g,"hu"),"single replacement is not lock");
            Act(g,"hu");Test(View(g).Mahjong.Lines[0].Contains("补张自摸"),"replacement self");
            g=Set(false,new[]{0,0,0,0,2,2,2,3,4,5,9,10,11,13},tail:new[]{2,26,13,13});
            Opening(g);Act(g,"kong0");Until(g,0,"kong2");Act(g,"kong2");
            Test(View(g).Mahjong.Melds[0].Length==2&&View(g).Mahjong.Rivers[0].SequenceEqual(new[]{26,13,13}),"chained concealed kong keeps unused tile");
            Act(g,"hu");Test(View(g).Mahjong.Lines[0].Contains("双杠上花"),"chained kong wins");
            g=Set(false,new[]{0,0,0,0,2,2,2,3,4,5,9,10,11,13},draws:new[]{2},tail:new[]{26,25,13,13});
            Opening(g);Act(g,"kong0");Until(g,1,"discard");Act(g,"discard",2);Until(g,0,"kong2");
            Test(!Has(g,"bu2")&&!Has(g,"peng")&&View(g).Mahjong.Locked[0],"only a further kong allowed on a locked triplet");
            Act(g,"kong2");Until(g,0,"hu");
            Test(View(g).Mahjong.Melds[0][1].Kind=="ming"&&View(g).Mahjong.Melds[0][1].From==1,"next player's fourth tile completes second kong");
            Act(g,"hu");Test(View(g).Mahjong.Lines[0].Contains("双杠上花"),"chained exposed kong wins");
            foreach(string variant in new[]{"red","kong","bu"}){
                bool red=variant=="red";
                g=Set(red,new[]{4},new[]{4,4,0,1,2,9,10,11,18,19,20,13,26},NeedFive,NeedFiveToo,
                    new[]{7,7,7,4,1,2},new[]{0,8});
                Opening(g);Act(g,"discard",4);Until(g,1,"peng");Act(g,"peng");Act(g,"discard",26);
                foreach(int seat in new[]{2,3,0}){Until(g,seat,"discard");Act(g,"discard",7);}
                Until(g,1,"discard");Act(g,variant=="bu"?"bu4":"kong4");
                Until(g,2,"hu");Act(g,"hu");Until(g,3,"hu");Act(g,"hu");Decline(g);
                Test(g.Over&&View(g).Mahjong.Melds[1][0].Kind=="peng"&&g.NextDealer==2,"rob added kong cancels upgrade and cost");
                if(red)Ended(g,0,-240,120,120);
                else if(variant=="bu")Ended(g,0,-60,40,20);
                else Ended(g,0,-360,240,120);
            }
        }
        static void Exhaust(CardMahjong g)
        {
            for(int guard=0;!g.Over&&guard<255;guard++){
                var v=View(g);
                if(v.Mahjong.Phase=="sea")return;
                if(v.Actions.Any(a=>a.Id=="pass"))Act(g,"pass");
                else if(v.Actions.Any(a=>a.Id=="discard"))Act(g,"discard",v.Mahjong.Draw);
                else throw new Exception("unexpected forced win in exhaustion fixture");
            }
        }
        static void LastTile()
        {
            for(int variation=0;variation<3;variation++){
                var g=Set(false,Plain.Concat(new[]{26}).ToArray(),tail:new[]{13});
                Opening(g);Exhaust(g);
                Test(!g.Over&&View(g).Mahjong.Left==1&&g.Turn==3,"sea offered after last normal draw");
                if(variation==0){
                    Act(g,"pass");Act(g,"take");Act(g,"hu");
                    Test(View(g).Mahjong.Lines[0].Contains("海底捞月")&&View(g).Mahjong.Birds.SequenceEqual(new[]{13}),"roaming last tile self-draw");
                }else if(variation==1){
                    Act(g,"take");Test(View(g).Actions.Single(x=>x.Id=="discard").Min==13&&
                        !g.Apply(g.Turn,new CardMove("discard",12)),"sea cannot swap");
                    Act(g,"discard",13);Until(g,0,"hu");Act(g,"hu");Decline(g);
                    Ended(g,140,0,0,-140);
                }else{
                    for(int i=0;i<4;i++)Act(g,"pass");
                    Ended(g,0,0,0,0);Test(g.NextDealer==3,"all decline next dealer");
                }
            }
            var red=Set(true,new[]{4},new[]{4,4,4});
            Act(red,"discard",4);Until(red,1,"kong4");Act(red,"kong4");
            Exhaust(red);Ended(red,-30,30,0,0);
            Test(red.NextDealer==0,"exposed kong stays on draw");
            red=Set(true,Hidden);Act(red,"kong0");
            Exhaust(red);Ended(red,60,-20,-20,-20);
        }
        static void Edges()
        {
            var g=Set(false,new[]{0,0,1,1,2,2,3,3,4,4,5,5,6,6});
            Act(g,"show");Opening(g);Act(g,"hu");
            Test(View(g).Mahjong.Details.Length>=6&&View(g).Mahjong.Details.Any(x=>x.Contains("缺一色"))&&
                g.Delta.Sum()==0,"opening collected in addition to final hand");
            g=Set(false,Hidden,NeedFive,draws:new[]{1,2},tail:new[]{4,4});
            Opening(g);Act(g,"kong0");Until(g,1,"hu");Act(g,"hu");Decline(g);
            Ended(g,-260,260,0,0);
            Test(View(g).Mahjong.Lines[1].Contains("双杠上炮"),"double exposed loss");
            g=Set(false,Hidden,draws:new[]{7,7,7,8},tail:new[]{26,25});
            Opening(g);Act(g,"kong0");
            foreach(int i in new[]{1,2,3}){Until(g,i,"discard");Act(g,"discard",7);}
            Until(g,0,"discard");
            Test(g.View(0).Mahjong.Locked[0]&&!g.Apply(0,new CardMove("discard",13)),"locked hand cannot exchange tiles");
            Act(g,"discard",8);
            g=Set(true,new[]{8},new[]{8,8},tail:new[]{0,1,2,3,8});
            while(View(g).Mahjong.Left>4){
                if(Has(g,"pass"))Act(g,"pass");
                else Act(g,"discard",View(g).Mahjong.Draw);
            }
            Test(g.Turn==3&&View(g).Mahjong.Draw==8,"four left");
            Act(g,"discard",8);Test(g.Turn==0&&!Has(g,"peng"),"late-wall pong closed");
            g=Set(true,west:new[]{8,8,8},tail:new[]{0,8});
            while(View(g).Mahjong.Left>1){
                if(Has(g,"pass"))Act(g,"pass");
                else Act(g,"discard",View(g).Mahjong.Draw);
            }
            Test(g.Turn==2&&g.Hands[2].Count(t=>t==8)==4&&!Has(g,"kong8"),"late-wall kong closed");
        }
        static void Bounds()
        {
            Bad(()=>new CardMahjong(10,new long[]{400,400,400},0,3,true));
            Bad(()=>new CardMahjong(10,new long[]{400,401,400,400},0,3,true));
            Bad(()=>new CardMahjong(10,Funds(),0,3,false,new int[108]));
            Bad(()=>new CardMahjong(10,Funds(),0,3,false,CardMahjong.MakeWall(true,2)));
            var rng=new Random(860041);
            for(int j=0;j<1500;j++){
                var values=new long[]{rng.Next(-2000,2001),rng.Next(-2000,2001),rng.Next(-2000,2001),0};
                values[3]=-values.Sum();
                var net=CardMahjong.LimitNet(values,400,j%4);
                long total=Math.Min(values.Where(x=>x>0).Sum(x=>Math.Min(400,x)),values.Where(x=>x<0).Sum(x=>Math.Min(400,-x)));
                Test(net.Sum()==0&&net.Where(x=>x>0).Sum()==total&&net.Select((x,i)=>Math.Abs(x)<=400&&
                    (x==0||Math.Sign(x)==Math.Sign(values[i]))&&Math.Abs(x)<=Math.Abs(values[i])).All(b=>b),"capped balance invariant");
            }
            foreach(bool red in new[]{false,true}){
                int faces=red?28:27,n=4*faces;const int sample=8192;
                var count=new int[n,faces];
                for(int r=0;r<sample;r++){
                    var wall=CardMahjong.MakeWall(red,Int32.MinValue);
                    var seen=new int[faces];
                    for(int j=0;j<n;j++){count[j,wall[j]]++;seen[wall[j]]++;}
                    Test(seen.All(x=>x==4),"complete wall");
                }
                double expected=sample/(double)faces,max=0;
                foreach(int x in count)max=Math.Max(max,Math.Abs(x-expected)/Math.Sqrt(expected*(1-1d/faces)));
                Test(max<7,"review distribution of faces at each wall slot");
                Console.WriteLine("PASS "+sample+" production walls of "+n+" tiles, largest slot |z|="+max.ToString("F3"));
            }
        }
        static bool SameValue(object a,object b)
        {
            if(Object.Equals(a,b))return true;
            var left=a as IDictionary<string,object>;var right=b as IDictionary<string,object>;
            if(left!=null&&right!=null)return left.Count==right.Count&&left.All(p=>right.ContainsKey(p.Key)&&SameValue(p.Value,right[p.Key]));
            var x=a as System.Collections.IList;var y=b as System.Collections.IList;
            if(x==null||y==null||x.Count!=y.Count)return false;
            for(int i=0;i<x.Count;i++)if(!SameValue(x[i],y[i]))return false;
            return true;
        }
        static bool SameFrame(string a,string b)
        {
            // The desktop CLR may enumerate fields in another order after
            // reflection caches are reclaimed. Array order is still binding.
            return a==b||SameValue(Json.DeserializeObject(a),Json.DeserializeObject(b));
        }
        static void Trace()
        {
            Test(SameFrame("{\"Tile\":2,\"Tiles\":[1,2,3]}","{\"Tiles\":[1,2,3],\"Tile\":2}")&&
                !SameFrame("{\"Tiles\":[1,2,3]}","{\"Tiles\":[3,2,1]}"),"field order ignored but tile order preserved");
            foreach(bool red in new[]{false,true})for(int seed=0;seed<12;seed++){
                int u=seed%2==0?2:100000;
                var game=(CardMahjong)CardRules.Create(red?5:4,u==2?0:u,Funds(u),seed%4,24862+seed);
                var replay=new CardMahjong(u,Funds(u),seed%4,998,red,game.InitialWall);
                var old=new List<CardView>();var json=new List<string>();
                int turns=0;
                for(;;){
                    int viewer=(seed+turns)%4;
                    var snapshot=game.View(viewer);var m=snapshot.Mahjong;
                    string text=Json.Serialize(snapshot);
                    old.Add(snapshot);json.Add(text);
                    biggest=Math.Max(biggest,Encoding.UTF8.GetByteCount(text));
                    Test(SameFrame(text,Json.Serialize(replay.View(viewer))),"wall plus moves reproduces private projection");
                    Test(snapshot.Seats.Select((s,i)=>s.Cards.Length==(!game.Over&&i!=viewer?0:s.Count)).All(x=>x)&&
                        (m.Draw<0||snapshot.Seats[viewer].Cards.Last()==m.Draw)&&m.Waits.Length==m.Outs.Length&&
                        m.Outs.All(n=>n>=0&&n<=4),"private view, draw and waits");
                    var physical=game.Hands.SelectMany(h=>h).Concat(m.Rivers.SelectMany(h=>h)).ToList();
                    for(int i=0;i<4;i++){
                        var personal=game.View(i);
                        physical.AddRange(personal.Mahjong.Melds[i].SelectMany(z=>z.Tiles));
                        Test((personal.Actions.Count>0)==(game.Turn==i)&&personal.Actions.Count<=14&&
                            personal.Actions.All(o=>o.Id.Length<=12&&o.Title.Length<=20)&&
                            personal.Actions.Select(o=>o.Id).Distinct().Count()==personal.Actions.Count,"bounded actions");
                        if(!game.Over&&i!=viewer)Test(m.Melds[i].Where(s=>s.Concealed).All(s=>s.Tile==-1&&s.Tiles.All(t=>t==-1)),
                            "other concealed kong never shared");
                    }
                    int missing=(red?112:108)-m.Left-physical.Count;
                    Test((missing==0||game.Over&&missing==m.Birds.Length)&&physical.GroupBy(t=>t).All(x=>x.Key>=0&&x.Key<=(red?27:26)&&x.Count()<=4),
                        "real tiles conserved");
                    if(game.Over)break;
                    Test(++turns<=360&&game.Turn>=0&&game.Turn<4,"turn cap");
                    int who=game.Turn;var action=game.Bot(who);
                    Test(action!=null&&game.Bot((who+1)%4)==null&&!game.Apply((who+1)%4,action)&&
                        !game.Apply(who,new CardMove("discard",long.MaxValue))&&!game.Apply(who,new CardMove("discard",-1))&&
                        !game.Apply(who,new CardMove("hu",1))&&!game.Apply(who,new CardMove(action.Id,action.Amount,new[]{0}))&&
                        !game.Apply(who,null)&&!game.Apply(who,new CardMove("unknown")),"invalid requests rejected");
                    Test(game.Apply(who,action)&&replay.Apply(who,action),"identical move accepted");
                    steps++;
                }
                Test(game.Delta.Sum()==0&&game.Delta.All(z=>Math.Abs(z)<=40L*u)&&game.NextDealer==replay.NextDealer&&
                    game.NextDealer>=0&&game.NextDealer<4&&game.Delta.SequenceEqual(replay.Delta),"replay and stakes");
                for(int i=0;i<old.Count;i++)Test(SameFrame(Json.Serialize(old[i]),json[i]),"historical projections immutable");
                var final=game.View(0);
                string pristine=Json.Serialize(game.View(0));
                final.Mahjong.Locked[0]=!final.Mahjong.Locked[0];final.Mahjong.Lines[0]="mutated";
                foreach(var a in final.Mahjong.Rivers.Concat(final.Mahjong.Reveal).Concat(final.Mahjong.Groups.SelectMany(x=>x))
                    .Concat(final.Mahjong.Melds.SelectMany(x=>x).Select(x=>x.Tiles)))if(a.Length>0)a[0]=-77;
                Test(SameFrame(Json.Serialize(game.View(0)),pristine),"external mutation never reaches the engine");
            }
            Test(biggest<12000,"leave room for the replay and envelope");
        }
        internal static void Run()
        {
            checks=steps=biggest=0;
            Score();Calls();Kongs();LastTile();Edges();Bounds();Trace();
            Console.WriteLine("PASS Mahjong "+checks+" checks "+steps+" moves, peak view "+biggest+" bytes");
        }
    }
}
#endif
