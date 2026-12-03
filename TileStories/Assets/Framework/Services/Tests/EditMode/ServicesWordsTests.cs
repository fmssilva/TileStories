using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test10o [word], [format], [packs] (the Lab's services/language.js wordFor, fmtNum, fmtList, langPack) and the word cell's
    // write (core/scope.js scopeWordSet, scopeWordFill)
    [Category("Services")]
    public class ServicesWordsTests
    {
        private static readonly string[] Audiences = { "expert", "fun" };

        [Test]
        public void Word_TheLanguageAsked()
        {
            var close = LabScopeFixture.Cells("en", "Close", "pt", "Fechar");
            Assert.AreEqual("Fechar", WordCellRule.For(close, "pt", "expert"));
            Assert.AreEqual("Close", WordCellRule.For(close, "en", "fun"), "an interface word reads its language for every audience");
        }

        [Test]
        public void Word_BlankOrMissingInTheLanguage_ShowsNothing_NoOtherLanguageStandsIn()
        {
            Assert.AreEqual("", WordCellRule.For(LabScopeFixture.Cells("en", "Close", "pt", "   "), "pt", "expert"), "a blank text");
            Assert.AreEqual("", WordCellRule.For(LabScopeFixture.Cells("en", "Close"), "pt", "expert"), "no text in the language");
            Assert.AreEqual("", WordCellRule.For(LabScopeFixture.Cells("de", "Schliessen", "it", "Chiudi"), "fr", "expert"));
            Assert.AreEqual("", WordCellRule.For(LabScopeFixture.Cells("en", " ", "pt", ""), "pt", "expert", "close"), "the entry exists: not the key");
        }

        [Test]
        public void Word_NoEntryAtAll_IsTheKey()
        {
            Assert.AreEqual("k", WordCellRule.For(null, "pt", "expert", "k"));
            Assert.AreEqual("", WordCellRule.For(null, "pt", "expert"));
        }

        [Test]
        public void Word_AContentWordReadsItsAudiencesCell_Exactly()
        {
            var w = LabScopeFixture.Cells("en|expert", "The palace", "en|fun", "", "pt|expert", "O paco", "pt|fun", "O palacio!");
            Assert.AreEqual("O palacio!", WordCellRule.For(w, "pt", "fun"));
            Assert.AreEqual("", WordCellRule.For(w, "en", "fun"), "Fun's empty cell shows nothing, never Expert's");
            Assert.IsTrue(WordCellRule.IsCells(w, "en", "fun"));
            Assert.IsFalse(WordCellRule.IsCells(LabScopeFixture.Cells("en", "Close"), "en", "fun"));
        }

        [Test]
        public void WordSet_ForEveryone_FillsTheOtherAudiencesEmptyCellsOfItsLanguage()
        {
            var w = LabScopeFixture.Cells("en|expert", "", "en|fun", "", "pt|expert", "", "pt|fun", "Oi");
            WordCellRule.Set(w, "en", "expert", "Hello", true, Audiences);
            Assert.AreEqual("Hello", LabScopeFixture.ValueOf(w, "en|fun"));
            Assert.AreEqual("", LabScopeFixture.ValueOf(w, "pt|expert"), "never into another language");
            WordCellRule.Set(w, "pt", "expert", "Ola", true, Audiences);
            Assert.AreEqual("Oi", LabScopeFixture.ValueOf(w, "pt|fun"), "a cell with a value is kept");
            WordCellRule.Set(w, "en", "fun", "Hiya", false, Audiences);
            Assert.AreEqual("Hello", LabScopeFixture.ValueOf(w, "en|expert"), "Only this option writes one cell");
            var ui = LabScopeFixture.Cells("en", "Close");
            WordCellRule.Set(ui, "pt", "fun", "Fechar", true, Audiences);
            Assert.AreEqual("Fechar", LabScopeFixture.ValueOf(ui, "pt"), "an interface word writes its language cell");
        }

        [Test]
        public void Format_ANumberInTheLanguagesForm()
        {
            Assert.AreEqual("1,5", FormatRule.Number(1.5, "pt-PT"));
            Assert.AreEqual("1.5", FormatRule.Number(1.5, "en-GB"));
            Assert.AreEqual("1.2", FormatRule.Number(1.234, "en-GB", 1), "at most the decimals asked");
        }

        [Test]
        public void Format_AList_TheSerialCommaOnlyWhereThePackAsks()
        {
            var packs = LanguagePacks.WithServiceParts();
            bool Serial(string lang) => packs.Get(LanguagePacks.ListSerial, lang) is bool b && b;
            Assert.AreEqual("A, B, and C", FormatRule.List(new[] { "A", "B", "C" }, "and", Serial("en")));
            Assert.AreEqual("A, B e C", FormatRule.List(new[] { "A", "B", "C" }, "e", Serial("pt")));
            Assert.AreEqual("A and B", FormatRule.List(new[] { "A", "B" }, "and", Serial("en")));
            Assert.AreEqual("A, B et C", FormatRule.List(new[] { "A", "B", "C" }, "et", Serial("fr")), "French: its own word, the plain form");
            Assert.AreEqual("A", FormatRule.List(new[] { "A" }, "e", false));
        }

        [Test]
        public void Packs_ALanguagesOwnPart_ThePlainFormForOneWithout_NeverEnglishs()
        {
            var packs = LanguagePacks.WithServiceParts();
            packs.Add("test.article", new Dictionary<string, object> { { "en", "The" }, { "pt", "O|A" } }, null, "a test article");
            Assert.AreEqual("O|A", packs.Get("test.article", "pt"));
            Assert.IsNull(packs.Get("test.article", "fr"), "the plain form");
            Assert.AreEqual(false, packs.Get(LanguagePacks.ListSerial, "fr"));
        }

        [Test]
        public void Packs_MissingPartsListed_ALateJoinerRead()
        {
            var packs = LanguagePacks.WithServiceParts();
            packs.Add("test.article", new Dictionary<string, object> { { "en", "The" }, { "pt", "O|A" } }, null, "a test article");
            var fr = packs.Missing("fr").ConvertAll(g => g.Part);
            CollectionAssert.AreEquivalent(new[] { LanguagePacks.ListSerial, "test.article" }, fr);
            Assert.AreEqual(0, packs.Missing("pt").Count);
            packs.Add("test.late", new Dictionary<string, object> { { "en", 1 } }, 0, "late");
            Assert.AreEqual(1, packs.Get("test.late", "en"));
        }
    }
}
