// Soft light as one vertex-alpha mesh: no bands, no Painter2D fills.
// Ellipse: rings at the given distances (0 centre, 1 rim), each ring's alpha asked of the caller, an optional rect left empty; Wedge: a ray fading from near to far;
// Line: a band fading to clear on both sides. TsGlint's blobs, the edge light (EdgeIndicatorView) and the goal's rays (CelebrateEffect) draw through it.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class SoftFill
    {
        public const int Segments = 28;

        private struct Point
        {
            public Vector2 At;
            public Color Tint;
            public Point(Vector2 at, Color tint) { At = at; Tint = tint; }
        }

        public static void Ellipse(MeshGenerationContext mgc, Vector2 centre, float rx, float ry, float angleDeg, Color colour, IReadOnlyList<float> rings, Func<float, float> alphaAt,
            float grow = 0f, Rect? hole = null) => Emit(mgc, EllipseMesh(centre, rx, ry, angleDeg, colour, rings, alphaAt, grow, hole));

        public static (List<Vertex> Verts, List<ushort> Idx) EllipseMesh(Vector2 centre, float rx, float ry, float angleDeg, Color colour, IReadOnlyList<float> rings, Func<float, float> alphaAt,
            float grow = 0f, Rect? hole = null)
        {
            var verts = new List<Vertex>();
            var idx = new List<ushort>();
            if (rings == null || rings.Count < 2 || alphaAt == null) return (verts, idx);
            float rad = angleDeg * Mathf.Deg2Rad, cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
            var grid = new Point[rings.Count, Segments];
            for (int ring = 0; ring < rings.Count; ring++)
            {
                float d = rings[ring];
                var tint = Tint(colour, alphaAt(d));
                for (int s = 0; s < Segments; s++)
                {
                    float a = s * Mathf.PI * 2f / Segments;
                    float x = Mathf.Cos(a) * (rx * d + grow), y = Mathf.Sin(a) * (ry * d + grow);
                    grid[ring, s] = new Point(centre + new Vector2(x * cos - y * sin, x * sin + y * cos), tint);
                }
            }
            var middle = new Point(centre, Tint(colour, alphaAt(rings[0])));
            for (int s = 0; s < Segments; s++)
            {
                int n = (s + 1) % Segments;
                if (rings[0] <= 0f) Triangle(verts, idx, middle, grid[1, s], grid[1, n], hole);
                for (int ring = rings[0] <= 0f ? 2 : 1; ring < rings.Count; ring++)
                {
                    Triangle(verts, idx, grid[ring - 1, s], grid[ring, s], grid[ring, n], hole);
                    Triangle(verts, idx, grid[ring - 1, s], grid[ring, n], grid[ring - 1, n], hole);
                }
            }
            return (verts, idx);
        }

        public static void Wedge(MeshGenerationContext mgc, Vector2 apex, float fromDeg, float toDeg, float near, float far, Color colour) =>
            Emit(mgc, WedgeMesh(apex, fromDeg, toDeg, near, far, colour));

        public static (List<Vertex> Verts, List<ushort> Idx) WedgeMesh(Vector2 apex, float fromDeg, float toDeg, float near, float far, Color colour)
        {
            var verts = new List<Vertex>();
            var idx = new List<ushort>();
            if (far <= near) return (verts, idx);
            Vector2 a = Dir(fromDeg), b = Dir(toDeg);
            var clear = Tint(colour, 0f);
            var q = new[] { new Point(apex + a * near, colour), new Point(apex + b * near, colour), new Point(apex + b * far, clear), new Point(apex + a * far, clear) };
            Triangle(verts, idx, q[0], q[1], q[2], null);
            Triangle(verts, idx, q[0], q[2], q[3], null);
            return (verts, idx);
        }

        public static void Line(MeshGenerationContext mgc, Vector2 a, Vector2 b, float half, Color colour, float alphaA, float alphaB) =>
            Emit(mgc, LineMesh(a, b, half, colour, alphaA, alphaB));

        public static (List<Vertex> Verts, List<ushort> Idx) LineMesh(Vector2 a, Vector2 b, float half, Color colour, float alphaA, float alphaB)
        {
            var verts = new List<Vertex>();
            var idx = new List<ushort>();
            var along = b - a;
            if (along.sqrMagnitude < 1e-6f || half <= 0f) return (verts, idx);
            var side = new Vector2(-along.y, along.x).normalized * half;
            Color ca = Tint(colour, alphaA), cb = Tint(colour, alphaB), clear = Tint(colour, 0f);
            foreach (float k in new[] { 1f, -1f })
            {
                Triangle(verts, idx, new Point(a, ca), new Point(b, cb), new Point(b + side * k, clear), null);
                Triangle(verts, idx, new Point(a, ca), new Point(b + side * k, clear), new Point(a + side * k, clear), null);
            }
            return (verts, idx);
        }

        public static Vector2 Dir(float deg) => new(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));

        private static Color Tint(Color c, float alpha) => new(c.r, c.g, c.b, c.a * Mathf.Clamp01(alpha));

        private static void Triangle(List<Vertex> verts, List<ushort> idx, Point a, Point b, Point c, Rect? hole)
        {
            if (a.Tint.a <= 0f && b.Tint.a <= 0f && c.Tint.a <= 0f) return;
            var tri = new List<Point> { a, b, c };
            if (hole is not Rect h || h.width <= 0f || h.height <= 0f) { Fan(verts, idx, tri); return; }
            foreach (var strip in Outside(h)) Fan(verts, idx, Clip(tri, strip));
        }

        private static IEnumerable<(Vector2 Normal, float Offset)[]> Outside(Rect h)
        {
            yield return new[] { (Vector2.left, -h.xMin) };
            yield return new[] { (Vector2.right, h.xMax) };
            yield return new[] { (Vector2.right, h.xMin), (Vector2.left, -h.xMax), (Vector2.down, -h.yMin) };
            yield return new[] { (Vector2.right, h.xMin), (Vector2.left, -h.xMax), (Vector2.up, h.yMax) };
        }

        private static List<Point> Clip(List<Point> poly, (Vector2 Normal, float Offset)[] planes)
        {
            foreach (var (normal, offset) in planes)
            {
                if (poly.Count == 0) break;
                var kept = new List<Point>();
                for (int i = 0; i < poly.Count; i++)
                {
                    Point c = poly[i], d = poly[(i + 1) % poly.Count];
                    float dc = Vector2.Dot(normal, c.At) - offset, dd = Vector2.Dot(normal, d.At) - offset;
                    if (dc >= 0f) kept.Add(c);
                    if (dc >= 0f != dd >= 0f)
                    {
                        float t = dc / (dc - dd);
                        kept.Add(new Point(Vector2.Lerp(c.At, d.At, t), Color.Lerp(c.Tint, d.Tint, t)));
                    }
                }
                poly = kept;
            }
            return poly;
        }

        private static void Fan(List<Vertex> verts, List<ushort> idx, List<Point> poly)
        {
            if (poly.Count < 3) return;
            float area = 0f;
            for (int i = 0; i < poly.Count; i++)
            {
                Vector2 p = poly[i].At, q = poly[(i + 1) % poly.Count].At;
                area += p.x * q.y - q.x * p.y;
            }
            if (Mathf.Abs(area) < 1e-6f) return;
            if (area < 0f) poly.Reverse();
            int first = verts.Count;
            foreach (var p in poly) verts.Add(new Vertex { position = new Vector3(p.At.x, p.At.y, Vertex.nearZ), tint = p.Tint });
            for (int i = 1; i < poly.Count - 1; i++)
            {
                idx.Add((ushort)first);
                idx.Add((ushort)(first + i));
                idx.Add((ushort)(first + i + 1));
            }
        }

        private static void Emit(MeshGenerationContext mgc, (List<Vertex> Verts, List<ushort> Idx) m)
        {
            var (verts, idx) = m;
            if (verts.Count == 0 || idx.Count == 0 || verts.Count > ushort.MaxValue) return;
            var mesh = mgc.Allocate(verts.Count, idx.Count);
            mesh.SetAllVertices(verts.ToArray());
            mesh.SetAllIndices(idx.ToArray());
        }
    }
}
