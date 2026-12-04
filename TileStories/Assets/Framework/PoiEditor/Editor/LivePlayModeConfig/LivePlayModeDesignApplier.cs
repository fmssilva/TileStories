using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for App > 1.2 Design system (app/design.json).
    // The start style, the knobs' cells, Reduce Motion's transition, bright light and the UI cues reach the running app through
    // AppDesignHost, as a wall load applies them. The record is no part of the config: it is read from the documents the push carries
    // (LivePlayModeConfigPush.Records); a push without them applies the framework's defaults.
    public class LivePlayModeDesignApplier : ILivePlayModeApplier
    {
        public string Name => "design system";
        public int Order => 130;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { AppShellRegistrations.Design.Id };

        private static AppDesignSettings Record => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Design) ?? new AppDesignSettings();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(Record, false);

        // A private copy: the running app never holds the record the Editor edits
        public void Apply(WallSession session, WallConfigData configCopy) =>
            AppDesignHost.Apply(JsonUtility.FromJson<AppDesignSettings>(JsonUtility.ToJson(Record)));
    }
}
