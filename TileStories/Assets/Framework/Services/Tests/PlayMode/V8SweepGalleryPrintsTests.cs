// U-CL SWEEP gallery prints: Settings, the V8 frame, every kit page, the on-picture eyebrow.
// Settings = DemoSettings + Downloads (AT-202) with their census; kit pages for the kit index (TestEvidence/U-CL/sweep/kit/); DemoGuide's
// "See it as" shot as is, ink clear and hidden, for its contrast on the worst wall pixel (.../label/).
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
    public class V8SweepGalleryPrintsTests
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterV8SweepGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static readonly (ComponentGalleryHarness.Page Page, string Name)[] Pages =
        {
            (ComponentGalleryHarness.Page.DemoSettings, "settings_demo"),
            (ComponentGalleryHarness.Page.Downloads, "settings_downloads"),
            (ComponentGalleryHarness.Page.DemoV8, "v8_demo"),
        };

        [UnityTest, Explicit("prints")]
        public IEnumerator Sweep_SettingsAndV8([Values("before", "after")] string run)
        {
            string folder = "U-CL/sweep/" + run;
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (var (page, name) in Pages)
                    for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                    {
                        _harness.Show(page, look);
                        for (int f = 0; f < 12; f++) yield return null;
                        yield return new WaitForEndOfFrame();
                        string tag = name + "_" + ComponentGalleryHarness.Looks[look].style + "_" + ComponentGalleryHarness.Looks[look].mode;
                        var tex = ScreenCapture.CaptureScreenshotAsTexture();
                        try { File.WriteAllBytes(TestEvidence.PathFor(folder, tag + ".png"), tex.EncodeToPNG()); }
                        finally { Object.Destroy(tex); }
                        var boxes = SurfaceCensus.Take(new[] { (root, "screen") }, new Rect(0, 0, 390, 844));
                        Assert.Greater(boxes.Count, 0, tag + ": the census saw the page");
                        SurfaceCensus.Write(TestEvidence.PathFor(folder, tag + ".tsv"), name, tag.Substring(name.Length + 1), boxes);
                    }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_WordsOnThePicture_ForTheirContrast([Values("before", "after")] string run)
        {
            string folder = "U-CL/sweep/label/" + run;
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            using (new CardTestInput.FixedGameViewSize(390, 844))
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    _harness.Show(ComponentGalleryHarness.Page.DemoGuide, look);
                    for (int f = 0; f < 12; f++) yield return null;
                    var label = root.Query<TextElement>().Where(t => string.Equals(t.text, "See it as", System.StringComparison.OrdinalIgnoreCase) && t.ClassListContains("ts-type--on-picture")).First();
                    Assert.IsNotNull(label, "DemoGuide shows the on-picture eyebrow \"See it as\"");
                    string tag = ComponentGalleryHarness.Looks[look].style + "_" + ComponentGalleryHarness.Looks[look].mode;
                    var b = label.worldBound;
                    File.WriteAllText(TestEvidence.PathFor(folder, tag + ".txt"), string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1} {2} {3}", b.x, b.y, b.width, b.height));
                    foreach (var shot in new[] { "on", "clear", "off" })
                    {
                        label.style.color = shot == "clear" ? new StyleColor(Color.clear) : new StyleColor(StyleKeyword.Null);
                        label.style.visibility = shot == "off" ? new StyleEnum<Visibility>(Visibility.Hidden) : new StyleEnum<Visibility>(StyleKeyword.Null);
                        for (int f = 0; f < 3; f++) yield return null;
                        yield return new WaitForEndOfFrame();
                        var tex = ScreenCapture.CaptureScreenshotAsTexture();
                        try { File.WriteAllBytes(TestEvidence.PathFor(folder, tag + "_" + shot + ".png"), tex.EncodeToPNG()); }
                        finally { Object.Destroy(tex); }
                    }
                    label.style.color = new StyleColor(StyleKeyword.Null);
                    label.style.visibility = new StyleEnum<Visibility>(StyleKeyword.Null);
                }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_KitPages_ForTheIndex()
        {
            var pages = (ComponentGalleryHarness.Page[])System.Enum.GetValues(typeof(ComponentGalleryHarness.Page));
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (var page in pages)
                    for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                    {
                        _harness.Show(page, look);
                        for (int f = 0; f < 10; f++) yield return null;
                        yield return new WaitForEndOfFrame();
                        var tex = ScreenCapture.CaptureScreenshotAsTexture();
                        string tag = page + "_" + ComponentGalleryHarness.Looks[look].style + "_" + ComponentGalleryHarness.Looks[look].mode;
                        try { File.WriteAllBytes(TestEvidence.PathFor("U-CL/sweep/kit", tag + ".png"), tex.EncodeToPNG()); }
                        finally { Object.Destroy(tex); }
                    }
        }
    }
}
