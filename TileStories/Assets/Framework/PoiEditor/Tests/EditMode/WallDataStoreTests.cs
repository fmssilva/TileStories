using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The POI Editor's load and Save on the wall's data folder (`_6.3_M1_Data_Kit/undo_and_io.md` sections 1, 3, 4) over a temp copy of the
    // real LivingRoom: the load gives the same wall the runtime reads, a Save writes only the changed documents (a no-op Save writes
    // nothing), a deleted place takes its file and .meta, a newer or unversioned file refuses the load, an id that is not a file name
    // refuses the Save, and the developer switches live in Editor state (only their non-default values, the "on" ones per session).
    public class WallDataStoreTests
    {
        private string _dir;
        private string Data => Path.Combine(_dir, "Data");

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetFullPath("Temp"), "__WallDataStoreTests");
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
            WallDataStore.WriteFolder(Data, TestWall.LoadWithoutSwitches());
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        [Test]
        public void Load_GivesTheWallTheRuntimeReads_WithTheSwitchesGiven()
        {
            var load = WallDataStore.LoadAuthoring(TestPaths.WallData, TestWall.DeveloperSwitches());
            CollectionAssert.IsEmpty(load.Refused);
            Assert.AreEqual(JsonUtility.ToJson(TestWall.Load()), JsonUtility.ToJson(load.Config), "the Editor and Play Mode load the same wall");
            Assert.AreEqual("painting", load.Config.card_settings.demo_card.poi_id, "the switches given are applied");
            Assert.Greater(load.SavedTexts.Count, 20, "every file's text is kept for Save to compare");
            Assert.IsFalse(load.SavedTexts.ContainsKey("time.json"), "time.json is WallTime's, not the config's");
        }

        [Test]
        public void Save_OfOneEditedPlace_WritesOnlyThatFile_AndANoOpSaveWritesNothing()
        {
            var load = WallDataStore.LoadAuthoring(Data, null);
            var saved = load.SavedTexts;
            var noOp = WallDataStore.Save(Data, load.Config, saved, out _);
            CollectionAssert.IsEmpty(noOp.Written, "a no-op Save touches nothing");
            CollectionAssert.IsEmpty(noOp.Deleted);

            load.Config.pois.Single(p => p.id == "lamp").name = "The Lamp, edited";
            var result = WallDataStore.Save(Data, load.Config, saved, out _);
            CollectionAssert.AreEqual(new[] { "places/lamp.json" }, result.Written, "only the place's file");
            Assert.AreEqual("The Lamp, edited", WallDataStore.LoadAuthoring(Data, null).Config.pois.Single(p => p.id == "lamp").name);
            Assert.IsFalse(Directory.GetFiles(Data, "*.tmp", SearchOption.AllDirectories).Any(), "no temp file is left behind");
        }

        [Test]
        public void Save_OfADeletedPlace_RemovesItsFileAndMeta_AndThePlaceOrderFollows()
        {
            var load = WallDataStore.LoadAuthoring(Data, null);
            string camera = Path.Combine(Data, "places", "camera.json");
            File.WriteAllText(camera + ".meta", "meta");
            load.Config.pois.RemoveAll(p => p.id == "camera");

            var result = WallDataStore.Save(Data, load.Config, load.SavedTexts, out _);

            CollectionAssert.AreEqual(new[] { "places/camera.json" }, result.Deleted);
            CollectionAssert.AreEqual(new[] { WallDataFileMap.WallFile }, result.Written, "place_order changed with it");
            Assert.IsFalse(File.Exists(camera) || File.Exists(camera + ".meta"), "the file and its .meta are gone");
            Assert.IsFalse(WallDataStore.LoadAuthoring(Data, null).Config.pois.Any(p => p.id == "camera"));
        }

        [Test]
        public void Load_RefusesAFileFromANewerEditor_AndAFileWithNoVersion()
        {
            string terms = Path.Combine(Data, "terms.json");
            string original = File.ReadAllText(terms);
            File.WriteAllText(terms, original.Replace("\"version\": 1", "\"version\": 9"));
            var newer = WallDataStore.LoadAuthoring(Data, null);
            Assert.IsNull(newer.Config, "nothing is loaded, so nothing can be overwritten");
            StringAssert.Contains("terms.json was made by a newer Editor", newer.Refused.Single());

            File.WriteAllText(terms, original.Replace("\"version\": 1,", ""));
            var unversioned = WallDataStore.LoadAuthoring(Data, null);
            Assert.IsNull(unversioned.Config);
            StringAssert.Contains("terms.json", unversioned.Refused.Single());
        }

        [Test]
        public void Save_RefusesAPlaceIdThatIsNotAFileName_AndWritesNothing()
        {
            var load = WallDataStore.LoadAuthoring(Data, null);
            load.Config.pois[0].id = "Not A File Name";
            string before = string.Concat(Directory.GetFiles(Data, "*.json", SearchOption.AllDirectories).OrderBy(p => p).Select(File.ReadAllText));

            var result = WallDataStore.Save(Data, load.Config, load.SavedTexts, out _);

            StringAssert.Contains("Not A File Name", result.Refusal);
            CollectionAssert.IsEmpty(result.Written);
            Assert.AreEqual(before, string.Concat(Directory.GetFiles(Data, "*.json", SearchOption.AllDirectories).OrderBy(p => p).Select(File.ReadAllText)));
        }

        [Test]
        public void DevSwitchStore_KeepsOnlyNonDefaults_TheOnSwitchesPerSession_AndRoundTrips()
        {
            const string wall = "__DevSwitchStoreTestWall";
            DevSwitchStore.Clear(wall);
            try
            {
                var config = TestWall.Load();
                config.demo_field.enabled = true;
                var switches = WallDataFiles.Split(config).DeveloperSwitches;
                DevSwitchStore.Save(wall, switches);

                StringAssert.Contains("level_counts", EditorPrefs.GetString("TileStories.DevSwitches." + wall), "the counts are kept per machine");
                StringAssert.DoesNotContain("enabled", EditorPrefs.GetString("TileStories.DevSwitches." + wall), "an on switch is never kept past the session");
                StringAssert.Contains("demo_field.enabled", SessionState.GetString("TileStories.DevSwitches.Session." + wall, ""));
                StringAssert.DoesNotContain("search_demo", EditorPrefs.GetString("TileStories.DevSwitches." + wall), "a switch at its default is not stored");

                var assembled = WallDataFiles.Assemble(AuthoringWallDataSource.ReadTree(TestPaths.WallData), DevSwitchStore.Load(wall));
                Assert.AreEqual(JsonUtility.ToJson(config), JsonUtility.ToJson(assembled), "the stored switches give back the same wall");

                DevSwitchStore.Save(wall, WallDataFiles.Split(new WallConfigData()).DeveloperSwitches);
                Assert.IsNull(DevSwitchStore.Load(wall), "every switch at its default stores nothing");
            }
            finally { DevSwitchStore.Clear(wall); }
        }
    }
}
