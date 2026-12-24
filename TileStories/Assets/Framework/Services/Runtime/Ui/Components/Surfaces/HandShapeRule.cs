// The Lab's hand generator as pure geometry: spec in, polygons out.
// Ports components/frames.js handShape and shapes.js shapeRing.
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.LookKit;

namespace TileStories.Services
{
    public enum HandShapeKind { Box, Pill, Circle, Hill, Brush, Balloon, Line }

    public sealed class HandTail
    {
        public char Side = 'b';
        public double Pos, Depth, Half;
        public bool Inside;
    }

    public sealed class HandSpec
    {
        public HandShapeKind Shape = HandShapeKind.Box;
        public double W, H, R, Lw = 2.1, Lo = 0.8, Hi = 1.22, Breaks = 0, Amp, Lip, LipDx, RingGap = 3, Band, Step = 3;
        public int Seed;
        public Color Face, Ink, LipCol, Shine, Ring, Ground;
        public Color[] InkAlt = Array.Empty<Color>();
        public bool Volume, OpenBottom, Radial;
        public double RadialRim, RadialLight;
        public bool ShineCorner;
        public HandTail Tail;
        public double[] Edge;
        public double EdgeStep = 2;
        public char EdgeSide = 't';
        public string EdgeKey = "";
        public HandPen Pen;
        public Gradient Shade;

        public double EdgeAt(double x)
        {
            if (Edge == null || Edge.Length == 0 || !(EdgeStep > 0)) return 0;
            double at = Math.Max(0, Math.Min(Edge.Length - 1, x / EdgeStep));
            int i = (int)Math.Floor(at), j = Math.Min(Edge.Length - 1, i + 1);
            return Edge[i] + (Edge[j] - Edge[i]) * (at - i);
        }

        public string Key() =>
            $"{Shape}|{W:0.##}|{H:0.##}|{R:0.##}|{Seed}|{Lw:0.###}|{Lo}|{Hi}|{Breaks}|{Amp:0.##}|{Lip:0.##}|{LipDx:0.##}|{RingGap}|{Band}|{Face}|{Ink}|{LipCol}|{Ground}|{Shine}|{Ring}|{string.Join(",", InkAlt)}|{Volume}|{Radial}{RadialRim:0.##}{RadialLight:0.##}|{OpenBottom}|{ShineCorner}|{(Tail == null ? "" : $"{Tail.Side}{Tail.Pos:0.#}/{Tail.Depth}/{Tail.Inside}")}|{EdgeSide}{EdgeKey}|{Pen?.Key()}|{(Shade != null ? "shade" : "")}";
    }

    public struct HandPoly
    {
        public Vector2[] Points;
        public Color Fill;
        public float Stroke;
        public Gradient Shade;
    }

    public sealed class HandGeometry
    {
        public readonly List<HandPoly> Polys = new();
        public float Top, Right, Bottom, Left;
        public Color Ink;
    }

    public sealed class HandCentreLine
    {
        public double[][] C;
        public double[] W;
        public bool[] Open, Tip;
        public double Per;
        public List<double[]> Gaps = new();
    }

    public static class HandShapeRule
    {
        private const double Tau = 6.283;

        public static Func<double> Rnd(int seed)
        {
            long s = ((long)seed + 1) * 9301 + 49297;
            return () => { s = (s * 9301 + 49297) % 233280; if (s < 0) s += 233280; return s / 233280.0; };
        }

        private static double Round(double v) => Math.Floor(v + 0.5);

        public static bool Dark(HandSpec s) => s.Ground.a > 0.5f && ToneRule.Luminance(s.Ground) < ToneRule.Luminance(s.Ink);

        public static Color Deep(Color c)
        {
            double r = c.r, g = c.g, b = c.b, mx = Math.Max(r, Math.Max(g, b)), mn = Math.Min(r, Math.Min(g, b)), l = (mx + mn) / 2, d = mx - mn, h = 0;
            if (d > 0) h = mx == r ? ((g - b) / d + 6) % 6 : mx == g ? (b - r) / d + 2 : (r - g) / d + 4;
            l *= 0.5;
            double ch = Math.Min(d, 1 - Math.Abs(2 * l - 1)), x = ch * (1 - Math.Abs(h % 2 - 1)), m = l - ch / 2;
            double[] q = h < 1 ? new[] { ch, x, 0 } : h < 2 ? new[] { x, ch, 0 } : h < 3 ? new[] { 0, ch, x } : h < 4 ? new[] { 0, x, ch } : h < 5 ? new[] { x, 0, ch } : new[] { ch, 0, x };
            return new Color((float)(q[0] + m), (float)(q[1] + m), (float)(q[2] + m), 1f);
        }

