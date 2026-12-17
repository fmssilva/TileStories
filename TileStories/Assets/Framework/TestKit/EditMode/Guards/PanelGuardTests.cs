// G-PN (U-CL C4, AT-203, AT-207): a panel's face, edge and corners are the kit's (TsSurface, TsPanel, TsSheet, TsPanelBar); no domain paints its own.
// A domain sheet's panel-like or kit-panel selector paints no ground, edge, corner, opacity or image; no domain C# reads a panel glass by name
// or writes a style on a kit panel. Today's are a shrink-only allowance per file, each with its round.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class PanelGuardTests
    {
        private const string Kit = "/Services/Runtime/Ui/";
        private static readonly string[] Roots = { "Assets/Framework", "Assets/Apps" };
        private static readonly string[] Skipped = { "/Tests/", "/TestKit/", "/Generated", "/Dev/", "/DevTools/", "/Editor/" };
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex LineComment = new(@"//[^\n]*");
        private static readonly Regex Space = new(@"\s+");
        private static readonly Regex Class = new(@"\.([a-z0-9_-]+)");
        private static readonly Regex PanelLike = new(@"^(ts-(panel|surface|sheet|panelbar)(__[a-z-]+)?|[a-z0-9-]+(__|-)(panel|sheet|drawer|plate|box|card|strip|footer|stack|callout|well|more-list|next-up|page-slot|definition|result|stage|page))(--[a-z0-9_-]+)?$");
        private static readonly Regex Ground = new(@"--ts-(panel|glass-[a-z-]+|surface(-2)?|sheet-open|chrome-glass-hero|app-glass|bar)\b");
        private static readonly Regex GlassRead = new("\"--ts-(glass-panel|glass-sheet|glass-stack|glass-stage|glass-plate|glass-firm|panel|sheet-open)\"");
        private static readonly Regex KitStyleWrite = new(@"\b(Panel|Plate|Root|Dock|Sheet)\.style\.(backgroundColor|borderTopLeftRadius|borderTopWidth|borderBottomWidth|borderLeftWidth|borderRightWidth|opacity|backgroundImage)\s*=");
        private static readonly Regex Zero = new(@"^0(px)?$");
        private static readonly Regex Width = new(@"^border(-(top|bottom|left|right))?-width$");
        private static readonly Regex Radius = new(@"^border(-(top|bottom)-(left|right))?-radius$");

        public static readonly Dictionary<string, (int count, string owner)> Allowed = new()
        {
            ["Assets/Framework/AppShell/Runtime/Main/ArPopHost.cs"] = (1, "C4 p2"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss"] = (2, "A1"),
            ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss"] = (2, "A1"),
            ["Assets/Framework/Card/Runtime/Blocks/About/About.uss"] = (2, "A9"),
            ["Assets/Framework/Card/Runtime/Blocks/Media/Media.uss"] = (2, "A10"),
            ["Assets/Framework/Card/Runtime/Blocks/Play/Play.uss"] = (2, "A11"),
            ["Assets/Framework/Card/Runtime/Blocks/Stories/Stories.uss"] = (2, "A11"),
            ["Assets/Framework/Card/Runtime/Blocks/Visit/Visit.uss"] = (1, "A9"),
            ["Assets/Framework/Card/Runtime/Elements/Components.uss"] = (7, "A8"),
            ["Assets/Framework/Card/Runtime/Elements/ElementMotion.cs"] = (2, "A8"),
            ["Assets/Framework/Card/Runtime/Elements/MediaFrame.cs"] = (2, "A8"),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss"] = (4, "C4 p2"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardParts.uss"] = (1, "C4 p2"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/OpenSectionView.cs"] = (2, "C4 p2"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = (6, "C4 p2"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs"] = (1, "C4 p2"),
            ["Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss"] = (1, "C4 p2"),
            ["Assets/Framework/Guide/Runtime/Tour/Screen/GuideStrip.uss"] = (1, "C4 p2"),
            ["Assets/Framework/Media/Runtime/Page/MediaPage.uss"] = (3, "C6"),
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss"] = (1, "C4 p2"),
            ["Assets/Framework/Wall/Runtime/Panel/World/WallPanel.uss"] = (1, "C4 p2"),
        };

        private static bool Paints(Dictionary<string, string> props) => props.Any(p =>
            ((p.Key == "background-color" || p.Key == "--hand-face") && Ground.IsMatch(p.Value)) || p.Key == "background-image"
            || (p.Key == "opacity" && !Zero.IsMatch(p.Value))
            || ((Width.IsMatch(p.Key) || Radius.IsMatch(p.Key)) && !Zero.IsMatch(p.Value)));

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
                if (!Paints(props)) continue;
                foreach (string raw in chunk.Substring(0, open).Split(','))
                {
                    var classes = Class.Matches(Space.Replace(raw.Trim(), " "));
                    if (classes.Count > 0 && classes.Cast<Match>().Any(c => PanelLike.IsMatch(c.Groups[1].Value))) found.Add("paint " + path + " :: " + raw.Trim());
                }
            }
            return found;
        }

        public static List<string> CodeFindings(string path, string code)
        {
            if (path.Contains(Kit)) return new List<string>();
            string bare = LineComment.Replace(Comment.Replace(code, ""), "");
            return GlassRead.Matches(bare).Cast<Match>().Concat(KitStyleWrite.Matches(bare).Cast<Match>())
                .Select(m => "code " + path + " :: " + m.Value.Trim()).ToList();
        }

        private static IEnumerable<string> Files(string pattern) =>
            Roots.SelectMany(r => Directory.GetFiles(r, pattern, SearchOption.AllDirectories)).Select(f => f.Replace('\\', '/'))
                .Where(f => !Skipped.Any(f.Contains));

        private static Dictionary<string, int> Today()
        {
            var counts = new Dictionary<string, int>();
            foreach (string f in Files("*.uss").Where(f => !f.Contains(Kit)))
            {
                int n = SheetFindings(f, File.ReadAllText(f)).Count;
                if (n > 0) counts[f] = n;
            }
            foreach (string f in Files("*.cs"))
            {
                int n = CodeFindings(f, File.ReadAllText(f)).Count;
                if (n > 0) counts[f] = (counts.TryGetValue(f, out int s) ? s : 0) + n;
            }
            return counts;
        }

        [Test]
        public void OnlyTheKit_PaintsAPanel_BeyondItsAllowance()
        {
            var counts = Today();
            Assert.Greater(counts.Count, 0, "precondition: today's own panels were read");
            var over = counts.Where(c => c.Value > (Allowed.TryGetValue(c.Key, out var a) ? a.count : 0)).Select(c => c.Key + " (" + c.Value + ")").ToList();
            var lower = Allowed.Where(a => (counts.TryGetValue(a.Key, out int n) ? n : 0) < a.Value.count)
                .Select(a => a.Key + ": " + a.Value.count + " -> " + (counts.TryGetValue(a.Key, out int n) ? n : 0)).ToList();
            Assert.IsEmpty(over, "a domain paints its own panel (wear the kit's: TsPanel kind, TsSheet, TsPanelBar, AT-203/207):\n" + string.Join("\n", over));
            Assert.IsEmpty(lower, "fewer own panels than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [TestCase(".md-x__panel { background-color: var(--ts-glass-panel); }")]
        [TestCase(".md-gallery__panel.ts-panel { border-top-left-radius: var(--ts-radius-l); }")]
        [TestCase(".md-x__drawer { border-right-width: var(--ts-line-width); }")]
        [TestCase(".ts-style-balloons .md-x__plate > .ts-frame { --hand-face: var(--ts-panel); }")]
        public void APlantedPanelInASheet_TurnsTheGuardRed(string line)
        {
            const string path = "Assets/Framework/Media/Runtime/Page/MediaGallery.uss";
            string text = File.ReadAllText(path);
            Assert.AreEqual(SheetFindings(path, text).Count + 1, SheetFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [TestCase("theme.TryColour(\"--ts-glass-panel\", out var face);")]
        [TestCase("Panel.style.backgroundColor = face;")]
        public void APlantedPanelInCode_TurnsTheGuardRed(string line)
        {
            const string path = "Assets/Framework/Wall/Runtime/Session/Screen/ArStatusPanelView.cs";
            string text = File.ReadAllText(path);
            Assert.AreEqual(CodeFindings(path, text).Count + 1, CodeFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [Test]
        public void PlacingAPanel_AClearHost_TheKitAndAComment_StayGreen()
        {
            Assert.IsEmpty(SheetFindings("Assets/Framework/Media/Runtime/Page/MediaGallery.uss",
                ".md-gallery__panel.ts-panel { padding: var(--ts-space-2); }\n.md-x__panel { position: absolute; left: 0; }\n" +
                ".md-x__panel--hidden { opacity: 0; }\n.md-x__sheet { background-color: var(--ts-clear); border-width: 0; }\n/* .md-x__panel { background-color: var(--ts-panel); } */"),
                "placement, a hidden or clear host, a comment");
            Assert.IsEmpty(CodeFindings("Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs", "theme.TryColour(\"--ts-glass-sheet\", out _sheet);"), "the kit owns its faces");
            Assert.IsEmpty(CodeFindings("Assets/Framework/Wall/Runtime/Session/Screen/ArStatusPanelView.cs", "// theme.TryColour(\"--ts-glass-panel\", out var f);\nPanel = new TsPanel(\"glass\");"), "a comment and the kit kind");
        }
    }
}
