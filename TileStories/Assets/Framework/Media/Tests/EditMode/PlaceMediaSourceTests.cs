using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The sources (MD-302, 363; Editor 3.3.4, 3.1.8): a place's explicit set = its ids in order (unknown left out, a repeat once); its
    // implicit set = the card's media files in the card's SHOWN order, each matched to its record by file, a file once; the wall's set =
    // media-kit.json > set.items. Read, never copied: nothing is written.
    [Category("Media")]
    public class PlaceMediaSourceTests
    {
        private static MediaRecord Rec(string id, string file, string kind = MediaRecordKinds.Picture) => new MediaRecord { id = id, file = file, kind = kind };

        private static IReadOnlyList<MediaFile> FilesOf(POIData place, CardSettings settings) => CardMediaFilesRule.Files(place, settings, BlockRegistry.Shared);

        // The LivingRoom painting (no media field), copied so nothing reaches the wall's files. Its implicit set, in the card's shown order:
        //   header ribeira_palace_hero · gallery paco_gallery_1..4 · before paco_before_1755 · hotspot paco_hotspots · zoom azulejo_detail ·
        //   video lisbon_square_castle_55s · audio guide_paco_en (its own file; the PT one is a language's). The 3D and the 360 hold stock
        //   keys (default:...), the after picture is the «now»: none of them counts.
        [Test]
        public void ThePainting_HasNoMediaField_AndItsImplicitSetIsItsCardsFiles_InTheShownOrder()
        {
            var config = TestWall.LoadWithoutSwitches();
            var place = JsonUtility.FromJson<POIData>(JsonUtility.ToJson(config.pois.Single(p => p.id == "painting")));
            Assert.IsFalse(PlaceMediaSource.IsExplicit(place), "precondition: the painting names no set of its own");
            var set = PlaceMediaSource.Set(place, new List<MediaRecord>(), FilesOf(place, config.card_settings));
            Assert.AreEqual("poi:painting", set.Subject);
            CollectionAssert.AreEqual(new[]
            {
                "images/ribeira_palace_hero.jpg",
                "images/paco_gallery_1.jpg",
                "images/paco_gallery_2.jpg",
                "images/paco_gallery_3.jpg",
                "images/paco_gallery_4.jpg",
                "images/paco_before_1755.jpg",
                "images/paco_hotspots.jpg",
                "images/azulejo_detail.jpg",
                "video/lisbon_square_castle_55s.mp4",
                "audio/guide_paco_en.mp3",
            }, set.Items.Select(r => r.file).ToArray());
            Assert.IsTrue(set.Items.All(r => r.id == ""), "no record yet: each is a record in memory only, never written");
            var withRecord = PlaceMediaSource.Set(place, new[] { Rec("m_painting_1", set.Items[1].file) }, FilesOf(place, config.card_settings));
            Assert.AreEqual("m_painting_1", withRecord.Items[1].id, "a file with a record is that record");
        }

        [Test]
        public void TheExplicitExample_ListsItsIdsInTheAuthorsOrder_BestOfOnly()
        {
            var place = JsonUtility.FromJson<POIData>("{\"id\":\"painting\",\"media\":{\"items\":[\"m_painting_2\",\"m_painting_1\"],\"blocks\":\"best_of\"}}");
            var records = new[] { Rec("m_painting_1", "images/a.jpg"), Rec("m_painting_2", "images/b.jpg") };
            var set = PlaceMediaSource.Set(place, records, new[] { new MediaFile("images/zz.jpg", MediaRecordKinds.Picture) });
            CollectionAssert.AreEqual(new[] { "m_painting_2", "m_painting_1" }, set.Items.Select(r => r.id).ToArray(), "explicit: the card's files do not count");
            var blocks = MediaHighlightsRule.Blocks(set, 8, place.media.blocks);
            Assert.AreEqual((MediaHighlightsRule.BestOf, ""), (blocks.Main, blocks.Extra));
        }

        [Test]
        public void UnknownIdsAreLeftOut_AndARepeatOrARepeatedFileCountsOnce()
        {
            var place = new POIData { id = "p", media = { items = { "m_b", "m_gone", "m_a", "m_b" } } };
            var records = new[] { Rec("m_a", "a.jpg"), Rec("m_b", "b.jpg") };
            CollectionAssert.AreEqual(new[] { "m_b", "m_a" }, PlaceMediaSource.Set(place, records, null).Items.Select(r => r.id).ToArray());
            CollectionAssert.AreEqual(new[] { "m_gone" }, PlaceMediaSource.Unknown(place, records));

            var implicitPlace = new POIData { id = "p" };
            var files = new[] { new MediaFile("a.jpg", MediaRecordKinds.Picture), new MediaFile("v.mp4", MediaRecordKinds.Video), new MediaFile("a.jpg", MediaRecordKinds.Picture) };
            var set = PlaceMediaSource.Set(implicitPlace, records, files);
            CollectionAssert.AreEqual(new[] { "m_a", "" }, set.Items.Select(r => r.id).ToArray(), "a.jpg once, matched to its record");
            Assert.AreEqual((MediaRecordKinds.Video, "v.mp4"), (set.Items[1].kind, set.Items[1].file), "the kind from the card's field");
        }

        // The planted break of U-MD1b: walking place.card.blocks raw instead of the shown order turns this red
        [Test]
        public void APlaceWhoseFamilyOrderDiffersFromItsRawOrder_ListsInTheShownOrder()
        {
            var place = CardMediaFilesRuleTests.Place(
                CardMediaFilesRuleTests.Block("block_1", BuiltInBlocks.AudioGuideKind, (BuiltInBlocks.AudioGuideClipField, "audio/guide.mp3")),
                CardMediaFilesRuleTests.Block("block_2", BuiltInBlocks.GalleryKind),
                CardMediaFilesRuleTests.Block("block_3", BuiltInBlocks.ZoomImageKind, (BuiltInBlocks.ZoomImageImageField, "images/detail.jpg")));
            place.card.blocks[1].fields.Add(new BlockFieldValue
            {
                key = BuiltInBlocks.GalleryItemsField,
                items = new List<BlockItemData>
                {
                    new BlockItemData { fields = { new BlockItemFieldValue { key = BuiltInBlocks.GalleryImageField, asset = "images/g1.jpg" } } },
                    new BlockItemData { fields = { new BlockItemFieldValue { key = BuiltInBlocks.GalleryImageField, asset = "images/g2.jpg" } } },
                },
            });
            var set = PlaceMediaSource.Set(place, new[] { Rec("m_detail", "images/detail.jpg") }, FilesOf(place, new CardSettings()));
            CollectionAssert.AreEqual(new[] { "images/g1.jpg", "images/g2.jpg", "images/detail.jpg", "audio/guide.mp3" }, set.Items.Select(r => r.file).ToArray(),
                "the Media family (30) before Guides (40), authored order inside a family; never the raw list (guide first)");
            Assert.AreEqual("m_detail", set.Items[2].id);
        }

        [Test]
        public void TheWallsSet_IsTheKitsIds_InTheAuthorsOrder()
        {
            var kit = JsonUtility.FromJson<MediaKitDocument>("{\"format\":\"media-kit\",\"version\":1,\"set\":{\"items\":[\"m_wall_1\",\"m_none\",\"m_wall_2\"]}}");
            var set = WallMediaSource.Set(kit, new[] { Rec("m_wall_2", "b.jpg"), Rec("m_wall_1", "a.jpg") });
            Assert.AreEqual(MediaSet.Wall, set.Subject);
            CollectionAssert.AreEqual(new[] { "m_wall_1", "m_wall_2" }, set.Items.Select(r => r.id).ToArray());
            Assert.IsEmpty(WallMediaSource.Set(null, null).Items);
        }
    }
}
