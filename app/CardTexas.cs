using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    // One hand. Bets is cumulative, street contains only the current round's chips.
    internal sealed class CardTexas : CardGame
    {
        readonly bool[] folded;
        readonly long[] street, actedAt;
        readonly int small, big;
        long price, lastRaise;
        bool showdown;
        int pots;

        internal CardTexas(int unit, long[] risk, int button, int seed) : base(unit, risk, button, seed, false, true)
        {
            if ((unit & 1) != 0 || Risk.Any(x => x < 4L * unit || x > 40L * unit))
                throw new ArgumentException("大盲必须为偶数，带入须为大盲的 4 至 40 倍");
            folded = new bool[N];
            street = new long[N];
            actedAt = Enumerable.Repeat(-1L, N).ToArray();
            small = N == 2 ? Button : Next(Button);
            big = Next(small);
            for (int pass = 0; pass < 2; pass++)
                for (int j = 1; j <= N; j++)
                    Hands[(Button + j) % N].Add(Draw());
            Pay(small, Unit / 2);
            Pay(big, Unit);
            price = lastRaise = Unit;
            Labels[small] = "小盲 " + (Unit / 2);
            Labels[big] = "大盲 " + Unit;
            Turn = Next(big);
            Stage = "翻牌前";
            Say(Seat(small) + "小盲 " + (Unit / 2) + " · " + Seat(big) + "大盲 " + Unit);
        }

        int Next(int seat) { return (seat + 1) % N; }
        static string Role(int seat, int dealer, int count)
        {
            if (seat == dealer) return count == 2 ? "庄·小盲" : "庄家";
            if (count > 2 && seat == (dealer + 1) % count) return "小盲";
            return seat == (dealer + (count == 2 ? 1 : 2)) % count ? "大盲" : "";
        }
        static string Seat(int seat) { return (seat + 1) + "号"; }
        long Stack(int seat) { return Risk[seat] - Bets[seat]; }
        bool Active(int seat) { return !folded[seat] && Stack(seat) > 0; }
        long Owed(int seat) { return Math.Min(price - street[seat], Stack(seat)); }
        long Limit(int seat) { return street[seat] + Stack(seat); }

        void Pay(int seat, long amount)
        {
            Bets[seat] += amount;
            street[seat] += amount;
        }

        bool CanRaise(int seat)
        {
            // Short all-ins can together reopen action. Measure the increase
            // from the last price this particular player faced, not the table.
            if (Limit(seat) <= price ||
                (actedAt[seat] >= 0 && price - actedAt[seat] < lastRaise)) return false;
            for (int i = 0; i < N; i++)
                if (i != seat && Active(i) && Limit(i) > price) return true;
            return false;
        }

        protected override void Fill(CardView v, int seat)
        {
            v.Pot = Bets.Sum();
            for (int i = 0; i < N; i++)
            {
                var player = v.Seats[i];
                player.Role = Role(i, Button, N);
                player.Folded = folded[i];
                player.Bet = Over ? Bets[i] : street[i];
                player.Committed = Bets[i];
                player.Stack = Over ? Risk[i] + Delta[i] : Stack(i);
                if (showdown && !folded[i]) player.Cards = Hands[i].ToArray();
            }
            if (Over)
            {
                v.Detail = !showdown ? "其余玩家弃牌，无需亮牌" :
                    pots > 1 ? "主池与 " + (pots-1) + " 个边池已结算" : "已按最佳五张牌结算";
                return;
            }
            bool canRaise = CanRaise(Turn);
            long min = price + lastRaise, max = Limit(Turn);
            v.Detail = price == 0 ? "最少下注 " + Unit : "当前下注 " + price;
            if (price > 0 && canRaise && min <= max) v.Detail += " · 最少加至 " + min;
            if (seat != Turn) return;
            long call = Owed(seat);
            v.Actions.Add(new CardOption("fold", "弃牌"));
            if (call == 0) v.Actions.Add(new CardOption("check", "过牌"));
            else v.Actions.Add(new CardOption("call", (call == Stack(seat) ? "跟注全下 " : "跟注 ") + call));
            if (canRaise && min <= max)
                v.Actions.Add(new CardOption("raise", price == 0 ? "下注" : "加至", min, max));
            if (canRaise) v.Actions.Add(new CardOption("allin", "全下 " + Stack(seat)));
        }

        internal override bool Apply(int seat, CardMove move)
        {
            if (Over || seat < 0 || seat != Turn || move == null ||
                (move.Cards != null && move.Cards.Length != 0) ||
                (move.Id != "raise" && move.Amount != 0)) return false;
            long call = Owed(seat);
            string text;
            switch (move.Id)
            {
                case "fold":
                    folded[seat] = true;
                    text = "弃牌";
                    break;
                case "check":
                    if (call != 0) return false;
                    text = "过牌";
                    break;
                case "call":
                    if (call == 0) return false;
                    Pay(seat, call);
                    text = (Stack(seat) == 0 ? "跟注全下 " : "跟注 ") + call;
                    break;
                case "raise":
                case "allin":
                    long to = move.Id == "allin" ? Limit(seat) : move.Amount;
                    if (move.Id == "raise" && (to < price + lastRaise || to > Limit(seat))) return false;
                    if (to > price && !CanRaise(seat)) return false;
                    Pay(seat, to - street[seat]);
                    text = (Stack(seat) == 0 ? "全下至 " : price == 0 ? "下注 " : "加至 ") + to;
                    if (to > price)
                    {
                        if (to - price >= lastRaise) lastRaise = to - price;
                        price = to;
                    }
                    break;
                default: return false;
            }
            LastSeat = seat;
            actedAt[seat] = price;
            Labels[seat] = text;
            Say(Seat(seat) + text);
            Advance(seat);
            return true;
        }

        void Advance(int after)
        {
            for (;;)
            {
                int remaining = 0, active = 0, survivor = -1;
                for (int i = 0; i < N; i++)
                {
                    if (!folded[i]) { remaining++; survivor = i; }
                    if (Active(i)) active++;
                }
                if (remaining == 1)
                {
                    Refund();
                    for (int i = 0; i < N; i++) Delta[i] = -Bets[i];
                    Delta[survivor] += Bets.Sum();
                    Labels[survivor] = "赢得底池";
                    Stage = "弃牌结算";
                    Finish(Seat(survivor) + "赢得底池 " + Bets.Sum());
                    return;
                }
                // A lone player with chips may face an all-in but cannot bet
                // into an empty side pot. Posted blinds do not count as actions.
                for (int n = 1; n <= N; n++)
                {
                    int i = (after + n) % N;
                    if (Active(i) && (street[i] < price || (active > 1 && actedAt[i] < 0)))
                    {
                        Turn = i;
                        return;
                    }
                }
                Refund();
                if (Board.Length == 5) { Showdown(); return; }
                Draw(); // Burn one card before each street.
                Board = Board.Concat(Draw(Board.Length == 0 ? 3 : 1)).ToArray();
                Stage = Board.Length == 3 ? "翻牌" : Board.Length == 4 ? "转牌" : "河牌";
                price = 0;
                lastRaise = Unit;
                for (int i = 0; i < N; i++)
                {
                    street[i] = 0;
                    actedAt[i] = -1;
                    Labels[i] = folded[i] ? "弃牌" : Stack(i) == 0 ? "已全下" : "";
                }
                if (active > 1) Say(Stage + " · 新一轮下注");
                after = Button;
            }
        }

        void Refund()
        {
            long highest = 0, second = 0;
            int leader = -1;
            for (int i = 0; i < N; i++)
            {
                if (street[i] > highest)
                {
                    second = highest;
                    highest = street[i];
                    leader = i;
                }
                else if (street[i] > second) second = street[i];
            }
            if (highest <= second) return;
            Pay(leader, second - highest);
            Say(Seat(leader) + "收回无人跟注的 " + (highest - second));
        }

        // Create a new pot only where a live player caps out. A folded
        // contribution inside a layer must not create an extra odd chip.
        internal static List<long[]> Divide(long[] paid, bool[] outOfHand, int[] score, int dealer)
        {
            int n = paid.Length;
            var result = new List<long[]>();
            var caps = Enumerable.Range(0, n).Where(i => !outOfHand[i] && paid[i] > 0)
                .Select(i => paid[i]).Distinct().OrderBy(x => x).ToArray();
            long prev = 0;
            foreach (long cap in caps)
            {
                var eligible = Enumerable.Range(0, n).Where(i => !outOfHand[i] && paid[i] >= cap).ToArray();
                long amount = paid.Sum(x => Math.Max(0L, Math.Min(x, cap) - prev));
                int best = eligible.Max(i => score[i]);
                int count = eligible.Count(i => score[i] == best);
                long extra = amount % count;
                var shares = new long[n];
                // Odd chips go clockwise, starting immediately left of the button.
                for (int j = 1; j <= n; j++)
                {
                    int seat = (dealer + j) % n;
                    if (outOfHand[seat] || paid[seat] < cap || score[seat] != best) continue;
                    shares[seat] = amount / count + (extra > 0 ? 1 : 0);
                    if (extra > 0) extra--;
                }
                result.Add(shares);
                prev = cap;
            }
            return result;
        }

        // Called after CardRoom's card, length and range checks. Verify only
        // the public evidence and this viewer's cards. No mucked cards are
        // requested from the host, even when checking a six-way all-in.
        internal static bool VerifyView(CardView v, int me, CardView previous, long[] budgets, int unit)
        {
            var seats = v.Seats;
            int n = seats.Length;
            int dealer = Array.FindIndex(seats, s => s.Role == "庄家" || s.Role == "庄·小盲");
            int live = seats.Count(s => !s.Folded);
            bool showdown = v.Over && live > 1;
            if (dealer < 0 || live < 1 || (showdown && v.Board.Length != 5)) return false;
            if (previous == null)
            {
                int first = (dealer + (n == 2 ? 0 : 3)) % n;
                if (v.Over || v.Turn != first || v.Board.Length != 0 || live != n || v.Pot != 3L * unit / 2)
                    return false;
            }
            else if (previous.Seats[dealer].Role != seats[dealer].Role ||
                !previous.Seats[me].Cards.SequenceEqual(seats[me].Cards) ||
                !previous.Board.SequenceEqual(v.Board.Take(previous.Board.Length))) return false;
            var paid = new long[n];
            var folded = new bool[n];
            var scores = new int[n];
            for (int i = 0; i < n; i++)
            {
                var s = seats[i];
                bool visible = i == me || (showdown && !s.Folded);
                if (s.Count != 2 || s.Cards.Length != (visible ? 2 : 0) || s.Role != Role(i, dealer, n) ||
                    s.Bet > budgets[i] || (previous != null && previous.Seats[i].Folded && !s.Folded)) return false;
                if (!v.Over)
                {
                    if (s.Stack + s.Bet > budgets[i] || ((s.Stack == 0 || s.Folded) && v.Turn == i)) return false;
                    if (previous == null)
                    {
                        long blind = s.Role == "大盲" ? unit : s.Role == "小盲" || s.Role == "庄·小盲" ? unit / 2 : 0;
                        if (s.Bet != blind || s.Stack + blind != budgets[i]) return false;
                    }
                    continue;
                }
                if (s.Stack != budgets[i] + s.Delta || s.Delta < -s.Bet || s.Delta > s.Bet * (n - 1)) return false;
                paid[i] = s.Bet;
                folded[i] = s.Folded;
                if (showdown && !s.Folded) scores[i] = Evaluate(v.Board.Concat(s.Cards).ToArray());
            }
            if (!v.Over) return live >= 2 && v.Pot + seats.Sum(s => s.Stack) == budgets.Sum();
            if (v.Pot != paid.Sum()) return false;
            var payout = new long[n];
            if (!showdown) payout[Array.FindIndex(folded, x => !x)] = v.Pot;
            else foreach (var pot in Divide(paid, folded, scores, dealer))
                for (int i = 0; i < n; i++) payout[i] += pot[i];
            return payout.Sum() == v.Pot && seats.Select((s, i) => s.Delta == payout[i] - paid[i]).All(x => x);
        }

        void Showdown()
        {
            showdown = true;
            Stage = "摊牌";
            int[] scores = new int[N];
            for (int i = 0; i < N; i++)
            {
                Delta[i] = -Bets[i];
                if (folded[i]) continue;
                scores[i] = Value(Board.Concat(Hands[i]).ToArray());
                Labels[i] = HandName(scores[i]);
            }
            var layers = Divide(Bets, folded, scores, Button);
            pots = layers.Count;
            for (int p = 0; p < layers.Count; p++)
            {
                long[] shares = layers[p];
                var winners = new List<string>();
                for (int i = 0; i < N; i++)
                {
                    Delta[i] += shares[i];
                    if (shares[i] > 0) winners.Add(Seat(i));
                }
                string name = pots == 1 ? "底池" : p == 0 ? "主池" : "边池" + p;
                string summary = string.Join("、", winners) + (winners.Count == 1 ? "赢得" : "平分") + name + " " + shares.Sum();
                if (p == layers.Count - 1) Finish(pots == 1 ? summary : "摊牌结算 · " + summary);
                else Say(summary);
            }
        }

        // Higher scores win. After the category, five four-bit ranks encode
        // every relevant tie breaker in descending order. Suits never break ties.
        static readonly byte[] top = BuildHighCards();
        static readonly string[] categories = { "高牌", "一对", "两对", "三条", "顺子", "同花", "葫芦", "四条", "同花顺" };
        static byte[] BuildHighCards()
        {
            var ranks = new byte[1 << 15];
            for (int i = 2; i < ranks.Length; i++)
                ranks[i] = (byte)(1 + ranks[i >> 1]);
            return ranks;
        }

        static int Highest(int bits, int count)
        {
            int result = 0;
            for (int n = 0; n < count; n++)
            {
                int rank = top[bits];
                result |= rank << (16 - n*4);
                bits &= ~(1 << rank);
            }
            return result;
        }

        static int Run(int bits)
        {
            // Ace is also low only in the wheel, A-2-3-4-5.
            if ((bits & (1 << 14)) != 0) bits |= 2;
            int twice = bits & (bits << 1);
            return top[twice & (twice << 2) & (bits << 4)];
        }

        static int Value(int[] cards)
        {
            int seen = 0, pairs = 0, trips = 0, quads = 0;
            int s0 = 0, s1 = 0, s2 = 0, s3 = 0, n0 = 0, n1 = 0, n2 = 0, n3 = 0;
            foreach (int card in cards)
            {
                int bit = 1 << Rank(card);
                quads |= trips & bit;
                trips |= pairs & bit;
                pairs |= seen & bit;
                seen |= bit;
                switch (card & 3)
                {
                    case 0: s0 |= bit; n0++; break;
                    case 1: s1 |= bit; n1++; break;
                    case 2: s2 |= bit; n2++; break;
                    case 3: s3 |= bit; n3++; break;
                }
            }
            int flush = n0 >= 5 ? s0 : n1 >= 5 ? s1 : n2 >= 5 ? s2 : n3 >= 5 ? s3 : 0;
            if (flush != 0)
            {
                int suited = Run(flush);
                if (suited != 0) return (8 << 20) | (suited << 16);
                // Seven cards cannot hold both a flush and a full house or quads.
                return (5 << 20) | Highest(flush, 5);
            }
            if (quads != 0) return (7 << 20) | (top[quads] << 16) | (top[seen & ~quads] << 12);
            int triple = top[trips];
            int other = pairs & ~(1 << triple);
            if (trips != 0 && other != 0) return (6 << 20) | (triple << 16) | (top[other] << 12);
            int straight = Run(seen);
            if (straight != 0) return (4 << 20) | (straight << 16);
            if (trips != 0) return (3 << 20) | (triple << 16) | (Highest(seen & ~trips, 2) >> 4);
            if (pairs == 0) return Highest(seen, 5);
            int high = top[pairs];
            int lower = pairs & ~(1 << high);
            if (lower == 0) return (1 << 20) | (high << 16) | (Highest(seen & ~pairs, 3) >> 4);
            int low = top[lower];
            int kicker = top[seen & ~(1 << high) & ~(1 << low)];
            return (2 << 20) | (high << 16) | (low << 12) | (kicker << 8);
        }

        internal static int Evaluate(params int[] cards)
        {
            if (cards == null || cards.Length < 5 || cards.Length > 7)
                throw new ArgumentException("牌型评估需要五至七张牌");
            long seen = 0;
            foreach (int card in cards)
            {
                if (card < 0 || card > 51 || (seen & (1L << card)) != 0)
                    throw new ArgumentException("德州牌面无效或重复");
                seen |= 1L << card;
            }
            return Value(cards);
        }

        internal static string HandName(int score)
        {
            int category = score >> 20, rank = (score >> 16) & 15;
            if (category == 8 && rank == 14) return "皇家同花顺";
            return categories[category] + " " + Face((rank - 2) * 4);
        }

        internal override CardMove Bot(int seat)
        {
            if (Over || seat < 0 || seat != Turn) return null;
            return Decide(View(seat), seat, Unit, Rng);
        }

        // Only a player's own projection is passed to the strategy. The sample
        // deck includes unknown hole cards, folded hands and unseen burn cards.
        internal static double Equity(int[] hole, int[] board, int others, Random rng, int trials)
        {
            if (hole == null || hole.Length != 2 || board == null ||
                (board.Length != 0 && (board.Length < 3 || board.Length > 5)) ||
                others < 1 || others >= CardRules.Max(2) || rng == null || trials < 1)
                throw new ArgumentException("德州试算参数无效");
            int[] unknown = new int[52], sample = new int[7];
            bool[] used = new bool[52];
            foreach (int card in hole)
            {
                if (card < 0 || card >= 52 || used[card]) throw new ArgumentException("德州底牌无效或重复");
                used[card] = true;
            }
            for (int i = 0; i < board.Length; i++)
            {
                if (board[i] < 0 || board[i] >= 52 || used[board[i]]) throw new ArgumentException("公共牌无效或重复");
                used[board[i]] = true;
                sample[i] = board[i];
            }
            int count = 0;
            for (int i = 0; i < 52; i++) if (!used[i]) unknown[count++] = i;
            int missing = 5 - board.Length;
            double points = 0;
            for (int t = 0; t < trials; t++)
            {
                for (int j = 0; j < missing + 2 * others; j++)
                {
                    int k = rng.Next(j, count);
                    int old = unknown[j];
                    unknown[j] = unknown[k];
                    unknown[k] = old;
                }
                for (int i = 0; i < missing; i++) sample[board.Length + i] = unknown[i];
                sample[5] = hole[0];
                sample[6] = hole[1];
                int mine = Value(sample), tied = 1;
                bool lost = false;
                for (int i = 0; i < others; i++)
                {
                    sample[5] = unknown[missing + 2*i];
                    sample[6] = unknown[missing + 2*i + 1];
                    int opponent = Value(sample);
                    if (opponent > mine) { lost = true; break; }
                    if (opponent == mine) tied++;
                }
                if (!lost) points += 1.0 / tied;
            }
            return points / trials;
        }

        // On the river there are exactly C(45,2) possible opposing hands.
        // This also distinguishes a locked chop from a hand that can win.
        internal static double River(int[] hole, int[] board, out int wins, out int losses)
        {
            int[] test = board.Concat(hole).ToArray();
            int mine = Evaluate(test);
            wins = losses = 0;
            var used = new bool[52];
            foreach (int card in test) used[card] = true;
            for (int a = 0; a < 51; a++)
            {
                if (used[a]) continue;
                test[5] = a;
                for (int b = a + 1; b < 52; b++)
                {
                    if (used[b]) continue;
                    test[6] = b;
                    int other = Value(test);
                    if (other > mine) losses++;
                    else if (other < mine) wins++;
                }
            }
            return .5 + (wins-losses) / 1980.0;
        }

        internal static CardMove Decide(CardView view, int seat, int unit, Random rng)
        {
            var hero = view.Seats[seat];
            int others = view.Seats.Count(s => !s.Folded) - 1;
            long current = view.Seats.Max(s => s.Bet);
            long call = Math.Min(hero.Stack, current - hero.Bet);
            // Exclude the part of other bets above the most we could cover.
            long pot = view.Pot - view.Seats.Sum(s => Math.Max(0L, s.Committed - hero.Committed - hero.Stack));
            // Equity below assumes every live player stays. On an unopened
            // multiway pot, price the same field of callers. Using only the
            // posted blinds here made the first six-handed seat fold nearly
            // every hand. This estimate never changes the real pot or payouts.
            long pending = 0;
            if (view.Board.Length == 0 && current == unit && others >= 2)
                foreach (var other in view.Seats)
                    if (other != hero && !other.Folded)
                        pending += Math.Min(other.Stack, current - other.Bet);
            double odds = call / Math.Max(1.0, pot + call + pending);
            double pressure = Math.Min(1.0, call / (double)Math.Max(1L, hero.Stack));
            double relative = Math.Min(1.0, call / (double)Math.Max(unit, pot - call));
            bool pre = view.Board.Length == 0, river = view.Board.Length == 5;
            bool unopened = pre && current == unit;
            // A large voluntary raise represents a stronger range than a
            // posted blind. A free check always remains free.
            double margin = unopened ? .002 : Math.Min(.23, .065*pressure + relative*(river?.17:.105));
            if (pre && current > 3L*unit) margin += .042;
            double threshold = odds + margin;
            int wins = 0, losses = 1;
            double equity = river ? River(hero.Cards, view.Board, out wins, out losses) : 0;
            if (river && wins==0 && losses==0) return new CardMove(call > 0 ? "call" : "check");
            if (!river || others>1)
            {
                int trials = pre ? 420 : 360;
                equity = Equity(hero.Cards, view.Board, others, rng, trials);
                // Spend more work only on decisions close enough to flip.
                if (Math.Abs(equity-threshold)<.055 || Math.Abs(equity-1.0/(others+1)-.14)<.04)
                    equity = (equity + 2*Equity(hero.Cards, view.Board, others, rng, trials*2))/3;
            }
            if (call > 0 && equity < threshold && losses != 0)
                return new CardMove("fold");

            var raise = view.Actions.FirstOrDefault(a => a.Id == "raise");
            bool mayShove = view.Actions.Any(a => a.Id == "allin");
            double edge = equity - 1.0 / (others + 1);
            double required = .12 + (call>unit?.08:0) + (river?.045:0);
            bool value = (edge>required && equity>threshold+.05 && rng.NextDouble()<Math.Min(.96,.48+edge*1.35))
                      || (river && losses==0 && wins>600);
            // Semi-bluff in position with a live draw, never raise an empty
            // side pot and never turn a hopeless river into a random shove.
            bool inPosition = hero.Role.StartsWith("庄", StringComparison.Ordinal);
            bool bluff = !pre && !river && call == 0 && hero.Stack > 2*pot && others == 1 &&
                equity>.24 && equity<.46 && rng.NextDouble()<(inPosition?.20:.045);
            if ((value || bluff) && mayShove)
            {
                if (value && (hero.Stack - call <= pot + call || (equity > .94 && hero.Stack <= 2*(pot+call))))
                    return new CardMove("allin");
                if (raise != null)
                {
                    double fraction = bluff ? .44 : .48 + rng.NextDouble() * .39;
                    long target = current + (long)Math.Round((pot + call) * fraction);
                    target = Math.Max(raise.Min, Math.Min(target, raise.Max));
                    if (target >= raise.Max) return new CardMove(bluff?"check":"allin");
                    return new CardMove("raise", target);
                }
            }
            return new CardMove(call > 0 ? "call" : "check");
        }
    }
}
