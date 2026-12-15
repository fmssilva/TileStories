using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Editor;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The theme stylesheet is GENERATED from the theme asset and committed (_3.3 R12.1): a stale one would ship colours the asset no
    // longer holds, and C# (ThemeResolver, reading the asset) would then disagree with what the screen draws. These tests hold the
    // committed file to what the generator makes of the committed asset NOW, and prove the check can fail.
    [Category("Services")]
    public class ThemeUssStaleTests
    {
        private const string AssetPath = FrameworkPaths.ThemeDefaultAsset;

        private static ThemeAsset Theme()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(AssetPath);
            Assert.IsNotNull(theme, "the default theme lives at " + AssetPath + " (ThemeController loads it from Resources)");
            return theme;
        }

        private static string Committed(ThemeAsset theme)
        {
            string path = ThemeUssGenerator.PathFor(theme);
            Assert.IsTrue(File.Exists(path), path + " is committed (a build reads it through TileStoriesTheme.tss)");
            // - git may hand the file back with CRLF on Windows: the generator writes LF
            return File.ReadAllText(path).Replace("\r\n", "\n");
        }

        [Test]
        public void TheCommittedThemeStylesheet_IsWhatTheGeneratorMakesOfTheAsset()
        {
            var theme = Theme();
            string committed = Committed(theme), now = ThemeUssGenerator.Generate(theme, AssetPath);
            if (committed == now) return;
            string[] a = committed.Split('\n'), b = now.Split('\n');
            int line = Enumerable.Range(0, Mathf.Min(a.Length, b.Length)).FirstOrDefault(i => a[i] != b[i]);
            Assert.Fail(ThemeUssGenerator.PathFor(theme) + " is STALE: press Regenerate USS on " + AssetPath + ". First difference at line " +
                        (line + 1) + ":\n  committed: " + (line < a.Length ? a[line] : "<end>") + "\n  asset now: " + (line < b.Length ? b[line] : "<end>"));
        }

        // - not vacuous: a value changed in the asset changes exactly its own line of the output (a generator that ignored the asset, or
        //   wrote a constant, would pass the test above forever)
        // A colour one mode lacks would paint transparent in that mode only, silently (R8 S1): the generator refuses it, naming it
        [Test]
        public void TheGenerator_RefusesModesThatDoNotDefineTheSameColours()
        {
            var copy = Object.Instantiate(Theme());
            try
            {
                var dark = copy.Mode(CardOptions.ModeDark).tokens.colours;
                int hair = dark.FindIndex(t => t.name == "--ts-hair");
                Assert.GreaterOrEqual(hair, 0, "precondition: dark holds --ts-hair");
                dark.RemoveAt(hair);
                var refused = Assert.Throws<System.ArgumentException>(() => ThemeUssGenerator.Generate(copy, AssetPath));
                StringAssert.Contains("--ts-hair", refused.Message, "the refusal names the colour");
                StringAssert.Contains("'dark'", refused.Message, "and the mode that lacks it");
            }
            finally { Object.DestroyImmediate(copy); }
        }

        // The accent is a role (var(--ts-pal-...)): its value lives in the palette colour it reads, so that colour's own line is the one that
        // changes, and every role reading it follows through var() with no line of its own
        [Test]
        public void AValueChangedInTheAsset_ChangesExactlyItsOwnLine()
        {
            var copy = Object.Instantiate(Theme());
            try
            {
                var accent = copy.Mode(copy.DefaultMode).tokens.colours.Find(t => t.name == "--ts-accent");
                StringAssert.StartsWith("--ts-pal-", accent.role, "precondition: the default mode's --ts-accent reads a palette colour");
                var palette = copy.Styles.Select(s => s.palette.colours).First(c => c.Exists(t => t.name == accent.role));
                int at = palette.FindIndex(t => t.name == accent.role);
                var token = palette[at];
                Assert.IsTrue(string.IsNullOrEmpty(token.role), "precondition: " + accent.role + " is a plain value");
                token.value = new Color(1f, 0f, 1f, 0.5f);
                palette[at] = token;

                string[] before = ThemeUssGenerator.Generate(Theme(), AssetPath).Split('\n'), after = ThemeUssGenerator.Generate(copy, AssetPath).Split('\n');
                Assert.AreEqual(before.Length, after.Length, "the same lines");
                var changed = Enumerable.Range(0, before.Length).Where(i => before[i] != after[i]).ToList();
                Assert.AreEqual(1, changed.Count, "exactly one line changes");
                Assert.AreEqual("    " + accent.role + ": rgba(255, 0, 255, 0.5);", after[changed[0]], "the palette colour's line, with the new value");
                Assert.IsTrue(after.Contains("    --ts-accent: var(" + accent.role + ");"), "the accent follows it through var()");
            }
            finally { Object.DestroyImmediate(copy); }
        }

        [Test]
        public void TheDefaultTheme_OpensInItsLightMode_OneRulePerModeOnTheMarkedAppRoot()
        {
            var theme = Theme();
            Assert.AreEqual(ThemeController.DefaultThemeKey, theme.Key, "the asset is the framework's default theme");
            Assert.IsNotNull(theme.Mode(theme.DefaultMode), "its default mode is one of its modes");
            Assert.AreEqual(CardOptions.ModeLight, theme.DefaultMode, "light is the default (_3.3 R1)");
            CollectionAssert.AreEquivalent(CardOptions.Modes, theme.ModeKeys, "the theme has exactly the modes the Default Mode row offers");
            string text = Committed(theme);
            StringAssert.StartsWith("/* GENERATED from " + AssetPath, text, "the header names the asset it was generated from");
            foreach (var mode in theme.Modes)
                Assert.AreEqual(1, text.Split('\n').Count(l => l == ".ts-app.ts-theme-" + theme.Key + ".ts-mode-" + mode.key + " {"),
                    mode.key + ": one rule on the root ThemeController marks");
        }

        // The type roles (_3.3 P4.3, R12.3): the two faces (and their halo twins) as tokens on the marked root, pointing at the UI Toolkit
        // assets of the theme's keys (read from the library, not re-typed); the body face as the root's font; the display face on exactly
        // the asset's selectors
        [Test]
        public void TheTypeRoles_AreGenerated_BodyOnTheRoot_DisplayOnExactlyItsSelectors()
        {
            var theme = Theme();
            var type = theme.Type;
            Assert.IsNotNull(type.fontLibrary, "precondition: the default theme names its font library");
            string body = AssetDatabase.GetAssetPath(type.fontLibrary.GetUiFont(type.bodyFont));
            string display = AssetDatabase.GetAssetPath(type.fontLibrary.GetUiFont(type.displayFont));
            string medium = AssetDatabase.GetAssetPath(type.fontLibrary.GetUiFont(type.bodyMediumFont));
            StringAssert.EndsWith(" UITK.asset", body, "precondition: the body key has its UI Toolkit asset");
            StringAssert.EndsWith(" UITK.asset", display, "precondition: the display key has its UI Toolkit asset");

            var lines = Committed(theme).Split('\n').ToList();
            string root = ".ts-app.ts-theme-" + theme.Key;
            int rule = lines.IndexOf(root + " {");
            Assert.GreaterOrEqual(rule, 0, "one rule on the theme's root, whatever the mode");
            // - each face's halo twin beside it (only the hero words' back labels draw it, _3.3 P3e)
            string Halo(string ui) => ui.Substring(0, ui.Length - " UITK.asset".Length) + " UITK Halo.asset";
            // - the root rule holds the card-level metrics first (GeneratedSheetSpec's order), then the faces
            int font = lines.IndexOf("    --ts-font-body: url(\"/" + body + "\");", rule);
            Assert.Greater(font, rule, "the faces sit in the root rule");
            CollectionAssert.AreEqual(new[]
            {
                "    --ts-font-body: url(\"/" + body + "\");",
                "    --ts-font-body-halo: url(\"/" + Halo(body) + "\");",
                "    --ts-font-body-medium: url(\"/" + medium + "\");",
                "    --ts-font-display: url(\"/" + display + "\");",
                "    --ts-font-display-halo: url(\"/" + Halo(display) + "\");",
                "    --ts-font-numerals: url(\"/" + display + "\");",
                "    -unity-font-definition: var(--ts-font-body);",
                "}",
            }, lines.Skip(font).Take(8).ToList(), "the root rule: both faces and their halo twins as tokens, the body's 500 cut (AT-87), the body face as every text's font");

            var displayed = lines.Where(l => l.StartsWith(root + " .") && l != root + " ." + GeneratedSheetSpec.MediumClass + " {").Select(l => l.Substring(root.Length + 1).TrimEnd(',', ' ', '{')).ToList();
            CollectionAssert.AreEqual(type.displaySelectors, displayed, "the display rule lists exactly the asset's selectors, in order");
            Assert.Greater(displayed.Count, 5, "precondition: titles, headings and menu headers speak in the display face");
            Assert.AreEqual(1, lines.Count(l => l == "    -unity-font-definition: var(--ts-font-display);"), "one display rule");
            int mediumRule = lines.IndexOf(root + " ." + GeneratedSheetSpec.MediumClass + " {");
            Assert.Greater(mediumRule, 0, "the Medium role's rule (AT-87)");
            Assert.AreEqual("    -unity-font-definition: var(" + GeneratedSheetSpec.BodyMediumFontToken + ");", lines[mediumRule + 1], "its parts speak in the body's 500 cut");
        }

        // A markers-only key (a TMP asset, no UI Toolkit face) cannot be a type role: given to a label it would blank it silently (R8 S2);
        // a display selector must be one class
        [Test]
        public void TheGenerator_RefusesAMarkersOnlyFontKey_AndASelectorThatIsNotOneClass()
        {
            var copy = Object.Instantiate(Theme());
            try
            {
                Assert.IsNull(copy.Type.fontLibrary.GetUiFont(MarkerVisualSettings.DefaultLabelFontKey), "precondition: the markers' default font is TMP only");
                copy.Type.bodyFont = MarkerVisualSettings.DefaultLabelFontKey;
                var markersOnly = Assert.Throws<System.ArgumentException>(() => ThemeUssGenerator.Generate(copy, AssetPath));
                StringAssert.Contains("font key '" + MarkerVisualSettings.DefaultLabelFontKey + "' has no UI Toolkit font", markersOnly.Message);
                copy.Type.bodyFont = Theme().Type.bodyFont;
                copy.Type.displaySelectors.Add(".card-header .card-title");
                var twoClasses = Assert.Throws<System.ArgumentException>(() => ThemeUssGenerator.Generate(copy, AssetPath));
                StringAssert.Contains("'.card-header .card-title' is not one class", twoClasses.Message);
            }
            finally { Object.DestroyImmediate(copy); }
        }

        [Test]
        public void TheGenerator_RefusesATokenDefinedTwice_AndANameThatIsNotACustomProperty()
        {
            var copy = Object.Instantiate(Theme());
            try
            {
                var colours = copy.Mode(copy.DefaultMode).tokens.colours;
                colours.Add(colours[0]);
                var twice = Assert.Throws<System.ArgumentException>(() => ThemeUssGenerator.Generate(copy, AssetPath));
                StringAssert.Contains(colours[0].name + " is defined twice", twice.Message);
                colours.RemoveAt(colours.Count - 1);
                colours.Add(new ThemeToken<Color> { name = "ts-no-dashes", value = Color.white });
                var badName = Assert.Throws<System.ArgumentException>(() => ThemeUssGenerator.Generate(copy, AssetPath));
                StringAssert.Contains("'ts-no-dashes' is not a USS custom property name", badName.Message);
            }
            finally { Object.DestroyImmediate(copy); }
        }
    }
}
