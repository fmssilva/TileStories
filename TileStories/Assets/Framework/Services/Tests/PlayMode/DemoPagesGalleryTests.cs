// U-AT5: the four demo pages open in the four looks, over the camera and plain, each with one page top bar (AT-204).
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
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterDemoPagesGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static readonly (ComponentGalleryHarness.Page page, string[] parts, string foot)[] Pages =
        {
            (ComponentGalleryHarness.Page.DemoGallery, new[] { "demo-dock", "demo-filters", "demo-filter-subrow", "demo-field", "demo-hint", "demo-navbar" }, "demo-navbar"),
            (ComponentGalleryHarness.Page.DemoItem, new[] { "demo-item-panel", "demo-action-onWall", "demo-item-text", "demo-item-chevron", "demo-item-row", "demo-itembar" }, "demo-itembar"),
            (ComponentGalleryHarness.Page.DemoGuide, new[] { "demo-guide-panel", "demo-chips", "demo-navbar" }, "demo-navbar"),
            (ComponentGalleryHarness.Page.DemoSettings, new[] { "demo-settings-panel", "demo-settings-sub", "demo-slider", "demo-subrow" }, "demo-subrow"),
        };

        [UnityTest]
        public IEnumerator DemoPages_OpenInEveryLook_OverTheCameraAndPlain()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (bool plain in new[] { false, true })
            foreach (var (page, parts, foot) in Pages)
            {
                _harness.Study.Plain = plain;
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
                    var screen = col.Q<TsScreen>();
                    Assert.IsNotNull(screen, where + ": the page is a TsScreen");
                    Assert.IsTrue(screen.PageHead.Contains(col.Q("demo-topbar")), where + ": the top bar in the page's head");
                    Assert.AreEqual(1, col.Query<TsTopBar>().Where(b => b.Form != TsTopBar.InPanel).ToList().Count, where + ": one page top bar (AT-204)");
                    Assert.IsTrue(screen.PageFoot.Contains(col.Q(foot)), where + ": " + foot + " in the page's foot");
                    if (page == ComponentGalleryHarness.Page.DemoGallery)
                    {
                        Assert.AreSame(col.Q("demo-dock"), screen.Dock, where + ": the dock is the screen's");
                        Assert.LessOrEqual(screen.Dock.worldBound.yMax, screen.PageFoot.worldBound.yMin + 0.5f, where + ": the dock ends at the foot's top");
                        Assert.Greater(screen.Dock.Surface.worldBound.height, 0f, where + ": the dock drawn");
                    }
                    else Assert.IsTrue(screen.PageBody.Contains(col.Q(parts[0])), where + ": " + parts[0] + " in the page's body");
                    foreach (string part in parts)
                    {
                        var e = col.Q(part);
                        Assert.IsNotNull(e, where + ": " + part);
                        Assert.Greater(e.layout.height, 0f, where + ": " + part + " laid out");
                    }
                }
            }
        }
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_A5Demo([Values("before", "after", "p3a")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "a5", "demo_" + run);
            System.IO.Directory.CreateDirectory(to);
            var pages = new[] { ComponentGalleryHarness.Page.DemoGallery, ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.DemoSettings };
            try
            {
                foreach (bool plain in new[] { false, true })
                {
                    _harness.Study.Plain = plain;
                    string written = "";
                    yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
                    foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                        System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, (plain ? "plain_" : "camera_") + f), true);
                }
            }
            finally { _harness.Study.Plain = false; }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_A5Options()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "a5", "opt");
            var plan = new[] { "f17", "f19", "f20", "f21", "f22" }.SelectMany(f => ComponentGalleryStudy.Plan(f)).ToList();
            Assert.AreEqual(3 + 4 + 3 + 3 + 3, plan.Count, "precondition: f17 a-c, f19 z/a-c, f20-f22 a-c");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            Debug.Log("[U-CL A5] options: " + _harness.Study.Done);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C2Options()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c2", "opt");
            var plan = ComponentGalleryC2Study.Plan();
            Assert.AreEqual(3 + 5 * 3 + 1, plan.Count, "precondition: today and f26 a-e on item, full and settings, f26 r on item");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            for (int i = 0; i < 2 * plan.Count(p => p.page == "settings"); i++)
                LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("exceeds the limit of 65535"));
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            Debug.Log("[U-CL C2] options: " + _harness.Study.Done);
            Assert.AreEqual(plan.Count * 4, _harness.Study.Done.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every option printed in the four looks");
        }
    }
}
