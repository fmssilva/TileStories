using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // SuggestedAsksRule (DC-46, DC-47, DC-49): at most 3 questions, each once, block in view -> section -> place -> generic; a cell empty for
    // the visitor's language and audience is skipped; a poor place still gets the generic ones.
    [Category("Guide")]
    public class SuggestedAsksRuleTests
    {
        private static readonly string[] Framework = { "What makes this place so special?", "What would I have seen here back then?" };

        private static GuideAsk Ask(string en, string pt = null)
        {
            var a = new GuideAsk();
            a.text.Add(new ScopeCell("en|expert", en));
            if (pt != null) a.text.Add(new ScopeCell("pt|expert", pt));
            return a;
        }

        private static BlockInstanceData Block(string key, params GuideAsk[] asks)
        {
            var b = new BlockInstanceData { key = key };
            b.asks.AddRange(asks);
            return b;
        }

        private static POIData Rich()
        {
            var p = new POIData { id = "painting" };
            p.card.blocks.Add(Block("block_1", Ask("Who built it?")));
            p.card.blocks.Add(Block("block_2", Ask("When was the palace built?", "Quando foi construído o palácio?")));
            p.card.blocks.Add(Block("block_5", Ask("Who painted this view?"), Ask("What is the tower on the left?")));
            p.tour.asks.Add(Ask("What happened in 1755?"));
            p.tour.asks.Add(Ask("Who lived here?"));
            return p;
        }

        private static AskContext At(string block, params string[] section) => AskContextRule.Of(new AskContext
        {
            Screen = AskContextRule.ScreenCard, Place = "painting", Block = block, SectionBlocks = section.ToList(),
            Language = "en", Audience = "expert",
        });

        private static List<string> Words(List<SuggestedAsksRule.Ask> asks) => asks.Select(a => a.Words).ToList();

        [Test]
        public void AQuestionAlreadyAsked_IsNeverOfferedAgain_TheNextOneTakesItsPlace()
        {
            var asks = SuggestedAsksRule.For(At("block_2", "block_1", "block_2"), Rich(), null, Framework, 2, new[] { "When was the palace built?" });
            CollectionAssert.AreEqual(new[] { "Who built it?", "What happened in 1755?" }, Words(asks), "DC-41: the follow-ups are new ones");
            var generic = SuggestedAsksRule.For(At(null), new POIData { id = "poor" }, null, Framework, 2, new[] { Framework[0] });
            CollectionAssert.AreEqual(new[] { Framework[1] }, Words(generic), "nor a generic one already asked");
        }

        [Test]
        public void TheBlockInView_ThenItsSection_ThenThePlace_ThreeAtMost()
        {
            var asks = SuggestedAsksRule.For(At("block_2", "block_1", "block_2"), Rich(), null, Framework, 3);
            CollectionAssert.AreEqual(new[] { "When was the palace built?", "Who built it?", "What happened in 1755?" }, Words(asks));
            CollectionAssert.AreEqual(new[] { SuggestedAsksRule.From.Block, SuggestedAsksRule.From.Section, SuggestedAsksRule.From.Place },
                asks.Select(a => a.Source).ToList());

            var gallery = SuggestedAsksRule.For(At("block_5", "block_5"), Rich(), null, Framework, 3);
            CollectionAssert.AreEqual(new[] { "Who painted this view?", "What is the tower on the left?", "What happened in 1755?" }, Words(gallery));
        }

        [Test]
        public void TheCount_IsClampedTo0Through3()
        {
            Assert.AreEqual(1, SuggestedAsksRule.For(At("block_5"), Rich(), null, Framework, 1).Count);
            Assert.IsEmpty(SuggestedAsksRule.For(At("block_5"), Rich(), null, Framework, 0), "0: no questions (the row hides)");
            Assert.IsEmpty(SuggestedAsksRule.For(At("block_5"), Rich(), null, Framework, -2));
            Assert.AreEqual(3, SuggestedAsksRule.For(At("block_5"), Rich(), null, Framework, 9).Count, "never more than " + AskOptions.MostQuestions);
        }

        [Test]
        public void APoorPlace_GetsTheFrameworksGenericQuestions_OrTheAppsWhenItListsAny()
        {
            var poor = new POIData { id = "lamp_military" };
            var asks = SuggestedAsksRule.For(At("block_1", "block_1"), poor, null, Framework, 3);
            CollectionAssert.AreEqual(Framework, Words(asks), "the framework's two");
            Assert.IsTrue(asks.All(a => a.Source == SuggestedAsksRule.From.Generic));

            var app = new List<GuideAsk> { Ask("What is this wall made of?") };
            CollectionAssert.AreEqual(new[] { "What is this wall made of?" }, Words(SuggestedAsksRule.For(At(""), poor, app, Framework, 3)),
                "the app's own list replaces the framework's");
            Assert.IsEmpty(SuggestedAsksRule.For(At(""), null, null, null, 3), "nothing known: nothing shown");
        }

        [Test]
        public void OffTheCard_ThePlacesQuestionsLead()
        {
            var main = AskContextRule.Of(new AskContext { Place = "painting", Block = "block_2", Language = "en", Audience = "expert" });
            CollectionAssert.AreEqual(new[] { "What happened in 1755?", "Who lived here?", Framework[0] },
                Words(SuggestedAsksRule.For(main, Rich(), null, Framework, 3)), "no block off the card: the place, then generic");
        }

        [Test]
        public void ACellEmptyForTheVisitor_IsSkipped_AQuestionShowsOnce()
        {
            var pt = AskContextRule.Of(new AskContext
            {
                Screen = AskContextRule.ScreenCard, Block = "block_2", SectionBlocks = new List<string> { "block_1", "block_2" },
                Language = "pt", Audience = "expert",
            });
            CollectionAssert.AreEqual(new[] { "Quando foi construído o palácio?", "O que torna este lugar tão especial?" },
                Words(SuggestedAsksRule.For(pt, Rich(), null, new[] { "O que torna este lugar tão especial?", "" }, 3)),
                "English-only questions are left out in Portuguese; a blank generic too");

            var twice = Rich();
            twice.tour.asks.Insert(0, Ask("When was the palace built?"));
            var asks = SuggestedAsksRule.For(At("block_2"), twice, null, new[] { "When was the palace built?" }, 3);
            Assert.AreEqual(1, asks.Count(a => a.Words == "When was the palace built?"), "the same words once");
        }
    }
}
