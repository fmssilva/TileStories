using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // What a tour step says (TourLineRule), on the LivingRoom's real data: the reference place's written tour (places/painting.json,
    // the Lab's step g0) and the words table's mascot name. The Fun line in English is exactly the line voicebench rendered, so its key
    // is the clip M1's voiced step plays.
    [Category("Guide")]
    public class TourLineRuleTests
    {
        private static GuideStep FirstStep() => TourLineRule.FirstToured(TestWall.Load().pois).tour.steps[0];

        [Test]
        public void TheWallsFirstWrittenTour_IsTheReferencePlaces()
        {
            var config = TestWall.Load();
            Assert.AreEqual(ReferenceCard.Golden, TourLineRule.FirstToured(config.pois).id);
            Assert.AreEqual("written", TourLineRule.FirstToured(config.pois).tour.source);
            Assert.IsNull(TourLineRule.FirstToured(config.pois.Where(p => p.id != ReferenceCard.Golden)), "no other place has a written tour");
            Assert.AreEqual("azure-ryan-duarte", config.guide.voice.set, "guide.json absent: the guide's default voice set");
        }

        [Test]
        public void TheFunLine_FillsTheMascotsName_AndIsTheRenderedClipsText()
        {
            string line = TourLineRule.Says(FirstStep(), "en", "fun", "Azu");
            Assert.AreEqual(LabVoiceLines.Hi().text, line);
            Assert.AreEqual("97798edb", VoiceLineKey.Key("en", line), "the clip's key is the line's text hash");
        }

        [Test]
        public void EachVersion_ItsOwnCell_ALanguageOnlyCellForEveryAudience_NoneIsEmpty()
        {
            var step = FirstStep();
            StringAssert.StartsWith("The Ribeira Palace:", TourLineRule.Says(step, "en", "expert", "Azu"));
            Assert.AreEqual("Olá! Sou o Azu. Reis e rainhas viveram aqui, junto ao rio, durante muito tempo. Queres ver o palácio deles?",
                TourLineRule.Says(step, "pt", "fun", "Azu"), "Portuguese keeps its accents");
            var plain = new GuideStep { text = new List<ScopeCell> { new ScopeCell("en", " Hello, I'm {name}. ") } };
            Assert.AreEqual("Hello, I'm Rui.", TourLineRule.Says(plain, "en", "fun", "Rui"), "a language-only cell, trimmed");
            Assert.AreEqual("", TourLineRule.Says(plain, "pt", "fun", "Rui"), "no Portuguese cell: nothing");
            Assert.AreEqual("", TourLineRule.Says(null, "en", "fun", "Azu"));
        }

        [Test]
        public void TheMascotsName_IsTheWordsTables_TheWallsOwnFirst()
        {
            var framework = new WordTable(null, new[]
            {
                new WordFile { domain = "Guide", words = { new WordEntry { key = CardStrings.Keys.MascotCalled, cells = { new ScopeCell("en", "Azu") } } } },
            });
            var wall = new List<WordEntry> { new WordEntry { key = CardStrings.Keys.MascotCalled, cells = { new ScopeCell("en", "Tile") } } };
            Assert.AreEqual("Azu", framework.Get(CardStrings.Keys.MascotCalled, "en", "fun"));
            Assert.AreEqual("Tile", framework.WithWall(wall).Get(CardStrings.Keys.MascotCalled, "en", "fun"), "a wall names its own mascot");
            Assert.AreEqual("Azu", WordKeyChecks.Framework.Get(CardStrings.Keys.MascotCalled, "pt", "expert"), "the framework's word files name it in each language");
        }
    }
}
