using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Tests;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's UI texts: CardStrings is the card's bound reader over the word table (the wall's wording over the framework's word
    // files), in one language and for one audience. No other language ever stands in (the old chain's fallback cases are inverted
    // here on purpose). The framework's word files against every key the card's code reads, and against the answers the string
    // tables gave before they retired (card_strings_before.json) -- so a view never shows a raw key or loses its words.
    [Category("Services")]
    public class CardStringsTests
    {
        private const string BeforePath = FrameworkPaths.ServicesRoot + "/Tests/EditMode/Data/card_strings_before.json";

        private static WordEntry Word(string key, params (string Cell, string Value)[] cells) =>
            new WordEntry { key = key, cells = cells.Select(c => new ScopeCell(c.Cell, c.Value)).ToList() };

        private static readonly WordFile Framework = new WordFile
        {
            domain = "Card",
            words = { Word("close", ("en", "Close"), ("pt", "Fechar")), Word("hint", ("en", "Tap to reveal")) },
        };

        private static CardStrings Strings(string language, params WordEntry[] wall) =>
            new CardStrings(new WordTable(wall, new[] { Framework }), language, "expert");

        [Test]
        public void TheWallsWording_WinsInTheVisitorsLanguage()
        {
            Assert.AreEqual("Sair", Strings("pt", Word("close", ("pt", "Sair"))).Get("close"));
        }

        [Test]
        public void AWallsWordingInAnotherLanguage_NeverHidesTheFrameworksTextInTheVisitorsLanguage()
        {
            var wall = Word("close", ("en", "Dismiss"));
            Assert.AreEqual("Fechar", Strings("pt", wall).Get("close"), "framework [pt]: the wall's [en] is another language");
            Assert.AreEqual("Dismiss", Strings("en", wall).Get("close"), "wall [en] for an English visitor");
        }

        // Inverted on purpose (M2a3): the old chain read the fallback language's wording; a visitor is now shown nothing
        [Test]
        public void AMissingLanguage_ShowsNothing_NeverTheFallbackLanguage_AndAnUnknownKeyIsTheKey()
        {
            Assert.AreEqual("", Strings("pt").Get("hint"), "the framework has only English: nothing, not 'Tap to reveal'");
            Assert.AreEqual("", Strings("pt", Word("hint", ("en", "Tap it"))).Get("hint"), "the wall's English does not stand in either");
            Assert.AreEqual("Tap it", Strings("en", Word("hint", ("en", "Tap it"))).Get("hint"));
            Assert.AreEqual("nowhere", Strings("pt").Get("nowhere"), "an unknown key shows as itself");
        }

        [Test]
        public void ABlankWallCell_KeepsTheFrameworksWording()
        {
            Assert.AreEqual("Close", Strings("en", Word("close", ("en", "  "))).Get("close"), "an emptied wording is no wording");
        }

        // Inverted on purpose (M2a3): no layer's other language answers, whatever the layer
        [Test]
        public void TheVisitorsLanguage_IsTheOnlyOneRead_AtEveryLayer()
        {
            var both = Word("coin", ("en", "Coin"), ("pt", "Moeda"));
            Assert.AreEqual("Moeda", Strings("pt", both).Get("coin"), "the wall's own word in Portuguese");
            var englishOnly = Word("coin", ("en", "Coin"));
            Assert.AreEqual("", Strings("pt", englishOnly).Get("coin"), "a wall's own word with no Portuguese: nothing (it was 'Coin')");
            Assert.AreEqual("coin", Strings("pt").Get("coin"), "no layer knows it: the key");
        }

        [Test]
        public void TheReader_KeepsItsLanguageAndItsAudience()
        {
            var strings = new CardStrings(null, "pt", "fun");
            Assert.AreEqual(("pt", "fun"), (strings.Language, strings.Audience));
            Assert.AreEqual("close", new CardStrings(null, "pt").Get("close"), "no table: every key as itself");
        }

        // ---- the framework's word files ----

        [Test]
        public void TheWordFiles_HoldEveryKeyTheCardReads_InEnglishAndPortuguese_WithAWhereNote()
        {
            WordKeyChecks.AssertEveryKeyIsAWord(WordKeyChecks.Framework, CardStrings.Keys.All, "framework");
        }

        [Test]
        public void EveryKeyTheCardCodeReads_IsInKeysAll()
        {
            // - a view that reads CardStrings.Keys.X for an X missing from All would never be guarded above
            WordKeyChecks.AssertEveryKeyReadInSourceIsListed(SourceRoots.Runtime(), "CardStrings.Keys.", typeof(CardStrings.Keys), CardStrings.Keys.All, "framework");
        }

        // ---- the answers before the string tables retired ----

        [Serializable]
        private class Before
        {
            public List<Row> words = new List<Row>();
            public List<Row> app = new List<Row>();
        }

        [Serializable]
        private class Row
        {
            public string key = "", en = "", pt = "";
        }

        private static Before ReadBefore() => JsonUtility.FromJson<Before>(File.ReadAllText(BeforePath));

        // Keys retired since the freeze, each by a decision: page_back (the page's ‹ is named by the app's path words, NB-90);
        // keys added since, each by a decision: family_animate, kind_animate (MD-623, the Animate family and block); best_of_* (MD-142/676, the card's Best of and wow blocks, md-25)
        private static readonly string[] Retired = { "page_back" };
        private static readonly string[] Added = { "family_animate", "kind_animate", "best_of_overline", "best_of_line", "best_of_explore", "best_of_playing", "best_of_comes_alive", "best_of_and_more" };

        // Every key CardStrings.asset held reads the same English and Portuguese text through the word files, for both audiences (a retired
        // key is gone from the card's keys)
        [Test]
        public void EveryFrozenKey_ReadsItsFormerEnglishAndPortugueseText()
        {
            var before = ReadBefore();
            Assert.AreEqual(183, before.words.Count, "precondition: the frozen answers");
            var kept = before.words.Where(w => !Retired.Contains(w.key)).ToList();
            CollectionAssert.AreEquivalent(CardStrings.Keys.All, kept.Select(w => w.key).Concat(Added).ToList(), "the frozen list and the keys added since are the card's keys");
            foreach (string retired in Retired) CollectionAssert.DoesNotContain(CardStrings.Keys.All, retired, retired + " is retired");
            foreach (string audience in new[] { "expert", "fun" })
                foreach (var word in kept)
                {
                    Assert.AreEqual(word.en, new CardStrings(WordKeyChecks.Framework, "en", audience).Get(word.key), word.key + " [en] for " + audience);
                    Assert.AreEqual(word.pt, new CardStrings(WordKeyChecks.Framework, "pt", audience).Get(word.key), word.key + " [pt] for " + audience);
                }
        }

        // The app's five words (LivingRoomCardStrings.asset) are the test wall's own words now: the same text
        [Test]
        public void TheAppsFrozenWords_AreTheWallsOwnWords_WithTheSameText()
        {
            var before = ReadBefore();
            Assert.AreEqual(5, before.app.Count, "precondition: the frozen answers");
            var table = WordKeyChecks.Framework.WithWall(TestWall.Load().card_settings.strings);
            foreach (var word in before.app)
            {
                Assert.AreEqual(word.en, new CardStrings(table, "en", "fun").Get(word.key), word.key + " [en]");
                Assert.AreEqual(word.pt, new CardStrings(table, "pt", "expert").Get(word.key), word.key + " [pt]");
                Assert.AreEqual("", table.Entry(word.key).Domain, word.key + ": the wall's own word, in no framework file");
            }
        }
    }

    // No fallback: a word with no text in the visitor's language shows nothing, at every layer; and the shipped app has no such word.
    [Category("Services")]
    public class NoFallbackWordsTests
    {
        private static readonly string[] Languages = { "en", "pt" };
        private static readonly string[] Audiences = { "expert", "fun" };

        // A real word file's word with its Portuguese cell taken away, read in Portuguese: nothing
        [Test]
        public void AFrameworkWordWithOnlyEnglish_ReadInPortuguese_IsNothing()
        {
            var files = WordFileSet.Load().Read();
            var card = files.First(f => f.domain == "Card");
            var close = card.words.First(w => w.key == CardStrings.Keys.Close);
            Assert.AreEqual("Fechar", new WordTable(null, files).Get(CardStrings.Keys.Close, "pt", "expert"), "precondition: the shipped word");
            close.cells.RemoveAll(c => c.key == "pt");
            var table = new WordTable(null, files);
            Assert.AreEqual("", table.Get(CardStrings.Keys.Close, "pt", "expert"), "no Portuguese cell: nothing, never 'Close'");
            Assert.AreEqual("", new CardStrings(table, "pt", "fun").Get(CardStrings.Keys.Close), "the card's reader too, whatever its fallback language");
            Assert.AreEqual("Close", table.Get(CardStrings.Keys.Close, "en", "expert"));
        }

        [Test]
        public void AWallsRewordingWithOnlyEnglish_ReadInPortuguese_IsTheFrameworksPortuguese_AndAWallsOwnWordIsNothing()
        {
            var wall = new List<WordEntry>
            {
                new WordEntry { key = CardStrings.Keys.Close, cells = { new ScopeCell("en", "Dismiss") } },
                new WordEntry { key = "wall_only_word", cells = { new ScopeCell("en", "Ours") } },
            };
            var table = WordKeyChecks.Framework.WithWall(wall);
            Assert.AreEqual("Fechar", table.Get(CardStrings.Keys.Close, "pt", "expert"), "the same language's framework text, never the wall's English");
            Assert.AreEqual("", table.Get("wall_only_word", "pt", "expert"), "no layer has Portuguese: nothing");
        }

        // The interface's words that go empty on the test wall, in each of its languages and for each audience: one, by the Lab's own
        // design (the show's opening line is Fun's: "Expert has none", an empty Expert row in the Lab's CSV). The list is pinned: a
        // new empty word is a missing translation
        [Test]
        public void OnTheTestWall_TheOnlyInterfaceWordThatGoesEmpty_IsTheOneTheLabLeavesEmptyForExpert()
        {
            var table = WordKeyChecks.Framework.WithWall(TestWall.Load().card_settings.strings);
            var words = table.Composed(Languages, Audiences);
            Assert.Greater(words.Count, 1800, "precondition: the framework's words and the wall's own");
            var missing = WordCoverageRule.Missing(words, Languages, Audiences);
            CollectionAssert.AreEqual(new[] { "ws_show_beat en expert", "ws_show_beat pt expert" },
                missing.Select(m => m.Key + " " + m.Lang + " " + m.Audience).ToList(), "word, language, audience with no text");
            foreach (var count in WordCoverageRule.Counts(words, Languages, Audiences))
                Assert.AreEqual(count.Value.All - 1, count.Value.Have, count.Key + ": every word but that one has its text");
        }
    }

    // The app's words: one table, read in the profile's language and for its audience; one Changed per change.
    [Category("Services")]
    public class AppWordsTests
    {
        private WordTable _tableBefore;
        private ProfileService _serviceBefore;
        private MemoryCardStateStore _store;
        private int _changed;

        private static WordEntry Word(string key, params (string Cell, string Value)[] cells) =>
            new WordEntry { key = key, cells = cells.Select(c => new ScopeCell(c.Cell, c.Value)).ToList() };

        private void OnChanged() => _changed++;

        [SetUp]
        public void SetUp()
        {
            _tableBefore = AppWords.Table;
            _serviceBefore = AppProfile.Service;
            _store = new MemoryCardStateStore();
            var context = new ProfileContext
            {
                Audiences = new[] { "expert", "fun" }, Lengths = new[] { "quick", "normal", "deep" }, DefaultAudience = "expert", DefaultLength = "normal",
                AgeBands = new Dictionary<string, string>(), Themes = new[] { "premium" }, Modes = new[] { "light" }, ThemeMode = "light",
                WallTheme = "premium", WallMode = "light", PhoneMode = "light",
            };
            var languages = new LanguageContext { Languages = new[] { new LanguageOption("en"), new LanguageOption("pt") }, Fallback = "en" };
            AppProfile.Service = new ProfileService(() => _store, () => context, (style, mode) => new Dictionary<string, string>(), null, null, () => languages);
            AppProfile.Service.Changed += AppWords.ProfileMoved;
            var file = new WordFile { domain = "Routes", words = { Word("close", ("en", "Close"), ("pt", "Fechar")), Word("deal", ("en|expert", "Take the route"), ("en|fun", "Let's go!")) } };
            AppWords.Use(new WordTable(null, new[] { file }));
            _changed = 0;
            AppWords.Changed += OnChanged;
        }

        [TearDown]
        public void TearDown()
        {
            AppWords.Changed -= OnChanged;
            AppProfile.Service = _serviceBefore;
            AppWords.Use(_tableBefore);
        }

        [Test]
        public void Get_ReadsTheProfilesLanguageAndAudience()
        {
            Assert.AreEqual(("Close", "Take the route"), (AppWords.Get("close"), AppWords.Get("deal")));
            AppProfile.Service.Set(ProfileService.Lang, "pt", ProfileService.SettingsSource);
            Assert.AreEqual(("Fechar", ""), (AppWords.Get("close"), AppWords.Get("deal")), "Portuguese; the route's word has no Portuguese: nothing");
            AppProfile.Service.Set(ProfileService.Lang, "en", ProfileService.SettingsSource);
            AppProfile.Service.Set(ProfileService.Audience, "fun", ProfileService.SettingsSource);
            Assert.AreEqual("Let's go!", AppWords.Get("deal"), "the audience's own words");
        }

        [Test]
        public void Changed_OncePerChange_OfTheTableTheLanguageOrTheAudience_AndNotForAnotherPick()
        {
            AppProfile.Service.Set(ProfileService.Lang, "pt", ProfileService.SettingsSource);
            Assert.AreEqual(1, _changed, "the language moved");
            AppProfile.Service.Set(ProfileService.Audience, "fun", ProfileService.SettingsSource);
            Assert.AreEqual(2, _changed, "the audience moved");
            AppProfile.Service.Set(ProfileService.Length, "deep", ProfileService.SettingsSource);
            AppProfile.Service.Refresh();
            Assert.AreEqual(2, _changed, "a pick that moves neither tells no word reader");
            AppWords.Use(AppWords.Table.WithWall(new[] { Word("close", ("pt", "Sair")) }));
            Assert.AreEqual(3, _changed, "the table changed");
            Assert.AreEqual("Sair", AppWords.Get("close"));
        }

        [Test]
        public void TheAppsTable_IsTheFrameworksWordFiles_AndNeverNull()
        {
            AppWords.Use(null);
            Assert.AreEqual("close", AppWords.Get("close"), "no table: the key");
            TileStories.AppShell.AppWordsHost.Compose();
            Assert.AreEqual("Close", AppWords.Get(CardStrings.Keys.Close), "composed: the framework's word files");
            TileStories.AppShell.AppWordsHost.UseWallWords(new[] { Word(CardStrings.Keys.Close, ("en", "Dismiss")) });
            Assert.AreEqual("Dismiss", AppWords.Get(CardStrings.Keys.Close), "a wall's words handed in");
        }
    }
}
