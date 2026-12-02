using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The wall's data stays inert (_6.0 section 2, verdict_structure section 3): the records the POI Editor writes live in each domain's
    // Runtime/Data/ folder, all compiled into ONE assembly, TileStories.Data (Wall/Runtime/Data's asmdef, every other Data/ folder joining it by
    // .asmref), which names only its own records and Services. So the Editor and a bake see the whole wall's model, and a record never drags a
    // domain's behaviour in. Checked three ways: the assembly's compiled references, every Data/ folder feeding it, and every record's shape
    // (a [Serializable] plain class, struct or enum whose fields hold plain values, enums, Data or Services records, or lists of them). A record
    // that breaks this is either fixed or in the allow-list below with why; a line no longer needed fails, so the list can only shrink.
    [Category("TestKit")]
    public class DataInertTests
    {
        // - "Type.field | why it breaks" or "Type | why it breaks": the records that break inertness today, each with why (empty: none)
        private static readonly Dictionary<string, string> AllowList = new();

        private static Assembly DataAssembly => typeof(WallConfigData).Assembly;

        private static readonly HashSet<string> RecordAssemblies = new() { "TileStories.Data", "TileStories.Services" };

        // A field's type is plain: a primitive, a string, an enum, a Unity value type (Vector2, Color ...), a record of Data or Services, or a
        // List<> / array of those
        private static bool IsPlain(Type t)
        {
            if (t.IsArray) return IsPlain(t.GetElementType());
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>)) return IsPlain(t.GetGenericArguments()[0]);
            if (t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal)) return true;
            if (t.IsValueType && t.Namespace == "UnityEngine") return true;
            return RecordAssemblies.Contains(t.Assembly.GetName().Name) && !typeof(UnityEngine.Object).IsAssignableFrom(t);
        }

        // What breaks inertness in the given types, as "Type.field | why" / "Type | why"
        private static List<string> Violations(IEnumerable<Type> types)
        {
            var found = new List<string>();
            foreach (var t in types.Where(t => !t.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false)))
            {
                if (typeof(UnityEngine.Object).IsAssignableFrom(t)) { found.Add(t.Name + " | a Unity object (MonoBehaviour, ScriptableObject ...)"); continue; }
                if (t.IsInterface) { found.Add(t.Name + " | an interface is behaviour, not a record"); continue; }
                foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                    if (!IsPlain(f.FieldType)) found.Add(t.Name + "." + f.Name + " | holds " + f.FieldType.Name + ", not a plain value or record");
            }
            return found.Distinct().OrderBy(s => s, StringComparer.Ordinal).ToList();
        }

        private static IEnumerable<Type> Records() => DataAssembly.GetTypes().Where(t => !t.IsNested || t.IsNestedPublic);

        // The check reads the real records: not vacuous (the Data assembly holds the wall's root and every domain's records today)
        [Test]
        public void TheCheck_ReadsTheRealRecords()
        {
            var names = Records().Select(t => t.Name).ToList();
            Assert.Greater(names.Count, 50, "the Data assembly holds the wall's records");
            foreach (var t in new[] { typeof(WallConfigData), typeof(POIData), typeof(CardSettings), typeof(POICardData), typeof(SelectFilterSearchSettings), typeof(SynonymGroup) })
                Assert.AreSame(DataAssembly, t.Assembly, t.Name + " (from " + t.Namespace + ") is compiled into TileStories.Data");
        }

        // The Data assembly names only Services among the project's assemblies, compiled and in its asmdef
        [Test]
        public void TheDataAssembly_NamesOnlyServices()
        {
            var firstParty = DataAssembly.GetReferencedAssemblies().Select(a => a.Name).Where(n => n.StartsWith("TileStories")).ToList();
            CollectionAssert.IsSubsetOf(firstParty, new[] { "TileStories.Services" }, "compiled against: " + string.Join(", ", firstParty));
            string asmdef = File.ReadAllText(FrameworkPaths.WallRoot + "/Runtime/Data/TileStories.Data.asmdef");
            var references = Regex.Matches(Regex.Match(asmdef, @"""references""\s*:\s*\[(?<refs>[^\]]*)\]").Groups["refs"].Value, @"""([^""]+)""")
                .Cast<Match>().Select(m => m.Groups[1].Value).ToList();
            CollectionAssert.AreEqual(new[] { "TileStories.Services" }, references, "the Data asmdef references Services only");
        }

        // Every domain's Runtime/Data/ folder is compiled into TileStories.Data: the asmdef's own folder, or an .asmref to it
        [Test]
        public void EveryDataFolder_FeedsTheDataAssembly()
        {
            string guid = Regex.Match(File.ReadAllText(FrameworkPaths.WallRoot + "/Runtime/Data/TileStories.Data.asmdef.meta"), @"guid:\s*([0-9a-f]{32})").Groups[1].Value;
            var folders = Directory.GetDirectories(FrameworkPaths.Framework).Select(d => Path.Combine(d, "Runtime", "Data").Replace('\\', '/'))
                .Where(Directory.Exists).ToList();
            Assert.GreaterOrEqual(folders.Count, 3, "the Wall's, Find's and the card's Data/ folders exist");
            var loose = new List<string>();
            foreach (string folder in folders)
            {
                if (File.Exists(folder + "/TileStories.Data.asmdef")) continue;
                bool fed = Directory.GetFiles(folder, "*.asmref").Any(p => File.ReadAllText(p).Contains("GUID:" + guid));
                if (!fed) loose.Add(folder);
            }
            Assert.IsEmpty(loose, "these Data/ folders do not feed TileStories.Data (add an .asmref to it):\n  " + string.Join("\n  ", loose));
        }

        // Every record is inert, or allow-listed with a reason, and no allow-list line is stale
        [Test]
        public void EveryRecord_HoldsOnlyPlainValuesAndRecords_OrIsAllowListed_AndNoLineIsStale()
        {
            var found = Violations(Records());
            var unlisted = found.Where(f => !AllowList.ContainsKey(f)).ToList();
            Assert.IsEmpty(unlisted, "these records are not inert -- keep behaviour and Unity objects in the domain's runtime, or list them with a reason:\n  "
                + string.Join("\n  ", unlisted));
            var stale = AllowList.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(stale, "these allow-list lines are no longer needed -- delete them:\n  " + string.Join("\n  ", stale));
            Assert.IsTrue(AllowList.Values.All(reason => !string.IsNullOrWhiteSpace(reason)), "every allow-list line says why");
        }

        // The check catches what it is for, on planted types: a Unity object, an interface and a field holding a behaviour type are red,
        // plain values, enums, Unity value types, records and lists of them are not
        [Test]
        public void ThePlantedBreaches_AreFound_AndPlainRecordsAreNot()
        {
            CollectionAssert.AreEqual(new[]
            {
                "IPlantedBehaviour | an interface is behaviour, not a record",
                "PlantedHost | a Unity object (MonoBehaviour, ScriptableObject ...)",
                "PlantedRecord.session | holds PlantedHost, not a plain value or record",
                "PlantedRecord.tracker | holds IPlantedBehaviour, not a plain value or record",
            }, Violations(new[] { typeof(PlantedRecord), typeof(PlantedHost), typeof(IPlantedBehaviour) }));
            Assert.IsTrue(IsPlain(typeof(List<WallConfigData>)) && IsPlain(typeof(LocalizedEntry[])) && IsPlain(typeof(UnityEngine.Color)),
                "lists and arrays of records, and Unity value types, are plain");
        }

        private interface IPlantedBehaviour { }

        private sealed class PlantedHost : UnityEngine.MonoBehaviour { }

        [Serializable]
        private sealed class PlantedRecord
        {
            public string id;
            public int count;
            public UnityEngine.Vector3 position;
            public List<POIData> pois;
            public LocalizedEntry[] names;
            public PlantedHost session;
            public IPlantedBehaviour tracker;
        }
    }
}
