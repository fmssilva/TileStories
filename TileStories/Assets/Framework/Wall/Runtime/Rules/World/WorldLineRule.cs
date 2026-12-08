// The world's one line: its points from the anchor's centre to the body's centre
using System;
using System.Collections.Generic;

namespace TileStories.Wall
{
    // The line's shape (WP-59, OT-59; the Lab's wall-panel.js tcpPath, tcpBez, tcpCoil; plan WC: WorldLineRule): from the marker's centre to
    // the panel's (or the body's) centre, drawn behind both, so it is seen only between them. No ring on the marker, no route round a model
    // (OT-94: it passes behind). Pure geometry in the layer's px; s the content's scale (WorldSizeRule.DesignScale).
    //   - String and Pencil: a soft S (a cubic Bezier in 24 segments, its two handles a third and two thirds along, pushed a each way
    //     across: a = OnTapDecl.WavePt -- never less on a small panel (OT-120: the S reads at every size) --, at most WaveShare of the
    //     length); the rest straight;
    //   - Spring: coiled along it (a turn every 11 pt, 5 pt each way, easing in and out over 14 pt); None: no points.
    // Seen: what shows of it, up to the body's edge (the run behind a glass panel never shows through it); SeenPoints lays the shape over
    // that seen run (OT-120: the whole S on every run).
    // Unity: WorldLineView's two LineRenderers take these points; the On tap balloons' strings use the same rule inside the content.
    public static class WorldLineRule
    {
        public const double WavePt = OnTapDecl.WavePt;
        public const double WaveShare = OnTapDecl.WaveShare;
        public const int CurveSegments = 24;
        public const double CoilPerPt = 11;
        public const double CoilAmpPt = 5;
        public const double CoilEaseCt = 14;

        // The drawn points from the anchor a to the body's centre e
        public static List<SpotPoint> Points(SpotPoint a, SpotPoint e, string kind, double s)
        {
            if (kind == "none") return new List<SpotPoint>();
            var basePts = Path(a, e, kind, s);
            return kind == "spring" ? Coil(basePts, s) : basePts;
        }

        // The base points: a soft S for String and Pencil, else straight (tcpPath)
        public static List<SpotPoint> Path(SpotPoint a, SpotPoint e, string kind, double s)
        {
            if (kind != "string" && kind != "pencil") return new List<SpotPoint> { a, e };
            double dx = e.X - a.X, dy = e.Y - a.Y, l = Math.Sqrt(dx * dx + dy * dy);
            if (l == 0) l = 1;
            double nx = -dy / l, ny = dx / l, w = Math.Min(WavePt * Math.Max(1, s), l * WaveShare);
            return Bezier(a, new SpotPoint(a.X + dx / 3 + nx * w, a.Y + dy / 3 + ny * w), new SpotPoint(a.X + dx * 2 / 3 - nx * w, a.Y + dy * 2 / 3 - ny * w), e, CurveSegments);
        }

        // What is drawn (OT-120): the shape laid over the SEEN run only -- the anchor to where the straight line meets the body's edge --
        // so the whole soft S shows on every run, short or long, never half an S cut off under the panel
        public static List<SpotPoint> SeenPoints(SpotPoint a, SpotPoint e, string kind, double s, SpotBox body)
        {
            if (kind == "none") return new List<SpotPoint>();
            var run = Seen(new[] { a, e }, body);
            return run.Count < 2 ? run : Seen(Points(a, run[run.Count - 1], kind, s), body);
        }

        // The part seen: the points up to where the line goes under the body's box (the crossing on its edge), so a glass panel never shows
        // the run behind it; a line that starts inside the box: none
        public static List<SpotPoint> Seen(IReadOnlyList<SpotPoint> pts, SpotBox body)
        {
            var o = new List<SpotPoint>();
            bool In(SpotPoint q) => q.X > body.X && q.X < body.X + body.W && q.Y > body.Y && q.Y < body.Y + body.H;
            for (int i = 0; i < pts.Count; i++)
            {
                if (!In(pts[i])) { o.Add(pts[i]); continue; }
                if (i == 0) return o;
                o.Add(Edge(pts[i - 1], pts[i], body));
                return o;
            }
            return o;
        }

        // Where the segment from a (outside) to b (inside) enters the box: the later of its entries into the two slabs (x and y)
        private static SpotPoint Edge(SpotPoint a, SpotPoint b, SpotBox r)
        {
            double Enter(double p, double q, double lo, double hi) => p < lo ? (lo - p) / (q - p) : p > hi ? (hi - p) / (q - p) : 0;
            double t = Math.Max(0, Math.Min(1, Math.Max(Enter(a.X, b.X, r.X, r.X + r.W), Enter(a.Y, b.Y, r.Y, r.Y + r.H))));
            return new SpotPoint(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
        }

        // The line's core width and its halo's (the core plus 2 pt each side)
        public static double WidthPt(string kind, double s) => (OnTapDecl.LinePt.TryGetValue(kind ?? "", out var w) ? w : 3) * s;
        public static double HaloWidthPt(string kind, double s) => WidthPt(kind, s) + 2 * OnTapDecl.HaloPt * s;

        // A cubic Bezier in n segments (tcpBez)
        public static List<SpotPoint> Bezier(SpotPoint p0, SpotPoint p1, SpotPoint p2, SpotPoint p3, int n)
        {
            var o = new List<SpotPoint>();
            for (int i = 0; i <= n; i++)
            {
                double t = (double)i / n, u = 1 - t;
                o.Add(new SpotPoint(u * u * u * p0.X + 3 * u * u * t * p1.X + 3 * u * t * t * p2.X + t * t * t * p3.X,
                    u * u * u * p0.Y + 3 * u * u * t * p1.Y + 3 * u * t * t * p2.Y + t * t * t * p3.Y));
            }
            return o;
        }

        // The spring's coil along the base points (tcpCoil): a point every 2 pt, a turn every 11 pt, 5 pt each way, eased over 14 pt
        public static List<SpotPoint> Coil(List<SpotPoint> pts, double s)
        {
            var outp = new List<SpotPoint>();
            if (pts == null || pts.Count == 0) return outp;
            var lens = new List<double>();
            double tot = 0;
            for (int i = 1; i < pts.Count; i++)
            {
                double l = Math.Sqrt((pts[i].X - pts[i - 1].X) * (pts[i].X - pts[i - 1].X) + (pts[i].Y - pts[i - 1].Y) * (pts[i].Y - pts[i - 1].Y));
                lens.Add(l);
                tot += l;
            }
            double per = CoilPerPt * s, amp = CoilAmpPt * s, ease = CoilEaseCt * s, acc = 0;
            for (int i = 0; i < pts.Count - 1; i++)
            {
                var a = pts[i];
                var b = pts[i + 1];
                double l = lens[i] == 0 ? 0.001 : lens[i];
                int n = Math.Max(1, (int)Math.Floor(l / (2 * s) + 0.5));
                double tx = (b.X - a.X) / l, ty = (b.Y - a.Y) / l;
                for (int k = 0; k < n; k++)
                {
                    double f = (double)k / n, ss = acc + l * f, ph = ss / per * 2 * Math.PI;
                    double env = Math.Min(1, Math.Min(ss / ease, (tot - ss) / ease)), w = amp * Math.Sin(ph) * env;
                    outp.Add(new SpotPoint(a.X + (b.X - a.X) * f - ty * w, a.Y + (b.Y - a.Y) * f + tx * w));
                }
                acc += l;
            }
            outp.Add(pts[pts.Count - 1]);
            return outp;
        }
    }
}
