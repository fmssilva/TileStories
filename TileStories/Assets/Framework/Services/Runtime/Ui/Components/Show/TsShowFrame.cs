// The App tab's «Show frame»: camera corners round what is shown.
// 1.2.7 (DC-173, DC-174, DC-196, DC-210): four L corners, 3 pt in the CTA gold; looks show, scan, target (U-WC2-2: the dashed gold outline of a piece's spot).
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsShowFrame : VisualElement
    {
        public const string Block = "ts-show-frame", CloseName = "ts-show-frame-close";
        public const string GoldToken = "--ts-wall-mark", UnderToken = "--ts-frame-under", ScanToken = "--ts-on-scrim", ScanRoundToken = "--ts-radius-m";
        public const string ShowLook = "show", ScanLook = "scan", TargetLook = "target";
        public static readonly string[] Looks = { "show", "scan", "target" };
        public static float Dash => KitTheme.Number("--ts-line-frame-dash");
        public static float Gap => KitTheme.Number("--ts-line-frame-gap");

        private readonly TsIconButton _close = new(TsIcons.Close, "glass", "s") { name = CloseName, OverMedia = true };
        private Rect _rect;
        private Vector2[] _quad;
        private bool _has;
        private Color _gold, _under, _scan;
        private Color? _tint;
        private string _look = ShowLook;
        private float _round;

        public TsShowFrame()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            _close.AddToClassList(Block + "__close");
            var disc = _close.DiscFace;
            disc.AddToClassList(Block + "__close-disc");
            disc.style.width = disc.style.height = ShowFrameRule.CloseDrawn;
            disc.style.borderTopLeftRadius = disc.style.borderTopRightRadius = disc.style.borderBottomLeftRadius = disc.style.borderBottomRightRadius = ShowFrameRule.CloseDrawn * 0.5f;
            CloseDisc = disc;
            _close.clicked += () => Closed?.Invoke();
            _close.style.display = DisplayStyle.None;
            Add(_close);
            RegisterCallback<CustomStyleResolvedEvent>(_ => Colours());
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Colours; ThemeController.ModeChanged += Colours; Colours(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Colours);
        }

        public event Action Closed;

        public Button CloseButton => _close;
        public VisualElement CloseDisc { get; }
        public bool CloseShown => _close.style.display == DisplayStyle.Flex;
        public Rect? Target => _has ? _rect : (Rect?)null;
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
            set
            {
                _look = value == ScanLook || value == TargetLook ? value : ShowLook;
                EnableInClassList(Block + "--scan", _look == ScanLook);
                EnableInClassList(Block + "--target", _look == TargetLook);
                MarkDirtyRepaint();
            }
        }

        public void SetRect(Rect rect)
        {
            _quad = null;
            _rect = rect;
            _has = true;
            MarkDirtyRepaint();
        }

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
            if (_look == TargetLook)
            {
                Outline(painter, p, ShowFrameRule.Stroke + 2f * ShowFrameRule.Under, _under, 0f, 0f);
                Outline(painter, p, ShowFrameRule.Stroke, Ink, Dash, Gap);
                return;
            }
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

        private static void Outline(Painter2D painter, Vector2[] p, float width, Color colour, float dash, float gap)
        {
            painter.lineWidth = width;
            painter.strokeColor = colour;
            for (int i = 0; i < 4; i++)
            {
                Vector2 a = p[i], b = p[(i + 1) % 4];
                float side = Vector2.Distance(a, b);
                if (dash <= 0f || side < 1e-3f)
                {
                    painter.BeginPath();
                    painter.MoveTo(a);
                    painter.LineTo(b);
                    painter.Stroke();
                    continue;
                }
                var d = (b - a) / side;
                for (float s = 0f; s < side; s += dash + gap)
                {
                    painter.BeginPath();
                    painter.MoveTo(a + d * s);
                    painter.LineTo(a + d * Mathf.Min(side, s + dash));
                    painter.Stroke();
                }
            }
        }

        private static Vector2 Toward(Vector2 a, Vector2 b, float len)
        {
            var d = b - a;
            float m = d.magnitude;
            return m < 1e-3f ? Vector2.zero : d / m * Mathf.Min(len, m * 0.5f);
        }
    }
}
