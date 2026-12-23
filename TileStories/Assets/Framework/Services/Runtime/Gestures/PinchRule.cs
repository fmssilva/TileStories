// A two-finger gesture's size and move, and the double tap, pure.
// The wall panel's pinch (the Lab's wall-panel.js wpGestures; plan WC, PinchRule): the size follows the fingers' spread from the
// gesture's start, inside its limits; the move follows the fingers' middle; a second tap inside DoubleTapSeconds is a double tap.
using System;

namespace TileStories.Services
{
    public static class PinchRule
    {
        public const double DoubleTapSeconds = 0.32;

        public static double Zoom(double z0, double span0, double span, double min, double max) =>
            span0 <= 0 ? z0 : Math.Max(min, Math.Min(max, z0 * span / span0));

        public static (double dx, double dy) Move(double dx0, double dy0, double x0, double y0, double x, double y) =>
            (dx0 + x - x0, dy0 + y - y0);

        public static bool DoubleTap(double last, double now) => last >= 0 && now - last < DoubleTapSeconds;
    }
}
