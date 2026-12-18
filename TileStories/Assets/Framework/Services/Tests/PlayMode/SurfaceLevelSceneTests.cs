// U-CL KIT-U1: the App tab's demo screen at level 1 over the three walls -- its prints with rects, the glass blurred, the steps settled.
using System.Collections;
using System.IO;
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
    public class SurfaceLevelSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private static readonly ComponentGalleryHarness.Page[] Walls =
            { ComponentGalleryHarness.Page.DemoLevel1, ComponentGalleryHarness.Page.DemoLevel1Sun, ComponentGalleryHarness.Page.DemoLevel1Dark };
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterSurfaceLevelTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Level1_FourLooks_ThreeWalls()
        {
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-KIT-U1", "unity");
            Directory.CreateDirectory(to);
            _harness.WriteRects = true;
            try { yield return _harness.Capture(Walls, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
            int n = 0;
            foreach (var p in Walls)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                    foreach (string ext in new[] { ".png", ".json" }) File.Copy(Path.Combine(from, stem + ext), Path.Combine(to, stem + ext), true);
                    n++;
                }
            Assert.AreEqual(12, n, "three walls in the four looks");
        }

        [UnityTest]
        public IEnumerator Level1_StepsSettle_AndTheN1FacesPaintTheBlurredWall()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                _harness.Show(ComponentGalleryHarness.Page.DemoLevel1, look);
                for (int f = 0; f < 4; f++) yield return null;
                string where = ComponentGalleryHarness.Looks[look].style + " " + ComponentGalleryHarness.Looks[look].mode;
                var wall = root.Q<TsGlassSource>("wall");
                Assert.IsNotNull(wall, where + ": precondition: the wall is the glass source");
                Assert.IsNotNull(wall.BlurredFor(SurfaceRule.Blur), where + ": the wall blurred at the n1 blur");
                Assert.IsNotNull(wall.BlurredFor(SurfaceRule.TopBlur), where + ": and at the top band's blur");
                Assert.AreEqual(SurfaceStep.N1, TsSurface.StepOf(root.Q("panel")), where + ": the panel on the wall is n1");
                Assert.AreEqual(SurfaceStep.N2, TsSurface.StepOf(root.Q("filters")), where + ": the filters on n1 are n2");
                Assert.AreEqual(SurfaceStep.N3, TsSurface.StepOf(root.Q("day")), where + ": the day inside the sunk well is n3");
                Assert.AreEqual(SurfaceStep.N3, TsSurface.StepOf(root.Q("chosen")), where + ": the chosen segment inside the sunk segmented is n3");
                var panelVolume = root.Q("panel").Q<TsVolume>();
                Assert.IsTrue(panelVolume.PaintsGlass, where + ": the n1 panel paints the blurred wall");
                Assert.IsFalse(root.Q("filters").Q<TsVolume>().PaintsGlass, where + ": n2 is a face, no blur of its own");
                Assert.AreEqual(0f, root.Q("filters").resolvedStyle.backgroundColor.a, 0.001f, where + ": a level-1 face is its volume's, not the box's");
                var n2 = Color.clear;
                Assert.IsTrue(ThemeController.TryResolverFor(root.Q("filters"), out var theme) && theme.TryColour(SurfaceRule.N2Face, out n2),
                    where + ": precondition: the n2 token");
                var face = root.Q("filters").Q<TsVolume>().FaceColour;
                Assert.Less(Mathf.Abs(face.r - n2.r) + Mathf.Abs(face.g - n2.g) + Mathf.Abs(face.b - n2.b) + Mathf.Abs(face.a - n2.a), 0.02f, where + ": n2's face is its token");
            }
        }
    }
}
