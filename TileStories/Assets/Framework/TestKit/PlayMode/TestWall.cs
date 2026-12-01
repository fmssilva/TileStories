using System;
using System.Collections;
using System.IO;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Tests
{
    // PUBLIC: the wall every framework test stands on, the LivingRoom, read the way the Editor's Play Mode reads it: Apps/LivingRoom/Data
    // assembled (AuthoringWallDataSource). Its developer switches are pinned in LivingRoomDevSwitches.json (the values the old
    // config.json carried: the demo card's place, the demo field's counts, the effect preview's base place), so a test never reads the
    // developer's own Editor state. Each call is a fresh copy, free to change.
    public static class TestWall
    {
        public const string DeveloperSwitchesFile = TestPaths.TestKitPlayMode + "/LivingRoomDevSwitches.json";

        // The LivingRoom with its pinned developer switches
        public static WallConfigData Load() => AuthoringWallDataSource.LoadFolder(TestPaths.WallData, DeveloperSwitches());

        // The same, for a coroutine that used to wait on the StreamingAssets copy (it hands the wall over at once)
        public static IEnumerator LoadAsync(Action<WallConfigData> onLoaded)
        {
            onLoaded?.Invoke(Load());
            yield break;
        }

        // The LivingRoom with every developer switch at its default (what a device's baked copy holds)
        public static WallConfigData LoadWithoutSwitches() => AuthoringWallDataSource.LoadFolder(TestPaths.WallData);

        // The pinned switches, by model path
        public static JsonObject DeveloperSwitches() => (JsonObject)JsonTree.Parse(File.ReadAllText(DeveloperSwitchesFile));
    }
}
