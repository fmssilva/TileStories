// G-W (U-CL C3, AT-205, AT-197): the bars over the world and the nav bar wear the kit's look; no domain paints its own.
// A domain sheet's world-bar selector paints no ground, edge, corner or fade, nor reads the world glass; no domain C# picks a nav fill
// by style, overrides a nav frame's face or reads the world glass. Today's are a shrink-only allowance per file, each with its round.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class WorldBarGuardTests
    {
        private const string C3 = "U-CL C3 phase 2 (the world bars and the nav bar wear the kit)";
        private const string Kit = "/Services/Runtime/Ui/";
        private static readonly string[] Roots = { "Assets/Framework", "Assets/Apps" };
        private static readonly string[] Skipped = { "/Tests/", "/TestKit/", "/Generated", "/Dev/", "/DevTools/", "/Editor/" };
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex LineComment = new(@"//[^\n]*");
        private static readonly Regex Space = new(@"\s+");
        private static readonly Regex Class = new(@"\.([a-z0-9_-]+)");
        private static readonly Regex Bar = new(@"^(search-(top|row|trailing|panel|bar)|view-modes|poi-card__nav-(top|bottom)|nav-bar__[a-z-]+|ts-zoom-control(__[a-z-]+)?|ts-time-entry|ts-time__chip|main-chrome__(bar|foot|top-button)|world-bar)(--[a-z0-9-]+)?$");
        private static readonly Regex WorldGlass = new(@"--ts-(navbar-glass|glass-bar|chrome-glass-hero|glass-over)\b(?!-)");
        private static readonly Regex StyleFill = new(@"(Playful|IsPlayful\([^)]*\))\s*\?\s*TsNavBar\.Fill\w+");
        private static readonly Regex FrameFace = new(@"\bFrame\.FaceOverride\s*=");
        private static readonly Regex GlassRead = new("\"--ts-(navbar-glass|glass-bar|chrome-glass-hero|glass-over)\"");
        private static readonly Regex Zero = new(@"^0(px)?$");
        private static readonly Regex Width = new(@"^border(-(top|bottom|left|right))?-width$");
        private static readonly Regex Radius = new(@"^border(-(top|bottom)-(left|right))?-radius$");

        public static readonly Dictionary<string, (int count, string owner)> Allowed = new()
        {
            ["Assets/Framework/AppShell/Runtime/Main/MainScreenHost.cs"] = (1, C3 + ": the main bar's fill picked by style (the kit picks it by context)"),
            ["Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss"] = (1, C3 + ": the legacy bottom bar's more list (onto TsNavBar)"),
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = (2, C3 + ": the card's nav-top pill and nav-bottom ground"),
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss"] = (2, C3 + " / U-CL A14: the suggestions panel and the view switch's ground"),
            ["Assets/Framework/Wall/Runtime/Zoom/Screen/ZoomControlView.uss"] = (1, C3 + " / U-CL A12: the zoom chip's opacity"),
            ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControl.uss"] = (3, "U-CL A13: the time control's own entry and action chips"),
        };

        private static bool Paints(Dictionary<string, string> props) => props.Any(p =>
            (p.Key == "background-color" && !p.Value.Contains("--ts-clear")) || p.Key == "background-image"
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
                found.AddRange(props.Where(p => WorldGlass.IsMatch(p.Value)).Select(p => "glass " + path + " :: " + p.Key));
                if (!Paints(props)) continue;
                foreach (string raw in chunk.Substring(0, open).Split(','))
                {
                    string s = Space.Replace(raw.Trim(), " ");
                    var classes = Class.Matches(s);
                    if (classes.Count > 0 && Bar.IsMatch(classes[classes.Count - 1].Groups[1].Value)) found.Add("paint " + path + " :: " + s);
                }
            }
            return found;
        }

        public static List<string> CodeFindings(string path, string code)
        {
            if (path.Contains(Kit)) return new List<string>();
            string bare = LineComment.Replace(Comment.Replace(code, ""), "");
            return StyleFill.Matches(bare).Cast<Match>().Concat(FrameFace.Matches(bare).Cast<Match>()).Concat(GlassRead.Matches(bare).Cast<Match>())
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
                if (n > 0) counts[f] = n;
            }
            return counts;
        }

        [Test]
        public void OnlyTheKit_PaintsAWorldBarOrANavBar_BeyondItsAllowance()
        {
            var counts = Today();
            Assert.Greater(counts.Count, 0, "precondition: today's own world bars were read");
            var over = counts.Where(c => c.Value > (Allowed.TryGetValue(c.Key, out var a) ? a.count : 0)).Select(c => c.Key + " (" + c.Value + ")").ToList();
            var lower = Allowed.Where(a => (counts.TryGetValue(a.Key, out int n) ? n : 0) < a.Value.count)
                .Select(a => a.Key + ": " + a.Value.count + " -> " + (counts.TryGetValue(a.Key, out int n) ? n : 0)).ToList();
            Assert.IsEmpty(over, "a domain paints its own world bar or nav bar (wear the kit's: TsField chrome, TsIconButton, TsNavBar, AT-205):\n" + string.Join("\n", over));
            Assert.IsEmpty(lower, "fewer own world bars than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [TestCase(".search-row { background-color: var(--ts-glass-sheet); }")]
        [TestCase(".search-top { border-bottom-width: var(--ts-line-width); }")]
        [TestCase(".ts-zoom-control__strip { border-top-left-radius: var(--ts-radius-l); }")]
        [TestCase(".search-ui .x { --hand-face: var(--ts-navbar-glass); }")]
        public void APlantedBarInASheet_TurnsTheGuardRed(string line)
        {
            const string path = "Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss";
            string text = File.ReadAllText(path);
            Assert.AreEqual(SheetFindings(path, text).Count + 1, SheetFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [TestCase("var look = new TsNavBar.Look { Fill = bar.Playful ? TsNavBar.FillSolid : TsNavBar.FillGlass };")]
        [TestCase("string fill = ThemeController.IsPlayful(root) ? TsNavBar.FillClear : TsNavBar.FillGlass;")]
        [TestCase("Drawing.Frame.FaceOverride = face;")]
        [TestCase("theme.TryColour(\"--ts-navbar-glass\", out var face);")]
        public void APlantedBarInCode_TurnsTheGuardRed(string line)
        {
            const string path = "Assets/Framework/Card/Runtime/Navigation/Screen/NavBarView.cs";
            string text = File.ReadAllText(path);
            Assert.AreEqual(CodeFindings(path, text).Count + 1, CodeFindings(path, text + "\n" + line + "\n").Count, line);
        }

        [Test]
        public void PlacingABar_HidingIt_TheKitAndAComment_StayGreen()
        {
            Assert.IsEmpty(SheetFindings("Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss",
                ".search-top { position: absolute; top: var(--ts-space-3); left: var(--ts-space-3); }\n.search-row { max-width: var(--ts-fmt-bar-max); }\n" +
                ".poi-card__nav-top--hidden { opacity: 0; }\n.poi-card__nav-top--bar { background-color: var(--ts-clear); border-width: 0; border-radius: 0; }\n" +
                ".md-x__card { background-color: var(--ts-surface); }\n.search-x { color: var(--ts-glass-over-ink); }"), "placement, a hidden or clear host, a non-bar part, an over-ink");
            Assert.IsEmpty(CodeFindings("Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs",
                "string fillToken = look.Fill == FillGlass ? \"--ts-navbar-glass\" : \"--ts-bar\";\nFrame.FaceOverride = face;"), "the kit owns the nav bar's fill");
            Assert.IsEmpty(CodeFindings("Assets/Framework/Card/Runtime/Navigation/Screen/NavBarView.cs",
                "// bar.Playful ? TsNavBar.FillSolid : TsNavBar.FillGlass\nvar look = new TsNavBar.Look { Fill = NavBarRule.Fill(bar) };"), "a comment and a data-picked fill");
        }
    }
}
