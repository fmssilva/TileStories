using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // A picture's named details (DC-212): picture file -> its media record -> a detail by id, and their names. The card's show targets
    // (d:<id>), the region drawer and the region picker read them here. A detail that is gone reads "x (missing)" (names never ids: x is
    // the name the caller still knows, e.g. the cue's word; else the id). In the Card because its one runtime reader is the card's
    // resolver; Media takes it when it builds its own (the data assembly holds no rules). Pure.
    public static class RegionLookupRule
    {
        public const string MissingSuffix = " (missing)";
        public const string RecordPrefix = "m_";

        // The record of a picture (its stored path, as a block field holds it), or null
        public static MediaRecord RecordOf(IReadOnlyList<MediaRecord> media, string file)
        {
            string key = Key(file);
            if (key == "" || media == null) return null;
            return media.FirstOrDefault(r => r != null && Key(r.file) == key);
        }

        // A picture's details, in their drawn order (none: an empty list)
        public static IReadOnlyList<MediaRegion> RegionsOf(IReadOnlyList<MediaRecord> media, string file) =>
            (IReadOnlyList<MediaRegion>)RecordOf(media, file)?.regions?.Where(r => r != null).ToList() ?? new List<MediaRegion>();

        // A picture's detail by id, or null
        public static MediaRegion Region(IReadOnlyList<MediaRecord> media, string file, string id) =>
            string.IsNullOrEmpty(id) ? null : RegionsOf(media, file).FirstOrDefault(r => r.id == id);

        // A detail's name at a language and audience; one with no words there: its first cell with words, else its id
        public static string Name(MediaRegion region, WordAt at)
        {
            if (region == null) return "";
            string name = at.Of(region.name);
            if (string.IsNullOrWhiteSpace(name)) name = WordAt.Author.Of(region.name);
            return string.IsNullOrWhiteSpace(name) ? region.id : name;
        }

        // A detail's name, or "<known> (missing)" when the picture has no detail of that id (known: the name the caller still has)
        public static string NameOr(IReadOnlyList<MediaRecord> media, string file, string id, WordAt at, string known = null)
        {
            var region = Region(media, file, id);
            return region != null ? Name(region, at) : Missing(string.IsNullOrWhiteSpace(known) ? id : known);
        }

        public static string Missing(string name) => (name ?? "") + MissingSuffix;

        // A new record's id for a picture first given a detail on `place`: "m_<place>_<n>", n one more than any record of that place
        // (records are never deleted, so an id is never given twice)
        public static string NewRecordId(IReadOnlyList<MediaRecord> media, string place)
        {
            string prefix = RecordPrefix + (place ?? "") + "_";
            int n = 0;
            foreach (var r in media ?? new List<MediaRecord>())
                if (r?.id != null && r.id.StartsWith(prefix) && int.TryParse(r.id.Substring(prefix.Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out int k))
                    n = System.Math.Max(n, k);
            return prefix + (n + 1).ToString(CultureInfo.InvariantCulture);
        }

        // The show target of a detail of picture `item` of a block: poi:<place>/b:<block>/m:<item>/d:<id>
        public static string Path(string place, string block, int item, string id) =>
            ShowTarget.Child(ShowTarget.Child(ShowTarget.Child(ShowTarget.Child("", ShowTarget.Place, place), ShowTarget.Block, block),
                ShowTarget.Media, item.ToString(CultureInfo.InvariantCulture)), ShowTarget.Detail, id);

        // A stored path as a match key: trimmed, forward slashes
        public static string Key(string file) => (file ?? "").Trim().Replace('\\', '/');
    }
}
