// Several pieces at once: one grid in the free area's points.
// Every piece one height, a row's newer piece over Overlap of the older's width, the newest last and StepCm nearer; columns × rows that give the tallest piece (a tie: fewer rows, then more columns, then the room nearest); under Floor the overlap grows by Step up to Max, then the oldest goes back (Back). A snapped piece is the anchor: the floats go in the largest room round it, over at most Overlap of its sides, never its bar.
// Pure, any device: floats-only start at the room's top, centred on near (the oldest at depth 0); RoleOf: returning = none, moved = obstacle; no area = all Back, not Solved.
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Wall
{
    public readonly struct ArrangeShares
    {
        public readonly double Overlap, Max, StepCm;

        public ArrangeShares(double overlap, double max, double stepCm) => (Overlap, Max, StepCm) = (overlap, max, stepCm);

        public const double OverlapDefault = 0.1, MaxDefault = 0.5, StepCmDefault = 10, Step = 0.1, MaxCap = 0.9, StepCmCap = 50;
        public static readonly ArrangeShares Default = new(OverlapDefault, MaxDefault, StepCmDefault);

        public bool Valid => Overlap >= 0 && Max >= Overlap && Max <= MaxCap && StepCm >= 0 && StepCm <= StepCmCap;
    }

    public readonly struct ArrangeBox
    {
        public readonly double W, H, BarH;

        public ArrangeBox(double w, double h, double barH) => (W, H, BarH) = (w, h, barH);

        public double Aspect => H > 0 ? W / H : 1;
    }

    public readonly struct ArrangeSlot
    {
        public readonly ScreenRect Rect;
        public readonly double Scale, DepthCm;

        public ArrangeSlot(ScreenRect rect, double scale, double depthCm) => (Rect, Scale, DepthCm) = (rect, scale, depthCm);
    }

    public sealed class Arrangement
    {
        public readonly List<ArrangeSlot?> Slots = new();
        public readonly List<int> Back = new();
        public double Overlap;
        public int Columns, Rows;
        public bool Solved;
    }

    public enum ArrangeRole { None, Member, Anchor, Obstacle }

    public static class WorldArrangeRule
    {
        public static Arrangement Of(ScreenRect area, IReadOnlyList<ArrangeBox> pieces, ScreenRect? anchor, IReadOnlyList<ScreenRect> obstacles,
            ScreenPoint near, ArrangeShares shares, double floor, double gap)
        {
            if (!shares.Valid) shares = ArrangeShares.Default;
            var a = new Arrangement();
            int n = pieces?.Count ?? 0;
            for (int i = 0; i < n; i++) a.Slots.Add(null);
            if (n == 0) return a;
            if (area.W <= 0 || area.H <= 0)
            {
                for (int i = 0; i < n; i++) a.Back.Add(i);
                return a;
            }
            a.Solved = true;
            var rooms = Rooms(area, anchor, obstacles, shares.Overlap, gap);
            int first = 0;
            while (true)
            {
                var kept = new List<ArrangeBox>();
                for (int i = first; i < n; i++) kept.Add(pieces[i]);
                double least = double.MaxValue;
                foreach (var b in kept) least = Math.Min(least, Math.Min(b.W, b.H));
                double fl = Math.Min(floor, least);
                var best = Best(rooms, kept, shares, fl, gap, anchor, near, out double o);
                bool last = first == n - 1;
                if (best.h <= 0) { a.Back.Add(first++); if (first == n) return a; continue; }
                if (best.h * MinAspect(kept) < fl - 1e-6 && !last) { a.Back.Add(first++); continue; }
                Place(a, kept, first, best.room, best.cols, best.h, o, gap, anchor, near, shares.StepCm);
                return a;
            }
        }

        private static double MinAspect(List<ArrangeBox> kept)
        {
            double m = 1;
            foreach (var b in kept) m = Math.Min(m, b.Aspect);
            return m;
        }

        private static (ScreenRect room, int cols, double h) Best(List<ScreenRect> rooms, List<ArrangeBox> kept, ArrangeShares shares, double floor, double gap,
            ScreenRect? anchor, ScreenPoint near, out double overlap)
        {
            (ScreenRect room, int cols, double h) found = (default, 0, 0);
            overlap = shares.Overlap;
            for (double o = shares.Overlap; o <= shares.Max + 1e-9; o += ArrangeShares.Step)
            {
                (ScreenRect room, int cols, double h) best = (default, 0, 0);
                double bestNear = double.MaxValue;
                foreach (var room in rooms)
                    for (int c = 1; c <= kept.Count; c++)
                    {
                        double h = Height(room, kept, c, o, gap);
                        if (h <= 0) continue;
                        double d = Distance(room, anchor, near);
                        if (h > best.h + 1e-6 || best.cols > 0 && Math.Abs(h - best.h) < 1e-6 && Better(kept.Count, c, best.cols, d, bestNear))
                            (best, bestNear) = ((room, c, h), d);
                    }
                if (found.cols == 0 || best.h > found.h + 1e-6) (found, overlap) = (best, o);
                if (best.h * MinAspect(kept) >= floor - 1e-6) { (found, overlap) = (best, o); break; }
            }
            return found;
        }

        private static bool Better(int n, int cols, int was, double near, double wasNear)
        {
            int r = Rows(n, cols), w = Rows(n, was);
            if (r != w) return r < w;
            if (cols != was) return cols > was;
            return near < wasNear - 1e-6;
        }

        public static int Rows(int n, int cols) => cols <= 0 ? 0 : (n + cols - 1) / cols;

        private static double Height(ScreenRect room, List<ArrangeBox> kept, int cols, double o, double gap)
        {
            int rows = Rows(kept.Count, cols);
            double h = double.MaxValue, bar = 0;
            foreach (var b in kept) h = Math.Min(h, b.H);
            for (int r = 0; r < rows; r++)
            {
                double units = RowUnits(kept, r * cols, Math.Min(kept.Count, (r + 1) * cols), o);
                if (units > 0) h = Math.Min(h, room.W / units);
            }
            foreach (var b in kept) bar = Math.Max(bar, b.BarH);
            double tall = (room.H - rows * (bar + gap) + gap) / rows;
            h = Math.Min(h, tall);
            return h > 0 && h < double.MaxValue ? h : 0;
        }

        private static double RowUnits(List<ArrangeBox> kept, int from, int to, double o)
        {
            double u = 0;
            for (int i = from; i < to; i++) u += kept[i].Aspect - (i > from ? o * kept[i - 1].Aspect : 0);
            return u;
        }

        private static double Distance(ScreenRect room, ScreenRect? anchor, ScreenPoint near)
        {
            double x = anchor.HasValue ? anchor.Value.L + anchor.Value.W / 2 : near.X, y = anchor.HasValue ? anchor.Value.T + anchor.Value.H / 2 : near.Y;
            double cx = Math.Max(room.L, Math.Min(room.Right, x)), cy = Math.Max(room.T, Math.Min(room.Bottom, y));
            return Math.Abs(cx - x) + Math.Abs(cy - y);
        }

        private static void Place(Arrangement a, List<ArrangeBox> kept, int first, ScreenRect room, int cols, double h, double o, double gap, ScreenRect? anchor, ScreenPoint near, double stepCm)
        {
            int rows = Rows(kept.Count, cols);
            double bar = 0, wide = 0;
            foreach (var b in kept) bar = Math.Max(bar, b.BarH);
            for (int r = 0; r < rows; r++) wide = Math.Max(wide, h * RowUnits(kept, r * cols, Math.Min(kept.Count, (r + 1) * cols), o));
            double tall = rows * (h + bar + gap) - gap;
            double cx = anchor.HasValue ? anchor.Value.L + anchor.Value.W / 2 : near.X, cy = anchor.HasValue ? anchor.Value.T + anchor.Value.H / 2 : near.Y;
            double x0 = Clamp(cx - wide / 2, room.L, room.Right - wide);
            double y0 = anchor.HasValue ? Clamp(cy - tall / 2, room.T, room.Bottom - tall) : room.T;
            if (anchor.HasValue)
            {
                var an = anchor.Value;
                if (room.Right <= an.L + an.W * 0.5) x0 = room.Right - wide;
                else if (room.L >= an.L + an.W * 0.5) x0 = room.L;
            }
            for (int r = 0; r < rows; r++)
            {
                int from = r * cols, to = Math.Min(kept.Count, from + cols);
                double rowW = h * RowUnits(kept, from, to, o), x = x0 + (wide - rowW) / 2, y = y0 + r * (h + bar + gap);
                for (int i = from; i < to; i++)
                {
                    double w = h * kept[i].Aspect;
                    if (i > from) x -= o * h * kept[i - 1].Aspect;
                    int k = first + i;
                    double depth = (anchor.HasValue ? i + 1 : i) * stepCm;
                    a.Slots[k] = new ArrangeSlot(new ScreenRect(x, y, w, h), kept[i].H > 0 ? h / kept[i].H : 1, depth);
                    x += w;
                }
            }
            a.Overlap = o;
            a.Columns = cols;
            a.Rows = rows;
        }

        public static ArrangeRole RoleOf(bool returning, bool moved, bool hasSpot, bool snapped) =>
            returning ? ArrangeRole.None : moved ? ArrangeRole.Obstacle : !hasSpot ? ArrangeRole.Member : snapped ? ArrangeRole.Anchor : ArrangeRole.Obstacle;

        public static List<ScreenRect> Rooms(ScreenRect area, ScreenRect? anchor, IReadOnlyList<ScreenRect> obstacles, double overlap, double gap)
        {
            var hard = new List<ScreenRect>();
            if (obstacles != null) hard.AddRange(obstacles);
            if (anchor.HasValue)
            {
                var an = anchor.Value;
                double dx = an.W * overlap, dy = an.H * overlap;
                hard.Add(new ScreenRect(an.L + dx, an.T + dy, Math.Max(0, an.W - 2 * dx), Math.Max(0, an.H - dy)));
            }
            var rooms = new List<ScreenRect> { area };
            foreach (var o in hard)
            {
                var next = new List<ScreenRect>();
                foreach (var r in rooms)
                {
                    if (!Meets(r, o, gap)) { next.Add(r); continue; }
                    Add(next, new ScreenRect(r.L, r.T, o.L - gap - r.L, r.H));
                    Add(next, new ScreenRect(o.Right + gap, r.T, r.Right - o.Right - gap, r.H));
                    Add(next, new ScreenRect(r.L, r.T, r.W, o.T - gap - r.T));
                    Add(next, new ScreenRect(r.L, o.Bottom + gap, r.W, r.Bottom - o.Bottom - gap));
                }
                rooms = next;
            }
            return rooms.Count > 0 ? rooms : new List<ScreenRect> { area };
        }

        private static void Add(List<ScreenRect> rooms, ScreenRect r)
        {
            if (r.W > 1 && r.H > 1) rooms.Add(r);
        }

        public static double Covered(ScreenRect older, ScreenRect newer) =>
            older.W > 0 ? Math.Max(0, Math.Min(older.Right, newer.Right) - Math.Max(older.L, newer.L)) / older.W : 0;

        public static bool Meets(ScreenRect r, ScreenRect o, double gap = 0) =>
            r.L < o.Right + gap && r.Right + gap > o.L && r.T < o.Bottom + gap && r.Bottom + gap > o.T;

        public static bool Meets(ScreenRect r, IReadOnlyList<ScreenRect> others, double gap = 0)
        {
            if (others == null) return false;
            foreach (var o in others)
                if (Meets(r, o, gap)) return true;
            return false;
        }

        private static double Clamp(double v, double lo, double hi) => hi < lo ? lo : Math.Max(lo, Math.Min(hi, v));
    }
}
