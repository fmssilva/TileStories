using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // The one ladder of who gives way to whom when pieces meet on the screen (the Lab's world.js WORLD_LADDER, worldGivesWay,
    // worldGivesWayTo; V9 section 3; replaces DisplacementTieBreakStrategy's ad hoc order): an open panel > Azu > the markers > the
    // labels. Lines and patches are off the ladder: they never move and nobody gives way to them. The ladder is code, never a table cell.
    // Among markers (the same step) the level decides: the lower priority (the larger rank) gives way; a tie gives way to nobody
    // (lower_priority_only, the default the plan moves to; "symmetric" stays DisplacementTieBreakStrategy's until W5).
    public static class PriorityLadder
    {
        public static readonly IReadOnlyList<string> Steps = new[] { WorldClasses.Panel, WorldClasses.Azu, WorldClasses.Marker, WorldClasses.Label };

        // A class's step: 0 the open panel (the focus) ... 3 the labels; -1 off the ladder
        public static int StepOf(string cls) => Steps.ToList().IndexOf(cls);

        // Does class a give way to class b? Off the ladder: to nobody
        public static bool GivesWay(string a, string b)
        {
            int i = StepOf(a), j = StepOf(b);
            return i >= 0 && j >= 0 && i > j;
        }

        // The classes a class gives way to, by name (the table's read-only column)
        public static string GivesWayTo(string cls)
        {
            int i = StepOf(cls);
            if (i < 0) return "never moves";
            if (i == 0) return "nobody (it is the focus)";
            return string.Join(", ", Steps.Take(i).Select(k => WorldClasses.Of(k).Name));
        }

        // Of two markers (or two pieces of one class) by level rank (smaller = higher priority): who gives way: -1 the first, 1 the second,
        // 0 neither (a tie)
        public static int WhoYields(double rankA, double rankB) => rankA > rankB ? -1 : rankA < rankB ? 1 : 0;
    }
}
