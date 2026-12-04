// 9.2's readiness report: per section, how many places have a card and a guide script
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The readiness report (9.2 Content > The readiness report, publish.content.the-readiness-report): per section of the wall, its
    // places, those with a card (a block at least) and those with a guide script (a written tour with steps, or the tour made from
    // its card). Pure: reads the config and the zones, stores nothing; warns only.
    //   - The sections are the zones' (WallSectionRule.Sections), each place in the one its wall x lies in (ZonePlaces); places in no
    //     section come last as "Outside the sections". A wall with no sections (a room, or no cut yet) is one line: "The whole wall".
    //   - Alt text and credits are counted by 9.4 Media and rights when its checks are built: not here.
    public static class ContentReadinessRule
    {
        public const string WholeWall = "The whole wall", Outside = "Outside the sections";

        // One section's counts
        public sealed class Section
        {
            public string Name;
            public int Places, WithCard, WithGuideScript;
        }

        public static List<Section> Sections(WallConfigData config, IReadOnlyList<ZoneData> zones)
        {
            var pois = (config?.pois ?? new List<POIData>()).Where(p => p != null).ToList();
            var units = new WallUnits(config?.plane);
            var sections = WallSectionRule.Sections(zones ?? new List<ZoneData>());
            var facts = ZonePlaces.Facts(config, units).ToDictionary(f => f.Id, f => f);
            if (sections.Count == 0 || facts.Count == 0) return new List<Section> { Count(WholeWall, pois) };

            var result = sections.Select(s => Count(PlaceText.Editor(s.Zone.name) is var n && n.Length > 0 ? n : s.Id,
                pois.Where(p => facts.TryGetValue(p.id ?? "", out var f) && WallSectionRule.SectionOf(f.X, sections) == s))).ToList();
            var outside = pois.Where(p => !facts.TryGetValue(p.id ?? "", out var f) || WallSectionRule.SectionOf(f.X, sections) == null).ToList();
            if (outside.Count > 0) result.Add(Count(Outside, outside));
            return result;
        }

        // Whether a place has a card: one block at least
        public static bool HasCard(POIData poi) => poi?.card?.blocks?.Count > 0;

        // Whether a place has a guide script: its written tour's steps, or the tour made from its card (the default) with a card
        public static bool HasGuideScript(POIData poi) =>
            poi?.tour?.source == "written" ? poi.tour.steps?.Count > 0 : HasCard(poi);

        private static Section Count(string name, IEnumerable<POIData> pois)
        {
            var list = pois.ToList();
            return new Section { Name = name, Places = list.Count, WithCard = list.Count(HasCard), WithGuideScript = list.Count(HasGuideScript) };
        }
    }
}
