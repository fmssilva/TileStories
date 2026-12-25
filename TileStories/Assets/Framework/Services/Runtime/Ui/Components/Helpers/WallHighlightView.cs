// The show frame flush on the wall (H13): one flat line mesh.
// The same ShowFrameRule as TsShowFrame, measured in points through target.PtPerM, on the wall's own stroke tokens (--ts-cmp-show-frame-wall-*): the faint gold glow, the dark under-line, the gold corners, the entry's fly-in and one white run,
// then the corners breathe, never below --ts-cmp-show-frame-wall-breath-low; Reduced holds them still. Asked of Helpers.Show(Highlight) with World; the client gives the region's four Corners and seats it on the wall's Surface.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public sealed class WallHighlightView : HelperBody
    {
        private readonly Vector2[] _pt = new Vector2[4];
        private readonly Vector2[] _drawn = new Vector2[4];
        private Vector3 _origin, _u, _v, _n;
        private float _ptPerM = 1f;

        public WallHighlightView(HelperTarget t) : base(string.IsNullOrEmpty(t.Name) ? "wall highlight" : t.Name, t, false) { }

        public ShowFrameRule.Phase Phase { get; private set; } = ShowFrameRule.Phase.Still;
        public float CornerPt { get; private set; }
        public Vector2 SizePt { get; private set; }
        public int Lines { get; private set; }

        public override void Move(HelperTarget t, double age)
        {
            var c = t.Corners;
            if (c == null || c.Count != 4 || t.PtPerM <= 0f) { Hide(); return; }
            _ptPerM = t.PtPerM;
            _origin = c[0];
            _u = (c[1] - c[0]).normalized;
            _v = (c[3] - c[0]).normalized;
            _n = t.Out.sqrMagnitude > 1e-8f ? t.Out.normalized : Vector3.Cross(_u, _v).normalized;
            for (int i = 0; i < 4; i++) _pt[i] = Pt(c[i]);
            float w = Vector2.Distance(_pt[0], _pt[1]), h = Vector2.Distance(_pt[0], _pt[3]);
            SizePt = new Vector2(w, h);
            CornerPt = ShowFrameRule.CornerLength(w, h);
            Phase = ShowFrameRule.At(age, Pace == HelperPace.Still);
            var centre = (_pt[0] + _pt[2]) / 2f;
            for (int i = 0; i < 4; i++) _drawn[i] = centre + (_pt[i] - centre) * Phase.Scale;

            var gold = Colour(TsShowFrame.GoldToken, default);
            var under = Colour(TsShowFrame.UnderToken, default);
            var shine = Colour(TsShowFrame.RunToken, default);
            float a = Phase.Alpha * ShowFrameRule.WallBreath(Phase.Breath);
            Shapes.Begin();
            Shapes.Group(gold);
            Lines = 0;
            for (int i = 0; i < 4; i++) Line(_drawn[i], _drawn[(i + 1) % 4], ShowFrameRule.WallGlowWidth, Faded(gold, ShowFrameRule.Glow * Phase.Alpha));
            Corners(ShowFrameRule.WallStroke + 2f * ShowFrameRule.WallUnder, Faded(under, a));
            Corners(ShowFrameRule.WallStroke, Faded(gold, a));
            if (Phase.Running) Run(Faded(shine, ShowFrameRule.RunAlpha(Phase.Run)));
            Shapes.Apply();
            Place(Vector3.zero, Quaternion.identity);
            Show(true);
        }

        private void Corners(float width, Color colour)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 at = _drawn[i], prev = _drawn[(i + 3) % 4], next = _drawn[(i + 1) % 4];
                Line(at + Toward(at, prev), at, width, colour);
                Line(at, at + Toward(at, next), width, colour);
            }
        }

        private void Run(Color colour)
        {
            float perimeter = ShowFrameRule.Perimeter(_drawn);
            var span = ShowFrameRule.RunSpan(perimeter, Phase.Run);
            if (span.y - span.x < 0.5f) return;
            var from = ShowFrameRule.Along(_drawn, span.x);
            float s = 0f;
            for (int i = 0; i < 4; i++)
            {
                s += Vector2.Distance(_drawn[i], _drawn[(i + 1) % 4]);
                if (s <= span.x || s >= span.y) continue;
                Line(from, _drawn[(i + 1) % 4], ShowFrameRule.WallStroke, colour);
                from = _drawn[(i + 1) % 4];
            }
            Line(from, ShowFrameRule.Along(_drawn, span.y), ShowFrameRule.WallStroke, colour);
        }

        private Vector2 Toward(Vector2 a, Vector2 b)
        {
            var d = b - a;
            float m = d.magnitude;
            return m < 1e-3f ? Vector2.zero : d / m * Mathf.Min(CornerPt, m * 0.5f);
        }

        private void Line(Vector2 a, Vector2 b, float widthPt, Color colour)
        {
            if (colour.a <= 0f) return;
            Shapes.Line(World(a), World(b), _n, widthPt / _ptPerM, colour);
            Lines++;
        }

        private Vector2 Pt(Vector3 p) => new Vector2(Vector3.Dot(p - _origin, _u), Vector3.Dot(p - _origin, _v)) * _ptPerM;

        private Vector3 World(Vector2 pt) => _origin + (_u * pt.x + _v * pt.y) / _ptPerM;

        private static Color Faded(Color c, float alpha)
        {
            c.a *= alpha;
            return c;
        }

        public IReadOnlyList<Vector2> DrawnPt => _drawn;
    }
}
