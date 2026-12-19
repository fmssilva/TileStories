// U-CL KIT-U2: the App tab's demo screen at level 2 over the three walls -- its prints with rects, and each part wearing the lines LineRule
// picks for its look (outline in Premium, the brush in Playful, the light line, the disc arc, the chosen ring, the CTA and state halos).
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
    public class LinesLevelSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private static readonly ComponentGalleryHarness.Page[] Walls =
            { ComponentGalleryHarness.Page.DemoLevel2, ComponentGalleryHarness.Page.DemoLevel2Sun, ComponentGalleryHarness.Page.DemoLevel2Dark };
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterLinesLevelTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Level2_FourLooks_ThreeWalls()
        {
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-KIT-U2", "unity");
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
        public IEnumerator Level2_EachPartWearsItsLines_InEveryLook()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                _harness.Show(ComponentGalleryHarness.Page.DemoLevel2, look);
                for (int f = 0; f < 4; f++) yield return null;
                var (style, mode) = ComponentGalleryHarness.Looks[look];
                bool playful = style == "playful";
                string where = style + " " + mode;
                LinePick Pick(string name) => root.Q(name).Q<TsVolume>().Pick ?? throw new AssertionException(where + ": " + name + " has no line pick");
                Assert.AreEqual(playful ? LineOutline.None : LineOutline.Normal, Pick("panel").Outline, where + ": n1 outline in Premium, the brush in Playful");
                Assert.AreEqual(playful ? LineOutline.None : LineOutline.Fine, Pick("filters").Outline, where + ": n2 the fine outline");
                Assert.AreEqual(playful ? HandWeight.Normal : HandWeight.None, Pick("panel").Hand, where + ": the panel's brush");
                Assert.AreEqual(playful ? HandWeight.Fine : HandWeight.None, Pick("timeline").Hand, where + ": a sunk face's brush is the fine one");
                Assert.AreEqual(HaloKind.Cta, Pick("live").Halo, where + ": the Guide's live bar wears the CTA halo");
                Assert.AreEqual(HaloKind.State, Pick("notice").Halo, where + ": the notice wears the state halo");
                Assert.AreEqual(LineRing.Chosen, Pick("field").Ring, where + ": the chosen field wears the accent ring");
                Assert.AreEqual(GlintForm.Panel, Pick("search").Glint, where + ": a raised bar wears the light line");
                Assert.AreEqual(GlintForm.Disc, Pick("disc").Glint, where + ": a raised disc wears the 10 o'clock arc");
                var frame = root.Q("panel").Q<TsRoughFrame>();
                Assert.AreEqual(playful, frame.Spec != null, where + ": the hand line draws only in Playful");
                Assert.IsTrue(root.Q("panel").Q<TsVolume>().LayerCount > 0, where + ": the panel's volume holds its layers");
            }
        }
    }
}
