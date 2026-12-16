using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // ThenNowRule (MD-110, 581): the handle follows the finger inside the frame, clamped; no width keeps it; Slide cuts then at the
    // handle, Fade lays it whole at the handle's opacity
    [Category("Services")]
    public class ThenNowRuleTests
    {
        [Test]
        public void TheHandle_FollowsTheFinger_Clamped_AndAFrameWithNoWidthKeepsIt()
        {
            Assert.AreEqual(0.25f, ThenNowRule.At(50f, 200f, 0.5f), 1e-5f);
            Assert.AreEqual(0f, ThenNowRule.At(-20f, 200f, 0.5f), "left of the frame: all now");
            Assert.AreEqual(1f, ThenNowRule.At(260f, 200f, 0.5f), "right of the frame: all then");
            Assert.AreEqual(0.7f, ThenNowRule.At(50f, 0f, 0.7f), 1e-5f, "not laid out yet: where it was");
            Assert.AreEqual(0.5f, ThenNowRule.Start, "the item page starts half and half (md-07)");
        }

        [Test]
        public void Slide_CutsThen_Fade_LaysItWholeAtTheHandlesOpacity()
        {
            Assert.AreEqual((0.3f, 1f), (ThenNowRule.Cut(ThenNowRule.Slide, 0.3f), ThenNowRule.ThenOpacity(ThenNowRule.Slide, 0.3f)));
            Assert.AreEqual((1f, 0.3f), (ThenNowRule.Cut(ThenNowRule.Fade, 0.3f), ThenNowRule.ThenOpacity(ThenNowRule.Fade, 0.3f)));
            Assert.AreEqual(1f, ThenNowRule.Cut(ThenNowRule.Slide, 1.4f), "clamped");
        }
    }
}
