// On tap's line route: the points from the marker to the float
using System;
using System.Collections.Generic;

namespace TileStories.Wall
{
    // The composed line's path from the marker's ring to the float's joint (the Lab's src/world/on-tap-compose.js tcpRoute, tcpBez,
    // tcpCoil, tcpCrosses, tcpLineSvg's points and x-ray, round L2b; Editor 1.3.5 Compose › Line, Line route; its passive rows: the line's
    // widths, the ring and the joint). Pure geometry in the layer's px (the flat frame on the wall, or the screen facing the phone); s the
    // float's scale (WorldSizeRule.DesignScale).
    //   - It leaves the ring (24 pt; 54 round a shown marker) toward the joint.
    //   - Direct, or no model, or a model the straight line misses: straight, or a soft S-curve for String and Pencil (18 segments).
    //   - Around a model it crosses: on the joint's side of the model box, 20 pt clear of it: String, Pencil and Spring an S-curve (24
    //     segments), the rest two elbows of radius 16 pt (a joint within an elbow of that column: the first elbow, then straight to it;
    //     the Lab's second elbow there ends 16 pt past the joint: PORT_MAP §12).
    //   - A Spring coils along it (a turn every 11 pt, 5 pt each way, easing in and out over 14 pt).
    //   - Direct through a model: the runs inside the model box are the x-ray pass (dashes 5 pt, alpha 0.75).
    // Unity: OnTapLine's LineRenderer takes these points (alignment TransformZ); the x-ray is its ZTest Greater pass.
    public static class OnTapRouteRule
    {
        public const double ClearPt = 20;
        public const double CoilPerPt = 11;
        public const double CoilAmpPt = 5;
        public const double CoilEaseCt = 14;

        // The anchor ring's radius: 54 pt round a shown marker, else 24 pt (a 6 pt dot inside it)
        public static double RingRadius(string marker, double s) => (marker == "show" ? OnTapDecl.RingShowPt : OnTapDecl.RingPt) / 2 * s;

        // The line's core width and its halo's (the core plus 2 pt each side)
        public static double WidthPt(string kind, double s) => (OnTapDecl.LinePt.TryGetValue(kind ?? "", out var w) ? w : 3) * s;
        public static double HaloWidthPt(string kind, double s) => WidthPt(kind, s) + 2 * OnTapDecl.HaloPt * s;

        // Does the segment a-b cross the box (23 samples between its ends)
        public static bool Crosses(SpotPoint a, SpotPoint b, SpotBox m)
        {
            for (int i = 1; i < 24; i++)
            {
                double x = a.X + (b.X - a.X) * i / 24, y = a.Y + (b.Y - a.Y) * i / 24;
                if (x > m.X && x < m.X + m.W && y > m.Y && y < m.Y + m.H) return true;
            }
            return false;
        }

        // The drawn points from the marker a to the joint e (tcpLineSvg): off the ring, routed, coiled for a Spring; none for Line None
        public static List<SpotPoint> Points(SpotPoint a, SpotPoint e, string kind, string route, SpotBox? model, double s, double ringRadius)
        {
            if (kind == "none") return new List<SpotPoint>();
            var basePts = Route(Start(a, e, ringRadius), e, kind, route, model, s);
            return kind == "spring" ? Coil(basePts, s) : basePts;
        }

        // Where the line leaves the ring: the marker moved its radius toward the joint
        public static SpotPoint Start(SpotPoint a, SpotPoint e, double ringRadius)
        {
            double dx = e.X - a.X, dy = e.Y - a.Y, len = Math.Sqrt(dx * dx + dy * dy);
            if (len == 0) len = 1;
            return new SpotPoint(a.X + dx / len * ringRadius, a.Y + dy / len * ringRadius);
        }

        // The base points from a to e: around the model on the free side, or direct (tcpRoute)
        public static List<SpotPoint> Route(SpotPoint a, SpotPoint e, string kind, string route, SpotBox? model, double s)
        {
            bool curve = kind == "string" || kind == "pencil";
            if (route == "direct" || model == null || !Crosses(a, e, model.Value))
            {
                if (curve)
                    return Bezier(a, new SpotPoint(a.X + (e.X - a.X) * .2 + 22 * s, a.Y + (e.Y - a.Y) * .35),
                        new SpotPoint(e.X - 18 * s, e.Y + (a.Y - e.Y) * .3), e, 18);
                return new List<SpotPoint> { a, e };
            }
            var m = model.Value;
            int side = e.X >= m.X + m.W / 2 ? 1 : -1;
            double cx = side > 0 ? m.X + m.W + ClearPt * s : m.X - ClearPt * s;
            if (curve || kind == "spring")
                return Bezier(a, new SpotPoint(cx + side * 60 * s, a.Y + 6 * s), new SpotPoint(cx + side * 24 * s, e.Y + 80 * s), e, 24);
            double r = OnTapDecl.ElbowPt * s;
            int dy = e.Y < a.Y ? -1 : 1, ex = e.X - cx >= 0 ? 1 : -1;
            var outp = new List<SpotPoint> { a, new SpotPoint(cx - side * r, a.Y) };
            for (int i = 1; i <= 4; i++)
            {
                double t = i / 4.0 * Math.PI / 2;
                outp.Add(new SpotPoint(cx - side * r * Math.Cos(t), a.Y + dy * r * Math.Sin(t)));
            }
            outp.Add(new SpotPoint(cx, e.Y - dy * r));
            if (Math.Abs(e.X - cx) <= r + 1)
            {
                outp.Add(e);
                return outp;
            }
            for (int i = 1; i <= 4; i++)
            {
                double t = i / 4.0 * Math.PI / 2;
                outp.Add(new SpotPoint(cx + ex * r * (1 - Math.Cos(t)), e.Y - dy * r * (1 - Math.Sin(t))));
            }
            outp.Add(e);
            return outp;
        }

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

        // The runs of the drawn points inside the model box (two points or more): the x-ray pass, for a Direct route only
        public static List<List<SpotPoint>> Xray(IReadOnlyList<SpotPoint> pts, string route, SpotBox? model)
        {
            var segs = new List<List<SpotPoint>>();
            if (model == null || route != "direct" || pts == null) return segs;
            var m = model.Value;
            List<SpotPoint> cur = null;
            foreach (var q in pts)
            {
                if (q.X > m.X && q.X < m.X + m.W && q.Y > m.Y && q.Y < m.Y + m.H)
                {
                    if (cur == null)
                    {
                        cur = new List<SpotPoint>();
                        segs.Add(cur);
                    }
                    cur.Add(q);
                }
                else cur = null;
            }
            segs.RemoveAll(sg => sg.Count < 2);
            return segs;
        }
    }
}
