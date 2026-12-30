// The show frame's pure shape: corners, its entry run, the block's bar.
// 1.2.7 (DC-173, DC-174, DC-196, DC-210; H13): corners fly in from FlyFrom and click, one light runs the edge, then they breathe over a faint glow; Reduced = Still. Piece: the inks of a piece's frame in the world (frame A, U-WC2-7), the Premium light look's in all 4 looks: glass rim (chosen: gold), corner radius, raised shadow.
using UnityEngine;

namespace TileStories.Services
{
    public static class ShowFrameRule
    {
        public static float CornerShare => KitTheme.Number("--ts-cmp-show-frame-corner-share");
        public static float CornerMin => KitTheme.Number("--ts-cmp-show-frame-corner-min");
        public static float CornerMax => KitTheme.Number("--ts-cmp-show-frame-corner-max");
        public static float Stroke => KitTheme.Number("--ts-cmp-show-frame-stroke");
        public static float Under => KitTheme.Number("--ts-cmp-show-frame-under");
        public static float PointSize => KitTheme.Number("--ts-cmp-show-frame-point");
        public const float SmallShare = 1f / 3f, SmallMin = 60f;
        public const float Fill = 0.8f, MaxZoom = 4f;

        public static float ZoomS => KitTheme.Number("--ts-duration-show-frame-zoom");
        public static float BackS => KitTheme.Number("--ts-duration-show-frame-back");
        public static float CloseAfterS => KitTheme.Number("--ts-duration-show-frame-close-after");
        public static float HoldS => KitTheme.Number("--ts-duration-show-frame-hold");
        public static float ReducedFadeS => KitTheme.Number("--ts-duration-show-frame-reduced-fade");
        public const float CloseTarget = UIAccessibility.MinTapTarget;
        public static float CloseDrawn => KitTheme.Number("--ts-cmp-show-frame-close");

        public static float FlyS => KitTheme.Number("--ts-duration-show-frame-fly");
        public static float FlyFrom => KitTheme.Number("--ts-cmp-show-frame-fly-from");
        public static float RunS => KitTheme.Number("--ts-duration-show-frame-run");
        public static float RunLength => KitTheme.Number("--ts-cmp-show-frame-run");
        public static float BreathS => KitTheme.Number("--ts-duration-show-frame-breath");
        public static float BreathLow => KitTheme.Number("--ts-cmp-show-frame-breath-low");
        public static float Glow => KitTheme.Number("--ts-cmp-show-frame-glow");
        public static float GlowWidth => KitTheme.Number("--ts-cmp-show-frame-glow-width");
        public const string WallStrokeToken = "--ts-cmp-show-frame-wall-stroke", WallUnderToken = "--ts-cmp-show-frame-wall-under", WallGlowWidthToken = "--ts-cmp-show-frame-wall-glow-width";
        public static float WallStroke => KitTheme.Number(WallStrokeToken);
        public static float WallUnder => KitTheme.Number(WallUnderToken);
        public static float WallGlowWidth => KitTheme.Number(WallGlowWidthToken);
        public static float WallBreathLow => KitTheme.Number("--ts-cmp-show-frame-wall-breath-low");

        public static float WallBreath(float breath) => BreathLow >= 1f ? 1f : Mathf.Lerp(WallBreathLow, 1f, Mathf.InverseLerp(BreathLow, 1f, breath));
        public static float Settle => KitTheme.Number("--ts-cmp-show-frame-settle");
        public const float Click = 0.04f;

        public readonly struct PieceInks
        {
            public readonly Color Rim, Under, LineTop, LineBottom, Light, Head, Glow, Shadow;
            public readonly float LinePt, RadiusPt, ShadowY, ShadowBlur, GlowPt;

            public PieceInks(Color rim, Color under, Color lineTop, Color lineBottom, Color light, Color head, Color glow, float linePt, float radiusPt, Color shadow, float shadowY, float shadowBlur, float glowPt) =>
                (Rim, Under, LineTop, LineBottom, Light, Head, Glow, LinePt, RadiusPt, Shadow, ShadowY, ShadowBlur, GlowPt) = (rim, under, lineTop, lineBottom, light, head, glow, linePt, radiusPt, shadow, shadowY, shadowBlur, glowPt);
        }

        public const string PieceRadiusToken = "--ts-radius-s", PieceShadowToken = "--ts-shadow-raised", PieceRimChosenToken = "--ts-cmp-piece-frame-rim-gold";

        private static readonly string[] PieceStyle = { "style-glass" };

        public static PieceInks Piece(bool chosen)
        {
            var look = ThemeController.Load(ThemeController.DefaultThemeKey)?.ResolverFor("light", PieceStyle);
            Color Ink(string token) => look != null && look.TryColour(token, out var k) ? k : default;
            float Pt(string token) => look != null && (look.TryPixels(token, out float p) || look.TryNumber(token, out p)) ? p : 0f;
            var rim = Ink("--ts-surf-glass-tint");
            rim.a *= Pt("--ts-surf-glass-a");
            var white = Ink("--ts-line-outline-top");
            var gold = Ink("--ts-cta-gold");
            var glow = gold;
            glow.a *= Glow;
            var shade = default(Color);
            float y = 0f, blur = 0f;
            if (look != null && look.TryShadow(PieceShadowToken, out var s) && s.layers != null && s.layers.Count > 0)
            {
                var layer = s.layers[0];
                shade = string.IsNullOrEmpty(layer.colourRole) ? layer.colour : Ink(layer.colourRole);
                (y, blur) = (layer.y, layer.blur);
            }
            float radius = Pt(PieceRadiusToken);
            if (chosen)
            {
                var goldRim = gold;
                goldRim.a *= KitTheme.Number(PieceRimChosenToken);
                return new PieceInks(goldRim, Ink(UnderToken), Ink("--ts-line-outline-cta-top"), Ink("--ts-line-outline-cta-bottom"), gold, white, glow, Pt("--ts-line-outline-cta-width"), radius, shade, y, blur, GlowWidth);
            }
            return new PieceInks(rim, Ink(UnderToken), white, Ink("--ts-line-outline-bottom"), white, white, default, Pt("--ts-line-outline-width"), radius, shade, y, blur, GlowWidth);
        }

