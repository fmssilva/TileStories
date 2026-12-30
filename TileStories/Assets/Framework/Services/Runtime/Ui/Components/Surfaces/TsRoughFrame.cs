// Playful's hand-drawn part, painted past its box.
// HandShapeRule's drawing of the --hand* spec its USS sets (the Lab's frames.js contract; the one glass face = --hand-face the glass tint, --hand-face-alpha the glass's opacity); on a level-1 surface its volume sets Brush instead (LineRule's weight; Gold fills it with the CTA gradient), and the spec is the surface's own shape in the brush's tokens.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsRoughFrame : VisualElement
    {
        public const string Block = "ts-rough-frame";
        public static readonly string[] Sides = { "bottom", "top", "left", "right" };
        private static float TallPill => KitTheme.Number("--ts-hand-tall-pill");
        private static float TailHalfShare => KitTheme.Number("--ts-hand-tail-half-share");

        private static readonly CustomStyleProperty<string> ShapeProperty = new("--hand");
        private static readonly CustomStyleProperty<Color> FaceProperty = new("--hand-face");
        private static readonly CustomStyleProperty<float> FaceAlphaProperty = new("--hand-face-alpha");
        private static readonly CustomStyleProperty<Color> InkProperty = new("--hand-ink");
        private static readonly CustomStyleProperty<Color> LipColProperty = new("--hand-lip-col");
        private static readonly CustomStyleProperty<Color> RingProperty = new("--hand-ring");
        private static readonly CustomStyleProperty<string> LipProperty = new("--hand-lip");
        private static readonly CustomStyleProperty<string> LipXProperty = new("--hand-lip-x");
        private static readonly CustomStyleProperty<string> RadiusProperty = new("--hand-r");
        private static readonly CustomStyleProperty<string> WeightProperty = new("--hand-weight");
        private static readonly CustomStyleProperty<float> BreaksProperty = new("--hand-breaks");
        private static readonly CustomStyleProperty<string> VolumeProperty = new("--hand-volume");
        private static readonly CustomStyleProperty<string> ShineProperty = new("--hand-shine");
        private static readonly CustomStyleProperty<string> OpenProperty = new("--hand-open");
        private static readonly CustomStyleProperty<string> InkSwapProperty = new("--hand-ink-swap");
        private static readonly CustomStyleProperty<string> WobbleProperty = new("--hand-wobble");
        private static readonly CustomStyleProperty<Color> ShineColProperty = new("--hand-shine-col");
        private static readonly CustomStyleProperty<string> OuterProperty = new("--hand-outer");

        private struct Contract
        {
            public string Shape, Lip, LipX, Radius, Volume, Shine, Open, InkSwap, Wobble, Outer;
            public Color Face, Ink, LipCol, Ring, ShineCol;
            public bool HasInk, HasLipCol, HasShineCol;
            public string Weight;
            public float Breaks;
            public bool HasBreaks;
        }

        private Contract _c;
        private int _seed = -1;
        private float _tailAt = -1f, _tail = 12f;
        private string _tailSide = "bottom";
        private string _key;
        private HandGeometry _geo;
        private double[] _edge;
        private float _edgeStep = 2f;
        private char _edgeSide = 't';
        private string _edgeKey = "";

        public int BuildCount { get; private set; }
        public HandSpec Spec { get; private set; }
        public HandShape Shape { get; private set; }
        private float _cometAt = -1f;
        private Vector2 _shift;
        public TsComet Comet { get; private set; }
        public float CometAt { get => _cometAt; set { _cometAt = value; FeedComet(); } }

        public TsRoughFrame()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<GeometryChangedEvent>(_ => Refresh());
            RegisterCallback<CustomStyleResolvedEvent>(e => { _c = Read(e.customStyle); Refresh(); });
        }

        [UxmlAttribute] public int Seed { get => _seed; set { _seed = value; Refresh(); } }

        public HandWeight? Brush { get => _brush; set { if (_brush == value) return; _brush = value; Refresh(); } }
        private HandWeight? _brush;
        public Color? FaceOverride { get => _faceOverride; set { if (_faceOverride == value) return; _faceOverride = value; Refresh(); } }
        private Color? _faceOverride;
        // whether this frame paints a face (its --hand-face or override is not clear): a glass part inside it is its effect only (TsVolume.OnGlass)
        public bool PaintsFace => (_faceOverride ?? _c.Face).a > 0f;

        // A glass hand face (the glass tint) inside another glass draws no face: the part is its line and effect over the parent's glass
        // (U-KIT-LAYERS W3: a list in a panel, a panel in a panel), the same test as its volume (TsVolume.InsideGlass).
        private bool GlassOnGlass(ThemeResolver theme)
        {
            var f = _faceOverride ?? _c.Face;
            if (f.a <= 0f || !theme.TryColour(SurfaceRule.GlassTint, out var g)) return false;
            if (Mathf.Abs(f.r - g.r) + Mathf.Abs(f.g - g.g) + Mathf.Abs(f.b - g.b) > 0.01f) return false;
            return TsVolume.InsideGlass(parent);
        }
        [UxmlAttribute] public float TailAt { get => _tailAt; set { _tailAt = value; Refresh(); } }
        [UxmlAttribute] public float Tail { get => _tail; set { _tail = Mathf.Max(0f, value); Refresh(); } }
        [UxmlAttribute] public string TailSide { get => _tailSide; set { _tailSide = Array.IndexOf(Sides, value) >= 0 ? value : "bottom"; Refresh(); } }

        public void SetEdge(float[] offsets, float step, char side)
        {
            var key = new System.Text.StringBuilder();
            bool any = false;
            if (offsets != null) foreach (float o in offsets) { any |= Mathf.Abs(o) > 0.05f; key.Append(Mathf.RoundToInt(o * 4f)).Append(','); }
            _edge = any ? System.Array.ConvertAll(offsets, o => (double)o) : null;
            _edgeStep = step;
            _edgeSide = side == 'b' ? 'b' : 't';
            _edgeKey = any ? step + ":" + key : "";
            Refresh();
        }

        public Rect BodyRect()
        {
            var r = contentRect;
            if (_tailAt < 0f) return r;
            float l = _tailSide == "left" ? _tail : 0f, t = _tailSide == "top" ? _tail : 0f;
            float rr = _tailSide == "right" ? _tail : 0f, b = _tailSide == "bottom" ? _tail : 0f;
            return new Rect(r.x + l, r.y + t, r.width - l - rr, r.height - t - b);
        }

        private static Contract Read(ICustomStyle s)
        {
            var c = new Contract();
            s.TryGetValue(ShapeProperty, out c.Shape);
            s.TryGetValue(FaceProperty, out c.Face);
            if (s.TryGetValue(FaceAlphaProperty, out float faceAlpha)) c.Face.a *= faceAlpha;
            c.HasInk = s.TryGetValue(InkProperty, out c.Ink);
            c.HasLipCol = s.TryGetValue(LipColProperty, out c.LipCol);
            s.TryGetValue(RingProperty, out c.Ring);
            s.TryGetValue(LipProperty, out c.Lip);
            s.TryGetValue(LipXProperty, out c.LipX);
            s.TryGetValue(RadiusProperty, out c.Radius);
            s.TryGetValue(WeightProperty, out c.Weight);
            c.HasBreaks = s.TryGetValue(BreaksProperty, out c.Breaks);
            s.TryGetValue(VolumeProperty, out c.Volume);
            s.TryGetValue(ShineProperty, out c.Shine);
            s.TryGetValue(OpenProperty, out c.Open);
            s.TryGetValue(InkSwapProperty, out c.InkSwap);
            s.TryGetValue(WobbleProperty, out c.Wobble);
            c.HasShineCol = s.TryGetValue(ShineColProperty, out c.ShineCol);
            s.TryGetValue(OuterProperty, out c.Outer);
            return c;
        }

        private void Refresh()
        {
            var spec = BuildSpec(out var shift);
            string key = spec == null ? null : spec.Key() + shift;
            if (key == _key) return;
            _key = key;
            Spec = spec;
            _shift = shift;
            _geo = spec == null ? null : HandShapeRule.Build(spec);
            FeedComet();
            if (_geo != null)
            {
                BuildCount++;
                foreach (var poly in _geo.Polys) for (int i = 0; i < poly.Points.Length; i++) poly.Points[i] += shift;
            }
            Shape = _brush != null ? HandShape.Of(spec) : null;
            if (parent != null) foreach (var part in parent.hierarchy.Children()) if (part is TsVolume or TsGlint) part.MarkDirtyRepaint();
            MarkDirtyRepaint();
        }

        private void FeedComet()
        {
            if (_cometAt < 0f || Spec == null)
            {
                Comet?.RemoveFromHierarchy();
                Comet = null;
                return;
            }
            if (Comet == null) Add(Comet = new TsComet { name = "hand-comet" });
            Comet.Clear();
            var line = HandShapeRule.Centre(Spec);
            Comet.Length = (float)line.Per * CometRule.TailShare;
            float head = Mathf.Repeat(_cometAt, 1f), tail = head - CometRule.TailShare;
            var along = new System.Collections.Generic.List<(float u, Vector2 p)>();
            foreach (var c in line.C)
            {
                float u = (float)c[4];
                if (u > head) u -= 1f;
                if (u >= tail) along.Add((u, new Vector2((float)c[0], (float)c[1]) + _shift));
            }
            along.Sort((x, y) => x.u.CompareTo(y.u));
            foreach (var (_, p) in along) Comet.Add(p);
        }

        private HandSpec BuildSpec(out Vector2 shift)
        {
            shift = Vector2.zero;
            if (_brush is { } weight) return BrushSpec(weight);
            string shape = Clean(_c.Shape);
            float w = layout.width, h = layout.height;
            if (shape == "" || shape == "none" || float.IsNaN(w) || w < 1f || h < 1f) return null;
            if (parent != null)
            {
                var b = parent.resolvedStyle;
                shift = new Vector2(-b.borderLeftWidth, -b.borderTopWidth);
                w += b.borderLeftWidth + b.borderRightWidth;
                h += b.borderTopWidth + b.borderBottomWidth;
            }
            if (!ThemeController.TryResolverFor(this, out var theme)) return null;
            var kind = shape switch { "pill" => HandShapeKind.Pill, "circle" => HandShapeKind.Circle, "balloon" => HandShapeKind.Balloon, "hill" => HandShapeKind.Hill, "brush" => HandShapeKind.Brush, "line" => HandShapeKind.Line, _ => HandShapeKind.Box };
            float radius = Px(theme, _c.Radius);
            if (kind == HandShapeKind.Pill && h > TallPill) { kind = HandShapeKind.Box; radius = Px(theme, "--ts-radius-xl"); }
            var line = HandLine.For(ThemeController.AssetFor(this));
            float wobble = Px(theme, "--ts-wobble");
            if (theme.TryNumber("--ts-hand-amp", out float amp)) wobble = amp;
            if (Clean(_c.Wobble) != "") wobble = Mathf.Min(wobble, Px(theme, _c.Wobble));
            var spec = new HandSpec
            {
                Shape = kind, W = w, H = h, R = radius, Seed = _seed >= 0 ? _seed : AutoSeed(),
                Lw = Px(theme, WeightToken(_c.Weight)), Breaks = _c.HasBreaks ? _c.Breaks : 0,
                Amp = Mathf.Min(wobble, (kind == HandShapeKind.Line ? w : Mathf.Min(w, h)) * 0.06f), Lip = Px(theme, _c.Lip), LipDx = Px(theme, _c.LipX),
                Face = GlassOnGlass(theme) ? Colour(theme, "--ts-clear") : _faceOverride ?? _c.Face, Ink = _c.HasInk ? _c.Ink : Colour(theme, LineRule.HandInk),
                InkAlt = Clean(_c.InkSwap) == "off" ? System.Array.Empty<Color>() : new[] { Colour(theme, LineRule.HandInk), Colour(theme, "--ts-shadow-hard"), Colour(theme, "--ts-ink"), Colour(theme, "--ts-sheet-open") },
                Ground = Colour(theme, "--ts-bg"),
                LipCol = _c.HasLipCol ? _c.LipCol : Colour(theme, "--ts-shadow-hard"),
                Shine = (line.volume || kind == HandShapeKind.Balloon) && Clean(_c.Shine) == "corner" ? (_c.HasShineCol ? _c.ShineCol : Colour(theme, "--ts-shine")) : default,
                Volume = line.volume && Clean(_c.Volume) == "on", Radial = Clean(_c.Volume) == "radial", Ring = _c.Ring, RingGap = Px(theme, "--ts-focus-gap"),
                OpenBottom = Clean(_c.Open) == "b", ShineCorner = Clean(_c.Shine) == "corner",
                Edge = _edge, EdgeStep = _edgeStep, EdgeSide = _edgeSide, EdgeKey = _edgeKey,
            };
            spec.Lo = Num(theme, "--ts-hand-lo", spec.Lo);
            spec.RadialRim = Num(theme, RadialRimToken, 0f);
            spec.RadialLight = Num(theme, RadialLightToken, 0f);
            spec.Hi = Num(theme, "--ts-hand-hi", spec.Hi);
            spec.Pen = Pen(theme);
            if (spec.Pen != null && kind != HandShapeKind.Line) spec.Amp = amp * Mathf.Clamp(Mathf.Min(w, h) / 110f, 0.35f, 1f);
            if (Clean(_c.Outer) != "")
            {
                float inset = Mathf.Max(0f, (float)spec.Lw * 0.5f + (float)spec.Amp - Px(theme, _c.Outer));
                inset = Mathf.Min(inset, Mathf.Min(w, h) * 0.25f);
                spec.W -= 2f * inset;
                spec.H -= 2f * inset;
                shift += new Vector2(inset, inset);
            }
            if (_tailAt >= 0f)
            {
                char side = _tailSide[0];
                float len = side == 't' || side == 'b' ? w : h;
                spec.Tail = new HandTail { Side = side, Pos = _tailAt * len, Depth = _tail, Half = _tail * TailHalfShare, Inside = true };
                spec.R = Mathf.Min((float)spec.R, Mathf.Max(0f, (len - 4.4f * _tail * TailHalfShare) / 2f));
            }
            return spec;
        }

        private HandSpec BrushSpec(HandWeight weight)
        {
            float w = layout.width, h = layout.height;
            if (weight == HandWeight.None || float.IsNaN(w) || w < 1f || h < 1f || parent == null) return null;
            if (!ThemeController.TryResolverFor(this, out var theme)) return null;
            var pen = Pen(theme);
            if (pen == null || !pen.Brush) return null;
            var gold = weight == HandWeight.Gold ? Gold(theme) : null;
            return new HandSpec
            {
                Shape = HandShapeKind.Box, W = w, H = h, R = parent.resolvedStyle.borderTopLeftRadius, Seed = _seed >= 0 ? _seed : AutoSeed(),
                Lw = Px(theme, LineRule.HandWidthToken(weight, w)), Ink = gold != null ? gold.Evaluate(0.5f) : Colour(theme, LineRule.HandInkToken(weight)), Pen = pen,
                Shade = gold, Ring = _c.Ring, RingGap = Px(theme, "--ts-focus-gap"),
                Edge = _edge, EdgeStep = _edgeStep, EdgeSide = _edgeSide, EdgeKey = _edgeKey,
            };
        }

        public const string SeedSkip = "ts-seed-skip";

        private int AutoSeed()
        {
            var part = parent;
            if (part == null) return 0;
            int at = part.parent?.IndexOf(part) ?? 0;
            int skipped = 0;
            for (int i = 0; i < at; i++) if (part.parent[i].ClassListContains(SeedSkip)) skipped++;
            at -= skipped;
            foreach (string c in part.GetClasses()) return Math.Max(0, at) + c.Length % 7;
            return Math.Max(0, at);
        }

        private static string Clean(string v) => (v ?? "").Trim().Trim('"');

        public const string CtaLineToken = "--ts-line-cta-ink";

        public const string HandBold = "--ts-line-hand-bold";
        public const string RadialRimToken = "--ts-hand-radial-rim", RadialLightToken = "--ts-hand-radial-light";

        public static string WeightToken(string weight) => Clean(weight) switch { "bold" => HandBold, "cta" => LineRule.HandCta, "nested" => LineRule.HandFine, _ => LineRule.HandNormal };

        private static float Px(ThemeResolver theme, string v)
        {
            v = Clean(v);
            if (v == "") return 0f;
            if (v.StartsWith("--")) return theme.TryPixels(v, out float px) ? px : theme.TryNumber(v, out float n) ? n : 0f;
            return float.TryParse(v.Replace("px", ""), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float f) ? f : 0f;
        }

        private static double Num(ThemeResolver theme, string token, double fallback) => theme.TryNumber(token, out float v) ? v : fallback;

        private static HandPen Pen(ThemeResolver theme)
        {
            var pen = new HandPen();
            pen.CornerThin = Num(theme, "--ts-hand-corner-thin", pen.CornerThin);
            pen.Seam = Num(theme, "--ts-hand-seam", pen.Seam);
            pen.InkShare = Num(theme, "--ts-hand-ink-share", pen.InkShare);
            pen.Swell = Num(theme, "--ts-hand-swell", pen.Swell);
            if (theme.TryNumber(LineRule.HandTaper, out float taper))
            {
                pen.Brush = true;
                pen.Taper = taper;
                pen.Wobble = Px(theme, LineRule.HandWobble);
                pen.WidthSlow = Num(theme, LineRule.HandWidthSlow, 0);
                pen.WidthFast = Num(theme, LineRule.HandWidthFast, 0);
                pen.TaperFloor = Num(theme, LineRule.HandTaperFloor, 0);
                pen.Step = Px(theme, LineRule.HandStep);
                pen.Overshoot = Px(theme, LineRule.HandOvershoot);
                pen.Drift = Px(theme, LineRule.HandOvershootDrift);
                pen.Soft = Px(theme, LineRule.HandSoft);
                pen.ShapeWobble = Px(theme, LineRule.HandShapeWobble);
                pen.ShapeWaves = Num(theme, LineRule.HandShapeWaves, 0);
                pen.CornerJitter = Num(theme, LineRule.HandCornerJitter, 0);
            }
            return pen.Plain && pen.Swell == 1 ? null : pen;
        }

        private static Color Colour(ThemeResolver theme, string token) => theme.TryColour(token, out var c) ? c : default;

        private static Gradient Gold(ThemeResolver theme)
        {
            string t = LineRule.OutlineCta;
            if (!theme.TryColour(t + LineRule.Top, out var top) || !theme.TryColour(t + LineRule.Bottom, out var bottom)) return null;
            var keys = new List<GradientColorKey> { new(top, 0f), new(bottom, 1f) };
            if (theme.TryColour(t + LineRule.Mid, out var mid) && theme.TryNumber(t + LineRule.MidAt, out float at)) keys.Insert(1, new GradientColorKey(mid, at));
            var g = new Gradient();
            g.SetKeys(keys.ToArray(), new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }

        private void Draw(MeshGenerationContext mgc)
        {
            if (_geo == null) return;
            var p = mgc.painter2D;
            foreach (var poly in _geo.Polys)
            {
                if (poly.Points.Length < 2) continue;
                if (poly.Stroke > 0f) { Dashes(p, poly); continue; }
                p.fillColor = poly.Fill;
                if (poly.Shade != null) p.fillGradient = FillGradient.MakeLinearGradient(poly.Shade, new Vector2(0f, Top(poly, true)), new Vector2(0f, Top(poly, false)), AddressMode.Clamp);
                p.BeginPath();
                p.MoveTo(poly.Points[0]);
                for (int i = 1; i < poly.Points.Length; i++) p.LineTo(poly.Points[i]);
                p.ClosePath();
                p.Fill();
                if (poly.Shade != null) p.fillGradient = default;
            }
        }

        private static float Top(HandPoly poly, bool top)
        {
            float y = poly.Points[0].y;
            foreach (var pt in poly.Points) y = top ? Mathf.Min(y, pt.y) : Mathf.Max(y, pt.y);
            return y;
        }

        private static void Dashes(Painter2D p, HandPoly poly)
        {
            float on = KitTheme.Number("--ts-hand-dash-on"), off = KitTheme.Number("--ts-hand-dash-off");
            p.strokeColor = poly.Fill;
            p.lineWidth = poly.Stroke;
            float walked = 0f;
            var pts = poly.Points;
            p.BeginPath();
            for (int i = 0; i < pts.Length; i++)
            {
                Vector2 a = pts[i], b = pts[(i + 1) % pts.Length];
                float len = Vector2.Distance(a, b);
                for (float t = 0f; t < len;)
                {
                    float phase = walked % (on + off), step = Mathf.Min(len - t, phase < on ? on - phase : on + off - phase);
                    if (phase < on) { p.MoveTo(Vector2.Lerp(a, b, t / len)); p.LineTo(Vector2.Lerp(a, b, (t + step) / len)); }
                    t += step; walked += step;
                }
            }
            p.Stroke();
        }
    }

    public readonly struct HandLine
    {
        public readonly bool volume;

        private HandLine(bool volume) { this.volume = volume; }

        public static HandLine For(ThemeAsset theme)
        {
            ThemeMaterial balloon = null;
            if (theme != null) foreach (var m in theme.Materials) if (m.key == "balloon") balloon = m;
            string Opt(string k) { if (balloon != null) foreach (var o in balloon.options) if (o.key == k) return o.value; return ""; }
            return new HandLine(Opt("volume") != "off");
        }
    }
}
