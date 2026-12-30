using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TileStories.Data;
using TileStories.WallTime;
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
        // texts' families at 2 (word cells: card-library, terms), the guide at 2 (never the device's voice, M5a), the card at 3 (its bar's
        // look keys gone, U-KIT-ONE-LOOK), every other config family at 1
        private static readonly string[] AtTwo = { "words", "card-library", "terms", "guide" };

        [Test]
        public void TheDesign_V1ToV2_TheStyleDimensionIsTheTheme_ThroughTheRegisteredStep()
        {
            const string v1 = "{\"theme\":{\"style\":\"playful\",\"mode\":\"light\",\"knobs\":[{\"knob\":\"accent\",\"cells\":[{\"key\":\"style:premium|mode:light\",\"value\":\"garden\"}," +
                "{\"key\":\"style:playful|mode:dark\",\"value\":\"cobalt\"}]}]},\"motion_reduced\":\"cut\"}";
            var v2 = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v1), "app.design", 1, 2);
            var theme = (JsonObject)v2.Get("theme");
            CollectionAssert.AreEqual(new[] { "theme", "mode", "knobs" }, theme.Keys, "the start pick renamed in its place");
            Assert.AreEqual("playful", ((JsonString)theme.Get("theme")).Value);
            var cells = ((JsonArray)((JsonObject)((JsonArray)theme.Get("knobs")).Items[0]).Get("cells")).Items.Cast<JsonObject>().Select(c => ((JsonString)c.Get("key")).Value + "=" + ((JsonString)c.Get("value")).Value);
            CollectionAssert.AreEqual(new[] { "theme:premium|mode:light=garden", "theme:playful|mode:dark=cobalt" }, cells, "every cell re-keyed, its value kept");
            Assert.AreEqual("cut", ((JsonString)v2.Get("motion_reduced")).Value, "the rest kept");
            var record = UnityEngine.JsonUtility.FromJson<TileStories.Services.AppDesignSettings>(JsonTree.Canonical(v2));
            Assert.AreEqual(("playful", "theme:playful|mode:dark"), (record.theme.theme, record.theme.knobs[0].cells[1].key), "the record reads the migrated file");
            Assert.AreEqual(2, TileStories.AppShell.AppShellRegistrations.Design.Version, "app.design is at 2");
        }

        [Test]
        public void EveryConfigFamily_HasItsOwnVersion_FromTheTable()
        {
            foreach (var family in WallRegistrations.ConfigFamilies)
                Assert.AreEqual(WallRegistrations.VersionOf(family.Id), family.Version, family.Id);
            foreach (string id in AtTwo) Assert.AreEqual(2, WallRegistrations.VersionOf(id), id);
            Assert.AreEqual(3, WallRegistrations.VersionOf("wall"), "wall: its languages moved in the model, two Lab keys renamed (M3b)");
            Assert.AreEqual(3, WallRegistrations.VersionOf("place"), "place: its name and summary are word cells (M3b)");
            Assert.AreEqual(4, WallRegistrations.VersionOf("markers"), "markers: names as word cells, the symbols' Resources paths gone (M3b)");
            Assert.AreEqual(3, WallRegistrations.VersionOf("card"), "card: word cells, then its bar's look keys gone (U-KIT-ONE-LOOK)");
            CollectionAssert.IsSubsetOf(WallRegistrations.ConfigFamilies.Where(f => f.Id != "wall" && f.Id != "place" && f.Id != "markers" && f.Id != "card" && !AtTwo.Contains(f.Id)).Select(f => f.Version).Distinct().ToList(), new[] { 1 }, "no other family is bumped");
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

        // time 1 -> 2 (the registered step, TimeNamesToWords): the LivingRoom's time.json of M1 frozen; every name and Fun's words are one
        // name with a cell per language and audience, `fun` gone, the day's stops their sun's phase, every other member as it was
        [Test]
        public void TheTimesNames_V1ToV2_AreTheFrozenFixture_ByteForByte()
        {
            string v1 = File.ReadAllText(Path.Combine(Fixtures, "time_v1.json"));
            string v2 = File.ReadAllText(Path.Combine(Fixtures, "time_v2.json"));
            StringAssert.Contains("\"fun\"", v1, "precondition: v1 holds Fun's words apart");
            Assert.AreEqual(v2, JsonTree.Canonical(WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v1), "time", 1, 2)));
            StringAssert.DoesNotContain("\"fun\"", v2);
            Assert.AreEqual(2, WallTimeRegistrations.Time.Version);
            var record = UnityEngine.JsonUtility.FromJson<WallTimeDefinition>(v2);
            var quake = record.axes[0].stops.Single(st => st.id == "quake");
            Assert.AreEqual("The big shake", TimeWords.Name(quake.name, "en", "fun"));
            Assert.AreEqual("O terramoto", TimeWords.Name(quake.name, "pt", "expert"));
            CollectionAssert.AreEqual(new[] { "dawn", "day", "dusk", "night" }, record.axes[1].stops.Select(st => st.sun).ToArray());
        }

        // The step on planted records: the Fun cell is Fun's words where written, else the name; an empty value writes no cell; a stop
        // with only Fun's words keeps them in its Fun cell; the cells follow the wall's languages, then the others; a Years stop gets no sun, a
        // day stop the Lab never named gets none, a sun already there is kept; a highlight's and a zoom stop's names too
        [Test]
        public void ANameAndFunsWords_BecomeOneWord_ByLanguageAndAudience()
        {
            var context = new MigrationContext(new[] { "pt", "en" }, new[] { "expert", "fun" });
            string v1 = "{\"format\":\"time\",\"version\":1,\"axes\":["
                + "{\"id\":\"years\",\"stops\":[{\"id\":\"a\",\"date\":\"1500\",\"name\":[{\"key\":\"en\",\"value\":\"Court\"},{\"key\":\"fr\",\"value\":\"Cour\"},"
                + "{\"key\":\"pt\",\"value\":\"\"}],\"fun\":[{\"key\":\"en\",\"value\":\"Kings\"}]},{\"id\":\"b\",\"fun\":[{\"key\":\"en\",\"value\":\"Only fun\"}]}],"
                + "\"highlights\":[{\"id\":\"h\",\"name\":[{\"key\":\"en\",\"value\":\"Quake\"}],\"zoom\":{\"stops\":[{\"id\":\"z\",\"name\":[{\"key\":\"en\",\"value\":\"Shock\"}],"
                + "\"fun\":[{\"key\":\"en\",\"value\":\"Boom\"}]}]}}]},"
                + "{\"id\":\"d\",\"kind\":\"day\",\"stops\":[{\"id\":\"morning\"},{\"id\":\"siesta\"},{\"id\":\"night\",\"sun\":\"dusk\"}]}]}";
            var v2 = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v1), "time", 1, 2, context);
            var time = UnityEngine.JsonUtility.FromJson<WallTimeDefinition>(v2.ToCompact());
            var a = time.axes[0].stops[0];
            CollectionAssert.AreEqual(new[] { "en|expert=Court", "en|fun=Kings", "fr|expert=Cour", "fr|fun=Cour" }, a.name.Select(c => c.key + "=" + c.value).ToArray(),
                "pt first by the wall's order, but empty: no cell; fr after the wall's languages");
            CollectionAssert.AreEqual(new[] { "en|fun=Only fun" }, time.axes[0].stops[1].name.Select(c => c.key + "=" + c.value).ToArray(),
                "Fun's words alone: Fun's cell only (Expert had no name: the validator says so)");
            Assert.AreEqual("", a.sun, "a Years stop has no sun");
            Assert.AreEqual("Quake", TimeWords.Name(time.axes[0].highlights[0].name, "en", "fun"));
            Assert.AreEqual("Boom", TimeWords.Name(time.axes[0].highlights[0].zoom.stops[0].name, "en", "fun"));
            CollectionAssert.AreEqual(new[] { "day", "", "dusk" }, time.axes[1].stops.Select(st => st.sun).ToArray());
            Assert.AreEqual(2, time.version);
            StringAssert.DoesNotContain("\"fun\"", v2.ToCompact());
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
        // guide 1 -> 2 (the registered step, GuideVoiceNeverTheDevice): the device voice's cells and the "device" set go; "silent" becomes
        // "captions", "device" becomes "voice"; the live voice is Azure's: provider and model go, an ElevenLabs provider's ids with them;
        // every other member kept in its place; the file then reads as the record
        [Test]
        public void GuideVoice_NeverTheDevice_TheLiveVoiceAzures()
        {
            string v1 = "{\"format\":\"guide\",\"version\":1,\"voice\":{\"set\":\"device\",\"live\":{\"provider\":\"eleven\",\"ids\":[{\"key\":\"pt\",\"value\":\"idPT\"}],"
                + "\"model\":\"eleven_flash_v2_5\"},\"device\":[{\"key\":\"en\",\"value\":\"Natural EN\"}],\"no_rec\":\"silent\",\"speed\":1.25},\"tour\":{\"word_cap\":30}}";
            var v2 = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(v1), "guide", 1, 2);
            Assert.AreEqual("{\"format\":\"guide\",\"version\":2,\"voice\":{\"live\":{},\"no_rec\":\"captions\",\"speed\":1.25},\"tour\":{\"word_cap\":30}}",
                v2.ToCompact());
            var doc = UnityEngine.JsonUtility.FromJson<GuideDocument>(v2.ToCompact());
            Assert.AreEqual(("azure-ryan-duarte", "captions", 1.25f, 30, 0), (doc.voice.set, doc.voice.no_rec, doc.voice.speed, doc.tour.word_cap, doc.voice.live.ids.Count));

            string azure = "{\"format\":\"guide\",\"version\":1,\"voice\":{\"live\":{\"provider\":\"azure\",\"ids\":[{\"key\":\"pt\",\"value\":\"pt-PT-FernandaNeural\"}]},\"no_rec\":\"device\"}}";
            Assert.AreEqual("{\"format\":\"guide\",\"version\":2,\"voice\":{\"live\":{\"ids\":[{\"key\":\"pt\",\"value\":\"pt-PT-FernandaNeural\"}]},\"no_rec\":\"voice\"}}",
                WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(azure), "guide", 1, 2).ToCompact(), "an Azure provider's names are kept; \"device\" speaks live");
            Assert.AreEqual(2, WallRegistrations.VersionOf("guide"));
        }
    }
}
