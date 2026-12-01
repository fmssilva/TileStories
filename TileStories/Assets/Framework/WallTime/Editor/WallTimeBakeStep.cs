using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // Before every player build: each wall's authored Data/time.json is baked into StreamingAssets/<Wall>/time.json (compact, git-ignored),
    // the copy WallTimeHost reads on a device. The Editor's Play Mode reads the authored file and needs no bake. A time.json that no longer
    // parses stops the build with its name. The first piece of the wall data bake (`_6.3_M1_Data_Kit/runtime_bake.md`); index.json joins
    // it when the Editor works on the data files.
    public class WallTimeBakeStep : IPreprocessBuildWithReport
    {
        public int callbackOrder => 2;

        public void OnPreprocessBuild(BuildReport report) => BakeAll();

        [MenuItem("TileStories/Data/Bake wall time")]
        private static void BakeFromMenu()
        {
            int baked = BakeAll();
            AssetDatabase.Refresh();
            Debug.Log("[WallTime] baked " + baked + " wall time file(s) into StreamingAssets");
        }

        // Bake every wall that has a time.json; returns how many
        public static int BakeAll()
        {
            int baked = 0;
            if (!Directory.Exists(FrameworkPaths.Apps)) return 0;
            foreach (string wall in Directory.GetDirectories(FrameworkPaths.Apps))
            {
                string source = Path.Combine(wall, "Data", WallTimeHost.TimeFileName);
                if (!File.Exists(source)) continue;
                string target = Path.Combine(FrameworkPaths.StreamingAssets, Path.GetFileName(wall), WallTimeHost.TimeFileName);
                Bake(source, target);
                baked++;
            }
            return baked;
        }

        // One file: parsed by the record (so a broken file fails here, not on the phone) and written compact
        public static void Bake(string source, string target)
        {
            string text = File.ReadAllText(source);
            var definition = JsonUtility.FromJson<WallTimeDefinition>(text);
            if (definition == null || definition.axes == null)
                throw new BuildFailedException("[WallTime] " + source + " is not a wall time file");
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.WriteAllText(target, JsonTree.Parse(text).ToCompact(), new System.Text.UTF8Encoding(false));
        }
    }
}
