// The Helpers demo page (1.2.5) in the gallery: four looks, both walls.
// Every state drawn in each look over both walls, the motion lanes at their pinned times, one frame-cost line.
// Prints (Explicit): Page.Helpers / HelpersDark × 4 looks → TestEvidence/DesignSystem/helpers*_phone.png.
using System.Collections;
using System.Diagnostics;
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
    public class HelpersPrintsSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private static readonly string[] Frames =
            { "helpers-right", "helpers-corner", "helpers-dock", "helpers-pair", "helpers-lengths", "helpers-rim", "helpers-peak-25", "helpers-peak-35", "helpers-peak-50", "helpers-beacon", "helpers-motion" };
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
            Helpers.ResetStaticState();
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterHelpersTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static EdgeIndicatorView[] EdgesIn(VisualElement frame) => frame.Query<EdgeIndicatorView>().ToList().ToArray();

        [UnityTest]
        public IEnumerator EveryState_IsDrawn_InEveryLook_OnBothWalls()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (var page in new[] { ComponentGalleryHarness.Page.Helpers, ComponentGalleryHarness.Page.HelpersDark })
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    _harness.Show(page, look);
                    for (int f = 0; f < 8; f++) yield return null;
                    string where = page + " " + string.Join(" ", ComponentGalleryHarness.Looks[look]);
                    foreach (string name in Frames)
                    {
                        var frame = root.Q(name);
                        Assert.IsNotNull(frame, where + ": " + name);
                        var area = frame.layout;
                        foreach (var edge in EdgesIn(frame))
                        {
                            Assert.AreNotEqual(EdgeSide.None, edge.Side, where + " " + name + " " + edge.name + ": shown");
                            Assert.That(edge.ChevronAt.x, Is.InRange(0f, area.width), where + " " + name + " " + edge.name + ": the run inside the frame");
                            Assert.That(edge.ChevronAt.y, Is.InRange(0f, area.height), where + " " + name + " " + edge.name + ": the run inside the frame");
                            Assert.GreaterOrEqual(edge.ChevronGold.a, 0.99f, where + " " + name + ": the gold chevron");
                        }
                    }
                    var lengths = EdgesIn(root.Q("helpers-lengths")).Select(e => e.RunLength).ToArray();
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 5 }, lengths, where + ": the run lengths 1 · 2 · 3 · 5");
                    Assert.AreEqual(2, EdgesIn(root.Q("helpers-pair")).Length, where + ": phone and person");
                    Assert.IsTrue(EdgesIn(root.Q("helpers-pair")).Single(e => e.Pair).Paired, where + ": the person follows the phone's side");
                    Assert.AreEqual(HelperLookRule.Rim, EdgesIn(root.Q("helpers-rim")).Single().EdgeLight, where + ": the rim form");
                    Assert.AreEqual(new[] { 0.25f, 0.35f, 0.5f }, new[] { "25", "35", "50" }.Select(k => EdgesIn(root.Q("helpers-peak-" + k)).Single().PeakNow).ToArray(), where + ": the three peak options");
                    Assert.AreEqual(0.35f, EdgesIn(root.Q("helpers-right")).Single().PeakNow, 1e-4f, where + ": the token's peak by default");
                    var beacon = root.Q("helpers-beacon").Q<TsMiniPlan>();
                    Assert.IsNotNull(beacon?.BeaconView, where + ": the beacon on the mini-plan");
                    Assert.AreEqual(look >= 2, beacon.BeaconView.Star, where + ": Premium disc, Playful star");
                    Assert.AreEqual(2, HelperBeacon.Ripples, "two ripples");
                    var motion = EdgesIn(root.Q("helpers-motion"));
                    Assert.AreEqual(4, motion.Length, where + ": four motion lanes");
                    Assert.Greater(motion[0].RunAlpha(0), motion[0].RunAlpha(1), where + ": Full .09, the first lit first");
                    Assert.Greater(motion[1].RunAlpha(1), motion[1].RunAlpha(0) - 0.5f, where + ": Full .27, the light moved on");
                    foreach (int still in new[] { 2, 3 })
                        Assert.AreEqual((0.42f, 1f), (motion[still].RunAlpha(0), motion[still].RunAlpha(1)), where + ": lane " + still + " holds the still form");
                }
        }

        [UnityTest]
        public IEnumerator TheFrameCost_OfTheLiveHelpers_IsWritten()
        {
            _harness.Show(ComponentGalleryHarness.Page.Helpers, 0);
            for (int f = 0; f < 8; f++) yield return null;
            int live = Helpers.Of(ComponentGalleryHelpers.Owner).Count();
            Assert.GreaterOrEqual(live, 6, "at least six live helpers on the page");
            var clock = Stopwatch.StartNew();
            const int frames = 60;
            for (int f = 0; f < frames; f++) yield return null;
            double ms = clock.Elapsed.TotalMilliseconds / frames;
            string line = "helpers page, " + live + " live helpers, Editor Play Mode: " + ms.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + " ms per frame";
            UnityEngine.Debug.Log(line);
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-HELPERS-1");
            Directory.CreateDirectory(to);
            File.WriteAllText(Path.Combine(to, "frame_cost.txt"), line + "\n");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_BothWalls_FourLooks()
        {
            var pages = new[] { ComponentGalleryHarness.Page.Helpers, ComponentGalleryHarness.Page.HelpersDark };
            string written = "";
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            Assert.AreEqual(8, written.Split(' ', System.StringSplitOptions.RemoveEmptyEntries).Length, "two walls × four looks: " + written);
        }
    }
}
