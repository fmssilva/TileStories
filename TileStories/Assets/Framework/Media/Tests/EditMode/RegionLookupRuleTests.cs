using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // RegionLookupRule + RegionRectRule.InFrame (DC-212): picture file -> its media record -> a detail by id, its name, "x (missing)" for
    // one that is gone, the detail's show path, and where a detail of the natural picture sits on a frame the picture fills by
    // scale-and-crop (centred).
    [Category("Media")]
    public class RegionLookupRuleTests
    {
        private static readonly List<MediaRecord> Media = new()
        {
            new MediaRecord { id = "m_lamp_1", file = "images/castle_hero.jpg" },
            new MediaRecord
            {
                id = "m_painting_1", file = "images/paco_before_1755.jpg", regions = new List<MediaRegion>
                {
                    new MediaRegion { id = "torreao", name = new List<ScopeCell> { new("en", "the tower") }, rect = new[] { 0f, 0.2f, 0.25f, 0.42f } },
                    null,
                },
            },
        };

        [Test]
        public void APicture_FindsItsRecord_ByItsStoredPath()
        {
            Assert.AreEqual("m_painting_1", RegionLookupRule.RecordOf(Media, "images/paco_before_1755.jpg")?.id);
            Assert.AreEqual("m_painting_1", RegionLookupRule.RecordOf(Media, " images\\paco_before_1755.jpg ")?.id, "trimmed, either slash");
            Assert.IsNull(RegionLookupRule.RecordOf(Media, "images/other.jpg"));
            Assert.IsNull(RegionLookupRule.RecordOf(Media, ""));
            Assert.IsNull(RegionLookupRule.RecordOf(null, "images/castle_hero.jpg"));
            Assert.AreEqual(1, RegionLookupRule.RegionsOf(Media, "images/paco_before_1755.jpg").Count, "a null entry is skipped");
            Assert.AreEqual(0, RegionLookupRule.RegionsOf(Media, "images/castle_hero.jpg").Count);
        }

        [Test]
        public void ADetail_ByIdAndName_AGoneOneReadsMissing_NeverThrows()
        {
            const string file = "images/paco_before_1755.jpg";
            Assert.AreEqual("torreao", RegionLookupRule.Region(Media, file, "torreao")?.id);
            Assert.IsNull(RegionLookupRule.Region(Media, file, "palace"));
            Assert.IsNull(RegionLookupRule.Region(Media, file, null));
            Assert.AreEqual("the tower", RegionLookupRule.NameOr(Media, file, "torreao", new WordAt("en", "")));
            Assert.AreEqual("tower (missing)", RegionLookupRule.NameOr(Media, file, "palace", new WordAt("en", ""), "tower"), "by the name the caller knows");
            Assert.AreEqual("palace (missing)", RegionLookupRule.NameOr(Media, "images/nowhere.jpg", "palace", WordAt.Author), "else the id is all there is");
        }

        [Test]
        public void ADetailsPath_IsPlaceBlockPictureDetail()
        {
            Assert.AreEqual("poi:paco/b:b_gal/m:2/d:torreao", RegionLookupRule.Path("paco", "b_gal", 2, "torreao"));
            Assert.IsNotNull(ShowTarget.Parse(RegionLookupRule.Path("paco", "b_gal", 2, "torreao")));
        }

        [Test]
        public void ADetail_OnAFrame_ThePictureFillsByScaleAndCrop()
        {
            var tower = new Rect(0f, 0.2f, 0.25f, 0.42f);
            Assert.AreEqual(tower, RegionRectRule.InFrame(tower, 1.5f, 1.5f), "the same shape: where it was drawn");
            // - a 2:1 picture in a 1:1 frame shows its middle half across: x 0.25-0.75 of the picture
            var wide = RegionRectRule.InFrame(new Rect(0.25f, 0.2f, 0.25f, 0.4f), 2f, 1f);
            Assert.AreEqual(0f, wide.x, 1e-5f);
            Assert.AreEqual(0.5f, wide.width, 1e-5f);
            Assert.AreEqual((0.2f, 0.4f), (wide.y, wide.height), "the height is all shown");
            // - a 1:2 picture in a 1:1 frame shows its middle half down
            var tall = RegionRectRule.InFrame(new Rect(0.45f, 0.45f, 0.1f, 0.1f), 0.5f, 1f);
            Assert.AreEqual(0.5f, tall.center.x, 1e-5f, "a centred detail stays centred");
            Assert.AreEqual(0.5f, tall.center.y, 1e-5f);
            Assert.AreEqual(0.2f, tall.height, 1e-5f);
            Assert.AreEqual(tower, RegionRectRule.InFrame(tower, 0f, 1f), "no picture size: as drawn");
        }
    }
}
