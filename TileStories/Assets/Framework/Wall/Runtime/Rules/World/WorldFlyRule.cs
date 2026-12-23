// A piece's flight between the screen and the wall (MD-329).
// Three kinds (switch 300, item to item 400, printer 450 ms: theme tokens, app/world.json › fly overrides); Reduce motion = done at once, no trail; the piece lerps to the live target, so a tracking fix mid-flight moves it; a return reads the same frame backwards.
// Pure: WorldPiece runs it; FloatSlot rests a Float piece in the band's upper part, clear of the dock, the Guide and the slots taken; no room → a smaller rest (RestScales), then the least overlap; Away: where a piece with no dock rect returns (the dock row, else the nearest edge).
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum FlyKind { Switch, Item, Print }

    public readonly struct FlyFrame
    {
        public readonly double T, Ease, Tilt, Grow;
        public readonly bool Done, Trail;

        public FlyFrame(double t, double ease, double tilt, double grow, bool done, bool trail) => (T, Ease, Tilt, Grow, Done, Trail) = (t, ease, tilt, grow, done, trail);
    }

    public static class WorldFlyRule
    {
        public static readonly IReadOnlyList<FlyKind> Kinds = new[] { FlyKind.Switch, FlyKind.Item, FlyKind.Print };

        public static string Token(FlyKind k) => k switch
        {
            FlyKind.Item => "--ts-duration-piece-fly-item",
            FlyKind.Print => "--ts-duration-piece-print",
            _ => "--ts-duration-piece-fly",
        };

        public static double Seconds(FlyKind k) => KitTheme.Number(Token(k));

        public static double TiltDeg => KitTheme.Number("--ts-cmp-print-tilt");

        public static FlyFrame Frame(double elapsedS, double durationS, bool reduce, FlyKind kind)
        {
            if (reduce || durationS <= 0) return new FlyFrame(1, 1, 0, 1, true, false);
            double t = Math.Max(0, Math.Min(1, elapsedS / durationS));
            double ease = 1 - (1 - t) * (1 - t);
            return new FlyFrame(t, ease, kind == FlyKind.Print ? 1 - ease : 0, ease, t >= 1, true);
        }

        public static readonly IReadOnlyList<double> RestScales = new[] { 1.0, 0.8, 0.64, 0.5 };

        public static ScreenRect FloatSlot(ScreenRect band, IReadOnlyList<ScreenRect> clear, double nearX, double w, double h, double gap) =>
            TryFloatSlot(band, clear, nearX, w, h, gap) ?? Least(band, clear, nearX, w, h, gap);

        public static ScreenRect? TryFloatSlot(ScreenRect band, IReadOnlyList<ScreenRect> clear, double nearX, double w, double h, double gap)
        {
            var (xs, ys, ww, hh) = Candidates(band, clear, nearX, w, h, gap);
            foreach (double y in ys)
            {
                if (y < band.T - 1e-6 || y + hh > band.Bottom + 1e-6) continue;
                foreach (double x in xs)
                {
                    if (x < band.L - 1e-6 || x + ww > band.Right + 1e-6) continue;
                    var r = new ScreenRect(x, y, ww, hh);
                    if (!Meets(r, clear, gap)) return r;
                }
            }
            return null;
        }

        private static ScreenRect Least(ScreenRect band, IReadOnlyList<ScreenRect> clear, double nearX, double w, double h, double gap)
        {
            var (xs, ys, ww, hh) = Candidates(band, clear, nearX, w, h, gap);
            ScreenRect best = new(xs[0], band.T, ww, hh);
            double least = double.MaxValue;
            foreach (double y in ys)
            {
                if (y < band.T - 1e-6 || y + hh > band.Bottom + 1e-6) continue;
                foreach (double x in xs)
                {
                    if (x < band.L - 1e-6 || x + ww > band.Right + 1e-6) continue;
                    var r = new ScreenRect(x, y, ww, hh);
                    double over = 0;
                    foreach (var o in clear ?? Array.Empty<ScreenRect>())
                        over += Math.Max(0, Math.Min(r.Right, o.Right) - Math.Max(r.L, o.L)) * Math.Max(0, Math.Min(r.Bottom, o.Bottom) - Math.Max(r.T, o.T));
                    if (over < least - 1e-6) (least, best) = (over, r);
                }
            }
            return best;
        }

        private static (List<double> xs, List<double> ys, double w, double h) Candidates(ScreenRect band, IReadOnlyList<ScreenRect> clear, double nearX, double w, double h, double gap)
        {
            w = Math.Min(w, band.W);
            h = Math.Min(h, band.H);
            double x0 = Clamp(nearX - w / 2, band.L, band.Right - w);
            var ys = new List<double> { band.T };
            var xs = new List<double> { x0 };
            for (double y = band.T + h + gap; y + h <= band.Bottom + 1e-6; y += h + gap) ys.Add(y);
            for (double d = w + gap; d <= band.W; d += w + gap) { xs.Add(x0 + d); xs.Add(x0 - d); }
            foreach (var o in clear ?? Array.Empty<ScreenRect>())
            {
                ys.Add(o.Bottom + gap);
                xs.Add(o.Right + gap);
                xs.Add(o.L - gap - w);
            }
            ys.Sort();
            xs.Sort((a, b) => Math.Abs(a - x0).CompareTo(Math.Abs(b - x0)));
            return (xs, ys, w, h);
        }

        public static ScreenRect Away(ScreenRect piece, IReadOnlyList<ScreenRect> docks, double screenW, double screenH)
        {
            double cx = piece.L + piece.W / 2, cy = piece.T + piece.H / 2;
            if (docks != null && docks.Count > 0)
            {
                var d = docks[0];
                foreach (var o in docks)
                    if (Dist(o, cx, cy) < Dist(d, cx, cy)) d = o;
                double w = Math.Min(piece.W, d.W), h = Math.Min(piece.H, d.H);
                return new ScreenRect(d.L + (d.W - w) / 2, d.T, w, h);
            }
            double left = cx, right = screenW - cx, top = cy, bottom = screenH - cy, min = Math.Min(Math.Min(left, right), Math.Min(top, bottom));
            if (min == left) return new ScreenRect(-piece.W, piece.T, piece.W, piece.H);
            if (min == right) return new ScreenRect(screenW, piece.T, piece.W, piece.H);
            if (min == top) return new ScreenRect(piece.L, -piece.H, piece.W, piece.H);
            return new ScreenRect(piece.L, screenH, piece.W, piece.H);
        }

        private static double Dist(ScreenRect r, double x, double y) => Math.Abs(r.L + r.W / 2 - x) + Math.Abs(r.T + r.H / 2 - y);

        public static bool Meets(ScreenRect r, IReadOnlyList<ScreenRect> others, double gap = 0)
        {
            if (others == null) return false;
            foreach (var o in others)
                if (r.L < o.Right + gap && r.Right + gap > o.L && r.T < o.Bottom + gap && r.Bottom + gap > o.T) return true;
            return false;
        }

        private static double Clamp(double v, double lo, double hi) => hi < lo ? lo : Math.Max(lo, Math.Min(hi, v));
    }
}