        public static Color Lip(HandSpec s) =>
            Dark(s) && s.Face.a > 0.5f && Ratio(s.Face, s.Ground) >= 3 ? Deep(s.Face) : s.LipCol.a > 0 ? s.LipCol : Ink(s);

        public static Color Ink(HandSpec s)
        {
            if (s.Face.a < 0.5f) return s.Ink;
            Color best = s.Ink;
            var on = Dark(s) ? s.Ground : s.Face;
            double r = Ratio(s.Ink, on);
            foreach (var c in s.InkAlt)
            {
                double q = Ratio(c, on);
                if (r < 3 && q > r) { best = c; r = q; }
            }
            return best;
        }

        private static double Ratio(Color a, Color b) => UIAccessibility.ContrastRatio(a, b);

        private struct P { public double X, Y; public bool Tip, Open; public P(double x, double y) { X = x; Y = y; Tip = Open = false; } }

        private static List<P> Ring(double x, double y, double w, double h, double r, double step, HandTail tail, HandSpec edge = null)
        {
            r = Math.Max(0, Math.Min(r, Math.Min(w / 2, h / 2)));
            var outp = new List<P>();
            void Edge(double x0, double y0, double x1, double y1, char side)
            {
                double len = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
                int n = (int)Math.Max(1, Round(len / step));
                var tl = tail != null && tail.Side == side && len > 4 * tail.Half ? tail : null;
                double tp = 0, th = 0;
                bool done = false;
                P At(double t)
                {
                    var p = new P(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t);
                    if (edge != null && side == edge.EdgeSide) p.Y += (side == 'b' ? -1 : 1) * edge.EdgeAt(p.X);
                    return p;
                }
                if (tl != null)
                {
                    bool across = side == 't' || side == 'b';
                    double c0 = across ? x0 : y0, c1 = across ? x1 : y1;
                    th = tl.Half / len;
                    tp = Math.Max(th + 0.02, Math.Min(1 - th - 0.02, (tl.Pos - c0) / (c1 - c0)));
                }
                for (int i = 0; i < n; i++)
                {
                    double t = (double)i / n;
                    if (tl != null && Math.Abs(t - tp) < th)
                    {
                        if (!done)
                        {
                            done = true;
                            var m = At(tp);
                            double d = tl.Depth;
                            var tip = side == 't' ? new P(m.X, m.Y - d) : side == 'b' ? new P(m.X, m.Y + d) : side == 'l' ? new P(m.X - d, m.Y) : new P(m.X + d, m.Y);
                            tip.Tip = true;
                            outp.Add(At(tp - th)); outp.Add(tip); outp.Add(At(tp + th));
                        }
                        continue;
                    }
                    outp.Add(At(t));
                }
            }
            void Arc(double cx, double cy, double a0, char side)
            {
                int n = (int)Math.Max(2, Round(r * Math.PI / 2 / step));
                bool dips = edge != null && side == edge.EdgeSide;
                for (int i = 0; i < n; i++)
                {
                    double a = a0 + Math.PI / 2 * i / n;
                    var p = new P(cx + r * Math.Cos(a), cy + r * Math.Sin(a));
                    if (dips)
                    {
                        double dip = Math.Max(0, edge.EdgeAt(p.X));
                        p.Y = side == 'b' ? Math.Min(p.Y, y + h - dip) : Math.Max(p.Y, y + dip);
                    }
                    outp.Add(p);
                }
            }
            Edge(x + r, y, x + w - r, y, 't'); Arc(x + w - r, y + r, -Math.PI / 2, 't');
            Edge(x + w, y + r, x + w, y + h - r, 'r'); Arc(x + w - r, y + h - r, 0, 'b');
            Edge(x + w - r, y + h, x + r, y + h, 'b'); Arc(x + r, y + h - r, Math.PI / 2, 'b');
            Edge(x, y + h - r, x, y + r, 'l'); Arc(x + r, y + r, Math.PI, 't');
            return outp;
        }

