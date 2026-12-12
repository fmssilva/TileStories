using NUnit.Framework;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // How high the dock stands (DockHeightRule, MD-191, MD-400)
    [Category("Services")]
    public class DockHeightRuleTests
    {
        [Test]
        public void ACm_IsKeptBetweenThreeCmAndHalfTheAvailableHeight()
        {
            float avail = 800f;   // half = 400 pt = 6.35 cm
            Assert.AreEqual(3f, DockHeightRule.Clamp(1f, avail), "never under the floor");
            Assert.AreEqual(4.5f, DockHeightRule.Clamp(4.5f, avail), "between: as asked");
            Assert.AreEqual(400f / DockHeightRule.PtPerCm, DockHeightRule.Clamp(9f, avail), 1e-4f, "never over half the screen");
            Assert.AreEqual(3f, DockHeightRule.Clamp(5f, 200f), "on a screen too short for both, the floor wins");
        }

        [Test]
        public void PtPerCm_IsTheScreenInchOf160_AndTheSameAsTheWorldsOpenSize()
        {
            Assert.AreEqual(160f / 2.54f, DockHeightRule.PtPerCm, 1e-4f);
            Assert.AreEqual(WorldSizeRule.DpPerCm, DockHeightRule.PtPerCm, 1e-3, "one number in two assemblies: they must not drift apart");
            Assert.AreEqual(3f * DockHeightRule.PtPerCm, DockHeightRule.ToPt(3f), 1e-4f);
        }

        [Test]
        public void TheHandle_TogglesBetweenTheBlocksHeightAndHalfTheScreen()
        {
            Assert.AreEqual(6.3f, DockHeightRule.Toggle(4.5f, 4.5f, 6.3f), "at the block's height: half");
            Assert.AreEqual(6.3f, DockHeightRule.Toggle(4.55f, 4.5f, 6.3f), "within 0.1 cm still counts as the block's");
            Assert.AreEqual(4.5f, DockHeightRule.Toggle(6.3f, 4.5f, 6.3f), "anywhere else: the block's");
            Assert.AreEqual(4.5f, DockHeightRule.Toggle(4.7f, 4.5f, 6.3f), "0.2 cm away is anywhere else");
        }

        [Test]
        public void TheDefault_IsTheBlocksOwn_ThenItsFamilys_ThenTheFrameworks()
        {
            Assert.AreEqual(4.2f, DockHeightRule.DefaultCm(4.2f, 5f, 3f));
            Assert.AreEqual(5f, DockHeightRule.DefaultCm(-1f, 5f, 3f));
            Assert.AreEqual(3f, DockHeightRule.DefaultCm(-1f, -1f, 3f));
            Assert.AreEqual(0f, DockHeightRule.DefaultCm(0f, 5f, 3f), "0 is a value (>= 0), -1 is none");
        }
    }
}
