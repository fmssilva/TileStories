// The wall's points that open something gone, and what links to a record: 5.1's warning, «Linked from» and 9.6's «Broken links»
using System.Collections.Generic;
using System.Linq;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Points & links, read for the Editor (MD-404, 412, 427, 430, 442, 443), by name and never by id:
    //   - Broken: every point (or 3D part) whose opens does not resolve whole, read under its record's home (MediaRecordRows.HomeOf: the
    //     first place whose set holds it); LinkCheckRule + the data-only registry (the 7.5 table's: no card on screen). The row's ⚠ and
    //     9.6's line read this one list. Nothing blocks.
    //   - LinkedFrom: the points of the wall that open a record or one of its points (BacklinkRule, resolved on the same registry; a node
    //     whose Asset is the record's file).
    // Words never carry an id: the nearest is the name of the deepest place that exists.
    public static class MediaPointChecks
    {
        public const string NeedsAPlace = "needs a place: put this media in a place's set (3.3.4)";
        public const string Gone = "opens something that is no longer there";
        public const string NoPlace = "No place";

        // One broken point: its record, the point's number in the record's table (0: a 3D part, no number) and its title, the words why
        public readonly struct BrokenLink
        {
            public readonly MediaRecord Record;
            public readonly string PointId, Title, Words;
            public BrokenLink(MediaRecord record, string pointId, string title, string words) { Record = record; PointId = pointId; Title = title; Words = words; }
        }

        // One point that links here: its record and the point's table title ("2. Look up")
        public readonly struct Source
        {
            public readonly MediaRecord Record;
            public readonly string PointId, Title;
            public Source(MediaRecord record, string pointId, string title) { Record = record; PointId = pointId; Title = title; }
        }

        // The wall's targets from its data alone (the same registry as the 7.5 table)
        public static ShowTargetRegistry RegistryOf(WallDocumentSet docs, IReadOnlyList<MediaRecord> records) =>
            AppShowTargets.Build(() => docs?.Config?.pois, () => docs?.Config?.card_settings, () => records);

        public static List<BrokenLink> Broken(WallDocumentSet docs)
        {
            var list = new List<BrokenLink>();
            if (docs?.Config == null) return list;
            var records = docs.Items(WallRegistrations.Media);
            var registry = RegistryOf(docs, records);
            var byId = records.Where(r => r != null && !string.IsNullOrEmpty(r.id)).GroupBy(r => r.id).ToDictionary(g => g.Key, g => g.First());
            foreach (var b in LinkCheckRule.Broken(records, r => MediaRecordRows.HomeOf(docs, r), registry.Nearest))
            {
                if (!byId.TryGetValue(b.Record, out var record)) continue;
                string opens = MediaPointRule.Links(record).FirstOrDefault(l => l.Point == b.Point).Opens ?? "";
                list.Add(new BrokenLink(record, b.Point, TitleOf(record, b.Point), Words(opens, b.Nearest)));
            }
            return list;
        }

        // Why a link is broken, by name: a relative one with no place, else what is no longer there and the nearest that exists
        public static string Words(string opens, ShowNearest nearest)
        {
            var segments = ShowTarget.Parse(opens);
            bool relative = segments != null && segments.Count > 0 && !ShowTarget.IsRoot(segments[0].Prefix);
            if (relative && (nearest == null || nearest.Found.Count == 0)) return NeedsAPlace;
            string deepest = nearest?.Deepest?.Name;
            return string.IsNullOrWhiteSpace(deepest) ? Gone : Gone + "; the nearest is " + deepest;
        }

        // A point's title as the table shows it («2. The bell»: its place in the record's points), a 3D part by its name
        public static string TitleOf(MediaRecord record, string pointId)
        {
            var all = MediaPointRule.All(record);
            int at = all.FindIndex(x => x.Point.id == pointId);
            if (at >= 0) return RegionDrawer.Title(all[at].Point, at);
            var part = record?.model?.parts?.FirstOrDefault(p => p != null && p.id == pointId);
            string name = part == null ? "" : PlaceText.Editor(part.name);
            return string.IsNullOrWhiteSpace(name) ? "a part" : name;
        }

        // 9.6: «<place> · <media> › <n. point>: <words>» for each broken link; «No place» when no set holds the media
        [PublishCheck("library.all-media.points-and-links")]
        public static PublishCheckResult BrokenLinks(WallDocumentSet documents)
        {
            if (documents?.Config == null) return new PublishCheckResult();
            return new PublishCheckResult(Broken(documents).Select(b =>
            {
                var home = MediaRecordRows.PlacesOf(documents, b.Record).FirstOrDefault();
                return (home == null ? NoPlace : MediaRecordRows.PlaceName(home)) + " · " + MediaEditorWords.Title(b.Record) + " › " + b.Title + ": " + b.Words;
            }));
        }

        // The points that open this record or one of its points (never stored: computed each draw)
        public static List<Source> LinkedFrom(WallDocumentSet docs, MediaRecord r)
        {
            var found = new List<Source>();
            if (docs?.Config == null || r == null || string.IsNullOrEmpty(r.file)) return found;
            var records = docs.Items(WallRegistrations.Media);
            var registry = RegistryOf(docs, records);
            string file = RegionLookupRule.Key(r.file);
            var byId = records.Where(x => x != null && !string.IsNullOrEmpty(x.id)).GroupBy(x => x.id).ToDictionary(g => g.Key, g => g.First());
            foreach (var link in BacklinkRule.Of(records, x => MediaRecordRows.HomeOf(docs, x), ShowTarget.Absolute))
            {
                var nodes = registry.Resolve(link.Key, "");
                if (nodes == null || !nodes.Any(n => n.Asset == file)) continue;
                foreach (var (recordId, pointId) in link.Value)
                    if (byId.TryGetValue(recordId, out var source) && !found.Any(f => f.Record == source && f.PointId == pointId))
                        found.Add(new Source(source, pointId, TitleOf(source, pointId)));
            }
            return found;
        }
    }
}
