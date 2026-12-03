// Tests for EffectGuardRule: drop a form over budget, come back
using System;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The frame guard (core/effects.js frameGuardStep, effectGuardForm) and the open float's idle (on-tap-compose.js tcpIdle, tcpHeld;
    // round L2b): test15n [guard] (2 s over 33 ms: one step; 10 s under: back; lowest first; 3 steps: the idle's Calm) and [idle]'s
    // kernels (at most 4 pt and 3 degrees, Calm half, Reduced still, held while pressed and 1 s after), on the Lab's own answers
    [Category("Wall")]
    public class WallEffectGuardTests
    {
        private static readonly EffectGuardPolicy Policy = new EffectGuardPolicy();

        [Test]
        public void TheGuard_TwoSecondsOverOneStep_TenSecondsUnderAllBack_AsTheLab()
        {
            Assert.AreEqual((33f, 2f, 10f), (Policy.budget_ms, Policy.over_s, Policy.back_s), "1.2.5's defaults");
            Assert.AreEqual(33f, new EffectPolicy().guard.budget_ms);
            var st = new EffectGuardState(0, 0, 0);
            foreach (var b in LabComposeExpected.Guard)
            {
                for (int t = 0; t < (int)b[1]; t++) st = EffectGuardRule.Step(st, b[0], 0.05, Policy);
                string what = b[1] + " frames of " + b[0] + " ms";
                Assert.AreEqual((int)b[2], st.Steps, what);
                Assert.AreEqual(b[3], st.OverS, 1e-6, what);
                Assert.AreEqual(b[4], st.UnderS, 1e-6, what);
            }
            Assert.AreEqual(6, st.Steps, "at most two steps per kind");
            var s = new EffectGuardState(0, 0, 0);
            var log = new int[3];
            for (int t = 0; t < 41; t++) s = EffectGuardRule.Step(s, 50, 0.05, Policy);
            log[0] = s.Steps;
            for (int t = 0; t < 198; t++) s = EffectGuardRule.Step(s, 16, 0.05, Policy);
            log[1] = s.Steps;
            for (int t = 0; t < 4; t++) s = EffectGuardRule.Step(s, 16, 0.05, Policy);
            log[2] = s.Steps;
            CollectionAssert.AreEqual(new[] { 1, 1, 0 }, log, "test15n [guard]");
        }

        [Test]
        public void TheGuardsFloors_LowestFirst_CalmThenStill_AsTheLab()
        {
            CollectionAssert.AreEqual(LabComposeExpected.Floors.Select(f => f[0]), EffectGuardRule.Order);
            foreach (var f in LabComposeExpected.Floors)
                for (int steps = 0; steps <= 7; steps++)
                {
                    var form = EffectGuardRule.FormFor(f[0], steps);
                    Assert.AreEqual(f[steps + 1], form == null ? "" : form.Value.ToString().ToLowerInvariant(), f[0] + " at " + steps);
                }
            string Row(int steps) => string.Join(",", EffectGuardRule.Order.Select(k => EffectGuardRule.FormFor(k, steps)?.ToString() ?? "-"));
            Assert.AreEqual("Calm,-,-", Row(1), "test15n [guard]: Wall Life first");
            Assert.AreEqual("Calm,Calm,Calm", Row(3));
            Assert.AreEqual("Still,Calm,Calm", Row(4));
            Assert.AreEqual("Still,Still,Still", Row(6));
            Assert.IsNull(EffectGuardRule.FormFor("map layer", 6), "a kind it does not guard");
        }

        [Test]
        public void TheIdle_BobAtMost4pt_SwayAtMost3DegAndItsCorner4pt_CalmHalf_ReducedStill()
        {
            var bob = OnTapIdleRule.LookOf("bob");
            var sway = OnTapIdleRule.LookOf("sway");
            double half = Math.Sqrt(145 * 145 + 90 * 90);
            var b = OnTapIdleRule.Of(bob, EffectForm.Full, half);
            Assert.AreEqual(("bob", 4.0, 0.0, 2.4, 4.0, true), (b.Key, b.AmpPt, b.TiltDeg, b.PeriodS, b.MaxMovePt, b.Loops), "test15n [idle]: the Balloon bunch's bob");
            var bc = OnTapIdleRule.Of(bob, EffectForm.Calm, half);
            Assert.AreEqual((2.0, true), (bc.AmpPt, bc.Loops), "Calm halves it");
            var br = OnTapIdleRule.Of(bob, EffectForm.Reduced, half);
            Assert.AreEqual((EffectForm.Reduced, 0.0, false), (br.Form, br.MaxMovePt, br.Loops), "Reduce Motion: still, no loop slot");
            Assert.IsFalse(OnTapIdleRule.Of(bob, EffectForm.Still, half).Loops);
            Assert.IsFalse(OnTapIdleRule.Of(OnTapIdleRule.LookOf("none"), EffectForm.Full, half).Loops, "Idle None");

            var loud = OnTapIdleRule.LookOf("bob");
            var six = new EffectDefinition { id = "idle_bob6", kind = "idle", knobs = loud.knobs.Select(k => new ScopeCell(k.key, k.key == "amp_pt" ? "6" : k.value)).ToList() };
            Assert.AreEqual(4, OnTapIdleRule.Of(six, EffectForm.Full, half).AmpPt, "a look of 6 pt still travels at most 4 pt");
            var small = OnTapIdleRule.Of(sway, EffectForm.Full, 30);
            Assert.AreEqual((0.0, 3.0, 3.2), (small.AmpPt, small.TiltDeg, small.PeriodS), "a small float: 3 degrees");
            Assert.AreEqual(1.5, OnTapIdleRule.Of(sway, EffectForm.Calm, 30).TiltDeg, "Calm halves it");
            var big = OnTapIdleRule.Of(sway, EffectForm.Full, half);
            Assert.Less(big.TiltDeg, 3, "a 290 x 180 float turns less, so its corners move 4 pt");
            Assert.AreEqual(4, big.MaxMovePt, 1e-9);
            foreach (var h in new[] { 1.0, 20, 76.4, 170, 400, 2000 })
            {
                var x = OnTapIdleRule.Of(sway, EffectForm.Full, h);
                double corner = 2 * h * Math.Sin(x.TiltDeg * Math.PI / 360);
                Assert.LessOrEqual(corner, OnTapDecl.IdleMaxPt + 1e-9, "every point at most 4 pt, half diagonal " + h);
                Assert.LessOrEqual(x.TiltDeg, OnTapDecl.IdleMaxDeg);
            }
        }

        [Test]
        public void TheIdle_UnderTheGuardsThirdStepTakesItsCalm_HeldWhilePressedAnd1sAfter()
        {
            var floor = EffectGuardRule.FormFor("idle", 3);
            Assert.AreEqual(EffectForm.Calm, floor);
            Assert.AreEqual(2, OnTapIdleRule.Of(OnTapIdleRule.LookOf("bob"), floor.Value, 100).AmpPt, "test15n [guard]: 3 steps, the idle's Calm (2 pt)");
            Assert.IsTrue(OnTapIdleRule.Held(true, 99), "a finger down");
            Assert.IsTrue(OnTapIdleRule.Held(false, 0.4), "0.4 s after");
            Assert.IsFalse(OnTapIdleRule.Held(false, 1.0), "moving again after 1 s");
            var look = OnTapIdleRule.LookOf("sway");
            Assert.AreEqual(("idle", "light", LookForms.Still), (look.kind, look.cost, look.reduced.kind), "kind idle, Reduced still");
        }
    }
}
