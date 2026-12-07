using System;

namespace TileStories.Services
{
    // A two-finger gesture's size and move, and the double tap, pure.
    // The wall panel's pinch (the Lab's wall-panel.js wpGestures; plan WC, PinchRule): the size follows the fingers' spread from the
    // gesture's start, inside its limits; the move follows the fingers' middle; a second tap inside DoubleTapSeconds is a double tap.
    // The panel's only for now: ARZoomMath's pinch and ZoomPanRule's zoom about a point join it later (WC W8, the developer's OK first).
    public static class PinchRule
    {
        // Two taps closer than this are a double tap (the Lab's 320 ms)
        public const double DoubleTapSeconds = 0.32;

        // The size after the fingers spread from span0 to span (px), from z0 at the start, kept inside min..max
        public static double Zoom(double z0, double span0, double span, double min, double max) =>
            span0 <= 0 ? z0 : Math.Max(min, Math.Min(max, z0 * span / span0));

        // The move after the fingers' middle went from (x0, y0) to (x, y), from (dx0, dy0) at the start
        public static (double dx, double dy) Move(double dx0, double dy0, double x0, double y0, double x, double y) =>
            (dx0 + x - x0, dy0 + y - y0);

        // A tap at `now` (s) is the second of a double tap when the last one fell at `last` (s; negative: none)
        public static bool DoubleTap(double last, double now) => last >= 0 && now - last < DoubleTapSeconds;
    }
}
