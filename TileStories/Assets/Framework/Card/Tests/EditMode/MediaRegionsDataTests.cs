using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // A picture's named details as data (DC-212; U-DC16): the media record family (media/<id>.json, one file a record) saved by the
    // store and read back the same, baked with its list so a device reads its items (WallDocuments.ReadItems); a drawn box kept inside the
    // picture, at least 0.04 a side, 3 decimals; a name per language; record and detail ids never given twice.
    [Category("Card")]
    public class MediaRegionsDataTests
    {
        private string _root;

        [SetUp]
        public void Make() => Directory.CreateDirectory(_root = Path.Combine(Path.GetFullPath("Temp"), "__MediaRegions_" + Guid.NewGuid().ToString("N")));

        [TearDown]
        public void Clean()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private static MediaRecord Tower() => new MediaRecord
        {
            id = "m_painting_1", file = "images/paco_before_1755.jpg", regions = new List<MediaRegion>
            {
                new MediaRegion { id = "torreao", name = new List<ScopeCell> { new("en", "the tower"), new("pt", "o torreão") }, rect = new[] { 0f, 0.2f, 0.25f, 0.42f } },
                new MediaRegion { id = "fonte", name = new List<ScopeCell> { new("en", "the fountain") }, rect = new[] { 0.34f, 0.5f, 0.34f, 0.34f } },
            },
        };

        // The store's save of a wall with one record, into _root/Data
        private string SaveOne(MediaRecord record)
        {
            string data = Path.Combine(_root, "Data");
            var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
            documents.Items(WallRegistrations.Media).Add(record);
            var result = WallDataStore.Save(data, documents, new SortedDictionary<string, string>(), out _);
            CollectionAssert.Contains(result.Written, "media/" + record.id + ".json");
            return data;
        }

        [Test]
        public void ARecord_IsItsOwnFile_WithItsHeader_AndReadsBackTheSame()
        {
            var families = AppDocumentFamilies.Build();
            var family = families.All.Single(f => f.Id == "media");
            Assert.AreEqual(("media", WallDocumentKind.RecordItems, WallDocumentScope.Wall), (family.Path, family.Kind, family.Scope));

            string data = SaveOne(Tower());
            var file = (JsonObject)JsonTree.Parse(File.ReadAllText(Path.Combine(data, "media", "m_painting_1.json")));
            Assert.AreEqual("media", (file.Get("format") as JsonString)?.Value, "the items family writes its header");
            Assert.AreEqual("m_painting_1", (file.Get("id") as JsonString)?.Value);
            Assert.IsNull(file.Get("kind"), "the default kind (picture) is dropped like every default; it reads back below");

            var again = WallDataStore.LoadRecords(data, families).Items(WallRegistrations.Media);
            Assert.AreEqual(1, again.Count);
            Assert.AreEqual(JsonUtility.ToJson(Tower()), JsonUtility.ToJson(again[0]), "every field made the trip");
            Assert.IsEmpty(WallDataValidator.Errors(WallDataValidator.Run(data, ValidationMoment.Build, families)), "the saved wall passes the build's checks");
        }

        // A device's source: the baked folder, its items from the bake's list (it cannot list a folder)
        private sealed class BakedFolder : IWallDataSource
        {
            private readonly string _folder;
            public BakedFolder(string folder) => _folder = folder;
            public IEnumerator Load(string wall, Action<WallConfigData> onLoaded) { onLoaded(null); yield break; }
            public IEnumerator LoadText(string wall, string file, Action<string> onLoaded)
            {
                string path = Path.Combine(_folder, file);
                onLoaded(File.Exists(path) ? File.ReadAllText(path) : null);
                yield break;
            }
            public IEnumerator LoadItemIds(string wall, string folder, Action<List<string>> onLoaded)
            {
                string path = Path.Combine(_folder, WallDataSources.ItemsListOf(folder));
                onLoaded(WallDataSources.ItemIds(File.Exists(path) ? File.ReadAllText(path) : null));
                yield break;
            }
        }

        [Test]
        public void TheBake_ListsTheFolder_AndADeviceReadsTheItemsBack()
        {
            string data = SaveOne(Tower());
            string baked = Path.Combine(_root, "Baked");
            var result = WallDataBaker.Bake(data, "Test", baked);
            Assert.IsFalse(result.Refused, string.Join(" | ", WallDataValidator.Errors(result.Findings)));
            Assert.AreEqual("m_painting_1", File.ReadAllText(Path.Combine(baked, WallDataSources.ItemsListOf("media"))), "the list beside the folder");

            List<MediaRecord> read = null;
            var it = new WallDocuments("Test", new BakedFolder(baked)).ReadItems(WallRegistrations.Media, r => read = r);
            while (it.MoveNext()) { }
            Assert.AreEqual(1, read?.Count);
            Assert.AreEqual(JsonUtility.ToJson(Tower()), JsonUtility.ToJson(read[0]));

            List<MediaRecord> none = null;
            it = new WallDocuments("Test", new BakedFolder(Path.Combine(_root, "Nowhere"))).ReadItems(WallRegistrations.Media, r => none = r);
            while (it.MoveNext()) { }
            Assert.IsNotNull(none);
            Assert.IsEmpty(none, "no folder: no records");
            CollectionAssert.AreEqual(new[] { "a", "b" }, WallDataSources.ItemIds("a\n\n b \r\n"));
        }

        [Test]
        public void ADrawnBox_StaysInsideThePicture_AtLeast004_RoundedTo3Decimals()
        {
            Assert.AreEqual(new Rect(0.2f, 0.42f, 0.6f, 0.2f), RegionRectRule.FromDrag(new Vector2(0.8f, 0.62f), new Vector2(0.2f, 0.42f)), "any corner first");
            Assert.AreEqual(new Rect(0f, 0f, 0.3f, 1f), RegionRectRule.FromDrag(new Vector2(-0.5f, -1f), new Vector2(0.3f, 2f)), "clamped to 0-1");
            var tiny = RegionRectRule.FromDrag(new Vector2(0.5f, 0.5f), new Vector2(0.51f, 0.5f));
            Assert.AreEqual((0.04f, 0.04f), (tiny.width, tiny.height), "at least 0.04 a side");
            var edge = RegionRectRule.FromDrag(new Vector2(0.99f, 0.99f), new Vector2(1f, 1f));
            Assert.AreEqual(new Rect(0.96f, 0.96f, 0.04f, 0.04f), edge, "a minimum box at the edge moves back inside");
            var odd = RegionRectRule.FromDrag(new Vector2(0.12345f, 0.33333f), new Vector2(0.56789f, 0.77777f));
            Assert.AreEqual(new Rect(0.123f, 0.333f, 0.444f, 0.444f), odd, "3 decimals");
            Assert.AreEqual(new Rect(0.75f, 0.1f, 0.25f, 0.3f), RegionRectRule.Clean(new Rect(0.9f, 0.1f, 0.25f, 0.3f)), "a box moved past the edge stays inside, its size kept");
            CollectionAssert.AreEqual(new[] { 0f, 0.2f, 0.25f, 0.42f }, RegionRectRule.Stored(new Rect(0f, 0.2f, 0.25f, 0.42f)));
            Assert.AreEqual(new Rect(0f, 0f, 1f, 1f), RegionRectRule.Of(new MediaRegion()), "no rect: the whole picture");
        }

        [Test]
        public void ADetailsName_IsPerLanguage_ItsIdNeverShows()
        {
            var tower = Tower().regions[0];
            Assert.AreEqual("the tower", RegionLookupRule.Name(tower, new WordAt("en", "expert")));
            Assert.AreEqual("o torreão", RegionLookupRule.Name(tower, new WordAt("pt", "fun")));
            var fountain = Tower().regions[1];
            Assert.AreEqual("the fountain", RegionLookupRule.Name(fountain, new WordAt("pt", "")), "no PT name: the author's first, never the id");
            Assert.AreEqual("nameless", RegionLookupRule.Name(new MediaRegion { id = "nameless" }, new WordAt("en", "")), "no name at all: the id is all there is");
        }

        [Test]
        public void IdsAreNeverGivenTwice()
        {
            var media = new List<MediaRecord> { new MediaRecord { id = "m_painting_1" }, new MediaRecord { id = "m_painting_3" }, new MediaRecord { id = "m_lamp_9" } };
            Assert.AreEqual("m_painting_4", RegionLookupRule.NewRecordId(media, "painting"), "past the highest of the place");
            Assert.AreEqual("m_camera_1", RegionLookupRule.NewRecordId(media, "camera"));

            // - a detail's id skips every id the picture has; a deleted one is not given back (random: the next draw is another)
            var draws = new Queue<string>(new[] { "aaaaaa00", "bbbbbb00", "cccccc00" });
            Assert.AreEqual("dbbbbbb", RegionRectRule.NewId(new[] { "daaaaaa" }, () => draws.Dequeue()));
            var ids = Enumerable.Range(0, 200).Select(_ => RegionRectRule.NewId(new string[0])).ToList();
            Assert.AreEqual(ids.Count, ids.Distinct().Count(), "200 new details, 200 ids");
            Assert.IsTrue(ids.All(i => i.Length == 7 && i[0] == 'd' && WallDataFiles.IsSlug(i)), "a key: lower-case hex, never shown");
        }
    }
}
