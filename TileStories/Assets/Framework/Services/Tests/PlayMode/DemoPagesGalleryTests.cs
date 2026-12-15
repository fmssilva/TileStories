// U-AT5: the four demo pages open in the four looks, over the camera and plain.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class DemoPagesGalleryTests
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
            ComponentGalleryStudy.Plain = false;
            ComponentGalleryStudy.Current = null;
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterDemoPagesGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static readonly (ComponentGalleryHarness.Page page, string[] parts)[] Pages =
        {
            (ComponentGalleryHarness.Page.DemoGallery, new[] { "demo-dock", "demo-filters", "demo-filter-subrow", "demo-field", "demo-hint", "demo-navbar" }),
            (ComponentGalleryHarness.Page.DemoItem, new[] { "demo-item-panel", "demo-action-onWall", "demo-item-text", "demo-item-chevron", "demo-item-row", "demo-itembar" }),
            (ComponentGalleryHarness.Page.DemoGuide, new[] { "demo-guide-panel", "demo-chips", "demo-navbar" }),
            (ComponentGalleryHarness.Page.DemoSettings, new[] { "demo-settings-panel", "demo-settings-sub", "demo-slider", "demo-subrow" }),
        };

        [UnityTest]
        public IEnumerator DemoPages_OpenInEveryLook_OverTheCameraAndPlain()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (bool plain in new[] { false, true })
            foreach (var (page, parts) in Pages)
            {
                ComponentGalleryStudy.Plain = plain;
                _harness.Show(page, -1);
                for (int f = 0; f < 4; f++) yield return null;
                var columns = root.Query(className: "cg-col").ToList();
                Assert.AreEqual(ComponentGalleryHarness.Looks.Length, columns.Count, page + ": one column per look");
                foreach (var col in columns)
                {
                    string where = page + (plain ? " plain " : " camera ") + string.Join(" ", col.GetClasses());
                    Assert.IsNotNull(col.Q(className: ComponentGalleryDemoPages.Block), where + ": the stage");
                    Assert.AreEqual(!plain, col.Q(className: "cg-pic") != null, where + ": the camera ground only over the camera");
                    Assert.IsTrue(col.Q("demo-topbar") != null, where + ": the top bar");
                    foreach (string part in parts)
                    {
                        var e = col.Q(part);
                        Assert.IsNotNull(e, where + ": " + part);
                        Assert.Greater(e.layout.height, 0f, where + ": " + part + " laid out");
                    }
                }
            }
        }
    }
}
