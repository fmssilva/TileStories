// The animated icons' timing: an endless loop with an optional hold.
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class AnimatedIconRuleTests
    {
        private static readonly AnimatedIcon Animate = AnimatedIconRule.Animate;
        private static readonly AnimatedIcon Wall = AnimatedIconRule.OnTheWall;

        [Test]
        public void TheAnimateIcon_IsEightFrames_AtItsStep_NoHold()
        {
            Assert.AreEqual((8, 0.15f, 0, 0f), (Animate.Frames, Animate.Step, Animate.Rest, Animate.Hold));
            Assert.AreEqual(1.2f, Animate.Cycle, 1e-5f);
        }

        [Test]
        public void TheFrame_FollowsTheClock_AndLoopsForEver()
        {
            Assert.AreEqual(0, AnimatedIconRule.FrameAt(0f, Animate, false));
            Assert.AreEqual(1, AnimatedIconRule.FrameAt(0.16f, Animate, false));
            Assert.AreEqual(7, AnimatedIconRule.FrameAt(1.19f, Animate, false));
            Assert.AreEqual(0, AnimatedIconRule.FrameAt(1.21f, Animate, false), "the next loop starts again");
            Assert.AreEqual(AnimatedIconRule.FrameAt(0.5f, Animate, false), AnimatedIconRule.FrameAt(0.5f + 50 * Animate.Cycle, Animate, false), "it never stops");
        }

        [Test]
        public void TheHold_ShowsTheRestFrame_AtTheEndOfEachLoop()
        {
            float played = Wall.Frames * Wall.Step;
            Assert.AreEqual(Wall.Frames - 1, AnimatedIconRule.FrameAt(played - 0.01f, Wall, false));
            Assert.AreEqual(Wall.Rest, AnimatedIconRule.FrameAt(played + Wall.Hold / 2f, Wall, false), "held on the rest frame");
            Assert.AreEqual(0, AnimatedIconRule.FrameAt(Wall.Cycle + 0.01f, Wall, false), "then plays again");
        }

        [Test]
        public void ReduceMotion_ShowsTheRestFrame_AtOnce()
        {
            foreach (var icon in new[] { Animate, Wall, AnimatedIconRule.Compose, AnimatedIconRule.Searching })
            {
                Assert.AreEqual(icon.Rest, AnimatedIconRule.FrameAt(0.1f, icon, true));
                Assert.AreEqual(icon.Rest, AnimatedIconRule.FrameAt(7f, icon, true));
            }
        }

        [Test]
        public void ADefinitionWithNoFrames_RestsAndNeverDividesByZero() =>
            Assert.AreEqual(0, AnimatedIconRule.FrameAt(1f, new AnimatedIcon(0, 0f, 0), false));

        [Test]
        public void EveryLoopingFunction_HasAllItsFrames_AndItsRestIsOneOfThem()
        {
            var loops = TsIcons.All.Where(f => f.Frames.HasValue).ToList();
            CollectionAssert.AreEquivalent(new[] { TsIcons.Animate, TsIcons.Compose, TsIcons.OnTheWall, TsIcons.ArSearching }, loops.Select(f => f.Id));
            foreach (var fn in loops)
            {
                var icon = fn.Frames.Value;
                Assert.That(icon.Rest >= 0 && icon.Rest < icon.Frames, fn.Id + ": the rest frame is a frame");
                for (int f = 0; f < icon.Frames; f++)
                    Assert.IsTrue(UiIcons.Has(UiIcons.FrameKey(fn.Drawing, f)), fn.Id + ": frame " + f);
                Assert.IsFalse(UiIcons.Has(UiIcons.FrameKey(fn.Drawing, icon.Frames)), fn.Id + ": no frame past the loop");
            }
        }
    }
}
