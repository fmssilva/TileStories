using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Guide
{
    // The guide's actions in the app's action registry: Start the tour (scope Guide).
    public static class GuideActions
    {
        public const string Tour = "tour";

        public static void Register(ActionRegistry registry) =>
            registry.Register(new ActionDef(Tour, "Start the tour", "play", "guide_start", _ => StartTour(), scopes: new[] { ActionScope.Guide }));

        private static bool StartTour()
        {
            var host = GuideTourHost.Of(Object.FindFirstObjectByType<WallSession>());
            if (host == null) return false;
            host.StartTour();
            return true;
        }
    }
}
