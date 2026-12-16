using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The gold light round a lit part: a crisp ring and a soft halo (Premium), a thin rim, two gold glows and three sparks (Playful).
    // The App tab's CTA light (AT-25, AT-43; the OT5 board, design_review/ot5/src/inject4.js .ot3-cta / .ot3-sp, inject8.js X.halo /
    // X.drop): the wall's gold (--ts-wall-mark) round the part's own shape, a disc or a pill, painted only OUTSIDE it (even-odd bands),
    // so it may sit inside the part it lights; its strengths are GlowRule's for the look it sits under (glass or not, light or dark).
    // One owner: buttons, icon buttons and the navigation bar's lit item. Fills its parent; never takes a tap. Soft with a BandWidth: one
    // crisp band that wide instead of the blur (the open Field button's halo, AT-100).
    [UxmlElement]
    public partial class TsHalo : VisualElement
    {
        public const string Block = "ts-halo";
        public const string Disc = "disc", Pill = "pill", Box = "box", Balloon = "balloon";
        // The bands a soft glow is drawn in (a smooth fall-off at a few fills)
        private const int Bands = 7;
        // Playful's rim: a drop-shadow of 1.5 px blur round the part (the board's drop-shadow(0 0 1.5px rim))
        private static float RimPx => KitTheme.Number("--ts-halo-rim");
        private static float SparkEdgeAlpha => KitTheme.Number("--ts-halo-spark-edge-alpha");

        private string _shape = Disc;

        public TsHalo()
        {
            name = "halo";
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<AttachToPanelEvent>(_ => MarkDirtyRepaint());
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
        }

        // The shape it lights: a disc (an ellipse in its box), a pill, a box with Radius corners (a wall panel held, WP-102), or the balloon's
        // pear (HandShapeRule's, grown along its normals: a Full balloon lit or held, OT-112/116)
        [UxmlAttribute] public string Shape { get => _shape; set { _shape = value == Pill || value == Box || value == Balloon ? value : Disc; MarkDirtyRepaint(); } }
        [UxmlAttribute] public float Radius { get => _radius; set { _radius = Mathf.Max(0f, value); MarkDirtyRepaint(); } }
        private float _radius = 16f;

        // Playful's three gold ticks off the corner; a part that is a face of its own (the avatar button) draws its rim without them
        [UxmlAttribute] public bool Sparks { get => _sparks; set { _sparks = value; MarkDirtyRepaint(); } }
        private bool _sparks = true;

        // Live (DC-151): the comet is the focus, so the ring goes thin (half its width and light); Strength scales the soft glow (the
        // voice while the guide speaks, DC-153; 1 = the CTA's own)
        public bool Thin { get => _thin; set { if (_thin == value) return; _thin = value; MarkDirtyRepaint(); } }
        private bool _thin;
        public float Strength { get => _strength; set { value = Mathf.Max(0f, value); if (Mathf.Approximately(_strength, value)) return; _strength = value; MarkDirtyRepaint(); } }
        private float _strength = 1f;
        public static float ThinShare => KitTheme.Number("--ts-halo-thin-share");

        public bool Soft { get => _soft; set { if (_soft == value) return; _soft = value; MarkDirtyRepaint(); } }
        private bool _soft;
        public ChosenBlurRule.Blur SoftBlur { get; private set; }
        public Color? SoftColour { get => _softColour; set { if (_softColour == value) return; _softColour = value; MarkDirtyRepaint(); } }
        public float BandWidth { get => _bandWidth; set { value = Mathf.Max(0f, value); if (Mathf.Approximately(_bandWidth, value)) return; _bandWidth = value; MarkDirtyRepaint(); } }
        private float _bandWidth;
        private Color? _softColour;

        // What the last paint used (read by the tests): the gold, the look's glows, whether it drew sparks
        public Color Gold { get; private set; }
        public GlowRule.GlowLook Look { get; private set; }
        public bool Glass { get; private set; }
        public bool Dark { get; private set; }
        // Playful's rim (white in light: --ts-shine; cream in dark: the mode's light ink) and the sparks' edge (--ts-outline)
        private Color _rim, _edge;
        public int Paints { get; private set; }

        // The look the halo sits under: glass = the style draws glass, dark = the mode's ink is light
        public bool Resolve()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return false;
            Gold = theme.TryColour("--ts-wall-mark", out var g) ? g : Gold;
            Glass = theme.TryNumber(GlassRule.Opacity, out _);
            Dark = theme.TryColour("--ts-ink", out var ink) && ButtonStateRule.Luminance(ink) > 0.5f;
            Look = GlowRule.Of(theme);
            _rim = Dark ? (theme.TryColour("--ts-ink", out var cream) ? cream : Gold) : (theme.TryColour("--ts-shine", out var shine) ? shine : Gold);
            _edge = theme.TryColour("--ts-outline", out var outline) ? outline : Gold;
            return true;
        }

        private void Paint(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width <= 1f || r.height <= 1f || !Resolve()) return;
            var p = mgc.painter2D;
            if (_soft)
            {
                PaintSoft(p, r);
                return;
            }
            var g = Look;
            if (g.Rim)
            {
                // - a drop-shadow's blur radius reaches about twice as far, fading
                Glow(p, r, 0f, g.Drop2 * 2f, Mathf.Min(1f, g.Drop2A * _strength));
                Glow(p, r, 0f, g.Drop1 * 2f, Mathf.Min(1f, g.Drop1A * _strength));
                Band(p, r, 0f, RimPx, WithAlpha(_rim, g.RimA));
                if (_sparks) DrawSparks(p, r);
            }
            else
            {
                float thin = _thin ? ThinShare : 1f;
                Glow(p, r, g.HaloSpread, g.HaloBlur, Mathf.Min(1f, g.HaloA * _strength));
                if (g.HaloSpread > 0f) Band(p, r, 0f, g.HaloSpread, WithAlpha(Gold, g.HaloA * thin));
                Band(p, r, 0f, g.RingW * thin, WithAlpha(Gold, g.RingA * thin));
            }
            Paints++;
        }

        // A soft glow from `from` px out over `blur` px, its alpha falling smoothly to nothing
        private void Glow(Painter2D p, Rect r, float from, float blur, float alpha) => Glow(p, r, from, blur, alpha, Gold);

        private void Glow(Painter2D p, Rect r, float from, float blur, float alpha, Color c)
        {
            if (blur <= 0f || alpha <= 0f) return;
            for (int i = 0; i < Bands; i++)
            {
                float t0 = (float)i / Bands, t1 = (float)(i + 1) / Bands, fall = 1f - (t0 + t1) * 0.5f;
                Band(p, r, from + blur * t0, from + blur * t1, WithAlpha(c, alpha * fall * fall));
            }
        }

        private void PaintSoft(Painter2D p, Rect r)
        {
            SoftBlur = ThemeController.TryResolverFor(this, out var theme) ? ChosenBlurRule.Of(theme) : default;
            var host = parent;
            if (host == null) return;
            if (BandWidth > 0f)
            {
                Band(p, r, 0f, BandWidth, _softColour ?? host.resolvedStyle.backgroundColor);
                Paints++;
                return;
            }
            if (!SoftBlur.Draws) return;
            var shifted = new Rect(r.x, r.y + SoftBlur.Down, r.width, r.height);
            Glow(p, shifted, 0f, SoftBlur.Size * 2f, SoftBlur.Alpha, _softColour ?? host.resolvedStyle.backgroundColor);
            Paints++;
        }

        // The band between the shape grown by `inner` and by `outer` (px), filled even-odd: never over the shape itself
        private void Band(Painter2D p, Rect r, float inner, float outer, Color c)
        {
            if (outer <= inner || c.a <= 0f) return;
            p.BeginPath();
            Outline(p, r, outer);
            Outline(p, r, inner);
            p.fillColor = c;
            p.Fill(FillRule.OddEven);
        }

        private void Outline(Painter2D p, Rect r, float grow)
        {
            var g = new Rect(r.x - grow, r.y - grow, r.width + 2 * grow, r.height + 2 * grow);
            if (_shape == Box)
            {
                // - the corners grow with the shape (a band of even width round the box)
                float rad = Mathf.Min(_radius + grow, Mathf.Min(g.width, g.height) * 0.5f);
                p.MoveTo(new Vector2(g.xMin + rad, g.yMin));
                p.LineTo(new Vector2(g.xMax - rad, g.yMin));
                p.Arc(new Vector2(g.xMax - rad, g.yMin + rad), rad, -90f, 0f);
                p.LineTo(new Vector2(g.xMax, g.yMax - rad));
                p.Arc(new Vector2(g.xMax - rad, g.yMax - rad), rad, 0f, 90f);
                p.LineTo(new Vector2(g.xMin + rad, g.yMax));
                p.Arc(new Vector2(g.xMin + rad, g.yMax - rad), rad, 90f, 180f);
                p.LineTo(new Vector2(g.xMin, g.yMin + rad));
                p.Arc(new Vector2(g.xMin + rad, g.yMin + rad), rad, 180f, 270f);
                p.ClosePath();
                return;
            }
            if (_shape == Pill)
            {
                float rad = Mathf.Min(g.width, g.height) * 0.5f;
                p.MoveTo(new Vector2(g.xMin + rad, g.yMin));
                p.LineTo(new Vector2(g.xMax - rad, g.yMin));
                p.Arc(new Vector2(g.xMax - rad, g.center.y), rad, -90f, 90f);
                p.LineTo(new Vector2(g.xMin + rad, g.yMax));
                p.Arc(new Vector2(g.xMin + rad, g.center.y), rad, 90f, 270f);
                p.ClosePath();
                return;
            }
            if (_shape == Balloon)
            {
                var pear = HandShapeRule.BalloonOutline(r.width, r.height);
                int m = pear.Count;
                for (int i = 0; i < m; i++)
                {
                    // - each point pushed out along its corner's normal (the ring runs clockwise on the screen: the outward normal is (dy, -dx))
                    Vector2 a = pear[(i + m - 1) % m], b = pear[(i + 1) % m], d = (b - a).normalized;
                    var pt = new Vector2(r.x, r.y) + pear[i] + new Vector2(d.y, -d.x) * grow;
                    if (i == 0) p.MoveTo(pt); else p.LineTo(pt);
                }
                p.ClosePath();
                return;
            }
            const int n = 48;
            for (int i = 0; i < n; i++)
            {
                float a = 2f * Mathf.PI * i / n;
                var pt = new Vector2(g.center.x + g.width * 0.5f * Mathf.Cos(a), g.center.y + g.height * 0.5f * Mathf.Sin(a));
                if (i == 0) p.MoveTo(pt); else p.LineTo(pt);
            }
            p.ClosePath();
        }

        // Three short gold ticks off the top trailing corner with a thin ink edge (the board's .ot3-sp: 3 x 9, 9 x 3, 3 x 7 px)
        private void DrawSparks(Painter2D p, Rect r)
        {
            var o = new Vector2(r.xMax - r.width * 0.06f, r.yMin - r.height * 0.06f);
            float k = Mathf.Clamp(r.width / 46f, 0.6f, 1.4f);
            Vector2[] from = { new(-1f, -2f), new(4f, 3f), new(-6f, 1f) };
            Vector2[] to = { new(-1f, -10f), new(11f, -1f), new(-10f, -5f) };
            var edge = WithAlpha(_edge, SparkEdgeAlpha);
            for (int i = 0; i < 3; i++)
            {
                p.BeginPath();
                p.MoveTo(o + from[i] * k);
                p.LineTo(o + to[i] * k);
                p.lineCap = LineCap.Round;
                p.strokeColor = edge;
                p.lineWidth = KitTheme.Number("--ts-halo-spark-edge-width") * k;
                p.Stroke();
                p.strokeColor = WithAlpha(Gold, 1f);
                p.lineWidth = KitTheme.Number("--ts-halo-spark-width") * k;
                p.Stroke();
            }
        }

        private static Color WithAlpha(Color c, float a)
        {
            c.a = a;
            return c;
        }
    }
}
