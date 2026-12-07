using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // BlockMediaRule: the picture a block shows first (the Mini's photo, a guide step's picture box).
    [Category("Wall")]
    public class BlockMediaRuleTests
    {
        private static BlockInstanceData Block(string key, string kind, params (string field, string asset)[] fields)
        {
            var b = new BlockInstanceData { key = key, kind = kind };
            foreach (var (field, asset) in fields) b.fields.Add(new BlockFieldValue { key = field, asset = asset });
            return b;
        }

        private static POIData Place(params BlockInstanceData[] blocks)
        {
            var poi = new POIData { id = "p" };
            poi.card.blocks.AddRange(blocks);
            return poi;
        }

        [Test]
        public void ABlocksFirstImage_SkipsAVideoFileForItsPoster_AndAStockModelKey()
        {
            Assert.AreEqual("images/a.jpg", BlockMediaRule.FirstImage(Block("b", "zoom_image", ("image", "images/a.jpg"))));
            Assert.AreEqual("video/p.jpg", BlockMediaRule.FirstImage(Block("b", "video", ("clip", "video/c.mp4"), ("poster", "video/p.jpg"))));
            Assert.AreEqual("", BlockMediaRule.FirstImage(Block("b", "model_3d", ("model", "default:azulejo_arch"))), "a model is not a picture");
            Assert.AreEqual("", BlockMediaRule.FirstImage(Block("b", "rich_text")));
            Assert.AreEqual("", BlockMediaRule.FirstImage(null));
        }

        [Test]
        public void AGalleryShowsItsFirstItemsPicture()
        {
            var gallery = Block("g", "gallery");
            var field = new BlockFieldValue { key = "images" };
            var item = new BlockItemData();
            item.fields.Add(new BlockItemFieldValue { key = "image", asset = "images/g1.jpg" });
            field.items.Add(item);
            gallery.fields.Add(field);
            Assert.AreEqual("images/g1.jpg", BlockMediaRule.FirstImage(gallery));
        }

        [Test]
        public void ThePlacesPhoto_IsItsHeadersImage_ElseTheFirstPictureOfAnyBlock()
        {
            Assert.AreEqual("images/hero.jpg", BlockMediaRule.PlacePhoto(Place(Block("z", "zoom_image", ("image", "images/z.jpg")), Block("h", "header", ("image", "images/hero.jpg")))));
            Assert.AreEqual("images/z.jpg", BlockMediaRule.PlacePhoto(Place(Block("t", "rich_text"), Block("z", "zoom_image", ("image", "images/z.jpg")))));
            Assert.AreEqual("", BlockMediaRule.PlacePhoto(Place(Block("t", "rich_text"))));
            Assert.AreEqual("", BlockMediaRule.PlacePhoto(null));
        }

        [Test]
        public void AStepsPicture_ComesFromItsBlock_NeverFromHeroOrARow()
        {
            var poi = Place(Block("b1", "zoom_image", ("image", "images/z.jpg")), Block("b2", "rich_text"));
            Assert.AreEqual("images/z.jpg", BlockMediaRule.ForStepRef(poi, "b:b1"));
            Assert.AreEqual("", BlockMediaRule.ForStepRef(poi, "b:b2"), "a block with no picture: no box");
            Assert.AreEqual("", BlockMediaRule.ForStepRef(poi, "hero"));
            Assert.AreEqual("", BlockMediaRule.ForStepRef(poi, "r:row"));
            Assert.AreEqual("", BlockMediaRule.ForStepRef(poi, "b:missing"));
            Assert.AreEqual("", BlockMediaRule.ForStepRef(poi, null));
        }
    }
}
