using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Media;
using TileStories.Wall;
using TileStories.Services;

namespace TileStories.Tests
{
    // The place's audio as the app builds it.
    // Média's REAL audio player over the card object's ONE AudioSource, the lamp's narration (its audio record) played through Unity's engine from its item page. It asserts what the engine reports after a tap, never waits.
    [Category("Card")]
    public class PoiCardRealAudioTests : SearchSceneFixture
    {
        private static IEnumerator Tap(VisualElement e)
        {
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
        }

        [UnityTest]
        public IEnumerator TheWallsOwnCard_PlaysTheRealClipThroughItsOneAudioSource_PausesSeeksAndChangesSpeed()
        {
            Assert.IsInstanceOf<MediaAudioService>(Card.Audio, "the app's audio owner");
            var source = Card.GetComponent<AudioSource>();
            Assert.IsNotNull(source, "the card object holds the audio source");
            Assert.IsFalse(source.playOnAwake, "nothing plays by itself");
            Assert.IsFalse(source.loop);
            Assert.AreEqual(0f, source.spatialBlend, "a narration is not placed in the room");
            Assert.AreEqual(1, Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Count(s => s.GetComponent<PoiCardHost>() != null), "ONE owner of the sound");
            Assert.IsFalse(source.isPlaying);

            SelectionEventBus.Select("lamp");
            yield return CardTestInput.Settle();
            ((IMediaPort)MediaService.Of(Session)).Open(MediaSet.PlacePrefix + "lamp", "m_lamp_3", "poi:lamp");
            yield return CardTestInput.Settle();
            var page = Object.FindFirstObjectByType<AppScreensHost>().PagesLayer.Q("md-item");
            Assert.IsNotNull(page, "the audio's item page");
            var play = page.Q("key-play");
            yield return Tap(play);
            yield return null;
            Assert.AreEqual(MediaAudioState.Playing, Card.Audio.State);
            Assert.IsTrue(source.isPlaying, "Unity's audio engine is playing");
            Assert.IsNotNull(source.clip);
            Assert.AreEqual("guide_castle_en", source.clip.name, "the real narration");
            Assert.AreEqual(164.52f, source.clip.length, 0.1f);
            Assert.AreEqual(1f, source.volume, "full volume");

            Card.Audio.Seek(50f);
            yield return null;
            Assert.AreEqual(50f, source.time, 1f, "the engine's playhead moved to the sought second");

            yield return Tap(play);
            yield return null;
            Assert.AreEqual(MediaAudioState.Paused, Card.Audio.State);
            Assert.IsFalse(source.isPlaying, "paused in the engine too");
            float pausedAt = source.time;
            yield return null;
            yield return null;
            Assert.AreEqual(pausedAt, source.time, 0.05f, "a paused clip's playhead stands still");
            Assert.Greater(pausedAt, 49f, "it kept its place");

            yield return Tap(play);
            yield return null;
            Assert.IsTrue(source.isPlaying, "resumed");
            Assert.Greater(source.time, pausedAt - 0.05f, "from where it was");

            Card.Audio.SetSpeed(1.25f);
            Assert.AreEqual(1.25f, source.pitch, "speed is the source's pitch");

            MediaService.Of(Session).Close();
            AppScreens.Router?.ClosePath();
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
            Assert.IsTrue(source.isPlaying, "the page and the card closed: the sound goes on");
            Assert.IsTrue(MiniProbe.Of(Card).IsShown);

            Card.Audio.Stop();
            yield return null;
            Assert.IsFalse(source.isPlaying, "stopped");
            Assert.AreEqual(0, Card.Media.RefCount("audio/guide_castle_en.mp3"), "and the clip was given back");
        }
    }
}
