// The global skin guard: domain sheets place kit parts but never paint them.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class GlobalSkinGuardTests
    {
        private const string KitRoot = "Assets/Framework/Services/Runtime/Ui/Components";

        private static readonly Dictionary<string, string> Allowed = new()
        {
            ["paint Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-facts__life > .ts-type.card-facts__life-label"] = "A9 (caps from TsText.Caps since U-AT2): the untracked grey caps label becomes a kit type role",
            ["paint Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-fun__box > .ts-type.card-fun__heading"] = "A9 (caps from TsText.Caps since U-AT2): the accent label becomes a kit type tone",
            ["state Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-status__step--current"] = "A9: the status steps become TsProgress segments",
            ["state Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-status__step--current .card-status__step-name"] = "A9: the status steps become TsProgress segments",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-gallery__dot--current"] = "A10: the card gallery's dots become TsDots",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-gallery__thumb--current"] = "A10: the card gallery's thumbs become the item bar",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-video__chapter--current"] = "A10: the video chapters become TsListRow Selected",
            ["paint Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-media-look__explore .ts-row__words"] = "A10: Explore all = TsOpenRow (AT-48)",
            ["state Assets/Framework/Card/Runtime/Blocks/Stories/Stories.uss :: .card-story__segment--current"] = "A11: the story segments become TsProgress segments",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--current .nav-tabs__label"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--current .nav-tabs__underline"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--icon.nav-tabs__tab--current"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--icon.nav-tabs__tab--current:hover"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--icon.nav-tabs__tab--current:active"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-chip--current .nav-chip__pill"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-chip--current .nav-chip__label"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-progress__segment--current .nav-progress__bar"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-progress__segment--current .nav-progress__label"] = "A7 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .guide-panel .ts-field__input > .unity-text-field__input"] = "A3: the ask field's size comes from TsField's own size",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .guide-panel .ts-field__input .unity-base-text-field__input"] = "A3: the ask field's size comes from TsField's own size",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .ts-bubble.ask-offer .ts-bubble__sign > .ts-icon"] = "A3: the offer bubble's signature ink becomes a TsBubble kind",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .ts-bubble.ask-offer .ts-bubble__who"] = "A3: the offer bubble's signature ink becomes a TsBubble kind",
            ["paint Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss :: .ts-glass-vol .ts-ontap--panel > .ts-ontap__picture > .ts-volume"] = "A12: the picture's volume kind (--ts-picture-volume, NB-59) moves into TsVolume",
            ["paint Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss :: .ts-ontap__eyebrow > .ts-type"] = "A12: the eyebrow's type role moves into the kit (TsType eyebrow)",
            ["paint Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss :: .ts-ontap--bunch .ts-ontap__eyebrow > .ts-type"] = "A12: the eyebrow's type role moves into the kit (TsType eyebrow)",
            ["paint Assets/Framework/AppShell/Runtime/Explore/Screen/Explore.uss :: .xp__cam-ic > .ts-icon"] = "A2 (H1): the camera row becomes TsOpenRow (AT-48)",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__g--no .entry-page__ic > .ts-icon"] = "A1 (O3): the Entry lines' icons become a kit row's",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__g--yes .entry-page__ic > .ts-icon"] = "A1 (O3): the Entry lines' icons become a kit row's",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__ic > .ts-icon"] = "A1 (O3): the Entry lines' icons become a kit row's",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .st .ts-type--eyebrow"] = "A1 (O6): the Start eyebrow wears the kit's eyebrow as it is",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .ts-fmt-wide .entry-page .ts-type--eyebrow"] = "A1 (O6): the Start eyebrow wears the kit's eyebrow as it is",
            ["paint Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-fun__hint > .ts-icon"] = "A9: the fun box's hint icon takes a kit icon size",
            ["paint Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-media-look__explore .ts-icon"] = "A10: Explore all = TsOpenRow (AT-48)",
            ["paint Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-media-look__wow-disc > .ts-icon"] = "A10: the wow disc's icon takes a kit disc",
            ["paint Assets/Framework/Media/Runtime/Page/MediaPage.uss :: .md-panel__info > .ts-icon"] = "A4 (M12): the item panel's info rows become kit rows",
            ["state Assets/Framework/Media/Runtime/Page/MediaPage.uss :: .md-panel__line--lit"] = "A4 (M12): the item panel's info rows become kit rows",
            ["paint Assets/Framework/Wall/Runtime/Session/Screen/ArStatus.uss :: .ar-panel__head-badge > .ts-icon"] = "A2: the AR panel's head badge becomes a kit badge",
            ["paint Assets/Framework/Wall/Runtime/Session/Screen/ArStatus.uss :: .ts-mode-dark .ar-panel__head-badge > .ts-icon"] = "A2: the AR panel's head badge becomes a kit badge",
        };

        private static readonly Dictionary<string, (int count, string owner)> LookSwitches = new()
        {
            ["Assets/Framework/AppShell/Runtime/Explore/Screen/Explore.uss"] = (1, "A2 (H1)"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss"] = (2, "A1 (O1)"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss"] = (6, "A1 (O1)"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss"] = (16, "A1 (O1)"),
            ["Assets/Framework/Card/Runtime/Blocks/Media/Media.uss"] = (1, "A10"),
            ["Assets/Framework/Card/Runtime/Elements/Components.uss"] = (3, "A8"),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss"] = (4, "A7 (AT-58)"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = (7, "A6"),
            ["Assets/Framework/Wall/Runtime/Session/Screen/ArStatus.uss"] = (1, "A2"),
        };

        private static readonly Regex BlockName = new(@"(?:Block|RootClass|UssClass)\s*=\s*""(ts-[a-z0-9-]+)""");
        private static readonly Regex StateClass = new(@"\.([a-z0-9-]+(?:__[a-z0-9-]+)?)--(on|chosen|current|selected|checked|lit|in)(?![a-z0-9_-])");
        private static readonly Regex Layout = new(@"^(position|left|right|top|bottom|margin(-\w+)?|padding(-\w+)?|flex(-[\w-]+)?|align-(items|self|content)|justify-content|(min-|max-)?(width|height)|display|-unity-text-align|white-space|overflow|text-overflow)$");
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex Space = new(@"\s+");
        private static readonly Regex LookSwitch = new(@"\.ts-(style|mode|voice)-[a-z0-9-]+");
        private static readonly Regex KitType = new(@"public\s+(?:sealed\s+|abstract\s+)?(?:partial\s+)?class\s+(\w+)");
        private static readonly Regex Derived = new(@"class\s+\w+\s*:\s*(\w+)");
        private static readonly Regex OwnBlock = new(@"const\s+string\s+Block\s*=\s*""([a-z0-9-]+)""");
        private static readonly Regex Compound = new(@"[ >]+");
        private static readonly Regex SurfaceBlock = new(@"\.ts-(?:surface|panel)(?![a-z0-9_]|-(?!-))");
        private static readonly string[] SurfaceOwners = { "/Surfaces/Surfaces.uss", "/Surfaces/Materials.uss" };
        private const string ThemeAsset = "Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset";

        public static HashSet<string> KitBlocks()
        {
            var blocks = new HashSet<string> { "ts-frame" };
            foreach (string f in Directory.GetFiles(KitRoot, "*.cs", SearchOption.AllDirectories))
                foreach (Match m in BlockName.Matches(File.ReadAllText(f))) blocks.Add(m.Groups[1].Value);
            return blocks;
        }

        public static HashSet<string> SubclassBlocks()
        {
            var kitTypes = new HashSet<string>();
            foreach (string f in Directory.GetFiles(KitRoot, "*.cs", SearchOption.AllDirectories))
                foreach (Match m in KitType.Matches(File.ReadAllText(f))) kitTypes.Add(m.Groups[1].Value);
            var blocks = new HashSet<string>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (p.Contains("/Tests/") || p.Contains("/Services/Runtime/Ui/")) continue;
                    string code = File.ReadAllText(f);
                    if (Derived.Matches(code).Cast<Match>().Any(m => kitTypes.Contains(m.Groups[1].Value)))
                        foreach (Match b in OwnBlock.Matches(code)) blocks.Add(b.Groups[1].Value);
                }
            return blocks;
        }

        public static bool DomainSheet(string path) =>
            path.EndsWith(".uss") && !path.Contains("/Services/Runtime/Ui/") && !path.Contains("/Services/Dev")
            && !path.Contains("/Tests/") && !path.Contains("/Generated");

        public static List<string> Findings(string path, string text, HashSet<string> blocks, HashSet<string> subclassBlocks = null)
        {
            var kit = new Regex(@"\.(" + string.Join("|", blocks.OrderByDescending(b => b.Length).Select(Regex.Escape)) + @")(?![a-z0-9]|-(?!-))");
            var sub = subclassBlocks == null || subclassBlocks.Count == 0 ? null
                : new Regex(@"\.(" + string.Join("|", subclassBlocks.OrderByDescending(b => b.Length).Select(Regex.Escape)) + @")(?![a-z0-9_]|-(?!-))");
            var found = new List<string>();
            foreach (string rule in Comment.Replace(text, "").Split('}'))
            {
                int open = rule.IndexOf('{');
                if (open < 0) continue;
                var props = rule.Substring(open + 1).Split(';').Where(x => x.Contains(':')).Select(x => x.Split(':')[0].Trim()).ToList();
                foreach (string raw in rule.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    if (s.Length == 0) continue;
                    bool onKit = kit.IsMatch(s) || (sub != null && sub.IsMatch(Compound.Split(s).Last()));
                    if (onKit && props.Any(p => !Layout.IsMatch(p))) found.Add("paint " + path + " :: " + s);
                    Match st = StateClass.Match(s);
                    if (st.Success && !st.Groups[1].Value.StartsWith("ts-")) found.Add("state " + path + " :: " + s);
                    if (!onKit && props.Any(p => p.StartsWith("--hand"))) found.Add("hand " + path + " :: " + s);
                    if (LookSwitch.IsMatch(s)) found.Add("look " + path + " :: " + s);
                }
            }
            return found;
        }

        private static List<string> AllFindings(HashSet<string> blocks)
        {
            var subs = SubclassBlocks();
            var found = new List<string>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (DomainSheet(p)) found.AddRange(Findings(p, File.ReadAllText(p), blocks, subs));
                }
            return found;
        }

        [Test, Category("Core")]
        public void EveryDomainSheet_PlacesKitParts_ButNeverPaintsThem_OrDrawsItsOwnChosenLook()
        {
            var blocks = KitBlocks();
            Assert.Greater(blocks.Count, 40, "precondition: the kit's blocks were read from its views");
            Assert.IsTrue(blocks.Contains("ts-subrow") && blocks.Contains("ts-btn"), "precondition: the Sub-row and the Button are kit blocks");
            var all = AllFindings(blocks);
            var found = all.Where(f => !f.StartsWith("look ")).ToList();
            var fresh = found.Where(f => !Allowed.ContainsKey(f)).Distinct().ToList();
            var stale = Allowed.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(fresh, "a domain sheet paints a kit part or draws its own chosen look (use the kit's option):\n" + string.Join("\n", fresh));
            Assert.IsEmpty(stale, "fixed: take these lines off the allow-list:\n" + string.Join("\n", stale));
        }

        // U-CL PROPAGATE (AT-260, Q2): a domain sheet holds layout only; every look property (colour, face, edge, radius, opacity, type,
        // volume, hand line, a colour-valued custom property) is a kit part's or a global token's, even when its value is a var(--ts-*).
        // Per-file ratchet: it only goes down; what stays is named by design (DomainLookLines).
        private static readonly Regex LookProp = new(@"^(color|background-color|background-image|-unity-background-image-tint-color|border(-(top|right|bottom|left))?(-(left|right))?-(color|width|radius)|opacity|font-size|-unity-font|-unity-font-definition|-unity-font-style|letter-spacing|-unity-text-outline(-color|-width)?|text-shadow|--vol|--hand-[a-z0-9-]+)$");
        private static readonly Regex ColourValue = new(@"#[0-9a-fA-F]{3,8}\b|rgba?\(");

        public static int LookLines(string text)
        {
            int n = 0;
            foreach (string rule in Comment.Replace(text, "").Split('}'))
            {
                int open = rule.IndexOf('{');
                if (open < 0) continue;
                foreach (string d in rule.Substring(open + 1).Split(';'))
                {
                    int colon = d.IndexOf(':');
                    if (colon < 0) continue;
                    string prop = d.Substring(0, colon).Trim(), value = d.Substring(colon + 1).Trim();
                    if (LookProp.IsMatch(prop) || (prop.StartsWith("--") && ColourValue.IsMatch(value))) n++;
                }
            }
            return n;
        }

        // A client page's sheet: a domain sheet, or a page of the Services UI outside the kit (Path, Packs); never the Editor or dev tools.
        public static bool ClientSheet(string p) =>
            (DomainSheet(p) || (p.Contains("/Services/Runtime/Ui/") && !p.Contains("/Components/") && !p.Contains("/Theme/")))
            && !p.Contains("/Editor/") && !p.Contains("/DevTools/") && !p.Contains("/Dev/");

        private static readonly Dictionary<string, (int count, string why)> DomainLookLines = new()
        {
            ["Assets/Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss"] = (11, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/AppShell/Runtime/Explore/Screen/Explore.uss"] = (23, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss"] = (59, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss"] = (34, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss"] = (59, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/AppShell/Runtime/Router/AppScreens.uss"] = (1, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/About/About.uss"] = (119, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/Ar/Ar.uss"] = (24, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/Community/Community.uss"] = (6, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/Guides/Guides.uss"] = (21, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/Media/Media.uss"] = (180, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/Meta/Meta.uss"] = (16, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/Play/Play.uss"] = (90, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/Stories/Stories.uss"] = (66, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Blocks/Visit/Visit.uss"] = (50, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Elements/Components.uss"] = (105, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss"] = (131, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardParts.uss"] = (33, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = (85, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss"] = (21, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss"] = (3, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Guide/Runtime/Mascot/Screen/Mascots.uss"] = (4, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Guide/Runtime/Tour/Screen/GuideStrip.uss"] = (3, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Media/Runtime/Page/MediaGallery.uss"] = (1, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Media/Runtime/Page/MediaPage.uss"] = (23, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Services/Runtime/Ui/Packs/Packs.uss"] = (5, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Services/Runtime/Ui/Path/Path.uss"] = (24, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss"] = (19, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Wall/Runtime/Panel/World/WallPanel.uss"] = (2, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/Wall/Runtime/Session/Screen/ArStatus.uss"] = (8, "U-CL PROPAGATE: swapped for kit parts"),
            ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControl.uss"] = (37, "U-CL PROPAGATE: swapped for kit parts"),
        };

        [Test, Category("Core")]
        public void NoDomainSheet_CarriesALookProperty_BeyondItsAllowance()
        {
            var counts = new Dictionary<string, int>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (!ClientSheet(p)) continue;
                    int n = LookLines(File.ReadAllText(p));
                    if (n > 0) counts[p] = n;
                }
            Assert.IsTrue(counts.Count > 0 || DomainLookLines.Count == 0, "precondition: the domain sheets were read");
            var over = counts.Where(c => c.Value > (DomainLookLines.TryGetValue(c.Key, out var a) ? a.count : 0)).Select(c => "[\"" + c.Key + "\"] = (" + c.Value + ", \"\"),").ToList();
            var lower = DomainLookLines.Where(a => (counts.TryGetValue(a.Key, out int n) ? n : 0) < a.Value.count)
                .Select(a => a.Key + ": " + a.Value.count + " -> " + (counts.TryGetValue(a.Key, out int n) ? n : 0)).ToList();
            Assert.IsEmpty(over, "a domain sheet carries look properties (wear the kit part / a global token instead):\n" + string.Join("\n", over));
            Assert.IsEmpty(lower, "fewer look lines than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [Test]
        public void LookLines_CountsATokenColourAndAPlantedLiteral_NotLayout()
        {
            Assert.AreEqual(0, LookLines(".x { margin-top: 4px; flex-grow: 1; width: 20px; --ts-gap: 8px; }"), "layout and size tokens stay green");
            Assert.AreEqual(3, LookLines(".x { color: var(--ts-ink); background-color: #FF0000; --x-face: rgba(0,0,0,.2); }"), "a token colour, a planted literal and a colour token count");
        }

        [Test, Category("Core")]
        public void NoDomainSheet_SwitchesOnTheLook_BeyondItsAllowance()
        {
            var counts = AllFindings(KitBlocks()).Where(f => f.StartsWith("look ")).GroupBy(f => f.Substring(5, f.IndexOf(" :: ") - 5))
                .ToDictionary(g => g.Key, g => g.Count());
            Assert.Greater(counts.Values.Sum(), 30, "precondition: the domain sheets' look switches were read");
            var over = counts.Where(c => c.Value > (LookSwitches.TryGetValue(c.Key, out var a) ? a.count : 0)).Select(c => c.Key + " (" + c.Value + ")").ToList();
            var lower = LookSwitches.Where(a => (counts.TryGetValue(a.Key, out int n) ? n : 0) < a.Value.count)
                .Select(a => a.Key + ": " + a.Value.count + " -> " + (counts.TryGetValue(a.Key, out int n) ? n : 0)).ToList();
            Assert.IsEmpty(over, "a domain sheet switches on .ts-style-* / .ts-mode-* (give the kit part an option instead; .ts-voice-* too):\n" + string.Join("\n", over));
            Assert.IsEmpty(lower, "fewer look switches than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [TestCase("Assets/Framework/Media/Runtime/Page/MediaPage.uss", ".md-x .ts-subrow__close { opacity: 0.9; }", "paint")]
        [TestCase("Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss", ".card-x--on { background-color: var(--ts-ink); }", "state")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaGallery.uss", ".md-x { --hand-lw: 1.2; }", "hand")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaPage.uss", ".md-x .ts-bubble--solid { background-color: var(--ts-ink); }", "paint")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaPage.uss", ".md-x > .ts-icon { color: var(--ts-ink); }", "paint")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaPage.uss", ".md-x--lit { opacity: 0.5; }", "state")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaGallery.uss", ".md-x--in { opacity: 0.5; }", "state")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaGallery.uss", ".ts-style-balloons .md-x { margin-top: var(--ts-space-2); }", "look")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaGallery.uss", ".ts-voice-editorial .md-x { margin-top: var(--ts-space-2); }", "look")]
        public void OnePlantedLine_InADomainSheet_TurnsTheGuardRed(string path, string line, string kind)
        {
            var blocks = KitBlocks();
            Assert.IsTrue(DomainSheet(path), "precondition: a domain sheet");
            string text = File.ReadAllText(path);
            int before = Findings(path, text, blocks).Count;
            var after = Findings(path, text + "\n" + line + "\n", blocks);
            Assert.AreEqual(before + 1, after.Count, line);
            StringAssert.StartsWith(kind + " ", after.Last(), line);
        }

        [Test]
        public void APaintedSubclassBlock_TurnsTheGuardRed_ItsOwnElementsAndPlacementStayGreen()
        {
            var subs = SubclassBlocks();
            Assert.IsTrue(subs.Contains("guide-panel") && subs.Contains("guide-options"), "precondition: the guide's panel and options sheet derive from kit parts");
            var blocks = KitBlocks();
            const string path = "Assets/Framework/Guide/Runtime/Tour/Screen/GuideStrip.uss";
            Assert.AreEqual(1, Findings(path, ".guide-options { background-color: var(--ts-ink); }", blocks, subs).Count, "the part painted through its own block");
            Assert.IsEmpty(Findings(path, ".guide-options__row { background-color: var(--ts-ink); }\n.guide-options { margin-top: var(--ts-space-2); }", blocks, subs));
        }

        public static List<string> SurfacePaint(string path, string text)
        {
            var found = new List<string>();
            if (SurfaceOwners.Any(path.EndsWith)) return found;
            foreach (string rule in Comment.Replace(text, "").Split('}'))
            {
                int open = rule.IndexOf('{');
                if (open < 0) continue;
                var props = rule.Substring(open + 1).Split(';').Where(x => x.Contains(':')).Select(x => x.Split(':')[0].Trim()).ToList();
                foreach (string raw in rule.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    if (s.Length > 0 && SurfaceBlock.IsMatch(Compound.Split(s).Last()) && props.Any(p => !Layout.IsMatch(p))) found.Add(path + " :: " + s);
                }
            }
            return found;
        }

        [Test]
        public void OnlyTheSurfaceSheets_PaintASurface()
        {
            var sheets = Directory.GetFiles("Assets/Framework/Services/Runtime/Ui", "*.uss", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'))
                .Where(p => !p.Contains("/Generated")).ToList();
            Assert.IsTrue(sheets.Any(p => p.EndsWith(SurfaceOwners[0])), "precondition: the kit's sheets were read");
            var found = sheets.SelectMany(p => SurfacePaint(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(found, "a kit sheet paints a surface (give its part a TsSurface kind, or the kind a Surfaces.uss rule):\n" + string.Join("\n", found));
            const string planted = "Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss";
            Assert.AreEqual(1, SurfacePaint(planted, ".ts-x > .ts-surface--card { background-color: var(--ts-ink); }").Count, "a planted line turns it red");
            Assert.IsEmpty(SurfacePaint(planted, ".ts-panel__head { padding: 0; }\n.ts-panelbar { background-color: var(--ts-ink); }"), "elements, other blocks and placement stay green");
        }

        private static readonly Regex ControlBlock = new(@"\.ts-(ibtn|btn|chevron|row|list|chip|seg|choice)(?![a-z0-9]|-(?!-))");
        private static readonly Dictionary<string, string[]> ControlOwners = new()
        {
            ["ibtn"] = new[] { "/Buttons/Buttons.uss" }, ["btn"] = new[] { "/Buttons/Buttons.uss" },
            ["chevron"] = new[] { "/Buttons/Buttons.uss", "/Page/Page.uss" },
            ["row"] = new[] { "/Lists/Lists.uss" }, ["list"] = new[] { "/Lists/Lists.uss" }, ["chip"] = new[] { "/Chips/Chips.uss" },
            ["seg"] = new[] { "/Controls/Controls.uss" }, ["choice"] = new[] { "/Talk/Talk.uss" },
        };

        public static List<string> ControlPaint(string path, string text)
        {
            var found = new List<string>();
            foreach (string rule in Comment.Replace(text, "").Split('}'))
            {
                int open = rule.IndexOf('{');
                if (open < 0) continue;
                var props = rule.Substring(open + 1).Split(';').Where(x => x.Contains(':')).Select(x => x.Split(':')[0].Trim()).ToList();
                if (!props.Any(p => !Layout.IsMatch(p) && p != "translate")) continue;
                foreach (string raw in rule.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    var m = s.Length > 0 ? ControlBlock.Match(Compound.Split(s).Last()) : Match.Empty;
                    if (m.Success && !ControlOwners[m.Groups[1].Value].Any(path.EndsWith)) found.Add(path + " :: " + s);
                }
            }
            return found;
        }

        [Test]
        public void OnlyAControlsOwnSheet_PaintsTheControl()
        {
            var sheets = Directory.GetFiles("Assets/Framework/Services/Runtime/Ui", "*.uss", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'))
                .Where(p => !p.Contains("/Generated")).ToList();
            Assert.IsTrue(sheets.Any(p => p.EndsWith("/Buttons/Buttons.uss")), "precondition: the kit's sheets were read");
            var found = sheets.SelectMany(p => ControlPaint(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(found, "a kit sheet re-skins another part's control (give the control a form its owner sheet paints):\n" + string.Join("\n", found));
            Assert.AreEqual(1, ControlPaint(KitRoot + "/Nav/Nav.uss", ".ts-subrow__close .ts-ibtn__disc { background-color: var(--ts-clear); }").Count, "a planted disc re-skin turns it red");
            Assert.AreEqual(1, ControlPaint("Assets/Framework/Services/Runtime/Ui/Path/Path.uss", ".ts-path-list__here.ts-row--chosen { background-color: var(--ts-surface); }").Count, "a planted chosen-row re-skin turns it red");
            Assert.IsEmpty(ControlPaint(KitRoot + "/Nav/Nav.uss", ".ts-subrow__subs > .ts-btn { margin: 0 var(--ts-space-2) 0 0; }\n.ts-subrow__inner > .ts-chevron { position: absolute; translate: 0 -50%; }"), "placement stays green");
            Assert.IsEmpty(ControlPaint(KitRoot + "/Buttons/Buttons.uss", ".ts-ibtn--face-round > .ts-ibtn__disc { background-color: var(--ts-clear); }"), "the owner's own form stays green");
        }

        private static readonly Regex SubRowInlinePaint = new(
            @"\.(Chevron|Arc|SecondRow|Tab|Rule|Kinds\[[^\]]*\])\.style\.(opacity|backgroundColor|borderTopColor|borderBottomColor|borderLeftColor|borderRightColor|color|unityBackgroundImageTintColor)\s*=");
        private static readonly Dictionary<string, string> SubRowStrips = new()
        {
            ["tab"] = "the short line a client puts under its open button (SubRowView.Tab; On tap's Media, OT-45/127)",
            ["rule"] = "the main-row and Playful hand rule: SubRowView no longer builds it (C8 p2); its Nav.uss rules go in the C8 p2 sheet step",
            ["inner-rule"] = "the inner row's top line (Nav.uss; to SubRowArc in C8 phase 2)",
        };

        public static List<string> SubRowLinePainters(string path, string text)
        {
            var found = new List<string>();
            bool owner = path.EndsWith("/Components/Nav/Nav.uss");
            foreach (string rule in Comment.Replace(text, "").Split('}'))
            {
                int open = rule.IndexOf('{');
                if (open < 0) continue;
                var props = rule.Substring(open + 1).Split(';').Where(x => x.Contains(':')).Select(x => x.Split(':')[0].Trim()).ToList();
                if (!props.Contains("height") || !props.Contains("background-color")) continue;
                foreach (string raw in rule.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    var m = s.Length > 0 ? Regex.Match(Compound.Split(s).Last(), @"\.ts-subrow__([a-z-]+)") : Match.Empty;
                    if (m.Success && !(owner && SubRowStrips.ContainsKey(m.Groups[1].Value))) found.Add(path + " :: " + s);
                }
            }
            return found;
        }

        public static bool PaintsASubRowPart(string code) => code.Contains("SubRowView") && SubRowInlinePaint.IsMatch(code);

        [Test]
        public void TheSubRowLine_AndItsLightClose_AreTheKits()
        {
            var code = Directory.GetFiles("Assets", "*.cs", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'))
                .Where(p => !p.StartsWith(KitRoot + "/Nav/") && !p.Contains("/Tests/") && !p.Contains("/TestKit/")).ToList();
            Assert.IsTrue(code.Any(p => p.EndsWith("/OnTapView.cs")), "precondition: the Sub-row's users were read");
            var inline = code.Where(p => PaintsASubRowPart(File.ReadAllText(p))).ToList();
            Assert.IsEmpty(inline, "a file paints a Sub-row part inline (wear a form the kit paints):\n" + string.Join("\n", inline));
            var sheets = Directory.GetFiles("Assets", "*.uss", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'))
                .Where(p => !p.Contains("/Generated")).ToList();
            Assert.IsTrue(sheets.Any(p => p.EndsWith("/Components/Nav/Nav.uss")), "precondition: the kit's sheets were read");
            var strips = sheets.SelectMany(p => SubRowLinePainters(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(strips, "a sheet draws a second Sub-row line (the line is SubRowArc's or one of Nav.uss's named strips):\n" + string.Join("\n", strips));
            Assert.AreEqual(1, SubRowLinePainters(KitRoot + "/Nav/Nav.uss", ".ts-style-glass .ts-subrow__row { height: 3px; background-color: var(--ts-gold); }").Count, "a planted gold strip turns it red");
            Assert.AreEqual(1, SubRowLinePainters("Assets/Apps/X/X.uss", ".x .ts-subrow__rule { height: 3px; background-color: var(--ts-accent); }").Count, "a named strip outside its owner turns it red");
            Assert.IsTrue(PaintsASubRowPart("var row = new SubRowView(); row.Chevron.style.opacity = 1f;"), "a planted inline close paint turns it red");
            Assert.IsFalse(PaintsASubRowPart("var row = new SubRowView(); row.Chevron.style.translate = new Translate(0, 0);"), "placement stays green");
        }

        private static readonly Regex TransportKey = new(@"new TsIconButton\(\s*""(back10|fwd10|prev|next|play|pause|stop)""");

        public static bool BuildsATransport(string text) => TransportKey.Matches(text).Count >= 3;

        [Test]
        public void ATransport_IsTheKits()
        {
            var files = Directory.GetFiles("Assets/Framework", "*.cs", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'))
                .Where(p => !p.StartsWith(KitRoot) && !p.Contains("/Tests/") && !p.Contains("/Dev/")).ToList();
            Assert.IsTrue(files.Any(p => p.EndsWith("/GuideOptionsSheet.cs")), "precondition: the domains' code was read");
            var found = files.Where(p => BuildsATransport(File.ReadAllText(p))).ToList();
            Assert.IsEmpty(found, "a file builds its own transport keys (use TsTransport.Key and TsTransport.Row):\n" + string.Join("\n", found));
            Assert.IsTrue(BuildsATransport("a = new TsIconButton(\"back10\", \"glass\", \"s\"); b = new TsIconButton(\"pause\", \"main\", \"l\"); c = new TsIconButton(\"fwd10\", \"glass\", \"s\");"), "a planted row of three keys turns it red");
            Assert.IsFalse(BuildsATransport("a = TsTransport.Key(\"back10\", null); b = TsTransport.Key(\"pause\", null); c = new TsIconButton(\"play\", \"main\", \"l\"); d = new TsIconButton(\"share\", \"glass\", \"s\");"), "the kit's keys and one lone disc stay green");
        }

        private static readonly Regex ThumbPart = new(@"(thumb|__pic|picture)(?![a-z])");

        public static List<string> ThumbPaint(string path, string text)
        {
            var found = new List<string>();
            foreach (string rule in Comment.Replace(text, "").Split('}'))
            {
                int open = rule.IndexOf('{');
                if (open < 0) continue;
                var props = rule.Substring(open + 1).Split(';').Where(x => x.Contains(':')).Select(x => x.Split(':')[0].Trim()).ToList();
                if (!props.Any(p => p.StartsWith("border") && p.Contains("radius")) || !props.Any(p => p == "background-size" || p == "-unity-background-scale-mode")) continue;
                foreach (string raw in rule.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    if (s.Length > 0 && ThumbPart.IsMatch(Compound.Split(s).Last())) found.Add(path + " :: " + s);
                }
            }
            return found;
        }

        [Test]
        public void AThumb_WearsTheKitsThumb()
        {
            var sheets = Directory.GetFiles("Assets/Framework", "*.uss", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'))
                .Where(p => !p.StartsWith("Assets/Framework/Services/Runtime/Ui/")).ToList();
            Assert.IsTrue(sheets.Any(p => p.EndsWith("/MediaPage.uss")), "precondition: the domains' sheets were read");
            var found = sheets.SelectMany(p => ThumbPaint(p, File.ReadAllText(p))).ToList();
            Assert.IsEmpty(found, "a sheet paints its own thumb (wear TsMediaFrame.Thumb; keep its size):\n" + string.Join("\n", found));
            const string planted = "Assets/Framework/Media/Runtime/Page/MediaPage.uss";
            Assert.AreEqual(1, ThumbPaint(planted, ".md-x__thumb { width: 48px; border-radius: var(--ts-radius-m); background-size: cover; }").Count, "a planted rounded, cropped thumb turns it red");
            Assert.IsEmpty(ThumbPaint(planted, ".md-x__thumb { width: var(--md-thumb); height: var(--md-thumb); }\n.md-x__card { border-radius: var(--ts-radius-m); background-size: cover; }"), "a thumb's size and another part's face stay green");
        }

        [Test]
        public void TheThemesMaterialClasses_AreASurfaceKind_OrAWearMaterial()
        {
            var classes = File.ReadAllLines(ThemeAsset).Select(l => l.Trim()).Where(l => l.StartsWith("cls: ")).Select(l => l.Substring(5).Trim()).ToList();
            Assert.Greater(classes.Count, 4, "precondition: the theme's materials were read");
            Assert.Contains(TsSurface.Block + "--glass", classes, "the glass material is the glass surface");
            var known = TsSurface.Kinds.Select(k => TsSurface.Block + "--" + k).Concat(TsMaterial.Kinds.Select(TsMaterial.ClassOf)).ToList();
            var stray = classes.Where(c => c.StartsWith(TsSurface.Block) || c.StartsWith(TsMaterial.Prefix)).Where(c => !known.Contains(c)).ToList();
            Assert.IsEmpty(stray, "a theme material names a class no surface kind or wear material has:\n" + string.Join("\n", stray));
            Assert.IsFalse(known.Contains(TsMaterial.Prefix + "glass") || known.Contains(TsMaterial.Prefix + "solid--lip"), "the old glass and solid-lip materials are gone");
        }

        private static readonly Dictionary<string, string> Marks = new()
        {
            ["pill Assets/Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss :: .cam-view__tag"] = "A1: the camera's tag becomes a TsBadge",
            ["pill Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__dots"] = "A1: the entry's dots become TsDots (Pill)",
            ["dot Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__dot"] = "A1: the entry's dots become TsDots",
            ["dot Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-facts__dot"] = "A9: the facts' dot becomes a TsStatusDot",
            ["dot Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-gallery__dot"] = "A10: the card gallery's dots become TsDots round",
            ["line Assets/Framework/Card/Runtime/Blocks/Play/Play.uss :: .card-collect__track"] = "A11: the collect block's track becomes a TsProgress",
            ["dot Assets/Framework/Card/Runtime/Blocks/Visit/Visit.uss :: .card-locator__dot"] = "A9: the locator's dot becomes a TsStatusDot",
            ["line Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-progress__bar"] = "A7: the navigation's progress becomes a TsProgress (its tinted pieces need the Fill's family tint, with the card navigation)",
            ["line Assets/Framework/WallTime/Runtime/Control/Screen/TimeControl.uss :: .ts-time__track"] = "A13: the time control's track becomes a TsProgress",
        };
        private static readonly string[] MarkOwners = { "/Components/Messages/Messages.uss" };
        private static readonly Regex AnyControl = new(@"(slider|switch|field|btn|^unity-)");
        private static readonly Regex ElementControl = new(@"(chip|seg|disc|knob|thumb|avatar|toggle|check|radio)");
        private static readonly Regex DotSize = new(@"^var\(--[a-z0-9-]*(dot|space-[123])\)$|^([1-9]|1\d|20)px$");
        private static readonly Regex DotName = new(@"(^|[_-])dot$");
        private static readonly Regex PillName = new(@"(tag|pill|badge|dots|count|label|stamp)");
        private static readonly Regex LineHeight = new(@"^var\(--ts-(progress-height|segment-height)\)$|^[2-6]px$");
        private static readonly Regex LineName = new(@"(progress|track|fill)");
        private static readonly Regex ClassName = new(@"\.([a-z0-9_-]+)");

        public static List<string> MarkFindings(string path, string text)
        {
            var found = new List<string>();
            if (MarkOwners.Any(path.EndsWith)) return found;
            foreach (string rule in Comment.Replace(text, "").Split('}'))
            {
                int open = rule.IndexOf('{');
                if (open < 0) continue;
                var props = new Dictionary<string, string>();
                foreach (string d in rule.Substring(open + 1).Split(';').Where(x => x.Contains(':')))
                    props[d.Substring(0, d.IndexOf(':')).Trim()] = d.Substring(d.IndexOf(':') + 1).Trim();
                if (!props.ContainsKey("background-color")) continue;
                string radius = props.TryGetValue("border-top-left-radius", out string r) ? r : props.TryGetValue("border-radius", out r) ? r : "";
                props.TryGetValue("width", out string w);
                props.TryGetValue("height", out string h);
                foreach (string raw in rule.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    if (s.Length == 0) continue;
                    var classes = ClassName.Matches(Compound.Split(s).Last()).Cast<Match>().Select(m => m.Groups[1].Value).ToList();
                    string Element(string c) => c.Substring(c.LastIndexOf("__") < 0 ? 0 : c.LastIndexOf("__") + 2).Split(new[] { "--" }, System.StringSplitOptions.None)[0];
                    if (classes.Any(c => AnyControl.IsMatch(c) || ElementControl.IsMatch(Element(c)))) continue;
                    if (w != null && w == h && (radius == "var(--ts-radius-round)" && DotSize.IsMatch(w) || classes.Any(c => DotName.IsMatch(c))))
                        found.Add("dot " + path + " :: " + s);
                    else if (radius == "var(--ts-pill-radius)" && props.Keys.Any(k => k.StartsWith("padding")) && classes.Any(c => PillName.IsMatch(c)))
                        found.Add("pill " + path + " :: " + s);
                    else if (h != null && LineHeight.IsMatch(h) && classes.Any(c => LineName.IsMatch(c)))
                        found.Add("line " + path + " :: " + s);
                }
            }
            return found;
        }

        [Test, Category("Core")]
        public void OnlyTheKitOwners_DrawDotsPillsAndProgressLines()
        {
            var found = new List<string>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (!p.Contains("/Generated") && !p.Contains("/Tests/")) found.AddRange(MarkFindings(p, File.ReadAllText(p)));
                }
            Assert.IsTrue(found.Count > 0 || Marks.Count == 0, "precondition: the sheets were read");
            var fresh = found.Where(f => !Marks.ContainsKey(f)).Distinct().ToList();
            var stale = Marks.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(fresh, "a sheet draws its own dot, pill or progress line (use TsStatusDot, TsDots, TsBadge / TsBadge.Wear or TsProgress):\n" + string.Join("\n", fresh));
            Assert.IsEmpty(stale, "fixed: take these lines off the marks allow-list:\n" + string.Join("\n", stale));
        }

        [TestCase(".x-y__dot { width: var(--ts-dot-size); height: var(--ts-dot-size); background-color: var(--ts-accent); }", "dot")]
        [TestCase(".x-y__tag { padding: 4px 8px; border-radius: var(--ts-pill-radius); background-color: var(--ts-accent); }", "pill")]
        [TestCase(".x-y__progress { height: var(--ts-progress-height); background-color: var(--ts-accent); }", "line")]
        public void APlantedMark_TurnsTheMarksGuardRed(string line, string kind)
        {
            const string path = "Assets/Framework/Media/Runtime/Page/MediaGallery.uss";
            string text = File.ReadAllText(path);
            var after = MarkFindings(path, text + "\n" + line + "\n");
            Assert.AreEqual(MarkFindings(path, text).Count + 1, after.Count, line);
            StringAssert.StartsWith(kind + " ", after.Last(), line);
            Assert.IsEmpty(MarkFindings("Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss", line), "the kit's marks sheet owns it");
        }

        [Test]
        public void AControl_StaysGreen_UnderTheMarksGuard()
        {
            const string path = "Assets/Framework/Media/Runtime/Page/MediaGallery.uss";
            Assert.IsEmpty(MarkFindings(path, ".x-y__knob { width: 20px; height: 20px; border-radius: var(--ts-radius-round); background-color: var(--ts-accent); }\n" +
                ".x-slider__track { height: 4px; background-color: var(--ts-hair); }\n" +
                ".x-y__play { padding: 4px 8px; border-radius: var(--ts-pill-radius); background-color: var(--ts-accent); }"), "a knob, a slider's track and a pill-shaped button are controls");
        }

        private static readonly Dictionary<string, string> Grounds = new()
        {
            ["Assets/Framework/AppShell/Runtime/Router/AppScreens.uss :: .app-screens__ground"] = "A2: the screens' ground under a page in passage becomes a TsScreen page form",
            ["Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-takeover"] = "A7: the card's full page (TakeoverView on PageView's over form) takes the page form's ground",
        };
        private static readonly Regex GroundPaint = new(@"^var\(--ts-(?:bg|sheet-open)\)$");

        public static List<string> GroundFindings(string path, string text)
        {
            var found = new List<string>();
            foreach (string rule in Comment.Replace(text, "").Split('}'))
            {
                int open = rule.IndexOf('{');
                if (open < 0) continue;
                string body = rule.Substring(open + 1);
                var props = new Dictionary<string, string>();
                foreach (string d in body.Split(';').Where(x => x.Contains(':')))
                    props[d.Substring(0, d.IndexOf(':')).Trim()] = d.Substring(d.IndexOf(':') + 1).Trim();
                bool fullBleed = props.TryGetValue("position", out string pos) && pos == "absolute"
                    && new[] { "left", "top", "right", "bottom" }.All(k => props.TryGetValue(k, out string v) && v == "0");
                bool ground = props.TryGetValue("background-color", out string bg) && GroundPaint.IsMatch(bg);
                if (!(fullBleed && ground) && !body.Contains(TsScreen.GroundToken)) continue;
                foreach (string raw in rule.Substring(0, open).Split(','))
                {
                    string sel = Space.Replace(raw.Trim(), " ");
                    if (sel.Length > 0) found.Add(path + " :: " + sel);
                }
            }
            return found;
        }

        [Test, Category("Core")]
        public void NoDomainSheet_PaintsAPageGround_TheFrameDoes()
        {
            var found = new List<string>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (DomainSheet(p)) found.AddRange(GroundFindings(p, File.ReadAllText(p)));
                }
            Assert.IsTrue(found.Count > 0 || Grounds.Count == 0, "precondition: the domain sheets were read");
            var fresh = found.Where(f => !Grounds.ContainsKey(f)).ToList();
            var stale = Grounds.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(fresh, "a domain sheet paints a page ground (stand the page on TsScreen; its form brings the ground):\n" + string.Join("\n", fresh));
            Assert.IsEmpty(stale, "fixed: take these lines off the ground allow-list:\n" + string.Join("\n", stale));
        }

        [TestCase(".x-page { position: absolute; left: 0; top: 0; right: 0; bottom: 0; background-color: var(--ts-bg); }")]
        [TestCase(".x-page { position: absolute; left: 0; top: 0; right: 0; bottom: 0; background-color: var(--ts-sheet-open); }")]
        [TestCase(".x-page { --ts-page-ground: var(--ts-surface); }")]
        [TestCase(".x-page__band { background-color: var(--ts-page-ground); }")]
        public void APlantedGround_TurnsTheGroundGuardRed(string line)
        {
            const string path = "Assets/Framework/AppShell/Runtime/Explore/Screen/Explore.uss";
            string text = File.ReadAllText(path);
            Assert.AreEqual(GroundFindings(path, text).Count + 1, GroundFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [Test]
        public void AFullBleedScrimOrAnInsetGround_StaysGreen()
        {
            const string path = "Assets/Framework/AppShell/Runtime/Explore/Screen/Explore.uss";
            Assert.IsEmpty(GroundFindings(path, ".x-dim { position: absolute; left: 0; top: 0; right: 0; bottom: 0; background-color: var(--ts-scrim); }\n" +
                ".x-pill { background-color: var(--ts-sheet-open); }\n.x-page { position: absolute; left: 0; top: 0; right: 0; bottom: 0; }"));
        }

        public const string GallerySheet = "Assets/Framework/Services/Dev/ComponentGallery/ComponentGallery.uss";
        private static readonly Dictionary<string, string> GalleryPaints = new()
        {
            [".cg-col"] = "D-1: the gallery's own column ground (dev chrome, not a demo)",
            [".cg-section"] = "D-1: the gallery's own section rule (dev chrome, not a demo)",
            [".cg-shot"] = "A5 P3 (KIT-30: the demo stage part)", [".cg-shot--tall"] = "A5 P3 (KIT-30: the demo stage part)",
            [".cg-frame"] = "A5 P3 (KIT-30: the demo stage part)", [".cg-sheet-shot"] = "A5 P3 (KIT-30: the demo stage part)",
            [".cg-fx-stage"] = "A5 P3 (KIT-30: the demo stage part)", [".cg-fx-subject"] = "A5 P3 (KIT-30: the demo stage part)",
            [".cg-fx-preview"] = "A5 P3 (KIT-30: the demo stage part)", [".cg-fx-page"] = "A5 P3 (KIT-30: the demo stage part)",
            [".cg-fx-slide"] = "A5 P3 (KIT-30: the demo stage part)", [".cg-fx-slide--next"] = "A5 P3 (KIT-30: the demo stage part)",
            [".cg-fx-picture"] = "A5 P3 (KIT-30: the demo stage part)", [".cg-read-block"] = "A5 P3 (KIT-30: the demo stage part)",
            [".cg-read-cap"] = "A5 P3 (KIT-30: the demo stage part)", [".cg-tl-tile"] = "A5 P3 (KIT-30: the demo stage part)",
        };
        private static readonly Regex GalleryPaint = new(@"(?<![\w-])(?:background-color|border(?:-top|-right|-bottom|-left)?-color|border(?:-top|-bottom)-(?:left|right)-radius)\s*:(?>\s*)(?!var\(--ts-clear\))");

        public static List<string> GalleryPaintRules(string text) =>
            Regex.Matches(Regex.Replace(text, @"/\*.*?\*/", "", RegexOptions.Singleline), @"([^{}]*)\{([^{}]*)\}").Cast<Match>()
                .Where(m => GalleryPaint.IsMatch(m.Groups[2].Value)).Select(m => m.Groups[1].Value.Trim()).ToList();

        [Test]
        public void TheGallerySheet_PaintsNoSurfaceOfItsOwn_ButTheNamedOnes()
        {
            var rules = GalleryPaintRules(File.ReadAllText(GallerySheet));
            Assert.IsEmpty(rules.Where(r => !GalleryPaints.ContainsKey(r)).ToList(), "a gallery demo paints its own surface (KIT-30: use a kit part)");
            Assert.IsEmpty(GalleryPaints.Keys.Where(k => !rules.Contains(k)).ToList(), "named paints the sheet holds no more: drop them");
            Assert.AreEqual(1, GalleryPaintRules(".cg-x { background-color: var(--ts-glass-sheet); }\n.cg-y { background-color: var(--ts-clear); }").Count, "a planted paint is caught, a clear face is not");
        }

        [Test]
        public void LayoutOnAKitPart_IsPlacement_AndStaysGreen()
        {
            var blocks = KitBlocks();
            const string path = "Assets/Framework/Media/Runtime/Page/MediaPage.uss";
            Assert.IsEmpty(Findings(path, ".md-x .ts-subrow__close { margin-top: var(--ts-space-2); flex-grow: 1; }", blocks));
        }
    }
}
