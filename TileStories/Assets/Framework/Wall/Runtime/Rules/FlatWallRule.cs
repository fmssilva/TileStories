// The flat wall's framing: extent, fit, pinch zoom, pan bounds
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    // The flat wall without AR (decision: the wall's one photo, its markers, panned and zoomed by touch; App > 1.3.4 > A phone without
    // AR = The flat wall). Pure, in the wall's frame (x right, y up, metres) and an orthographic camera's half height (its size):
    //   - Extent: the places' box, padded by Pad on each side, never smaller than MinSideM;
    //   - Fit: the size that shows the whole extent on a screen of this aspect (the farthest the visitor zooms out);
    //   - SizeAt: the app's one zoom (ARZoomState's factor: pinch, double tap, the zoom buttons) on the fit, never farther than it;
    //   - Clamp: the view's centre kept so the view stays on the extent (centred on an axis the view is wider than).
    public static class FlatWallRule
    {
        public const float Pad = 0.15f;
        public const float MinSideM = 0.5f;

        // The places' box in the wall frame, padded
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

        // The orthographic size that shows the whole extent at this aspect (width / height)
        public static float Fit(Rect extent, float aspect) =>
            Mathf.Max(extent.height / 2f, extent.width / (2f * Mathf.Max(0.01f, aspect)));

        // The size at the app's zoom factor (1 = the fit; the factor's own range is the wall's zoom settings)
        public static float SizeAt(float fit, float zoomFactor) => fit / Mathf.Max(1f, zoomFactor);

        // The view's centre kept on the extent
        public static Vector2 Clamp(Vector2 centre, float size, float aspect, Rect extent)
        {
            float halfW = size * aspect, halfH = size;
            return new Vector2(Axis(centre.x, halfW, extent.xMin, extent.xMax), Axis(centre.y, halfH, extent.yMin, extent.yMax));
        }

        private static float Axis(float c, float half, float min, float max) =>
            max - min <= 2 * half ? (min + max) / 2f : Mathf.Clamp(c, min + half, max - half);
    }
}
