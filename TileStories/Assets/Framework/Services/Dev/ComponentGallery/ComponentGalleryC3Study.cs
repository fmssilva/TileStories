// U-CL C3 phase 1 (AT-205, AT-197): the world bars' and nav bar's options, family f27, on the world, guide and full pages.
// Dress marks the world pieces and the nav bars, puts the option's glow behind them and its sheen over them, and logs their bounds and inks.
// Dev only: densities, edges and glows are the option's theme cells; Playful's ring is a gallery class until a pick.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC3Study
    {
        public const string Family = "f27", Look = "c3", WorldClass = "cg-c3-world", GlowClass = "cg-c3-glow", SheenClass = "cg-c3-sheen";
        public static readonly string[] Pages = { "world", "guide", "full" };

        private const string Day = ComponentGalleryStudy.Light, Night = ComponentGalleryStudy.Dark;
        private const string Glow = "--ts-c3glow-drop", Sheen = "--ts-c3sheen-volume";

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        private static IEnumerable<Cell> Premium(string mode, string glass, string edge, string glow, string sheen = "")
        {
            foreach (string token in new[] { "--ts-glass-over", "--ts-glass-bar", "--ts-button-glass", "--ts-navbar-glass" }) yield return C(Glass, mode, token, glass);
            yield return C(Glass, mode, "--ts-glass-over-edge", edge);
            yield return C(Glass, mode, "--ts-button-glass-edge", edge);
            yield return C(Glass, mode, Glow, glow);
            if (sheen != "") yield return C(Glass, mode, Sheen, sheen);
        }

        private static IEnumerable<Cell> Playful(string dayGlow, string nightGlow)
        {
            yield return C(Balloons, Day, "--ts-navbar-glass", "#FFF8EC@0.72");
            yield return C(Balloons, Night, "--ts-navbar-glass", "#262E6B@0.76");
            if (dayGlow != "") yield return C(Balloons, Day, Glow, dayGlow);
            if (nightGlow != "") yield return C(Balloons, Night, Glow, nightGlow);
        }

        private static Variant V(string key, string name, int[] looks, IEnumerable<Cell> cells, string dress)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = looks };
            v.Cells.AddRange(cells);
            v.Options["world"] = Look;
            v.Options["dress"] = dress;
            return v;
        }

        private static IEnumerable<Cell> Both(IEnumerable<Cell> day, IEnumerable<Cell> night)
        {
            foreach (var c in day) yield return c;
            foreach (var c in night) yield return c;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("a", "Frosted: one firm milky glass, a white rim, a deep soft shadow", PremiumLooks, Both(
                Premium(Day, "#FBFAF7@0.9", "#FFFFFF@0.95", "0 6px 18px 0 rgba(20,17,13,.28)"),
                Premium(Night, "#1A1B1E@0.94", "#FFFFFF@0.3", "0 6px 20px 0 rgba(0,0,0,.55)")), "glow"),
            V("b", "Gold halo: today's glass in a gold aura with a gold edge", PremiumLooks, Both(
                Premium(Day, "#FBFAF7@0.8", "#D9A441@0.95", "0 0 14px 4px rgba(242,181,68,.75)"),
                Premium(Night, "#1A1B1E@0.82", "#F2B544@0.95", "0 0 16px 5px rgba(242,181,68,.85)")), "glow"),
            V("c", "Crystal: see-through glass, a bright rim, a light catch on top", PremiumLooks, Both(
                Premium(Day, "#FBFAF7@0.5", "#FFFFFF@1", "0 2px 6px 0 rgba(20,17,13,.18)", "inset 0 2px 0 0 rgba(255,255,255,.95), inset 0 -6px 10px -4px rgba(20,17,13,.2)"),
                Premium(Night, "#1A1B1E@0.7", "#FFFFFF@0.6", "0 2px 8px 0 rgba(0,0,0,.4)", "inset 0 2px 0 0 rgba(255,255,255,.45)")), "glow sheen"),
            V("d", "Tinted: warm cream glass by day, midnight blue by night, a gold edge", PremiumLooks, Both(
                Premium(Day, "#F6E9CD@0.92", "#B08434@0.8", "0 4px 14px 0 rgba(120,80,20,.25)"),
                Premium(Night, "#1E3270@0.92", "#F2B544@0.8", "0 4px 16px 0 rgba(10,20,60,.6)")), "glow"),
            V("a", "Warm glow: the clear pills in a warm aura", PlayfulLooks,
                Playful("0 0 14px 4px rgba(255,177,74,.7)", "0 0 16px 5px rgba(255,160,50,.85)"), "glow"),
            V("b", "Sticker: a hand-drawn light ring round every pill and disc", PlayfulLooks, Playful("", "").Concat(new[]
                { C(Balloons, Day, "--ts-c3-ring", "#FFFFFF@1"), C(Balloons, Night, "--ts-c3-ring", "#FFF8EC@1") }), "sticker"),
            V("c", "Lifted: the clear pills float on a deep soft shadow", PlayfulLooks,
                Playful("0 10px 14px 2px rgba(27,26,77,.75)", "0 10px 16px 3px rgba(0,0,0,.9)"), "glow"),
        };

        public static Variant Today() => new() { Family = "t", Key = "t", Name = "Today", Page = "", Looks = AllLooks, Options = { ["world"] = Look, ["dress"] = "" } };

        public static List<(Variant variant, string page, string ground)> Plan()
        {
            var plan = new List<(Variant, string, string)>();
            var today = Today();
            foreach (string page in Pages) plan.Add((today, page, "camera"));
            foreach (var v in Variants)
                foreach (string page in Pages) plan.Add((v, page, "camera"));
            return plan;
        }

        public static bool On(State study) => study != null && study.Opt("world", "") == Look;

        public static void Mark(VisualElement part) => part.AddToClassList(WorldClass);

        public static void Dress(VisualElement root, State study)
        {
            string dress = study.Opt("dress", "");
            bool options = study.Current != null && study.Current.Key != "t";
            if (options) root.Query<TsIconButton>(className: WorldClass).ForEach(b => b.OverMedia = false);
            root.AddToClassList("cg-c3--" + (dress == "" ? "today" : dress.Split(' ')[0]));
            root.Query<TsNavBar>().ForEach(bar =>
            {
                Mark(bar);
                if (dress.Contains("glow")) bar.Body.Add(Layer(GlowClass));
            });
            foreach (var target in Targets(root))
            {
                if (dress.Contains("glow")) Behind(target, Layer(GlowClass), false);
                if (dress.Contains("sheen")) Behind(target, Layer(SheenClass), true);
            }
            Measure(root, study.Current != null ? study.Current.Family + study.Current.Key : "today");
        }

        private static IEnumerable<VisualElement> Targets(VisualElement root)
        {
            var found = new List<VisualElement>();
            root.Query<TsField>(className: WorldClass).ForEach(f => found.Add(f.Box));
            root.Query<TsIconButton>(className: WorldClass).ForEach(b => found.Add(b.Q(className: TsIconButton.Block + "__disc")));
            found.RemoveAll(e => e == null);
            return found;
        }

        private static VisualElement Layer(string cls)
        {
            var volume = new TsVolume { name = cls };
            volume.RemoveFromClassList(TsVolume.Block);
            volume.AddToClassList(cls);
            return volume;
        }

        private static void Behind(VisualElement target, VisualElement layer, bool over)
        {
            var host = target.parent;
            var box = new VisualElement { name = layer.name + "-box", pickingMode = PickingMode.Ignore };
            box.style.position = Position.Absolute;
            box.Add(layer);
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

        private static void Measure(VisualElement root, string variant)
        {
            root.RegisterCallback<GeometryChangedEvent>(_ => root.schedule.Execute(() =>
            {
                var inv = CultureInfo.InvariantCulture;
                var o = root.worldBound;
                var parts = new List<string>();
                void Add(VisualElement e, string what, string ink)
                {
                    var r = e.worldBound;
                    if (e.panel == null || r.width < 1f || e.resolvedStyle.display == DisplayStyle.None) return;
                    parts.Add(string.Format(inv, "{0}|{1:0.#}|{2:0.#}|{3:0.#}|{4:0.#}|{5}", what, r.x - o.x, r.y - o.y, r.width, r.height, ink));
                }
                string Ink(VisualElement e) => "#" + ColorUtility.ToHtmlStringRGB(e.resolvedStyle.color);
                root.Query<TsField>(className: WorldClass).ForEach(f =>
                {
                    Add(f.Box, "field", "none");
                    var words = f.Input.Q<TextElement>();
                    if (words != null) Add(words, "fieldtext", Ink(words));
                });
                root.Query<TsIconButton>(className: WorldClass).ForEach(b => Add(b.Q(className: TsIconButton.Block + "__disc") ?? b, "disc", "none"));
                root.Query<TsNavBar>().ForEach(bar =>
                {
                    Add(bar.Body, "nav", "none");
                    bar.Query<TextElement>(className: TsNavBar.Block + "__label").ForEach(l => { if (!string.IsNullOrEmpty(l.text)) Add(l, "navtext", Ink(l)); });
                });
                TsLog.Info(string.Format(inv, "[U-CL C3] measure {0} {1} {2} {3} root {4:0.#}x{5:0.#} :: {6}", variant, root.name,
                    ThemeController.IsPlayful(root) ? "playful" : "premium", ThemeController.IsDark(root) ? "dark" : "light", o.width, o.height, string.Join(";", parts)));
            }));
        }
    }
}
