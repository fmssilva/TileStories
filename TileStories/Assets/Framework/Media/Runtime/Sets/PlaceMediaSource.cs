using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // A place's media set (MD-302, 363; Editor 3.3.4), read, never copied:
    //   - explicit (places/<id>.json > media.items): the record ids in the author's order; an id with no record is left out (the Editor
    //     warns, the visitor never sees a gap); a repeated id once;
    //   - implicit (no items): the files the card shows, in the card's shown order (handed in: CardMediaFilesRule through
    //     MediaService.FilesOf), each matched to its record by file; a file with no record gets a record in memory only (id "", its kind
    //     from the file's field), never written; a file met twice stays once (the first).
    public static class PlaceMediaSource
    {
        public static MediaSet Set(POIData place, IReadOnlyList<MediaRecord> records, IReadOnlyList<MediaFile> files)
        {
            var items = new List<MediaRecord>();
            var ids = place?.media?.items;
            if (ids != null && ids.Count > 0)
            {
                foreach (string id in ids.Distinct())
                {
                    var r = records?.FirstOrDefault(x => x != null && !string.IsNullOrEmpty(id) && x.id == id);
                    if (r != null) items.Add(r);
                }
            }
            else
            {
                var seen = new HashSet<string>();
                foreach (var f in files ?? new List<MediaFile>())
                {
                    string key = RegionLookupRule.Key(f.File);
                    if (key == "" || !seen.Add(key)) continue;
                    items.Add(RegionLookupRule.RecordOf(records, f.File) ?? new MediaRecord { id = "", kind = f.Kind, file = key });
                }
            }
            return new MediaSet(MediaSet.PlacePrefix + (place?.id ?? ""), items);
        }

        // The explicit ids that name no record (for the Editor's warning)
        public static List<string> Unknown(POIData place, IReadOnlyList<MediaRecord> records) =>
            (place?.media?.items ?? new List<string>()).Where(id => records == null || !records.Any(r => r != null && r.id == id)).Distinct().ToList();

        // Is the place's set its own (explicit) or the card's (implicit)?
        public static bool IsExplicit(POIData place) => (place?.media?.items?.Count ?? 0) > 0;
    }
}
