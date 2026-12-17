// U-CL C4 phase 2 (AT-224), dev only: f37 Premium light's level-2 card and buttons given volume by their edges alone, the faces flat.
// Today = the picked B; A a lit top and left edge with an outer contour, B A with a darker lower edge, C A with a short drop under,
// D B and C on the card and the same edges on the buttons and discs; Premium light only.
using System.Collections.Generic;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC4Study
    {
        public const string Family = "f37";
        public static readonly string[] Pages = { "item", "settings" };
        private const string Volume = "--ts-nested-volume", Drop = "--ts-nested-drop", Control = "--ts-control-volume", ControlDrop = "--ts-control-drop";
        private const string Lit = "inset 0 1.5px 0 rgba(255,255,255,1), inset 1.5px 0 0 rgba(255,255,255,.8)";
        private const string Bevel = ", inset 0 -2px 0 rgba(20,17,13,.18), inset -1.5px 0 0 rgba(20,17,13,.10)";
        private const string Contour = "0 0 0 1px rgba(20,17,13,.24)";
        private const string RaisedDrop = Contour + ", 0 3px 4px -1px rgba(20,17,13,.30)";

        private static Variant V(string key, string name, params (string token, string value)[] cells)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = new[] { 0 } };
            foreach (var (token, value) in cells) v.Cells.Add(new Cell(Glass, Light, token, value));
            return v;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("t", "Today: B as picked (lit edge, a glow on the shadow side only)"),
            V("a", "A: a crisp lit top and left edge, an outer contour; the face flat", (Volume, Lit), (Drop, Contour)),
            V("b", "B: A + a darker lower and right edge (the bevel)", (Volume, Lit + Bevel), (Drop, Contour)),
            V("c", "C: A + a short raised drop under the body", (Volume, Lit), (Drop, RaisedDrop)),
            V("d", "D: B and C on the card and the same edges on the buttons and discs", (Volume, Lit + Bevel), (Drop, RaisedDrop), (Control, Lit + Bevel), (ControlDrop, RaisedDrop)),
        };

        public static List<(Variant variant, string page, string ground)> Plan()
        {
            var plan = new List<(Variant, string, string)>();
            foreach (var v in Variants)
                foreach (string page in Pages) plan.Add((v, page, GroundOf(page)));
            return plan;
        }
    }
}
