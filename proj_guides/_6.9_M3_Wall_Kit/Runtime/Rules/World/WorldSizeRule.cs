using System;

namespace TileStories.Wall
{
    // How big a piece is on the screen: its real size on the wall (cm) at the visitor's distance and the camera's field of view, then
    // the class's limits (the Lab's src/world/world.js worldSizeFrac, worldSizePx, wpScale; V9 section 2; Unity WorldSizeRule, with the
    // WallPanelSizeRule's design scale). 60 cm at 1 m take 48 % of the screen's width; the panel's limits are 20-60 %, so it is 60 % at
    // 0.8 m and under, 32 % at 1.5 m, 20 % from 2.4 m.
    public static class WorldSizeRule
    {
        // The camera's horizontal field of view the size assumes (a phone's main camera, deg; Unity: the AR camera's own)
        public const double FovDeg = 64;

        // The width every panel content is drawn at (the phone card's, V1f4; the V9 study had 240)
        public const double DesignWidth = 390;

        // The shared minimum of a touch target on the screen (px): a marker never gets smaller, whatever its level's cm
        public const double MinMarkerPx = 44;

        // The share of the screen's width cm on the real wall take at d metres (0.05 m at the nearest)
        public static double Frac(double cm, double d, double fovDeg = FovDeg) =>
            cm / 100 / (Math.Max(0.05, d) * 2 * Math.Tan(fovDeg / 2 * Math.PI / 180));

        // A class's size on a screen W px wide at d metres, its own cm: its max applied, then its min (the min wins when they cross)
        public static double Px(WorldClassEntry c, double d, double screenW, double fovDeg = FovDeg) => PxForCm(c, c.Cm ?? 0, d, screenW, fovDeg);

        // The same for a piece that brings its own cm (a marker's level size, the Lab's size_cm), under the class's limits
        public static double PxForCm(WorldClassEntry c, double cm, double d, double screenW, double fovDeg = FovDeg)
        {
            double px = Frac(cm, d, fovDeg) * screenW;
            if (c.Max.HasValue) px = Math.Min(px, c.Max.Value.Px(screenW));
            if (c.Min.HasValue) px = Math.Max(px, c.Min.Value.Px(screenW));
            return px;
        }

        // The one scale of a panel's content: its width on the screen over the design width
        public static double DesignScale(double panelPx) => panelPx / DesignWidth;
    }
}
