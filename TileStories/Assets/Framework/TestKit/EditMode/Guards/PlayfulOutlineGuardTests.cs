// Playful outlines, rules and underlines: drawn only by the hand painter.
// The one hand painter is HandShapeRule via TsRoughFrame, never a USS border or own stroke; marks (dots, rings, knobs, thumbs, badges) stay
// straight; today's straight outlines are a shrink-only allowance per file (U-CL C1).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class PlayfulOutlineGuardTests
    {
        private const string A1 = "U-CL A1", A2 = "U-CL A2", A3 = "U-CL A3", A4 = "U-CL A4", A5 = "U-CL A5", A6 = "U-CL A6", A7 = "U-CL A7", A8 = "U-CL A8",
            A9 = "U-CL A9", A10 = "U-CL A10", A11 = "U-CL A11", A12 = "U-CL A12", A13 = "U-CL A13", A14 = "U-CL A14",
            C3 = "U-CL C3 nav bar", C4 = "U-CL C4 panels", C6 = "U-CL C4 panels (1) + C6 command rows' rule (2, was MediaPage A5)", Rule = "U-CL C1 open hand rule (kit part to add)";
        private static readonly string[] Roots = { "Assets/Framework", "Assets/Apps" };
        private static readonly string[] Skipped = { "/Tests/", "/TestKit/", "/Generated", "/Dev/", "/DevTools/", "/Editor/" };
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex Space = new(@"\s+");
        private static readonly Regex Class = new(@"\.([a-z0-9_-]+)");
        private static readonly Regex Width = new(@"^border(-(top|bottom|left|right))?-width$");
        private static readonly Regex Zero = new(@"^0(px)?(\s+0(px)?)*$");
        private static readonly Regex Hairline = new(@"--ts-(line-width|hair|outline-width|tab-underline|rule)");
        private static readonly Regex Mark = new(@"(dot|ring|knob|thumb|spinner|badge|seal|monogram|sample|marker|number|loupe|you|disc|hole|picture|portrait|stamp|mk|celebrate)(--|__|$)");
        private const string Playful = "ts-style-balloons", Premium = "ts-style-glass", Painter = "TsRoughFrame.cs";

        public static readonly Dictionary<string, string> MarkPainters = new()
        {
            ["Assets/Framework/Services/Runtime/Ui/Components/Balloon/FullBalloonView.cs"] = "the balloon's string and tape",
            ["Assets/Framework/Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs"] = "the edge chevron",
            ["Assets/Framework/Services/Runtime/Ui/Components/Helpers/TsStars.cs"] = "the stars' edge (a mark: gold star with its ink line)",
            ["Assets/Framework/Services/Runtime/Ui/Components/Messages/TsRingMark.cs"] = "the status ring (a mark: the markers' ring line, U-CL-CARD-3)",
            ["Assets/Framework/Services/LookKit/Flourish.cs"] = "the separator's level-5 flourish, an ornament (U-KIT-SEP-1)",
            ["Assets/Framework/Services/Runtime/Ui/Components/Helpers/HelperBeacon.cs"] = "the helpers' beacon (a mark: disc and star)",
            ["Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs"] = "icons",
            ["Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs"] = "progress ring",
            ["Assets/Framework/Services/Runtime/Ui/Components/Nav/ScrollPaper.cs"] = "the scroll's wood and paper",
            ["Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs"] = "pictures",
            ["Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoArc.cs"] = "the demo hand's arc",
            ["Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs"] = "the demo hand",
            ["Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs"] = "camera corners",
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGlint.cs"] = "glints (Playful's two shine strokes, AT-236)",
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs"] = "glow",
            ["Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs"] = "voice wave",
            ["Assets/Framework/Services/Runtime/Ui/Components/TsRing.cs"] = "focus ring",
            ["Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs"] = "read-along mark",
            ["Assets/Framework/Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect.cs"] = "effect",
            ["Assets/Framework/Services/Runtime/Ui/Effects/Comet/TsComet.cs"] = "effect",
            ["Assets/Framework/Services/Runtime/Ui/Components/Balloon/TsPlaceFloat.cs"] = "the place float's knot",
        };

        public static readonly Dictionary<string, (int count, string owner)> Allowed = new()
        {
            ["Assets/Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss"] = (1, A12),
            ["Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss"] = (1, "U-CL-CARD-3: the lined TsGrid's hairline, the same straight hair as the fact rows"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss"] = (7, A1),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss"] = (2, A1),
            ["Assets/Framework/Card/Runtime/Blocks/Media/Media.uss"] = (4, A10),
            ["Assets/Framework/Card/Runtime/Blocks/Play/Play.uss"] = (5, A11),
            ["Assets/Framework/Card/Runtime/Blocks/Stories/Stories.uss"] = (5, A11),
            ["Assets/Framework/Card/Runtime/Blocks/Visit/Visit.uss"] = (2, A9),
            ["Assets/Framework/Card/Runtime/Elements/Components.uss"] = (1, A8),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss"] = (13, A7),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardParts.uss"] = (2, A6),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = (2, A6),
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss"] = (1, A14),
            ["Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss"] = (1, Rule),
            ["Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss"] = (1, C4),
            ["Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss"] = (1, C3),
            ["Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss"] = (1, C6),
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss"] = (2, C4),
            ["Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss"] = (1, Rule),
            ["Assets/Framework/Services/Runtime/Ui/Packs/Packs.uss"] = (1, Rule),
            ["Assets/Framework/Services/Runtime/Ui/Path/Path.uss"] = (2, Rule),
            ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControl.uss"] = (3, A13),
            ["Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs"] = (1, Rule),
            ["Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs"] = (1, Rule),
            ["Assets/Framework/Services/Runtime/Ui/Components/Media/TsMiniPlan.cs"] = (1, A4),
            ["Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs"] = (1, A3),
        };

        private static bool Draws(Dictionary<string, string> props) =>
            props.Any(p => (Width.IsMatch(p.Key) && !Zero.IsMatch(p.Value)) || ((p.Key == "height" || p.Key == "width") && Hairline.IsMatch(p.Value)));

        private static string Subject(string selector)
        {
            var found = Class.Matches(selector);
            return found.Count == 0 ? "" : found[found.Count - 1].Groups[1].Value;
        }

        private static IEnumerable<(List<string> selectors, Dictionary<string, string> props)> Rules(string text)
        {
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
                yield return (chunk.Substring(0, open).Split(',').Select(s => Space.Replace(s.Trim(), " ")).Where(s => s.Length > 0).ToList(), props);
            }
        }

        public static HashSet<string> Covered(IEnumerable<string> sheets)
        {
            var covered = new HashSet<string>();
            foreach (string text in sheets)
                foreach (var (selectors, _) in Rules(text))
                    foreach (string s in selectors.Where(s => s.Contains(Playful))) covered.Add(Subject(s));
            return covered;
        }

        public static List<string> Findings(string path, string text, HashSet<string> covered)
        {
            var found = new List<string>();
            foreach (var (selectors, props) in Rules(text))
            {
                if (!Draws(props)) continue;
                foreach (string s in selectors)
                {
                    if (s.Contains(Premium) || Mark.IsMatch(Subject(s))) continue;
                    if (s.Contains(Playful))
                    {
                        if (!(props.TryGetValue("border-color", out string ink) && ink.Contains("--ts-clear"))) found.Add(path + " :: " + s);
                    }
                    else if (!covered.Contains(Subject(s))) found.Add(path + " :: " + s);
                }
            }
            return found;
        }

        public static bool StrokesOwnLine(string path, string code) =>
            code.Contains(".Stroke()") && !path.EndsWith(Painter) && !MarkPainters.ContainsKey(path);

        private static IEnumerable<string> Files(string pattern) =>
            Roots.SelectMany(r => Directory.GetFiles(r, pattern, SearchOption.AllDirectories)).Select(f => f.Replace('\\', '/'))
                .Where(f => !Skipped.Any(f.Contains));

        private static Dictionary<string, int> Today()
        {
            var sheets = Files("*.uss").ToDictionary(f => f, File.ReadAllText);
            var covered = Covered(sheets.Values);
            var counts = new Dictionary<string, int>();
            foreach (var (path, text) in sheets)
            {
                int n = Findings(path, text, covered).Count;
                if (n > 0) counts[path] = n;
            }
            foreach (string f in Files("*.cs"))
                if (StrokesOwnLine(f, File.ReadAllText(f))) counts[f] = 1;
            return counts;
        }

        [Test]
        public void EveryPlayfulOutline_IsDrawnByTheHandPainter_BeyondItsAllowance()
        {
            var counts = Today();
            Assert.Greater(counts.Count, 10, "precondition: today's straight outlines were read");
            var over = counts.Where(c => c.Value > (Allowed.TryGetValue(c.Key, out var a) ? a.count : 0)).Select(c => c.Key + " (" + c.Value + ")").ToList();
            var lower = Allowed.Where(a => (counts.TryGetValue(a.Key, out int n) ? n : 0) < a.Value.count)
                .Select(a => a.Key + ": " + a.Value.count + " -> " + (counts.TryGetValue(a.Key, out int n) ? n : 0)).ToList();
            Assert.IsEmpty(over, "a Playful outline drawn without the hand painter (give its part a .ts-frame --hand, or name it a mark):\n" + string.Join("\n", over));
            Assert.IsEmpty(lower, "fewer straight outlines than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [TestCase(".md-x__card { border-width: var(--ts-line-width); border-color: var(--ts-hair); }", 1)]
        [TestCase(".md-x__rule { height: var(--ts-line-width); background-color: var(--ts-hair); }", 1)]
        [TestCase(".ts-style-balloons .md-x__card { border-width: var(--ts-outline-width); border-color: var(--ts-line-ink); }", 1)]
        [TestCase(".md-x__status-dot { border-width: var(--ts-line-width); }", 0)]
        [TestCase(".ts-style-glass .md-x__card { border-width: var(--ts-line-width); }", 0)]
        [TestCase(".md-x__card { border-width: 0; }", 0)]
        public void APlantedOutline_IsFound_AndAMarkOrAPremiumRuleIsNot(string uss, int expected)
        {
            Assert.AreEqual(expected, Findings("Assets/Framework/Media/Runtime/Page/Planted.uss", uss, new HashSet<string>()).Count, uss);
        }

        [Test]
        public void APlantedOwnStroke_IsFound_AndThePainterAndTheMarksAreNot()
        {
            const string code = "p.lineWidth = 1f; p.Stroke();";
            Assert.IsTrue(StrokesOwnLine("Assets/Framework/Media/Runtime/Page/Planted.cs", code), "a domain view stroking its own outline");
            Assert.IsFalse(StrokesOwnLine("Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs", code), "the painter");
            Assert.IsFalse(StrokesOwnLine("Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs", code), "a mark");
        }
    }
}
