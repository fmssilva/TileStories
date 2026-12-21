// G-CR (U-CL C6, AT-208/207, MD-475/476): an item's command rows are the kit's TsCommandRows; their faces, rule, insets and relief live in
// Page.uss and the theme. No other sheet paints a command row (ts-commands*, a domain's __commands, the media page's kinds/base/rule/slot) and no
// domain C# writes a style on one; placing, hiding and a row's own layout stay the domain's.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class CommandRowsGuardTests
    {
        private const string Owner = "Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss";
        private const string Media = "Assets/Framework/Media/Runtime/Page/MediaPage.uss";
        private static readonly string[] Roots = { "Assets/Framework", "Assets/Apps" };
        private static readonly string[] Skipped = { "/Tests/", "/TestKit/", "/Generated", "/Dev/", "/DevTools/", "/Editor/" };
        private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex LineComment = new(@"//[^\n]*");
        private static readonly Regex Last = new(@"\.([a-z0-9_-]+)[^.\s>+~]*$");
        private static readonly Regex Row = new(@"^(ts-commands(__[a-z-]+)?|md-page__(kinds|base|rule|slot|slot-gap)|[a-z0-9-]+__commands)(--[a-z0-9_-]+)?$");
        private static readonly Regex Paint = new(@"^(background-color|background-image|border(-(top|bottom|left|right))?-(color|width)|border(-(top|bottom)-(left|right))?-radius|--vol|-unity-background-image-tint-color)$");
        private static readonly Regex Clear = new(@"^(0(px)?|var\(--ts-clear\)|none)$");
        private static readonly Regex StyleWrite = new(@"\b(Commands|KindRow|BaseBar|Commands\.(Item|All|Rule|ItemFloor|AllFloor))\.style\.(backgroundColor|backgroundImage|borderTopLeftRadius|borderTopRightRadius|borderBottomLeftRadius|borderBottomRightRadius|borderTopWidth|borderBottomWidth|borderLeftWidth|borderRightWidth|borderTopColor|borderBottomColor)\s*=");

        public static List<string> SheetFindings(string path, string text)
        {
            var found = new List<string>();
            if (path == Owner) return found;
            foreach (string chunk in Comment.Replace(text, "").Split('}'))
            {
                int open = chunk.IndexOf('{');
                if (open < 0) continue;
                bool paints = chunk.Substring(open + 1).Split(';').Select(d => d.Split(new[] { ':' }, 2)).Where(p => p.Length == 2)
                    .Any(p => Paint.IsMatch(p[0].Trim()) && !Clear.IsMatch(p[1].Trim()));
                if (!paints) continue;
                foreach (string raw in chunk.Substring(0, open).Split(','))
                {
                    var target = Last.Match(raw.Trim());
                    if (target.Success && Row.IsMatch(target.Groups[1].Value)) found.Add("paint " + path + " :: " + raw.Trim());
                }
            }
            return found;
        }

        public static List<string> CodeFindings(string path, string code) =>
            StyleWrite.Matches(LineComment.Replace(Comment.Replace(code, ""), "")).Cast<Match>().Select(m => "code " + path + " :: " + m.Value.Trim()).ToList();

        private static IEnumerable<string> Files(string pattern) =>
            Roots.SelectMany(r => Directory.GetFiles(r, pattern, SearchOption.AllDirectories)).Select(f => f.Replace('\\', '/'))
                .Where(f => !Skipped.Any(f.Contains));

        [Test]
        public void OnlyTheKit_PaintsACommandRow()
        {
            Assert.IsTrue(File.ReadAllText(Owner).Contains(".ts-commands__floor--all"), "precondition: the kit's Command rows were read");
            var found = Files("*.uss").SelectMany(f => SheetFindings(f, File.ReadAllText(f)))
                .Concat(Files("*.cs").SelectMany(f => CodeFindings(f, File.ReadAllText(f)))).ToList();
            Assert.IsEmpty(found, "a command row painted outside the kit (wear TsCommandRows and its --ts-commands-* tokens, AT-208/207):\n" + string.Join("\n", found));
        }

        [TestCase(".md-page__plate--model > .md-page__commands { background-color: var(--ts-surf-glass-panel); }")]
        [TestCase(".md-page--full .md-page__commands { border-radius: var(--ts-radius-l); }")]
        [TestCase(".md-page__rule { height: 1px; background-color: var(--ts-hair); }")]
        [TestCase(".md-page__base > .ts-commands__floor--all { --vol: \"well\"; }")]
        public void APlantedPaintInASheet_TurnsTheGuardRed(string line)
        {
            string text = File.ReadAllText(Media);
            Assert.AreEqual(SheetFindings(Media, text).Count + 1, SheetFindings(Media, text + "\n" + line + "\n").Count, line);
        }

        [Test]
        public void APlantedStyleInCode_TurnsTheGuardRed()
        {
            const string path = "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs";
            string code = File.ReadAllText(path);
            Assert.AreEqual(CodeFindings(path, code).Count + 1, CodeFindings(path, code + "\nCommands.style.backgroundColor = face;\n").Count);
        }

        [Test]
        public void PlacingHidingALayoutAndAComment_StayGreen()
        {
            Assert.IsEmpty(SheetFindings(Media,
                ".md-page--full .md-page__commands { position: absolute; left: var(--ts-media-side); }\n.md-page--bare .md-page__commands { opacity: 0; }\n" +
                ".md-page__kinds > .ts-seg { margin-right: var(--ts-space-3); }\n.md-page__kinds--time { justify-content: space-between; }\n" +
                ".md-page__base { border-width: 0; background-color: var(--ts-clear); }\n/* .md-page__commands { background-color: var(--ts-surf-glass-panel); } */"),
                "placement, hiding, a row's own layout, a clear host, a comment");
            Assert.IsEmpty(SheetFindings(Owner, ".ts-commands--banded { background-color: var(--ts-surf-glass-panel); }"), "the kit owns the rows' paint");
        }
    }
}
