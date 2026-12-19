// U-CL KIT-U3: the App tab's demo screen at level 3 over the three walls, the disc states page and the controls page -- their prints.
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class ElementsLevelSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private static readonly ComponentGalleryHarness.Page[] Pages =
        {
            ComponentGalleryHarness.Page.DemoLevel3, ComponentGalleryHarness.Page.DemoLevel3Sun, ComponentGalleryHarness.Page.DemoLevel3Dark,
            ComponentGalleryHarness.Page.DemoDiscStates, ComponentGalleryHarness.Page.DemoV12Controls,
        };
        private ComponentGalleryHarness _harness;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            for (int i = 0; i < 60 && _harness == null; i++)
            {
                _harness = Object.FindFirstObjectByType<ComponentGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds ComponentGalleryHarness");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterElementsLevelTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Level3_FourLooks_ThreeWalls()
        {
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-KIT-U3", "unity");
            Directory.CreateDirectory(to);
            _harness.WriteRects = true;
            try { yield return _harness.Capture(Pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
            int n = 0;
            foreach (var p in Pages)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                    foreach (string ext in new[] { ".png", ".json" }) File.Copy(Path.Combine(from, stem + ext), Path.Combine(to, stem + ext), true);
                    n++;
                }
            Assert.AreEqual(20, n, "five pages in the four looks");
        }
    }
}
