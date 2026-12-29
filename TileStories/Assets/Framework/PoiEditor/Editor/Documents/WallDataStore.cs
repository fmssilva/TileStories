using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // What loading a wall's data folder gave: the documents (the assembled config, null when a file was refused, and each record
    // family's record), the text of every file as it is on disk (what Save compares against), the documents a migration changed, and
    // the notices to show by file name
    public sealed class WallDataLoad
    {
        public readonly WallDocumentSet Documents = new WallDocumentSet();
        public WallConfigData Config { get => Documents.Config; set => Documents.Config = value; }
        public readonly SortedDictionary<string, string> SavedTexts = new SortedDictionary<string, string>(StringComparer.Ordinal);
        public readonly List<string> Migrated = new List<string>();
        public readonly List<string> Notices = new List<string>();
        public readonly List<string> Refused = new List<string>();
    }

    public sealed class WallDataSaveResult
    {
        public readonly List<string> Written = new List<string>();
        public readonly List<string> Deleted = new List<string>();
        public string Refusal;
    }

    public static class WallDataStore
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        public static WallDataLoad LoadAuthoring(string dataFolder, JsonObject developerSwitches, WallDocumentFamilyRegistry families = null,
            IReadOnlyDictionary<(string Family, int From), MigrationStep> steps = null)
        {
            families ??= AppDocumentFamilies.Build();
            var load = new WallDataLoad();
            if (!Directory.Exists(dataFolder))
            {
                load.Refused.Add("The wall's data folder is missing: " + dataFolder);
                return load;
            }

            var files = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
            var context = MigrationContext.Default;
            var keys = families.All.SelectMany(f => f.KeysIn(dataFolder).Select(k => (Family: f, Key: k)))
                .OrderBy(x => x.Key == WallDataFileMap.WallFile ? 0 : x.Family.Id == AppShellRegistrations.Profiles.Id ? 1 : 2).ToList();
            foreach (var (family, key) in keys)
            {
                string text = File.ReadAllText(Path.Combine(dataFolder, key), Utf8);
                load.SavedTexts[key] = text;
                JsonObject tree;
                try { tree = (JsonObject)JsonTree.Parse(text); }
                catch (Exception e) when (e is FormatException || e is InvalidCastException)
                {
                    load.Refused.Add(key + " is not a JSON object: " + e.Message);
                    continue;
                }
                int version = VersionOf(tree);
                if (version > family.Version)
                {
                    load.Refused.Add(key + " was made by a newer Editor (version " + version + "; this Editor reads up to "
                        + family.Version + "). Nothing was loaded, so nothing can be overwritten.");
                    continue;
                }
                if (version < family.Version)
                {
                    try { tree = WallDataMigrator.Migrate(tree, family, version, context, steps); }
                    catch (InvalidOperationException e)
                    {
                        load.Refused.Add(key + " cannot be read: " + e.Message + " (a file needs its header: format and version).");
                        continue;
                    }
                    load.Migrated.Add(key);
                    load.Notices.Add(key + " was updated to version " + family.Version + "; Save to keep it");
                }
                if (key == WallDataFileMap.WallFile) context = context.WithLanguages(MigrationContext.LanguagesOf(tree));
                else if (family.Id == AppShellRegistrations.Profiles.Id) context = context.WithAudiences(MigrationContext.AudiencesOf(tree));
                if (family.IsConfig) files[key] = tree;
                else load.Documents.Read(family, tree.ToCompact());
            }
            if (load.Refused.Count > 0) return load;
            if (WorldDocumentMove.Apply(load.Documents))
            {
                load.Migrated.Add(WallRegistrations.AppWorld.Path);
                load.Notices.Add(WorldDocumentMove.Notice);
            }
            load.Documents.FillMissing(families);

            try { load.Config = WallDataFiles.Assemble(files, developerSwitches); }
            catch (InvalidOperationException e) { load.Refused.Add(e.Message); }
            return load;
        }

        public static WallDocumentSet LoadRecords(string dataFolder, WallDocumentFamilyRegistry families)
        {
            var documents = new WallDocumentSet();
            if (!string.IsNullOrEmpty(dataFolder) && Directory.Exists(dataFolder))
                foreach (var family in families.Records)
                    foreach (string key in family.KeysIn(dataFolder))
                    {
                        documents.Read(family, File.ReadAllText(Path.Combine(dataFolder, key), Utf8));
                    }
            documents.FillMissing(families);
            return documents;
        }

        public static WallDataSaveResult Save(string dataFolder, WallConfigData config, SortedDictionary<string, string> savedTexts,
            out JsonObject developerSwitches) =>
            Save(dataFolder, new WallDocumentSet { Config = config }, savedTexts, out developerSwitches);

        public static WallDataSaveResult Save(string dataFolder, WallDocumentSet documents, SortedDictionary<string, string> savedTexts,
            out JsonObject developerSwitches, WallDocumentFamilyRegistry families = null)
        {
            families ??= AppDocumentFamilies.Build();
            var result = new WallDataSaveResult();
            developerSwitches = null;
            DropRetiredBlocks(documents.Config);
            WallDataSplit split;
            try { split = WallDataFiles.Split(documents.Config); }
            catch (Exception e) when (e is ArgumentException || e is InvalidOperationException)
            {
                result.Refusal = "Nothing was saved: " + e.Message + ".";
                return result;
            }
            developerSwitches = split.DeveloperSwitches;
            var texts = CanonicalJsonWriter.Texts(split);

            foreach (var file in texts)
            {
                if (savedTexts.TryGetValue(file.Key, out var onDisk) && onDisk == file.Value) continue;
                WriteAtomically(Path.Combine(dataFolder, file.Key), file.Value);
                savedTexts[file.Key] = file.Value;
                result.Written.Add(file.Key);
            }
            foreach (string key in savedTexts.Keys.Where(k => !texts.ContainsKey(k) && WallRegistrations.FamilyOf(k) != null).ToList())
            {
                string path = Path.Combine(dataFolder, key);
                if (File.Exists(path)) File.Delete(path);
                if (File.Exists(path + ".meta")) File.Delete(path + ".meta");
                savedTexts.Remove(key);
                result.Deleted.Add(key);
            }
            foreach (var family in families.Records)
            {
                if (!documents.Records.TryGetValue(family.Id, out var record)) continue;
                if (family.IsRecordItems)
                {
                    SaveItems(dataFolder, family, (System.Collections.IList)record, savedTexts, result);
                    continue;
                }
                string text = CanonicalJsonWriter.RecordText(record, family);
                string path = Path.Combine(dataFolder, family.Path);
                if (!savedTexts.TryGetValue(family.Path, out var onDisk) && File.Exists(path)) onDisk = File.ReadAllText(path, Utf8);
                if (onDisk == text) continue;
                if (onDisk == null && text == CanonicalJsonWriter.RecordText(Activator.CreateInstance(family.RecordType), family)) continue;
                WriteAtomically(path, text);
                savedTexts[family.Path] = text;
                result.Written.Add(family.Path);
            }
            return result;
        }

        private static void DropRetiredBlocks(WallConfigData config)
        {
            foreach (var poi in config?.pois ?? new List<POIData>())
                poi?.card?.blocks?.RemoveAll(b => b != null && TileStories.Card.RetiredMediaBlocks.IsRetired(b.kind));
        }

        private static void SaveItems(string dataFolder, WallDocumentFamily family, System.Collections.IList items, SortedDictionary<string, string> savedTexts,
            WallDataSaveResult result)
        {
            var keep = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in items)
            {
                if (item == null) continue;
                string key = family.ItemKey(family.IdOfItem(item));
                keep.Add(key);
                string text = CanonicalJsonWriter.RecordText(item, family);
                string path = Path.Combine(dataFolder, key);
                if (!savedTexts.TryGetValue(key, out var onDisk) && File.Exists(path)) onDisk = File.ReadAllText(path, Utf8);
                if (onDisk == text) continue;
                WriteAtomically(path, text);
                savedTexts[key] = text;
                result.Written.Add(key);
            }
            foreach (string key in family.KeysIn(dataFolder).Concat(savedTexts.Keys.Where(family.Owns)).Distinct().Where(k => !keep.Contains(k)).ToList())
            {
                string path = Path.Combine(dataFolder, key);
                if (File.Exists(path)) File.Delete(path);
                if (File.Exists(path + ".meta")) File.Delete(path + ".meta");
                savedTexts.Remove(key);
                result.Deleted.Add(key);
            }
        }

        public static SortedDictionary<string, string> WriteFolder(string dataFolder, WallConfigData config)
        {
            var texts = CanonicalJsonWriter.Texts(WallDataFiles.Split(config));
            if (Directory.Exists(dataFolder))
                foreach (var family in WallRegistrations.ConfigFamilies)
                    foreach (string key in family.KeysIn(dataFolder).Where(k => !texts.ContainsKey(k)).ToList())
                    {
                        string path = Path.Combine(dataFolder, key);
                        File.Delete(path);
                        if (File.Exists(path + ".meta")) File.Delete(path + ".meta");
                    }
            foreach (var file in texts)
            {
                string path = Path.Combine(dataFolder, file.Key);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                if (File.Exists(path) && File.ReadAllText(path, Utf8) == file.Value) continue;
                File.WriteAllText(path, file.Value, Utf8);
            }
            return texts;
        }

        public static int VersionOf(JsonObject tree) => tree.Get("version") is JsonNumber n ? (int)n.Value : 0;

        private static void WriteAtomically(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".tmp";
            File.WriteAllText(temp, text, Utf8);
            if (!File.Exists(path)) { File.Move(temp, path); return; }
            for (int attempt = 1; ; attempt++)
            {
                try { File.Replace(temp, path, null); return; }
                catch (IOException) when (attempt < ReplaceAttempts) { System.Threading.Thread.Sleep(ReplaceWaitMs); }
            }
        }

        private const int ReplaceAttempts = 5;
        private const int ReplaceWaitMs = 40;
    }
}
