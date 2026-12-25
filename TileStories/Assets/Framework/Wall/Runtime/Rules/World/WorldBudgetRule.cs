// How many pieces the wall holds at once, by verb (MD-196).
// How many pieces the wall holds at once by verb (MD-196): 1 Snap besides the pinned one, 1 Overlay, 10 Float (ArrangeShares.AtMostCap; how many fit is WorldArrangeRule's), 1 Pass; over the cap WorldKeepRule's first goes back (no facts: the oldest), a pinned piece never. Pure: WorldLayer.Admit asks it, the Editor's 1.2.8 › At once reads it.
using System.Collections.Generic;

namespace TileStories.Wall
{
    public enum WorldVerb { Snap, Overlay, Float, Pass }

    public static class WorldBudgetRule
    {
        public static readonly IReadOnlyList<WorldVerb> Verbs = new[] { WorldVerb.Snap, WorldVerb.Overlay, WorldVerb.Float, WorldVerb.Pass };

        public static int Cap(WorldVerb v) => v == WorldVerb.Float ? ArrangeShares.AtMostCap : 1;

        public static List<int> Over(IReadOnlyList<WorldVerb> laid, WorldVerb adding, IReadOnlyList<KeepFacts> facts = null, bool pinnedAdding = false)
        {
            if (pinnedAdding && adding == WorldVerb.Snap) return new List<int>();
            var same = new List<int>();
            int pinned = 0;
            for (int i = 0; i < laid.Count; i++)
                if (laid[i] == adding)
                {
                    if (facts != null && i < facts.Count && facts[i].Pinned) pinned++;
                    else same.Add(i);
                }
            int over = same.Count + (adding == WorldVerb.Snap ? 0 : pinned) + 1 - Cap(adding);
            if (over <= 0) return new List<int>();
            if (facts == null) return same.GetRange(0, over);
            var rank = WorldKeepRule.Rank(same.ConvertAll(i => i < facts.Count ? facts[i] : new KeepFacts(i)));
            var gone = rank.GetRange(0, System.Math.Min(over, rank.Count)).ConvertAll(k => same[k]);
            gone.Sort();
            return gone;
        }
    }
}
