using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Effects adapt to the phone at run time (the developer, 2026-12-01; DeviceTierRule, moved from the M3 Wall kit on 2026-12-02): the
    // warm-up picks the tier over the hint, each tier's loops, showcase and starting form, High's headroom raises the loops, the guard's
    // step or a thermal warning drops the gain, a thermal warning drops a form. The frame guard itself is Wall's (WallEffectGuardTests).
    [Category("Services")]
    public class ServicesDeviceTierRuleTests
    {
        private static readonly DeviceTierPolicy P = new DeviceTierPolicy();

        private static List<double> Frames(double ms, int n = 90) => Enumerable.Repeat(ms, n).ToList();

        private static DeviceTierState Run(DeviceTierState st, double ms, double seconds, ThermalWarning thermal = ThermalWarning.None, int guardSteps = 0)
        {
            for (int i = 0; i < (int)(seconds / 0.05 + 0.5); i++) st = DeviceTierRule.Step(st, ms, 0.05, thermal, guardSteps, P);
            return st;
        }

        [Test]
        public void TheWarmup_PicksTheTier_TheMeasureWinsOverTheHint()
        {
            var high = new DeviceHint(8192, "high");
            var low = new DeviceHint(2048, "mid");
            Assert.AreEqual(DeviceTier.High, DeviceTierRule.Start(high, P).Tier, "launch: the hint's tier while it warms up");
            var slow = DeviceTierRule.AfterWarmup(high, Frames(30), P);
            Assert.AreEqual((DeviceTier.Low, true), (slow.Tier, slow.Measured), "a slow phone with a fine hint: Low");
            Assert.AreEqual(DeviceTier.High, DeviceTierRule.AfterWarmup(low, Frames(9), P).Tier, "a fast phone with a poor hint: High");
            Assert.AreEqual(DeviceTier.Mid, DeviceTierRule.AfterWarmup(high, Frames(18), P).Tier);
            var few = DeviceTierRule.AfterWarmup(low, Frames(9, 10), P);
            Assert.AreEqual((DeviceTier.Low, false), (few.Tier, few.Measured), "too few frames: the hint stays");
            var spikes = Frames(10, 89);
            spikes.Add(400);
            Assert.AreEqual(DeviceTier.High, DeviceTierRule.AfterWarmup(low, spikes, P).Tier, "the median: a hitch does not decide");
            Assert.AreEqual(DeviceTier.Low, DeviceTierRule.FromHint(new DeviceHint(8192, "low"), P), "a low GPU class");
            Assert.AreEqual(DeviceTier.Mid, DeviceTierRule.FromHint(new DeviceHint(4096), P));
            Assert.AreEqual(DeviceTier.High, DeviceTierRule.FromHint(new DeviceHint(6144), P));
            Assert.AreEqual(2.5, DeviceTierRule.Median(new double[] { 4, 1, 3, 2 }));
        }

        [Test]
        public void EachTier_ItsLoopsItsShowcaseItsStartingForm_TheDefaultsARecord()
        {
            Assert.AreEqual((3f, 30, 25f, 12f, 20f, 30f), (P.warmup_s, P.min_samples, P.low_ms, P.high_ms, P.headroom_ms, P.headroom_s), "Editor-tunable defaults");
            var low = new DeviceTierState(DeviceTier.Low, true);
            var mid = new DeviceTierState(DeviceTier.Mid, true);
            var high = new DeviceTierState(DeviceTier.High, true);
            Assert.AreEqual((1, 3, 3), (DeviceTierRule.LoopsCap(low, 3, P), DeviceTierRule.LoopsCap(mid, 3, P), DeviceTierRule.LoopsCap(high, 3, P)),
                "the policy's 3, at most the tier's");
            Assert.AreEqual(5, DeviceTierRule.LoopsCap(high, 9, P), "High: at most 5");
            Assert.IsTrue(DeviceTierRule.ShowcaseStill(true, DeviceTier.Low, P), "Low: a showcase shows still");
            Assert.IsFalse(DeviceTierRule.ShowcaseStill(true, DeviceTier.Mid, P));
            Assert.IsFalse(DeviceTierRule.ShowcaseStill(false, DeviceTier.Low, P));
            Assert.AreEqual(EffectForm.Calm, DeviceTierRule.Floor(low, null, ThermalWarning.None, P), "Low starts Calm");
            Assert.IsNull(DeviceTierRule.Floor(mid, null, ThermalWarning.None, P), "Mid starts Full");
            Assert.IsNull(DeviceTierRule.Floor(high, null, ThermalWarning.None, P));
            Assert.AreEqual(EffectForm.Calm, DeviceTierRule.Floor(mid, EffectForm.Calm, ThermalWarning.None, P), "the guard's floor for the kind");
            Assert.AreEqual(EffectForm.Calm, DeviceTierRule.Floor(low, EffectForm.Full, ThermalWarning.None, P), "a guard floor under the tier's never lifts it");
            var tuned = new DeviceTierPolicy { tiers = { new DeviceTierDef("mid", 2, true, "calm") } };
            tuned.tiers.RemoveAt(1);
            Assert.AreEqual((2, EffectForm.Calm), (DeviceTierRule.LoopsCap(mid, 3, tuned), DeviceTierRule.Floor(mid, null, ThermalWarning.None, tuned).Value), "a tuned tier");
        }

        [Test]
        public void Headroom_OnHigh_RaisesTheLoopsBy1Each30s_UpToTheTiers_TheGuardsStepDropsIt()
        {
            var high = new DeviceTierState(DeviceTier.High, true);
            var a = Run(high, 15, 29);
            Assert.AreEqual(3, DeviceTierRule.LoopsCap(a, 3, P), "29 s: not yet");
            var b = Run(high, 15, 30.05);
            Assert.AreEqual(4, DeviceTierRule.LoopsCap(b, 3, P), "30 s under 20 ms: one more loop");
            var c = Run(b, 15, 120);
            Assert.AreEqual(5, DeviceTierRule.LoopsCap(c, 3, P), "up to the tier's 5");
            var broken = Run(Run(high, 15, 20), 22, 0.05);
            Assert.AreEqual(0, broken.HeadroomS, "a frame at 22 ms restarts the count");
            Assert.AreEqual(4, DeviceTierRule.LoopsCap(Run(b, 22, 0.05), 3, P), "a slow frame keeps the loops earned");
            Assert.AreEqual(3, DeviceTierRule.LoopsCap(Run(broken, 15, 20), 3, P));
            var over = DeviceTierRule.Step(c, 50, 0.05, ThermalWarning.None, 1, P);
            Assert.AreEqual((0, 3), (over.LoopBonus, DeviceTierRule.LoopsCap(over, 3, P)), "the guard steps: the gain is gone");
            Assert.AreEqual(2, DeviceTierRule.LoopsCap(Run(new DeviceTierState(DeviceTier.Mid, true), 10, 120), 2, P), "Mid never rises, even under its own 3");
        }

        [Test]
        public void Thermal_AWarningDropsOneForm_UntilItClears_NoPortNoWarning()
        {
            var mid = new DeviceTierState(DeviceTier.Mid, true);
            var low = new DeviceTierState(DeviceTier.Low, true);
            Assert.AreEqual(EffectForm.Calm, DeviceTierRule.Floor(mid, null, ThermalWarning.Throttling, P), "Full to Calm");
            Assert.AreEqual(EffectForm.Calm, DeviceTierRule.Floor(mid, null, ThermalWarning.Imminent, P), "imminent counts");
            Assert.AreEqual(EffectForm.Still, DeviceTierRule.Floor(low, null, ThermalWarning.Throttling, P), "Calm to Still");
            Assert.AreEqual(EffectForm.Still, DeviceTierRule.Floor(mid, EffectForm.Calm, ThermalWarning.Throttling, P), "the guard's Calm, then one more");
            Assert.IsNull(DeviceTierRule.Floor(mid, null, ThermalWarning.None, P), "cleared: back");
            var high = Run(new DeviceTierState(DeviceTier.High, true), 15, 31);
            Assert.AreEqual(4, DeviceTierRule.LoopsCap(high, 3, P));
            Assert.AreEqual(3, DeviceTierRule.LoopsCap(Run(high, 15, 0.05, ThermalWarning.Throttling), 3, P), "heat drops the headroom's gain");
            Assert.AreEqual(ThermalWarning.None, DeviceTierRule.Warning(null), "no Adaptive Performance: no warning");
        }
    }
}
