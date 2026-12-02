using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for the dev-only search & filter demo: any change (switch, markers per category,
    // test cases, labels, distance, spacing, Run LOD) rebuilds the demo on its stage (WallDemoHost.Of(WallSession).ApplySearchDemo).
    public class LivePlayModeSearchDemoApplier : ILivePlayModeApplier
    {
        public string Name => "search demo";
        public int Order => 110;
        // The wall documents this domain reads (WallDataFileMap families; "dev" = the developer switches)
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { "dev" };

        // Every search_demo field, nothing else
        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(config.search_demo, false);

        // Hand the running wall its own copy so it can never mutate the authoring config
        public void Apply(WallSession session, WallConfigData configCopy) => WallDemoHost.Of(session).ApplySearchDemo(configCopy.search_demo);
    }
}
