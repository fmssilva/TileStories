using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // ShowFrameRule (DC-173, DC-174, DC-196; LY2-16): the corners' length, the point's frame, "small", the one zoom factor with its 4×
    // cap, the frame kept in the band, and the block's gold bar 8 pt from the block.
    [Category("Services")]
    public class ShowFrameRuleTests
    {
        [TestCase(100f, 100f, 26f)]
        [TestCase(80f, 200f, 22.4f)]
        [TestCase(30f, 30f, 12f)]
        [TestCase(300f, 40f, 12f)]
        public void TheCorners_Are28PercentOfTheShorterSide_Within12To26(float w, float h, float length)
        {
            Assert.AreEqual(length, ShowFrameRule.CornerLength(w, h), 1e-4f);
        }

        [Test]
        public void APoint_GetsA44PtFrame_CentredOnIt()
        {
            var r = ShowFrameRule.AroundPoint(new Vector2(100f, 50f));
            Assert.AreEqual(44f, r.width);
            Assert.AreEqual(44f, r.height);
            Assert.AreEqual(new Vector2(100f, 50f), r.center);
        }

        [Test]
        public void Small_IsUnderAThirdOnBothSides_OrUnder60PtOnTheShorter()
        {
            var image = new Vector2(360f, 240f);
            Assert.IsTrue(ShowFrameRule.Small(new Vector2(100f, 70f), image), "under a third on both sides");
            Assert.IsFalse(ShowFrameRule.Small(new Vector2(200f, 70f), image), "wider than a third, 70 pt tall: not small");
            Assert.IsTrue(ShowFrameRule.Small(new Vector2(200f, 50f), image), "a side under 60 pt");
            Assert.IsFalse(ShowFrameRule.Small(new Vector2(130f, 90f), image), "a third or more on one side and >= 60 pt");
        }

        [Test]
        public void TheZoom_IsOneFactor_TheSmallerOfTheTwoFits_CappedAt4()
        {
            var image = new Vector2(360f, 240f);
            Assert.AreEqual(Mathf.Min(0.8f * 360f / 60f, 0.8f * 240f / 80f), ShowFrameRule.Factor(new Vector2(60f, 80f), image), 1e-4f, "vertical detail: height decides (2.4)");
            Assert.AreEqual(0.8f * 360f / 120f, ShowFrameRule.Factor(new Vector2(120f, 30f), image), 1e-4f, "horizontal detail: width decides (2.4)");
            Assert.AreEqual(4f, ShowFrameRule.Factor(new Vector2(20f, 20f), image), "capped at 4x");
            Assert.AreEqual(1f, ShowFrameRule.Factor(new Vector2(350f, 230f), image), "never below 1");
        }

        [Test]
        public void TheFrame_StaysInsideTheBand()
        {
            var band = new Rect(0f, 100f, 390f, 600f);
            var r = ShowFrameRule.Fit(new Rect(370f, 80f, 44f, 44f), band);
            Assert.AreEqual(346f, r.x);
            Assert.AreEqual(100f, r.y);
            Assert.AreEqual(44f, r.width);
            var big = ShowFrameRule.Fit(new Rect(-10f, 0f, 500f, 900f), band);
            Assert.AreEqual(band, big, "larger than the band: the band");
        }

        [Test]
        public void TheBar_Is4PtWide_10PtLeftOfTheBlock_ClippedUnderTheTopBand()
        {
            var bar = ShowFrameRule.Bar(new Rect(20f, 50f, 350f, 400f), scrollerTop: 0f, scrollerBottom: 844f, bandBottom: 120f).Value;
            Assert.AreEqual(4f, bar.width);
            Assert.AreEqual(20f - 10f - 4f, bar.x, "10 pt from the block's box, 6 pt from the screen's edge (LY2-21, LY2-25)");
            Assert.AreEqual(120f, bar.y, "under the card's top band");
            Assert.AreEqual(450f, bar.yMax);
            Assert.AreEqual(2f, ShowFrameRule.Bar(new Rect(6f, 50f, 300f, 100f), 0f, 844f, 0f).Value.x, "never off the left edge");
            Assert.IsNull(ShowFrameRule.Bar(new Rect(20f, 836f, 300f, 100f), 0f, 844f, 0f), "under 8 pt in view: no bar");
        }
    }
}
