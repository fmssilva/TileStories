using System.IO;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The LivingRoom's device copy for EditMode tests: Apps/LivingRoom/Data baked by the real WallDataBaker into a temp folder and read
    // back the way a device reads it (JsonUtility over index.json). It replaces the old StreamingAssets config.json in the tests that
    // checked "the copy the player reads agrees with what the Editor authored". Baked once per domain load.
    internal static class BakedWall
    {
        private static string _index;

        // The baked index.json text
        public static string IndexText()
        {
            if (_index != null) return _index;
            string folder = Path.Combine(Path.GetFullPath("Temp"), "__BakedWall");
            var result = WallDataBaker.Bake(TestPaths.WallData, TestPaths.Wall, folder);
            Assert.IsFalse(result.Refused, "the LivingRoom bakes: " + string.Join(" | ", WallDataValidator.Errors(result.Findings)));
            return _index = File.ReadAllText(result.IndexPath);
        }

        // The baked wall, as a device loads it
        public static WallConfigData Load() => JsonUtility.FromJson<WallConfigData>(IndexText());

        // The authored wall as the bake must give it: switches at their defaults, author-only fields reset
        public static WallConfigData AuthoredAsBaked() => JsonUtility.FromJson<WallConfigData>(WallDataBaker.IndexText(TestWall.LoadWithoutSwitches()));
    }
}
