using System.Collections.Generic;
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
    // Before every player build: each wall whose scene is in the build is baked into StreamingAssets/<Wall>/, every family.
    // The one bake step (WallDataBaker; the output is git-ignored), automatic, with no menu. A wall's folder left by an earlier
    // build and not in this one is removed first, so no stale copy ships. A validator error cancels the build with the findings by
    // name; warnings are logged (a missing credit or licence will be one: it never blocks). The Editor's Play Mode reads Data/ and
    // needs no bake.
    public class WallDataBakeStep : IPreprocessBuildWithReport
    {
        // Addressables' own output under StreamingAssets: never a wall's folder
        public const string AddressablesFolder = "aa";

        // - before DevFeatureBuildCheck (1), which reads the baked copies
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path.Replace('\\', '/')).ToList();
            BakeWalls(wall => scenes.Any(s => s.StartsWith(FrameworkPaths.Apps + "/" + wall + "/")));
        }

        // Bake every wall with a Data/wall.json that the filter takes, after removing the other walls' baked folders; throws
        // BuildFailedException on the first refused wall
        public static int BakeWalls(System.Func<string, bool> include)
        {
            if (!Directory.Exists(FrameworkPaths.Apps)) return 0;
            var walls = Directory.GetDirectories(FrameworkPaths.Apps).Select(Path.GetFileName)
                .Where(wall => File.Exists(Path.Combine(AuthoringWallDataSource.DataFolderOf(wall), WallDataFileMap.WallFile)) && include(wall)).ToList();
            RemoveStaleWalls(FrameworkPaths.StreamingAssets, walls);
            foreach (string wall in walls)
                BakeWall(AuthoringWallDataSource.DataFolderOf(wall), wall, FrameworkPaths.StreamingAssets + "/" + wall);
            return walls.Count;
        }

        // Remove every folder of the baked root that is not one of this build's walls (and its .meta); Addressables' folder stays.
        // Returns the folder names removed.
        public static List<string> RemoveStaleWalls(string bakedRoot, ICollection<string> wallsInBuild)
        {
            var removed = new List<string>();
            if (!Directory.Exists(bakedRoot)) return removed;
            foreach (string folder in Directory.GetDirectories(bakedRoot))
            {
                string name = Path.GetFileName(folder);
                if (name == AddressablesFolder || wallsInBuild.Contains(name)) continue;
                Directory.Delete(folder, true);
                if (File.Exists(folder + ".meta")) File.Delete(folder + ".meta");
                removed.Add(name);
            }
            return removed;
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
