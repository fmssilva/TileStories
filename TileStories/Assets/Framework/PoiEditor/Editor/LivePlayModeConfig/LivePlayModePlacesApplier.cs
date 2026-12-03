// Live Play Mode updates for the wall's places themselves: which places exist and where they stand
using System.Globalization;
using System.Text;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // A place added, moved or removed in the POI Editor (or brought back by its Undo) reaches the running wall: WallSession.ReconcilePlaces
    // makes a new place's marker, moves a moved one's, destroys a gone one's. It runs before the marker, level and facing appliers so a
    // new place's marker exists when they re-apply. Every other field of a place stays its own domain's.
    public class LivePlayModePlacesApplier : ILivePlayModeApplier
    {
        public string Name => "places";
        public int Order => 25;
        // The wall documents this domain reads (WallDataFileMap families): a place's file, and the wall's own (its place order)
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { "place", "wall" };

        // Each place's id and position, in order
        public string Fingerprint(WallConfigData config)
        {
            var sb = new StringBuilder();
            if (config.pois != null)
                foreach (var poi in config.pois)
                {
                    if (poi == null) continue;
                    var p = poi.position;
                    sb.Append(poi.id).Append('@');
                    if (p != null)
                        sb.Append(p.x.ToString("R", CultureInfo.InvariantCulture)).Append(',').Append(p.y.ToString("R", CultureInfo.InvariantCulture))
                          .Append(',').Append(p.z.ToString("R", CultureInfo.InvariantCulture));
                    sb.Append('|');
                }
            return sb.ToString();
        }

        // Hand the running wall its own copy so it can never mutate the authoring config
        public void Apply(WallSession session, WallConfigData configCopy) => session.ReconcilePlaces(configCopy.pois);
    }
}
