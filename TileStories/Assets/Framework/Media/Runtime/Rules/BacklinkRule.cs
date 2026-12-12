using System;
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    // Links back, computed and never stored (MD-404, 427), pure: every opens of every record (its points' and its 3D parts'), made
    // absolute under the root of its record's subject (rootOf: the first place set holding it; "" = none, a relative opens then stays as
    // written), gives target path → the (record, point) pairs that open it. «Also in · N» (U-MD6) and 5.1 «Linked from» (U-MD16b) read it.
    public static class BacklinkRule
    {
        public static IReadOnlyDictionary<string, IReadOnlyList<(string Record, string Point)>> Of(IReadOnlyList<MediaRecord> records,
            Func<MediaRecord, string> rootOf, Func<string, string, string> absolute)
        {
            var map = new Dictionary<string, List<(string, string)>>(StringComparer.Ordinal);
            foreach (var record in records ?? Array.Empty<MediaRecord>())
            {
                if (record == null) continue;
                string here = rootOf?.Invoke(record) ?? "";
                foreach (var link in MediaPointRule.Links(record))
                {
                    string to = absolute != null ? absolute(link.Opens, here) : link.Opens;
                    if (string.IsNullOrEmpty(to)) continue;
                    if (!map.TryGetValue(to, out var list)) map[to] = list = new List<(string, string)>();
                    list.Add((record.id ?? "", link.Point));
                }
            }
            var result = new Dictionary<string, IReadOnlyList<(string Record, string Point)>>(StringComparer.Ordinal);
            foreach (var kv in map) result[kv.Key] = kv.Value;
            return result;
        }
    }
}
