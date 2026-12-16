using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The item page's list (MD-111; the list = the item bar's, MD-247, «3 of 12»), pure.
    //   - ListFor: opened from the gallery = the gallery's list with its filter (kind, period, order: GalleryFilterRule, the one filter); from
    //     anywhere else (a block, the guide, On tap, the wall) = All. The list is record ids; an implicit record (no id yet) is listed by its file.
    //   - Next: a step along the list, clamped at both ends (no wrap: no line asks for one).
    public static class CarouselRule
    {
        // A record's key in a list: its id, else its file (an implicit record, MD-302)
        public static string KeyOf(MediaRecord r) => r == null ? "" : !string.IsNullOrEmpty(r.id) ? r.id : RegionLookupRule.Key(r.file);

        // The kind-only filter (a kind; "" = All)
        public static List<string> ListFor(MediaSet set, string filterKind, bool fromGallery) =>
            ListFor(set, new GalleryFilter { Kind = filterKind ?? "" }, fromGallery, null, 0);

        // The gallery's whole filter (kind, period, order), through the one GalleryFilterRule; from anywhere but a gallery = All, in the set's order
        public static List<string> ListFor(MediaSet set, GalleryFilter filter, bool fromGallery, TimeRule time, int nowYear) =>
            GalleryFilterRule.Apply(set, fromGallery ? filter : null, time, nowYear).Select(KeyOf).ToList();

        // The item `step` places from `item` (clamped); an item not in the list: the first
        public static string Next(IReadOnlyList<string> list, string item, int step)
        {
            if (list == null || list.Count == 0) return "";
            int at = IndexOf(list, item);
            return at < 0 ? list[0] : list[ItemBarRule.Next(at, list.Count, step)];
        }

        // «n of N» position, 1-based (0 when the item is not in the list)
        public static int Position(IReadOnlyList<string> list, string item) => ItemBarRule.Position(IndexOf(list, item), list?.Count ?? 0);

        private static int IndexOf(IReadOnlyList<string> list, string item)
        {
            for (int i = 0; i < (list?.Count ?? 0); i++) if (list[i] == item) return i;
            return -1;
        }
    }
}
