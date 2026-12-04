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

        // The same pairs through the registered steps (M2a3 part 3 turned M1's step on for the card's texts' families)
        [TestCase("places_lamp", "place")]
        [TestCase("terms", "terms")]
        [TestCase("markers", "markers")]
        [TestCase("card", "card")]
        public void V1ToV2_ThroughTheFamilysRegisteredStep_IsTheFrozenFixture(string name, string family)
        {
            string v1 = File.ReadAllText(Path.Combine(Fixtures, name + "_v1.json"));
            string v2 = File.ReadAllText(Path.Combine(Fixtures, name + "_v2.json"));
            var migrated = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v1), family, 1, 2);
            Assert.AreEqual(v2, JsonTree.Canonical(migrated), name);
            Assert.AreEqual((MigrationStep)LocalizedListsToCells.Apply, WallDataMigrator.Steps[("card-library", 1)], "the card library's blocks too");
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

        // Each family's version from the one table: the wall at 2 (its languages' record), the words at 2 (word entries), the card's
        // texts' five families at 2 (word cells: place, card, card-library, terms, markers), every other config family at 1
        private static readonly string[] AtTwo = { "words", "card", "card-library", "terms" };

        [Test]
        public void EveryConfigFamily_HasItsOwnVersion_FromTheTable()
        {
            foreach (var family in WallRegistrations.ConfigFamilies)
                Assert.AreEqual(WallRegistrations.VersionOf(family.Id), family.Version, family.Id);
            foreach (string id in AtTwo) Assert.AreEqual(2, WallRegistrations.VersionOf(id), id);
            Assert.AreEqual(3, WallRegistrations.VersionOf("wall"), "wall: its languages moved in the model, two Lab keys renamed (M3b)");
            Assert.AreEqual(3, WallRegistrations.VersionOf("place"), "place: its name and summary are word cells (M3b)");
            Assert.AreEqual(4, WallRegistrations.VersionOf("markers"), "markers: names as word cells, the symbols' Resources paths gone (M3b)");
            CollectionAssert.AreEqual(new[] { 1 }, WallRegistrations.ConfigFamilies.Where(f => f.Id != "wall" && f.Id != "place" && f.Id != "markers" && !AtTwo.Contains(f.Id)).Select(f => f.Version).Distinct().ToList(), "no other family is bumped");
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

        // wall 2 -> 3 (the registered step): the languages moved in the model only, so the file keeps `langs`; a planted on-wall cue
        // `tour_step` reads `step` and a spot's `standM` reads `stand_m`, every other member as it was; the LivingRoom's own file (no
        // such keys) changes by its version alone
        [Test]
        public void TheWallsLabKeys_V2ToV3_IsTheFrozenFixture_ByteForByte()
        {
            string v2 = File.ReadAllText(Path.Combine(Fixtures, "wall_v2_keys.json"));
            string v3 = File.ReadAllText(Path.Combine(Fixtures, "wall_v3.json"));
            Assert.AreEqual(v3, JsonTree.Canonical(WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v2), "wall", 2, 3)));
            string living = File.ReadAllText(Path.Combine(Fixtures, "wall_v2.json"));
            Assert.AreEqual(living.Replace("\"version\": 2", "\"version\": 3"),
                JsonTree.Canonical(WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(living), "wall", 2, 3)), "langs stays where it is");
            Assert.AreEqual(3, TileStories.Wall.WallRegistrations.VersionOf("wall"));
        }

        // words 1 -> 2 (the registered step): each `{key, text: [{lang, value}]}` becomes a word entry `{key, cells: [{key: lang,
        // value}]}`; an empty value writes no cell; the record reads it back
        [Test]
        public void TheWallsWords_V1ToV2_IsTheFrozenFixture_ByteForByte_AndTheRecordReadsIt()
        {
            string v1 = File.ReadAllText(Path.Combine(Fixtures, "words_v1.json"));
            string v2 = File.ReadAllText(Path.Combine(Fixtures, "words_v2.json"));
            var migrated = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v1), "words", 1, 2);
            Assert.AreEqual(v2, JsonTree.Canonical(migrated));
            StringAssert.DoesNotContain("\"lang\"", v2, "no v1 entry is left");
            StringAssert.DoesNotContain("\"text\"", v2);
            var words = UnityEngine.JsonUtility.FromJson<TileStories.Services.WordFile>("{\"words\":" + ((JsonArray)migrated.Get("strings")).ToCompact() + "}").words;
            CollectionAssert.AreEqual(new[] { "close", "fun_fact_label", "living_room_object_smartphone" }, words.Select(w => w.key).ToArray());
            CollectionAssert.AreEqual(new[] { "en=Dismiss", "pt=Sair" }, words[0].cells.Select(c => c.key + "=" + c.value).ToArray());
            CollectionAssert.AreEqual(new[] { "pt=Sabia?" }, words[1].cells.Select(c => c.key + "=" + c.value).ToArray(), "the empty English value writes no cell");
            CollectionAssert.IsEmpty(words[2].cells, "a row with no text keeps its key and no cell");
        }

        // place 2 -> 3 and markers 2 -> 3 (the registered steps, PlainNamesToCells): a place's name and summary and the taxonomy rows'
        // labels become one cell per wall language holding the text they showed; the category's label_by_language cell wins for its
        // language and its key goes; every other member as it was (the two *_resources_path keys go at markers 4)
        [TestCase("places_lamp", "place")]
        [TestCase("markers", "markers")]
        public void ThePlainNames_V2ToV3_AreTheFrozenFixture_ByteForByte(string name, string family)
        {
            string v2 = File.ReadAllText(Path.Combine(Fixtures, name + "_v2.json"));
            string v3 = File.ReadAllText(Path.Combine(Fixtures, name + "_v3.json"));
            Assert.AreEqual(v3, JsonTree.Canonical(WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v2), family, 2, 3)), name);
            StringAssert.DoesNotContain("label_by_language", v3);
        }

        // markers 3 -> 4 (the registered step, SymbolPathsDropped): the symbol libraries left Resources, so the two Resources paths go
        // (the fixture plants both), every other member as it was
        [Test]
        public void TheSymbolPaths_Markers_V3ToV4_AreTheFrozenFixture_ByteForByte()
        {
            string v3 = File.ReadAllText(Path.Combine(Fixtures, "markers_v3_paths.json"));
            string v4 = File.ReadAllText(Path.Combine(Fixtures, "markers_v4.json"));
            StringAssert.Contains("marker_icon_library_resources_path", v3, "precondition: the icon path is planted");
            StringAssert.Contains("label_font_library_resources_path", v3, "precondition: the font path is planted");
            Assert.AreEqual(v4, JsonTree.Canonical(WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v3), "markers", 3, 4)));
            StringAssert.DoesNotContain("_resources_path", v4);
            Assert.AreEqual(4, WallRegistrations.VersionOf("markers"));
        }

        // The step on planted records: the wall's languages in their order, a blank text writes no key, a category's own cell wins, a badge
        // with no label stays without one; the record reads the cells back through PlaceText and TaxonomyNames
        [Test]
        public void APlainName_IsOneCellPerWallLanguage_ABlankOneNoKey_AndACategorysOwnCellWins()
        {
            var context = new MigrationContext(new[] { "pt", "en" }, null);
            var place = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(
                "{\"format\": \"place\", \"version\": 2, \"id\": \"gate\", \"name\": \"North gate\", \"summary\": \" \"}"), "place", 2, 3, context);
            Assert.IsNull(place.Get("summary"), "a blank summary writes no key");
            var poi = UnityEngine.JsonUtility.FromJson<TileStories.Data.POIData>(place.ToCompact());
            CollectionAssert.AreEqual(new[] { "pt=North gate", "en=North gate" }, poi.name.Select(c => c.key + "=" + c.value).ToArray());
            Assert.AreEqual("North gate", PlaceText.Name(poi, new TileStories.Services.WordAt("pt", "fun")), "the Portuguese visitor reads the text it showed");

            var markers = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse("{\"format\": \"markers\", \"version\": 2, \"category_styles\": [{\"key\": \"royal\", "
                + "\"label\": \"Royal\", \"label_by_language\": [{\"key\": \"pt\", \"value\": \"Real\"}]}], \"badge_categories\": [{\"key\": \"b\", \"label\": \"\"}]}"),
                "markers", 2, 3, context);
            var config = UnityEngine.JsonUtility.FromJson<TileStories.Data.WallConfigData>(markers.ToCompact());
            CollectionAssert.AreEqual(new[] { "pt=Real", "en=Royal" }, config.category_styles[0].label.Select(c => c.key + "=" + c.value).ToArray());
            StringAssert.DoesNotContain("label_by_language", markers.ToCompact());
            CollectionAssert.IsEmpty(config.badge_categories[0].label, "a blank label: no cell, the key shows");
            Assert.AreEqual("Real", TaxonomyNames.Category(config, "royal", "pt"));
            Assert.AreEqual("Royal", TaxonomyNames.Category(config, "royal", "en"));
            Assert.AreEqual("b", TaxonomyNames.NameOr(config.badge_categories[0].label, "b", "pt"));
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
