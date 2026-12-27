// TsScroll.GlideTo's hold: when a held glide is over.
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class GlideToRuleTests
    {
        [Test]
        public void AHeldGlide_HoldsItsLandingOneHoldLong_ThenEndsOnceLanded_AndOneHoldLaterWhateverHappens()
        {
            const float glide = 0.2f, hold = 0.2f;
            Assert.AreEqual(0.4f, GlideToRule.Longest(glide, hold), 1e-5f, "the glide or the hold, then one more hold at most");
            Assert.IsFalse(GlideToRule.Held(0.1f, glide, hold, landed: true), "not before its glide's time");
            Assert.IsFalse(GlideToRule.Held(0.25f, glide, hold, landed: false), "its time is up but the scroll is not on its landing yet (the content grows)");
            Assert.IsTrue(GlideToRule.Held(0.25f, glide, hold, landed: true));
            Assert.IsTrue(GlideToRule.Held(glide + hold, glide, hold, landed: false), "the hold is bounded");
            Assert.IsFalse(GlideToRule.Held(0f, 0f, hold, landed: true),
                "a cut sitting on its landing still holds it: the content reacts to its scroll over the next frames");
            Assert.IsFalse(GlideToRule.Held(hold - 0.01f, 0f, hold, landed: true), "for one hold");
            Assert.IsTrue(GlideToRule.Held(hold, 0f, hold, landed: true), "then it is over once it rests");
            Assert.IsFalse(GlideToRule.Held(hold, 0f, hold, landed: false), "a cut the range clamped short holds on");
            Assert.IsTrue(GlideToRule.Held(2f * hold, 0f, hold, landed: false), "for one more hold at most");
        }
    }
}
