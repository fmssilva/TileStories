using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TileStories.Card;
using TileStories.DevTools;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // MediaPlayback (MD-27, 311, 506, 527, 556): the app's one playback loop, plain C#. Two players: the one that starts pauses the other (a
    // video wins a tie); the Guide's voice pauses what plays and resumes only what it paused; a released player is let go mid-play; a host
    // with no MediaService builds its own; the card's real audio and video owners are players (a header's muted loop never plays); the loop
    // holds no Unity object.
    [Category("Media")]
    public class MediaPlaybackTests
    {
        private sealed class FakePlayer : IMediaPlayer
        {
            public bool Playing { get; private set; }
            public bool IsVideo { get; }
            public bool IsVoice { get; }
            public int Pauses { get; private set; }
            public event Action Changed;
            public FakePlayer(bool video, bool voice = false) { IsVideo = video; IsVoice = voice; }
            public void Start() { Playing = true; Changed?.Invoke(); }
            public void Stop() { Playing = false; Changed?.Invoke(); }
            public void Tick() => Changed?.Invoke();
            public void Pause() { if (!Playing) return; Pauses++; Playing = false; Changed?.Invoke(); }
            public void Resume() => Start();
        }

        [Test]
        public void TwoPlayers_TheOneThatStartsPausesTheOther_AndTicksDecideNothing()
        {
            var playback = new MediaPlayback();
            var audio = new FakePlayer(false);
            var video = new FakePlayer(true);
            playback.Play(audio);
            playback.Play(video);
            int changes = 0;
            playback.Changed += () => changes++;
            audio.Start();
            Assert.AreSame(audio, playback.Playing);
            video.Start();
            Assert.AreEqual((false, true), (audio.Playing, video.Playing), "the video started: the audio paused");
            audio.Start();
            Assert.AreEqual((true, false), (audio.Playing, video.Playing), "the audio started again: the video paused");
            int before = changes;
            audio.Tick();
            Assert.AreEqual(before, changes, "a progress tick moves nothing: no change raised");
            playback.Dispose();
            Assert.Greater(changes, 0);
        }

        [Test]
        public void TheGuidesVoice_PausesWhatPlays_AndResumesOnlyWhatItPaused()
        {
            var playback = new MediaPlayback();
            var video = new FakePlayer(true);
            var audio = new FakePlayer(false);
            var voice = new FakePlayer(false, true);
            playback.Play(video);
            playback.Play(audio);
            playback.Play(voice);
            video.Start();
            voice.Start();
            Assert.AreEqual((false, true), (video.Playing, voice.Playing), "the voice starts: the video pauses");
            voice.Stop();
            Assert.IsTrue(video.Playing, "the voice ended: what it paused plays again");
            video.Pause();
            voice.Start();
            voice.Stop();
            Assert.IsFalse(video.Playing, "what the visitor paused himself never resumes");
            Assert.IsFalse(audio.Playing);
        }

        [Test]
        public void AReleasedPlayer_IsLetGoMidPlay_AndAHostWithNoMediaServiceBuildsItsOwn()
        {
            // - no GameObject, no session: the card's gallery harness case
            var playback = new MediaPlayback();
            var audio = new FakePlayer(false);
            var video = new FakePlayer(true);
            playback.Play(audio);
            playback.Play(video);
            audio.Start();
            playback.Release(audio);
            video.Start();
            Assert.AreEqual((true, true), (audio.Playing, video.Playing), "released while playing: never paused by the loop again");
            Assert.AreEqual(0, audio.Pauses);
            Assert.AreSame(video, playback.Playing);
            playback.Release(new FakePlayer(false));
            playback.Play(null);
        }

        [Test]
        public void TheCardsOwners_ArePlayers_AndAHeadersMutedLoopNeverPlays()
        {
            var media = new CardGalleryMedia();
            var videoOut = new ManualVideoOutput();
            var video = new CardVideoService(videoOut, () => media);
            var audioOut = new ManualAudioOutput();
            var audio = new CardAudioService(audioOut, () => media, () => 0f, () => false);
            var playback = new MediaPlayback();
            playback.Play(audio);
            playback.Play(video);
            try
            {
                Assert.AreEqual((false, true), (((IMediaPlayer)audio).IsVideo, ((IMediaPlayer)video).IsVideo));
                audio.Toggle(new AudioTrack("poi_1", "short.mp3", "Guide"));
                Assert.AreSame(audio, playback.Playing);
                video.PlayLoop(new VideoTrack("poi_1", "long.mp4", ""));
                Assert.IsFalse(((IMediaPlayer)video).Playing, "a muted loop is never Playing");
                Assert.AreEqual(CardAudioState.Playing, audio.State, "the loop paused nothing");
                video.Toggle(new VideoTrack("poi_1", "short.mp4", "Film"));
                Assert.AreEqual(CardAudioState.Paused, audio.State, "the visitor's video paused the audio through the one loop");
                Assert.AreSame(video, playback.Playing);
            }
            finally
            {
                playback.Dispose();
                video.CardClosed();
                audio.Stop();
                videoOut.Release();
            }
        }

        [Test]
        public void TheLoop_HoldsNoUnityObject()
        {
            Assert.IsFalse(typeof(UnityEngine.Object).IsAssignableFrom(typeof(MediaPlayback)));
            var fields = typeof(MediaPlayback).GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.IsEmpty(fields.Where(f => f.FieldType.Namespace != null && f.FieldType.Namespace.StartsWith("UnityEngine")).Select(f => f.Name));
        }
    }
}
