// U-CL C4 phase 2 (AT-224), dev only: f37 Premium light's level-2 panel wearing the Playful-light B inner panel's volume and shine.
// Today = the picked B (lit edge, the shadow-side glow); A the shine line, B the shine and sheen, C the lit ring; Premium light only.
using System.Collections.Generic;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC4Study
    {
        public const string Family = "f37";
        public static readonly string[] Pages = { "item", "settings" };
        private const string Volume = "--ts-nested-volume", Drop = "--ts-nested-drop";
        private const string Shine = "inset 0 3px 0 rgba(255,255,255,.95), inset 0 0 0 1px rgba(20,17,13,.18)";
        private const string ShadowSide = "0 1px 1px rgba(20,17,13,.10), 0 4px 8px -3px rgba(20,17,13,.24)";

        private static Variant V(string key, string name, params (string token, string value)[] cells)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = new[] { 0 } };
            foreach (var (token, value) in cells) v.Cells.Add(new Cell(Glass, Light, token, value));
            return v;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("t", "Today: B as picked (lit edge, a glow on the shadow side only)"),
            V("a", "A: the shine line (Playful light B's 3 px top light on the inner panel)", (Volume, Shine), (Drop, ShadowSide)),
            V("b", "B: shine and sheen (A + a soft light falling from the top, a faint shade at the foot)",
                (Volume, Shine + ", inset 0 18px 18px -12px rgba(255,255,255,.7), inset 0 -10px 14px -10px rgba(20,17,13,.10)"), (Drop, ShadowSide)),
            V("c", "C: the lit ring (A + Playful light B's white ring round the inner panel)",
                (Volume, Shine), (Drop, "0 0 0 2px rgba(255,255,255,.95), 0 0 10px 2px rgba(255,255,255,.55), " + ShadowSide)),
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
