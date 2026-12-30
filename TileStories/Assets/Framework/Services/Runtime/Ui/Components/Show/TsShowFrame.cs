// The App tab's «Show frame»: camera corners round what is shown.
// 1.2.7 (DC-173, DC-174, DC-196, DC-210; H13): four L corners in the CTA gold over a faint gold glow; looks show, scan, target (the dashed spot under the corners).
// A new target runs the entry (ShowFrameRule.At: fly in, one light round the edge, the corners breathe); the motion door's Cue holds it still; nothing dims round it.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsShowFrame : VisualElement
    {
        public const string Block = "ts-show-frame", CloseName = "ts-show-frame-close";
        public const string GoldToken = "--ts-wall-mark", UnderToken = "--ts-frame-under", ScanToken = "--ts-on-scrim", ScanRoundToken = "--ts-radius-m", RunToken = "--ts-on-scrim";
        public const string ShowLook = "show", ScanLook = "scan", TargetLook = "target";
        public static readonly string[] Looks = { "show", "scan", "target" };
        public static float Dash => KitTheme.Number("--ts-line-frame-dash");
        public static float Gap => KitTheme.Number("--ts-line-frame-gap");

        private readonly TsIconButton _close = new(TsIcons.Close) { name = CloseName, Minor = true, OverMedia = true };
        private Rect _rect;
        private Vector2[] _quad;
        private bool _has;
        private Color _gold, _under, _scan, _run;
        private double _since = double.NaN;
        private IVisualElementScheduledItem _tick;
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
            _tick = schedule.Execute(MarkDirtyRepaint).Every(0);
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
        public Color RunInk => _run;

        public double? Pinned { get => _pinned; set { _pinned = value; MarkDirtyRepaint(); } }
        private double? _pinned;

        public bool Still => UiMotion.Of(this, MotionRule.Cue) != MotionForm.Play;
        public double Age => _pinned ?? (double.IsNaN(_since) ? double.NaN : Time.unscaledTimeAsDouble - _since);
        public ShowFrameRule.Phase Phase => _has && _look != ScanLook ? ShowFrameRule.At(Age, Still) : ShowFrameRule.Phase.Still;
        public float GlowAlpha => _has && HasUnder ? ShowFrameRule.Glow * Phase.Alpha : 0f;
        public Rect? Drawn => _has ? Scaled(_rect, Phase.Scale) : (Rect?)null;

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
            Begin();
            _quad = null;
            _rect = rect;
            _has = true;
            MarkDirtyRepaint();
        }

        public void SetQuad(Vector2[] quad)
        {
            if (quad == null || quad.Length != 4) { Clear(); return; }
            Begin();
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
            _since = double.NaN;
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
                if (theme.TryColour(RunToken, out var run)) _run = run;
                if (theme.TryPixels(ScanRoundToken, out var round)) _round = round;
            }
            MarkDirtyRepaint();
        }

        private void Begin()
        {
            if (!_has) _since = Time.unscaledTimeAsDouble;
        }

        private void Paint(MeshGenerationContext mgc)
        {
            bool moving = _has && _look != ScanLook && !Still && _pinned == null;
            if (moving) _tick?.Resume();
            else _tick?.Pause();
            if (!_has) return;
            var phase = Phase;
            var p = _quad ?? new[] { new Vector2(_rect.xMin, _rect.yMin), new Vector2(_rect.xMax, _rect.yMin), new Vector2(_rect.xMax, _rect.yMax), new Vector2(_rect.xMin, _rect.yMax) };
            if (!Mathf.Approximately(phase.Scale, 1f)) p = Scaled(p, _rect.center, phase.Scale);
            float len = ShowFrameRule.CornerLength(_rect.width, _rect.height);
            var painter = mgc.painter2D;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;
            if (!HasUnder)
            {
                Corners(painter, p, len, ShowFrameRule.Stroke, Ink, Mathf.Min(_round, len));
                return;
            }
            float a = phase.Alpha * phase.Breath;
            Outline(painter, p, ShowFrameRule.GlowWidth, Faded(_gold, GlowAlpha), 0f, 0f);
            if (_look == TargetLook) Outline(painter, p, ShowFrameRule.Stroke, Faded(Ink, phase.Alpha), Dash, Gap);
            Corners(painter, p, len, ShowFrameRule.Stroke + 2f * ShowFrameRule.Under, Faded(_under, a), 0f);
            Corners(painter, p, len, ShowFrameRule.Stroke, Faded(Ink, a), 0f);
            if (phase.Running) Run(painter, p, phase.Run);
        }

        private void Run(Painter2D painter, Vector2[] p, float run)
        {
            float perimeter = ShowFrameRule.Perimeter(p);
            var span = ShowFrameRule.RunSpan(perimeter, run);
            if (span.y - span.x < 0.5f) return;
            painter.lineWidth = ShowFrameRule.Stroke;
            painter.strokeColor = Faded(_run, ShowFrameRule.RunAlpha(run));
            painter.BeginPath();
            painter.MoveTo(ShowFrameRule.Along(p, span.x));
            float s = 0f;
            for (int i = 0; i < 4; i++)
            {
                s += Vector2.Distance(p[i], p[(i + 1) % 4]);
                if (s > span.x && s < span.y) painter.LineTo(p[(i + 1) % 4]);
            }
            painter.LineTo(ShowFrameRule.Along(p, span.y));
            painter.Stroke();
        }

        private static Color Faded(Color c, float alpha)
        {
            c.a *= alpha;
            return c;
        }

        private static Rect Scaled(Rect r, float k) => new(r.center.x - r.width * k / 2f, r.center.y - r.height * k / 2f, r.width * k, r.height * k);

        private static Vector2[] Scaled(Vector2[] p, Vector2 centre, float k)
        {
            var o = new Vector2[4];
            for (int i = 0; i < 4; i++) o[i] = centre + (p[i] - centre) * k;
            return o;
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
