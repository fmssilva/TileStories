using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The phone's own states (the Lab's services/device-state.js, round L2e): battery saver (lighter effects, said once) and a call
    // interrupting the audio (the guide pauses; one tap goes on); the voice's offline and slow forms (services/voice.js, _6.0 section 9)
    public class ServicesDeviceStateTests
    {
        [Test]
        public void BatterySaver_LighterEffects_SaidOnce_OffPutsTheTierBack()
        {
            Assert.AreEqual(LabPacksFixture.SaverTier, PowerSaveRule.Tier(DeviceTier.High, true).ToString().ToLowerInvariant(), "devSaver: the tier the Lab sets");
            Assert.AreEqual(DeviceTier.Low, PowerSaveRule.Tier(DeviceTier.Mid, true));
            Assert.AreEqual(DeviceTier.High, PowerSaveRule.Tier(DeviceTier.High, false), "off: the measured tier back");
            Assert.AreEqual(LabPacksFixture.SaverShowMs, PowerSaveRule.ShowMs, "the line's time in the dock");
            Assert.AreEqual((true, true), PowerSaveRule.Turned(true, false), "said the first time");
            Assert.AreEqual((false, true), PowerSaveRule.Turned(true, true), "never twice");
            Assert.AreEqual((false, false), PowerSaveRule.Turned(false, false), "off says nothing");
            Assert.AreEqual(("power.saver", "audio.call"), (PowerSaveRule.NoticeId, AudioInterruptionRule.NoticeId), "the manager's records (LabUnpromptedFixture)");
            Assert.IsTrue(LabUnpromptedFixture.Records.Any(r => r.Id == PowerSaveRule.NoticeId && r.Cls == "notice" && r.Unity == "PowerSaveRule"));
            Assert.IsTrue(LabUnpromptedFixture.Records.Any(r => r.Id == AudioInterruptionRule.NoticeId && r.Pace == "state" && r.Unity == "AudioInterruptionRule"));
        }

        [Test]
        public void ACall_PausesTheTourMusicAndMini_AfterItOneTapGoesOn_NothingResumesByItself()
        {
            var (s, d) = AudioInterruptionRule.Starts(true, true, true);
            Assert.AreEqual((true, true, true, true), (s.CallOn, d.PauseTour, d.DuckMusic, d.PauseMini));
            Assert.IsFalse(AudioInterruptionRule.NoticeShows(s), "not during the call");
            (s, d) = AudioInterruptionRule.Ends(s, true);
            Assert.AreEqual((true, false, false), (d.UnduckMusic, d.ResumeTour, d.PauseTour), "the music back, the tour still paused");
            Assert.IsTrue(AudioInterruptionRule.NoticeShows(s), "A call paused the guide. Tap to go on.");
            (s, d) = AudioInterruptionRule.Tap(s, true);
            Assert.AreEqual((true, false), (d.ResumeTour, AudioInterruptionRule.NoticeShows(s)), "one tap: it goes on, the line leaves");
            var (q, e) = AudioInterruptionRule.Starts(false, false, false);
            Assert.AreEqual((false, false, false), (e.PauseTour, e.DuckMusic, e.PauseMini));
            (q, e) = AudioInterruptionRule.Ends(q, false);
            Assert.IsFalse(AudioInterruptionRule.NoticeShows(q), "no tour paused: no line");
        }

        [Test]
        public void TheVoice_OfflineTheWordsSilent_SlowTheWordsFirst_NeverThePhonesVoice()
        {
            var v = LabDeviceStateFixture.OfflineForms.Single(f => f.Id == "voice");
            Assert.AreEqual(("The words shown, silent (a recorded clip still plays)", "The words at once, the voice when it comes"), (v.Offline, v.Slow), "L2e's decided forms (README question 14 closed)");
            Assert.IsFalse(LabDeviceStateFixture.OfflineForms.Any(f => (f.Offline + f.Slow).Contains("phone's voice")), "_6.0 section 9: never the device's voice");
        }
    }
}
