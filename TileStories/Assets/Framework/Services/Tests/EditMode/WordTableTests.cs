using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The word table: the wall's wording over the framework's files, one language only.
    [Category("Services")]
    public class WordTableTests
    {
        private static WordEntry Word(string key, params (string Cell, string Value)[] cells) =>
            new WordEntry { key = key, owner = "s5top", where = "where " + key, cells = cells.Select(c => new ScopeCell(c.Cell, c.Value)).ToList() };

        private static WordFile File(string domain, params WordEntry[] words) => new WordFile { domain = domain, words = words.ToList() };

        private static readonly WordFile Card = File("Card", Word("close", ("en", "Close"), ("pt", "Fechar")), Word("hint", ("en", "Tap to reveal")));
        private static readonly WordFile Routes = File("Routes",
            Word("deal", ("en|expert", "Take the route"), ("en|fun", "Let's go!"), ("pt|expert", "Seguir o percurso"), ("pt|fun", "Vamos!")));

        private static WordTable Table(params WordEntry[] wall) => new WordTable(wall, new[] { Card, Routes });

        [Test]
        public void TheWallsWording_WinsOverTheFrameworks_InTheSameLanguageOnly()
        {
            var table = Table(Word("close", ("pt", "Sair")));
            Assert.AreEqual("Sair", table.Get("close", "pt", "expert"), "the wall's pt");
            Assert.AreEqual("Close", table.Get("close", "en", "expert"), "the wall's pt never answers en: the framework's en");
            Assert.AreEqual("Fechar", Table().Get("close", "pt", "fun"), "no wall wording: the framework's");
        }

        [Test]
        public void NoWordsInTheLanguage_IsNothing_NeverAnotherLanguage()
        {
            Assert.AreEqual("", Table().Get("hint", "pt", "expert"), "the framework has only en");
            Assert.AreEqual("", Table(Word("hint", ("en", "Tap it"))).Get("hint", "pt", "expert"), "the wall's en does not stand in either");
            Assert.AreEqual("", Table(Word("wall_only", ("en", "Ours"))).Get("wall_only", "pt", "expert"), "a wall's own word with no pt");
        }

        [Test]
        public void ABlankWallCell_IsNoWording_TheFrameworksShows()
        {
            Assert.AreEqual("Close", Table(Word("close", ("en", "  "))).Get("close", "en", "expert"));
            Assert.AreEqual("Close", Table(Word("close")).Get("close", "en", "expert"), "an entry with no cell");
        }

        [Test]
        public void AnUnknownKey_IsTheKey_WithOneWarningPerKey()
        {
            var warned = new List<string>();
            var table = new WordTable(null, new[] { Card }, warned.Add);
            Assert.AreEqual("nowhere", table.Get("nowhere", "en", "expert"));
            Assert.AreEqual("nowhere", table.Get("nowhere", "pt", "fun"));
            Assert.AreEqual("other", table.Get("other", "en", "expert"));
            Assert.AreEqual(2, warned.Count, "once per key");
            StringAssert.Contains("'nowhere'", warned[0]);
            Assert.AreEqual("", table.Get("hint", "pt", "expert"));
            Assert.AreEqual(2, warned.Count, "a known word with no text warns nobody here");
            Assert.AreEqual("", table.Get(null, "en", "expert"));
        }

        [Test]
        public void AWordInAudienceCells_ReadsItsAudiences_AndAWallsLanguageCellAnswersEveryAudience()
        {
            Assert.AreEqual("Let's go!", Table().Get("deal", "en", "fun"));
            Assert.AreEqual("Take the route", Table().Get("deal", "en", "expert"));
            Assert.AreEqual("", Table().Get("deal", "en", "family"), "an audience with no cell: nothing");
            var reworded = Table(Word("deal", ("pt", "Ir")));
            Assert.AreEqual(("Ir", "Ir", "Let's go!"), (reworded.Get("deal", "pt", "fun"), reworded.Get("deal", "pt", "expert"), reworded.Get("deal", "en", "fun")));
        }

        [Test]
        public void HasEntryAndKeys_TheFrameworksThenTheWallsOwn()
        {
            var table = Table(Word("close", ("pt", "Sair")), Word("wall_only", ("en", "Ours")));
            Assert.IsTrue(table.Has("close") && table.Has("wall_only") && !table.Has("nowhere") && !table.Has(null));
            var close = table.Entry("close");
            Assert.AreEqual(("Card", "s5top", "where close"), (close.Domain, close.Owner, close.Where), "the framework's entry names the word");
            Assert.AreEqual(("", "where wall_only"), (table.Entry("wall_only").Domain, table.Entry("wall_only").Where), "a wall's own word: no domain");
            Assert.AreEqual("", table.Entry("nowhere").Where);
            CollectionAssert.AreEqual(new[] { "close", "hint", "deal", "wall_only" }, table.Keys.ToArray());
            Assert.IsTrue(table.InAudienceCells("deal") && !table.InAudienceCells("close"));
        }

        [Test]
        public void TheWallsList_IsReadAsItIsNow_AndWithWallSwapsOnlyTheWallsLayer()
        {
            var wall = new List<WordEntry>();
            var table = new WordTable(wall, new[] { Card });
            Assert.AreEqual("Close", table.Get("close", "en", ""));
            wall.Add(Word("close", ("en", "Dismiss")));
            Assert.AreEqual("Dismiss", table.Get("close", "en", ""), "an entry added under the table");
            var other = table.WithWall(new[] { Word("close", ("en", "Shut")) });
            Assert.AreEqual(("Shut", "Dismiss", "Fechar"), (other.Get("close", "en", ""), table.Get("close", "en", ""), other.Get("close", "pt", "")));
            Assert.AreEqual("Close", table.WithWall(null).Get("close", "en", ""));
        }

        [Test]
        public void Composed_OneCellPerLanguage_AndPerAudienceForAWordInAudienceCells()
        {
            var composed = Table(Word("close", ("pt", "Sair"))).Composed(new[] { "en", "pt" }, new[] { "expert", "fun" });
            var close = composed.First(w => w.key == "close");
            CollectionAssert.AreEqual(new[] { "en=Close", "pt=Sair" }, close.cells.Select(c => c.key + "=" + c.value).ToArray());
            CollectionAssert.AreEqual(new[] { "en|expert", "en|fun", "pt|expert", "pt|fun" }, composed.First(w => w.key == "deal").cells.Select(c => c.key).ToArray());
            Assert.AreEqual("", composed.First(w => w.key == "hint").cells.First(c => c.key == "pt").value);
        }
    }

    // What is missing from a list of words (the Texts check's list and counts).
    [Category("Services")]
    public class WordCoverageRuleTests
    {
        private static WordEntry Word(string key, params (string Cell, string Value)[] cells) =>
            new WordEntry { key = key, cells = cells.Select(c => new ScopeCell(c.Cell, c.Value)).ToList() };

        private static readonly string[] Langs = { "en", "pt" };
        private static readonly string[] Auds = { "expert", "fun" };

        private static string[] Missing(params WordEntry[] words) =>
            WordCoverageRule.Missing(words, Langs, Auds).Select(m => m.Key + " " + m.Lang + (m.Audience != "" ? " " + m.Audience : "")).ToArray();

        [Test]
        public void AnInterfaceWord_NeedsEachLanguage_BlankCountsAsNone()
        {
            CollectionAssert.IsEmpty(Missing(Word("close", ("en", "Close"), ("pt", "Fechar"))));
            CollectionAssert.AreEqual(new[] { "hint pt" }, Missing(Word("hint", ("en", "Tap"))));
            CollectionAssert.AreEqual(new[] { "hint pt" }, Missing(Word("hint", ("en", "Tap"), ("pt", "  "))));
            CollectionAssert.AreEqual(new[] { "none en", "none pt" }, Missing(Word("none")));
        }

        [Test]
        public void AWordInAudienceCells_NeedsEachLanguageForEachAudience()
        {
            CollectionAssert.AreEqual(new[] { "deal en fun", "deal pt expert", "deal pt fun" }, Missing(Word("deal", ("en|expert", "Take"), ("pt|fun", ""))));
            CollectionAssert.IsEmpty(Missing(Word("deal", ("en|expert", "a"), ("en|fun", "b"), ("pt|expert", "c"), ("pt", "d"))), "a language cell answers the audience without its own");
        }

        [Test]
        public void Counts_PerLanguage_TheWordsWithEveryRequiredCell_OfAll()
        {
            var words = new[] { Word("close", ("en", "Close"), ("pt", "Fechar")), Word("hint", ("en", "Tap")), Word("deal", ("en|expert", "a"), ("en|fun", "b"), ("pt|expert", "c")), null };
            var counts = WordCoverageRule.Counts(words, Langs, Auds);
            Assert.AreEqual((3, 3), counts["en"]);
            Assert.AreEqual((1, 3), counts["pt"], "hint has no pt; deal lacks pt for Fun: one word, counted once");
            Assert.AreEqual(0, WordCoverageRule.Missing(null, Langs, Auds).Count);
        }
    }
}
