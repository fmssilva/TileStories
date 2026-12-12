using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // GridScaleRule (MD-248, 268, 280, 338, 451): on the screen the pinched or the kit's columns; in the dock the height decides (3 from the
    // first break, 4 below it, the strip below the second or in landscape) until the visitor pinches, then only the strip break stays.
    [Category("Media")]
    public class GridScaleRuleTests
    {
        private static readonly float[] Breaks = { 400f, 280f };

        private static (GridLayout, int) Dock(float pt, bool landscape = false, int pinned = 0, float[] breaks = null) =>
            GridScaleRule.Of(true, pt, landscape, 2, pinned, breaks ?? Breaks);

        [Test]
        public void InTheDock_TheHeightDecides()
        {
            Assert.AreEqual((GridLayout.Grid, 3), Dock(440));
            Assert.AreEqual((GridLayout.Grid, 3), Dock(400), "the break itself is the tall side");
            Assert.AreEqual((GridLayout.Grid, 4), Dock(300));
            Assert.AreEqual((GridLayout.Grid, 4), Dock(280), "the second break itself is still a grid");
            Assert.AreEqual((GridLayout.Strip, 0), Dock(260));
            Assert.AreEqual((GridLayout.Strip, 0), Dock(500, landscape: true), "a phone on its side: the strip");
        }

        [Test]
        public void AfterAPinch_TheVisitorsColumnsWin_OnlyTheStripBreakStays()
        {
            Assert.AreEqual((GridLayout.Grid, 1), Dock(300, pinned: 1));
            Assert.AreEqual((GridLayout.Grid, 6), Dock(440, pinned: 6));
            Assert.AreEqual((GridLayout.Strip, 0), Dock(260, pinned: 1), "pinched or not, below 280 pt it is the strip");
            Assert.AreEqual((GridLayout.Strip, 0), Dock(500, landscape: true, pinned: 3));
        }

        [Test]
        public void OnTheScreen_ThePinchedOrTheKitsColumns_NeverTheStrip()
        {
            Assert.AreEqual((GridLayout.Grid, 2), GridScaleRule.Of(false, 0, false, 2, 0, Breaks));
            Assert.AreEqual((GridLayout.Grid, 5), GridScaleRule.Of(false, 0, false, 2, 5, Breaks));
            Assert.AreEqual((GridLayout.Grid, 2), GridScaleRule.Of(false, 100, true, 2, 0, Breaks), "the dock's height and landscape are not the screen's");
        }

        [Test]
        public void TheBreaks_AreTheKitsPair_AnythingElseReadsAsTheFrameworks()
        {
            Assert.AreEqual((GridLayout.Grid, 3), Dock(430, breaks: new[] { 420f, 260f }));
            Assert.AreEqual((GridLayout.Grid, 4), Dock(300, breaks: new[] { 420f, 260f }));
            Assert.AreEqual((GridLayout.Strip, 0), Dock(250, breaks: new[] { 420f, 260f }));
            Assert.AreEqual((GridLayout.Strip, 0), Dock(260, breaks: new[] { 300f, 320f }), "not first > second: 400 / 280");
            Assert.AreEqual((GridLayout.Grid, 3), Dock(400, breaks: new float[0]));
            Assert.AreEqual((GridLayout.Grid, 4), Dock(300, breaks: null));
            CollectionAssert.AreEqual(new[] { 400f, 280f }, GridScaleRule.Breaks(new[] { 100f, 100f }));
        }
    }
}
