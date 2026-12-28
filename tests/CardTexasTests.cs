using System;
using System.Linq;

namespace LaoWuCat
{
    partial class Checks
    {
        static int[] TexasCards(string text)
        {
            return text.Split(' ').Select(s => "23456789TJQKA".IndexOf(s[0]) * 4 + "cdhs".IndexOf(s[1])).ToArray();
        }

        static CardOption TexasOption(CardTexas game, string id)
        {
            return game.View(game.Turn).Actions.SingleOrDefault(a => a.Id == id);
        }

        static void TexasPlay(CardTexas game, string action, long amount = 0)
        {
            Check(!game.Over && game.Apply(game.Turn, new CardMove(action, amount)), "legal Texas " + action + " " + amount);
        }

        static void TexasBad(Action invalid)
        {
            try { invalid(); }
            catch (ArgumentException) { return; }
            throw new Exception("Texas invalid input accepted");
        }

        static void TexasRankTests()
        {
            string[] hands = {
                "Ac Kd Jd 8c 4s", "4h 4d Qs 6h 3h", "4h 4d Qs Qc 3h", "4h 4d 4s Qc 3h",
                "5h 6s 7d 8d 9c", "Ah Jh 7h 5h 4h", "4h 4d 4s Qc Qh", "4h 4d 4s 4c Qh",
                "Ac 2c 3c 4c 5c"
            };
            for (int i = 0; i < hands.Length; i++)
                Check((CardTexas.Evaluate(TexasCards(hands[i])) >> 20) == i, "Texas category " + i);
            Func<string,int> value = text => CardTexas.Evaluate(TexasCards(text));
            Check(value("Ah 2s 3h 4d 5h 7d Kd") < value("2c 3s 4d 5d 6h"), "wheel is five high");
            Check(value("2h 3h 4h 5h 6h Ac Kc") > value("Ac 2c 3c 4c 5c"), "six high straight flush beats wheel");
            Check(value("Ac Kc Qc Jc Tc 9c 8c") == value("Ah Kh Qh Jh Th") &&
                CardTexas.HandName(value("Ah Kh Qh Jh Th")) == "皇家同花顺", "royal flush, no suit tie breaker");
            Check(value("Ac Ad As Kc Kd Kh 6d") == value("As Ad Ah Kc Ks"), "highest of two sets is the triple");
            Check(value("Ac Ad Kc Kd Jh Jc 4h") == value("Ac Ad Kc Kd Jh"), "third pair supplies kicker");
            Check(value("Ac Ad Kc Kd Jh Jc Qh") > value("As Ah Ks Kh Jd"), "unpaired kicker above third pair");
            Check(value("Ac Jc 9c 8c 7c 5c 2c") > value("Ah Jh 9h 8h 6h"), "fifth flush rank plays");
            Check(value("Ac Ad As Ah 2d 4c 8s") > value("Ac Ad As Ah 7d 6c 3s"), "quads kicker");
            Check(value("5h 5s Ac 9d 8s 3d 2d") > value("5d 5c As 9h 7s 3h 2c"), "pair third kicker");
            Check(value("Th 9h 8h 7h 2h 6c 5s") >> 20 == 5, "straight and unrelated flush never form straight flush");
            TexasBad(() => CardTexas.Evaluate(0, 1, 2, 3));
            TexasBad(() => CardTexas.Evaluate(0, 1, 2, 3, 3));
            TexasBad(() => CardTexas.Evaluate(0, 1, 2, 3, 52));
            TexasBad(() => new CardTexas(3, new long[]{20,20}, 0, 1));
            TexasBad(() => new CardTexas(2, new long[]{7,40}, 0, 1));
            TexasBad(() => new CardTexas(2, new long[]{8,81}, 0, 1));
        }

