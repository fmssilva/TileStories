using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The one generated sheet (core/theme.js applyTokens, themeTextRules, themeClasses; services/motion.js's cut rule; M2 step 0 #2):
    // the same rules, in the same order, with the same declarations as the Lab writes (theme.json's expected sheet, written by the Lab;
    // its format rules aside: Unity writes its own from the asset's formats); root classes only; what USS writes and what it never does;
    [Category("Services")]
    public class GeneratedSheetSpecTests
    {
        private static ThemeTable Table => LabThemeJson.Load().Table;
        private static List<SheetRule> Rules() => GeneratedSheetSpec.Rules(Table);

        private static readonly string[] UnityAhead = { "--ts-glass-media", "--ts-glass-stage", "--ts-subrow-line",
            "--ts-commands-rule", "--ts-commands-rule-lit",
            "--ts-period-face", "--ts-period-edge", "--ts-period-rule", "--ts-period-key-face", "--ts-period-key-edge", "--ts-period-lit-face" };

        [Test]
        public void TheSheet_TheLabsRules_InItsOrder_WithItsDeclarations()
        {
            var mine = Rules().Where(r => !r.Selector.Contains(GeneratedSheetSpec.ReduceCutClass)).ToList();
            // - AT-261: the Lab's derived glass rules (only retired names) Unity no longer writes
            var lab = LabThemeJson.Load().Sheet.Where(r => !r.Key.Contains(GeneratedSheetSpec.FormatClassPrefix)
                && !(r.Value.Count > 0 && r.Value.All(d => ThemeTableImport.Retired.Contains(d.Substring(0, d.IndexOf(':')))))).ToList();
            Assert.Greater(lab.Count, 60, "precondition: the Lab's sheet");
            // - AT-261: ...and the rule written for those retired names alone (with Unity's ahead values)
            var labKeys = new HashSet<string>(lab.Select(r => r.Key));
            mine = mine.Where(r => labKeys.Contains(r.Selector) || !r.Declarations.Where(d => d.InUss).All(d => ThemeTableImport.Retired.Contains(d.Name)
                || UnityAhead.Contains(d.Name) || ThemeTableImport.UnityAhead.Contains(d.Name) || GeneratedSheetSpec.UnityOnlyDeclarations.Contains(d.Name))).ToList();
            CollectionAssert.AreEqual(lab.Select(r => r.Key), mine.Select(r => r.Selector), "the palettes, modes, card and font, the styles and knobs, the glass, text steps");
            for (int i = 0; i < lab.Count; i++)
            {
                var want = lab[i].Value.Select(d => (name: d.Substring(0, d.IndexOf(':')), value: d.Substring(d.IndexOf(':') + 1))).ToList();
                var got = mine[i].Declarations.Where(d => !UnityAhead.Contains(d.Name) && !GeneratedSheetSpec.UnityOnlyDeclarations.Contains(d.Name)).ToList();
                CollectionAssert.AreEqual(want.Select(w => w.name), got.Select(g => g.Name), lab[i].Key);
                for (int k = 0; k < want.Count; k++)
                    if (got[k].Kind.HasValue)
                        Assert.AreEqual(want[k].value, got[k].Css, lab[i].Key + " " + want[k].name);
            }
        }

        [Test]
        public void TheCutRule_UnderTheReducedClassAndReduceCut_EveryDurationAtZero()
        {
            var rules = Rules();
            var cut = rules.Where(r => r.Selector.Contains(GeneratedSheetSpec.ReduceCutClass)).ToList();
            Assert.AreEqual(1, cut.Count);
            Assert.AreEqual(".ts-app.ts-theme-default.ts-motion-reduced.ts-reduce-cut", cut[0].Selector);
            CollectionAssert.AreEqual(LabThemeJson.Load().CutSet, cut[0].Declarations.Select(d => d.Name + ":" + d.Uss));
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
            Assert.AreEqual("rgba(5, 7, 11, 0.1)", decl.First(d => d.Name == "--ts-press-shade").Uss);
            Assert.AreEqual("var(--ts-pal-glass-stone-50-c)", decl.First(d => d.Name == "--ts-bg").Uss, "a role names its palette colour (V7a)");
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
            var playful = rules.Where(r => r.Selector == ".ts-app.ts-theme-default.ts-style-balloons").SelectMany(r => r.Declarations).ToList();
            Assert.AreEqual("fredoka_semibold", playful.First(d => d.Name == "--ts-font-display").Uss);
            Assert.IsFalse(playful.Any(d => d.Name == "--ts-font-body"), "Playful keeps the body face");
            Assert.IsEmpty(GeneratedSheetSpec.Rules(Table, k => k != "fredoka_semibold")
                .Where(r => r.Selector == ".ts-app.ts-theme-default.ts-style-balloons").SelectMany(r => r.Declarations).Where(d => d.Name.StartsWith("--ts-font")),
                "a face the library lacks writes no font token");
        }

        [Test]
        public void TheSunState_NotAKnob_LaidAfterTheKnobs_PlayfulsOwnBrightOverThePremiumOne()
        {
            CollectionAssert.AreEqual(LabThemeJson.Load().States, ThemeTable.StateOrder, "the Lab's THEME_STATES");
            CollectionAssert.IsEmpty(ThemeTable.KnobOrder.Intersect(ThemeTable.StateOrder), "a state has no cell and no scope slot");
            var sel = Rules().Select(r => r.Selector).ToList();
            const string root = ".ts-app.ts-theme-default";
            foreach (var s in new[] { ".ts-sun-bright.ts-style-balloons" })
                Assert.Contains(root + s, sel);
            Assert.IsFalse(sel.Contains(root + ".ts-sun-normal"), "Normal lays nothing: an empty rule is not written");
            Assert.Greater(sel.IndexOf(root + ".ts-sun-bright"), sel.IndexOf(root + ".ts-wobble-doodle"), "after the last knob");
            Assert.Greater(sel.IndexOf(root + ".ts-sun-bright.ts-style-balloons"), sel.IndexOf(root + ".ts-sun-bright"), "the style's own after the shared one");
            Assert.Less(sel.IndexOf(root + ".ts-sun-bright.ts-style-balloons"), sel.IndexOf(root + ".ts-text-s"), "before the text steps");
            Assert.IsTrue(sel.Contains(root + ".ts-sun-bright.ts-style-balloons.ts-mode-light"), "Balloons' own bright, per mode");
        }

        [Test]
        public void TheGlass_NoDerivedGlassRule_TheFacesAreTheStylesOwnTokens()
        {
            // AT-261 (U-CL KIT-AUDIT): the derived over/read/tab glass is retired; every face is a token of the style's own mode set
            const string root = ".ts-app.ts-theme-default";
            var rules = Rules();
            Assert.IsFalse(rules.Any(r => r.Selector.StartsWith(root + ".ts-style-") && r.Selector.EndsWith(".ts-sun-bright")
                && r.Declarations.Any(d => ThemeTableImport.Retired.Contains(d.Name))), "no derived glass under Bright light");
            Assert.AreEqual(root, rules[0].Selector, "the palettes first, on the root");
            Assert.IsTrue(rules[0].Declarations.All(d => d.Name.StartsWith("--ts-pal-")), "every style's palette, whatever the style shown");
        }

        [Test]
        public void TheRootClasses_TheModeEachKnobTheResolvedMotionTheStep_AndCutWhenAsked()
        {
            var t = Table;
            var picks = ThemeTableRuleTests.Picks(3);
            var c = GeneratedSheetSpec.RootClasses(t, "dark", picks, MotionLevel.Reduced, "phone", false);
            Assert.AreEqual("ts-app ts-theme-default ts-mode-dark ts-style-balloons ts-accent-marigold ts-roundness-round ts-density-comfortable " +
                "ts-motion-reduced ts-edges-clear ts-shadows-standard ts-focus-accent " +
                "ts-depth-flat ts-voice-quiet ts-motif-soft ts-buttons-soft ts-wobble-sketchy ts-sun-normal ts-text-m " +
                "ts-frames-gen ts-touch-tape ts-touch-post ts-touch-catdot", string.Join(" ", c),
                "the motion's class is the resolved level, not the pick (follow); Phone is M; the light state is Normal unless told; Balloon's touches");
            var glass = GeneratedSheetSpec.RootClasses(t, "light", ThemeTableRuleTests.Picks(0), MotionLevel.Follow, "m", false);
            CollectionAssert.Contains(glass, "ts-glass-vol", "Glass's Volume (On by default)");
            CollectionAssert.IsEmpty(glass.Where(x => x.StartsWith("ts-touch-") || x == "ts-frames-gen"), "a style wearing Glass has no Balloon touches");
            StringAssert.Contains(" ts-sun-bright ts-text-l", " " + string.Join(" ", GeneratedSheetSpec.RootClasses(t, "dark", picks, MotionLevel.Reduced, "l", false, "bright")), "Bright light: one class, before the step");
            Assert.AreEqual("ts-reduce-cut", GeneratedSheetSpec.RootClasses(t, "dark", picks, MotionLevel.Reduced, "l", true).Last());
            foreach (var k in ThemeTable.KnobOrder.Where(k => k != "motion"))
                Assert.IsNotNull(t.Option(k, picks[k]), "each knob's class names an option of the table: " + k);
        }
    }
}
