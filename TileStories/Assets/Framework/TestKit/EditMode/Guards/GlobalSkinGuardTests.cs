// The global skin guard: domain sheets place kit parts but never paint them.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class GlobalSkinGuardTests
    {
        private const string KitRoot = "Assets/Framework/Services/Runtime/Ui/Components";

        private static readonly Dictionary<string, string> Allowed = new()
        {
            ["state Assets/Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss :: .cam-view__mk--on"] = "U-AT3b E11: the camera frame becomes TsShowFrame's Scan look (AT-50)",
            ["state Assets/Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss :: .cam-view__tag--on"] = "U-AT3b E11: the camera frame becomes TsShowFrame's Scan look (AT-50)",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .ts-style-balloons .st__in > .ts-hills > .ts-hill--back"] = "U-AT3b: the entry hills' Playful tilt moves into TsHills",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .ts-style-balloons .entry-bg--figure > .ts-hills > .ts-hill--back"] = "U-AT3b: the entry hills' Playful tilt moves into TsHills",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__lang .ts-seg"] = "U-AT3b E8: the language segmented takes TsSegmented's default",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__lang .ts-seg__item"] = "U-AT3b E8: the language segmented takes TsSegmented's default",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__lang .ts-seg__words"] = "U-AT3b E8: the language segmented takes TsSegmented's default",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__lang .ts-seg__item--on"] = "U-AT3b E8: the language segmented takes TsSegmented's default",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .entry-page__lang .ts-seg__item--on > .ts-seg__words"] = "U-AT3b E8: the language segmented takes TsSegmented's default",
            ["paint Assets/Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss :: .ts-style-balloons .entry-page__lang .ts-seg__item--on > .ts-frame"] = "U-AT3b E8: the language segmented takes TsSegmented's default",
            ["state Assets/Framework/AppShell/Runtime/Router/AppScreens.uss :: .app-screens__ground--on"] = "AppShell: a screen's ground shown (a layer, not a chosen look); renamed in U-AT3b",
            ["paint Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-facts__life > .ts-type.card-facts__life-label"] = "U-AT2 AT-49: --ts-type-caps declared once; the caps label becomes a kit type role",
            ["paint Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-fun__box > .ts-type.card-fun__heading"] = "U-AT2 AT-49: --ts-type-caps declared once; the caps label becomes a kit type role",
            ["state Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-status__step--current"] = "U-DC23: the status steps become TsProgress segments",
            ["state Assets/Framework/Card/Runtime/Blocks/About/About.uss :: .card-status__step--current .card-status__step-name"] = "U-DC23: the status steps become TsProgress segments",
            ["state Assets/Framework/Card/Runtime/Blocks/Community/Community.uss :: .card-feedback__vote--on"] = "U-AT3a E3 (AT-46): the votes become TsButton states",
            ["state Assets/Framework/Card/Runtime/Blocks/Community/Community.uss :: .card-feedback__vote--on .card-feedback__glyph"] = "U-AT3a E3 (AT-46): the votes become TsButton states",
            ["state Assets/Framework/Card/Runtime/Blocks/Guides/Guides.uss :: .card-audio__chip--on"] = "U-AT3b E9 (AT-46): the audio chips become TsChip",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-gallery__dot--current"] = "U-MD3b: the card gallery's dots become TsDots",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-gallery__thumb--current"] = "U-MD3b: the card gallery's thumbs become the item bar",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-takeover__chip--current"] = "U-AT3b E9 (AT-46): the takeover chips become TsChip",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-takeover__chip--current .card-icon__frame"] = "U-AT3b E9 (AT-46): the takeover chips become TsChip",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-takeover__chip--current .card-icon__bar"] = "U-AT3b E9 (AT-46): the takeover chips become TsChip",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-takeover__chip--current .card-icon__dot"] = "U-AT3b E9 (AT-46): the takeover chips become TsChip",
            ["state Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-video__chapter--current"] = "U-MD7b: the video chapters become TsListRow Selected",
            ["paint Assets/Framework/Card/Runtime/Blocks/Media/Media.uss :: .card-media-look__explore .ts-row__words"] = "U-MD4c: Explore all = TsOpenRow (AT-48)",
            ["state Assets/Framework/Card/Runtime/Blocks/Play/Play.uss :: .card-poll__option--chosen"] = "U-AT3a E3 (AT-46): the poll options become TsButton states",
            ["state Assets/Framework/Card/Runtime/Blocks/Stories/Stories.uss :: .card-story__segment--current"] = "U-DC23: the story segments become TsProgress segments",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--current .nav-tabs__label"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--current .nav-tabs__underline"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--icon.nav-tabs__tab--current"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--icon.nav-tabs__tab--current:hover"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-tabs__tab--icon.nav-tabs__tab--current:active"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-chip--current .nav-chip__pill"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-chip--current .nav-chip__label"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-progress__segment--current .nav-progress__bar"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["state Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss :: .nav-progress__segment--current .nav-progress__label"] = "U-DC23 (AT-58): the card's alternate nav looks wear TsChip/TsSegmented states",
            ["paint Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss :: .card-block-slot > .ts-type.card-block-heading"] = "U-AT2 AT-49: --ts-type-caps declared once",
            ["state Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss :: .result-row--selected"] = "U-AT3a E3 (AT-46): the result row becomes TsListRow Selected",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .guide-panel .ts-type.guide-panel__eyebrow"] = "U-AT2 AT-49: --ts-type-caps declared once",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .guide-panel .ts-type.guide-panel__showing"] = "U-AT2 AT-49: --ts-type-caps declared once",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .guide-panel .ts-field__input > .unity-text-field__input"] = "U-GU1: the ask field's size comes from TsField's own size",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .guide-panel .ts-field__input .unity-base-text-field__input"] = "U-GU1: the ask field's size comes from TsField's own size",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .ts-bubble.ask-offer .ts-bubble__sign > .ts-icon"] = "U-GU1: the offer bubble's signature ink becomes a TsBubble kind",
            ["paint Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss :: .ts-bubble.ask-offer .ts-bubble__who"] = "U-GU1: the offer bubble's signature ink becomes a TsBubble kind",
            ["state Assets/Framework/Media/Runtime/Page/MediaGallery.uss :: .md-gallery__density-dot--on"] = "U-MD4c: the density dots become TsDots",
            ["paint Assets/Framework/Media/Runtime/Page/MediaPage.uss :: .md-picture__frame > .ts-media__frame"] = "U-MD6c: the picture frame's corners come from TsMediaFrame",
            ["paint Assets/Framework/Media/Runtime/Page/MediaPage.uss :: .ts-style-balloons .ts-panel--glass.md-page__plate--model > .ts-frame"] = "U-MD6c: the 3D/360 plates' Playful face comes from TsPanel",
            ["paint Assets/Framework/Media/Runtime/Page/MediaPage.uss :: .ts-style-balloons .ts-panel--glass.md-page__plate--pano > .ts-frame"] = "U-MD6c: the 3D/360 plates' Playful face comes from TsPanel",
            ["state Assets/Framework/Media/Runtime/Page/MediaPage.uss :: .md-audio__dot--on"] = "U-MD5b: the audio chapter dots become TsDots",
            ["paint Assets/Framework/Media/Runtime/Page/MediaTile.uss :: .md-overline > .ts-type.md-overline__words"] = "U-AT2 AT-49: --ts-type-caps declared once",
            ["paint Assets/Framework/Media/Runtime/Page/MediaTile.uss :: .ts-style-balloons .md-tile > .ts-frame"] = "U-AT3a E13: the tile's hand frame takes the kit's (no line on thumbnails, AT-67)",
            ["paint Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss :: .ts-glass-vol .ts-ontap--panel > .ts-ontap__picture > .ts-volume"] = "U-OT: the picture's volume kind (--ts-picture-volume, NB-59) moves into TsVolume",
            ["paint Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss :: .ts-ontap__eyebrow > .ts-type"] = "U-OT: the eyebrow's type role moves into the kit (TsType eyebrow)",
            ["paint Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss :: .ts-ontap--bunch .ts-ontap__eyebrow > .ts-type"] = "U-OT: the eyebrow's type role moves into the kit (TsType eyebrow)",
        };

        private static readonly Regex BlockName = new(@"(?:Block|RootClass)\s*=\s*""(ts-[a-z0-9-]+)""");
        private static readonly Regex StateClass = new(@"\.([a-z0-9-]+(?:__[a-z0-9-]+)?)--(on|chosen|current|selected|checked)(?![a-z0-9_-])");
        private static readonly Regex Layout = new(@"^(position|left|right|top|bottom|margin(-\w+)?|padding(-\w+)?|flex(-[\w-]+)?|align-(items|self|content)|justify-content|(min-|max-)?(width|height)|display|-unity-text-align|white-space|overflow|text-overflow)$");
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex Space = new(@"\s+");

        public static HashSet<string> KitBlocks()
        {
            var blocks = new HashSet<string> { "ts-frame" };
            foreach (string f in Directory.GetFiles(KitRoot, "*.cs", SearchOption.AllDirectories))
                foreach (Match m in BlockName.Matches(File.ReadAllText(f))) blocks.Add(m.Groups[1].Value);
            return blocks;
        }

        public static bool DomainSheet(string path) =>
            path.EndsWith(".uss") && !path.Contains("/Services/Runtime/Ui/") && !path.Contains("/Services/Dev")
            && !path.Contains("/Tests/") && !path.Contains("/Generated");

        public static List<string> Findings(string path, string text, HashSet<string> blocks)
        {
            var kit = new Regex(@"\.(" + string.Join("|", blocks.OrderByDescending(b => b.Length).Select(Regex.Escape)) + @")(?![a-z0-9-])");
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
                    bool onKit = kit.IsMatch(s);
                    if (onKit && props.Any(p => !Layout.IsMatch(p))) found.Add("paint " + path + " :: " + s);
                    Match st = StateClass.Match(s);
                    if (st.Success && !st.Groups[1].Value.StartsWith("ts-")) found.Add("state " + path + " :: " + s);
                    if (!onKit && props.Any(p => p.StartsWith("--hand"))) found.Add("hand " + path + " :: " + s);
                }
            }
            return found;
        }

        private static List<string> AllFindings(HashSet<string> blocks)
        {
            var found = new List<string>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (DomainSheet(p)) found.AddRange(Findings(p, File.ReadAllText(p), blocks));
                }
            return found;
        }

        [Test, Category("Core")]
        public void EveryDomainSheet_PlacesKitParts_ButNeverPaintsThem_OrDrawsItsOwnChosenLook()
        {
            var blocks = KitBlocks();
            Assert.Greater(blocks.Count, 40, "precondition: the kit's blocks were read from its views");
            Assert.IsTrue(blocks.Contains("ts-subrow") && blocks.Contains("ts-btn"), "precondition: the Sub-row and the Button are kit blocks");
            var found = AllFindings(blocks);
            var fresh = found.Where(f => !Allowed.ContainsKey(f)).Distinct().ToList();
            var stale = Allowed.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(fresh, "a domain sheet paints a kit part or draws its own chosen look (use the kit's option):\n" + string.Join("\n", fresh));
            Assert.IsEmpty(stale, "fixed: take these lines off the allow-list:\n" + string.Join("\n", stale));
        }

        [TestCase("Assets/Framework/Media/Runtime/Page/MediaPage.uss", ".md-x .ts-subrow__close { opacity: 0.9; }", "paint")]
        [TestCase("Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss", ".card-x--on { background-color: var(--ts-ink); }", "state")]
        [TestCase("Assets/Framework/Media/Runtime/Page/MediaTile.uss", ".md-x { --hand-lw: 1.2; }", "hand")]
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
        public void LayoutOnAKitPart_IsPlacement_AndStaysGreen()
        {
            var blocks = KitBlocks();
            const string path = "Assets/Framework/Media/Runtime/Page/MediaPage.uss";
            Assert.IsEmpty(Findings(path, ".md-x .ts-subrow__close { margin-top: var(--ts-space-2); flex-grow: 1; }", blocks));
        }
    }
}
