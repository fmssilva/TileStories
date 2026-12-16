using UnityEngine;

namespace TileStories.Services
{
    // The App tab's «Show frame» (1.2.4; DC-173, DC-174, DC-196, DC-210) and the block's gold bar (DC-156, DC-221, LY2-16): pure shape,
    // zoom and timing numbers, in points. Clients (the card's picture, a 3D point, a wall target) hand a target; TsShowFrame draws it.
    public static class ShowFrameRule
    {
        // ---- the corners ----
        // Corner length = 28 % of the shorter side, kept to 12-26 pt; stroke 3 pt CTA gold over a 1 pt dark line
        public static float CornerShare => KitTheme.Number("--ts-show-frame-corner-share");
        public static float CornerMin => KitTheme.Number("--ts-show-frame-corner-min");
        public static float CornerMax => KitTheme.Number("--ts-show-frame-corner-max");
        public static float Stroke => KitTheme.Number("--ts-show-frame-stroke");
        public static float Under => KitTheme.Number("--ts-show-frame-under");
        // A point (no area): a 44 pt frame round it
        public static float PointSize => KitTheme.Number("--ts-show-frame-point");
        // Small: under a third of the picture on both sides, or the shorter side under 60 pt (~1 cm)
        public const float SmallShare = 1f / 3f, SmallMin = 60f;
        // Zoom: one factor so the detail fills 80 % of the picture, at most 4×
        public const float Fill = 0.8f, MaxZoom = 4f;

        // ---- the timing (s) ----
        public static float ZoomS => KitTheme.Number("--ts-duration-show-frame-zoom");
        public static float BackS => KitTheme.Number("--ts-duration-show-frame-back");
        public static float CloseAfterS => KitTheme.Number("--ts-duration-show-frame-close-after");
        public static float HoldS => KitTheme.Number("--ts-duration-show-frame-hold");
        public static float ReducedFadeS => KitTheme.Number("--ts-duration-show-frame-reduced-fade");
        // The soft close: drawn 32 pt, tapped 44 pt
        public const float CloseTarget = UIAccessibility.MinTapTarget;
        public static float CloseDrawn => KitTheme.Number("--ts-show-frame-close");

        public static float CornerLength(float w, float h) => Mathf.Clamp(CornerShare * Mathf.Min(w, h), CornerMin, CornerMax);

        // The 44 pt frame centred on a point
        public static Rect AroundPoint(Vector2 p) => new Rect(p.x - PointSize / 2f, p.y - PointSize / 2f, PointSize, PointSize);

        // Whether a detail (its size) is small inside its picture (its size): it zooms
        public static bool Small(Vector2 detail, Vector2 image) =>
            (detail.x < image.x * SmallShare && detail.y < image.y * SmallShare) || Mathf.Min(detail.x, detail.y) < SmallMin;

        // The one zoom factor (never deforms): min(0.8·W/w, 0.8·H/h, 4), at least 1
        public static float Factor(Vector2 detail, Vector2 image)
        {
            if (detail.x <= 0f || detail.y <= 0f) return MaxZoom;
            return Mathf.Max(1f, Mathf.Min(Fill * image.x / detail.x, Fill * image.y / detail.y, MaxZoom));
        }

        // The frame kept inside the screen band (moved in, shrunk only when it is larger than the band)
        public static Rect Fit(Rect frame, Rect band)
        {
            float w = Mathf.Min(frame.width, band.width), h = Mathf.Min(frame.height, band.height);
            float x = Mathf.Clamp(frame.x, band.xMin, band.xMax - w), y = Mathf.Clamp(frame.y, band.yMin, band.yMax - h);
            return new Rect(x, y, w, h);
        }

        // ---- the block's gold bar ----
        // 4 pt wide, 10 pt left of the block's box (LY2-16, LY2-21, LY2-25; the Lab's 6 pt before; 6 pt from the screen's edge); fades in 0.36 s, breathes 1 → 0.78 → 1 over
        // 1.8 s after 0.5 s (none with Reduce Motion or Calm); under 8 pt tall it is not drawn
        public const float BarMinLeft = 2f, BarMinHeight = 8f;
        public static float BarWidth => KitTheme.Number("--ts-show-bar-width");
        public static float BarGap => KitTheme.Number("--ts-show-bar-gap");
        public static float BarInset => KitTheme.Number("--ts-show-bar-inset");
        public static float BarFadeS => KitTheme.Number("--ts-duration-show-bar-fade");
        public static float BarBreathLow => KitTheme.Number("--ts-show-bar-breath-low");
        public static float BarBreathS => KitTheme.Number("--ts-duration-show-bar-breath");
        public static float BarBreathAfterS => KitTheme.Number("--ts-duration-show-bar-breath-after");

        // The bar beside `block`, clipped to the scroller (inset 4 pt) and under the card's top band; null when too short to draw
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
