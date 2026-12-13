using NUnit.Framework;
using TileStories.LookKit;

namespace TileStories.Editor.Tests
{
    // What the path line reads (AP1b, NB-79..81): PathCrumbFitRule.Parts over Fit -- the base alone on the root, «Home › <place>» on a child
    // page, «Home › <place> › … › <previous>» on a longer path, the place gone into «…» when the line is short; never the current page.
    [Category("Services")]
    public class PathLineRuleTests
    {
        private const float Sep = 10f, Dots = 14f, Home = 38f;

        private static string Read(string place, string previous, int pages, bool skipped, float room, float placeW = 60f, float previousW = 80f)
        {
            var fit = PathCrumbFitRule.Fit(Home, place == "" ? 0f : placeW, previous == "" ? 0f : previousW, Dots, Sep, room, skipped);
            return string.Join(" › ", PathCrumbFitRule.Parts("Home", place, previous, pages, fit));
        }

        [Test]
        public void TheRoot_ReadsTheBaseAlone() => Assert.AreEqual("Home", Read("", "", 1, false, 300f));

        [Test]
        public void AChildPage_ReadsTheBaseAndThePlace() => Assert.AreEqual("Home › Ribeira Palace", Read("Ribeira Palace", "", 2, false, 300f));

        [Test]
        public void ALongerPath_SkipsTheMiddle_AndEndsWithThePageBefore() =>
            Assert.AreEqual("Home › Ribeira Palace › … › St George's Castle", Read("Ribeira Palace", "St George's Castle", 4, true, 300f));

        [Test]
        public void AShortLine_ThePlaceJoinsTheEllipsis_TheBaseAndThePreviousStay()
        {
            string line = Read("Ribeira Palace", "St George's Castle", 4, true, 154f, placeW: 90f, previousW: 120f);
            StringAssert.StartsWith("Home › ", line, "the base is never cut");
            StringAssert.EndsWith("… › St George's Castle", line, "the previous stays last");
        }
    }
}
