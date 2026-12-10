using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // LiveStateRule (DC-150..154, DC-199): the guide's mood → how its Live panels move, under Reduce Motion › Calm/saving › the Live light pick.
    [Category("Services")]
    public class LiveStateRuleTests
    {
        private static LiveLook Look(GuideMood mood, float level = 0f, bool reduce = false, bool saving = false, string pick = LiveStateRule.LightComet, float? showAt = null) =>
            LiveStateRule.For(mood, level, reduce, saving, pick, showAt);

        [Test]
        public void EachMood_HasItsCometsPeriodStopAndTurn()
        {
            var rest = Look(GuideMood.Rest);
            Assert.AreEqual(1, rest.Comets, "rest: one comet");
            Assert.AreEqual(9f, rest.PeriodS, "rest: one turn in 9 s");
            Assert.IsFalse(rest.OneTurn);
            Assert.IsNull(rest.StopAngle, "rest: turning");
            Assert.IsTrue(rest.LightsMove && rest.Lights, "rest: the lights drift");
            Assert.IsTrue(rest.CtaRingThin, "the comet is the focus: the CTA ring goes thin");

            var think = Look(GuideMood.Think);
            Assert.AreEqual(2, think.Comets, "thinking: two comets");
            Assert.AreEqual(2.4f, think.PeriodS, 1e-6f, "thinking: one turn in 2.4 s");

            var listen = Look(GuideMood.Listen);
            Assert.AreEqual(1, listen.Comets, "listening: the veil is the look; the edge keeps its comet");

            var show = Look(GuideMood.Show, showAt: 0.25f);
            Assert.AreEqual(1, show.Comets);
            Assert.AreEqual(0.25f, show.StopAngle.Value, 1e-6f, "showing: the comet stops on the thing's side");
            Assert.AreEqual(0f, Look(GuideMood.Show).StopAngle.Value, "showing with no side: the top");
            Assert.AreEqual(0.25f, Look(GuideMood.Show, showAt: 1.25f).StopAngle.Value, 1e-6f, "a side past a turn wraps");

            var offer = Look(GuideMood.Offer);
            Assert.IsTrue(offer.OneTurn, "offer: one turn on entry, then still");
            Assert.AreEqual(1, offer.Comets);
        }

        [Test]
        public void Speaking_WidthAndGlowFollowTheVoice()
        {
            var silent = Look(GuideMood.Speak, 0f);
            var loud = Look(GuideMood.Speak, 1f);
            var mid = Look(GuideMood.Speak, 0.5f);
            Assert.AreEqual(1f, silent.WidthScale, 1e-6f, "silence: the comet's own width");
            Assert.AreEqual(LiveStateRule.SpeakWidthMax, loud.WidthScale, 1e-6f, "the peak: the widest");
            Assert.That(mid.WidthScale, Is.GreaterThan(silent.WidthScale).And.LessThan(loud.WidthScale));
            Assert.AreEqual(LiveStateRule.SpeakGlowMin, silent.GlowScale, 1e-6f);
            Assert.AreEqual(LiveStateRule.SpeakGlowMax, loud.GlowScale, 1e-6f);
            Assert.AreEqual(loud.GlowScale, Look(GuideMood.Speak, 3f).GlowScale, 1e-6f, "a level past 1 is the peak");
            Assert.AreEqual(1f, Look(GuideMood.Rest, 1f).GlowScale, "only speaking follows the voice");
        }

        [Test]
        public void ReduceMotion_IsTodaysCtaPanel_WholeRingStillLights_GlowAtTheMiddle()
        {
            foreach (GuideMood mood in System.Enum.GetValues(typeof(GuideMood)))
            {
                var look = Look(mood, 1f, reduce: true);
                Assert.AreEqual(0, look.Comets, mood + ": no comet");
                Assert.IsFalse(look.CtaRingThin, mood + ": the CTA ring whole");
                Assert.IsTrue(look.Lights && !look.LightsMove, mood + ": the lights shown, still");
                Assert.IsFalse(look.OneTurn, mood.ToString());
                Assert.IsNull(look.StopAngle, mood.ToString());
                Assert.AreEqual(1f, look.WidthScale, mood + ": the width stands");
            }
            Assert.AreEqual((LiveStateRule.SpeakGlowMin + LiveStateRule.SpeakGlowMax) / 2f, Look(GuideMood.Speak, 1f, reduce: true).GlowScale, 1e-6f,
                "speaking under Reduce Motion: the glow stands at the middle strength");
        }

        [Test]
        public void Saving_KeepsACometOnlyWhileActive_AndStillsTheLights()
        {
            foreach (GuideMood mood in System.Enum.GetValues(typeof(GuideMood)))
            {
                var look = Look(mood, 0.5f, saving: true);
                bool active = mood == GuideMood.Listen || mood == GuideMood.Think || mood == GuideMood.Speak;
                Assert.AreEqual(active, LiveStateRule.Active(mood), mood + ": active");
                Assert.AreEqual(active, look.Comets > 0, mood + (active ? ": active keeps its comet" : ": no comet while saving"));
                Assert.IsFalse(look.LightsMove, mood + ": the lights stand while saving");
                Assert.IsTrue(look.Lights, mood.ToString());
            }
            Assert.AreEqual(2, Look(GuideMood.Think, saving: true).Comets, "thinking keeps both comets");
        }

        [Test]
        public void TheOrder_ReduceMotionOverSavingOverTheStyle()
        {
            Assert.AreEqual(0, Look(GuideMood.Think, reduce: true, saving: true).Comets, "Reduce Motion wins over an active mood while saving");
            Assert.AreEqual(0, Look(GuideMood.Think, saving: true, pick: LiveStateRule.LightStill).Comets, "the Still pick never brings a comet back");
            Assert.AreEqual(0, Look(GuideMood.Think, reduce: true, pick: LiveStateRule.LightComet).Comets, "the Comet pick never beats Reduce Motion");
        }

        [Test]
        public void ThePicks_StillAndOff_AndAnUnknownPickIsTheComet()
        {
            var still = Look(GuideMood.Think, pick: LiveStateRule.LightStill);
            Assert.AreEqual(0, still.Comets, "Still: no comet");
            Assert.IsFalse(still.CtaRingThin, "Still: the edge stays lit, whole");
            Assert.IsTrue(still.Lights && !still.LightsMove, "Still: the lights stand");

            var off = Look(GuideMood.Speak, 1f, pick: LiveStateRule.LightOff);
            Assert.AreEqual(0, off.Comets, "Off: no comet");
            Assert.IsFalse(off.Lights, "Off: the CTA light only, no lights");
            Assert.AreEqual(1f, off.GlowScale, "Off: the CTA's own glow");
            Assert.IsFalse(off.CtaRingThin);

            foreach (string pick in new[] { null, "", "sparkle" })
                Assert.AreEqual(1, Look(GuideMood.Rest, pick: pick).Comets, "'" + pick + "' reads as the default Comet");
        }

        [Test]
        public void Saving_IsCalmOrALowDevice()
        {
            Assert.IsTrue(LiveStateRule.Saving(new MotionResolved(false, true, MotionReason.Wall), DeviceTier.High), "Calm");
            Assert.IsTrue(LiveStateRule.Saving(new MotionResolved(false, false, MotionReason.None), DeviceTier.Low), "a Low device");
            Assert.IsFalse(LiveStateRule.Saving(new MotionResolved(false, false, MotionReason.None), DeviceTier.Mid), "neither");
        }
    }
}
