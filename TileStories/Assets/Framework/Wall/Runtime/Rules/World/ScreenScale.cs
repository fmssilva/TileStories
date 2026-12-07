using System;

namespace TileStories.Wall
{
    // The one conversion between the wall's centimetres, metres and the flat frame's px (the Lab's wall-panel.js wpReachPx, wpLineWidth,
    // world.js worldDistance; V9 section 4; Unity WallUnits + ScreenScale, so the /100f of MarkerView, ArPlacementRule and the demos, the
    // ReachPx and the lift's cm * pxPerCm are one place). WallCopyRule.Px stays: it is the texture's density, not the screen's.
    public static class ScreenScale
    {
        // The line's reach when its class has none (cm)
        public const double DefaultReachCm = 60;

        // The widest a line's core is ever drawn (px)
        public const double LineMaxPx = 6;

        public static double CmToM(double cm) => cm / 100;

        public static double MToCm(double m) => m * 100;

        // px per cm of the real wall in the flat frame: the plane's units per cm, the frame's width and the plane's width (units)
        public static double PxPerCm(double unitsPerCm, double frameW, double planeW) => unitsPerCm * frameW / planeW;

        public static double CmToPx(double cm, double pxPerCm) => cm * pxPerCm;

        public static double PxToCm(double px, double pxPerCm) => pxPerCm <= 0 ? 0 : px / pxPerCm;

        // The line's reach in px: Line at most (cm on the real wall; none or 0 reads as 60) at the frame's px per cm
        public static double ReachPx(double? lineCm, double pxPerCm) => (lineCm.HasValue && lineCm.Value > 0 ? lineCm.Value : DefaultReachCm) * pxPerCm;

        // The line's core width: cm on the real wall in px, at least min, at most 6
        public static double LineWidthPx(double cm, double minPx, double pxPerCm) => Math.Max(minPx, Math.Min(LineMaxPx, cm * pxPerCm));

        // The visitor's distance to the wall (m) as the camera sees it: where 1 cm of the wall is pxPerCm px on a screen W px wide (the
        // inverse of WorldSizeRule.Frac; the Lab's camera has no depth: its zoom stands in for walking closer)
        public static double DistanceM(double screenW, double pxPerCm, double fovDeg = WorldSizeRule.FovDeg) =>
            screenW / (pxPerCm * 100 * 2 * Math.Tan(fovDeg / 2 * Math.PI / 180));
    }
}