        static void TexasBlinds()
        {
            for (int n = 2; n <= 4; n++)
            for (int dealer = 0; dealer < n; dealer++)
            {
                int small = n == 2 ? dealer : (dealer + 1) % n;
                int big = (small + 1) % n;
                var game = new CardTexas(10, Enumerable.Repeat(400L,n).ToArray(), dealer, n + dealer);
                var initial = game.View(game.Turn);
                Check(game.Turn == (big + 1) % n && game.Bets[small] == 5 && game.Bets[big] == 10 &&
                    initial.Pot == 15 && initial.Seats[dealer].Role.Contains("庄"), "dealer, blinds, first actor");
                Check(initial.Actions.Any(a => a.Id == "raise" && a.Min == 20 && a.Max == 400 && a.Step == 1) &&
                    !initial.Actions.Any(a => a.Id == "check"), "raise-to range before flop");
                var before = game.Bets.ToArray();
                Check(!game.Apply(game.Turn, null) && !game.Apply(-1,new CardMove("raise",20)) &&
                    !game.Apply((game.Turn+1)%n,new CardMove("fold")) &&
                    !game.Apply(game.Turn,new CardMove("check")) &&
                    !game.Apply(game.Turn,new CardMove("raise",19)) &&
                    !game.Apply(game.Turn,new CardMove("raise",long.MaxValue)) &&
                    !game.Apply(game.Turn,new CardMove("raise",long.MinValue)) &&
                    !game.Apply(game.Turn,new CardMove("call",0,new[]{1})) &&
                    !game.Apply(game.Turn,new CardMove("call",10)) &&
                    !game.Apply(game.Turn,new CardMove("fake")) && game.Bets.SequenceEqual(before) &&
                    game.Note == initial.Note && game.Turn == initial.Turn, "invalid actions make no change");
                for (int j = 1; j < n; j++) TexasPlay(game, "call");
                Check(game.Turn == big && TexasOption(game, "check") != null && TexasOption(game, "raise").Min == 20,
                    "posted big blind keeps the option");
                TexasPlay(game, "check");
                foreach (int length in new[]{3,4,5})
                {
                    Check(game.Board.Length == length && game.Turn == (dealer + 1) % n &&
                        game.View(game.Turn).Seats.All(s => s.Bet == 0 && s.Stack == 390) &&
                        TexasOption(game,"raise").Min == 10 && TexasOption(game,"raise").Max == 390,
                        "new street starts left of button with new limits");
                    for (int j = 0; j < n; j++) TexasPlay(game,"check");
                }
                Check(game.Over && game.Turn == -1 && game.Delta.Sum() == 0 &&
                    game.Hands.SelectMany(x => x).Concat(game.Board).Distinct().Count() == 2*n + 5 &&
                    game.View(0).Seats.All(s => s.Cards.Length == 2) && !game.Apply(0,new CardMove("fold")),
                    "showdown, card uniqueness and finality");
            }

            var blindWin = new CardTexas(4, new long[]{160,160}, 0, 837);
            TexasPlay(blindWin,"fold");
            Check(blindWin.Over && blindWin.Board.Length == 0 && blindWin.Delta.SequenceEqual(new long[]{-2,2}) &&
                blindWin.View(0).Pot == 4 && blindWin.View(0).Seats[1].Cards.Length == 0 &&
                blindWin.View(1).Seats[0].Cards.Length == 0, "uncalled blind returned, no reveal after walk");
        }

