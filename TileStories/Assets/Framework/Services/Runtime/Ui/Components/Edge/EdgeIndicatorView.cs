// The screen's edge a line leaves by (EdgeIndicatorView; the Wall's EdgeGuideRule)
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public enum EdgeSide { None, Left, Right, Top, Bottom }

    [UxmlElement]
    public partial class EdgeIndicatorView : VisualElement
    {
        public const string Block = "ts-edge-indicator";
        public static float ChevronPt => KitTheme.Number("--ts-edge-chevron");
        public static float ChevronRoom => ChevronPt + KitTheme.Number("--ts-edge-chevron-room-gap");
        public static float GlowAlong => KitTheme.Number("--ts-edge-glow-along");
        public static float GlowDepth => KitTheme.Number("--ts-edge-glow-depth");
        public static float MidDepth => KitTheme.Number("--ts-edge-mid-depth");
        public static float SmallGap => ChevronInset + ChevronPt + KitTheme.Number("--ts-edge-small-gap");
        public static float SmallH => KitTheme.Number("--ts-edge-small-h");
        public static float SmallPhoto => KitTheme.Number("--ts-edge-small-photo");
        public static float SmallW => KitTheme.Number("--ts-edge-small-w");
        private static float ChevronInset => KitTheme.Number("--ts-edge-chevron-inset");
        private const int Bands = 7;
        public static float PlateR => ChevronPt * KitTheme.Number("--ts-edge-plate-share");
        public static float PlateRim => KitTheme.Number("--ts-edge-plate-rim");
        public const float ContrastMin = 3f;
        private static readonly string[] Inks = { "--ts-ink", "--ts-outline", "--ts-surface", "--ts-shine", "--ts-on-accent" };

        private readonly VisualElement _paint = new() { name = "edge-glow", pickingMode = PickingMode.Ignore };
        private readonly TsPanel _small = new("glass") { name = "edge-small" };
        private readonly VisualElement _photoClip = new() { name = "edge-photo-clip", pickingMode = PickingMode.Ignore };
        private readonly Image _photo = new() { name = "edge-photo", pickingMode = PickingMode.Ignore, scaleMode = ScaleMode.ScaleAndCrop };
        private readonly TsText _name = new("", "heading") { name = "edge-name", pickingMode = PickingMode.Ignore };
        private readonly TsHalo _ring = new() { Shape = TsHalo.Pill };

        public float ChevronSize { get; private set; } = ChevronPt;
        public float SmallWidth { get; private set; } = SmallW;
        public float SmallHeight { get; private set; } = SmallH;
        public float SmallPhotoSize { get; private set; } = SmallPhoto;
        public float SmallOff { get; private set; } = SmallGap;

        public event System.Action SmallTapped;

        public EdgeIndicatorView()
        {
            name = "edge-indicator";
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _paint.AddToClassList(Block + "__paint");
            _paint.generateVisualContent += Paint;
            Add(_paint);

            _small.style.position = Position.Absolute;
            _small.AddToClassList(Block + "__small");
            _small.style.width = SmallW;
            _small.style.minHeight = SmallH;
            _small.style.flexDirection = FlexDirection.Row;
            _small.style.alignItems = Align.Center;
            _small.style.paddingLeft = _small.style.paddingRight = (SmallH - SmallPhoto) / 2;
            _small.style.borderTopLeftRadius = _small.style.borderTopRightRadius = _small.style.borderBottomLeftRadius = _small.style.borderBottomRightRadius = SmallH / 2;
            _ring.AddToClassList(Block + "__ring");
            _small.Add(_ring);
            _photoClip.style.width = _photoClip.style.height = SmallPhoto;
            _photoClip.style.borderTopLeftRadius = _photoClip.style.borderTopRightRadius = _photoClip.style.borderBottomLeftRadius = _photoClip.style.borderBottomRightRadius = SmallPhoto / 2;
            _photoClip.style.overflow = Overflow.Hidden;
            _photoClip.AddToClassList(Block + "__photo-clip");
            _photo.AddToClassList(Block + "__photo");
            _photoClip.Add(_photo);
            _small.Add(_photoClip);
            _name.AddToClassList(Block + "__name");
            _name.style.whiteSpace = WhiteSpace.Normal;
            _small.Add(_name);
            _small.style.display = DisplayStyle.None;
            _small.RegisterCallback<ClickEvent>(_ => TapSmall());
            Add(_small);
            RegisterCallback<CustomStyleResolvedEvent>(_ => ReadSizes());
        }

        public void TapSmall()
        {
            if (Small) SmallTapped?.Invoke();
        }

        private bool _sized;
        private void ReadSizes()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            _sized = true;
            float Px(string token, float fallback) => theme.TryPixels(token, out float v) && v > 0f ? v : fallback;
            ChevronSize = Px("--ts-edge-chevron", ChevronPt);
            SmallWidth = Px("--ts-edge-small-w", SmallW);
            SmallHeight = Px("--ts-edge-small-h", SmallH);
            SmallPhotoSize = Px("--ts-edge-small-photo", SmallPhoto);
            float pad = Px("--ts-edge-small-pad", (SmallHeight - SmallPhotoSize) / 2f);
            SmallOff = ChevronInset + ChevronSize + Px("--ts-edge-small-gap", SmallGap - ChevronInset - ChevronPt);
            _small.style.width = SmallWidth;
            _small.style.minHeight = SmallHeight;
            _small.style.paddingLeft = _small.style.paddingRight = pad;
            _small.style.borderTopLeftRadius = _small.style.borderTopRightRadius = _small.style.borderBottomLeftRadius = _small.style.borderBottomRightRadius = SmallHeight / 2;
            _photoClip.style.width = _photoClip.style.height = SmallPhotoSize;
            _photoClip.style.borderTopLeftRadius = _photoClip.style.borderTopRightRadius = _photoClip.style.borderBottomLeftRadius = _photoClip.style.borderBottomRightRadius = SmallPhotoSize / 2;
        }

        public EdgeSide Side { get; private set; }
        public Vector2 Point { get; private set; }
        public float ChevronAlpha { get; private set; }
        public float PlateAlpha { get; private set; }
        public float GlowAlpha { get; private set; }
        public bool Small => _small.resolvedStyle.display != DisplayStyle.None && _small.style.display != DisplayStyle.None;
        public VisualElement SmallPanel => _small;
        public Vector2 ChevronAt { get; private set; }
        public int Paints { get; private set; }
        public Color ChevronGold { get; private set; }
        public Color Plate { get; private set; }
        public VisualElement PhotoClip => _photoClip;
        public bool Glass => _ring.Resolve() && _ring.Glass;

        public void Hold(Texture photo, string placeName)
        {
            _photo.image = photo;
            _photoClip.style.display = photo != null ? DisplayStyle.Flex : DisplayStyle.None;
            _name.Words = placeName ?? "";
        }

        public void Show(EdgeSide side, Vector2 point, float chevronAlpha, float glowAlpha, bool small, float plateAlpha = -1f)
        {
            if (!_sized) ReadSizes();
            Side = side;
            Point = point;
            ChevronAlpha = side == EdgeSide.None ? 0f : Mathf.Clamp01(chevronAlpha);
            PlateAlpha = side == EdgeSide.None ? 0f : plateAlpha < 0f ? ChevronAlpha : Mathf.Clamp01(plateAlpha);
            GlowAlpha = side == EdgeSide.None ? 0f : Mathf.Clamp01(glowAlpha);
            bool showSmall = small && side != EdgeSide.None;
            _small.style.display = showSmall ? DisplayStyle.Flex : DisplayStyle.None;
            var area = parent != null ? parent.layout : layout;
            ChevronAt = ChevronCentre(side, point, area.width, area.height, ChevronSize);
            if (showSmall)
            {
                float sh = _small.layout.height;
                var r = SmallRect(side, point, area.width, area.height, float.IsNaN(sh) || sh < SmallHeight ? SmallHeight : sh, SmallWidth, SmallOff);
                _small.style.left = r.x;
                _small.style.top = r.y;
            }
            _paint.MarkDirtyRepaint();
        }

        public static Vector2 ChevronCentre(EdgeSide side, Vector2 p, float w, float h, float? chevronSize = null)
        {
            float chevron = chevronSize ?? ChevronPt;
            float inset = chevron / 2f + ChevronInset, half = chevron / 2f;
            switch (side)
            {
                case EdgeSide.Left: return new Vector2(inset, Mathf.Clamp(p.y, half, h - half));
                case EdgeSide.Right: return new Vector2(w - inset, Mathf.Clamp(p.y, half, h - half));
                case EdgeSide.Top: return new Vector2(Mathf.Clamp(p.x, half, w - half), inset);
                case EdgeSide.Bottom: return new Vector2(Mathf.Clamp(p.x, half, w - half), h - inset);
                default: return p;
            }
        }

        public static Rect SmallRect(EdgeSide side, Vector2 p, float w, float h, float? height = null, float? width = null, float? gapOff = null)
        {
            float smallH = height ?? SmallH, smallW = width ?? SmallW, gap = gapOff ?? SmallGap;
            float x, y;
            switch (side)
            {
                case EdgeSide.Left: x = gap; y = p.y - smallH / 2; break;
                case EdgeSide.Right: x = w - gap - smallW; y = p.y - smallH / 2; break;
                case EdgeSide.Top: x = p.x - smallW / 2; y = gap; break;
                default: x = p.x - smallW / 2; y = h - gap - smallH; break;
            }
            return new Rect(Mathf.Clamp(x, 0, Mathf.Max(0, w - smallW)), Mathf.Clamp(y, 0, Mathf.Max(0, h - smallH)), smallW, smallH);
        }

        private void Paint(MeshGenerationContext mgc)
        {
            if (Side == EdgeSide.None || !_ring.Resolve()) return;
            var r = _paint.contentRect;
            if (r.width <= 1f || r.height <= 1f) return;
            var p = mgc.painter2D;
            var look = _ring.Look;
            var gold = _ring.Gold;
            if (GlowAlpha > 0f) Glow(p, r, gold, look.EdgePeak * GlowAlpha, look.EdgeMid * GlowAlpha);
            var (dark, light) = Inked();
            (ChevronGold, Plate) = (gold, dark);
            if (ChevronAlpha > 0f) Chevron(p, ChevronAt, gold, dark, light);
            Paints++;
        }

        private (Color dark, Color light) Inked()
        {
            Color dark = default, light = default;
            if (!ThemeController.TryResolverFor(this, out var theme)) return (dark, light);
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var token in Inks)
            {
                if (!theme.TryColour(token, out var c) || c.a < 0.99f) continue;
                float l = ButtonStateRule.Luminance(c);
                if (l < lo) { lo = l; dark = c; }
                if (l > hi) { hi = l; light = c; }
            }
            return (dark, light);
        }

        private void Glow(Painter2D p, Rect r, Color gold, float peak, float mid)
        {
            bool vertical = Side == EdgeSide.Left || Side == EdgeSide.Right;
            var strip = Side switch
            {
                EdgeSide.Left => new Rect(r.xMin, r.yMin, MidDepth, r.height),
                EdgeSide.Right => new Rect(r.xMax - MidDepth, r.yMin, MidDepth, r.height),
                EdgeSide.Top => new Rect(r.xMin, r.yMin, r.width, MidDepth),
                _ => new Rect(r.xMin, r.yMax - MidDepth, r.width, MidDepth),
            };
            Fill(p, strip, WithAlpha(gold, mid));
            float each = 1f - Mathf.Pow(1f - Mathf.Clamp01(peak), 1f / Bands);
            var at = Side switch
            {
                EdgeSide.Left => new Vector2(r.xMin, Point.y),
                EdgeSide.Right => new Vector2(r.xMax, Point.y),
                EdgeSide.Top => new Vector2(Point.x, r.yMin),
                _ => new Vector2(Point.x, r.yMax),
            };
            for (int i = Bands; i >= 1; i--)
            {
                float k = (float)i / Bands, along = GlowAlong * k, depth = GlowDepth * k;
                p.BeginPath();
                const int n = 32;
                for (int j = 0; j <= n; j++)
                {
                    float a = Mathf.PI * j / n, c = Mathf.Cos(a), s = Mathf.Sin(a);
                    var pt = vertical
                        ? new Vector2(at.x + (Side == EdgeSide.Left ? 1 : -1) * depth * s, at.y + along * c)
                        : new Vector2(at.x + along * c, at.y + (Side == EdgeSide.Top ? 1 : -1) * depth * s);
                    if (j == 0) p.MoveTo(pt); else p.LineTo(pt);
                }
                p.ClosePath();
                p.fillColor = WithAlpha(gold, each);
                p.Fill();
            }
        }

        private void Chevron(Painter2D p, Vector2 c, Color gold, Color plate, Color rim)
        {
            p.BeginPath();
            float plateR = ChevronSize * 0.7f;
            p.Arc(c, plateR + PlateRim, 0f, 360f);
            p.fillColor = WithAlpha(rim, PlateAlpha);
            p.Fill();
            p.BeginPath();
            p.Arc(c, plateR, 0f, 360f);
            p.fillColor = WithAlpha(plate, PlateAlpha);
            p.Fill();
            var outline = WithAlpha(plate, PlateAlpha);
            float h = ChevronSize * 0.5f, d = ChevronSize * 0.28f;
            Vector2 dir = Side switch { EdgeSide.Left => Vector2.left, EdgeSide.Right => Vector2.right, EdgeSide.Top => Vector2.down, _ => Vector2.up };
            var across = new Vector2(-dir.y, dir.x);
            Vector2 tip = c + dir * d, a = c - dir * d + across * h * 0.8f, b = c - dir * d - across * h * 0.8f;
            foreach (var (width, colour) in new[] { (7f, outline), (3.6f, WithAlpha(gold, ChevronAlpha)) })
            {
                p.BeginPath();
                p.MoveTo(a);
                p.LineTo(tip);
                p.LineTo(b);
                p.lineWidth = width;
                p.lineCap = LineCap.Round;
                p.lineJoin = LineJoin.Round;
                p.strokeColor = colour;
                p.Stroke();
            }
        }

        private static void Fill(Painter2D p, Rect r, Color c)
        {
            if (c.a <= 0f) return;
            p.BeginPath();
            p.MoveTo(new Vector2(r.xMin, r.yMin));
            p.LineTo(new Vector2(r.xMax, r.yMin));
            p.LineTo(new Vector2(r.xMax, r.yMax));
            p.LineTo(new Vector2(r.xMin, r.yMax));
            p.ClosePath();
            p.fillColor = c;
            p.Fill();
        }

        private static Color WithAlpha(Color c, float a) { c.a = a; return c; }
    }
}
