using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // A block's texts are word cells, read at the visitor's language and audience (WordAt -> WordCellRule.For): no other language
    // stands in (M2a3 part 3 inverted the old pick's fallback cases on purpose: an English-only text on a Portuguese card shows nothing)
    [Category("Card")]
    public class BlockFieldReaderWordsTests
    {
        private static List<ScopeCell> Cells(params (string Key, string Value)[] cells) =>
            cells.Select(c => new ScopeCell(c.Key, c.Value)).ToList();

        private static string Read(List<ScopeCell> word, string lang, string audience = "expert") =>
            new BlockFieldReader(new BlockInstanceData { fields = new List<BlockFieldValue> { new() { key = "t", text = word } } },
                new WordAt(lang, audience)).Text("t");

        [Test]
        public void AnEnglishOnlyText_OnAPortugueseCard_ShowsNothing()
        {
            Assert.AreEqual("", Read(Cells(("en|expert", "The keep"), ("en|fun", "The keep")), "pt"), "no other language stands in");
            Assert.AreEqual("", Read(Cells(("en", "The keep")), "pt"));
        }

        [Test]
        public void APortugueseOnlyText_OnAnEnglishCard_ShowsNothing()
        {
            Assert.AreEqual("", Read(Cells(("pt", "A torre")), "en"));
        }

        [Test]
        public void ATextWithNoWords_ShowsNothing()
        {
            Assert.AreEqual("", Read(Cells(("en|expert", " "), ("pt", "")), "pt"));
            Assert.AreEqual("", Read(new List<ScopeCell>(), "pt"));
            Assert.AreEqual("", Read(null, "pt"));
        }

        [Test]
        public void EachAudience_ReadsItsOwnCell_ALanguageCellServesEvery()
        {
            var split = Cells(("en|expert", "The keep"), ("en|fun", "The big tower"));
            Assert.AreEqual("The keep", Read(split, "en", "expert"));
            Assert.AreEqual("The big tower", Read(split, "en", "fun"));
            Assert.AreEqual("The keep", Read(Cells(("en", "The keep")), "en", "fun"), "a text not split by audience: its language cell for everyone");
        }

        [Test]
        public void ABlockFieldReader_AppliesTheSameRuleToTextAndItemText()
        {
            var block = new BlockInstanceData
            {
                fields = new List<BlockFieldValue>
                {
                    new() { key = "heading", text = Cells(("en", "Heading")) },
                    new() { key = "rows", items = new List<BlockItemData> { new() { fields = new List<BlockItemFieldValue> { new() { key = "label", text = Cells(("en", "Row")) } } } } },
                },
            };
            var pt = new BlockFieldReader(block, new WordAt("pt", "expert"));
            Assert.AreEqual("", pt.Text("heading"));
            Assert.AreEqual("", pt.ItemText(pt.Items("rows")[0], "label"));
            var en = new BlockFieldReader(block, new WordAt("en", "fun"));
            Assert.AreEqual("Heading", en.Text("heading"));
            Assert.AreEqual("Row", en.ItemText(en.Items("rows")[0], "label"));
        }

        [Test]
        public void AFileByLanguage_ReadsItsOwnCell_ElseTheSharedFile_NeverAnotherLanguages()
        {
            var byLanguage = Cells(("pt", "audio/pt.mp3"));
            Assert.AreEqual("audio/pt.mp3", BlockFieldReader.AssetFor(byLanguage, "audio/all.mp3", "pt"));
            Assert.AreEqual("audio/all.mp3", BlockFieldReader.AssetFor(byLanguage, "audio/all.mp3", "en"));
        }
    }
}
