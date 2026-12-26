// The place_in_ar block's words and when its model goes.
// _3.1 step 10B.1: the block's anchor and scale values (BuiltInBlocks.Ar, the Editor) and RemovesOnSelection; where the model stands is the world container's since U-MD-3D-WORLD (Object3DRule, Object3DContent; ArPlacementService.SizeOf maps the scale).
// Pure.
namespace TileStories.Card
{
    public static class ArPlacementRule
    {
        public const string AnchorPoiOnWall = "poi_on_wall";
        public const string AnchorSurface = "surface";
        public const string ScaleRealSize = "real_size";
        public const string ScaleHeightCm = "height_cm";
        public const string ScaleMarkerMultiple = "marker_multiple";

        public static bool RemovesOnSelection(string placedPoiId, string selectedPoiId, bool keepOnSwitch) =>
            !keepOnSwitch && placedPoiId != null && placedPoiId != selectedPoiId;
    }
}