        private static List<P> Outline(HandSpec s)
        {
            double w = s.W, h = s.H, y0 = 0, hh = h, step = s.Step;
            if (s.Band > 0) { y0 = (h - s.Band) / 2; hh = s.Band; }
            if (s.Shape == HandShapeKind.Balloon) return Balloon(w, h, step);
            if (s.Shape == HandShapeKind.Circle)
            {
                double rx = w / 2, ry = h / 2;
                int n = (int)Math.Max(28, Round(Math.PI * (rx + ry) / step));
                var c = new List<P>(n);
                for (int i = 0; i < n; i++) { double a = -Math.PI / 2 + 2 * Math.PI * i / n; c.Add(new P(rx + rx * Math.Cos(a), ry + ry * Math.Sin(a))); }
                return c;
            }
            if (s.Shape == HandShapeKind.Hill)
            {
                int m = (int)Math.Max(24, Round(Math.PI * (w / 2 + h) / 2 / step));
                var p = new List<P>();
                for (int j = 0; j <= m; j++)
                {
                    double b = Math.PI + Math.PI * j / m;
                    var q = new P(w / 2 + w / 2 * Math.Cos(b), h + h * Math.Sin(b)) { Open = j == 0 || j == m };
                    p.Add(q);
                }
                for (int k = 1; k < 8; k++) p.Add(new P(w - w * k / 8, h) { Open = true });
                return p;
            }
            double x0 = 0, ww = w, r = s.Shape == HandShapeKind.Pill ? Math.Min(ww, hh) / 2 : Math.Min(s.R, Math.Min(ww / 2, hh / 2));
            HandTail tl = null;
            if (s.Tail != null)
            {
                var T = s.Tail;
                tl = new HandTail { Side = T.Side, Depth = T.Depth, Half = T.Half, Pos = T.Pos };
                if (T.Inside)
                {
                    if (T.Side == 'l') { x0 += T.Depth; ww -= T.Depth; }
                    if (T.Side == 'r') ww -= T.Depth;
                    if (T.Side == 't') { y0 += T.Depth; hh -= T.Depth; }
                    if (T.Side == 'b') hh -= T.Depth;
                    r = Math.Min(r, Math.Min(ww / 2, hh / 2));
                }
            }
            var ring = Ring(x0, y0, ww, hh, r, step, tl, s.Edge != null && s.Edge.Length > 0 ? s : null);
            if (s.OpenBottom)
                for (int i = 0; i < ring.Count; i++)
                {
                    var q = ring[i];
                    if (q.Y >= y0 + hh - 0.5 && q.X > x0 + r * 0.6 && q.X < x0 + ww - r * 0.6) { q.Open = true; ring[i] = q; }
                }
            return ring;
        }

        public const double BalloonPear = 0.7;
        public const double BalloonNeck = 0.035;
        public const double BalloonDrop = 0.6;
        public const double BalloonDropPow = 1.4;
        public const double BalloonCrown = 0.14;

        public static double BalloonKnotH(double h) => Math.Max(6, Math.Min(16, h * 0.14));

        public static List<Vector2> BalloonOutline(double w, double h)
        {
            var o = new List<Vector2>();
            foreach (var q in Balloon(w, h, 3)) o.Add(new Vector2((float)q.X, (float)q.Y));
            return o;
        }

        private static List<P> Balloon(double w, double h, double step)
        {
            double kn = BalloonKnotH(h), bh = h - kn, cx = w / 2, rx = w / 2, ry = bh / (2 + BalloonDrop + BalloonCrown), cy = ry * (1 + BalloonCrown), kw = Math.Max(2.6, w * BalloonNeck);
            int n = (int)Math.Max(40, Round(Math.PI * (rx + ry) / step));
            var outp = new List<P>(n + 6);
            for (int i = 0; i < n; i++)
            {
                double a = -Math.PI / 2 + 2 * Math.PI * i / n, sn = Math.Sin(a), dn = Math.Max(0, sn), wk = 1 - BalloonPear * dn * (0.55 + 0.45 * dn);
                double x = cx + rx * Math.Cos(a) * wk, y = cy + ry * sn * (sn < 0 ? 1 + BalloonCrown : 1) + (dn > 0 ? ry * BalloonDrop * Math.Pow(dn, BalloonDropPow) : 0);
                if (sn > 0.9 && Math.Abs(x - cx) < kw) continue;
                outp.Add(new P(x, y));
            }
            int k = -1;
            for (int j = 1; j < outp.Count && k < 0; j++) if (outp[j - 1].X > cx && outp[j].X < cx && outp[j].Y > cy) k = j;
            if (k < 0) k = outp.Count / 2;
            double yb = cy + ry * (1 + BalloonDrop);
            outp.InsertRange(k, new[] { new P(cx + kw, yb - 0.5), new P(cx + kw * 0.6, yb + kn * 0.35), new P(cx + kw * 1.8, h - 0.6),
                new P(cx - kw * 1.8, h - 0.6), new P(cx - kw * 0.6, yb + kn * 0.35), new P(cx - kw, yb - 0.5) });
            return outp;
        }

