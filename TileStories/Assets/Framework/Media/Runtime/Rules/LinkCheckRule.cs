using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // Broken links (MD-408, 409, 427), pure: every opens of every record (its points' and its 3D parts') read under the root of its
    // record's subject (rootOf: the first place set holding it; "" = no place, so a relative opens is broken: it needs a place) that does
    // not resolve whole: (record, point, the nearest that exists). An empty opens is a label only, never broken. The 9.6 Data checks
    // line and 5.1's ⚠ (U-MD16b) read it; nothing blocks.
    public static class LinkCheckRule
    {
        public static List<(string Record, string Point, ShowNearest Nearest)> Broken(IReadOnlyList<MediaRecord> records,
            Func<MediaRecord, string> rootOf, Func<string, string, ShowNearest> nearest)
        {
            var list = new List<(string, string, ShowNearest)>();
            if (nearest == null) return list;
            foreach (var record in records ?? Array.Empty<MediaRecord>())
            {
                if (record == null) continue;
                string here = rootOf?.Invoke(record) ?? "";
                foreach (var link in MediaPointRule.Links(record))
                {
                    var n = nearest(link.Opens, here);
                    if (n != null && !n.Whole) list.Add((record.id ?? "", link.Point, n));
                }
            }
            return list;
        }
    }
}
