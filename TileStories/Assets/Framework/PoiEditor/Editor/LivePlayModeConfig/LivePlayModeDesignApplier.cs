// Live Play Mode updates for App > 1.2 Design system (app/design.json, app/icons.json).
// They reach the running app through AppDesignHost, as a wall load applies them; the records come from the documents the push carries
// (LivePlayModeConfigPush.Records), a push without them applies the defaults; the running app gets a private copy, never the Editor's record.
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public class LivePlayModeDesignApplier : ILivePlayModeApplier
    {
        public string Name => "design system";
        public int Order => 130;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { AppShellRegistrations.Design.Id, AppShellRegistrations.Icons.Id };

        private static AppDesignSettings Record => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Design) ?? new AppDesignSettings();

        private static AppIconsSettings Icons => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Icons) ?? new AppIconsSettings();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(Record, false) + JsonUtility.ToJson(Icons, false);

        public void Apply(WallSession session, WallConfigData configCopy)
        {
            AppDesignHost.Apply(JsonUtility.FromJson<AppDesignSettings>(JsonUtility.ToJson(Record)));
            AppDesignHost.ApplyIcons(JsonUtility.FromJson<AppIconsSettings>(JsonUtility.ToJson(Icons)));
        }
    }
}
