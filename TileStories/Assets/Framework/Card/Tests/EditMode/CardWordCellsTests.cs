using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The card's texts as word cells on the visitor's side (M2a3 part 3): a block whose required text has no words in the visitor's
    // language and audience is left out (no warning, never Skipped: no other language stands in); the author's view keeps it; the
    // header made from a place's plain name speaks every wall language
    [Category("Card")]
    public class CardWordCellsTests
    {
        private static BlockInstanceData RichText(string key, params (string Key, string Value)[] body) => new()
        {
            key = key, kind = BuiltInBlocks.RichTextKind,
            fields = new List<BlockFieldValue> { new() { key = BuiltInBlocks.RichTextBodyField, text = body.Select(c => new ScopeCell(c.Key, c.Value)).ToList() } },
        };

        private static POIData Poi(params BlockInstanceData[] blocks) => new()
        {
            id = "p", name = "The keep", card = new POICardData { blocks = blocks.ToList() },
        };

        private static List<string> Shown(POIData poi, ScopeOptions visitor) =>
            BlockStackBuilder.Build(poi, new CardSettings(), BlockRegistry.Shared, null, visitor).Entries.Select(e => e.Instance.key).ToList();

        [Test]
        public void AnEnglishOnlyRequiredText_LeavesTheBlockOut_ForAPortugueseVisitor_WithNoWarning()
        {
            var poi = Poi(RichText("en_only", ("en|expert", "Only English"), ("en|fun", "Only English")), RichText("both", ("en", "Both"), ("pt", "Ambos")));
            var pt = new ScopeOptions(lang: "pt", audience: "expert");
            CollectionAssert.DoesNotContain(Shown(poi, pt), "en_only", "no Portuguese words: left out");
            CollectionAssert.Contains(Shown(poi, pt), "both");
            Assert.IsEmpty(BlockStackBuilder.Build(poi, new CardSettings(), BlockRegistry.Shared, null, pt).Skipped, "left out without a warning");
            CollectionAssert.Contains(Shown(poi, new ScopeOptions(lang: "en", audience: "fun")), "en_only", "an English visitor reads it");
            CollectionAssert.Contains(Shown(poi, null), "en_only", "the author's view: written in some language");
        }

        [Test]
        public void ATextWithOnlyAFunCell_ShowsToFun_AndIsLeftOutForExpert()
        {
            var poi = Poi(RichText("fun_only", ("en|fun", "For kids")));
            CollectionAssert.Contains(Shown(poi, new ScopeOptions(lang: "en", audience: "fun")), "fun_only");
            CollectionAssert.DoesNotContain(Shown(poi, new ScopeOptions(lang: "en", audience: "expert")), "fun_only");
        }

        [Test]
        public void TheHeaderMadeFromTheName_HasALanguageCellForEveryWallLanguage()
        {
            var settings = new CardSettings { langs = WallLanguageRule.Of("pt", "en") };
            var header = BlockStackBuilder.HeaderFromNameAndSummary(new POIData { id = "p", name = "The keep", summary = "Tall" }, settings);
            var title = header.fields.Single(f => f.key == BlockStackBuilder.HeaderTitleField).text;
            CollectionAssert.AreEqual(new[] { "pt", "en" }, title.Select(c => c.key));
            foreach (string lang in new[] { "pt", "en" })
                foreach (string audience in new[] { "expert", "fun" })
                    Assert.AreEqual("The keep", new BlockFieldReader(header, new WordAt(lang, audience)).Text(BlockStackBuilder.HeaderTitleField), lang + "|" + audience);
        }
    }
}
