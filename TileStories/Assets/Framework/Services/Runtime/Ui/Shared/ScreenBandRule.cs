using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // A rectangle on the screen (px, the phone's frame): left, top, width, height
    public readonly struct ScreenRect
    {
        public readonly double L;
        public readonly double T;
        public readonly double W;
        public readonly double H;

        public ScreenRect(double l, double t, double w, double h)
        {
            L = l;
            T = t;
            W = w;
            H = h;
        }

        public double Right => L + W;
        public double Bottom => T + H;
    }

    // The notch's margins (SafeAreaHelper's numbers, px): the band keeps this far in from each screen edge, on top of its margin
    public readonly struct ScreenInsets
    {
        public readonly double Left;
        public readonly double Top;
        public readonly double Right;
        public readonly double Bottom;

        public ScreenInsets(double left, double top, double right, double bottom)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
        }
    }

    // The one free band of the screen (the Lab's worldBand): the rectangle every world class keeps to, the open controls' rectangles, and
    // the foot (px between the band's bottom and the screen's)
    public sealed class ScreenBand
    {
        public readonly double X0;
        public readonly double Y0;
        public readonly double X1;
        public readonly double Y1;
        public readonly double Foot;
        public readonly IReadOnlyList<ScreenRect> Controls;

        public ScreenBand(double x0, double y0, double x1, double y1, double foot, IReadOnlyList<ScreenRect> controls)
        {
            X0 = x0;
            Y0 = y0;
            X1 = x1;
            Y1 = y1;
            Foot = foot;
            Controls = controls ?? new ScreenRect[0];
        }

        public double Width => X1 - X0;
        public double Height => Y1 - Y0;
    }

    // The one free band (src/world/world.js worldBand; the V9 study, round V7f2; Unity Services/Runtime/Ui/Shared/ScreenBandRule): the screen
    // less its margin and the notch's insets, less
    //   - the top rows (the search, the route's strip, a notice docked under the search, the status dock): the band starts a gap under the
    //     lowest of them;
    //   - the bar: a bar taller than wide is a rail at the side (a landscape phone) and bounds the band's right edge; else it bounds the
    //     band from below;
    //   - every open control standing low on the screen (its bottom past 60 % of the height: the Mini, a half sheet, the guide's panel, the
    //     pop-out): the band ends a gap above it.
    // The band never inverts (its bottom is at least its top). Every class reads this one band, so the retired SpotBand.Of, the notch
    // margins and the controls' rectangles are one rule. Pure: the host measures the rectangles (UI Toolkit worldBound) and passes them.
    public static class ScreenBandRule
    {
        // A control counts as standing on the foot when its bottom is past this share of the screen's height
        public const double LowShare = 0.6;

        // The rectangles with no height are not on the screen (hidden elements): ignored
        public static ScreenBand Of(double screenW, double screenH, double margin, double gap, IEnumerable<ScreenRect> topRows = null, ScreenRect? bar = null,
            IEnumerable<ScreenRect> controls = null, ScreenInsets insets = default)
        {
            double top = margin + insets.Top, bot = screenH - margin - insets.Bottom, right = screenW - margin - insets.Right;
            foreach (var b in topRows ?? new ScreenRect[0])
                if (b.H > 0) top = Math.Max(top, b.T + b.H + gap);
            if (bar.HasValue && bar.Value.H > 0)
            {
                var bb = bar.Value;
                if (bb.H > bb.W) right = Math.Min(right, bb.L - gap);
                else bot = Math.Min(bot, bb.T - gap);
            }
            var open = (controls ?? new ScreenRect[0]).ToList();
            foreach (var c in open)
                if (c.T + c.H > screenH * LowShare) bot = Math.Min(bot, c.T - gap);
            bot = Math.Max(top, bot);
            return new ScreenBand(margin + insets.Left, top, right, bot, screenH - bot, open);
        }

        // A point under an open control, its touch target round it (a marker's box; the Lab's worldUnderControl)
        public static bool UnderControl(ScreenBand band, double x, double y, double touchTarget)
        {
            double r = Math.Max(22, touchTarget / 2);
            return band.Controls.Any(b => x + r > b.L && x - r < b.Right && y + r > b.T && y - r < b.Bottom);
        }

        // A box meeting an open control (the Lab's worldBoxUnder)
        public static bool BoxUnder(ScreenBand band, ScreenRect box) => Covered(box, band.Controls);

        // A screen chip meeting any of `over` (open controls, a shown wall panel's box): a chip under them hides, never a ghost through
        // them (the time chip, the zoom pill)
        public static bool Covered(ScreenRect box, IEnumerable<ScreenRect> over) =>
            over != null && over.Any(c => box.L < c.Right && box.Right > c.L && box.T < c.Bottom && box.Bottom > c.T);

        // A control over the panel's middle (the Lab's wpUnder): an edge tucked under the Mini by the visitor's move does not hide it
        public static bool MiddleUnder(ScreenBand band, ScreenRect box)
        {
            double cx = box.L + box.W / 2, cy = box.T + box.H / 2;
            return band.Controls.Any(c => cx > c.L && cx < c.Right && cy > c.T && cy < c.Bottom);
        }
    }
}
