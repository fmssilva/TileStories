using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's «Show frame» (1.2.4; DC-173, DC-174, DC-196, DC-210): four L camera corners round what is shown, 3 pt in the CTA gold
    // (--ts-wall-mark) over a 1 pt dark line on each side (--ts-frame-under: reads on light and dark pictures), round caps; each corner
    // 28 % of the shorter side (12-26 pt), 44 pt on a point (ShowFrameRule). It fills its parent (the picture's frame, a model, a wall
    // target) and draws on a rect (SetRect, the parent's own space) or a quad (SetQuad, a target seen in perspective, U-DC11). The soft ✕
    // (a 32 pt dark-glass disc, --ts-frame-close, in a 44 pt target at the parent's top right) shows when the client says (ShowClose:
    // ShowFrameRule.CloseAfterS into a zoom); a tap raises Closed. It never takes a tap but its ✕. Clients hand a target, and may say its
    // Tint (MD-671: the point's colour when the visitor taps; gold when the Guide shows) and its Look: «scan» (AT-50, AR-20: the camera's
    // finding frame, light corners on the scrim, --ts-on-scrim, rounded, no dark line; its client sets how faint).
    [UxmlElement]
    public partial class TsShowFrame : VisualElement
    {
        public const string Block = "ts-show-frame", CloseName = "ts-show-frame-close";
        public const string GoldToken = "--ts-wall-mark", UnderToken = "--ts-frame-under", ScanToken = "--ts-on-scrim", ScanRoundToken = "--ts-radius-m";
        public const string ShowLook = "show", ScanLook = "scan";

        private readonly Button _close = new() { name = CloseName };
        private Rect _rect;
        private Vector2[] _quad;
        private bool _has;
        // - the look's (Colours, once styled)
        private Color _gold, _under, _scan;
        private Color? _tint;
        private string _look = ShowLook;
        private float _round;

        public TsShowFrame()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            _close.RemoveFromClassList(Button.ussClassName);
            _close.AddToClassList(Block + "__close");
            var disc = new VisualElement { pickingMode = PickingMode.Ignore };
            disc.AddToClassList(Block + "__close-disc");
            // - DC-174/196: the disc is ShowFrameRule.CloseDrawn (32 pt) in every density (a space token shrinks with Compact)
            disc.style.width = disc.style.height = ShowFrameRule.CloseDrawn;
            disc.style.borderTopLeftRadius = disc.style.borderTopRightRadius = disc.style.borderBottomLeftRadius = disc.style.borderBottomRightRadius = ShowFrameRule.CloseDrawn * 0.5f;
            CloseDisc = disc;
            disc.Add(new TsIcon("close"));
            _close.Add(disc);
            _close.clicked += () => Closed?.Invoke();
            _close.style.display = DisplayStyle.None;
            Add(_close);
            RegisterCallback<CustomStyleResolvedEvent>(_ => Colours());
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Colours; ThemeController.ModeChanged += Colours; Colours(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Colours);
        }

        // The ✕ tapped
        public event Action Closed;

        public Button CloseButton => _close;
        public VisualElement CloseDisc { get; }
        public bool CloseShown => _close.style.display == DisplayStyle.Flex;
        // The rect drawn (the parent's space; a quad's bounds); null: nothing
        public Rect? Target => _has ? _rect : (Rect?)null;
        // The corner's length now and the colours drawn (read by the tests); Ink: the tint, else the look's
        public float Corner => _has ? ShowFrameRule.CornerLength(_rect.width, _rect.height) : 0f;
        public Color Gold => _gold;
        public Color Under => _under;
        public Color Ink => _look == ScanLook ? _scan : _tint ?? _gold;
        public bool HasUnder => _look != ScanLook;

        public Color? Tint { get => _tint; set { _tint = value; MarkDirtyRepaint(); } }

        [UxmlAttribute]
        public string Look
        {
            get => _look;
            set { _look = value == ScanLook ? ScanLook : ShowLook; EnableInClassList(Block + "--scan", _look == ScanLook); MarkDirtyRepaint(); }
        }

        // Corners on `rect` (the parent's own space)
        public void SetRect(Rect rect)
        {
            _quad = null;
            _rect = rect;
            _has = true;
            MarkDirtyRepaint();
        }

        // Corners on a quad (top-left, top-right, bottom-right, bottom-left; the parent's space): a target seen in perspective
        public void SetQuad(Vector2[] quad)
        {
            if (quad == null || quad.Length != 4) { Clear(); return; }
            _quad = quad;
            float xMin = Mathf.Min(Mathf.Min(quad[0].x, quad[1].x), Mathf.Min(quad[2].x, quad[3].x));
            float xMax = Mathf.Max(Mathf.Max(quad[0].x, quad[1].x), Mathf.Max(quad[2].x, quad[3].x));
            float yMin = Mathf.Min(Mathf.Min(quad[0].y, quad[1].y), Mathf.Min(quad[2].y, quad[3].y));
            float yMax = Mathf.Max(Mathf.Max(quad[0].y, quad[1].y), Mathf.Max(quad[2].y, quad[3].y));
            _rect = Rect.MinMaxRect(xMin, yMin, xMax, yMax);
            _has = true;
            MarkDirtyRepaint();
        }

        public void ShowClose(bool shown) => _close.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;

        // Nothing drawn, no ✕
        public void Clear()
        {
            _has = false;
            _quad = null;
            ShowClose(false);
            MarkDirtyRepaint();
        }

        private void Colours()
        {
            if (ThemeController.TryResolverFor(this, out var theme))
            {
                if (theme.TryColour(GoldToken, out var gold)) _gold = gold;
                if (theme.TryColour(UnderToken, out var under)) _under = under;
                if (theme.TryColour(ScanToken, out var scan)) _scan = scan;
                if (theme.TryPixels(ScanRoundToken, out var round)) _round = round;
            }
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext mgc)
        {
            if (!_has) return;
            var p = _quad ?? new[] { new Vector2(_rect.xMin, _rect.yMin), new Vector2(_rect.xMax, _rect.yMin), new Vector2(_rect.xMax, _rect.yMax), new Vector2(_rect.xMin, _rect.yMax) };
            float len = ShowFrameRule.CornerLength(_rect.width, _rect.height);
            var painter = mgc.painter2D;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;
            // - the dark line first (1 pt each side of the gold), then the gold over it; the scan's corners round, with no dark line
            float round = HasUnder ? 0f : Mathf.Min(_round, len);
            if (HasUnder) Corners(painter, p, len, ShowFrameRule.Stroke + 2f * ShowFrameRule.Under, _under, 0f);
            Corners(painter, p, len, ShowFrameRule.Stroke, Ink, round);
        }

        private static void Corners(Painter2D painter, Vector2[] p, float len, float width, Color colour, float round)
        {
            painter.lineWidth = width;
            painter.strokeColor = colour;
            for (int i = 0; i < 4; i++)
            {
                Vector2 at = p[i], prev = p[(i + 3) % 4], next = p[(i + 1) % 4];
                painter.BeginPath();
                painter.MoveTo(at + Toward(at, prev, len));
                if (round > 0f) painter.ArcTo(at, at + Toward(at, next, len), round);
                else painter.LineTo(at);
                painter.LineTo(at + Toward(at, next, len));
                painter.Stroke();
            }
        }

        // `len` along the side from `a` toward `b` (at most half the side)
        private static Vector2 Toward(Vector2 a, Vector2 b, float len)
        {
            var d = b - a;
            float m = d.magnitude;
            return m < 1e-3f ? Vector2.zero : d / m * Mathf.Min(len, m * 0.5f);
        }
    }
}
