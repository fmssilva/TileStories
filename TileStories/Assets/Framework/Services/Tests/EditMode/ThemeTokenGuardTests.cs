using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Tests
{
    // A var() whose token nobody defines paints TRANSPARENT, silently -- no warning, no error (_3.3 R8 S1). Since the theme pipeline
    // (_3.3 P4.1) a token lives in one of three places: the app theme (generated from the theme asset, on the app root), the kit's own
    // token sheets (Services/Runtime/Ui, on every panel through the theme) or a domain's own sheets (CardTokens.uss for the card). These
    // tests hold every name each domain's stylesheets use to one of those places, and every name to ONE of them (a sheet re-declaring a
    // theme token would shadow every mode). The domains are computed (AT-51): every Framework folder with runtime USS, the kit apart,
    // the apps' block sheets with the card (it loads them after its own).
    [Category("Services")]
    public class ThemeTokenGuardTests
    {
        private const string ThemeFolder = FrameworkPaths.ThemeGenerated;
        private const string CardTokens = FrameworkPaths.CardTokensUss;
        private const string Kit = "kit";

        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex Use = new(@"var\(\s*(--[a-z0-9-]+)");
        private static readonly Regex Declaration = new(@"(--[a-z0-9-]+)\s*:");

        // The known exceptions, each with its reason and owner: "<domain> <token>"
        private static readonly Dictionary<string, string> UsedFromAnotherDomain = new()
        {
            ["Media --ts-navbar-clearance"] = "A5: the gallery's foot room (MediaGallery.uss) reads the card's CardTokens",
        };

        private static readonly Dictionary<string, string> DeclaredOverTheTheme = new()
        {
            ["Card --ts-navbar-height"] = "the card's Navigation bar's height (v5's) over the theme's",
            ["Card --ts-navbar-disc-raised"] = "the card's raised disc (v5's) over the theme's",
            ["kit --ts-navbar-glass"] = "the Item bar's frame (md-09) on the panels' glass: a var() of a theme token, so every mode still follows",
            ["kit --ts-navbar-inset"] = "the Item bar's frame (md-09): no floating inset, a var() of the theme's --ts-itembar-inset (U-CL K9a)",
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

        // Each domain and the stylesheets it is drawn with: the kit (all of Services), every other Framework folder with runtime USS,
        // the apps' sheets with the card's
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

        // - a declaration is a name followed by ':' that is not inside var( ... ) -- strip the uses first
        private static HashSet<string> Declared(IEnumerable<string> texts) =>
            new(texts.SelectMany(t => Declaration.Matches(Use.Replace(t, "")).Cast<Match>().Select(m => m.Groups[1].Value)));

        private static HashSet<string> ThemeTokens()
        {
            var files = Directory.GetFiles(ThemeFolder, "*.uss");
            Assert.Greater(files.Length, 0, "precondition: the generated theme is in " + ThemeFolder);
            return Declared(files.Select(Text));
        }

        // The tokens a domain's texts use that neither the theme, the kit nor the domain itself defines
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
            // - not vacuous: the card and the kit really are written with tokens of every kind
            var card = Used(domains["Card"].Select(Text));
            Assert.Greater(card.Count(theme.Contains), 30, "the card uses the theme's tokens");
            Assert.Greater(card.Count(Declared(new[] { Text(CardTokens) }).Contains), 30, "the card uses its own tokens");
            // - the kit's sizes and look values are the theme's since U-CL K9a (AT-186): it holds only re-points onto its parts
            Assert.Greater(Used(domains[Kit].Select(Text)).Count(theme.Contains), 200, "the kit uses the theme's tokens");
        }

        [Test]
        public void NoTokenIsDefinedBothByTheThemeAndByADomainsOwnSheets()
        {
            var theme = ThemeTokens();
            var twice = Domains().SelectMany(d => Twice(d.Key, d.Value.Select(Text).ToArray(), theme).Select(t => d.Key + ": " + t)).ToList();
            Assert.IsEmpty(twice, "these re-declare a theme token (they would hide every mode and knob of the theme):\n" + string.Join("\n", twice));
        }

        // The mutation proof: one token nobody defines, and one theme token re-declared, planted in a domain's sheet, turn the checks red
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

        private static readonly Regex FontProperty = new(@"-unity-font(-definition)?\s*:");

        // The app's faces are the THEME's (_3.3 P4.3, R12.3): only the generated theme names a font. A sheet that set one itself would
        // fork the type (a theme or knob change would skip it), and a TMP asset given by USS blanks a label silently (R8 S2)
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
            // - not vacuous: the generated theme does set the faces, and the pattern finds it there
            Assert.IsTrue(Directory.GetFiles(ThemeFolder, "*.uss").Any(p => FontProperty.IsMatch(Text(p))), "the generated theme sets the faces");
        }

        // G-T (U-CL K1): a domain sheet defines no token set of its own -- no --ts-* outside the theme and the kit, no other custom
        // property but a kit part's contract; today's sets are a ratchet per file, each with the U-CL round that moves them
        private static readonly Dictionary<string, (int count, string owner)> PrivateTokenSets = new()
        {
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss"] = (1, "A1"),
            ["Assets/Framework/Card/Runtime/Elements/Components.uss"] = (7, "A8"),
            ["Assets/Framework/Card/Runtime/Elements/ElementTokens.uss"] = (44, "A8 (D-17)"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss"] = (103, "A6"), // U-CL K9a: -2, the halo's blur and close width to the theme
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss"] = (7, "A14"),
            ["Assets/Framework/Media/Runtime/Page/MediaPageTokens.uss"] = (32, "A5 (--md-* deleted)"),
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

        // G-T, the kit's side (U-CL K9a, AT-187): the kit's sheets hold no look value of their own -- no custom property with a number
        // but a part's contract name (TsParts.ContractNames: a switch, or a theme token re-pointed onto the part), and no scale, rotate,
        // translate, opacity, filter or text-shadow written as a number: each is a var() of the theme. Geometry stays: a share (%),
        // nothing (0), the identity (scale and opacity 1) and a half or whole turn (180deg, 360deg). Its px are UiKitGuardTests'.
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
