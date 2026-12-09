using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // GuideMiniRule: the caption row is the sentence being said; the capsule's ring is the tour's progress.
    [Category("Guide")]
    public class GuideMiniRuleTests
    {
        private static readonly string[] Words = { "The", "palace", "stood", "here.", "It", "burned", "(", "in", "1755.\"", "Today", "a", "square" };

        [Test]
        public void TheSentence_RunsFromItsFirstWordToTheWordThatEndsIt()
        {
            Assert.AreEqual("The palace stood here.", GuideMiniRule.Sentence(Words, 1));
            Assert.AreEqual("The palace stood here.", GuideMiniRule.Sentence(Words, 3));
            Assert.AreEqual("It burned ( in 1755.\"", GuideMiniRule.Sentence(Words, 4));
            Assert.AreEqual("Today a square", GuideMiniRule.Sentence(Words, 11), "the last sentence runs to the end");
        }

        [Test]
        public void TheSentence_ClampsTheHeadAndReadsNothingFromNothing()
        {
            Assert.AreEqual("The palace stood here.", GuideMiniRule.Sentence(Words, -1));
            Assert.AreEqual("Today a square", GuideMiniRule.Sentence(Words, 99));
            Assert.AreEqual("", GuideMiniRule.Sentence(null, 0));
            Assert.AreEqual("", GuideMiniRule.Sentence(new string[0], 0));
        }


        [TestCase("really?", true)]
        [TestCase("wow!", true)]
        [TestCase("so…", true)]
        [TestCase("said.”", true)]
        [TestCase("comma,", false)]
        [TestCase("", false)]
        public void TheEnds(string word, bool ends) => Assert.AreEqual(ends, GuideMiniRule.Ends(word));

        [Test]
        public void TheRing_IsStepsReachedOverSteps_NeverOverTheFullCircle()
        {
            Assert.AreEqual(0f, GuideMiniRule.Progress(0, 0));
            Assert.AreEqual(0.25f, GuideMiniRule.Progress(0, 4), 0.0001f);
            Assert.AreEqual(1f, GuideMiniRule.Progress(3, 4), 0.0001f);
            Assert.AreEqual(1f, GuideMiniRule.Progress(9, 4), 0.0001f);
        }
    
        // The card's guide strip (WP-123): the same sentence, the word being said underlined, a word's own '<' never opening a tag
        [Test]
        public void TheStripLine_IsTheSentence_WithTheWordBeingSaidUnderlined()
        {
            var w = new List<string> { "One.", "The", "royal", "palace.", "Next" };
            Assert.AreEqual("The <u>royal</u> palace.", GuideMiniRule.Marked(w, 2));
            Assert.AreEqual("<u>One.</u>", GuideMiniRule.Marked(w, 0));
            Assert.AreEqual("", GuideMiniRule.Marked(new List<string>(), 0));
            StringAssert.DoesNotContain("<b>", GuideMiniRule.Marked(new List<string> { "a<b>c" }, 0).Replace("<noparse><</noparse>", ""));
        }

        [Test]
        public void TheStrip_ShowsOnlyWhileTheGuideSpeaks_OverTheCardOnTheScreen()
        {
            Assert.IsTrue(GuideMiniRule.StripShows(true, true));
            Assert.IsFalse(GuideMiniRule.StripShows(false, true));
            Assert.IsFalse(GuideMiniRule.StripShows(true, false));
        }

        // The voice wave: low and still while paused, a fixed pattern under Reduce motion, moving while it speaks
        [Test]
        public void TheWave_StillWhilePaused_MovesWhileSpeaking()
        {
            Assert.AreEqual(TsVoiceWave.Share(0, false, false, 0f), TsVoiceWave.Share(4, false, false, 3f));
            Assert.AreEqual(TsVoiceWave.Share(4, true, true, 0f), TsVoiceWave.Share(4, true, true, 5f), "Reduce motion: still");
            Assert.AreNotEqual(TsVoiceWave.Share(4, true, false, 0f), TsVoiceWave.Share(4, true, false, 0.3f), "speaking: it moves");
            for (int i = 0; i < TsVoiceWave.Bars; i++) Assert.That(TsVoiceWave.Share(i, true, false, i * 0.7f), Is.InRange(0f, 1f));
        }

        [Test]
        public void TheOptions_ClockAndSpeedWords()
        {
            Assert.AreEqual("0:02", GuideOptionsSheet.Clock(2.2));
            Assert.AreEqual("1:22", GuideOptionsSheet.Clock(82));
            Assert.AreEqual("1x", GuideOptionsSheet.SpeedWords(1f));
            Assert.AreEqual("1.5x", GuideOptionsSheet.SpeedWords(1.5f));
            Assert.AreEqual("0.75x", GuideOptionsSheet.SpeedWords(0.75f));
        }
}
}
