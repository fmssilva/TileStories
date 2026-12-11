using NUnit.Framework;
using TileStories.Card;

namespace TileStories.Editor.Tests
{
    // ShowClearRule (U-DC22): the shown block clears the guide's Mini at the card's foot, never pushing its top under the top row; and the
    // hero's words lift away over the first 60 % of the hero's height (DC-03)
    [Category("Card")]
    public class ShowClearRuleTests
    {
        [Test]
        public void TheBlock_IsLiftedClearOfTheMini_NeverPastTheTopRow()
        {
            Assert.AreEqual(0f, ShowClearRule.Lift(77f, 260f, 50f, 280f), 1e-4f, "clear already (8 pt of air): nothing");
            Assert.AreEqual(21f, ShowClearRule.Lift(77f, 293f, 50f, 280f), 1e-4f, "the phone landscape case: its foot 8 pt above the Mini");
            Assert.AreEqual(27f, ShowClearRule.Lift(77f, 400f, 50f, 280f), 1e-4f, "taller than the room: its top stops at the top row");
            Assert.AreEqual(0f, ShowClearRule.Lift(50f, 400f, 50f, 280f), 1e-4f, "its top at the row already: read from the top");
            Assert.AreEqual(0f, ShowClearRule.Lift(77f, 293f, 50f, float.NaN), 1e-4f, "nothing floats");
        }

        [Test]
        public void TheHerosWords_LiftAwayOverTheFirst60PercentOfTheHero()
        {
            Assert.AreEqual(1f, HeroMotionRule.LiftOpacity(0f, 500f, false), 1e-4f, "at rest: whole");
            Assert.AreEqual(0.5f, HeroMotionRule.LiftOpacity(150f, 500f, false), 1e-4f, "half way through the 60 % (300 pt)");
            Assert.AreEqual(0f, HeroMotionRule.LiftOpacity(300f, 500f, false), 1e-4f, "gone at 60 % of the hero");
            Assert.AreEqual(1f, HeroMotionRule.LiftOpacity(-40f, 500f, false), 1e-4f, "an overscroll at the top: whole");
            Assert.AreEqual(1f, HeroMotionRule.LiftOpacity(150f, 500f, true), 1e-4f, "Reduce motion: still and whole");
            Assert.AreEqual(1f, HeroMotionRule.LiftOpacity(150f, float.NaN, false), 1e-4f, "no hero laid out yet");
        }
    }
}
