// 3.1.2 The wall's scale: the wall's plane, its measured length and the Verified switch
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Places > 3.1.2 Tracking > The wall's scale (wall.json `plane`, WallPlaneData): the developed wall's length and height in wall
    // units, how many cm a unit is, the length measured on site and Verified. Until Verified no distance is shown to a visitor
    // (WallUnits.ShownMetres); the passive line says what a visitor sees now. A wall that is a room keeps the plane empty (length 0).
    public static class WallScaleRow
    {
        [EditorRow("places.the-wall.tracking.the-wall-s-scale")]
        public static void Draw(EditorPartContext ctx, EditorIndex.Row row)
        {
            var config = ctx.Documents?.Config;
            if (config == null) return;
            var plane = config.plane ??= new WallPlaneData();
            plane.w = Positive(POIEditorToolWindow.DrawScalarField("Length (wall units)", plane.w,
                "The developed wall's length in its own units (positions, regions and zones use them); 0 = a room, no plane.", 0f));
            plane.h = Positive(POIEditorToolWindow.DrawScalarField("Height (wall units)", plane.h, "The wall's height in its units, top to foot."));
            plane.cm_per_unit = Positive(POIEditorToolWindow.DrawScalarField("Cm per unit", plane.cm_per_unit, "How many cm one wall unit is (1 when the units are cm)."));
            plane.measured_m = Positive(POIEditorToolWindow.DrawScalarField("Measured length (m)", plane.measured_m,
                "The wall's length measured on site; 0 = not measured (the plane's own length is used)."));
            plane.scale_verified = POIEditorToolWindow.DrawToggleField("Verified", plane.scale_verified,
                "Verified once the length is measured on the wall: only then do the routes and the pointer show distances.");
            EditorRowDrawers.Passive(row, Shown(plane));
        }

        // What a visitor sees of the wall's length now: "Not verified: no distance is shown (photo 23.9 m)" or "Verified: 22.5 m"
        public static string Shown(WallPlaneData plane)
        {
            var units = new WallUnits(plane);
            if (units.Width <= 0) return "No plane: a room, no distances";
            var shown = units.ShownMetres(0, units.Width);
            return shown.HasValue ? "Verified: " + shown.Value.ToString("0.0") + " m" : "Not verified: no distance is shown (photo " + units.PhotoLengthM.ToString("0.0") + " m)";
        }

        // 9.1 Setup's line: a plane wall whose scale is not verified yet
        [PublishCheck("places.the-wall.tracking.the-wall-s-scale")]
        public static PublishCheckResult Check(WallDocumentSet documents)
        {
            var plane = documents.Config?.plane;
            return new PublishCheckResult(plane != null && plane.w > 0 && !plane.scale_verified ? new[] { "The wall's scale: not verified, no distance is shown" } : null);
        }

        private static float Positive(float value) => value < 0f ? 0f : value;
    }
}
