using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using Stop = TileStories.Services.SheetStopRule.Stop;

namespace TileStories.Editor.Tests
{
    // PointTapRule (MD-484, 485, 526): label «entry» (default): a point = selected, a low panel rises to the middle, its entry = its index
    // in the record's points; the same point again closes and the panel goes back to its stop before; another point moves the selection
    // and keeps that first stop; a tap on an entry centres. The other labels only select.
    [Category("Media")]
    public class PointTapRuleTests
    {
        private static MediaRecord Picture()
        {
            var r = new MediaRecord { id = "m_painting_1" };
            r.regions.Add(new MediaRegion { id = "dtower" });
            r.regions.Add(new MediaRegion { id = "torreao" });
            return r;
        }

        [Test]
        public void Entry_ATapSelectsAndRaisesThePanel_ASecondTapClosesBackToTheStopBefore()
        {
            var r = Picture();
            var first = PointTapRule.Tap(r, "", "d:torreao", Stop.Peek, null, PointTapRule.Entry);
            Assert.AreEqual(("d:torreao", (Stop?)Stop.Half, (Stop?)Stop.Peek, 1), (first.Selected, first.PanelStop, first.StopBefore, first.Entry));
            var other = PointTapRule.Tap(r, first.Selected, "d:dtower", first.PanelStop, first.StopBefore, PointTapRule.Entry);
            Assert.AreEqual(("d:dtower", (Stop?)Stop.Half, (Stop?)Stop.Peek, 0), (other.Selected, other.PanelStop, other.StopBefore, other.Entry),
                "another point: the selection moves, the first stop is kept");
            var close = PointTapRule.Tap(r, other.Selected, "d:dtower", other.PanelStop, other.StopBefore, PointTapRule.Entry);
            Assert.AreEqual(("", (Stop?)Stop.Peek, -1), (close.Selected, close.PanelStop, close.Entry), "a second tap closes: back to Peek");

            var full = PointTapRule.Tap(r, "", "d:dtower", Stop.Full, null, "");
            Assert.AreEqual((Stop?)Stop.Full, full.PanelStop, "a panel already high stays (an empty label = entry)");
            var start = PointTapRule.Tap(r, "", "d:dtower", null, null, PointTapRule.Entry);
            Assert.AreEqual((Stop?)Stop.Half, start.PanelStop);
            Assert.IsNull(PointTapRule.Tap(r, start.Selected, "d:dtower", start.PanelStop, start.StopBefore, PointTapRule.Entry).PanelStop,
                "back to the page's own start");
        }

        [Test]
        public void TheOtherLabels_OnlySelect_AndAnEntryTapCentres()
        {
            var r = Picture();
            foreach (string label in new[] { PointTapRule.Controls, PointTapRule.AtPoint, PointTapRule.PanelOnly })
            {
                var tap = PointTapRule.Tap(r, "", "d:dtower", Stop.Peek, null, label);
                Assert.AreEqual(("d:dtower", (Stop?)Stop.Peek), (tap.Selected, tap.PanelStop), label);
                Assert.AreEqual("", PointTapRule.Tap(r, tap.Selected, "d:dtower", tap.PanelStop, tap.StopBefore, label).Selected, label + ": a second tap closes");
            }
            var entry = PointTapRule.EntryTap(r, "d:torreao", Stop.Half, Stop.Peek);
            Assert.AreEqual(("d:torreao", true, 1, (Stop?)Stop.Half), (entry.Selected, entry.Centre, entry.Entry, entry.PanelStop));
            Assert.AreEqual(-1, PointTapRule.IndexOf(r, "p:dtower"), "a region is d:, not p:");
        }
    }
}