        static void TexasAllInTests()
        {
            TexasBad(() => new CardTexas(100002, new long[]{500000,500000},0,3));
            TexasBad(() => CardRules.Create(2,100000,new long[]{4000000,long.MaxValue},0,3));
            var full = new CardTexas(CardRules.TopUnit,Enumerable.Repeat(4000000L,4).ToArray(),0,47);
            Check(!full.Apply(full.Turn,new CardMove("raise",4000001)) &&
                !full.Apply(full.Turn,new CardMove("raise",long.MaxValue)), "over-limit raises rejected");
            TexasPlay(full,"raise",4000000);
            for(int i=0;i<3;i++) TexasPlay(full,"call");
            Check(full.Over && full.View(0).Pot==16000000 && full.Delta.Sum()==0 &&
                full.Delta.Count(x=>x==-4000000)==3 && full.Delta.Max()==12000000 &&
                full.View(0).Seats.Max(x=>x.Stack)==16000000, "four full entries, one winner");
            var shortRaise = new CardTexas(10, new long[]{200,105,200,200},0,47);
            TexasPlay(shortRaise,"raise",60);
            TexasPlay(shortRaise,"call");
            Check(TexasOption(shortRaise,"raise") == null && TexasOption(shortRaise,"allin") != null,
                "short player can only raise via all-in");
            TexasPlay(shortRaise,"allin");
            Check(TexasOption(shortRaise,"raise").Min == 155, "short all-in preserves size of last full raise");
            TexasPlay(shortRaise,"call");
            Check(shortRaise.Turn == 3 && TexasOption(shortRaise,"raise") == null && TexasOption(shortRaise,"allin") == null &&
                !shortRaise.Apply(3,new CardMove("raise",155)) && !shortRaise.Apply(3,new CardMove("allin")),
                "short increase does not reopen a previous bettor");
            TexasPlay(shortRaise,"call");
            TexasPlay(shortRaise,"call");
            Check(shortRaise.Board.Length == 3 && shortRaise.Turn == 2 && TexasOption(shortRaise,"raise").Min == 10,
                "skip all-in players after flop");

            var cumulative = new CardTexas(10, new long[]{80,110,200,200},0,59);
            TexasPlay(cumulative,"raise",60);
            TexasPlay(cumulative,"allin");
            TexasPlay(cumulative,"allin");
            TexasPlay(cumulative,"call");
            Check(cumulative.Turn == 3 && TexasOption(cumulative,"raise").Min == 160,
                "20 plus 30 short increases reopen a 50 raise");
            TexasPlay(cumulative,"raise",160);
            TexasPlay(cumulative,"allin");
            TexasPlay(cumulative,"call");
            Check(cumulative.Over && cumulative.Board.Length == 5 && cumulative.Delta.Sum() == 0 &&
                cumulative.View(0).Pot == 590 && cumulative.View(0).Detail.Contains("2 个边池"),
                "automatic run-out with three separate pots");

            foreach (string reply in new[]{"call","allin","fold"})
            {
                var overbet = new CardTexas(10,new long[]{400,43},0,52);
                TexasPlay(overbet,"allin");
                Check(TexasOption(overbet,"raise") == null, "no empty side-pot betting");
                TexasPlay(overbet,reply);
                long matched = reply == "fold" ? 10 : 43;
                Check(overbet.Over && overbet.Bets.All(x => x == matched) &&
                    overbet.View(0).Pot == 2*matched && overbet.Delta.All(x => Math.Abs(x) <= matched) &&
                    overbet.Board.Length == (reply == "fold" ? 0 : 5), "uncalled excess refunded on " + reply);
            }
        }

        static void TexasSplitTests()
        {
            var payouts = CardTexas.Divide(new long[]{10,16,25,25}, new bool[4], new[]{4,3,2,1}, 0);
            Check(payouts.Count == 3 && payouts[0].SequenceEqual(new long[]{40,0,0,0}) &&
                payouts[1].SequenceEqual(new long[]{0,18,0,0}) && payouts[2].SequenceEqual(new long[]{0,0,18,0}),
                "a short-stack winner cannot claim side pots");
            var tied = CardTexas.Divide(new long[]{11,16,25,25},new bool[4],new[]{4,3,3,3},0);
            Check(tied[0][0] == 44 && tied[1].SequenceEqual(new long[]{0,5,5,5}) &&
                tied[2].SequenceEqual(new long[]{0,0,9,9}), "ties resolved independently in each side pot");
            var dead = CardTexas.Divide(new long[]{13,15,21,21},new[]{false,true,false,false},new[]{5,99,4,4},2);
            Check(dead.Count == 2 && dead[0].SequenceEqual(new long[]{52,0,0,0}) &&
                dead[1].SequenceEqual(new long[]{0,0,9,9}), "folded player's chips stay in pot without eligibility");

            var odd = new CardTexas(10,new long[]{80,80,80},0,502);
            TexasPlay(odd,"call");
            TexasPlay(odd,"fold");
            TexasPlay(odd,"check");
            for (int i=0;i<4;i++) TexasPlay(odd,"check");
            odd.Board = TexasCards("Ts Js Qs Ks As");
            for (int i=0;i<3;i++) odd.Hands[i] = new System.Collections.Generic.List<int>(new[]{2*i,2*i+1});
            TexasPlay(odd,"check");
            TexasPlay(odd,"check");
            Check(odd.Over && odd.Delta.SequenceEqual(new long[]{2,-5,3}) && odd.View(1).Pot == 25,
                "odd chip passes folded seat to first tied seat after dealer");
            Check(odd.View(0).Seats[1].Cards.Length == 0 && odd.View(2).Seats[1].Cards.Length == 0 &&
                odd.View(1).Seats[0].Cards.Length == 2 && odd.View(1).Seats[2].Cards.Length == 2 &&
                odd.View(2).Seats[0].Label.Contains("皇家同花顺"), "showdown never exposes a folded hand");
        }

