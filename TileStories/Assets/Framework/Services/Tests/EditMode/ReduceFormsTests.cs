using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Every Effects preset's Reduce Motion form, decided by its motion kind.
    // Decided by MotionRule (the one home): under Reduced a keyframed preset is a crossfade with zero travel (Fades) or its end at once (Cuts); a press keeps its place (colour
    // only: the USS's), an attention cue holds still, parallax stays at rest, a carousel turn and a page cross-fade; Calm keeps every
    // transition and stops only loops.
    [Category("Services")]
    public class ReduceFormsTests
    {
        private static readonly MotionResolved Follow = MotionRule.For(MotionPick.Phone, MotionLevel.Follow, false);
        private static readonly MotionResolved Calm = MotionRule.For(MotionPick.Phone, MotionLevel.Calm, false);
        private static readonly MotionResolved Reduced = MotionRule.For(MotionPick.Reduced, MotionLevel.Follow, false);

        [Test]
        public void EveryPreset_PlaysAtFollowAndCalm_IsQuieterUnderReduced()
        {
            foreach (var m in EffectLibraryDefaults.Shared.Motion)
            {
                Assert.AreEqual(MotionForm.Play, EffectRoleRule.FormOf(m, Follow, ReducedTransition.Fade), m.Name + " at Follow");
                Assert.AreEqual(MotionForm.Play, EffectRoleRule.FormOf(m, Calm, ReducedTransition.Fade), m.Name + " at Calm: no loop, it plays");
                var reduced = EffectRoleRule.FormOf(m, Reduced, ReducedTransition.Fade);
                Assert.AreNotEqual(MotionForm.Play, reduced, m.Name + " under Reduced: never the full play");
            }
        }

        // A keyframed preset under Reduced (Fades): halfway is halfway between its first and last opacity, nothing travels, scales or turns
        [Test]
        public void Reduced_Fades_ACrossfadeWithZeroTravel()
        {
            foreach (var m in EffectLibraryDefaults.Shared.Motion)
            {
                if (m.Keyframes.Count == 0) continue;
                var form = EffectRoleRule.FormOf(m, Reduced, ReducedTransition.Fade);
                var mid = EffectCurveRule.Sample(m, form, 0.5, m.EaseToken, 24, 120, 80, 0.8, 1);
                double first = m.Keyframes[0].Opacity, last = m.Keyframes[m.Keyframes.Count - 1].Opacity;
                Assert.AreEqual((first + last) / 2, mid.Opacity, 1e-9, m.Name + ": a linear crossfade");
                Assert.IsTrue(new EffectPose(1, mid.X, mid.Y, mid.ScaleX, mid.ScaleY, mid.RotateDeg).AtRest(1e-12), m.Name + ": zero travel");
            }
        }

        [Test]
        public void Reduced_Cuts_ItsEndAtOnce()
        {
            foreach (var m in EffectLibraryDefaults.Shared.Motion)
            {
                if (m.Keyframes.Count == 0 || m.MotionKind != "entrance") continue;
                var form = EffectRoleRule.FormOf(m, Reduced, ReducedTransition.Cut);
                Assert.AreEqual(MotionForm.Cut, form, m.Name);
                var at0 = EffectCurveRule.Sample(m, form, 0, m.EaseToken, 24);
                Assert.AreEqual(m.IsExit ? 0 : 1, at0.Opacity, 1e-9, m.Name + ": already at its end on its first frame");
            }
        }

        [Test]
        public void Reduced_Press_KeepsItsPlace_Attention_Holds_Parallax_AtRest()
        {
            var press = EffectLibraryDefaults.Shared.FindMotion("lip_down");
            var p = EffectCurveRule.Sample(press, EffectRoleRule.FormOf(press, Reduced, ReducedTransition.Fade), 0.3, press.EaseToken, 4);
            Assert.IsTrue(p.AtRest(), "a press under Reduced moves nothing (its colour change is the USS's)");
            var wiggle = EffectLibraryDefaults.Shared.FindMotion("wiggle");
            Assert.AreEqual(MotionForm.Hold, EffectRoleRule.FormOf(wiggle, Reduced, ReducedTransition.Fade), "an attention cue holds");
            Assert.IsTrue(EffectCurveRule.Sample(wiggle, MotionForm.Hold, 0.2, wiggle.EaseToken).AtRest(), "...still, level");
            var px = EffectLibraryDefaults.Shared.FindMotion("parallax");
            var off = EffectRoleRule.FormOf(px, Reduced, ReducedTransition.Fade);
            Assert.AreEqual(MotionForm.Off, off);
            Assert.AreEqual(0, ParallaxRule.Offset(200, px.Factor, 60, off), "parallax under Reduced: at rest");
        }

        [Test]
        public void Reduced_CarouselAndPage_Crossfade()
        {
            var swipe = EffectLibraryDefaults.Shared.FindMotion("swipe");
            var form = EffectRoleRule.FormOf(swipe, Reduced, ReducedTransition.Fade);
            var (l, c) = CarouselTurnRule.At(swipe.Key, form, 0.5, swipe.EaseToken, 300);
            Assert.AreEqual((0.5, 0.5, 0d, 0d), (l.Opacity, c.Opacity, l.X, c.X), "a turn: a crossfade in place");
            var page = EffectLibraryDefaults.Shared.FindMotion("zoom_preview");
            var plan = OriginZoomRule.Open(new EffectRect(20, 500, 160, 120), new EffectRect(0, 0, 390, 844), 12, EffectRoleRule.FormOf(page, Reduced, ReducedTransition.Fade));
            Assert.AreEqual((OriginZoomKind.Fade, OriginZoomRule.FadeDuration), (plan.Kind, plan.DurationToken), "a page: the fade's crossfade, no zoom");
            var cut = OriginZoomRule.Open(new EffectRect(20, 500, 160, 120), new EffectRect(0, 0, 390, 844), 12, EffectRoleRule.FormOf(page, Reduced, ReducedTransition.Cut));
            Assert.AreEqual(OriginZoomKind.Cut, cut.Kind, "Cuts: at once");
        }

        // Calm stops a loop the visitor did not start (an ambient loop), and only a loop
        [Test]
        public void Calm_StopsALoop()
        {
            var loop = new MotionPreset("t_loop", "Test loop", MotionFamily.Attention, "cue", new[] { new MotionKeyframe(0), new MotionKeyframe(1) },
                "--ts-duration", "--ts-ease", loop: true);
            Assert.AreEqual(MotionForm.Off, EffectRoleRule.FormOf(loop, Calm, ReducedTransition.Fade));
            Assert.AreEqual(MotionForm.Play, EffectRoleRule.FormOf(loop, Follow, ReducedTransition.Fade));
        }
    }
}
