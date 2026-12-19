// The App tab's «Demo hand» (1.2.7, DC-218): one layer over the whole screen that paints the guide's hand (the guidance finger, 30 x 39,
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsDemoHand : VisualElement
    {
        public const string LayerClass = "ts-demo-hand", VeilClass = "ts-demo-hand__veil", LabelClass = "ts-demo-hand__label";
        public const string LayerName = "ts-demo-hand";

        private static readonly System.Collections.Generic.List<IconOp> Finger = IconPathRule.Parse(UiIcons.Of("hand"));
        private const float FingerScale = DemoHandRule.Width / (40f * 0.44f);
        private static readonly Vector2 FingerTip = new(9.36f, 2.32f);

        public bool HandShown { get; private set; }
        public Vector2 Tip { get; private set; }
        public float Turn { get; private set; }
        public float HandScale { get; private set; } = 1f;
        public float HandOpacity { get; private set; }
        public bool RippleShown => _rippleAt >= 0f;
        public bool PillShown { get; private set; }
        public TsBadge Label { get; }
        public TsText PathLabel => Label.Text;
        public TsVeil Veil { get; }

        private Vector2 _trailFrom, _trailTo;
        private float _trailOpacity;
        private Vector2 _ripple;
        private float _rippleAt = -1f, _rippleU;
        private Rect _pillIn;
        private bool _pillDown;
        private float _pillT;
        private Color _hand, _edge, _line, _shadow;
        private float _veilShare = DemoHandRule.VeilShare, _trailShare = DemoHandRule.TrailShare, _rippleEdge = DemoHandRule.RippleEdgeShare, _edgeShare = DemoHandRule.EdgeShare;

        public TsDemoHand()
        {
            name = LayerName;
            AddToClassList(LayerClass);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = 0; style.top = 0; style.right = 0; style.bottom = 0;
            Veil = new TsVeil { pickingMode = PickingMode.Ignore };
            Veil.AddToClassList(VeilClass);
            Add(Veil);
            Label = new TsBadge("", "caption") { name = "label" };
            Label.AddToClassList(LabelClass);
            Label.Text.Align = "center";
            Add(Label);
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(_ => ReadColours());
        }

        public static TsDemoHand On(VisualElement anyOnScreen)
        {
            var root = anyOnScreen?.panel?.visualTree;
            if (root == null) return null;
            var hand = root.Q<TsDemoHand>(LayerName);
            if (hand == null)
            {
                hand = new TsDemoHand();
                root.Add(hand);
                ThemeController.Apply(hand);
            }
            hand.BringToFront();
            return hand;
        }

        public static bool Press(VisualElement target)
        {
            if (target?.panel == null) return false;
            var at = TapPoint(target);
            if (float.IsNaN(at.x) || target.worldBound.width <= 0f) return false;
            using (var down = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, mousePosition = at, button = 0, clickCount = 1 }))
                target.SendEvent(down);
            using (var up = PointerUpEvent.GetPooled(new Event { type = EventType.MouseUp, mousePosition = at, button = 0, clickCount = 1 }))
                target.SendEvent(up);
            return true;
        }

        public static Vector2 TapPoint(VisualElement target)
        {
            var r = target.worldBound;
            for (var a = target.parent; a != null; a = a.parent)
                if (a.ClassListContains(ScrollView.viewportUssClassName) || a.parent == null) r = Clip(r, a.worldBound);
            return r.width > 1f && r.height > 1f ? r.center : target.worldBound.center;
        }

        private static Rect Clip(Rect a, Rect b) =>
            Rect.MinMaxRect(Mathf.Max(a.xMin, b.xMin), Mathf.Max(a.yMin, b.yMin), Mathf.Min(a.xMax, b.xMax), Mathf.Min(a.yMax, b.yMax));

        public Vector2 Here(Vector2 panelPoint) => this.WorldToLocal(panelPoint);

        public void PutHand(Vector2 tip, float turn, float scale, float opacity)
        {
            HandShown = opacity > 0f;
            Tip = tip; Turn = turn; HandScale = scale; HandOpacity = opacity;
            MarkDirtyRepaint();
        }

        public void HideHand()
        {
            HandShown = false;
            HandOpacity = 0f;
            _trailOpacity = 0f;
            MarkDirtyRepaint();
        }

        public void Trail(Vector2 from, Vector2 to)
        {
            _trailFrom = from; _trailTo = to;
            _trailOpacity = Mathf.Clamp01(Vector2.Distance(from, to) / 30f);
            MarkDirtyRepaint();
        }

        public void Ripple(Vector2 at, float now)
        {
            _ripple = at;
            _rippleAt = now;
            _rippleU = 0f;
            MarkDirtyRepaint();
        }

        public void ShowPill(Rect area, bool down)
        {
            PillShown = true;
            _pillIn = area;
            _pillDown = down;
            MarkDirtyRepaint();
        }

        public void HidePill()
        {
            PillShown = false;
            MarkDirtyRepaint();
        }

        public Rect PillBox
        {
            get
            {
                float bob = DemoHandRule.PillOffset(_pillT) * (_pillDown ? 1f : -1f);
                float y = _pillIn.yMin + _pillIn.height * (_pillDown ? DemoHandRule.PillLow : DemoHandRule.PillHigh) - DemoHandRule.PillHeight / 2f;
                return new Rect(_pillIn.center.x - DemoHandRule.PillWidth / 2f, y + bob, DemoHandRule.PillWidth, DemoHandRule.PillHeight);
            }
        }

        public void Fade(string label, float opacity, bool veil = true)
        {
            PathLabel.text = label ?? "";
            Label.style.opacity = opacity;
            Veil.style.opacity = opacity * _veilShare;
            Veil.style.display = opacity > 0f && veil ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Off()
        {
            HideHand();
            HidePill();
            _rippleAt = -1f;
            Fade("", 0f);
        }

        public void Tick(float now)
        {
            if (_rippleAt >= 0f)
            {
                _rippleU = (now - _rippleAt) / DemoHandRule.RippleS;
                if (_rippleU >= 1f) _rippleAt = -1f;
            }
            if (PillShown) _pillT = now;
            if (_rippleAt >= 0f || PillShown) MarkDirtyRepaint();
        }

        private void ReadColours()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            if (theme.TryColour("--ts-on-scrim", out var hand)) _hand = hand;
            if (theme.TryColour("--ts-chrome-glass-hero", out var edge)) _edge = edge;
            if (theme.TryColour("--ts-chrome-line-hero", out var line)) _line = line;
            if (theme.TryColour("--ts-glass-shadow", out var shadow)) _shadow = shadow;
            _veilShare = theme.TryNumber(DemoHandRule.VeilToken, out float v) ? v : DemoHandRule.VeilShare;
            _trailShare = theme.TryNumber(DemoHandRule.TrailToken, out float t) ? t : DemoHandRule.TrailShare;
            _rippleEdge = theme.TryNumber(DemoHandRule.RippleEdgeToken, out float r) ? r : DemoHandRule.RippleEdgeShare;
            _edgeShare = theme.TryNumber(DemoHandRule.EdgeToken, out float e) ? e : DemoHandRule.EdgeShare;
            MarkDirtyRepaint();
        }

        private static Color A(Color c, float a) => new(c.r, c.g, c.b, c.a * a);

        private void Paint(MeshGenerationContext mgc)
        {
            var p = mgc.painter2D;
            if (_trailOpacity > 0f && HandShown)
            {
                p.lineCap = LineCap.Round;
                p.lineWidth = KitTheme.Number("--ts-demo-hand-trail-width");
                p.strokeColor = A(_line, _trailOpacity * _trailShare);
                p.BeginPath();
                p.MoveTo(_trailFrom);
                p.LineTo(_trailTo);
                p.Stroke();
            }
            if (_rippleAt >= 0f)
            {
                float r = DemoHandRule.RippleSize / 2f * DemoHandRule.RippleScale(_rippleU), o = DemoHandRule.RippleOpacity(_rippleU);
                p.fillColor = A(_line, o);
                p.BeginPath();
                p.Arc(_ripple, r, 0f, 360f);
                p.Fill();
                p.lineWidth = KitTheme.Number("--ts-demo-hand-ripple-line");
                p.strokeColor = A(_edge, o * _rippleEdge);
                p.BeginPath();
                p.Arc(_ripple, r, 0f, 360f);
                p.Stroke();
            }
            if (PillShown)
            {
                var box = PillBox;
                float rr = box.height / 2f;
                p.fillColor = A(_edge, 0.35f);
                p.BeginPath();
                p.MoveTo(new Vector2(box.xMin + rr, box.yMin));
                p.ArcTo(new Vector2(box.xMax, box.yMin), new Vector2(box.xMax, box.yMax), rr);
                p.ArcTo(new Vector2(box.xMax, box.yMax), new Vector2(box.xMin, box.yMax), rr);
                p.ArcTo(new Vector2(box.xMin, box.yMax), new Vector2(box.xMin, box.yMin), rr);
                p.ArcTo(new Vector2(box.xMin, box.yMin), new Vector2(box.xMax, box.yMin), rr);
                p.ClosePath();
                p.Fill();
                float dy = _pillDown ? 3f : -3f;
                p.lineWidth = KitTheme.Number("--ts-demo-hand-pill-line");
                p.lineCap = LineCap.Round;
                p.lineJoin = LineJoin.Round;
                p.strokeColor = A(_hand, 0.9f);
                p.BeginPath();
                p.MoveTo(new Vector2(box.center.x - 6f, box.center.y - dy));
                p.LineTo(new Vector2(box.center.x, box.center.y + dy));
                p.LineTo(new Vector2(box.center.x + 6f, box.center.y - dy));
                p.Stroke();
            }
            if (HandShown)
            {
                DrawFinger(p, Tip + new Vector2(0f, 3f), A(_shadow, HandOpacity / DemoHandRule.MaxOpacity), null, 0f);
                DrawFinger(p, Tip, A(_hand, HandOpacity), A(_edge, Mathf.Min(1f, HandOpacity * _edgeShare)), 1.8f);
            }
        }

        private void DrawFinger(Painter2D p, Vector2 tip, Color fill, Color? stroke, float width)
        {
            float a = Turn * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), k = FingerScale * HandScale;
            Vector2 At(Vector2 v)
            {
                var d = (v - FingerTip) * k;
                return tip + new Vector2(d.x * c - d.y * s, d.x * s + d.y * c);
            }
            p.BeginPath();
            foreach (var op in Finger)
            {
                if (op.Op == IconOp.Kind.Move) p.MoveTo(At(new Vector2(op.X, op.Y)));
                else if (op.Op == IconOp.Kind.Line) p.LineTo(At(new Vector2(op.X, op.Y)));
                else if (op.Op == IconOp.Kind.Cubic) p.BezierCurveTo(At(new Vector2(op.X1, op.Y1)), At(new Vector2(op.X2, op.Y2)), At(new Vector2(op.X, op.Y)));
            }
            p.ClosePath();
            p.fillColor = fill;
            p.Fill();
            if (stroke.HasValue)
            {
                p.lineWidth = width;
                p.lineJoin = LineJoin.Round;
                p.strokeColor = stroke.Value;
                p.Stroke();
            }
        }
    }
}
