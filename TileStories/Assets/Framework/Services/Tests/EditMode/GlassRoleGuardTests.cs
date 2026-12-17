using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Tests
{
    // U-GL1: one glass per role. A surface's see-through lives only in the App tab's glass roles (--ts-glass-bar, -panel, -sheet, -read),
    // set per style x mode in Theme.default.asset; no component picks the raw glass (--ts-app-glass, --ts-glass-over) or its own alpha, so
    // one App tab change reaches every bar, panel and sheet.
    [Category("Services")]
    public class GlassRoleGuardTests
    {
        public static readonly string[] Roles = { "--ts-glass-bar", "--ts-glass-panel", "--ts-glass-sheet", "--ts-glass-stack", "--ts-glass-read",
            "--ts-glass-media", "--ts-glass-stage", "--ts-glass-tab",
            "--ts-glass-plate", "--ts-glass-narrow" };
        private static readonly string[] RawGlass = { "--ts-app-glass", "--ts-glass-over" };

        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex Fill = new(@"(background-color|--hand-face)\s*:\s*([^;}]+)");
        private static readonly Regex Literal = new(@"rgba\(|#[0-9a-fA-F]{8}\b");

        private static IEnumerable<string> ComponentSheets() =>
            Directory.GetFiles(FrameworkPaths.Framework, "*.uss", SearchOption.AllDirectories)
                .Where(f => !f.Replace('\\', '/').StartsWith(FrameworkPaths.ThemeGenerated));

        [Test]
        public void NoComponentSheet_FillsASurfaceWithRawGlassOrALiteralAlpha()
        {
            var bad = new List<string>();
            int fills = 0;
            foreach (var f in ComponentSheets())
                foreach (Match m in Fill.Matches(Comment.Replace(File.ReadAllText(f), "")))
                {
                    fills++;
                    string v = m.Groups[2].Value.Trim();
                    if (Literal.IsMatch(v) || RawGlass.Any(t => Regex.IsMatch(v, @"var\(\s*" + Regex.Escape(t) + @"\s*\)")))
                        bad.Add(Path.GetFileName(f) + ": " + m.Value.Trim());
                }
            Assert.Greater(fills, 100, "precondition: the component sheets' fills");
            CollectionAssert.IsEmpty(bad, "a surface reads a glass role (" + string.Join(", ", Roles) + "), never the raw glass or its own alpha");
        }

        [Test]
        public void TheTheme_DefinesEveryRole_AndPremiumOwnsItsPanelAndSheetGlass()
        {
            string css = string.Concat(Directory.GetFiles(FrameworkPaths.ThemeGenerated, "*.uss").Select(File.ReadAllText));
            foreach (var r in Roles) StringAssert.Contains(r + ":", css, r);
            foreach (var mode in new[] { "light", "dark" })
            {
                var rule = Regex.Match(css, @"\.ts-style-glass\.ts-mode-" + mode + @" \{([^}]*)\}");
                Assert.IsTrue(rule.Success, "Premium " + mode);
                StringAssert.Contains("--ts-glass-panel: rgba(", rule.Groups[1].Value, "Premium " + mode + ": the panel's own glass");
                StringAssert.Contains("--ts-glass-sheet: rgba(", rule.Groups[1].Value, "Premium " + mode + ": the sheet's own glass");
                StringAssert.Contains("--ts-glass-media: rgba(", rule.Groups[1].Value, "Premium " + mode + ": the media glass (MD-02)");
                StringAssert.Contains("--ts-glass-stage: rgba(", rule.Groups[1].Value, "Premium " + mode + ": the stage glass (MD-252)");
                var playful = Regex.Match(css, @"\.ts-style-balloons\.ts-mode-" + mode + @" \{([^}]*)\}");
                Assert.IsTrue(playful.Success, "Playful " + mode);
                StringAssert.Contains("--ts-glass-stage: rgba(", playful.Groups[1].Value, "Playful " + mode + ": the stage glass too (30 % in both styles)");
                StringAssert.DoesNotContain("--ts-glass-media:", playful.Groups[1].Value, "Playful: media is its solid face, no own glass");
                StringAssert.DoesNotContain("--ts-glass-plate:", playful.Groups[1].Value, "Playful " + mode + ": no own plate glass (AT-222)");
                StringAssert.DoesNotContain("--ts-glass-plate:", rule.Groups[1].Value, "Premium " + mode + ": no own plate glass (AT-222)");
                var modeRule = Regex.Match(css, @"\.ts-mode-" + mode + @" \{([^}]*)\}");
                StringAssert.Contains("--ts-glass-plate: var(--ts-glass-panel)", modeRule.Groups[1].Value, mode + ": the title plate = the panel level in every look (AT-222)");
            }
        }
    }
}
