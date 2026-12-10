// The words being said light up one way: the App tab's read-along, never a rich-text mark or a label per word.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // DC-176: TsReadAlong (App tab) paints the reading behind any text; the `<mark>` rich-text highlight is rejected and the caption's label
    // per word is gone; the `<u>` underline is only a link's. Scanned: the framework's C# outside Tests/ folders; TsReadAlong.cs may name the tag in its comments, this guard
    // names both to plant them.
    [Category("TestKit")]
    public class NoMarkTagTests
    {
        private const string Painter = "Services/Runtime/Ui/Components/Type/TsReadAlong.cs";
        private const string Self = "TestKit/EditMode/Guards/NoMarkTagTests.cs";
        private static readonly Regex MarkTag = new(@"<mark\b");
        private static readonly Regex WordLabels = new(@"\bWordLabels\b");
        // The `<u>` underline is a link's (the glossary's term, the guide panel's invitation, a notice's text button), never the word being
        // said (U-DC13: the guide strip's last one went): only these files may build it
        private static readonly Regex Underline = new(@"<u>");
        private static readonly string[] Links =
        {
            "Card/Runtime/Rules/Elements/GlossaryMarkup.cs", "Guide/Runtime/Ask/Screen/GuidePanelView.cs", "Services/Runtime/Ui/Components/Messages/TsNotice.cs",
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

        // The mutation proof: a planted tag or word-label list turns the guard red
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
