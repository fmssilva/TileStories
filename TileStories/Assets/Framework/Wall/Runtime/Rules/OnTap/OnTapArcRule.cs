// On tap's arc: where the buttons of a ring layout stand. Unused in the pilot (OT-126: out of its Editor), kept for later
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // Buttons place "Arc round the marker" (the Lab's src/world/on-tap-compose.js tcpArc and tapPaint's arc, round L2b; Editor 1.3.5
    // Compose › Buttons place): the row's buttons (at most OnTapRule.RowMax) as discs on an arc of radius 104 pt round the marker, under it,
    // or over it when the screen's foot is too near; the span min(0.95 pi, 0.72 x (n - 1)) radians, centred straight down (or up), the
    // row's first button on the left. Ring turn open: Media's kinds take the slots and the close sits on the marker.
    // The arc's box keeps the float clear of it: the solver takes it AND the place's model box as obstacles (decided, 2026-12-01).
    public static class OnTapArcRule
    {
        public const double RadiusPt = 104;
        public const double DiscPt = 56;
        public const double LabelPt = 24;
        public const double SidePadPt = 8;

        // The discs on the arc: the row (at most RowMax), or Media's kinds while Ring turn has them open
        public static IReadOnlyList<TapButton> Items(IReadOnlyList<TapButton> row, bool ringTurnOpen)
        {
            row = row ?? new TapButton[0];
            var media = ringTurnOpen ? row.FirstOrDefault(b => b.Media != null && b.Media.Count > 0) : null;
            return media != null ? media.Media : row.Take(OnTapRule.RowMax).ToList();
        }

        // The arc for n discs round the marker a; bandY1 the screen band's foot (ScreenBand.Y1); s the scale; null for none
        public static TapArc Layout(SpotPoint a, int n, double bandY1, double s = 1, double radiusPt = RadiusPt)
        {
            if (n <= 0) return null;
            double r = radiusPt * s, disc = DiscPt * s, lab = LabelPt * s, pad = SidePadPt * s;
            bool down = a.Y + r + disc / 2 + lab <= bandY1;
            double mid = down ? Math.PI / 2 : -Math.PI / 2, span = Math.Min(Math.PI * 0.95, 0.72 * (n - 1));
            double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
            var centres = new List<SpotPoint>();
            for (int i = 0; i < n; i++)
            {
                double an = mid + (n > 1 ? ((double)i / (n - 1) - 0.5) * span : 0) * (down ? -1 : 1);
                double x = a.X + Math.Cos(an) * r, y = a.Y + Math.Sin(an) * r;
                x0 = Math.Min(x0, x - disc / 2 - pad);
                x1 = Math.Max(x1, x + disc / 2 + pad);
                y0 = Math.Min(y0, y - disc / 2);
                y1 = Math.Max(y1, y + disc / 2 + lab);
                centres.Add(new SpotPoint(x, y));
            }
            return new TapArc(centres, new SpotBox(x0, y0, x1 - x0, y1 - y0), down);
        }

        // The solver's obstacles with the arc's box and the place's model box added (either may be absent)
        public static List<SpotBox> Obstacles(IReadOnlyList<SpotBox> obstacles, TapArc arc, SpotBox? model)
        {
            var o = new List<SpotBox>(obstacles ?? new SpotBox[0]);
            if (arc != null) o.Add(arc.Box);
            if (model != null) o.Add(model.Value);
            return o;
        }
    }
}
