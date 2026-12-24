// A piece's flight between the screen and the wall (MD-329).
// Three kinds (switch 300, item to item 400, printer 450 ms: theme tokens, app/world.json › fly overrides); Reduce motion = done at once, no trail; the piece lerps to the live target, so a tracking fix mid-flight moves it; a return reads the same frame backwards.
// Pure: WorldPiece runs it; it only flies (where a Float piece rests is WorldArrangeRule's); Away: where a piece with no dock rect returns (the dock row, else the nearest edge).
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
    }
}
