// Live Play Mode push of world.json to the running wall's WorldLayer
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for Marker Config > 2.5 In the world (world.json, the world container's general rules): the running wall's
    // WorldLayer takes a private copy and every panel resolves its class over it the next frame (the band's margin, the default turn cap,
    // under an open control). The clients' own cells reach their panels through their own domains (each panel asks its cell each frame).
    public class LivePlayModeWorldApplier : ILivePlayModeApplier
    {
        public string Name => "world";
        public int Order => 190;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { WallRegistrations.World.Id };

        private static WorldDocument Record => LivePlayModeConfigPush.Records?.Record(WallRegistrations.World) ?? new WorldDocument();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(Record, false);

        public void Apply(WallSession session, WallConfigData configCopy) =>
            WorldLayer.Of(session).Use(JsonUtility.FromJson<WorldDocument>(JsonUtility.ToJson(Record)));
    }
}
