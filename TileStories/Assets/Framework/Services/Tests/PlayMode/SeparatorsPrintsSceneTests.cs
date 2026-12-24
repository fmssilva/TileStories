// The Separators demo page printed: five TsDivider levels, four looks, motion.
// At rest (whole), the motion strips (the scroll's progress at 0 and 0.5) and under Reduce Motion (whole at 0), over the normal wall,
// and at rest over the interior wall; every row's line drawn. Writes TestEvidence/rounds/U-KIT-SEP-1/levels/.
using System.Collections;
using System.IO;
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
    public class SeparatorsPrintsSceneTests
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
            if (_harness != null) _harness.AfterBuild = null;
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterSeparatorsTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static readonly (string state, float progress, bool reduced)[] States =
            { ("rest", 1f, false), ("p0", 0f, false), ("p50", 0.5f, false), ("reduced", 0f, true) };

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TheFiveLevels_FourLooks_MotionStrips_Reduced()
        {
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-KIT-SEP-1", "levels");
            Directory.CreateDirectory(to);
            int lines = 0;
            foreach (var (state, progress, reduced) in States)
            {
                var pages = state == "rest"
                    ? new[] { ComponentGalleryHarness.Page.DemoSeparators, ComponentGalleryHarness.Page.DemoSeparatorsDark }
                    : new[] { ComponentGalleryHarness.Page.DemoSeparators };
                _harness.AfterBuild = root =>
                {
                    foreach (var d in root.Query<TsDivider>().ToList())
                    {
                        d.EnableInClassList(UiMotion.ReducedClass, reduced);
                        d.Stop();
                        d.Progress = progress;
                        lines++;
                        if (reduced) Assert.AreEqual(1f, d.Progress, d.name + ": Reduce Motion: whole");
                    }
                };
                yield return _harness.Capture(pages, null, null, new[] { "phone" });
                foreach (var p in pages)
                    foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                    {
                        string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                        File.Copy(Path.Combine(from, stem + ".png"), Path.Combine(to, stem + "_" + state + ".png"), true);
                    }
            }
            _harness.AfterBuild = null;
            Assert.GreaterOrEqual(lines, ComponentGallerySeparators.Rows.Length * 2 * 4 * 5, "every row's two lines in every look and print");
        }

        [UnityTest]
        public IEnumerator EveryLevel_IsDrawn_InEveryLook_OnTheGlassAndTheOpenGround()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                _harness.Show(ComponentGalleryHarness.Page.DemoSeparators, look);
                for (int f = 0; f < 6; f++) yield return null;
                foreach (var d in root.Query<TsDivider>().ToList()) d.Progress = 1f;
                for (int f = 0; f < 3; f++) yield return null;
                string where = string.Join(" ", ComponentGalleryHarness.Looks[look]);
                foreach (var row in ComponentGallerySeparators.Rows)
                    foreach (bool open in new[] { false, true })
                    {
                        var d = root.Q<TsDivider>(ComponentGallerySeparators.NameOf(row.name, open));
                        Assert.IsNotNull(d, where + ": " + row.name);
                        Assert.AreEqual(row.form, d.Form, where + ": " + row.name);
                        Assert.Greater(d.layout.width, 100f, where + ": " + row.name + " spans its sheet");
                        if (row.form != TsDivider.Track) Assert.Greater(d.Drawn, 100f, where + ": " + row.name + " draws across");
                        else Assert.Greater(d.layout.height, 0f, where + ": the base line has its width");
                    }
            }
        }
    }
}
