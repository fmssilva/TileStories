// A wall shape's outline, length, slice, box and a tap inside it
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Wall
{
    // The wall's geometry (the Lab's src/world/geometry.js, pure; Editor node 3.3.2 places.a-poi.position-and-shape
    // .region-shapes-and-knots): a shape's outline from its knots (sharp, smooth, rounded corners), its length, area, offset, a slice (a
    // line drawing itself on), a window (a comet's tail), the point and tangent at a length, its box, corner smoothing and whether a
    // point is inside (a tap on a region). Everything is in wall units; a rounded corner's radius and the smoothing are in cm, turned
    // into units by unitsPerCm (the Lab's pxcm; WallUnits.UnitsPerCm). Unity draws the outline as a SplineContainer or a line
    // renderer; this rule is what both and the tap read.
    public static class WallShapeRule
    {
        // Samples per cubic segment and per rounded corner's arc (the Lab's 16 and 10)
        public const int CubicSamples = 16;
        public const int ArcSamples = 10;

        // A knot's corner: a path's two ends are always sharp (Lab wallCorner)
        public static string Corner(WallShape shape, int i)
        {
            int n = shape.knots.Count;
            if (shape.type == "path" && (i == 0 || i == n - 1)) return "sharp";
            var c = shape.knots[i].corner;
            return string.IsNullOrEmpty(c) ? shape.default_corner ?? "sharp" : c;
        }

        // The shape's knots as points; a rect's two knots become its four corners, a point is its spot
        public static List<WallPoint> KnotPoints(WallShape shape)
        {
            if (shape == null) return new List<WallPoint>();
            if (shape.type == "point") return new List<WallPoint> { new WallPoint(shape.at.x, shape.at.y) };
            var k = shape.knots ?? new List<WallKnot>();
            if (shape.type == "rect" && k.Count >= 2)
            {
                double x0 = Math.Min(k[0].x, k[1].x), x1 = Math.Max(k[0].x, k[1].x), y0 = Math.Min(k[0].y, k[1].y), y1 = Math.Max(k[0].y, k[1].y);
                return new List<WallPoint> { new WallPoint(x0, y0), new WallPoint(x1, y0), new WallPoint(x1, y1), new WallPoint(x0, y1) };
            }
            return k.Select(p => new WallPoint(p.x, p.y)).ToList();
        }

        // The outline as points (Lab wallShape): knots -> cubic segments (sharp; smooth: a tangent of a sixth of its neighbours' span;
        // rounded: a quadratic arc of the knot's radius in cm, at most half of either neighbouring edge)
        public static WallOutline Outline(WallShape shape, double unitsPerCm)
        {
            var o = new WallOutline();
            if (shape == null) return o;
            if (shape.type == "rect" || shape.type == "point")
            {
                o.Points.AddRange(KnotPoints(shape));
                o.Closed = shape.type == "rect" && o.Points.Count == 4;
                if (o.Closed) o.Points.Add(o.Points[0]);
                return o;
            }
            var kn = shape.knots ?? new List<WallKnot>();
            int n = kn.Count;
            if (shape.type == "points" || n < 2)
            {
                o.Points.AddRange(kn.Select(p => new WallPoint(p.x, p.y)));
                return o;
            }
            bool closed = shape.type == "polygon" && n >= 3;
            o.Closed = closed;
            var info = new (WallPoint InP, WallPoint OutP, double Tx, double Ty, WallPoint? Ctrl)[n];
            for (int i = 0; i < n; i++)
            {
                var p = kn[i];
                string c = Corner(shape, i);
                bool hasP = closed || i > 0, hasN = closed || i < n - 1;
                var pr = hasP ? kn[(i - 1 + n) % n] : p;
                var nx = hasN ? kn[(i + 1) % n] : p;
                var at = new WallPoint(p.x, p.y);
                if (c == "smooth")
                    info[i] = (at, at, (nx.x - pr.x) / 6.0, (nx.y - pr.y) / 6.0, null);
                else if (c == "rounded" && hasP && hasN)
                {
                    double d1 = Hypot(pr.x - p.x, pr.y - p.y), d2 = Hypot(nx.x - p.x, nx.y - p.y);
                    if (d1 == 0) d1 = 1;
                    if (d2 == 0) d2 = 1;
                    double r = Math.Min(Math.Min(p.radius * unitsPerCm, d1 / 2), d2 / 2);
                    info[i] = (new WallPoint(p.x + (pr.x - p.x) / d1 * r, p.y + (pr.y - p.y) / d1 * r),
                        new WallPoint(p.x + (nx.x - p.x) / d2 * r, p.y + (nx.y - p.y) / d2 * r), 0, 0, at);
                }
                else
                    info[i] = (at, at, 0, 0, null);
            }
            o.Points.Add(info[0].OutP);
            int segs = closed ? n : n - 1;
            for (int i = 0; i < segs; i++)
            {
                o.Seg.Add(o.Points.Count - 1);
                var a = info[i];
                var b = info[(i + 1) % n];
                var p0 = a.OutP;
                var p1 = new WallPoint(p0.X + a.Tx, p0.Y + a.Ty);
                var p2 = new WallPoint(b.InP.X - b.Tx, b.InP.Y - b.Ty);
                var p3 = b.InP;
                for (int j = 1; j <= CubicSamples; j++)
                {
                    double u = (double)j / CubicSamples, v = 1 - u;
                    var q = new WallPoint(v * v * v * p0.X + 3 * v * v * u * p1.X + 3 * v * u * u * p2.X + u * u * u * p3.X,
                        v * v * v * p0.Y + 3 * v * v * u * p1.Y + 3 * v * u * u * p2.Y + u * u * u * p3.Y);
                    o.Points.Add(q);
                    if (j == CubicSamples / 2) o.Mids.Add((i, q));
                }
                if (b.Ctrl.HasValue && (closed || i + 1 < n - 1))
                {
                    var ctl = b.Ctrl.Value;
                    for (int k = 1; k <= ArcSamples; k++)
                    {
                        double w = (double)k / ArcSamples, z = 1 - w;
                        o.Points.Add(new WallPoint(z * z * b.InP.X + 2 * z * w * ctl.X + w * w * b.OutP.X, z * z * b.InP.Y + 2 * z * w * ctl.Y + w * w * b.OutP.Y));
                    }
                }
            }
            o.Seg.Add(o.Points.Count - 1);
            return o;
        }

        // A polyline's length (Lab wallLen)
        public static double Length(IReadOnlyList<WallPoint> p)
        {
            double l = 0;
            for (int i = 1; i < p.Count; i++) l += Hypot(p[i].X - p[i - 1].X, p[i].Y - p[i - 1].Y);
            return l;
        }

        // The signed area (Lab wallArea): positive when the points turn counter-clockwise in a y-up frame
        public static double Area(IReadOnlyList<WallPoint> p)
        {
            double a = 0;
            for (int i = 0; i < p.Count; i++)
            {
                var q = p[(i + 1) % p.Count];
                a += p[i].X * q.Y - q.X * p[i].Y;
            }
            return a / 2;
        }

        // The outline moved d outwards (a closed shape: outside whatever its winding; a path: to its left), mitred, the mitre capped
        // (Lab wallOffset)
        public static List<WallPoint> Offset(IReadOnlyList<WallPoint> p, double d, bool closed)
        {
            int n = p.Count;
            if (n < 2 || d == 0) return p.ToList();
            double s = closed ? (Area(p) > 0 ? -1 : 1) : 1;
            WallPoint? Far(int i, int step)
            {
                for (int j = 1; j < n; j++)
                {
                    int k = closed ? ((i + step * j + n * 4) % n) : i + step * j;
                    if (k < 0 || k >= n) return null;
                    if (Hypot(p[k].X - p[i].X, p[k].Y - p[i].Y) > 1e-6) return p[k];
                }
                return null;
            }
            (double X, double Y) Nr(WallPoint u, WallPoint v)
            {
                double dx = v.X - u.X, dy = v.Y - u.Y, l = Hypot(dx, dy);
                if (l == 0) l = 1;
                return (-dy / l, dx / l);
            }
            var outp = new List<WallPoint>(n);
            for (int i = 0; i < n; i++)
            {
                var a = Far(i, -1);
                var b = Far(i, 1);
                var pi = p[i];
                (double X, double Y)? n1 = a.HasValue ? Nr(a.Value, pi) : ((double, double)?)null;
                (double X, double Y)? n2 = b.HasValue ? Nr(pi, b.Value) : ((double, double)?)null;
                (double X, double Y) m = n1.HasValue && n2.HasValue ? (n1.Value.X + n2.Value.X, n1.Value.Y + n2.Value.Y) : n1 ?? n2 ?? (0, 0);
                double l = Hypot(m.X, m.Y);
                if (l == 0) l = 1;
                m = (m.X / l, m.Y / l);
                double k = n1.HasValue && n2.HasValue ? 1 / Math.Max(0.35, m.X * n1.Value.X + m.Y * n1.Value.Y) : 1;
                outp.Add(new WallPoint(pi.X + m.X * d * s * k, pi.Y + m.Y * d * s * k));
            }
            return outp;
        }

        // The first f (0..1) of the part between indices a and b: a line drawing itself on (Lab wallSlice)
        public static List<WallPoint> Slice(IReadOnlyList<WallPoint> p, int a, int b, double f)
        {
            var sub = p.Skip(a).Take(b - a + 1).ToList();
            if (f >= 1) return sub;
            if (f <= 0 || sub.Count < 2) return new List<WallPoint>();
            double goal = Length(sub) * f, acc = 0;
            var outp = new List<WallPoint> { sub[0] };
            for (int i = 1; i < sub.Count; i++)
            {
                double l = Hypot(sub[i].X - sub[i - 1].X, sub[i].Y - sub[i - 1].Y);
                if (acc + l >= goal)
                {
                    double u = (goal - acc) / (l == 0 ? 1 : l);
                    outp.Add(new WallPoint(sub[i - 1].X + (sub[i].X - sub[i - 1].X) * u, sub[i - 1].Y + (sub[i].Y - sub[i - 1].Y) * u));
                    return outp;
                }
                acc += l;
                outp.Add(sub[i]);
            }
            return outp;
        }

        // The part of a polyline between two lengths: a comet's tail (Lab wallWindow)
        public static List<WallPoint> Window(IReadOnlyList<WallPoint> p, double from, double to)
        {
            var outp = new List<WallPoint>();
            double acc = 0;
            for (int i = 1; i < p.Count; i++)
            {
                var a = p[i - 1];
                var b = p[i];
                double l = Hypot(b.X - a.X, b.Y - a.Y), s = acc, e = acc + l;
                acc = e;
                if (e < from || s > to || l == 0) continue;
                double u0 = Clamp01((from - s) / l), u1 = Clamp01((to - s) / l);
                if (outp.Count == 0) outp.Add(new WallPoint(a.X + (b.X - a.X) * u0, a.Y + (b.Y - a.Y) * u0));
                outp.Add(new WallPoint(a.X + (b.X - a.X) * u1, a.Y + (b.Y - a.Y) * u1));
            }
            return outp;
        }

        // The point and tangent at length s along a polyline; past its end, its last point and last direction (Lab wallPointAt)
        public static WallPointAt PointAt(IReadOnlyList<WallPoint> p, double s)
        {
            double acc = 0;
            for (int i = 1; i < p.Count; i++)
            {
                var a = p[i - 1];
                var b = p[i];
                double l = Hypot(b.X - a.X, b.Y - a.Y);
                if (acc + l >= s && l > 0)
                {
                    double u = (s - acc) / l;
                    return new WallPointAt(a.X + (b.X - a.X) * u, a.Y + (b.Y - a.Y) * u, (b.X - a.X) / l, (b.Y - a.Y) / l);
                }
                acc += l;
            }
            var a2 = p.Count >= 2 ? p[p.Count - 2] : p[0];
            var b2 = p[p.Count - 1];
            double l2 = Hypot(b2.X - a2.X, b2.Y - a2.Y);
            if (l2 == 0) l2 = 1;
            return new WallPointAt(b2.X, b2.Y, (b2.X - a2.X) / l2, (b2.Y - a2.Y) / l2);
        }

        // The box round some points (Lab wallBox)
        public static WallBox Box(IReadOnlyList<WallPoint> p) =>
            new WallBox(p.Min(q => q.X), p.Min(q => q.Y), p.Max(q => q.X), p.Max(q => q.Y));

        // The collinear samples dropped (a point within tol of the line through its neighbours) (Lab wallSimplify)
        public static List<WallPoint> Simplify(IReadOnlyList<WallPoint> p, bool closed, double tol = 0.35)
        {
            if (p.Count < 3) return p.ToList();
            int n = p.Count;
            var outp = new List<WallPoint>();
            for (int i = 0; i < n; i++)
            {
                if (!closed && (i == 0 || i == n - 1))
                {
                    outp.Add(p[i]);
                    continue;
                }
                var a = p[(i - 1 + n) % n];
                var b = p[i];
                var c = p[(i + 1) % n];
                double ac = Hypot(c.X - a.X, c.Y - a.Y);
                double cr = Math.Abs((b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X)) / (ac == 0 ? 1 : ac);
                if (cr > tol) outp.Add(b);
            }
            return outp.Count >= (closed ? 3 : 2) ? outp : p.ToList();
        }

        // Corner smoothing that shows: the collinear samples dropped, then each real corner rounded with an arc of s x 6 cm, never more
        // than 45 % of the shorter neighbouring edge (an imprecise hand-drawn outline reads as a clean, rounded one) (Lab wallRound)
        public static List<WallPoint> Round(IReadOnlyList<WallPoint> p, bool closed, double s, double unitsPerCm)
        {
            if (s == 0 || p.Count < 3) return p.ToList();
            var q = Simplify(p, closed);
            int n = q.Count;
            double rMax = s * 6 * unitsPerCm;
            var outp = new List<WallPoint>();
            for (int i = 0; i < n; i++)
            {
                if (!closed && (i == 0 || i == n - 1))
                {
                    outp.Add(q[i]);
                    continue;
                }
                var a = q[(i - 1 + n) % n];
                var b = q[i];
                var c = q[(i + 1) % n];
                double la = Hypot(a.X - b.X, a.Y - b.Y), lc = Hypot(c.X - b.X, c.Y - b.Y), d = Math.Min(rMax, 0.45 * Math.Min(la, lc));
                if (d < 0.2)
                {
                    outp.Add(b);
                    continue;
                }
                var p0 = new WallPoint(b.X + (a.X - b.X) / la * d, b.Y + (a.Y - b.Y) / la * d);
                var p2 = new WallPoint(b.X + (c.X - b.X) / lc * d, b.Y + (c.Y - b.Y) / lc * d);
                for (int k = 0; k <= 8; k++)
                {
                    double t = k / 8.0, u = 1 - t;
                    outp.Add(new WallPoint(u * u * p0.X + 2 * u * t * b.X + t * t * p2.X, u * u * p0.Y + 2 * u * t * b.Y + t * t * p2.Y));
                }
            }
            return outp;
        }

        // Is a point inside a closed polyline (even-odd): a tap on a region (Lab wallInside)
        public static bool Inside(IReadOnlyList<WallPoint> p, double x, double y)
        {
            bool c = false;
            for (int i = 0, j = p.Count - 1; i < p.Count; j = i++)
            {
                var a = p[i];
                var b = p[j];
                double dy = b.Y - a.Y;
                if ((a.Y > y) != (b.Y > y) && x < (b.X - a.X) * (y - a.Y) / (dy == 0 ? 1e-9 : dy) + a.X) c = !c;
            }
            return c;
        }

        internal static double Hypot(double x, double y) => Math.Sqrt(x * x + y * y);
        internal static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
    }
}
