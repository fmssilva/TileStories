using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Shows a button's state on its face: the state classes, the gold halo when lit, the strong role tone when selected.
    // The App tab's button states on a part (ButtonStateRule; AT-25, AT-32): one helper every button that can be lit or selected uses
    // (TsButton, TsIconButton, the navigation bar's lit item); a role's strong tone in the element's look (Playful: the hand frame's face).
    public static class ButtonStates
    {
        public static void Show(VisualElement root, string block, VisualElement face, ButtonStateRule.State state, string role, string haloShape, params VisualElement[] inks)
        {
            bool lit = ButtonStateRule.Lit(state), strong = ButtonStateRule.Strong(state);
            root.EnableInClassList(block + "--cta", lit);
            root.EnableInClassList(block + "--strong", strong);
            var halo = face.Query<TsHalo>(className: TsHalo.Block).Where(h => !h.Soft).First();
            if (lit && halo == null) face.Insert(0, halo = new TsHalo());
            if (!lit) halo?.RemoveFromHierarchy();
            if (halo != null) halo.Shape = haloShape;
            Paint(root, face, state, role, inks);
        }

        public static void Paint(VisualElement root, VisualElement face, ButtonStateRule.State state, string role, VisualElement[] inks)
        {
            Color? colour = null;
            Color ink = default;
            bool drawn = ThemeController.IsPlayful(root);
            ThemeController.TryResolverFor(root, out var theme);
            if (!string.IsNullOrEmpty(role) && theme != null)
            {
                Color? lip = theme.TryColour("--ts-role-" + role + "-lip", out var l) ? l : (Color?)null;
                Vector2? tone = theme.TryNumber("--ts-state-strong-saturation", out float sat) && theme.TryNumber("--ts-state-strong-lightness", out float lig) ? new Vector2(sat, lig) : (Vector2?)null;
                colour = ButtonStateRule.Face(state, ButtonStateRule.HueOf(role, lip), HuesOn(root), ButtonStateRule.Carries(lip), tone);
                if (colour.HasValue && ButtonStateRule.Strong(state))
                {
                    theme.TryColour("--ts-ink", out var a);
                    theme.TryColour("--ts-bg", out var b);
                    bool aDark = ButtonStateRule.Luminance(a) < ButtonStateRule.Luminance(b);
                    ink = ButtonStateRule.OnStrong(colour.Value, aDark ? a : b, aDark ? b : a);
                }
            }
            var frame = face.Q<TsRoughFrame>("frame");
            if (frame != null) frame.FaceOverride = drawn ? colour : null;
            KitPaint.Face(face, colour.HasValue && !drawn ? colour.Value : KitPaint.Sheet);
            bool inked = colour.HasValue && ButtonStateRule.Strong(state);
            foreach (var e in inks)
                if (e != null) KitPaint.Ink(e, inked ? ink : KitPaint.Sheet);
        }

        public static void Hook(VisualElement root, System.Action show)
        {
            void Mode() => show();
            root.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Mode; ThemeController.ModeChanged += Mode; show(); });
            root.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Mode);
        }

        public static bool HuesOn(VisualElement from)
        {
            for (var e = from; e != null; e = e.parent)
                if (e.ClassListContains("ts-buttons-soft") || e.ClassListContains("ts-buttons-bold")) return true;
            return false;
        }
    }
}
