using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    // AskContextRule (DC-21, DC-46, DC-67): the screen -> a sound context; the panel's first line "You're reading / looking at ...".
    [Category("Guide")]
    public class AskContextRuleTests
    {
        private static AskContext OnTheCard() => new AskContext
        {
            Screen = AskContextRule.ScreenCard, Stop = "half", Place = "painting", PlaceName = "Ribeira Palace",
            Section = "about", SectionName = "About", SectionBlocks = new List<string> { "block_1", "block_2" },
            Block = "block_2", BlockKind = "quick_facts", BlockTitle = "Quick facts", Language = "en", Audience = "expert",
            Here = "poi:painting/s:about/b:block_2",
        };

        [Test]
        public void OffTheCard_NothingOfACardIsKept_ThePlaceAndTheVisitorAre()
        {
            var c = OnTheCard();
            c.Screen = AskContextRule.ScreenMain;
            c.Media = "m1";
            c.MediaCaption = "The square in 1662";
            c = AskContextRule.Of(c);
            Assert.AreEqual("", c.Stop);
            Assert.AreEqual("", c.Section);
            Assert.AreEqual("", c.Block);
            Assert.AreEqual("", c.Media);
            Assert.IsEmpty(c.SectionBlocks);
            Assert.AreEqual("", c.Here, "off the card nothing is in view (DC-215)");
            Assert.AreEqual("painting", c.Place, "the place stays (the Mini's place)");
            Assert.AreEqual("en", c.Language);
            Assert.IsFalse(AskContextRule.HasLine(c), "no context line off the card");
            Assert.AreEqual(("", ""), AskContextRule.Line(c));
        }

        [Test]
        public void OnTheCard_HereIsThePathOfWhatIsInView()
        {
            Assert.AreEqual("poi:painting/s:about/b:block_2", AskContextRule.Of(OnTheCard()).Here);
        }

        [Test]
        public void AMediaNeedsItsBlock_AStepNeedsATour()
        {
            var c = OnTheCard();
            c.Block = "";
            c.Media = "m1";
            c.TourStep = "s1";
            c = AskContextRule.Of(c);
            Assert.AreEqual("", c.Media, "no block in view: no media");
            Assert.AreEqual("", c.TourStep, "no tour: no step");
            c = OnTheCard();
            c.TourOn = true;
            c.TourStep = "s1";
            Assert.AreEqual("s1", AskContextRule.Of(c).TourStep);
            Assert.IsNotNull(AskContextRule.Of(null), "nothing known: the main screen's empty context");
            Assert.AreEqual(AskContextRule.ScreenMain, AskContextRule.Of(null).Screen);
        }

        [Test]
        public void TheLine_ReadsTheSectionAndTheBlock_OnceEach()
        {
            var line = AskContextRule.Line(AskContextRule.Of(OnTheCard()));
            Assert.AreEqual(AskContextRule.ReadingKey, line.EyebrowKey, "a text block is read");
            Assert.AreEqual("About · Quick facts", line.Words);

            var same = OnTheCard();
            same.BlockTitle = "About";
            Assert.AreEqual("About", AskContextRule.Line(same).Words, "a title equal to its section's name is said once");

            var section = OnTheCard();
            section.Block = section.BlockTitle = "";
            Assert.AreEqual("About", AskContextRule.Line(AskContextRule.Of(section)).Words, "only a section in view");
        }

        [Test]
        public void APictureOrTheMediaSection_IsLookedAt_ItsCaptionNamesIt()
        {
            var c = OnTheCard();
            c.Section = AskContextRule.MediaSection;
            c.SectionName = "Gallery";
            c.BlockTitle = "Gallery";
            Assert.IsTrue(AskContextRule.Looking(c));
            Assert.AreEqual(AskContextRule.LookingKey, AskContextRule.Line(c).EyebrowKey);
            c.Media = "m1";
            c.MediaCaption = "The square in 1662";
            Assert.AreEqual("Gallery · The square in 1662", AskContextRule.Line(AskContextRule.Of(c)).Words, "the picture's caption over the block's title");

            var reading = OnTheCard();
            Assert.IsFalse(AskContextRule.Looking(reading));
        }
    }
}
