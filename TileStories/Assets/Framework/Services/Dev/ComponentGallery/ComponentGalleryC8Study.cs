// U-CL C8 phase 1 (AT-219, A16), dev only: f33 the Sub-row in four looks. A = r11 as is with the later lines (DC-94 light ⌄ on the line;
// OT-77; AT-217 no gold line); B-D refine only the line's arc and fade and the relief (the row against its sub-sub-row). The same light ⌄
// in every option (dev 17 Dec); the dark looks' line ink = C5's recommendations (f30 b ivory, f31 b P1 lilac), in study cells only.
using System.Collections.Generic;
using System.Linq;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC8Study
    {
        public const string Family = "f33";
        public const string Line = "--ts-subrow-line", Sweep = "--ts-subrow-arc-sweep", Fade = "--ts-subrow-arc-fade";
        public const string RowVolume = "--ts-subrow-volume", RowDrop = "--ts-subrow-drop", WellVolume = "--ts-well-volume", WellDrop = "--ts-well-drop";
        public static readonly string[] Pages = { "subrow", "gallery", "settings" };
        private const string Clear = "0 0 0 0px rgba(0,0,0,0)";

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        private static IEnumerable<Cell> Base()
        {
            foreach (var c in ComponentGalleryC5Study.Variants.First(v => v.Family == "f30" && v.Key == "b").Cells) yield return c;
            foreach (var c in ComponentGalleryC5Study.Variants.First(v => v.Family == "f31" && v.Key == "b").Cells) yield return c;
            yield return C(Glass, Dark, Line, "#EFE6D6");
            yield return C(Balloons, Dark, Line, "#C3A6FF");
        }

        private static IEnumerable<Cell> All(string token, string value)
        {
            foreach (string style in new[] { Glass, Balloons })
                foreach (string mode in new[] { Light, Dark }) yield return C(style, mode, token, value);
        }

        private static IEnumerable<Cell> Per(string token, string pl, string pd, string yl, string yd)
        {
            yield return C(Glass, Light, token, pl);
            yield return C(Glass, Dark, token, pd);
            yield return C(Balloons, Light, token, yl);
            yield return C(Balloons, Dark, token, yd);
        }

        private static Variant V(string key, string name, string edge, IEnumerable<Cell> cells)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = AllLooks };
            v.Cells.AddRange(Base());
            v.Cells.AddRange(cells);
            v.Options["subrow"] = edge;
            return v;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("a", "A: r11 as is (the line to the tips, whole round the corners; one level) + DC-94 light ⌄ on the line, OT-77, AT-217", "arc",
                All(Sweep, "90").Concat(All(Fade, "0"))),
            V("b", "B: the arc fades to its tips (A16); the row a soft glass relief, the sub-sub-row sunk", "arc-relief",
                All(Sweep, "90").Concat(All(Fade, "1"))
                .Concat(Per(RowVolume, "inset 0 1px 0 rgba(255,255,255,1), inset 0 14px 16px -12px rgba(255,255,255,.6)", "inset 0 1px 0 rgba(255,255,255,.4), inset 0 14px 16px -12px rgba(255,255,255,.12)",
                    "inset 0 2px 0 rgba(255,255,255,.8)", "inset 0 2px 0 rgba(255,255,255,.25)"))
                .Concat(Per(RowDrop, "0 2px 6px rgba(20,17,13,.12), 0 10px 22px -8px rgba(20,17,13,.22)", "0 2px 6px rgba(0,0,0,.5), 0 10px 22px -8px rgba(0,0,0,.6)",
                    "0 4px 0 rgba(14,36,102,.22)", "0 4px 0 rgba(0,0,0,.45)"))
                .Concat(Per(WellVolume, "inset 0 2px 6px rgba(20,17,13,.18)", "inset 0 2px 6px rgba(0,0,0,.6)", "inset 0 3px 0 rgba(14,36,102,.14)", "inset 0 3px 0 rgba(0,0,0,.4)"))
                .Concat(All(WellDrop, Clear))),
            V("c", "C: the line rounds a little (45°) and fades; relief by a lit edge only; the sub-sub-row flat on a hairline", "arc-relief",
                All(Sweep, "45").Concat(All(Fade, "1"))
                .Concat(Per(RowVolume, "inset 0 1.5px 0 rgba(255,255,255,1), inset 0 0 0 1px rgba(255,255,255,.7)", "inset 0 1px 0 rgba(255,255,255,.45), inset 0 0 0 1px rgba(255,255,255,.16)",
                    "inset 0 2px 0 rgba(255,255,255,.9)", "inset 0 2px 0 rgba(255,255,255,.3)"))
                .Concat(All(RowDrop, Clear))
                .Concat(Per(WellVolume, "inset 0 0 0 1px rgba(20,17,13,.14)", "inset 0 0 0 1px rgba(255,255,255,.16)", "inset 0 0 0 1.5px rgba(27,20,70,.22)", "inset 0 0 0 1.5px rgba(228,218,242,.24)"))
                .Concat(All(WellDrop, Clear))),
            V("d", "D: the arc fades to its tips; the row lifted (a deep drop), the sub-sub-row a sunk well", "arc-relief",
                All(Sweep, "90").Concat(All(Fade, "1"))
                .Concat(Per(RowVolume, "inset 0 1px 0 rgba(255,255,255,1)", "inset 0 1px 0 rgba(255,255,255,.35)", "inset 0 2px 0 rgba(255,255,255,.8)", "inset 0 2px 0 rgba(255,255,255,.25)"))
                .Concat(Per(RowDrop, "0 3px 8px rgba(20,17,13,.18), 0 18px 34px -10px rgba(20,17,13,.38)", "0 0 0 1px rgba(255,255,255,.08), 0 4px 10px rgba(0,0,0,.7), 0 22px 40px -10px rgba(0,0,0,.85)",
                    "0 7px 0 rgba(14,36,102,.3), 0 16px 26px -8px rgba(14,36,102,.3)", "0 7px 0 rgba(0,0,0,.55), 0 0 22px 2px rgba(195,166,255,.22)"))
                .Concat(Per(WellVolume, "inset 0 4px 10px rgba(20,17,13,.26), inset 0 -1px 0 rgba(255,255,255,.9)", "inset 0 4px 12px rgba(0,0,0,.75), inset 0 -1px 0 rgba(255,255,255,.12)",
                    "inset 0 5px 0 rgba(14,36,102,.18)", "inset 0 5px 0 rgba(0,0,0,.5)"))
                .Concat(All(WellDrop, Clear))),
        };

        public static List<(Variant variant, string page, string ground)> Plan()
        {
            var plan = new List<(Variant, string, string)>();
            foreach (var v in Variants)
                foreach (string page in Pages) plan.Add((v, page, ComponentGalleryC5Study.GroundOf(page)));
            return plan;
        }
    }
}
