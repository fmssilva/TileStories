// The chosen disc's soft blur values: read from the token, none when absent or broken.
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class ChosenBlurRuleTests
    {
        [Test]
        public void TheToken_GivesAlphaBlurAndDrop_InThatOrder()
        {
            var b = ChosenBlurRule.Parse("0.45 3px 2px");
            Assert.AreEqual((0.45f, 3f, 2f), (b.Alpha, b.Size, b.Down), "AT-62: ~45 % of the disc's colour, 3 pt blur, 2 pt down");
            Assert.IsTrue(b.Draws);
        }

        [TestCase("")]
        [TestCase("none")]
        [TestCase("0.45 3")]
        [TestCase("0 3 2")]
        [TestCase("0.4 -1 2")]
        public void NoValue_OrABrokenOne_DrawsNothing(string text) => Assert.IsFalse(ChosenBlurRule.Parse(text).Draws, text);
    }
}
