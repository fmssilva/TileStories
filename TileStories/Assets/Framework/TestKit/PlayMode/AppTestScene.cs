// A test leaves a wall scene: the scene and screens host go.
// The host outlives scenes on purpose in the app (AppLaunchHost); a test run leaves none behind (FixtureLeakGuard),
// or its tab bar and ground cover the next fixture's own pages.
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TileStories.AppShell;
using TileStories.Wall;

namespace TileStories.Tests
{
    public static class AppTestScene
    {
        public static IEnumerator Leave(string scenePath, string afterName)
        {
            SelectionEventBus.ResetState();
            var scene = SceneManager.GetSceneByPath(scenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene(afterName));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
            DropTheApp();
            yield return null;
        }

        public static void DropTheApp()
        {
            var host = AppLaunchHost.Host;
            if (host != null) Object.Destroy(host.gameObject);
            AppLaunchHost.Boot();
        }
    }
}
