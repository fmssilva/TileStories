// The move arrows (H6): three pairs of 3D arrows round a piece.
// The H4-D arrow, flat, on the wall's axes, drawn over the piece. x and y start against the piece's edges, z at its centre (front vivid, back ghost); an axis facing the camera snaps to the down-right diagonal
// (HelperArrowRule.Snap, held while Steady); 26 x 9 pt on screen (z lengthened so it shows near head-on, --ts-cmp-gizmo-min-seen); x and y pushed out past the client's controls (Avoid, ToPt); Playful outlined in ink; the client reads Arrows for its touch. Asked of Helpers.Show(Move).
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public sealed class TsMoveArrows : HelperBody
    {
        public const string LengthToken = "--ts-cmp-gizmo-len", TubeToken = "--ts-cmp-gizmo-tube", SnapToken = "--ts-cmp-gizmo-snap", BackToken = "--ts-cmp-gizmo-back-alpha",
            InkToken = "--ts-line-ink", MinSeenToken = "--ts-cmp-gizmo-min-seen";
        public const float Gap = 0.6f;
        public const float HeadWide = 1.9f;
        public const float HeadLong = 0.42f;
        public const float Depth = 0.55f;
        public const float PushStep = 0.25f;
        public const int PushMost = 16;
        public const int X = 0;
        public const int Y = 1;
        public const int Z = 2;

        private static readonly string[] AxisInk = { LineRule.AxisX, LineRule.AxisY, LineRule.AxisZ };
        private readonly List<(Vector3 From, Vector3 To, int Axis, bool Front)> _arrows = new();
        private readonly List<int> _groups = new();
        private Vector3 _snapX, _snapY, _snapZ;
        private bool _held;
        private int _key;
        private bool _keyed;
        private float _alpha = -1f;

        public IReadOnlyList<(Vector3 From, Vector3 To, int Axis, bool Front)> Arrows => _arrows;
        public bool Snapped { get; private set; }
        public Vector3 ZWay => _snapZ;
        public float Alpha { get; private set; }

        internal TsMoveArrows(HelperTarget t) : base(string.IsNullOrEmpty(t.Name) ? "Move arrows" : t.Name, t, true) { }

        public override void Move(HelperTarget t, double age)
        {
            _arrows.Clear();
            if (t.Alpha <= 0f || t.PtPerM <= 0f)
            {
                Hide();
                return;
            }
            Vector3 right = t.Right.normalized, up = t.Up.normalized, outward = t.Out.normalized;
            var toCam = (t.Eye - t.At).normalized;
            float snap = Number(SnapToken);
            if (!(t.Steady && _held))
            {
                _snapX = HelperArrowRule.Snap(right, toCam, right, up, snap, out bool sx);
                _snapY = HelperArrowRule.Snap(up, toCam, right, up, snap, out bool sy);
                _snapZ = HelperArrowRule.Snap(outward, toCam, right, up, snap, out bool sz);
                Snapped = sz || sx || sy;
            }
            _held = t.Steady;
            float m = 1f / t.PtPerM, len = Number(LengthToken) * m, tube = Number(TubeToken) * m, gap = tube * Gap;
            Pair(t, _snapX, t.Half.x + gap, len, X);
            Pair(t, _snapY, t.Half.y + gap, len, Y);
            if (t.Depth)
            {
                float zLen = len / Mathf.Max(Number(MinSeenToken), Vector3.Cross(_snapZ, toCam).magnitude);
                _arrows.Add((t.At, t.At + _snapZ * zLen, Z, true));
                _arrows.Add((t.At, t.At - _snapZ * zLen, Z, false));
            }
            Place(t.At, Quaternion.LookRotation(-outward, up));
            var tr = Go.transform;
            var key = Key(tr, toCam, tube);
            if (!_keyed || key != _key) Build(tr, toCam, tube, key);
            Alpha = t.Alpha;
            if (!Mathf.Approximately(_alpha, Alpha)) Paint();
            Wear(Colour(InkToken, Colour(LineRule.AxisZ, default)), Colour(LineRule.AxisZ, default), 1f);
            Show(true);
        }

        private void Pair(HelperTarget t, Vector3 dir, float half, float len, int axis)
        {
            float plus = Clear(t, dir, half, len), minus = Clear(t, -dir, half, len);
            _arrows.Add((t.At + dir * plus, t.At + dir * (plus + len), axis, true));
            _arrows.Add((t.At - dir * minus, t.At - dir * (minus + len), axis, true));
        }

        private float Clear(HelperTarget t, Vector3 dir, float from, float len)
        {
            if (t.ToPt == null || t.Avoid == null || t.Avoid.Count == 0) return from;
            float wide = Number(TubeToken) * HeadWide / 2f;
            for (int i = 0; i < PushMost; i++)
            {
                if (!HelperArrowRule.Hits(t.ToPt(t.At + dir * from), t.ToPt(t.At + dir * (from + len)), wide, t.Avoid)) return from;
                from += len * PushStep;
            }
            return from;
        }

        private int Key(Transform tr, Vector3 toCam, float tube)
        {
            var h = new System.HashCode();
            foreach (var a in _arrows)
            {
                h.Add(Round(tr.InverseTransformPoint(a.From)));
                h.Add(Round(tr.InverseTransformPoint(a.To)));
                h.Add(Round(tr.InverseTransformDirection(Face(a, toCam))));
            }
            h.Add(Mathf.Round(tube * 1e4f));
            foreach (var token in AxisInk) h.Add(Colour(token, default));
            h.Add(OutlineFor(Playful));
            return h.ToHashCode();
        }

        private static Vector3 Face((Vector3 From, Vector3 To, int Axis, bool Front) a, Vector3 toCam)
        {
            var dir = (a.To - a.From).normalized;
            return HelperArrowRule.Stepped(HelperArrowRule.Face(dir, toCam, Vector3.up), dir, Mathf.Abs(Vector3.Dot(dir, Vector3.up)) > 0.9f ? Vector3.right : Vector3.up);
        }

        private static Vector3 Round(Vector3 v) => new(Mathf.Round(v.x * 1e3f), Mathf.Round(v.y * 1e3f), Mathf.Round(v.z * 1e3f));

        private void Build(Transform tr, Vector3 toCam, float tube, int key)
        {
            Changed = _keyed ? "pose" : "first";
            _key = key;
            _keyed = true;
            Shapes.Begin();
            Shapes.Outline = OutlineFor(Playful);
            _groups.Clear();
            foreach (var a in _arrows)
            {
                var ink = Colour(AxisInk[a.Axis], default);
                _groups.Add(Shapes.Group(ink));
                Vector3 from = tr.InverseTransformPoint(a.From), to = tr.InverseTransformPoint(a.To);
                var u = (to - from).normalized;
                var n = tr.InverseTransformDirection(Face(a, toCam));
                var v = Vector3.Cross(n, u).normalized;
                float len = (to - from).magnitude;
                Shapes.Arrow(from + n * (tube * Depth / 2f), u, v, n, len, tube, tube * HeadWide, len * HeadLong, tube * Depth, ink);
            }
            Shapes.Apply();
            _alpha = -1f;
        }

        private void Paint()
        {
            _alpha = Alpha;
            float back = Number(BackToken);
            for (int i = 0; i < _arrows.Count && i < _groups.Count; i++)
                Shapes.Tint(_groups[i], Shapes.InkOf(_groups[i]), Alpha * HelperArrowRule.Ghost(_arrows[i].Front, back));
            Shapes.PushColours();
        }

        public override void Hide()
        {
            _arrows.Clear();
            base.Hide();
        }
    }
}
