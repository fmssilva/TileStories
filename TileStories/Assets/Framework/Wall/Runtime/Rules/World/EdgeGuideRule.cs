// Guiding to the place: one mechanism for a place off screen.
// Stages InView, Edge (< 2 m), Squeeze (2-4 m), Burst (>= 4 m, Away, Lost), Rest (Lowered); the chevron blinks, the glow fixed on glass (AT-24/27/34..43). Pure.
// Bearing (U-WC2-8b, §20d): the true angle from the free area's centre to the place, its exit side, a corner zone (15 % of a side's end: Along rests the piece in the corner); Toward: the one behind-the-camera rule (a non-finite place = behind, straight down; an empty area guides nowhere); Nearest (U-WC2-8c): a place still inside leaves by its nearest side.
using System;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum EdgeStage { InView, Edge, Squeeze, Burst, Rest }

    public sealed class EdgeGuide
    {
        public EdgeStage Stage;
        public double T;
        public double OffM;
        public EdgeSide Side;
        public double X, Y;
    }

    public readonly struct EdgeBearing
    {
        public readonly double Deg;
        public readonly EdgeSide Side;
        public readonly EdgeSide Corner;
        public readonly double X, Y;

        public EdgeBearing(double deg, EdgeSide side, EdgeSide corner, double x, double y)
        {
            Deg = deg;
            Side = side;
            Corner = corner;
            X = x;
            Y = y;
        }

        public bool Off => Side != EdgeSide.None;
    }

    public static class EdgeGuideRule
    {
        public const double SqueezeMin = 0.7;
        public const double ChevronPt = 26;
        public const double BlinkS = 1.2;
        public const double BlinkLow = 0.25;
        public const double EdgeChevron = 0.5;
        public const double CornerShare = 0.15;

        public static double OffPt(ScreenPoint p, double w, double h)
        {
            double dx = p.X < 0 ? -p.X : p.X > w ? p.X - w : 0, dy = p.Y < 0 ? -p.Y : p.Y > h ? p.Y - h : 0;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public static double OffM(ScreenPoint p, double w, double h, double ptPerCm) => ptPerCm > 0 ? OffPt(p, w, h) / ptPerCm / 100.0 : 0;

        public static (EdgeStage Stage, double T) StageOf(double offM, double squeezeM, double burstM, LookState? look = null)
        {
            if (look == LookState.Lowered) return (EdgeStage.Rest, 0);
            if (offM <= 0) return (EdgeStage.InView, 0);
            if (look == LookState.Away || look == LookState.Lost) return (EdgeStage.Burst, 1);
            if (offM < squeezeM) return (EdgeStage.Edge, squeezeM > 0 ? offM / squeezeM : 1);
            if (offM < burstM) return (EdgeStage.Squeeze, (offM - squeezeM) / Math.Max(1e-9, burstM - squeezeM));
            return (EdgeStage.Burst, 1);
        }

        public static (EdgeSide Side, double X, double Y) Exit(ScreenPoint from, ScreenPoint to, double w, double h) =>
            Exit(from, to, new ScreenRect(0, 0, w, h));

        public static (EdgeSide Side, double X, double Y) Exit(ScreenPoint from, ScreenPoint to, ScreenRect area)
        {
            if (Inside(to, area)) return (EdgeSide.None, to.X, to.Y);
            double dx = to.X - from.X, dy = to.Y - from.Y, t = double.MaxValue;
            var side = EdgeSide.None;
            void Try(double tt, EdgeSide s) { if (tt >= 0 && tt < t) { t = tt; side = s; } }
            if (dx < 0) Try((area.L - from.X) / dx, EdgeSide.Left);
            if (dx > 0) Try((area.Right - from.X) / dx, EdgeSide.Right);
            if (dy < 0) Try((area.T - from.Y) / dy, EdgeSide.Top);
            if (dy > 0) Try((area.Bottom - from.Y) / dy, EdgeSide.Bottom);
            if (side == EdgeSide.None) return (EdgeSide.None, to.X, to.Y);
            return (side, Math.Max(area.L, Math.Min(area.Right, from.X + dx * t)), Math.Max(area.T, Math.Min(area.Bottom, from.Y + dy * t)));
        }

        public static ScreenPoint Toward(ScreenPoint p, ScreenRect area)
        {
            double cx = area.L + area.W / 2, cy = area.T + area.H / 2, hw = Math.Max(1e-6, area.W / 2), hh = Math.Max(1e-6, area.H / 2);
            if (!Finite(p.X) || !Finite(p.Y)) return new ScreenPoint(cx, cy + 3 * hh);
            if (!p.Behind) return p;
            double mx = cx - p.X, my = cy - p.Y, far = Math.Max(Math.Abs(mx) / hw, Math.Abs(my) / hh);
            if (far < 1e-3) return new ScreenPoint(cx, cy + 3 * hh);
            double k = Math.Max(1.0, 2.0 / far);
            return new ScreenPoint(cx + mx * k, cy + my * k);
        }

        public static EdgeBearing Bearing(ScreenPoint place, ScreenRect area)
        {
            if (!(area.W > 0) || !(area.H > 0) || !Finite(area.L) || !Finite(area.T)) return default;
            var p = Toward(place, area);
            double cx = area.L + area.W / 2, cy = area.T + area.H / 2;
            double deg = Math.Atan2(p.Y - cy, p.X - cx) * 180 / Math.PI;
            if (deg < 0) deg += 360;
            if (Inside(p, area)) return new EdgeBearing(deg, EdgeSide.None, EdgeSide.None, p.X, p.Y);
            var (side, x, y) = Exit(new ScreenPoint(cx, cy), p, area);
            return new EdgeBearing(deg, side, CornerOf(side, x, y, area), x, y);
        }

        public static EdgeBearing Nearest(ScreenPoint place, ScreenRect area)
        {
            var b = Bearing(place, area);
            if (b.Off || !(area.W > 0) || !(area.H > 0)) return b;
            double l = b.X - area.L, r = area.Right - b.X, t = b.Y - area.T, d = area.Bottom - b.Y, m = Math.Min(Math.Min(l, r), Math.Min(t, d));
            var side = m == l ? EdgeSide.Left : m == r ? EdgeSide.Right : m == t ? EdgeSide.Top : EdgeSide.Bottom;
            double x = side == EdgeSide.Left ? area.L : side == EdgeSide.Right ? area.Right : b.X;
            double y = side == EdgeSide.Top ? area.T : side == EdgeSide.Bottom ? area.Bottom : b.Y;
            double deg = Math.Atan2(y - (area.T + area.H / 2), x - (area.L + area.W / 2)) * 180 / Math.PI;
            return new EdgeBearing(deg < 0 ? deg + 360 : deg, side, CornerOf(side, x, y, area), x, y);
        }

        public static EdgeSide CornerOf(EdgeSide side, double x, double y, ScreenRect area)
        {
            bool across = side == EdgeSide.Left || side == EdgeSide.Right;
            if (side == EdgeSide.None) return EdgeSide.None;
            double len = across ? area.H : area.W, at = across ? y - area.T : x - area.L, zone = CornerShare * len;
            if (at <= zone) return across ? EdgeSide.Top : EdgeSide.Left;
            if (at >= len - zone) return across ? EdgeSide.Bottom : EdgeSide.Right;
            return EdgeSide.None;
        }

        public static double Along(EdgeBearing b, ScreenRect area)
        {
            bool across = b.Side == EdgeSide.Left || b.Side == EdgeSide.Right;
            if (across) return b.Corner == EdgeSide.Top ? area.T : b.Corner == EdgeSide.Bottom ? area.Bottom : b.Y;
            return b.Corner == EdgeSide.Left ? area.L : b.Corner == EdgeSide.Right ? area.Right : b.X;
        }

        private static bool Finite(double v) => !double.IsNaN(v) && !double.IsInfinity(v);

        private static bool Inside(ScreenPoint p, ScreenRect a) => !p.Behind && p.X >= a.L && p.X <= a.Right && p.Y >= a.T && p.Y <= a.Bottom;

        public static EdgeGuide Of(ScreenPoint place, double w, double h, double ptPerCm, (double SqueezeM, double BurstM) guide, LookState? look = null)
        {
            double off = OffM(place, w, h, ptPerCm);
            var (stage, t) = StageOf(off, guide.SqueezeM, guide.BurstM, look);
            var (side, x, y) = stage == EdgeStage.InView || stage == EdgeStage.Rest ? (EdgeSide.None, place.X, place.Y)
                : Exit(new ScreenPoint(w / 2, h / 2), place, w, h);
            return new EdgeGuide { Stage = stage, T = t, OffM = off, Side = side, X = x, Y = y };
        }

        public static double ScreenAboveCard(double screenH, double cardTop) =>
            double.IsNaN(cardTop) || cardTop <= 0 ? screenH : Math.Min(screenH, cardTop);

        public static EdgeGuide Always(ScreenPoint place, double w, double h)
        {
            var area = new ScreenRect(0, 0, w, h);
            var p = Toward(place, area);
            if (Inside(p, area)) return new EdgeGuide { Stage = EdgeStage.InView, Side = EdgeSide.None, X = p.X, Y = p.Y };
            var (side, x, y) = Exit(new ScreenPoint(w / 2, h / 2), p, area);
            return new EdgeGuide { Stage = EdgeStage.Squeeze, T = 0, OffM = 0, Side = side, X = x, Y = y };
        }

        public static double Squash(EdgeGuide g) => g == null || g.Stage != EdgeStage.Squeeze ? 1 : 1 - (1 - SqueezeMin) * Math.Max(0, Math.Min(1, g.T));

        public static double Blink(double timeS) => BlinkLow + (1 - BlinkLow) * (0.5 + 0.5 * Math.Cos(2 * Math.PI * timeS / BlinkS));

        public static double ChevronAlpha(EdgeStage stage, double timeS) =>
            stage == EdgeStage.Edge ? EdgeChevron * Blink(timeS) : stage == EdgeStage.Squeeze || stage == EdgeStage.Burst ? Blink(timeS) : 0;

        public static double PlateAlpha(EdgeStage stage) =>
            stage == EdgeStage.Edge ? EdgeChevron : stage == EdgeStage.Squeeze || stage == EdgeStage.Burst ? 1 : 0;

        public static double GlowAlpha(EdgeStage stage, bool glass, double timeS) =>
            stage == EdgeStage.Burst ? 1 : stage == EdgeStage.Squeeze ? (glass ? 1 : Blink(timeS)) : 0;

        public static double ChevronDeg(EdgeSide side) => side == EdgeSide.Left ? 180 : side == EdgeSide.Top ? 270 : side == EdgeSide.Bottom ? 90 : 0;
    }
}
