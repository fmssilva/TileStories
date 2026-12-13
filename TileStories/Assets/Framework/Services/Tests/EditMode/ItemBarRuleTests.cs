using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The item bar's arithmetic: the thumbs' window, "n of N", the clamped step.
    [Category("Services")]
    public class ItemBarRuleTests
    {
        [Test]
        public void TheWindow_StaysRoundTheCurrentItem_PressedAgainstEitherEnd()
        {
            var mid = ItemBarRule.Of(12, 5, 5);
            Assert.AreEqual((3, 5, 5), (mid.First, mid.Count, mid.Current), "centred on the 6th");
            var start = ItemBarRule.Of(12, 0, 5);
            Assert.AreEqual((0, 5), (start.First, start.Count), "pressed against the start");
            var end = ItemBarRule.Of(12, 11, 5);
            Assert.AreEqual((7, 5), (end.First, end.Count), "pressed against the end");
            var few = ItemBarRule.Of(3, 1, 5);
            Assert.AreEqual((0, 3), (few.First, few.Count), "a short list shows whole");
        }

        [Test]
        public void TheCount_IsTheOpenedList_TwoOfFiveWhenFiltered()
        {
            var all = ItemBarRule.Of(12, 2, 5);
            Assert.AreEqual((3, 12), (all.Position, all.Total), "3 of 12");
            var filtered = ItemBarRule.Of(5, 1, 5);
            Assert.AreEqual((2, 5), (filtered.Position, filtered.Total), "2 of 5");
        }

        [Test]
        public void TheStep_IsClampedAtBothEnds_NeverWraps()
        {
            Assert.AreEqual(4, ItemBarRule.Next(3, 5, 1));
            Assert.AreEqual(4, ItemBarRule.Next(4, 5, 1), "the last stays the last");
            Assert.AreEqual(0, ItemBarRule.Next(0, 5, -1), "the first stays the first");
            Assert.AreEqual(-1, ItemBarRule.Next(0, 0, 1), "an empty list");
        }

        [Test]
        public void AnEmptyList_OrOneOutside_HasNoCurrentItem()
        {
            var empty = ItemBarRule.Of(0, 0, 5);
            Assert.AreEqual((0, 0, -1, 0, 0), (empty.First, empty.Count, empty.Current, empty.Position, empty.Total));
            Assert.AreEqual(9, ItemBarRule.Of(9, 20, 5).Position, "clamped into the list");
            Assert.AreEqual((0, 2), (ItemBarRule.Position(-1, 5), ItemBarRule.Position(1, 5)));
        }
    }
}
