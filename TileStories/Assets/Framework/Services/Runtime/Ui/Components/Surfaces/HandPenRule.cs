// The Playful hand line's pen: fine, soft, irregular, tapered, overshooting its start.
// AT-210 fine-liner with pressure; AT-262/275 brush (kit_types.html brushPath: wobble waves 3, 8, 19 a loop, width waves 2 and 11),
// thinner into the corners; a focus ring is a second stroke a gap outside; KIT-FIX: the outline itself bends (HandShape: slow waves, uneven corners) and the face, glass, light and ink all follow that one shape.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public sealed class HandPen
    {
        public double CornerThin, Seam, InkShare = 1, Swell = 1;
        public bool Brush;
        public double Wobble, WidthSlow, WidthFast, Taper, TaperFloor, Step, Overshoot, Drift, Soft;
        public double ShapeWobble, ShapeWaves, CornerJitter;

        public bool Plain => !Brush && CornerThin <= 0 && Seam <= 0 && InkShare >= 1;

        public string Key() => $"{CornerThin:0.##}/{Seam:0.##}/{InkShare:0.##}/{Swell:0.##}" +
            (Brush ? $"|b{Wobble:0.##}/{WidthSlow:0.##}/{WidthFast:0.##}/{Taper:0.#}/{TaperFloor:0.##}/{Step:0.#}/{Overshoot:0.#}/{Drift:0.#}/{Soft:0.##}|s{ShapeWobble:0.##}/{ShapeWaves:0.#}/{CornerJitter:0.##}" : "");
    }

    public static class HandPenRule
    {
        private const double Wave1 = 3, Wave2 = 8, Wave3 = 19, Share1 = 0.55, Share2 = 0.3, Share3 = 0.15, SlowWaves = 2, FastWaves = 11;
        private const double SmallSide = 110, LeastWobble = 0.35, SoftInk = 0.35, Turn = 6.28;

        public static bool Brushes(HandSpec s) =>
            s.Pen is { Brush: true } && s.Tail == null && s.Edge == null &&
            (s.Shape == HandShapeKind.Box || s.Shape == HandShapeKind.Pill || s.Shape == HandShapeKind.Circle);

        public static void Brush(HandGeometry geo, HandSpec s, Func<double> R)
        {
            var pen = s.Pen;
            var (left, right) = BrushSides(s, R);
            var ink = s.Ink;
            if (pen.Soft > 0)
            {
                var (softLeft, softRight) = Widen(left, right, pen.Soft * 2);
                var soft = ink;
                soft.a *= (float)SoftInk;
                geo.Polys.Add(new HandPoly { Points = Closed(softLeft, softRight), Fill = soft });
            }
            geo.Polys.Add(new HandPoly { Points = Closed(left, right), Fill = ink, Shade = s.Shade });
            geo.Ink = ink;
            float o = (float)Math.Ceiling(s.Lw * (1 + pen.WidthSlow + pen.WidthFast) / 2 + pen.Wobble + pen.Drift + pen.Soft * 2 + (HandShape.Of(s)?.Reach ?? 0) + 1);
            if (s.Ring.a > 0) o += Ring(geo, s, R);
            geo.Top = o; geo.Bottom = o; geo.Left = o; geo.Right = o;
        }

        private static float Ring(HandGeometry geo, HandSpec s, Func<double> R)
        {
            double g = (s.RingGap > 0 ? s.RingGap : 3) + s.Lw;
            var ring = new HandSpec { Shape = s.Shape, W = s.W + 2 * g, H = s.H + 2 * g, R = s.R + g, Seed = s.Seed + 7, Lw = s.Lw, Pen = s.Pen };
            var (left, right) = BrushSides(ring, R);
            var at = V(-g, -g);
            for (int i = 0; i < left.Count; i++) left[i] += at;
            for (int i = 0; i < right.Count; i++) right[i] += at;
            geo.Polys.Add(new HandPoly { Points = Closed(left, right), Fill = s.Ring });
            return (float)Math.Ceiling(g + s.Lw);
        }

        public static (List<Vector2> left, List<Vector2> right) BrushSides(HandSpec s, Func<double> R)
        {
            var pen = s.Pen;
            double w = s.W, h = s.H, st = Math.Max(0.5, pen.Step);
            double r = Math.Min(s.Shape == HandShapeKind.Box ? s.R : Math.Min(w, h) / 2, Math.Min(w / 2, h / 2));
            double amp = pen.Wobble * Math.Max(LeastWobble, Math.Min(1, Math.Min(w, h) / SmallSide));
            var P = new List<double[]>();
            double walked = 0;
            var shape = HandShape.Of(s);
            void Ln(double x0, double y0, double x1, double y1, double nx, double ny)
            {
                double len = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
                int n = (int)Math.Max(0, Math.Round(len / st));
                for (int i = 0; i < n; i++) { double t = (double)i / n; P.Add(new[] { x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, nx, ny, walked + len * t }); }
                walked += len;
            }
            void Arc(double cx, double cy, double a0)
            {
                int n = (int)Math.Max(3, Math.Round(Math.PI / 2 * r / st));
                for (int i = 0; i < n; i++) { double a = a0 + Math.PI / 2 * i / n; P.Add(new[] { cx + r * Math.Cos(a), cy + r * Math.Sin(a), Math.Cos(a), Math.Sin(a), walked + Math.PI / 2 * r * i / n }); }
                walked += Math.PI / 2 * r;
            }
            Ln(r, 0, w - r, 0, 0, -1); Arc(w - r, r, -Math.PI / 2);
            Ln(w, r, w, h - r, 1, 0); Arc(w - r, h - r, 0);
            Ln(w - r, h, r, h, 0, 1); Arc(r, h - r, Math.PI / 2);
            Ln(0, h - r, 0, r, -1, 0); Arc(r, r, Math.PI);
            int N = P.Count;
            double f1 = R() * Turn, f2 = R() * Turn, f3 = R() * Turn, f4 = R() * Turn;
            int s0 = (int)Math.Floor(R() * N), o = (int)Math.Max(1, Math.Round(pen.Overshoot / st)), T = N + o;
            double taper = Math.Max(1, pen.Taper);
            var left = new List<Vector2>(T + 1);
            var right = new List<Vector2>(T + 1);
            for (int k = 0; k <= T; k++)
            {
                var p = P[(s0 + k) % N];
                double t = (double)k / N;
                double off = amp * (Share1 * Math.Sin(Turn * t * Wave1 + f1) + Share2 * Math.Sin(Turn * t * Wave2 + f2) + Share3 * Math.Sin(Turn * t * Wave3 + f4));
                if (k > N) off += (double)(k - N) / o * pen.Drift;
                if (shape != null) off += shape.Offset(p[4] / shape.Perimeter);
                double wd = Width(s.Lw, pen, t, f1, f3) * Taper(pen, k, T, taper);
                double cx = p[0] + p[2] * off, cy = p[1] + p[3] * off;
                left.Add(V(cx + p[2] * wd / 2, cy + p[3] * wd / 2));
                right.Add(V(cx - p[2] * wd / 2, cy - p[3] * wd / 2));
            }
            return (left, right);
        }

        public static double Width(double lw, HandPen pen, double t, double f1, double f3) =>
            lw * (1 + pen.WidthSlow * Math.Sin(Turn * t * SlowWaves + f3) + pen.WidthFast * Math.Sin(Turn * t * FastWaves + f1));

        public static double Taper(HandPen pen, int k, int last, double steps) =>
            pen.TaperFloor + (1 - pen.TaperFloor) * Math.Min(1, Math.Min(k / steps, (last - k) / steps));

        private static (List<Vector2>, List<Vector2>) Widen(List<Vector2> left, List<Vector2> right, double by)
        {
            var l = new List<Vector2>(left.Count);
            var r = new List<Vector2>(right.Count);
            for (int i = 0; i < left.Count; i++)
            {
                var d = left[i] - right[i];
                var n = d.sqrMagnitude < 1e-8f ? Vector2.zero : d.normalized * (float)(by / 2);
                l.Add(left[i] + n);
                r.Add(right[i] - n);
            }
            return (l, r);
        }

        private static Vector2[] Closed(List<Vector2> left, List<Vector2> right)
        {
            var pts = new List<Vector2>(left);
            for (int i = right.Count - 1; i >= 0; i--) pts.Add(right[i]);
            return pts.ToArray();
        }

        private const double BendFrom = 1e-6;
        private const double SeamLift = 1.3, EndTip = 0.25;
        private const double EndShare = 0.14, EndThin = 0.3;

        public static void Ink(HandGeometry geo, HandSpec s, HandCentreLine g, List<double[]> gaps, Color ink)
        {
            var pen = s.Pen;
            var w = Widths(s, g);
            ink.a *= (float)Math.Max(0, Math.Min(1, pen.InkShare));
            HandShapeRule.Ribbon(geo, g.C, w, g.Open, gaps, 0, 0, ink);
            if (pen.Seam > 0) Overlap(geo, g, w, ink, pen.Seam, s.Lw);
        }

        public static void Line(HandGeometry geo, HandSpec s, Func<double> R)
        {
            double w = Math.Max(1, s.W), y = s.H / 2, amp = s.Amp, swell = s.Pen?.Swell ?? 1;
            int n = (int)Math.Max(8, Math.Round(w / Math.Max(1, s.Step)));
            double p0 = R() * 6.28, p1 = R() * 6.28, p2 = R() * 6.28;
            double k1 = Math.Max(1, Math.Round(w / 170)), k2 = Math.Max(2, Math.Round(w / 60)), k3 = Math.Max(2, Math.Round(w * swell / 120));
            var pts = new List<Vector2>(n + 1);
            var ws = new List<double>(n + 1);
            for (int i = 0; i <= n; i++)
            {
                double t = (double)i / n;
                double dy = amp * (0.65 * Math.Sin(2 * Math.PI * k1 * t + p0) + 0.35 * Math.Sin(2 * Math.PI * k2 * t + p1));
                double press = 0.5 + 0.5 * Math.Sin(2 * Math.PI * k3 * t + p2);
                double end = EndThin + (1 - EndThin) * Smooth(Math.Min(t, 1 - t) / EndShare);
                pts.Add(V(w * t, y + dy));
                ws.Add(s.Lw * (s.Lo + (s.Hi - s.Lo) * press) * end);
            }
            var ink = s.Ink;
            if (s.Pen != null) ink.a *= (float)Math.Max(0, Math.Min(1, s.Pen.InkShare));
            Open(geo, pts, ws, ink);
            geo.Ink = ink;
            float o = (float)Math.Ceiling(s.Lw * s.Hi / 2 + amp + 1);
            geo.Top = o; geo.Bottom = o; geo.Left = 1; geo.Right = 1;
        }

        private static double[] Widths(HandSpec s, HandCentreLine g)
        {
            var pen = s.Pen;
            int n = g.C.Length;
            var w = (double[])g.W.Clone();
            double per = Math.Max(1, g.Per);
            double[] bend = pen.CornerThin > 0 ? Bend(g) : null;
            double from = pen.Seam * 2;
            for (int i = 0; i < n; i++)
            {
                double u = g.C[i][4];
                if (bend != null) w[i] *= 1 - pen.CornerThin * bend[i];
                if (from > 0 && u * per < from) w[i] *= EndTip + (1 - EndTip) * Smooth(u * per / from);
            }
            return w;
        }

        private static double Smooth(double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return t * t * (3 - 2 * t);
        }

        private static double[] Bend(HandCentreLine g)
        {
            int n = g.C.Length;
            var k = new double[n];
            for (int i = 0; i < n; i++)
            {
                var a = g.C[(i + n - 1) % n];
                var b = g.C[(i + 1) % n];
                k[i] = a[2] * b[2] + a[3] * b[3] < 1 - BendFrom ? 1 : 0;
            }
            var o = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = -4; j <= 4; j++) sum += k[(i + j + n) % n];
                o[i] = sum / 9;
            }
            return o;
        }

        private static void Overlap(HandGeometry geo, HandCentreLine g, double[] w, Color ink, double seam, double lw)
        {
            double per = Math.Max(1, g.Per);
            var pts = new List<Vector2>();
            var ws = new List<double>();
            for (int i = 0; i < g.C.Length && g.C[i][4] * per <= seam; i++)
            {
                var c = g.C[i];
                double t = g.C[i][4] * per / seam, lift = SeamLift * lw * t;
                pts.Add(V(c[0] + c[2] * lift, c[1] + c[3] * lift));
                ws.Add(w[w.Length - 1] * (EndTip + (1 - EndTip) * Math.Pow(1 - t, 0.7)));
            }
            int last = g.C.Length - 1;
            if (pts.Count < 2 || last < 0) return;
            var end = g.C[last];
            pts.Insert(0, V(end[0], end[1]));
            ws.Insert(0, w[last]);
            Open(geo, pts, ws, ink);
        }

        private static void Open(HandGeometry geo, List<Vector2> pts, List<double> ws, Color col)
        {
            int n = pts.Count;
            var left = new List<Vector2>(n);
            var right = new List<Vector2>(n);
            for (int i = 0; i < n; i++)
            {
                Vector2 d = pts[Math.Min(n - 1, i + 1)] - pts[Math.Max(0, i - 1)];
                if (d.sqrMagnitude < 1e-6f) d = Vector2.right;
                d.Normalize();
                var nrm = new Vector2(d.y, -d.x) * (float)(ws[i] / 2);
                left.Add(pts[i] + nrm);
                right.Add(pts[i] - nrm);
            }
            right.Reverse();
            left.AddRange(right);
            geo.Polys.Add(new HandPoly { Points = left.ToArray(), Fill = col });
        }

        private static Vector2 V(double x, double y) => new((float)x, (float)y);
    }
}
