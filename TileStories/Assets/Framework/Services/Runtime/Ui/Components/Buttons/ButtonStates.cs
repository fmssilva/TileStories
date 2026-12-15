using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Shows a button's state on its face: the state classes, the gold halo when lit, the strong role tone when selected.
    // The App tab's button states on a part (ButtonStateRule; AT-25, AT-32): one helper every button that can be lit or selected uses
    // (TsButton, TsIconButton, the navigation bar's lit item):
    //   - block--cta (a touch bigger, raised: Buttons.uss) and the TsHalo inside the face (painted outside it only);
    //   - block--strong: the accent face (Buttons.uss), or, when the look's hues are on (the Button colours knob: Soft or Bold) and the
    //     part has a role, its role's strong tone (ButtonStateRule.StrongOf) on the face (Premium: the face's ground; Playful: the hand
    //     frame's face), its words and icon the ink that reads on it; Premium with hues on paints a Normal role face the light tone.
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

        // The computed face of a role button in its state (or none: the USS face); again whenever the look resolves
        public static void Paint(VisualElement root, VisualElement face, ButtonStateRule.State state, string role, VisualElement[] inks)
        {
            Color? colour = null;
            Color ink = default;
            bool drawn = false;
            if (ThemeController.TryResolverFor(root, out var theme)) drawn = !theme.TryNumber(GlassRule.Opacity, out _);
            if (!string.IsNullOrEmpty(role) && theme != null)
            {
                Color? lip = theme.TryColour("--ts-role-" + role + "-lip", out var l) ? l : (Color?)null;
                colour = ButtonStateRule.Face(state, ButtonStateRule.HueOf(role, lip), HuesOn(root), ButtonStateRule.Carries(lip));
                if (colour.HasValue && ButtonStateRule.Strong(state))
                {
                    theme.TryColour("--ts-ink", out var a);
                    theme.TryColour("--ts-bg", out var b);
                    bool aDark = ButtonStateRule.Luminance(a) < ButtonStateRule.Luminance(b);
                    ink = ButtonStateRule.OnStrong(colour.Value, aDark ? a : b, aDark ? b : a);
                }
            }
            // - a look that draws no glass draws its parts with the hand frame (Playful): the strong tone is the frame's face
            var frame = face.Q<TsRoughFrame>("frame");
            if (frame != null) frame.FaceOverride = drawn ? colour : null;
            face.style.backgroundColor = colour.HasValue && !drawn ? colour.Value : new StyleColor(StyleKeyword.Null);
            bool inked = colour.HasValue && ButtonStateRule.Strong(state);
            foreach (var e in inks)
                if (e != null) e.style.color = inked ? ink : new StyleColor(StyleKeyword.Null);
        }

        // Paint `show` again whenever the part joins a panel or the app's mode changes (a part's own custom style may never resolve)
        public static void Hook(VisualElement root, System.Action show)
        {
            void Mode() => show();
            root.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Mode; ThemeController.ModeChanged += Mode; show(); });
            root.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Mode);
        }

        // The look's hues are on: the Button colours knob on Soft or Bold (a root above carries ts-buttons-soft or ts-buttons-bold)
        public static bool HuesOn(VisualElement from)
        {
            for (var e = from; e != null; e = e.parent)
                if (e.ClassListContains("ts-buttons-soft") || e.ClassListContains("ts-buttons-bold")) return true;
            return false;
        }
    }
}
