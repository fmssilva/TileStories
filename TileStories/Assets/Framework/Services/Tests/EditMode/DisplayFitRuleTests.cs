// DisplayFitRule: display type shrinks until its longest word fits, never breaking a word (AT-118, U-ATF «TileStori/es»).
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class DisplayFitRuleTests
    {
        [Test]
        public void ALongestWordWiderThanTheRoom_ShrinksTheSizeUntilItFits()
        {
            float size = DisplayFitRule.Size(56f, 330f, new[] { 371f });
            Assert.AreEqual(49f, size, 1e-4f, "56 x 330 / 371, floored");
            Assert.LessOrEqual(371f * size / 56f, 330f, "the word now fits the room");
        }

        [Test]
        public void WordsThatFit_KeepTheirSize_AndNoRoomOrNoWordsChangeNothing()
        {
            Assert.AreEqual(34f, DisplayFitRule.Size(34f, 330f, new[] { 120f, 200f }), "every word fits: its own size");
            Assert.AreEqual(34f, DisplayFitRule.Size(34f, 0f, new[] { 500f }), "no room measured yet: its own size");
            Assert.AreEqual(34f, DisplayFitRule.Size(34f, 330f, new float[0]), "no words: its own size");
            CollectionAssert.AreEqual(new[] { "display-xl", "display", "hero" }, DisplayFitRule.Roles, "the display roles fit");
        }
    }
}
