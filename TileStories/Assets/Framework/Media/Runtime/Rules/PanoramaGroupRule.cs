using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // The views of one 360 group (MD-331, 405, 471), pure. A group is the author's free label (empty = none); its views are the set's
    // panoramas with the same label, by `order`, then by the set's own order. The words «views» and «n of count» are the app's (U-MD8b).
    public static class PanoramaGroupRule
    {
        // The views of the record's group, the record included; none when the record has no group
        public static List<MediaRecord> Views(MediaSet set, MediaRecord record)
        {
            string group = GroupOf(record);
            if (group == "" || set?.Items == null) return new List<MediaRecord>();
            return set.Items.Select((r, i) => (r, i))
                .Where(x => x.r != null && x.r.kind == MediaRecordKinds.Panorama && GroupOf(x.r) == group)
                .OrderBy(x => x.r.panorama.order).ThenBy(x => x.i)
                .Select(x => x.r).ToList();
        }

        // «{group} · n of count»: the group, the record's place (1-based) and the count; null when the record has no group or is not in its set
        public static (string Group, int N, int Count)? Label(MediaSet set, MediaRecord record)
        {
            var views = Views(set, record);
            int at = views.IndexOf(record);
            return at < 0 ? ((string, int, int)?)null : (GroupOf(record), at + 1, views.Count);
        }

        // The point opens another view of the same group (the path shape, MD-405: an arrow and the view's name)
        public static bool IsPath(MediaPoint point, MediaSet set, MediaRecord record)
        {
            var segments = ShowTarget.Parse((point?.opens ?? "").Trim());
            if (segments == null || segments.Count != 1 || segments[0].Prefix != ShowTarget.Media) return false;
            string id = segments[0].Id;
            return id != record?.id && Views(set, record).Any(v => v.id == id);
        }

        private static string GroupOf(MediaRecord r) => r?.panorama == null ? "" : WordAt.Author.Of(r.panorama.group).Trim();
    }
}
