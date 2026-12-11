using NUnit.Framework;
using TileStories.Card;
using TileStories.LookKit;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // The top strip (LY2-38): 12 pt under the buttons' lowest point, the card's colour (its own alpha) at the top -> nothing at the foot,
    // linear; the page's cut (LY2-32): the card's colour solid to the strip's foot, then 22 pt to nothing
    [Category("Card")]
    public class TopStripRuleTests
    {
        [TestCase(50f, 62f)]
        [TestCase(0f, 0f)]
        [TestCase(-5f, 0f)]
        [TestCase(float.NaN, 0f)]
        public void Height_Is12PtUnderTheButtonsFoot_NothingBeforeTheRowIsLaidOut(float foot, float height) =>
            Assert.AreEqual(height, TopStripRule.Height(foot), 1e-4f);

        [Test]
        public void Strip_IsALinearRamp_TheCardsOwnColourAtTheTop_NothingAtTheFoot()
        {
            var card = new Color(0.98f, 0.98f, 0.97f, 0.84f);
            var stops = TopStripRule.Strip(card, 62f);
            Assert.AreEqual(card, FadeRule.ColourAt(stops, 0f), "100 % of the card's colour (its own alpha: never denser) at the top");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 62f, below: false).a, 1e-4f, "nothing at the foot");
            Assert.AreEqual(card.a * 0.5f, FadeRule.ColourAt(stops, 31f).a, 1e-4f, "linear: half way, half the alpha (no curve, no wave)");
            Assert.AreEqual(card.r, FadeRule.ColourAt(stops, 31f).r, 1e-4f, "the card's colour all the way, never black");
        }

        [Test]
        public void Cut_IsSolidToTheStripsFoot_Then22PtToNothing()
        {
            var card = new Color(0.1f, 0.1f, 0.12f, 0.9f);
            var stops = TopStripRule.Cut(card, 62f);
            Assert.AreEqual(card.a, FadeRule.ColourAt(stops, 61f).a, 1e-4f, "solid under the row");
            Assert.AreEqual(card.a * 0.5f, FadeRule.ColourAt(stops, 62f + TopStripRule.CutRamp / 2f).a, 1e-4f, "the page enters over 22 pt");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 62f + TopStripRule.CutRamp, below: false).a, 1e-4f);
        }
    }
}
