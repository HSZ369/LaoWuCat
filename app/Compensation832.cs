using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    // Called explicitly at client startup. Loading or inspecting a profile alone never awards anything.
    internal static class Compensation832
    {
        static readonly string[] None = new string[0];

        static bool ValidReceipt(PetState state)
        {
            string[] ids = state.Compensation832Ids;
            return ids != null && ids.Length == 2 && ids[0] != ids[1] &&
                ids.All(id => Catalog.DrawCats.Any(cat => cat.Id == id));
        }

        static string[] Choose(PetState state)
        {
            // Missing cats first, even when the last missing cat is legendary.
            // Owned legendaries cannot be fused. A stable order also makes a retry predictable.
            return Catalog.DrawCats
                .Where(cat => state.Qty(cat.Id) < int.MaxValue && (!state.Owns(cat) || cat.Rank < 4))
                .OrderBy(cat => state.Owns(cat))
                .ThenByDescending(cat => cat.Rank == 3 || cat.Rank == 2)
                .ThenByDescending(cat => cat.Rank)
                .ThenBy(cat => Season833.Latest(cat))
                .ThenByDescending(cat => cat.Number)
                .Take(2).Select(cat => cat.Id).ToArray();
        }

        internal static string[] Apply(Profile profile, PetState state)
        {
            if (state.Compensation832Seen) return None;
            if (state.Compensation832Ids == null)
            {
                string[] ids = Choose(state);
                if (ids.Length != 2) return None;
                var inventory = state.Inventory;
                var unread = state.NewItems;
                state.Inventory = new Dictionary<string, int>(inventory);
                state.NewItems = new List<string>(unread);
                foreach (string id in ids)
                {
                    int previous = state.Qty(id);
                    state.Inventory[id] = previous + 1;
                    if (previous == 0 && !state.NewItems.Contains(id)) state.NewItems.Add(id);
                }
                // Commit copies and receipt in the same atomic profile replacement.
                state.Compensation832Ids = ids;
                if (!profile.Save(state))
                {
                    state.Inventory = inventory;
                    state.NewItems = unread;
                    state.Compensation832Ids = null;
                    return None;
                }
            }
            // Profile.Save rotates the previous main file into .bak. Until the
            // receipt is in both files, keep it pending and never grant again.
            if (!ValidReceipt(state) || !profile.Save(state)) return None;
            return (string[])state.Compensation832Ids.Clone();
        }

        internal static bool Acknowledge(Profile profile, PetState state)
        {
            if (state.Compensation832Seen) return true;
            if (!ValidReceipt(state)) return false;
            state.Compensation832Seen = true;
            if (!profile.Save(state))
            {
                state.Compensation832Seen = false;
                return false;
            }
            // Keep the dismissal in the recovery copy as well.
            return profile.Save(state);
        }
    }
}
