// G-B (U-CL C5, AT-215): every button and control is the kit's. Sheet side: a domain rule whose subject is a control and paints it (kit
// blocks and world bars, G-W, aside). Code side: a raw Button, Toggle, Slider, SliderInt, RadioButton or DropdownField outside the kit in a
// UI Toolkit file (G-L keeps Label and TextField). Today's are a shrink-only allowance per file, each with the area round that rebuilds it.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class ControlGuardTests
    {
        private const string Kit = "/Services/Runtime/Ui/";
        private static readonly string[] Roots = { "Assets/Framework", "Assets/Apps" };
        private static readonly string[] Skipped = { "/Tests/", "/TestKit/", "/Generated", "/Dev/", "/DevTools/", "/Editor/" };
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex LineComment = new(@"//[^\n]*");
        private static readonly Regex Space = new(@"\s+");
        private static readonly Regex Class = new(@"\.([a-z0-9_-]+)");
        private static readonly Regex Control = new(@"(button|btn|chip|pill|toggle|switch|slider|seg(ment)?|key|disc|knob|thumb|choice|action|cta|close|add|directions|suggestion|full-view|cam)s?(--[a-z0-9-]+)?$");
        private static readonly Regex Paint = new(@"^(background-color|background-image|border(-(top|bottom|left|right))?-(width|color)|border(-(top|bottom)-(left|right))?-radius|border-color|opacity|--hand[-a-z]*|--vol|scale|translate)$");
        private static readonly Regex Zero = new(@"^0(px)?$");
        private static readonly Regex Raw = new(@"\bnew\s+(?:UnityEngine\.UIElements\.)?(?:Button|Toggle|Slider|SliderInt|RadioButton|DropdownField)\s*[({]|(?<![\w.])(?:Button|Toggle|Slider|SliderInt|RadioButton|DropdownField)\s+_?\w+\s*=\s*new\s*\(");
        private static readonly Regex KitBlock = new(@"(?:Block|RootClass|UssClass)\s*=\s*""(ts-[a-z0-9-]+)""");

        public static readonly Dictionary<string, (int count, string owner)> Allowed = new()
        {
            ["Assets/Framework/AppShell/Runtime/Explore/Screen/Explore.uss"] = (2, "A2"),
            ["Assets/Framework/AppShell/Runtime/Explore/Screen/ExploreView.cs"] = (1, "A2"),
            ["Assets/Framework/Card/Runtime/ArPlacement/Screen/PlacedModelChipView.cs"] = (2, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/About/About.uss"] = (4, "A9"),
            ["Assets/Framework/Card/Runtime/Blocks/About/ActionsBlockView.cs"] = (1, "A9"),
            ["Assets/Framework/Card/Runtime/Blocks/Ar/Ar.uss"] = (4, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Ar/PlaceInArBlockView.cs"] = (1, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Ar/ShowOnWallBlockView.cs"] = (2, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Guides/AudioGuideBlockView.cs"] = (1, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Guides/Guides.uss"] = (1, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Media/HotspotImageBlockView.cs"] = (2, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Media/Media.uss"] = (5, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Media/PreviewBlockView.cs"] = (1, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Media/VideoBlockView.cs"] = (1, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Media/VideoPanel.cs"] = (4, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Meta/Meta.uss"] = (3, "A9"),
            ["Assets/Framework/Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs"] = (1, "A7"),
            ["Assets/Framework/Card/Runtime/Blocks/Play/CollectBlockView.cs"] = (1, "A11"),
            ["Assets/Framework/Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs"] = (2, "A11"),
            ["Assets/Framework/Card/Runtime/Blocks/Play/Play.uss"] = (7, "A11"),
            ["Assets/Framework/Card/Runtime/Blocks/Stories/DialogueBlockView.cs"] = (2, "A11"),
            ["Assets/Framework/Card/Runtime/Blocks/Stories/Stories.uss"] = (6, "A11"),
            ["Assets/Framework/Card/Runtime/Blocks/Stories/StoryChaptersBlockView.cs"] = (1, "A11"),
            ["Assets/Framework/Card/Runtime/Blocks/Visit/RelatedBlockView.cs"] = (1, "A9"),
            ["Assets/Framework/Card/Runtime/Blocks/Visit/TodayMapBlockView.cs"] = (1, "A9"),
            ["Assets/Framework/Card/Runtime/Blocks/Visit/Visit.uss"] = (1, "A9"),
            ["Assets/Framework/Card/Runtime/Blocks/Visit/WallLocatorBlockView.cs"] = (1, "A9"),
            ["Assets/Framework/Card/Runtime/Elements/PageFootView.cs"] = (2, "A8"),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss"] = (7, "A7"),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/NavItems.cs"] = (3, "A7"),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/NextUpNavView.cs"] = (1, "A7"),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/ProgressMapNavView.cs"] = (1, "A7"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardParts.uss"] = (2, "A7"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CompactRowView.cs"] = (2, "A7"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = (3, "A6"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs"] = (1, "A6"),
            ["Assets/Framework/Card/Runtime/Time/Screen/CardTimeChip.cs"] = (1, "A8"),
            ["Assets/Framework/Find/Runtime/Screen/Filter/FilterTrayView.cs"] = (2, "A14"),
            ["Assets/Framework/Find/Runtime/Screen/Results/ResultsListView.cs"] = (1, "A14"),
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchOverlayView.cs"] = (1, "A14"),
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss"] = (2, "A14"),
            ["Assets/Framework/Media/Runtime/Page/MediaPage.uss"] = (1, "A4"),
            ["Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSlider.cs"] = (1, "K10: the kit's slider wraps Unity's Slider (its one owner)"),
            ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControl.uss"] = (1, "A13"),
            ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControlView.cs"] = (2, "A13"),
        };

        private static HashSet<string> _kitBlocks;

        private static HashSet<string> KitBlocks()
        {
            if (_kitBlocks != null) return _kitBlocks;
            _kitBlocks = new HashSet<string> { "ts-frame" };
            foreach (string f in Directory.GetFiles("Assets/Framework/Services/Runtime/Ui", "*.cs", SearchOption.AllDirectories))
                foreach (Match m in KitBlock.Matches(File.ReadAllText(f))) _kitBlocks.Add(m.Groups[1].Value);
            return _kitBlocks;
        }

        private static bool Paints(KeyValuePair<string, string> p) =>
            Paint.IsMatch(p.Key) && !Zero.IsMatch(p.Value) && !(p.Key == "background-color" && p.Value.Contains("--ts-clear"));

        public static List<string> SheetFindings(string path, string text)
        {
            var found = new List<string>();
            if (path.Contains(Kit)) return found;
            foreach (string chunk in Comment.Replace(text, "").Split('}'))
            {
                int open = chunk.IndexOf('{');
                if (open < 0) continue;
                var props = new Dictionary<string, string>();
                foreach (string d in chunk.Substring(open + 1).Split(';'))
                {
                    int at = d.IndexOf(':');
                    if (at > 0) props[d.Substring(0, at).Trim()] = d.Substring(at + 1).Trim();
                }
                if (!props.Any(Paints)) continue;
                foreach (string raw in chunk.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    var classes = Class.Matches(s);
                    if (classes.Count == 0) continue;
                    string last = classes[classes.Count - 1].Groups[1].Value;
                    string element = last.Contains("__") ? last.Substring(last.LastIndexOf("__") + 2) : last;
                    string block = last.Split(new[] { "__" }, System.StringSplitOptions.None)[0].Split(new[] { "--" }, System.StringSplitOptions.None)[0];
                    if (!Control.IsMatch(element) || KitBlocks().Contains(block) || WorldBarGuardTests.IsBar(last)) continue;
                    found.Add("paint " + path + " :: " + s);
                }
            }
            return found;
        }

        public static List<string> CodeFindings(string path, string code)
        {
            if (!code.Contains("UnityEngine.UIElements")) return new List<string>();
            string bare = LineComment.Replace(Comment.Replace(code, ""), "");
            return Raw.Matches(bare).Cast<Match>().Select(m => "raw " + path + " :: " + m.Value.Trim()).ToList();
        }

        private static IEnumerable<string> Files(string pattern) =>
            Roots.SelectMany(r => Directory.GetFiles(r, pattern, SearchOption.AllDirectories)).Select(f => f.Replace('\\', '/'))
                .Where(f => !Skipped.Any(f.Contains));

        public static Dictionary<string, int> Today()
        {
            var counts = new Dictionary<string, int>();
            foreach (string f in Files("*.uss"))
            {
                int n = SheetFindings(f, File.ReadAllText(f)).Count;
                if (n > 0) counts[f] = n;
            }
            foreach (string f in Files("*.cs"))
            {
                int n = CodeFindings(f, File.ReadAllText(f)).Count;
                if (n > 0) counts[f] = n;
            }
            return counts;
        }

        [Test]
        public void OnlyTheKit_PaintsOrBuildsAButtonOrControl_BeyondItsAllowance()
        {
            var counts = Today();
            Assert.Greater(counts.Count, 0, "precondition: today's own buttons and controls were read");
            var over = counts.Where(c => c.Value > (Allowed.TryGetValue(c.Key, out var a) ? a.count : 0)).Select(c => c.Key + " (" + c.Value + ")").ToList();
            var lower = Allowed.Where(a => (counts.TryGetValue(a.Key, out int n) ? n : 0) < a.Value.count)
                .Select(a => a.Key + ": " + a.Value.count + " -> " + (counts.TryGetValue(a.Key, out int n) ? n : 0)).ToList();
            Assert.IsEmpty(over, "a domain paints or builds its own button or control (wear the kit's: TsButton, TsIconButton, TsChip, TsSegmented, TsSwitch, TsSlider, TsField, AT-215):\n" + string.Join("\n", over));
            Assert.IsEmpty(lower, "fewer own buttons or controls than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [TestCase(".card-story__button { background-color: var(--ts-tonal); }")]
        [TestCase(".card-quiz__choice--x { border-radius: var(--ts-radius-l); }")]
        [TestCase(".card-x .card-sources__chip { opacity: 0.6; }")]
        [TestCase(".card-x__knob { --vol: \"raised\"; }")]
        public void APlantedControlInASheet_TurnsTheGuardRed(string line)
        {
            const string path = "Assets/Framework/Card/Runtime/Blocks/Stories/Stories.uss";
            string text = File.ReadAllText(path);
            Assert.AreEqual(SheetFindings(path, text).Count + 1, SheetFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [TestCase("var b = new Button(() => { });")]
        [TestCase("var t = new UnityEngine.UIElements.Toggle(\"x\");")]
        [TestCase("Slider size = new(0f, 1f);")]
        [TestCase("var d = new DropdownField();")]
        public void APlantedRawControlInCode_TurnsTheGuardRed(string line)
        {
            const string path = "Assets/Framework/Card/Runtime/Blocks/Stories/StoryChaptersBlockView.cs";
            string text = File.ReadAllText(path);
            Assert.AreEqual(CodeFindings(path, text).Count + 1, CodeFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [Test]
        public void TheKit_PlacingAControl_AWorldBarAndAComment_StayGreen()
        {
            Assert.IsEmpty(SheetFindings("Assets/Framework/Card/Runtime/Blocks/Stories/Stories.uss",
                ".card-story__button { margin-top: var(--ts-space-2); flex-grow: 1; }\n.ts-btn--main { background-color: var(--ts-accent); }\n" +
                ".card-x .ts-chip { opacity: 0.5; }\n.card-story__button--hidden { opacity: 0; }\n/* .card-x__chip { background-color: red; } */\n" +
                ".ts-time__chip { border-width: 1px; }\n.card-x__title { background-color: var(--ts-surface); }"),
                "placement, a kit block, a hidden control, a comment, a world bar (G-W), a non-control part");
            Assert.IsEmpty(SheetFindings("Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss", ".ts-btn__x { background-color: red; }"), "the kit's own sheets");
            Assert.IsEmpty(CodeFindings("Assets/Framework/Card/Runtime/Blocks/Stories/StoryChaptersBlockView.cs",
                "using UnityEngine.UIElements;\n// var b = new Button();\nvar b = new TsButton(\"Next\", \"main\");\nvar s = new TsSwitch(true);"), "a comment and the kit's parts");
        }
    }
}
