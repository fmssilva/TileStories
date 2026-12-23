using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The UI cues: the rule's gates, patterns and defaults, and the service.
    // The UI cues (App > 1.4; the Lab's phone/feedback.js feedback): UiCueRule's gates, patterns and the Lab's six defaults, and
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
            UiCueService.ResetStaticState();
            UiCueService.Haptics = _hapticsBefore;
        }

        private static UiCueSettings Loud() => new UiCueSettings { sound = true, haptics = true, volume = 0.5f };

        [Test]
        public void TheDefaults_AreTheLabsSixAndTheTwoSnapCues_InTheEditorsOrder_QuietByDefault()
        {
            var s = new UiCueSettings();
            CollectionAssert.AreEqual(UiCueRule.Ids, s.cues.Select(c => c.id), "tap, select, open, found, collect, wrong, page, snapped, snap_hint");
            Assert.IsFalse(s.sound, "sounds are off until the author turns them on (quiet by default)");
            Assert.IsTrue(s.haptics, "haptics on");
            Assert.AreEqual("none", UiCueRule.Find(s, UiCueRule.SoftOops).hap, "Soft oops never buzzes");
            Assert.AreEqual("hmm", UiCueRule.Find(s, UiCueRule.SoftOops).snd, "...it says hmm");
            Assert.AreEqual(("selection", "tick", 0.6f), (UiCueRule.Find(s, UiCueRule.Tap).hap, UiCueRule.Find(s, UiCueRule.Tap).snd, UiCueRule.Find(s, UiCueRule.Tap).vol));
            Assert.AreEqual("reward", UiCueRule.Find(s, UiCueRule.Reward).hap, "Reward: success twice");
        }

        [Test]
        public void TheSelectionTick_IsItsOwnQuieterCue_AndAnOldDesignStillPlaysIt()
        {
            Assert.AreEqual(1, UiCueRule.Ids.ToList().IndexOf(UiCueRule.Select), "after Tap in the Editor's order");
            Assert.AreEqual("Selection tick", UiCueRule.About[UiCueRule.Select].Name);
            var s = new UiCueSettings();
            var select = UiCueRule.Find(s, UiCueRule.Select);
            Assert.AreEqual(("selection", "tick", 0.3f), (select.hap, select.snd, select.vol));
            Assert.Less(select.vol, UiCueRule.Find(s, UiCueRule.Tap).vol, "a pick is quieter than a button");
            var old = new UiCueSettings { cues = UiCue.Defaults().Where(c => c.id != UiCueRule.Select).ToList() };
            Assert.IsFalse(UiCueRule.IsOwn(old, UiCueRule.Select));
            Assert.AreEqual("tick", UiCueRule.Find(old, UiCueRule.Select).snd, "a design.json saved before the cue reads its default");
        }

        [Test]
        public void TheSnapCues_AreTheSoftChimeAtSixtyPercent_AndAHintWithNoSound()
        {
            var s = new UiCueSettings();
            var snapped = UiCueRule.Find(s, UiCueRule.Snapped);
            Assert.AreEqual(("success", "reward", 0.6f), (snapped.hap, snapped.snd, snapped.vol), "MD-124: a light touch and the existing reward chime, soft");
            var hint = UiCueRule.Find(s, UiCueRule.SnapHint);
            Assert.AreEqual(("selection", "none", 1f), (hint.hap, hint.snd, hint.vol), "the hint: a Selection tick, no sound");
            Assert.AreEqual(("Snapped", "a piece snaps into its place on the wall"), UiCueRule.About[UiCueRule.Snapped]);
            Assert.AreEqual(("Snap hint", "the guide's hint while placing a piece"), UiCueRule.About[UiCueRule.SnapHint]);
            Assert.AreEqual("", UiCueRule.Decide(Loud(), UiCueRule.SnapHint, true, true).Sound, "a hint makes no sound");
            Assert.AreEqual(HapticKind.Selection, UiCueRule.Decide(Loud(), UiCueRule.SnapHint, true, true).Haptic);
            var play = UiCueRule.Decide(Loud(), UiCueRule.Snapped, true, true);
            Assert.AreEqual(("reward", 0.5f * 0.6f, HapticKind.Success), (play.Sound, play.Volume, play.Haptic));
            Assert.AreEqual((HapticKind.Success, ""), (UiCueRule.Decide(new UiCueSettings { sound = false, haptics = true }, UiCueRule.Snapped, false, true).Haptic,
                UiCueRule.Decide(new UiCueSettings { sound = false, haptics = true }, UiCueRule.Snapped, false, true).Sound), "sound off: the haptic only");
        }

        [Test]
        public void ASavedListWithoutTheNewCues_StillPlaysThem_FromTheDefaults_AndStaysAsItWas()
        {
            var s = Loud();
            s.cues = UiCue.Defaults().Take(6).ToList();
            string json = JsonUtility.ToJson(s);
            Assert.AreEqual("success", UiCueRule.Find(s, UiCueRule.Snapped).hap, "the default entry");
            Assert.IsFalse(UiCueRule.IsOwn(s, UiCueRule.Snapped));
            Assert.IsTrue(UiCueRule.IsOwn(s, UiCueRule.Tap));
            var play = UiCueRule.Decide(s, UiCueRule.Snapped, false, true);
            Assert.AreEqual((HapticKind.Success, ""), (play.Haptic, play.Sound), "Decide(sounds: false, vibration: true): the haptic, no sound");
            Assert.AreEqual(6, s.cues.Count, "finding never adds");
            Assert.AreEqual(json, JsonUtility.ToJson(s), "...and writes nothing");
            Assert.IsNull(UiCueRule.Find(s, "not_a_cue"), "an id with no default plays nothing");
            Assert.IsTrue(UiCueRule.Decide(s, "not_a_cue", true, true).Silent);
            Assert.AreEqual("hmm", UiCueRule.Find(s, UiCueRule.SoftOops).snd, "an own entry still wins over the default");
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
            Assert.IsTrue(DeviceStateStore.Current.TryGet(AppSettings.Service.Key(ServicesSettings.SoundVibration).StoreKey, out var v) && v == "off", "kept in the visitor's store");
            Assert.AreEqual(HapticKind.None, UiCueService.Play(UiCueRule.Found).Haptic, "Vibration off: no haptic");
            Assert.AreEqual("found", UiCueService.Last.Sound, "...the sound is decided all the same");
            UiCueService.SoundsOn = false;
            Assert.AreEqual("", UiCueService.Play(UiCueRule.Open).Sound, "Sounds off: no sound");
        }

        [Test]
        public void Haptic_VibratesAlone_WithPlaysSwitchesStrengthAndOneMoment_NeverASound()
        {
            UiCueService.Apply(Loud());
            var played = UiCueService.Haptic(UiCueRule.Snapped, HapticKind.Light);
            Assert.AreEqual((HapticKind.Light, ""), (played.Haptic, played.Sound), "the given kind, no sound though Snapped has one");
            Assert.AreEqual((HapticKind.Light, 1f), _haptics.Played.Single(), "one buzz through the port");
            Assert.AreEqual(default(UiCuePlay).Cue, UiCueService.Haptic(UiCueRule.Snapped, HapticKind.Light).Cue, "the same moment: nothing");
            Assert.AreEqual(default(UiCuePlay).Cue, UiCueService.Play(UiCueRule.Snapped).Cue, "...shared with Play");
            Assert.AreEqual(1, _haptics.Played.Count);

            AppSettings.Service.Set(ServicesSettings.HapticStrength, 0.5f);
            Assert.AreEqual(0.5f, UiCueService.Haptic(UiCueRule.Found, HapticKind.Light).Level, "the visitor's strength");
            Assert.AreEqual(2, _haptics.Played.Count);

            UiCueService.VibrationOn = false;
            Assert.IsTrue(UiCueService.Haptic(UiCueRule.Open, HapticKind.Light).Silent, "Vibration off: nothing");
            UiCueService.VibrationOn = true;
            UiCueService.Apply(new UiCueSettings { sound = true, haptics = false });
            Assert.IsTrue(UiCueService.Haptic(UiCueRule.Reward, HapticKind.Light).Silent, "the app's Haptics off: nothing");
            Assert.AreEqual(2, _haptics.Played.Count, "...no buzz sent");
        }

        [Test]
        public void EveryDefaultSound_HasItsClip()
        {
            foreach (var cue in new UiCueSettings().cues)
            {
                if (cue.snd == "none") continue;
                var clip = UiCueService.ClipOf(cue.snd);
                Assert.IsNotNull(clip, cue.id + ": Resources/" + UiCueService.ResourcesFolder + cue.snd);
                Assert.Greater(clip.length, 0f, cue.id + ": a sound with a length");
                Assert.Less(clip.length, 2f, cue.id + ": a short cue, not a song");
            }
        }
    }
}
