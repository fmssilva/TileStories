// U-CL C5 phase 2 (AT-223/224), dev only: f36 the controls' options left open. Playful light: A, or A + the top-left shine line on
// the non-white buttons (KitOptions.ButtonShine). Premium light: the theme's relief (B), or the mockup where its buttons and cards wear
// a volume/shine like Playful light's inner panel (a lit top-left edge, a soft foot), in study cells only.
using System.Collections.Generic;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC5Study
    {
        public const string Family = "f36";
        public static readonly string[] Pages = { "item", "states", "guide" };
        private static readonly int[] PremiumLight = { 0 }, PlayfulLight = { 2 };

        private static Variant V(string key, string name, int[] looks, IEnumerable<Cell> cells, string shine)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = looks };
            v.Cells.AddRange(cells);
            v.Options["shine"] = shine;
            return v;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("a", "Playful light A (today)", PlayfulLight, new Cell[0], "off"),
            V("b", "Playful light A + the shine line on the non-white buttons", PlayfulLight, new Cell[0], "on"),
            V("c", "Premium light: the relief (B, the theme)", PremiumLight, new Cell[0], "off"),
            V("d", "Premium light mockup: buttons and cards with a volume/shine (a lit top-left edge, a soft foot)", PremiumLight, new[]
            {
                new Cell(Glass, Light, "--ts-control-volume", "inset 1.5px 1.5px 0 rgba(255,255,255,.95), inset 0 -3px 4px -1px rgba(20,17,13,.12)"),
                new Cell(Glass, Light, "--ts-glass-volume", "inset 2px 2px 0 rgba(255,255,255,.95), inset 0 0 0 1px rgba(255,255,255,.5), inset 0 -20px 24px -16px rgba(20,17,13,.16)"),
            }, "off"),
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
