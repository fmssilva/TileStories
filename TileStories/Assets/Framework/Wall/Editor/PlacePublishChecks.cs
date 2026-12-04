// 9.2's place lines: places with no name in a wall language, places whose level is gone
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The places' checks Tab 9 lists (their home rows in 3.3.1 Identity), each thing named as the Places list shows it.
    public static class PlacePublishChecks
    {
        // Name and summary: each place with no name in one of the wall's languages ("3. Lamp: no name in PT")
        [PublishCheck("places.a-poi.identity.name-and-summary")]
        public static PublishCheckResult Names(WallDocumentSet documents)
        {
            var pois = documents.Config?.pois ?? new List<POIData>();
            var languages = WallLanguageRule.Codes(documents.Config?.langs);
            return new PublishCheckResult(pois.Where(p => p != null)
                .Select(p => (Poi: p, Missing: WallDataValidator.NameMissingIn(p, languages)))
                .Where(x => x.Missing.Count > 0)
                .Select(x => EditorNames.Poi(pois, x.Poi) + ": no name in " + string.Join(", ", x.Missing.Select(l => l.ToUpperInvariant()))));
        }

        // What it is (its level): each place whose level the wall no longer has; it shows the default level ("3. Lamp: level hero
        // (missing), the default level shows")
        [PublishCheck("places.a-poi.identity.what-it-is")]
        public static PublishCheckResult Levels(WallDocumentSet documents)
        {
            var pois = documents.Config?.pois ?? new List<POIData>();
            var levels = new HashSet<string>((documents.Config?.hierarchy_levels ?? new List<HierarchyLevelEntry>()).Where(l => l != null).Select(l => l.key));
            return new PublishCheckResult(pois.Where(p => p != null && !string.IsNullOrEmpty(p.hierarchy_level_key) && !levels.Contains(p.hierarchy_level_key))
                .Select(p => EditorNames.Poi(pois, p) + ": level " + p.hierarchy_level_key + " (missing), the default level shows"));
        }
    }
}
