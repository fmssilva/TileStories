using NUnit.Framework;
using TileStories.Card;
using TileStories.LookKit;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // The top strip (LY2-38, NB-96): 12 pt under the buttons' lowest point, the card's colour at 90 % (never denser than the card) at the
    // top -> nothing at the foot,
    // linear; the page's cut (LY2-32/41): the card's colour opaque to the strip's foot, then 22 pt to nothing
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
        public void Strip_IsALinearRamp_TheCardsColourAt90AtTheTop_NothingAtTheFoot()
        {
            var card = new Color(0.98f, 0.98f, 0.97f, 1f);
            var stops = TopStripRule.Strip(card, 62f);
            Assert.AreEqual(0.9f, FadeRule.ColourAt(stops, 0f).a, 1e-4f, "NB-96: 90 % of the sheet's colour at the top");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 62f, below: false).a, 1e-4f, "nothing at the foot");
            Assert.AreEqual(0.45f, FadeRule.ColourAt(stops, 31f).a, 1e-4f, "linear: half way, half the alpha (no curve, no wave)");
            Assert.AreEqual(card.r, FadeRule.ColourAt(stops, 31f).r, 1e-4f, "the card's colour all the way, never black");
            var glass = new Color(0.98f, 0.98f, 0.97f, 0.84f);
            Assert.AreEqual(0.84f, FadeRule.ColourAt(TopStripRule.Strip(glass, 62f), 0f).a, 1e-4f, "never denser than the card itself");
        }

        [Test]
        public void Cut_IsSolidToTheStripsFoot_Then22PtToNothing()
        {
            var card = new Color(0.1f, 0.1f, 0.12f, 0.9f);
            var stops = TopStripRule.Cut(card, 62f);
            Assert.AreEqual(1f, FadeRule.ColourAt(stops, 61f).a, 1e-4f, "opaque under the row: no text behind the buttons (LY2-41)");
            Assert.AreEqual(0.5f, FadeRule.ColourAt(stops, 62f + TopStripRule.CutRamp / 2f).a, 1e-4f, "the page enters over 22 pt");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 62f + TopStripRule.CutRamp, below: false).a, 1e-4f);
        }
    }
}
