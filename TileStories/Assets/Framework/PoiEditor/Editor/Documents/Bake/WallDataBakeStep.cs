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
    // Before every player build: bakes each wall of the build into StreamingAssets/<Wall>/, every family.
    // A wall is in the build when its scene is.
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

        // What one build step does: the walls it bakes (every family of each) and the baked folders it removes first
        public sealed class BakePlan
        {
            public List<string> Bake;
            public List<string> Remove;
        }

        // Plan the step over folder names: bake each wall with data that the build's filter takes; remove every baked folder that
        // is not one of those walls, Addressables' own excepted. A wall the filter refuses is never baked, no family of it.
        public static BakePlan Plan(IEnumerable<string> wallsWithData, System.Func<string, bool> include, IEnumerable<string> bakedFolders)
        {
            var bake = wallsWithData.Where(include).ToList();
            return new BakePlan { Bake = bake, Remove = bakedFolders.Where(f => f != AddressablesFolder && !bake.Contains(f)).ToList() };
        }

        // Bake every wall with a Data/wall.json that the filter takes, after removing the other walls' baked folders; throws
        // BuildFailedException on the first refused wall
        public static int BakeWalls(System.Func<string, bool> include)
        {
            if (!Directory.Exists(FrameworkPaths.Apps)) return 0;
            var withData = Directory.GetDirectories(FrameworkPaths.Apps).Select(Path.GetFileName)
                .Where(wall => File.Exists(Path.Combine(AuthoringWallDataSource.DataFolderOf(wall), WallDataFileMap.WallFile)));
            var plan = Plan(withData, include, BakedFolders(FrameworkPaths.StreamingAssets));
            Remove(FrameworkPaths.StreamingAssets, plan.Remove);
            foreach (string wall in plan.Bake)
                BakeWall(AuthoringWallDataSource.DataFolderOf(wall), wall, FrameworkPaths.StreamingAssets + "/" + wall);
            return plan.Bake.Count;
        }

        // Remove every folder of the baked root that is not one of this build's walls (and its .meta); Addressables' folder stays.
        // Returns the folder names removed.
        public static List<string> RemoveStaleWalls(string bakedRoot, ICollection<string> wallsInBuild)
        {
            var stale = Plan(wallsInBuild, _ => true, BakedFolders(bakedRoot)).Remove;
            Remove(bakedRoot, stale);
            return stale;
        }

        // The folder names under the baked root (none when it is missing)
        private static IEnumerable<string> BakedFolders(string bakedRoot) =>
            Directory.Exists(bakedRoot) ? Directory.GetDirectories(bakedRoot).Select(Path.GetFileName).ToList() : new List<string>();

        // Delete the named folders of the baked root, each with its .meta
        private static void Remove(string bakedRoot, IEnumerable<string> folders)
        {
            foreach (string name in folders)
            {
                string folder = Path.Combine(bakedRoot, name);
                Directory.Delete(folder, true);
                if (File.Exists(folder + ".meta")) File.Delete(folder + ".meta");
            }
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
