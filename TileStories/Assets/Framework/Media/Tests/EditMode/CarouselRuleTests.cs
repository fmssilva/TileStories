using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // CarouselRule (MD-111, 247): the item page's list = the gallery's with its filter when opened from the gallery, else All; an
    // implicit record is listed by its file; a step is clamped at both ends (no wrap); each thumbnail carries its kind mark.
    [Category("Media")]
    public class CarouselRuleTests
    {
        private static MediaSet Set() => new MediaSet("poi:painting", new List<MediaRecord>
        {
            new MediaRecord { id = "m_1", kind = MediaRecordKinds.Picture },
            new MediaRecord { id = "m_2", kind = MediaRecordKinds.Video, length = 55 },
            new MediaRecord { id = "", kind = MediaRecordKinds.Picture, file = "images/paco_before_1755.jpg" },
            new MediaRecord { id = "m_4", kind = MediaRecordKinds.Video },
        });

        [Test]
        public void FromTheGallery_TheFilteredList_FromAnywhereElse_All()
        {
            CollectionAssert.AreEqual(new[] { "m_2", "m_4" }, CarouselRule.ListFor(Set(), MediaRecordKinds.Video, true));
            var all = CarouselRule.ListFor(Set(), MediaRecordKinds.Video, false);
            Assert.AreEqual(4, all.Count, "a block, the guide, On tap or the wall: All, whatever the gallery's filter");
            Assert.AreEqual(4, CarouselRule.ListFor(Set(), "", true).Count, "the gallery on All");
            Assert.AreEqual(RegionLookupRule.Key("images/paco_before_1755.jpg"), all[2], "an implicit record is listed by its file");
            Assert.IsEmpty(CarouselRule.ListFor(null, "", false));
        }

        [Test]
        public void Next_IsClampedAtBothEnds_NoWrap_AndPositionCountsFromOne()
        {
            var list = new[] { "a", "b", "c" };
            Assert.AreEqual("b", CarouselRule.Next(list, "a", 1));
            Assert.AreEqual("c", CarouselRule.Next(list, "c", 1), "the last stays the last");
            Assert.AreEqual("a", CarouselRule.Next(list, "a", -1), "the first stays the first");
            Assert.AreEqual("a", CarouselRule.Next(list, "zz", 1), "an item not in the list: the first");
            Assert.AreEqual("", CarouselRule.Next(new string[0], "a", 1));
            Assert.AreEqual((2, 0), (CarouselRule.Position(list, "b"), CarouselRule.Position(list, "zz")), "«2 of 3»");
        }

        [Test]
        public void EachKind_HasItsMark_AVideoItsLength()
        {
            Assert.AreEqual("0:55", CarouselRule.Mark(new MediaRecord { kind = MediaRecordKinds.Video, length = 55 }));
            Assert.AreEqual("", CarouselRule.Mark(new MediaRecord { kind = MediaRecordKinds.Video }), "a video with no length yet: no mark");
            Assert.AreEqual("3D", CarouselRule.Mark(new MediaRecord { kind = MediaRecordKinds.Model }));
            Assert.AreEqual("360°", CarouselRule.Mark(new MediaRecord { kind = MediaRecordKinds.Panorama }));
            Assert.AreEqual("⇆", CarouselRule.Mark(new MediaRecord { kind = MediaRecordKinds.Picture, then_now = { now = "wall" } }));
            Assert.AreEqual("✦", CarouselRule.Mark(new MediaRecord { kind = MediaRecordKinds.Animation }));
            Assert.AreEqual("♪", CarouselRule.Mark(new MediaRecord { kind = MediaRecordKinds.Audio }));
            Assert.AreEqual("", CarouselRule.Mark(new MediaRecord { kind = MediaRecordKinds.Picture }));
        }
    }
}
