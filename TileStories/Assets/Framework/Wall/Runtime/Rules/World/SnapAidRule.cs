// Placing a piece: one overlap snap rule, each step's aids.
// _world-container.md §13, §20: a piece snaps by its overlap with its spot (the spot's share it covers, on the wall plane); the aids are steps of one sequence, never options.
// Pure: WorldPiece runs it, 1.2.8 › Placing hints reads it, games change the masks (PlacingAids, its Handle); U-WC2-8a: Party (Full, Soft, None), Lifts, BarFolds; U-WC2-8g: Handle, a reset never celebrates; U-WC2-8c: Hold (Follow, Stay), Keep (lets go under keep for LetGoS, back at back, never back while lowered), Share, Follows, a return is Soft.
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum PlacingStep { Fly, Guide, Target, Snapped, Float }

    public enum SnapParty { None, Soft, Full }

    public enum SnapCause { Placed, Found, Reset, Back }

    public enum PlacingHold { Follow, Stay }

    [Flags]
    public enum PieceHandle { None = 0, Move = 1, Size = 2, Tilt = 4, Twist = 8, Depth = 16, Close = 32, Reset = 64, All = 127 }

    public readonly struct PlacingAids
    {
        public const double VisitOverlap = 0.10, EasyOverlap = 0.50, HardOverlap = 0.90;

        public readonly bool Outline, Arrow, Edge, Fly, Celebrate;
        public readonly double SnapOverlap;
        public readonly PieceHandle Handle;
        public readonly PlacingHold Hold;

        public PlacingAids(bool outline, bool arrow, bool edge, bool fly, bool celebrate, double snapOverlap, PieceHandle handle = PieceHandle.All, PlacingHold hold = PlacingHold.Follow)
        {
            (Outline, Arrow, Edge, Fly, Celebrate, Handle, Hold) = (outline, arrow, edge, fly, celebrate, handle, hold);
            SnapOverlap = Math.Max(0.01, Math.Min(1, snapOverlap));
        }

        public static PlacingAids Visit(double snapOverlap = VisitOverlap, PlacingHold hold = PlacingHold.Follow) => new(true, true, true, true, true, snapOverlap, PieceHandle.All, hold);

        public static PlacingAids Game(double snapOverlap) => new(false, false, true, false, true, snapOverlap, PieceHandle.Move | PieceHandle.Reset, PlacingHold.Stay);

        public static PlacingAids Compose(double snapOverlap = VisitOverlap) => new(true, true, true, true, true, snapOverlap, PieceHandle.All, PlacingHold.Stay);

        public PlacingAids Carried() => new(Outline, Arrow, Edge, false, Celebrate, SnapOverlap, Handle, Hold);

        public PlacingAids Seen(bool hints, bool pointers) => new(Outline && hints, Arrow && hints, Edge && pointers, Fly, Celebrate, SnapOverlap, Handle, Hold);

        public bool Can(PieceHandle h) => (Handle & h) == h;

        public PlacingAids Flat() => new(Outline, Arrow, Edge, Fly, Celebrate, SnapOverlap, Handle & ~(PieceHandle.Tilt | PieceHandle.Depth), Hold);
    }

    public readonly struct PlacingShow
    {
        public readonly bool Outline, Arrow, Edge, Corners;

        public PlacingShow(bool outline, bool arrow, bool edge, bool corners) => (Outline, Arrow, Edge, Corners) = (outline, arrow, edge, corners);
    }

    public readonly struct KeepShares
    {
        public readonly double Keep, Back;

        public KeepShares(double keep, double back) => (Keep, Back) = (keep, back);

        public static KeepShares Default => new(SnapAidRule.KeepDefault, SnapAidRule.BackDefault);
    }

    public static class SnapAidRule
    {
        public const double KeepDefault = 0.5, BackDefault = 0.6, LetGoS = 0.3;

        public static PlacingHold HoldOf(PlacingAids aids, PlacingHold data) => aids.Hold == PlacingHold.Stay ? PlacingHold.Stay : data;

        public static bool Follows(PlacingHold hold, bool handled, bool active) => hold == PlacingHold.Follow && !handled && active;

        public static (bool Held, double UnderS) Keep(double share, bool wasHeld, double underS, double dt, KeepShares s, bool lowered = false)
        {
            if (!wasHeld) return (!lowered && share + 1e-9 >= s.Back, 0);
            if (share + 1e-9 >= s.Keep) return (true, 0);
            double under = underS + Math.Max(0, dt);
            return under + 1e-9 >= LetGoS ? (false, 0) : (true, under);
        }

        public static double Share(IReadOnlyList<ScreenPoint> quad, ScreenRect area)
        {
            if (quad == null || quad.Count < 3 || area.W <= 0 || area.H <= 0) return 0;
            var poly = new List<WallPoint>(quad.Count);
            foreach (var p in quad)
            {
                if (p.Behind) return 0;
                poly.Add(new WallPoint(p.X, p.Y));
            }
            double whole = Math.Abs(WallShapeRule.Area(poly));
            if (whole < 1e-9) return 0;
            var box = new[] { new WallPoint(area.L, area.T), new WallPoint(area.Right, area.T), new WallPoint(area.Right, area.Bottom), new WallPoint(area.L, area.Bottom) };
            return Math.Min(1, Math.Abs(WallShapeRule.Area(Clip(poly, box))) / whole);
        }

        public static double Overlap(IReadOnlyList<WallPoint> piece, IReadOnlyList<WallPoint> spot)
        {
            if (piece == null || spot == null || piece.Count < 3 || spot.Count < 3) return 0;
            double whole = Math.Abs(WallShapeRule.Area(spot));
            if (whole < 1e-12) return 0;
            return Math.Min(1, Math.Abs(WallShapeRule.Area(Clip(piece, spot))) / whole);
        }

        public static bool Snaps(double overlap, PlacingAids aids) => overlap + 1e-9 >= aids.SnapOverlap;

        public static PlacingStep Step(bool hasSpot, bool spotOnScreen, bool carried, double overlap, PlacingAids aids)
        {
            if (!hasSpot) return PlacingStep.Float;
            if (!carried && Snaps(overlap, aids)) return PlacingStep.Snapped;
            if (!spotOnScreen) return PlacingStep.Guide;
            return carried || !aids.Fly ? PlacingStep.Target : PlacingStep.Fly;
        }

        public const double LiftSlop = 10;

        public static SnapParty Party(int earlierSnaps, SnapCause cause) =>
            cause == SnapCause.Back ? SnapParty.Soft : cause != SnapCause.Placed ? SnapParty.None : earlierSnaps <= 0 ? SnapParty.Full : SnapParty.Soft;

        public static bool Lifts(double dx, double dy) => dx * dx + dy * dy > LiftSlop * LiftSlop;

        public static bool BarFolds(double sinceTouch, double hold, bool screenReader) => !screenReader && sinceTouch >= hold;

        public static PlacingShow Show(PlacingStep step, bool carried, PlacingAids aids) => step switch
        {
            PlacingStep.Fly => new PlacingShow(aids.Outline, false, false, false),
            PlacingStep.Target => new PlacingShow(aids.Outline, aids.Arrow && carried, false, false),
            PlacingStep.Guide => new PlacingShow(false, false, aids.Edge, false),
            PlacingStep.Snapped => new PlacingShow(false, false, false, true),
            _ => default,
        };

        public static double RestShare => KitTheme.Double("--ts-cmp-placing-rest-share");
        public static double Bend => KitTheme.Double("--ts-line-ribbon-bend");

        public static double RestScale(double w, double h, ScreenRect band) =>
            w <= 0 || h <= 0 || band.W <= 0 || band.H <= 0 ? 1 : Math.Min(1, Math.Min(RestShare * band.W / w, RestShare * band.H / h));

        public static ScreenRect Rest(EdgeSide side, double along, double w, double h, ScreenRect band, IReadOnlyList<ScreenRect> clear = null, double gap = 0)
        {
            w = Math.Min(w, band.W);
            h = Math.Min(h, band.H);
            bool across = side == EdgeSide.Left || side == EdgeSide.Right;
            double size = across ? h : w, lo = across ? band.T : band.L, hi = across ? band.Bottom - h : band.Right - w;
            double at = Clamp(along - size / 2, lo, hi);
            ScreenRect At(double p) => side switch
            {
                EdgeSide.Left => new ScreenRect(band.L, p, w, h),
                EdgeSide.Right => new ScreenRect(band.Right - w, p, w, h),
                EdgeSide.Top => new ScreenRect(p, band.T, w, h),
                _ => new ScreenRect(p, band.Bottom - h, w, h),
            };
            var first = At(at);
            if (!WorldArrangeRule.Meets(first, clear, gap)) return first;
            double best = double.NaN;
            foreach (var o in clear)
                foreach (double p in across ? new[] { o.T - gap - h, o.Bottom + gap } : new[] { o.L - gap - w, o.Right + gap })
                {
                    if (p < lo - 1e-6 || p > hi + 1e-6 || WorldArrangeRule.Meets(At(p), clear, gap)) continue;
                    if (double.IsNaN(best) || Math.Abs(p - at) < Math.Abs(best - at)) best = p;
                }
            return double.IsNaN(best) ? first : At(best);
        }

        public static List<ScreenPoint> Arrow(ScreenPoint from, ScreenPoint to, int steps = 16)
        {
            double dx = to.X - from.X, dy = to.Y - from.Y, bend = Bend;
            double cx = (from.X + to.X) / 2 - dy * bend, cy = (from.Y + to.Y) / 2 + dx * bend;
            var o = new List<ScreenPoint>(steps + 1);
            for (int i = 0; i <= steps; i++)
            {
                double t = (double)i / steps, u = 1 - t;
                o.Add(new ScreenPoint(u * u * from.X + 2 * u * t * cx + t * t * to.X, u * u * from.Y + 2 * u * t * cy + t * t * to.Y));
            }
            return o;
        }

        public static List<WallPoint> Clip(IReadOnlyList<WallPoint> subject, IReadOnlyList<WallPoint> convex)
        {
            var output = new List<WallPoint>(subject);
            double turn = Math.Sign(WallShapeRule.Area(convex));
            if (turn == 0) return new List<WallPoint>();
            for (int i = 0; i < convex.Count && output.Count > 0; i++)
            {
                WallPoint a = convex[i], b = convex[(i + 1) % convex.Count];
                var input = output;
                output = new List<WallPoint>();
                for (int j = 0; j < input.Count; j++)
                {
                    WallPoint p = input[j], q = input[(j + 1) % input.Count];
                    bool pin = Side(a, b, p) * turn >= 0, qin = Side(a, b, q) * turn >= 0;
                    if (pin) output.Add(p);
                    if (pin != qin) output.Add(Cross(a, b, p, q));
                }
            }
            return output;
        }

        private static double Side(WallPoint a, WallPoint b, WallPoint p) => (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);

        private static WallPoint Cross(WallPoint a, WallPoint b, WallPoint p, WallPoint q)
        {
            double sp = Side(a, b, p), sq = Side(a, b, q), t = sp / (sp - sq);
            return new WallPoint(p.X + (q.X - p.X) * t, p.Y + (q.Y - p.Y) * t);
        }

        private static double Clamp(double v, double lo, double hi) => hi < lo ? lo : Math.Max(lo, Math.Min(hi, v));
    }
}
