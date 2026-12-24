// The App tab's level-4 demo screens and their prints.
// Over the two walls and the parts page (U-CL KIT-U4A); the top bars page: band = row + tail, disc and search picks (KIT-FIX), the filters
// inside under the light line with no gap (U-KIT-TOPBAR); print walks into the rounds' evidence.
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
    public class ComponentsLevelSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private static readonly ComponentGalleryHarness.Page[] Pages =
        {
            ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Dark,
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
        public IEnumerator TheDemoScreen_OpensOverTheTwoWalls_WithTheKitsBarsAndRows()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (var page in new[] { ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Dark })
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

        [UnityTest]
        public IEnumerator TheDemoPages_NoClipNoOverlap()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            var found = new System.Collections.Generic.List<string>();
            foreach (var page in Pages.Append(ComponentGalleryHarness.Page.DemoTopBars))
            {
                _harness.Show(page, 0);
                for (int f = 0; f < 6; f++) yield return null;
                found.AddRange(LayoutFit.NoClipNoOverlap(root).Select(f => page + ": " + f));
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest]
        public IEnumerator TheTopBar_IsAsTallAsItsContent_ItsDiscsAndSearch_WearTheirLevel4Picks()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            _harness.Show(ComponentGalleryHarness.Page.DemoTopBars, 0);
            for (int f = 0; f < 6; f++) yield return null;
            var screen = root.Q("level4");
            float tail = 0f;
            Assert.IsTrue(ThemeController.TryResolverFor(screen, out var theme) && theme.TryPixels(TsTopBar.FadeTail, out tail) && tail > 0f, "the theme holds the fade's tail");
            float lone = float.NaN;
            foreach (string name in new[] { "top-lead", "top-line", "top-three", "top-search" })
            {
                var top = screen.Q<TsTopBar>(name);
                Assert.IsNotNull(top, name);
                Assert.AreEqual(top.Bar.layout.yMax + tail, top.TopBand.layout.height, 0.6f, name + ": the band is the row plus the tail");
                if (name == "top-lead") lone = top.Bar.layout.height;
                if (name == "top-line")
                {
                    var second = top.Q(className: TsTopBar.RootClass + "__subtitle");
                    Assert.IsNotNull(second, "the second line");
                    Assert.LessOrEqual(second.worldBound.yMax, top.Bar.worldBound.yMax + 0.5f, "the second line sits in the row, under the band's fade");
                    Assert.AreEqual(lone, top.Bar.layout.height, 0.5f, "the row keeps its height with the second line: no extra margin");
                }
                foreach (var b in top.Bar.Query<TsIconButton>().Where(b => b.resolvedStyle.display != DisplayStyle.None).ToList())
                    Assert.AreEqual(ComponentPicks.TopBarDisc, b.HeadPick, name + " " + b.name + ": the top bar's disc pick");
            }
            var search = screen.Q<TsTopBar>("top-search");
            Assert.AreEqual(ComponentPicks.Search, search.SearchField.PickToken, "the search field wears the search bar's pick");
            foreach (var b in search.SearchRow.Children().OfType<TsIconButton>())
                Assert.AreEqual(ComponentPicks.SearchDisc, b.HeadPick, b.name + ": the search row's disc pick");
        }

        [UnityTest]
        public IEnumerator TheTopBarWithFilters_HoldsThemUnderTheLightLine_NoGap()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            _harness.Show(ComponentGalleryHarness.Page.DemoTopBars, 0);
            for (int f = 0; f < 8; f++) yield return null;
            var top = root.Q("level4").Q<TsTopBar>("top-filters");
            Assert.IsTrue(top != null && top.FiltersShown, "the page shows a top bar holding its filters");
            float tail = 0f, glow = 0f, under = 0f;
            Assert.IsTrue(ThemeController.TryResolverFor(top, out var theme) && theme.TryPixels(TsTopBar.FiltersTail, out tail) && theme.TryPixels(TsDivider.LightGlowWidth, out glow) && theme.TryPixels(TsTopBar.Under, out under),
                "the theme holds the filters' tail, the solid's reach under them and the light line's glow");
            Assert.AreEqual(top.Bar.layout.yMax, top.TopBand.layout.height, 0.6f, "the bar's own band stops at its row: its tail moves under the filters");
            Assert.AreEqual(top.Bar.worldBound.yMax, top.FiltersBox.worldBound.y, 0.6f, "the filters start where the row ends: no gap");
            Assert.AreEqual(top.FiltersBox.layout.height + under + tail, top.FiltersBand.layout.height, 0.6f, "one band: solid under the filters and a little past, then the tail");
            Assert.Greater(top.FiltersLine.Drawn, 0f, "the light line is drawn");
            Assert.AreEqual(glow, top.FiltersLine.layout.height, 0.5f, "the line is as tall as its glow");
            Assert.AreEqual(top.FiltersBox.worldBound.y, top.FiltersLine.worldBound.center.y, 0.6f, "the line sits on the seam");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Level4_FourLooks_TwoWalls()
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
            Assert.AreEqual(12, n, "three pages in the four looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_KitFix()
        {
            var pages = new[] { ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Dark, ComponentGalleryHarness.Page.DemoTopBars };
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CL-KIT-FIX", "unity");
            Directory.CreateDirectory(to);
            _harness.WriteRects = true;
            try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
            int n = 0;
            foreach (var p in pages)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                    foreach (string ext in new[] { ".png", ".json" }) File.Copy(Path.Combine(from, stem + ext), Path.Combine(to, stem + ext), true);
                    n++;
                }
            Assert.AreEqual(12, n, "two walls and the top bars in the four looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TopBars()
        {
            var pages = new[] { ComponentGalleryHarness.Page.DemoTopBars };
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-TOPBAR", "unity");
            Directory.CreateDirectory(to);
            yield return _harness.Capture(pages, null, null, new[] { "phone" });
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            {
                string stem = "demotopbars_" + style + "_" + mode + "_phone.png";
                File.Copy(Path.Combine(from, stem), Path.Combine(to, stem), true);
            }
        }

        private static readonly System.Collections.Generic.Dictionary<string, ComponentGalleryHarness.Page[]> U4BGroups = new()
        {
            ["notice"] = new[] { ComponentGalleryHarness.Page.DemoMessages, ComponentGalleryHarness.Page.DemoV12Alerts },
            ["guide"] = new[] { ComponentGalleryHarness.Page.DemoV11Card, ComponentGalleryHarness.Page.DemoV11Chat, ComponentGalleryHarness.Page.DemoV11Cta },
            ["cards"] = new[] { ComponentGalleryHarness.Page.DemoV12Cards, ComponentGalleryHarness.Page.Downloads },
            ["balloon"] = new[] { ComponentGalleryHarness.Page.DemoV12OnTap, ComponentGalleryHarness.Page.DemoV12Parts },
            ["timeline"] = new[] { ComponentGalleryHarness.Page.Timeline },
            ["screen"] = new[] { ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Dark },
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