        public static HandCentreLine Centre(HandSpec s) => Centre(s, Rnd(s.Seed));

        private static HandCentreLine Centre(HandSpec s, Func<double> R)
        {
            var P = Outline(s);
            int N = P.Count;
            double amp = s.Amp;
            double[] ph = { R() * 6.28, R() * 6.28, R() * 6.28, R() * 6.28 };
            double per = 0;
            for (int i = 0; i < N; i++) { var a = P[i]; var b = P[(i + 1) % N]; per += Hyp(b.X - a.X, b.Y - a.Y); }
            double swell = s.Pen?.Swell ?? 1;
            bool pen = s.Pen != null;
            double k1 = pen ? 3 : Math.Max(2, Round(per / 170)), k2 = pen ? 7 : Math.Max(3, Round(per / 60)), k3 = pen ? 2 : Math.Max(2, Round(per * swell / 120));
            double m1 = pen ? 0.6 : 0.65, lw = pen && s.W < 60 ? s.Lw * 0.9 : s.Lw;
            var g = new HandCentreLine { C = new double[N][], W = new double[N], Open = new bool[N], Tip = new bool[N], Per = per };
            for (int i = 0; i < N; i++)
            {
                var q = P[i]; var a = P[(i + N - 1) % N]; var b = P[(i + 1) % N];
                double dx = b.X - a.X, dy = b.Y - a.Y, d = Hyp(dx, dy); if (d == 0) d = 1;
                double nx = dy / d, ny = -dx / d, u = (double)i / N;
                double w = q.Tip ? 0 : amp * (m1 * Math.Sin(Tau * k1 * u + ph[0]) + (1 - m1) * Math.Sin(Tau * k2 * u + ph[1]));
                g.C[i] = new[] { q.X + nx * w, q.Y + ny * w, nx, ny, u };
                g.Open[i] = q.Open; g.Tip[i] = q.Tip;
            }
            for (int i = 0; i < N; i++)
            {
                double u = g.C[i][4];
                double a = 0.5 + 0.5 * Math.Sin(Tau * k3 * u + ph[2]), t = 0.5 + 0.5 * Math.Sin(Tau * (k3 * 2 + 1) * u + ph[3]);
                g.W[i] = lw * (s.Lo + (s.Hi - s.Lo) * (pen ? a : 0.7 * a + 0.3 * t));
            }
            g.Gaps = Gaps(s, g.C, g.Tip, per, R);
            return g;
        }

        private static List<double[]> Gaps(HandSpec s, double[][] C, bool[] tip, double per, Func<double> R)
        {
            var gaps = new List<double[]>();
            if (!(s.Breaks > 0) || per < 90) return gaps;
            int n = (int)Math.Max(1, Round(per / 300 * s.Breaks));
            for (int g = 0; g < n; g++)
            {
                double gc = (g + 0.2 + R() * 0.6) / n, gl = Math.Min(0.06, (5 + R() * 4) / per);
                bool nearTip = false;
                for (int i = 0; i < C.Length; i++) if (tip[i] && Math.Abs(C[i][4] - gc) < gl * 2) { nearTip = true; break; }
                if (nearTip) continue;
                gaps.Add(new[] { gc - gl / 2, gc - gl / 6 });
                gaps.Add(new[] { gc + gl / 6, gc + gl / 2 });
            }
            return gaps;
        }

        private static double Hyp(double x, double y) => Math.Sqrt(x * x + y * y);

