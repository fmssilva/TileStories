// The demo pages open in the four looks; the world page carries its world bars, no page top bar; the timeline page its lit period on top.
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
            (ComponentGalleryHarness.Page.DemoItem, new[] { "demo-item-panel", "demo-commands", "demo-see-through", "demo-action-onWall", "demo-item-text", "demo-item-chevron", "demo-item-row", "demo-itembar" }, "demo-itembar"),
            (ComponentGalleryHarness.Page.DemoGuide, new[] { "demo-guide-panel", "demo-chips", "demo-navbar" }, "demo-navbar"),
            (ComponentGalleryHarness.Page.DemoSettings, new[] { "demo-settings-panel", "demo-settings-sub", "demo-slider", "demo-subrow" }, "demo-subrow"),
            (ComponentGalleryHarness.Page.DemoSubRow, new[] { "demo-when-subrow", "demo-media-subrow", "demo-navbar" }, "demo-media-subrow"),
            (ComponentGalleryHarness.Page.DemoCommands, new[] { "demo-audio", "demo-commands-audio", "demo-commands-model", "demo-commands-pano", "demo-commands-full" }, "demo-commands-full"),
            (ComponentGalleryHarness.Page.DemoTimeline, new[] { "demo-line", "demo-field", "demo-navbar" }, "demo-navbar"),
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
                    else if (page != ComponentGalleryHarness.Page.DemoTimeline) Assert.IsTrue(screen.PageBody.Contains(col.Q(parts[0])), where + ": " + parts[0] + " in the page's body");
                    if (page == ComponentGalleryHarness.Page.DemoTimeline)
                    {
                        var periods = col.Q<TsTimeline>("demo-periods");
                        Assert.IsTrue(screen.PageBody.Contains(periods), where + ": the periods in the page's body (laid out: TimelinePage_ at a phone's size)");
                        Assert.AreEqual(TsTimeline.Periods, periods.Look, where + ": the kit's periods look");
                        Assert.IsTrue(periods.LaneList[3].Period.Cta, where + ": 1755 lit (the CTA)");
                    }
                    foreach (string part in parts)
                    {
                        var e = col.Q(part);
                        Assert.IsNotNull(e, where + ": " + part);
                        Assert.Greater(e.layout.height, 0f, where + ": " + part + " laid out");
                    }
                }
            }
        }
        [UnityTest]
        public IEnumerator TimelinePage_TheLitPeriodsHeaderAtTheTop_UnderThePagesHead()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                var root = _harness.GetComponent<UIDocument>().rootVisualElement;
                _harness.Show(ComponentGalleryHarness.Page.DemoTimeline, 0);
                for (int f = 0; f < 30; f++) yield return null;
                var screen = root.Q<TsScreen>();
                var periods = root.Q<TsTimeline>("demo-periods");
                float top = Mathf.Max(screen.PageBody.contentViewport.worldBound.y, screen.PageHead.worldBound.yMax);
                Debug.Log("[U-CL C7] demo: top " + top + " 1755 " + periods.LaneList[3].Period.worldBound + " offset " + screen.PageBody.scrollOffset.y);
                Assert.Greater(screen.PageBody.contentViewport.worldBound.height, 200f, "precondition: a phone-sized page");
                Assert.AreEqual(3, periods.Now);
                Assert.AreEqual(top, periods.LaneList[3].Period.worldBound.y, 2f, "1755's header at the top, under the page's head");
                Assert.Less(periods.LaneList[2].Period.worldBound.yMax, top, "the period before it scrolled away");
            }
        }

        [UnityTest]
        public IEnumerator WorldPage_OpensInEveryLook_WithItsWorldBarsAndNoPageTopBar()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            _harness.Show(ComponentGalleryHarness.Page.DemoWorld, -1);
            for (int f = 0; f < 4; f++) yield return null;
            var columns = root.Query(className: "cg-col").ToList();
            Assert.AreEqual(ComponentGalleryHarness.Looks.Length, columns.Count, "one column per look");
            foreach (var col in columns)
            {
                string where = "world " + string.Join(" ", col.GetClasses());
                Assert.IsNotNull(col.Q(className: "cg-pic"), where + ": over the camera");
                var screen = col.Q<TsScreen>();
                Assert.IsNotNull(screen, where + ": the page is a TsScreen");
                var field = col.Q<TsField>("search-bar");
                Assert.IsNotNull(field, where + ": the real search field");
                Assert.IsTrue(screen.PageHead.Contains(field), where + ": the search row in the head");
                Assert.AreEqual(0, col.Query<TsTopBar>().ToList().Count, where + ": no page top bar over the world (AT-204 is a page's)");
                Assert.IsTrue(screen.PageFoot.Contains(col.Q("demo-world-bar")), where + ": the main bar in the foot");
                foreach (string part in new[] { "demo-world-gear", "demo-world-ar", "demo-zoom-add", "demo-zoom-expand", "demo-zoom-minus", "demo-world-bar" })
                {
                    var e = col.Q(part);
                    Assert.IsNotNull(e, where + ": " + part);
                    Assert.Greater(e.layout.height, 0f, where + ": " + part + " laid out");
                }
                var row = col.Q("demo-world-row");
                float left = row.layout.width - row.Q(className: "cg-demo__world-trail").layout.width;
                Assert.AreEqual(Mathf.Max(0f, left), field.layout.width, 1f, where + ": the field takes the row the top discs leave");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_A5Demo([Values("before", "after", "p3a", "c2_before", "c2_after")] string run)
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
        public IEnumerator Prints_C3Demo([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c3", "p2_" + run);
            System.IO.Directory.CreateDirectory(to);
            var pages = new[] { ComponentGalleryHarness.Page.DemoWorld, ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.Media };
            string written = "";
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
            Assert.AreEqual(pages.Length * ComponentGalleryHarness.Looks.Length, written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every page in the four looks");
        }

        [UnityTest]
        public IEnumerator SubRowPage_TheLightCloseSitsOnTheLine_ARealTapClosesTheRow()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            _harness.Study.Plain = false;
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                _harness.Show(ComponentGalleryHarness.Page.DemoSubRow, look);
                for (int f = 0; f < 4; f++) yield return null;
                string where = ComponentGalleryHarness.Looks[look].style + " " + ComponentGalleryHarness.Looks[look].mode;
                var row = root.Q<SubRowView>("demo-media-subrow");
                Assert.IsNotNull(row, where + ": precondition: the Media kinds' Sub-row");
                Assert.AreEqual(DisplayStyle.Flex, row.SecondRow.resolvedStyle.display, where + ": precondition: the row shows");
                Assert.AreEqual(4, row.Kinds.Count, where + ": precondition: Gallery, Then & now, 3D, 360°");
                Assert.IsTrue(row.Kinds.All(k => k.Face == "round"), where + ": the kinds are r11's round discs");
                if (look < 2) Assert.Greater(row.Arc.Drawn, 0f, where + ": Premium draws its top line with the one line part");
                var close = row.Chevron;
                Assert.AreEqual(TsChevron.Secondary, close.Form, where + ": the Secondary chevron (AT-75)");
                var disc = close.Q(className: TsIconButton.Block + "__disc");
                Assert.IsNotNull(disc, where + ": precondition: its disc");
                Assert.AreEqual(1f, close.resolvedStyle.opacity, 0.01f, where + ": the ⌄ clearly there, its glyph whole (d06)");
                Assert.Less(disc.resolvedStyle.backgroundColor.a, 1f, where + ": its disc the light glass, never opaque (DC-89)");
                Assert.Greater(disc.resolvedStyle.borderTopWidth, 0f, where + ": the thin glass disc's hairline (d06)");
                float alpha = 0f;
                Assert.IsTrue(ThemeController.TryResolverFor(row, out var theme) && theme.TryNumber("--ts-subrow-close-alpha", out alpha), where + ": precondition: the ⌄'s alpha token");
                Assert.AreEqual(alpha, disc.resolvedStyle.borderTopColor.a, 0.02f, where + ": its ring the line's ink at the row's alpha (DC-89, d06)");
                var c = disc.worldBound.center;
                float top = row.SecondRow.worldBound.yMin, half = disc.worldBound.height / 2f;
                Assert.Greater(half, 0f, where + ": precondition: the disc laid out");
                Assert.Less(Mathf.Abs(c.y - top), 2f * half, where + ": the ⌄ sits on the line (DC-82)");
                Assert.Greater(c.x, row.SecondRow.worldBound.xMin + 0.75f * row.SecondRow.worldBound.width, where + ": at the right (DC-94)");
                bool closed = false;
                row.Closed += () => closed = true;
                yield return CardTestInput.Tap(row.panel, c);
                yield return null;
                Assert.IsTrue(closed, where + ": a real tap on the ⌄ closes the row");
                Assert.IsFalse(row.Shown, where + ": closed");
                Assert.AreEqual(DisplayStyle.None, row.SecondRow.resolvedStyle.display, where + ": closed: no row");
            }
        }

        // U-CL C8 p2 (AT-225): the Sub-row pages in the four looks + each row's height and the ⌄'s line, before | after
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C8Demo([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c8", "p2_" + run);
            System.IO.Directory.CreateDirectory(to);
            var pages = new[] { ComponentGalleryHarness.Page.DemoSubRow, ComponentGalleryHarness.Page.DemoGallery, ComponentGalleryHarness.Page.DemoSettings };
            string written = "";
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            var log = new System.Text.StringBuilder();
            foreach (var (page, names) in new[] { (ComponentGalleryHarness.Page.DemoSubRow, new[] { "demo-media-subrow", "demo-when-subrow" }),
                         (ComponentGalleryHarness.Page.DemoGallery, new[] { "demo-filter-subrow" }), (ComponentGalleryHarness.Page.DemoSettings, new[] { "demo-subrow" }) })
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    _harness.Show(page, look);
                    for (int f = 0; f < 6; f++) yield return null;
                    foreach (string name in names)
                    {
                        var row = root.Q<SubRowView>(name);
                        var glyph = row?.Chevron.Q<TsIcon>();
                        var kind = row != null && row.Kinds.Count > 0 ? row.Kinds[0].worldBound : default;
                        log.AppendLine($"{name} look{look} row={row?.SecondRow.layout.height:0.0} kindsTop={kind.yMin - (row?.SecondRow.worldBound.yMin ?? 0f):0.0} kindsBottom={(row?.SecondRow.worldBound.yMax ?? 0f) - kind.yMax:0.0} kindH={kind.height:0.0} closeStroke={glyph?.Stroke:0.00} closeIcon={glyph?.layout.width:0.0}");
                    }
                }
            System.IO.File.WriteAllText(System.IO.Path.Combine(to, "measures.txt"), log.ToString());
            Debug.Log("[U-CL C8 p2] " + run + "\n" + log);
            Assert.AreEqual(pages.Length * ComponentGalleryHarness.Looks.Length, written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every page in the four looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C8Options()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c8", "opt");
            var plan = ComponentGalleryC8Study.Plan();
            plan.AddRange(ComponentGalleryC8Study.Pages.Select(p => (ComponentGalleryStudy.Today(), p, ComponentGalleryStudy.GroundOf(p))));
            Assert.AreEqual(5 * 3, plan.Count, "precondition: f33 a-d + today on the Sub-row, gallery and settings pages");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            for (int f = 0; f < 3; f++) yield return null;
            Debug.Log("[U-CL C8] options: " + _harness.Study.Done);
            Assert.AreEqual(plan.Sum(p => p.variant.Looks.Length), _harness.Study.Done.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every option printed in its looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C7Options()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c7", "opt");
            var plan = ComponentGalleryC7Study.Plan();
            Assert.AreEqual(4, plan.Count, "precondition: f35 a-d on the timeline page");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            for (int f = 0; f < 3; f++) yield return null;
            Debug.Log("[U-CL C7] options: " + _harness.Study.Done);
            Assert.AreEqual(plan.Sum(p => p.variant.Looks.Length), _harness.Study.Done.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every option printed in its looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C6Options()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c6", "opt");
            var plan = ComponentGalleryC6Study.Plan();
            plan.AddRange(ComponentGalleryC6Study.Pages.Select(p => (ComponentGalleryStudy.Today(), p, ComponentGalleryStudy.GroundOf(p))));
            Assert.AreEqual(5 * 2, plan.Count, "precondition: f34 a-d + today on the item and Command rows pages");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            for (int f = 0; f < 3; f++) yield return null;
            Debug.Log("[U-CL C6] options: " + _harness.Study.Done);
            Assert.AreEqual(plan.Sum(p => p.variant.Looks.Length), _harness.Study.Done.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every option printed in its looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C4Plate([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c4", "plate_" + run);
            System.IO.Directory.CreateDirectory(to);
            string written = "";
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.States }, w => written = w, null, new[] { "phone" });
            foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
            Assert.AreEqual(2 * ComponentGalleryHarness.Looks.Length, written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "both pages in the four looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C4Demo([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c4", "p2_" + run);
            System.IO.Directory.CreateDirectory(to);
            var pages = new[] { ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.DemoGallery, ComponentGalleryHarness.Page.DemoSettings, ComponentGalleryHarness.Page.Media };
            string written = "";
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
            Assert.AreEqual(pages.Length * ComponentGalleryHarness.Looks.Length, written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every page in the four looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C4Options()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c4", "opt");
            var plan = ComponentGalleryC4Study.Plan();
            Assert.AreEqual(5 * 2, plan.Count, "precondition: f37 today and a-d on the item and settings pages");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            for (int f = 0; f < 3; f++) yield return null;
            Debug.Log("[U-CL C4] options: " + _harness.Study.Done);
            Assert.AreEqual(plan.Sum(p => p.variant.Looks.Length), _harness.Study.Done.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every option printed in its looks");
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
        public IEnumerator Prints_C3Options()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c3", "opt");
            var plan = ComponentGalleryC3Study.Plan();
            Assert.AreEqual(3 + 7 * 3, plan.Count, "precondition: today and f27 Premium a-d, Playful a-c on world, guide and full");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            for (int i = 0; i < 2 * plan.Count(p => p.page == "full"); i++)
                LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("exceeds the limit of 65535"));
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            for (int f = 0; f < 3; f++) yield return null;
            Debug.Log("[U-CL C3] options: " + _harness.Study.Done);
            Assert.AreEqual(plan.Sum(p => p.variant.Looks.Length), _harness.Study.Done.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every option printed in its looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C5Demo([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c5", "p2_" + run);
            System.IO.Directory.CreateDirectory(to);
            var pages = new[] { ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.DemoGallery, ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.DemoWorld, ComponentGalleryHarness.Page.States };
            string written = "";
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
            Assert.AreEqual(pages.Length * ComponentGalleryHarness.Looks.Length, written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every page in the four looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C5Drift()
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string root = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c5", "p2_drift");
            int copied = 0;
            try
            {
                foreach (var (name, reduce) in new[] { ("move_t0", false), ("move_t3", false), ("reduce_t0", true), ("reduce_t3", true) })
                {
                    TsLight.Reduced = () => reduce;
                    if (name.EndsWith("t3")) yield return new WaitForSecondsRealtime(3f);
                    string to = System.IO.Path.Combine(root, name);
                    System.IO.Directory.CreateDirectory(to);
                    string written = "";
                    yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.DemoGuide }, w => written = w, null, new[] { "phone" });
                    foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                    {
                        System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
                        copied++;
                    }
                }
            }
            finally
            {
                TsLight.ResetStaticState();
            }
            Assert.AreEqual(4 * ComponentGalleryHarness.Looks.Length, copied, "the Guide page in the four looks, twice moving and twice under Reduce Motion");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C5Options()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "c5", "p2_opt");
            var plan = ComponentGalleryC5Study.Plan();
            Assert.AreEqual(4 * 3, plan.Count, "precondition: f36 a-d on the item, states and guide pages");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            for (int f = 0; f < 3; f++) yield return null;
            Debug.Log("[U-CL C5] options: " + _harness.Study.Done);
            Assert.AreEqual(plan.Sum(p => p.variant.Looks.Length), _harness.Study.Done.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every option printed in its looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_VolDemo([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "vol", run);
            System.IO.Directory.CreateDirectory(to);
            var pages = new[] { ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.DemoSettings, ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.DemoWorld };
            string written = "";
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
            Assert.AreEqual(pages.Length * ComponentGalleryHarness.Looks.Length, written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every page in the four looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_V8Demo([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "vol", "v8", run);
            System.IO.Directory.CreateDirectory(to);
            Assert.IsNotNull(ComponentGalleryV8Page.Wall(), "precondition: the V8 page's wall photo");
            string written = "";
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.DemoV8 }, w => written = w, null, new[] { "phone" });
            var files = written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            foreach (string f in files) System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
            Assert.AreEqual(ComponentGalleryHarness.Looks.Length, files.Length, "the V8 frame in the four looks");
            var lines = new System.Text.StringBuilder();
            string[] names = { "v8-panel", "v8-nested", "v8-nested-disc", "v8-chevron", "v8-row", "v8-key-eye", "v8-key-map", "v8-main", "v8-secondary", "v8-back" };
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                var root = _harness.GetComponent<UIDocument>().rootVisualElement;
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    _harness.Show(ComponentGalleryHarness.Page.DemoV8, look);
                    for (int f = 0; f < 10; f++) yield return null;
                    var o = root.Q("v8-phone").worldBound;
                    foreach (string n in names)
                    {
                        var e = root.Q(n);
                        Assert.IsNotNull(e, n);
                        var b = e is TsIconButton ib ? ib.Q(className: "ts-ibtn__disc").worldBound : e is TsChevron ? e.Q(className: "ts-ibtn__disc")?.worldBound ?? e.worldBound : e.worldBound;
                        var host = e is TsIconButton || e is TsChevron ? e.Q(className: "ts-ibtn__disc") : e;
                        var glint = host?.hierarchy.Children().OfType<TsGlint>().FirstOrDefault();
                        var volume = host?.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
                        lines.AppendLine(look + " " + n + " " + (b.x - o.x) + " " + (b.y - o.y) + " " + b.width + " " + b.height
                            + " kind " + (volume?.Kind ?? "-") + " layers " + (volume?.LayerCount ?? 0) + " glint " + (glint?.Form().ToString() ?? "-")
                            + " shape " + (glint == null ? "-" : glint.Shape().Lines.Count + "/" + glint.Shape().Blobs.Count + "/" + glint.Shape().Strokes.Count));
                    }
                }
            }
            System.IO.File.WriteAllText(System.IO.Path.Combine(to, "bounds.txt"), lines.ToString());
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_VolBounds()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "vol");
            System.IO.Directory.CreateDirectory(to);
            var lines = new System.Text.StringBuilder();
            var parts = new[] { (ComponentGalleryHarness.Page.DemoItem, new[] { "demo-item-panel", "demo-item-row", "demo-see-through", "demo-action-onWall" }), (ComponentGalleryHarness.Page.DemoSettings, new[] { "demo-settings-panel", "demo-settings-sub" }) };
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                var root = _harness.GetComponent<UIDocument>().rootVisualElement;
                foreach (var (page, names) in parts)
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    _harness.Show(page, look);
                    for (int f = 0; f < 10; f++) yield return null;
                    var screen = root.Q<TsScreen>();
                    Assert.IsNotNull(screen, page + ": the page");
                    foreach (string n in names)
                    {
                        var e = root.Q(n);
                        Assert.IsNotNull(e, page + " " + n);
                        var b = e is TsIconButton ib ? ib.Q(className: "ts-ibtn__disc").worldBound : e.worldBound;
                        var o = root.worldBound;
                        lines.AppendLine(page + " " + look + " " + n + " " + (b.x - o.x) + " " + (b.y - o.y) + " " + b.width + " " + b.height + " root " + o.width + "x" + o.height);
                    }
                }
            }
            System.IO.File.WriteAllText(System.IO.Path.Combine(to, "bounds.txt"), lines.ToString());
            Assert.Greater(lines.Length, 0);
        }
    }
}
