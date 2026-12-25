// Who stays in the world when there is no room.
// The ladder, top = kept longest (U-WC2-SELECT-STUDY §2): Pinned (the open page's item, the piece the Guide shows) › Active (the newcomer, the last touched) › the hero (pinned, else the first laid; importance never demotes it) › hand-moved (oldest first) › the rest by importance group (Depth's 1-3 › 4-6 › 7-10; none = 1), the oldest touched first › the lower Order.
// Pure: WorldArrangeRule (ArrangeInput.Rank, FixedRank) and WorldBudgetRule.Over read it; clients pass facts, never an order.
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    public readonly struct KeepFacts
    {
        public readonly bool Pinned, Active, Moved;
        public readonly int Importance, Touched, Order;

        public KeepFacts(int order, int importance = 0, bool pinned = false, bool active = false, bool moved = false, int? touched = null) =>
            (Order, Importance, Pinned, Active, Moved, Touched) = (order, importance, pinned, active, moved, touched ?? order);
    }

    public enum KeepStep { Rest, Moved, Hero, Active, Pinned }

    public static class WorldKeepRule
    {
        public const string Line = "the pinned piece (the open page's item, the one the Guide shows) › the newest or last touched › the first laid › the ones moved by hand › the rest by their block's importance (1-3 › 4-6 › 7-10), the oldest of a group first; a snapped piece goes back only for another snapped one (1 besides the pinned); a piece sent back never comes back by itself";

        public static int Group(int importance)
        {
            int imp = ShownRule.Importance(new ShownTags { imp = importance });
            var levels = ShownRule.DepthLevels;
            for (int g = 0; g < levels.Count; g++)
                if (imp <= levels[g].Value) return g;
            return levels.Count - 1;
        }

        public static int Hero(IReadOnlyList<KeepFacts> pieces)
        {
            int h = -1;
            for (int i = 0; i < (pieces?.Count ?? 0); i++)
            {
                var p = pieces[i];
                if (p.Moved) continue;
                if (h < 0 || p.Pinned && !pieces[h].Pinned || p.Pinned == pieces[h].Pinned && p.Order < pieces[h].Order) h = i;
            }
            return h;
        }

        public static KeepStep StepOf(KeepFacts p, bool hero) =>
            p.Pinned ? KeepStep.Pinned : p.Active ? KeepStep.Active : hero ? KeepStep.Hero : p.Moved ? KeepStep.Moved : KeepStep.Rest;

        public static List<int> Rank(IReadOnlyList<KeepFacts> pieces, bool anchored = false)
        {
            int n = pieces?.Count ?? 0, hero = anchored ? -1 : Hero(pieces);
            return Enumerable.Range(0, n)
                .OrderBy(i => StepOf(pieces[i], i == hero))
                .ThenByDescending(i => Group(pieces[i].Importance))
                .ThenBy(i => pieces[i].Touched)
                .ThenBy(i => pieces[i].Order)
                .ToList();
        }

        public static List<double> Values(IReadOnlyList<KeepFacts> pieces, bool anchored = false)
        {
            var rank = Rank(pieces, anchored);
            var v = new List<double>(new double[rank.Count]);
            for (int k = 0; k < rank.Count; k++) v[rank[k]] = k;
            int hero = anchored ? -1 : Hero(pieces);
            if (hero >= 0) v[hero] = -1;
            return v;
        }

        public static KeepFacts Merge(IEnumerable<KeepFacts> facts)
        {
            var all = facts?.ToList() ?? new List<KeepFacts>();
            if (all.Count == 0) return default;
            int imp = all.Select(f => ShownRule.Importance(new ShownTags { imp = f.Importance })).Min();
            return new KeepFacts(all.Min(f => f.Order), imp, all.Any(f => f.Pinned), all.Any(f => f.Active), all.Any(f => f.Moved), all.Max(f => f.Touched));
        }
    }
}
