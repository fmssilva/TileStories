// The Icons page: every function, bold only on chosen, its prints.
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
    public class IconsPageSceneTests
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterIconsPageSceneTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator TheIconsPage_ShowsEveryFunction_NormalAndBold_ItsPairAndItsLoop()
        {
            _harness.Show(ComponentGalleryHarness.Page.Icons, 0);
            for (int i = 0; i < 5; i++) yield return null;
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (var fn in TsIcons.All)
            {
                var row = root.Q(name: "fn-" + fn.Id);
                Assert.IsNotNull(row, fn.Id + ": a row");
                var icons = row.Query<TsIcon>().ToList();
                Assert.AreEqual((false, true), (icons[0].Bold, icons[1].Bold), fn.Id + ": normal, then bold");
                Assert.AreEqual(icons[0].Drawn, icons[1].Drawn, fn.Id + ": one drawing for both weights");
                Assert.Greater(icons[1].Stroke, icons[0].Stroke, fn.Id + ": the bold line is thicker");
                if (fn.Pair != IconPair.None) Assert.AreEqual(fn.PairDrawing, icons[2].Drawn, fn.Id + ": its pair");
                if (fn.Frames.HasValue) Assert.IsInstanceOf<TsAnimatedIcon>(icons[3], fn.Id + ": its loop");
                Assert.Greater(icons[0].worldBound.width, 0f, fn.Id + ": laid out");
            }
            var wall = root.Q(name: "fn-" + TsIcons.OnTheWall).Q<TsAnimatedIcon>();
            var seen = new System.Collections.Generic.HashSet<int>();
            for (float end = Time.realtimeSinceStartup + AnimatedIconRule.OnTheWall.Cycle * 2f; Time.realtimeSinceStartup < end && seen.Count < 2;)
            {
                seen.Add(wall.Frame);
                yield return null;
            }
            Assert.GreaterOrEqual(seen.Count, 2, "the loop moves");
            var disabledChosen = root.Q<TsIconButton>("disc-disabled-and-chosen");
            Assert.IsNotNull(disabledChosen, "the disc states hold disabled + chosen");
            Assert.IsFalse(disabledChosen.enabledSelf);
            Assert.IsTrue(root.Q<TsIconButton>("disc-chosen").Glyph.Bold && !root.Q<TsIconButton>("disc-normal").Glyph.Bold, "bold only on chosen");
            Assert.AreEqual(TsIcons.Symbols.Count, root.Q("symbols").Query<TsIcon>().ToList().Count, "every line symbol");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Icons_FourLooks()
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-ICONS-1", "unity");
            System.IO.Directory.CreateDirectory(to);
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Icons }, null, null, new[] { "phone" });
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            {
                string stem = "icons_" + style + "_" + mode + "_phone.png";
                System.IO.File.Copy(System.IO.Path.Combine(from, stem), System.IO.Path.Combine(to, stem), true);
            }
        }
    }
}
