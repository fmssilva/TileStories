using NUnit.Framework;
using UnityEngine;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Tier-0 tests for the pure-static zoom math in ARZoomController/ARZoomMath.
    // No scene, no input devices, no ARZoomController instance needed -- mirrors
    // LODController's static-method testability contract (spec section 9).
    [Category("Wall")]
    public class ARZoomMathTests
    {
        // Defaults mirror the LivingRoom/WallConfigData defaults: min=1, max=4,
        // step=1.5, levels=2. With step=1.5 the discrete levels are [1.0, 1.5, 2.25].
        private const float Min = 1f;
        private const float Max = 4f;
        private const float Step = 1.5f;
        private const int Levels = 2;

        [Test]
        public void ComputeTapLevels_StandardConfig()
        {
            // 1.0 * 1.5^0 = 1.0 ; 1.0 * 1.5^1 = 1.5 ; 1.0 * 1.5^2 = 2.25 ; all in range.
            float[] levels = ARZoomMath.ComputeTapLevels(Step, Levels, Min, Max);
            Assert.That(levels, Is.EqualTo(new[] { 1.0f, 1.5f, 2.25f }));
        }

        [Test]
        public void ComputeTapLevels_ClampedAndCollapsedAtMax()
        {
            // [1.0, 3.0, 4.0] -- 3.0 ok, 9.0 clamped to 4.0 (distinct from 3.0).
            float[] levels = ARZoomMath.ComputeTapLevels(3f, 2, Min, Max);
            Assert.That(levels, Is.EqualTo(new[] { 1.0f, 3.0f, 4.0f }));
        }

        [Test]
        public void ComputeTapLevels_ClampsAtMin()
        {
            // step=0.5, tapLevels=2: 0.5 and 0.25 both below min(1) -> clamped to 1.0,
            // collapsed (not distinct) -> just base level.
            float[] levels = ARZoomMath.ComputeTapLevels(0.5f, 2, Min, Max);
            Assert.That(levels, Is.EqualTo(new[] { 1.0f }));
        }

        [Test]
        public void ComputeTapLevels_GuardsNonPositiveStep()
        {
            Assert.That(ARZoomMath.ComputeTapLevels(0f, Levels, Min, Max), Is.EqualTo(new[] { 1.0f }));
            Assert.That(ARZoomMath.ComputeTapLevels(-1f, Levels, Min, Max), Is.EqualTo(new[] { 1.0f }));
        }

        [Test]
        public void ComputeTapLevels_GuardsNegativeLevels()
        {
            Assert.That(ARZoomMath.ComputeTapLevels(Step, -5, Min, Max), Is.EqualTo(new[] { 1.0f }));
        }

        [Test]
        public void ComputeTapLevels_BaseAlwaysFirst()
        {
            float[] levels = ARZoomMath.ComputeTapLevels(Step, Levels, Min, Max);
            Assert.That(levels[0], Is.EqualTo(1.0f).Within(1e-6f));
        }

        [Test]
        public void NextTapLevel_CyclesForwardAndWrapsToBase()
        {
            // 1.0 -> 1.5 -> 2.25 -> 1.0 (3rd tap returns to base, per config comment)
            float a = ARZoomMath.NextTapLevel(1.0f, Step, Levels, Min, Max);
            float b = ARZoomMath.NextTapLevel(a, Step, Levels, Min, Max);
            float c = ARZoomMath.NextTapLevel(b, Step, Levels, Min, Max);
            Assert.That(a, Is.EqualTo(1.5f).Within(1e-5f));
            Assert.That(b, Is.EqualTo(2.25f).Within(1e-5f));
            Assert.That(c, Is.EqualTo(1.0f).Within(1e-5f));
        }

        [Test]
        public void NextTapLevel_NoWrap_CapsAtMax()
        {
            // + button (wrap:false): at max already -> stays at max (no jarring wrap to base).
            Assert.That(ARZoomMath.NextTapLevel(2.25f, Step, Levels, Min, Max, wrap: false), Is.EqualTo(2.25f).Within(1e-5f));
            // one step below max advances to max.
            Assert.That(ARZoomMath.NextTapLevel(1.5f, Step, Levels, Min, Max, wrap: false), Is.EqualTo(2.25f).Within(1e-5f));
            // 2.0 snaps nearest to 2.25, then caps at max (no wrap to base).
            Assert.That(ARZoomMath.NextTapLevel(2.0f, Step, Levels, Min, Max, wrap: false), Is.EqualTo(2.25f).Within(1e-5f));
        }

        [Test]
        public void NextTapLevel_NoWrap_FromBelowAdvances()
        {
            Assert.That(ARZoomMath.NextTapLevel(1.0f, Step, Levels, Min, Max, wrap: false), Is.EqualTo(1.5f).Within(1e-5f));
        }

        [Test]
        public void PreviousTapLevel_RetreatsOneLevel()
        {
            Assert.That(ARZoomMath.PreviousTapLevel(2.25f, Step, Levels, Min, Max), Is.EqualTo(1.5f).Within(1e-5f));
            Assert.That(ARZoomMath.PreviousTapLevel(1.5f, Step, Levels, Min, Max), Is.EqualTo(1.0f).Within(1e-5f));
            Assert.That(ARZoomMath.PreviousTapLevel(1.4f, Step, Levels, Min, Max), Is.EqualTo(1.0f).Within(1e-5f));
        }

        [Test]
        public void PreviousTapLevel_AtBaseStaysBase()
        {
            Assert.That(ARZoomMath.PreviousTapLevel(1.0f, Step, Levels, Min, Max), Is.EqualTo(1.0f).Within(1e-5f));
            Assert.That(ARZoomMath.PreviousTapLevel(1.2f, Step, Levels, Min, Max), Is.EqualTo(1.0f).Within(1e-5f));
            Assert.That(ARZoomMath.PreviousTapLevel(1.4f, Step, Levels, Min, Max), Is.EqualTo(1.0f).Within(1e-5f));
        }

        [Test]
        public void NextDoubleTapTarget_TogglesBaseToMax()
        {
            // near base (1.0) -> max; anything else -> base.
            Assert.That(ARZoomMath.NextDoubleTapTarget(1.0f, Min, Max), Is.EqualTo(Max).Within(1e-5f));
            Assert.That(ARZoomMath.NextDoubleTapTarget(4.0f, Min, Max), Is.EqualTo(1.0f).Within(1e-5f));
            Assert.That(ARZoomMath.NextDoubleTapTarget(2.0f, Min, Max), Is.EqualTo(1.0f).Within(1e-5f));
        }

        [Test]
        public void NextDoubleTapTarget_FarFromMaxIsStillBase()
        {
            // 3.9 is NOT near base, so double-tap goes back to base (not max).
            Assert.That(ARZoomMath.NextDoubleTapTarget(3.9f, Min, Max), Is.EqualTo(1.0f).Within(1e-5f));
        }

        [Test]
        public void ApplyPinchScale_ClampsToRange()
        {
            // 3.5 * 2 = 7 -> clamped to max 4
            Assert.That(ARZoomMath.ApplyPinchScale(3.5f, 2f, Min, Max), Is.EqualTo(Max).Within(1e-5f));
            // 1.5 * 0.1 = 0.15 -> clamped to min 1
            Assert.That(ARZoomMath.ApplyPinchScale(1.5f, 0.1f, Min, Max), Is.EqualTo(Min).Within(1e-5f));
            // in-range multiplication unchanged
            Assert.That(ARZoomMath.ApplyPinchScale(2.0f, 1.5f, Min, Max), Is.EqualTo(3.0f).Within(1e-5f));
        }

        [Test]
        public void AnimatedZoom_LastsExactlyTheTransition_ThenSitsOnTheTarget()
        {
            // Transition (s) = 0.4: start at 0, halfway at 0.2 (eased, symmetric), target exactly at 0.4 and after
            Assert.That(ARZoomMath.AnimatedZoom(1f, 2f, 0f, 0.4f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ARZoomMath.AnimatedZoom(1f, 2f, 0.2f, 0.4f), Is.EqualTo(1.5f).Within(1e-5f));
            Assert.That(ARZoomMath.AnimatedZoom(1f, 2f, 0.4f, 0.4f), Is.EqualTo(2f).Within(1e-5f));
            Assert.That(ARZoomMath.AnimatedZoom(1f, 2f, 9f, 0.4f), Is.EqualTo(2f).Within(1e-5f), "never overshoots");
        }

        [Test]
        public void AnimatedZoom_IsTheSameAtAnyFrameRate_AndMovesOneWay()
        {
            // the value depends on elapsed time only, so 30 and 120 fps agree at the same moment
            float at30 = 0f, at120 = 0f;
            for (int i = 0; i < 3; i++) at30 += 1f / 30f;
            for (int i = 0; i < 12; i++) at120 += 1f / 120f;
            Assert.That(ARZoomMath.AnimatedZoom(3f, 1f, at30, 0.25f), Is.EqualTo(ARZoomMath.AnimatedZoom(3f, 1f, at120, 0.25f)).Within(1e-4f));
            float previous = 3f;
            for (float t = 0f; t <= 0.25f; t += 0.01f)
            {
                float z = ARZoomMath.AnimatedZoom(3f, 1f, t, 0.25f);
                Assert.That(z, Is.LessThanOrEqualTo(previous + 1e-6f), "zooming out never turns back");
                previous = z;
            }
        }

        [Test]
        public void AnimatedZoom_InstantWhenTheTransitionIsZeroOrLess()
        {
            Assert.That(ARZoomMath.AnimatedZoom(1f, 2f, 0f, 0f), Is.EqualTo(2f).Within(1e-5f));
            Assert.That(ARZoomMath.AnimatedZoom(1f, 2f, 0f, -1f), Is.EqualTo(2f).Within(1e-5f));
        }

        // --- Task 5.2 (2.4-m): gesture pure-math helpers, Tier-0 ---

        [Test]
        public void IsDoubleTapOK_true_insideWindowAndWithinTolerance()
        {
            // second tap 0.1s after first, only 10px away -> qualifies.
            Assert.IsTrue(ARZoomMath.IsDoubleTapOK(0.1f, new Vector2(10f, 0f), 0.3f, 50f));
        }

        [Test]
        public void IsDoubleTapOK_false_WhenJustOverWindow()
        {
            // first tap was 0.4s ago (> 0.3s window) -> not a double tap.
            Assert.IsFalse(ARZoomMath.IsDoubleTapOK(0.4f, new Vector2(5f, 0f), 0.3f, 50f));
        }

        [Test]
        public void IsDoubleTapOK_false_WhenSecondTapTooFar()
        {
            // 200px away from the first tap -> a drag, not a double tap.
            Assert.IsFalse(ARZoomMath.IsDoubleTapOK(0.1f, new Vector2(200f, 0f), 0.3f, 50f));
        }

        [Test]
        public void IsDoubleTapOK_false_WhenBothWindowAndSpaceAreViolated()
        {
            Assert.IsFalse(ARZoomMath.IsDoubleTapOK(0.9f, new Vector2(300f, 300f), 0.3f, 50f));
        }

        [Test]
        public void IsDoubleTapOK_false_ZeroOrNegativeWindow_RejectsAll()
        {
            // a 0-second window must never accept a real (positive, nonzero) delay.
            Assert.IsFalse(ARZoomMath.IsDoubleTapOK(0.0f, Vector2.zero, 0f, 50f));
            Assert.IsFalse(ARZoomMath.IsDoubleTapOK(0.1f, Vector2.zero, -1f, 50f));
        }

        [Test]
        public void IsDoubleTapOK_false_ZeroTolerance_RequiresCoLocated()
        {
            // tolerance 0 means only a physically identical tap point qualifies.
            Assert.IsTrue(ARZoomMath.IsDoubleTapOK(0.1f, Vector2.zero, 0.3f, 0f));
            Assert.IsFalse(ARZoomMath.IsDoubleTapOK(0.1f, new Vector2(1f, 0f), 0.3f, 0f));
        }

        [Test]
        public void PinchScaleForDelta_SpreadingGivesGreaterThanOne()
        {
            // fingers spread: distance grows 60 -> 120 => scale 2x.
            Assert.That(ARZoomMath.PinchScaleForDelta(60f, 120f), Is.EqualTo(2f).Within(1e-5f));
        }

        [Test]
        public void PinchScaleForDelta_PinchingGivesLessThanOne()
        {
            // fingers come together: 120 -> 60 => scale 0.5x.
            Assert.That(ARZoomMath.PinchScaleForDelta(120f, 60f), Is.EqualTo(0.5f).Within(1e-5f));
        }

        [Test]
        public void PinchScaleForDelta_FirstFrame_NoChange_WhenNoPriorDistance()
        {
            // prev<=0 means no pinch in flight yet -> 1 (no change), not NaN/inf/0.
            Assert.That(ARZoomMath.PinchScaleForDelta(-1f, 80f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ARZoomMath.PinchScaleForDelta(0f, 80f), Is.EqualTo(1f).Within(1e-5f));
        }
    }
}
