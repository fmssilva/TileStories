using System;
using System.IO;
using NUnit.Framework;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The v1 -> v2 step (localized lists become Language x Audience cells, `_6.3_M1_Data_Kit/undo_and_io.md` section 4) on the kit's
    // frozen fixture pairs (Data/Migrations, made by livingroom_split.py --fixtures from the LivingRoom): Migrate(v1) is v2 byte for
    // byte through the canonical text. M1 keeps every family at version 1; M2 turns the step on.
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
            var migrated = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v1), family, 1, 2);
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
    }
}
