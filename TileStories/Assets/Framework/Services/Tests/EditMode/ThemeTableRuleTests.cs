using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The theme table and its resolve against the Lab's own (theme.json, written by the Lab's exporter).
    // core/theme.js D.theme and themeResolve (the port of test10g's per-cell check): ThemeTableRule on the Lab's table resolves the six
    // looks the Lab resolved itself (LabThemeJson.Looks), name by name and in the Lab's order; the style catalogue, the Themes and the
    // materials read as the Lab holds them.
    [Category("Services")]
    public class ThemeTableRuleTests
    {
        private static ThemeTable Lab => LabThemeJson.Load().Table;

        // A look's picks (the style of the catalogue, every knob, the text step)
        public static Dictionary<string, string> Picks(int look) => new Dictionary<string, string>(LabThemeJson.Load().Looks[look].Picks);

        [Test]
        public void TheLabsTable_TheCatalogue_TheThemes_TheMaterials()
        {
            var t = Lab;
            CollectionAssert.AreEqual(new[] { "glass", "balloons" }, t.Styles, "the catalogue");
            CollectionAssert.AreEqual(new[] { "premium", "playful" }, t.Themes, "the Themes a visitor picks");
            Assert.AreEqual(("glass", "balloons"), (t.StyleOf("premium"), t.StyleOf("playful")), "Premium wears Glass, Playful Balloons");
            Assert.AreEqual("", t.StyleOf("glass"), "a style is no Theme");
            CollectionAssert.AreEqual(new[] { "light", "dark" }, t.ModeKeys);
            Assert.AreEqual("fredoka_semibold", t.Style("balloons").Type.DisplayFont, "Balloons' own display face");
            Assert.IsNull(t.Style("glass").Type, "Glass speaks in the theme's face");
            Assert.AreEqual(("heritage", "marigold"), (t.Style("glass").Own["accent"], t.Style("balloons").Own["accent"]), "each style's own accent (V7d: Marigold)");
            Assert.AreEqual(("glass", "balloon"), (t.MaterialOf("glass").Key, t.MaterialOf("balloons").Key), "the material each style wears");
            Assert.Greater(t.Style("glass").Palette.All.Count, 20, "Glass's reference palette");
            Assert.IsTrue(t.Style("balloons").Palette.All.All(p => p.Name.StartsWith("--ts-pal-balloons-")), "a palette names its style");
            CollectionAssert.AreEqual(new[] { "glass", "solid", "ink", "balloon", "paper", "wood", "brass", "scrim" }, t.Materials.Select(m => m.Key), "the eight materials");
            Assert.AreEqual(("on", "hand"), (t.Material("glass").Opt("volume"), t.Material("balloon").Opt("outline")), "the options' defaults");
            CollectionAssert.AreEquivalent(ThemeTable.KnobOrder.Where(k => k != "style").Concat(ThemeTable.StateOrder), t.Knobs.Select(o => o.Knob).Distinct(),
                "every knob but the style (the catalogue) and the sun state; no Glass, no Block cards (V7a)");
        }

        // AT-261: the Lab derives these from its retired over-glass; Unity holds its own (ThemeTableImport.UnityAhead)
        private static readonly string[] LabGlassDerived = { "--ts-tag", "--ts-wall-label" };

        [Test]
        public void EveryLook_EveryNameAndValue_AsTheLabResolvesIt()
        {
            var t = Lab;
            foreach (var look in LabThemeJson.Load().Looks)
            {
                var r = ThemeTableRule.Resolve(t, look.Mode, look.Picks, look.Picks["text"]);
                // - AT-261: the Lab's derived glass and the other retired names are not Unity's
                var values = look.Values.Where(w => !ThemeTableImport.Retired.Contains(w.Key) && !LabGlassDerived.Contains(w.Key)).ToList();
                var bad = values.Where(w => r[w.Key] != w.Value).Select(w => w.Key + " " + r[w.Key] + " != " + w.Value).Take(5).ToList();
                Assert.IsEmpty(bad, look.Name);
                CollectionAssert.AreEqual(values.Select(w => w.Key), r.Names.Where(n => n != "--ts-glass-media" && n != "--ts-glass-stage" && !ThemeTableImport.Retired.Contains(n) && !LabGlassDerived.Contains(n)), look.Name + ": the Lab's order");
            }
        }

        [Test]
        public void APlayfulLook_ItsOwnColours_SizesAndRoles()
        {
            var t = Lab;
            var own = Picks(3);
            var dark = ThemeTableRule.Resolve(t, "dark", own);
            Assert.AreEqual("#10173A", dark["--ts-bg"], "Balloons dark: azulejo navy");
            Assert.AreEqual("#FFB14A", dark["--ts-accent"], "its own Marigold");
            Assert.AreEqual("17px", dark["--ts-size-body"], "x1.0625, precomputed");
            Assert.AreEqual("16px", dark["--ts-radius-m"], "its own Round");
            Assert.AreEqual("#9A9181", dark["--ts-control-edge"], "a role: Clear's --ts-line, resolved");
            var quiet = ThemeTableRule.Resolve(t, "dark", new Dictionary<string, string>(own) { ["edges"] = "quiet" });
            Assert.AreEqual("#3C3A37", quiet["--ts-control-edge"], "Quiet: the hairline");
        }

        [Test]
        public void APremiumLook_ThePalettesFirst()
        {
            var r = ThemeTableRule.Resolve(Lab, "light", Picks(0));
            Assert.AreEqual("--ts-pal-glass-blue-650", r.Names[0], "every style's palette is laid first (a role names its own style's)");
        }

        [Test]
        public void TheTextStep_EverySizeTimesIt_ATenthOfAPixel_NeverUnderThe13ptFloor()
        {
            var t = Lab;
            var picks = Picks(0);
            var s = ThemeTableRule.Resolve(t, "light", picks, "s");
            Assert.AreEqual("14.4px", s["--ts-size-body"], "16 x 0.9");
            Assert.AreEqual("13px", s["--ts-size-eyebrow"], "13 x 0.9 = 11.7: the floor");
            Assert.AreEqual("16px", s["--ts-space-4"], "a space is no text size");
            Assert.AreEqual("16px", ThemeTableRule.Resolve(t, "light", picks, "phone")["--ts-size-body"], "Phone previews as M");
        }

        [Test]
        public void AnOptionTheTableLacks_LaysNothing()
        {
            var picks = Picks(0);
            picks["accent"] = "sunset";
            var r = ThemeTableRule.Resolve(Lab, "light", picks);
            Assert.AreEqual("#1E3A8A", r["--ts-accent"], "the mode's own accent");
            Assert.IsNull(r["--ts-nope"]);
        }

        [Test]
        public void Values_TheLabsForms()
        {
            CollectionAssert.AreEqual(new double[] { 20, 17, 13, 0.07 }, ThemeTableRule.Rgba("#14110D@0.07"));
            Assert.IsNull(ThemeTableRule.Rgba("--ts-line"));
            Assert.AreEqual("--ts-line", ThemeTableRule.RefOf("--ts-line"));
            Assert.IsNull(ThemeTableRule.RefOf("var(--ts-clear), var(--ts-sheet-open)"));
            Assert.AreEqual(16, ThemeTableRule.Leading("16px"));
            Assert.AreEqual(0.22, ThemeTableRule.Leading("0.22s"));
            Assert.AreEqual("25.5", ThemeTableRule.Number(25.5));
            Assert.AreEqual("19.2px", ThemeTableRule.Stepped("16px", 1.2));
        }
    }
}
