using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // PlaybackRule (MD-27, 364): one playback at a time over N players; only what just started wins, the
    // first video on a tie; every other player still playing pauses; nothing pauses what is already quiet. The card's two-player form
    // keeps its seven cases.
    [Category("Media")]
    public class PlaybackRuleTests
    {
        private static PlaybackRule.Player P(bool was, bool now, bool video = false) => new PlaybackRule.Player(was, now, video);
        private static PlaybackRule.Player V(bool was, bool now) => new PlaybackRule.Player(was, now, false, true);

        [Test]
        public void TheCardsTwoPlayers_OnlyWhatJustStartedWins_TheVideoOnATie_AndNothingPausesWhatIsAlreadyQuiet()
        {
            Assert.AreEqual(PlaybackRule.Step.PauseAudio, PlaybackRule.Decide(true, true, false, true), "a video starts over playing audio");
            Assert.AreEqual(PlaybackRule.Step.PauseVideo, PlaybackRule.Decide(false, true, true, true), "audio starts over a playing video");
            Assert.AreEqual(PlaybackRule.Step.PauseAudio, PlaybackRule.Decide(false, true, false, true), "both in one step: the video wins");
            Assert.AreEqual(PlaybackRule.Step.None, PlaybackRule.Decide(false, false, false, true), "a video alone");
            Assert.AreEqual(PlaybackRule.Step.None, PlaybackRule.Decide(false, true, false, false), "audio alone");
            Assert.AreEqual(PlaybackRule.Step.None, PlaybackRule.Decide(true, true, true, true), "nothing new started: nothing decided");
            Assert.AreEqual(PlaybackRule.Step.None, PlaybackRule.Decide(true, false, false, true), "the audio stopped as the video started: nothing to pause");
        }

        [Test]
        public void ThreePlayers_TheOneThatStarted_PausesEveryOtherThatPlays()
        {
            var players = new List<PlaybackRule.Player> { P(true, true), P(false, true), P(true, true, true) };
            CollectionAssert.AreEqual(new[] { 0, 2 }, PlaybackRule.Pause(players), "the second started: the audio and the video both pause");
            Assert.AreEqual(1, PlaybackRule.Winner(players));
        }

        [Test]
        public void OnlyWhatStartedWins_TheFirstVideoOnATie_AndQuietOnesAreLeftAlone()
        {
            Assert.IsEmpty(PlaybackRule.Pause(new[] { P(true, true), P(true, true, true) }), "nothing started: nothing paused, even two playing");
            CollectionAssert.AreEqual(new[] { 0, 2 }, PlaybackRule.Pause(new[] { P(false, true), P(false, true, true), P(false, true, true) }),
                "three start together: the first video wins");
            CollectionAssert.AreEqual(new[] { 1 }, PlaybackRule.Pause(new[] { P(false, true), P(false, true), P(false, false, true) }),
                "two audios start, no video: the first wins; a quiet video is not paused");
            Assert.IsEmpty(PlaybackRule.Pause(new List<PlaybackRule.Player>()));
        }

        // U-MD6a (MD-506, 527): the Guide's voice is one more player: when it starts it wins over any media, even a video starting in the
        // same step; media the visitor starts while it talks wins over it; when it ends with nothing playing, only what it paused resumes
        [Test]
        public void TheVoice_WinsWhenItStarts_TheVisitorWinsOverIt_AndOnlyWhatItPausedResumes()
        {
            CollectionAssert.AreEqual(new[] { 0 }, PlaybackRule.Pause(new[] { P(true, true, true), V(false, true) }), "the voice starts: the video pauses");
            Assert.AreEqual(1, PlaybackRule.Winner(new[] { P(false, true, true), V(false, true) }), "a video and the voice in one step: the voice");
            CollectionAssert.AreEqual(new[] { 1 }, PlaybackRule.Pause(new[] { P(false, true, true), V(true, true) }), "the visitor starts the video: the voice pauses");

            CollectionAssert.AreEqual(new[] { 0 }, PlaybackRule.ResumeAfterVoice(new[] { P(false, false, true), P(false, false), V(true, false) }, new[] { 0 }),
                "the voice ended: only the video it paused resumes");
            Assert.IsEmpty(PlaybackRule.ResumeAfterVoice(new[] { P(false, false, true), P(false, true), V(true, false) }, new[] { 0 }), "something plays: nothing resumes");
            Assert.IsEmpty(PlaybackRule.ResumeAfterVoice(new[] { P(false, false, true), V(false, false) }, new[] { 0 }), "no voice ended now");
            Assert.IsEmpty(PlaybackRule.ResumeAfterVoice(new[] { P(false, false, true), V(true, false) }, new int[0]), "it paused nothing");
        }
    }
}
