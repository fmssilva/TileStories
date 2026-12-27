// The words being said light up one way: the read-along.
// DC-176: TsReadAlong (App tab) paints the reading behind any text; no `<mark>` rich-text highlight, no caption label per word; the `<u>` underline is only a link's (Links). Scanned: the framework's C# outside Tests/.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class NoMarkTagTests
    {
        private const string Painter = "Services/Runtime/Ui/Components/Type/TsReadAlong.cs";
        private const string Self = "TestKit/EditMode/Guards/NoMarkTagTests.cs";
        private static readonly Regex MarkTag = new(@"<mark\b");
        private static readonly Regex WordLabels = new(@"\bWordLabels\b");
        private static readonly Regex Underline = new(@"<u>");
        private static readonly string[] Links =
        {
            "Card/Runtime/Rules/Elements/GlossaryMarkup.cs", "Services/Runtime/Ui/Components/Type/TsText.cs", "Services/Runtime/Ui/Components/Messages/TsNotice.cs",
        };

        private static List<(string Path, string Source)> Sources()
        {
            string root = FrameworkPaths.Framework + "/";
            return Directory.GetFiles(FrameworkPaths.Framework, "*.cs", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/'))
                .Where(p => !p.Contains("/Tests/")).Select(p => (p.Substring(root.Length), File.ReadAllText(p))).ToList();
        }

        [Test]
        public void NoMarkTag_AndNoLabelPerWord_OutsideTheReadAlong()
        {
            var sources = Sources();
            Assert.Greater(sources.Count, 300, "precondition: the framework's C# was read");
            Assert.IsTrue(sources.Any(s => s.Path == Painter), "precondition: the read-along lives in " + Painter);
            CollectionAssert.IsEmpty(TsLightOwnerTests.Hits(sources, MarkTag, new[] { Painter, Self }),
                "a <mark> rich-text highlight: attach TsReadAlong to the text instead");
            CollectionAssert.IsEmpty(TsLightOwnerTests.Hits(sources, WordLabels, new[] { Self }),
                "a label per word in caption code: one text + TsReadAlong");
            CollectionAssert.IsEmpty(TsLightOwnerTests.Hits(sources, Underline, Links.Append(Self).ToArray()),
                "a <u> underline outside the links: the word being said lights through TsReadAlong");
        }

        [Test]
        public void APlantedMark_OrWordLabels_IsCaught()
        {
            var planted = new[] { ("Guide/Runtime/X.cs", "string s = \"<mark=#FFD98A>\" + w;"), ("Guide/Runtime/Y.cs", "var w = cap.WordLabels;"), ("Guide/Runtime/Z.cs", "s = \"<u>\" + w + \"</u>\";") };
            CollectionAssert.AreEqual(new[] { "Guide/Runtime/X.cs" }, TsLightOwnerTests.Hits(planted, MarkTag, new[] { Painter, Self }));
            CollectionAssert.AreEqual(new[] { "Guide/Runtime/Y.cs" }, TsLightOwnerTests.Hits(planted, WordLabels, new[] { Self }));
            CollectionAssert.AreEqual(new[] { "Guide/Runtime/Z.cs" }, TsLightOwnerTests.Hits(planted, Underline, Links.Append(Self).ToArray()));
        }
    }
}
