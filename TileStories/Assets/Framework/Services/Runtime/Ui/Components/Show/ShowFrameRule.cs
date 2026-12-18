// The App tab's «Show frame» (1.2.4; DC-173, DC-174, DC-196, DC-210) and the block's gold bar (DC-156, DC-221, LY2-16): pure shape,
using UnityEngine;

namespace TileStories.Services
{
    public static class ShowFrameRule
    {
        public static float CornerShare => KitTheme.Number("--ts-show-frame-corner-share");
        public static float CornerMin => KitTheme.Number("--ts-show-frame-corner-min");
        public static float CornerMax => KitTheme.Number("--ts-show-frame-corner-max");
        public static float Stroke => KitTheme.Number("--ts-show-frame-stroke");
        public static float Under => KitTheme.Number("--ts-show-frame-under");
        public static float PointSize => KitTheme.Number("--ts-show-frame-point");
        public const float SmallShare = 1f / 3f, SmallMin = 60f;
        public const float Fill = 0.8f, MaxZoom = 4f;

        public static float ZoomS => KitTheme.Number("--ts-duration-show-frame-zoom");
        public static float BackS => KitTheme.Number("--ts-duration-show-frame-back");
        public static float CloseAfterS => KitTheme.Number("--ts-duration-show-frame-close-after");
        public static float HoldS => KitTheme.Number("--ts-duration-show-frame-hold");
        public static float ReducedFadeS => KitTheme.Number("--ts-duration-show-frame-reduced-fade");
        public const float CloseTarget = UIAccessibility.MinTapTarget;
        public static float CloseDrawn => KitTheme.Number("--ts-show-frame-close");

        public static float CornerLength(float w, float h) => Mathf.Clamp(CornerShare * Mathf.Min(w, h), CornerMin, CornerMax);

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
        public static float BarWidth => KitTheme.Number("--ts-show-bar-width");
        public static float BarGap => KitTheme.Number("--ts-show-bar-gap");
        public static float BarInset => KitTheme.Number("--ts-show-bar-inset");
        public static float BarFadeS => KitTheme.Number("--ts-duration-show-bar-fade");
        public static float BarBreathLow => KitTheme.Number("--ts-show-bar-breath-low");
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
