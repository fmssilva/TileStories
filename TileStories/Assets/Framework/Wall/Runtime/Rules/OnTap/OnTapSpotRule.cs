// On tap's free-spot solver and the kept spot's clamp
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // Where the On-tap float stands on the wall (the Lab's src/world/on-tap.js tapSpotSolve, tapNear, tapReachPx; labels.js lbHit; round
    // M2, the developer's review of 2026-12-01; PROPOSED OnTapSpotRule): pure geometry in the flat frame (the wall seen from the front at
    // this pan and zoom, px), so the float stays on the wall as the phone turns.
    //   - The 8 sides, in order: right, left, above, below and the four corners; a look's Tag place (above / below) keeps only the sides
    //     that hold it;
    //   - along each side, every slide of 12 px (the middle first, then -12, +12, -24...), each distance from the gap out in 6 px steps:
    //     the side's first box that is clear of every obstacle by the gap, inside the band, and whose line (the marker to the box's
    //     nearest point) is within reach;
    //   - among the sides' first fits: the most free wall round it (capped at 60 px) less a quarter of the line, and +40 for the side
    //     shown before (sticky while it fits); the first side wins a tie;
    //   - no fit within reach: none (the docked card at the foot).
    // The obstacles are the place's own box (its shapes, marker and standing model), the other places' markers and models, and the UI
    // over the wall (the guide's button, the notices' dock, the search, the bar, the route's strip); the band keeps it under the search
    // and over the bar. With a projection (the phone not square to the wall) the box's four corners must be in front and inside the band.
    public static class OnTapSpotRule
    {
        public const double SlideStep = 12;
        public const double DistanceStep = 6;
        public const double FreeCap = 60;
        public const double LineWeight = 0.25;
        public const double StickyBonus = 40;

        // name, x, y of each side, in the solver's order
        public static readonly IReadOnlyList<(string side, int dx, int dy)> Sides = new[]
        {
            ("r", 1, 0), ("l", -1, 0), ("t", 0, -1), ("b", 0, 1), ("tr", 1, -1), ("tl", -1, -1), ("br", 1, 1), ("bl", -1, 1),
        };

        // The float's spot, or null (docked). anchor: the marker in the flat frame; w, h: the float's size (px, scaled); place: the
        // look's Tag place; lookGap: the look's gap (px); gap: --ts-space-2; maxPx: the line's reach (ReachPx); prev: the side shown
        // before; project: null in the flat frame, else a point of the frame on the screen (behind = not in front of the camera)
        public static TapSpot Solve(SpotPoint anchor, double w, double h, TapTagPlace place, double lookGap, double gap, double maxPx,
            IReadOnlyList<SpotBox> obstacles, SpotBand band, string prev = null, Func<double, double, ScreenPoint> project = null)
        {
            obstacles = obstacles ?? new SpotBox[0];
            double d0 = Math.Max(gap, lookGap);
            TapSpot best = null;
            foreach (var (k, dx, dy) in Sides)
            {
                if (place == TapTagPlace.Above && !k.Contains("t") || place == TapTagPlace.Below && !k.Contains("b")) continue;
                double span = dy == 0 ? h / 2 - gap * 2 : dx == 0 ? w / 2 - gap * 3 : 0;
                var slides = new List<double> { 0 };
                for (double z = SlideStep; z <= span; z += SlideStep)
                {
                    slides.Add(-z);
                    slides.Add(z);
                }
                TapSpot fit = null;
                for (double d = d0; d <= maxPx + DistanceStep && fit == null; d += DistanceStep)
                    foreach (var sl in slides)
                    {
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
                        if (!InBand(b, band, project)) continue;
                        fit = new TapSpot(b, e, anchor, len, k, 0);
                        break;
                    }
                if (fit == null) continue;
                double sc = Free(fit.Box, band, obstacles) - fit.Length * LineWeight + (k == prev ? StickyBonus : 0);
                if (best == null || sc > best.Score) best = new TapSpot(fit.Box, fit.End, anchor, fit.Length, k, sc);
            }
            return best;
        }

        // The line's reach in the flat frame's px: Line at most (cm on the real wall) at the frame's px per cm (the Lab's tapReachPx)
        public static double ReachPx(double lineCm, double pxPerCm) => (lineCm > 0 ? lineCm : 60) * pxPerCm;

        // The line's length in cm on the real wall
        public static double LengthCm(TapSpot spot, double pxPerCm) => spot == null || pxPerCm <= 0 ? 0 : spot.Length / pxPerCm;

        // The float's scale: the tokens' size at the default zoom, growing with a closer view up to 1.25 (never under the tokens')
        public static double Scale(double zoom) => Math.Max(1, Math.Min(1.25, zoom));

        // Facing the phone: the float's middle where the wall's spot is seen, kept inside the band; its line from the marker on the
        // screen to the box's nearest point
        public static (SpotBox box, SpotPoint end) Facing(SpotBox spot, ScreenPoint seenMiddle, SpotBand band, SpotPoint markerOnScreen)
        {
            double x = Math.Max(band.X0, Math.Min(band.X1 - spot.W, seenMiddle.X - spot.W / 2));
            double y = Math.Max(band.Y0, Math.Min(band.Y1 - spot.H, seenMiddle.Y - spot.H / 2));
            var b = new SpotBox(x, y, spot.W, spot.H);
            return (b, Near(b, markerOnScreen));
        }

        // The nearest point of a box to a point
        public static SpotPoint Near(SpotBox b, SpotPoint p) =>
            new SpotPoint(Math.Max(b.X, Math.Min(b.X + b.W, p.X)), Math.Max(b.Y, Math.Min(b.Y + b.H, p.Y)));

        // Two boxes closer than the gap (the Lab's lbHit)
        public static bool Hit(SpotBox a, SpotBox b, double g) =>
            a.X < b.X + b.W + g && b.X < a.X + a.W + g && a.Y < b.Y + b.H + g && b.Y < a.Y + a.H + g;

        // The free wall round a box: its distance to the band's edges and to the nearest obstacle, at most 60 px
        public static double Free(SpotBox b, SpotBand band, IReadOnlyList<SpotBox> obstacles)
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

        // ----- the kept spot (the Lab's on-tap.js tapSpotKeep, tapClampFlat, round L3b): solved once per size and zoom, then kept as an
        // offset from the marker as the phone turns or pans; the pose pushing it out of the band slides it back in (Clamp), and a free
        // spot on its own side within KeepNearPx of the clamped one is taken instead; the move eases over the motion's slow duration -----

        // How far a free spot on the kept side may be from the clamped one (flat px) and still be taken (TAP_NEAR_MAX): farther, the clamp holds
        public const double KeepNearPx = 8;

        // The first spot keeps this far (pt) inside the band, room for the phone to turn before the clamp moves it (TAP_TURN_ROOM)
        public const double TurnRoomPt = 12;

        // A flat-frame box kept inside the band as the phone holds it (tapClampFlat). From the front (flat) the band itself; turned, its
        // seen box (seen: its corners through the pose; null when a corner is behind the phone) is moved into the band and the move taken
        // back onto the wall's plane (project / unproject the flat frame's point), up to 6 times. Wall false: the pose leaves no room on the
        // wall's plane, the float then faces the phone
        public static TapClamp Clamp(SpotBox b, SpotBand band, bool flat, Func<SpotBox, SpotBox?> seen = null, Func<SpotPoint, SpotPoint> project = null,
            Func<SpotPoint, SpotPoint> unproject = null)
        {
            if (flat || seen == null || project == null || unproject == null)
            {
                double x = Math.Max(band.X0, Math.Min(band.X1 - b.W, b.X)), y = Math.Max(band.Y0, Math.Min(band.Y1 - b.H, b.Y));
                return new TapClamp(new SpotBox(x, y, b.W, b.H), true, Math.Abs(x - b.X) + Math.Abs(y - b.Y) > 0.5);
            }
            (double dx, double dy) Fit(SpotBox sb)
            {
                double dx = 0, dy = 0;
                if (sb.W > band.X1 - band.X0) dx = (band.X0 + band.X1) / 2 - (sb.X + sb.W / 2);
                else if (sb.X < band.X0) dx = band.X0 - sb.X;
                else if (sb.X + sb.W > band.X1) dx = band.X1 - sb.X - sb.W;
                if (sb.H > band.Y1 - band.Y0) dy = (band.Y0 + band.Y1) / 2 - (sb.Y + sb.H / 2);
                else if (sb.Y < band.Y0) dy = band.Y0 - sb.Y;
                else if (sb.Y + sb.H > band.Y1) dy = band.Y1 - sb.Y - sb.H;
                return (dx, dy);
            }
            var cur = b;
            bool moved = false;
            for (int it = 0; it < 6; it++)
            {
                var sb = seen(cur);
                if (sb == null) return new TapClamp(cur, false, true);
                var mv = Fit(sb.Value);
                if (Math.Abs(mv.dx) < 0.5 && Math.Abs(mv.dy) < 0.5) return new TapClamp(cur, true, moved);
                var c = project(new SpotPoint(cur.X + cur.W / 2, cur.Y + cur.H / 2));
                var u = unproject(new SpotPoint(c.X + mv.dx, c.Y + mv.dy));
                moved = true;
                cur = new SpotBox(u.X - cur.W / 2, u.Y - cur.H / 2, cur.W, cur.H);
            }
            var last = seen(cur);
            bool wall = last != null && Math.Abs(Fit(last.Value).dx) < 2 && Math.Abs(Fit(last.Value).dy) < 2;
            return new TapClamp(cur, wall, true);
        }

        // Media opening or closing never moves the body: the kept offset follows the float's anchor (the body's corner inside the float)
        public static SpotPoint KeptOffset(SpotPoint offset, SpotPoint oldAnchor, SpotPoint newAnchor) =>
            new SpotPoint(offset.X + oldAnchor.X - newAnchor.X, offset.Y + oldAnchor.Y - newAnchor.Y);

        // The solved spot on the kept side is taken when it lies within KeepNearPx of the clamped box, else the clamp holds (no jump)
        public static bool TakeSolved(SpotBox clamped, SpotBox solved) =>
            Math.Sqrt((solved.X - clamped.X) * (solved.X - clamped.X) + (solved.Y - clamped.Y) * (solved.Y - clamped.Y)) < KeepNearPx;

        // The shown offset easing from one offset to the next (an ease-out cubic over the motion's slow duration; Reduce Motion: at once)
        public static SpotPoint SlideAt(SpotPoint from, SpotPoint to, double elapsedMs, double durationMs)
        {
            if (durationMs <= 0) return to;
            double k = Math.Min(1, Math.Max(0, elapsedMs / durationMs)), e = 1 - Math.Pow(1 - k, 3);
            return new SpotPoint(from.X + (to.X - from.X) * e, from.Y + (to.Y - from.Y) * e);
        }

        private static bool InBand(SpotBox b, SpotBand band, Func<double, double, ScreenPoint> project)
        {
            if (project == null) return b.X >= band.X0 && b.X + b.W <= band.X1 && b.Y >= band.Y0 && b.Y + b.H <= band.Y1;
            foreach (var (cx, cy) in new[] { (b.X, b.Y), (b.X + b.W, b.Y), (b.X, b.Y + b.H), (b.X + b.W, b.Y + b.H) })
            {
                var s = project(cx, cy);
                if (s.Behind || s.X < band.X0 || s.X > band.X1 || s.Y < band.Y0 || s.Y > band.Y1) return false;
            }
            return true;
        }
    }
}
