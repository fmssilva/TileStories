// U-CL GUIDE AT-254 (developer: «not those big strong light points; softer, spread, not in one point»): the glass glints' options on
// the DemoV11 card and chat pages, family g54, every look. Dev only: each option is the look's --ts-glint-* theme cells laid in memory
// (ComponentGalleryStudy.Run restores the asset); the developer picked A (AT-258): the theme now holds A, so «today» prints A.
using System.Collections.Generic;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryGlintStudy
    {
        public const string Family = "g54";
        public static readonly string[] Pages = { "v11card", "v11chat" };

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        // One look's glint cells: the corner and edge points (scale, star, streak, the halo behind them) and the lit line along the top edge
        private static IEnumerable<Cell> Look(string style, string mode, string points, string star, string streak, string haloSize, string halo,
            string line, string width, string inset, string y)
        {
            yield return C(style, mode, "--ts-glint-points", points);
            if (star != "") yield return C(style, mode, "--ts-glint-star", star);
            if (streak != "") yield return C(style, mode, "--ts-glint-streak", streak);
            if (haloSize != "") yield return C(style, mode, "--ts-glint-halo-size", haloSize);
            if (halo != "") yield return C(style, mode, "--ts-glint-halo", halo);
            yield return C(style, mode, "--ts-glint-line", line);
            yield return C(style, mode, "--ts-glint-line-width", width);
            yield return C(style, mode, "--ts-glint-line-inset", inset);
            yield return C(style, mode, "--ts-glint-line-y", y);
        }

        private static Variant V(string key, string name, params IEnumerable<Cell>[] looks)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = AllLooks };
            foreach (var cells in looks) v.Cells.AddRange(cells);
            return v;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("today", "today: the V8 glints (Playful's corner and edge stars with their halo, Premium's crisp lit line)"),
            V("a", "A (recommended): no points; the light spread as one soft band along the top edge, brightest at its middle, fading to the corners",
                Look(Glass, Light, "0", "", "", "", "", "0.55", "4", "0.06", "2.5"),
                Look(Glass, Dark, "0", "", "", "", "", "0.30", "4", "0.06", "2.5"),
                Look(Balloons, Light, "0", "", "", "", "", "0.70", "4", "0.08", "2.5"),
                Look(Balloons, Dark, "0", "", "", "", "", "0.40", "4", "0.08", "2.5")),
            V("b", "B: the points kept but small and soft (half the star, a faint halo) over a thinner soft top line",
                Look(Glass, Light, "0", "", "", "", "", "0.60", "2.5", "0.07", "3"),
                Look(Glass, Dark, "0", "", "", "", "", "0.22", "2.5", "0.07", "3"),
                Look(Balloons, Light, "0.8", "8", "2", "0.4", "#1B1446@0.2", "0.55", "2.5", "0.10", "3"),
                Look(Balloons, Dark, "0.7", "7", "2", "0.6", "#E2ECFF@0.25", "0.35", "2.5", "0.10", "3")),
        };

        public static List<(Variant variant, string page, string ground)> Plan()
        {
            var plan = new List<(Variant, string, string)>();
            foreach (var v in Variants)
                foreach (string page in Pages) plan.Add((v, page, "camera"));
            return plan;
        }
    }
}
