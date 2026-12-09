using NUnit.Framework;
using TileStories.Card;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // The top strip (DC-96): down to the buttons' foot, the sheet's paper at 36 % fading to nothing -- never black, never below 0
    [Category("Card")]
    public class TopStripRuleTests
    {
        [TestCase(64f, 64f)]
        [TestCase(0f, 0f)]
        [TestCase(-5f, 0f)]
        [TestCase(float.NaN, 0f)]
        public void Height_IsTheButtonsFoot_NeverBelowZero(float foot, float height) => Assert.AreEqual(height, TopStripRule.Height(foot), 1e-4f);

        [Test]
        public void Tint_IsThePaperAt36Percent_ItsColourKept()
        {
            var paper = new Color(0.96f, 0.94f, 0.9f, 0.8f);
            var tint = TopStripRule.Tint(paper);
            Assert.AreEqual(0.36f, tint.a, 1e-4f);
            Assert.AreEqual(paper.r, tint.r, 1e-4f, "the paper's colour, never black");
            Assert.AreEqual(paper.g, tint.g, 1e-4f);
            Assert.AreEqual(paper.b, tint.b, 1e-4f);
        }
    }
}
