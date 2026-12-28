#if TEST
using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    partial class Checks
    {
        static void LandCheck(bool ok,string what)
        {
            if(!ok)throw new Exception("斗地主 "+what);
        }
        // T=10, x=小王, y=大王. Repeated ranks get different suits.
        static int[] LandCards(string ranks)
        {
            var counts=new int[15];var cards=new List<int>();
            foreach(char ch in ranks){
                int r="23456789TJQKAxy".IndexOf(ch);
                if(r<0||counts[r]>=(r>=13?1:4))throw new Exception("Invalid fixture "+ranks);
                cards.Add(r>=13?r+39:4*r+counts[r]);counts[r]++;
            }
            return cards.ToArray();
        }
        static CardLandlord LandTable(int seed=123,int start=0,int unit=2)
        {
            return new CardLandlord(unit,Enumerable.Repeat(24L*unit,3).ToArray(),start,seed);
        }
        static void LandMove(CardLandlord g,string id,string cards="")
        {
            LandCheck(g.Apply(g.Turn,new CardMove(id,0,LandCards(cards))),id+"/"+cards);
        }
        static CardLandlord LandScript(int score,string landlord,string next,string last)
        {
            var g=LandTable();
            LandMove(g,"bid"+score);
            while(g.Landlord<0)LandMove(g,"bid0");
            var hands=new[]{landlord,next,last}.Select(LandCards).ToArray();
            var all=hands.SelectMany(x=>x).ToArray();
            LandCheck(all.Distinct().Count()==all.Length,"fixture duplicates");
            for(int i=0;i<3;i++){g.Hands[i].Clear();g.Hands[i].AddRange(hands[i]);}
            return g;
        }
        static void LandCombinations()
        {
            var kinds=new Dictionary<string,string>{
                {"3","单张"},{"x","单张"},{"y","单张"},{"22","对子"},{"222","三张"},
                {"4442","三带一"},{"333x","三带一"},{"222AA","三带一对"},
                {"34567","顺子"},{"TJQKA","顺子"},{"3456789TJQKA","顺子"},
                {"334455","连对"},{"TTJJQQKKAA","连对"},{"333444","飞机"},{"QQQKKKAAA","飞机"},
                {"333444xy","飞机带单"},{"33344455","飞机带单"},{"333444555678","飞机带单"},
                {"3334445566","飞机带对"},{"JJJQQQKKKAAA33445566","飞机带对"},
                {"33344455566677789TJQ","飞机带单"},{"666677","四带二"},{"4444xy","四带二"},
                {"77778822","四带两对"},{"2222","炸弹"},{"xy","王炸"}
            };
            foreach(var pair in kinds){
                var a=LandCards(pair.Key);Array.Reverse(a);
                LandCheck(CardLandlord.Combination(a)==pair.Value,"分类 "+pair.Key);
                LandCheck(!CardLandlord.CanBeat(a,a),"同点不压 "+pair.Key);
                LandCheck(CardLandlord.CanBeat(a,new int[0]),"自由领出 "+pair.Key);
            }
            foreach(string bad in new[]{"","34","334","3355","3456","JQKA2","QKA2x","334466","KKAA22",
                "AAA222","33344455K","33334445","3334445555","33334444","33335567","33344455xy","33355567","555666777888999TTTJJJ"})
                LandCheck(CardLandlord.Combination(LandCards(bad))=="","拒绝非法组合 "+bad);
            foreach(int[] bad in new[]{null,new[]{-1},new[]{54},new[]{53,53},new[]{7,7,7,7}})
                LandCheck(CardLandlord.Combination(bad)=="","异常牌 ID");
            foreach(string p in new[]{"y x","x 2","2 A","A K","44 33","444 333","4443 333y","44433 33322",
                "45678 34567","445566 334455","444555 333444","44455533 333444xy","4445553366 333444AA22",
                "444435 3333xy","44443355 3333AA22","3333 222","2222 AAAA","xy 2222"}){
                var parts=p.Split(' ');var a=LandCards(parts[0]);var b=LandCards(parts[1]);
                LandCheck(CardLandlord.CanBeat(a,b)&&!CardLandlord.CanBeat(b,a),"比较 "+p);
            }
            foreach(string p in new[]{"3333 AAA222","456789 34567","55667788 334455","666555444 333444","88899944 3334445566",
                "77775566 4444","444455 3333","2222 xy","AAA33 KKKy","222A AAATT","333y 33"})
            {
                var parts=p.Split(' ');
                LandCheck(!CardLandlord.CanBeat(LandCards(parts[0]),LandCards(parts[1])),"拒绝越型 "+p);
            }
        }
        static void LandAuction()
        {
            bool denied=false;
            try{new CardLandlord(2,new long[]{48,48},0,0);}catch(ArgumentException){denied=true;}
            LandCheck(denied,"三人桌");
            denied=false;
            try{new CardLandlord(2,new long[]{48,47,48},0,0);}catch(ArgumentException){denied=true;}
            LandCheck(denied,"预留上限");
            var g=LandTable(99,2);
            var v=g.View(2);
            LandCheck(v.Actions.Select(a=>a.Id).SequenceEqual(new[]{"bid0","bid1","bid2","bid3"})&&v.Board.Length==0&&
                v.Seats[0].Cards.Length==0&&v.Seats[1].Cards.Length==0&&v.Seats[2].Cards.Length==17,"底牌暗置");
            LandCheck(g.Turn==2&&g.Bot(1)==null&&!g.Apply(0,new CardMove("bid3"))&&!g.Apply(2,new CardMove("pass"))&&
                !g.Apply(2,new CardMove("bid2",0,new[]{1}))&&!g.Apply(2,null),"错误回合及带牌叫分");
            LandMove(g,"bid1");
            LandCheck(!g.Apply(0,new CardMove("bid1"))&&!g.Apply(0,new CardMove("bid9"))&&
                g.View(0).Actions.Select(a=>a.Id).SequenceEqual(new[]{"bid0","bid2","bid3"}),"叫分只能递增");
            LandMove(g,"bid2");LandMove(g,"bid0");
            LandCheck(g.Turn==0&&g.Landlord==0&&g.Hands[0].Count==20&&g.Board.Length==3&&g.Board.All(g.Hands[0].Contains)&&
                g.Hands.SelectMany(x=>x).Distinct().Count()==54&&g.Multiplier==2,"最高分拿底牌");
            LandCheck(g.Bets.SequenceEqual(new long[]{8,4,4})&&g.View(0).Seats[0].Role=="地主"&&
                g.View(1).Seats[2].Role=="农民","身份和额度");
            var again=LandTable(711,1);
            for(int i=0;i<9;i++){
                var former=again.Hands[0].ToArray();
                LandMove(again,"bid0");
                if(i==2||i==5)LandCheck(!former.SequenceEqual(again.Hands[0])&&again.Board.Length==0&&again.Landlord<0&&
                    again.Hands.All(x=>x.Count==17)&&again.Hands.SelectMany(x=>x).Distinct().Count()==51,"重发新牌");
            }
            LandCheck(again.Landlord==0&&again.Turn==0&&again.Multiplier==1,"三轮全不叫兜底");
            var max=LandTable(17,1,CardRules.TopUnit);LandMove(max,"bid3");
            LandCheck(max.Landlord==1&&max.Bets[1]==600000&&max.Turn==1,"十万底注三分直接定地主");
        }
        static void LandRounds()
        {
            var g=LandScript(1,"334","552","67");
            int history=g.View(0).History.Length;
            foreach(var bad in new[]{new CardMove(),new CardMove("play"),new CardMove("pass"),new CardMove("play",100,new[]{4}),
                new CardMove("play",0,new[]{4,4}),new CardMove("play",0,new[]{4,6}),new CardMove("play",0,new[]{54}),
                new CardMove("play",0,LandCards("34")),new CardMove("bid3"),new CardMove("play",0,LandCards("y"))})
                LandCheck(!g.Apply(0,bad)&&g.Turn==0&&g.Hands[0].Count==3&&g.View(0).History.Length==history,
                    "非法输入不能改动牌局");
            var selected=LandCards("33");
            LandCheck(g.Apply(0,new CardMove("play",0,selected)),"对子领出");
            selected[0]=53;var snapshot=g.View(1);snapshot.Trick[0]=52;snapshot.Board[0]=-1;snapshot.Seats[1].Cards[0]=53;
            LandCheck(!g.Trick.Contains(53)&&!g.Trick.Contains(52)&&g.Board[0]>=0&&!g.Hands[1].Contains(53),"输入和视图均复制牌");
            LandCheck(!g.Apply(1,new CardMove("play",0,LandCards("2")))&&!g.Apply(1,new CardMove("pass",0,new[]{1}))&&
                CardLandlord.Combination(g.View(1).Hint)=="对子","压牌须同型");
            LandMove(g,"play","55");LandMove(g,"pass");LandMove(g,"pass");
            LandCheck(g.Turn==1&&g.LastSeat<0&&g.Trick.Length==0&&!g.Apply(1,new CardMove("pass")),"两次过牌重新领出");
            LandMove(g,"play","2");
            LandCheck(g.Over&&g.Turn<0&&g.Delta.SequenceEqual(new long[]{-8,4,4})&&g.Note.Contains("反春天")&&
                !g.Apply(-1,new CardMove("pass"))&&g.Bot(-1)==null,"反春天与终局锁定");
            var spring=LandScript(3,"34567","89","KK");
            LandMove(spring,"play","34567");
            LandCheck(spring.Multiplier==6&&spring.Delta.SequenceEqual(new long[]{24,-12,-12})&&spring.Note.Contains("春天"),
                "地主春天");
            var plain=LandScript(3,"37","4K","6Q");
            LandMove(plain,"play","3");LandMove(plain,"play","4");LandMove(plain,"pass");LandMove(plain,"play","7");
            LandCheck(plain.Multiplier==3&&plain.Delta[0]==12&&!plain.Note.Contains("春天"),"普通胜负");
            var four=LandScript(1,"33334455","8","9");
            LandMove(four,"play","33334455");
            LandCheck(four.Multiplier==2,"四带两对只算春天");
            var cap=LandScript(3,"33334444xy","77","K");
            LandMove(cap,"play","3333");LandCheck(cap.Multiplier==6,"炸弹加倍");
            LandMove(cap,"pass");LandMove(cap,"pass");LandMove(cap,"play","4444");
            LandCheck(cap.Multiplier==12,"炸弹叠加");
            LandMove(cap,"pass");LandMove(cap,"pass");LandMove(cap,"play","xy");
            LandCheck(cap.Multiplier==12&&cap.Delta.SequenceEqual(new long[]{48,-24,-24})&&cap.View(1).Detail.Contains("封顶"),
                "地主赢 24 倍封顶");
            var anti=LandScript(3,"3333A","44446666","xy");
            LandMove(anti,"play","3333");LandMove(anti,"play","4444");LandMove(anti,"play","xy");
            LandCheck(anti.Delta.SequenceEqual(new long[]{-48,24,24})&&anti.Note.Contains("反春天"),"地主输 24 倍封顶");
            var rocket=LandScript(1,"xy7","2222","8");
            LandMove(rocket,"play","xy");
            LandCheck(rocket.Multiplier==2&&rocket.View(1).Hint.Length==0&&rocket.Bot(1).Id=="pass"&&
                !rocket.Apply(1,new CardMove("play",0,LandCards("2222"))),"王炸最大且加倍");
        }
        static void LandStrategy()
        {
            var team=LandScript(2,"38T","5Q","7A");
            LandMove(team,"play","3");LandMove(team,"play","5");
            var v=team.View(2);
            LandCheck(team.Bot(2).Id=="pass"&&v.Hint.Length==1&&v.Seats[1].Cards.Length==0,"让队友牌，提示仍可选");
            var win=LandScript(1,"38T","5Q","A");
            LandMove(win,"play","3");LandMove(win,"play","5");
            LandCheck(win.Bot(2).Id=="play","队友领出时可直接获胜");
            var block=LandScript(1,"36","5Q","7A");
            LandMove(block,"play","3");LandMove(block,"play","5");
            LandCheck(block.Bot(2).Cards.SequenceEqual(LandCards("A")),"地主报单时封单");
            var feed=LandScript(1,"37TQK","45J","8");
            LandMove(feed,"play","3");LandMove(feed,"play","4");LandMove(feed,"pass");LandMove(feed,"pass");
            LandCheck(feed.Bot(1).Cards.SequenceEqual(LandCards("5")),"送队友小单");
            var guard=LandScript(2,"39TK","5678","A2");
            LandMove(guard,"play","3");LandMove(guard,"play","5");
            LandCheck(guard.Bot(2).Cards.SequenceEqual(LandCards("2")),"地主上家帮助尚有多张牌的队友封单");
            var protect=LandScript(1,"3456789","TJQ","2");
            var initial=protect.Bot(0);
            LandCheck(initial.Id=="play"&&initial.Cards.Length==7,"整手顺子直接出完");
            var privacy=LandTable();LandMove(privacy,"bid3");
            var choice=privacy.Bot(0);var before=privacy.View(0);
            privacy.Hands[1].Reverse();privacy.Hands[2].Reverse();
            for(int i=0;i<12;i++){
                int t=privacy.Hands[1][i];privacy.Hands[1][i]=privacy.Hands[2][i];privacy.Hands[2][i]=t;
            }
            LandCheck(privacy.Bot(0).Cards.SequenceEqual(choice.Cards)&&privacy.View(0).Hint.SequenceEqual(before.Hint),
                "对手暗牌换位不改变机器人和提示");
        }
        static void LandAttachments()
        {
            // Taking all three cards of the adjacent triple would accidentally
            // make a bare four-link plane. A mixed set of wings can still win.
            var mixed=LandScript(1,"333444555JQKA","666777888999222","x");
            LandMove(mixed,"play","333444555JQK");
            var hint=mixed.View(1).Hint;
            LandCheck(CardLandlord.Combination(hint)=="飞机带单"&&mixed.Apply(1,new CardMove("play",0,hint)),"长飞机混合翅膀");
            var twins=LandScript(1,"3334445566Q","77788899TTA","K");
            LandMove(twins,"play","3334445566");
            LandCheck(CardLandlord.Combination(twins.View(1).Hint)=="飞机带对"&&twins.Apply(1,twins.Bot(1)),"连三带两对");
            var quad=LandScript(2,"33334455K","77778899J","Q");
            LandMove(quad,"play","33334455");
            LandCheck(CardLandlord.Combination(quad.View(1).Hint)=="四带两对"&&quad.Apply(1,quad.Bot(1))&&quad.Multiplier==2,
                "四带两对正常压制");
            var longest=LandScript(1,"33344455566677789TJQ","A","2");
            LandCheck(longest.View(0).Hint.Length==20&&longest.Apply(0,longest.Bot(0))&&longest.Over,"二十张长飞机");
        }
        static void LandOracle()
        {
            // On small hands compare hints with an independent exhaustive
            // search through the legal subsets, including rare follow types.
            var rng=new Random(157);
            string[] prior={"3","A","2","x","xy","33","777","4448","33355","34567","334455","333444",
                "33344467","3333","333345","33334455"};
            for(int t=0;t<160;t++){
                var g=LandTable(t);
                LandMove(g,"bid3");
                var lead=LandCards(prior[t%prior.Length]);
                var remaining=Enumerable.Range(0,54).Except(lead).OrderBy(x=>rng.Next()).ToArray();
                g.Hands[0].Clear();g.Hands[0].AddRange(lead);g.Hands[0].Add(remaining[0]);
                g.Hands[1].Clear();g.Hands[1].AddRange(remaining.Skip(1).Take(9));
                g.Hands[2].Clear();g.Hands[2].AddRange(remaining.Skip(10).Take(4));
                LandCheck(g.Apply(0,new CardMove("play",0,lead)),"oracle lead");
                bool found=false;
                for(int mask=1;mask<512&&!found;mask++){
                    var subset=new List<int>();
                    for(int bit=0;bit<9;bit++)if((mask&(1<<bit))!=0)subset.Add(g.Hands[1][bit]);
                    found=CardLandlord.CanBeat(subset.ToArray(),lead);
                }
                var hint=g.View(1).Hint;
                LandCheck(found==(hint.Length!=0)&&(!found||g.Apply(1,new CardMove("play",0,hint))),"提示覆盖 "+t);
            }
        }
        static int LandOrder(int c){return c<4?52+c:c<52?c:c+4;}
        static void LandAuto()
        {
            for(int seed=0;seed<160;seed++){
                int unit=seed%2==0?1:CardRules.TopUnit;
                var g=LandTable(seed,seed%3,unit);
                int n=0;var spent=new HashSet<int>();
                while(!g.Over&&++n<180){
                    var turn=g.Turn;
                    var v=g.View(turn);
                    LandCheck(v.Seats[turn].Cards.SequenceEqual(g.Hands[turn].OrderByDescending(LandOrder))&&
                        v.Seats[(turn+1)%3].Cards.Length==0&&v.Seats[(turn+2)%3].Cards.Length==0&&
                        v.Seats.All(p=>p.Stack>=0&&p.Delta==0)&&v.Board.Length==(g.Landlord<0?0:3),"视图与排序");
                    var observer=g.View((turn+1)%3);
                    LandCheck(observer.Hint.Length==0&&observer.Actions.Count==0&&observer.Seats[turn].Cards.Length==0,
                        "旁观者不可操作或获取提示");
                    if(v.Hint.Length>0)LandCheck(v.Hint.All(g.Hands[turn].Contains)&&CardLandlord.CanBeat(v.Hint,v.Trick),"提示合法");
                    var move=g.Bot(turn);
                    LandCheck(move!=null&&v.Actions.Any(a=>a.Id==move.Id)&&g.Apply(turn,move),"AI 走法 "+seed);
                    if(move.Id=="play")foreach(int card in move.Cards)LandCheck(spent.Add(card),"同牌不能重复打出");
                    if(g.Landlord>=0)LandCheck(g.Hands.SelectMany(h=>h).Concat(spent).Distinct().Count()==54&&
                        g.Hands.Sum(h=>h.Count)+spent.Count==54,"牌不增不减");
                }
                LandCheck(g.Over&&g.Turn==-1&&g.Multiplier>=1&&g.Multiplier<=12&&g.Delta.Sum()==0&&
                    g.Hands.Count(h=>h.Count==0)==1,"正常零和结算 "+seed);
                var end=g.View(0);
                for(int i=0;i<3;i++)LandCheck(end.Seats[i].Cards.SequenceEqual(g.Hands[i])&&end.Seats[i].Delta==g.Delta[i]&&
                    Math.Abs(g.Delta[i])==(i==g.Landlord?2L:1L)*g.Multiplier*unit,"终局余牌与封顶");
            }
        }
        internal static void CardLandlordTests()
        {
            LandCombinations();LandAuction();LandRounds();LandStrategy();LandAttachments();LandOracle();LandAuto();
            Console.WriteLine("PASS landlord patterns, auction, legal moves, teams, privacy, caps, 160 exhaustive hints and 160 full games");
        }
    }
}
#endif
