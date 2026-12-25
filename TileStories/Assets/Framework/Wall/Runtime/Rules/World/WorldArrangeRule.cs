// Several pieces at once: a gallery wall in the free area's points.
// The first piece (or the snapped anchor) is the hero; the others at 80 % / 60 % of their real size (never above it, floor MinCm on the long side: under it the floor wins, TooFar), laid outward alternating sides, then rows below (round an anchor with no room below: the rows above it); depth hero 0, the others LayerCm × 1 / 2 over WorldDepth.FrontCm. Tight: no air → overlap → smaller → overlap 40-50 % (a piece keeps 70 % of the floor uncovered) → smaller hero → the oldest non-hero back, the newcomer in its slot. Was (the last arrangement): kept slots stay, only newcomers are laid; no room beside them = Recompose (Moved counts the kept ones that moved). Covered = what the pieces in front of it (deeper layer, then newer) hide.
// Rank (optional, default = the order laid; WorldKeepRule.Values): the lowest is the hero, the highest kept, the lowest non-hero goes back first; FixedRank (optional): when even the top piece (the newcomer) has no slot, the hand-moved go back one by one, the lowest first (+∞ never), FixedBack names them. Pure (spec: U-WC2-STUDY5 gallery.js); Broken names each limit an arrangement breaks, and no solve it returns breaks one; one cover limit (the overlap in force) for the anchor, the hero and the hand-moved; obstacles leaving no room send all back; Fixed: pieces the visitor moved, kept where they are, covered like the others (their box inset by half the overlap share); RoleOf: returning = none, moved = obstacle (WorldLayer hands a moved, untouched-now piece as Fixed); no area = all Back, not Solved.
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    public readonly struct ArrangeShares
    {
        public readonly double Overlap, Max, LayerCm, MinCm;
        public readonly int AtMost;

        public ArrangeShares(double overlap, double max, double layerCm, double minCm = MinCmDefault, int atMost = AtMostDefault) =>
            (Overlap, Max, LayerCm, MinCm, AtMost) = (overlap, max, layerCm, minCm, atMost);

        public const double OverlapDefault = 0.1, MaxDefault = 0.5, LayerCmDefault = 5, MinCmDefault = 3, Step = 0.1, MaxCap = 0.9, LayerCmCap = 50, MinCmCap = 20, DefaultCm = 40;
        public const int AtMostDefault = 10, AtMostCap = 10;
        public static readonly ArrangeShares Default = new(OverlapDefault, MaxDefault, LayerCmDefault);

        public bool Valid => Overlap >= 0 && Max >= Overlap && Max <= MaxCap && LayerCm >= 0 && LayerCm <= LayerCmCap && MinCm > 0 && MinCm <= MinCmCap && AtMost >= 1 && AtMost <= AtMostCap;
    }

    public readonly struct ArrangePiece
    {
        public readonly string Id;
        public readonly double W, H;

        public ArrangePiece(string id, double w, double h) => (Id, W, H) = (id ?? "", w, h);

        public double Aspect => H > 0 ? W / H : 1;
    }

    public readonly struct ArrangeSlot
    {
        public readonly ScreenRect Rect;
        public readonly double Scale, DepthCm;
        public readonly int Tier;

        public ArrangeSlot(ScreenRect rect, double scale, double depthCm, int tier = 0) => (Rect, Scale, DepthCm, Tier) = (rect, scale, depthCm, tier);
    }

    public enum ArrangeRelief { None, Recompose, Air, Overlap, Shrink, Deep, Hero, Back }

    public sealed class ArrangeInput
    {
        public ScreenRect Area;
        public List<ArrangePiece> Pieces = new();
        public ScreenRect? Anchor;
        public List<ScreenRect> Obstacles = new();
        public List<ScreenRect> Fixed = new();
        public ScreenPoint? Near;
        public ArrangeShares Shares = ArrangeShares.Default;
        public double PtPerCm = WorldSizeRule.DpPerCm, Gap = 8;
        public Arrangement Was;
        public List<double> Rank, FixedRank;

        public double RankOf(int i) => Rank != null && i < Rank.Count ? Rank[i] : i;

        public int Top
        {
            get
            {
                int t = 0;
                for (int i = 1; i < (Pieces?.Count ?? 0); i++) if (RankOf(i) >= RankOf(t)) t = i;
                return t;
            }
        }

        internal ArrangeInput Without(IReadOnlyCollection<int> fixedGone)
        {
            var o = (ArrangeInput)MemberwiseClone();
            o.Fixed = (Fixed ?? new List<ScreenRect>()).Where((_, i) => !fixedGone.Contains(i)).ToList();
            o.FixedRank = null;
            return o;
        }

        public int Hero
        {
            get
            {
                int h = 0;
                for (int i = 1; i < (Pieces?.Count ?? 0); i++) if (RankOf(i) < RankOf(h)) h = i;
                return h;
            }
        }
    }

    public sealed class Arrangement
    {
        public readonly List<ArrangeSlot?> Slots = new();
        public readonly List<string> Ids = new();
        public readonly List<int> Back = new(), FixedBack = new();
        public double Overlap;
        public ArrangeRelief Relief;
        public int Moved;
        public bool TooFar, Solved;

        public ArrangeSlot? Of(string id)
        {
            int i = Ids.IndexOf(id);
            return i >= 0 ? Slots[i] : null;
        }

        public int Placed => Slots.Count(s => s.HasValue);
    }

    public enum ArrangeRole { None, Member, Anchor, Obstacle }

    public static class WorldArrangeRule
    {
        public const double AirShare = 0.06, DeepFrom = 0.3, SmallCovered = 0.3, Second = 0.8, Others = 0.6;
        private static readonly double[] SmallScales = { 1, 0.85, 0.7, 0.55 }, HeroScales = { 1, 0.9, 0.8, 0.7 };

        public static double HeroShare(int n) => n <= 1 ? 0.9 : n == 2 ? 0.62 : n == 3 ? 0.58 : n == 4 ? 0.55 : n <= 7 ? 0.5 : 0.45;

        private sealed class Box
        {
            public int I, Tier;
            public double X, Y, W, H;
            public bool Raised;
            public double R => X + W;
            public double B => Y + H;
        }

        public static Arrangement Of(ArrangeInput input)
        {
            var a = Solve(input);
            int nf = input.Fixed?.Count ?? 0;
            if (input.FixedRank == null || nf == 0 || (input.Pieces?.Count ?? 0) == 0) return a;
            int top = input.Top;
            if (!a.Back.Contains(top)) return a;
            var gone = new List<int>();
            foreach (int f in Enumerable.Range(0, nf).Where(i => !(i < input.FixedRank.Count && double.IsPositiveInfinity(input.FixedRank[i]))).OrderBy(i => i < input.FixedRank.Count ? input.FixedRank[i] : i).ThenBy(i => i))
            {
                gone.Add(f);
                var b = Solve(input.Without(gone));
                if (b.Back.Contains(top)) continue;
                b.FixedBack.AddRange(gone.OrderBy(x => x));
                return b;
            }
            return a;
        }

        private static Arrangement Solve(ArrangeInput input)
        {
            var sh = input.Shares.Valid ? input.Shares : ArrangeShares.Default;
            var pieces = input.Pieces ?? new List<ArrangePiece>();
            var a = Empty(pieces);
            int n = pieces.Count;
            if (n == 0) return a;
            var area = input.Area;
            if (area.W <= 0 || area.H <= 0)
            {
                for (int i = 0; i < n; i++) a.Back.Add(i);
                return a;
            }
            a.Solved = true;
            Arrangement held = null;
            if (input.Was != null)
            {
                var k = Empty(pieces);
                k.Solved = true;
                if (Keep(input, sh, k))
                {
                    if (k.Back.Count == 0) return k;
                    held = k;
                }
            }
            var fresh = Fresh(input, sh, pieces, a);
            return held != null && held.Placed >= fresh.Placed ? held : fresh;
        }

        private static Arrangement Empty(List<ArrangePiece> pieces)
        {
            var a = new Arrangement();
            foreach (var p in pieces) { a.Slots.Add(null); a.Ids.Add(p.Id); }
            return a;
        }

        private static Arrangement Fresh(ArrangeInput input, ArrangeShares sh, List<ArrangePiece> pieces, Arrangement a)
        {
            int n = pieces.Count;
            var area = input.Area;
            var roomsAt = new Dictionary<double, List<ScreenRect>>();
            List<ScreenRect> RoomsAt(double ov)
            {
                if (roomsAt.TryGetValue(ov, out var got)) return got;
                var hard = new List<ScreenRect>(input.Obstacles ?? new List<ScreenRect>());
                foreach (var f in input.Fixed ?? new List<ScreenRect>()) hard.Add(Inset(f, ov / 2));
                return roomsAt[ov] = Rooms(area, hard, input.Gap).OrderByDescending(r => r.W * r.H).ToList();
            }
            bool anchored = input.Anchor.HasValue;
            int total = n + (anchored ? 1 : 0);
            var steps = Overlaps(sh);
            for (int m = Math.Min(total, sh.AtMost); m >= 1; m--)
            {
                var kept = Kept(input, n, m, anchored);
                foreach (double hs in anchored ? new[] { 1.0 } : HeroScales)
                    foreach (bool deep in new[] { false, true })
                        foreach (double ss in SmallScales)
                            foreach (double ov in steps.Where(o => o > DeepFrom + 1e-9 == deep))
                                foreach (double air in new[] { AirShare, 0 })
                                    foreach (var room in RoomsAt(ov))
                                    {
                                        var laid = Compose(room, pieces, kept, input, sh, ov, air, ss, hs);
                                        if (laid == null) continue;
                                        for (int i = 0; i < n; i++) a.Slots[i] = null;
                                        Fill(a, laid, pieces, sh, ov);
                                        if (Broken(a, input).Count > 0) { a.TooFar = false; continue; }
                                        for (int i = 0; i < n; i++) if (!kept.Contains(i)) a.Back.Add(i);
                                        a.Relief = a.Back.Count > 0 ? ArrangeRelief.Back : hs < 1 ? ArrangeRelief.Hero : ov > DeepFrom + 1e-9 ? ArrangeRelief.Deep
                                            : ss < 1 ? ArrangeRelief.Shrink : ov > sh.Overlap + 1e-9 ? ArrangeRelief.Overlap : air == 0 ? ArrangeRelief.Air : ArrangeRelief.None;
                                        a.Moved = Moved(a, input.Was);
                                        if (a.Moved > 0 && a.Relief == ArrangeRelief.None) a.Relief = ArrangeRelief.Recompose;
                                        return a;
                                    }
            }
            for (int i = 0; i < n; i++) { a.Slots[i] = null; a.Back.Add(i); }
            a.Relief = ArrangeRelief.Back;
            return a;
        }

        private static List<double> Overlaps(ArrangeShares sh)
        {
            var o = new List<double>();
            for (double v = sh.Overlap; v <= sh.Max + 1e-9; v += ArrangeShares.Step) o.Add(Math.Round(v, 6));
            return o;
        }

        private static List<int> Kept(ArrangeInput input, int n, int m, bool anchored)
        {
            int others = m - 1, hero = anchored ? -1 : input.Hero;
            var kept = new List<int>();
            if (!anchored) kept.Add(hero);
            if (others <= 0) return kept;
            var ranked = Enumerable.Range(0, n).Where(i => i != hero).OrderBy(input.RankOf).ThenBy(i => i).ToList();
            var top = ranked.Skip(Math.Max(0, ranked.Count - others)).ToList();
            kept.AddRange(top.OrderBy(i => ranked.IndexOf(i) % others));
            return kept;
        }

        private static double Real(ArrangePiece p) => p.W;

        private static List<Box> Compose(ScreenRect A, List<ArrangePiece> pieces, List<int> kept, ArrangeInput input, ArrangeShares sh, double ov, double airShare, double ss, double hs)
        {
            double minPt = sh.MinCm * input.PtPerCm, gap = input.Gap;
            bool anchored = input.Anchor.HasValue;
            int m = kept.Count + (anchored ? 1 : 0);
            bool land = A.W > A.H * 1.1;
            Box hero;
            if (anchored)
            {
                var an = input.Anchor.Value;
                hero = new Box { I = -1, X = an.L, Y = an.T, W = an.W, H = an.H };
            }
            else
            {
                var p0 = pieces[kept[0]];
                double hw = Real(p0) * hs, hh = hw / p0.Aspect;
                double maxW = A.W * (land ? HeroShare(m) : 0.9), maxH = A.H * (land ? 0.9 : HeroShare(m));
                if (hw > maxW) { hw = maxW; hh = hw / p0.Aspect; }
                if (hh > maxH) { hh = maxH; hw = hh * p0.Aspect; }
                bool raised = false;
                if (Math.Max(hw, hh) < minPt)
                {
                    if (Math.Max(Real(p0), Real(p0) / p0.Aspect) >= minPt) return null;
                    (hw, hh, raised) = p0.Aspect >= 1 ? (minPt, minPt / p0.Aspect, true) : (minPt * p0.Aspect, minPt, true);
                    if (hw > A.W || hh > A.H) return null;
                }
                double nearX = input.Near?.X ?? A.L + A.W / 2;
                hero = new Box { I = kept[0], X = Clamp(nearX - hw / 2, A.L, A.Right - hw), Y = A.T + A.H * airShare, W = hw, H = hh, Raised = raised };
            }
            var out_ = new List<Box> { hero };
            var sats = new List<Box>();
            for (int j = anchored ? 0 : 1; j < kept.Count; j++)
            {
                var p = pieces[kept[j]];
                int tier = sats.Count == 0 ? 1 : 2;
                var (w, raised) = Want(p, tier, ss, minPt);
                sats.Add(new Box { I = kept[j], Tier = tier, W = w, H = w / p.Aspect, Raised = raised });
            }
            if (!anchored && sats.Count > 0)
            {
                double w1 = sats[0].W, tuck = ov * w1;
                double l = hero.X - A.L + tuck, r = A.Right - hero.R + tuck;
                if (l < w1 && r < w1 && A.W - hero.W + tuck >= w1 && A.Right - hero.W - (w1 - tuck) >= A.L) hero.X = A.L;
            }
            double HeroTuck(double w) => Math.Min(ov * w, ov * hero.W / 2);
            double y = hero.Y;
            int k = 0, guard = 0;
            while (k < sats.Count && guard++ < 12)
            {
                bool beside = y < hero.B - 0.5 * minPt;
                var row = new List<Box>();
                double L = hero.X, R = hero.R, wl = 0, wr = 0;
                bool heroL = beside, heroR = beside;
                int side = 0;
                while (k < sats.Count)
                {
                    var q = sats[k];
                    bool placed = false;
                    if (!beside && row.Count == 0)
                    {
                        double yy = Math.Max(y, hero.B + gap - Math.Min(ov * q.H, ov * hero.H));
                        double x = Clamp(hero.X + hero.W / 2 - q.W / 2, A.L, A.Right - q.W);
                        if (x >= A.L - 0.5 && x + q.W <= A.Right + 0.5)
                        {
                            (q.X, q.Y, L, R, wl, wr, placed) = (x, yy, x, x + q.W, q.W, q.W, true);
                        }
                    }
                    else
                    {
                        double yy = beside ? y : row[0].Y;
                        foreach (int sd in side % 2 == 0 ? new[] { 0, 1 } : new[] { 1, 0 })
                        {
                            if (sd == 0)
                            {
                                double x = L - q.W + (heroL ? HeroTuck(q.W) : ov * wl);
                                if (x >= A.L - 0.5) { (q.X, q.Y, L, wl, heroL, side, placed) = (x, yy, x, q.W, false, 1, true); break; }
                            }
                            else
                            {
                                double x = R - (heroR ? HeroTuck(q.W) : ov * wr);
                                if (x + q.W <= A.Right + 0.5) { (q.X, q.Y, R, wr, heroR, side, placed) = (x, yy, x + q.W, q.W, false, 0, true); break; }
                            }
                        }
                    }
                    if (!placed) break;
                    row.Add(q);
                    out_.Add(q);
                    k++;
                }
                if (row.Count == 0 && !beside) return null;
                y = (row.Count > 0 ? row.Max(b => b.B) : hero.B) + gap;
                if (beside && y < hero.B && row.Count == 0) y = hero.B + gap;
            }
            if (k < sats.Count) return null;
            if (anchored && out_.Any(b => b.B > A.Bottom + 0.5))
            {
                double top = hero.Y - gap;
                foreach (var row in out_.Where(b => b.I >= 0 && b.Y > hero.Y + hero.H / 2).GroupBy(b => Math.Round(b.Y)).OrderBy(g => g.Key).Where(g => g.Max(b => b.B) > A.Bottom + 0.5).ToList())
                {
                    double rh = row.Max(b => b.H), y0 = Math.Max(A.T, top - rh + Math.Min(ov * rh, ov * hero.H));
                    foreach (var b in row) b.Y = y0;
                    top = y0 - gap;
                }
            }
            if (out_.Any(b => b.B > A.Bottom + 0.5)) return null;
            if (out_.Skip(1).Any(b => Math.Max(b.W, b.H) * (1 - ov) < (1 - SmallCovered) * minPt - 0.5)) return null;
            if (!anchored)
            {
                double x0 = out_.Min(b => b.X), x1 = out_.Max(b => b.R), y0 = out_.Min(b => b.Y), y1 = out_.Max(b => b.B);
                double near = input.Near?.X ?? A.L + A.W / 2;
                double dx = Clamp(near - (x1 - x0) / 2, A.L, A.Right - (x1 - x0)) - x0, dy = A.T + (A.H - (y1 - y0)) / 2 - y0;
                foreach (var b in out_) { b.X += dx; b.Y += dy; }
            }
            return out_;
        }

        private static (double w, bool raised) Want(ArrangePiece p, int tier, double ss, double minPt)
        {
            double real = Real(p), w = real * (tier == 1 ? Second : Others) * ss;
            if (Math.Max(w, w / p.Aspect) < minPt) w = p.Aspect >= 1 ? minPt : minPt * p.Aspect;
            bool raised = w > real + 1e-9;
            return (w, raised);
        }

        private static void Fill(Arrangement a, List<Box> laid, List<ArrangePiece> pieces, ArrangeShares sh, double ov)
        {
            int j = 0;
            foreach (var b in laid)
            {
                if (b.I < 0) continue;
                double depth = b.Tier == 0 ? 0 : sh.LayerCm * (1 + j++ % 2);
                var p = pieces[b.I];
                a.Slots[b.I] = new ArrangeSlot(new ScreenRect(b.X, b.Y, b.W, b.H), p.W > 0 ? b.W / p.W : 1, depth, b.Tier);
                a.TooFar |= b.Raised;
            }
            a.Overlap = ov;
        }

        private static int Moved(Arrangement now, Arrangement was)
        {
            if (was == null) return 0;
            int moved = 0;
            for (int i = 0; i < now.Ids.Count; i++)
                if (now.Slots[i] is ArrangeSlot s && was.Of(now.Ids[i]) is ArrangeSlot w && !Same(s.Rect, w.Rect)) moved++;
            return moved;
        }

        private static bool Same(ScreenRect a, ScreenRect b) => Math.Abs(a.L - b.L) < 1 && Math.Abs(a.T - b.T) < 1 && Math.Abs(a.W - b.W) < 1 && Math.Abs(a.H - b.H) < 1;

        private static bool Keep(ArrangeInput input, ArrangeShares sh, Arrangement a)
        {
            var was = input.Was;
            var pieces = input.Pieces;
            int n = pieces.Count;
            bool anchored = input.Anchor.HasValue;
            double minPt = sh.MinCm * input.PtPerCm, ov = was.Overlap > 0 ? was.Overlap : sh.Overlap;
            if (!anchored && (was.Of(pieces[input.Hero].Id) is not ArrangeSlot h || h.Tier != 0)) return false;
            var placed = new List<(int i, ScreenRect r, double depth, int tier)>();
            ScreenRect? hero = anchored ? input.Anchor : null;
            var fresh = new List<int>();
            for (int i = 0; i < n; i++)
            {
                if (!(was.Of(pieces[i].Id) is ArrangeSlot s)) { fresh.Add(i); continue; }
                var r = s.Rect;
                if (!Inside(r, input.Area) || Meets(r, input.Obstacles) || Over(r, input.Fixed) > ov + 1e-6 || r.W > Real(pieces[i]) * 1.02 + 0.5 && Math.Max(r.W, r.H) > minPt + 0.5) return false;
                if (anchored && Share(r, input.Anchor.Value) > ov + 1e-6) return false;
                placed.Add((i, r, s.DepthCm, s.Tier));
                if (s.Tier == 0 && !anchored) hero = r;
            }
            if (fresh.Count == 0)
            {
                Apply(a, placed, pieces, was, ArrangeRelief.None);
                if (Broken(a, input).Count == 0) return true;
                for (int i = 0; i < n; i++) a.Slots[i] = null;
                return false;
            }
            var back = new List<int>();
            int Count() => placed.Count + (anchored ? 1 : 0);
            double ss = 1;
            foreach (var (i, r, _, tier) in placed)
                if (tier != 0) ss = Math.Min(ss, r.W / (Real(pieces[i]) * (tier == 1 ? Second : Others)));
            ss = Math.Max(SmallScales[SmallScales.Length - 1], ss);
            foreach (int i in fresh)
            {
                var p = pieces[i];
                int tier = placed.Any(x => x.tier != 0) ? 2 : 1;
                ScreenRect? freed = null;
                while (Count() + 1 > sh.AtMost && Oldest(placed, input) is int o) { freed = placed[o].r; back.Add(placed[o].i); placed.RemoveAt(o); }
                ScreenRect? Try()
                {
                    foreach (double f in SmallScales)
                    {
                        var (w, _) = Want(p, tier, ss * f, minPt);
                        if (w > Real(p) + 1e-9) return null;
                        var at = Find(input, placed, hero, anchored, w, w / p.Aspect, ov, freed);
                        if (at != null) return at;
                    }
                    return null;
                }
                var spot = Try();
                if (spot == null && Oldest(placed, input) is int old)
                {
                    freed = placed[old].r;
                    back.Add(placed[old].i);
                    placed.RemoveAt(old);
                    spot = Try() ?? Fit(freed.Value, p, tier, ss, minPt);
                    if (spot is ScreenRect fit && placed.Any(x => Share(fit, x.r) > ov + 1e-6)) spot = null;
                }
                if (spot == null) return false;
                int sats = placed.Count(x => x.tier != 0);
                placed.Add((i, spot.Value, sh.LayerCm * (1 + sats % 2), tier));
            }
            Apply(a, placed, pieces, was, back.Count > 0 ? ArrangeRelief.Back : ArrangeRelief.None);
            a.Back.AddRange(back.OrderBy(x => x));
            if (Broken(a, input).Count == 0) return true;
            for (int i = 0; i < n; i++) a.Slots[i] = null;
            a.Back.Clear();
            return false;
        }

        private static ScreenRect? Fit(ScreenRect freed, ArrangePiece p, int tier, double ss, double minPt)
        {
            double w = Math.Min(Math.Min(freed.W, freed.H * p.Aspect), Want(p, tier, ss, minPt).w), h = w / p.Aspect;
            return Math.Max(w, h) < minPt - 0.5 ? null : new ScreenRect(freed.L + (freed.W - w) / 2, freed.T + (freed.H - h) / 2, w, h);
        }

        private static int? Oldest(List<(int i, ScreenRect r, double depth, int tier)> placed, ArrangeInput input)
        {
            int? o = null;
            for (int k = 0; k < placed.Count; k++)
                if (placed[k].tier != 0 && (o == null || input.RankOf(placed[k].i) < input.RankOf(placed[o.Value].i))) o = k;
            return o;
        }

        private static ScreenRect? Find(ArrangeInput input, List<(int i, ScreenRect r, double depth, int tier)> placed, ScreenRect? hero, bool anchored, double w, double h, double ov, ScreenRect? freed)
        {
            var others = placed.Select(x => x.r).ToList();
            if (anchored) others.Add(input.Anchor.Value);
            var cands = new List<ScreenRect>();
            if (freed is ScreenRect f) cands.Add(new ScreenRect(f.L + f.W / 2 - w / 2, f.T + f.H / 2 - h / 2, w, h));
            foreach (var q in others)
            {
                double tuck = ov * (hero.HasValue && q.Equals(hero.Value) ? Math.Min(w, q.W / 2) : q.W);
                double below = q.Bottom + input.Gap - Math.Min(ov * h, ov * q.H), above = q.T - input.Gap - h + Math.Min(ov * h, ov * q.H);
                foreach (double y in new[] { q.T, q.Bottom - h })
                {
                    cands.Add(new ScreenRect(q.L - w + tuck, y, w, h));
                    cands.Add(new ScreenRect(q.Right - tuck, y, w, h));
                }
                foreach (double y in new[] { below, above })
                    foreach (double x in new[] { q.L + q.W / 2 - w / 2, q.L, q.Right - w })
                        cands.Add(new ScreenRect(x, y, w, h));
            }
            var c0 = hero ?? input.Area;
            double cx = c0.L + c0.W / 2, cy = c0.T + c0.H / 2;
            ScreenRect? best = null;
            double bestD = double.MaxValue;
            foreach (var c in cands)
            {
                if (!Inside(c, input.Area) || Meets(c, input.Obstacles) || (input.Fixed ?? new List<ScreenRect>()).Any(f => Share(c, f) > ov + 1e-6)) continue;
                bool ok = true;
                foreach (var q in others)
                    if (Share(c, q) > ov + 1e-6) { ok = false; break; }
                if (!ok) continue;
                double d = Math.Abs(c.L + c.W / 2 - cx) + Math.Abs(c.T + c.H / 2 - cy);
                if (freed.HasValue && c.Equals(cands[0])) d = -1;
                if (d < bestD) (best, bestD) = (c, d);
            }
            return best;
        }

        private static void Apply(Arrangement a, List<(int i, ScreenRect r, double depth, int tier)> placed, List<ArrangePiece> pieces, Arrangement was, ArrangeRelief relief)
        {
            foreach (var (i, r, depth, tier) in placed)
                a.Slots[i] = new ArrangeSlot(r, pieces[i].W > 0 ? r.W / pieces[i].W : 1, depth, tier);
            a.Overlap = was.Overlap;
            a.Relief = relief;
            a.TooFar = placed.Any(x => x.r.W > pieces[x.i].W * 1.02 + 0.5);
            a.Moved = 0;
        }

        private static bool Inside(ScreenRect r, ScreenRect area) =>
            r.L >= area.L - 0.5 && r.Right <= area.Right + 0.5 && r.T >= area.T - 0.5 && r.Bottom <= area.Bottom + 0.5;

        public static double Share(ScreenRect a, ScreenRect b)
        {
            double w = Math.Min(a.Right, b.Right) - Math.Max(a.L, b.L), h = Math.Min(a.Bottom, b.Bottom) - Math.Max(a.T, b.T);
            double small = Math.Min(a.W * a.H, b.W * b.H);
            return w > 0 && h > 0 && small > 0 ? w * h / small : 0;
        }

        public static List<string> Broken(Arrangement a, ArrangeInput input)
        {
            var sh = input.Shares.Valid ? input.Shares : ArrangeShares.Default;
            double minPt = sh.MinCm * input.PtPerCm;
            var o = new List<string>();
            var slots = new List<(int i, ArrangeSlot s)>();
            for (int i = 0; i < a.Slots.Count; i++) if (a.Slots[i] is ArrangeSlot s) slots.Add((i, s));
            bool anchored = input.Anchor.HasValue;
            if (slots.Count + (anchored ? 1 : 0) > sh.AtMost) o.Add("cap");
            int hi = input.Hero;
            if (!anchored && slots.Count > 0 && (a.Back.Contains(hi) || !(a.Slots[hi] is ArrangeSlot h0) || h0.Tier != 0)) o.Add("hero");
            foreach (var (i, s) in slots)
            {
                var r = s.Rect;
                var p = input.Pieces[i];
                double lng = Math.Max(r.W, r.H);
                if (!Inside(r, input.Area)) o.Add("outside");
                if (Meets(r, input.Obstacles)) o.Add("obstacle");
                if (lng < minPt - 0.5) o.Add("floor");
                if (r.W > p.W * 1.02 + 0.5 && lng > minPt + 0.5) o.Add("ceiling");
                if (s.Tier != 0 && r.W > p.W * (s.Tier == 1 ? Second : Others) * 1.02 + 0.5 && lng > minPt + 0.5) o.Add("tier");
                bool layered = s.Tier == 0 ? Math.Abs(s.DepthCm) < 1e-6 : Math.Abs(s.DepthCm - sh.LayerCm) < 1e-6 || Math.Abs(s.DepthCm - 2 * sh.LayerCm) < 1e-6;
                if (!layered) o.Add("layers");
                double covered = 0;
                foreach (var (k, t) in slots)
                    if (k != i && (t.DepthCm > s.DepthCm + 1e-6 || Math.Abs(t.DepthCm - s.DepthCm) < 1e-6 && k > i)) covered += Over(r, t.Rect);
                if (covered > sh.Max + 0.01) o.Add("covered");
                foreach (var (k, t) in slots)
                    if (k > i && Share(r, t.Rect) > Math.Max(a.Overlap, sh.Overlap) + 0.02) o.Add("overlap");
                if (lng * (1 - covered) < (1 - SmallCovered) * minPt - 0.5) o.Add("small");
            }
            if (anchored && slots.Sum(x => Over(input.Anchor.Value, x.s.Rect)) > sh.Max + 0.01) o.Add("covered");
            foreach (var f in input.Fixed ?? new List<ScreenRect>())
                if (slots.Sum(x => Over(f, x.s.Rect)) > sh.Max + 0.01) o.Add("covered");
            return o.Distinct().ToList();
        }

        private static ScreenRect Inset(ScreenRect r, double share) => new(r.L + r.W * share, r.T + r.H * share, r.W * (1 - 2 * share), r.H * (1 - 2 * share));

        private static double Over(ScreenRect a, IReadOnlyList<ScreenRect> by)
        {
            double o = 0;
            if (by != null) foreach (var b in by) o += Over(b, a);
            return o;
        }

        private static double Over(ScreenRect a, ScreenRect by)
        {
            double w = Math.Min(a.Right, by.Right) - Math.Max(a.L, by.L), h = Math.Min(a.Bottom, by.Bottom) - Math.Max(a.T, by.T);
            return w > 0 && h > 0 && a.W * a.H > 0 ? w * h / (a.W * a.H) : 0;
        }

        public static ArrangeRole RoleOf(bool returning, bool moved, bool hasSpot, bool snapped) =>
            returning ? ArrangeRole.None : moved ? ArrangeRole.Obstacle : !hasSpot ? ArrangeRole.Member : snapped ? ArrangeRole.Anchor : ArrangeRole.Obstacle;

        public static List<ScreenRect> Rooms(ScreenRect area, IReadOnlyList<ScreenRect> obstacles, double gap)
        {
            var rooms = new List<ScreenRect> { area };
            if (obstacles != null)
                foreach (var o in obstacles)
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
            return rooms;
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
