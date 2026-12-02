using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for App > 1.2 Design system (app/design.json).
    // Live Play Mode updates for App > 1.2 Design system (app/design.json): the start style, the knobs' cells, Reduce Motion's
    // transition, bright light and the UI cues reach the running app through AppDesignHost, as a wall load applies them.
    public class LivePlayModeDesignApplier : ILivePlayModeApplier
    {
        public string Name => "design system";
        public int Order => 130;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { WallDataFileMap.AppDesignFamily };

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(config.app_design ?? new Services.AppDesignSettings(), false);

        public void Apply(WallSession session, WallConfigData configCopy) => AppDesignHost.Apply(configCopy.app_design);
    }
}
