using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // A region painted at a stop (Unity PROPOSED TimePatch: the arcades at 1758, today's river front) (Lab patches [{stop, key, box,
    // name}])
    public readonly struct TimePatch
    {
        public readonly string Stop;
        public readonly string Key;
        public readonly ChangeBox Box;
        public readonly string Name;

        public TimePatch(string stop, string key, ChangeBox box, string name)
        {
            Stop = stop;
            Key = key;
            Box = box;
            Name = name;
        }
    }

    // A place as What changed reads it: its id, name, box on the wall and its time facts (Lab places [{id, name, box, p}])
    public readonly struct ChangePlace
    {
        public readonly string Id;
        public readonly string Name;
        public readonly ChangeBox Box;
        public readonly PlaceTimeFacts Place;

        public ChangePlace(string id, string name, ChangeBox box, PlaceTimeFacts place)
        {
            Id = id;
            Name = name;
            Box = box;
            Place = place;
        }
    }

    // What What changed looks for (Lab o.kind "changed" | "stayed")
    public enum WhatChangedKind
    {
        Changed,
        Stayed
    }

    // What changed (G3; Unity PROPOSED WhatChangedRule): the changes between two stops of the Years axis. A patch at the later stop
    // and not at the earlier is a change; a place standing at one stop and gone (or not built yet) at the other is a change, unless a
    // patched region already holds it (one change, the patch's); Stayed (Expert's): the places standing at both. Patches first, then
    // by the wall's order left to right, at most n. Lab origin: src/world/time-play-plan.js whatChanged.
    public static class WhatChangedRule
    {
        // The changes from one stop to another (n <= 0: TimeLoupeRule.Finds)
        public static List<TimeChange> Changes(TimeRule time, string fromStop, string toStop, IReadOnlyList<TimePatch> patches,
            IReadOnlyList<ChangePlace> places, WhatChangedKind kind = WhatChangedKind.Changed, int n = 0)
        {
            double? yearFrom = time.Year(TimeRule.YearsAxisId, time.StopIndex(TimeRule.YearsAxisId, fromStop));
            double? yearTo = time.Year(TimeRule.YearsAxisId, time.StopIndex(TimeRule.YearsAxisId, toStop));
            var allPatches = patches ?? new List<TimePatch>();
            var output = new List<TimeChange>();

            if (kind == WhatChangedKind.Changed)
                foreach (var q in allPatches.Where(p => p.Stop == toStop))
                    if (!allPatches.Any(f => f.Stop == fromStop && f.Key == q.Key))
                        output.Add(new TimeChange("patch:" + q.Key, ChangeKind.Patch, q.Box, q.Name));
            var patched = output.ToList();

            foreach (var x in places ?? new List<ChangePlace>())
            {
                bool standingFrom = Stands(PlaceTimeRule.At(time, x.Place, yearFrom).State);
                bool standingTo = Stands(PlaceTimeRule.At(time, x.Place, yearTo).State);
                if (kind == WhatChangedKind.Stayed)
                {
                    if (standingFrom && standingTo) output.Add(new TimeChange("place:" + x.Id, ChangeKind.Stayed, x.Box, x.Name));
                    continue;
                }
                if (standingFrom == standingTo || patched.Any(q => Inside(q.Box, x.Box.MidX, x.Box.MidY))) continue;
                output.Add(new TimeChange("place:" + x.Id, standingFrom ? ChangeKind.Gone : ChangeKind.Built, x.Box, x.Name));
            }
            // OrderBy/ThenBy are stable, as the Lab's sort is
            return output.OrderBy(c => Rank(c.Kind)).ThenBy(c => c.Box.MidX).Take(n > 0 ? n : TimeLoupeRule.Finds).ToList();
        }

        // Standing at a year: neither waiting to be built nor gone
        private static bool Stands(PlaceTimeState state) => state != PlaceTimeState.Before && state != PlaceTimeState.Gone;

        // The Lab's order: patches, then gone (and stayed), then built
        private static int Rank(ChangeKind kind) => kind == ChangeKind.Patch ? 0 : kind == ChangeKind.Built ? 2 : 1;

        private static bool Inside(ChangeBox b, double x, double y) => x >= b.X0 && x <= b.X1 && y >= b.Y0 && y <= b.Y1;
    }
}
