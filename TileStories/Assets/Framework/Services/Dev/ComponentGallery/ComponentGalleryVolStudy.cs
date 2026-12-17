// U-CL VOL (plans/U-CL-VOL/plan.md; AT-234, AT-233), dev only: f38 the V7l volume (light B ST-53, dark A ST-55) on every TsVolume kind, all four looks.
// r = the V7l page's glass, solid and chosen tokens 1:1; 1 = flat faces, the V7l line and rim with the contour graded lit top to dark foot;
// 2 = option 1 with the contour thicker; Playful keeps its hand line as the contour and wears the graded light inside it; defaults unchanged.
using System.Collections.Generic;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryVolStudy
    {
        public const string Family = "f38";
        public static readonly string[] Pages = { "item", "settings", "guide", "world" };

        private const string Ink = "20,17,13", Navy = "14,36,102", Pale = "214,226,255";

        private readonly struct Edge
        {
            public readonly string Line, RimTop, RimFoot, Foot;
            public readonly float LineW, RimW;
            public Edge(string line, float lineW, string rimTop, string rimFoot, float rimW, string foot)
            { Line = line; LineW = lineW; RimTop = rimTop; RimFoot = rimFoot; RimW = rimW; Foot = foot; }
        }

        private readonly struct Thread
        {
            public readonly string Top, Foot;
            public readonly float W;
            public Thread(string top, string foot, float w) { Top = top; Foot = foot; W = w; }
        }

        private static string F(float v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture);

        private static string Rgba(string rgb, float a) => "rgba(" + rgb + "," + F(a) + ")";

        private static string Volume(Edge e, float k) =>
            "inset 0 " + F(e.LineW) + "px 0 " + e.Line + ", inset 0 0 0 " + F(e.RimW + k) + "px linear-gradient(" + e.RimTop + ", " + e.RimFoot + ")"
            + (e.Foot == null ? "" : ", inset 0 -1px 0 " + e.Foot);

        private static string Drop(Thread t, float k, string drop) =>
            (t.Top == null ? "" : "0 0 0 " + F(t.W + k / 2f) + "px linear-gradient(" + t.Top + ", " + t.Foot + ")") + (drop == null ? "" : (t.Top == null ? "" : ", ") + drop);

        private static readonly Edge LightGlass = new("#FFFFFF", 2f, "#FFFFFF", Rgba("255,255,255", .35f), 1.5f, Rgba(Ink, .16f));
        private static readonly Edge LightSolid = new("#FFFFFF", 2f, "#FFFFFF", Rgba("255,255,255", .35f), 1.5f, Rgba(Ink, .14f));
        private static readonly Edge LightNested = new("#FFFFFF", 1.5f, "#FFFFFF", Rgba("255,255,255", .45f), 1f, Rgba(Ink, .12f));
        private static readonly Thread LightGlassThread = new(Rgba(Ink, .18f), Rgba(Ink, .42f), 1f);
        private static readonly Thread LightSolidThread = new(Rgba(Ink, .16f), Rgba(Ink, .36f), 1f);
        private static readonly Thread LightNestedThread = new(Rgba(Ink, .12f), Rgba(Ink, .30f), 1f);
        private const string LightGlassDrop = "0 3px 6px rgba(20,17,13,.20), 0 22px 40px -12px rgba(20,17,13,.44)";
        private const string LightSolidDrop = "0 3px 6px rgba(20,17,13,.18), 0 22px 40px -12px rgba(20,17,13,.40)";
        private const string LightNestedDrop = "0 1px 1px rgba(20,17,13,.10), 0 4px 8px -3px rgba(20,17,13,.24)";
        private const string LightControlDrop = "0 1px 2px rgba(20,17,13,.20), 0 3px 6px -2px rgba(20,17,13,.22)";
        private const string LightWorldGlow = "0 0 10px 2px rgba(255,255,255,.75)";

        private static readonly Edge DarkGlass = new(Rgba("255,255,255", .85f), 1f, Rgba("255,255,255", .36f), Rgba("255,255,255", .12f), 1f, Rgba("0,0,0", .45f));
        private static readonly Edge DarkSolid = new(Rgba("255,255,255", .5f), 1f, Rgba("255,255,255", .20f), Rgba("255,255,255", .06f), 1f, Rgba("0,0,0", .40f));
        private static readonly Edge DarkChosen = new(Rgba("255,255,255", .5f), 1f, Rgba("255,255,255", .30f), Rgba("255,255,255", .10f), 1f, null);
        private static readonly Thread DarkGlassThread = new(Rgba("0,0,0", .35f), Rgba("0,0,0", .65f), 1f);
        private static readonly Thread DarkSolidThread = new(Rgba("0,0,0", .30f), Rgba("0,0,0", .60f), 1f);
        private const string DarkGlassDrop = "0 2px 4px rgba(0,0,0,.4), 0 14px 30px -8px rgba(0,0,0,.6)";
        private const string DarkSolidDrop = "0 2px 4px rgba(0,0,0,.40), 0 14px 30px -10px rgba(0,0,0,.60)";
        private const string DarkShortDrop = "0 2px 4px rgba(0,0,0,.40), 0 6px 12px -4px rgba(0,0,0,.50)";
        private const string DarkWorldGlow = "0 0 10px 2px rgba(255,248,236,.28)";

        private static readonly Edge PlayLight = new(Rgba("255,255,255", .9f), 2f, Rgba("255,255,255", .8f), Rgba("255,255,255", 0f), 1.5f, Rgba(Navy, .18f));
        private static readonly Edge PlayLightControl = new(Rgba("255,255,255", .75f), 2f, Rgba("255,255,255", .6f), Rgba("255,255,255", 0f), 1.5f, Rgba(Navy, .18f));
        private static readonly Edge PlayDark = new(Rgba(Pale, .7f), 1.5f, Rgba(Pale, .35f), Rgba(Pale, 0f), 1.5f, Rgba("0,0,0", .35f));
        private static readonly Edge PlayDarkNested = new(Rgba(Pale, .8f), 1.5f, Rgba(Pale, .45f), Rgba(Pale, 0f), 1.5f, Rgba("0,0,0", .35f));
        private static readonly Edge PlayDarkControl = new(Rgba(Pale, .6f), 1.5f, Rgba(Pale, .3f), Rgba(Pale, 0f), 1f, Rgba("0,0,0", .35f));
        private static readonly Thread NoThread = new(null, null, 0f);

        private static Cell L(string kind, string part, string value) => new(Glass, Light, "--ts-" + kind + "-" + part, value);
        private static Cell D(string kind, string part, string value) => new(Glass, Dark, "--ts-" + kind + "-" + part, value);
        private static Cell PL(string kind, string part, string value) => new(Balloons, Light, "--ts-" + kind + "-" + part, value);
        private static Cell PD(string kind, string part, string value) => new(Balloons, Dark, "--ts-" + kind + "-" + part, value);

        private static Variant V(string key, string name, IEnumerable<Cell> cells)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = AllLooks };
            v.Cells.AddRange(cells);
            return v;
        }

        private static IEnumerable<Cell> Reference()
        {
            yield return L("glass", "volume", "inset 0 2px 0 #FFFFFF, inset 0 0 0 1.5px #FFFFFF, inset 0 34px 26px -18px #FFFFFF, inset 0 -24px 26px -14px rgba(20,17,13,.30), inset 0 -1px 0 rgba(20,17,13,.16)");
            yield return L("glass", "drop", "0 0 0 1px rgba(20,17,13,.30), " + LightGlassDrop);
            yield return L("solid", "volume", "inset 0 2px 0 #FFFFFF, inset 0 0 0 1.5px #FFFFFF, inset 0 -26px 28px -16px rgba(20,17,13,.14), inset 0 -1px 0 rgba(20,17,13,.14)");
            yield return L("solid", "drop", "0 0 0 1px rgba(20,17,13,.26), " + LightSolidDrop);
            yield return D("glass", "volume", "inset 0 1px 0 rgba(255,255,255,.85), inset 0 0 0 1px rgba(255,255,255,.24), inset 0 18px 20px -14px rgba(255,255,255,.18), inset 0 -16px 20px -10px rgba(0,0,0,.55)");
            yield return D("glass", "drop", "0 0 0 1px rgba(0,0,0,.5), " + DarkGlassDrop);
            yield return D("solid", "volume", "inset 0 1px 0 rgba(255,255,255,.5), inset 0 0 0 1px rgba(255,255,255,.13), inset 0 18px 20px -14px rgba(255,255,255,.08)");
            yield return D("solid", "drop", "0 0 0 1px rgba(0,0,0,.45), " + DarkSolidDrop);
            yield return D("chosen", "volume", "inset 0 1px 0 rgba(255,255,255,.5), inset 0 0 0 1px rgba(255,255,255,.2), 0 2px 6px rgba(0,0,0,.5)");
        }

        private static IEnumerable<Cell> Graded(float k)
        {
            yield return L("glass", "volume", Volume(LightGlass, k)); yield return L("glass", "drop", Drop(LightGlassThread, k, LightGlassDrop));
            yield return L("world", "volume", Volume(LightGlass, k)); yield return L("world", "drop", Drop(LightGlassThread, k, LightGlassDrop + ", " + LightWorldGlow));
            yield return L("solid", "volume", Volume(LightSolid, k)); yield return L("solid", "drop", Drop(LightSolidThread, k, LightSolidDrop));
            yield return L("nested", "volume", Volume(LightNested, k)); yield return L("nested", "drop", Drop(LightNestedThread, k, LightNestedDrop));
            yield return L("control", "volume", Volume(LightSolid, k)); yield return L("control", "drop", Drop(LightSolidThread, k, LightControlDrop));
            yield return L("raised", "volume", Volume(LightSolid, k)); yield return L("raised", "drop", Drop(LightSolidThread, k, LightControlDrop));

            yield return D("glass", "volume", Volume(DarkGlass, k)); yield return D("glass", "drop", Drop(DarkGlassThread, k, DarkGlassDrop));
            yield return D("world", "volume", Volume(DarkGlass, k)); yield return D("world", "drop", Drop(DarkGlassThread, k, DarkGlassDrop + ", " + DarkWorldGlow));
            yield return D("solid", "volume", Volume(DarkSolid, k)); yield return D("solid", "drop", Drop(DarkSolidThread, k, DarkSolidDrop));
            yield return D("nested", "volume", Volume(DarkSolid, k)); yield return D("nested", "drop", Drop(DarkSolidThread, k, "0 2px 4px rgba(0,0,0,.35)"));
            yield return D("control", "volume", Volume(DarkSolid, k)); yield return D("control", "drop", Drop(DarkSolidThread, k, DarkShortDrop));
            yield return D("raised", "volume", Volume(DarkSolid, k)); yield return D("raised", "drop", Drop(DarkSolidThread, k, DarkShortDrop));
            yield return D("chosen", "volume", Volume(DarkChosen, k) + ", 0 2px 6px rgba(0,0,0,.5)");

            yield return PL("glass", "volume", Volume(PlayLight, k)); yield return PL("nested", "volume", Volume(PlayLight, k));
            yield return PL("control", "volume", Volume(PlayLightControl, k)); yield return PL("control", "drop", Drop(NoThread, k, "0 2px 4px -1px " + Rgba(Navy, .22f)));
            yield return PD("glass", "volume", Volume(PlayDark, k)); yield return PD("nested", "volume", Volume(PlayDarkNested, k));
            yield return PD("control", "volume", Volume(PlayDarkControl, k)); yield return PD("control", "drop", Drop(NoThread, k, "0 2px 4px -1px rgba(0,0,0,.45)"));
        }

        public static readonly List<Variant> Variants = new()
        {
            V("t", "Today", new Cell[0]),
            V("r", "Reference: the V7l page's tokens 1:1 (light B, dark A), its body shading too", Reference()),
            V("1", "Option 1: flat faces, the V7l line and rim, the contour graded lit top to dark foot", Graded(0f)),
            V("2", "Option 2 (rec.): option 1 with the contour 1 px thicker (thread +0.5 px)", Graded(1f)),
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
