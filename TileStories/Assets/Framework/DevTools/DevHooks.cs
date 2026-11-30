using UnityEngine;
using TileStories.Card;
using TileStories.Wall;

namespace TileStories.DevTools
{
    // Where the developer-only features plug into the runtime's dev hooks (Editor and development builds only: this file compiles into
    // TileStories.DevTools, whose define constraint leaves it out of a release build). Each hook is owned by the runtime domain it extends
    // and names no demo: the wall's demo stages and preview grids (WallSession.DemoStagesFactory -> WallDemoHost) and the demo card
    // (PoiCardHost.DemoFactory -> CardDemoOpener). Registered before the first scene loads, and again in the Editor at every script reload,
    // so Play Mode and Edit Mode tests see the same hooks; setting them twice is harmless.
    public static class DevHooks
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            WallSession.DemoStagesFactory = WallDemoHost.AttachTo;
            PoiCardHost.DemoFactory = () => new CardDemoOpener();
        }

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        private static void RegisterInEditor() => Register();
#endif
    }
}
