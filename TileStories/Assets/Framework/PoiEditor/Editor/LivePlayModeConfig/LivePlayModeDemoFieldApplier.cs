using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for the dev-only LOD demo field: any change (switch, counts, box, clump,
    // labels, Reshuffle) rebuilds the field in front of the current camera (WallDemoHost.Of(WallSession).ApplyDemoField).
    public class LivePlayModeDemoFieldApplier : ILivePlayModeApplier
    {
        public string Name => "demo field";
        public int Order => 70;
        // The wall documents this domain reads (WallDataFileMap families; "dev" = the developer switches)
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { "dev" };

        // Every demo_field field, nothing else
        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(config.demo_field, false);

        // Hand the running wall its own copy so it can never mutate the authoring config
        public void Apply(WallSession session, WallConfigData configCopy)
        {
            WallDemoHost.Of(session).ApplyDemoField(configCopy.demo_field);
        }
    }
}
