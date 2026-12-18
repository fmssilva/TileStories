using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The CTA light round a lit part's shape, painted only outside it (even-odd bands): Premium ring + halo, Playful rim + two glows +
    // sparks (AT-25/43, the OT5 board); strengths are GlowRule's per look. Owners: buttons, icon buttons, the nav bar's lit item; never a
    // tap. BandWidth: one crisp band for the blur (AT-100). Halo colour --ts-cta-halo (U-CL C5). On a Live surface (the Guide's panels): the
    // gold glow alone, --ts-live-glow / --ts-live-glow-blur (AT-247).
    [UxmlElement]
    public partial class TsHalo : VisualElement
    {
        public const string Block = "ts-halo";
        public const string Disc = "disc", Pill = "pill", Box = "box", Balloon = "balloon";
        private const int Bands = 7;
        private static float RimPx => KitTheme.Number("--ts-halo-rim");
        private static float SparkEdgeAlpha => KitTheme.Number("--ts-halo-spark-edge-alpha");

        public const string HaloToken = "--ts-cta-halo";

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

        [UxmlAttribute] public string Shape { get => _shape; set { _shape = value == Pill || value == Box || value == Balloon ? value : Disc; MarkDirtyRepaint(); } }
        [UxmlAttribute] public float Radius { get => _radius; set { _radius = Mathf.Max(0f, value); MarkDirtyRepaint(); } }
        private float _radius = 16f;

        [UxmlAttribute] public bool Sparks { get => _sparks; set { _sparks = value; MarkDirtyRepaint(); } }
        private bool _sparks = true;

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

        public Color Gold { get; private set; }
        public Color HaloColour { get; private set; }
        public GlowRule.GlowLook Look { get; private set; }
        public bool Glass { get; private set; }
        public bool Dark { get; private set; }
        private Color _rim, _edge;
        public int Paints { get; private set; }

        public bool Resolve()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return false;
            Gold = theme.TryColour("--ts-wall-mark", out var g) ? g : Gold;
            HaloColour = theme.TryColour(HaloToken, out var h) ? h : Gold;
            Glass = theme.TryNumber(GlassRule.Opacity, out _);
            Dark = ThemeController.IsDark(this);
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
            // - a Live surface (the Guide's panels, AT-247 = V11): its own gold glow alone, no ring (the rim is its «live» volume); the
            //   guide's voice still swells it (Strength)
            if (parent != null && parent.ClassListContains(TsLight.LiveClass))
            {
                PaintLive(p, r);
                return;
            }
            if (_soft)
            {
                PaintSoft(p, r);
                return;
            }
            var g = Look;
            if (g.Rim)
            {
                Glow(p, r, 0f, g.Drop2 * 2f, Mathf.Min(1f, g.Drop2A * _strength));
                Glow(p, r, 0f, g.Drop1 * 2f, Mathf.Min(1f, g.Drop1A * _strength));
                Band(p, r, 0f, RimPx, WithAlpha(_rim, g.RimA));
                // - the rays on a disc alone (V11 mock: never on a glass button, AT-257 G-A 27)
                if (_sparks && _shape == Disc) DrawSparks(p, r);
            }
            else
            {
                float thin = _thin ? ThinShare : 1f;
                Glow(p, r, g.HaloSpread, g.HaloBlur, Mathf.Min(1f, g.HaloA * _strength));
                if (g.HaloSpread > 0f) Band(p, r, 0f, g.HaloSpread, WithAlpha(HaloColour, g.HaloA * thin));
                Band(p, r, 0f, g.RingW * thin, WithAlpha(Gold, g.RingA * thin));
            }
            Paints++;
        }

        public const string LiveGlowToken = "--ts-live-glow", LiveGlowBlurToken = "--ts-live-glow-blur";

        private void PaintLive(Painter2D p, Rect r)
        {
            if (!ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(LiveGlowToken, out var glow) || !theme.TryNumber(LiveGlowBlurToken, out float blur)) return;
            // - the mock's «0 0 blur -2px» shadow: half strength at the edge, a smooth Gaussian fall over the blur, in fine bands (no ring seams, G-A 5)
            float a0 = Mathf.Min(1f, glow.a * _strength);
            for (int i = 0; i < LiveBands; i++)
            {
                float t0 = (float)i / LiveBands, t1 = (float)(i + 1) / LiveBands, d = (t0 + t1) * 0.5f * blur;
                float fall = Mathf.Exp(-0.5f * Mathf.Pow((d + 2f) / (blur * 0.5f), 2f));
                Band(p, r, blur * t0, blur * t1, WithAlpha(glow, a0 * fall));
            }
            Paints++;
        }

        private const int LiveBands = 24;

        private void Glow(Painter2D p, Rect r, float from, float blur, float alpha) => Glow(p, r, from, blur, alpha, HaloColour);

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

        // The V11 mock's three short rays (its 22 pt box at the disc's upper right, 12 pt out and 14 pt up): one size on every disc, so they
        // never reach far over a neighbour (G-A 9/13/18); the dark edge only where its alpha is set
        private static readonly Vector2[] RayFrom = { new(-6f, 4f), new(1f, 5f), new(-7f, -3f) }, RayTo = { new(-2f, -6f), new(7f, -3f), new(-6f, -11f) };

        private void DrawSparks(Painter2D p, Rect r)
        {
            var o = new Vector2(r.xMax, r.yMin);
            var edge = WithAlpha(_edge, SparkEdgeAlpha);
            for (int i = 0; i < RayFrom.Length; i++)
            {
                p.BeginPath();
                p.MoveTo(o + RayFrom[i]);
                p.LineTo(o + RayTo[i]);
                p.lineCap = LineCap.Round;
                if (edge.a > 0f)
                {
                    p.strokeColor = edge;
                    p.lineWidth = KitTheme.Number("--ts-halo-spark-edge-width");
                    p.Stroke();
                }
                p.strokeColor = WithAlpha(Gold, 1f);
                p.lineWidth = KitTheme.Number("--ts-halo-spark-width");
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
