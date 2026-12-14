using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // Where an animation plays (Wall, Picture, Model) and the groups a set shows.
    //   MD-265, 328.
    //   - GroupOf: a Wall Life use, a w: base and a p: base (a place plays on its tiles) = Wall; an m: base = Model when that record
    //     is a 3D, else Picture (an unknown record reads as a Picture).
    //   - Groups: only the groups present, in the order Wall, Picture, Model; fewer than two groups = none (no segmented control).
    //   - AnyTime: the Any time field shows with more than 6 animations.
    public enum AnimateGroup { Wall, Picture, Model }

    public static class AnimateGroupRule
    {
        public const int AnyTimeAbove = 6;

        public static AnimateGroup GroupOf(AnimateItem item, Func<string, MediaRecord> recordOf)
        {
            if (item == null || item.Record == null) return AnimateGroup.Wall;
            string m = item.Record.animation?.@base?.m ?? "";
            if (m == "") return AnimateGroup.Wall;
            var target = recordOf?.Invoke(m);
            return target != null && target.kind == MediaRecordKinds.Model ? AnimateGroup.Model : AnimateGroup.Picture;
        }

        public static List<(AnimateGroup Group, int Count)> Groups(IReadOnlyList<AnimateItem> set, Func<string, MediaRecord> recordOf)
        {
            var counts = new List<(AnimateGroup Group, int Count)>();
            foreach (AnimateGroup g in Enum.GetValues(typeof(AnimateGroup)))
            {
                int n = (set ?? new List<AnimateItem>()).Count(i => GroupOf(i, recordOf) == g);
                if (n > 0) counts.Add((g, n));
            }
            return counts.Count < 2 ? new List<(AnimateGroup Group, int Count)>() : counts;
        }

        public static bool AnyTime(IReadOnlyList<AnimateItem> set) => (set?.Count ?? 0) > AnyTimeAbove;
    }
}
