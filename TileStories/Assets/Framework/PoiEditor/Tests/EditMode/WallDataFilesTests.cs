using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The wall's data split (`_6.3_M1_Data_Kit` steps 1-4) on the shipped LivingRoom: JsonUtility restores what the files drop,
    // Split / Assemble round-trip, every model path has one home, and the canonical text of the split IS the committed Data/ tree
    // (byte for byte): loading Data/ and writing it back gives the same files, so the canonical form is stable (config.json, the split's
    // source, is gone; the kit's sample_output was the golden file when it was split, `_6.3_M1_Data_Kit`).
    [Category("PoiEditor")]
    public class WallDataFilesTests
    {
        private static WallConfigData Shipped()
        {
            var config = TestWall.Load();
            Assert.IsNotNull(config, "the shipped LivingRoom config loads");
            Assert.Greater(config.pois.Count, 0);
            return config;
        }

        private static Dictionary<string, JsonObject> Parsed(IReadOnlyDictionary<string, string> texts) =>
            texts.ToDictionary(t => t.Key, t => (JsonObject)JsonTree.Parse(t.Value));

        [Test]
        public void JsonUtility_RestoresDroppedFields_InNestedObjectsAndListElements()
        {
            // Q5: every record type the model nests in a list, read from an element with no keys, equals a fresh instance
            var listed = RecordTypes(typeof(WallConfigData)).Where(t => t.InList).Select(t => t.Type).Distinct().ToList();
            Assert.Greater(listed.Count, 10, "the walk found the model's listed records");
            foreach (var type in listed)
            {
                var wrapperType = typeof(ListOf<>).MakeGenericType(type);
                var read = JsonUtility.FromJson("{\"items\":[{}]}", wrapperType);
                var element = ((IList)wrapperType.GetField("items").GetValue(read))[0];
                Assert.AreEqual(JsonUtility.ToJson(Activator.CreateInstance(type)), JsonUtility.ToJson(element),
                    type.Name + " read from {} inside a list keeps its initializers");
            }

            // and the whole wall: the canonical files (defaults dropped) read back to the same model
            var config = Shipped();
            var split = WallDataFiles.Split(config);
            var assembled = WallDataFiles.Assemble(Parsed(CanonicalJsonWriter.Texts(split)), split.DeveloperSwitches);
            Assert.AreEqual(JsonUtility.ToJson(config), JsonUtility.ToJson(assembled));
        }

        [Test]
        public void AnOldSwitchFile_WithTheGonePreviewLanguage_Loads_AndTheKeyIsIgnored()
        {
            var switches = TestWall.DeveloperSwitches();
            switches.Set("card_settings.preview_language", new JsonString("pt"));
            var config = AuthoringWallDataSource.LoadFolder(TestPaths.WallData, switches);
            Assert.AreEqual("painting", config.card_settings.demo_card.poi_id, "the other switches still apply");
            var split = WallDataFiles.Split(config);
            StringAssert.DoesNotContain("preview_language", split.DeveloperSwitches.ToCompact(), "the next save writes no preview");
        }

        [Test]
        public void SplitThenAssemble_GivesTheSameWall()
        {
            var config = Shipped();
            var split = WallDataFiles.Split(config);
            // - a split holds every node file, app/design.json too; only the canonical writer leaves out an all-defaults one
            Assert.AreEqual(WallDataFileMap.NodeFiles.Count + config.pois.Count, split.Files.Count, "every node file (8) and one file per place");
            Assert.AreEqual(8, WallDataFileMap.NodeFiles.Count, "the node files: wall, markers, card, card-library, terms, words, guide, app/design");
            Assert.IsTrue(split.Files.ContainsKey("places/lamp.json"));
            Assert.AreEqual(JsonUtility.ToJson(config), JsonUtility.ToJson(WallDataFiles.Assemble(split.Files, split.DeveloperSwitches)));

            var withoutSwitches = WallDataFiles.Assemble(split.Files);
            Assert.AreEqual("", withoutSwitches.card_settings.demo_card.poi_id, "the developer switches are not wall data");
            Assert.AreEqual(config.pois.Count, withoutSwitches.pois.Count);
        }

        [Test]
        public void EveryModelPath_HasExactlyOneHome()
        {
            var homes = WallDataFileMap.NodeFiles.SelectMany(f => f.Keys.Select(k => k.ModelPath)).ToList();
            CollectionAssert.AllItemsAreUnique(homes, "no path is held by two keys");
            var all = homes.Concat(WallDataFileMap.DeveloperSwitchPaths).Append(WallDataFileMap.PlacesPath).ToList();

            int walked = 0;
            foreach (string path in SerializedPaths(typeof(WallConfigData), ""))
            {
                walked++;
                int holders = homes.Count(h => path == h || path.StartsWith(h + ".")) + (path == WallDataFileMap.PlacesPath ? 1 : 0);
                bool isSwitch = WallDataFileMap.DeveloperSwitchPaths.Any(s => path == s || path.StartsWith(s + "."));
                bool parentOfHomes = holders == 0 && all.Any(h => h.StartsWith(path + "."));
                if (isSwitch || parentOfHomes) continue;
                Assert.AreEqual(1, holders, path + " has exactly one home");
            }
            Assert.Greater(walked, 40);
            foreach (string home in all)
                Assert.IsTrue(SerializedPaths(typeof(WallConfigData), "").Any(p => p == home || p.StartsWith(home + ".")), home + " is a model path");
        }

        [Test]
        public void CanonicalSplit_IsTheCommittedDataTree_ByteForByte()
        {
            var texts = CanonicalJsonWriter.Texts(WallDataFiles.Split(Shipped()));
            var onDisk = Directory.GetFiles(TestPaths.WallData, "*.json", SearchOption.AllDirectories)
                .Select(p => p.Substring(TestPaths.WallData.Length + 1).Replace('\\', '/'))
                // - the files the config's split owns (time.json is born with its own record, not from config.json)
                .Where(p => p.StartsWith(WallDataFileMap.PlacesFolder + "/") || WallDataFileMap.NodeFiles.Any(f => f.Path == p))
                .OrderBy(p => p, StringComparer.Ordinal).ToList();
            CollectionAssert.AreEqual(texts.Keys.ToList(), onDisk, "the same files: card-library and words/card are absent (every field default)");
            foreach (var text in texts)
            {
                byte[] bytes = File.ReadAllBytes(Path.Combine(TestPaths.WallData, text.Key));
                Assert.AreEqual(text.Value, new UTF8Encoding(false).GetString(bytes), text.Key);
                Assert.IsFalse(bytes.Length >= 3 && bytes[0] == 0xEF, text.Key + " has no BOM");
                Assert.IsFalse(text.Value.Contains("\r"), text.Key + " is LF only");
            }
            StringAssert.StartsWith("{\n  \"format\": \"place\",\n  \"version\": 3,\n  \"id\": \"camera\",\n", texts["places/camera.json"]);
            StringAssert.DoesNotContain("demo_card", string.Concat(texts.Values), "no developer switch in any file");
        }

        // Check a field a file dropped reads back as the whole config held it: JsonUtility alone leaves a dropped string with no
        // initializer null (an empty text entry's value came back null, M1 part 2); Assemble fills every dropped field first
        // A string with no initializer (the {lang, value} entry was one; a word cell's value starts "")
        [System.Serializable] private class NoInitializer { public string key; public string value; }

        [Test]
        public void ADroppedFieldWithNoInitializer_ReadsBackAsTheWholeConfigHeldIt_NotNull()
        {
            var entry = new TileStories.Services.ScopeCell { key = "en", value = "" };
            Assert.IsNull(JsonUtility.FromJson<NoInitializer>("{\"key\":\"en\"}").value, "precondition: JsonUtility alone gives null");
            var texts = TestWall.Load().pois.SelectMany(p => p.card.blocks).SelectMany(b => b.fields).SelectMany(f => f.text).ToList();
            Assert.Greater(texts.Count, 0, "precondition: the LivingRoom's texts were read (its empty ones are no cell since M2a3: M1's step writes none)");
            Assert.IsFalse(texts.Any(t => t.value == null), "every one reads back as an empty string, as config.json gave it");
            Assert.AreEqual("", entry.value);
        }

        [Test]
        public void FloatText_ShortestFloat32_Positional()
        {
            Assert.AreEqual("0.0", CanonicalJsonWriter.FloatText(0f));
            Assert.AreEqual("0.0", CanonicalJsonWriter.FloatText(-0f));
            Assert.AreEqual("2.0", CanonicalJsonWriter.FloatText(2f));
            Assert.AreEqual("0.72", CanonicalJsonWriter.FloatText(0.72f));
            Assert.AreEqual("-1.9300001", CanonicalJsonWriter.FloatText(-1.9300001f));
            Assert.AreEqual("0.00001", CanonicalJsonWriter.FloatText(0.00001f));
            Assert.AreEqual("10000000000.0", CanonicalJsonWriter.FloatText(1e10f));
            Assert.AreEqual(0.1f, float.Parse(CanonicalJsonWriter.FloatText(0.1f), System.Globalization.CultureInfo.InvariantCulture));
        }

        [Serializable]
        private class ListOf<T> { public List<T> items = new List<T>(); }

        // Every serialised field path of type, walked into records (lists are leaves: their elements are a list's own value)
        private static IEnumerable<string> SerializedPaths(Type type, string prefix)
        {
            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                if (field.IsNotSerialized) continue;
                string path = prefix + field.Name;
                yield return path;
                if (IsRecord(field.FieldType))
                    foreach (string child in SerializedPaths(field.FieldType, path + ".")) yield return child;
            }
        }

        // Every record type reachable from type, and whether it is reached as a list element
        private static IEnumerable<(Type Type, bool InList)> RecordTypes(Type type, HashSet<Type> seen = null)
        {
            seen ??= new HashSet<Type>();
            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                if (field.IsNotSerialized) continue;
                var t = field.FieldType;
                bool inList = false;
                if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>)) { t = t.GetGenericArguments()[0]; inList = true; }
                if (!IsRecord(t) || t.Namespace == "UnityEngine") continue;
                yield return (t, inList);
                if (seen.Add(t))
                    foreach (var nested in RecordTypes(t, seen)) yield return nested;
            }
        }

        private static bool IsRecord(Type t) =>
            !t.IsPrimitive && !t.IsEnum && t != typeof(string) && !(t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>)) && !t.IsArray;
    }
}
