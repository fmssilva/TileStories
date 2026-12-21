using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Tests
{
    // A var() whose token nobody defines paints transparent, silently. A token lives in one place: the app theme, the kit's token sheets
    // or a domain's own sheets; these tests hold every name each domain's stylesheets use to one of them, and every name to ONE of them.
    // Named exceptions: DeclaredOverTheTheme (AT-213 over-content) and the private allowances (a ratchet).
    [Category("Services")]
    public class ThemeTokenGuardTests
    {
        private const string ThemeFolder = FrameworkPaths.ThemeGenerated;
        private const string CardTokens = FrameworkPaths.CardTokensUss;
        private const string Kit = "kit";

        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex Use = new(@"var\(\s*(--[a-z0-9-]+)");
        private static readonly Regex Declaration = new(@"(--[a-z0-9-]+)\s*:");

        private static readonly Dictionary<string, string> UsedFromAnotherDomain = new()
        {
        };

        private static readonly Dictionary<string, string> DeclaredOverTheTheme = new()
        {
            ["Card --ts-navbar-height"] = "the card's Navigation bar's height (v5's) over the theme's",
            ["Card --ts-navbar-disc-raised"] = "the card's raised disc (v5's) over the theme's",
            ["kit --ts-navbar-inset"] = "the Item bar's frame (md-09): no floating inset, a var() of the theme's --ts-itembar-inset (U-CL K9a)",
            ["kit --ts-surf-panel"] = "AT-213/261: Playful's solid panel over page content wears the panel glass (.ts-over-content: a var() of --ts-surf-raised-n1-face)",
            ["kit --ts-navbar-float-gap"] = "the Item bar's frame (md-09): no floating gap, a var() of the theme's --ts-itembar-float-gap (U-CL K9a)",
        };

        private static bool Runtime(string path)
        {
            string p = path.Replace('\\', '/');
            return !p.Contains("/Tests/") && !p.Contains("/Editor/") && !p.Contains("/Generated/");
        }

        private static string[] Sheets(string root) => Directory.Exists(root)
            ? Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')).Where(Runtime).ToArray()
            : new string[0];

        private static Dictionary<string, string[]> Domains()
        {
            var domains = new Dictionary<string, string[]> { [Kit] = Sheets(FrameworkPaths.ServicesRoot) };
            foreach (string folder in Directory.GetDirectories(FrameworkPaths.Framework).Select(p => p.Replace('\\', '/')).OrderBy(p => p))
            {
                if (folder == FrameworkPaths.ServicesRoot) continue;
                var own = Sheets(folder);
                if (folder == FrameworkPaths.CardRoot) own = own.Concat(Sheets(FrameworkPaths.Apps)).ToArray();
                if (own.Length > 0) domains[Path.GetFileName(folder)] = own;
            }
            return domains;
        }

        private static string Text(string path) => Comment.Replace(File.ReadAllText(path), "");

        private static HashSet<string> Used(IEnumerable<string> texts) =>
            new(texts.SelectMany(t => Use.Matches(t).Cast<Match>().Select(m => m.Groups[1].Value)));

        private static HashSet<string> Declared(IEnumerable<string> texts) =>
            new(texts.SelectMany(t => Declaration.Matches(Use.Replace(t, "")).Cast<Match>().Select(m => m.Groups[1].Value)));

        private static HashSet<string> ThemeTokens()
        {
            var files = Directory.GetFiles(ThemeFolder, "*.uss");
            Assert.Greater(files.Length, 0, "precondition: the generated theme is in " + ThemeFolder);
            return Declared(files.Select(Text));
        }

        private static List<string> Undefined(string domain, string[] texts, HashSet<string> theme, HashSet<string> kit)
        {
            var own = Declared(texts);
            return Used(texts).Where(t => !theme.Contains(t) && !kit.Contains(t) && !own.Contains(t))
                .Where(t => !UsedFromAnotherDomain.ContainsKey(domain + " " + t)).OrderBy(t => t).ToList();
        }

        private static List<string> Twice(string domain, string[] texts, HashSet<string> theme) =>
            Declared(texts).Where(theme.Contains).Where(t => !DeclaredOverTheTheme.ContainsKey(domain + " " + t)).OrderBy(t => t).ToList();

        [Test]
        public void EveryTokenADomainUses_IsDefinedByTheThemeTheKitOrItsOwnSheets()
        {
            var theme = ThemeTokens();
            var domains = Domains();
            CollectionAssert.IsSubsetOf(new[] { Kit, "Card", "Find", "Wall", "Media", "Guide", "AppShell", "WallTime" }, domains.Keys,
                "precondition: every domain with runtime sheets is read");
            var kit = Declared(domains[Kit].Select(Text));
            var undefined = domains.SelectMany(d => Undefined(d.Key, d.Value.Select(Text).ToArray(), theme, d.Key == Kit ? new HashSet<string>() : kit)
                .Select(t => d.Key + ": " + t)).ToList();
            Assert.IsEmpty(undefined, "these tokens are used but defined nowhere their domain is drawn (they paint transparent):\n" + string.Join("\n", undefined));
            var allUsed = Used(domains.Values.SelectMany(f => f).Select(Text));
            var stale = UsedFromAnotherDomain.Keys.Where(k => !allUsed.Contains(k.Split(' ')[1])).ToList();
            Assert.IsEmpty(stale, "these exceptions are used no more: drop them:\n" + string.Join("\n", stale));
            var card = Used(domains["Card"].Select(Text));
            Assert.Greater(card.Count(theme.Contains), 30, "the card uses the theme's tokens");
            Assert.Greater(card.Count(Declared(new[] { Text(CardTokens) }).Contains), 30, "the card uses its own tokens");
            Assert.Greater(Used(domains[Kit].Select(Text)).Count(theme.Contains), 200, "the kit uses the theme's tokens");
        }

        [Test]
        public void NoTokenIsDefinedBothByTheThemeAndByADomainsOwnSheets()
        {
            var theme = ThemeTokens();
            var twice = Domains().SelectMany(d => Twice(d.Key, d.Value.Select(Text).ToArray(), theme).Select(t => d.Key + ": " + t)).ToList();
            Assert.IsEmpty(twice, "these re-declare a theme token (they would hide every mode and knob of the theme):\n" + string.Join("\n", twice));
        }

        [Test]
        public void OnePlantedToken_TurnsTheChecksRed()
        {
            var theme = ThemeTokens();
            var domains = Domains();
            var kit = Declared(domains[Kit].Select(Text));
            var texts = domains["Find"].Select(Text).ToList();
            Assert.IsEmpty(Undefined("Find", texts.ToArray(), theme, kit), "precondition: Find is clean");
            Assert.IsEmpty(Twice("Find", texts.ToArray(), theme), "precondition: Find declares no theme token");
            var used = texts.Concat(new[] { ".x { color: var(--ts-nobody-defines-this); }" }).ToArray();
            CollectionAssert.AreEqual(new[] { "--ts-nobody-defines-this" }, Undefined("Find", used, theme, kit));
            string themeToken = theme.First(t => t.StartsWith("--ts-"));
            var redeclared = texts.Concat(new[] { ".x { " + themeToken + ": 3px; }" }).ToArray();
            CollectionAssert.AreEqual(new[] { themeToken }, Twice("Find", redeclared, theme));
        }

        private static readonly Regex VolKind = new(@"--vol\s*:\s*([a-z0-9-]+)");
        private static readonly string[] RetiredListFiles = { "ThemeTableImport.cs", "ThemeTokenGuardTests.cs" };

        private static IEnumerable<string> RetiredScanFiles() =>
            new[] { FrameworkPaths.Framework, FrameworkPaths.Apps }.Where(Directory.Exists)
                .SelectMany(root => new[] { "*.uss", "*.cs", "*.uxml", "*.asset" }.SelectMany(p => Directory.GetFiles(root, p, SearchOption.AllDirectories)))
                .Select(p => p.Replace('\\', '/'))
                .Where(p => !RetiredListFiles.Contains(Path.GetFileName(p)));

        public static List<string> RetiredUses(string file, string text)
        {
            var hits = new List<string>();
            foreach (var name in TileStories.Editor.ThemeTableImport.Retired)
                if (Regex.IsMatch(text, Regex.Escape(name) + "(?![a-z0-9-])")) hits.Add(file + ": " + name);
            foreach (Match m in VolKind.Matches(text))
                if (TileStories.Editor.ThemeTableImport.Retired.Contains("--ts-" + m.Groups[1].Value + "-volume")) hits.Add(file + ": --vol " + m.Groups[1].Value);
            return hits;
        }

        [Test]
        public void NoRetiredTokenName_InTheThemeTheKitOrAnyClient()
        {
            var files = RetiredScanFiles().ToList();
            Assert.Greater(files.Count(f => f.Contains("/Services/Runtime/Ui/Components/")), 50, "precondition: the kit is read");
            Assert.IsTrue(files.Any(f => f.EndsWith("Theme.default.asset")) && files.Any(f => f.EndsWith("Theme.default.uss")), "precondition: the theme is read");
            Assert.IsTrue(files.Any(f => f.Contains("/Wall/Runtime/") && f.EndsWith(".cs")) && files.Any(f => f.Contains("/Wall/Runtime/") && f.EndsWith(".uss")),
                "precondition: a client domain's C# and USS are read");
            var hits = files.SelectMany(f => RetiredUses(f, File.ReadAllText(f))).ToList();
            Assert.IsEmpty(hits, "a retired name (AT-261: one token per role; use the kept one):\n" + string.Join("\n", hits));
        }

        [Test]
        public void ARetiredName_PlantedInAClientOrTheKit_TurnsTheGuardRed()
        {
            CollectionAssert.AreEqual(new[] { "Wall/X.uss: --ts-glass-over" }, RetiredUses("Wall/X.uss", ".x { background-color: var(--ts-glass-over); }"), "a client USS");
            CollectionAssert.AreEqual(new[] { "Wall/X.cs: --ts-glass-read" }, RetiredUses("Wall/X.cs", "Colour(\"--ts-glass-read\")"), "a client C#");
            CollectionAssert.AreEqual(new[] { "Kit/X.uss: --vol world" }, RetiredUses("Kit/X.uss", ".x { --vol: world; }"), "a retired volume kind");
            CollectionAssert.IsEmpty(RetiredUses("Kit/X.uss", ".x { color: var(--ts-glass-over-ink); --vol: glass; }"), "a kept companion and a kept kind");
        }

        private static readonly string[] RetiredInTheKit =
        {
            "--ts-glass-panel", "--ts-navbar-glass", "--ts-glass-bar", "--ts-glass-narrow", "--ts-glass-nested", "--ts-chip-face", "--ts-button-glass",
            "--ts-period-key-face", "--ts-subrow-key-face", "--ts-well-face", "--ts-commands-item-face", "--ts-stack-well-face", "--ts-track-floor",
            "--ts-chevron-light-face", "--ts-chevron-light-alpha", "--ts-live-frost",
            "--ts-nested-line", "--ts-cta-halo", "--ts-hand-bold", "--ts-hand-nested",
        };

        public static List<string> KitRetiredUses(string file, string text) =>
            RetiredInTheKit.Where(n => Regex.IsMatch(text, Regex.Escape(n) + "(?![a-z0-9-])")).Select(n => file + ": " + n).ToList();

        [Test]
        public void NoOldFaceName_InTheKit()
        {
            string kit = FrameworkPaths.ServicesRoot + "/Runtime/Ui/Components";
            var files = new[] { "*.uss", "*.cs", "*.uxml" }.SelectMany(p => Directory.GetFiles(kit, p, SearchOption.AllDirectories)).Select(p => p.Replace('\\', '/')).ToList();
            Assert.Greater(files.Count, 50, "precondition: the kit is read");
            Assert.IsTrue(files.Any(f => f.EndsWith("Surfaces.uss")) && files.Any(f => f.EndsWith("TsNavBar.cs")), "precondition: its sheets and C# are read");
            var hits = files.SelectMany(f => KitRetiredUses(f, File.ReadAllText(f))).ToList();
            Assert.IsEmpty(hits, "an old face or line name in the kit (valores.md: old name -> new name; use --ts-surf-*, --ts-hand-*, --ts-halo-*):\n" + string.Join("\n", hits));
        }

        [Test]
        public void AnOldFaceName_PlantedInTheKit_TurnsTheGuardRed()
        {
            CollectionAssert.AreEqual(new[] { "Kit/X.uss: --ts-glass-panel" }, KitRetiredUses("Kit/X.uss", ".x { background-color: var(--ts-glass-panel); }"), "a kit sheet");
            CollectionAssert.AreEqual(new[] { "Kit/X.cs: --ts-well-face" }, KitRetiredUses("Kit/X.cs", "Colour(\"--ts-well-face\")"), "kit C#");
            CollectionAssert.IsEmpty(KitRetiredUses("Kit/X.uss", ".x { background-color: var(--ts-surf-raised-n1-face); color: var(--ts-glass-panel-ink); }"),
                "a level-1 name and a longer companion");
        }

        private static readonly Regex FontProperty = new(@"-unity-font(-definition)?\s*:");

        [Test]
        public void NoStylesheetOutsideTheGeneratedTheme_SetsAFont()
        {
            var sheets = new[] { FrameworkPaths.Framework, FrameworkPaths.Apps }
                .SelectMany(root => new[] { "*.uss", "*.uxml", "*.tss" }.SelectMany(p => Directory.GetFiles(root, p, SearchOption.AllDirectories)))
                .Select(p => p.Replace('\\', '/')).Where(p => !p.StartsWith(ThemeFolder + "/")).ToList();
            var screens = Domains().Values.SelectMany(f => f).ToList();
            CollectionAssert.IsSubsetOf(screens, sheets, "precondition: every stylesheet a screen is drawn with is scanned");
            CollectionAssert.Contains(sheets, FrameworkPaths.ThemeTss, "precondition: ...and the panel's theme");
            var offenders = sheets.Where(p => FontProperty.IsMatch(Text(p))).ToList();
            Assert.IsEmpty(offenders, "these set a font themselves (the theme's type roles decide every face): " + string.Join(", ", offenders));
            Assert.IsTrue(Directory.GetFiles(ThemeFolder, "*.uss").Any(p => FontProperty.IsMatch(Text(p))), "the generated theme sets the faces");
        }

        private static readonly Dictionary<string, (int count, string owner)> PrivateTokenSets = new()
        {
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss"] = (1, "A1"),
            ["Assets/Framework/Card/Runtime/Elements/Components.uss"] = (7, "A8"),
            ["Assets/Framework/Card/Runtime/Elements/ElementTokens.uss"] = (44, "A8 (D-17)"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss"] = (100, "A6"),
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss"] = (7, "A14"),
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss"] = (4, "A12"),
            ["Assets/Framework/Wall/Runtime/Panel/World/WallPanel.uss"] = (2, "A12"),
        };

        private static readonly Regex PropertyDeclaration = new(@"(?<=[{;]\s*)(--[a-z0-9-]+)\s*:");

        public static int PrivateTokens(string text) =>
            PropertyDeclaration.Matches(Use.Replace(text, "")).Cast<Match>().Select(m => m.Groups[1].Value).Count(t => !TsParts.IsContract(t));

        [Test]
        public void NoDomainSheet_DefinesATokenSetOfItsOwn_BeyondItsAllowance()
        {
            var sheets = Domains().Where(d => d.Key != Kit).SelectMany(d => d.Value).Where(p => !p.Contains("/Dev/") && !p.Contains("/DevTools/")).ToList();
            Assert.Greater(sheets.Count, 30, "precondition: the domains' sheets were read");
            var counts = sheets.Select(p => (p, n: PrivateTokens(Text(p)))).Where(c => c.n > 0).ToList();
            var over = counts.Where(c => c.n > (PrivateTokenSets.TryGetValue(c.p, out var a) ? a.count : 0)).Select(c => c.p + " = " + c.n).ToList();
            var lower = PrivateTokenSets.Where(a => counts.Where(c => c.p == a.Key).Select(c => c.n).FirstOrDefault() < a.Value.count)
                .Select(a => a.Key + ": " + a.Value.count + " -> " + counts.Where(c => c.p == a.Key).Select(c => c.n).FirstOrDefault()).ToList();
            Assert.IsEmpty(over, "a domain sheet defines its own tokens (a look value goes into the theme; a size into the kit part):\n" + string.Join("\n", over));
            Assert.IsEmpty(lower, "fewer private tokens than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [TestCase(".x { --md-gap: 4px; }", 1)]
        [TestCase(".x { --ts-gap: 4px; }", 1)]
        [TestCase(".x { --hand-lw: 1.2; --vol: \"glass\"; margin: var(--ts-space-2); }", 0)]
        [TestCase(".x--on:hover { opacity: 1; }", 0)]
        public void APlantedTokenDefinition_CountsOnlyWhenItIsAPrivateSet(string line, int expected)
        {
            Assert.AreEqual(expected, PrivateTokens(line), line);
        }

        private static readonly Regex SheetDeclaration = new(@"(?<=[{;])\s*(-{0,2}[a-z][a-z0-9-]*)\s*:\s*([^;{}]*)");
        private static readonly Regex Number = new(@"(?<![\w.-])(-?\d*\.?\d+)(px|deg|%|ms|s)?(?![\w.])");
        private static readonly Regex VarOrString = new(@"var\([^)]*\)|""[^""]*""");
        private static readonly HashSet<string> LookProperties = new() { "scale", "rotate", "translate", "opacity", "filter", "text-shadow" };

        public static List<string> KitLookValues(string text)
        {
            var found = new List<string>();
            foreach (Match m in SheetDeclaration.Matches(Comment.Replace(text, "")))
            {
                string property = m.Groups[1].Value, value = m.Groups[2].Value.Trim(), bare = VarOrString.Replace(value, "");
                if (property.StartsWith("--"))
                {
                    if (!TsParts.IsContract(property) && Regex.IsMatch(bare, @"\d")) found.Add(property + ": " + value);
                    continue;
                }
                if (!LookProperties.Contains(property)) continue;
                foreach (Match n in Number.Matches(bare))
                {
                    string unit = n.Groups[2].Value;
                    float x = float.Parse(n.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    bool geometry = unit == "%" || x == 0f || (unit == "" && x == 1f && (property == "scale" || property == "opacity"))
                        || (property == "rotate" && unit == "deg" && (x == 180f || x == 360f));
                    if (!geometry) { found.Add(property + ": " + value); break; }
                }
            }
            return found;
        }

        [Test, Category("Core")]
        public void TheKitsSheets_HoldNoLookValue()
        {
            var sheets = Sheets(FrameworkPaths.ServicesRoot + "/Runtime/Ui").Where(p => !p.Contains("/Dev/")).ToList();
            Assert.Greater(sheets.Count, 20, "precondition: the kit's sheets were read");
            var found = sheets.SelectMany(p => KitLookValues(File.ReadAllText(p)).Select(v => p + " :: " + v)).ToList();
            Assert.IsEmpty(found, "a kit sheet holds a look value of its own (it goes into the theme; the sheet says var()):\n" + string.Join("\n", found));
        }

        [TestCase(".x { --ts-x: 4px; }", 1)]
        [TestCase(".x { scale: 0.97 0.97; }", 1)]
        [TestCase(".x { rotate: -8deg; }", 1)]
        [TestCase(".x { opacity: 0.85; }", 1)]
        [TestCase(".x { filter: blur(24px); }", 1)]
        [TestCase(".x { --chevron-secondary-alpha: 1; --x-switch: 2; }", 1)]
        [TestCase(".x { --hand: \"pill\"; --masked-motif: 3; --ts-navbar-inset: var(--ts-itembar-inset); }", 0)]
        [TestCase(".x { translate: -50% 0; scale: 1 1; rotate: 180deg; opacity: 0; }", 0)]
        [TestCase(".x { scale: var(--ts-press-scale) var(--ts-press-scale); rotate: var(--ts-tilt-hill); } /* scale: 0.9 */", 0)]
        public void APlantedKitLookValue_IsCounted(string text, int expected) =>
            Assert.AreEqual(expected, KitLookValues(text).Count, text);

        [Test]
        public void TheCardsOwnTokens_HoldNoColour()
        {
            string text = Text(CardTokens);
            StringAssert.DoesNotMatch(@"rgba?\(|#[0-9a-fA-F]{3,8}\b", text, "every colour is the theme's (it changes with the mode; C# reads it through ThemeResolver)");
            Assert.Greater(Declared(new[] { text }).Count, 50, "precondition: the card's own sizes are here");
        }
    }
}
