// The 3D helpers' one mesh builder; parts tinted by group.
// Extruded arrow, chevron and check (Playful: an ink outline behind each, Outline), the floor ring, the visitor figure, a flat line on the wall (Line). uv1.w tells the shader the kind: 1 a lit face, 2 an edge in the look's ink,
// 3 a round body with an ink rim, -1 a flat shadow. Built into reused lists, so a rebuild and a recolour make no garbage; the outline adds vertices, no draw call.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    internal sealed class HelperShapes
    {
        public const string ShaderName = "TileStories/HelperMatcap";
        public const float Face = 1f;
        public const float Edge = 2f;
        public const float Round = 3f;
        public const float Shadow = -1f;
        public const float MiterMost = 3f;
        public const float OutlineBack = 0.05f;

        private static readonly int[] ArrowTris = { 0, 1, 5, 0, 5, 6, 2, 3, 4 };
        private static readonly int[] QuadTris = { 0, 1, 2, 0, 2, 3 };
        private static readonly List<Vector2> Grown = new();

        private static readonly List<Vector2> Poly = new();
        private static readonly List<int> PolyTris = new();
        private static Material _onTop, _inWorld;

        private readonly List<Vector3> _v = new();
        private readonly List<Vector3> _n = new();
        private readonly List<Vector4> _ink = new();
        private readonly List<Color> _c = new();
        private readonly List<int> _t = new();
        private readonly List<(int From, int Count, Color Ink)> _groups = new();

        public Mesh Mesh { get; } = new() { name = "Helper" };
        public int Builds { get; private set; }
        public int Groups => _groups.Count;
        public int Vertices => _v.Count;

        public HelperShapes() => Mesh.MarkDynamic();

        public float Outline { get; set; }

        public static Material Material(bool onTop)
        {
            ref var m = ref onTop ? ref _onTop : ref _inWorld;
            if (m != null) return m;
            m = new Material(Shader.Find(ShaderName)) { name = onTop ? "Helpers on top" : "Helpers in the world" };
            m.SetFloat("_ZTest", (float)(onTop ? UnityEngine.Rendering.CompareFunction.Always : UnityEngine.Rendering.CompareFunction.LessEqual));
            return m;
        }

        public void Begin()
        {
            _v.Clear();
            _n.Clear();
            _ink.Clear();
            _c.Clear();
            _t.Clear();
            _groups.Clear();
        }

        public int Group(Color ink)
        {
            _groups.Add((_v.Count, 0, ink));
            return _groups.Count - 1;
        }

        public void Apply()
        {
            for (int i = 0; i < _groups.Count; i++)
            {
                var g = _groups[i];
                int next = i + 1 < _groups.Count ? _groups[i + 1].From : _v.Count;
                _groups[i] = (g.From, next - g.From, g.Ink);
            }
            Mesh.Clear();
            Mesh.SetVertices(_v);
            Mesh.SetNormals(_n);
            Mesh.SetUVs(1, _ink);
            Mesh.SetColors(_c);
            Mesh.SetTriangles(_t, 0);
            Mesh.RecalculateBounds();
            Builds++;
        }

        public void Tint(int group, Color ink, float alpha)
        {
            var g = _groups[group];
            ink.a *= alpha;
            for (int i = g.From; i < g.From + g.Count; i++) _c[i] = ink;
        }

        public void Move(int group, Vector3 by, IReadOnlyList<Vector3> rest)
        {
            var g = _groups[group];
            for (int i = 0; i < g.Count; i++) _v[g.From + i] = rest[i] + by;
        }

        public void Keep(int group, List<Vector3> into)
        {
            into.Clear();
            var g = _groups[group];
            for (int i = 0; i < g.Count; i++) into.Add(_v[g.From + i]);
        }

        public Vector2 Span(int group, Vector3 axis)
        {
            var g = _groups[group];
            float lo = float.MaxValue, hi = float.MinValue;
            for (int i = g.From; i < g.From + g.Count; i++)
            {
                float d = Vector3.Dot(_v[i], axis);
                lo = Mathf.Min(lo, d);
                hi = Mathf.Max(hi, d);
            }
            return new Vector2(lo, hi);
        }

        public Vector3 Centre(int group)
        {
            var g = _groups[group];
            var sum = Vector3.zero;
            for (int i = g.From; i < g.From + g.Count; i++) sum += _v[i];
            return g.Count > 0 ? sum / g.Count : sum;
        }

        public void PushColours() => Mesh.SetColors(_c);

        public void PushVertices()
        {
            Mesh.SetVertices(_v);
            Mesh.RecalculateBounds();
        }

        public Color InkOf(int group) => _groups[group].Ink;

        public void Arrow(Vector3 at, Vector3 u, Vector3 v, Vector3 n, float length, float thick, float headW, float headL, float depth, Color c, float ink = 1f)
        {
            Poly.Clear();
            float t = thick / 2f, hw = headW / 2f, neck = length - headL;
            Poly.Add(new Vector2(0f, -t)); Poly.Add(new Vector2(neck, -t)); Poly.Add(new Vector2(neck, -hw)); Poly.Add(new Vector2(length, 0f));
            Poly.Add(new Vector2(neck, hw)); Poly.Add(new Vector2(neck, t)); Poly.Add(new Vector2(0f, t));
            PolyTris.Clear();
            PolyTris.AddRange(ArrowTris);
            Extrude(at, u, v, n, depth, c, ink);
        }

        public void Chevron(Vector3 at, Vector3 u, Vector3 v, Vector3 n, float length, float width, float notch, float depth, Color c, float ink = 1f)
        {
            Poly.Clear();
            Poly.Add(new Vector2(length, 0f)); Poly.Add(new Vector2(0f, width / 2f)); Poly.Add(new Vector2(notch, 0f)); Poly.Add(new Vector2(0f, -width / 2f));
            PolyTris.Clear();
            PolyTris.AddRange(QuadTris);
            Extrude(at, u, v, n, depth, c, ink);
        }

        public void Check(Vector3 at, Vector3 u, Vector3 v, Vector3 n, float size, float thick, float depth, Color c, float ink = 1f)
        {
            var a = new Vector2(-0.45f, 0.05f) * size;
            var b = new Vector2(-0.12f, -0.3f) * size;
            var e = new Vector2(0.48f, 0.35f) * size;
            Bar(at, u, v, n, a, b, thick, depth, c, ink);
            Bar(at, u, v, n, b, e, thick, depth, c, ink);
        }

        private void Bar(Vector3 at, Vector3 u, Vector3 v, Vector3 n, Vector2 a, Vector2 b, float thick, float depth, Color c, float ink)
        {
            var d = (b - a).normalized;
            var s = new Vector2(-d.y, d.x) * (thick / 2f);
            a -= d * (thick / 2f);
            b += d * (thick / 2f);
            Poly.Clear();
            Poly.Add(a - s); Poly.Add(b - s); Poly.Add(b + s); Poly.Add(a + s);
            PolyTris.Clear();
            PolyTris.AddRange(QuadTris);
            Extrude(at, u, v, n, depth, c, ink);
        }

        public void Flat(Vector3 at, Vector3 u, Vector3 v, Vector3 n, float length, float thick, float headW, float headL, Color c)
        {
            float t = thick / 2f, hw = headW / 2f, neck = length - headL;
            Poly.Clear();
            Poly.Add(new Vector2(0f, -t)); Poly.Add(new Vector2(neck, -t)); Poly.Add(new Vector2(neck, -hw)); Poly.Add(new Vector2(length, 0f));
            Poly.Add(new Vector2(neck, hw)); Poly.Add(new Vector2(neck, t)); Poly.Add(new Vector2(0f, t));
            int at0 = _v.Count;
            foreach (var q in Poly) Add(at + u * q.x + v * q.y, n, Shadow, c);
            foreach (int i in ArrowTris) _t.Add(at0 + i);
        }

        public void Ring(Vector3 at, Vector3 up, Vector3 forward, float radius, float width, float height, Color c, int segments = 28)
        {
            var side = Vector3.Cross(up, forward).normalized;
            float r0 = radius - width / 2f, r1 = radius + width / 2f;
            for (int i = 0; i < segments; i++)
            {
                float a0 = Mathf.PI * 2f * i / segments, a1 = Mathf.PI * 2f * (i + 1) / segments;
                Vector3 d0 = forward * Mathf.Cos(a0) + side * Mathf.Sin(a0), d1 = forward * Mathf.Cos(a1) + side * Mathf.Sin(a1);
                var top = up * height;
                Quad(at + d0 * r0 + top, at + d0 * r1 + top, at + d1 * r1 + top, at + d1 * r0 + top, up, Face, c);
                Quad(at + d0 * r1, at + d1 * r1, at + d1 * r1 + top, at + d0 * r1 + top, (d0 + d1).normalized, Edge, c);
                Quad(at + d1 * r0, at + d0 * r0, at + d0 * r0 + top, at + d1 * r0 + top, -(d0 + d1).normalized, Edge, c);
            }
        }

        public void Figure(Vector3 feet, Vector3 up, Vector3 forward, float height, Color c)
        {
            float head = height * 0.4f, bodyH = height * 0.5f, bodyW = height * 0.46f;
            var side = Vector3.Cross(up, forward).normalized;
            Lathe(feet, up, forward, side, i => Dome(i, bodyW, bodyH), 9, 20, c);
            Lathe(feet + up * (height - head), up, forward, side, i => Ball(i, head / 2f), 9, 20, c);
        }

        private static Vector2 Dome(float k, float w, float h)
        {
            float a = k * Mathf.PI / 2f;
            return new Vector2(w * Mathf.Cos(a) * (1f - 0.08f * Mathf.Sin(a)), h * Mathf.Sin(a));
        }

        private static Vector2 Ball(float k, float r)
        {
            float a = -Mathf.PI / 2f + k * Mathf.PI;
            return new Vector2(r * Mathf.Cos(a), r + r * Mathf.Sin(a));
        }

        private void Lathe(Vector3 at, Vector3 up, Vector3 forward, Vector3 side, System.Func<float, Vector2> profile, int rings, int segments, Color c)
        {
            int at0 = _v.Count;
            for (int r = 0; r <= rings; r++)
            {
                var p = profile((float)r / rings);
                var q = profile(Mathf.Min(1f, (r + 0.5f) / rings)) - profile(Mathf.Max(0f, (r - 0.5f) / rings));
                for (int s = 0; s <= segments; s++)
                {
                    float a = Mathf.PI * 2f * s / segments;
                    var d = forward * Mathf.Cos(a) + side * Mathf.Sin(a);
                    var n = (d * q.y - up * q.x).normalized;
                    if (n.sqrMagnitude < 1e-6f) n = p.y > 0f ? up : -up;
                    Add(at + d * p.x + up * p.y, n, Round, c);
                }
            }
            int row = segments + 1;
            for (int r = 0; r < rings; r++)
                for (int s = 0; s < segments; s++)
                {
                    int a = at0 + r * row + s, b = a + row;
                    Tri(a, b, a + 1);
                    Tri(a + 1, b, b + 1);
                }
        }

        private void Extrude(Vector3 at, Vector3 u, Vector3 v, Vector3 n, float depth, Color c, float ink)
        {
            var back = -n * depth;
            if (Outline > 0f) OutlineBehind(at + back * (1f + OutlineBack), u, v, n, c);
            int front0 = _v.Count;
            foreach (var p in Poly) Add(at + u * p.x + v * p.y, n, Face, c);
            for (int i = 0; i < PolyTris.Count; i += 3) Tri(front0 + PolyTris[i], front0 + PolyTris[i + 2], front0 + PolyTris[i + 1]);
            int back0 = _v.Count;
            foreach (var p in Poly) Add(at + u * p.x + v * p.y + back, -n, Face, c);
            for (int i = 0; i < PolyTris.Count; i += 3) Tri(back0 + PolyTris[i], back0 + PolyTris[i + 1], back0 + PolyTris[i + 2]);
            for (int i = 0; i < Poly.Count; i++)
            {
                var a = Poly[i];
                var b = Poly[(i + 1) % Poly.Count];
                var e = (b - a).normalized;
                var side = (u * e.y - v * e.x).normalized;
                Vector3 pa = at + u * a.x + v * a.y, pb = at + u * b.x + v * b.y;
                Quad(pa, pb, pb + back, pa + back, side, ink > 0f ? Edge : Face, c);
            }
        }


        private void OutlineBehind(Vector3 at, Vector3 u, Vector3 v, Vector3 n, Color c)
        {
            float size = 0f, area = 0f;
            for (int i = 0; i < Poly.Count; i++)
            {
                var a = Poly[i];
                var b = Poly[(i + 1) % Poly.Count];
                area += a.x * b.y - b.x * a.y;
                for (int j = 0; j < Poly.Count; j++) size = Mathf.Max(size, (Poly[j] - a).magnitude);
            }
            float w = Outline * size, turn = area >= 0f ? 1f : -1f;
            Grown.Clear();
            for (int i = 0; i < Poly.Count; i++)
            {
                var p = Poly[i];
                var e0 = (p - Poly[(i + Poly.Count - 1) % Poly.Count]).normalized;
                var e1 = (Poly[(i + 1) % Poly.Count] - p).normalized;
                var n0 = new Vector2(e0.y, -e0.x) * turn;
                var n1 = new Vector2(e1.y, -e1.x) * turn;
                var m = (n0 + n1) / Mathf.Max(1f + Vector2.Dot(n0, n1), 1f / MiterMost);
                Grown.Add(p + m * w);
            }
            int at0 = _v.Count;
            foreach (var p in Grown) Add(at + u * p.x + v * p.y, n, Edge, c);
            for (int i = 0; i < PolyTris.Count; i += 3) Tri(at0 + PolyTris[i], at0 + PolyTris[i + 2], at0 + PolyTris[i + 1]);
        }

        public void Line(Vector3 a, Vector3 b, Vector3 n, float width, Color c)
        {
            var d = b - a;
            if (d.sqrMagnitude < 1e-12f) return;
            var along = d.normalized * (width / 2f);
            var side = Vector3.Cross(n, d).normalized * (width / 2f);
            a -= along;
            b += along;
            Quad(a - side, b - side, b + side, a + side, n, Shadow, c);
        }

        private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, float kind, Color ink)
        {
            int i = _v.Count;
            Add(a, n, kind, ink);
            Add(b, n, kind, ink);
            Add(c, n, kind, ink);
            Add(d, n, kind, ink);
            Tri(i, i + 1, i + 2);
            Tri(i, i + 2, i + 3);
        }

        private void Add(Vector3 p, Vector3 n, float kind, Color c)
        {
            _v.Add(p);
            _n.Add(n);
            _ink.Add(new Vector4(0f, 0f, 0f, kind));
            _c.Add(c);
        }

        private void Tri(int a, int b, int c)
        {
            _t.Add(a);
            _t.Add(b);
            _t.Add(c);
        }

        public void Dispose() => HelperBody.Gone(Mesh);
    }
}
