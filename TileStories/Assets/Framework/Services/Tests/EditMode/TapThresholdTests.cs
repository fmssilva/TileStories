using NUnit.Framework;
using TileStories.Card;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // MD-415's tap: little movement and short; the card's tap outside reads the same two numbers.
    [Category("Services")]
    [Category("Media")]
    public class TapThresholdTests
    {
        [Test]
        public void ATap_IsShortAndStill_TheNumbersAreTheCardsOwn()
        {
            Assert.AreEqual(0.02, TapRule.MaxMoveScreenRatio, 1e-9, "2 % of the screen height");
            Assert.AreEqual(0.35, TapRule.MaxTapSeconds, 1e-9, "350 ms");
            Assert.IsTrue(TapRule.IsTap(10, 0.1, 1000), "a fingertip's wobble");
            Assert.IsTrue(TapRule.IsTap(20, 0.35, 1000), "both limits are still a tap");
            Assert.IsFalse(TapRule.IsTap(21, 0.1, 1000), "past 2 %: a drag");
            Assert.IsFalse(TapRule.IsTap(0, 0.36, 1000), "held: a long press");
            Assert.IsTrue(TapRule.IsTap(0.01, 0.1, 0), "a screen with no height counts as one pixel");
        }

        [Test]
        public void TheCardsTapOutside_ReadsTapRule()
        {
            Assert.AreEqual((float)TapRule.MaxMoveScreenRatio, CardTapRule.MaxMoveScreenRatio);
            Assert.AreEqual((float)TapRule.MaxTapSeconds, CardTapRule.MaxTapSeconds);
            Assert.AreEqual(TapRule.IsTap(30, 0.1, 1000), CardTapRule.IsTap(Vector2.zero, new Vector2(30, 0), 0f, 0.1f, 1000f));
            Assert.AreEqual(TapRule.IsTap(5, 0.1, 1000), CardTapRule.IsTap(Vector2.zero, new Vector2(3, 4), 0f, 0.1f, 1000f));
        }
    }
}
