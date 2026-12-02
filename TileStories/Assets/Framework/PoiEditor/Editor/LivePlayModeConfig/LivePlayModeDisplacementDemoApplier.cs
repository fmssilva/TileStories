using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for the dev-only displacement demo: any change (switch, group size, spread,
    // distance, labels, reference copies, Run LOD) rebuilds the demo on its stage
    // (WallDemoHost.Of(WallSession).ApplyDisplacementDemo).
    public class LivePlayModeDisplacementDemoApplier : ILivePlayModeApplier
    {
        public string Name => "displacement demo";
        public int Order => 90;
        // The wall documents this domain reads (WallDataFileMap families; "dev" = the developer switches)
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { "dev" };

        // Every displacement_demo field, nothing else
        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(config.displacement_demo, false);

        // Hand the running wall its own copy so it can never mutate the authoring config
        public void Apply(WallSession session, WallConfigData configCopy)
        {
            WallDemoHost.Of(session).ApplyDisplacementDemo(configCopy.displacement_demo);
        }
    }
}
