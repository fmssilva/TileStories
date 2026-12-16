using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's «Demo hand» (1.2.4, DC-218): one layer over the whole screen that paints the guide's hand (the guidance finger, 30 x 39,
    // white with a dark edge and a soft shadow, at most 72 %), its short trail, the grey ring a press leaves, the scroll's pill (a soft
    // grey pill with a chevron that bobs the way the page moves) and, over a veil, the label of a path's skipped middle. It never takes a
    // tap (pickingMode Ignore). Numbers and geometry: DemoHandRule; who moves it: GuideShowDirector. Colours: --ts-on-scrim (the hand),
    // --ts-chrome-glass-hero (its edge, the ring's line, the veil), --ts-chrome-line-hero (the trail, the ring's fill, the pill),
    // --ts-glass-shadow (the shadow); looks: Show/Show.uss.
    public sealed class TsDemoHand : VisualElement
    {
        public const string LayerClass = "ts-demo-hand", VeilClass = "ts-demo-hand__veil", LabelClass = "ts-demo-hand__label";
        public const string LayerName = "ts-demo-hand";

        // The finger (the Lab's GD_FINGER, viewBox 40 x 52, its tip at 14, 4): a closed path of lines and cubic curves, scaled by 0.75
        private static readonly Vector2[] Finger =
        {
            // M, then per segment: (C: c1, c2, end) or (L: end, end, end)
            new(14f, 4f),
            new(16.8f, 4f), new(18.6f, 6f), new(18.6f, 8.8f),
            new(18.6f, 23.4f), new(18.6f, 23.4f), new(18.6f, 23.4f),
            new(20.2f, 23.2f), new(20.2f, 23.2f), new(20.2f, 23.2f),
            new(21.6f, 21f), new(25f, 21.2f), new(26f, 23.8f),
            new(27.6f, 22.2f), new(30.8f, 22.9f), new(31.4f, 25.4f),
            new(33.2f, 24.4f), new(36f, 25.6f), new(36f, 28.4f),
            new(36f, 38f), new(36f, 38f), new(36f, 38f),
            new(36f, 45.6f), new(30.2f, 50.6f), new(23f, 50.6f),
            new(17.6f, 50.6f), new(14.4f, 48f), new(11.6f, 43.4f),
            new(5f, 33.6f), new(5f, 33.6f), new(5f, 33.6f),
            new(3.6f, 31.2f), new(5.6f, 28.6f), new(8.2f, 29.4f),
            new(10.2f, 31f), new(10.2f, 31f), new(10.2f, 31f),
            new(10.2f, 8.8f), new(10.2f, 8.8f), new(10.2f, 8.8f),
            new(10.2f, 6f), new(11.6f, 4f), new(14f, 4f),
        };
        private const float FingerScale = DemoHandRule.Width / 40f;
        private static readonly Vector2 FingerTip = new(14f, 4f);

        // What is painted now (panel points)
        public bool HandShown { get; private set; }
        public Vector2 Tip { get; private set; }
        public float Turn { get; private set; }
        public float HandScale { get; private set; } = 1f;
        public float HandOpacity { get; private set; }
        public bool RippleShown => _rippleAt >= 0f;
        public bool PillShown { get; private set; }
        // The path's line on the kit's caption plate (TsBadge caption, U-CL K5); PathLabel = its words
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
        // - the look's tokens (ReadColours: once the layer is styled)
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

        // The layer over the screen `anyOnScreen` sits on: on top of the panel's root (over the card, its bar and the guide's Mini),
        // marked with the app's look so its tokens resolve; one layer per screen, made the first time and brought to the front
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

        // The visitor's tap on `target`, as a finger fires it: a pointer down and up on its centre, so its own handler (a Button, a
        // Clickable) runs exactly as for the visitor -- never a shortcut past the app's own motion. False: not on a screen now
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

        // Where a finger taps `target`: the centre of the part of it the screen shows (a picture half out of its carousel, a block under
        // the stack's edge: clipped by every scroll view it sits in and by the screen)
        public static Vector2 TapPoint(VisualElement target)
        {
            var r = target.worldBound;
            for (var a = target.parent; a != null; a = a.parent)
                if (a.ClassListContains(ScrollView.viewportUssClassName) || a.parent == null) r = Clip(r, a.worldBound);
            return r.width > 1f && r.height > 1f ? r.center : target.worldBound.center;
        }

        private static Rect Clip(Rect a, Rect b) =>
            Rect.MinMaxRect(Mathf.Max(a.xMin, b.xMin), Mathf.Max(a.yMin, b.yMin), Mathf.Min(a.xMax, b.xMax), Mathf.Min(a.yMax, b.yMax));

        // A point of the panel in this layer's space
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

        // The trail behind the hand: from where it was TrailS ago to where it is (opacity by its length)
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

        // The pill near the foot (`down`) or the top of `area` (the view that scrolls), bobbing the way it moves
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

        // The pill's box now (layer space)
        public Rect PillBox
        {
            get
            {
                float bob = DemoHandRule.PillOffset(_pillT) * (_pillDown ? 1f : -1f);
                // - clear of the card's foot (its bar, the guide's Mini) and its head
                float y = _pillIn.yMin + _pillIn.height * (_pillDown ? DemoHandRule.PillLow : DemoHandRule.PillHigh) - DemoHandRule.PillHeight / 2f;
                return new Rect(_pillIn.center.x - DemoHandRule.PillWidth / 2f, y + bob, DemoHandRule.PillWidth, DemoHandRule.PillHeight);
            }
        }

        // The veil and the path's label over it (opacity 0-1; the veil at most 0.5); `veil` false: the label alone (a gesture taught,
        // «Drag me home»: the screen stays clear)
        public void Fade(string label, float opacity, bool veil = true)
        {
            PathLabel.text = label ?? "";
            Label.style.opacity = opacity;
            Veil.style.opacity = opacity * _veilShare;
            Veil.style.display = opacity > 0f && veil ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // Everything off
        public void Off()
        {
            HideHand();
            HidePill();
            _rippleAt = -1f;
            Fade("", 0f);
        }

        // The ring's and the pill's time (s, unscaled)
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
                p.lineWidth = 6f;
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
                p.lineWidth = 2f;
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
                p.lineWidth = 2.2f;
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
            p.MoveTo(At(Finger[0]));
            for (int i = 1; i + 2 < Finger.Length; i += 3)
                p.BezierCurveTo(At(Finger[i]), At(Finger[i + 1]), At(Finger[i + 2]));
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
