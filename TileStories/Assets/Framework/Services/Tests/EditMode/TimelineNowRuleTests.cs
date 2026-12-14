using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // TimelineNowRule (MD-21, MD-600): the lane under the now line, and which lanes are one line.
    [Category("Services")]
    public class TimelineNowRuleTests
    {
        // three lanes: 0-100, 100-300 (open, tall), 320-380 (a 20 gap before it)
        private static readonly float[] Tops = { 0f, 100f, 320f };
        private static readonly float[] Heights = { 100f, 200f, 60f };

        [Test]
        public void NowLane_IsTheLaneUnderTheLine_ScrollMovesIt()
        {
            Assert.AreEqual(0, TimelineNowRule.NowLane(Tops, Heights, 0f, 50f));
            Assert.AreEqual(1, TimelineNowRule.NowLane(Tops, Heights, 100f, 50f), "scrolled 100: content y 150");
            Assert.AreEqual(2, TimelineNowRule.NowLane(Tops, Heights, 300f, 50f), "content y 350");
        }

        [Test]
        public void NowLane_ABoundaryBelongsToTheLaneThatStartsThere_AGapToTheLaneAbove()
        {
            Assert.AreEqual(1, TimelineNowRule.NowLane(Tops, Heights, 0f, 100f));
            Assert.AreEqual(0, TimelineNowRule.NowLane(Tops, Heights, 0f, 99.9f));
            Assert.AreEqual(1, TimelineNowRule.NowLane(Tops, Heights, 0f, 310f), "in the gap between lanes 1 and 2");
        }

        [Test]
        public void NowLane_AboveTheFirstIsTheFirst_BelowTheLastIsTheLast()
        {
            Assert.AreEqual(0, TimelineNowRule.NowLane(Tops, Heights, -40f, 10f), "overscroll above the first");
            Assert.AreEqual(2, TimelineNowRule.NowLane(Tops, Heights, 900f, 50f));
            Assert.AreEqual(0, TimelineNowRule.NowLane(new[] { 30f, 130f }, new[] { 100f, 100f }, 0f, 0f), "the line above the first lane's top");
        }

        [Test]
        public void NowLane_NoLanes_IsMinusOne_AndAShorterListWins()
        {
            Assert.AreEqual(-1, TimelineNowRule.NowLane(null, null, 0f, 0f));
            Assert.AreEqual(-1, TimelineNowRule.NowLane(new float[0], new float[0], 0f, 0f));
            Assert.AreEqual(1, TimelineNowRule.NowLane(Tops, new[] { 100f, 200f }, 900f, 50f), "heights list has 2: the third lane is not counted");
        }

        [Test]
        public void Collapsed_OnlyTheNowLaneOpens()
        {
            Assert.IsFalse(TimelineNowRule.Collapsed(2, 2));
            Assert.IsTrue(TimelineNowRule.Collapsed(0, 2));
            Assert.IsTrue(TimelineNowRule.Collapsed(3, 2));
            Assert.IsTrue(TimelineNowRule.Collapsed(0, -1), "no now lane: every lane is a line");
        }
    }
}
