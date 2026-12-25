// The Celebration demo page (1.2.7) in the gallery: four looks, both walls.
// Every form is drawn in each look over both walls at its pinned moment, the still ones still, the stars part 0-3 lit as asked.
// Prints (Explicit): Page.Celebrations / CelebrationsDark x 4 looks -> TestEvidence/DesignSystem/celebrations*_phone.png.
using System.Collections;
using System.Linq;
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
    public class CelebratePrintsSceneTests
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
            Helpers.ResetStaticState();
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterCelebrateTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator EveryForm_IsDrawn_InEveryLook_OnBothWalls()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (var page in new[] { ComponentGalleryHarness.Page.Celebrations, ComponentGalleryHarness.Page.CelebrationsDark })
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    _harness.Show(page, look);
                    for (int f = 0; f < 8; f++) yield return null;
                    string where = page + " " + string.Join(" ", ComponentGalleryHarness.Looks[look]);
                    foreach (var form in ComponentGalleryCelebrations.Frames)
                    {
                        var layer = root.Q(form.Name)?.Query<CelebrateEffect.Layer>().ToList().SingleOrDefault();
                        Assert.IsNotNull(layer, where + " " + form.Name + ": its celebration");
                        Assert.AreEqual((form.Kind, form.Form, form.Still), (layer.Kind, layer.Form, layer.Still), where + " " + form.Name);
                        Assert.Greater(layer.Drawn.width * layer.Drawn.height, 0f, where + " " + form.Name + ": drawn");
                        Assert.LessOrEqual(layer.PiecesPeak, CelebrateRule.ParticleBudget, where + " " + form.Name + ": within the particle budget");
                        if (form.Still) Assert.AreEqual(0, layer.PiecesShown, where + " " + form.Name + ": still, no particles");
                        if (layer.Stars != null) Assert.AreEqual(form.Stars, layer.Stars.Count, where + " " + form.Name + ": the game's stars");
                    }
                    for (int n = 0; n <= CelebrateRule.MaxStars; n++)
                        Assert.AreEqual(n, root.Q<TsStars>("celebrate-stars-sheet-" + n).Lit, where + ": the stars sheet " + n);
                }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_BothWalls_FourLooks()
        {
            var pages = new[] { ComponentGalleryHarness.Page.Celebrations, ComponentGalleryHarness.Page.CelebrationsDark };
            string written = "";
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            Assert.AreEqual(8, written.Split(' ', System.StringSplitOptions.RemoveEmptyEntries).Length, "two walls x four looks: " + written);
        }
    }
}
