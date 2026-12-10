using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // Where a running wall reads its data (`_6.3_M1_Data_Kit/runtime_bake.md` section 1): the Editor's Play Mode reads the authored
    // documents, a device reads the baked copy. Both hand the session one WallConfigData, so nothing above the loader changes.
    public interface IWallDataSource
    {
        // Load the wall named by its folder ("LivingRoom"); onLoaded gets null when it cannot be read
        IEnumerator Load(string wall, Action<WallConfigData> onLoaded);

        // Read one record document's text by its file under the wall's data ("time.json"); onLoaded gets null when the wall has none
        IEnumerator LoadText(string wall, string file, Action<string> onLoaded);

        // The item ids of a folder of records ("media" -> its files' names, in ordinal order); an empty list when the wall has none
        IEnumerator LoadItemIds(string wall, string folder, Action<List<string>> onLoaded);
    }

    // The source this player uses: the authored documents in the Editor, the baked copy everywhere else
    public static class WallDataSources
    {
        public static IWallDataSource ForThisPlayer() =>
            Application.isEditor ? new AuthoringWallDataSource() : (IWallDataSource)new BakedWallDataSource();

        // A folder of records' list the bake writes beside it ("media.items.txt": one item id a line), so a device, which cannot list
        // a folder of its StreamingAssets, knows its items
        public static string ItemsListOf(string folder) => folder + ".items.txt";

        // The ids a list file holds (blank lines dropped)
        public static List<string> ItemIds(string listText)
        {
            var ids = new List<string>();
            foreach (string line in (listText ?? "").Split('\n'))
                if (line.Trim().Length > 0) ids.Add(line.Trim());
            return ids;
        }
    }

    // The Editor's source: Apps/<Wall>/Data/ assembled in memory, no bake. The developer switches are Editor state: the Editor's
    // DevSwitchStore fills them through DeveloperSwitchesOf (set once at load); without it they keep their defaults.
    public sealed class AuthoringWallDataSource : IWallDataSource
    {
        public const string DataFolderName = "Data";

        // The Editor's dev hook: the developer switches of a wall (by folder name), or null
        public static Func<string, JsonObject> DeveloperSwitchesOf;

        public IEnumerator Load(string wall, Action<WallConfigData> onLoaded)
        {
            WallConfigData config = null;
            string folder = DataFolderOf(wall);
            if (!Directory.Exists(folder)) Debug.LogError("[WallData] no data folder at " + folder);
            else config = WallDataFiles.DropDevFixtures(LoadFolder(folder, DeveloperSwitchesOf?.Invoke(wall)));
            onLoaded?.Invoke(config);
            yield break;
        }

        public IEnumerator LoadText(string wall, string file, Action<string> onLoaded)
        {
            string path = DataFolderOf(wall) + "/" + file;
            onLoaded?.Invoke(File.Exists(path) ? File.ReadAllText(path) : null);
            yield break;
        }

        public IEnumerator LoadItemIds(string wall, string folder, Action<List<string>> onLoaded)
        {
            string path = DataFolderOf(wall) + "/" + folder;
            var ids = new List<string>();
            if (Directory.Exists(path))
                foreach (string file in Directory.GetFiles(path, "*.json", SearchOption.TopDirectoryOnly))
                    ids.Add(Path.GetFileNameWithoutExtension(file));
            ids.Sort(StringComparer.Ordinal);
            onLoaded?.Invoke(ids);
            yield break;
        }

        // A wall's data folder from the project folder ("Assets/Apps/LivingRoom/Data")
        public static string DataFolderOf(string wall) => FrameworkPaths.Apps + "/" + wall + "/" + DataFolderName;

        // Read and assemble a data folder (the switches given, or their defaults)
        public static WallConfigData LoadFolder(string folder, JsonObject developerSwitches = null) =>
            WallDataFiles.Assemble(ReadTree(folder), developerSwitches);

        // Every file of the config's families under the folder (WallRegistrations: the node files and places/*.json), parsed, by its
        // path under the folder. A record family's file is its host's (WallSession.Documents).
        public static SortedDictionary<string, JsonObject> ReadTree(string folder)
        {
            var files = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
            foreach (var family in WallRegistrations.ConfigFamilies)
                foreach (string key in family.KeysIn(folder))
                    files[key] = (JsonObject)JsonTree.Parse(File.ReadAllText(Path.Combine(folder, key)));
            return files;
        }
    }

    // The device's source: StreamingAssets/<Wall>/index.header.json, then index.json (the bake's output, WallConfigData compact)
    public sealed class BakedWallDataSource : IWallDataSource
    {
        public const string IndexFile = "index.json";
        public const string HeaderFile = "index.header.json";
        public const string RuntimeFormat = "wall-runtime";
        public const int RuntimeVersion = 1;

        public IEnumerator Load(string wall, Action<WallConfigData> onLoaded)
        {
            string header = null;
            yield return WallConfigLoader.LoadText(wall + "/" + HeaderFile, text => header = text);
            string refusal = HeaderRefusal(header);
            if (refusal != null)
            {
                Debug.LogError("[WallData] " + wall + ": " + refusal);
                onLoaded?.Invoke(null);
                yield break;
            }
            yield return WallConfigLoader.LoadFromStreamingAssets(wall + "/" + IndexFile, onLoaded);
        }

        // - a wall without the document has no baked file: null, never an error
        public IEnumerator LoadText(string wall, string file, Action<string> onLoaded) =>
            WallConfigLoader.LoadText(wall + "/" + file, onLoaded, logMissing: false);

        // - the bake's list beside the folder (WallDataSources.ItemsListOf); none = no items
        public IEnumerator LoadItemIds(string wall, string folder, Action<List<string>> onLoaded) =>
            WallConfigLoader.LoadText(wall + "/" + WallDataSources.ItemsListOf(folder), text => onLoaded?.Invoke(WallDataSources.ItemIds(text)), logMissing: false);

        // Why a baked header is refused (missing, another format, a runtime version this code does not know), or null when it is fine
        public static string HeaderRefusal(string headerText)
        {
            if (string.IsNullOrWhiteSpace(headerText)) return "the baked data has no " + HeaderFile + " (bake the wall data)";
            JsonObject header;
            try { header = JsonTree.Parse(headerText) as JsonObject; }
            catch (FormatException) { return HeaderFile + " is not JSON"; }
            if ((header?.Get("format") as JsonString)?.Value != RuntimeFormat) return HeaderFile + " is not a " + RuntimeFormat + " header";
            var version = header.Get("version") as JsonNumber;
            if (version == null || version.Value != RuntimeVersion)
                return "the baked data is runtime version " + (version?.Text ?? "?") + "; this app reads version " + RuntimeVersion;
            return null;
        }
    }
}
