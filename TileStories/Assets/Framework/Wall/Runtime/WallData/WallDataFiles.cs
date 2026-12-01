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

        // config -> its files and its developer switches. Throws when a place id is not a file-safe slug or a model path has no home.
        public static WallDataSplit Split(WallConfigData config)
        {
            var c = (JsonObject)JsonTree.Parse(JsonUtility.ToJson(config));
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

            foreach (var poi in places)
            {
                string id = IdOf(poi);
                if (!Slug.IsMatch(id)) throw new ArgumentException("place id '" + id + "' is not a file-safe slug");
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
            return JsonUtility.FromJson<WallConfigData>(c.ToCompact());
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
            doc.Set("version", new JsonNumber(WallDataFileMap.CurrentVersion.ToString()));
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
