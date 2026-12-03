using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for App > 1.3 Screens (app/screens.json).
    // Start's settings (Show Start, the hold, Loading lines, its picture) reach the running app through AppLaunchHost, which
    // plays the launch again so the change shows at once. The record is no part of the config: it is read from the documents the
    // push carries (LivePlayModeConfigPush.Records). A push whose record equals what the app already holds does nothing (the
    // first push of a Play Mode run reaches every domain: it must not bring Start back).
    public class LivePlayModeScreensApplier : ILivePlayModeApplier
    {
        public string Name => "screens";
        public int Order => 150;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { AppShellRegistrations.Screens.Id };

        private static AppScreensSettings Record => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Screens) ?? new AppScreensSettings();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(Record, false);

        // Whether a pushed record differs from the one the app holds
        public static bool Differs(AppScreensSettings pushed, AppScreensSettings held) => JsonUtility.ToJson(pushed) != JsonUtility.ToJson(held);

        // A private copy: the running app never holds the record the Editor edits
        public void Apply(WallSession session, WallConfigData configCopy)
        {
            if (Differs(Record, AppLaunchHost.Settings)) AppLaunchHost.UseSettings(JsonUtility.FromJson<AppScreensSettings>(JsonUtility.ToJson(Record)));
        }
    }
}
