using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The Playful hand line's pen: how the closed line is inked (pressure, nib, seam, crossed corners, dry hairs, grain, ink running out).
    public sealed class HandPen
    {
        public double CornerThin, Seam, Nib, NibAngle = 30, Cross, Dry, Grain, InkShare = 1, Fade, Wave = 1, Swell = 1;

        public bool Plain => CornerThin <= 0 && Seam <= 0 && Nib <= 0 && Cross <= 0 && Dry <= 0 && Grain <= 0 && InkShare >= 1 && Fade <= 0;

        public string Key() => $"{CornerThin:0.##}/{Seam:0.##}/{Nib:0.##}/{NibAngle:0}/{Cross:0.##}/{Dry:0}/{Grain:0.##}/{InkShare:0.##}/{Fade:0.##}/{Wave:0.##}/{Swell:0.##}";
    }

    public static class HandPenRule
    {
        private const double CornerRadius = 8, HairLength = 14, SeamLift = 0.9;

        public static void Ink(HandGeometry geo, HandSpec s, HandCentreLine g, List<double[]> gaps, Color ink)
        {
            var pen = s.Pen;
            var R = HandShapeRule.Rnd(s.Seed + 31);
            var w = Widths(s, g);
            ink.a *= (float)Math.Max(0, Math.Min(1, pen.InkShare));
            var cuts = pen.Cross > 0 ? Cuts(g) : null;
            if (cuts != null && cuts.Count >= 2) Crossed(geo, s, g, w, cuts, ink);
            else if (pen.Grain > 0) Grained(geo, g, w, ink, pen.Grain, R);
            else HandShapeRule.Ribbon(geo, g.C, w, g.Open, gaps, 0, 0, ink);
            double seam = pen.Seam > 0 ? pen.Seam : (cuts == null || cuts.Count < 2) && pen.Cross > 0 ? pen.Cross * 2 : 0;
            if (pen.Dry > 0) Hairs(geo, s, g, ink, (int)Math.Round(pen.Dry), R);
            else if (seam > 0) Overlap(geo, g, w, ink, seam, s.Lw);
        }

        private static double[] Widths(HandSpec s, HandCentreLine g)
        {
            var pen = s.Pen;
            int n = g.C.Length;
            var w = (double[])g.W.Clone();
            double per = Math.Max(1, g.Per);
            double[] bend = pen.CornerThin > 0 ? Bend(g) : null;
            for (int i = 0; i < n; i++)
            {
                double u = g.C[i][4];
                if (pen.Nib > 0)
                {
                    var a = g.C[(i + n - 1) % n];
                    var b = g.C[(i + 1) % n];
                    double t = Math.Atan2(b[1] - a[1], b[0] - a[0]) - pen.NibAngle * Math.PI / 180;
                    double share = (w[i] / s.Lw - s.Lo) / Math.Max(0.01, s.Hi - s.Lo);
                    w[i] = s.Lw * (pen.Nib + (1.6 - pen.Nib) * Math.Abs(Math.Sin(t))) * (0.9 + 0.2 * share);
                }
                if (bend != null) w[i] *= (1 + 0.2 * pen.CornerThin) * (1 - pen.CornerThin * bend[i]);
                if (pen.Fade > 0) w[i] *= 1 - pen.Fade * u;
                double from = Math.Max(pen.Seam, pen.Dry > 0 ? 4 : 0) * 2;
                if (from > 0 && u * per < from) w[i] *= 0.3 + 0.7 * Smooth(u * per / from);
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
                var p = g.C[i];
                var b = g.C[(i + 1) % n];
                double a0 = Math.Atan2(p[1] - a[1], p[0] - a[0]), a1 = Math.Atan2(b[1] - p[1], b[0] - p[0]);
                double turn = Math.Abs(Math.IEEERemainder(a1 - a0, 2 * Math.PI));
                double len = (Hyp(p[0] - a[0], p[1] - a[1]) + Hyp(b[0] - p[0], b[1] - p[1])) / 2;
                k[i] = len > 0 ? turn / len * CornerRadius : 0;
            }
            var o = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = -3; j <= 3; j++) sum += k[(i + j + n) % n];
                o[i] = Math.Min(1, sum / 7);
            }
            return o;
        }

        private static List<int> Cuts(HandCentreLine g)
        {
            int n = g.C.Length;
            var cuts = new List<int>();
            double gapMin = n / 8.0;
            for (int i = 0; i < n; i++)
            {
                if (g.Tip[i] || g.Tip[(i + 1) % n]) continue;
                var a = g.C[i];
                var b = g.C[(i + 1) % n];
                var c = g.C[(i + 2) % n];
                double d0 = Diagonal(Math.Atan2(b[1] - a[1], b[0] - a[0])), d1 = Diagonal(Math.Atan2(c[1] - b[1], c[0] - b[0]));
                if (Math.Floor(d0) != Math.Floor(d1) && (cuts.Count == 0 || i + 1 - cuts[cuts.Count - 1] > gapMin)) cuts.Add((i + 1) % n);
            }
            if (cuts.Count > 1 && n - cuts[cuts.Count - 1] + cuts[0] < gapMin) cuts.RemoveAt(cuts.Count - 1);
            return cuts;
        }

        private static double Diagonal(double angle) => (angle + Math.PI / 4 + 4 * Math.PI) / (Math.PI / 2);

        private static void Crossed(HandGeometry geo, HandSpec s, HandCentreLine g, double[] w, List<int> cuts, Color ink)
        {
            int n = g.C.Length;
            for (int k = 0; k < cuts.Count; k++)
            {
                int from = cuts[k], to = cuts[(k + 1) % cuts.Count];
                int count = (to - from + n) % n;
                if (count < 2) continue;
                double lift = (k % 2 == 0 ? 1 : -1) * 0.45;
                var pts = new List<Vector2>();
                var ws = new List<double>();
                for (int j = 0; j <= count; j++)
                {
                    var c = g.C[(from + j) % n];
                    pts.Add(V(c[0] + c[2] * lift, c[1] + c[3] * lift));
                    double t = (double)j / count;
                    ws.Add(w[(from + j) % n] * (0.55 + 0.45 * Math.Sin(Math.PI * Math.Min(1, Math.Min(t, 1 - t) * 4) / 2)));
                }
                Extend(pts, ws, s.Pen.Cross);
                Open(geo, pts, ws, ink);
            }
        }

        private static void Extend(List<Vector2> pts, List<double> ws, double by)
        {
            Vector2 head = (pts[0] - pts[1]).normalized, tail = (pts[pts.Count - 1] - pts[pts.Count - 2]).normalized;
            pts.Insert(0, pts[0] + head * (float)by);
            ws.Insert(0, ws[0] * 0.35);
            pts.Add(pts[pts.Count - 1] + tail * (float)by);
            ws.Add(ws[ws.Count - 1] * 0.35);
        }

        private static void Grained(HandGeometry geo, HandCentreLine g, double[] w, Color ink, double grain, Func<double> R)
        {
            int n = g.C.Length;
            var jit = new double[n];
            for (int i = 0; i < n; i++) jit[i] = w[i] * (1 + grain * 0.35 * (R() - 0.5));
            Color col = ink;
            for (int i = 0; i < n; i++)
            {
                if (i % 3 == 0) { col = ink; col.a *= (float)(1 - grain * 0.45 * R()); }
                var a = g.C[i];
                var b = g.C[(i + 1) % n];
                int j = (i + 1) % n;
                var quad = new[]
                {
                    V(a[0] + a[2] * jit[i] / 2, a[1] + a[3] * jit[i] / 2), V(b[0] + b[2] * jit[j] / 2, b[1] + b[3] * jit[j] / 2),
                    V(b[0] - b[2] * jit[j] / 2, b[1] - b[3] * jit[j] / 2), V(a[0] - a[2] * jit[i] / 2, a[1] - a[3] * jit[i] / 2),
                };
                geo.Polys.Add(new HandPoly { Points = quad, Fill = col });
            }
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
                ws.Add(w[w.Length - 1] * Math.Pow(1 - t, 0.7));
            }
            int last = g.C.Length - 1;
            if (pts.Count < 2 || last < 0) return;
            var end = g.C[last];
            pts.Insert(0, V(end[0], end[1]));
            ws.Insert(0, w[last]);
            Open(geo, pts, ws, ink);
        }

        private static void Hairs(HandGeometry geo, HandSpec s, HandCentreLine g, Color ink, int count, Func<double> R)
        {
            double per = Math.Max(1, g.Per);
            for (int h = 0; h < count; h++)
            {
                double off = (h - (count - 1) / 2.0) * 0.75 * s.Lw, len = HairLength * (0.6 + 0.6 * R());
                var pts = new List<Vector2>();
                var ws = new List<double>();
                for (int i = 0; i < g.C.Length && g.C[i][4] * per <= len; i++)
                {
                    var c = g.C[i];
                    double t = g.C[i][4] * per / len;
                    pts.Add(V(c[0] + c[2] * off * (0.4 + t), c[1] + c[3] * off * (0.4 + t)));
                    ws.Add(s.Lw * 0.4 * (1 - t));
                }
                if (pts.Count < 2) continue;
                var col = ink;
                col.a *= (float)(0.4 + 0.3 * R());
                Open(geo, pts, ws, col);
            }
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

        private static double Hyp(double x, double y) => Math.Sqrt(x * x + y * y);

        private static Vector2 V(double x, double y) => new((float)x, (float)y);
    }
}
