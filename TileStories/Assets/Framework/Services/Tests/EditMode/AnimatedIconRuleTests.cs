using System.Linq;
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

        [Test]
        public void OnTheWall_ADiagonalArrowToAFoldedMap_ItsFramesGoForwardAndBack()
        {
            var tips = Enumerable.Range(0, 6).Select(f => ArrowTip(UiIcons.Of(UiIcons.FrameKey("onWall", f)))).ToArray();
            Assert.AreEqual(UiIcons.Of("onWall"), UiIcons.Of(UiIcons.FrameKey("onWall", AnimatedIconRule.OnTheWall.Rest)), "the still glyph is the rest frame");
            StringAssert.DoesNotContain("<rect", UiIcons.Of("onWall"), "no tiles: a folded map");
            StringAssert.Contains("Z", UiIcons.Of("onWall"), "the map's closed outline");
            for (int f = 1; f < 6; f++)
            {
                float dx = tips[f].x - tips[0].x, dy = tips[f].y - tips[0].y;
                Assert.AreEqual(dx, -dy, 1e-3f, $"frame {f}: along the 45° line");
            }
            Assert.That(tips[0].x < tips[1].x && tips[1].x < tips[2].x && tips[2].x < tips[3].x, "forward to frame 3");
            Assert.That(tips[3].x > tips[4].x && tips[4].x > tips[5].x && tips[5].x > tips[0].x, "and back");
        }

        [Test]
        public void Animate_TheMockupsFilmFrame_ABallThatBouncesAndSquashes()
        {
            string[] frames = Enumerable.Range(0, 6).Select(f => UiIcons.Of(UiIcons.FrameKey("animate", f))).ToArray();
            Assert.AreEqual(UiIcons.Of("animate"), frames[AnimatedIconRule.Animate.Rest], "the still glyph is the rest frame (the 3rd)");
            string film = frames[0].Substring(0, frames[0].IndexOf("<circle", System.StringComparison.Ordinal));
            Assert.IsTrue(frames.All(f => f.StartsWith(film, System.StringComparison.Ordinal)), "one film frame under every ball");
            StringAssert.Contains("M7 3.5v2.1M12 3.5v2.1M17 3.5v2.1M7 18.4v2.1M12 18.4v2.1M17 18.4v2.1", film, "three ticks above, three below");
            float[] heights = frames.Select(f => Ball(f)).ToArray();
            Assert.That(heights[0] > heights[1] && heights[1] > heights[2] && heights[2] < heights[3], "the ball rises to the 3rd frame, then falls");
            StringAssert.DoesNotContain("<circle", frames[4], "frame 5: the ball squashed on the ground");
        }

        [Test]
        public void TurnPhone_APhoneInACirclingArrow()
        {
            string turn = UiIcons.Of("turnPhone");
            StringAssert.Contains("<rect x=\"8\" y=\"2.5\" width=\"8\" height=\"19\"", turn, "the upright phone");
            Assert.AreEqual(2, turn.Split(new[] { "A10.4 3.6" }, System.StringSplitOptions.None).Length - 1, "the ring round it, in two arcs");
            var ops = IconPathRule.Parse(turn);
            Assert.Greater(ops.Max(o => o.X), 21f, "the ring reaches past the phone on the right");
            Assert.Less(ops.Where(o => o.Op != IconOp.Kind.Close).Min(o => o.X), 3f, "and on the left");
        }

        private static UnityEngine.Vector2 ArrowTip(string svg)
        {
            var m = System.Text.RegularExpressions.Regex.Match(svg, "M([0-9.]+) ([0-9.]+)h4.8v4.8");
            Assert.IsTrue(m.Success, "the arrow's head");
            return new UnityEngine.Vector2(float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) + 4.8f,
                float.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture));
        }

        private static float Ball(string svg)
        {
            var m = System.Text.RegularExpressions.Regex.Match(svg, "<circle cx=\"[0-9.]+\" cy=\"([0-9.]+)\"");
            if (!m.Success) m = System.Text.RegularExpressions.Regex.Match(svg, "M[0-9.]+ ([0-9.]+)h[0-9.]+");
            return float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
