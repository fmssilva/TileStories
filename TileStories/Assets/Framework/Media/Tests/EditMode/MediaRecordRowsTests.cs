using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The media records' rows (MediaRecordRows, DC-241, MD-302, 109): 5.1 lists every record and every card media with no record, each
    // titled by its name (else its file's), never by its id; an untouched card media writes nothing, its first edit gives it its record
    // and id (one Undo step); 3.3.4's «Make this order the place's own» writes the shown set, and asks first only when it drops ids
    // (one real test per button); MD-109's limits read as words, never ids
    [Category("Media")]
    public class MediaRecordRowsTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Gallery1 = "images/paco_gallery_1.jpg";
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            EditorDecision.Responder = null;
            POIEditorToolWindow.PopupPickForTest = null;
            EditorPartContext.Forget(MediaRecordRows.RecordsPart);
            OutlineFolds.ForgetNode("library.all-media");
            _window?.Close();
            _window = null;
        }

        private static POIData Painting(WallConfigData config) => config.pois.Single(p => p.id == "painting");

        private static List<MediaFile> FilesOf(WallConfigData config, POIData place) =>
            CardMediaFilesRule.Files(place, config.card_settings, BlockRegistry.Shared);

        [Test]
        public void TheRecordsList_HoldsEveryCardMedia_NamedNeverById()
        {
            var config = TestWall.Load();
            var media = new List<MediaRecord> { new MediaRecord { id = "m_painting_7", kind = MediaRecordKinds.Picture, file = Gallery1 } };
            var listed = MediaRecordRows.Listed(config, media);
            Assert.AreSame(media[0], listed[0].Record, "the wall's records first");
            Assert.AreEqual(1, listed.Count(x => x.Record.file == Gallery1), "a card media that has its record is listed once");
            var fresh = listed.Where(x => x.Record.id == "").ToList();
            Assert.Greater(fresh.Count, 5, "precondition: the LivingRoom's cards show media with no record");
            Assert.IsTrue(fresh.All(x => x.Place != ""), "each card media names the first place that shows it");
            Assert.AreEqual("paco_gallery_1", MediaEditorWords.Title(media[0]), "no name: the file's name");
            media[0].name = "The gallery, west wing";
            Assert.AreEqual("The gallery, west wing", MediaEditorWords.Title(media[0]));
            Assert.AreEqual("The gallery, west wing · Photo", MediaEditorWords.Heading(media[0], null), "its name and kind, never its id");
            Assert.AreEqual("m_painting_7", MediaRecordRows.KeyOf(media[0]));
            Assert.AreEqual("file:" + Gallery1, MediaRecordRows.KeyOf(new MediaRecord { file = Gallery1 }));
        }

        [Test]
        public void ARowShows_OnlyForTheKindsItServes()
        {
            var picture = new MediaRecord { kind = MediaRecordKinds.Picture };
            var audio = new MediaRecord { kind = MediaRecordKinds.Audio };
            Assert.IsTrue(MediaRecordRows.Serves(MediaPointRows.PointsRow, picture));
            Assert.IsTrue(MediaRecordRows.Serves(MediaPointRows.PointsRow, audio), "points and links serve photo, video, sound, 360 and 3D");
            Assert.IsFalse(MediaRecordRows.Serves(MediaPointRows.PointsRow, new MediaRecord { kind = MediaRecordKinds.Animation }));
            Assert.IsTrue(MediaRecordRows.Serves(MediaPointRows.LinkedFromRow, audio), "linked from serves every kind");
            Assert.IsTrue(MediaRecordRows.Serves("library.all-media.transcript", audio));
            Assert.IsTrue(MediaRecordRows.Serves("library.all-media.image-of-the-audio", audio));
            Assert.IsFalse(MediaRecordRows.Serves("library.all-media.preview", audio), "a preview is a video's");
            Assert.IsFalse(MediaRecordRows.Serves("library.all-media.animation", picture));
            Assert.IsTrue(MediaRecordRows.Serves("library.all-media.caption", audio), "words serve every kind");
        }

        [Test]
        public void TheLimits_ReadAsWords()
        {
            Assert.AreEqual("Photos: 1 (a place reads best with at least 5).", MediaEditorWords.Limit((MediaRecordKinds.Picture, 1, 5, 30)));
            Assert.AreEqual("3D models: 2 (a place reads best with at most 1).", MediaEditorWords.Limit((MediaRecordKinds.Model, 2, 0, 1)));
            StringAssert.Contains("photos 5-30", MediaEditorWords.Ranges());
        }

        [Test]
        public void MakeOwn_WritesTheCardsOrder_AndGivesEachCardMediaItsRecord()
        {
            var config = TestWall.Load();
            var place = Painting(config);
            var media = new List<MediaRecord>();
            var files = FilesOf(config, place);
            var shown = PlaceMediaSource.Set(place, media, files).Items.Select(r => r.file).ToList();
            Assert.IsTrue(MediaRecordRows.CanMakeOwn(place, media, files), "precondition: the painting shows its card's media");

            Assert.IsTrue(MediaRecordRows.MakeOwn(place, media, files));
            Assert.AreEqual(shown.Count, place.media.items.Count, "every media the set showed");
            CollectionAssert.AreEqual(shown, place.media.items.Select(id => media.Single(r => r.id == id).file).ToList(), "in the card's order");
            Assert.IsTrue(media.All(r => r.id.StartsWith("m_painting_")), "each its record, the place's ids");
            Assert.IsFalse(MediaRecordRows.CanMakeOwn(place, media, files), "already its own order");
        }

        // «Drop N missing»: the ids that name no record leave the list
        [Test]
        public void MakeOwn_Drop_DropsTheMissingIds()
        {
            EditorDecision.Responder = q => q.Id == MediaRecordRows.DropMissingQuestion ? DecisionAnswer.Confirm : DecisionAnswer.Cancel;
            var place = new POIData { id = "p", media = new PlaceMediaSet { items = new List<string> { "m_p_1", "m_p_9" } } };
            var media = new List<MediaRecord> { new MediaRecord { id = "m_p_1", file = "images/a.jpg" } };
            Assert.IsTrue(MediaRecordRows.MakeOwn(place, media, new List<MediaFile>()));
            CollectionAssert.AreEqual(new[] { "m_p_1" }, place.media.items);
        }

        // «Cancel»: nothing changes
        [Test]
        public void MakeOwn_Cancel_KeepsTheList()
        {
            DecisionRequest asked = null;
            EditorDecision.Responder = q => { asked = q; return DecisionAnswer.Cancel; };
            var place = new POIData { id = "p", media = new PlaceMediaSet { items = new List<string> { "m_p_1", "m_p_9" } } };
            var media = new List<MediaRecord> { new MediaRecord { id = "m_p_1", file = "images/a.jpg" } };
            Assert.IsFalse(MediaRecordRows.MakeOwn(place, media, new List<MediaFile>()));
            CollectionAssert.AreEqual(new[] { "m_p_1", "m_p_9" }, place.media.items);
            Assert.AreEqual("Drop 1 missing", asked.ConfirmLabel);
            StringAssert.DoesNotContain("m_p_9", asked.Message, "names no id");
        }

        // DC-241 on the real window: a card media drawn open writes nothing; its first edit gives it its record and id, one Undo step
        [UnityTest]
        public IEnumerator UntouchedRecord_WritesNothing_ItsFirstEditGivesItsRecord()
        {
            var config = TestWall.Load();
            var records = WallDataStore.LoadAuthoring(TestPaths.WallData, null).Documents.Items(WallRegistrations.Media);
            string file = MediaRecordRows.Listed(config, records).Select(x => x.Record).FirstOrDefault(r => r.id == "" && r.kind == MediaRecordKinds.Picture)?.file;
            Assert.IsNotNull(file, "precondition: a card picture has no record yet (the LivingRoom ships " + records.Count + ")");
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            OutlineFolds.SetNodeOpen("library.all-media", true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, "file:" + file, true);
            _window.SetWindowField("_selectedTab", "library");
            yield return _window.WaitForRepaint();
            _window.PaintNow();
            var host = (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
            var media = host.Documents.Items(WallRegistrations.Media);
            int shipped = media.Count;
            Assert.IsFalse(media.Any(r => r.file == file), "precondition: " + file + " has no record yet (the LivingRoom ships " + shipped + ")");
            Assert.IsFalse(_window.Unsaved, "drawn open and untouched: nothing written");

            int undo = _window.UndoStepsLeft;
            POIEditorToolWindow.PopupPickForTest = label => label == "In the world" ? MediaWorldVerbs.Float : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            media = host.Documents.Items(WallRegistrations.Media);
            Assert.AreEqual(shipped + 1, media.Count, "its first edit writes its record");
            var made = media.Single(r => r.file == file);
            Assert.AreEqual(MediaWorldVerbs.Float, made.world.verb);
            StringAssert.StartsWith("m_", made.id, "with a real id");
            Assert.IsTrue(EditorPartContext.IsOpen(MediaRecordRows.RecordsPart, made.id), "its foldout stays open under the id");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
        }
    }
}
