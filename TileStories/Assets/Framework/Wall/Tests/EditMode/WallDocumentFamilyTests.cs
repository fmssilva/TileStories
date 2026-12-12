using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The wall's document families (AppDocumentFamilies.Build): every file of every wall's Data/ has exactly one family.
    // The guard a new domain meets when it adds a document and forgets its registration: its file has no family. Each check is
    // also shown failing on a case handed to the function. Then the descriptor's fields (scope, kind, version) and the running
    // wall's read of a record through its documents.
    [Category("Wall")]
    public class WallDocumentFamilyTests
    {
        private static WallDocumentFamilyRegistry Families => AppDocumentFamilies.Build();

        // Every wall's data files, by wall and document key
        private static List<(string Wall, string Key)> RealFiles()
        {
            var files = new List<(string, string)>();
            foreach (string wall in Directory.GetDirectories(FrameworkPaths.Apps))
            {
                string data = AuthoringWallDataSource.DataFolderOf(Path.GetFileName(wall));
                if (!Directory.Exists(data)) continue;
                foreach (string path in Directory.GetFiles(data, "*.json", SearchOption.AllDirectories))
                    files.Add((Path.GetFileName(wall), path.Substring(data.Length + 1).Replace('\\', '/')));
            }
            return files;
        }

        [Test]
        public void EveryRealDataFile_HasExactlyOneFamily()
        {
            var files = RealFiles();
            Assert.Greater(files.Count, 20, "precondition: the walls' data files were read");
            var families = Families.All;
            foreach (var file in files)
                Assert.AreEqual(1, WallDocumentFamilyRegistry.Owners(families, file.Key).Count, file.Wall + "/Data/" + file.Key + " has one family");
            CollectionAssert.IsEmpty(WallDocumentFamilyRegistry.Unowned(families, files.Select(f => f.Key)));
            CollectionAssert.IsEmpty(WallDocumentFamilyRegistry.Problems(families));
        }

        [Test]
        public void APlantedFileWithNoFamily_IsReported_AndANestedPlaceFile()
        {
            var keys = new[] { "wall.json", "places/lamp.json", "stories.json", "places/old/lamp.json", WallTimeRegistrations.Time.Path };
            CollectionAssert.AreEqual(new[] { "stories.json", "places/old/lamp.json" }, WallDocumentFamilyRegistry.Unowned(Families.All, keys),
                "a domain that adds a document without its family fails here");
        }

        [Test]
        public void TwoFamiliesClaimingOneFile_Fail_AndTwoWithOneId()
        {
            var second = new WallDocumentFamily<WallTimeDefinition>("clock", WallTimeRegistrations.Time.Path, 1, "Stories", WallDocumentScope.Wall);
            var problems = WallDocumentFamilyRegistry.Problems(Families.All.Append(second));
            Assert.AreEqual(1, problems.Count);
            StringAssert.Contains("'time' and 'clock' both claim", problems[0]);
            Assert.Throws<InvalidOperationException>(() => { var families = Families; families.Add(second); }, "the composition stops, naming both");

            var inside = new WallDocumentFamily<WallTimeDefinition>("lamp", "places/lamp.json", 1, "Stories", WallDocumentScope.Wall);
            StringAssert.Contains("both claim", WallDocumentFamilyRegistry.Problems(Families.All.Append(inside)).Single(), "a file inside another family's folder");

            var sameId = new WallDocumentFamily<WallTimeDefinition>("time", "clock.json", 1, "Stories", WallDocumentScope.Wall);
            StringAssert.Contains("share the id 'time'", WallDocumentFamilyRegistry.Problems(Families.All.Append(sameId)).Single());
        }

        [Test]
        public void EveryFamily_SitsInItsScopesFolder()
        {
            var families = AppDocumentFamilies.Build().All;
            Assert.Greater(families.Count, 5, "precondition: the composed families were read");
            CollectionAssert.IsEmpty(families.Where(f => !WallDocumentScopes.InItsFolder(f)).Select(f => f.Id + " (" + f.Path + ")"),
                "an App family's file is under app/, a Wall family's never");
            Assert.AreEqual("app", WallDocumentScopes.Folder(WallDocumentScope.App));
            Assert.AreEqual("", WallDocumentScopes.Folder(WallDocumentScope.Wall));
            Assert.IsFalse(WallDocumentScopes.InItsFolder(new WallDocumentFamily<WallTimeDefinition>("clock", "app/clock.json", 1, "Stories", WallDocumentScope.Wall)),
                "a planted Wall family under app/ fails");
            Assert.IsFalse(WallDocumentScopes.InItsFolder(new WallDocumentFamily<WallTimeDefinition>("sound", "sound.json", 1, "Services", WallDocumentScope.App)),
                "a planted App family outside app/ fails");
        }

        [Test]
        public void EveryFamily_DeclaresItsScope_KindAndVersion()
        {
            var families = Families.All;
            Assert.Greater(families.Count, 8, "the config's node files, the places and the time");
            foreach (var family in families)
            {
                Assert.IsTrue(Enum.IsDefined(typeof(WallDocumentScope), family.Scope), family.Id);
                Assert.GreaterOrEqual(family.Version, 1, family.Id);
                Assert.IsNotEmpty(family.Owner, family.Id);
                Assert.AreEqual(family.IsConfig, family.RecordType == null, family.Id + ": a record family names its record, a config family none");
            }
            CollectionAssert.AreEqual(new[] { "app.world", "app.on-tap", "app.profiles", "app.design", "app.screens", "app.policy", "app.feedback", "app.media" },
                families.Where(f => f.Scope == WallDocumentScope.App).Select(f => f.Id),
                "The world container's definition, On tap's, the App tab's design, profiles, screens, policy, feedback and media-kit files are the app's; every other family is the wall's");
            var world = Families.FamilyOf("world.json");
            Assert.AreEqual(("world", WallDocumentScope.Wall, typeof(WorldDocument), "Wall"), (world.Id, world.Scope, world.RecordType, world.Owner),
                "the world container's general rules: the wall's world.json");

            var time = Families.FamilyOf(WallTimeRegistrations.Time.Path);
            Assert.AreSame(WallTimeRegistrations.Time, time);
            Assert.AreEqual(("time", WallDocumentKind.Record, typeof(WallTimeDefinition), "WallTime"), (time.Id, time.Kind, time.RecordType, time.Owner));
            Assert.AreEqual(WallDataFileMap.PlaceFamily, Families.FamilyOf("places/lamp.json").Id);
            Assert.IsNull(Families.FamilyOf(WallDataFiles.DeveloperSwitchesKey), "the developer switches are Editor state: no family");
        }

        [Test]
        public void TheWallsDocuments_ReadARecordOnce_WithNoFramePassing_AndAWallWithoutTheFileGetsAFreshRecord()
        {
            var documents = new WallDocuments(TestPaths.Wall, new AuthoringWallDataSource());
            WallTimeDefinition first = null, second = null;
            Assert.IsFalse(Step(documents.Read(WallTimeRegistrations.Time, record => first = record)), "the Editor's read never waits");
            Step(documents.Read(WallTimeRegistrations.Time, record => second = record));
            Assert.AreEqual(2, first.axes.Count, "the LivingRoom's two axes");
            Assert.AreSame(first, second, "one record per family for every reader");

            WallTimeDefinition none = null;
            Step(new WallDocuments("__NoSuchWall", new AuthoringWallDataSource()).Read(WallTimeRegistrations.Time, record => none = record));
            Assert.AreEqual(0, none.axes.Count, "no file: a fresh record, no axes");
        }

        // Run a read to its end; true when it waited at least once
        private static bool Step(IEnumerator read)
        {
            bool waited = false;
            while (read.MoveNext()) waited = true;
            return waited;
        }
    }
}
