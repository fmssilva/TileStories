// U-CL K10 prints: every gallery page over the camera, then the four demo pages plain, phone, 4 looks.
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
    public class K10PrintsTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterK10PrintsTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static readonly ComponentGalleryHarness.Page[] Demo =
        {
            ComponentGalleryHarness.Page.DemoGallery, ComponentGalleryHarness.Page.DemoItem,
            ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.DemoSettings,
        };

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K10Pages()
        {
            string written = null;
            var pages = (ComponentGalleryHarness.Page[])System.Enum.GetValues(typeof(ComponentGalleryHarness.Page));
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            string folder = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            _harness.Study.Plain = true;
            string plain = null;
            yield return _harness.Capture(Demo, w => plain = w, null, new[] { "phone" });
            foreach (string f in plain.Split(' '))
                if (f.Length > 0) File.Copy(Path.Combine(folder, f), Path.Combine(folder, "plain_" + f), true);
            _harness.Study.Plain = false;
            yield return _harness.Capture(Demo, w => { }, null, new[] { "phone" });
            Debug.Log("[U-CL K10] " + written + " | plain: " + plain);
        }
    }
}
