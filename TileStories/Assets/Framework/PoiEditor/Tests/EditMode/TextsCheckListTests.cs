using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // 8.3 Texts check's list: the count line per language, then each word with no text as "domain > element - LANGUAGE" (the index
    // part's name when the word's owner is one, else its where-note cut short), never a key or an id.
    [Category("PoiEditor")]
    public class TextsCheckListTests
    {
        private static WordEntry Word(string key, string owner, string where, params (string Cell, string Value)[] cells) =>
            new WordEntry { key = key, owner = owner, where = where, cells = cells.Select(c => new ScopeCell(c.Cell, c.Value)).ToList() };

        private static readonly string[] Langs = { "en", "pt" };
        private static readonly string[] Auds = { "expert", "fun" };
        private const string S = TextsCheckList.Sep, D = TextsCheckList.Dot;

        private static string PartName(string id) => id == "w1" ? "Languages" : null;

        private static WordTable Table(params WordEntry[] wall) => new WordTable(wall, new[]
        {
            new WordFile
            {
                domain = "Card", words =
                {
                    Word("close", "s5top", "The name of the round close button.", ("en", "Close"), ("pt", "Fechar")),
                    Word("hint", "el:callout", "The line a Fun Fact card in the Flip look shows until the visitor taps it.", ("en", "Tap to reveal")),
                    Word("hint_two", "el:callout", "The line a Fun Fact card in the Flip look shows until the visitor taps it.", ("en", "Tap")),
                },
            },
            new WordFile
            {
                domain = "AppShell", words =
                {
                    Word("lang_title", "w1", "The languages' title.", ("pt", "Linguas")),
                    Word("aud_fun", "ap:aud", "The Fun audience's name.", ("en", "Family"), ("pt", "Familia")),
                    Word("deal", "ap:welcome", "The welcome's line.", ("en|expert", "Welcome"), ("en|fun", "Hi!"), ("pt|expert", "Bem-vindo")),
                },
            },
        });

        [Test]
        public void TheCountLines_OnePerLanguage_WordsWithEveryTextOfAll()
        {
            var list = TextsCheckList.Of(Table(), Langs, Auds, PartName);
            CollectionAssert.AreEqual(new[] { "EN" + D + "words 5 of 6", "PT" + D + "words 3 of 6" }, list.Counts);
            Assert.AreEqual(4, list.MissingCells, "lang_title en; hint pt; hint_two pt; deal pt for Fun");
        }

        [Test]
        public void EachMissingWord_IsNamedByItsDomainAndElement_TheLanguage_AndTheAudienceWhenItHasOne()
        {
            var list = TextsCheckList.Of(Table(), Langs, Auds, PartName);
            CollectionAssert.AreEqual(new[]
            {
                "AppShell" + S + "Languages" + D + "EN",
                "AppShell" + S + "The welcome's line" + D + "PT" + D + "Family",
                "Card" + S + "The line a Fun Fact card in the Flip look shows until..." + D + "PT" + D + "2 words",
            }, list.Missing, "by domain; an index part by its name; a long where-note cut with an ellipsis; two words of one element on one line; the audience by its name");
            foreach (string line in list.Missing)
                foreach (string id in new[] { "hint", "lang_title", "deal", "el:callout", "w1", "ap:welcome" })
                    StringAssert.DoesNotContain(id, line, "no key, no part id");
        }

        [Test]
        public void AWallsOwnWord_IsTheWalls_AndAWallsRewordingFillsTheGap()
        {
            var list = TextsCheckList.Of(Table(
                Word("ours", "", "The name under the coin.", ("en", "Coin")),
                Word("lang_title", "", "", ("en", "Languages")),
                Word("hint", "", "", ("pt", "Toque")), Word("hint_two", "", "", ("pt", "Toque")), Word("deal", "", "", ("pt|fun", "Ola!"))), Langs, Auds, PartName);
            CollectionAssert.AreEqual(new[] { TextsCheckList.WallOwner + S + "The name under the coin" + D + "PT" }, list.Missing, "the wall's own word first; every framework gap reworded");
            CollectionAssert.AreEqual(new[] { "EN" + D + "words 7 of 7", "PT" + D + "words 6 of 7" }, list.Counts);
        }

        [Test]
        public void AWhereNote_IsOneLine_CutAtAWordsEnd()
        {
            Assert.AreEqual("Short note", TextsCheckList.Short("Short   note."));
            string cut = TextsCheckList.Short("The line a Fun Fact card in the Flip look shows until the visitor taps it.");
            Assert.LessOrEqual(cut.Length, TextsCheckList.WhereMax + TextsCheckList.Cut.Length);
            StringAssert.EndsWith(" until" + TextsCheckList.Cut, cut);
            Assert.AreEqual("", TextsCheckList.Short(null));
            // - a narrow row cuts the element further, word by word; the language and the audience stay whole
            var line = TextsCheckList.Of(Table(), Langs, Auds, PartName).Lines[2];
            Assert.AreEqual(line.Text, TextsCheckList.Fit(line, t => true), "a wide row: the whole line");
            string narrow = TextsCheckList.Fit(line, t => t.Length <= 48);
            Assert.LessOrEqual(narrow.Length, 48);
            StringAssert.StartsWith("Card" + S + "The line a Fun Fact", narrow);
            StringAssert.EndsWith(TextsCheckList.Cut + D + "PT" + D + "2 words", narrow);
            StringAssert.EndsWith(D + "PT" + D + "2 words", TextsCheckList.Fit(line, t => false), "a row too narrow for anything keeps the end");
            Assert.AreEqual("Family", TextsCheckList.AudienceName(Table(), "fun"), "an audience by its word");
            Assert.AreEqual("Expert", TextsCheckList.AudienceName(Table(), "expert"), "no word: its id with a capital");
        }
    }
}
