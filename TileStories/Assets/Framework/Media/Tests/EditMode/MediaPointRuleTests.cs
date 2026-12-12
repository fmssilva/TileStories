using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // MediaPointRule (U-MD16a; MD-403, 424): every point of a record in order, its prefix by home, where it sits, its box and time, a
    // new id never used (nor named by a link), and the links a record holds (its points', then its 3D parts').
    [Category("Media")]
    public class MediaPointRuleTests
    {
        private static MediaRecord Mixed() => new MediaRecord
        {
            id = "m_x", kind = "model",
            regions = new List<MediaRegion> { new MediaRegion { id = "torreao", rect = new[] { 0.1f, 0.2f, 0.3f, 0.4f }, opens = "m:m_a" } },
            panorama = new MediaPanorama { points = new List<MediaPoint> { new MediaPoint { id = "p1a2b3c", yaw = 40f, opens = "m:m_b/d:gone" } } },
            model = new MediaModel
            {
                points = new List<MediaPoint> { new MediaPoint { id = "p8c01d2", part = "pt1" } },
                parts = new List<MediaPart> { new MediaPart { id = "pt2", opens = "poi:fabric" } },
            },
        };

        [Test]
        public void All_RegionsThenThe360sThenThe3Ds_WithTheirPrefix()
        {
            var all = MediaPointRule.All(Mixed());
            CollectionAssert.AreEqual(new[] { "torreao", "p1a2b3c", "p8c01d2" }, all.Select(x => x.Point.id).ToList());
            CollectionAssert.AreEqual(new[] { "d", "p", "p" }, all.Select(x => MediaPointRule.PrefixOf(x.Home)).ToList());
            Assert.AreEqual("p1a2b3c", MediaPointRule.Find(Mixed(), "p", "p1a2b3c").id);
            Assert.IsNull(MediaPointRule.Find(Mixed(), "d", "p1a2b3c"), "the prefix is part of the address");
            Assert.IsEmpty(MediaPointRule.All(null));
        }

        [Test]
        public void Where_TheFirstThatIsSet()
        {
            var H = MediaPointRule.Home.Regions;
            Assert.AreEqual(MediaPointRule.Place.Rect, MediaPointRule.Where(new MediaPoint { rect = new[] { 0f, 0f, 1f, 1f }, time = new[] { 2f } }, H));
            Assert.AreEqual(MediaPointRule.Place.Time, MediaPointRule.Where(new MediaPoint { time = new[] { 2f } }, H));
            Assert.AreEqual(MediaPointRule.Place.Part, MediaPointRule.Where(new MediaPoint { part = "pt1" }, MediaPointRule.Home.Model));
            Assert.AreEqual(MediaPointRule.Place.At, MediaPointRule.Where(new MediaPoint { at = new[] { 1f, 2f, 3f } }, MediaPointRule.Home.Model));
            Assert.AreEqual(MediaPointRule.Place.Direction, MediaPointRule.Where(new MediaPoint(), MediaPointRule.Home.Panorama), "yaw 0 is a direction");
            Assert.AreEqual(MediaPointRule.Place.None, MediaPointRule.Where(new MediaPoint(), H), "a label only");
        }

        [Test]
        public void RectAndTime()
        {
            Assert.AreEqual(new UnityEngine.Rect(0.1f, 0.2f, 0.3f, 0.4f), MediaPointRule.RectOf(Mixed().regions[0]));
            Assert.AreEqual(new UnityEngine.Rect(0f, 0f, 1f, 1f), MediaPointRule.RectOf(new MediaPoint()), "no box: the whole picture");
            Assert.AreEqual((12.5f, 12.5f), MediaPointRule.Time(new MediaPoint { time = new[] { 12.5f } }).Value, "a moment");
            Assert.AreEqual((30f, 42f), MediaPointRule.Time(new MediaPoint { time = new[] { 42f, 30f } }).Value, "a span, in order");
            Assert.IsNull(MediaPointRule.Time(new MediaPoint()));
        }

        [Test]
        public void NewId_SkipsThePointsAndEveryIdALinkNames()
        {
            // - p1a2b3c and p8c01d2 are points; pffffff is a deleted point a link still names
            var record = Mixed();
            record.model.parts[0].opens = "m:m_c/p:pffffff";
            var hex = new Queue<string>(new[] { "1a2b3c00", "8c01d200", "ffffff00", "abcdef00" });
            Assert.AreEqual("pabcdef", MediaPointRule.NewId(record, () => hex.Dequeue()), "never a point's id nor one a link names");
            Assert.That(MediaPointRule.NewId(record), Does.Match("^p[0-9a-f]{6}$"));
            Assert.Throws<System.InvalidOperationException>(() => MediaPointRule.FreeId(new[] { "p000000" }, "p", () => "00000000"));
        }

        [Test]
        public void Links_PointsThenParts_EmptyLeftOut()
        {
            var links = MediaPointRule.Links(Mixed());
            CollectionAssert.AreEqual(new[] { ("torreao", "m:m_a"), ("p1a2b3c", "m:m_b/d:gone"), ("pt2", "poi:fabric") }, links);
        }
    }
}
