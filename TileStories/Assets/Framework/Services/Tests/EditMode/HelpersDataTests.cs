// app/helpers.json (AppHelpersSettings, 1.2.5 Helpers): saves, reads back, clamps.
// No file or an empty one = the defaults (run 2, ellipse); out of range clamps; the shell hands it to Helpers.
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class HelpersDataTests
    {
        private static readonly string Folder = Path.Combine(Path.GetFullPath("Temp"), "__HelpersDataTests");

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(Folder)) Directory.Delete(Folder, true);
            Helpers.ResetStaticState();
        }

        [Test]
        public void TheFile_SavesAndReadsBack_NoFileIsTheDefaults()
        {
            var record = new AppHelpersSettings { run_length = 3, edge_light = "rim" };
            var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
            documents.Records[AppShellRegistrations.Helpers.Id] = record;
            var result = WallDataStore.Save(Folder, documents, new SortedDictionary<string, string>(), out _);
            CollectionAssert.Contains(result.Written, AppShellRegistrations.Helpers.Path, "app/helpers.json is written");
            Assert.AreEqual("app/helpers.json", AppShellRegistrations.Helpers.Path);
            var again = WallDataStore.LoadRecords(Folder, AppDocumentFamilies.Build()).Record(AppShellRegistrations.Helpers);
            Assert.AreEqual(JsonUtility.ToJson(record), JsonUtility.ToJson(again), "read back the same");
            var none = WallDataStore.LoadRecords(Path.Combine(Folder, "nothing"), AppDocumentFamilies.Build()).Record(AppShellRegistrations.Helpers);
            Assert.AreEqual((2, "ellipse"), (none.RunLength, none.EdgeLight), "no file: run 2, the ellipse");
        }

        [Test]
        public void AnEmptyOrOutOfRangeFile_Clamps_AndTheShellAppliesIt()
        {
            Assert.AreEqual((2, "ellipse"), (JsonUtility.FromJson<AppHelpersSettings>("{}").RunLength, JsonUtility.FromJson<AppHelpersSettings>("{}").EdgeLight), "empty: defaults");
            var wild = JsonUtility.FromJson<AppHelpersSettings>("{\"run_length\": 12, \"edge_light\": \"neon\"}");
            Assert.AreEqual((5, "ellipse"), (wild.RunLength, wild.EdgeLight), "12 clamps to 5, an unknown light is the ellipse");
            Assert.AreEqual(2, new AppHelpersSettings { run_length = 0 }.RunLength, "0: the default");
            AppDesignHost.ApplyHelpers(new AppHelpersSettings { run_length = 4, edge_light = "rim" });
            Assert.AreEqual((4, "rim"), (Helpers.RunLength, Helpers.EdgeLight), "the shell hands the file to Helpers");
            AppDesignHost.ApplyHelpers(null);
            Assert.AreEqual((2, "ellipse"), (Helpers.RunLength, Helpers.EdgeLight), "no record: the defaults");
        }
    }
}
