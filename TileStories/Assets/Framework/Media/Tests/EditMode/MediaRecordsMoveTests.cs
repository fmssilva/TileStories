// MediaRecordsMove: each media block kind, the place's list, the moved LivingRoom.
// Values fill only empty record fields, only for the kinds asked; the set becomes its own list in card order; Plan writes nothing.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Media")]
    public class MediaRecordsMoveTests
    {
        private const MediaRecordsMove.Moves OldKinds = MediaRecordsMove.Moves.AudioGuide | MediaRecordsMove.Moves.BeforeAfter | MediaRecordsMove.Moves.StartHeading;

        private static BlockInstanceData Block(string key, string kind, params (string Key, string Asset)[] fields) =>
            new BlockInstanceData { key = key, kind = kind, fields = fields.Select(f => new BlockFieldValue { key = f.Key, asset = f.Asset }).ToList() };

        private static List<ScopeCell> Words(string en, string pt = null)
        {
            var cells = new List<ScopeCell> { new ScopeCell("en|expert", en) };
            if (pt != null) cells.Add(new ScopeCell("pt|expert", pt));
            return cells;
        }

        private static BlockFieldValue Text(string key, string en, string pt = null) => new BlockFieldValue { key = key, text = Words(en, pt) };

        private static BlockItemData Row(params BlockItemFieldValue[] fields) => new BlockItemData { fields = fields.ToList() };

        private static WallDocumentSet Wall(params POIData[] places) => new WallDocumentSet { Config = new WallConfigData { pois = places.ToList() } };

        private static POIData Place(string id, params BlockInstanceData[] blocks)
        {
            var place = new POIData { id = id, name = new List<ScopeCell> { new ScopeCell("en", "The " + id) } };
            place.card.blocks.AddRange(blocks);
            return place;
        }

        private static WallDocumentSet Documents()
        {
            var place = Place("quay",
                Block("block_1", BuiltInBlocks.AudioGuideKind, (BuiltInBlocks.AudioGuideClipField, "audio/quay_en.mp3"), (BuiltInBlocks.AudioGuideCaptionsField, "audio/quay_en.vtt")),
                Block("block_2", BuiltInBlocks.BeforeAfterKind, (BuiltInBlocks.BeforeAfterBeforeField, "images/quay_1750.jpg"), (BuiltInBlocks.BeforeAfterAfterField, "images/quay_today.jpg")));
            return Wall(place, new POIData { id = "tower" });
        }

        private static string Text(WallDocumentSet d) =>
            JsonUtility.ToJson(d.Config) + string.Join("|", d.Items(WallRegistrations.Media).Select(r => JsonUtility.ToJson(r)));

        private static BlockInstanceData Gallery(params (string File, string Caption, string Credit)[] pictures)
        {
            var block = Block("block_g", BuiltInBlocks.GalleryKind);
            block.fields.Add(new BlockFieldValue
            {
                key = BuiltInBlocks.GalleryItemsField,
                items = pictures.Select(p => Row(
                    new BlockItemFieldValue { key = BuiltInBlocks.GalleryImageField, asset = p.File },
                    new BlockItemFieldValue { key = BuiltInBlocks.GalleryCaptionField, text = p.Caption == null ? new List<ScopeCell>() : Words(p.Caption, "pt " + p.Caption) },
                    new BlockItemFieldValue { key = BuiltInBlocks.GalleryCreditField, text = p.Credit == null ? new List<ScopeCell>() : Words(p.Credit) })).ToList(),
            });
            return block;
        }

        private static BlockItemData Spot(float x, float y, string title, string opens = "") => Row(
            new BlockItemFieldValue { key = BuiltInBlocks.HotspotXField, number = x },
            new BlockItemFieldValue { key = BuiltInBlocks.HotspotYField, number = y },
            new BlockItemFieldValue { key = BuiltInBlocks.HotspotTitleField, text = Words(title) },
            new BlockItemFieldValue { key = BuiltInBlocks.HotspotTextField, text = Words(title + " text") },
            new BlockItemFieldValue { key = BuiltInBlocks.HotspotOpensBlockField, value = opens });

        private static BlockInstanceData Hotspot(string key, string file, params BlockItemData[] spots)
        {
            var block = Block(key, BuiltInBlocks.HotspotImageKind, (BuiltInBlocks.HotspotImageField, file));
            block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.HotspotItemsField, items = spots.ToList() });
            return block;
        }

        [Test]
        public void Plan_GivesTheRecords_AndWritesNothing()
        {
            var documents = Documents();
            string before = Text(documents);
            var plans = MediaRecordsMove.Plan(documents, OldKinds);

            Assert.AreEqual(before, Text(documents), "a dry run: the documents are untouched");
            var plan = plans.Single();
            Assert.AreEqual("quay", plan.Place.id, "only the place with the blocks");
            var audio = plan.Added.Single(r => r.kind == MediaRecordKinds.Audio);
            Assert.AreEqual(("audio/quay_en.mp3", "audio/quay_en.vtt"), (audio.file, audio.transcript), "the clip, its captions as the transcript");
            var after = plan.Added.Single(r => r.file == "images/quay_today.jpg");
            var then = plan.Added.Single(r => r.file == "images/quay_1750.jpg");
            Assert.AreEqual(after.id, then.then_now.now, "the before shows the after as its now");
            Assert.AreEqual(3, plan.Added.Count);
            Assert.IsTrue(plan.Added.All(r => r.id.StartsWith("m_quay_")), "the place's new ids");
            Assert.IsEmpty(plan.Changed);
            Assert.IsNull(plan.Items, "the list waits for its own kind");
            MediaRecordsMove.Apply(documents, plans);
            Assert.AreEqual(3, documents.Items(WallRegistrations.Media).Count, "the records join the wall's");
        }

        [Test]
        public void Plan_MovesOnlyTheKindsAsked()
        {
            var plan = MediaRecordsMove.Plan(Documents(), MediaRecordsMove.Moves.BeforeAfter).Single();
            Assert.IsTrue(plan.Added.All(r => r.kind == MediaRecordKinds.Picture), "no audio record");
            Assert.AreEqual(2, plan.Added.Count);
            Assert.IsEmpty(MediaRecordsMove.Plan(Documents(), MediaRecordsMove.Moves.StartHeading), "no 360 here");
        }

        [Test]
        public void Plan_KeepsARecordThatExists_AndListsItAsChanged()
        {
            var documents = Documents();
            documents.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_quay_1", kind = MediaRecordKinds.Picture, file = "images/quay_1750.jpg" });
            var plan = MediaRecordsMove.Plan(documents, OldKinds).Single();
            var then = plan.Changed.Single();
            Assert.AreEqual("m_quay_1", then.id, "its own record, not a new one");
            Assert.AreEqual(plan.Added.Single(r => r.file == "images/quay_today.jpg").id, then.then_now.now);
            Assert.AreEqual("", documents.Items(WallRegistrations.Media)[0].then_now.now, "the wall's record itself is untouched");
            Assert.IsFalse(plan.Added.Any(r => r.id == "m_quay_1"), "a new id never repeats one");
        }

        [Test]
        public void AudioGuide_NamesTheRecordFromTheEnglishTitle_AndALaterPlaceWithTheSameClipKeepsItsLine()
        {
            var bare = Block("block_1", BuiltInBlocks.AudioGuideKind, (BuiltInBlocks.AudioGuideClipField, "audio/paco_en.mp3"));
            bare.fields.Add(new BlockFieldValue { key = BuiltInBlocks.AudioGuideTitleField,
                text = new List<ScopeCell> { new ScopeCell("pt|expert", "O pa\u00e7o"), new ScopeCell("en|expert", "The palace") } });
            var first = Place("fair", bare);
            var second = Place("palace", Block("block_1", BuiltInBlocks.AudioGuideKind,
                (BuiltInBlocks.AudioGuideClipField, "audio/paco_en.mp3"), (BuiltInBlocks.AudioGuideCaptionsField, "audio/paco_en.vtt")));
            var documents = Wall(first, second);

            var plans = MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.AudioGuide);
            Assert.AreEqual(2, plans.Count, "the second place keeps its line though the record is the first's");
            var record = plans[0].Added.Single();
            Assert.AreEqual(("The palace", "audio/paco_en.vtt"), (record.name, record.transcript), "the English title (any of its profiles), the later captions");
            Assert.IsEmpty(plans[1].Added);
            StringAssert.Contains("(its record), transcript audio/paco_en.vtt", plans[1].Lines.Single());
            MediaRecordsMove.Apply(documents, plans);
            Assert.AreEqual(1, documents.Items(WallRegistrations.Media).Count, "one record for the one clip");
        }

        [Test]
        public void Gallery_CaptionAndCredit_FillOnlyAnEmptyRecordField_InEveryLanguage()
        {
            var documents = Wall(Place("quay", Gallery(("images/a.jpg", "The quay", "Photo, 2010"), ("images/b.jpg", "A boat", null))));
            documents.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_quay_1", file = "images/b.jpg", caption = Words("Its own words") });

            var plan = MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.Gallery).Single();
            var a = plan.Added.Single();
            Assert.AreEqual(("images/a.jpg", 2, 1), (a.file, a.caption.Count, a.credit.Count), "both languages of the caption, the credit");
            Assert.AreEqual("pt The quay", a.caption.Single(c => c.key == "pt|expert").value);
            Assert.IsEmpty(plan.Changed, "a caption already in the record wins over the block's");
            StringAssert.Contains("images/b.jpg (its record), its own caption stays", string.Join("\n", plan.Lines));
        }

        [Test]
        public void ZoomImage_CaptionMoves_AndAStockFileIsNotTheWallsMedia()
        {
            var zoom = Block("block_z", BuiltInBlocks.ZoomImageKind, (BuiltInBlocks.ZoomImageImageField, "images/z.jpg"));
            zoom.fields.Add(Text(BuiltInBlocks.ZoomImageCaptionField, "Ships"));
            var stock = Block("block_s", BuiltInBlocks.ZoomImageKind, (BuiltInBlocks.ZoomImageImageField, "default:azulejo_detail"));
            stock.fields.Add(Text(BuiltInBlocks.ZoomImageCaptionField, "A generated pattern"));
            var plan = MediaRecordsMove.Plan(Wall(Place("quay", zoom, stock)), MediaRecordsMove.Moves.ZoomImage).Single();
            Assert.AreEqual("Ships", plan.Added.Single().caption[0].value);
            Assert.AreEqual("images/z.jpg", plan.Added.Single().file, "no record for the framework's stand-in");
        }

        [Test]
        public void Hotspot_SpotsBecomeBoxedPoints_TheSecondBlockMergesItsLinks_AndAMediaBlockLinkNamesItsRecord()
        {
            var ba = Block("block_ba", BuiltInBlocks.BeforeAfterKind, (BuiltInBlocks.BeforeAfterBeforeField, "images/then.jpg"), (BuiltInBlocks.BeforeAfterAfterField, "images/now.jpg"));
            var text = Block("block_t", BuiltInBlocks.RichTextKind);
            var numbered = Hotspot("block_h1", "images/panel.jpg", Spot(0.4f, 0.09f, "The castle", "block_t"), Spot(0.73f, 0.06f, "A tower"), Spot(0.5f, 0.5f, ""));
            var loupes = Hotspot("block_h2", "images/panel.jpg", Spot(0.4f, 0.09f, "The castle"), Spot(0.73f, 0.06f, "A tower", "block_ba"));
            var place = Place("lamp", text, ba, numbered, loupes);
            var documents = Wall(place);

            var plans = MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.Hotspot);
            var panel = plans.Single().Added.Single(r => r.file == "images/panel.jpg");
            Assert.AreEqual(2, panel.regions.Count, "a spot with no title is not shown; the second block's same spots merge");
            var castle = panel.regions[0];
            CollectionAssert.AreEqual(new[] { 0.38f, 0.07f, 0.04f, 0.04f }, castle.rect, "the smallest box, centred on the spot");
            Assert.AreEqual(MediaPointRule.Place.Rect, MediaPointRule.Where(castle, MediaPointRule.Home.Regions), "the picture draws it");
            StringAssert.StartsWith(RegionRectRule.IdPrefix, castle.id);
            Assert.AreEqual("poi:lamp/b:block_t", castle.opens, "a card block stays a card block");
            var then = plans.Single().Added.Single(r => r.file == "images/then.jpg");
            Assert.AreEqual("poi:lamp/m:" + then.id, panel.regions[1].opens, "a media block that leaves: its record's item page");
            Assert.AreEqual("A tower text", panel.regions[1].text[0].value);

            MediaRecordsMove.Apply(documents, plans);
            Assert.IsEmpty(MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.Hotspot), "a second run: nothing to move");
        }

        [Test]
        public void Video_ChaptersTranscriptPreviewAndName_MoveOnce()
        {
            var video = Block("block_v", BuiltInBlocks.VideoKind, (BuiltInBlocks.VideoClipField, "video/film.mp4"), (BuiltInBlocks.VideoPosterField, "video/poster.jpg"));
            video.fields.Add(new BlockFieldValue { key = BuiltInBlocks.VideoCaptionsField, asset = "video/film.vtt",
                asset_by_language = new List<ScopeCell> { new ScopeCell("pt", "video/film_pt.vtt"), new ScopeCell("", "video/film_x.vtt") } });
            video.fields.Add(Text(BuiltInBlocks.VideoTitleField, "The square", "A pra\u00e7a"));
            video.fields.Add(new BlockFieldValue { key = BuiltInBlocks.VideoChaptersField, items = new List<BlockItemData>
            {
                Row(new BlockItemFieldValue { key = BuiltInBlocks.VideoChapterTimeField, value = "0:20" }, new BlockItemFieldValue { key = BuiltInBlocks.VideoChapterLabelField, text = Words("The view", "A vista") }),
                Row(new BlockItemFieldValue { key = BuiltInBlocks.VideoChapterTimeField, value = "0:00" }, new BlockItemFieldValue { key = BuiltInBlocks.VideoChapterLabelField, text = Words("The square") }),
                Row(new BlockItemFieldValue { key = BuiltInBlocks.VideoChapterTimeField, value = "soon" }, new BlockItemFieldValue { key = BuiltInBlocks.VideoChapterLabelField, text = Words("Bad time") }),
            } });
            var documents = Wall(Place("quay", video));
            var plans = MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.Video);
            var r = plans.Single().Added.Single();
            Assert.AreEqual((MediaRecordKinds.Video, "The square", "video/poster.jpg", "video/film.vtt"), (r.kind, r.name, r.preview.image, r.transcript));
            Assert.AreEqual("pt", r.transcript_by_language.Single().key, "a captions file with no language is left out");
            CollectionAssert.AreEqual(new[] { 0f, 20f }, r.chapters.Select(c => c.at).ToArray(), "in time order; a row with no time is not a chapter");
            Assert.AreEqual("A vista", r.chapters[1].name.Single(c => c.key == "pt|expert").value);

            MediaRecordsMove.Apply(documents, plans);
            Assert.IsEmpty(MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.Video), "a second run: nothing to move");
        }

        [Test]
        public void ModelAndPanorama_NamesAndPreviews_AStockViewOnlyNamesItsRecord()
        {
            var model = Block("block_m", BuiltInBlocks.Model3DKind, (BuiltInBlocks.Model3DModelField, "models/room.glb"), (BuiltInBlocks.Model3DFallbackField, "images/room.jpg"));
            model.fields.Add(Text(BuiltInBlocks.Model3DTitleField, "The room"));
            var view = Block("block_p", BuiltInBlocks.Panorama360Kind, (BuiltInBlocks.Panorama360PanoramaField, "default:tiled_room_360"));
            view.fields.Add(Text(BuiltInBlocks.Panorama360TitleField, "The tiled room", "A sala"));
            var documents = Wall(Place("quay", model, view));
            documents.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_quay_1", kind = MediaRecordKinds.Panorama, file = "default:tiled_room_360" });

            var plan = MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.Model | MediaRecordsMove.Moves.Panorama).Single();
            var room = plan.Added.Single();
            Assert.AreEqual(("models/room.glb", "The room", "images/room.jpg"), (room.file, room.name, room.preview.image));
            var stock = plan.Changed.Single();
            Assert.AreEqual(2, stock.panorama.name.Count, "the 360's visitor name, every language");
            Assert.AreEqual("", stock.preview.image, "nothing else for a stand-in");
        }

        [Test]
        public void Items_TheImplicitSetBecomesTheList_InTheCardsOrder_AndAnOwnListOnlyGainsWhatItLacks()
        {
            var header = Block("block_1", BuiltInBlocks.HeaderKind, (BuiltInBlocks.HeaderImageField, "images/hero.jpg"));
            var implicitPlace = Place("quay", header, Gallery(("images/a.jpg", null, null), ("images/b.jpg", null, null)));
            var ownPlace = Place("tower", Block("block_1", BuiltInBlocks.HeaderKind, (BuiltInBlocks.HeaderImageField, "images/tower.jpg")),
                Gallery(("images/c.jpg", null, null), ("images/d.jpg", null, null)));
            var onlyHeader = Place("bridge", Block("block_1", BuiltInBlocks.HeaderKind, (BuiltInBlocks.HeaderImageField, "images/bridge.jpg")));
            var documents = Wall(implicitPlace, ownPlace, onlyHeader);
            documents.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_tower_1", file = "images/tower.jpg" });
            documents.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_tower_2", file = "images/d.jpg" });
            ownPlace.media.items = new List<string> { "m_tower_2", "m_tower_1" };

            var before = Files(documents, implicitPlace);
            var plans = MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.Items);
            Assert.AreEqual(2, plans.Count, "a place with only its header keeps its implicit set");
            MediaRecordsMove.Apply(documents, plans);

            Assert.IsTrue(PlaceMediaSource.IsExplicit(implicitPlace));
            CollectionAssert.AreEqual(before, Files(documents, implicitPlace), "the same media, the same order");
            CollectionAssert.AreEqual(new[] { "images/d.jpg", "images/tower.jpg", "images/c.jpg" }, Files(documents, ownPlace), "its own order, the missing picture at the end");
            StringAssert.Contains("its own list gains images/c.jpg at its end", plans[1].Lines.Single());
            Assert.IsEmpty(MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.Items), "a second run: nothing to move");
        }

        private static List<string> Files(WallDocumentSet documents, POIData place) =>
            PlaceMediaSource.Set(place, documents.Items(WallRegistrations.Media), CardMediaFilesRule.Files(place, documents.Config.card_settings, BlockRegistry.Shared))
                .Items.Select(r => r.file).ToList();

        [Test]
        public void TheLivingRoom_HasMovedItsMediaBlocks_EachListIsTheCardsSet_NothingLeftToPlan()
        {
            var load = WallDataStore.LoadAuthoring(TestPaths.WallData, null);
            CollectionAssert.IsEmpty(load.Refused);
            var documents = load.Documents;
            var records = documents.Items(WallRegistrations.Media);
            foreach (var place in load.Config.pois.Where(p => p.card.blocks.Any(b => MediaRecordsMove.LeavingKinds.Contains(b.kind))))
            {
                Assert.IsTrue(PlaceMediaSource.IsExplicit(place), place.id + ": its own list");
                var own = Files(documents, place);
                var items = place.media.items;
                place.media.items = new List<string>();
                try { CollectionAssert.AreEqual(Files(documents, place), own, place.id + ": the card's media, the card's order"); }
                finally { place.media.items = items; }
            }
            Assert.IsFalse(records.Any(r => r.file.StartsWith("default:") && load.Config.pois.Any(p => p.media?.items?.Contains(r.id) ?? false)), "no stand-in in a list");
            Assert.IsTrue(records.SelectMany(r => r.regions).All(p => p.rect.Length == 4), "every point has its box");
            CollectionAssert.IsEmpty(MediaRecordsMove.Plan(documents), "the run on the LivingRoom (U-CARD-MEDIA-DATA) left nothing to move");
        }

        [UnityTest, Explicit("print walk: run by name")]
        public System.Collections.IEnumerator Prints_AllMedia_TheMovedRecordsOpen()
        {
            var window = new PoiEditorWindowHost(TestWall.Load(), "_showPoiCardContent");
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CARD-MEDIA-DATA", "editor"));
            try
            {
                OutlineFolds.SetNodeOpen("library.all-media", true);
                EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
                window.SetWindowField("_selectedTab", "library");
                yield return window.Resize(900f);
                foreach (string id in new[] { "m_lamp_10", "m_painting_8", "m_lamp_6" })
                {
                    EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, id, true);
                    for (int page = 0; page < 8; page++)
                    {
                        window.SetWindowField("_scrollPos", new Vector2(0f, page * 600f));
                        yield return window.WaitForRepaint();
                        window.SavePrint(Path.Combine(folder, id + "_" + page + ".png"));
                    }
                    EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, id, false);
                }
            }
            finally { window.Close(); }
        }
    }
}
