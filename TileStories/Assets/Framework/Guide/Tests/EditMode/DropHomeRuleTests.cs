// DropHomeRule (DC-193, DC-219): the 0.35 s long press, the 2 cm drop zone at the screen's dpi, Premium never drags on the card.
using NUnit.Framework;
using UnityEngine;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    [Category("Guide")]
    public class DropHomeRuleTests
    {
        [TestCase(160f, 126.4f)]
        [TestCase(326f, 257.54f)]
        [TestCase(440f, 347.6f)]
        [TestCase(0f, 126.4f)]
        public void TheZone_TwoCentimetresAtTheScreensDpi_NoDpiCountsAs160(float dpi, float radius)
        {
            Assert.AreEqual(radius, DropHomeRule.ZoneRadius(dpi), 0.01f, dpi + " dpi");
            var centre = new Vector2(100f, 700f);
            Assert.IsTrue(DropHomeRule.Home(centre + new Vector2(radius - 0.5f, 0f), centre, dpi), "just inside: home");
            Assert.IsFalse(DropHomeRule.Home(centre + new Vector2(0f, -(radius + 0.5f)), centre, dpi), "just outside: he stays");
        }

        [Test]
        public void OnlyALongPressPicksHimUp_PremiumNeverDragsOnTheCard()
        {
            Assert.IsFalse(DropHomeRule.LongPress(0.34f), "0.34 s: a tap or a scroll");
            Assert.IsTrue(DropHomeRule.LongPress(0.35f), "0.35 s: picked up");
            Assert.IsTrue(DropHomeRule.Drags(true), "Playful");
            Assert.IsFalse(DropHomeRule.Drags(false), "Premium");
        }
    }
}
