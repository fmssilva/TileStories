// U-CL C4 phase 1 (AT-203/207/210..217), dev only: f28 the panels in four looks. A = the decided mockups + the later decided lines (AT-203 0.94,
// AT-139 title plate, AT-211/213, AT-217); B the lit edge (ST-42/43/53/55), C the lift (AT-141, MD-484/166), D density + neutral glow (AT-139/141).
// Every option wears C5's recommended controls (f30 b, f31 b with MD-252's stage, f32 B/D); a nested (level-2) panel gets its edge and lift as layers.
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Services;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC4Study
    {
        public const string Family = "f28", Look = "c4", Level2Drop = "cg-c4-l2drop", Level2Edge = "cg-c4-l2edge";
        private const string Day = Light, Night = Dark, L2Drop = "--ts-c4l2drop-drop", L2Edge = "--ts-c4l2edge-volume";
        public static readonly string[] Pages = { "guide", "item", "gallery", "settings" };

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        private static IEnumerable<Cell> C5Picks()
        {
            foreach (var c in ComponentGalleryC5Study.Variants.First(v => v.Family == "f30" && v.Key == "b").Cells) yield return c;
            foreach (var c in ComponentGalleryC5Study.Variants.First(v => v.Family == "f31" && v.Key == "b").Cells) yield return c;
            var raised = ComponentGalleryC5Study.Variants.First(v => v.Family == "f32" && v.Key == "b").Cells;
            var glow = ComponentGalleryC5Study.Variants.First(v => v.Family == "f32" && v.Key == "d").Cells;
            foreach (var c in raised) if (c.Style == Glass && c.Mode == Day) yield return c;
            foreach (var c in glow) if (c.Mode == Night) yield return c;
            yield return C(Balloons, Night, "--ts-glass-stage", "#342848@0.3");
            yield return C(Balloons, Night, "--ts-glass-plate", "#342848@0.82");
        }

        private static IEnumerable<Cell> Base()
        {
            foreach (var c in C5Picks()) yield return c;
            yield return C(Glass, Night, "--ts-glass-panel", "#1A1B1E@0.94");
            yield return C(Glass, Day, "--ts-glass-plate", "#FBFAF7@0.82");
            yield return C(Glass, Night, "--ts-glass-plate", "#1A1B1E@0.82");
        }

        private static IEnumerable<Cell> Per(string token, string pl, string pd, string yl, string yd)
        {
            if (pl != "") yield return C(Glass, Day, token, pl);
            if (pd != "") yield return C(Glass, Night, token, pd);
            if (yl != "") yield return C(Balloons, Day, token, yl);
            if (yd != "") yield return C(Balloons, Night, token, yd);
        }

        private static Variant V(string key, string name, IEnumerable<Cell> cells)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = AllLooks };
            v.Cells.AddRange(Base());
            v.Cells.AddRange(cells);
            v.Options["c4"] = Look;
            v.Options["c5"] = ComponentGalleryC5Study.Look;
            v.Options["dress"] = "drop sheen";
            return v;
        }

        private static readonly Cell[] None = { };

        public static readonly List<Variant> Variants = new()
        {
            V("a", "A: the decided mockups as they are (+ AT-203 0.94, AT-211/213, AT-217)", None),
            V("b", "B: Edge (each level read by its lit rim: the light line and inner rim pushed, ST-42/43/53/55)",
                Per("--ts-glass-volume",
                    "inset 0 2px 0 rgba(255,255,255,1), inset 0 0 0 1.5px rgba(255,255,255,.85), inset 0 20px 20px -14px rgba(255,255,255,.55), inset 0 -14px 18px -10px rgba(20,17,13,.14)",
                    "inset 0 2px 0 rgba(255,255,255,.9), inset 0 0 0 1.5px rgba(255,255,255,.32), inset 0 18px 18px -14px rgba(255,255,255,.14), inset 0 -14px 18px -10px rgba(0,0,0,.45)",
                    "", "")
                .Concat(Per("--ts-solid-volume", "inset 0 2px 0 rgba(255,255,255,1), inset 0 0 0 1.5px rgba(255,255,255,.85)", "inset 0 2px 0 rgba(255,255,255,.7), inset 0 0 0 1.5px rgba(255,255,255,.26)", "", ""))
                .Concat(Per("--ts-glass-drop", "", "", "0 0 0 2.5px rgba(255,255,255,.95), 0 0 10px 3px rgba(255,255,255,.6)", "0 0 0 2px rgba(228,218,242,.55), 0 0 10px 2px rgba(228,218,242,.25)"))
                .Concat(Per("--ts-app-glass-edge", "#14110D@0.30", "#FFFFFF@0.24", "", ""))
                .Concat(Per(L2Edge,
                    "inset 0 1.5px 0 rgba(255,255,255,1), inset 0 0 0 1px rgba(20,17,13,.22)",
                    "inset 0 1px 0 rgba(255,255,255,.6), inset 0 0 0 1px rgba(255,255,255,.22)",
                    "inset 0 3px 0 rgba(255,255,255,.85), inset 0 0 0 1.5px rgba(27,20,70,.35)",
                    "inset 0 2px 0 rgba(255,255,255,.35), inset 0 0 0 1.5px rgba(228,218,242,.35)"))),
            V("c", "C: Lift (the drop follows the outline, AT-141; level 2 raised over level 1, MD-484/166)",
                Per("--ts-glass-drop",
                    "0 0 0 1px rgba(20,17,13,.10), 0 2px 6px rgba(20,17,13,.14), 0 18px 34px -12px rgba(20,17,13,.34)",
                    "0 0 0 1px rgba(255,255,255,.10), 0 6px 14px rgba(0,0,0,.7), 0 30px 50px -10px rgba(0,0,0,.9)",
                    "0 7px 0 rgba(14,36,102,.30), 0 18px 30px -8px rgba(14,36,102,.36)",
                    "0 0 26px 3px rgba(195,166,255,.36), 0 12px 24px rgba(0,0,0,.6)")
                .Concat(Per("--ts-solid-drop", "0 -2px 6px rgba(20,17,13,.14), 0 -14px 30px -8px rgba(20,17,13,.3)", "0 0 0 1px rgba(255,255,255,.10), 0 -8px 24px rgba(0,0,0,.7)", "", ""))
                .Concat(Per(L2Drop,
                    "0 2px 4px rgba(20,17,13,.20), 0 10px 20px -6px rgba(20,17,13,.30)",
                    "0 3px 6px rgba(0,0,0,.65), 0 12px 24px -6px rgba(0,0,0,.75)",
                    "0 4px 0 rgba(14,36,102,.28), 0 10px 16px -6px rgba(14,36,102,.25)",
                    "0 0 12px 1px rgba(195,166,255,.24), 0 4px 0 rgba(0,0,0,.55)"))),
            V("d", "D: Density + neutral glow (less see-through where no decision fixes the alpha, a soft white light, AT-139/141)",
                Per("--ts-glass-panel", "#FBFAF7@0.88", "", "", "")
                .Concat(Per("--ts-glass-sheet", "#FBFAF7@0.92", "#1A1B1E@0.94", "", ""))
                .Concat(Per("--ts-glass-drop",
                    "0 0 24px 4px rgba(255,255,255,.8), 0 8px 20px -6px rgba(20,17,13,.22)",
                    "0 0 30px 6px rgba(255,248,236,.28), 0 10px 24px rgba(0,0,0,.6)",
                    "0 0 22px 5px rgba(255,255,255,.9), 0 6px 0 rgba(14,36,102,.18)",
                    "0 0 30px 6px rgba(255,248,236,.34), 0 8px 18px rgba(0,0,0,.55)"))
                .Concat(Per("--ts-solid-drop", "0 0 26px 4px rgba(255,255,255,.8)", "0 0 30px 6px rgba(255,248,236,.24)", "", ""))
                .Concat(Per(L2Drop,
                    "0 0 14px 2px rgba(255,255,255,.9)", "0 0 14px 2px rgba(255,248,236,.16)",
                    "0 0 12px 3px rgba(255,255,255,.9)", "0 0 14px 2px rgba(255,248,236,.18)"))),
        };

        public static List<(Variant variant, string page, string ground)> Plan()
        {
            var plan = new List<(Variant, string, string)>();
            foreach (var v in Variants)
                foreach (string page in Pages) plan.Add((v, page, ComponentGalleryC5Study.GroundOf(page)));
            return plan;
        }

        public static bool On(State study) => study?.Current != null && study.Opt("c4", "") == Look;

        public static void Dress(VisualElement root, State study)
        {
            var found = new List<VisualElement>();
            root.Query<TsPanel>().ForEach(p => { if (p.Nested && p.parent != null) found.Add(p); });
            foreach (var panel in found)
            {
                ComponentGalleryC5Study.Layer(panel, Level2Drop, false);
                ComponentGalleryC5Study.Layer(panel, Level2Edge, true);
            }
        }
    }
}
