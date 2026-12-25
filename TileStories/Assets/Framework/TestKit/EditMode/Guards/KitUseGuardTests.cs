// The kit-use guards in ratchet mode, per runtime file.
// Rules: KitUseGuardSpec. Allowances: KitUseAllowances (each line names the U-CL round that closes it). No UI sheet sets type (K3a).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class KitUseGuardTests
    {
        private static List<(string path, string text)> Files()
        {
            var files = new List<(string, string)>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (KitUseGuardSpec.Scanned(p)) files.Add((p, File.ReadAllText(p)));
                }
            return files;
        }

        private static IEnumerable<string> Guards() => KitUseGuardSpec.Guards;

        [Test, Category("Core"), TestCaseSource(nameof(Guards))]
        public void EveryRuntimeFile_HoldsNoMoreThanItsAllowance(string guard)
        {
            var files = Files();
            Assert.Greater(files.Count, 300, "precondition: the runtime's C# was read");
            Assert.IsFalse(files.Any(f => f.path.Contains("/DevTools/") || f.path.Contains("/Dev/")), "precondition: dev tools are exempt (D-1)");
            var allowed = KitUseAllowances.ByGuard[guard];
            var counts = files.Select(f => (f.path, n: KitUseGuardSpec.Count(guard, f.path, f.text))).Where(c => c.n > 0).ToList();
            if (allowed.Count > 0) Assert.Greater(counts.Sum(c => c.n), 0, "precondition: the rule finds today's legacy");
            var fail = new List<string>();
            var lower = new List<string>();
            foreach (var (path, n) in counts)
            {
                int a = allowed.TryGetValue(path, out var line) ? line.count : 0;
                switch (LiteralGuardSpec.Verdict(n, a))
                {
                    case RatchetVerdict.Fail: fail.Add(path + " = " + n + " (allowed " + a + ")"); break;
                    case RatchetVerdict.Lower: lower.Add(path + " = " + n + " (allowed " + a + ")"); break;
                }
            }
            lower.AddRange(allowed.Keys.Where(k => counts.All(c => c.path != k)).Select(k => k + " = 0 (allowed " + allowed[k].count + ")"));
            Assert.IsEmpty(fail, guard + ": over the allowance (use the kit part; KitUseGuardSpec says what each guard means):\n" + string.Join("\n", fail));
            Assert.IsEmpty(lower, guard + ": fewer than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [Test]
        public void EveryAllowance_NamesTheUclRoundThatClosesIt()
        {
            var bad = KitUseAllowances.ByGuard.SelectMany(g => g.Value.Where(l => !System.Text.RegularExpressions.Regex.IsMatch(l.Value.owner, @"^(K\d+[ab]?|A\d+)\b"))
                .Select(l => g.Key + " " + l.Key + ": " + l.Value.owner)).ToList();
            Assert.IsEmpty(bad, "each line names its U-CL round (K1..K10, A1..A14):\n" + string.Join("\n", bad));
        }

        [TestCase("G-L", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var x = new Label(\"a\");")]
        [TestCase("G-K", "Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs", "_words.style.color = ink;")]
        [TestCase("G-K", "Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs", "style.backgroundColor = c;")]
        [TestCase("G-L", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "TextField t = new();")]
        [TestCase("G-L", "Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs", "var x = new Label(\"a\");")]
        [TestCase("G-L", "Assets/Framework/Services/Runtime/Ui/Components/Talk/TsChoice.cs", "var w = new Label(\"x\");")]
        [TestCase("G-I", "Assets/Framework/Services/Runtime/Ui/Path/PathListView.cs", "var i = new TsIcon(\"chev\");")]
        [TestCase("G-C", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "x.style.backgroundColor = c;")]
        [TestCase("G-C", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "string s = \"<color=#FFF>\";")]
        [TestCase("G-P", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "x.generateVisualContent += Draw;")]
        [TestCase("G-H", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "x.AddToClassList(\"md-x__head\");")]
        [TestCase("G-H", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs", "var x = new TsIconButton(\"close\", \"glass\", \"s\");")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var i = new TsIcon(\"chev\");")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var i = CardIcons.Create();")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var i = new TsIcon(\"down\");")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var s = \"\u2726\";")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "char c = '\u2192';")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "_kindIcon.style.backgroundImage = new StyleBackground(s);")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var i = new TsIcon(\"nosuchdrawing\");")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var b = new TsIconButton(\"nosuchdrawing\", \"glass\", \"s\");")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs", "private const float Gap = 6f;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "private const float GlowAlpha = 0.3f;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "p.lineWidth = 2f;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "float w = theme.TryPixels(T, out var v) ? v : 2f;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "var c = new Color(1f, 0.8f, 0.2f);")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "p.strokeColor = Color.white;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "private static readonly GlowLook Lit = new(0.42f);")]
        [TestCase("G-T", "Assets/Framework/Services/LookKit/TileRow.cs", "private const float PetalAlpha = 0.5f;")]
        public void OnePlantedLine_TurnsItsGuardRed(string guard, string path, string line)
        {
            Assert.IsTrue(KitUseGuardSpec.Scanned(path), "precondition: a scanned file");
            string text = File.ReadAllText(path);
            int before = KitUseGuardSpec.Count(guard, path, text);
            Assert.AreEqual(before + 1, KitUseGuardSpec.Count(guard, path, text + "\n" + line + "\n"), line);
        }

        [Test]
        public void APlantedLookTable_CountsEveryNumber()
        {
            string path = "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs";
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.Count("G-T", path, text) + 3, KitUseGuardSpec.Count("G-T", path, text + "\nprivate static readonly float[] Steps = { 1f, .5f, 2e-1f };\n"));
        }

        [TestCase("G-L", KitUseGuardSpec.FieldOwner, "private readonly TextField _other = new();")]
        [TestCase("G-C", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "x.style.width = w;")]
        [TestCase("G-C", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "// x.style.color = c;")]
        [TestCase("G-P", "Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs", "x.generateVisualContent += Draw;")]
        [TestCase("G-H", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "x.AddToClassList(\"md-x__title\");")]
        [TestCase("G-H", KitUseGuardSpec.TopBarOwner, "var x = new TsIconButton(\"close\", \"glass\", \"s\");")]
        [TestCase("G-H", "Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs", "var x = new TsIconButton(\"close\", \"glass\", \"s\");")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var i = new TsIcon(\"close\");")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var i = new TsIcon(\"on_the_wall\");")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var k = CardIconKeys.Glyph(\"star\");")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var s = \"Tap \u2726 for help\";")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var s = \"Loading\u2026\";")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "_photo.style.backgroundImage = new StyleBackground(s);")]
        [TestCase("G-I", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "var i = new TsIcon { Sprite = art };")]
        [TestCase("G-I", "Assets/Framework/Services/Runtime/Ui/Components/Icons/UiIcons.cs", "var s = \"\u2726\";")]
        [TestCase("G-T", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "private const float Gap = 6f;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Icons/IconPathRule.cs", "private const float Kappa = 0.55f;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "// private const float Gap = 6f;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "private const string Token = \"--ts-glow-drop-1\";")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "float w = theme.TryPixels(T, out var v) ? v : Width;")]
        [TestCase("G-T", "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs", "float w = theme.TryPixels(T, out var v) ? v : 0f;")]
        public void AnAllowedLine_LeavesItsGuardGreen(string guard, string path, string line)
        {
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.Count(guard, path, text), KitUseGuardSpec.Count(guard, path, text + "\n" + line + "\n"), line);
        }

        [Test, Category("Core")]
        public void NoUiSheet_SetsType_OutsideTypeUss()
        {
            var sheets = Directory.GetFiles(KitUseGuardSpec.Ui, "*.uss", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/')).ToList();
            Assert.Greater(sheets.Count, 20, "precondition: the UI's sheets were read");
            Assert.Greater(KitUseGuardSpec.TypeLines("Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss", File.ReadAllText(KitUseGuardSpec.TypeOwner)), 0, "precondition: the rule finds Type.uss's lines in any other sheet");
            var bad = sheets.Select(s => (s, n: KitUseGuardSpec.TypeLines(s, File.ReadAllText(s)))).Where(c => c.n > 0).Select(c => c.s + " = " + c.n).ToList();
            Assert.IsEmpty(bad, "a text's size, weight, style, cut or spacing is a TsText role or option (Type.uss):\n" + string.Join("\n", bad));
        }

        [TestCase(".ts-chip__words { font-size: 12px; }", 1)]
        [TestCase(".ts-chip__words { -unity-font-style: bold; letter-spacing: 1px; }", 2)]
        [TestCase(".ts-chip__words { text-overflow: ellipsis; }", 1)]
        [TestCase(".ts-field .unity-text-field__input { font-size: 12px; }", 0)]
        [TestCase(".ts-chip { --ts-font-size: 12px; color: red; }", 0)]
        [TestCase("/* font-size: 12px; */ .ts-chip { margin: 0; }", 0)]
        public void APlantedTypeLine_IsCounted(string rule, int expected)
        {
            string path = "Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss";
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.TypeLines(path, text) + expected, KitUseGuardSpec.TypeLines(path, text + "\n" + rule + "\n"), rule);
            Assert.AreEqual(0, KitUseGuardSpec.TypeLines(KitUseGuardSpec.TypeOwner, rule), "Type.uss owns type");
        }

        [Test, Category("Core")]
        public void NoSheet_PaintsAnIcon_AsAPicture()
        {
            var bad = new List<string>();
            int read = 0;
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (p.Contains("/Generated") || p.Contains("/Tests/")) continue;
                    read++;
                    int n = KitUseGuardSpec.IconPictureLines(p, File.ReadAllText(p));
                    if (n > 0) bad.Add(p + " = " + n);
                }
            Assert.Greater(read, 50, "precondition: the sheets were read");
            Assert.IsEmpty(bad, "an icon's picture is TsIcon's (Sprite for author art, D-10):\n" + string.Join("\n", bad));
        }

        [TestCase("Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss", ".ts-ontap__icon { background-image: url('x.png'); }", 1)]
        [TestCase("Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss", ".minimap-glyph { width: 4px; background-image: resource('x'); }", 1)]
        [TestCase("Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss", ".ts-ontap__photo { background-image: url('x.png'); }", 0)]
        [TestCase("Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss", ".ts-ontap__icon { -unity-background-image-tint-color: red; }", 0)]
        [TestCase("Assets/Framework/Services/Runtime/Ui/Components/Icons/Icons.uss", ".ts-icon { background-image: url('x.png'); }", 0)]
        public void APlantedIconPicture_IsCounted(string path, string rule, int expected) =>
            Assert.AreEqual(expected, KitUseGuardSpec.IconPictureLines(path, rule), rule);

        private static readonly Dictionary<string, string> MarkTokens = new()
        {
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss :: --ts-icon-dot"] = "A7",
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss :: --ts-locator-dot"] = "A9",
        };
        private static readonly System.Text.RegularExpressions.Regex MarkToken = new(@"(?m)^\s*(--[a-z0-9-]*(?:dot|pill|badge|progress|segment)[a-z0-9-]*)\s*:");

        public static List<string> MarkTokenLines(string path, string text) =>
            System.Text.RegularExpressions.Regex.Replace(text, @"/\*.*?\*/", "", System.Text.RegularExpressions.RegexOptions.Singleline) is string t
                ? MarkToken.Matches(t).Cast<System.Text.RegularExpressions.Match>().Select(m => path + " :: " + m.Groups[1].Value).ToList() : new List<string>();

        [Test, Category("Core")]
        public void NoSheet_DefinesAMarkToken_OutsideTheTheme()
        {
            var found = new List<string>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (!p.Contains("/Generated") && !p.Contains("/Tests/")) found.AddRange(MarkTokenLines(p, File.ReadAllText(p)));
                }
            Assert.IsTrue(found.Count > 0 || MarkTokens.Count == 0, "precondition: the sheets were read");
            var fresh = found.Where(f => !MarkTokens.ContainsKey(f)).Distinct().ToList();
            var stale = MarkTokens.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(fresh, "a sheet defines a mark's token (a dot, pill, badge, progress or segment size or colour is a theme token):\n" + string.Join("\n", fresh));
            Assert.IsEmpty(stale, "fixed: take these lines off the mark-token allow-list:\n" + string.Join("\n", stale));
            Assert.AreEqual(1, MarkTokenLines("x.uss", ".x {\n    --md-x-dot: 4px;\n    color: var(--ts-dot-size);\n}").Count, "a planted definition is caught, a use is not");
        }

        [Test]
        public void TheKit_HasOneHead_TheTopBar()
        {
            var ui = typeof(TileStories.Services.TsTopBar).Assembly;
            Assert.IsNull(ui.GetType("TileStories.Services.PageTopBar"), "PageTopBar is renamed into TsTopBar");
            var titled = typeof(TileStories.Services.TsPanelBar).GetConstructors().Where(c => c.GetParameters().FirstOrDefault()?.ParameterType == typeof(string)).ToList();
            Assert.IsEmpty(titled, "the Panel bar is a surface: its title form is the Top bar's (TsTopBar Large)");
            Assert.IsNull(typeof(TileStories.Services.TsPanel).GetProperty("TopRow"), "the Panel's top row is its head, the Top bar in a panel (TsPanel.Head)");
            Assert.AreEqual(typeof(TileStories.Services.TsTopBar), typeof(TileStories.Services.TsPanel).GetProperty("Head")?.PropertyType, "TsPanel.Head is a TsTopBar");
        }

        [Test, Category("Core")]
        public void TheLevel1FacePainters_AndTheDemo_HoldNoFaceLiteral()
        {
            Assert.IsTrue(KitUseGuardSpec.FaceOwners.All(File.Exists), "precondition: every face painter is read");
            var hits = KitUseGuardSpec.FaceOwners.SelectMany(p => KitUseGuardSpec.FaceLiterals(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(hits, "a face colour, alpha or blur is a --ts-surf-* token (valores.md), never a literal:\n" + string.Join("\n", hits));
        }

        [TestCase("var c = new Color(0.96f, 0.94f, 0.91f, 0.66f);")]
        [TestCase("private const float FaceAlpha = 0.66f;")]
        [TestCase("private static readonly float BlurPx = 22f;")]
        [TestCase("box.style.backgroundColor = new Color(1f, 1f, 1f, .8f);")]
        [TestCase("box.style.opacity = 0.9f;")]
        [TestCase("const string Face = \"rgba(244,240,232,.66)\";")]
        public void APlantedFaceLiteral_TurnsItRed(string line)
        {
            string path = KitUseGuardSpec.FaceOwners[2];
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.FaceLiterals(path, text).Count + 1, KitUseGuardSpec.FaceLiterals(path, text + "\n" + line + "\n").Count, line);
        }

        [TestCase("var c = Color.clear;")]
        [TestCase("private const string Face = SurfaceRule.N1Face;")]
        [TestCase("box.style.left = 12f;")]
        [TestCase("box.style.backgroundColor = face;")]
        public void ATokenRead_LeavesItGreen(string line)
        {
            string path = KitUseGuardSpec.FaceOwners[6];
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.FaceLiterals(path, text).Count, KitUseGuardSpec.FaceLiterals(path, text + "\n" + line + "\n").Count, line);
        }

        [Test, Category("Core")]
        public void TheLevel2LinePainters_AndTheDemo_HoldNoLineLiteral()
        {
            Assert.IsTrue(KitUseGuardSpec.LineOwners.All(File.Exists), "precondition: every line painter is read");
            var hits = KitUseGuardSpec.LineOwners.SelectMany(p => KitUseGuardSpec.LineLiterals(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(hits, "G-W: a line, rim, glint or halo look is a level-2 token (valores.md), never a literal:\n" + string.Join("\n", hits));
        }

        [TestCase("private const float OutlineWidth = 1.5f;")]
        [TestCase("private static readonly float HaloAlpha = .42f;")]
        [TestCase("private const float GlintInset = 0.09f;")]
        [TestCase("var rim = new Color(1f, 0.85f, 0.4f, 0.8f);")]
        [TestCase("p.strokeColor = Color.white;")]
        [TestCase("p.fillColor = Color.yellow;")]
        [TestCase("p.lineWidth = 2.5f;")]
        [TestCase("const string Ring = \"#F2B544\";")]
        public void APlantedLineLiteral_TurnsG_W_Red(string line)
        {
            foreach (string path in new[] { KitUseGuardSpec.LineOwners[2], KitUseGuardSpec.LineOwners[9] })
            {
                string text = File.ReadAllText(path);
                Assert.AreEqual(KitUseGuardSpec.LineLiterals(path, text).Count + 1, KitUseGuardSpec.LineLiterals(path, text + "\n" + line + "\n").Count, path + ": " + line);
            }
        }

        [TestCase("p.strokeColor = _line;")]
        [TestCase("private const string Width = LineRule.OutlineWidth;")]
        [TestCase("p.lineWidth = pick.Width;")]
        [TestCase("var c = Color.clear;")]
        public void ALineTokenRead_LeavesG_W_Green(string line)
        {
            string path = KitUseGuardSpec.LineOwners[2];
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.LineLiterals(path, text).Count, KitUseGuardSpec.LineLiterals(path, text + "\n" + line + "\n").Count, line);
        }

        [Test, Category("Core")]
        public void TheLevel3Elements_WearTheirPick_HoldNoFaceOrEdgeColourOfTheirOwn()
        {
            Assert.IsTrue(KitUseGuardSpec.ElementOwners.All(File.Exists), "precondition: every element owner is read");
            var hits = KitUseGuardSpec.ElementOwners.SelectMany(p => KitUseGuardSpec.ElementLooks(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(hits, "G-E: an element's face and edge are its level-3 pick (--ts-el-*, ButtonStateRule), never its own colour:\n" + string.Join("\n", hits));
        }

        [TestCase(".ts-chip--on { background-color: var(--ts-accent); }")]
        [TestCase(".ts-style-glass .ts-btn--main { border-color: var(--ts-line); }")]
        [TestCase(".ts-switch:checked > .unity-toggle__input { border-left-color: #F2B544; }")]
        public void APlantedElementColour_TurnsG_E_Red(string rule)
        {
            foreach (string path in new[] { KitUseGuardSpec.ElementOwners[10], KitUseGuardSpec.ElementOwners[12] })
            {
                string text = File.ReadAllText(path);
                Assert.AreEqual(KitUseGuardSpec.ElementLooks(path, text).Count + 1, KitUseGuardSpec.ElementLooks(path, text + "\n" + rule + "\n").Count, path + ": " + rule);
            }
        }

        [TestCase("KitPaint.Face(this, face);")]
        [TestCase("_knob.style.backgroundColor = Color.white;")]
        [TestCase("style.borderTopColor = edge;")]
        public void APlantedElementPaint_TurnsG_E_Red(string line)
        {
            string path = KitUseGuardSpec.ElementOwners[0];
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.ElementLooks(path, text).Count + 1, KitUseGuardSpec.ElementLooks(path, text + "\n" + line + "\n").Count, line);
        }

        [TestCase(".ts-chip--on { background-color: var(--ts-clear); }")]
        [TestCase(".ts-btn--tone-system.ts-btn--main { background-color: var(--ts-notice-main-face); }")]
        [TestCase(".ts-field--focus { border-color: var(--ts-accent-ring); }")]
        [TestCase(".ts-chiprow__fade { background-color: var(--ts-surface); }")]
        [TestCase(".ts-chip--on { color: var(--ts-accent); }")]
        public void AKeptRule_OrAClearOrAnInk_LeavesG_E_Green(string rule)
        {
            string path = KitUseGuardSpec.ElementOwners[13];
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.ElementLooks(path, text).Count, KitUseGuardSpec.ElementLooks(path, text + "\n" + rule + "\n").Count, rule);
        }

        private static List<string> MediaFiles() => Directory.GetFiles(KitUseGuardSpec.ClientRoot, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".uss") || f.EndsWith(".cs")).Select(f => f.Replace('\\', '/')).ToList();

        [Test, Category("Core")]
        public void TheMediaPages_HoldNoColourAlphaOrEdgeOfTheirOwn()
        {
            var files = MediaFiles();
            Assert.Greater(files.Count(f => f.EndsWith(".uss")), 0, "precondition: the Media sheet is read (the item page wears the kit since U-KIT-ITEM)");
            var hits = files.SelectMany(p => KitUseGuardSpec.ClientLooks(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(hits, "G-E (Media): a client page wears kit parts and their picks, never a colour, alpha, ink or edge of its own:\n" + string.Join("\n", hits));
        }

        [TestCase("Assets/Framework/Media/Runtime/Page/MediaGallery.uss", ".md-x { background-color: rgba(0, 0, 0, 0.2); }")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaGallery.uss", ".md-x { color: var(--ts-ink-2); }")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaGallery.uss", ".md-x { opacity: 0.6; }")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaGallery.uss", ".md-x { border-color: var(--ts-line); }")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "x.style.backgroundColor = c;")]
        public void APlantedLookInMedia_TurnsG_E_Red(string path, string line)
        {
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.ClientLooks(path, text).Count + 1, KitUseGuardSpec.ClientLooks(path, text + "\n" + line + "\n").Count, line);
        }

        [Test, Category("Core")]
        public void TheLevel4Components_WearTheirPicks_HoldLayoutOnly()
        {
            Assert.IsTrue(KitUseGuardSpec.ComponentOwners.All(File.Exists), "precondition: every component owner is read");
            var hits = KitUseGuardSpec.ComponentOwners.SelectMany(p => KitUseGuardSpec.ComponentLooks(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(hits, "G-E: a component wears level-3 elements and level-1/2 picks (TsSurface, --ts-cmp-*), never a colour, opacity or border of its own:\n" + string.Join("\n", hits));
        }

        [TestCase(".ts-topbar { background-color: #F2B544; }")]
        [TestCase(".ts-commands__rule { border-bottom-color: rgba(0, 0, 0, 0.2); }")]
        [TestCase(".ts-style-glass .ts-navbar__item { background-color: var(--ts-accent); }")]
        [TestCase(".ts-subrow__mist { opacity: 0.6; }")]
        [TestCase(".ts-filters__inner { border-width: 2px; }")]
        public void APlantedComponentLook_TurnsG_E_Red(string rule)
        {
            foreach (string path in new[] { KitUseGuardSpec.ComponentOwners[6], KitUseGuardSpec.ComponentOwners[7], KitUseGuardSpec.ComponentOwners[8] })
            {
                string text = File.ReadAllText(path);
                Assert.AreEqual(KitUseGuardSpec.ComponentLooks(path, text).Count + 1, KitUseGuardSpec.ComponentLooks(path, text + "\n" + rule + "\n").Count, path + ": " + rule);
            }
        }

        [TestCase("_band.style.backgroundColor = face;")]
        [TestCase("KitPaint.Face(_band, face);")]
        [TestCase("var c = new Color(0.2f, 0.2f, 0.2f, 1f);")]
        [TestCase("p.fillColor = _fill;")]
        [TestCase("_title.style.opacity = 0.6f;")]
        [TestCase("private static readonly CustomStyleProperty<Color> Shine = new(\"--ts-open-row-shine\");")]
        public void APlantedComponentPaint_TurnsG_E_Red(string line)
        {
            string path = KitUseGuardSpec.ComponentOwners[0];
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.ComponentLooks(path, text).Count + 1, KitUseGuardSpec.ComponentLooks(path, text + "\n" + line + "\n").Count, line);
        }

        [TestCase(".ts-topbar__title--out { opacity: 0; }")]
        [TestCase(".ts-navbar__item:hover { background-color: var(--ts-clear); }")]
        [TestCase(".ts-filters__inner { border-width: var(--ts-line-width); }")]
        [TestCase(".ts-subrow__key-words { color: var(--ts-ink); }")]
        [TestCase(".ts-btn--main { background-color: var(--ts-accent); }")]
        [TestCase("_title.style.opacity = 0f;")]
        public void ALayoutLine_OrAResetOrAnInk_LeavesG_E_Green(string rule)
        {
            string path = rule.Contains("{") ? KitUseGuardSpec.ComponentOwners[7] : KitUseGuardSpec.ComponentOwners[0];
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.ComponentLooks(path, text).Count, KitUseGuardSpec.ComponentLooks(path, text + "\n" + rule + "\n").Count, rule);
        }

        private static string Owner(string tail) => KitUseGuardSpec.ComponentOwners.First(p => p.EndsWith(tail));

        [TestCase(".ts-message { background-color: var(--ts-surf-raised-n1-face); }")]
        [TestCase(".ts-bubble--mine { border-color: var(--ts-accent); }")]
        [TestCase(".ts-full-balloon__thumb { border-width: var(--ts-notice-gap); }")]
        [TestCase(".ts-mini { opacity: var(--ts-alpha-faint); }")]
        [TestCase(".ts-timeline__card { opacity: 0.5; }")]
        [TestCase(".ts-open-row__plate { -unity-background-image-tint-color: var(--ts-avatar-track-alpha); }")]
        public void APlantedLevel4Look_TurnsG_E_Red(string rule)
        {
            foreach (string path in new[] { Owner("Messages.uss"), Owner("Talk.uss"), Owner("Timeline.uss") })
            {
                string text = File.ReadAllText(path);
                Assert.AreEqual(KitUseGuardSpec.ComponentLooks(path, text).Count + 1, KitUseGuardSpec.ComponentLooks(path, text + "\n" + rule + "\n").Count, path + ": " + rule);
            }
        }

        [TestCase(".ts-message__close { border-width: var(--ts-line-outline-chosen-width); }")]
        [TestCase(".ts-choice__opt--on { border-width: var(--ts-line-mark-width); }")] // U-KIT-CLEAN: the chosen mark width is a level-2 line pick now
        [TestCase(".ts-message { border-left-width: var(--ts-notice-bar); }")]
        [TestCase(".ts-full-balloon__thumb { border-width: var(--ts-fullballoon-ring); }")]
        [TestCase(".ts-choice__opt { border-width: var(--ts-space-1); }")]
        [TestCase(".ts-mini { opacity: var(--ts-surf-disabled-alpha); }")]
        [TestCase(".ts-timeline__ring { opacity: 1; }")]
        [TestCase(".ts-open-row__plate { opacity: var(--ts-avatar-ripple-near-alpha); }")]
        [TestCase(".ts-bubble { background-color: var(--ts-clear); }")]
        [TestCase(".ts-vrec__wave { opacity: var(--ts-alpha-faint); }")]
        public void ALevel4MeasureOrReset_LeavesG_E_Green(string rule)
        {
            string path = Owner("Talk.uss");
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.ComponentLooks(path, text).Count, KitUseGuardSpec.ComponentLooks(path, text + "\n" + rule + "\n").Count, rule);
        }

        [Test]
        public void EveryKeptComponentToken_SaysWhyAndWhen()
        {
            var bad = KitUseGuardSpec.ComponentKeptTokens.Where(k => !k.Key.StartsWith("--ts-") || !System.Text.RegularExpressions.Regex.IsMatch(k.Value, @"\bU\d|\bKIT-U\d"))
                .Select(k => k.Key).ToList();
            Assert.IsEmpty(bad, "a named exception names its token family, its reason and its round:\n" + string.Join("\n", bad));
        }

        [Test, Category("Core")]
        public void NoRuntimeFile_PaintsAFace_WithKitPaint()
        {
            var files = Files();
            Assert.Greater(files.Count, 300, "precondition: the runtime's C# was read");
            var hits = files.SelectMany(f => KitUseGuardSpec.KitPaintFaces(f.path, f.text)).ToList();
            Assert.IsEmpty(hits, "KitPaint.Face is gone (KIT-U4B F): wear the face's pick (TsSurface.Wear with the family hue, ComponentPicks.Wear):\n" + string.Join("\n", hits));
        }

        [TestCase("Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs", "KitPaint.Face(this, face);", 1)]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "TileStories.Services.KitPaint.Face (x, c);", 1)]
        [TestCase("Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs", "// KitPaint.Face(this, face);", 0)]
        [TestCase("Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs", "var s = \"KitPaint.Face(\";", 0)]
        [TestCase("Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs", "KitPaint.Ink(this, ink);", 0)]
        public void APlantedKitPaintFace_IsCounted(string path, string line, int expected)
        {
            string text = File.ReadAllText(path);
            Assert.AreEqual(KitUseGuardSpec.KitPaintFaces(path, text).Count + expected, KitUseGuardSpec.KitPaintFaces(path, text + "\n" + line + "\n").Count, line);
        }

        [Test]
        public void DevToolsAndDevGalleries_AreExempt()
        {
            Assert.IsFalse(KitUseGuardSpec.Scanned("Assets/Framework/DevTools/Runtime/DevPanelParts.cs"), "D-1");
            Assert.IsFalse(KitUseGuardSpec.Scanned("Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryPages.cs"), "D-1");
            Assert.IsTrue(KitUseGuardSpec.Scanned("Assets/Framework/Media/Runtime/Page/MediaItemPage.cs"), "precondition: a runtime file is read");
        }
    }
}
