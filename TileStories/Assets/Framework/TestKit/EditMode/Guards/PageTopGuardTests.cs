// G-T (U-CL C2, AT-204): a page's top is the one kit top bar's (TsTopBar on its Panel bar: the 0 to 90 % gradient, TopBarRule's stops).
// No other code draws top stops or builds a top Panel bar, no domain sheet paints or sizes its own top shade, band or fade, nor defines
// its height token; today's are a shrink-only allowance per file, each with the round that moves its page onto the kit top bar.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class PageTopGuardTests
    {
        private const string C2 = "U-CL C2 phase 2 (every page wears the kit top bar)";
        private static readonly string[] Roots = { "Assets/Framework", "Assets/Apps" };
        private static readonly string[] Skipped = { "/Tests/", "/TestKit/", "/Generated", "/Dev/", "/DevTools/", "/Editor/" };
        private static readonly string[] Owners =
        {
            "Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs",
            "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs",
            "Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TopBarRule.cs",
        };
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex LineComment = new(@"//[^\n]*");
        private static readonly Regex Space = new(@"\s+");
        private static readonly Regex Class = new(@"\.([a-z0-9_-]+)");
        private static readonly Regex TopStops = new(@"\bTopBarRule\.(Page|Gradient|Veil)\s*\(");
        private static readonly Regex TopBand = new(@"new\s+TsPanelBar\s*\([^;]*TsPanelBar\.Top\b|\bSide\s*=\s*TsPanelBar\.Top\b");
        private static readonly Regex Band = new(@"(top-shade|top-fade|chrome-band|top-band|topband|head-band|top-bar|topbar|page-head|page-top)(--|__|$)");
        private static readonly Regex BandToken = new(@"^--[a-z0-9-]*(top-(fade|shade|band)|chrome-band|topbar|top-bar)[a-z0-9-]*$");
        private static readonly Regex Zero = new(@"^0(px)?$");

        public static readonly Dictionary<string, (int count, string owner)> Allowed = new()
        {
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs"] = (1, C2 + ": the card's own top fade (TopFade, TopBarRule.Page)"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = (3, C2 + ": the card's top shade and chrome band"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss"] = (3, C2 + ": the card's top shade, chrome band and fade heights"),
            ["Assets/Framework/Media/Runtime/Page/MediaItemPage.cs"] = (1, C2 + ": the item page's head on its own Auto Panel bar"),
            ["Assets/Framework/Services/Runtime/Ui/Screens/PageView.cs"] = (1, C2 + ": the sheet page's Opaque head"),
        };

        private static bool Paints(Dictionary<string, string> props) => props.Any(p =>
            (p.Key == "background-color" && !p.Value.Contains("--ts-clear")) || p.Key == "background-image" || p.Key == "height"
            || (p.Key == "border-bottom-width" && !Zero.IsMatch(p.Value)));

        public static List<string> SheetFindings(string path, string text)
        {
            var found = new List<string>();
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
                found.AddRange(props.Keys.Where(k => BandToken.IsMatch(k)).Select(k => "token " + path + " :: " + k));
                if (!Paints(props)) continue;
                foreach (string raw in chunk.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    var classes = Class.Matches(s);
                    if (classes.Count > 0 && Band.IsMatch(classes[classes.Count - 1].Groups[1].Value)) found.Add("paint " + path + " :: " + s);
                }
            }
            return found;
        }

        public static List<string> CodeFindings(string path, string code)
        {
            if (Owners.Contains(path)) return new List<string>();
            string bare = LineComment.Replace(Comment.Replace(code, ""), "");
            return TopStops.Matches(bare).Cast<Match>().Concat(TopBand.Matches(bare).Cast<Match>()).Select(m => "code " + path + " :: " + m.Value.Trim()).ToList();
        }

        private static IEnumerable<string> Files(string pattern) =>
            Roots.SelectMany(r => Directory.GetFiles(r, pattern, SearchOption.AllDirectories)).Select(f => f.Replace('\\', '/'))
                .Where(f => !Skipped.Any(f.Contains));

        private static Dictionary<string, int> Today()
        {
            var counts = new Dictionary<string, int>();
            foreach (string f in Files("*.uss").Where(f => !f.Contains("/Services/Runtime/Ui/")))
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
        public void OnlyTheTopBar_PaintsAPageTop_BeyondItsAllowance()
        {
            var counts = Today();
            Assert.Greater(counts.Count, 0, "precondition: today's own page tops were read");
            var over = counts.Where(c => c.Value > (Allowed.TryGetValue(c.Key, out var a) ? a.count : 0)).Select(c => c.Key + " (" + c.Value + ")").ToList();
            var lower = Allowed.Where(a => (counts.TryGetValue(a.Key, out int n) ? n : 0) < a.Value.count)
                .Select(a => a.Key + ": " + a.Value.count + " -> " + (counts.TryGetValue(a.Key, out int n) ? n : 0)).ToList();
            Assert.IsEmpty(over, "a page paints its own top (wear the kit top bar: TsTopBar on its Panel bar, AT-204):\n" + string.Join("\n", over));
            Assert.IsEmpty(lower, "fewer own page tops than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [TestCase(".md-x__top-shade { position: absolute; top: 0; height: var(--ts-space-6); }")]
        [TestCase(".md-x__head-band { background-color: var(--ts-bg); }")]
        [TestCase(".md-x__topbar { border-bottom-width: var(--ts-line-width); }")]
        [TestCase(".md-x { --md-top-fade-height: 76px; }")]
        public void APlantedTopInASheet_TurnsTheGuardRed(string line)
        {
            const string path = "Assets/Framework/Media/Runtime/Page/MediaPage.uss";
            string text = File.ReadAllText(path);
            Assert.AreEqual(SheetFindings(path, text).Count + 1, SheetFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [TestCase("Painter.Options = new FadeOptions(TopBarRule.Page(card, alpha, solid, ramp));")]
        [TestCase("Painter.Options = new FadeOptions(TopBarRule.Gradient(from, h));")]
        [TestCase("var head = new TsPanelBar(bar, TsPanelBar.Glass, TsPanelBar.Top) { name = \"x-head\" };")]
        public void APlantedTopInCode_TurnsTheGuardRed(string line)
        {
            const string path = "Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs";
            string text = File.ReadAllText(path);
            Assert.AreEqual(CodeFindings(path, text).Count + 1, CodeFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [Test]
        public void TheOwners_ABottomBar_AVeilAndAScrollFade_StayGreen()
        {
            Assert.IsEmpty(CodeFindings(Owners[0], "var band = new TsPanelBar(this, TsPanelBar.Gradient, TsPanelBar.Top);"), "the top bar owns its band");
            Assert.IsEmpty(CodeFindings(Owners[1], "_painter.Options = new FadeOptions(TopBarRule.Gradient(from, h));"), "the panel bar draws the gradient");
            const string path = "Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs";
            Assert.IsEmpty(CodeFindings(path, "var foot = new TsPanelBar(row, TsPanelBar.Gradient, TsPanelBar.Bottom);\n" +
                "bool over = TopBarRule.OverPicture(reach, foot);\nvar veil = new TsBackdrop(TsBackdrop.Words, picture);\n" +
                "// TopBarRule.Page(card, a, s, r) in a comment\n_fade.Options = FadeEdgeRule.Ink(ground, FadeEdges.Top, 24f, w, false);"), "a bottom bar, a rule read, a veil and a scroll fade");
            Assert.IsEmpty(SheetFindings("Assets/Framework/Media/Runtime/Page/MediaPage.uss",
                ".md-page__head { flex-shrink: 0; }\n.md-x__top-shade { opacity: 0; }\n.md-x__band { background-color: var(--ts-clear); }\n.md-x__card { height: var(--ts-space-6); }"),
                "placing a head, fading a shade out, a clear band and a card's height");
        }
    }
}
