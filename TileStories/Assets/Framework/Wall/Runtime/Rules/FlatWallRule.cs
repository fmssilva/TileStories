// The flat wall's framing: extent, fit, pinch zoom, pan bounds
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    public static class FlatWallRule
    {
        public const float Pad = 0.15f;
        public const float MinSideM = 0.5f;
        public const float MaxZoom = 6f;

        public static Rect Extent(IEnumerable<Vector2> points)
        {
            bool any = false;
            float x0 = 0, y0 = 0, x1 = 0, y1 = 0;
            foreach (var p in points)
            {
                if (!any) { x0 = x1 = p.x; y0 = y1 = p.y; any = true; continue; }
                x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x);
                y0 = Mathf.Min(y0, p.y); y1 = Mathf.Max(y1, p.y);
            }
            var c = new Vector2((x0 + x1) / 2f, (y0 + y1) / 2f);
            float w = Mathf.Max(MinSideM, x1 - x0 + 2 * Pad), h = Mathf.Max(MinSideM, y1 - y0 + 2 * Pad);
            return new Rect(c.x - w / 2f, c.y - h / 2f, w, h);
        }

        public static float Fit(Rect extent, float aspect) =>
            Mathf.Max(extent.height / 2f, extent.width / (2f * Mathf.Max(0.01f, aspect)));

        public static float SizeAt(float fit, float zoomFactor) => fit / Mathf.Max(1f, zoomFactor);

        public static Vector2 Clamp(Vector2 centre, float size, float aspect, Rect extent)
        {
            float halfW = size * aspect, halfH = size;
            return new Vector2(Axis(centre.x, halfW, extent.xMin, extent.xMax), Axis(centre.y, halfH, extent.yMin, extent.yMax));
        }

        private static float Axis(float c, float half, float min, float max) =>
            max - min <= 2 * half ? (min + max) / 2f : Mathf.Clamp(c, min + half, max - half);
    }
}
