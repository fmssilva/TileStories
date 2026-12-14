using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // SubRowFitRule (MD-322): the items that fit whole from their widths, then the next one half under the fade; all fit = no half;
    // none fit = the first is the half one.
    [Category("Services")]
    public class SubRowFitRuleTests
    {
        [Test]
        public void TheWholeOnesFromTheWidths_ThenTheNextHalf()
        {
            Assert.AreEqual((5, true), SubRowFitRule.Fits(new float[] { 56, 56, 56, 56, 56, 56, 56 }, 334f, 8f), "R6: 5 whole (312 pt) and the 6th under the fade");
            Assert.AreEqual((2, true), SubRowFitRule.Fits(new float[] { 100, 120, 140 }, 300f, 8f), "228 fits, 376 does not");
        }

        [Test]
        public void AllFit_NoHalf_NoneFit_TheFirstIsHalf()
        {
            Assert.AreEqual((3, false), SubRowFitRule.Fits(new float[] { 60, 60, 60 }, 600f, 8f), "tablet: all");
            Assert.AreEqual((0, true), SubRowFitRule.Fits(new float[] { 400 }, 300f, 8f));
            Assert.AreEqual((0, false), SubRowFitRule.Fits(null, 300f, 8f), "no items");
        }
    }
}
