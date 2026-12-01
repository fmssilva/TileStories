using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // What loading a wall's data folder gave: the assembled config (null when a file was refused), the text of every file as it is on
    // disk (what Save compares against), the documents a migration changed, and the notices to show by file name
    public sealed class WallDataLoad
    {
        public WallConfigData Config;
        public readonly SortedDictionary<string, string> SavedTexts = new SortedDictionary<string, string>(StringComparer.Ordinal);
        public readonly List<string> Migrated = new List<string>();
        public readonly List<string> Notices = new List<string>();
        public readonly List<string> Refused = new List<string>();
    }

    // What one Save did, by path under the data folder
    public sealed class WallDataSaveResult
    {
        public readonly List<string> Written = new List<string>();
        public readonly List<string> Deleted = new List<string>();
        public string Refusal;
    }

    // The POI Editor's load and Save on Apps/<Wall>/Data/ (`_6.3_M1_Data_Kit/undo_and_io.md` sections 1, 3 and 4). Plain C# over a
    // folder, so EditMode tests run it on a temp copy; the window adds the AssetDatabase refresh and the notices.
    //   - Load: each file's header is read; a newer version than this Editor knows refuses the whole load (nothing can be overwritten),
    //     an older one is migrated in memory and its document marked to save; then the files are assembled with the wall's switches.
    //   - Save: every document's canonical text; only those that differ from the disk are written (to <file>.tmp, then moved over the
    //     file), a place that is gone has its file and .meta deleted. A no-op Save touches nothing.
    public static class WallDataStore
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        // Load a data folder (the wall's developer switches given, or their defaults)
        public static WallDataLoad LoadAuthoring(string dataFolder, JsonObject developerSwitches)
        {
            var load = new WallDataLoad();
            if (!Directory.Exists(dataFolder))
            {
                load.Refused.Add("The wall's data folder is missing: " + dataFolder);
                return load;
            }

            var files = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
            foreach (string path in Directory.GetFiles(dataFolder, "*.json", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.Ordinal))
            {
                string key = Relative(dataFolder, path);
                string family = WallDataFileMap.FamilyOf(key);
                if (family == null) continue;   // time.json and the later families are read by their own owners
                string text = File.ReadAllText(path, Utf8);
                load.SavedTexts[key] = text;
                JsonObject tree;
                try { tree = (JsonObject)JsonTree.Parse(text); }
                catch (Exception e) when (e is FormatException || e is InvalidCastException)
                {
                    load.Refused.Add(key + " is not a JSON object: " + e.Message);
                    continue;
                }
                int version = VersionOf(tree);
                if (version > WallDataFileMap.CurrentVersion)
                {
                    load.Refused.Add(key + " was made by a newer Editor (version " + version + "; this Editor reads up to "
                        + WallDataFileMap.CurrentVersion + "). Nothing was loaded, so nothing can be overwritten.");
                    continue;
                }
                if (version < WallDataFileMap.CurrentVersion)
                {
                    try { tree = WallDataMigrator.Migrate(tree, family, version, WallDataFileMap.CurrentVersion); }
                    catch (InvalidOperationException e)
                    {
                        load.Refused.Add(key + " cannot be read: " + e.Message + " (a file needs its header: format and version).");
                        continue;
                    }
                    load.Migrated.Add(key);
                    load.Notices.Add(key + " was updated to version " + WallDataFileMap.CurrentVersion + "; Save to keep it");
                }
                files[key] = tree;
            }
            if (load.Refused.Count > 0) return load;

            try { load.Config = WallDataFiles.Assemble(files, developerSwitches); }
            catch (InvalidOperationException e) { load.Refused.Add(e.Message); }
            return load;
        }

        // Save the config into the folder against the texts on disk (updated in place); returns what was written and deleted
        public static WallDataSaveResult Save(string dataFolder, WallConfigData config, SortedDictionary<string, string> savedTexts,
            out JsonObject developerSwitches)
        {
            var result = new WallDataSaveResult();
            developerSwitches = null;
            WallDataSplit split;
            try { split = WallDataFiles.Split(config); }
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
            foreach (string key in savedTexts.Keys.Where(k => !texts.ContainsKey(k)).ToList())
            {
                string path = Path.Combine(dataFolder, key);
                if (File.Exists(path)) File.Delete(path);
                if (File.Exists(path + ".meta")) File.Delete(path + ".meta");
                savedTexts.Remove(key);
                result.Deleted.Add(key);
            }
            return result;
        }

        // Write a whole data folder from a config (its canonical files; any other wall data file in it removed); returns the texts
        // written by path. A test's hand-made wall and the 300-place measurement's synthetic wall are made with it.
        public static SortedDictionary<string, string> WriteFolder(string dataFolder, WallConfigData config)
        {
            var texts = CanonicalJsonWriter.Texts(WallDataFiles.Split(config));
            if (Directory.Exists(dataFolder))
                foreach (string path in Directory.GetFiles(dataFolder, "*.json", SearchOption.AllDirectories))
                {
                    string key = Relative(dataFolder, path);
                    if (WallDataFileMap.FamilyOf(key) == null || texts.ContainsKey(key)) continue;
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

        // A file's version from its header (0 when it has none: older than every versioned file)
        public static int VersionOf(JsonObject tree) => tree.Get("version") is JsonNumber n ? (int)n.Value : 0;

        // Write to <path>.tmp, then move it over the file, so a failed write never leaves half a document
        private static void WriteAtomically(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".tmp";
            File.WriteAllText(temp, text, Utf8);
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }

        private static string Relative(string folder, string path) =>
            path.Substring(folder.TrimEnd('/', '\\').Length + 1).Replace('\\', '/');
    }
}
