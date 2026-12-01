using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.Build;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The bake (`_6.3_M1_Data_Kit/runtime_bake.md` section 5) of the real LivingRoom into a temp folder: the baked copy is the authored
    // wall (switches at their defaults, author-only fields reset), two bakes are the same bytes, no switch or author-only key ships, an
    // old file version and a dangling place_order refuse the bake (the build step throws), and the device's loader reads the header.
    public class WallDataBakeTests
    {
        private string _dir;
        private string Out => Path.Combine(_dir, "out");
        private string Data => Path.Combine(_dir, "Data");

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetFullPath("Temp"), "__WallDataBakeTests");
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        [Test]
        public void BakedIsAuthored_WithTheSwitchesAtDefault_AndTheAuthorOnlyFieldsReset()
        {
            var result = WallDataBaker.Bake(TestPaths.WallData, TestPaths.Wall, Out);
            Assert.IsFalse(result.Refused, string.Join(" | ", result.Findings));
            var baked = JsonUtility.FromJson<WallConfigData>(File.ReadAllText(result.IndexPath));

            var expected = TestWall.LoadWithoutSwitches();
            foreach (var row in expected.category_styles) row.details = null;
            foreach (var row in expected.badge_categories) row.details = null;
            foreach (var row in expected.outline_levels) row.details = null;
            foreach (var row in expected.hierarchy_levels) row.details = null;
            foreach (var row in expected.lod_settings.bands) row.details = new LodBandEntry().details;
            foreach (var row in expected.search_fields) row.details = null;
            foreach (var row in expected.card_settings.kinds) row.details = new BlockKindSetting().details;
            foreach (var poi in expected.pois) poi.card.last_block_number = 0;
            expected.card_settings.block_templates = new CardSettings().block_templates;
            Assert.AreEqual(JsonUtility.ToJson(expected), JsonUtility.ToJson(baked), "the device reads the authored wall");
            Assert.AreEqual(TestWall.Load().pois.Count, baked.pois.Count);
            Assert.Less(result.IndexBytes, 1_000_000, "one index file is enough for the LivingRoom (Q7's budget: 1 MB)");
            Assert.IsFalse(baked.pois.SelectMany(p => p.card.blocks).SelectMany(b => b.fields).SelectMany(f => f.text).Any(t => t.value == null),
                "no text entry reads back null on a device (the Q5 finding: the full text ships)");
        }

        [Test]
        public void TwoBakes_AreTheSameBytes()
        {
            var first = WallDataBaker.Bake(TestPaths.WallData, TestPaths.Wall, Out);
            string index = File.ReadAllText(first.IndexPath), header = File.ReadAllText(first.HeaderPath);
            Directory.Delete(Out, true);
            var second = WallDataBaker.Bake(TestPaths.WallData, TestPaths.Wall, Out);
            Assert.AreEqual(index, File.ReadAllText(second.IndexPath));
            Assert.AreEqual(header, File.ReadAllText(second.HeaderPath));
        }

        [Test]
        public void NoSwitchKey_AndNoAuthorOnlyKey_IsInTheBakedFiles()
        {
            // - the authored wall with every switch ON and every author-only field filled, so a leak cannot hide behind a default
            var config = TestWall.Load();
            config.demo_field.enabled = config.search_demo.enabled = config.displacement_demo.enabled = config.outline_preview.enabled = true;
            config.effect_defaults.preview.enabled = config.card_settings.demo_card.enabled = true;
            config.card_settings.preview_language = "pt";
            config.orientation_settings.edit_mode_preview_enabled = true;
            foreach (var row in config.category_styles) row.details = "an author's note";
            config.pois[0].card.last_block_number = 99;
            string index = WallDataBaker.IndexText(config);

            var tree = (JsonObject)JsonTree.Parse(index);
            var fresh = WallDataFiles.DefaultTree(typeof(WallConfigData));
            foreach (string path in WallDataFileMap.DeveloperSwitchPaths)
                Assert.AreEqual(WallDataFiles.GetPath(fresh, path).ToCompact(), WallDataFiles.GetPath(tree, path).ToCompact(), path + " ships at its default only");
            foreach (string leak in new[] { "an author's note", "\"last_block_number\":99" })
                StringAssert.DoesNotContain(leak, index, leak + " ships");
            var baked = JsonUtility.FromJson<WallConfigData>(index);
            Assert.AreEqual(JsonUtility.ToJson(new CardSettings().block_templates.Count), JsonUtility.ToJson(baked.card_settings.block_templates.Count), "no block template ships");
        }

        [Test]
        public void AnOldFileVersion_RefusesTheBake_NamingTheFile()
        {
            WallDataStore.WriteFolder(Data, TestWall.LoadWithoutSwitches());
            string terms = Path.Combine(Data, "terms.json");
            File.WriteAllText(terms, File.ReadAllText(terms).Replace("\"version\": 1", "\"version\": 0"));
            var result = WallDataBaker.Bake(Data, "TempWall", Out);
            Assert.IsTrue(result.Refused);
            var error = WallDataValidator.Errors(result.Findings).Single();
            Assert.AreEqual("terms.json", error.File);
            StringAssert.Contains("open the POI Editor and Save to migrate it", error.Message);
            Assert.IsFalse(Directory.Exists(Out), "nothing is written");
        }

        [Test]
        public void ADanglingPlaceOrder_CancelsTheBuildStep()
        {
            var config = TestWall.LoadWithoutSwitches();
            WallDataStore.WriteFolder(Data, config);
            File.Delete(Path.Combine(Data, "places", "camera.json"));
            var e = Assert.Throws<BuildFailedException>(() => WallDataBakeStep.BakeWall(Data, "TempWall", Out));
            StringAssert.Contains("camera", e.Message);
        }

        [Test]
        public void TheDevicesLoader_ReadsTheHeader_AndRefusesAnotherRuntimeVersion()
        {
            var result = WallDataBaker.Bake(TestPaths.WallData, TestPaths.Wall, Out);
            string header = File.ReadAllText(result.HeaderPath);
            Assert.IsNull(BakedWallDataSource.HeaderRefusal(header), header);
            StringAssert.Contains("\"wall\":\"LivingRoom\"", header);
            StringAssert.Contains("this app reads version 1", BakedWallDataSource.HeaderRefusal(header.Replace("\"version\":1", "\"version\":2")));
            StringAssert.Contains("no index.header.json", BakedWallDataSource.HeaderRefusal(null));
        }
    }

    // The [AuthorOnly] fields (`runtime_bake.md` section 4), pinned: adding one is a reviewed change with its reason in the attribute
    public class AuthorOnlyFieldsTests
    {
        private static readonly string[] Expected =
        {
            "BadgeCategoryEntry.details", "BlockKindSetting.details", "CardSettings.block_templates", "CategoryStyleEntry.details",
            "HierarchyLevelEntry.details", "LodBandEntry.details", "OutlineLevelEntry.details", "POICardData.last_block_number",
            "SearchFieldDefinition.details",
        };

        [Test]
        public void TheAuthorOnlyFields_AreExactlyThePinnedList_EachWithItsReason()
        {
            var found = new List<string>();
            foreach (var assembly in new[] { typeof(WallConfigData).Assembly })
                foreach (var type in assembly.GetTypes())
                    foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        var mark = field.GetCustomAttribute<AuthorOnlyAttribute>();
                        if (mark == null) continue;
                        Assert.IsNotEmpty(mark.Reason, type.Name + "." + field.Name + " says why no runtime code reads it");
                        found.Add(type.Name + "." + field.Name);
                    }
            found.Sort(StringComparer.Ordinal);
            CollectionAssert.AreEqual(Expected, found);
        }
    }
}
