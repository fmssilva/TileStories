using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    // A wall split into its data files: each file's tree by its path under Data/ ("markers.json", "places/lamp.json"), and the
    // developer switches by their model path (Editor state, never a file)
    public sealed class WallDataSplit
    {
        public readonly SortedDictionary<string, JsonObject> Files = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
        public readonly JsonObject DeveloperSwitches = new JsonObject();
    }

    // Split and Assemble: one WallConfigData <-> the wall's data files (`_6.3_M1_Data_Kit/undo_and_io.md` section 1, the C# twin of
    // livingroom_split.py's split / assemble). The trees hold every value as JsonUtility writes it; dropping defaults and the file
    // text are the canonical writer's. Pure: no file is read or written here.
    public static class WallDataFiles
    {
        private static readonly Regex Slug = new Regex("^[a-z0-9][a-z0-9_]*$");

        // The developer switches' key among the document texts (Editor state, never a file: undo and the live push still see it)
        public const string DeveloperSwitchesKey = "#developer-switches";

        // True when the id can name a place file
        public static bool IsSlug(string id) => id != null && Slug.IsMatch(id);

        // config -> its files and its developer switches. Throws when a place id is not a file-safe slug, two places share an id, or
        // a model path has no home.
        public static WallDataSplit Split(WallConfigData config) => SplitJson(JsonUtility.ToJson(config));

        // The same split from the config's JsonUtility text (the undo history holds that text already)
        public static WallDataSplit SplitJson(string configJson)
        {
            var c = (JsonObject)JsonTree.Parse(configJson);
            var split = new WallDataSplit();

            foreach (string path in WallDataFileMap.DeveloperSwitchPaths)
            {
                var v = GetPath(c, path);
                if (v == null) continue;
                split.DeveloperSwitches.Set(path, v);
                RemovePath(c, path);
            }

            var places = (c.Get(WallDataFileMap.PlacesPath) as JsonArray)?.Items.Cast<JsonObject>().ToList() ?? new List<JsonObject>();
            foreach (var file in WallDataFileMap.NodeFiles)
            {
                var doc = Header(file.Family, null);
                foreach (var key in file.Keys)
                {
                    var v = GetPath(c, key.ModelPath);
                    if (v == null) continue;
                    doc.Set(key.FileKey, v);
                    RemovePath(c, key.ModelPath);
                }
                if (file.Path == WallDataFileMap.WallFile)
                {
                    var order = new JsonArray();
                    order.Items.AddRange(places.Select(p => (JsonNode)new JsonString(IdOf(p))));
                    doc.Set(WallDataFileMap.PlaceOrderKey, order);
                }
                split.Files[file.Path] = doc;
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var poi in places)
            {
                string id = IdOf(poi);
                if (!Slug.IsMatch(id)) throw new ArgumentException("place id '" + id + "' is not a file-safe slug");
                if (!seen.Add(id)) throw new ArgumentException("two places share the id '" + id + "'");
                var body = Header(WallDataFileMap.PlaceFamily, id);
                foreach (var member in poi.Members)
                    if (member.Key != "id") body.Set(member.Key, member.Value);
                split.Files[WallDataFileMap.PlaceFile(id)] = body;
            }
            c.Remove(WallDataFileMap.PlacesPath);

            var leftovers = Leaves(c, "").Where(l => !(l.Value is JsonObject o && o.Count == 0) && !(l.Value is JsonArray a && a.Items.Count == 0))
                .Select(l => l.Key).ToList();
            if (leftovers.Count > 0) throw new InvalidOperationException("keys with no home in the file map: " + string.Join(", ", leftovers));
            return split;
        }

        // The files (and the developer switches, when given) -> one WallConfigData; a dropped field takes its initializer.
        // Throws when place_order and the place files disagree.
        public static WallConfigData Assemble(IReadOnlyDictionary<string, JsonObject> files, JsonObject developerSwitches = null)
        {
            var c = new JsonObject();
            foreach (var file in WallDataFileMap.NodeFiles)
            {
                if (!files.TryGetValue(file.Path, out var doc)) continue;
                foreach (var key in file.Keys)
                {
                    var v = doc.Get(key.FileKey);
                    if (v != null) SetPath(c, key.ModelPath, v);
                }
            }
            // - a key that moved files: an older wall's value, unless its new home holds one
            foreach (var moved in WallDataFileMap.MovedKeys)
            {
                if (!files.TryGetValue(moved.File, out var doc) || GetPath(c, moved.ModelPath) != null) continue;
                var v = doc.Get(moved.FileKey);
                if (v != null) SetPath(c, moved.ModelPath, v);
            }

            var order = files.TryGetValue(WallDataFileMap.WallFile, out var wall)
                ? (wall.Get(WallDataFileMap.PlaceOrderKey) as JsonArray)?.Items.Select(n => ((JsonString)n).Value).ToList() ?? new List<string>()
                : new List<string>();
            string prefix = WallDataFileMap.PlacesFolder + "/";
            var places = files.Where(f => f.Key.StartsWith(prefix, StringComparison.Ordinal))
                .ToDictionary(f => f.Key.Substring(prefix.Length, f.Key.Length - prefix.Length - ".json".Length), f => f.Value);
            var missing = order.Where(id => !places.ContainsKey(id)).ToList();
            var orphans = places.Keys.Where(id => !order.Contains(id)).ToList();
            if (missing.Count > 0 || orphans.Count > 0)
                throw new InvalidOperationException("place_order mismatch: missing files [" + string.Join(", ", missing)
                    + "], files not in the order [" + string.Join(", ", orphans) + "]");

            var pois = new JsonArray();
            foreach (string id in order)
            {
                var poi = new JsonObject();
                foreach (var member in places[id].Members)
                    if (member.Key != "format" && member.Key != "version") poi.Set(member.Key, member.Value);
                pois.Items.Add(poi);
            }
            c.Set(WallDataFileMap.PlacesPath, pois);

            if (developerSwitches != null)
                foreach (var member in developerSwitches.Members) SetPath(c, member.Key, member.Value);
            FillDefaults(c, typeof(WallConfigData));
            return JsonUtility.FromJson<WallConfigData>(c.ToCompact());
        }

        // Every field a file dropped, put back from its type's initializer at any depth (livingroom_split.py's fill). JsonUtility does
        // not do it for a field with no initializer: a dropped string reads back null and a dropped list null, where the whole config
        // held "" and [] (found by M1 part 2: a text entry's value came back null). Filled first, the wall reads exactly as before.
        public static void FillDefaults(JsonNode node, Type type)
        {
            if (node is JsonArray array)
            {
                var element = ElementType(type);
                if (element != null && IsRecord(element)) foreach (var item in array.Items) FillDefaults(item, element);
                return;
            }
            if (!(node is JsonObject o) || !IsRecord(type)) return;
            foreach (var d in DefaultTree(type).Members)
                if (!o.Has(d.Key)) o.Set(d.Key, JsonTree.Parse(d.Value.ToCompact()));
            foreach (var member in o.Members.ToList())
            {
                var field = SerializedField(type, member.Key);
                if (field != null) FillDefaults(member.Value, field.FieldType);
            }
        }

        // A fresh instance of the type as JsonUtility writes it (its initializers), cached per type
        public static JsonObject DefaultTree(Type type)
        {
            lock (DefaultTrees)
            {
                if (!DefaultTrees.TryGetValue(type, out var tree))
                    DefaultTrees[type] = tree = (JsonObject)JsonTree.Parse(JsonUtility.ToJson(Activator.CreateInstance(type)));
                return tree;
            }
        }

        private static readonly Dictionary<Type, JsonObject> DefaultTrees = new Dictionary<Type, JsonObject>();

        // The field JsonUtility writes under name: public or [SerializeField], not static, not [NonSerialized]
        public static System.Reflection.FieldInfo SerializedField(Type type, string name)
        {
            var field = type.GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (field == null || field.IsNotSerialized) return null;
            return field.IsPublic || field.IsDefined(typeof(SerializeField), true) ? field : null;
        }

        // A list's or array's element type, or null
        public static Type ElementType(Type type)
        {
            if (type.IsArray) return type.GetElementType();
            if (type.IsGenericType && typeof(System.Collections.IList).IsAssignableFrom(type)) return type.GetGenericArguments()[0];
            return null;
        }

        // A record JsonUtility writes as an object (a [Serializable] class or struct, a Unity vector or colour)
        public static bool IsRecord(Type type) =>
            !type.IsPrimitive && !type.IsEnum && type != typeof(string) && type != typeof(decimal) && ElementType(type) == null
            && !typeof(UnityEngine.Object).IsAssignableFrom(type) && (type.IsValueType || type.GetConstructor(Type.EmptyTypes) != null);

        // Every document's compact text by its path under Data/, and the developer switches under DeveloperSwitchesKey: what one undo
        // step compares and restores. Null when the config cannot split (a place id that is not a slug, two places sharing an id).
        public static SortedDictionary<string, string> DocumentTexts(string configJson)
        {
            WallDataSplit split;
            try { split = SplitJson(configJson); }
            catch (Exception e) when (e is ArgumentException || e is InvalidOperationException) { return null; }
            var texts = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var file in split.Files) texts[file.Key] = file.Value.ToCompact();
            texts[DeveloperSwitchesKey] = split.DeveloperSwitches.ToCompact();
            return texts;
        }

        // DocumentTexts back into one WallConfigData
        public static WallConfigData AssembleTexts(IReadOnlyDictionary<string, string> texts)
        {
            var files = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
            JsonObject switches = null;
            foreach (var text in texts)
            {
                var tree = (JsonObject)JsonTree.Parse(text.Value);
                if (text.Key == DeveloperSwitchesKey) switches = tree;
                else files[text.Key] = tree;
            }
            return Assemble(files, switches);
        }

        // The value at a dotted path, or null
        public static JsonNode GetPath(JsonObject root, string path)
        {
            JsonNode node = root;
            foreach (string part in path.Split('.'))
            {
                if (!(node is JsonObject o) || !o.Has(part)) return null;
                node = o.Get(part);
            }
            return node;
        }

        private static void SetPath(JsonObject root, string path, JsonNode value)
        {
            string[] parts = path.Split('.');
            var node = root;
            for (int i = 0; i < parts.Length - 1; i++)
            {
                if (!(node.Get(parts[i]) is JsonObject next)) { next = new JsonObject(); node.Set(parts[i], next); }
                node = next;
            }
            node.Set(parts[parts.Length - 1], value);
        }

        private static void RemovePath(JsonObject root, string path)
        {
            string[] parts = path.Split('.');
            var node = root;
            for (int i = 0; i < parts.Length - 1; i++)
            {
                if (!(node.Get(parts[i]) is JsonObject next)) return;
                node = next;
            }
            node.Remove(parts[parts.Length - 1]);
        }

        private static JsonObject Header(string family, string id)
        {
            var doc = new JsonObject();
            doc.Set("format", new JsonString(family));
            doc.Set("version", new JsonNumber(WallRegistrations.VersionOf(family).ToString()));
            if (id != null) doc.Set("id", new JsonString(id));
            return doc;
        }

        private static string IdOf(JsonObject poi) => (poi.Get("id") as JsonString)?.Value ?? "";

        // Every leaf of an object (a non-empty object is walked into), by its dotted path
        private static IEnumerable<KeyValuePair<string, JsonNode>> Leaves(JsonObject o, string prefix)
        {
            foreach (var m in o.Members)
            {
                if (m.Value is JsonObject child && child.Count > 0)
                    foreach (var leaf in Leaves(child, prefix + m.Key + ".")) yield return leaf;
                else yield return new KeyValuePair<string, JsonNode>(prefix + m.Key, m.Value);
            }
        }
    }
}
