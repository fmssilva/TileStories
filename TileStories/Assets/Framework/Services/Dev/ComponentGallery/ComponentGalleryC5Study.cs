// U-CL C5 phase 1 (AT-215/217/218), dev only, theme cells: f29 the CTA light (a today, b gold ring + neutral halo); f30 Premium dark's
// accent without gold (AT-217); f31 Playful dark ground + panel + accent pairs (AT-218, AT-138); f32 the controls (A today, B-D improve).
// Dark accents are the accent knob's (Premium heritage, Playful marigold); f32's relief and glow are gallery layers until a pick.
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Services;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC5Study
    {
        public const string Look = "c5", DropClass = "cg-c5-drop", SheenClass = "cg-c5-sheen";
        private const string Day = Light, Night = Dark, Drop = "--ts-c5drop-drop", Sheen = "--ts-c5sheen-volume";

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        private static Variant V(string family, string key, string name, int[] looks, IEnumerable<Cell> cells, string dress = "")
        {
            var v = new Variant { Family = family, Key = key, Name = name, Page = "", Looks = looks };
            v.Cells.AddRange(cells);
            v.Options["c5"] = Look;
            v.Options["dress"] = dress;
            return v;
        }

        private static readonly Cell[] None = { };

        private const string Heritage = KnobCell + "accent/heritage", Marigold = KnobCell + "accent/marigold";

        private static IEnumerable<Cell> DarkAccent(string knob, string accent, string onAccent)
        {
            foreach (string token in new[] { "--ts-accent", "--ts-accent-text", "--ts-accent-ring" }) yield return C(knob, Night, token, accent);
            yield return C(knob, Night, "--ts-on-accent", onAccent);
        }

        private static IEnumerable<Cell> PremiumDarkAccent(string accent, string shine)
        {
            foreach (var c in DarkAccent(Heritage, accent, "#1A1206")) yield return c;
            yield return C(Glass, Night, "--ts-accent-ring", accent);
            yield return C(Glass, Night, "--ts-result-fill", accent + "@0.12");
            yield return C(Glass, Night, "--ts-accent-shine", shine);
            yield return C(Glass, Night, "--ts-topbar-line", accent + "@0.6");
        }

        private static IEnumerable<Cell> PlayfulDarkPair(string ground, string deep, string panel, string raised, string line, string ink2, string accent, string onAccent, string glow)
        {
            Cell N(string token, string value) => C(Balloons, Night, token, value);
            foreach (string t in new[] { "--ts-bg", "--ts-top-fade", "--ts-chrome-glass-hero" }) yield return N(t, ground);
            yield return N("--ts-veil", ground + "@0.98");
            foreach (string t in new[] { "--ts-world-edge", "--ts-shadow-hard", "--ts-app-glass-edge", "--ts-glass-over-edge", "--ts-glass-over-shadow" }) yield return N(t, deep);
            foreach (string t in new[] { "--ts-panel", "--ts-app-glass", "--ts-glass-over", "--ts-glass-read", "--ts-glass-panel", "--ts-glass-firm" }) yield return N(t, panel + "@0.97");
            foreach (string t in new[] { "--ts-navbar-glass", "--ts-tonal", "--ts-action-button", "--ts-chip-face" }) yield return N(t, panel + "@0.95");
            yield return N("--ts-glass-stage", panel + "@0.9");
            yield return N("--ts-topbar-over-media", deep + "@0.93");
            foreach (string t in new[] { "--ts-surface", "--ts-bar", "--ts-tag", "--ts-chrome-glass", "--ts-chrome-band", "--ts-glass-ground" }) yield return N(t, panel);
            foreach (string t in new[] { "--ts-surface-2", "--ts-glass-over-on" }) yield return N(t, raised);
            yield return N("--ts-sheet-open", deep);
            yield return N("--ts-line", line);
            yield return N("--ts-ink-3", line);
            yield return N("--ts-ink-2", ink2);
            foreach (var c in DarkAccent(Marigold, accent, onAccent)) yield return c;
            yield return N("--ts-accent-ring", accent);
            yield return N("--ts-result-fill", accent + "@0.16");
            yield return N("--ts-glass-drop", "0 0 22px 2px " + glow + ", 0 8px 18px rgba(0,0,0,.55)");
            yield return N("--ts-raised-drop", "0 0 12px 1px " + glow + ", 0 3px 0 rgba(0,0,0,.6)");
        }

        private static IEnumerable<Cell> Controls(string glassDay, string glassNight, string balloonDay, string balloonNight, string token)
        {
            if (glassDay != "") yield return C(Glass, Day, token, glassDay);
            if (glassNight != "") yield return C(Glass, Night, token, glassNight);
            if (balloonDay != "") yield return C(Balloons, Day, token, balloonDay);
            if (balloonNight != "") yield return C(Balloons, Night, token, balloonNight);
        }

        public static readonly List<Variant> Variants = new()
        {
            V("f29", "a", "Today: gold ring + gold halo (AT-43)", AllLooks, None),
            V("f29", "b", "Gold ring + neutral halo (Playful: gold rim + neutral drops)", AllLooks, new[]
            {
                C(Glass, Day, TsHalo.HaloToken, "#3A342C"), C(Glass, Night, TsHalo.HaloToken, "#FFF8EC"),
                C(Balloons, Day, TsHalo.HaloToken, "#1B1446"), C(Balloons, Night, TsHalo.HaloToken, "#FFF8EC"),
                C(Balloons, Day, TsHalo.RimGoldToken, "1"), C(Balloons, Night, TsHalo.RimGoldToken, "1"),
            }),

            V("f30", "a", "Today: gold accent (AT-217 retires it)", new[] { 1 }, None),
            V("f30", "b", "Ivory accent", new[] { 1 }, PremiumDarkAccent("#EFE6D6", "#FFFFFF")),
            V("f30", "c", "Lavender accent", new[] { 1 }, PremiumDarkAccent("#B9A8F0", "#E4DCFF")),
            V("f30", "d", "Silver accent", new[] { 1 }, PremiumDarkAccent("#C8CDD6", "#F1F3F7")),

            V("f31", "a", "Today: navy + gold (rejected, AT-138; reference)", new[] { 3 }, None),
            V("f31", "b", "P1 Night plum + lilac", new[] { 3 }, PlayfulDarkPair("#1C1428", "#120D1A", "#342848", "#45365E", "#A898C4", "#E4DAF2", "#C3A6FF", "#1C1428", "rgba(195,166,255,.30)")),
            V("f31", "c", "P2 Lagoon + coral", new[] { 3 }, PlayfulDarkPair("#0A2026", "#05141A", "#163A40", "#214D55", "#8DB5B8", "#D6ECEC", "#FF8F6B", "#2A0F05", "rgba(120,210,215,.26)")),
            V("f31", "d", "P3 Deep ink + periwinkle", new[] { 3 }, PlayfulDarkPair("#0E1228", "#080B1A", "#28306E", "#343E88", "#9AA2D8", "#DCDDF6", "#AEB8FF", "#0E1228", "rgba(174,184,255,.30)")),
            V("f31", "e", "P4 Warm charcoal + cream", new[] { 3 }, PlayfulDarkPair("#18161C", "#0F0E12", "#2E2A34", "#3C3743", "#A9A2AE", "#E8E2EA", "#F4ECDC", "#1E1A14", "rgba(255,240,215,.20)")),

            V("f32", "a", "A: today (beside the decided mockups)", AllLooks, None),
            V("f32", "b", "B: raised (a bright top edge, a shaded foot and a deep lift on every control)", AllLooks,
                Controls("0 3px 4px rgba(20,17,13,.35), 0 12px 22px rgba(20,17,13,.38)", "0 0 0 1px rgba(255,255,255,.12), 0 3px 5px rgba(0,0,0,.85), 0 12px 26px rgba(0,0,0,.85)",
                    "0 6px 0 rgba(14,36,102,.95), 0 12px 16px rgba(14,36,102,.25)", "0 6px 0 rgba(4,6,26,1), 0 12px 18px rgba(0,0,0,.6)", Drop)
                .Concat(Controls("inset 0 2px 0 rgba(255,255,255,1), inset 0 -6px 10px rgba(20,17,13,.22)", "inset 0 2px 0 rgba(255,255,255,.55), inset 0 -6px 10px rgba(0,0,0,.55)",
                    "inset 0 3px 0 rgba(255,255,255,.75)", "inset 0 3px 0 rgba(255,255,255,.3)", Sheen)), "drop sheen"),
            V("f32", "c", "C: glass faces (see-through faces, a bright rim, a light catch along the top)", AllLooks,
                Controls("#FFFFFF@0.35", "#FFFFFF@0.16", "#FFF8EC@0.55", "#8C96E6@0.35", "--ts-tonal")
                .Concat(Controls("#FFFFFF@0.30", "#FFFFFF@0.16", "#FFF8EC@0.50", "#8C96E6@0.35", "--ts-button-glass"))
                .Concat(Controls("#FFFFFF@1", "#FFFFFF@0.5", "", "", "--ts-button-glass-edge"))
                .Concat(Controls("", "", "#FFF8EC@0.55", "#8C96E6@0.35", "--ts-chip-face"))
                .Concat(Controls("inset 0 2px 0 rgba(255,255,255,1), inset 0 14px 14px -8px rgba(255,255,255,.7)", "inset 0 1.5px 0 rgba(255,255,255,.6), inset 0 14px 14px -8px rgba(255,255,255,.2)",
                    "inset 0 3px 0 rgba(255,255,255,.8), inset 0 14px 14px -8px rgba(255,255,255,.5)", "inset 0 3px 0 rgba(255,255,255,.35), inset 0 14px 14px -8px rgba(255,255,255,.16)", Sheen)), "sheen"),
            V("f32", "d", "D: neutral glow (no gold: a soft white light round every control, AT-216)", AllLooks,
                Controls("0 0 18px 5px rgba(255,255,255,.95)", "0 0 20px 6px rgba(255,248,236,.32)", "0 0 16px 5px rgba(255,255,255,.95)", "0 0 22px 6px rgba(255,248,236,.34)", Drop), "drop"),
        };

        private static readonly Dictionary<string, string[]> PagesOf = new()
        {
            ["f29"] = new[] { "guide", "item", "gallery", "world", "states" },
            ["f30"] = new[] { "guide", "gallery", "item", "settings" },
            ["f31"] = new[] { "guide", "gallery", "item", "settings" },
            ["f32"] = new[] { "settings", "guide", "item", "gallery", "states" },
        };

        public static string GroundOf(string page) => page == "settings" || page == "states" ? "plain" : "camera";

        public static List<(Variant variant, string page, string ground)> Plan(params string[] families)
        {
            var plan = new List<(Variant, string, string)>();
            foreach (var v in Variants)
                if (families.Length == 0 || families.Contains(v.Family))
                    foreach (string page in PagesOf[v.Family]) plan.Add((v, page, GroundOf(page)));
            return plan;
        }

        public static bool On(State study) => study?.Current != null && study.Opt("c5", "") == Look;

        public static void Dress(VisualElement root, State study)
        {
            string dress = study.Opt("dress", "");
            if (dress == "") return;
            foreach (var target in Targets(root))
            {
                if (dress.Contains("drop")) Layer(target, DropClass, false);
                if (dress.Contains("sheen")) Layer(target, SheenClass, true);
            }
        }

        private static IEnumerable<VisualElement> Targets(VisualElement root)
        {
            var found = new List<VisualElement>();
            root.Query<TsButton>().ForEach(b => { if (b.Kind != "text") found.Add(b); });
            root.Query(className: TsIconButton.Block + "__disc").ForEach(d => { if (d.GetFirstAncestorOfType<TsChevron>() == null) found.Add(d); });
            root.Query<TsChip>().ForEach(found.Add);
            root.Query(className: TsSegmented.Block + "__item--on").ForEach(found.Add);
            root.Query(className: TsSwitch.Block + "__knob").ForEach(found.Add);
            root.Query(className: TsSlider.Block + "__knob").ForEach(found.Add);
            root.Query<TsField>().ForEach(f => { if (f.Box != null) found.Add(f.Box); });
            return found.Where(e => e.parent != null).Distinct();
        }

        internal static void Layer(VisualElement target, string cls, bool over)
        {
            var volume = new TsVolume { name = cls };
            volume.RemoveFromClassList(TsVolume.Block);
            volume.AddToClassList(cls);
            var host = target.parent;
            var box = new VisualElement { name = cls + "-box", pickingMode = PickingMode.Ignore };
            box.style.position = Position.Absolute;
            box.Add(volume);
            host.Insert(over ? host.IndexOf(target) + 1 : host.IndexOf(target), box);
            target.RegisterCallback<GeometryChangedEvent>(e =>
            {
                var r = e.newRect;
                box.style.left = r.x;
                box.style.top = r.y;
                box.style.width = r.width;
                box.style.height = r.height;
                float radius = target.resolvedStyle.borderTopLeftRadius > 0.5f ? target.resolvedStyle.borderTopLeftRadius : r.height * 0.5f;
                box.style.borderTopLeftRadius = box.style.borderTopRightRadius = box.style.borderBottomLeftRadius = box.style.borderBottomRightRadius = radius;
            });
        }
    }
}
