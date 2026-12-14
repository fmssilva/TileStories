using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // The Animate page's Over the wall chips: real map, hours, today.
    //   MD-199, 265.
    //   - Real map: only when a use's look kind is EffectKinds.MapLayer.
    //   - An hour chip = a TimeStop with a scene, in the stops' order, worded by wordOf (the caller's TimeWords.Name), else its date.
    //   - Today: always last once any hour chip exists; at most one chip is Selected (the one named, else none).
    public static class OverTheWallRule
    {
        public const string RealMap = "real_map", Today = "today";

        public readonly struct Chip
        {
            public readonly string Id, Words;
            public readonly bool Selected;
            public Chip(string id, string words, bool selected) { Id = id; Words = words; Selected = selected; }
        }

        public static List<Chip> Chips(IReadOnlyList<EffectUse> uses, Func<string, EffectDefinition> lookOf, IReadOnlyList<TimeStop> stops,
            string selected, Func<TimeStop, string> wordOf = null)
        {
            var ids = new List<(string Id, string Words)>();
            bool map = (uses ?? new List<EffectUse>()).Any(u => u != null && lookOf?.Invoke(u.look)?.kind == EffectKinds.MapLayer);
            if (map) ids.Add((RealMap, "Real map"));
            int hours = 0;
            foreach (var s in stops ?? new List<TimeStop>())
            {
                if (s == null || string.IsNullOrEmpty(s.scene)) continue;
                string words = wordOf?.Invoke(s);
                ids.Add((s.id, string.IsNullOrEmpty(words) ? s.date : words));
                hours++;
            }
            if (hours > 0) ids.Add((Today, "Today"));
            return ids.Select(c => new Chip(c.Id, c.Words, c.Id == selected && selected != "")).ToList();
        }
    }
}
