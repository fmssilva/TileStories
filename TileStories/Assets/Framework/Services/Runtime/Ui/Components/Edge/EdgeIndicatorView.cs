using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The screen's edge a line leaves by (EdgeIndicatorView; the Wall's EdgeGuideRule)
    public enum EdgeSide { None, Left, Right, Top, Bottom }

    // The Edge indicator: the chevron and the gold glow at the screen's edge where a place's line leaves it, and the small panel there.
    // The App tab's Edge indicator (1.2.4, AT-41/42/43; D3: one piece for the open panel's guide, the tour's balloon and the pointers;
    // the OT5 board's injects): a 26 pt chevron, gold with a dark outline, at the edge's point, pointing out; the edge's glow along that
    // edge, its peak at the point and a mid light along the whole edge (GlowRule's EdgePeak/EdgeMid for the look it sits under); at the
    // burst the small panel at that edge (photo and name on glass, a gold ring: TsHalo's pill; the photo clipped round, the name on as many
    // lines as it needs, the pill growing), the chevron in the space between the screen's edge and the photo. The chevron stands on a plate
    // of the look's darkest ink token, rimmed in its lightest: gold on it reads at 3:1 or more whatever the wall behind (ContrastMin). Its owner sets the point, the side and the lights each frame (EdgeGuideRule); never takes a tap but the
    // small panel's. Fills the screen's root.
    [UxmlElement]
    public partial class EdgeIndicatorView : VisualElement
    {
        public const string Block = "ts-edge-indicator";
        public const float ChevronPt = 26f;
        // The room the chevron keeps at its edge (pt): what a piece pressed against that edge leaves free
        public const float ChevronRoom = ChevronPt + 12f;
        // The glow's reach along the edge from its point and into the screen (pt), the whole edge's mid light's depth
        public const float GlowAlong = 180f, GlowDepth = 26f, MidDepth = 8f;
        // The small panel: its height, photo and width (pt), its gap from the screen's edge (the chevron's room)
        public const float SmallH = 64f, SmallPhoto = 52f, SmallW = 210f, SmallGap = ChevronPt + 14f;
        private const int Bands = 7;
        // The chevron's plate (pt radius) and its rim; the contrast its gold keeps on the plate (WCAG non-text 3:1)
        public const float PlateR = ChevronPt * 0.7f, PlateRim = 1.5f;
        public const float ContrastMin = 3f;
        // The ink tokens the plate (the darkest) and its rim (the lightest) are chosen from, per look
        private static readonly string[] Inks = { "--ts-ink", "--ts-outline", "--ts-surface", "--ts-shine", "--ts-on-accent" };

        private readonly VisualElement _paint = new() { name = "edge-glow", pickingMode = PickingMode.Ignore };
        private readonly TsPanel _small = new("glass") { name = "edge-small" };
        private readonly VisualElement _photoClip = new() { name = "edge-photo-clip", pickingMode = PickingMode.Ignore };
        private readonly Image _photo = new() { name = "edge-photo", pickingMode = PickingMode.Ignore, scaleMode = ScaleMode.ScaleAndCrop };
        private readonly TsText _name = new("", "heading") { name = "edge-name", pickingMode = PickingMode.Ignore };
        private readonly TsHalo _ring = new() { Shape = TsHalo.Pill };

        public EdgeIndicatorView()
        {
            name = "edge-indicator";
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = style.top = style.right = style.bottom = 0;
            _paint.style.position = Position.Absolute;
            _paint.style.left = _paint.style.top = _paint.style.right = _paint.style.bottom = 0;
            _paint.generateVisualContent += Paint;
            Add(_paint);

            _small.style.position = Position.Absolute;
            _small.style.width = SmallW;
            _small.style.minHeight = SmallH;
            _small.style.paddingTop = _small.style.paddingBottom = 6;
            _small.style.flexDirection = FlexDirection.Row;
            _small.style.alignItems = Align.Center;
            _small.style.paddingLeft = _small.style.paddingRight = (SmallH - SmallPhoto) / 2;
            _small.style.borderTopLeftRadius = _small.style.borderTopRightRadius = _small.style.borderBottomLeftRadius = _small.style.borderBottomRightRadius = SmallH / 2;
            _ring.style.position = Position.Absolute;
            _ring.style.left = _ring.style.top = _ring.style.right = _ring.style.bottom = 0;
            _small.Add(_ring);
            // - the photo clipped to the pill's round end (an Image draws past its own radius: a round clip holds it)
            _photoClip.style.width = _photoClip.style.height = SmallPhoto;
            _photoClip.style.borderTopLeftRadius = _photoClip.style.borderTopRightRadius = _photoClip.style.borderBottomLeftRadius = _photoClip.style.borderBottomRightRadius = SmallPhoto / 2;
            _photoClip.style.overflow = Overflow.Hidden;
            _photoClip.style.flexShrink = 0;
            _photo.style.flexGrow = 1;
            _photoClip.Add(_photo);
            _small.Add(_photoClip);
            _name.style.marginLeft = 10;
            _name.style.flexShrink = 1;
            _name.style.whiteSpace = WhiteSpace.Normal;
            _small.Add(_name);
            _small.style.display = DisplayStyle.None;
            Add(_small);
        }

        // This frame: the edge and its point (the screen UI's points), the chevron's and the glow's light (0..1), the small panel shown
        public EdgeSide Side { get; private set; }
        public Vector2 Point { get; private set; }
        public float ChevronAlpha { get; private set; }
        public float GlowAlpha { get; private set; }
        public bool Small => _small.resolvedStyle.display != DisplayStyle.None && _small.style.display != DisplayStyle.None;
        public VisualElement SmallPanel => _small;
        // The chevron's centre (pt) last laid out
        public Vector2 ChevronAt { get; private set; }
        public int Paints { get; private set; }
        // The last paint's chevron gold and its plate (read by the tests: their contrast)
        public Color ChevronGold { get; private set; }
        public Color Plate { get; private set; }
        public VisualElement PhotoClip => _photoClip;
        // The look it sits under draws glass (Premium's family: the glow fixed while squeezed)
        public bool Glass => _ring.Resolve() && _ring.Glass;

        // The small panel's photo and name (the client's: the place's)
        public void Hold(Texture photo, string placeName)
        {
            _photo.image = photo;
            _photoClip.style.display = photo != null ? DisplayStyle.Flex : DisplayStyle.None;
            _name.Words = placeName ?? "";
        }

        // Show this frame's guide; side None hides it all
        public void Show(EdgeSide side, Vector2 point, float chevronAlpha, float glowAlpha, bool small)
        {
            Side = side;
            Point = point;
            ChevronAlpha = side == EdgeSide.None ? 0f : Mathf.Clamp01(chevronAlpha);
            GlowAlpha = side == EdgeSide.None ? 0f : Mathf.Clamp01(glowAlpha);
            bool showSmall = small && side != EdgeSide.None;
            _small.style.display = showSmall ? DisplayStyle.Flex : DisplayStyle.None;
            var area = parent != null ? parent.layout : layout;
            ChevronAt = ChevronCentre(side, point, area.width, area.height);
            if (showSmall)
            {
                float sh = _small.layout.height;
                var r = SmallRect(side, point, area.width, area.height, float.IsNaN(sh) || sh < SmallH ? SmallH : sh);
                _small.style.left = r.x;
                _small.style.top = r.y;
            }
            _paint.MarkDirtyRepaint();
        }

        // The chevron's centre: inset from the edge by half its size and a margin, at the point along the edge
        public static Vector2 ChevronCentre(EdgeSide side, Vector2 p, float w, float h)
        {
            float inset = ChevronPt / 2f + 6f, half = ChevronPt / 2f;
            switch (side)
            {
                case EdgeSide.Left: return new Vector2(inset, Mathf.Clamp(p.y, half, h - half));
                case EdgeSide.Right: return new Vector2(w - inset, Mathf.Clamp(p.y, half, h - half));
                case EdgeSide.Top: return new Vector2(Mathf.Clamp(p.x, half, w - half), inset);
                case EdgeSide.Bottom: return new Vector2(Mathf.Clamp(p.x, half, w - half), h - inset);
                default: return p;
            }
        }

        // The small panel's box: SmallGap off its edge (the chevron between), centred on the point along the edge, on the screen
        public static Rect SmallRect(EdgeSide side, Vector2 p, float w, float h, float smallH = SmallH)
        {
            float x, y;
            switch (side)
            {
                case EdgeSide.Left: x = SmallGap; y = p.y - smallH / 2; break;
                case EdgeSide.Right: x = w - SmallGap - SmallW; y = p.y - smallH / 2; break;
                case EdgeSide.Top: x = p.x - SmallW / 2; y = SmallGap; break;
                default: x = p.x - SmallW / 2; y = h - SmallGap - smallH; break;
            }
            return new Rect(Mathf.Clamp(x, 0, Mathf.Max(0, w - SmallW)), Mathf.Clamp(y, 0, Mathf.Max(0, h - smallH)), SmallW, smallH);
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

        // The look's darkest and lightest ink tokens (opaque): the chevron's plate and its rim
        private (Color dark, Color light) Inked()
        {
            Color dark = new(0.08f, 0.07f, 0.06f, 1f), light = Color.white;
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

        // The whole edge's mid light, then the peak's light at the point in nested half-ellipses (their light adds to EdgePeak)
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

        // A chevron pointing out of the screen at its edge: gold on a plate of the darkest ink, rimmed in the lightest (it reads on any wall)
        private void Chevron(Painter2D p, Vector2 c, Color gold, Color plate, Color rim)
        {
            p.BeginPath();
            p.Arc(c, PlateR + PlateRim, 0f, 360f);
            p.fillColor = WithAlpha(rim, ChevronAlpha);
            p.Fill();
            p.BeginPath();
            p.Arc(c, PlateR, 0f, 360f);
            p.fillColor = WithAlpha(plate, ChevronAlpha);
            p.Fill();
            var outline = WithAlpha(plate, ChevronAlpha);
            float h = ChevronPt * 0.5f, d = ChevronPt * 0.28f;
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
