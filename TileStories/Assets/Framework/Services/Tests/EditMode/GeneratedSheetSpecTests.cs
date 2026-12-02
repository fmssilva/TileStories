using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The one generated sheet (core/theme.js applyTokens, themeTextRules, themeClasses; services/motion.js's cut rule; M2 step 0 #2):
    // the same rules, in the same order, with the same declarations as the Lab writes (LabThemeExpected.Sheet, written by the Lab);
    // root classes only; what USS writes and what it never does; the classes an app root carries
    [Category("Services")]
    public class GeneratedSheetSpecTests
    {
        private static List<SheetRule> Rules() => GeneratedSheetSpec.Rules(LabThemeFixture.Table());

        [Test]
        public void TheSheet_TheLabsRules_InItsOrder_WithItsDeclarations()
        {
            var mine = Rules().Where(r => !r.Selector.Contains(GeneratedSheetSpec.ReduceCutClass)).ToList();
            var lab = LabThemeExpected.Sheet;
            CollectionAssert.AreEqual(lab.Select(r => r[0]), mine.Select(r => r.Selector), "40 rules: modes, card and font, knobs, text steps");
            for (int i = 0; i < lab.Count; i++)
            {
                var want = lab[i].Skip(1).Select(d => (name: d.Substring(0, d.IndexOf(':')), value: d.Substring(d.IndexOf(':') + 1))).ToList();
                var got = mine[i].Declarations;
                CollectionAssert.AreEqual(want.Select(w => w.name), got.Select(g => g.Name), lab[i][0]);
                for (int k = 0; k < want.Count; k++)
                    if (got[k].Kind.HasValue)
                        Assert.AreEqual(want[k].value, got[k].Css, lab[i][0] + " " + want[k].name);
            }
        }

        [Test]
        public void TheCutRule_UnderTheReducedClassAndReduceCut_EveryDurationAtZero()
        {
            var rules = Rules();
            var cut = rules.Where(r => r.Selector.Contains(GeneratedSheetSpec.ReduceCutClass)).ToList();
            Assert.AreEqual(1, cut.Count);
            Assert.AreEqual(".ts-app.ts-theme-default.ts-motion-reduced.ts-reduce-cut", cut[0].Selector);
            CollectionAssert.AreEqual(LabThemeExpected.CutSet, cut[0].Declarations.Select(d => d.Name + ":" + d.Uss));
            Assert.Greater(rules.IndexOf(cut[0]), rules.FindIndex(r => r.Selector.EndsWith(".ts-motion-reduced")), "after the Reduced option it overrides");
        }

        [Test]
        public void EverySelector_RootClassesOnly()
        {
            var one = new Regex("^(\\.[a-z0-9-]+)+$");
            foreach (var r in Rules()) StringAssert.IsMatch(one.ToString(), r.Selector);
        }

        [Test]
        public void Uss_NeverALabOnlyTokenAShadowOrTheGradient_EasingsAsKeywords_ColoursAndRolesAsTheLabWrites()
        {
            var decl = Rules().SelectMany(r => r.Declarations).ToList();
            Assert.IsFalse(decl.Any(d => d.InUss && (d.Kind == TokenKind.Shadows || d.Kind == TokenKind.Gradients)));
            Assert.IsFalse(decl.Any(d => d.InUss && d.Name.StartsWith("--ts-layer-")), "the layers are Lab-only (child order)");
            Assert.IsTrue(decl.Any(d => d.InUss && d.Kind == TokenKind.Tints), "tints are numbers the sheet holds");
            var ease = decl.First(d => d.Name == "--ts-ease-emphasis");
            Assert.AreEqual(("ease-out-back", "cubic-bezier(.34,1.56,.64,1)"), (ease.Uss, ease.Css));
            Assert.AreEqual("rgba(20, 17, 13, 0.07)", decl.First(d => d.Name == "--ts-button-glass").Uss);
            Assert.AreEqual("rgb(244, 240, 232)", decl.First(d => d.Name == "--ts-bg").Uss, "Theme.default.uss's own form");
            Assert.AreEqual("var(--ts-line)", decl.First(d => d.Name == "--ts-control-edge").Uss);
            Assert.AreEqual("16px", decl.First(d => d.Name == "--ts-space-4").Uss);
        }

        [Test]
        public void ThePlayfulFace_AFontRuleOnItsStyleClass_TheBaseFaceOnTheRoot()
        {
            var rules = Rules();
            var root = rules.Where(r => r.Selector == ".ts-app.ts-theme-default").SelectMany(r => r.Declarations).ToList();
            Assert.AreEqual("atkinson_next_regular", root.First(d => d.Name == "--ts-font-body").Uss);
            Assert.AreEqual("fraunces_semibold", root.First(d => d.Name == "--ts-font-display").Uss);
            var playful = rules.Where(r => r.Selector == ".ts-app.ts-theme-default.ts-style-playful").SelectMany(r => r.Declarations).ToList();
            Assert.AreEqual("fredoka_semibold", playful.First(d => d.Name == "--ts-font-display").Uss);
            Assert.IsFalse(playful.Any(d => d.Name == "--ts-font-body"), "Playful keeps the body face");
            Assert.IsEmpty(GeneratedSheetSpec.Rules(LabThemeFixture.Table(), k => k != "fredoka_semibold")
                .Where(r => r.Selector == ".ts-app.ts-theme-default.ts-style-playful").SelectMany(r => r.Declarations).Where(d => d.Name.StartsWith("--ts-font")),
                "a face the library lacks writes no font token");
        }

        [Test]
        public void TheSunState_NotAKnob_LaidAfterTheKnobs_PlayfulsOwnBrightOverThePremiumOne()
        {
            CollectionAssert.AreEqual(LabThemeExpected.States, ThemeTable.StateOrder, "the Lab's THEME_STATES");
            CollectionAssert.IsEmpty(ThemeTable.KnobOrder.Intersect(ThemeTable.StateOrder), "a state has no cell and no scope slot");
            var sel = Rules().Select(r => r.Selector).ToList();
            const string root = ".ts-app.ts-theme-default";
            foreach (var s in new[] { ".ts-sun-bright.ts-style-playful" })
                Assert.Contains(root + s, sel);
            Assert.IsFalse(sel.Contains(root + ".ts-sun-normal"), "Normal lays nothing: an empty rule is not written");
            Assert.Greater(sel.IndexOf(root + ".ts-sun-bright"), sel.IndexOf(root + ".ts-wobble-doodle"), "after the last knob");
            Assert.Greater(sel.IndexOf(root + ".ts-sun-bright.ts-style-playful"), sel.IndexOf(root + ".ts-sun-bright"), "the style's own after the shared one");
            Assert.Less(sel.IndexOf(root + ".ts-sun-bright.ts-style-playful"), sel.IndexOf(root + ".ts-text-s"), "before the text steps");
            var glass = Rules().First(r => r.Selector == root + ".ts-sun-bright.ts-style-playful.ts-mode-light").Declarations.First(d => d.Name == "--ts-app-glass");
            Assert.AreEqual("rgba(255, 248, 236, 0.99)", glass.Uss);
        }

        [Test]
        public void TheRootClasses_TheModeEachKnobTheResolvedMotionTheStep_AndCutWhenAsked()
        {
            var t = LabThemeFixture.Table();
            var picks = ThemeTableRuleTests.Picks(LabThemeExpected.Looks[3][2]);
            var c = GeneratedSheetSpec.RootClasses(t, "dark", picks, MotionLevel.Reduced, "phone", false);
            Assert.AreEqual("ts-app ts-theme-default ts-mode-dark ts-style-playful ts-accent-cobalt ts-roundness-round ts-density-comfortable " +
                "ts-glass-solid ts-motion-reduced ts-edges-clear ts-cards-medium ts-shadows-standard ts-focus-accent " +
                "ts-depth-flat ts-voice-quiet ts-motif-soft ts-buttons-soft ts-wobble-sketchy ts-sun-normal ts-text-m", string.Join(" ", c),
                "the motion's class is the resolved level, not the pick (follow); Phone is M; the light state is Normal unless told");
            StringAssert.Contains(" ts-sun-bright ts-text-l", " " + string.Join(" ", GeneratedSheetSpec.RootClasses(t, "dark", picks, MotionLevel.Reduced, "l", false, "bright")), "Bright light: one class, before the step");
            Assert.AreEqual("ts-reduce-cut", GeneratedSheetSpec.RootClasses(t, "dark", picks, MotionLevel.Reduced, "l", true).Last());
            foreach (var k in ThemeTable.KnobOrder.Where(k => k != "motion"))
                Assert.IsNotNull(t.Option(k, picks[k]), "each knob's class names an option of the table: " + k);
        }
    }
}
