using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The version steps per family (`_6.3_M1_Data_Kit/undo_and_io.md` section 4): M1's v1 -> v2 step (localized lists become
    // Language x Audience cells) on the kit's frozen fixture pairs (Data/Migrations, made by livingroom_split.py --fixtures from the
    // LivingRoom): Apply(v1) is v2 byte for byte through the canonical text; registered for no family until M2a3 part 3. A family
    // runs its own steps only; a missing one refuses the file with the family's name.
    [Category("PoiEditor")]
    public class WallDataMigratorTests
    {
        private static readonly string Fixtures = TestPaths.PoiEditorTestsEditMode + "/Data/Migrations";

        [TestCase("places_lamp", "place")]
        [TestCase("terms", "terms")]
        [TestCase("markers", "markers")]
        [TestCase("card", "card")]
        public void V1ToV2_IsTheFrozenFixture_ByteForByte(string name, string family)
        {
            string v1 = File.ReadAllText(Path.Combine(Fixtures, name + "_v1.json"));
            string v2 = File.ReadAllText(Path.Combine(Fixtures, name + "_v2.json"));
            var migrated = LocalizedListsToCells.Apply((JsonObject)JsonTree.Parse(v1), family, MigrationContext.Default);
            Assert.AreEqual(v2, JsonTree.Canonical(migrated), name);
        }

        [Test]
        public void TheLampsWords_BecomeOneCellPerLanguageAndAudience_AndAnAssetPerLanguage()
        {
            string v2 = File.ReadAllText(Path.Combine(Fixtures, "places_lamp_v2.json"));
            StringAssert.Contains("\"key\": \"en|expert\"", v2);
            StringAssert.Contains("\"key\": \"pt|fun\"", v2);
            StringAssert.DoesNotContain("\"lang\":", v2, "no v1 entry is left");
            Assert.Greater(v2.Length, File.ReadAllText(Path.Combine(Fixtures, "places_lamp_v1.json")).Length, "the full cell table grows the file (Q2 (a))");
        }

        [Test]
        public void AVersionWithNoStep_IsRefused_WithTheFamily()
        {
            var e = Assert.Throws<InvalidOperationException>(() => WallDataMigrator.Migrate(new JsonObject(), "terms", 0, 1));
            StringAssert.Contains("version 0", e.Message);
            StringAssert.Contains("terms", e.Message);
        }

        // Each family's version from the one table: the wall at 2 (its languages' record), every other config family at 1
        [Test]
        public void EveryConfigFamily_HasItsOwnVersion_FromTheTable()
        {
            foreach (var family in WallRegistrations.ConfigFamilies)
                Assert.AreEqual(WallRegistrations.VersionOf(family.Id), family.Version, family.Id);
            Assert.AreEqual(2, WallRegistrations.VersionOf("wall"));
            CollectionAssert.AreEqual(new[] { 1 }, WallRegistrations.ConfigFamilies.Where(f => f.Id != "wall").Select(f => f.Version).Distinct().ToList(), "no other family is bumped");
            Assert.Throws<ArgumentException>(() => WallRegistrations.VersionOf("nobody"), "a family the table does not hold has no version");
        }

        // wall 1 -> 2 (the registered step): `languages: ["pt", "en"]` becomes the record, each language named in its own words; a
        // wall with no `languages` gets no `langs`
        [Test]
        public void TheWallsLanguages_V1ToV2_IsTheFrozenFixture_ByteForByte()
        {
            string v1 = File.ReadAllText(Path.Combine(Fixtures, "wall_v1.json"));
            string v2 = File.ReadAllText(Path.Combine(Fixtures, "wall_v2.json"));
            Assert.AreEqual(v2, JsonTree.Canonical(WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v1), "wall", 1, 2)));
            var none = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse("{\"format\": \"wall\", \"version\": 1, \"wall_id\": \"w\"}"), "wall", 1, 2);
            Assert.IsNull(none.Get("langs"), "no languages: the framework's two, no key");
            Assert.AreEqual(2, WallDataStore.VersionOf(none));
        }

        // A family runs its own steps, in order, each stamping its version; another family's step is never run
        [Test]
        public void AFamilysOwnSteps_RunInOrder_AnotherFamilysNever()
        {
            var steps = new Dictionary<(string Family, int From), MigrationStep>
            {
                [("planted", 1)] = (t, f, c) => { t.Set("seen", new JsonString("1")); return t; },
                [("planted", 2)] = (t, f, c) => { t.Set("seen", new JsonString(((JsonString)t.Get("seen")).Value + "2")); return t; },
                [("other", 1)] = (t, f, c) => throw new InvalidOperationException("another family's step ran"),
            };
            var migrated = WallDataMigrator.Migrate(new JsonObject(), "planted", 1, 3, null, steps);
            Assert.AreEqual("12", ((JsonString)migrated.Get("seen")).Value);
            Assert.AreEqual(3, WallDataStore.VersionOf(migrated), "each step stamps its version");
            var e = Assert.Throws<InvalidOperationException>(() => WallDataMigrator.Migrate(new JsonObject(), "planted", 3, 4, null, steps));
            StringAssert.Contains("planted", e.Message);
        }
    }
}
