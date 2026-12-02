using System.Collections.Generic;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The Gallery by date (GalleryOrderRule). Ports the Gallery clause of tests/test14t.js [session]'s third check (its pairs
    // clause is Games', PORT_MAP.md).
    [Category("WallTime")]
    public class WallTimeGalleryOrderRuleTests
    {
        // test14t's records: a 1890, b c. 1662, c today, n none
        private static DepictsSource RecordOf(string item)
        {
            string depicts = item == "a" ? "1890" : item == "b" ? "c. 1662" : item == "c" ? "today" : null;
            return depicts == null ? null : new DepictsSource(item, "picture", "", "", "", depicts);
        }

        // Lab test14t [session] the Gallery by date (c. 1662, 1890, today, then the undated one) with its year band
        [Test]
        public void ByDate_DatedFirstInTheirOrder_ThenTheUndated_WithItsYearBand()
        {
            var items = new List<string> { "a", "b", "n", "c" };
            CollectionAssert.AreEqual(new[] { "b", "a", "c", "n" }, GalleryOrderRule.ByDate(items, RecordOf, LabWallTimeFixture.NowYear));
            CollectionAssert.AreEqual(new[] { "1637", "1890", "today" }, GalleryOrderRule.Years(items, RecordOf, LabWallTimeFixture.NowYear));
        }
    }
}
