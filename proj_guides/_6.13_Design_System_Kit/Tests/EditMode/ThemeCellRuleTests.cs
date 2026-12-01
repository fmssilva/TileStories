using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // A design cell for style x mode (core/theme.js wallThemeAt, themeStyleOwn; core/scope.js pv and scopeOwn; world/on-tap.js's Line,
    // scopeDeclare("D.app.onTap.line", "design", Premium Straight / Playful Spring); test15j [world]: the Line's cell per style)
    public class ThemeCellRuleTests
    {
        private static readonly ScopeDimensions Dims = new ScopeDimensions(new[] { "premium", "playful" }, new[] { "light", "dark" }, null, null, null);

        // On tap's Line (App › 1.3 › On tap › Line): Straight, Spring or None, each style's own
        public static readonly KnobDef Line = new KnobDef("line", "app.onTap.line", "Line", new[] { "straight", "spring", "none" },
            new Dictionary<string, string> { ["premium"] = "straight", ["playful"] = "spring" });

        private static List<ScopeCell> Cells(params (string style, string mode, string value)[] c) =>
            c.Select(x => new ScopeCell("style:" + x.style + "|mode:" + x.mode, x.value)).ToList();

        [Test]
        public void OnTapsLine_EmptyCells_EachStylesOwn_PremiumStraight_PlayfulSpring()
        {
            Assert.AreEqual("straight", ThemeCellRule.Resolve(Line, null, null, "premium", "dark").Value);
            var spring = ThemeCellRule.Resolve(Line, new List<ScopeCell>(), null, "playful", "light");
            Assert.AreEqual(("spring", CellSource.StyleOwn), (spring.Value, spring.Source));
            var none = ThemeCellRule.Resolve(new KnobDef("x", "app.x", "X", new[] { "a" }, null), null, null, "premium", "light");
            Assert.AreEqual(("", CellSource.None), (none.Value, none.Source), "a style declaring nothing: nothing");
        }

        [Test]
        public void ACell_WinsForItsStyleAndModeOnly()
        {
            var app = Cells(("playful", "dark", "none"));
            Assert.AreEqual(("none", CellSource.App), (ThemeCellRule.Resolve(Line, app, null, "playful", "dark").Value, ThemeCellRule.Resolve(Line, app, null, "playful", "dark").Source));
            Assert.AreEqual("spring", ThemeCellRule.Resolve(Line, app, null, "playful", "light").Value, "another mode's cell is never read");
            Assert.AreEqual("straight", ThemeCellRule.Resolve(Line, app, null, "premium", "dark").Value);
        }

        [Test]
        public void TheWallsSlot_WinsOverTheAppsWhole_AnEmptyWallCellShowsTheStylesOwn_NotTheApps()
        {
            var app = Cells(("premium", "light", "none"), ("premium", "dark", "none"));
            var wall = Cells(("premium", "light", "spring"));
            var lit = ThemeCellRule.Resolve(Line, app, wall, "premium", "light");
            Assert.AreEqual(("spring", CellSource.Wall), (lit.Value, lit.Source));
            var dark = ThemeCellRule.Resolve(Line, app, wall, "premium", "dark");
            Assert.AreEqual(("straight", CellSource.StyleOwn), (dark.Value, dark.Source), "the wall declares the slot: its empty cell is the style's own");
            Assert.AreEqual("none", ThemeCellRule.Resolve(Line, app, null, "premium", "dark").Value, "no wall slot: the app's");
        }

        [Test]
        public void ACellNamingNoOption_ShowsTheStylesOwn_AndTheEditorNamesIt()
        {
            var app = Cells(("playful", "light", "wiggly"));
            var r = ThemeCellRule.Resolve(Line, app, null, "playful", "light");
            Assert.AreEqual(("spring", CellSource.StyleOwn, "wiggly"), (r.Value, r.Source, r.Unknown));
            Assert.AreEqual(new[] { "Line (playful, light): \"wiggly\" is not one of its options (straight, spring, none); it shows the style's own" },
                ThemeCellRule.Problems(Line, app, Dims));
            Assert.IsEmpty(ThemeCellRule.Problems(Line, ThemeCellRule.Full(Line, Dims), Dims));
        }

        [Test]
        public void TheThemesKnobs_ReadFromTheTable_EachStylesOwnFromItsStyleOption()
        {
            var knobs = ThemeCellRule.KnobsOf(LabThemeFixture.Table());
            CollectionAssert.AreEqual(ThemeTable.KnobOrder.Skip(1), knobs.Select(k => k.Key), "the fourteen slots (the Lab's SCOPE_KNOB_SLOTS)");
            CollectionAssert.AreEqual(ScopeDeclarations.KnobSlots, knobs.Select(k => k.Key).Take(ScopeDeclarations.KnobSlots.Length), "the M2 kit's nine scope slots come first; its list awaits the five L1b knobs");
            var accent = knobs.First(k => k.Key == "accent");
            CollectionAssert.AreEqual(new[] { "heritage", "azulejo", "terracotta", "garden", "cobalt" }, accent.Options);
            Assert.AreEqual(("heritage", "cobalt"), (accent.OwnByStyle["premium"], accent.OwnByStyle["playful"]));
            var at = ThemeCellRule.KnobsAt(knobs, new Dictionary<string, List<ScopeCell>> { ["accent"] = Cells(("premium", "dark", "garden")) }, null);
            var premiumDark = at("premium", "dark");
            Assert.AreEqual(("garden", "soft", "blur"), (premiumDark["accent"], premiumDark["roundness"], premiumDark["glass"]));
            var playful = at("playful", "light");
            Assert.AreEqual(("cobalt", "round", "solid"), (playful["accent"], playful["roundness"], playful["glass"]));
        }

        [Test]
        public void TheFiveL1bKnobs_DepthVoiceMotifButtonsWobble_EachStylesOwnDefault()
        {
            var knobs = ThemeCellRule.KnobsOf(LabThemeFixture.Table());
            var at = ThemeCellRule.KnobsAt(knobs, null, null);
            foreach (var mode in new[] { "light", "dark" })
            {
                var p = at("premium", mode);
                Assert.AreEqual("layered,editorial,arch,accent,neat", string.Join(",", new[] { "depth", "voice", "motif", "buttons", "wobble" }.Select(k => p[k])), "Premium, " + mode);
                var f = at("playful", mode);
                Assert.AreEqual("flat,quiet,soft,soft,sketchy", string.Join(",", new[] { "depth", "voice", "motif", "buttons", "wobble" }.Select(k => f[k])), "Playful, " + mode);
            }
            CollectionAssert.AreEqual(new[] { "flat", "layered", "deep" }, knobs.First(k => k.Key == "depth").Options);
            CollectionAssert.AreEqual(new[] { "neat", "sketchy", "doodle" }, knobs.First(k => k.Key == "wobble").Options);
        }

        [Test]
        public void ANewField_EveryCellTheStylesOwn_InEveryMode()
        {
            var full = ThemeCellRule.Full(Line, Dims);
            CollectionAssert.AreEqual(new[] { "style:premium|mode:light=straight", "style:premium|mode:dark=straight", "style:playful|mode:light=spring", "style:playful|mode:dark=spring" },
                full.Select(c => c.key + "=" + c.value));
        }
    }
}
