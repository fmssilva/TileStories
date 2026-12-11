using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    // Where a panel stands on the wall: the one free-side solver (the Lab's src/world/wall-panel.js wpSpotSolve, which is On tap's
    // tapSpotSolve made general; Unity Wall/Runtime/Rules/World/WorldSpotRule, born from OnTapSpotRule (removed in W1)): pure geometry
    // in the flat frame (the wall seen from the front at this pan and zoom, px), so the panel stays on the wall as the phone turns.
    //   - The 8 sides, in order: right, left, above, below and the four corners; a look's Tag place (above / below) keeps only the sides
    //     that hold it; Only tries one;
    //   - along each side, every slide of 12 px (the middle first, then -12, +12, -24...), each distance from the gap out in 6 px steps:
    //     the side's first box that is clear of every obstacle (and of the candidate's own, a callback) by the gap, inside the band, and
    //     whose line (the anchor to the box's nearest point) is within reach. Near: the nearest fit to a box instead of the first;
    //   - among the sides' first fits: the most free wall round it (capped at 60 px) less a quarter of the line, and +40 for the side
    //     shown before (sticky while it fits); the first side wins a tie;
    //   - no fit within reach: null (the panel docks or hides).
    // Fit is the fit ladder over it (WP-68; the Lab's wpSpotFit): every obstacle; then the soft ones give way (the other places' markers
    // and models, which the ladder hides under the panel); then it slides further, flush to the band's edges, a half px of slack (OT-118:
    // a box as wide as the band keeps its scale); then the panel shrinks (still flush), one scale in 4 % steps, down to its floor, clear of the
    // hard ones only (its own place, the screen's pieces, the band); else null: never a spot over its own place.
    // The band is the screen's one band (ScreenBandRule). With a projection (the phone not square to the wall) the box's four corners
    // must be in front and inside the band.
    public static class WorldSpotRule
    {
        public const double SlideStep = 12;
        public const double DistanceStep = 6;
        public const double FreeCap = 60;
        public const double LineWeight = 0.25;
        public const double StickyBonus = 40;
        // The fit ladder's shrink step (the Lab's WP_FIT_STEP)
        public const double FitStep = 0.04;
        // The flush slides' slack (px): a box that overruns the band by under half a pixel still fits (OT-118)
        public const double FlushSlack = 0.5;

        // name, x, y of each side, in the solver's order (the Lab's WP_SIDES)
        public static readonly IReadOnlyList<(string side, int dx, int dy)> Sides = new[]
        {
            ("r", 1, 0), ("l", -1, 0), ("t", 0, -1), ("b", 0, 1), ("tr", 1, -1), ("tl", -1, -1), ("br", 1, 1), ("bl", -1, 1),
        };

        // The panel's spot, or null. anchor: the marker in the flat frame; w, h: the panel's size (px, scaled); gap: --ts-space-2; maxPx:
        // the line's reach (ScreenScale.ReachPx); prev: the side shown before; project: null in the flat frame, else a point of the frame
        // on the screen; own: one candidate's own obstacles (its box, its side), e.g. Azu's feet for the tour balloon; flush: also the
        // slides that put the box against the band's edges (past the side's span), with FlushSlack (the fit ladder's slide step)
        public static WorldSpot Solve(SpotPoint anchor, double w, double h, WorldSpotLook look, double gap, double maxPx,
            IReadOnlyList<SpotBox> obstacles, ScreenBand band, string prev = null, Func<double, double, ScreenPoint> project = null,
            Func<SpotBox, string, IEnumerable<SpotBox>> own = null, bool flush = false)
        {
            obstacles = obstacles ?? new SpotBox[0];
            var bd = look.Inset != 0 ? new ScreenBand(band.X0 + look.Inset, band.Y0 + look.Inset, band.X1 - look.Inset, band.Y1 - look.Inset, band.Foot, band.Controls, band.Obstacles) : band;
            double d0 = Math.Max(gap, look.Gap);
            WorldSpot best = null;
            foreach (var (k, dx, dy) in Sides)
            {
                if (look.Place == SpotPlace.Above && !k.Contains("t") || look.Place == SpotPlace.Below && !k.Contains("b") ||
                    look.Only != null && k != look.Only) continue;
                double span = dy == 0 ? h / 2 - gap * 2 : dx == 0 ? w / 2 - gap * 3 : 0;
                var slides = new List<double> { 0 };
                for (double z = SlideStep; z <= span; z += SlideStep)
                {
                    slides.Add(-z);
                    slides.Add(z);
                }
                // - flush: the box against the band's near and far edge along the side (top/bottom for r and l, left/right for t and b)
                if (flush && (dx == 0 || dy == 0))
                    foreach (var at in dy == 0 ? new[] { bd.Y0, bd.Y1 - h } : new[] { bd.X0, bd.X1 - w })
                        slides.Add(dy == 0 ? at - (anchor.Y - h / 2) : at - (anchor.X - w / 2));
                double slack = flush ? FlushSlack : 0;
                WorldSpot fit = null;
                double nearest = 1e9;
                for (double d = d0; d <= maxPx + DistanceStep && (fit == null || look.Near.HasValue); d += DistanceStep)
                    foreach (var sl in slides)
                    {
                        if (fit != null && !look.Near.HasValue) break;
                        double x, y;
                        if (dy == 0)
                        {
                            x = dx > 0 ? anchor.X + d : anchor.X - d - w;
                            y = anchor.Y - h / 2 + sl;
                        }
                        else if (dx == 0)
                        {
                            y = dy > 0 ? anchor.Y + d : anchor.Y - d - h;
                            x = anchor.X - w / 2 + sl;
                        }
                        else
                        {
                            double q = d * Math.Sqrt(0.5);
                            x = dx > 0 ? anchor.X + q : anchor.X - q - w;
                            y = dy > 0 ? anchor.Y + q : anchor.Y - q - h;
                        }
                        var b = new SpotBox(x, y, w, h);
                        var e = Near(b, anchor);
                        double len = Math.Sqrt((e.X - anchor.X) * (e.X - anchor.X) + (e.Y - anchor.Y) * (e.Y - anchor.Y));
                        if (len > maxPx) continue;
                        if (obstacles.Any(r => Hit(b, r, gap))) continue;
                        if (own != null && own(b, k).Any(r => Hit(b, r, gap))) continue;
                        if (!InBand(b, bd, project, slack)) continue;
                        if (look.Near.HasValue)
                        {
                            var n = look.Near.Value;
                            double dn = Math.Sqrt((b.X - n.X) * (b.X - n.X) + (b.Y - n.Y) * (b.Y - n.Y));
                            if (dn < nearest)
                            {
                                nearest = dn;
                                fit = new WorldSpot(b, e, anchor, len, k, 0);
                            }
                        }
                        else fit = new WorldSpot(b, e, anchor, len, k, 0);
                    }
                if (fit == null) continue;
                double sc = Free(fit.Box, bd, obstacles) - fit.Length * LineWeight + (k == prev ? StickyBonus : 0);
                if (best == null || sc > best.Score) best = new WorldSpot(fit.Box, fit.End, anchor, fit.Length, k, sc);
            }
            return best;
        }

        // The panel's spot by the fit ladder, or null. hard: what it never covers (its own place first); soft: what gives way under it;
        // floorW: the narrowest it may shrink to (px: its class's at least). The rest as Solve
        public static WorldFit Fit(SpotPoint anchor, double w, double h, WorldSpotLook look, double gap, double maxPx, IReadOnlyList<SpotBox> hard,
            IReadOnlyList<SpotBox> soft, ScreenBand band, double floorW, string prev = null, Func<double, double, ScreenPoint> project = null,
            Func<SpotBox, string, IEnumerable<SpotBox>> own = null)
        {
            hard = hard ?? new SpotBox[0];
            var all = soft == null || soft.Count == 0 ? hard : hard.Concat(soft).ToList();
            var sp = Solve(anchor, w, h, look, gap, maxPx, all, band, prev, project, own);
            if (sp != null) return new WorldFit(sp, 1, FitTier.All);
            sp = Solve(anchor, w, h, look, gap, maxPx, hard, band, prev, project, own);
            if (sp != null) return new WorldFit(sp, 1, FitTier.Hard);
            sp = Solve(anchor, w, h, look, gap, maxPx, hard, band, prev, project, own, flush: true);
            if (sp != null) return new WorldFit(sp, 1, FitTier.Hard);
            for (int i = 1; w * (1 - i * FitStep) >= floorW - 0.5 && i * FitStep < 0.95; i++)
            {
                double k = 1 - i * FitStep;
                sp = Solve(anchor, w * k, h * k, look, gap, maxPx, hard, band, prev, project, own, flush: true);
                if (sp != null) return new WorldFit(sp, k, FitTier.Shrink);
            }
            return null;
        }

        // The nearest point of a box to a point (the Lab's wpNear)
        public static SpotPoint Near(SpotBox b, SpotPoint p) =>
            new SpotPoint(Math.Max(b.X, Math.Min(b.X + b.W, p.X)), Math.Max(b.Y, Math.Min(b.Y + b.H, p.Y)));

        // Two boxes closer than the gap (the Lab's lbHit)
        public static bool Hit(SpotBox a, SpotBox b, double g) =>
            a.X < b.X + b.W + g && b.X < a.X + a.W + g && a.Y < b.Y + b.H + g && b.Y < a.Y + a.H + g;

        // The free wall round a box: its distance to the band's edges and to the nearest obstacle, at most 60 px
        public static double Free(SpotBox b, ScreenBand band, IReadOnlyList<SpotBox> obstacles)
        {
            double f = Math.Min(Math.Min(b.X - band.X0, band.X1 - b.X - b.W), Math.Min(Math.Min(b.Y - band.Y0, band.Y1 - b.Y - b.H), FreeCap));
            foreach (var r in obstacles ?? new SpotBox[0])
            {
                double dx = Math.Max(Math.Max(r.X - (b.X + b.W), b.X - (r.X + r.W)), 0);
                double dy = Math.Max(Math.Max(r.Y - (b.Y + b.H), b.Y - (r.Y + r.H)), 0);
                f = Math.Min(f, Math.Max(dx, dy));
            }
            return f;
        }

        private static bool InBand(SpotBox b, ScreenBand band, Func<double, double, ScreenPoint> project, double slack = 0)
        {
            if (project == null) return b.X >= band.X0 - slack && b.X + b.W <= band.X1 + slack && b.Y >= band.Y0 - slack && b.Y + b.H <= band.Y1 + slack;
            foreach (var (cx, cy) in new[] { (b.X, b.Y), (b.X + b.W, b.Y), (b.X, b.Y + b.H), (b.X + b.W, b.Y + b.H) })
            {
                var s = project(cx, cy);
                if (s.Behind || s.X < band.X0 - slack || s.X > band.X1 + slack || s.Y < band.Y0 - slack || s.Y > band.Y1 + slack) return false;
            }
            return true;
        }
    }
}
