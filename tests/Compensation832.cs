using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    partial class Checks
    {
        static string Snapshot832(PetState s, bool includeReward = false)
        {
            var json = new JavaScriptSerializer();
            var fields = json.Deserialize<Dictionary<string, object>>(json.Serialize(s));
            if (!includeReward)
                foreach (var key in new[] { "Inventory", "NewItems", "Compensation832Ids", "Compensation832Seen" })
                    fields.Remove(key);
            return json.Serialize(new SortedDictionary<string, object>(fields, StringComparer.Ordinal));
        }

        static void Upgrade832(string root)
        {
            string file = Path.Combine(root, "home-v8.json");
            File.WriteAllText(file, "{\"Total\":28765,\"PriorTicketGap\":18,\"LegacyTicketCredit\":9," +
                "\"Pity\":9,\"Draws\":19,\"Gifts\":3,\"Gift\":2,\"Love\":77,\"Skin\":\"blue\",\"Hat\":\"h1\"," +
                "\"Inventory\":{\"orange\":3,\"blue\":2,\"round\":4,\"lihua\":1,\"h1\":1}," +
                "\"DuelWins\":12,\"DuelLosses\":5,\"RpsWins\":7,\"RpsLosses\":2,\"RpsDraws\":1," +
                "\"NewItems\":[\"h1\"],\"Recent\":[\"h1\",\"orange\"],\"Looks\":[{\"Skin\":\"lihua\"}]}");
            var p = new Profile(root);
            var s = p.Load();
            string baseline = Snapshot832(s);
            long balance = s.Tickets;
            var previous = new Dictionary<string, int>(s.Inventory);
            Check(s.Compensation832Ids == null && s.Inventory.Count == 5, "inspection alone grants no compensation");
            var ids = Compensation832.Apply(p, s);
            Check(ids.Length == 2 && ids[0] != ids[1] && ids.All(id => Catalog.DrawCats.Contains(Catalog.Find(id)) &&
                Catalog.Find(id).Rank == 3 && s.Qty(id) == 1), "two distinct previously unowned epic cats");
            Check(s.Inventory.Count == 7 && previous.All(e => s.Qty(e.Key) == e.Value) &&
                s.NewItems.SequenceEqual(new[] { "h1" }.Concat(ids)), "preserve round and mark only new cats");
            Check(Snapshot832(s) == baseline && s.Tickets == balance, "no other progress, gear or settings changed");
            var copy = Compensation832.Apply(p, s);
            copy[0] = "round";
            Check(s.Compensation832Ids.SequenceEqual(ids) && ids.All(id => s.Qty(id) == 1),
                "pending notice returns independent IDs without another reward");
            s = p.Load();
            Check(Compensation832.Apply(p, s).SequenceEqual(ids) && ids.All(id => s.Qty(id) == 1),
                "same unread reward after restart");
            File.WriteAllText(file, "{");
            s = p.Load();
            Check(Compensation832.Apply(p, s).SequenceEqual(ids) && ids.All(id => s.Qty(id) == 1) &&
                s.NewItems.Count == 3, "recovery retains pending receipt");
            File.WriteAllText(file, "{");
            s = p.Load();
            Check(Compensation832.Apply(p, s).SequenceEqual(ids) && s.Qty("round") == 4 &&
                Snapshot832(s) == baseline, "the recovery copy survives another interruption before acknowledgement");
            Check(Compensation832.Acknowledge(p, s) && s.NewItems.Count == 3, "acknowledgement preserves closet badges");
            File.WriteAllText(file, "{");
            s = p.Load();
            Check(s.Compensation832Seen && Compensation832.Apply(p, s).Length == 0 &&
                ids.All(id => s.Qty(id) == 1) && Snapshot832(s) == baseline,
                "backup recovery neither replays notice nor grants again");
        }

        static void Collection832(string root, params string[] missing)
        {
            var p = new Profile(Path.Combine(root, "owned-" + missing.Length));
            var s = new PetState();
            foreach (var cat in Catalog.DrawCats)
                if (!missing.Contains(cat.Id)) s.Inventory[cat.Id] = 1;
            s.NewItems.Clear();
            var priorCounts = new Dictionary<string, int>(s.Inventory);
            var ids = Compensation832.Apply(p, s);
            Check(ids.Length == 2 && ids.Distinct().Count() == 2 && missing.All(ids.Contains) &&
                ids.All(id => Catalog.DrawCats.Contains(Catalog.Find(id))) && s.Qty("round") == 1,
                "honor all remaining missing skins before compensating duplicates");
            Check(s.NewItems.Count == missing.Length && s.NewItems.All(missing.Contains) &&
                ids.Except(missing).All(id => s.Qty(id) == 2 && Catalog.Find(id).Rank == 3) &&
                s.Inventory.Values.Sum() == priorCounts.Values.Sum() + 2,
                "only previously missing cats are marked, duplicates are fuseable");
            if (missing.Length != 0) return;
            var game = new Rewards(s, new Random(832));
            Check(game.Available(3) == 2 && game.Fill(3, new Item[0]).Count == 2, "both duplicate cats available to fuse");
            s.Inventory[ids[0]]++;
            Check(game.Fuse(game.Fill(3, new Item[0])) != null && game.Available(3) == 0 && p.Save(s),
                "can consume the compensation in the furnace");
            s = p.Load();
            Check(Compensation832.Apply(p, s).SequenceEqual(ids) && ids.All(id => s.Qty(id) == 1),
                "consumed copies are never replaced");
        }

        static void Retry832(string root)
        {
            string staging = Path.Combine(root, "home-v8.json.new");
            var p = new Profile(root);
            var s = new PetState();
            string baseline = Snapshot832(s, true);
            Directory.CreateDirectory(staging);
            Check(Compensation832.Apply(p, s).Length == 0 && p.Failed && baseline == Snapshot832(s, true),
                "blocked first save rolls back both inventory and receipt");
            Directory.Delete(staging);
            var ids = Compensation832.Apply(p, s);
            Check(ids.Length == 2 && !p.Failed && s.Inventory.Count == 6, "retry after failed save grants exactly two");
            Directory.CreateDirectory(staging);
            Check(!Compensation832.Acknowledge(p, s) && !s.Compensation832Seen, "blocked acknowledgement stays pending");
            Directory.Delete(staging);
            s = p.Load();
            Check(Compensation832.Apply(p, s).SequenceEqual(ids) && Compensation832.Acknowledge(p, s) &&
                Compensation832.Apply(p, p.Load()).Length == 0 && ids.All(id => s.Qty(id) == 1),
                "acknowledgement retry does not re-award");
        }

        static void BackupRetry832(string root)
        {
            // The first move commits a new profile. Block only the second
            // write that would create the recovery copy.
            string backup = Path.Combine(root, "home-v8.json.bak");
            Directory.CreateDirectory(backup);
            var p = new Profile(root);
            var s = new PetState();
            foreach (var cat in Catalog.DrawCats.Where(cat => cat.Rank == 3)) s.Inventory[cat.Id] = 1;
            Check(Compensation832.Apply(p, s).Length == 0 && p.Failed && s.Compensation832Ids != null,
                "no announcement before the backup can be committed");
            var ids = s.Compensation832Ids;
            Directory.Delete(backup);
            s = p.Load();
            Check(ids.Length == 2 && ids.All(id => Catalog.Find(id).Rank == 2 && s.Qty(id) == 1) &&
                Compensation832.Apply(p, s).SequenceEqual(ids) && !p.Failed && File.Exists(backup),
                "missing rare cats selected and interrupted mirror retried with the original receipt");
        }

        internal static void CompensationTests()
        {
            string root = Path.Combine(Path.GetTempPath(), "LaoWuCat-repair832-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try
            {
                Upgrade832(root);
                Collection832(root, "sun", "cow");
                Collection832(root, "sun");
                Collection832(root);
                Retry832(Path.Combine(root, "retry"));
                BackupRetry832(Path.Combine(root, "backup-retry"));
                Console.WriteLine("PASS 8.3.2 compensation, unread recovery, incomplete and full collections, fusion, retry");
            }
            finally { Directory.Delete(root, true); }
        }
    }
}
