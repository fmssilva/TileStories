// How many pieces the wall holds at once, by verb (MD-196).
// How many pieces the wall holds at once by verb (MD-196): 1 Snap, 1 Overlay, 10 Float (ArrangeShares.AtMostCap; how many fit is WorldArrangeRule's), 1 Pass; over the cap the oldest goes back. Pure: WorldLayer.Admit asks it, the Editor's 1.2.8 › At once reads it.
using System.Collections.Generic;

namespace TileStories.Wall
{
    public enum WorldVerb { Snap, Overlay, Float, Pass }

    public static class WorldBudgetRule
    {
        public static readonly IReadOnlyList<WorldVerb> Verbs = new[] { WorldVerb.Snap, WorldVerb.Overlay, WorldVerb.Float, WorldVerb.Pass };

        public static int Cap(WorldVerb v) => v == WorldVerb.Float ? ArrangeShares.AtMostCap : 1;

        public static List<int> Over(IReadOnlyList<WorldVerb> laid, WorldVerb adding)
        {
            var same = new List<int>();
            for (int i = 0; i < laid.Count; i++)
                if (laid[i] == adding) same.Add(i);
            int over = same.Count + 1 - Cap(adding);
            return over > 0 ? same.GetRange(0, over) : new List<int>();
        }
    }
}
