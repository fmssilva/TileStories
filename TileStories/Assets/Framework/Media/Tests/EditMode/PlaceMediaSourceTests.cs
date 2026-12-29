using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // A place's media sets: its ids, its card's files, the wall's set.
    // Explicit = its ids in order (unknown out, a repeat once); implicit = the card's files (header, guide) in shown order.
    // The wall's set is media-kit.json > set.items; read, never copied: nothing is written.
    [Category("Media")]
    public class PlaceMediaSourceTests
    {
        private static MediaRecord Rec(string id, string file, string kind = MediaRecordKinds.Picture) => new MediaRecord { id = id, file = file, kind = kind };

        private static IReadOnlyList<MediaFile> FilesOf(POIData place, CardSettings settings) => CardMediaFilesRule.Files(place, settings, BlockRegistry.Shared);

        [Test]
        public void ThePainting_WithoutItsList_ItsImplicitSetIsItsCardsFiles_TheHeaderAndTheGuide()
        {
            var config = TestWall.LoadWithoutSwitches();
            var place = JsonUtility.FromJson<POIData>(JsonUtility.ToJson(config.pois.Single(p => p.id == "painting")));
            Assert.IsTrue(PlaceMediaSource.IsExplicit(place), "precondition: the painting names its own set (U-CARD-MEDIA-DATA)");
            place.media.items = new List<string>();
            Assert.IsFalse(PlaceMediaSource.IsExplicit(place));
            var set = PlaceMediaSource.Set(place, new List<MediaRecord>(), FilesOf(place, config.card_settings));
            Assert.AreEqual("poi:painting", set.Subject);
            CollectionAssert.AreEqual(new[] { "images/ribeira_palace_hero.jpg", "audio/guide_paco_en.mp3" }, set.Items.Select(r => r.file).ToArray(),
                "no author media block is left: the card's own files are its header picture and its guide");
            Assert.IsTrue(set.Items.All(r => r.id == ""), "no record yet: each is a record in memory only, never written");
            var withRecord = PlaceMediaSource.Set(place, new[] { Rec("m_painting_1", set.Items[1].file) }, FilesOf(place, config.card_settings));
            Assert.AreEqual("m_painting_1", withRecord.Items[1].id, "a file with a record is that record");
        }

        [Test]
        public void EveryMediaFileAPlaceShows_ExistsOnDisk_ItsRecordsAndItsCardsOwn()
        {
            var load = WallDataStore.LoadAuthoring(TestPaths.WallData, null);
            CollectionAssert.IsEmpty(load.Refused);
            var records = load.Documents.Items(WallRegistrations.Media);
            var missing = new List<string>();
            int seen = 0;
            foreach (var place in load.Config.pois)
                foreach (var record in PlaceMediaSource.Set(place, records, FilesOf(place, load.Config.card_settings)).Items)
                {
                    string now = record.then_now?.now ?? "";
                    if (now.Length > 0 && !records.Any(r => r.id == now)) missing.Add(place.id + " " + record.id + ": its now " + now + " is no record");
                    foreach (string file in new[] { record.file, record.preview?.image, record.audio_picture }.Concat(record.picture ?? new List<string>()))
                    {
                        if (string.IsNullOrEmpty(file) || file.StartsWith(MediaPathRule.DefaultKeyPrefix)) continue;
                        seen++;
                        if (!File.Exists(Path.Combine(TestPaths.WallCardMedia, file)))
                            missing.Add(place.id + " " + (record.id.Length > 0 ? record.id : "(card)") + ": " + file);
                    }
                }
            Assert.Greater(seen, 20, "precondition: the LivingRoom's places show their media");
            CollectionAssert.IsEmpty(missing, "every file a place's media set shows is in the wall's media folder");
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

        [Test]
        public void APlaceWhoseFamilyOrderDiffersFromItsRawOrder_ListsInTheShownOrder()
        {
            var header = CardMediaFilesRuleTests.Block("block_2", BuiltInBlocks.HeaderKind, (BuiltInBlocks.HeaderImageField, "images/front.jpg"));
            header.fields.Add(new BlockFieldValue { key = BlockStackBuilder.HeaderTitleField, text = new List<ScopeCell> { new ScopeCell("en", "North Tower") } });
            var place = CardMediaFilesRuleTests.Place(
                CardMediaFilesRuleTests.Block("block_1", BuiltInBlocks.AudioGuideKind, (BuiltInBlocks.AudioGuideClipField, "audio/guide.mp3")), header);
            var set = PlaceMediaSource.Set(place, new[] { Rec("m_front", "images/front.jpg") }, FilesOf(place, new CardSettings()));
            CollectionAssert.AreEqual(new[] { "images/front.jpg", "audio/guide.mp3" }, set.Items.Select(r => r.file).ToArray(),
                "the header before Guides; never the raw list (guide first)");
            Assert.AreEqual("m_front", set.Items[0].id);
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
