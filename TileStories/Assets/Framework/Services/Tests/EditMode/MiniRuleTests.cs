using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // MiniRule: which face the Mini wears, when row 2 and the picture box show, what X does, where it stands (the Lab's mini-player.js).
    [Category("Services")]
    public class MiniRuleTests
    {
        [Test]
        public void TheGuideFaceWinsWhileItSpeaks_ElseTheCardsWhenItWantsTheMini()
        {
            Assert.AreEqual(MiniFace.Guide, MiniRule.Face(true, true));
            Assert.AreEqual(MiniFace.Guide, MiniRule.Face(true, false));
            Assert.AreEqual(MiniFace.Card, MiniRule.Face(false, true));
            Assert.AreEqual(MiniFace.None, MiniRule.Face(false, false));
        }

        [Test]
        public void TheCaptionRow_OnlyWhileTheGuideSpeaksWithCaptionsOnAndWords()
        {
            Assert.IsTrue(MiniRule.CaptionShows(true, true, "A sentence."));
            Assert.IsFalse(MiniRule.CaptionShows(false, true, "A sentence."));
            Assert.IsFalse(MiniRule.CaptionShows(true, false, "A sentence."));
            Assert.IsFalse(MiniRule.CaptionShows(true, true, ""));
        }

        [Test]
        public void TheCloseButtonAsks_OnlyWhileTheGuideSpeaksAndStopIsAskFirst()
        {
            Assert.IsTrue(MiniRule.CloseAsks(true, MiniRule.StopAsk));
            Assert.IsTrue(MiniRule.CloseAsks(true, null), "an unset Stop is the default: Ask first");
            Assert.IsFalse(MiniRule.CloseAsks(true, MiniRule.StopToast));
            Assert.IsFalse(MiniRule.CloseAsks(false, MiniRule.StopAsk), "a silent guide: X closes at once");
        }

        [Test]
        public void ThePauseAndThePictureBox_ShowWhenTheGuideSpeaks_TheStopButtonOnlyWithItsControls()
        {
            Assert.IsTrue(MiniRule.PauseShown(true));
            Assert.IsFalse(MiniRule.PauseShown(false));
            Assert.IsTrue(MiniRule.ImageBoxShows(true, true));
            Assert.IsFalse(MiniRule.ImageBoxShows(true, false), "a step with no picture shows no box");
            Assert.IsFalse(MiniRule.ImageBoxShows(false, true));
            Assert.IsTrue(MiniRule.StopButtonShown(MiniRule.ControlsPauseStop, true));
            Assert.IsFalse(MiniRule.StopButtonShown(MiniRule.ControlsPause, true));
            Assert.IsFalse(MiniRule.StopButtonShown(MiniRule.ControlsPauseStop, false));
        }

        [Test]
        public void ThePlace_ReplacesTheBarByDefault_AboveOnlyOffTheWall()
        {
            Assert.IsTrue(MiniRule.ReplacesBar("bar", false));
            Assert.IsFalse(MiniRule.ReplacesBar("above", false));
            Assert.IsTrue(MiniRule.ReplacesBar("above", true), "on the wall it always takes the bar's place");
        }
    }
}
