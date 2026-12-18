// The demo pages: every page's prints with its kit elements' rects (KIT-AUDIT); the Sub-row frame's close sits on its line and a real tap closes it.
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

        // AT-261 (U-CL KIT-AUDIT): every demo page x4 with its kit elements' rects, for the ontology's Unity crops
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
    }
}
