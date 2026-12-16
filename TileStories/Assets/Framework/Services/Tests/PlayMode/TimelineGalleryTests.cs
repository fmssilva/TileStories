using System.Collections;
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
    // TsTimeline on the Component Gallery's Timeline page, laid out on the real panel (Premium light).
    // md-11's lanes: a closed lane is one line, the now lane's card holds its tiles under the same line, each ring sits on its lane's line;
    // ScrollToLane brings a lane under the now line without NowPicked; a visitor's scroll that crosses a lane raises it once.
    [Category("Services")]
    public class TimelineGalleryTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;
        private VisualElement _root;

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
            _harness.Show(ComponentGalleryHarness.Page.Timeline, 0);
            _root = _harness.GetComponent<UIDocument>().rootVisualElement;
            for (int i = 0; i < 4; i++) yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTimelineGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private TsTimeline Find(string name)
        {
            var t = _root.Q<TsTimeline>(name);
            Assert.IsNotNull(t, "precondition: the page shows " + name);
            return t;
        }

        [UnityTest]
        public IEnumerator ClosedLanes_AreOneLine_TheNowLaneHoldsItsTiles_EachRingOnItsLine()
        {
            var t = Find("tl-lanes");
            var closed = t.LaneList[0];
            var open = t.LaneList[2];
            float line = closed.Name.worldBound.height;
            Assert.Greater(line, 0f, "precondition: laid out");
            Assert.Less(closed.Card.worldBound.height, line * 3f, "a closed lane is one line in its pill");
            Assert.Greater(open.Card.worldBound.height, closed.Card.worldBound.height * 2f, "the now lane opens with its tiles");
            Assert.Greater(open.Content.worldBound.yMin, open.Head.worldBound.yMax - 1f, "the tiles under the title line");
            foreach (var lane in t.LaneList)
                Assert.AreEqual(lane.Head.worldBound.center.y, lane.Ring.worldBound.center.y, 3f, lane.Label.text + ": its ring on its line");
            Assert.AreEqual(t.Rail.worldBound.center.x, closed.Ring.worldBound.center.x, 1f, "the rings sit on the rail");
            Assert.Less(closed.Card.resolvedStyle.borderTopWidth, open.Card.resolvedStyle.borderTopWidth, "the now lane's accent ring is the chosen border");
            yield return null;
        }

        [UnityTest]
        public IEnumerator ScrollToLane_BringsItUnderTheLine_WithoutNowPicked_AVisitorScrollPicksOnce()
        {
            var t = Find("tl-lanes");
            int picked = 0, last = -1;
            t.NowPicked += lane => { picked++; last = lane; };
            t.ReduceMotion = true;
            t.ScrollToLane(4, true);
            for (int i = 0; i < 4; i++) yield return null;
            Assert.AreEqual(4, t.Now);
            Assert.AreEqual(4, t.LaneUnderLine(), "the lane sits under the now line");
            Assert.AreEqual(0, picked, "a ScrollToLane is never the visitor's");
            var scroll = t.GetFirstAncestorOfType<ScrollView>();
            float y = scroll.scrollOffset.y;
            float step = t.NowLine.worldBound.center.y - t.LaneList[3].Box.worldBound.center.y;
            scroll.scrollOffset = new Vector2(0f, y - step);
            for (int i = 0; i < 4; i++) yield return null;
            Assert.AreEqual(1, picked, "one pick for one lane crossed (scroll " + y + " -> " + scroll.scrollOffset.y + ", now " + t.Now + ", under " + t.LaneUnderLine() + ")");
            Assert.AreEqual(3, last);
            Assert.AreEqual(3, t.Now);
            Assert.AreEqual(3, t.LaneUnderLine(), "the anchor keeps the new now lane under the line while the lanes resize");
        }

        [UnityTest]
        public IEnumerator AGlide_ArrivesOverItsDuration_ReduceMotionJumps()
        {
            var t = Find("tl-lanes");
            t.ReduceMotion = false;
            t.ScrollToLane(5, true);
            yield return null;
            yield return null;
            Assert.IsTrue(t.Gliding, "a glide is under way");
            // - the glide runs on the clock (--ts-timeline-glide-ms 360), not on frames: an unthrottled run draws a frame every ~2 ms
            var clock = System.Diagnostics.Stopwatch.StartNew();
            while (t.Gliding && clock.ElapsedMilliseconds < 2000) yield return null;
            Assert.IsFalse(t.Gliding);
            Assert.AreEqual(5, t.LaneUnderLine());
            t.ReduceMotion = true;
            t.ScrollToLane(1, true);
            yield return null;
            yield return null;
            Assert.IsFalse(t.Gliding, "Reduce Motion: a jump");
            Assert.AreEqual(1, t.LaneUnderLine());
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TimelinePage()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Timeline }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-MD5b] " + written);
        }
    }
}
