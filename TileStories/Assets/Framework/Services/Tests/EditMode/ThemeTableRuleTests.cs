using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The theme table and its resolve (core/theme.js D.theme and themeResolve; the Lab -> Unity parity test of M2 step 0 #1, the port
    // of test10g's per-cell check): the Lab's own resolve of six looks (LabThemeExpected, written by the Lab itself) against
    // ThemeTableRule on the Lab's table (LabThemeFixture)
    [Category("Services")]
    public class ThemeTableRuleTests
    {
        private static ThemeTable Lab => LabThemeFixture.Table();

        public static Dictionary<string, string> Picks(string text) =>
            text.Split(';').Select(p => p.Split('=')).ToDictionary(p => p[0], p => p[1]);

        private static IEnumerable<TokenDef> Every(ThemeTable t) =>
            t.Shared.All.Concat(t.Card.All).Concat(t.Modes.SelectMany(m => m.Tokens.All))
                .Concat(t.Knobs.SelectMany(o => o.Shared.All.Concat(o.Modes.SelectMany(m => m.Tokens.All)).Concat(o.Cut?.All ?? new TokenDef[0])));

        [Test]
        public void TheLabsTable_357Tokens_21Awaiting_15Knobs1State44Options_FourLooks()
        {
            var t = Lab;
            Assert.AreEqual(357, Every(t).Select(x => x.Name).Distinct().Count());
            Assert.AreEqual(21, Every(t).Where(x => x.State == TokenState.Awaiting).Select(x => x.Name).Distinct().Count(), "approved at the M2.0 gate");
            Assert.AreEqual(11, Every(t).Where(x => x.LabOnly).Select(x => x.Name).Distinct().Count(), "the shadows' geometry and the layers");
            Assert.AreEqual((122, 34, 201, 201), (t.Shared.All.Count, t.Card.All.Count, t.ModeOrNull("light").All.Count, t.ModeOrNull("dark").All.Count));
            Assert.AreEqual(44, t.Knobs.Count, "41 + the sun's three: normal, bright, bright for Playful");
            Assert.AreEqual(15 + 1, t.Knobs.Select(o => o.Knob).Distinct().Count(), "15 knobs and the sun state");
            CollectionAssert.AreEquivalent(ThemeTable.KnobOrder.Concat(ThemeTable.StateOrder), t.Knobs.Select(o => o.Knob).Distinct(), "the table lists accent first; the sheet lays them in KnobOrder");
            CollectionAssert.AreEqual(new[] { "premium", "playful" }, t.Styles);
            CollectionAssert.AreEqual(new[] { "light", "dark" }, t.ModeKeys);
            Assert.AreEqual("fredoka_semibold", t.Option("style", "playful").Type.DisplayFont);
            Assert.AreEqual("cobalt", t.Option("style", "playful").Own["accent"]);
        }

        [Test]
        public void EveryLook_EveryNameAndValue_AsTheLabResolvesIt()
        {
            var t = Lab;
            foreach (var look in LabThemeExpected.Looks)
            {
                var r = ThemeTableRule.Resolve(t, look[1], Picks(look[2]), Picks(look[2])["text"]);
                var want = look.Skip(3).Select(l => (name: l.Substring(0, l.IndexOf('=')), value: l.Substring(l.IndexOf('=') + 1))).ToList();
                var bad = want.Where(w => r[w.name] != w.value).Select(w => w.name + " " + r[w.name] + " != " + w.value).Take(5).ToList();
                Assert.IsEmpty(bad, look[0]);
                CollectionAssert.AreEqual(want.Select(w => w.name), r.Names, look[0] + ": the Lab's order");
            }
        }

        [Test]
        public void APlayfulLook_ItsOwnColours_SizesAndRoles()
        {
            var t = Lab;
            var own = Picks(LabThemeExpected.Looks[3][2]);
            var dark = ThemeTableRule.Resolve(t, "dark", own);
            Assert.AreEqual("#10173A", dark["--ts-bg"], "Playful dark: azulejo navy");
            Assert.AreEqual("#FFC83D", dark["--ts-accent"], "its own Cobalt");
            Assert.AreEqual("17px", dark["--ts-size-body"], "x1.0625, precomputed");
            Assert.AreEqual("16px", dark["--ts-radius-m"], "its own Round");
            Assert.AreEqual("0", dark["--ts-app-glass-blur"], "its own Solid");
            Assert.AreEqual("#9A9181", dark["--ts-control-edge"], "a role: Clear's --ts-line, resolved");
            var quiet = ThemeTableRule.Resolve(t, "dark", new Dictionary<string, string>(own) { ["edges"] = "quiet" });
            Assert.AreEqual("#3C3A37", quiet["--ts-control-edge"], "Quiet: the hairline");
        }

        [Test]
        public void TheTextStep_EverySizeTimesIt_ATenthOfAPixel_NeverUnderThe13ptFloor()
        {
            var t = Lab;
            var picks = Picks(LabThemeExpected.Looks[0][2]);
            var s = ThemeTableRule.Resolve(t, "light", picks, "s");
            Assert.AreEqual("14.4px", s["--ts-size-body"], "16 x 0.9");
            Assert.AreEqual("13px", s["--ts-size-eyebrow"], "13 x 0.9 = 11.7: the floor");
            Assert.AreEqual("16px", s["--ts-space-4"], "a space is no text size");
            var xl = ThemeTableRule.Resolve(t, "light", picks, "xl");
            Assert.AreEqual("54.4px", xl["--ts-size-hero"], "40 x 1.36");
            Assert.AreEqual("16px", ThemeTableRule.Resolve(t, "light", picks, "phone")["--ts-size-body"], "Phone previews as M");
        }

        [Test]
        public void AnOptionTheTableLacks_LaysNothing()
        {
            var t = Lab;
            var picks = Picks(LabThemeExpected.Looks[0][2]);
            picks["accent"] = "sunset";
            var r = ThemeTableRule.Resolve(t, "light", picks);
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
