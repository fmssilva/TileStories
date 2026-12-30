// Shows a button's state on its face: classes, halo, strong tone.
// an element's face wears its state's pick (ButtonStateRule) through TsSurface, and its ink, instead of painting itself; a disc whose
// host is its surface (NoFace: the top bar's band) has no face at rest.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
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
                Color? lip = theme.TryColour("--ts-el-role-" + role + "-lip", out var l) ? l : (Color?)null;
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
            TsSurface.RoleFace(face, drawn ? null : colour);
            bool inked = colour.HasValue && ButtonStateRule.Strong(state);
            foreach (var e in inks)
                if (e != null) KitPaint.Ink(e, inked ? ink : KitPaint.Sheet);
        }

        public static void Mark(VisualElement root, string block, ButtonStateRule.State state)
        {
            root.EnableInClassList(block + "--cta", ButtonStateRule.Lit(state));
            root.EnableInClassList(block + "--strong", ButtonStateRule.Strong(state));
        }

        public static bool Wear(VisualElement root, VisualElement face, string token, string hue = null, string ink = null, LineMark more = LineMark.None, string size = "round", bool chosen = false)
        {
            if (!ThemeController.TryResolverFor(root, out var theme)) return false;
            var pick = ButtonStateRule.Pick(theme, token).With(more);
            TsSurface.Wear(face, chosen ? pick.Chosen() : pick, size, hue);
            TsSurface.Ink(root, ink);
            face.Query<TsHalo>(className: TsHalo.Block).Where(h => !h.Soft).ForEach(h => h.RemoveFromHierarchy());
            return true;
        }

        public static void WearDisc(VisualElement root, VisualElement face, ButtonStateRule.State state, bool light, string group, ButtonStateRule.ChevronLine? line, bool ring, string plain = null)
        {
            if (line is { } l)
            {
                Wear(root, face, ButtonStateRule.ChevronPick(l), null, ButtonStateRule.ChevronInk(l));
                return;
            }
            var disc = ButtonStateRule.DiscOf(root.enabledSelf, light, group, state);
            bool filled = disc is ButtonStateRule.DiscState.Chosen or ButtonStateRule.DiscState.CtaChosen or ButtonStateRule.DiscState.DisabledChosen;
            string ink = disc == ButtonStateRule.DiscState.Coloured ? group : filled ? (string.IsNullOrEmpty(group) ? TsSurface.AccentInk : group) : ring ? TsSurface.AccentInk : null;
            bool bare = disc == ButtonStateRule.DiscState.Normal || disc == ButtonStateRule.DiscState.Disabled || disc == ButtonStateRule.DiscState.Light;
            if (bare && plain == ButtonStateRule.NoFace)
            {
                TsSurface.Bare(face);
                TsSurface.Ink(root, ink);
                return;
            }
            Wear(root, face, plain != null && bare ? plain : ButtonStateRule.DiscPick[disc], group, ink, ring && !filled ? LineMark.Chosen : LineMark.None);
        }

        public static void Hook(VisualElement root, System.Action show)
        {
            void Mode() => show();
            root.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                ThemeController.ModeChanged -= Mode; ThemeController.ModeChanged += Mode;
                Restyled -= Mode; Restyled += Mode;
                show();
            });
            root.RegisterCallback<DetachFromPanelEvent>(_ => { ThemeController.ModeChanged -= Mode; Restyled -= Mode; });
        }

        public static event System.Action Restyled;

        public static void Restyle() => Restyled?.Invoke();

        public static void ResetStaticState() => Restyled = null;

        public static bool HuesOn(VisualElement from)
        {
            for (var e = from; e != null; e = e.parent)
                if (e.ClassListContains("ts-buttons-soft") || e.ClassListContains("ts-buttons-bold")) return true;
            return false;
        }
    }
}
