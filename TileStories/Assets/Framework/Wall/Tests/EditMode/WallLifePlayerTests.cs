// Tests for WallLifePlayer, the kinds' tiers and the flash cap
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Wall Life on one wall (M3h), with planted frames and the Lab's own looks (the seed) on a test wall, one use per part:
    //   - the frame guard: a frame series over 33 ms for 2 s drops the loops one form (Calm stills a Wall Life loop), 10 s under it
    //     brings them back;
    //   - the tier: Low caps the loops in view at 1 and leaves out the kinds Off on a Low phone (Lab L3f's records); High plays the policy's;
    //   - the When seam (WallTime's), the seed's library, the flash cap (a planted 4 Hz flicker refused and named; every seed look passes).
    [Category("Wall")]
    public class WallLifePlayerTests
    {
        private static readonly MotionResolved Follow = new MotionResolved(false, false, MotionReason.None);

        // One use per part the Lab draws (the seed's looks), the wall's own uses
        private static WallLifeDocument TestWall() => new WallLifeDocument
        {
            uses = new List<EffectUse>
            {
                Use("u_birds", "wl_birds", box: new List<float> { 0, 0, 100, 20 }),
                Use("u_tram", "wl_tram"),
                Use("u_guest", "wl_guest"),
                Use("u_curtain", "wl_curtain"),
                Use("u_sky", "wl_flow_sky"),
                Use("u_night", "wl_night"),
                Use("u_lanterns", "wl_lanterns"),
            },
        };

        private static EffectUse Use(string id, string look, List<float> box = null, params TimeTag[] when) => new EffectUse
        {
            id = id, name = id, look = look, placement = new EffectPlacement { box = box ?? new List<float>() }, when = when.ToList(),
        };

        private static WallLifePlayer Player(WallLifeDocument doc = null)
        {
            var p = new WallLifePlayer { Random = () => 0 };
            p.Use(doc ?? TestWall(), null);
            return p;
        }

        private static WallLifeFrame Frame(double now, DeviceTier tier, double? ms = null, double dt = 0.1) => new WallLifeFrame
        {
            Now = now, Dt = dt, FrameMs = ms, Motion = Follow, Device = new DeviceTierState(tier, true),
        };

        // Step the player from t0 for seconds at dt, every frame's time ms; the last states
        private static List<LifeUseState> Run(WallLifePlayer p, double t0, double seconds, DeviceTier tier, double? ms = null, double dt = 0.1)
        {
            List<LifeUseState> last = null;
            for (double t = t0; t < t0 + seconds - 1e-9; t += dt) last = p.Step(Frame(t, tier, ms, dt));
            return last;
        }

        // a quarter second: exact in binary, so the planted seconds add up exactly
        private const double Q = 0.25;

        // The loops that move now (the director's count without the still frames a Low phone shows)
        private static int Moving(List<LifeUseState> states) => WallLifeDirector.Playing(states.Where(s => !s.Still));

        private static LifeUseState Of(IEnumerable<LifeUseState> states, string id) => states.Single(s => s.Id == id);

        [Test]
        public void TheGuard_OverBudgetFor2s_TheLoopsDropAForm_Back10sUnder()
        {
            var p = Player();
            var states = Run(p, 0, 3, DeviceTier.High, 16, Q);
            Assert.AreEqual(0, p.Guard.Steps, "precondition: under budget");
            Assert.IsNull(p.Floor, "precondition: no floor on High");
            Assert.IsFalse(Of(states, "u_curtain").Still, "precondition: the curtain loops");
            states = Run(p, 3, 1.75, DeviceTier.High, 50, Q);
            Assert.AreEqual(0, p.Guard.Steps, "1.75 s over 33 ms: not yet");
            states = Run(p, 4.75, Q, DeviceTier.High, 50, Q);
            Assert.AreEqual(1, p.Guard.Steps, "2 s over: one step");
            Assert.AreEqual(EffectForm.Calm, p.Floor, "Wall Life drops first: Calm");
            Assert.IsTrue(Of(states, "u_curtain").Still, "Calm stills a Wall Life loop (M2 decision 11)");
            Assert.IsFalse(Of(states, "u_night").Still, "a repaint is a transition: it plays at Calm");
            states = Run(p, 5, 9.75, DeviceTier.High, 16, Q);
            Assert.AreEqual(1, p.Guard.Steps, "9.75 s under: still dropped");
            states = Run(p, 14.75, Q, DeviceTier.High, 16, Q);
            Assert.AreEqual(0, p.Guard.Steps, "10 s under: back");
            Assert.IsFalse(Of(states, "u_curtain").Still, "the curtain loops again");
        }

        [Test]
        public void NoFrameTime_TheGuardHolds()
        {
            var p = Player();
            Run(p, 0, 5, DeviceTier.High, null);
            Assert.AreEqual(0, p.Guard.Steps, "the Editor gives no frame time: the guard never steps on a guess");
        }

        [Test]
        public void LowTier_OneLoopInView_TheKindsOffOnLowLeftOut()
        {
            var low = Player();
            int most = 0;
            for (double t = 0; t < 60; t += 0.1) most = System.Math.Max(most, Moving(low.Step(Frame(t, DeviceTier.Low))));
            var states = low.States;
            Assert.AreEqual(1, most, "Low: at most 1 loop in view");
            Assert.AreEqual("off on a low phone (its kind's budget)", Of(states, "u_birds").Paused, "particles are Off on a Low phone");
            Assert.AreEqual("off on a low phone (its kind's budget)", Of(states, "u_tram").Paused, "an agent is Off on a Low phone");
            Assert.IsTrue(Of(states, "u_curtain").Still, "a flat animation is Still on a Low phone");
            Assert.AreEqual("", Of(states, "u_guest").Paused, "a screen guest is Full on every phone");

            var high = Player();
            most = 0;
            for (double t = 0; t < 60; t += 0.1) most = System.Math.Max(most, Moving(high.Step(Frame(t, DeviceTier.High))));
            Assert.AreEqual(3, most, "High: the policy's 3 loops");
            Assert.AreEqual("", Of(high.States, "u_birds").Paused, "particles play on High");
        }

        [Test]
        public void MidTier_ParticlesStill_TheKindsRecordDecides()
        {
            var p = Player();
            var states = Run(p, 0, 1, DeviceTier.Mid);
            Assert.IsTrue(Of(states, "u_birds").Still, "particles are Still on a Mid phone (Lab L3f)");
            Assert.IsFalse(Of(states, "u_tram").Still, "an agent is Full on Mid");
            var policy = new EffectPolicy();
            policy.life_kinds.Single(k => k.part == "particles").tiers.mid = "full";
            var f = Frame(1.1, DeviceTier.Mid);
            f.Policy = policy;
            Assert.IsFalse(Of(p.Step(f), "u_birds").Still, "the record edited (5.2's row): Full on Mid");
        }

        [Test]
        public void TierForm_TheLabsSevenKinds()
        {
            var kinds = new EffectPolicy().life_kinds;
            Assert.AreEqual(new[] { "repaint", "flat", "hinged", "agent", "particles", "glow", "guest" }, kinds.Select(k => k.part).ToArray());
            Assert.AreEqual(("off", "still", "full"), (WallLifeLookRule.TierForm(kinds, "particles", DeviceTier.Low),
                WallLifeLookRule.TierForm(kinds, "particles", DeviceTier.Mid), WallLifeLookRule.TierForm(kinds, "particles", DeviceTier.High)));
            Assert.AreEqual("full", WallLifeLookRule.TierForm(kinds, "video", DeviceTier.Low), "a file-played part is no kind: Full");
        }

        [Test]
        public void TheWhenSeam_AUseOutOfItsTimeWaits()
        {
            var doc = TestWall();
            doc.uses.Add(Use("u_dusk", "wl_lanterns", null, new TimeTag { axis = "day", from = "dusk", to = "night" }));
            var p = Player(doc);
            bool fits = false;
            p.WhenFits = tags => fits;
            var states = Run(p, 0, 1, DeviceTier.High);
            StringAssert.StartsWith("its When", Of(states, "u_dusk").Paused);
            Assert.AreEqual("", Of(states, "u_lanterns").Paused, "a use with no When always fits");
            fits = true;
            states = Run(p, 1, 0.2, DeviceTier.High);
            Assert.AreEqual("", Of(states, "u_dusk").Paused, "its time came: it plays");
        }

        [Test]
        public void TheLibrary_TheSeed_TheWallsOwnLookWinsById()
        {
            Assert.AreEqual(17, WallLifeLooks.Seed.Count, "the Lab's 17 wl_* looks");
            Assert.IsEmpty(WallLifeLookRule.Problems(WallLifeLooks.Seed.ToList()), "the seed carries M2 decision 11's Calm");
            var own = new EffectDefinition { id = "wl_birds", name = "Gulls", kind = WallLifeLookRule.Kind };
            var lib = WallLifeLooks.Library(new[] { own, new EffectDefinition { id = "wl_new", kind = WallLifeLookRule.Kind } });
            Assert.AreEqual(18, lib.Count);
            Assert.AreEqual("Gulls", lib.Single(l => l.id == "wl_birds").name);
        }

        [Test]
        public void FlashCap_APlanted4HzFlickerIsRefused_Named_EverySeedLookPasses()
        {
            Assert.IsEmpty(WallLifeFlashRule.Problems(WallLifeLooks.Seed.ToList()), "every Lab look flashes at most 3 times a second");
            var strobe = new EffectDefinition
            {
                id = "wl_strobe", name = "Strobe lanterns", kind = WallLifeLookRule.Kind, calm = new LookForm { kind = LookForms.Still },
                reduced = new LookForm { kind = LookForms.Still },
                knobs = new List<ScopeCell> { new ScopeCell("part", "glow"), new ScopeCell("flicker", "0.5"), new ScopeCell("flicker_hz", "4") },
            };
            var problems = WallLifeFlashRule.Problems(new List<EffectDefinition> { strobe });
            Assert.AreEqual(new[] { "Strobe lanterns: flashes 4 times a second at Full (at most 3: faster flashing can trigger seizures)" }, problems.ToArray());
            strobe.knobs[1].value = "0.05";
            Assert.IsEmpty(WallLifeFlashRule.Problems(new List<EffectDefinition> { strobe }), "a 5 % swing is under WCAG's flash threshold");
            strobe.knobs[1].value = "0.5";
            strobe.knobs[2].value = "1";
            strobe.calm = new LookForm { kind = LookForms.Changes, changes = new List<ScopeCell> { new ScopeCell("flicker_hz", "3.5") } };
            StringAssert.Contains("at Calm", WallLifeFlashRule.Problems(new List<EffectDefinition> { strobe }).Single(), "each form is checked");
        }
    }
}
