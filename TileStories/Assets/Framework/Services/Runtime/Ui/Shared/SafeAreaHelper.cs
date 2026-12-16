using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Applies safe-area insets to the root VisualElement of a UI Toolkit panel.
    // UI Toolkit panels are screen-overlay / screen-space; on notched devices the
    // OS safe-area excludes the notch, so root padding must follow Screen.safeArea.
    // Screen.safeArea is bottom-left-origin in screen pixels; UI Toolkit is top-left,
    // hence the origin inversion in ComputePadding (Unity docs, Screen.safeArea).
    // Pure math is exposed via ComputePadding so it is Tier-0 editable without a device.
    public static class SafeAreaHelper
    {
        // Convert a bottom-left-origin safeArea into a top-left-origin UI Toolkit padding.
        // Bottom offset (safeArea.y) becomes top padding; top inset (screenH - (y+h)) becomes
        // bottom padding. This is the origin inversion the comment above warns about.
        public static SafeInsets ComputePadding(Rect safeArea, Vector2 screenSize)
        {
            float left = safeArea.x;
            float right = screenSize.x - (safeArea.x + safeArea.width);
            // bottom-left origin (safeArea.y) -> UI Toolkit top padding
            float top = screenSize.y - (safeArea.y + safeArea.height);
            float bottom = safeArea.y;
            // Clamp away float noise from fractional insets.
            return new SafeInsets(
                Mathf.Max(0f, top),
                Mathf.Max(0f, right),
                Mathf.Max(0f, bottom),
                Mathf.Max(0f, left));
        }

        // Current device safe-area padding (reads Screen live).
        public static SafeInsets GetCurrent()
        {
            return ComputePadding(Screen.safeArea, new Vector2(Screen.width, Screen.height));
        }

        // Keep an absolutely positioned UI root inside the device's safe area (notch, home indicator): the
        // root's own left/top/right/bottom offsets take the insets, converted from screen pixels to panel units
        // (the panel scales to its reference size). Parent padding would not move absolutely positioned
        // children. Call it from the root's GeometryChangedEvent; it writes only a changed value.
        public static void ApplyAsOffsets(VisualElement root)
        {
            if (root?.panel == null) return;
            var insets = PanelInsets(root);
            SetOffset(root.style.left, insets.Left, v => root.style.left = v);
            SetOffset(root.style.top, insets.Top, v => root.style.top = v);
            SetOffset(root.style.right, insets.Right, v => root.style.right = v);
            SetOffset(root.style.bottom, insets.Bottom, v => root.style.bottom = v);
        }

        // The device's safe-area insets in the panel's units of `root` (zero before it is on a panel)
        public static SafeInsets PanelInsets(VisualElement root)
        {
            if (root?.panel == null) return default;
            var insets = GetCurrent();
            float scale = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(1000f, 0f)).x
                        - RuntimePanelUtils.ScreenToPanel(root.panel, Vector2.zero).x;
            scale = scale > 0f ? scale / 1000f : 1f;
            return new SafeInsets(insets.Top * scale, insets.Right * scale, insets.Bottom * scale, insets.Left * scale);
        }

        // - write only a changed value: a style write inside GeometryChanged would otherwise loop
        private static void SetOffset(StyleLength current, float value, Action<StyleLength> set)
        {
            if (current.keyword == StyleKeyword.Undefined && Mathf.Approximately(current.value.value, value)) return;
            set(value);
        }

        // Pad the root element of a UIDocument panel once at init; idempotent re-apply is fine.
        public static void ApplyToRoot(VisualElement root)
        {
            if (root == null) return;
            SafeInsets p = GetCurrent();
            root.style.paddingLeft = new Length(p.Left, LengthUnit.Pixel);
            root.style.paddingTop = new Length(p.Top, LengthUnit.Pixel);
            root.style.paddingRight = new Length(p.Right, LengthUnit.Pixel);
            root.style.paddingBottom = new Length(p.Bottom, LengthUnit.Pixel);
        }
    }
}
