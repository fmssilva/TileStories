using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's two hard rules, enforced on every card view's source.
    // No literal colour or size (classes and tokens hold them); no visitor string in code (config or strings table).
    [Category("Card")]
    public class CardViewSourceRulesTests
    {
        private static readonly string[] ScannedFolders =
            FrameworkPaths.CardViewFolders.Concat(Directory.GetDirectories(FrameworkPaths.UiBlocks)).ToArray();

        private static string[] Files() => ScannedFolders.SelectMany(folder => Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories)).ToArray();

        private static string Code(string file) =>
            Regex.Replace(Regex.Replace(File.ReadAllText(file), @"//.*", ""), @"/\*.*?\*/", "", RegexOptions.Singleline);

        [Test]
        public void TheScanSeesTheCardViews()
        {
            var names = Files().Select(Path.GetFileName).ToList();
            foreach (string view in new[] { "PoiCardSheetView.cs", "RichTextBlockView.cs", "StatusBlockView.cs", "ActionsBlockView.cs", "CardTextView.cs",
                         "ModelFitRule.cs", "MediaPreviewService.cs", "ArPlacementRule.cs", "ArPlacementService.cs" })
                CollectionAssert.Contains(names, view, "not vacuous: every scanned folder is read");
        }

        [Test]
        public void NoCardView_WritesALiteralColourOrSize()
        {
            var literal = new Regex(
                @"new\s+(UnityEngine\.)?Color(32)?\s*\(|Color\.(white|black|red|green|blue|yellow|cyan|magenta|gray|grey|clear)\b|" +
                @"ColorUtility\.|\brgba?\s*\(|" +
                @"style\.(width|height|min\w*|max\w*|fontSize|margin\w*|padding\w*|border\w*Width|border\w*Radius|left|right|top|bottom)\s*=\s*-?\d");
            foreach (string file in Files())
                foreach (Match m in literal.Matches(Code(file)))
                    Assert.Fail(Path.GetFileName(file) + " writes a literal look in C#: '" + m.Value + "' (put it in the card stylesheets / CardTokens.uss)");
        }

        [Test]
        public void NoCardView_WritesAVisitorStringLiteral()
        {
            var visitorText = new Regex(@"(\.text|\btext|\.tooltip|\btooltip)\s*=\s*""[^""]+""");
            foreach (string file in Files())
                foreach (Match m in visitorText.Matches(Code(file)))
                    Assert.Fail(Path.GetFileName(file) + " writes a visitor string in code: '" + m.Value + "' (use the config or CardStrings)");
        }
    }
}
