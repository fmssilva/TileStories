using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The one-time split of a wall's old config.json into its data files (`_6.3_M1_Data_Kit` step 4): Apps/<Wall>/Data/ written by
    // WallDataFiles.Split and the canonical writer, files the split no longer writes removed. The developer switches are not wall
    // data and are not written. Run once per wall; deleted with config.json when the Editor works on the data files.
    public static class LegacyConfigImport
    {
        [MenuItem("TileStories/Data/Split config.json")]
        private static void SplitDefaultWall()
        {
            var written = Run(EditorPaths.DefaultWallConfig, EditorPaths.DefaultWallData);
            AssetDatabase.Refresh();
            Debug.Log("[WallData] Split " + EditorPaths.DefaultWall + "'s config.json into " + written.Count + " files under " + EditorPaths.DefaultWallData);
        }

        // Read configPath and write its data files into dataFolder; returns the files written, by path under the folder
        public static IReadOnlyList<string> Run(string configPath, string dataFolder)
        {
            var config = JsonUtility.FromJson<WallConfigData>(File.ReadAllText(configPath));
            Debug.Assert(config != null && config.pois != null && config.pois.Count > 0, "[WallData] the config to split has no places");
            var texts = CanonicalJsonWriter.Texts(WallDataFiles.Split(config));
            WriteTree(dataFolder, texts);
            return texts.Keys.ToList();
        }

        // Write every text (UTF-8 without a BOM, as given) and delete the .json files under folder that texts no longer holds
        public static void WriteTree(string folder, IReadOnlyDictionary<string, string> texts)
        {
            var encoding = new UTF8Encoding(false);
            foreach (var file in texts)
            {
                string path = Path.Combine(folder, file.Key);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                if (File.Exists(path) && File.ReadAllText(path, encoding) == file.Value) continue;
                File.WriteAllText(path, file.Value, encoding);
            }
            if (!Directory.Exists(folder)) return;
            foreach (string path in Directory.GetFiles(folder, "*.json", SearchOption.AllDirectories))
            {
                string relative = path.Substring(folder.Length + 1).Replace('\\', '/');
                if (texts.ContainsKey(relative)) continue;
                File.Delete(path);
                if (File.Exists(path + ".meta")) File.Delete(path + ".meta");
            }
        }
    }
}
