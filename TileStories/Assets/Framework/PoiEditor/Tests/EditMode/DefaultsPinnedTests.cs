using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Defaults are data (`_6.3_M1_Data_Kit` Q4 (a)): a data file omits every field equal to its C# initializer, so changing an initializer
    // silently changes every wall that omitted it. This pins JsonUtility.ToJson(new T()) of every record a wall's data holds (the types
    // reachable from WallConfigData and from each record family's record) in Data/defaults_pinned.json. Changing an initializer fails here: add a migration step that writes the
    // old value into the walls that relied on it, or say in the golden file's update that every wall takes the new default.
    [Category("PoiEditor")]
    public class DefaultsPinnedTests
    {
        public static readonly string GoldenPath = TestPaths.PoiEditorTestsEditMode + "/Data/defaults_pinned.json";

        // Every record type reachable from WallConfigData and the record families' records, by its full name, with its fresh
        // instance's JsonUtility text
        public static SortedDictionary<string, string> Current()
        {
            var found = new SortedDictionary<string, string>(StringComparer.Ordinal);
            var pending = new Stack<Type>();
            pending.Push(typeof(WallConfigData));
            foreach (var family in TileStories.AppShell.AppDocumentFamilies.Build().Records) pending.Push(family.RecordType);
            while (pending.Count > 0)
            {
                var type = pending.Pop();
                if (found.ContainsKey(type.FullName)) continue;
                found[type.FullName] = JsonUtility.ToJson(Activator.CreateInstance(type));
                foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (CanonicalJsonWriter.SerializedField(type, field.Name) == null) continue;
                    var t = CanonicalJsonWriter.ElementType(field.FieldType) ?? field.FieldType;
                    if (IsRecord(t)) pending.Push(t);
                }
            }
            return found;
        }

        private static bool IsRecord(Type t) =>
            t.IsClass && t != typeof(string) && t.IsDefined(typeof(SerializableAttribute), false) && !typeof(UnityEngine.Object).IsAssignableFrom(t)
            && t.GetConstructor(Type.EmptyTypes) != null;

        [Test]
        public void EveryDataRecordsInitializers_AreThePinnedOnes()
        {
            var golden = (JsonObject)JsonTree.Parse(File.ReadAllText(GoldenPath));
            var current = Current();
            Assert.Greater(current.Count, 40, "the walk found the model (not vacuous)");
            CollectionAssert.AreEquivalent(golden.Keys.ToList(), current.Keys.ToList(), "the same record types as the pinned list (a new or gone record updates it)");
            foreach (var record in current)
                Assert.AreEqual(((JsonString)golden.Get(record.Key)).Value, record.Value,
                    record.Key + ": an initializer changed. Every wall that omitted the field changes with it: add a migration step, or update "
                    + "Data/defaults_pinned.json saying every wall takes the new default.");
        }
    }
}