        public static HandGeometry Build(HandSpec s)
        {
            var R = Rnd(s.Seed);
            var geo = new HandGeometry();
            if (s.Shape == HandShapeKind.Brush) { Brush(s, R, geo); return geo; }
            if (s.Shape == HandShapeKind.Line) { HandPenRule.Line(geo, s, R); return geo; }
            if (HandPenRule.Brushes(s)) { HandPenRule.Brush(geo, s, R); return geo; }
            var G = Centre(s, R);
            var gaps = G.Gaps;
            var ink = Ink(s);
            geo.Ink = ink;
            double lip = s.Lip, ldx = s.LipDx, hi = s.Lw * s.Hi / 2 + s.Amp + 1.5;
            var tail = s.Tail != null && !s.Tail.Inside ? s.Tail : null;
            double Td(char side) => tail != null && tail.Side == side ? tail.Depth : 0;
            double ot = hi + Td('t'), or = hi + Td('r') + Math.Max(0, ldx), ob = hi + lip + Td('b'), ol = hi + Td('l');
            if (s.Ring.a > 0)
            {
                double gp = (s.RingGap > 0 ? s.RingGap : 3) + s.Lw;
                var RC = new double[G.C.Length][];
                var RW = new double[G.W.Length];
                for (int i = 0; i < RC.Length; i++) { var c = G.C[i]; RC[i] = new[] { c[0] + c[2] * gp, c[1] + c[3] * gp, c[2], c[3], c[4] }; RW[i] = G.W[i] * 1.15; }
                var none = new bool[RC.Length];
                Ribbon(geo, RC, RW, none, Gaps(s, RC, none, G.Per, Rnd(s.Seed + 7)), 0, lip * 0.5, s.Ring);
                double e = gp + s.Lw;
                ot += e; or += e; ob += e; ol += e;
            }
            if (s.Face.a > 0)
            {
                var fd = Face(G.C, 0, 0);
                if (s.Volume && s.Face.a > 0.9f)
                {
                    var sh = Lip(s);
                    Color mix = (Color32)Color.Lerp(s.Face, sh, 0.16f);
                    mix.a = 1f;
                    Add(geo, fd, mix);
                    double up = Math.Max(2, s.Lw * 1.3);
                    Add(geo, Raised(G.C, up), s.Face);
                }
                else Add(geo, fd, s.Face);
                if (s.Radial && s.Face.a > 0.9f) RadialShade(geo, fd, s);
            }
            if (s.Pen != null && !s.Pen.Plain) HandPenRule.Ink(geo, s, G, gaps, ink);
            else Ribbon(geo, G.C, G.W, G.Open, gaps, 0, 0, ink);
            if (s.Face.a > 0.5f) Shine(s, R, geo);
            geo.Top = (float)ot; geo.Right = (float)or; geo.Bottom = (float)ob; geo.Left = (float)ol;
            return geo;
        }

        public const int RadialRings = 32;
        public const float RadialInner = 0.18f;
        public const float RadialHigh = 0.38f;
        public const float RadialLeft = 0.42f;
        public const float RadialNeck = 0.12f;

        private static void RadialShade(HandGeometry geo, Vector2[] fd, HandSpec s)
        {
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            foreach (var p in fd) { minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x); minY = Mathf.Min(minY, p.y); maxY = Mathf.Max(maxY, p.y); }
            var c = new Vector2(Mathf.Lerp(minX, maxX, RadialLeft), Mathf.Lerp(minY, maxY, RadialHigh));
            Color face = s.Face, shine = s.Shine.a > 0 ? s.Shine : face;
            shine.a = 1f;
            Color rim = Color.Lerp(face, Deep(face), (float)s.RadialRim), light = Color.Lerp(face, shine, (float)s.RadialLight);
            rim.a = light.a = 1f;
            Add(geo, fd, rim);
            float neck = maxY - (maxY - minY) * RadialNeck;
            var body = System.Array.FindAll(fd, p => p.y <= neck);
            if (body.Length < 3) return;
            fd = body;
            for (int k = 1; k <= RadialRings; k++)
            {
                float t = k / (float)RadialRings, scale = Mathf.Lerp(1f, RadialInner, t);
                var ring = new Vector2[fd.Length];
                for (int i = 0; i < fd.Length; i++) ring[i] = c + (fd[i] - c) * scale;
                Color col = t < 0.5f ? Color.Lerp(rim, face, t * 2f) : Color.Lerp(face, light, (t - 0.5f) * 2f);
                col.a = 1f;
                Add(geo, ring, col);
            }
        }

