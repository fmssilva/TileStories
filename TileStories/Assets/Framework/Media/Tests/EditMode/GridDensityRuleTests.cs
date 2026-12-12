using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // GridDensityRule (MD-133, 323, 338, 451): the pinch's scale snaps the grid to the nearest 1-6 columns (a spread = fewer, larger
    // tiles); from 4 columns the small tiles keep only the kind's mark.
    [Category("Media")]
    public class GridDensityRuleTests
    {
        [TestCase(2, 2f, 1)]
        [TestCase(2, 0.5f, 4)]
        [TestCase(2, 0.25f, 6)]
        [TestCase(2, 0.1f, 6)]
        [TestCase(2, 1.1f, 2)]
        [TestCase(2, 1f, 2)]
        [TestCase(2, 8f, 1)]
        [TestCase(6, 0.5f, 6)]
        [TestCase(1, 0.5f, 2)]
        public void TheNearestWholeColumnCount_FromOneToSix(int start, float scale, int expected) =>
            Assert.AreEqual(expected, GridDensityRule.Columns(start, scale));

        [Test]
        public void ABadScale_KeepsTheStart_AndAStartOutsideTheRangeIsClamped()
        {
            Assert.AreEqual(3, GridDensityRule.Columns(3, 0f));
            Assert.AreEqual(3, GridDensityRule.Columns(3, -1f));
            Assert.AreEqual(6, GridDensityRule.Columns(9, 1f));
            Assert.AreEqual(1, GridDensityRule.Columns(0, 1f));
        }

        [Test]
        public void OnlyTheMark_FromFourColumns()
        {
            Assert.IsFalse(GridDensityRule.MarkOnly(3));
            Assert.IsTrue(GridDensityRule.MarkOnly(4));
            Assert.IsTrue(GridDensityRule.MarkOnly(6));
        }
    }
}
