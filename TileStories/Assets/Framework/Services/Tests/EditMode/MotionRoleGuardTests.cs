using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Tests
{
    // U-FX3 (E4): one motion per role. A component's timing lives in the theme's motion tokens (--ts-duration-*, --ts-ease-*) and its
    // effects in the style's roles (UiEffects); no sheet or screen sets its own seconds or curve, and no button plays its own press or
    // tap. 0 s (no transition) and linear (a fade, a spinner) are the only literals.
    [Category("Services")]
    public class MotionRoleGuardTests
    {
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex Duration = new(@"transition-duration\s*:\s*([^;}]+)");
        private static readonly Regex Curve = new(@"transition-timing-function\s*:\s*([^;}]+)");
        private static readonly Regex TokenDuration = new(@"^(var\(--ts-duration[\w-]*\)|0s?)$");
        private static readonly Regex TokenCurve = new(@"^(var\(--ts-ease[\w-]*\)|linear)$");
        private static readonly Regex Active = new(@"\.ts-i?btn[^{,]*:active[^{,]*(,[^{]*)?\{([^}]*)\}");
        // the kit's own homes: the effects player, the preset rules, the theme
        private static readonly string[] KitFolders = { "/Services/Runtime/Ui/Effects/", "/Services/Runtime/Ui/Motion/", "/Services/Runtime/Ui/Theme/" };

        private static IEnumerable<string> ComponentSheets() =>
            Directory.GetFiles(FrameworkPaths.Framework, "*.uss", SearchOption.AllDirectories)
                .Where(f => !f.Replace('\\', '/').StartsWith(FrameworkPaths.ThemeGenerated));

        // The runtime's screens and parts: every Runtime/ C# file but the kit's
        private static IEnumerable<string> RuntimeSources() =>
            Directory.GetFiles(FrameworkPaths.Framework, "*.cs", SearchOption.AllDirectories)
                .Select(f => f.Replace('\\', '/'))
                .Where(f => f.Contains("/Runtime/") && !KitFolders.Any(f.Contains));

        private static IEnumerable<string> Parts(string list) => list.Split(',').Select(v => v.Trim()).Where(v => v != "");

        [Test]
        public void NoComponentSheet_SetsItsOwnSecondsOrCurve()
        {
            var bad = new List<string>();
            int seen = 0;
            foreach (var f in ComponentSheets())
            {
                string css = Comment.Replace(File.ReadAllText(f), "");
                foreach (Match m in Duration.Matches(css))
                    foreach (var v in Parts(m.Groups[1].Value))
                    {
                        seen++;
                        if (!TokenDuration.IsMatch(v)) bad.Add(Path.GetFileName(f) + ": transition-duration " + v);
                    }
                foreach (Match m in Curve.Matches(css))
                    foreach (var v in Parts(m.Groups[1].Value))
                    {
                        seen++;
                        if (!TokenCurve.IsMatch(v)) bad.Add(Path.GetFileName(f) + ": transition-timing-function " + v);
                    }
            }
            Assert.Greater(seen, 40, "precondition: the sheets' transitions were read");
            CollectionAssert.IsEmpty(bad, "a transition reads the theme's motion tokens (--ts-duration-*, --ts-ease-*), 0 s or linear");
        }

        [Test]
        public void NoScreen_SetsATransitionOrCurveOfItsOwn()
        {
            var bad = new List<string>();
            int files = 0;
            foreach (var f in RuntimeSources())
            {
                files++;
                int n = 0;
                foreach (var line in File.ReadLines(f))
                {
                    n++;
                    string t = line.Trim();
                    if (t.StartsWith("//")) continue;
                    bool duration = t.Contains("style.transitionDuration =") && !(t.Contains("new(0f)") || t.Contains("TimeValue(0f)")
                        || t.Contains("StyleKeyword") || t.Contains("TokenReader("));
                    bool curve = t.Contains("style.transitionTimingFunction =") && !t.Contains("StyleKeyword");
                    bool easing = Regex.IsMatch(t, @"\bEasingMode\.\w");
                    if (duration || curve || easing) bad.Add(Path.GetFileName(f) + ":" + n + ": " + t);
                }
            }
            Assert.Greater(files, 300, "precondition: the runtime's sources were read");
            CollectionAssert.IsEmpty(bad, "a screen's motion is a role (UiEffects) or a theme token (UiMotion.TokenReader), never its own seconds or curve");
        }

        [Test]
        public void ThePress_IsTheStylesRole_NotAButtonsOwnRule()
        {
            var bad = new List<string>();
            foreach (var f in ComponentSheets())
                foreach (Match m in Active.Matches(Comment.Replace(File.ReadAllText(f), "")))
                    if (Regex.IsMatch(m.Groups[2].Value, @"\b(scale|translate|rotate)\s*:")) bad.Add(Path.GetFileName(f) + ": " + m.Value.Split('{')[0].Trim());
            CollectionAssert.IsEmpty(bad, "a button's press moves by the style's press role (UiEffects.Press), never its own :active transform");

            var direct = RuntimeSources().Where(f => !f.Contains("/Ui/Cues/"))
                .Where(f => File.ReadAllText(f).Contains("UiCueService.Play(")).Select(Path.GetFileName).ToList();
            CollectionAssert.IsEmpty(direct, "a UI cue plays through the style's sound and haptic roles (UiEffects.Feedback)");
        }
    }
}
