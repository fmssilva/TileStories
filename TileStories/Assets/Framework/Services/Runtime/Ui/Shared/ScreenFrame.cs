using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The screen in the UI's points: its size and the step between the camera's pixels and the screen UI's points.
    // Every screen rule (ScreenBandRule, the wall panel's spot) reads the frame the screen UI lays out in: points from the top-left, the
    // same numbers as an element's worldBound, so an open control's rectangle and a panel's box compare as they are. A screen with no
    // screen-space UI document reads 1 point per pixel.
    public readonly struct ScreenFrame
    {
        public readonly double W;
        public readonly double H;
        public readonly double PtPerPx;
        public readonly double PxH;

        public ScreenFrame(double pxW, double pxH, double ptPerPx)
        {
            PtPerPx = ptPerPx > 0 ? ptPerPx : 1;
            PxH = pxH;
            W = pxW * PtPerPx;
            H = pxH * PtPerPx;
        }

        // A camera pixel (origin bottom-left) in points (origin top-left)
        public Vector2 ToPt(Vector2 px) => new((float)(px.x * PtPerPx), (float)((PxH - px.y) * PtPerPx));

        // A point (origin top-left) in camera pixels (origin bottom-left)
        public Vector2 ToPx(Vector2 pt) => new((float)(pt.x / PtPerPx), (float)(PxH - pt.y / PtPerPx));

        // A screen UI element's rectangle in the frame's points (its worldBound), or null while it is not on the screen: not in a panel,
        // hidden (display none or visibility hidden on it or above it), or of no size. The screen's owners register their rows with it.
        public static ScreenRect? RectOf(VisualElement el)
        {
            if (el == null || el.panel == null) return null;
            for (var e = el; e != null; e = e.hierarchy.parent)
                if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden) return null;
            var b = el.worldBound;
            if (float.IsNaN(b.width) || float.IsNaN(b.height) || b.width < 1f || b.height < 1f) return null;
            return new ScreenRect(b.x, b.y, b.width, b.height);
        }

        // The frame now: the camera's pixels and the first screen-space UI document's laid-out width
        public static ScreenFrame Of(Camera cam)
        {
            float pxW = cam != null ? cam.pixelWidth : Screen.width, pxH = cam != null ? cam.pixelHeight : Screen.height;
            double k = 1;
            foreach (var doc in Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                if (doc == null || doc.panelSettings == null || doc.panelSettings.renderMode != PanelRenderMode.ScreenSpaceOverlay) continue;
                var root = doc.rootVisualElement;
                float w = root != null && root.panel != null ? root.panel.visualTree.layout.width : 0f;
                if (w > 1f && !float.IsNaN(w)) { k = w / Mathf.Max(1f, pxW); break; }
            }
            return new ScreenFrame(pxW, pxH, k);
        }
    }
}
