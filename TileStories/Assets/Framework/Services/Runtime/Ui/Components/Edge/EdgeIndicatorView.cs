// The screen's edge a line leaves by (EdgeIndicatorView; the Wall's EdgeGuideRule).
// Angle (U-WC2-8b, §20e): the chevron at the true angle, the phone disc behind it on the same line, a gold ellipse centred on the chevron
// (--ts-edge-glow-along across, --ts-cmp-edge-glow-toward toward the target), one block kept inside the free area and clear of Avoid, the ellipse clipped to it; the glyph stays upright.
using System.Collections.Generic;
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
        public static float AngleReach => ChevronPt * 1.4f * 2f + ChevronInset;
        public static float GlowAlong => KitTheme.Number("--ts-edge-glow-along");
        public static float GlowDepth => KitTheme.Number("--ts-edge-glow-depth");
        public static float GlowToward => KitTheme.Number("--ts-cmp-edge-glow-toward");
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
        private readonly TsIcon _arrowIcon = new(TsIcons.Arrow) { name = "edge-arrow-icon", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _iconDisc = new() { name = "edge-icon", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _iconGlyph = new("") { name = "edge-icon-glyph", pickingMode = PickingMode.Ignore };

        private readonly VisualElement _paint = new() { name = "edge-glow", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _glowClip = new() { name = "edge-glow-clip", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _glowFill = new() { name = "edge-glow-fill", pickingMode = PickingMode.Ignore };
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
            _glowClip.style.position = Position.Absolute;
            _glowClip.style.overflow = Overflow.Hidden;
            _glowClip.style.display = DisplayStyle.None;
            _glowFill.StretchToParentSize();
            _glowFill.generateVisualContent += PaintEllipse;
            _glowClip.Add(_glowFill);
            Add(_glowClip);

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
            get => _iconGlyph.Function;
            set { _iconGlyph.Key = value ?? ""; PlaceArrow(); }
        }

        public Rect? Anchor { get; set; }

        [UxmlAttribute]
        public bool Pair { get; set; }

        [UxmlAttribute]
        public bool Angle { get; set; }

        public float Deg { get; private set; }
        public Rect? Area { get; set; }
        public IReadOnlyList<Rect> Avoid { get; set; }
        public VisualElement GlowClip => _glowClip;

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
            if (Angle && side != EdgeSide.None)
            {
                var room = Area ?? new Rect(0, 0, area.width, area.height);
                (ChevronAt, IconAt) = Angled(Deg, Anchor, point, room, ChevronSize, Avoid);
                Point = ChevronAt;
            }
            else if (Paired)
            {
                (ChevronAt, IconAt) = Area.HasValue
                    ? PairedAt(side, Lead.ChevronAt, Lead.IconAt, Area.Value, ChevronSize, Avoid)
                    : PairedAt(side, Lead.ChevronAt, Lead.IconAt, area.width, area.height, ChevronSize);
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
            PlaceGlow();
            _paint.MarkDirtyRepaint();
        }

        private void PlaceGlow()
        {
            bool on = Angle && Side != EdgeSide.None && GlowAlpha > 0f;
            _glowClip.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            if (!on) return;
            var parentArea = parent != null ? parent.layout : layout;
            var room = Area ?? new Rect(0, 0, parentArea.width, parentArea.height);
            _glowClip.style.left = room.x;
            _glowClip.style.top = room.y;
            _glowClip.style.width = room.width;
            _glowClip.style.height = room.height;
            GlowBox = room;
            _glowFill.MarkDirtyRepaint();
        }

        public Rect GlowBox { get; private set; }

        public void ShowAngle(EdgeSide side, float deg, Vector2 point, float chevronAlpha, float glowAlpha, float plateAlpha = -1f)
        {
            Deg = deg;
            Show(side, point, chevronAlpha, glowAlpha, false, plateAlpha);
        }

        public static Vector2 Direction(float deg) => new(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));

        public static (Vector2 Chevron, Vector2 Icon) Angled(float deg, Rect? anchor, Vector2 point, Rect area, float chevron, IReadOnlyList<Rect> avoid = null)
        {
            float d = chevron * 1.4f;
            var dir = Direction(deg);
            Vector2 icon;
            if (anchor.HasValue && anchor.Value.width > 0f && anchor.Value.height > 0f)
            {
                var a = anchor.Value;
                float tx = Mathf.Abs(dir.x) > 1e-5f ? a.width / 2f / Mathf.Abs(dir.x) : float.MaxValue;
                float ty = Mathf.Abs(dir.y) > 1e-5f ? a.height / 2f / Mathf.Abs(dir.y) : float.MaxValue;
                icon = a.center + dir * Mathf.Min(tx, ty);
            }
            else icon = point - dir * d;
            var chev = icon + dir * d;
            float keep = Keep(chevron);
            var perp = new Vector2(-dir.y, dir.x);
            var first = Fit(chev, icon, area, keep);
            foreach (float k in new[] { 0f, 1f, -1f, 2f, -2f })
            {
                var c = Fit(chev + perp * (k * d), icon + perp * (k * d), area, keep);
                if (!Meets(c.Chevron, c.Icon, d, avoid)) return c;
            }
            return first;
        }

        private static float Keep(float chevron) => Mathf.Max(chevron * 0.7f, chevron * KitTheme.Number("--ts-edge-plate-share")) + ChevronInset;

        public static (Vector2 Chevron, Vector2 Icon) Fit(Vector2 chev, Vector2 icon, Rect area, float keep)
        {
            var shift = new Vector2(Shift(Mathf.Min(chev.x, icon.x), Mathf.Max(chev.x, icon.x), area.xMin + keep, area.xMax - keep),
                Shift(Mathf.Min(chev.y, icon.y), Mathf.Max(chev.y, icon.y), area.yMin + keep, area.yMax - keep));
            return (chev + shift, icon + shift);
        }

        private static float Shift(float lo, float hi, float a, float b) =>
            hi - lo > b - a ? (a + b) / 2f - (lo + hi) / 2f : lo < a ? a - lo : hi > b ? b - hi : 0f;

        public static bool Meets(Vector2 chev, Vector2 icon, float d, IReadOnlyList<Rect> avoid)
        {
            if (avoid == null) return false;
            var a = new Rect(chev.x - d / 2f, chev.y - d / 2f, d, d);
            var b = new Rect(icon.x - d / 2f, icon.y - d / 2f, d, d);
            foreach (var r in avoid)
                if (r.width > 0f && r.height > 0f && (a.Overlaps(r) || b.Overlaps(r))) return true;
            return false;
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
            Rotate toSide = Angle ? new Rotate(Deg + 90f) : new(Side switch { EdgeSide.Left => -90f, EdgeSide.Top => 0f, EdgeSide.Bottom => 180f, _ => 90f });
            _arrowIcon.style.rotate = toSide;
            bool icon = !string.IsNullOrEmpty(_iconGlyph.Key);
            _iconDisc.style.display = icon ? DisplayStyle.Flex : DisplayStyle.None;
            if (!icon) return;
            if (!Anchor.HasValue && !Paired && !Angle) IconAt = ChevronAt - Outward(Side) * d;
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

        public static (Vector2 Chevron, Vector2 Icon) PairedAt(EdgeSide side, Vector2 leadChevron, Vector2 leadIcon, Rect area, float chevron, IReadOnlyList<Rect> avoid = null)
        {
            float d = chevron * 1.4f, step = d * 1.5f, keep = Keep(chevron);
            bool across = side == EdgeSide.Left || side == EdgeSide.Right;
            var along = across ? Vector2.up : Vector2.right;
            var lead = new List<Rect> { new(leadChevron.x - d / 2f, leadChevron.y - d / 2f, d, d), new(leadIcon.x - d / 2f, leadIcon.y - d / 2f, d, d) };
            if (avoid != null) lead.AddRange(avoid);
            (Vector2 Chevron, Vector2 Icon)? first = null;
            foreach (float k in new[] { 1f, -1f, 2f, -2f })
            {
                var c = Fit(leadChevron + along * (k * step), leadIcon + along * (k * step), area, keep);
                first ??= c;
                if (!Meets(c.Chevron, c.Icon, d, lead)) return c;
            }
            return first.Value;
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
            if (GlowAlpha > 0f && !Angle) Glow(p, r, gold, look.EdgePeak * GlowAlpha, look.EdgeMid * GlowAlpha);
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

        public Vector2 GlowCentre => ChevronAt;

        private void PaintEllipse(MeshGenerationContext mgc)
        {
            if (!Angle || Side == EdgeSide.None || GlowAlpha <= 0f || !_ring.Resolve()) return;
            Ellipse(mgc.painter2D, _ring.Gold, _ring.Look.EdgePeak * GlowAlpha);
        }

        private void Ellipse(Painter2D p, Color gold, float peak)
        {
            var u = Direction(Deg);
            var v = new Vector2(-u.y, u.x);
            float each = 1f - Mathf.Pow(1f - Mathf.Clamp01(peak), 1f / Bands);
            var at = GlowCentre - GlowBox.position;
            for (int i = Bands; i >= 1; i--)
            {
                float k = (float)i / Bands, toward = GlowToward * k, across = GlowAlong * k;
                p.BeginPath();
                const int n = 48;
                for (int j = 0; j <= n; j++)
                {
                    float a = 2f * Mathf.PI * j / n;
                    var pt = at + u * (toward * Mathf.Cos(a)) + v * (across * Mathf.Sin(a));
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
