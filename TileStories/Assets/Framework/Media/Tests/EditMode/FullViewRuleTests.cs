using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // FullViewRule (MD-72, 286, 529): the commands show for the kit's seconds (empty 2), then only the up arrow; a touch shows them and
    // restarts the timer; under Reduce motion they go and come as a cut.
    [Category("Media")]
    public class FullViewRuleTests
    {
        [Test]
        public void TheCommands_ShowForTheKitsSeconds_ATouchRestarts_ReduceMotionCuts()
        {
            Assert.AreEqual(FullViewRule.View.Shown, FullViewRule.Of(0f, false, false, 2f).View, "at 0 s");
            Assert.AreEqual(FullViewRule.View.Shown, FullViewRule.Of(1.9f, false, false, 2f).View);
            Assert.AreEqual(FullViewRule.View.Hidden, FullViewRule.Of(2f, false, false, 2f).View, "after 2 s only the up arrow");
            Assert.AreEqual(FullViewRule.View.Shown, FullViewRule.Of(2.5f, false, false, 3f).View, "the kit's 3 s");
            Assert.AreEqual(FullViewRule.View.Hidden, FullViewRule.Of(2.5f, false, false, 0f).View, "no seconds given: the framework's 2");
            var touch = FullViewRule.Of(10f, true, false, 2f);
            Assert.AreEqual((FullViewRule.View.Shown, true, false), (touch.View, touch.Restart, touch.Cut), "a touch shows them and restarts");
            Assert.IsTrue(FullViewRule.Of(3f, false, true, 2f).Cut, "Reduce motion: a cut");
            Assert.IsFalse(FullViewRule.Of(3f, false, false, 2f).Cut);
        }
    }
}
