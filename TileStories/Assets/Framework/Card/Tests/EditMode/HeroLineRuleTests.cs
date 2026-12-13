using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // HeroLineRule: own Subtitle, else category symbol, name and condition (DC-311).
    [Category("Card")]
    public class HeroLineRuleTests
    {
        private static WallConfigData Wall()
        {
            var wall = new WallConfigData();
            wall.category_styles.Add(new CategoryStyleEntry { key = "royal_government", label = PlaceText.Words("Royal Government"), symbol = "crown" });
            wall.outline_levels.Add(new OutlineLevelEntry { key = "lost", label = PlaceText.Words("Lost"), pct = 100f });
            return wall;
        }

        private static POIData Palace(bool status) =>
            new POIData { id = "painting", category = "royal_government", has_status = status, status_level_key = "lost", status_pct = 100f };

        [Test]
        public void NoSubtitle_TheCategorysSymbolAndName_DotItsCondition()
        {
            var line = HeroLineRule.Of("", Palace(true), Wall(), "en");
            Assert.AreEqual(("crown", "Royal Government \u00b7 Lost", false), (line.Symbol, line.Words, line.Own));
            Assert.AreEqual("Royal Government", HeroLineRule.Of("", Palace(false), Wall(), "en").Words, "no condition: the name alone");
        }

        [Test]
        public void TheOwnSubtitle_Wins_WithNoSymbol()
        {
            var line = HeroLineRule.Of("Royal palace, lost in 1755", Palace(true), Wall(), "en");
            Assert.AreEqual(("", "Royal palace, lost in 1755", true), (line.Symbol, line.Words, line.Own));
        }

        [Test]
        public void NoCategory_NoLine()
        {
            var line = HeroLineRule.Of("", new POIData { id = "x" }, Wall(), "en");
            Assert.AreEqual(("", ""), (line.Symbol, line.Words));
        }
    }
}
