using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // What kind a record is for the visitor, how many of each a set holds, and the per-place limits (MD-109, 110, 128, 317), pure.
    //   - KindOf: the record's kind, except a picture with a «now» (then_now.now) is "then_now" (MD-110: then & now = a picture with now).
    //   - Counts: only the kinds present, in the kit's kinds order (MD-128); kinds the order does not name come after, in set order.
    //   - Limits: MD-109's suggested ranges as warnings in plain words (never ids, never a block): photos 5-30, videos 0-3, audio 0-3,
    //     then & now 0-3, animations 0-5, 3D 0-1, 360 0-2.
    public static class MediaKindsRule
    {
        public const string ThenNow = "then_now";

        public static string KindOf(MediaRecord r)
        {
            if (r == null) return "";
            string kind = string.IsNullOrEmpty(r.kind) ? MediaRecordKinds.Picture : r.kind;
            return kind == MediaRecordKinds.Picture && !string.IsNullOrEmpty(r.then_now?.now) ? ThenNow : kind;
        }

        // (kind, count) for each kind present, in `kindsOrder`
        public static List<(string Kind, int Count)> Counts(MediaSet set, IReadOnlyList<string> kindsOrder)
        {
            var counts = new Dictionary<string, int>();
            var seen = new List<string>();
            foreach (var r in set?.Items ?? new List<MediaRecord>())
            {
                string k = KindOf(r);
                if (k == "") continue;
                if (!counts.ContainsKey(k)) { counts[k] = 0; seen.Add(k); }
                counts[k]++;
            }
            var order = (kindsOrder ?? new List<string>()).Where(counts.ContainsKey).Distinct().ToList();
            order.AddRange(seen.Where(k => !order.Contains(k)));
            return order.Select(k => (k, counts[k])).ToList();
        }

        // The count of one kind in a set
        public static int Count(MediaSet set, string kind) => (set?.Items ?? new List<MediaRecord>()).Count(r => KindOf(r) == kind);

        // The suggested range of a kind (MD-109); (0, int.MaxValue) for a kind with none
        public static (int Min, int Max) Range(string kind) => kind switch
        {
            MediaRecordKinds.Picture => (5, 30),
            MediaRecordKinds.Video => (0, 3),
            MediaRecordKinds.Audio => (0, 3),
            ThenNow => (0, 3),
            MediaRecordKinds.Animation => (0, 5),
            MediaRecordKinds.Model => (0, 1),
            MediaRecordKinds.Panorama => (0, 2),
            _ => (0, int.MaxValue),
        };

        // A kind's plural name for the author's warnings
        public static string Plural(string kind) => kind switch
        {
            MediaRecordKinds.Picture => "photos",
            MediaRecordKinds.Video => "videos",
            MediaRecordKinds.Audio => "audio clips",
            ThenNow => "then & now pictures",
            MediaRecordKinds.Animation => "animations",
            MediaRecordKinds.Model => "3D models",
            MediaRecordKinds.Panorama => "360° views",
            _ => kind ?? "",
        };

        // The warnings of a set (empty: within every range). A place with no media at all has no photo warning: it has no set yet
        public static List<string> Limits(MediaSet set)
        {
            var warnings = new List<string>();
            if ((set?.Items?.Count ?? 0) == 0) return warnings;
            foreach (string kind in new[] { MediaRecordKinds.Picture, MediaRecordKinds.Video, MediaRecordKinds.Audio, ThenNow,
                         MediaRecordKinds.Animation, MediaRecordKinds.Model, MediaRecordKinds.Panorama })
            {
                int n = Count(set, kind);
                var (min, max) = Range(kind);
                if (n < min) warnings.Add(Upper(Plural(kind)) + ": " + n + " (a place reads best with at least " + min + ").");
                else if (n > max) warnings.Add(Upper(Plural(kind)) + ": " + n + " (a place reads best with at most " + max + ").");
            }
            return warnings;
        }

        private static string Upper(string s) => string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }
}
