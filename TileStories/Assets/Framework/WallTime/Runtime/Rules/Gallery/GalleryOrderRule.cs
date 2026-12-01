using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The Gallery by date (C5; 5.2 > Gallery looks > Order; Unity PROPOSED GalleryOrderRule): its items in the order of what they
    // depict (DepictsRule: a record's own, else its caption's year); an item with no year keeps its place after the dated ones; a
    // tie keeps the author's order. Lab origin: src/world/time-play-plan.js galleryByDate, galleryYears.
    public static class GalleryOrderRule
    {
        // The items by the year they depict; recordOf finds an item's media record (null: none) (Lab galleryByDate)
        public static List<T> ByDate<T>(IReadOnlyList<T> items, Func<T, DepictsSource> recordOf, int nowYear)
        {
            return (items ?? new List<T>())
                .Select((item, i) => (item, i, y: FirstYear(recordOf(item), nowYear)))
                .OrderBy(x => x.y == null ? 1 : 0)
                .ThenBy(x => x.y ?? 0)
                .ThenBy(x => x.i)
                .Select(x => x.item)
                .ToList();
        }

        // The year band under the Gallery's counter ("1662 - 1757 - today"): each dated item's year, once, in the Gallery's order
        // (Lab galleryYears)
        public static List<string> Years<T>(IReadOnlyList<T> items, Func<T, DepictsSource> recordOf, int nowYear)
        {
            var output = new List<string>();
            foreach (var item in ByDate(items, recordOf, nowYear))
            {
                var d = DepictsRule.Of(recordOf(item), nowYear);
                string w = d?.Span == null ? "" : d.Value.Span.Value.Now ? "today" : TimeMath.NumberText(d.Value.Span.Value.Lo);
                if (w.Length > 0 && !output.Contains(w)) output.Add(w);
            }
            return output;
        }

        // The first year a record depicts, null with none
        private static double? FirstYear(DepictsSource record, int nowYear)
        {
            var d = DepictsRule.Of(record, nowYear);
            return d?.Span?.Lo;
        }
    }
}
