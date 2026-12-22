using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // SubRowFitRule (MD-322): whole items, then the next one half.
    // The items that fit whole from their widths, then the next one half under the fade; all fit = no half;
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
        public void Gap_SpacesTheWholeOnes_SoTheNextShowsHalf_NeverUnderTheLeast()
        {
            Assert.AreEqual((300f - 28f - 4f * 56f) / 4f, SubRowFitRule.Gap(new float[] { 56, 56, 56, 56, 56, 56 }, 300f, 8f, 4f), 1e-3f, "4 whole, the 5th half: 12 pt gaps");
            Assert.AreEqual(8f, SubRowFitRule.Gap(new float[] { 56, 56, 56 }, 300f, 8f, 4f), "all fit: the kit's gap");
            Assert.AreEqual((260f - 28f - 3f * 56f) / 3f, SubRowFitRule.Gap(new float[] { 56, 56, 56, 56, 56 }, 260f, 8f, 4f), 1e-3f, "4 whole leave the 5th 4 pt: one fewer, wider gaps");
        }

        [Test]
        public void Spread_TouchingWordsMoveApart_TheGapBetween_InsideTheRow()
        {
            var centres = new float[] { 30, 85, 140, 195, 250 };
            var widths = new float[] { 48, 42, 48, 54, 40 };
            var shift = SubRowFitRule.Spread(centres, widths, 8f, 0f, 280f);
            for (int i = 0; i + 1 < centres.Length; i++)
                Assert.GreaterOrEqual(centres[i + 1] + shift[i + 1] - widths[i + 1] / 2f - (centres[i] + shift[i] + widths[i] / 2f), 8f - 0.05f, "words " + i + " and " + (i + 1));
            Assert.GreaterOrEqual(centres[0] + shift[0] - widths[0] / 2f, 0f);
            Assert.LessOrEqual(centres[4] + shift[4] + widths[4] / 2f, 280f);
            var tight = new float[] { 48, 41, 48, 52, 40 };
            var at = new float[] { 30, 77, 124, 171, 218 };
            var moved = SubRowFitRule.Spread(at, tight, 4f, 0f, 248f);
            for (int i = 0; i + 1 < at.Length; i++)
                Assert.GreaterOrEqual(at[i + 1] + moved[i + 1] - tight[i + 1] / 2f - (at[i] + moved[i] + tight[i] / 2f), 4f - 0.05f, "320 Playful: 245 pt of words in 248, words " + i);
            Assert.AreEqual(new float[] { 0, 0 }, SubRowFitRule.Spread(new float[] { 30, 130 }, new float[] { 40, 40 }, 8f, 0f, 200f), "room enough: no move");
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
