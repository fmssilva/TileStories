using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The item skeleton's full view (ItemFullRule, MD-72, 286, 529; U-KIT-ITEM)
    [Category("Services")]
    public class ItemFullRuleTests
    {
        [Test]
        public void TheCommands_ShowForTheClientsSeconds_ATouchRestarts_ReduceMotionCuts()
        {
            Assert.AreEqual(ItemFullRule.View.Shown, ItemFullRule.Of(0f, false, false, 2f).View, "at 0 s");
            Assert.AreEqual(ItemFullRule.View.Shown, ItemFullRule.Of(1.9f, false, false, 2f).View);
            Assert.AreEqual(ItemFullRule.View.Hidden, ItemFullRule.Of(2f, false, false, 2f).View, "after 2 s only the up arrow");
            Assert.AreEqual(ItemFullRule.View.Shown, ItemFullRule.Of(2.5f, false, false, 3f).View, "the client's 3 s");
            Assert.AreEqual(ItemFullRule.View.Hidden, ItemFullRule.Of(2.5f, false, false, 0f).View, "no seconds handed: the kit's 2");
            var touch = ItemFullRule.Of(10f, true, false, 2f);
            Assert.AreEqual((ItemFullRule.View.Shown, true, false), (touch.View, touch.Restart, touch.Cut), "a touch shows them and restarts");
            Assert.IsTrue(ItemFullRule.Of(3f, false, true, 2f).Cut, "Reduce motion: a cut");
            Assert.IsFalse(ItemFullRule.Of(3f, false, false, 2f).Cut);
        }
    }
}
