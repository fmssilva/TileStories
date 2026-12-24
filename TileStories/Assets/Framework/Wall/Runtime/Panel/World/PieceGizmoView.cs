// Move arrows: three pairs of 3D arrows on the wall's axes.
// §19 R3: x along the wall red, y up green, z (toward the visitor / into the wall) blue: the kit's LineRule.AxisX/Y/Z at --ts-cmp-gizmo-alpha, laid over the piece at its seat, 1.6 touch targets long with a head a touch target thick whatever the distance (placeholder ratios, U-WC2-7); the head-on lean is held for a drag; its transform follows the seat and the wall, its mesh rebuilds only when the size, the look, the lean or the alpha change; seen head-on the z pair leans on the mockup's diagonal (PieceTransformRule.ArrowScreenDir); no z on the flat wall. One mesh, one draw call, drawn over the wall and the piece (a control, not a thing in the room: UI/Default, always in the build, ZTest Always, in the Piece controls row (WorldLayers.Seat)); opens with one pulse, closes with a fade (none under Reduce motion).
// WorldPiece drives it each frame (Show) and asks Hit for PieceGestures' first finger; Drag maps a finger to its axis. 3D only, no screen document.
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PieceGizmoView
    {
        public const string ShaderName = "UI/Default";
        public const float Long = 1.6f, ShaftThick = 0.3f, HeadThick = 1f, HeadLong = 0.55f, Inset = 0.3f;

        private static readonly float[] Signs = { 1f, -1f };
        private static readonly Vector3[] Ring = new Vector3[4];

        private static Material _material;
        private readonly GameObject _go;
        private readonly Mesh _mesh = new() { name = "Move arrows" };
        private readonly List<Vector3> _v = new();
        private readonly List<Color> _c = new();
        private readonly List<int> _t = new();
        private readonly List<(Vector2 A, Vector2 B, GizmoAxis Axis)> _seen = new();
        private Camera _cam;
        private Vector3 _right, _up, _out;
        private double _openAt = double.NegativeInfinity, _closeAt = double.NegativeInfinity;
        private bool _held, _lean;
        private (bool, float, Vector2, float, Color, Color, Color, bool) _built;

        public int Builds { get; private set; }
        public string Changed { get; private set; } = "";

        public bool Open { get; private set; }
        public bool Drawn => _go.activeSelf;
        public bool HasZ { get; private set; }
        public float Alpha { get; private set; }
        public Vector2 ZScreen { get; private set; }
        public float ZPtPerM { get; private set; }
        public float PtPerM { get; private set; }
        public IReadOnlyList<(Vector2 A, Vector2 B, GizmoAxis Axis)> Seen => _seen;

        internal PieceGizmoView(Transform parent, int layer)
        {
            _go = new GameObject("Move arrows") { layer = layer };
            _go.transform.SetParent(parent, false);
            _mesh.MarkDynamic();
            _go.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var r = _go.AddComponent<MeshRenderer>();
            r.sharedMaterial = _material != null ? _material : _material = OnTop();
            WorldLayers.Seat(r, WorldLayerId.PieceControls);
            _go.SetActive(false);
        }

        private static Material OnTop()
        {
            var m = new Material(Shader.Find(ShaderName)) { name = "World arrows" };
            m.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
            return m;
        }

        public void SetOpen(bool open, double now)
        {
            if (open == Open) return;
            Open = open;
            if (open) _openAt = now;
            else _closeAt = now;
        }

        public void Hold(bool held) => _held = held;

        internal void Show(Camera cam, Transform wall, Vector3 seat, Vector2 sizeM, bool depth, (Color X, Color Y, Color Z) ink, float alpha, float touchPt, double now, bool motion)
        {
            _cam = cam;
            _seen.Clear();
            HasZ = depth;
            double pulse = KitTheme.Double("--ts-duration-pulse"), exit = KitTheme.Double("--ts-duration-exit");
            float k = Open ? 1f : motion && exit > 0 && now - _closeAt < exit ? 1f - (float)((now - _closeAt) / exit) : 0f;
            float lit = Open && motion && pulse > 0 && now - _openAt < pulse ? Mathf.Sin((float)((now - _openAt) / pulse) * Mathf.PI) : 0f;
            Alpha = Mathf.Lerp(alpha, 1f, lit) * k;
            bool on = cam != null && Alpha > 0f && touchPt > 0f;
            if (_go.activeSelf != on) _go.SetActive(on);
            if (!on) return;
            _right = wall.right.normalized;
            _up = wall.up.normalized;
            _out = -wall.forward.normalized;
            var o = Pt(seat);
            PtPerM = PieceTransformRule.Step(Mathf.Max(1e-3f, (Pt(seat + _right * 0.1f) - o).magnitude / 0.1f));
            float touchM = touchPt / PtPerM, len = touchM * Long;
            var zFull = (Pt(seat + _out * 0.1f) - o) * (10f * len);
            if (!_held) _lean = PieceTransformRule.HeadOn(zFull, touchPt / 2f);
            var zDir = _out;
            if (_lean)
            {
                float lean = PieceTransformRule.ZLeanDeg * Mathf.Deg2Rad;
                zDir = (_out * Mathf.Cos(lean) + (-_right - _up).normalized * Mathf.Sin(lean)).normalized;
            }
            var zSeen = Pt(seat + zDir * 0.1f) - o;
            ZScreen = PieceTransformRule.ArrowScreenDir(zSeen * (10f * len), touchPt / 4f);
            ZPtPerM = Mathf.Max(1e-3f, zSeen.magnitude / 0.1f);
            float hx = sizeM.x / 2f, hy = sizeM.y / 2f;
            var tr = _go.transform;
            tr.SetPositionAndRotation(seat, wall.rotation);
            var key = (_lean, touchM, sizeM, Alpha, ink.X, ink.Y, ink.Z, depth);
            bool build = !key.Equals(_built);
            if (build)
            {
                Changed = (key.Item1 != _built.Item1 ? "lean " : "") + (key.Item2 != _built.Item2 ? "size-on-screen " + key.Item2 + " " : "") + (key.Item3 != _built.Item3 ? "size " : "")
                    + (key.Item4 != _built.Item4 ? "alpha " + key.Item4 + " " : "") + (key.Item5 != _built.Item5 || key.Item6 != _built.Item6 || key.Item7 != _built.Item7 ? "ink " : "") + (key.Item8 != _built.Item8 ? "depth" : "");
                _built = key;
                Builds++;
                _v.Clear();
                _c.Clear();
                _t.Clear();
            }
            Pair(seat, _right, hx, touchM, ink.X, GizmoAxis.X, build);
            Pair(seat, _up, hy, touchM, ink.Y, GizmoAxis.Y, build);
            if (depth) Pair(seat, zDir, 0f, touchM, ink.Z, GizmoAxis.Z, build);
            if (!build) return;
            for (int i = 0; i < _v.Count; i++) _v[i] = tr.InverseTransformPoint(_v[i]);
            _mesh.Clear();
            _mesh.SetVertices(_v);
            _mesh.SetColors(_c);
            _mesh.SetTriangles(_t, 0);
            _mesh.RecalculateBounds();
        }

        private void Pair(Vector3 seat, Vector3 dir, float half, float touchM, Color ink, GizmoAxis axis, bool build)
        {
            ink.a *= Alpha;
            float len = touchM * Long;
            for (int i = 0; i < Signs.Length; i++)
            {
                var d = dir * Signs[i];
                var from = seat + d * Mathf.Max(0f, half - touchM * Inset);
                var to = from + d * len;
                if (build) Arrow(from, to, touchM, ink);
                _seen.Add((Pt(from), Pt(to), axis));
            }
        }

        private void Arrow(Vector3 from, Vector3 to, float touchM, Color ink)
        {
            var u = (to - from).normalized;
            var p = Vector3.Cross(u, Mathf.Abs(Vector3.Dot(u, _out)) > 0.9f ? _up : _out).normalized;
            var q = Vector3.Cross(u, p).normalized;
            float w = touchM * ShaftThick / 2f, hw = touchM * HeadThick / 2f;
            var neck = to - u * (touchM * HeadLong);
            Prism(from, neck, p * w, q * w, ink);
            int apex = Add(to, ink);
            int b0 = Add(neck + p * hw + q * hw, ink), b1 = Add(neck - p * hw + q * hw, ink), b2 = Add(neck - p * hw - q * hw, ink), b3 = Add(neck + p * hw - q * hw, ink);
            Tri(apex, b0, b1); Tri(apex, b1, b2); Tri(apex, b2, b3); Tri(apex, b3, b0);
            Tri(b0, b2, b1); Tri(b0, b3, b2);
        }

        private void Prism(Vector3 a, Vector3 b, Vector3 p, Vector3 q, Color ink)
        {
            (Ring[0], Ring[1], Ring[2], Ring[3]) = (p + q, -p + q, -p - q, p - q);
            int at = _v.Count;
            for (int i = 0; i < 4; i++) Add(a + Ring[i], ink);
            for (int i = 0; i < 4; i++) Add(b + Ring[i], ink);
            for (int i = 0; i < 4; i++)
            {
                int j = (i + 1) % 4;
                Tri(at + i, at + j, at + 4 + j);
                Tri(at + i, at + 4 + j, at + 4 + i);
            }
        }

        private int Add(Vector3 p, Color ink)
        {
            _v.Add(p);
            _c.Add(ink);
            return _v.Count - 1;
        }

        private void Tri(int a, int b, int c)
        {
            _t.Add(a);
            _t.Add(b);
            _t.Add(c);
        }

        private Vector2 Pt(Vector3 world)
        {
            var s = _cam.WorldToScreenPoint(world);
            return ScreenFrame.Of(_cam).ToPt(s);
        }

        public GizmoAxis Hit(Vector2 pt, float halfPt)
        {
            if (!Open || !_go.activeSelf) return GizmoAxis.None;
            var best = GizmoAxis.None;
            float near = halfPt;
            foreach (var (a, b, axis) in _seen)
            {
                float d = Segment(pt, a, b);
                if (d <= near) { near = d; best = axis; }
            }
            return best;
        }

        private static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            float t = ab.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }

        public Vector3 AxisDir(GizmoAxis axis) => axis == GizmoAxis.X ? _right : axis == GizmoAxis.Y ? _up : _out;

        internal void Dispose()
        {
            if (_go != null) Object.Destroy(_go);
            Object.Destroy(_mesh);
        }
    }
}
