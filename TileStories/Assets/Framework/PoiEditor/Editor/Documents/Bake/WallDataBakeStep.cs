using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Before every player build (first of the build steps): each wall whose scene is in the build is baked into StreamingAssets/<Wall>/
    // (WallDataBaker; git-ignored). A validator error cancels the build with the findings by name; warnings are logged (a missing
    // credit or licence will be one: it never blocks). The Editor's Play Mode reads Data/ and needs no bake. Menu: bake on demand.
    public class WallDataBakeStep : IPreprocessBuildWithReport
    {
        // - before DevFeatureBuildCheck (1), which reads the baked copies, and the wall time bake (2)
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path.Replace('\\', '/')).ToList();
            BakeWalls(wall => scenes.Any(s => s.StartsWith(FrameworkPaths.Apps + "/" + wall + "/")));
        }

        [MenuItem("TileStories/Data/Bake wall data")]
        private static void BakeFromMenu()
        {
            int baked = BakeWalls(_ => true);
            AssetDatabase.Refresh();
            Debug.Log("[WallData] baked " + baked + " wall(s) into StreamingAssets");
        }

        // Bake every wall with a Data/wall.json that the filter takes; throws BuildFailedException on the first refused wall
        public static int BakeWalls(System.Func<string, bool> include)
        {
            int baked = 0;
            if (!Directory.Exists(FrameworkPaths.Apps)) return 0;
            foreach (string folder in Directory.GetDirectories(FrameworkPaths.Apps))
            {
                string wall = Path.GetFileName(folder);
                string data = AuthoringWallDataSource.DataFolderOf(wall);
                if (!File.Exists(Path.Combine(data, WallDataFileMap.WallFile)) || !include(wall)) continue;
                BakeWall(data, wall, FrameworkPaths.StreamingAssets + "/" + wall);
                baked++;
            }
            return baked;
        }

        // Bake one wall; warnings are logged, an error throws BuildFailedException with the findings by name (the build stops)
        public static WallDataBaker.Result BakeWall(string dataFolder, string wall, string outFolder)
        {
            var result = WallDataBaker.Bake(dataFolder, wall, outFolder);
            foreach (var warning in result.Findings.Where(f => !f.IsError)) Debug.LogWarning("[WallData] " + wall + ": " + warning);
            if (result.Refused)
                throw new BuildFailedException("[WallData] " + wall + "'s data was not baked: "
                    + string.Join(" | ", WallDataValidator.Errors(result.Findings)));
            return result;
        }
    }
}