        private const string UnderToken = "--ts-frame-under";

        public readonly struct Phase
        {
            public readonly float Scale, Alpha, Run, Breath;

            public Phase(float scale, float alpha, float run, float breath)
            {
                Scale = scale;
                Alpha = alpha;
                Run = run;
                Breath = breath;
            }

            public bool Running => Run >= 0f;
            public static readonly Phase Still = new(1f, 1f, -1f, 1f);
        }

        public static Phase At(double age, bool still)
        {
            if (still || double.IsNaN(age)) return Phase.Still;
            float t = Mathf.Max(0f, (float)age), fly = FlyS, run = RunS;
            if (t < fly)
            {
                float u = t / fly;
                if (u < Settle)
                {
                    float k = u / Settle, e = 1f - (1f - k) * (1f - k) * (1f - k);
                    return new Phase(Mathf.Lerp(FlyFrom, 1f, e), k, -1f, 1f);
                }
                return new Phase(1f + Click * Mathf.Sin(Mathf.PI * (u - Settle) / (1f - Settle)), 1f, -1f, 1f);
            }
            t -= fly;
            if (t < run)
            {
                float u = t / run;
                return new Phase(1f, 1f, u * u * (3f - 2f * u), 1f);
            }
            t -= run;
            float wave = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * t / BreathS);
            return new Phase(1f, 1f, -1f, Mathf.Lerp(1f, BreathLow, wave));
        }

        public static float CornerLength(float w, float h) => Mathf.Clamp(CornerShare * Mathf.Min(w, h), CornerMin, CornerMax);

        public static float Perimeter(System.Collections.Generic.IReadOnlyList<Vector2> p)
        {
            float sum = 0f;
            for (int i = 0; i < 4; i++) sum += Vector2.Distance(p[i], p[(i + 1) % 4]);
            return sum;
        }

        public static Vector2 Along(System.Collections.Generic.IReadOnlyList<Vector2> p, float s)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 a = p[i], b = p[(i + 1) % 4];
                float side = Vector2.Distance(a, b);
                if (s <= side || i == 3) return side < 1e-4f ? a : Vector2.Lerp(a, b, Mathf.Clamp01(s / side));
                s -= side;
            }
            return p[0];
        }

        public static Vector2 RunSpan(float perimeter, float run)
        {
            float len = RunLength, head = Mathf.Lerp(0f, perimeter + len, run);
            return new Vector2(Mathf.Clamp(head - len, 0f, perimeter), Mathf.Clamp(head, 0f, perimeter));
        }

        public static float RunAlpha(float run) => run < 0f ? 0f : Mathf.Sin(Mathf.PI * Mathf.Clamp01(run));

        public static Rect AroundPoint(Vector2 p) => new Rect(p.x - PointSize / 2f, p.y - PointSize / 2f, PointSize, PointSize);

        public static bool Small(Vector2 detail, Vector2 image) =>
            (detail.x < image.x * SmallShare && detail.y < image.y * SmallShare) || Mathf.Min(detail.x, detail.y) < SmallMin;

        public static float Factor(Vector2 detail, Vector2 image)
        {
            if (detail.x <= 0f || detail.y <= 0f) return MaxZoom;
            return Mathf.Max(1f, Mathf.Min(Fill * image.x / detail.x, Fill * image.y / detail.y, MaxZoom));
        }

        public static Rect Fit(Rect frame, Rect band)
        {
            float w = Mathf.Min(frame.width, band.width), h = Mathf.Min(frame.height, band.height);
            float x = Mathf.Clamp(frame.x, band.xMin, band.xMax - w), y = Mathf.Clamp(frame.y, band.yMin, band.yMax - h);
            return new Rect(x, y, w, h);
        }

        public const float BarMinLeft = 2f, BarMinHeight = 8f;
        public static float BarWidth => KitTheme.Number("--ts-cmp-show-bar-width");
        public static float BarGap => KitTheme.Number("--ts-cmp-show-bar-gap");
        public static float BarInset => KitTheme.Number("--ts-cmp-show-bar-inset");
        public static float BarFadeS => KitTheme.Number("--ts-duration-show-bar-fade");
        public static float BarBreathLow => KitTheme.Number("--ts-cmp-show-bar-breath-low");
        public static float BarBreathS => KitTheme.Number("--ts-duration-show-bar-breath");
        public static float BarBreathAfterS => KitTheme.Number("--ts-duration-show-bar-breath-after");

        public static Rect? Bar(Rect block, float scrollerTop, float scrollerBottom, float bandBottom)
        {
            float left = Mathf.Max(BarMinLeft, block.xMin - BarGap - BarWidth);
            float top = Mathf.Max(block.yMin, Mathf.Max(scrollerTop + BarInset, bandBottom));
            float bottom = Mathf.Min(block.yMax, scrollerBottom - BarInset);
            if (bottom - top < BarMinHeight) return null;
            return new Rect(left, top, BarWidth, bottom - top);
        }
    }
}
