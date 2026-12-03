using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // BlockFieldReader.Pick, the block texts' pick until they are word cells (M2a3 part 3 replaces it with WordCellRule): the shown
    // language, then the wall's fallback (its first), then the first language the field has. (Moved from CardLanguageRuleTests when the
    // language became the profile service's.)
    [Category("Card")]
    public class BlockFieldReaderPickTests
    {
        private const string Fallback = "en";

        private static List<LocalizedEntry> Texts(params (string Lang, string Value)[] texts) =>
            texts.Select(t => new LocalizedEntry { lang = t.Lang, value = t.Value }).ToList();

        [Test]
        public void AnEnglishOnlyField_OnAPortugueseCard_ReadsEnglish()
        {
            Assert.AreEqual("The keep", BlockFieldReader.Pick(Texts(("en", "The keep")), "pt", Fallback));
        }

        [Test]
        public void APortugueseOnlyField_OnAnEnglishCard_ReadsPortuguese()
        {
            Assert.AreEqual("A torre", BlockFieldReader.Pick(Texts(("pt", "A torre")), "en", Fallback), "the field has no en and no fallback text: the one it has");
        }

        [Test]
        public void AFieldWithNoText_ShowsNothing()
        {
            Assert.AreEqual("", BlockFieldReader.Pick(Texts(("en", " "), ("pt", "")), "pt", "en"));
            Assert.AreEqual("", BlockFieldReader.Pick(new List<LocalizedEntry>(), "pt", "en"));
            Assert.AreEqual("", BlockFieldReader.Pick(null, "pt", "en"));
        }

        [Test]
        public void TheWallsFirstLanguage_BeatsAnotherLanguageTheFieldHappensToListFirst()
        {
            var field = Texts(("es", "La torre"), ("en", "The keep"));
            Assert.AreEqual("The keep", BlockFieldReader.Pick(field, "pt", "en"), "the fallback is the wall's first (en), not whichever the field lists first (es)");
            Assert.AreEqual("La torre", BlockFieldReader.Pick(field, "pt", "pt"), "the old behaviour (fallback = shown): the field's first language, which is the bug");
        }

        [Test]
        public void TheShownLanguage_StillWinsOverTheFallback()
        {
            var field = Texts(("en", "The keep"), ("pt", "A torre"));
            Assert.AreEqual("A torre", BlockFieldReader.Pick(field, "pt", "en"));
            Assert.AreEqual("The keep", BlockFieldReader.Pick(field, "en", "en"));
        }

        [Test]
        public void ABlockFieldReader_AppliesTheSameRuleToTextAndItemText()
        {
            var block = new BlockInstanceData
            {
                fields = new List<BlockFieldValue>
                {
                    new() { key = "heading", text = Texts(("en", "Heading")) },
                    new() { key = "rows", items = new List<BlockItemData> { new() { fields = new List<BlockItemFieldValue> { new() { key = "label", text = Texts(("en", "Row")) } } } } },
                },
            };
            var read = new BlockFieldReader(block, "pt", Fallback);
            Assert.AreEqual("Heading", read.Text("heading"));
            Assert.AreEqual("Row", read.ItemText(read.Items("rows")[0], "label"));
        }
    }
}
