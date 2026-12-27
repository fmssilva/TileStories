// The fixture leak guard: a planted leftover is named and cleared;
// a clean state names nothing,
// and a LivingRoom left through AppTestScene leaves nothing, the app's screens host included.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("TestKit")]
    public class FixtureLeakGuardTests
    {
        [Category("Core")]
        [UnityTest]
        public IEnumerator APlantedLeftover_IsNamedAndCleared()
        {
            var before = FixtureLeak.Roots().Select(r => r.GetInstanceID()).ToList();
            var kept = new GameObject("PlantedKeptDocument");
            Object.DontDestroyOnLoad(kept);
            kept.AddComponent<UIDocument>();
            var scene = SceneManager.CreateScene("PlantedLeakScene");
            var inScene = new GameObject("PlantedSceneObject");
            SceneManager.MoveGameObjectToScene(inScene, scene);
            try
            {
                var leaks = FixtureLeak.Find(before);
                var lines = leaks.Select(FixtureLeak.Line).ToList();
                CollectionAssert.AreEquivalent(new[] { "PlantedKeptDocument (kept alive, a UIDocument)", "PlantedSceneObject (scene PlantedLeakScene)" }, lines);
                FixtureLeak.Clear(leaks);
                yield return null;
                CollectionAssert.IsEmpty(FixtureLeak.Find(before), "cleared");
            }
            finally
            {
                if (kept != null) Object.Destroy(kept);
                if (inScene != null) Object.Destroy(inScene);
            }
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator ACleanState_NamesNothing()
        {
            var now = FixtureLeak.Roots().Select(r => r.GetInstanceID()).ToList();
            yield return null;
            CollectionAssert.IsEmpty(FixtureLeak.Find(now));
        }

        [UnityTest]
        public IEnumerator LeavingTheLivingRoom_LeavesNoAppScreens()
        {
            LogAssert.ignoreFailingMessages = true;
            var before = FixtureLeak.Roots().Select(r => r.GetInstanceID()).ToList();
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(TestPaths.WallScene, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the wall scene by path.");
#endif
            for (int i = 0; i < 300 && AppLaunchHost.Host == null; i++) yield return null;
            Assert.IsNotNull(AppLaunchHost.Host, "precondition: the wall made the app's screens host");
            yield return AppTestScene.Leave(TestPaths.WallScene, "AfterFixtureLeakGuardTests");
            yield return null;
            var left = FixtureLeak.Find(before);
            var lines = left.Select(FixtureLeak.Line).ToList();
            FixtureLeak.Clear(left);
            CollectionAssert.IsEmpty(lines, "left behind");
        }
    }
}
