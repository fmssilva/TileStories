// The demo pages' prints and rects; the Sub-row frame's close.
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

        // U-KIT-ONE-LOOK: every demo page in 4 looks, one batched run, with the part rects for the per-part sheets
        [UnityTest, Explicit("prints"), Timeout(900000)]
        public IEnumerator Prints_OneLook()
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-ONE-LOOK", "raw");
            System.IO.Directory.CreateDirectory(to);
            var pages = System.Enum.GetValues(typeof(ComponentGalleryHarness.Page)).Cast<ComponentGalleryHarness.Page>()
                .Where(p => p.ToString().StartsWith("Demo") || p.ToString().StartsWith("Situation") || p.ToString().StartsWith("Tpl")
                    || p == ComponentGalleryHarness.Page.Helpers || p == ComponentGalleryHarness.Page.Celebrations || p == ComponentGalleryHarness.Page.CardMarks
                    || p == ComponentGalleryHarness.Page.Icons || p == ComponentGalleryHarness.Page.Nav || p == ComponentGalleryHarness.Page.PageBars).ToArray();
            _harness.WriteRects = true;
            _harness.Settle = 0.8f; // every entrance motion ends before the print (a page caught mid-slide showed a short, low band)
            LogAssert.ignoreFailingMessages = true; // a page taller than the largest render texture prints blank; the sheets show it
            try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; _harness.Settle = 0f; }
            foreach (var p in pages)
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            foreach (string ext in new[] { ".png", ".json" })
            {
                string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone" + ext;
                string file = System.IO.Path.Combine(from, stem);
                if (System.IO.File.Exists(file)) System.IO.File.Copy(file, System.IO.Path.Combine(to, stem), true);
            }
        }

        // his first check of the one glass (29 Dec): a button, a chip, the goal panel, the item text panel, the item bar, the main nav bar
        [UnityTest, Explicit("prints"), Timeout(600000)]
        public IEnumerator Prints_SurfaceCheck()
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-ONE-LOOK", "raw");
            System.IO.Directory.CreateDirectory(to);
            var pages = new[] { ComponentGalleryHarness.Page.DemoComponents, ComponentGalleryHarness.Page.DemoV12Item, ComponentGalleryHarness.Page.Celebrations,
                ComponentGalleryHarness.Page.DemoSurface };
            _harness.WriteRects = true;
            _harness.Settle = 1.5f;
            LogAssert.ignoreFailingMessages = true;
            try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; _harness.Settle = 0f; }
            foreach (var p in pages)
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            foreach (string ext in new[] { ".png", ".json" })
            {
                string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone" + ext;
                string file = System.IO.Path.Combine(from, stem);
                if (System.IO.File.Exists(file)) System.IO.File.Copy(file, System.IO.Path.Combine(to, stem), true);
            }
        }

        // the item page at rest: Premium's page entrance is still moving at 0.8 s (its head was printed mid-slide, the title off the top)
        [UnityTest, Explicit("prints"), Timeout(300000)]
        public IEnumerator Prints_OneLookItem()
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-ONE-LOOK", "raw");
            System.IO.Directory.CreateDirectory(to);
            _harness.WriteRects = true;
            _harness.Settle = 4f;
            try { yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.DemoItem }, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; _harness.Settle = 0f; }
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            foreach (string ext in new[] { ".png", ".json" })
            {
                string stem = "demoitem_" + style + "_" + mode + "_phone" + ext;
                System.IO.File.Copy(System.IO.Path.Combine(from, stem), System.IO.Path.Combine(to, stem), true);
            }
        }

        [UnityTest, Explicit("probe")]
        public IEnumerator Probe_ItemPageChain()
        {
            var sb = new System.Text.StringBuilder();
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (int look in new[] { 0, 2 })
            {
                _harness.Show(ComponentGalleryHarness.Page.DemoItem, look);
                yield return new WaitForSecondsRealtime(2f);
                sb.Append("look ").Append(look).Append('\n');
                for (var e = root.Q("item-demo"); e != null; e = e.parent)
                {
                    var r = e.resolvedStyle;
                    sb.Append(e.GetType().Name).Append(" #").Append(e.name).Append(" .").Append(string.Join(".", e.GetClasses().Take(4)))
                        .Append(" wb=").Append(e.worldBound).Append(" lay=").Append(e.layout).Append(" scale=").Append(r.scale.value).Append(" tr=").Append(r.translate)
                        .Append(" m=").Append(r.marginLeft).Append(",").Append(r.marginTop).Append(" pos=").Append(r.position).Append(" l/t=").Append(r.left).Append(",").Append(r.top).Append('\n');
                }
            }
            System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-ONE-LOOK", "probe_item.txt"), sb.ToString());
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TapLooks()
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-MOTION-1", "prints");
            System.IO.Directory.CreateDirectory(to);
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.TapLooks }, null, null, new[] { "phone" });
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            {
                string stem = "taplooks_" + style + "_" + mode + "_phone.png";
                System.IO.File.Copy(System.IO.Path.Combine(from, stem), System.IO.Path.Combine(to, stem), true);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GesturesPage()
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-GESTURE");
            System.IO.Directory.CreateDirectory(to);
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Gestures }, null, null, new[] { "phone" });
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            {
                string stem = "gestures_" + style + "_" + mode + "_phone.png";
                System.IO.File.Copy(System.IO.Path.Combine(from, stem), System.IO.Path.Combine(to, stem), true);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_SkeletonPages([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-SKEL", run);
            System.IO.Directory.CreateDirectory(to);
            var pages = new[]
            {
                ComponentGalleryHarness.Page.PageBars, ComponentGalleryHarness.Page.TplSheet, ComponentGalleryHarness.Page.TplFull, ComponentGalleryHarness.Page.TplList,
                ComponentGalleryHarness.Page.TplForm, ComponentGalleryHarness.Page.TplAr, ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoV12Cards,
            };
            yield return _harness.Capture(pages, null, null, new[] { "phone" });
            foreach (var p in pages)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone.png";
                    System.IO.File.Copy(System.IO.Path.Combine(from, stem), System.IO.Path.Combine(to, stem), true);
                }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_IconsDemo([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-ICONS-DEMO", run);
            System.IO.Directory.CreateDirectory(to);
            var pages = new[]
            {
                ComponentGalleryHarness.Page.DemoLevel1, ComponentGalleryHarness.Page.DemoLevel2, ComponentGalleryHarness.Page.DemoLevel3, ComponentGalleryHarness.Page.DemoDiscStates,
                ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.DemoV11Card, ComponentGalleryHarness.Page.DemoV11Chat, ComponentGalleryHarness.Page.DemoV11Cta,
                ComponentGalleryHarness.Page.DemoV12Item, ComponentGalleryHarness.Page.DemoV12Alerts, ComponentGalleryHarness.Page.DemoV12Controls, ComponentGalleryHarness.Page.DemoV12HomeBar,
                ComponentGalleryHarness.Page.DemoV12SubRow, ComponentGalleryHarness.Page.DemoV12Media1, ComponentGalleryHarness.Page.DemoV12Media2, ComponentGalleryHarness.Page.DemoV12Parts,
                ComponentGalleryHarness.Page.DemoV12CardBar, ComponentGalleryHarness.Page.DemoSub1,
            };
            yield return _harness.Capture(pages, null, new[] { 0, 3 }, new[] { "phone" });
            foreach (var p in pages)
                foreach (int i in new[] { 0, 3 })
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + ComponentGalleryHarness.Looks[i].style + "_" + ComponentGalleryHarness.Looks[i].mode + "_phone.png";
                    System.IO.File.Copy(System.IO.Path.Combine(from, stem), System.IO.Path.Combine(to, stem), true);
                }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_KitAudit([Values("before", "after", "demo")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "proj_guides", "_6.15_Foundation_Review", "plans", "U-CL-KIT-AUDIT", run == "before" ? "unity" : "unity_after");
            System.IO.Directory.CreateDirectory(to);
            var pages = (ComponentGalleryHarness.Page[])System.Enum.GetValues(typeof(ComponentGalleryHarness.Page));
            if (run == "demo") pages = System.Array.FindAll(pages, p => p.ToString().StartsWith("Demo"));
            var codes = new[] { "pl", "pd", "yl", "yd" };
            string written = "";
            _harness.WriteRects = true;
            try { yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
            int n = 0;
            foreach (var p in pages)
                for (int i = 0; i < codes.Length; i++)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + ComponentGalleryHarness.Looks[i].style + "_" + ComponentGalleryHarness.Looks[i].mode + "_phone";
                    System.IO.File.Copy(System.IO.Path.Combine(from, stem + ".png"), System.IO.Path.Combine(to, p + "_" + codes[i] + ".png"), true);
                    System.IO.File.Copy(System.IO.Path.Combine(from, stem + ".json"), System.IO.Path.Combine(to, p + "_" + codes[i] + ".json"), true);
                    n++;
                }
            Assert.AreEqual(pages.Length * codes.Length, n, "every page in the four looks, with its rects");
        }

        [UnityTest]
        public IEnumerator SubRowFrame_TheLightCloseSitsOnTheLine_ARealTapClosesTheRow()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            _harness.Study.Plain = false;
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                _harness.Show(ComponentGalleryHarness.Page.DemoV12SubRow, look);
                for (int f = 0; f < 4; f++) yield return null;
                string where = ComponentGalleryHarness.Looks[look].style + " " + ComponentGalleryHarness.Looks[look].mode;
                var row = root.Q<SubRowView>("v12-subrow");
                Assert.IsNotNull(row, where + ": precondition: the Media kinds' Sub-row");
                Assert.AreEqual(DisplayStyle.Flex, row.SecondRow.resolvedStyle.display, where + ": precondition: the row shows");
                Assert.AreEqual(4, row.Kinds.Count, where + ": precondition: Gallery, Then & now, 3D, 360°");
                Assert.IsTrue(row.Kinds.All(k => k.Face == "" && k.Light), where + ": the kinds are level-3 light discs (KIT-U4A)");
                if (look < 2) Assert.Greater(row.Arc.Drawn, 0f, where + ": Premium draws its top line with the one line part");
                var close = row.Chevron;
                Assert.AreEqual(TsChevron.Secondary, close.Form, where + ": the Secondary chevron (AT-75)");
                var disc = close.Q(className: TsIconButton.Block + "__disc");
                Assert.IsNotNull(disc, where + ": precondition: its disc");
                Assert.AreEqual(1f, close.resolvedStyle.opacity, 0.01f, where + ": the ⌄ clearly there, its glyph whole (d06)");
                Assert.IsTrue(disc.ClassListContains(TsSurface.Level + "--light"), where + ": its disc the level-3 light disc (KIT-U4A: the chevron sits on the line as a light disc, AT-277)");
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
    }
}
