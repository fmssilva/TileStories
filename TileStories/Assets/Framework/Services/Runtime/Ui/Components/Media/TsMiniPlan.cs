// A mini-plan: a 360's compass tile or a wall seen from above.
// Compass (MD-14, 472): ring, north tick, the given cone, the viewer's dot. Wall (U-WC2-8e): the search bar's plate, inside its rounded clip the wall bar across the top (Fit: the wall's width,
// the visitor's depth; a visitor off the tile sits at its edge with an arrow), its places under it a dot apart (Dots), the beacon (Helpers.Show) on the lit one with gold dashes, the cone to the wall, a 1 m bar. Lines from --ts-media-plan-*.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace TileStories.Services
{
    public enum MiniPlanForm { Compass, Wall }

    public sealed class MiniPlanWall
    {
        public List<(Vector2 A, Vector2 B)> Segments = new();
        public List<Vector2> Places = new();
        public int Lit = -1;
        public Vector2 Viewer;
        public float Bearing;
        public float HalfFov;
        public string Metre = "";
    }

    public sealed class TsMiniPlan : VisualElement
    {
        public const string Block = "ts-mini-plan", WallClass = Block + "--wall";
        public static readonly string[] Forms = { "Compass", "Wall" };
        private const int StepsPerQuarter = 8;
        public const string LineToken = "--ts-media-plan-line", ConeToken = "--ts-media-plan-cone", DotToken = "--ts-media-plan-dot", WayToken = "--ts-wall-mark";
        public const string RingToken = "--ts-media-plan-ring", DotSizeToken = "--ts-media-plan-dot-size", ConeAlphaToken = "--ts-media-plan-cone-alpha", WallSizeToken = "--ts-cmp-mini-plan-wall-size";

        public (float From, float To) Cone { get; private set; }
        public MiniPlanForm Form { get; private set; }
        public MiniPlanWall Plan { get; private set; }
        public static float WallSize => KitTheme.Number(WallSizeToken);

        private Color _line = Color.clear, _cone = Color.clear, _dot = Color.clear, _way;
        private float _ring = 1f, _dotSize = 4f, _coneAlpha = 1f;
        private VisualElement _ink, _clip;
        private TsPanel _tile;
        private TsText _metre;

        public TsMiniPlan() : this(MiniPlanForm.Compass) { }

        public TsMiniPlan(MiniPlanForm form)
        {
            name = "mini-plan";
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Form = form;
            if (form == MiniPlanForm.Wall) BuildWall();
            else generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(_ => Restyled());
            RegisterCallback<GeometryChangedEvent>(_ => PlaceBeacon());
        }

        private void BuildWall()
        {
            AddToClassList(WallClass);
            style.width = style.height = WallSize;
            var tile = _tile = new TsPanel("glass") { name = "mini-plan-tile", pickingMode = PickingMode.Ignore, Pick = ComponentPicks.Search };
            tile.style.position = Position.Absolute;
            tile.StretchToParentSize();
            Add(tile);
            var clip = new VisualElement { name = "mini-plan-clip", pickingMode = PickingMode.Ignore };
            clip.style.position = Position.Absolute;
            clip.StretchToParentSize();
            clip.style.overflow = Overflow.Hidden;
            Add(_clip = clip);
            _ink = new VisualElement { name = "mini-plan-ink", pickingMode = PickingMode.Ignore };
            _ink.style.position = Position.Absolute;
            _ink.StretchToParentSize();
            _ink.generateVisualContent += DrawWall;
            clip.Add(_ink);
            _metre = new TsText("", "caption") { name = "mini-plan-metre", pickingMode = PickingMode.Ignore };
            _metre.style.position = Position.Absolute;
            Add(_metre);
        }

        public void Show((float From, float To) cone)
        {
            Cone = cone;
            MarkDirtyRepaint();
        }

        public void Show(MiniPlanWall plan)
        {
            Plan = plan;
            if (_metre != null) _metre.text = plan?.Metre ?? "";
            if (plan != null && plan.Lit >= 0 && plan.Lit < plan.Places.Count) _beacon ??= Helpers.Show(HelperKind.Beacon, HelperTarget.On(this, "mini-plan-beacon"), this);
            PlaceBeacon();
            _ink?.MarkDirtyRepaint();
        }

        private HelperHandle _beacon;

        public HelperBeacon BeaconView => _beacon?.Part<HelperBeacon>();
        public Vector2? BeaconAt { get; private set; }

        public void Beacon(Vector2? at)
        {
            BeaconAt = at;
            _beacon ??= Helpers.Show(HelperKind.Beacon, HelperTarget.On(this, "mini-plan-beacon"), this);
            PlaceBeacon();
        }

        public Rect InkBox
        {
            get
            {
                var r = contentRect;
                float pad = _dotSize * 2f;
                return Rect.MinMaxRect(r.xMin + pad, r.yMin + pad, r.xMax - pad, r.yMax - pad * 2f);
            }
        }

        private void PlaceBeacon()
        {
            if (_clip != null && _tile != null)
            {
                var t = _tile.resolvedStyle;
                _clip.style.borderTopLeftRadius = t.borderTopLeftRadius;
                _clip.style.borderTopRightRadius = t.borderTopRightRadius;
                _clip.style.borderBottomLeftRadius = t.borderBottomLeftRadius;
                _clip.style.borderBottomRightRadius = t.borderBottomRightRadius;
            }
            var rect = contentRect;
            bool laid = rect.width > 0f && rect.height > 0f;
            if (Form == MiniPlanForm.Wall)
            {
                if (_metre != null && laid)
                {
                    var fit = Fit(Plan, InkBox);
                    _metre.style.left = InkBox.xMin + fit.Scale + _dotSize;
                    _metre.style.top = InkBox.yMax;
                }
                BeaconView?.At(laid && Plan != null && Plan.Lit >= 0 && Plan.Lit < Plan.Places.Count ? Fit(Plan, InkBox).To(Plan.Places[Plan.Lit]) + Below : null);
                return;
            }
            BeaconView?.At(BeaconAt.HasValue && laid ? rect.position + Vector2.Scale(BeaconAt.Value, rect.size) : null);
        }

        public readonly struct PlanFit
        {
            public readonly Vector2 Origin;
            public readonly float Scale;
            public PlanFit(Vector2 origin, float scale) { Origin = origin; Scale = scale; }
            public Vector2 To(Vector2 metres) => Origin + metres * Scale;
        }

        public static PlanFit Fit(MiniPlanWall plan, Rect box)
        {
            if (plan == null || !(box.width > 0f) || !(box.height > 0f)) return new PlanFit(box.center, 1f);
            Vector2 lo = Vector2.positiveInfinity, hi = Vector2.negativeInfinity;
            void Grow(Vector2 p) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
            foreach (var (a, b) in plan.Segments) { Grow(a); Grow(b); }
            if (plan.Segments.Count == 0) foreach (var p in plan.Places) Grow(p);
            if (float.IsInfinity(lo.x)) lo = hi = plan.Viewer;
            float deep = Mathf.Max(hi.y, plan.Viewer.y), shallow = Mathf.Min(lo.y, plan.Viewer.y);
            var span = new Vector2(Mathf.Max(hi.x - lo.x, 1f), Mathf.Max(deep - shallow, 1f));
            float scale = Mathf.Min(box.width / span.x, box.height / span.y);
            float top = box.yMin + Mathf.Max(0f, (box.height - span.y * scale) * (plan.Segments.Count > 0 ? 0f : 0.5f));
            return new PlanFit(new Vector2(box.center.x - (lo.x + hi.x) * 0.5f * scale, top - shallow * scale), scale);
        }

        public static (Vector2 At, bool Off) ViewerAt(PlanFit fit, Vector2 viewer, Rect box, float margin)
        {
            var raw = fit.To(viewer);
            var at = new Vector2(Mathf.Clamp(raw.x, box.xMin + margin, box.xMax - margin), Mathf.Clamp(raw.y, box.yMin + margin, box.yMax - margin));
            return (at, !box.Contains(raw));
        }

        public static List<Vector2> Dots(MiniPlanWall plan, PlanFit fit, Vector2 below, float gap)
        {
            var taken = new List<Vector2>();
            if (plan.Lit >= 0 && plan.Lit < plan.Places.Count) taken.Add(fit.To(plan.Places[plan.Lit]) + below);
            var o = new List<Vector2>();
            for (int i = 0; i < plan.Places.Count; i++)
            {
                if (i == plan.Lit) continue;
                var at = fit.To(plan.Places[i]) + below;
                if (taken.Exists(t => Vector2.Distance(t, at) < gap)) continue;
                taken.Add(at);
                o.Add(at);
            }
            return o;
        }

        public static float Reach(MiniPlanWall plan) => Nearest(plan) is Vector2 wall ? Vector2.Distance(plan.Viewer, wall) : 0f;

        public static Vector2? Nearest(MiniPlanWall plan)
        {
            Vector2? best = null;
            float d = float.MaxValue;
            foreach (var (a, b) in plan.Segments)
            {
                var ab = b - a;
                float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(plan.Viewer - a, ab) / ab.sqrMagnitude) : 0f;
                var at = a + ab * t;
                float here = Vector2.Distance(plan.Viewer, at);
                if (here < d) { d = here; best = at; }
            }
            return best;
        }

        public static List<Vector2> ConePolygon(float fromDeg, float toDeg, Vector2 centre, float radius)
        {
            float span = Mathf.Repeat(toDeg - fromDeg, 360f);
            int steps = Mathf.Max(1, Mathf.CeilToInt(span / 90f * StepsPerQuarter));
            var points = new List<Vector2> { centre };
            for (int i = 0; i <= steps; i++) points.Add(At(centre, radius, fromDeg + span * i / steps));
            return points;
        }

        public static Vector2 At(Vector2 centre, float radius, float bearingDeg)
        {
            float b = bearingDeg * Mathf.Deg2Rad;
            return centre + new Vector2(Mathf.Sin(b), -Mathf.Cos(b)) * radius;
        }

        private void Restyled()
        {
            ReadTheme();
            MarkDirtyRepaint();
            _ink?.MarkDirtyRepaint();
            PlaceBeacon();
        }

        private void ReadTheme()
        {
            if (ThemeController.TryResolverFor(this, out var theme))
            {
                if (theme.TryColour(LineToken, out var line)) _line = line;
                if (theme.TryColour(ConeToken, out var cone)) _cone = cone;
                if (theme.TryColour(DotToken, out var dot)) _dot = dot;
                if (theme.TryColour(WayToken, out var way)) _way = way;
            }
            _ring = KitTheme.Number(RingToken);
            _dotSize = KitTheme.Number(DotSizeToken);
            _coneAlpha = KitTheme.Number(ConeAlphaToken);
        }

        private void Draw(MeshGenerationContext context)
        {
            var rect = contentRect;
            if (!(rect.width > 0f) || !(rect.height > 0f)) return;
            ReadTheme();
            var centre = rect.center;
            float radius = Mathf.Min(rect.width, rect.height) * 0.5f - _ring;
            var paint = context.painter2D;
            FillCone(paint, centre, radius, Cone.From, Cone.To);
            paint.strokeColor = _line;
            paint.lineWidth = _ring;
            paint.BeginPath();
            paint.Arc(centre, radius, 0f, 360f);
            paint.Stroke();
            paint.BeginPath();
            paint.MoveTo(At(centre, radius, 0f));
            paint.LineTo(At(centre, radius - _dotSize, 0f));
            paint.Stroke();
            Dot(paint, centre, _dotSize * 0.5f, _dot);
        }

        private void DrawWall(MeshGenerationContext context)
        {
            var box = InkBox;
            if (Plan == null || !(box.width > 0f) || !(box.height > 0f)) return;
            ReadTheme();
            var fit = Fit(Plan, box);
            var paint = context.painter2D;
            var (viewer, off) = ViewerAt(fit, Plan.Viewer, box, _dotSize);
            float reach = Plan.Segments.Count > 0 ? Reach(Plan) : Plan.Lit >= 0 && Plan.Lit < Plan.Places.Count ? Vector2.Distance(Plan.Viewer, Plan.Places[Plan.Lit]) : 1f;
            FillCone(paint, viewer, Mathf.Max(_dotSize * 2f, reach * fit.Scale), Plan.Bearing - Plan.HalfFov, Plan.Bearing + Plan.HalfFov);
            var below = Below;
            paint.strokeColor = _line;
            paint.lineWidth = Bar;
            paint.lineCap = LineCap.Round;
            foreach (var (a, b) in Plan.Segments)
            {
                paint.BeginPath();
                paint.MoveTo(fit.To(a));
                paint.LineTo(fit.To(b));
                paint.Stroke();
            }
            foreach (var at in Dots(Plan, fit, below, _dotSize)) Dot(paint, at, _dotSize * 0.3f, _line);
            if (Plan.Lit >= 0 && Plan.Lit < Plan.Places.Count) Dashes(paint, viewer, fit.To(Plan.Places[Plan.Lit]) + below);
            Dot(paint, viewer, _dotSize * 0.5f, _dot);
            if (off) Arrow(paint, viewer, (fit.To(Plan.Viewer) - viewer).normalized);
            paint.strokeColor = _line;
            paint.lineWidth = _ring;
            paint.BeginPath();
            paint.MoveTo(new Vector2(box.xMin, box.yMax + _dotSize));
            paint.LineTo(new Vector2(box.xMin + fit.Scale, box.yMax + _dotSize));
            paint.Stroke();
        }

        private float Bar => Mathf.Max(_ring * 2f, _dotSize * 0.75f);
        private Vector2 Below => Plan != null && Plan.Segments.Count > 0 ? new Vector2(0f, Bar * 0.5f + _dotSize * 0.6f) : Vector2.zero;

        private void Arrow(Painter2D paint, Vector2 at, Vector2 dir)
        {
            var side = new Vector2(-dir.y, dir.x) * (_dotSize * 0.4f);
            paint.fillColor = _dot;
            paint.BeginPath();
            paint.MoveTo(at + dir * _dotSize * 1.2f);
            paint.LineTo(at + dir * _dotSize * 0.6f + side);
            paint.LineTo(at + dir * _dotSize * 0.6f - side);
            paint.ClosePath();
            paint.Fill();
        }

        private void Dashes(Painter2D paint, Vector2 from, Vector2 to)
        {
            float length = Vector2.Distance(from, to), dash = _dotSize * 0.5f;
            if (length <= dash) return;
            var dir = (to - from) / length;
            paint.strokeColor = _way;
            paint.lineWidth = _ring;
            for (float t = 0f; t < length; t += dash * 2f)
            {
                paint.BeginPath();
                paint.MoveTo(from + dir * t);
                paint.LineTo(from + dir * Mathf.Min(length, t + dash));
                paint.Stroke();
            }
        }

        private void FillCone(Painter2D paint, Vector2 centre, float radius, float from, float to)
        {
            var polygon = ConePolygon(from, to, centre, radius);
            paint.fillColor = new Color(_cone.r, _cone.g, _cone.b, _cone.a * _coneAlpha);
            paint.BeginPath();
            paint.MoveTo(polygon[0]);
            for (int i = 1; i < polygon.Count; i++) paint.LineTo(polygon[i]);
            paint.ClosePath();
            paint.Fill();
        }

        private static void Dot(Painter2D paint, Vector2 at, float radius, Color colour)
        {
            paint.fillColor = colour;
            paint.BeginPath();
            paint.Arc(at, radius, 0f, 360f);
            paint.Fill();
        }
    }
}
