// Motion and media maths of the composed blocks, pure.
// Every expectation is worked out from the rule's own constants.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class ElementMotionRuleTests
    {
        private const float View = 844f;

        [Test]
        public void ARow_HasEnteredTheView_OnceItsTopCrossesTheEnterLine_AndUntilItIsWhollyAbove()
        {
            float line = View * ElementMotionRule.EnterLine;
            Assert.IsFalse(ElementMotionRule.Entered(line + 1f, line + 200f, View), "its top under the line: not yet");
            Assert.IsFalse(ElementMotionRule.Entered(line + 0.5f, line + 200f, View), "half a pixel under the line: not yet");
            Assert.IsTrue(ElementMotionRule.Entered(line - 0.5f, line + 200f, View), "half a pixel above the line: entered");
            Assert.IsTrue(ElementMotionRule.Entered(line - 1f, line + 200f, View), "just above the line: entered");
            Assert.IsTrue(ElementMotionRule.Entered(-150f, 10f, View), "scrolled mostly past but still showing: entered");
            Assert.IsFalse(ElementMotionRule.Entered(-300f, -1f, View), "wholly above the view (a jump went past it): not entered");
            Assert.IsFalse(ElementMotionRule.Entered(10f, 50f, 0f), "no view measured: never");
            Assert.IsFalse(ElementMotionRule.Entered(float.NaN, 50f, View), "not laid out: never");
        }

        [Test]
        public void RowsEnteringTogether_FollowOneByOne_TheWaitCappedAtFiveSteps()
        {
            Assert.AreEqual(0f, ElementMotionRule.StaggerDelay(0), "the first starts at once");
            for (int order = 1; order <= ElementMotionRule.MaxStaggerSteps; order++)
                Assert.AreEqual(order * ElementMotionRule.Stagger, ElementMotionRule.StaggerDelay(order), 1e-5f, "row " + order);
            Assert.AreEqual(ElementMotionRule.StaggerDelay(ElementMotionRule.MaxStaggerSteps), ElementMotionRule.StaggerDelay(12), "the twelfth waits no longer than the fifth");
            Assert.AreEqual(0f, ElementMotionRule.StaggerDelay(-3), "never a negative wait");
        }

        [Test]
        public void AReveal_FadesInAndRises_Decelerating_ToRestAtItsDuration_AndStrongTravelsTwiceAsFar()
        {
            Assert.AreEqual(0f, ElementMotionRule.RevealProgress(0f));
            Assert.AreEqual(0f, ElementMotionRule.RevealProgress(-1f), "before it starts (a staggered row waiting)");
            Assert.AreEqual(1f, ElementMotionRule.RevealProgress(ElementMotionRule.RevealDuration), 1e-5f);
            Assert.AreEqual(1f, ElementMotionRule.RevealProgress(10f), "and stays at rest");
            Assert.Greater(ElementMotionRule.RevealProgress(ElementMotionRule.RevealDuration / 3f), 0.5f, "decelerating: past half in the first third");

            float lastOpacity = -1f, lastRise = float.MaxValue;
            for (int f = 0; f <= 10; f++)
            {
                float t = f * 0.1f;
                var (opacity, offset) = ElementMotionRule.EnterPose(ElementOptions.MotionReveal, ElementOptions.StrengthSubtle, ElementMotionRule.RevealProgress(t));
                Assert.GreaterOrEqual(opacity, lastOpacity, "frame " + f + ": the opacity never drops");
                Assert.LessOrEqual(offset.y, lastRise, "frame " + f + ": the rise never grows");
                Assert.AreEqual(0f, offset.x, "a reveal only rises");
                if (t >= ElementMotionRule.RevealDuration) Assert.AreEqual((1f, Vector2.zero), (opacity, offset), "frame " + f + ": at rest");
                lastOpacity = opacity;
                lastRise = offset.y;
            }
            Assert.AreEqual((0f, new Vector2(0f, ElementMotionRule.RevealRise)), ElementMotionRule.EnterPose(ElementOptions.MotionReveal, ElementOptions.StrengthSubtle, 0f), "before: hidden, RevealRise below its place");
            Assert.AreEqual(ElementMotionRule.RevealRise * ElementMotionRule.StrongFactor,
                ElementMotionRule.EnterPose(ElementOptions.MotionReveal, ElementOptions.StrengthStrong, 0f).Offset.y, "strong: twice the rise");
            Assert.AreEqual(new Vector2(-ElementMotionRule.SlideDistance, 0f), ElementMotionRule.EnterPose(ElementOptions.MotionSlideIn, ElementOptions.StrengthSubtle, 0f).Offset,
                "slide in: from the start side");
            foreach (string still in new[] { ElementOptions.MotionNone, ElementOptions.MotionParallax, ElementOptions.MotionSlowZoom, ElementOptions.MotionPan })
                Assert.AreEqual((1f, Vector2.zero), ElementMotionRule.EnterPose(still, ElementOptions.StrengthStrong, 0f), still + " does not enter: always at rest");
        }

        [Test]
        public void Parallax_MovesThePictureAgainstItsDistanceToTheViewsCentre_InsideItsFramesRoom()
        {
            const float centre = View / 2f, room = 40f;
            Assert.AreEqual(0f, ElementMotionRule.ParallaxOffset(centre, centre, ElementOptions.StrengthSubtle, room), "at the centre: at rest");
            Assert.AreEqual(-200f * ElementMotionRule.ParallaxFactor, ElementMotionRule.ParallaxOffset(centre + 200f, centre, ElementOptions.StrengthSubtle, room), 1e-4f);
            Assert.AreEqual(200f * ElementMotionRule.ParallaxFactor, ElementMotionRule.ParallaxOffset(centre - 200f, centre, ElementOptions.StrengthSubtle, room), 1e-4f);
            Assert.AreEqual(-200f * ElementMotionRule.ParallaxFactor * ElementMotionRule.StrongFactor,
                ElementMotionRule.ParallaxOffset(centre + 200f, centre, ElementOptions.StrengthStrong, room), 1e-4f, "strong: twice");
            Assert.AreEqual(-room, ElementMotionRule.ParallaxOffset(centre + 5000f, centre, ElementOptions.StrengthSubtle, room), "never past the frame's room (no empty edge)");
            Assert.AreEqual(room, ElementMotionRule.ParallaxOffset(centre - 5000f, centre, ElementOptions.StrengthStrong, room));
            Assert.AreEqual(0f, ElementMotionRule.ParallaxOffset(centre + 200f, centre, ElementOptions.StrengthSubtle, 0f), "no room: still");
            Assert.AreEqual(0f, ElementMotionRule.ParallaxOffset(float.NaN, centre, ElementOptions.StrengthSubtle, room), "not laid out: still");
        }

        [Test]
        public void SlowZoomAndPan_GoThereAndBackOncePerPeriod_EasedAtBothEnds_InsideTheRoom()
        {
            Assert.AreEqual(1f, ElementMotionRule.ZoomScale(0f, ElementOptions.StrengthSubtle), 1e-5f, "starts filling the frame");
            Assert.AreEqual(ElementMotionRule.ZoomMax, ElementMotionRule.ZoomScale(ElementMotionRule.ZoomPeriod / 2f, ElementOptions.StrengthSubtle), 1e-5f, "pushed in halfway");
            Assert.AreEqual(1f, ElementMotionRule.ZoomScale(ElementMotionRule.ZoomPeriod, ElementOptions.StrengthSubtle), 1e-5f, "back after one period");
            Assert.AreEqual(1f + (ElementMotionRule.ZoomMax - 1f) * ElementMotionRule.StrongFactor,
                ElementMotionRule.ZoomScale(ElementMotionRule.ZoomPeriod / 2f, ElementOptions.StrengthStrong), 1e-5f, "strong: twice the push-in");
            Assert.Less(ElementMotionRule.ZoomScale(1f, ElementOptions.StrengthSubtle) - 1f, 0.01f, "slow");
            Assert.Greater(ElementMotionRule.ZoomScale(1f, ElementOptions.StrengthSubtle), 1f, "but moving");

            const float room = 30f;
            float travel = room * ElementMotionRule.PanShare;
            Assert.AreEqual(travel, ElementMotionRule.PanOffset(0f, ElementOptions.StrengthSubtle, room), 1e-4f, "starts at one side");
            Assert.AreEqual(-travel, ElementMotionRule.PanOffset(ElementMotionRule.PanPeriod / 2f, ElementOptions.StrengthSubtle, room), 1e-4f, "the other side halfway");
            Assert.AreEqual(-room, ElementMotionRule.PanOffset(ElementMotionRule.PanPeriod / 2f, ElementOptions.StrengthStrong, room), 1e-4f, "strong: the whole room, never past it");
            Assert.AreEqual(0f, ElementMotionRule.PanOffset(3f, ElementOptions.StrengthStrong, 0f), "no room: still");
        }

        [Test]
        public void OnlyOneRowMovesByItself_TheOneInViewNearestTheCentre()
        {
            var rows = new List<(bool, float, float)>
            {
                (false, 1f, 0f),
                (true, 0f, 10f),
                (true, 0.5f, 300f),
                (true, 1f, -120f),
                (true, 1f, 120f),
            };
            Assert.AreEqual(3, ElementMotionRule.Mover(rows));
            rows[3] = (true, 0f, -120f);
            Assert.AreEqual(4, ElementMotionRule.Mover(rows), "the nearest scrolled out: the next nearest takes over");
            Assert.AreEqual(-1, ElementMotionRule.Mover(new List<(bool, float, float)> { (true, 0f, 0f), (false, 1f, 0f) }), "none in view: none moves");
        }

        [Test]
        public void ReduceMotion_LeavesEveryEffectStill()
        {
            foreach (string effect in ElementOptions.Motions)
                Assert.AreEqual(ElementMotionRule.Reduced.Still, ElementMotionRule.ReducedOf(effect), effect);
            Assert.IsTrue(ElementMotionRule.Enters(ElementOptions.MotionReveal) && ElementMotionRule.Enters(ElementOptions.MotionSlideIn));
            Assert.IsTrue(ElementMotionRule.MovesByItself(ElementOptions.MotionSlowZoom) && ElementMotionRule.MovesByItself(ElementOptions.MotionPan));
            Assert.IsFalse(ElementMotionRule.MovesByItself(ElementOptions.MotionParallax), "parallax moves only with the visitor's scroll");
        }

        [Test]
        public void KindOf_NamesTheMotionKindTheGateIsAskedFor_EachEffect()
        {
            Assert.AreEqual(MotionRule.Entrance, ElementMotionRule.KindOf(ElementOptions.MotionReveal));
            Assert.AreEqual(MotionRule.Entrance, ElementMotionRule.KindOf(ElementOptions.MotionSlideIn));
            Assert.AreEqual(MotionRule.ScrollEffect, ElementMotionRule.KindOf(ElementOptions.MotionParallax), "parallax moves with the scroll");
            Assert.AreEqual(MotionRule.AmbientLoop, ElementMotionRule.KindOf(ElementOptions.MotionSlowZoom), "a loop the visitor did not start");
            Assert.AreEqual(MotionRule.AmbientLoop, ElementMotionRule.KindOf(ElementOptions.MotionPan));
            Assert.AreEqual("", ElementMotionRule.KindOf(ElementOptions.MotionNone), "none moves nothing");
            Assert.AreEqual("", ElementMotionRule.KindOf(ElementOptions.MotionAuto), "Auto is resolved before (EffectOf)");
            foreach (string effect in ElementOptions.Motions)
            {
                string kind = ElementMotionRule.KindOf(effect);
                if (kind != "") Assert.DoesNotThrow(() => MotionRule.Of(kind, default, ReducedTransition.Fade), effect + ": a kind MotionRule knows");
            }
        }

        [Test]
        public void CardMotionGate_TheElementMotionAsksTheGate_ReducedStill_CalmNoLoop_FullMoves()
        {
            int Bound(string levelClass)
            {
                var page = new VisualElement();
                if (levelClass != "") page.AddToClassList(levelClass);
                var owner = new VisualElement();
                page.Add(owner);
                var motion = new ElementMotion(owner);
                motion.Bind();
                var picture = new VisualElement();
                foreach (string effect in new[] { ElementOptions.MotionReveal, ElementOptions.MotionParallax, ElementOptions.MotionSlowZoom })
                {
                    var row = new VisualElement();
                    owner.Add(row);
                    motion.Add(row, new[] { picture }, effect, ElementOptions.StrengthSubtle);
                }
                return motion.Count;
            }
            Assert.AreEqual(MotionLevel.Follow, ThemeController.Motion, "precondition: the visitor's level is the full one");
            Assert.AreEqual(0, Bound(UiMotion.ReducedClass), "Reduced: every row still, at rest");
            Assert.AreEqual(2, Bound(UiMotion.CalmClass), "Calm: the reveal and the parallax move, the slow zoom stands");
            Assert.AreEqual(3, Bound(""), "full: all three move");
        }

        [Test]
        public void AFrame_FollowsItsPicturesProportion_BetweenAFourByFivePortraitAndATwoByOnePanorama()
        {
            Assert.AreEqual(16f / 9f, ElementMediaRule.FrameAspect(16f / 9f), 1e-5f, "a wide picture keeps its proportion");
            Assert.AreEqual(4f / 3f, ElementMediaRule.FrameAspect(4f / 3f), 1e-5f, "a 4:3 engraving keeps its proportion");
            Assert.AreEqual(ElementMediaRule.TallestAspect, ElementMediaRule.FrameAspect(0.75f), "a 3:4 portrait print is framed at 4:5");
            Assert.AreEqual(ElementMediaRule.TallestAspect, ElementMediaRule.FrameAspect(0.4f), "a very tall picture: no taller than 4:5");
            Assert.AreEqual(ElementMediaRule.WidestAspect, ElementMediaRule.FrameAspect(4f), "a panorama: no flatter than 2:1");
            Assert.AreEqual(ElementMediaRule.FallbackAspect, ElementMediaRule.FrameAspect(0f), "not loaded: the fallback");
            Assert.AreEqual(ElementMediaRule.FallbackAspect, ElementMediaRule.FrameAspect(float.NaN));
            Assert.AreEqual(179f, ElementMediaRule.ArchRadius(358f, 268f), "an arch: a half circle as wide as the frame");
            Assert.AreEqual(100f, ElementMediaRule.ArchRadius(358f, 100f), "never past the frame's height");
            Assert.AreEqual(0f, ElementMediaRule.ArchRadius(float.NaN, 100f));
        }

        [Test]
        public void ASnappingStrip_RestsOnTheNearestItemStart_AndTheLastAgainstTheEnd()
        {
            var starts = new[] { 0f, 290f, 580f };
            const float content = 870f, viewport = 374f;
            Assert.AreEqual(0f, NavStripRule.SnapOffset(starts, 100f, content, viewport), "nearer the first");
            Assert.AreEqual(290f, NavStripRule.SnapOffset(starts, 200f, content, viewport), "past halfway: the second");
            Assert.AreEqual(NavStripRule.MaxOffset(content, viewport), NavStripRule.SnapOffset(starts, 560f, content, viewport), "the last item: against the end");
            Assert.AreEqual(0f, NavStripRule.SnapOffset(starts, -40f, content, viewport), "dragged past the start: back to it");
            Assert.AreEqual(0f, NavStripRule.SnapOffset(starts, 30f, 300f, viewport), "a strip that fits never moves");
            Assert.AreEqual(50f, NavStripRule.SnapOffset(new float[0], 50f, content, viewport), "no items: where it was (clamped)");
        }
    }
}
