using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;
using UnityEditor;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // Hands the PlayMode tests the live push's appliers (LiveConfigRestore.Apply) after each domain load.
    // Hands the PlayMode tests the live push's appliers (LiveConfigRestore.Apply), after every domain load: a scene fixture that keeps
    // its wall between tests puts the running config back through them. Each applier's own fingerprint decides: a domain whose settings
    // equal the snapshot's is left alone, exactly as LivePlayModeConfigDispatcher skips it.
    [InitializeOnLoad]
    public static class LiveConfigRestoreHook
    {
        private static readonly List<ILivePlayModeApplier> Appliers =
            LivePlayModeConfigPush.Ordered(LivePlayModeConfigPush.Discoverable(TypeCache.GetTypesDerivedFrom<ILivePlayModeApplier>())
                .Select(t => (ILivePlayModeApplier)System.Activator.CreateInstance(t)));

        static LiveConfigRestoreHook() => LiveConfigRestore.Apply = Restore;

        // Re-apply, in Order, each domain whose fingerprint on the running config differs from the snapshot's; their names
        private static List<string> Restore(WallSession session, WallConfigData snapshot)
        {
            var applied = new List<string>();
            foreach (var applier in Appliers)
            {
                if (applier.Fingerprint(session.Config) == applier.Fingerprint(snapshot)) continue;
                applier.Apply(session, JsonUtility.FromJson<WallConfigData>(JsonUtility.ToJson(snapshot)));
                applied.Add(applier.Name);
            }
            return applied;
        }
    }
}
