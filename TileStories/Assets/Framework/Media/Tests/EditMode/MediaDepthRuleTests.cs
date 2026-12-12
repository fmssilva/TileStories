using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // MediaDepthRule (MD-114, 226): at most 4 levels; Animate never stacks; nothing opens over Compose; the world is never a level.
    [Category("Media")]
    public class MediaDepthRuleTests
    {
        private const string G = MediaDepthRule.Gallery, I = MediaDepthRule.Item, C = MediaDepthRule.Compose;

        [Test]
        public void FourLevelsAtMost_TheFifthIsRefused()
        {
            Assert.IsTrue(MediaDepthRule.CanPush(new string[0], G));
            Assert.IsTrue(MediaDepthRule.CanPush(new[] { G }, I));
            Assert.IsTrue(MediaDepthRule.CanPush(new[] { G, I, I }, I));
            Assert.IsFalse(MediaDepthRule.CanPush(new[] { G, I, I, I }, I), "the fifth");
            Assert.AreEqual(4, MediaDepthRule.Max);
        }

        [Test]
        public void AnimateAndTheWorld_NeverStack_AndNothingOpensOverCompose()
        {
            Assert.IsFalse(MediaDepthRule.CanPush(new[] { G, I }, MediaDepthRule.Animate), "Animate is the item page's own state");
            Assert.IsFalse(MediaDepthRule.CanPush(new[] { G, I }, MediaDepthRule.World), "the world is a place of the same page (MD-226)");
            Assert.IsTrue(MediaDepthRule.CanPush(new[] { G, I }, C));
            Assert.IsFalse(MediaDepthRule.CanPush(new[] { G, I, C }, I), "Compose is the last");
            Assert.IsFalse(MediaDepthRule.CanPush(new[] { G }, ""));
            Assert.IsTrue(MediaDepthRule.CanPush(null, I), "no stack = empty");
        }
    }
}
