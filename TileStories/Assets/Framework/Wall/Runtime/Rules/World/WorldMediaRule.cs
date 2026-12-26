// How a media sits in the world: verb and spot.
// MD-196/216/250: Fit on its w: spot = Snap; Float near the place (no aids); Pass along a path; Over on the snapped piece. "" = auto: Snap with a spot, else Float.
// Pure: group.Lay asks it; a Snap without a spot floats. WidthM: width_cm (≤ 0 = ArrangeShares.DefaultCm); Framed: frame on/off, "" = by kind (picture, video on; 3D off); Takes (U-MD10): an item page lays its item when the record has a verb and a kind the world draws (picture, video, animation, 3D since U-MD-3D-WORLD; 360, audio not yet); Importance (U-MD11): a Best-of record is 1, else 0 (none); Floated (U-MD11): a second Fit on a taken spot floats near it.
using TileStories.Data;

namespace TileStories.Wall
{
    public static class WorldMediaRule
    {
        public const string SpotPrefix = "w:";

        public static string Spot(MediaWorld world)
        {
            string w = world?.w?.Trim() ?? "";
            if (w.StartsWith(SpotPrefix)) w = w.Substring(SpotPrefix.Length);
            return w.Length > 0 ? w : null;
        }

        public static string Address(string placeId) => string.IsNullOrEmpty(placeId) ? "" : SpotPrefix + placeId;

        public static WorldVerb Verb(MediaWorld world)
        {
            bool spot = Spot(world) != null;
            return (world?.verb ?? "") switch
            {
                MediaWorldVerbs.Float => WorldVerb.Float,
                MediaWorldVerbs.Pass => WorldVerb.Pass,
                MediaWorldVerbs.Over => WorldVerb.Overlay,
                _ => spot ? WorldVerb.Snap : WorldVerb.Float,
            };
        }

        public static bool Aided(WorldVerb verb) => verb == WorldVerb.Snap;

        public static MediaWorld Floated(MediaWorld world) => new MediaWorld
        {
            verb = MediaWorldVerbs.Float, w = world?.w ?? "", width_cm = world?.width_cm ?? -1f, frame = world?.frame ?? "",
        };

        public static float WidthM(MediaWorld world) => (float)((world != null && world.width_cm > 0 ? world.width_cm : ArrangeShares.DefaultCm) / 100.0);

        public static bool Takes(MediaRecord record) => !string.IsNullOrEmpty(record?.world?.verb)
            && (record.kind == MediaRecordKinds.Picture || record.kind == MediaRecordKinds.Video || record.kind == MediaRecordKinds.Animation || record.kind == MediaRecordKinds.Model);

        public static int Importance(MediaRecord record) => record != null && record.highlight ? 1 : 0;

        public static bool Framed(MediaWorld world, bool model) => (world?.frame ?? "") switch
        {
            MediaFrames.On => true,
            MediaFrames.Off => false,
            _ => !model,
        };
    }
}
