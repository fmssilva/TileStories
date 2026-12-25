using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The item skeleton's divider (ItemSplitRule, _media.md §6; U-KIT-ITEM)
    [Category("Services")]
    public class ItemSplitRuleTests
    {
        private static readonly ItemSplitRule.Room Phone = new(600f, 300f, 250f, 60f, 40f);

        [Test]
        public void TheRoom_KeepsTheItemWhole_AndNeverUnderItsMinimum()
        {
            Assert.AreEqual(350f, Phone.MaxPanel, "the block keeps its minimum");
            Assert.AreEqual(300f, Phone.RestPanel, "at rest the item stands at its natural height");
            var small = new ItemSplitRule.Room(600f, 100f, 250f, 60f, 40f);
            Assert.AreEqual(350f, small.RestPanel, "a short item still keeps the block's minimum");
            Assert.AreEqual(0f, ItemSplitRule.HeightOf(Phone, ItemSplitRule.Hidden, 200f));
            Assert.AreEqual(350f, ItemSplitRule.HeightOf(Phone, ItemSplitRule.Free, 900f), "a free height is clamped");
            Assert.AreEqual(300f, ItemSplitRule.HeightOf(Phone, ItemSplitRule.Rest, 0f));
        }

        [Test]
        public void NoRoomUnderTheItem_TheRestHidesThePanel()
        {
            var landscape = new ItemSplitRule.Room(260f, 700f, 110f, 30f, 17f);
            Assert.IsTrue(landscape.RestHides, "the item fills the page: only the \u2303 under it");
            Assert.AreEqual(0f, ItemSplitRule.HeightOf(landscape, ItemSplitRule.Rest, 0f));
            Assert.AreEqual(150f, ItemSplitRule.HeightOf(landscape, ItemSplitRule.Max, 0f), "\u2303 brings it up to the block's minimum");
            Assert.IsFalse(Phone.RestHides);
        }

        [TestCase(310f, 0f, ItemSplitRule.Rest, 300f)]
        [TestCase(50f, 0f, ItemSplitRule.Hidden, 0f)]
        [TestCase(345f, 0f, ItemSplitRule.Max, 350f)]
        [TestCase(150f, 0f, ItemSplitRule.Free, 150f)]
        [TestCase(150f, 800f, ItemSplitRule.Max, 350f)]
        [TestCase(300f, -800f, ItemSplitRule.Hidden, 0f)]
        public void ARelease_TakesTheMagnets_AndTheFlicks(float panel, float velocity, string mode, float height)
        {
            var (m, h) = ItemSplitRule.Release(Phone, panel, velocity);
            Assert.AreEqual((mode, height), (m, h), $"released at {panel} pt, {velocity} pt/s");
        }
    }
}
