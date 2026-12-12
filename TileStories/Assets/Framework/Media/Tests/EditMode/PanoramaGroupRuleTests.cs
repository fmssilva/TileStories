using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The views of a 360 group (MD-331, 405, 471): the label as data, the order, the path
    [Category("Media")]
    public class PanoramaGroupRuleTests
    {
        private static MediaRecord View(string id, string group, int order, params MediaPoint[] points)
        {
            var r = new MediaRecord { id = id, kind = MediaRecordKinds.Panorama, panorama = new MediaPanorama { order = order, points = points.ToList() } };
            if (group != "") r.panorama.group = new List<ScopeCell> { new ScopeCell("en", group) };
            return r;
        }

        private static MediaSet Floor(out MediaRecord a, out MediaRecord b)
        {
            a = View("m_room_a", "Upper floor", 1, new MediaPoint { id = "p1a2b3c", yaw = 90f, opens = "m:m_room_b" });
            b = View("m_room_b", "Upper floor", 2);
            var other = View("m_garden", "Garden", 1);
            var none = View("m_alone", "", 1);
            var picture = new MediaRecord { id = "m_pic", kind = MediaRecordKinds.Picture };
            return new MediaSet("poi:x", new List<MediaRecord> { b, none, a, other, picture });
        }

        [Test]
        public void TheViews_AreTheGroups_ByOrderThenTheSetsOrder()
        {
            var set = Floor(out var a, out var b);
            CollectionAssert.AreEqual(new[] { "m_room_a", "m_room_b" }, PanoramaGroupRule.Views(set, a).Select(v => v.id).ToArray(), "order 1 before order 2, though the set lists b first");
            var tie = new MediaSet("poi:x", new List<MediaRecord> { View("t2", "G", 1), View("t1", "G", 1) });
            CollectionAssert.AreEqual(new[] { "t2", "t1" }, PanoramaGroupRule.Views(tie, tie.Items[1]).Select(v => v.id).ToArray(), "the same order keeps the set's order");
        }

        [Test]
        public void TheLabel_IsGroupNAndCount_AndNullWithoutAGroup()
        {
            var set = Floor(out var a, out var b);
            Assert.AreEqual(("Upper floor", 1, 2), PanoramaGroupRule.Label(set, a).Value);
            Assert.AreEqual(("Upper floor", 2, 2), PanoramaGroupRule.Label(set, b).Value);
            Assert.IsNull(PanoramaGroupRule.Label(set, set.Items.Single(r => r.id == "m_alone")), "an empty group has no label");
            Assert.IsNull(PanoramaGroupRule.Label(set, View("m_out", "Upper floor", 3)), "a view that is not in the set has none");
            Assert.IsNull(PanoramaGroupRule.Label(MediaSet.Empty, a));
        }

        [Test]
        public void APoint_IsAPath_WhenItOpensAnotherViewOfTheSameGroup()
        {
            var set = Floor(out var a, out var b);
            var point = a.panorama.points[0];
            Assert.IsTrue(PanoramaGroupRule.IsPath(point, set, a));
            point.opens = "m:m_garden";
            Assert.IsFalse(PanoramaGroupRule.IsPath(point, set, a), "another group");
            point.opens = "m:m_room_a";
            Assert.IsFalse(PanoramaGroupRule.IsPath(point, set, a), "itself");
            point.opens = "m:m_room_b/p:p1";
            Assert.IsFalse(PanoramaGroupRule.IsPath(point, set, a), "a point inside it is not a path");
            point.opens = "b:block_1";
            Assert.IsFalse(PanoramaGroupRule.IsPath(point, set, a));
            point.opens = "";
            Assert.IsFalse(PanoramaGroupRule.IsPath(point, set, a), "a label only");
        }
    }
}
