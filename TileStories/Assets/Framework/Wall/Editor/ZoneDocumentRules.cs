// The zone family's data checks and the place facts the zone rules read
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The zone family's rules for the wall data validator: WallZoneRule.Problems over the wall's zones and places (a zone with no id,
    // kind, band or box, outside the wall, sections that overlap, a place in no section), each a warning naming the zone or place.
    public sealed class ZoneDocumentRules : IWallDocumentRules
    {
        public string Family => WallRegistrations.Zones.Id;

        public void Validate(WallDocumentSet documents, ValidationMoment moment, List<WallDataFinding> findings)
        {
            foreach (string p in Problems(documents)) findings.Add(new WallDataFinding(false, WallRegistrations.Zones.Path, p));
        }

        // 9.2's zones line: every zone or place the zone rules name
        [PublishCheck("places.a-zone.a-section")]
        public static PublishCheckResult Check(WallDocumentSet documents) => new PublishCheckResult(Problems(documents));

        // What the zone rules say of the wall's zones and places (empty for a wall with no zones)
        public static List<string> Problems(WallDocumentSet documents)
        {
            var zones = documents.Items(WallRegistrations.Zones);
            if (zones.Count == 0) return new List<string>();
            var units = new WallUnits(documents.Config?.plane);
            return WallZoneRule.Problems(zones, ZonePlaces.Facts(documents.Config, units), units);
        }
    }

    // The places as the section and zone rules read them (WallPlaceFacts), from the wall's config: each place's wall x and y in wall
    // units, whether it has a card, and its name as the Editor's list shows it ("3. North tower").
    //   - A plane wall's place stands on its plane: its position's x is metres from the wall's left end, its y metres up from the
    //     wall's top edge (so -y down), both through the plane's cm per unit. A wall with no plane (a room) has no wall x: none.
    public static class ZonePlaces
    {
        public static List<WallPlaceFacts> Facts(WallConfigData config, WallUnits units)
        {
            var pois = config?.pois ?? new List<POIData>();
            if (units == null || units.Width <= 0) return new List<WallPlaceFacts>();
            return pois.Where(p => p != null).Select(p => new WallPlaceFacts(p.id, units.ToUnits((p.position?.x ?? 0f) * 100.0),
                units.ToUnits(-(p.position?.y ?? 0f) * 100.0), p.card?.blocks?.Count > 0, p.soon, EditorNames.Poi(pois, p))).ToList();
        }
    }
}