        private static Color Fade(Color c, float share)
        {
            c.a = Mathf.Clamp01(c.a * share);
            return c;
        }

        private static void Add(HandGeometry g, Vector2[] pts, Color c) => g.Polys.Add(new HandPoly { Points = pts, Fill = c });

        private static Vector2[] Face(double[][] C, double dx, double dy)
        {
            var o = new Vector2[C.Length];
            for (int i = 0; i < C.Length; i++) o[i] = new Vector2((float)(C[i][0] + dx), (float)(C[i][1] + dy));
            return o;
        }

        internal static void Ribbon(HandGeometry geo, double[][] C, double[] W, bool[] open, List<double[]> gaps, double dx, double dy, Color col)
        {
            int N = C.Length;
            bool InGap(int k)
            {
                if (open[k]) return true;
                foreach (var q in gaps) if (C[k][4] > q[0] && C[k][4] < q[1]) return true;
                return false;
            }
            var run = new List<int>();
            void Flush()
            {
                if (run.Count < 2) { run.Clear(); return; }
                var pts = new List<Vector2>();
                foreach (int i in run) pts.Add(V(C[i][0] + C[i][2] * W[i] / 2 + dx, C[i][1] + C[i][3] * W[i] / 2 + dy));
                int last = run[run.Count - 1], first = run[0];
                Cap(pts, C[last], W[last] / 2, 1, dx, dy);
                for (int k = run.Count - 1; k >= 0; k--) { int i = run[k]; pts.Add(V(C[i][0] - C[i][2] * W[i] / 2 + dx, C[i][1] - C[i][3] * W[i] / 2 + dy)); }
                Cap(pts, C[first], W[first] / 2, -1, dx, dy);
                Add(geo, pts.ToArray(), col);
                run.Clear();
            }
            int start = 0;
            for (int k = 0; k < N; k++) if (InGap(k)) { start = k; break; }
            for (int i = 0; i <= N; i++)
            {
                int j = (start + i) % N;
                if (i < N && !InGap(j)) run.Add(j);
                else { if (i == N && !InGap(j)) run.Add(j); Flush(); }
            }
        }

        private static void Cap(List<Vector2> pts, double[] c, double h, int from, double dx, double dy)
        {
            double a0 = Math.Atan2(c[3] * from, c[2] * from);
            const int steps = 6;
            for (int k = 1; k < steps; k++)
            {
                double a = a0 + Math.PI * k / steps;
                pts.Add(V(c[0] + h * Math.Cos(a) + dx, c[1] + h * Math.Sin(a) + dy));
            }
        }

        private static Vector2 V(double x, double y) => new((float)x, (float)y);

        private static Vector2[] Taper(double[][] pts, double wmax)
        {
            int n = pts.Length;
            var L = new List<Vector2>();
            var Rr = new List<Vector2>();
            for (int i = 0; i < n; i++)
            {
                var p = pts[i]; var a = pts[Math.Max(0, i - 1)]; var b = pts[Math.Min(n - 1, i + 1)];
                double dx = b[0] - a[0], dy = b[1] - a[1], d = Hyp(dx, dy); if (d == 0) d = 1;
                double t = (double)i / (n - 1), w = wmax * Math.Pow(Math.Sin(Math.PI * t), 0.7) / 2;
                L.Add(V(p[0] + dy / d * w, p[1] - dx / d * w));
                Rr.Insert(0, V(p[0] - dy / d * w, p[1] + dx / d * w));
            }
            L.AddRange(Rr);
            return L.ToArray();
        }

