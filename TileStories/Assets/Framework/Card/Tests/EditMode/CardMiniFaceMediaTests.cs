using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Mini's Media face (MD-287, 389, 573): what an item page left playing shows in the card's one Mini -- the cover with the kind's
    // mark, the title, «2 of 3 · 1:28», play/pause, Up back to the page, the chapter marks at the foot; it wants the Mini only while the
    // coordinator says the Media sound shows (no page, no card: MiniPlayerRule.MediaShows) and something is held; back to the held item
    // needs a line.
    [Category("Card")]
    [Category("Media")]
    public class CardMiniFaceMediaTests
    {
        private WordTable _before;
        private GameObject _host;
        private MediaService _media;

        private sealed class Audio : ICardAudio
        {
            public CardAudioState State { get; set; } = CardAudioState.Playing;
            public AudioTrack Current { get; set; }
            public float Position { get; set; }
            public float Length { get; set; }
            public float Speed => 1f;
            public IReadOnlyList<AudioTrack> Queue { get; } = Array.Empty<AudioTrack>();
            public event Action Changed { add { } remove { } }
            public bool IsCurrent(AudioTrack track) => Current != null && Current.SameAudio(track);
            public bool IsQueued(AudioTrack track) => false;
            public void Toggle(AudioTrack track) { }
            public void Pause() { }
            public void Resume() { }
            public void Seek(float seconds) { }
            public void SetSpeed(float speed) { }
            public void UpdateTitle(AudioTrack track) { }
            public void Stop() => State = CardAudioState.Idle;
        }

        [SetUp]
        public void SetUp()
        {
            _before = AppWords.Table;
            AppWords.Use(new WordTable(null, WordFileSet.Load().Read()));
            _host = new GameObject("MiniFaceMediaTests");
            _media = _host.AddComponent<MediaService>();
        }

        [TearDown]
        public void TearDown()
        {
            AppWords.Use(_before);
            UnityEngine.Object.DestroyImmediate(_host);
        }

        private static MediaRecord Record() => new()
        {
            id = "m_audio", kind = MediaRecordKinds.Audio, file = "audio/a.mp3", name = "The Palace Yard",
            chapters = new List<MediaChapter> { new() { at = 0 }, new() { at = 30 }, new() { at = 60 } },
        };

        private (CardMiniFace Face, TsMini Mini, Audio Audio) Built()
        {
            var record = Record();
            var audio = new Audio { Current = new AudioTrack(ItemPlayback.PoiOf(record), record.file, record.name, true), Position = 88f, Length = 120f };
            var face = new CardMiniFace(audio) { Media = () => _media };
            var mini = new TsMini();
            face.Bind(mini);
            _media.Hold(new MediaService.Held { Record = record, Line = new MediaLineState { Address = "media:place:painting/m:m_audio", Item = "m_audio" }, Index = 1, Count = 3 });
            return (face, mini, audio);
        }

        [Test]
        public void ItWantsTheMiniOnlyWhileTheMediaSoundShows_AndSomethingIsHeld()
        {
            var (face, _, _) = Built();
            Assert.IsFalse(face.Wants, "a page or a card open: no Mini (MD-491)");
            face.MediaVisible = true;
            Assert.IsTrue(face.Wants && face.MediaShown);
            _media.Hold(null);
            Assert.IsFalse(face.Wants, "nothing held: nothing to show");
            Assert.IsTrue(MiniPlayerRule.MediaShows(true, false, false));
            Assert.IsFalse(MiniPlayerRule.MediaShows(true, true, false), "the page open: the page shows it");
            Assert.IsFalse(MiniPlayerRule.MediaShows(true, false, true), "a card open: it plays on under it with no Mini (Q13)");
        }

        [Test]
        public void ItShowsTheCoverMarkTitleLine_PlayPauseUp_AndTheChapterMarks()
        {
            var (face, mini, _) = Built();
            face.MediaVisible = true;
            face.Tick(mini);
            Assert.AreEqual("The Palace Yard", mini.TitleLabel.text);
            Assert.AreEqual("2 of 3 \u00b7 1:28", mini.SubLabel.text, "its place in the list, then the time (MiniPlayerRule.MediaLine)");
            Assert.AreEqual(DisplayStyle.Flex, mini.Pic.style.display.value, "the cover shows, even with no picture (the kind's mark on it)");
            Assert.AreEqual("headphones", mini.Pic.Q<TsIcon>("mini-mark").Key, "an audio wears the headphones");
            var play = mini.Controls.Q<TsIconButton>(CardMiniFace.AudioButtonName);
            Assert.AreEqual("pause", play.Icon, "playing: pause, Selected");
            Assert.IsTrue(play.Checked, "md-24: Selected in the Checked form (MD-607)");
            Assert.AreEqual("up", mini.EndButton.Icon, "Up brings the page back");
            Assert.AreEqual(DisplayStyle.Flex, mini.EndButton.style.display.value);
            Assert.AreEqual(DisplayStyle.Flex, mini.Foot.style.display.value, "the time bar at the foot");
            Assert.IsNotNull(mini.Foot.Q<TsSegmentBar>("mini-bar"));
            Assert.AreEqual("1:28", MiniPlayerRule.MediaLine(0, 1, 88f, "{0} of {1}"), "an item alone: only the time");
        }

        [Test]
        public void BackToTheHeldItem_NeedsItsLine()
        {
            Assert.IsFalse(_media.ReturnToHeld(), "nothing held");
            _media.Hold(new MediaService.Held { Record = Record(), Line = new MediaLineState() });
            Assert.IsFalse(_media.ReturnToHeld(), "a held item with no line has nowhere to go back to");
        }
    }
}
