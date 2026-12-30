// A wall shape as a soft-edged mesh in wall cm.
// The ring's outer edge has alpha 0, its inner edge 1 (alpha per vertex: a smooth edge with no blur); Wall Life and the Markers' «em destaque» draw it.
// An ear-clipped core inside (a looser cut when a self-touching inset leaves no clean ear); points in wall cm (x right, y down), Box gives 0..1 over the outer box.
// Clip cuts an outline to a box keeping its own edges (a region over two pictures stays its silhouette, never its bounding box); Smooth rounds its corners by the feather (WallShapeRule.Round), so no edge reads as a polygon.
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Wall
{
    public sealed class RegionMesh
    {
        public readonly List<WallPoint> Points = new List<WallPoint>();
        public readonly List<double> Alpha = new List<double>();
        public readonly List<int> Triangles = new List<int>();
        public double X0, Y0, X1, Y1;

        public double Width => X1 - X0;
        public double Height => Y1 - Y0;
        public int Count => Points.Count;
        public (double U, double V) Box(int i) => (Width > 0 ? (Points[i].X - X0) / Width : 0, Height > 0 ? (Points[i].Y - Y0) / Height : 0);
    }

    public static class RegionMaskRule
    {
        public const double MinFeatherCm = 0.01;

        public static RegionMesh Of(WallShape shape, double unitsPerCm, double featherCm)
        {
            var outline = WallShapeRule.Outline(shape, unitsPerCm);
            double cmPerUnit = unitsPerCm > 0 ? 1 / unitsPerCm : 1;
            return Of(outline.Points.Select(p => new WallPoint(p.X * cmPerUnit, p.Y * cmPerUnit)).ToList(), featherCm);
        }

        public static RegionMesh Box(double x0, double y0, double x1, double y1, double featherCm) =>
            Of(new List<WallPoint> { new WallPoint(x0, y0), new WallPoint(x1, y0), new WallPoint(x1, y1), new WallPoint(x0, y1) }, featherCm);

        public static RegionMesh Of(IReadOnlyList<WallPoint> outlineCm, double featherCm)
        {
            var mesh = new RegionMesh();
            var ring = Clean(outlineCm);
            if (ring.Count < 3) return mesh;
            double half = Math.Max(MinFeatherCm, featherCm) / 2;
            var outer = WallShapeRule.Offset(ring, half, true);
            var inner = WallShapeRule.Offset(ring, -half, true);
            int n = ring.Count;
            for (int i = 0; i < n; i++) Add(mesh, outer[i], 0);
            for (int i = 0; i < n; i++) Add(mesh, inner[i], 1);
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                mesh.Triangles.AddRange(new[] { i, j, n + j, i, n + j, n + i });
            }
            foreach (var t in EarClip(inner)) mesh.Triangles.Add(n + t);
            mesh.X0 = mesh.Points.Min(p => p.X);
            mesh.Y0 = mesh.Points.Min(p => p.Y);
            mesh.X1 = mesh.Points.Max(p => p.X);
            mesh.Y1 = mesh.Points.Max(p => p.Y);
            return mesh;
        }

        public static double Area(IReadOnlyList<WallPoint> p) => WallShapeRule.Area(p);

        // WallShapeRule.Round's radius is s x 6 cm: here the feather
        public static List<WallPoint> Smooth(IReadOnlyList<WallPoint> outlineCm, double featherCm) =>
            outlineCm == null || outlineCm.Count < 3 ? (outlineCm ?? new List<WallPoint>()).ToList() : WallShapeRule.Round(outlineCm, true, Math.Max(MinFeatherCm, featherCm) / 6, 1);

        public static List<WallPoint> Clip(IReadOnlyList<WallPoint> poly, double x0, double y0, double x1, double y1)
        {
            var o = (poly ?? new List<WallPoint>()).ToList();
            o = Half(o, p => p.X - x0, (a, b) => Lerp(a, b, (x0 - a.X) / (b.X - a.X)));
            o = Half(o, p => x1 - p.X, (a, b) => Lerp(a, b, (x1 - a.X) / (b.X - a.X)));
            o = Half(o, p => p.Y - y0, (a, b) => Lerp(a, b, (y0 - a.Y) / (b.Y - a.Y)));
            o = Half(o, p => y1 - p.Y, (a, b) => Lerp(a, b, (y1 - a.Y) / (b.Y - a.Y)));
            return o.Count >= 3 ? o : new List<WallPoint>();
        }

        private static WallPoint Lerp(WallPoint a, WallPoint b, double t) => new WallPoint(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

        private static List<WallPoint> Half(List<WallPoint> p, Func<WallPoint, double> side, Func<WallPoint, WallPoint, WallPoint> cut)
        {
            var o = new List<WallPoint>();
            for (int i = 0; i < p.Count; i++)
            {
                var a = p[i];
                var b = p[(i + 1) % p.Count];
                bool ina = side(a) >= 0, inb = side(b) >= 0;
                if (ina) o.Add(a);
                if (ina != inb) o.Add(cut(a, b));
            }
            return o;
        }

        public static List<int> EarClip(IReadOnlyList<WallPoint> poly)
        {
            var tris = new List<int>();
            var idx = Enumerable.Range(0, poly.Count).ToList();
            double sign = Area(poly) >= 0 ? 1 : -1;
            int guard = poly.Count * poly.Count;
            while (idx.Count > 3 && guard-- > 0)
            {
                if (Cut(poly, idx, tris, sign, true) || Cut(poly, idx, tris, sign, false)) continue;
                break;
            }
            if (idx.Count == 3) tris.AddRange(idx);
            return tris;
        }

        private static bool Cut(IReadOnlyList<WallPoint> poly, List<int> idx, List<int> tris, double sign, bool strict)
        {
            for (int k = 0; k < idx.Count; k++)
            {
                int a = idx[(k + idx.Count - 1) % idx.Count], b = idx[k], c = idx[(k + 1) % idx.Count];
                double turn = Cross(poly[a], poly[b], poly[c]) * sign;
                if (Math.Abs(turn) < 1e-9)
                {
                    idx.RemoveAt(k);
                    return true;
                }
                if (turn < 0) continue;
                if (strict && idx.Any(o => o != a && o != b && o != c && Inside(poly[o], poly[a], poly[b], poly[c]))) continue;
                tris.AddRange(new[] { a, b, c });
                idx.RemoveAt(k);
                return true;
            }
            return false;
        }

        private static List<WallPoint> Clean(IReadOnlyList<WallPoint> p)
        {
            var o = new List<WallPoint>();
            foreach (var q in p ?? new List<WallPoint>())
                if (o.Count == 0 || Math.Abs(o[o.Count - 1].X - q.X) + Math.Abs(o[o.Count - 1].Y - q.Y) > 1e-6) o.Add(q);
            if (o.Count > 1 && Math.Abs(o[0].X - o[o.Count - 1].X) + Math.Abs(o[0].Y - o[o.Count - 1].Y) <= 1e-6) o.RemoveAt(o.Count - 1);
            return o;
        }

        private static void Add(RegionMesh m, WallPoint p, double a)
        {
            m.Points.Add(p);
            m.Alpha.Add(a);
        }

        private static double Cross(WallPoint a, WallPoint b, WallPoint c) => (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);

        private static bool Inside(WallPoint p, WallPoint a, WallPoint b, WallPoint c)
        {
            double d1 = Cross(a, b, p), d2 = Cross(b, c, p), d3 = Cross(c, a, p);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }
    }
}
