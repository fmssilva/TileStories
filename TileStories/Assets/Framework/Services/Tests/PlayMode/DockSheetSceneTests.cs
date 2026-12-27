// The dock (TsSheet) on the Sheet page, real touches, real panel.
// Free height (slow drag rests, flick snaps, handle tap toggles block and half), Peek 3 cm, the thin head's measures (MD-650), its Top bar In panel
// (U-KIT-DOCKHEAD): one line, the filters flat under line A raising it to show a row and back, ‹ closing them first; the progress edge, the end discs.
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
    [Category("Services")]
    public class DockSheetSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private const float Slack = 0.6f;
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
            _harness.Show(ComponentGalleryHarness.Page.Sheet, 0);
            _root = _harness.GetComponent<UIDocument>().rootVisualElement;
            for (int i = 0; i < 6; i++) yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterDockSheetTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private IEnumerator Show(string name, System.Action<TsSheet> got)
        {
            var dock = _root.Q<TsSheet>(name);
            Assert.IsNotNull(dock, "precondition: the page shows " + name);
            _root.Q<ScrollView>().ScrollTo(dock.parent);
            for (int i = 0; i < 4; i++) yield return null;
            got(dock);
        }

        private static VisualElement Grab(TsSheet dock) => dock.Surface.Q("grabber");

        private IEnumerator Drag(TsSheet dock, float dy, int steps, float seconds)
        {
            int first = Time.frameCount;
            dock.Motion.Drag.Clock = () => (Time.frameCount - first) * seconds;
            yield return CardTestInput.DragFrom(dock.panel, Grab(dock).worldBound.center, new Vector2(0f, dy), steps);
        }

        private IEnumerator Settled()
        {
            float until = Time.realtimeSinceStartup + 0.6f;
            for (int i = 0; i < 30 || Time.realtimeSinceStartup < until; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator ASlowDrag_RestsWhereTheFingerLeftIt_AFlickSnaps()
        {
            TsSheet dock = null;
            yield return Show("sheet-controls", d => dock = d);
            float from = dock.Motion.TargetHeight;
            Assert.AreEqual(DockHeightRule.ToPt(ComponentGallerySheet.FreeCm), from, Slack, "precondition: the block's own 3.6 cm");
            yield return Drag(dock, -18f, 10, 0.1f);
            yield return Settled();
            Assert.AreEqual(from + 18f, dock.Motion.TargetHeight, Slack, "free height: rests between 3 cm and half, where it was let go");
            Assert.AreEqual(from + 18f, dock.Surface.layout.height, Slack, "the surface stands at that height");
            Assert.AreEqual((from + 18f) / DockHeightRule.PtPerCm, dock.HeightCm("demo"), 0.02f, "kept for the block this visit");
            yield return Drag(dock, -20f, 2, 0.005f);
            yield return Settled();
            Assert.AreNotEqual(SheetStopRule.Stop.Peek, dock.Motion.Stop, "a flick up snaps to a stop above");
            Assert.AreEqual(dock.Motion.Stops.HeightOf(dock.Motion.Stop), dock.Surface.layout.height, Slack, "at that stop's height, not where it was let go");
        }

        [UnityTest]
        public IEnumerator ADrag_2PtAboveTheRow_MovesTheDock_NotAButton()
        {
            TsSheet dock = null;
            yield return Show("sheet-controls", d => dock = d);
            float from = dock.Motion.TargetHeight;
            var row = dock.HeadLine.worldBound;
            int first = Time.frameCount;
            dock.Motion.Drag.Clock = () => (Time.frameCount - first) * 0.1f;
            var at = new Vector2(row.xMin + 24f, row.yMin - 2f);
            var picked = dock.panel.Pick(at);
            Assert.AreEqual("gap", picked?.name, "2 pt over the row: the head's gap strip, the drag's, not a button's touch target (" + picked?.worldBound + ", row " + row + ")");
            yield return CardTestInput.DragFrom(dock.panel, at, new Vector2(0f, -18f), 10);
            yield return Settled();
            Assert.AreEqual(from + 18f, dock.Motion.TargetHeight, Slack, "the 6 pt over the row is the drag's (MD-650)");
        }

        [UnityTest]
        public IEnumerator TheHandleTap_TogglesTheBlocksHeightAndHalf()
        {
            TsSheet dock = null;
            yield return Show("sheet-controls", d => dock = d);
            yield return CardTestInput.Tap(dock.panel, Grab(dock).worldBound.center);
            yield return Settled();
            Assert.AreEqual(dock.Motion.Stops.Half, dock.Surface.layout.height, Slack, "a tap: the block's height -> half");
            yield return CardTestInput.Tap(dock.panel, Grab(dock).worldBound.center);
            yield return Settled();
            Assert.AreEqual(DockHeightRule.ToPt(ComponentGallerySheet.FreeCm), dock.Surface.layout.height, Slack, "again: back to the block's");
        }

        [UnityTest]
        public IEnumerator Peek_Is3Cm_PulledUnderItSpringsBack()
        {
            TsSheet dock = null;
            yield return Show("sheet-peek", d => dock = d);
            float floor = DockHeightRule.ToPt(DockHeightRule.FloorCm);
            Assert.AreEqual(floor, dock.Surface.layout.height, Slack, "Peek 3 cm (MD-164)");
            yield return Drag(dock, floor * 0.6f, 10, 0.1f);
            yield return Settled();
            Assert.AreEqual(floor, dock.Surface.layout.height, Slack, "no close listener: it springs back to its floor");
        }

        [UnityTest]
        public IEnumerator TheThinHead_Measures()
        {
            TsSheet dock = null;
            yield return Show("sheet-media", d => dock = d);
            var surface = dock.Surface.worldBound;
            var bar = Grab(dock).Q(className: TsGrabber.Block + "__bar").worldBound;
            Assert.AreEqual(36f, bar.width, Slack, "the handle 36 pt wide");
            Assert.AreEqual(4f, bar.height, Slack, "and 4 pt high");
            Assert.AreEqual(4f, bar.yMin - surface.yMin, Slack + 1f, "4 pt from the top (the top line counted)");
            var row = dock.HeadLine.worldBound;
            Assert.AreEqual(40f, row.height, Slack, "one 40 pt row");
            Assert.AreEqual(16f, row.xMin - surface.xMin, Slack, "sides 16 pt");
            Assert.AreEqual(16f, surface.xMax - row.xMax, Slack);
            Assert.AreEqual(18f, row.yMin - surface.yMin, Slack + 1f, "the row 6 pt under the 12 pt grab zone (MD-650)");
            Assert.AreEqual(66f, dock.contentContainer.worldBound.yMin - surface.yMin, Slack + 1f, "the content at 66 pt (MD-650)");
            TsSheet bare = null;
            yield return Show("sheet-none", d => bare = d);
            Assert.AreEqual(16f, bare.contentContainer.worldBound.yMin - bare.Surface.worldBound.yMin, Slack + 1f, "no row: the content at 16 pt");
        }

        [UnityTest]
        public IEnumerator TheHeadStates_OneLineHeld_AFadeIn_TheEdgeWhilePlaying()
        {
            TsSheet dock = null;
            yield return Show("sheet-controls", d => dock = d);
            yield return Settled();
            Assert.AreEqual("ctl-row", dock.HeadLine?.name, "PageControls held");
            var edge = dock.Surface.Q(className: TsSheet.EdgeClass);
            Assert.AreEqual(3f, edge.layout.height, Slack, "the 3 pt progress edge");
            Assert.AreEqual(dock.Surface.layout.width * 0.35f, edge.layout.width, 1f, "as far as the page played");
            dock.Head = DockHead.FilterRow;
            yield return null;
            Assert.AreEqual("md10-wall-seg", dock.HeadLine.Q<TsSegmented>()?.name, "the filters' line held in its place");
            Assert.Less(dock.HeadLine.resolvedStyle.opacity, 1f, "a fade in by the motion gate, not a cut");
            yield return Settled();
            Assert.AreEqual(1f, dock.HeadLine.resolvedStyle.opacity, 0.01f);
        }

        [UnityTest]
        public IEnumerator TheFiltersOpen_FlatUnderLineA_DockRisesToShowARow_BackClosesThemFirst_TheDockReturns()
        {
            TsSheet dock = null;
            yield return Show("sheet-low", d => dock = d);
            var page = new TsScrollPage("dock-page", "", 4);
            page.SetLine(dock.HeadLine);
            page.PlaceIn(PagePlace.World, dock);
            yield return Settled();
            float before = dock.Motion.TargetHeight;
            Assert.Less(before, dock.Motion.Stops.Half - 1f, "precondition: the block's height under Half");
            const float Row = 80f;
            TsFilterPanel panel = ComponentGallerySheet.Filters("dock-test");
            page.Panel(panel, () => page.Panel(null), () => Row);
            yield return Settled();
            Assert.IsTrue(panel.Flat, "flat on the dock's surface");
            var line = dock.Top.FiltersLine.worldBound;
            float above = line.center.y - dock.HeadLine.worldBound.yMax, below = panel.worldBound.yMin - line.center.y;
            Assert.Greater(above, 1f, "line A under the held line");
            Assert.AreEqual(above, below, Slack, "one gap each side of line A");
            Assert.Greater(dock.contentContainer.worldBound.yMin, panel.worldBound.yMax - Slack, "held in the head: the content below it, not under it");
            float room = dock.Surface.worldBound.yMax - dock.contentContainer.worldBound.yMin;
            bool full = dock.Surface.layout.height >= dock.Motion.Stops.Full - Slack;
            Assert.IsTrue(full || room >= Row - Slack, "the dock rose to show a row under the panel (or Full): room " + room);
            Assert.Greater(dock.Surface.layout.height, before, "it rose");
            page.Path.Back();
            yield return Settled();
            Assert.IsNull(dock.OpenPanel, "‹ closes the open filters first");
            Assert.AreEqual(before, dock.Surface.layout.height, Slack, "and the dock comes back to its earlier height");
            Assert.IsFalse(page.Path.BackInside(), "nothing left inside: the next ‹ is the page's");
            page.PlaceIn(PagePlace.Screen, (TsSheet)null);
            page.Root.RemoveFromHierarchy();
        }

        [UnityTest]
        public IEnumerator TheEndDiscs_OneColumn_8PtInsideTheRow()
        {
            TsSheet dock = null;
            yield return Show("sheet-animate", d => dock = d);
            var one = _root.Q<TsListRow>("row-1");
            var two = _root.Q<TsListRow>("row-2");
            var discOne = one.Q<TsIconButton>("row-1-play").Q(className: "ts-ibtn__disc").worldBound;
            var discTwo = two.Q<TsIconButton>("row-2-play").Q(className: "ts-ibtn__disc").worldBound;
            Assert.AreEqual(8f, one.worldBound.xMax - discOne.xMax, Slack, "8 pt inside the row's content edge (MD-393)");
            Assert.AreEqual(discOne.xMax, discTwo.xMax, Slack, "one column down the list");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_SheetPage()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Sheet }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-MD3b] " + written);
        }
    }
}
