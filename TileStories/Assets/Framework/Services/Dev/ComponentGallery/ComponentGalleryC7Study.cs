// U-CL C7 phase 1 (AT-209, M19), dev only: f35 the Timeline view's period header in four looks, over its grid of squares, 1755 lit (CTA).
// A = the plainest (a phone gallery's month: the date bold, the name, the count); B + a hairline rule after the words; C the date in a
// raised key at rest (the era key); D the header on a tinted band. Every option wears C5's dark accents (f30 b, f31 b), study cells only.
using System.Collections.Generic;
using System.Linq;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC7Study
    {
        public const string Family = "f35";
        public const string Face = "--ts-period-face", Edge = "--ts-period-edge", Rule = "--ts-period-rule", KeyFace = "--ts-period-key-face", KeyEdge = "--ts-period-key-edge";
        public const string LitFace = "--ts-period-lit-face", PadX = "--ts-period-pad-x", PadY = "--ts-period-pad-y", Radius = "--ts-period-radius";
        public const string KeyShift = "--ts-period-key-shift", RuleWidth = "--ts-period-rule-width";
        public static readonly string[] Pages = { "timeline" };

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

        private static IEnumerable<Cell> Premium(string token, string light, string dark)
        {
            yield return C(Glass, Light, token, light);
            yield return C(Glass, Dark, token, dark);
        }

        private static IEnumerable<Cell> Lit() => Per(LitFace, "#FFFFFF@0.85", "#2A2B30@0.92", "#FFF8EC@1", "#342848@1");

        private static Variant V(string key, string name, IEnumerable<Cell> cells)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = AllLooks };
            v.Cells.AddRange(Base());
            v.Cells.AddRange(cells);
            return v;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("a", "A: the plainest, a phone gallery's month header: the date bold, the name, the count on one line, no plate, no rule; lit = the date in a light pill with the CTA's gold",
                Lit()),
            V("b", "B: A + a hairline rule from the words to the edge (the section's divider, MD-134 V2)",
                Lit().Concat(All(RuleWidth, "1px")).Concat(Per(Rule, "#14110D@0.20", "#FFFFFF@0.18", "#1B1446@0.25", "#C3A6FF@0.32"))),
            V("c", "C: the date in a raised key at rest (the era key, MD-185), lit = the key in the CTA's gold",
                Lit().Concat(All(KeyShift, "0px"))
                .Concat(Per(KeyFace, "#FFFFFF@0.62", "#FFFFFF@0.08", "#FFF8EC@0.9", "#342848@1"))
                .Concat(Premium(KeyEdge, "#14110D@0.14", "#FFFFFF@0.16"))),
            V("d", "D: the header on a tinted band edge to edge (md-22's header row), the date's key inside it",
                Lit().Concat(All(KeyShift, "0px")).Concat(All(PadX, "4px")).Concat(All(PadY, "4px")).Concat(All(Radius, "16px"))
                .Concat(Per(Face, "#14110D@0.07", "#FFFFFF@0.07", "#1B1446@0.08", "#342848@0.90"))
                .Concat(Premium(Edge, "#14110D@0.06", "#FFFFFF@0.08"))),
        };

        public static List<(Variant variant, string page, string ground)> Plan()
        {
            var plan = new List<(Variant, string, string)>();
            foreach (var v in Variants)
                foreach (string page in Pages) plan.Add((v, page, "plain"));
            return plan;
        }
    }
}
