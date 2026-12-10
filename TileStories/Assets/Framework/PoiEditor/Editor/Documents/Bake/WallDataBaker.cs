using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The bake (`_6.3_M1_Data_Kit/runtime_bake.md`): a wall's authored Data/ becomes the device's copy, StreamingAssets/<Wall>/:
    //   - index.json: the wall assembled (WallDataFiles.Assemble) as today's WallConfigData, its whole compact JsonUtility text, with
    //     the developer switches and the [AuthorOnly] fields reset to their defaults, so the runtime keeps its one model and its one
    //     parse. Defaults are NOT dropped here: JsonUtility reads a dropped string with no initializer as null (the old config held
    //     ""), so the device gets every field, as it always did (about 200 KB for the LivingRoom, far under the 1 MB budget);
    //   - index.header.json: {format "wall-runtime", version, wall, built {data_hash, editor_version}}, read first by the device;
    //   - one compact file per record family at its own path (the wall's time): the authored document without its white space, read
    //     by its host through WallSession.Documents.
    // The validator runs first in its blocking mode: an error (an old file version included: the bake never migrates) refuses the
    // bake with the findings by name. Deterministic: two bakes of the same data write the same bytes.
    public static class WallDataBaker
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        // What one bake did: the findings, and the files written (none when refused)
        public sealed class Result
        {
            public readonly List<WallDataFinding> Findings = new List<WallDataFinding>();
            public string IndexPath;
            public string HeaderPath;
            public int IndexBytes;
            // The record families' files written, by path under the wall's folder
            public readonly List<string> RecordFiles = new List<string>();
            public bool Refused => Findings.Any(f => f.IsError);
        }

        // Bake one wall's data folder into outFolder (StreamingAssets/<Wall> for a build, a temp folder for the tests)
        public static Result Bake(string dataFolder, string wall, string outFolder, WallDocumentFamilyRegistry families = null)
        {
            families ??= AppDocumentFamilies.Build();
            var result = new Result();
            result.Findings.AddRange(WallDataValidator.Run(dataFolder, ValidationMoment.Build, families));
            if (result.Refused) return result;

            var config = AuthoringWallDataSource.LoadFolder(dataFolder);
            string index = IndexText(config);
            string header = HeaderText(wall, index);

            Directory.CreateDirectory(outFolder);
            result.IndexPath = Path.Combine(outFolder, BakedWallDataSource.IndexFile);
            result.HeaderPath = Path.Combine(outFolder, BakedWallDataSource.HeaderFile);
            WriteIfChanged(result.IndexPath, index);
            WriteIfChanged(result.HeaderPath, header);
            result.IndexBytes = Utf8.GetByteCount(index);

            foreach (var family in families.Records)
            {
                var ids = new List<string>();
                foreach (string key in family.KeysIn(dataFolder))
                {
                    string path = Path.Combine(outFolder, key);
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    WriteIfChanged(path, JsonTree.Parse(File.ReadAllText(Path.Combine(dataFolder, key))).ToCompact());
                    result.RecordFiles.Add(key);
                    if (family.IsRecordItems) ids.Add(family.ItemIdOf(key));
                }
                // - a folder of records also gets its list: a device cannot list a folder of its StreamingAssets (BakedWallDataSource)
                if (ids.Count > 0) WriteIfChanged(Path.Combine(outFolder, WallDataSources.ItemsListOf(family.Path)), string.Join("\n", ids));
            }
            return result;
        }

        // The device copy of a config: compact, every developer switch and author-only field at its default
        public static string IndexText(WallConfigData config)
        {
            var shipped = JsonUtility.FromJson<WallConfigData>(JsonUtility.ToJson(config));
            shipped.dev_places_enabled = false;
            var tree = (JsonObject)JsonTree.Parse(JsonUtility.ToJson(WallDataFiles.DropDevFixtures(shipped)));
            var fresh = WallDataFiles.DefaultTree(typeof(WallConfigData));
            foreach (string path in WallDataFileMap.DeveloperSwitchPaths) ResetPath(tree, fresh, path);
            ResetAuthorOnly(tree, typeof(WallConfigData));
            return tree.ToCompact();
        }

        // The header the device reads before the index
        public static string HeaderText(string wall, string indexText)
        {
            var header = new JsonObject();
            header.Set("format", new JsonString(BakedWallDataSource.RuntimeFormat));
            header.Set("version", new JsonNumber(BakedWallDataSource.RuntimeVersion.ToString()));
            header.Set("wall", new JsonString(wall));
            var built = new JsonObject();
            built.Set("data_hash", new JsonString(Hash(indexText)));
            built.Set("editor_version", new JsonString(Application.unityVersion));
            header.Set("built", built);
            return header.ToCompact();
        }

        // Every [AuthorOnly] field set back to its record's initializer, following the model's types (lists and records at any depth)
        public static void ResetAuthorOnly(JsonNode node, Type type)
        {
            if (node is JsonArray array)
            {
                var element = WallDataFiles.ElementType(type);
                if (element != null) foreach (var item in array.Items) ResetAuthorOnly(item, element);
                return;
            }
            if (!(node is JsonObject o) || !WallDataFiles.IsRecord(type)) return;
            foreach (var member in o.Members.ToList())
            {
                var field = WallDataFiles.SerializedField(type, member.Key);
                if (field == null) continue;
                if (field.IsDefined(typeof(AuthorOnlyAttribute), false)) o.Set(member.Key, WallDataFiles.DefaultTree(type).Get(member.Key));
                else ResetAuthorOnly(member.Value, field.FieldType);
            }
        }

        // The value at a dotted path set back to the same path of a fresh wall
        private static void ResetPath(JsonObject root, JsonObject fresh, string path)
        {
            string[] parts = path.Split('.');
            var node = root;
            for (int i = 0; i < parts.Length - 1; i++)
            {
                node = node.Get(parts[i]) as JsonObject;
                if (node == null) return;
            }
            var value = WallDataFiles.GetPath(fresh, path);
            if (value != null) node.Set(parts[parts.Length - 1], value);
        }

        private static string Hash(string text)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Utf8.GetBytes(text));
            return string.Concat(bytes.Take(8).Select(b => b.ToString("x2")));
        }

        // - an unchanged file is not touched, so a rebuild does not re-import it
        private static void WriteIfChanged(string path, string text)
        {
            if (File.Exists(path) && File.ReadAllText(path, Utf8) == text) return;
            File.WriteAllText(path, text, Utf8);
        }
    }
}
