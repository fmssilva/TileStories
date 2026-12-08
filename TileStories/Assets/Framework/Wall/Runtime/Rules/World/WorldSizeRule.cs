using System;

namespace TileStories.Wall
{
    // How big a piece is on the screen: its real size on the wall (cm) at the visitor's distance and the camera's field of view, then
    // the class's limits (the Lab's src/world/world.js worldSizeFrac, worldSizePx, wpScale; V9 section 2; Unity WorldSizeRule, with the
    // WallPanelSizeRule's design scale). 60 cm at 1 m take 48 % of the screen's width; the panel's limits are 20-60 %, so it is 60 % at
    // 0.8 m and under, 32 % at 1.5 m, 20 % from 2.4 m.
    // A panel that opens by the screen (WP-118..121, study WC-S1 model C): opens OpenCm wide on the screen (cm from the app's dp: 1 dp =
    // 1/160 inch, AppFormatHost), inside its limits (% of the short side) and never taller than the band; then follows walking at Follow:
    // size = opened x (S0/S)^Follow (S the wall's width seen, S0 at the opening), limited again. Calm (SizeCalm): a dead zone of 10 %,
    // ~0.3 s smoothing, Reduce Motion changes only when the visitor stops. The visitor's pinch on top: between the touch floor and PinchMax.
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

        // A class's size on a screen W px wide at d metres, its own cm: its limits (% of the short side; null: the width) applied
        public static double Px(WorldClassEntry c, double d, double screenW, double fovDeg = FovDeg, double? shortSide = null) =>
            PxForCm(c, c.Cm ?? 0, d, screenW, fovDeg, shortSide);

        // The same for a piece that brings its own cm (a marker's level size, the Lab's size_cm), under the class's limits
        public static double PxForCm(WorldClassEntry c, double cm, double d, double screenW, double fovDeg = FovDeg, double? shortSide = null) =>
            Limit(c, Frac(cm, d, fovDeg) * screenW, shortSide ?? screenW);

        // dp (the screen UI's points) per cm on the screen: 160 dp an inch
        public const double DpPerCm = 160 / 2.54;

        // cm on the screen in dp
        public static double OpenPt(double cm) => cm * DpPerCm;

        // A width under a class's limits on a screen with this short side (its max, then its min: the min wins when they cross)
        public static double Limit(WorldClassEntry c, double pt, double shortSide)
        {
            if (c.Max.HasValue) pt = Math.Min(pt, c.Max.Value.Px(shortSide));
            if (c.Min.HasValue) pt = Math.Max(pt, c.Min.Value.Px(shortSide));
            return pt;
        }

        // How much the size changes with the wall seen: (S0/S)^k (1 while either is unknown)
        public static double Follow(double s0, double s, double k) => s0 <= 0 || s <= 0 || k <= 0 ? 1 : Math.Pow(s0 / s, k);

        // A panel's automatic width (dp): opened at its cm under its limits, then followed and limited again
        public static double AutoPt(WorldClassEntry c, double shortSide, double s0, double s) =>
            Limit(c, Limit(c, OpenPt(c.OpenCm ?? 0), shortSide) * Follow(s0, s, c.Follow), shortSide);

        // The visitor's pinch kept so the width lands between the touch floor and the most (w: the width before the pinch); the floor wins
        public static double PinchZoom(double zoom, double w, double floorPt, double mostPt)
        {
            if (w <= 0) return zoom;
            double z = Math.Min(zoom, mostPt / w);
            return Math.Max(z, Math.Min(1, floorPt / w));
        }

        // The one scale of a panel's content: its width on the screen over the design width
        public static double DesignScale(double panelPx) => panelPx / DesignWidth;
    }

    // The follow's calm (WP-119): the wall's width seen held inside a 10 % dead zone, smoothed over ~0.3 s; when the visitor stands still
    // (S steady within 1 % for StillS) it settles on S exactly. Reduce Motion: S changes only when the visitor stops, at once
    public sealed class SizeCalm
    {
        public const double DeadZone = 0.10;
        public const double TauS = 0.3;
        public const double StillS = 0.4;
        public const double StillShare = 0.01;

        // The S the size reads now, the S it moves toward, the last raw S and how long it has been steady
        public double Shown { get; private set; }
        public double Held { get; private set; }
        private double _last, _still;

        public void Reset(double s) => Shown = Held = _last = s;

        public double Step(double s, double dt, bool reduceMotion)
        {
            if (s <= 0) return Shown;
            if (Held <= 0) { Reset(s); return Shown; }
            _still = Math.Abs(s / _last - 1) <= StillShare ? _still + dt : 0;
            _last = s;
            bool still = _still >= StillS, outside = Math.Abs(s / Held - 1) > DeadZone;
            if (reduceMotion)
            {
                if (still && Math.Abs(s / Held - 1) > StillShare) Held = Shown = s;
                return Shown;
            }
            if (outside || (still && Math.Abs(s / Held - 1) > StillShare)) Held = s;
            Shown += (Held - Shown) * (1 - Math.Exp(-Math.Max(0, dt) / TauS));
            return Shown;
        }
    }
}
