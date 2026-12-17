// U-CL C6 phase 1 (AT-208/207, MD-475/476), dev only: f34 the item's Command rows in four looks, how row 1 and row 2 part.
// A = the decided mockups (md-12/04/05/06: an engraved rule, row 2 on a denser glass); B two tones, C row 2 a raised bar, D row 1 a sunk
// well. Every option wears C5's recommended dark accents (f30 b ivory, f31 b P1), in study cells only.
using System.Collections.Generic;
using System.Linq;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC6Study
    {
        public const string Family = "f34";
        public const string Narrow = "--ts-glass-narrow", ItemFace = "--ts-commands-item-face", AllFace = "--ts-commands-all-face";
        public const string Rule = "--ts-commands-rule", Lit = "--ts-commands-rule-lit", LitWidth = "--ts-commands-rule-lit-width", Gap = "--ts-commands-gap";
        public const string ItemInset = "--ts-commands-item-inset", AllInset = "--ts-commands-all-inset", ItemRadius = "--ts-commands-item-radius", AllRadius = "--ts-commands-all-radius";
        public const string ItemVolume = "--ts-commands-item-volume", AllVolume = "--ts-commands-all-volume", AllDrop = "--ts-commands-all-drop";
        public static readonly string[] Pages = { "item", "commands" };
        private const string Clear = "#000000@0";

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        private static IEnumerable<Cell> Base()
        {
            foreach (var c in ComponentGalleryC5Study.Variants.First(v => v.Family == "f30" && v.Key == "b").Cells) yield return c;
            foreach (var c in ComponentGalleryC5Study.Variants.First(v => v.Family == "f31" && v.Key == "b").Cells) yield return c;
        }

        private static IEnumerable<Cell> All(string token, string value) => Per(token, value, value, value, value);

        private static IEnumerable<Cell> Per(string token, string pl, string pd, string yl, string yd)
        {
            yield return C(Glass, Light, token, pl);
            yield return C(Glass, Dark, token, pd);
            yield return C(Balloons, Light, token, yl);
            yield return C(Balloons, Dark, token, yd);
        }

        private static Variant V(string key, string name, IEnumerable<Cell> cells)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = AllLooks };
            v.Cells.AddRange(Base());
            v.Cells.AddRange(cells);
            return v;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("a", "A: the mockups as they are (md-12/04/05/06): an engraved rule (a hairline over a lit line), row 2 on a denser glass",
                Per(Rule, "#14110D@0.30", "#000000@0.70", "#1B1446@0.30", "#000000@0.60")
                .Concat(Per(Lit, "#FFFFFF@0.95", "#FFFFFF@0.14", "#FFFFFF@0.9", "#C3A6FF@0.22"))
                .Concat(All(LitWidth, "1px"))
                .Concat(Per(AllFace, "#F7F6F3@0.85", "#0E0F11@0.60", "#FFF8EC@0.85", "#1C1428@0.70"))
                .Concat(Per(Narrow, "#FBFAF7@0.86", "#1A1B1E@0.9", "#FFF8EC@0.92", "#342848@0.92"))),
            V("b", "B: two tones, no rule: row 1 on the plate's clear glass, row 2 a band of another tone edge to edge (light: darker; dark: lighter)",
                All(Rule, Clear)
                .Concat(Per(AllFace, "#E9E3D8@0.9", "#34363C@0.85", "#F1E4CE@0.95", "#4A3B66@0.90"))
                .Concat(Per(Narrow, "#E9E3D8@0.92", "#0B0C0E@0.9", "#F1E4CE@0.96", "#120D1A@0.9"))),
            V("c", "C: row 2 a raised bar on the plate (the level-2 panel, MD-387 item-bar frame), row 1 loose above it",
                All(Rule, Clear)
                .Concat(All(AllInset, "8px")).Concat(All(AllRadius, "22px"))
                .Concat(Per(AllFace, "#FFFFFF@0.78", "#2A2B30@0.92", "#FFF8EC@1", "#45365E@1"))
                .Concat(Per(AllVolume, "inset 0 1px 0 rgba(255,255,255,1), inset 0 -8px 12px -6px rgba(20,17,13,.10)", "inset 0 1px 0 rgba(255,255,255,.28)",
                    "inset 0 2px 0 rgba(255,255,255,.9)", "inset 0 2px 0 rgba(255,255,255,.22)"))
                .Concat(Per(AllDrop, "0 2px 4px rgba(20,17,13,.16), 0 10px 20px -6px rgba(20,17,13,.30)", "0 0 0 1px rgba(255,255,255,.10), 0 4px 10px rgba(0,0,0,.7), 0 14px 26px -6px rgba(0,0,0,.8)",
                    "0 4px 0 rgba(27,20,70,.85)", "0 4px 0 rgba(18,13,26,1), 0 0 18px 1px rgba(195,166,255,.18)"))
                .Concat(Per(Narrow, "#FBFAF7@0.86", "#1A1B1E@0.9", "#FFF8EC@0.92", "#342848@0.92"))),
            V("d", "D: row 1 in a sunk well under the piece, row 2 flat on the plate's glass, a gap between",
                All(Rule, Clear)
                .Concat(All(ItemInset, "8px")).Concat(All(ItemRadius, "18px")).Concat(All(Gap, "4px"))
                .Concat(Per(ItemFace, "#14110D@0.07", "#000000@0.50", "#1B1446@0.08", "#120D1A@0.70"))
                .Concat(Per(ItemVolume, "inset 0 2px 6px rgba(20,17,13,.20), inset 0 -1px 0 rgba(255,255,255,.9)", "inset 0 3px 8px rgba(0,0,0,.7), inset 0 -1px 0 rgba(255,255,255,.10)",
                    "inset 0 3px 0 rgba(27,20,70,.16)", "inset 0 3px 0 rgba(0,0,0,.5)"))
                .Concat(Per(Narrow, "#FBFAF7@0.86", "#1A1B1E@0.9", "#FFF8EC@0.92", "#342848@0.92"))),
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
