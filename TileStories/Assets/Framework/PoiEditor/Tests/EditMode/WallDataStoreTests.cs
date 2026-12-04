using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The POI Editor's load and Save on the wall's data folder (`_6.3_M1_Data_Kit/undo_and_io.md` sections 1, 3, 4) over a temp copy of the
    // real LivingRoom: the load gives the same wall the runtime reads, a Save writes only the changed documents (a no-op Save writes
    // nothing), a deleted place takes its file and .meta, a newer or unversioned file refuses the load, an id that is not a file name
    // refuses the Save, and the developer switches live in Editor state (only their non-default values, the "on" ones per session).
    [Category("PoiEditor")]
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
            Assert.IsTrue(load.SavedTexts.ContainsKey(WallTimeRegistrations.Time.Path), "a record family's file is one of the wall's documents");
            Assert.AreEqual(2, load.Documents.Record(WallTimeRegistrations.Time).axes.Count, "and its record is loaded with the wall");
        }

        // A byte-for-byte copy of the real LivingRoom's data folder (every family's files)
        private class PlantedRecord
        {
            public string format = "planted";
            public int version = 2;
            public string name = "";
        }

        // A planted family at version 2 with its planted step: only its file migrates, read with wall.json's languages and
        // app/profiles.json's audiences (read first); a family at version 2 with no step is refused with its name
        [Test]
        public void APlantedFamilyAtVersion2_MigratesOnlyItsOwnFile_WithTheWallsLanguagesAndTheAppsAudiences()
        {
            var config = TestWall.LoadWithoutSwitches();
            config.langs = WallLanguageRule.Of("pt", "en");
            Directory.Delete(Data, true);
            WallDataStore.WriteFolder(Data, config);
            Directory.CreateDirectory(Path.Combine(Data, "app"));
            File.WriteAllText(Path.Combine(Data, "app/profiles.json"), "{\"format\": \"app.profiles\", \"version\": 1, \"audiences\": [{\"id\": \"kids\"}]}");
            File.WriteAllText(Path.Combine(Data, "planted.json"), "{\"format\": \"planted\", \"version\": 1, \"name\": \"old\"}");
            var families = TileStories.AppShell.AppDocumentFamilies.Build();
            var planted = new WallDocumentFamily<PlantedRecord>("planted", "planted.json", 2, "Test", WallDocumentScope.Wall);
            families.Add(planted);
            var steps = new Dictionary<(string Family, int From), MigrationStep>
            {
                [("planted", 1)] = (t, f, c) => { t.Set("name", new JsonString(string.Join(",", c.Languages) + "|" + string.Join(",", c.Audiences))); return t; },
            };

            var load = WallDataStore.LoadAuthoring(Data, null, families, steps);
            CollectionAssert.IsEmpty(load.Refused);
            CollectionAssert.AreEqual(new[] { "planted.json" }, load.Migrated, "only the planted family's file is older than its family");
            var record = (PlantedRecord)load.Documents.Records["planted"];
            Assert.AreEqual("pt,en|kids", record.name, "the step saw the wall's languages and the app's audiences");
            Assert.AreEqual(2, record.version);

            var orphan = TileStories.AppShell.AppDocumentFamilies.Build();
            orphan.Add(planted);
            var refused = WallDataStore.LoadAuthoring(Data, null, orphan, new Dictionary<(string Family, int From), MigrationStep>());
            Assert.AreEqual(1, refused.Refused.Count, string.Join("; ", refused.Refused));
            StringAssert.Contains("version 1 for planted", refused.Refused[0], "a family with no step is refused with its name");
        }

        // A v1 wall with languages ["pt", "en"] opens (migrated), its record is pt then en with their names, and Save writes the v2
        // fixture: `langs`, no `languages`
        [Test]
        public void AV1WallWithItsLanguages_Opens_AndSavesTheRecord_NoLanguagesKey()
        {
            string copy = CopyOfTheLivingRoom();
            string fixtures = TestPaths.PoiEditorTestsEditMode + "/Data/Migrations/";
            File.WriteAllText(Path.Combine(copy, WallDataFileMap.WallFile), File.ReadAllText(fixtures + "wall_v1.json"));
            var load = WallDataStore.LoadAuthoring(copy, null);
            CollectionAssert.IsEmpty(load.Refused);
            CollectionAssert.Contains(load.Migrated, WallDataFileMap.WallFile);
            var langs = load.Config.langs;
            CollectionAssert.AreEqual(new[] { "pt", "en" }, WallLanguageRule.Codes(langs));
            Assert.AreEqual("Português (Portugal)", WallLanguageRule.NameOf(langs, "pt"));
            WallDataStore.Save(copy, load.Documents, load.SavedTexts, out _);
            string saved = File.ReadAllText(Path.Combine(copy, WallDataFileMap.WallFile));
            Assert.AreEqual(File.ReadAllText(fixtures + "wall_v2.json").Replace("\"version\": 2", "\"version\": 3"), saved,
                "the saved file is the v2 fixture at today's version (wall 2 -> 3 moves nothing in the file)");
            StringAssert.DoesNotContain("\"languages\"", saved);
        }

        private string CopyOfTheLivingRoom()
        {
            string copy = Path.Combine(_dir, "Copy");
            foreach (string path in Directory.GetFiles(TestPaths.WallData, "*.json", SearchOption.AllDirectories))
            {
                string target = Path.Combine(copy, path.Substring(TestPaths.WallData.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(path, target);
            }
            return copy;
        }

        private static SortedDictionary<string, string> BytesOf(string folder)
        {
            var bytes = new SortedDictionary<string, string>(System.StringComparer.Ordinal);
            foreach (string path in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
                bytes[path.Substring(folder.Length + 1).Replace('\\', '/')] = System.Convert.ToBase64String(File.ReadAllBytes(path));
            return bytes;
        }

        [Test]
        public void OpenAndSave_AndWriteFolder_LeaveEveryFileOfTheLivingRoom_ByteIdentical_TheTimeIncluded()
        {
            string copy = CopyOfTheLivingRoom();
            var before = BytesOf(copy);
            Assert.Greater(before.Count, 20, "precondition: the copy holds the wall's files");
            Assert.IsTrue(before.ContainsKey(WallTimeRegistrations.Time.Path), "precondition: the time's file is in the copy");

            var load = WallDataStore.LoadAuthoring(copy, null);
            CollectionAssert.IsEmpty(load.Refused);
            var saved = WallDataStore.Save(copy, load.Documents, load.SavedTexts, out _);
            CollectionAssert.IsEmpty(saved.Written, "nothing changed: nothing is written");
            CollectionAssert.IsEmpty(saved.Deleted);
            CollectionAssert.AreEqual(before, BytesOf(copy), "open + Save: every file present and byte-identical");

            WallDataStore.WriteFolder(copy, load.Config);
            CollectionAssert.AreEqual(before, BytesOf(copy), "WriteFolder: the same, and it never removes a record family's file");

            // - the old delete loops: a Save that knows the time's text and holds no record must still leave its file
            var configOnly = WallDataStore.Save(copy, load.Config, load.SavedTexts, out _);
            CollectionAssert.IsEmpty(configOnly.Deleted, "a Save never deletes a file its config did not write");
            CollectionAssert.AreEqual(before, BytesOf(copy));
        }

        [Test]
        public void AnEditOfATimeField_IsOneStep_UndoRestoresTheFilesText_RedoTheEdit_AndSaveWritesOnlyThatFile()
        {
            string copy = CopyOfTheLivingRoom();
            string file = Path.Combine(copy, WallTimeRegistrations.Time.Path);
            string original = File.ReadAllText(file);
            var families = TileStories.AppShell.AppDocumentFamilies.Build();
            var load = WallDataStore.LoadAuthoring(copy, null, families);
            var documents = load.Documents;
            var history = new DocumentHistory();

            var before = documents.Texts(families);
            int homeMinutes = documents.Record(WallTimeRegistrations.Time).rules.home_min;
            documents.Record(WallTimeRegistrations.Time).rules.home_min = homeMinutes + 15;
            var after = documents.Texts(families);
            var step = history.Record(before, after, null);
            CollectionAssert.AreEqual(new[] { WallTimeRegistrations.Time.Path }, step.Keys, "one step, one document: the time's");

            var edited = WallDataStore.Save(copy, documents, load.SavedTexts, out _, families);
            CollectionAssert.AreEqual(new[] { WallTimeRegistrations.Time.Path }, edited.Written, "Save writes only the time's file");
            string editedText = File.ReadAllText(file);
            StringAssert.Contains("\"home_min\": " + (homeMinutes + 15), editedText);
            Assert.AreNotEqual(original, editedText);

            documents.Restore(DocumentHistory.Applied(documents.Texts(families), history.Undo(), undo: true), families);
            Assert.AreEqual(homeMinutes, documents.Record(WallTimeRegistrations.Time).rules.home_min, "one Undo");
            var undone = WallDataStore.Save(copy, documents, load.SavedTexts, out _, families);
            CollectionAssert.AreEqual(new[] { WallTimeRegistrations.Time.Path }, undone.Written);
            Assert.AreEqual(original, File.ReadAllText(file), "Undo + Save: the file's text as it was, byte for byte");

            documents.Restore(DocumentHistory.Applied(documents.Texts(families), history.Redo(), undo: false), families);
            Assert.AreEqual(homeMinutes + 15, documents.Record(WallTimeRegistrations.Time).rules.home_min, "Redo: the edit");
            WallDataStore.Save(copy, documents, load.SavedTexts, out _, families);
            Assert.AreEqual(editedText, File.ReadAllText(file));
            Assert.IsFalse(history.CanRedo);
        }

        [Test]
        public void AWallWithoutTheTimesFile_GetsNone_UntilItsRecordChanges()
        {
            var load = WallDataStore.LoadAuthoring(Data, null);
            string file = Path.Combine(Data, WallTimeRegistrations.Time.Path);
            Assert.IsFalse(File.Exists(file), "precondition: the hand-made wall has no time");
            CollectionAssert.IsEmpty(WallDataStore.Save(Data, load.Documents, load.SavedTexts, out _).Written, "a fresh record writes no file");

            load.Documents.Record(WallTimeRegistrations.Time).rules.home_min = 5;
            CollectionAssert.AreEqual(new[] { WallTimeRegistrations.Time.Path }, WallDataStore.Save(Data, load.Documents, load.SavedTexts, out _).Written);
            StringAssert.StartsWith("{\n  \"format\": \"time\",\n  \"version\": 1,", File.ReadAllText(file), "the family's header, not the record's fields");
        }

        // App > 1.1 Profiles: the framework's defaults write no file; an edit writes app/profiles.json and a reload reads it back
        [Test]
        public void TheProfilesRecord_AtTheFrameworksDefaults_WritesNoFile_AnEditIsSavedAndReadBack()
        {
            var family = TileStories.AppShell.AppShellRegistrations.Profiles;
            var load = WallDataStore.LoadAuthoring(Data, null);
            string file = Path.Combine(Data, family.Path);
            Assert.IsFalse(File.Exists(file), "precondition: the hand-made wall has no profiles file");
            var record = load.Documents.Record(family);
            CollectionAssert.AreEqual(new[] { "expert", "fun" }, record.audiences.Select(a => a.id).ToList(), "the framework's audiences");
            CollectionAssert.AreEqual(new[] { "quick", "normal", "deep" }, record.depths.Select(d => d.id).ToList(), "and depths");
            Assert.AreEqual((true, "steps", 2, false, "region"), (record.audiences[1].traits.play_first, record.audiences[1].traits.distance,
                record.depths[0].places, record.depths[0].traits.asides, record.depths[0].traits.scenes), "Fun's and Quick's traits");
            CollectionAssert.IsEmpty(WallDataStore.Save(Data, load.Documents, load.SavedTexts, out _).Written, "the defaults write no file");

            record.default_audience = "fun";
            record.audiences[0].traits.rewards = "stamps";
            CollectionAssert.AreEqual(new[] { family.Path }, WallDataStore.Save(Data, load.Documents, load.SavedTexts, out _).Written);
            string text = File.ReadAllText(file);
            StringAssert.StartsWith("{\n  \"format\": \"app.profiles\",\n  \"version\": 1,", text, "the family's header");
            Assert.AreEqual(1, System.Text.RegularExpressions.Regex.Matches(text, "\"format\"").Count, "the header once");
            StringAssert.DoesNotContain("depths", text, "a list at its defaults is not written");

            var again = WallDataStore.LoadAuthoring(Data, null).Documents.Record(family);
            Assert.AreEqual(("fun", "stamps", "7-11", 3), (again.default_audience, again.audiences[0].traits.rewards, again.audiences[1].age_band, again.depths.Count));
            Assert.AreEqual(true, again.audiences[1].traits.play_first, "an item's own values come back");
        }

        // The mode a visitor starts on moved files by the file map alone (no version bump): an older wall's card.json holds
        // default_mode; it is read into app_design.theme.mode, and the next Save writes it only in app/design.json
        [Test]
        public void AnOlderWallsDefaultMode_IsReadFromCardJson_AndSaveMovesItToTheDesignFile_WhoseOwnValueWins()
        {
            string card = Path.Combine(Data, "card.json"), design = Path.Combine(Data, "app", "design.json");
            Assert.IsFalse(File.Exists(design), "precondition: the test wall has no design file");
            var older = (JsonObject)JsonTree.Parse(File.ReadAllText(card));
            older.Set("default_mode", new JsonString("dark"));
            File.WriteAllText(card, JsonTree.Canonical(older));

            var load = WallDataStore.LoadAuthoring(Data, null);
            CollectionAssert.IsEmpty(load.Refused);
            CollectionAssert.IsEmpty(load.Migrated, "no version step: the map reads the key");
            Assert.AreEqual("dark", load.Config.app_design.theme.mode, "the older key is the theme's start mode");
            Assert.IsFalse(WallDataValidator.Run(Data, ValidationMoment.Build).Any(f => f.Message.Contains("default_mode")),
                "the moved key is no stray key, even for a build");

            var result = WallDataStore.Save(Data, load.Config, load.SavedTexts, out _);
            CollectionAssert.AreEquivalent(new[] { "card.json", "app/design.json" }, result.Written, "the two files the move touches");
            StringAssert.DoesNotContain("default_mode", File.ReadAllText(card), "gone from card.json");
            StringAssert.Contains("\"mode\": \"dark\"", File.ReadAllText(design), "written in app/design.json");
            var again = WallDataStore.LoadAuthoring(Data, null);
            Assert.AreEqual("dark", again.Config.app_design.theme.mode, "read back from its new home");
            CollectionAssert.IsEmpty(WallDataStore.Save(Data, again.Config, again.SavedTexts, out _).Written, "a second Save writes nothing");

            // - both there (a hand merge): the design file's own value wins
            again.Config.app_design.theme.mode = AppThemePicks.ModeFollow;
            WallDataStore.Save(Data, again.Config, again.SavedTexts, out _);
            File.WriteAllText(card, JsonTree.Canonical(older));
            Assert.AreEqual(AppThemePicks.ModeFollow, WallDataStore.LoadAuthoring(Data, null).Config.app_design.theme.mode);
        }

        [Test]
        public void Save_OfOneEditedPlace_WritesOnlyThatFile_AndANoOpSaveWritesNothing()
        {
            var load = WallDataStore.LoadAuthoring(Data, null);
            var saved = load.SavedTexts;
            var noOp = WallDataStore.Save(Data, load.Config, saved, out _);
            CollectionAssert.IsEmpty(noOp.Written, "a no-op Save touches nothing");
            CollectionAssert.IsEmpty(noOp.Deleted);

            load.Config.pois.Single(p => p.id == "lamp").name = PlaceText.Words("The Lamp, edited");
            var result = WallDataStore.Save(Data, load.Config, saved, out _);
            CollectionAssert.AreEqual(new[] { "places/lamp.json" }, result.Written, "only the place's file");
            Assert.AreEqual("The Lamp, edited", PlaceText.EditorName(WallDataStore.LoadAuthoring(Data, null).Config.pois.Single(p => p.id == "lamp")));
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
            File.WriteAllText(terms, original.Replace("\"version\": 2", "\"version\": 9"));
            var newer = WallDataStore.LoadAuthoring(Data, null);
            Assert.IsNull(newer.Config, "nothing is loaded, so nothing can be overwritten");
            StringAssert.Contains("terms.json was made by a newer Editor", newer.Refused.Single());

            File.WriteAllText(terms, original.Replace("\"version\": 2,", ""));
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
