// Move arrows: a piece's three axis pairs, asked of Helpers.Show(Move).
// TsMoveArrows draws them. §19 R3: x along the wall, y up, z toward the visitor / into the wall (front vivid, back ghost), seated in the Piece controls row (WorldLayers.Seat), clear of the shown buttons (Controls);
// full colour at rest; it opens with one rise and closes with a fade (none under Reduce motion), keeps the snap while held, and maps a finger to its axis (Hit, AxisDir).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PieceGizmoView
    {
        private readonly HelperHandle _arrows;
        private readonly VisualElement _look;
        private readonly System.Func<Vector3, Vector2> _toPt;
        private readonly List<Rect> _controls = new();
        private readonly List<(Vector2 A, Vector2 B, GizmoAxis Axis)> _seen = new();
        private Camera _cam;
        private Vector3 _right, _up, _out;
        private double _openAt = double.NegativeInfinity, _closeAt = double.NegativeInfinity;
        private bool _held;

        public TsMoveArrows Arrows => _arrows.Body3D<TsMoveArrows>();
        public int Builds => Arrows.Builds;
        public string Changed => Arrows.Changed;

        public bool Open { get; private set; }
        public bool Drawn => Arrows.Drawn;
        public bool HasZ { get; private set; }
        public float Alpha { get; private set; }
        public Vector2 ZScreen { get; private set; }
        public float ZPtPerM { get; private set; }
        public float PtPerM { get; private set; }
        public IReadOnlyList<(Vector2 A, Vector2 B, GizmoAxis Axis)> Seen => _seen;
        public IReadOnlyList<Rect> Controls => _controls;

        internal PieceGizmoView(Transform parent, int layer, VisualElement look)
        {
            _look = look;
            _toPt = Pt;
            _arrows = Helpers.Show(HelperKind.Move, new HelperTarget
            {
                Host = look, Name = "Move arrows", World = parent, Layer = layer, Seat = (r, under) => WorldLayers.Seat(r, WorldLayerId.PieceControls, under: under),
            }, this);
        }

        public void SetOpen(bool open, double now)
        {
            if (open == Open) return;
            Open = open;
            if (open) _openAt = now;
            else _closeAt = now;
        }

        public void Hold(bool held) => _held = held;

        internal void Show(Camera cam, Transform wall, Vector3 seat, Vector2 sizeM, bool depth, float riseFrom, double now, bool motion)
        {
            _cam = cam;
            _seen.Clear();
            HasZ = depth;
            double pulse = KitTheme.Double("--ts-duration-pulse"), exit = KitTheme.Double("--ts-duration-exit");
            float k = Open ? 1f : motion && exit > 0 && now - _closeAt < exit ? 1f - (float)((now - _closeAt) / exit) : 0f;
            float rise = Open && motion && pulse > 0 && now - _openAt < pulse ? (float)((now - _openAt) / pulse) : 1f;
            Alpha = Mathf.Lerp(riseFrom, 1f, rise) * k;
            if (cam == null || Alpha <= 0f)
            {
                _arrows.Hide();
                return;
            }
            _right = wall.right.normalized;
            _up = wall.up.normalized;
            _out = -wall.forward.normalized;
            var o = Pt(seat);
            PtPerM = PieceTransformRule.Step(Mathf.Max(1e-3f, (Pt(seat + _right * 0.1f) - o).magnitude / 0.1f));
            _controls.Clear();
            if (_look.panel != null) Buttons(_look.panel.visualTree);
            _arrows.Move(new HelperTarget
            {
                At = seat, Right = _right, Up = _up, Out = _out, Eye = cam.transform.position, Half = sizeM / 2f, Depth = depth, PtPerM = PtPerM, Alpha = Alpha, Steady = _held,
                Avoid = _controls, ToPt = _toPt,
            });
            foreach (var (from, to, axis, _) in Arrows.Arrows)
                _seen.Add((Pt(from), Pt(to), axis == TsMoveArrows.X ? GizmoAxis.X : axis == TsMoveArrows.Y ? GizmoAxis.Y : GizmoAxis.Z));
            var zSeen = Pt(seat + Arrows.ZWay * 0.1f) - o;
            ZScreen = PieceTransformRule.ArrowScreenDir(zSeen * 10f, 1e-3f);
            ZPtPerM = Mathf.Max(1e-3f, zSeen.magnitude / 0.1f);
        }

        private void Buttons(VisualElement e)
        {
            if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden) return;
            if (e is TsIconButton || e is TsButton)
            {
                var r = e.worldBound;
                if (r.width > 0f && r.height > 0f) _controls.Add(r);
                return;
            }
            for (int i = 0; i < e.childCount; i++) Buttons(e[i]);
        }

        private Vector2 Pt(Vector3 world) => ScreenFrame.Of(_cam).ToPt(WorldLayer.OnScreenPx(_cam, world));

        public GizmoAxis Hit(Vector2 pt, float halfPt)
        {
            if (!Open || !Drawn) return GizmoAxis.None;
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

        internal void Dispose() => _arrows.Dispose();
    }
}
