using NUnit.Framework;
using UnityEngine;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // ItemFrameRule (MD-42, 321, 529): wide fills the width at its height; flatter than 2:1 keeps a 2:1 frame with its own blur above
    // and below; tall grows to the stage's height with its own blur at the sides; the picture always contained, never black.
    [Category("Media")]
    public class ItemFrameRuleTests
    {
        private const float W = 358f, H = 500f;

        [Test]
        public void Wide_Square_Flat_Tall()
        {
            var wide = ItemFrameRule.Of(4f / 3f, W, H);
            Assert.AreEqual((W, ItemFrameRule.Fill.None), (wide.Size.x, wide.Fill), "4:3 fills the width at its height");
            Assert.AreEqual(W * 3f / 4f, wide.Size.y, 1e-3f);
            var square = ItemFrameRule.Of(1f, W, H);
            Assert.AreEqual((new Vector2(W, W), ItemFrameRule.Fill.None), (square.Size, square.Fill));
            var flat = ItemFrameRule.Of(4f, W, H);
            Assert.AreEqual((W, W / 2f, ItemFrameRule.Fill.TopBottom), (flat.Size.x, flat.Size.y, flat.Fill), "flatter than 2:1: a 2:1 frame, blur above and below");
            Assert.AreEqual(W / 4f, flat.Picture.y, 1e-3f, "the picture contained in it");
            var tall = ItemFrameRule.Of(0.5f, W, H);
            Assert.AreEqual((new Vector2(W, H), ItemFrameRule.Fill.Sides), (tall.Size, tall.Fill), "tall: the stage's height, blur at the sides");
            Assert.AreEqual(new Vector2(H * 0.5f, H), tall.Picture);
            Assert.AreEqual(ItemFrameRule.Fill.None, ItemFrameRule.Of(W / H, W, H).Fill, "the stage's own shape: no fill");
            Assert.AreEqual(Vector2.zero, ItemFrameRule.Of(0f, W, H).Size, "no picture: nothing");
        }
    }
}
