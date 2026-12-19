// Live Play Mode push of app/world.json and world.json to the running wall's WorldLayer
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    public class LivePlayModeWorldApplier : ILivePlayModeApplier
    {
        public string Name => "world";
        public int Order => 190;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { WallRegistrations.World.Id, WallRegistrations.AppWorld.Id };

        private static WorldDocument WallRecord => LivePlayModeConfigPush.Records?.Record(WallRegistrations.World) ?? new WorldDocument();
        private static AppWorldDocument AppRecord => LivePlayModeConfigPush.Records?.Record(WallRegistrations.AppWorld) ?? new AppWorldDocument();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(WallRecord, false) + JsonUtility.ToJson(AppRecord, false);

        public void Apply(WallSession session, WallConfigData configCopy) =>
            WorldLayer.Of(session).Use(JsonUtility.FromJson<WorldDocument>(JsonUtility.ToJson(WallRecord)), JsonUtility.FromJson<AppWorldDocument>(JsonUtility.ToJson(AppRecord)));
    }
}
