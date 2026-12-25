// Live Play Mode updates for 1.2 Design system (design, icons, helpers).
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
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { AppShellRegistrations.Design.Id, AppShellRegistrations.Icons.Id, AppShellRegistrations.Helpers.Id };

        private static AppDesignSettings Record => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Design) ?? new AppDesignSettings();

        private static AppIconsSettings Icons => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Icons) ?? new AppIconsSettings();

        private static AppHelpersSettings HelperChoices => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Helpers) ?? new AppHelpersSettings();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(Record, false) + JsonUtility.ToJson(Icons, false) + JsonUtility.ToJson(HelperChoices, false);

        public void Apply(WallSession session, WallConfigData configCopy)
        {
            AppDesignHost.Apply(JsonUtility.FromJson<AppDesignSettings>(JsonUtility.ToJson(Record)));
            AppDesignHost.ApplyIcons(JsonUtility.FromJson<AppIconsSettings>(JsonUtility.ToJson(Icons)));
            AppDesignHost.ApplyHelpers(JsonUtility.FromJson<AppHelpersSettings>(JsonUtility.ToJson(HelperChoices)));
        }
    }
}
