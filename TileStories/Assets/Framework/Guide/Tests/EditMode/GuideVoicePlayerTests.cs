// The voice player's head, parts, controls and notice on a manual clock.
// GuideVoicePlayer: the head over a clip and the words alone, every passed word in order, a missing part holding the head, pause/resume, seek, mute keeping time, speed, the 1.5 s notice.
// The voice plays at sound.voice_volume (U-CL-GUIDE-WORLD). A silent ManualAudioOutput and a test-owned clock: no real-time wait.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Guide")]
    public class GuideVoicePlayerTests
    {
        private ManualAudioOutput _output;
        private double _now;
        private GuideVoicePlayer _player;
        private readonly List<int> _lit = new List<int>();
        private readonly List<bool> _notice = new List<bool>();
        private readonly List<AudioClip> _clips = new List<AudioClip>();
        private int _finished;

        private const string Line = "Kings lived here for centuries. Then the earthquake came.";

        [SetUp]
        public void SetUp()
        {
            _output = new ManualAudioOutput();
            _now = 100;
            _player = new GuideVoicePlayer(_output, () => _now);
            _lit.Clear();
            _notice.Clear();
            _finished = 0;
            _player.Word += k => _lit.Add(k);
            _player.NoVoiceChanged += on => _notice.Add(on);
            _player.Finished += () => _finished++;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var c in _clips) Object.DestroyImmediate(c);
            _clips.Clear();
        }

        private AudioClip Clip(float seconds)
        {
            var c = AudioClip.Create("t", Mathf.CeilToInt(seconds * 8000), 1, 8000, false);
            _clips.Add(c);
            return c;
        }

        private static List<float> Halves(int n) => Enumerable.Range(0, n).SelectMany(j => new[] { j * 0.5f, j * 0.5f + 0.5f }).ToList();

        [Test]
        public void AClip_LightsTheWordBeingSaid_EveryPassedWordInOrder_ThenTheRestAtItsEnd()
        {
            _player.Begin(Line, new[] { 9 });
            Assert.AreEqual((true, -1), (_player.Speaking, _player.Head), "precondition: waiting for its part");
            _player.Supply(0, Clip(4.5f), Halves(9));
            Assert.AreEqual((1, true), (_output.PlayCount, _output.IsPlaying), "the part waited for starts at once");
            _output.Time = 0.6f;
            _player.Tick();
            CollectionAssert.AreEqual(new[] { 0, 1 }, _lit, "the second word, the first before it");
            _output.Time = 2.1f;
            _player.Tick();
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, _lit, "a slow frame never skips a word");
            _output.Advance(10f);
            _player.Tick();
            Assert.AreEqual(Enumerable.Range(0, 9).ToArray(), _lit.ToArray(), "every word is said at the end");
            Assert.AreEqual((false, true, 1), (_player.Speaking, _player.Ended, _finished));
        }

        [Test]
        public void APartNotHereYet_HoldsTheHead_ThenGoesOnFromItsFirstWord()
        {
            _player.Begin(Line, new[] { 5, 4 });
            _player.Supply(0, Clip(2.5f), Halves(5));
            _output.Advance(3f);
            _player.Tick();
            Assert.AreEqual((4, true), (_player.Head, _player.Speaking), "the first sentence said, the second not here");
            _player.Tick();
            Assert.AreEqual(1, _output.PlayCount, "nothing plays while it waits");
            _player.Supply(1, Clip(2f), Halves(4));
            Assert.AreEqual(2, _output.PlayCount, "the second sentence starts as it arrives");
            _output.Time = 0.1f;
            _player.Tick();
            Assert.AreEqual(5, _player.Head, "its first word is the line's sixth");
        }

        [Test]
        public void TheWordsAlone_MoveByTheClock_AtTheSpeed_AndRaiseNoVoiceAfter1point5s_Once()
        {
            _player.Begin(Line, new[] { 9 });
            _player.Supply(0, null, ReadAlongRule.TimedTimes(9));
            double word = ReadAlongRule.TimedWordMs(1) / 1000;
            Assert.AreEqual(0, _output.PlayCount, "no clip plays");
            _now += 1.49;
            _player.Tick();
            Assert.AreEqual(0, _notice.Count, "1.49 s: no notice yet");
            Assert.AreEqual((int)(1.49 / word), _player.Head, "170 words a minute");
            _now += 0.02;
            _player.Tick();
            CollectionAssert.AreEqual(new[] { true }, _notice, "1.5 s of the words alone: the notice");
            _player.SetSpeed(2f);
            int at = _player.Head;
            _now += word;
            _player.Tick();
            Assert.AreEqual(at + 2, _player.Head, "at 2x two words pass in one word's time");
            _now += 60;
            _player.Tick();
            Assert.AreEqual((1, 8), (_finished, _lit.Last()));
            CollectionAssert.AreEqual(new[] { true }, _notice, "raised once; it stays while no voice speaks");
            _player.Stop();
            CollectionAssert.AreEqual(new[] { true, false }, _notice, "Stop lowers it");
        }

        [Test]
        public void Muted_IsNoNotice_AndKeepsTheTime()
        {
            _player.SetMuted(true);
            _player.Begin(Line, new[] { 9 });
            _player.Supply(0, null, ReadAlongRule.TimedTimes(9));
            _now += 3;
            _player.Tick();
            Assert.AreEqual(0, _notice.Count, "the visitor's own mute is no missing voice");
            Assert.Greater(_player.Head, 0, "the words still move");
            _player.SetMuted(false);
            _player.Begin(Line, new[] { 9 });
            _player.Supply(0, Clip(4.5f), Halves(9));
            _player.SetMuted(true);
            Assert.AreEqual((0f, true), (_output.Volume, _output.IsPlaying), "a muted clip plays silent, its time goes on");
        }

        [Test]
        public void TheVoice_PlaysAtTheVisitorsVoiceVolume_FollowsAMidClipChange_MuteStaysSilent()
        {
            AppSettings.Service.Set(ServicesSettings.VoiceVolume, "0.5");
            try
            {
                _player.Begin(Line, new[] { 9 });
                _player.Supply(0, Clip(4.5f), Halves(9));
                Assert.AreEqual(0.5f, _output.Volume, 0.0001f, "sound.voice_volume where the voice plays");
                _player.SetMuted(true);
                Assert.AreEqual(0f, _output.Volume, "muted: silent");
                _player.SetMuted(false);
                Assert.AreEqual(0.5f, _output.Volume, 0.0001f, "unmuted: the visitor's volume again");
                AppSettings.Service.Set(ServicesSettings.VoiceVolume, "0.8");
                Assert.AreEqual(0.8f, _output.Volume, 0.0001f, "changed mid-clip: heard at once");
                _player.SetMuted(true);
                AppSettings.Service.Set(ServicesSettings.VoiceVolume, "0.3");
                Assert.AreEqual(0f, _output.Volume, "muted: a change keeps it silent");
            }
            finally { AppSettings.Service.Set(ServicesSettings.VoiceVolume, ""); }
        }

        [Test]
        public void Pause_HoldsTheWord_Resume_SaysItAgainFromItsStart()
        {
            _player.Begin(Line, new[] { 9 });
            _player.Supply(0, Clip(4.5f), Halves(9));
            _output.Time = 1.7f;
            _player.Tick();
            Assert.AreEqual(3, _player.Head, "precondition: inside the fourth word");
            _player.Pause();
            Assert.IsFalse(_output.IsPlaying);
            _output.Time = 3f;
            _player.Tick();
            Assert.AreEqual(3, _player.Head, "paused: the head holds");
            _player.Resume();
            Assert.AreEqual((true, 1.5f), (_output.IsPlaying, _output.Time), "from the start of the word it held");
        }

        [Test]
        public void SeekTo_AWord_AndBySeconds_OverThePartsHere()
        {
            _player.Begin(Line, new[] { 5, 4 });
            _player.Supply(0, Clip(2.5f), Halves(5));
            _player.Supply(1, Clip(2f), Halves(4));
            Assert.IsTrue(_player.SeekTo(6));
            Assert.AreEqual((1, 0.5f), (_player.PartOffset == 5 ? 1 : 0, _output.Time), "word 7 = the second sentence's second word");
            _player.Tick();
            Assert.AreEqual(6, _player.Head);
            _player.SeekBy(-10);
            Assert.AreEqual((0, 0f), (_player.PartOffset, _output.Time), "-10 s: clamped to the line's start");
            _player.Tick();
            _player.SeekBy(3.2);
            Assert.AreEqual((5, 0.5f), (_player.PartOffset, _output.Time), "+3.2 s: 0.7 s into the second sentence, its second word");
            Assert.IsFalse(new GuideVoicePlayer(_output, () => _now).SeekTo(0), "nothing begun: no seek");
        }
    }
}
