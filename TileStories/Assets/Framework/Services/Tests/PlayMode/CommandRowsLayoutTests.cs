// U-CL KIT-U4A (AT-276/226): the command rows on the components page -- two tiers, no divider, 132 high, each tier its token's height, in
// the four looks.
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
    public class CommandRowsLayoutTests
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterCommandRowsLayoutTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator TwoTiers_NoDivider_132High_InTheFourLooks()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                _harness.Show(ComponentGalleryHarness.Page.DemoComponents, look);
                for (int f = 0; f < 4; f++) yield return null;
                string where = ComponentGalleryHarness.Looks[look].style + " " + ComponentGalleryHarness.Looks[look].mode;
                var rows = root.Q<TsCommandRows>("commands");
                Assert.IsNotNull(rows, where + ": precondition: the command rows");
                Assert.IsTrue(ThemeController.TryResolverFor(rows, out var theme), where + ": precondition: the theme");
                Assert.IsTrue(theme.TryPixels("--ts-commands-well", out float well), where + ": precondition: the item tier's size");
                Assert.IsTrue(theme.TryPixels("--ts-commands-row2", out float row2), where + ": precondition: the common row's size");
                Assert.IsNull(rows.Q("rule"), where + ": no divider (AT-276)");
                Assert.AreEqual(132f, rows.layout.height, 1f, where + ": 132 high");
                Assert.AreEqual(well, rows.Item.layout.height, 0.5f, where + ": the item tier is --ts-commands-well");
                Assert.AreEqual(row2, rows.All.layout.height, 0.5f, where + ": the common row is --ts-commands-row2");
                Assert.AreEqual(SurfaceDepth.Sunk, TsSurface.DepthOf(rows.ItemFloor), where + ": the item tier is sunk (--ts-cmp-commands-item)");
            }
        }
    }
}
