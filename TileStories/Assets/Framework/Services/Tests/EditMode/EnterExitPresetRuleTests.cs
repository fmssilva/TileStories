using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The shared enter and exit presets (decision 4; M2 step 0 #5) on the Lab's motion tokens, gated by MotionRule (services/motion.js:
    // an entrance plays at Follow and Calm, Reduced dissolves or cuts) and a look's still form (the On-tap float: rises, its buttons
    // pop one after another; Reduced a fade; still shown at once: test15j [enter]'s kernels)
    [Category("Services")]
    public class EnterExitPresetRuleTests
    {
        // look: 0 Premium light, 2 Playful light (LabThemeExpected.Looks)
        private static Func<string, string> Tokens(string motion = "follow", int look = 0)
        {
            var picks = ThemeTableRuleTests.Picks(LabThemeExpected.Looks[look][2]);
            picks["motion"] = motion;
            var r = ThemeTableRule.Resolve(LabThemeFixture.Table(), "light", picks);
            return n => r[n];
        }

        private static readonly MotionResolved Follow = MotionRule.For(MotionPick.Phone, MotionLevel.Follow, false);
        private static readonly MotionResolved Calm = MotionRule.For(MotionPick.Phone, MotionLevel.Calm, false);
        private static readonly MotionResolved Reduced = MotionRule.For(MotionPick.Reduced, MotionLevel.Follow, false);

        [Test]
        public void NinePresets_TheLabsList_EveryValueAToken()
        {
            CollectionAssert.AreEqual(new[] { "rise", "pop", "fade", "grow", "reveal", "drop", "slide", "side", "exit_fade" }, EnterExitPresetRule.Presets.Select(p => p.Key));
            var t = Tokens();
            foreach (var p in EnterExitPresetRule.Presets)
                foreach (var n in new[] { p.DistanceToken, p.DurationToken, p.EaseToken, p.StaggerToken, p.TiltToken }.Where(n => n != ""))
                    Assert.IsNotNull(t(n), p.Name + ": " + n + " is a token of the theme");
            Assert.AreEqual(("ts-enter-rise", "ts-enter-rise--in"), (EnterExitPresetRule.Find("rise").StartClass, EnterExitPresetRule.Find("rise").EndClass));
            Assert.AreEqual(("ts-exit-exit_fade", "ts-exit-exit_fade--out"), (EnterExitPresetRule.Find("exit_fade").StartClass, EnterExitPresetRule.Find("exit_fade").EndClass));
            foreach (var s in EnterExitPresetRule.Surfaces)
                Assert.IsNotNull(EnterExitPresetRule.Find(s.Value.enter), s.Key);
        }

        [Test]
        public void FollowAndCalm_TheWholePreset_ARiseOf12px_InTheSlowDuration()
        {
            foreach (var m in new[] { Follow, Calm })
            {
                var p = EnterExitPresetRule.Plan(EnterExitPresetRule.Find("rise"), m, ReducedTransition.Fade, Tokens());
                Assert.AreEqual((PresetForm.Play, 0d, 1d, 12d, 1d, 0.36, "ease-out-cubic"), (p.Form, p.FromOpacity, p.ToOpacity, p.FromTranslateY, p.FromScale, p.DurationS, p.Ease),
                    "Calm keeps the transitions: an entrance is no loop");
                Assert.IsTrue(p.Travels);
            }
        }

        [Test]
        public void Pop_FromItsScale_TheEmphasisEase_ARowOneAfterAnother()
        {
            var pop = EnterExitPresetRule.Find("pop");
            var third = EnterExitPresetRule.Plan(pop, Follow, ReducedTransition.Fade, Tokens(), 2);
            Assert.AreEqual((0.92, 0d, 0.28, "ease-out-circ"), (third.FromScale, third.FromTranslateY, third.DurationS, third.Ease), "Premium: the emphasis ease never overshoots");
            Assert.AreEqual(0.08, third.DelayS, 1e-9, "the third button: two staggers (0.04 s) later");
            Assert.AreEqual(0.24, EnterExitPresetRule.Plan(pop, Follow, ReducedTransition.Fade, Tokens(), 9).DelayS, 1e-9, "the stagger stops at the sixth item");
            Assert.AreEqual("ease-out-back", EnterExitPresetRule.Plan(pop, Follow, ReducedTransition.Fade, Tokens("follow", 2), 2).Ease, "Playful keeps its overshoot");
            Assert.AreEqual(0, EnterExitPresetRule.Plan(pop, Follow, ReducedTransition.Fade, Tokens(), 0).DelayS);
            Assert.AreEqual(0, EnterExitPresetRule.Plan(EnterExitPresetRule.Find("rise"), Follow, ReducedTransition.Fade, Tokens(), 3).DelayS, "Rise has no stagger");
        }

        [Test]
        public void Reduced_ADissolve_OpacityOnly_TheFadesDuration_Linear_NoDelay_NothingTravels()
        {
            foreach (var p in EnterExitPresetRule.Presets.Where(p => !p.Exit))
            {
                var plan = EnterExitPresetRule.Plan(p, Reduced, ReducedTransition.Fade, Tokens("reduced"), 3);
                Assert.AreEqual((PresetForm.Fade, 0.2, "linear", 0d, false), (plan.Form, plan.DurationS, plan.Ease, plan.DelayS, plan.Travels), p.Name);
                Assert.AreEqual((0d, 1d), (plan.FromOpacity, plan.ToOpacity));
            }
            var wall = MotionRule.For(MotionPick.Phone, MotionLevel.Reduced, false);
            Assert.AreEqual(PresetForm.Fade, EnterExitPresetRule.Plan(EnterExitPresetRule.Find("pop"), wall, ReducedTransition.Fade, Tokens("reduced")).Form, "the wall's Reduced too");
            var phone = MotionRule.For(MotionPick.Phone, MotionLevel.Follow, true);
            var byPhone = EnterExitPresetRule.Plan(EnterExitPresetRule.Find("rise"), phone, ReducedTransition.Fade, Tokens());
            Assert.AreEqual((PresetForm.Fade, 0.2), (byPhone.Form, byPhone.DurationS), "the phone's Reduce Motion: the fade's 0.2 s even where the tokens are Follow's");
        }

        [Test]
        public void ReducedWithCuts_AtItsEndAtOnce()
        {
            var plan = EnterExitPresetRule.Plan(EnterExitPresetRule.Find("rise"), Reduced, ReducedTransition.Cut, Tokens("reduced"));
            Assert.AreEqual((PresetForm.Cut, 0d, 0d, false), (plan.Form, plan.DurationS, plan.DelayS, plan.Travels));
            Assert.AreEqual((0d, 1d), (plan.FromOpacity, plan.ToOpacity), "a cut: from nothing to all");
        }

        [Test]
        public void ALooksStillForm_ShownAtOnce_ItsFloorOnlyEverQuieter()
        {
            var still = EnterExitPresetRule.Plan(EnterExitPresetRule.Find("rise"), Follow, ReducedTransition.Fade, Tokens(), 0, EffectForm.Still);
            Assert.AreEqual((PresetForm.Still, 0d, 1d, 1d), (still.Form, still.DurationS, still.FromOpacity, still.ToOpacity));
            var reducedFloor = EnterExitPresetRule.Plan(EnterExitPresetRule.Find("rise"), Follow, ReducedTransition.Fade, Tokens(), 0, EffectForm.Reduced);
            Assert.AreEqual(PresetForm.Fade, reducedFloor.Form);
            var calmFloor = EnterExitPresetRule.Plan(EnterExitPresetRule.Find("rise"), Reduced, ReducedTransition.Cut, Tokens("reduced"), 0, EffectForm.Calm);
            Assert.AreEqual(PresetForm.Cut, calmFloor.Form, "a floor never makes it louder");
            Assert.AreEqual(PresetForm.Fade, EnterExitPresetRule.FormOf(MotionForm.Hold));
            Assert.AreEqual(PresetForm.Still, EnterExitPresetRule.FormOf(MotionForm.Off));
        }

        [Test]
        public void TheExitFade_FromAllToNothing_TheExitDuration_NothingTravels()
        {
            var x = EnterExitPresetRule.Find("exit_fade");
            var p = EnterExitPresetRule.Plan(x, Follow, ReducedTransition.Fade, Tokens());
            Assert.AreEqual((1d, 0d, 0.17, "ease-in-cubic", false), (p.FromOpacity, p.ToOpacity, p.DurationS, p.Ease, p.Travels));
            Assert.AreEqual(0.2, EnterExitPresetRule.Plan(x, Reduced, ReducedTransition.Fade, Tokens("reduced")).DurationS);
            var still = EnterExitPresetRule.Plan(x, Follow, ReducedTransition.Fade, Tokens(), 0, EffectForm.Still);
            Assert.AreEqual((0d, 0d, 0d), (still.DurationS, still.FromOpacity, still.ToOpacity), "gone at once");
        }

        private static EnterExitPlan PlanOf(string key, int index = 0, string motion = "follow", int look = 0) =>
            EnterExitPresetRule.Plan(EnterExitPresetRule.Find(key), motion == "calm" ? Calm : Follow, ReducedTransition.Fade, Tokens(motion, look), index);

        [Test]
        public void Grow_From0_6_AtTheAnchor_TheSlowDuration_TheEmphasisEase()
        {
            var g = PlanOf("grow", 0, "follow", 2);
            Assert.AreEqual((PresetForm.Play, 0.6, true, 0.36, "ease-out-back", 0d), (g.Form, g.FromScale, g.AtAnchor, g.DurationS, g.Ease, g.DelayS));
            Assert.IsFalse(PlanOf("pop").AtAnchor, "Pop grows from its centre");
        }

        [Test]
        public void Reveal_ThePictureHidden_RevealedUpward_TheRevealDuration_TheEmphasizedDecelerate()
        {
            var r = PlanOf("reveal");
            Assert.AreEqual((PresetForm.Play, true, 0.48, "ease-out-circ", 1d), (r.Form, r.Reveal, r.DurationS, r.Ease, r.FromScale));
            Assert.IsTrue(r.Travels);
        }

        [Test]
        public void Drop_FromAbove32px_TheSlowerDuration_ABounceInPlayfulOnly()
        {
            var playful = PlanOf("drop", 0, "follow", 2);
            Assert.AreEqual((-32d, 0.5, "ease-out-bounce"), (playful.FromTranslateY, playful.DurationS, playful.Ease));
            var premium = PlanOf("drop");
            Assert.AreEqual((-32d, "ease-out-circ"), (premium.FromTranslateY, premium.Ease));
        }

        [Test]
        public void Slide_FromItsEdgeBySpace3_TheBaseDuration()
        {
            var s = PlanOf("slide");
            Assert.AreEqual((-12d, 0d, 0.22, "ease-out-cubic"), (s.FromTranslateY, s.FromTranslateX, s.DurationS, s.Ease));
        }

        [Test]
        public void Side_EveryOtherOneFromTheRight_TiltedTheWayItComes_PremiumUntilted()
        {
            var left = PlanOf("side", 0, "follow", 2);
            var right = PlanOf("side", 1, "follow", 2);
            Assert.AreEqual((-32d, -0.8, 0.36, "ts-enter-side"), (left.FromTranslateX, left.FromRotateDeg, left.DurationS, left.StartClass));
            Assert.AreEqual((32d, 0.8, "ts-enter-side-r", "ts-enter-side-r--in"), (right.FromTranslateX, right.FromRotateDeg, right.StartClass, right.EndClass));
            Assert.AreEqual(0d, PlanOf("side", 1).FromRotateDeg, "Premium's tilt is 0");
        }

        [Test]
        public void Calm_NoOvershoot_EveryPresetOnACircOrCubic_InBothStyles()
        {
            foreach (var look in new[] { 0, 2 })
                foreach (var p in EnterExitPresetRule.Presets)
                {
                    var plan = EnterExitPresetRule.Plan(p, Calm, ReducedTransition.Fade, Tokens("calm", look), 1);
                    Assert.AreEqual(PresetForm.Play, plan.Form, p.Name + ": Calm keeps the transitions");
                    CollectionAssert.DoesNotContain(new[] { "ease-out-back", "ease-out-elastic", "ease-out-bounce" }, plan.Ease, p.Name + " look " + look);
                }
        }

        [Test]
        public void Premium_NeverOvershoots_EvenAtFollow()
        {
            foreach (var p in EnterExitPresetRule.Presets)
                CollectionAssert.DoesNotContain(new[] { "ease-out-back", "ease-out-elastic", "ease-out-bounce" }, PlanOf(p.Key).Ease, p.Name);
        }

        [Test]
        public void Still_EveryPresetShownAtOnce_NothingTravels()
        {
            foreach (var p in EnterExitPresetRule.Presets)
            {
                var plan = EnterExitPresetRule.Plan(p, Follow, ReducedTransition.Fade, Tokens(), 1, EffectForm.Still);
                Assert.AreEqual((PresetForm.Still, 0d, false), (plan.Form, plan.DurationS, plan.Travels), p.Name);
            }
        }

        [Test]
        public void Seconds_SecondsOrMilliseconds()
        {
            Assert.AreEqual(0.36, EnterExitPresetRule.Seconds("0.36s"));
            Assert.AreEqual(0.12, EnterExitPresetRule.Seconds("120ms"));
            Assert.AreEqual(0, EnterExitPresetRule.Seconds(null));
        }
    }
}
