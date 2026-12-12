using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The animated icons' timing (U-MD2a, MD-137/341/386): the Animate icon's 6 frames, 0.9 s, 2 loops, resting on the 3rd.
    [Category("Services")]
    public class AnimatedIconRuleTests
    {
        private static readonly AnimatedIcon Animate = AnimatedIconRule.Animate;

        [Test]
        public void TheAnimateIcon_IsSixFrames_PointNineSeconds_TwoLoops_RestingOnTheThird()
        {
            Assert.AreEqual((6, 0.9f, 2, 2), (Animate.Frames, Animate.Cycle, Animate.Loops, Animate.Rest));
            Assert.AreEqual(1.8f, AnimatedIconRule.Ends(Animate), 1e-5f);
        }

        [Test]
        public void TheFrame_FollowsTheClock_ThenRests()
        {
            Assert.AreEqual(0, AnimatedIconRule.FrameAt(0f, Animate, false));
            Assert.AreEqual(1, AnimatedIconRule.FrameAt(0.16f, Animate, false));
            Assert.AreEqual(5, AnimatedIconRule.FrameAt(0.89f, Animate, false));
            Assert.AreEqual(0, AnimatedIconRule.FrameAt(0.91f, Animate, false), "the second loop starts again");
            Assert.AreEqual(5, AnimatedIconRule.FrameAt(1.79f, Animate, false));
            Assert.AreEqual(2, AnimatedIconRule.FrameAt(1.9f, Animate, false), "after 2 loops it rests on the 3rd frame");
            Assert.AreEqual(2, AnimatedIconRule.FrameAt(60f, Animate, false));
        }

        [Test]
        public void ReduceMotion_ShowsTheRestFrame_AtOnce()
        {
            Assert.AreEqual(2, AnimatedIconRule.FrameAt(0.1f, Animate, true));
            Assert.AreEqual(2, AnimatedIconRule.FrameAt(0f, Animate, true));
        }

        [Test]
        public void ADefinitionWithNoFrames_RestsAndNeverDividesByZero() =>
            Assert.AreEqual(0, AnimatedIconRule.FrameAt(1f, new AnimatedIcon(0, 0f, 1, 0), false));
    }
}
