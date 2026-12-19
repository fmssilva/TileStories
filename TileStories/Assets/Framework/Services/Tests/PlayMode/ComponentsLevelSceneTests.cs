// U-CL KIT-U4A: the App tab's demo screen at level 4 (the kit's bars and rows) over the three walls and the parts page -- their prints, and
// the screen opens over each wall with its bars built from the kit.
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
    public class ComponentsLevelSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private static readonly ComponentGalleryHarness.Page[] Pages =
        {
            ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Sun, ComponentGalleryHarness.Page.DemoLevel4Dark,
            ComponentGalleryHarness.Page.DemoComponents,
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterComponentsLevelTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator TheDemoScreen_OpensOverTheThreeWalls_WithTheKitsBarsAndRows()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (var page in new[] { ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Sun, ComponentGalleryHarness.Page.DemoLevel4Dark })
            {
                _harness.Show(page, 0);
                for (int f = 0; f < 4; f++) yield return null;
                var screen = root.Q("level4");
                Assert.IsNotNull(screen, page + ": the level-4 screen");
                Assert.IsNotNull(screen.Q<TsGlassSource>("wall"), page + ": over its wall");
                var top = screen.Q<TsTopBar>("topbar");
                Assert.IsNotNull(top, page + ": the kit's top bar");
                Assert.AreEqual(DisplayStyle.Flex, top.TopBand.resolvedStyle.display, page + ": on level 1's top band");
                Assert.IsNotNull(top.SearchRow, page + ": with its search row");
                Assert.IsNotNull(screen.Q<TsFilterPanel>("panel")?.Q<SubRowView>("rows"), page + ": the filters panel holds the kit sub-row");
                Assert.IsNotNull(screen.Q<TsNavBar>("navbar"), page + ": the kit's card bar");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Level4_FourLooks_ThreeWalls()
        {
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-KIT-U4A", "unity");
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
            Assert.AreEqual(16, n, "four pages in the four looks");
        }

        private static readonly System.Collections.Generic.Dictionary<string, ComponentGalleryHarness.Page[]> U4BGroups = new()
        {
            ["notice"] = new[] { ComponentGalleryHarness.Page.DemoMessages, ComponentGalleryHarness.Page.DemoV12Alerts },
            ["guide"] = new[] { ComponentGalleryHarness.Page.DemoV11Card, ComponentGalleryHarness.Page.DemoV11Chat, ComponentGalleryHarness.Page.DemoV11Cta },
            ["cards"] = new[] { ComponentGalleryHarness.Page.DemoV12Cards, ComponentGalleryHarness.Page.Downloads },
            ["balloon"] = new[] { ComponentGalleryHarness.Page.DemoV12OnTap, ComponentGalleryHarness.Page.DemoV12Parts },
            ["timeline"] = new[] { ComponentGalleryHarness.Page.Timeline },
            ["screen"] = new[] { ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Sun, ComponentGalleryHarness.Page.DemoLevel4Dark },
        };

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_U4B([Values("notice", "guide", "cards", "balloon", "timeline", "screen")] string group)
        {
            var pages = U4BGroups[group];
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CL-KIT-U4B", "unity");
            Directory.CreateDirectory(to);
            _harness.WriteRects = true;
            try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
            foreach (var p in pages)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                    foreach (string ext in new[] { ".png", ".json" })
                        if (File.Exists(Path.Combine(from, stem + ext))) File.Copy(Path.Combine(from, stem + ext), Path.Combine(to, stem + ext), true);
                }
        }
    }
}