        static void TexasBotTests()
        {
            for (int s = 0; s < 25; s++)
            {
                var a = new CardTexas(2, new long[]{80,80,80},0,s);
                var b = new CardTexas(2, new long[]{80,80,80},0,s);
                var swap = b.Hands[1]; b.Hands[1] = b.Hands[2]; b.Hands[2] = swap;
                var moveA = a.Bot(0); var moveB = b.Bot(0);
                Check(moveA.Id == moveB.Id && moveA.Amount == moveB.Amount,
                    "unknown opponent hands cannot affect bot " + s);
            }
            var royal = TexasCards("As Ks Qs Js Ts");
            Check(CardTexas.Equity(TexasCards("2d 3d"), royal, 3, new Random(129), 150) == .25 &&
                CardTexas.Equity(TexasCards("As Ks"), TexasCards("Qs Js Ts 2d 3h"), 3, new Random(98), 100) == 1,
                "shared royal ties and private nuts");
            var locked = new CardTexas(2, new long[]{80,80}, 0, 991);
            TexasPlay(locked,"call");
            for (int i=0;i<5;i++) TexasPlay(locked,"check");
            locked.Board = royal;
            locked.Hands[0] = TexasCards("2d 3c").ToList();
            locked.Hands[1] = TexasCards("4h 5d").ToList();
            TexasPlay(locked,"allin");
            Check(locked.Bot(0).Id == "call", "never fold an unbeatable shared board");
            int decisions = 0;
            for (int s = 0; s < 100; s++)
            {
                int n = 2 + s%3;
                var chips = Enumerable.Range(0,n).Select(i => (long)(8 + (41*s + 29*i)%73)).ToArray();
                var game = new CardTexas(2,chips,(s/3)%n,10290+s);
                int moves = 0;
                while (!game.Over)
                {
                    Check(++moves <= 200, "bot hand completes");
                    for (int i = 0; i < n; i++)
                    {
                        var view = game.View(i);
                        Check(view.Seats[i].Cards.SequenceEqual(game.Hands[i]) &&
                            view.Seats.Where((x,j) => j!=i).All(x => x.Cards.Length == 0) &&
                            view.Seats.Sum(x => x.Stack) + view.Pot == chips.Sum() &&
                            (view.Actions.Count > 0) == (i == game.Turn) && view.Seats.All(x => x.Delta == 0),
                            "private view and live stack conservation");
                        view.Seats[i].Cards[0] = -1;
                        if (view.Board.Length > 0) view.Board[0] = -1;
                        Check(game.Hands[i][0] >= 0 && game.Board.All(c => c >= 0), "view is an independent snapshot");
                    }
                    var choice = game.Bot(game.Turn);
                    Check(choice != null && TexasOption(game,choice.Id) != null && game.Apply(game.Turn,choice),
                        "bot uses legal actions only");
                }
                Check(game.Delta.Sum() == 0 && game.View(0).Seats.Sum(v => v.Stack) == chips.Sum() &&
                    game.View(0).Seats.All(v => v.Stack >= 0) && game.View(0).Actions.Count == 0, "bot hand settles zero-sum");
                decisions += moves;
            }
            Console.WriteLine("PASS 100 variable-stack Texas games with " + decisions + " legal bot decisions");
        }

        internal static void CardTexasTests()
        {
            TexasRankTests();
            TexasBlinds();
            TexasAllInTests();
            TexasSplitTests();
            TexasBotTests();
            Console.WriteLine("PASS Texas ranking, blinds, reopening, all-ins, side pots, refunds, odd chips and privacy");
        }
    }
}