        private static void Shine(HandSpec s, Func<double> R, HandGeometry geo)
        {
            double w = s.W, h = s.H, y0 = s.Band > 0 ? (h - s.Band) / 2 : 0, hh = s.Band > 0 ? s.Band : h;
            if (s.Shine.a <= 0 || Math.Min(w, hh) < 16) return;
            var pts = new List<double[]>();
            double wm = Math.Max(1.6, Math.Min(Math.Min(w, hh) * 0.1, 7));
            if (s.Shape == HandShapeKind.Circle || s.Shape == HandShapeKind.Balloon)
            {
                if (s.Shape == HandShapeKind.Balloon) h = (h - BalloonKnotH(h)) * 2 * (1 + BalloonCrown) / (2 + BalloonDrop + BalloonCrown);
                double k = s.ShineCorner ? 0.8 : 0.64, rx = w / 2 * k, ry = h / 2 * k, a0 = (198 + R() * 18) * Math.PI / 180, a1 = a0 + (48 + R() * 26) * Math.PI / 180;
                for (int i = 0; i <= 12; i++) { double a = a0 + (a1 - a0) * i / 12; pts.Add(new[] { w / 2 + rx * Math.Cos(a), h / 2 + ry * Math.Sin(a) }); }
                if (s.Shape == HandShapeKind.Balloon) wm = Math.Max(1.6, Math.Min(w, h) * 0.045);
                else if (s.ShineCorner) wm = Math.Max(1.6, s.Lw * 0.6);
            }
            else
            {
                double r = s.Shape == HandShapeKind.Pill ? Math.Min(w, hh) / 2 : Math.Max(8, Math.Min(s.R > 0 ? s.R : 8, Math.Min(w / 2, hh / 2)));
                double ins = s.Lw * 1.4 + r * 0.34, cx = r, cy = y0 + r, rr = Math.Max(3, r - ins), a2 = (186 + R() * 10) * Math.PI / 180, a3 = 270 * Math.PI / 180;
                double run = Math.Min(w * 0.22, 60) * (0.5 + 0.5 * R());
                if (s.ShineCorner) { run = Math.Min(run, rr * 0.5); wm = Math.Max(1.6, s.Lw * 0.6); }
                for (int j = 0; j <= 10; j++) { double b = a2 + (a3 - a2) * j / 10; pts.Add(new[] { cx + rr * Math.Cos(b), cy + rr * Math.Sin(b) }); }
                for (int k = 1; k <= 6; k++) pts.Add(new[] { cx + run * k / 6, cy - rr + Math.Sin(k / 6.0 * Math.PI) * R() * 1.2 });
            }
            Add(geo, Taper(pts.ToArray(), wm), s.Shine);
        }

        private static void Brush(HandSpec s, Func<double> R, HandGeometry geo)
        {
            double w = s.W, h = s.H, mid = h * 0.54, amp = h * 0.06;
            int n = (int)Math.Max(12, Round(w / 6));
            var top = new List<Vector2>();
            var bot = new List<Vector2>();
            for (int i = 0; i <= n; i++)
            {
                double t = (double)i / n, x = -h * 0.15 + (w + h * 0.3) * t;
                double thick = h * (0.36 + 0.1 * Math.Sin(t * Math.PI * 1.7 + R() * 0.6)) * (0.75 + 0.25 * Math.Sin(Math.PI * t));
                double yc = mid + amp * Math.Sin(t * 5.2 + R() * 0.4);
                top.Add(V(x, yc - thick * (0.92 + R() * 0.16)));
                bot.Insert(0, V(x, yc + thick * (0.92 + R() * 0.16)));
            }
            top.AddRange(bot);
            Add(geo, top.ToArray(), s.Face);
            foreach (var e in new[] { (-1.0, 0.0), (1.0, w) })
                for (int k = 0; k < 4; k++)
                {
                    double y = mid + (k - 1.5) * h * 0.17 + R() * 2, x0 = e.Item2, len = h * (0.25 + R() * 0.35);
                    var hair = new[] { new[] { x0, y }, new[] { x0 + e.Item1 * len * 0.5, y + R() * 2 - 1 }, new[] { x0 + e.Item1 * len, y + R() * 3 - 1.5 } };
                    var poly = Taper(hair, Math.Max(1.2, h * 0.06));
                    float op = (float)(0.45 + R() * 0.35);
                    Add(geo, poly, Fade(s.Face, op));
                }
            var streak = s.Shine.a > 0 ? s.Shine : s.Face;
            Add(geo, Taper(new[] { new[] { w * 0.06, mid - h * 0.12 }, new[] { w * 0.25, mid - h * 0.16 }, new[] { w * 0.45, mid - h * 0.13 } }, Math.Max(1.5, h * 0.07)),
                Fade(streak, 0.45f));
            float o = (float)Math.Ceiling(h * 0.45 + 2);
            geo.Top = 2; geo.Right = o; geo.Bottom = 2; geo.Left = o;
        }

        private static Vector2[] Raised(double[][] C, double up)
        {
            var pts = new Vector2[C.Length];
            for (int i = 0; i < C.Length; i++) pts[i] = V(C[i][0], C[i][1] - up * Math.Max(0, C[i][3]));
            return pts;
        }
    }
}
