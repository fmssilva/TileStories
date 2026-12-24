using UnityEngine;
using TileStories.Services;

namespace TileStories.Find
{
    // Find's actions in the app's one action registry: Open the search's map.
    public static class FindActions
    {
        public const string Map = "map";

        public static void Register(ActionRegistry registry) =>
            registry.Register(new ActionDef(Map, "Open the search's map", TsIcons.Map, "main_bar_map", _ => Toggle(),
                offers: _ => Host() != null && Host().Panels.MinimapButton, scopes: new[] { ActionScope.App }));

        private static SearchUIHost Host() => Object.FindFirstObjectByType<SearchUIHost>();

        private static bool Toggle()
        {
            var host = Host();
            if (host == null) return false;
            host.ToggleMinimap();
            return true;
        }
    }
}
