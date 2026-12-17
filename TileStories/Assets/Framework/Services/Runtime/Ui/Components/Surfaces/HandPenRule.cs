using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The Playful hand line's pen (AT-210, fine-liner with pressure): thinner into the corners, ink share, the end running past the start;
// Line (AT-214): the open hand line (a top bar's foot, C4's dividers), thin into both ends, the ink as the client gives it.
    public sealed class HandPen
    {
        public double CornerThin, Seam, InkShare = 1, Swell = 1;

        public bool Plain => CornerThin <= 0 && Seam <= 0 && InkShare >= 1;

        public string Key() => $"{CornerThin:0.##}/{Seam:0.##}/{InkShare:0.##}/{Swell:0.##}";
    }

    public static class HandPenRule
    {
        private const double CornerReach = 8;
        private const double SeamLift = 0.9;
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
                if (bend != null) w[i] *= (1 + 0.2 * pen.CornerThin) * (1 - pen.CornerThin * bend[i]);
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
                k[i] = len > 0 ? turn / len * CornerReach : 0;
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
