using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The UI cues: the rule's gates, patterns and defaults, and the service.
    // The UI cues (App > 1.2.5; the Lab's phone/feedback.js feedback): UiCueRule's gates, patterns and the Lab's six defaults, and
    // UiCueService over the null haptics port and an isolated visitor store (its two switches, one moment, the shipped clips).
    [Category("Services")]
    public class UiCueTests
    {
        private ICardStateStore _storeBefore;
        private IHaptics _hapticsBefore;
        private NullHaptics _haptics;

        [SetUp]
        public void SetUp()
        {
            _storeBefore = DeviceStateStore.Current;
            _hapticsBefore = UiCueService.Haptics;
            DeviceStateStore.Current = new MemoryCardStateStore();
            UiCueService.Haptics = _haptics = new NullHaptics();
        }

        [TearDown]
        public void TearDown()
        {
            DeviceStateStore.Current = _storeBefore;
            UiCueService.Apply(null);
            UiCueService.Haptics = _hapticsBefore;
        }

        private static UiCueSettings Loud() => new UiCueSettings { sound = true, haptics = true, volume = 0.5f };

        [Test]
        public void TheDefaults_AreTheLabsSix_InTheEditorsOrder_QuietByDefault()
        {
            var s = new UiCueSettings();
            CollectionAssert.AreEqual(UiCueRule.Ids, s.cues.Select(c => c.id), "tap, open, found, collect, wrong, page");
            Assert.IsFalse(s.sound, "sounds are off until the author turns them on (quiet by default)");
            Assert.IsTrue(s.haptics, "haptics on");
            Assert.AreEqual("none", UiCueRule.Find(s, UiCueRule.SoftOops).hap, "Soft oops never buzzes");
            Assert.AreEqual("hmm", UiCueRule.Find(s, UiCueRule.SoftOops).snd, "...it says hmm");
            Assert.AreEqual(("selection", "tick", 0.6f), (UiCueRule.Find(s, UiCueRule.Tap).hap, UiCueRule.Find(s, UiCueRule.Tap).snd, UiCueRule.Find(s, UiCueRule.Tap).vol));
            Assert.AreEqual("reward", UiCueRule.Find(s, UiCueRule.Reward).hap, "Reward: success twice");
        }

        [Test]
        public void Sound_NeedsTheAppsSounds_TheVisitorsSounds_TheCueOn_AndAVolume()
        {
            var s = Loud();
            var play = UiCueRule.Decide(s, UiCueRule.Open, true, true);
            Assert.AreEqual("open", play.Sound);
            Assert.AreEqual(0.5f * 1f, play.Volume, 1e-5f, "the cues' volume x its own");
            Assert.AreEqual("", UiCueRule.Decide(s, UiCueRule.Open, false, true).Sound, "the visitor's Sounds off");
            s.sound = false;
            Assert.AreEqual("", UiCueRule.Decide(s, UiCueRule.Open, true, true).Sound, "the app's Sounds off");
            s.sound = true;
            UiCueRule.Find(s, UiCueRule.Open).vol = 0f;
            Assert.AreEqual("", UiCueRule.Decide(s, UiCueRule.Open, true, true).Sound, "volume 0 plays no sound");
            Assert.AreEqual(HapticKind.Light, UiCueRule.Decide(s, UiCueRule.Open, true, true).Haptic, "...but its haptic still plays");
            UiCueRule.Find(s, UiCueRule.Open).on = false;
            Assert.IsTrue(UiCueRule.Decide(s, UiCueRule.Open, true, true).Silent, "a cue Off plays nothing");
        }

        [Test]
        public void Haptic_NeedsTheAppsHaptics_TheVisitorsVibration_AndAPattern_AtTheStrength()
        {
            var s = Loud();
            var found = UiCueRule.Decide(s, UiCueRule.Found, true, true);
            Assert.AreEqual(HapticKind.Success, found.Haptic);
            Assert.AreEqual(1f, found.Level, "Medium: the patterns as written");
            Assert.AreEqual(HapticKind.None, UiCueRule.Decide(s, UiCueRule.Found, true, false).Haptic, "the visitor's Vibration off");
            Assert.AreEqual("found", UiCueRule.Decide(s, UiCueRule.Found, true, false).Sound, "...the sound still plays: the switches are separate");
            Assert.AreEqual(HapticKind.None, UiCueRule.Decide(s, UiCueRule.SoftOops, true, true).Haptic, "Soft oops has no haptic");
            s.haptics_strength = "strong";
            Assert.AreEqual(1.5f, UiCueRule.Decide(s, UiCueRule.Found, true, true).Level, "Strong x1.5");
            CollectionAssert.AreEqual(new[] { 21, 90, 33 }, UiCueRule.PatternMs(HapticKind.Success, 1.5f), "the Lab's 14 . 60 . 22 at x1.5");
            Assert.AreEqual("5 ms", UiCueRule.PatternLine(HapticKind.Selection, 0.6f), "8 ms soft");
            s.haptics = false;
            Assert.AreEqual(HapticKind.None, UiCueRule.Decide(s, UiCueRule.Found, true, true).Haptic, "the app's Haptics off");
        }

        [Test]
        public void Service_PlaysTheHapticThroughThePort_KeepsTheVisitorsSwitches_AndOnePressIsOneMoment()
        {
            UiCueService.Apply(Loud());
            Assert.IsTrue(UiCueService.SoundsOn && UiCueService.VibrationOn, "both switches on for a new visitor");
            var played = UiCueService.Play(UiCueRule.Reward);
            Assert.AreEqual(HapticKind.Reward, played.Haptic);
            Assert.AreEqual(1, _haptics.Played.Count, "one haptic sent to the port");
            Assert.AreEqual((HapticKind.Reward, 1f), _haptics.Played[0]);
            Assert.AreEqual(default(UiCuePlay).Cue, UiCueService.Play(UiCueRule.Reward).Cue, "the same cue again at once is the same moment: nothing");
            Assert.AreEqual(1, _haptics.Played.Count, "...no second buzz");

            UiCueService.VibrationOn = false;
            Assert.IsTrue(DeviceStateStore.Current.TryGet(UiCueService.VibrationKey, out var v) && v == "off", "kept in the visitor's store");
            Assert.AreEqual(HapticKind.None, UiCueService.Play(UiCueRule.Found).Haptic, "Vibration off: no haptic");
            Assert.AreEqual("found", UiCueService.Last.Sound, "...the sound is decided all the same");
            UiCueService.SoundsOn = false;
            Assert.AreEqual("", UiCueService.Play(UiCueRule.Open).Sound, "Sounds off: no sound");
        }

        [Test]
        public void EveryDefaultSound_HasItsClip()
        {
            foreach (var cue in new UiCueSettings().cues)
            {
                var clip = UiCueService.ClipOf(cue.snd);
                Assert.IsNotNull(clip, cue.id + ": Resources/" + UiCueService.ResourcesFolder + cue.snd);
                Assert.Greater(clip.length, 0f, cue.id + ": a sound with a length");
                Assert.Less(clip.length, 2f, cue.id + ": a short cue, not a song");
            }
        }
    }
}
