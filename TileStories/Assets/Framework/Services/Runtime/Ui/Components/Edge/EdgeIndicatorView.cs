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
        public const string ArrowPick = ButtonStateRule.PickPrefix + "disc-path", PillPick = ButtonStateRule.PickPrefix + "chip";
        private readonly VisualElement _arrow = new() { name = "edge-arrow", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _arrowIcon = new("arrow") { name = "edge-arrow-icon", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _iconDisc = new() { name = "edge-icon", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _iconGlyph = new("") { name = "edge-icon-glyph", pickingMode = PickingMode.Ignore };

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
        public TsTap Answer { get; }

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
            _small.RegisterCallback<GeometryChangedEvent>(_ => { if (_pill) PlacePill(); });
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
            Answer = TsTap.Hook(_small, TapSmall);
            _small.Pick = PillPick;
            Add(_small);
            _arrow.AddToClassList(Block + "__arrow");
            _arrow.style.position = Position.Absolute;
            _arrow.style.alignItems = Align.Center;
            _arrow.style.justifyContent = Justify.Center;
            _arrow.Add(_arrowIcon);
            _arrow.style.display = DisplayStyle.None;
            Add(_arrow);
            ButtonStates.Hook(_arrow, () => ButtonStates.Wear(_arrow, _arrow, ArrowPick, TsSurface.PathHue, null, LineMark.None, "round"));
            _iconDisc.AddToClassList(Block + "__icon");
            _iconDisc.style.position = Position.Absolute;
            _iconDisc.style.alignItems = Align.Center;
            _iconDisc.style.justifyContent = Justify.Center;
            _iconDisc.Add(_iconGlyph);
            _iconDisc.style.display = DisplayStyle.None;
            Add(_iconDisc);
            ButtonStates.Hook(_iconDisc, () => ButtonStates.Wear(_iconDisc, _iconDisc, ArrowPick, TsSurface.PathHue, null, LineMark.None, "round"));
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
            if (!_pill) { _small.style.width = SmallWidth; _small.style.minHeight = SmallHeight; }
            _small.style.paddingLeft = _small.style.paddingRight = pad;
            _small.style.borderTopLeftRadius = _small.style.borderTopRightRadius = _small.style.borderBottomLeftRadius = _small.style.borderBottomRightRadius = SmallHeight / 2;
            _photoClip.style.width = _photoClip.style.height = SmallPhotoSize;
            _photoClip.style.borderTopLeftRadius = _photoClip.style.borderTopRightRadius = _photoClip.style.borderBottomLeftRadius = _photoClip.style.borderBottomRightRadius = SmallPhotoSize / 2;
        }

        [UxmlAttribute]
        public string Icon
        {
            get => _iconGlyph.Key;
            set { _iconGlyph.Key = value ?? ""; PlaceArrow(); }
        }

        public Rect? Anchor { get; set; }

        [UxmlAttribute]
        public bool Pair { get; set; }

        public EdgeIndicatorView Lead { get; set; }

        public bool Paired { get; private set; }

        public VisualElement IconDisc => _iconDisc;
        public Vector2 IconAt { get; private set; }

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
            _pill = photo == null;
            _name.Role = _pill ? "chip" : "caption";
            _name.Weight = "bold";
            _name.Ellipsis = !_pill;
            _name.style.whiteSpace = _pill ? WhiteSpace.Normal : StyleKeyword.Null;
            if (_pill) { _small.style.width = StyleKeyword.Auto; _small.style.minHeight = StyleKeyword.Null; }
        }
        private bool _pill;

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
            Paired = Pair && Lead != null && side != EdgeSide.None && Lead.Side == side;
            if (Paired)
            {
                (ChevronAt, IconAt) = PairedAt(side, Lead.ChevronAt, Lead.IconAt, area.width, area.height, ChevronSize);
                Point = Side == EdgeSide.Left || Side == EdgeSide.Right ? new Vector2(point.x, ChevronAt.y) : new Vector2(ChevronAt.x, point.y);
            }
            else if (Anchor.HasValue && side != EdgeSide.None)
            {
                (ChevronAt, IconAt) = Anchored(side, Anchor.Value, area.width, area.height, ChevronSize);
                Point = Side == EdgeSide.Left || Side == EdgeSide.Right ? new Vector2(point.x, ChevronAt.y) : new Vector2(ChevronAt.x, point.y);
            }
            else ChevronAt = ChevronCentre(side, point, area.width, area.height, ChevronSize);
            if (showSmall)
            {
                float sh = _small.layout.height, sw = _small.layout.width;
                if (_pill) { PlacePill(); PlaceArrow(); _paint.MarkDirtyRepaint(); return; }
                var r = SmallRect(side, point, area.width, area.height, float.IsNaN(sh) || sh < SmallHeight ? SmallHeight : sh, SmallWidth, SmallOff);
                _small.style.left = r.x;
                _small.style.top = r.y;
            }
            PlaceArrow();
            _paint.MarkDirtyRepaint();
        }

        private void PlacePill()
        {
            var area = parent != null ? parent.layout : layout;
            float sh = _small.layout.height, sw = _small.layout.width;
            if (float.IsNaN(sw) || sw <= 0f || Side == EdgeSide.None) return;
            float reach = Side switch { EdgeSide.Right => area.width - ChevronAt.x, EdgeSide.Left => ChevronAt.x, EdgeSide.Top => ChevronAt.y, _ => area.height - ChevronAt.y };
            var r = SmallRect(Side, ChevronAt, area.width, area.height, sh, sw, reach + ChevronSize * 0.7f + KitTheme.Number("--ts-space-2"));
            _small.style.left = r.x;
            _small.style.top = r.y;
        }

        private void PlaceArrow()
        {
            bool on = Side != EdgeSide.None && ChevronAlpha > 0f;
            _arrow.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            if (!on) return;
            float d = ChevronSize * 1.4f;
            _arrow.style.width = _arrow.style.height = d;
            _arrow.style.left = ChevronAt.x - d / 2f;
            _arrow.style.top = ChevronAt.y - d / 2f;
            _arrow.style.opacity = PlateAlpha;
            _arrowIcon.style.opacity = ChevronAlpha;
            Rotate toSide = new(Side switch { EdgeSide.Left => -90f, EdgeSide.Top => 0f, EdgeSide.Bottom => 180f, _ => 90f });
            _arrowIcon.style.rotate = toSide;
            bool icon = !string.IsNullOrEmpty(_iconGlyph.Key);
            _iconDisc.style.display = icon ? DisplayStyle.Flex : DisplayStyle.None;
            if (!icon) return;
            if (!Anchor.HasValue && !Paired) IconAt = ChevronAt - Outward(Side) * d;
            _iconDisc.style.width = _iconDisc.style.height = d;
            _iconDisc.style.left = IconAt.x - d / 2f;
            _iconDisc.style.top = IconAt.y - d / 2f;
            _iconDisc.style.opacity = PlateAlpha;
            _iconGlyph.style.opacity = Mathf.Max(PlateAlpha, ChevronAlpha);
        }

        public static Vector2 Outward(EdgeSide side) => side switch
        {
            EdgeSide.Left => Vector2.left,
            EdgeSide.Right => Vector2.right,
            EdgeSide.Top => Vector2.down,
            EdgeSide.Bottom => Vector2.up,
            _ => Vector2.zero,
        };

        public static (Vector2 Chevron, Vector2 Icon) Anchored(EdgeSide side, Rect anchor, float w, float h, float chevron)
        {
            float d = chevron * 1.4f, half = d / 2f;
            var mid = anchor.center;
            Vector2 icon = side switch
            {
                EdgeSide.Left => new Vector2(anchor.xMin, mid.y),
                EdgeSide.Right => new Vector2(anchor.xMax, mid.y),
                EdgeSide.Top => new Vector2(mid.x, anchor.yMin),
                _ => new Vector2(mid.x, anchor.yMax),
            };
            var chev = icon + Outward(side) * d;
            float keep = Mathf.Max(half, chevron * KitTheme.Number("--ts-edge-plate-share")) + ChevronInset;
            var shift = new Vector2(Mathf.Clamp(chev.x, keep, w - keep) - chev.x, Mathf.Clamp(chev.y, keep, h - keep) - chev.y);
            chev += shift;
            icon += shift;
            return (chev, icon);
        }

        public static (Vector2 Chevron, Vector2 Icon) PairedAt(EdgeSide side, Vector2 leadChevron, Vector2 leadIcon, float w, float h, float chevron)
        {
            float d = chevron * 1.4f, step = d * 1.5f, keep = d / 2f + ChevronInset;
            bool across = side == EdgeSide.Left || side == EdgeSide.Right;
            var along = across ? Vector2.up : Vector2.right;
            float at = across ? leadChevron.y : leadChevron.x, room = across ? h : w;
            if (at + step > room - keep && at - step >= keep) along = -along;
            return (leadChevron + along * step, leadIcon + along * step);
        }

        public VisualElement Arrow => _arrow;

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
            (ChevronGold, Plate) = (_arrow.resolvedStyle.backgroundColor.a > 0f ? _arrow.resolvedStyle.backgroundColor : gold, _arrowIcon.resolvedStyle.color);
            Paints++;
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
