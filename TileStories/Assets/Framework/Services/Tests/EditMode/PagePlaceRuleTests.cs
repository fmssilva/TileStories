using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Where a page opens and what the Screen || Wall switch does (PagePlaceRule, MD-402)
    [Category("Services")]
    public class PagePlaceRuleTests
    {
        [Test]
        public void APage_OpensWhereItWasLast_WhenThatCanBeReached_ElseOnTheScreen()
        {
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Default);
            Assert.AreEqual(PagePlace.World, PagePlaceRule.Open(PagePlace.World, true, true));
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Open(PagePlace.World, false, true), "On the wall off (Visit always): the screen");
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Open(PagePlace.World, true, false), "no world: the screen");
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Open(PagePlace.Screen, true, true), "last on the screen: the screen");
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Open(PagePlace.Screen, false, false));
        }

        [Test]
        public void TheSwitch_SwapsThePlace_AndTheWorldStaysOutOfReachWhenItCannotBeUsed()
        {
            Assert.AreEqual(PagePlace.World, PagePlaceRule.Toggle(PagePlace.Screen, true, true));
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Toggle(PagePlace.World, true, true));
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Toggle(PagePlace.Screen, false, true), "a block that cannot go on the wall stays");
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Toggle(PagePlace.Screen, true, false), "no world: stays");
            Assert.AreEqual(PagePlace.Screen, PagePlaceRule.Toggle(PagePlace.World, false, false), "from the world it always can go back");
        }
    }
}
