// The inert wall by a real finger; the place-states print.
// The inert wall by a real finger on the LivingRoom scene: while a piece is held, a marker's tap does nothing. The same tap after the release opens On tap (the control); a place entering Placing holds the wall itself until it leaves.
// Through the Input System's touchscreen and the marker's uGUI click (as OnTapFlowTests), the flat wall (WorldSceneStage), phone portrait; a cluster, a show target, holds in holds.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldLayerHoldSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private readonly List<GameObject> _hidden = new();
        private System.IDisposable _hold;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            _hold?.Dispose();
            _hold = null;
            if (Session != null)
            {
                WorldLayer.Of(Session).Place(Place).Enter(PlaceState.Rest);
                OnTapHost.Of(Session).Close(false);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            if (Session != null) WorldStatesDemo.Reset(Session);
            SelectionEventBus.Clear();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            yield return null;
        }

        private MarkerView Marker() => Session.SpawnedMarkers.First(m => m != null && m.PoiId == Place);
        private OnTapHost Tap => OnTapHost.Of(Session);

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Stage() => WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.3f), _hidden);

        private IEnumerator TapMarker()
        {
            yield return Finger(Camera.main.WorldToScreenPoint(Marker().transform.position));
            yield return Frames(6);
        }

        [UnityTest]
        public IEnumerator WhileAPieceIsHeld_ARealTapOnAMarker_DoesNothing_AfterTheReleaseItOpensOnTap()
        {
            yield return Stage();
            var layer = WorldLayer.Of(Session);
            _hold = layer.Hold();
            Assert.IsTrue(layer.Inert, "held: the wall is inert");
            yield return TapMarker();
            Assert.IsNull(Tap.OpenPoiId, "inert: the marker's tap opened no On tap");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "inert: and selected nothing");

            _hold.Dispose();
            _hold = null;
            Assert.IsFalse(layer.Inert, "released");
            yield return TapMarker();
            Assert.AreEqual(Place, Tap.OpenPoiId, "the same real tap now opens On tap (the control)");
            Tap.Close(false);
            yield return Frames(2);

            var group = layer.Place(Place);
            group.Enter(PlaceState.Placing);
            Assert.IsTrue(layer.Inert, "a place placing a piece holds the wall itself");
            yield return TapMarker();
            Assert.IsNull(Tap.OpenPoiId, "placing: the tap does nothing");
            group.Enter(PlaceState.Rest);
            Assert.IsFalse(layer.Inert, "leaving Placing releases it");
        }

        [UnityTest]
        public IEnumerator WhileHeld_AClusterTap_AndAShowTargetGo_DoNothing_AHoldInAHold_LeavingDropsEveryHold()
        {
            yield return Stage();
            var layer = WorldLayer.Of(Session);
            var go = new GameObject("test cluster");
            go.transform.SetParent(Session.transform, false);
            go.AddComponent<MarkerClusterView>();
            var cluster = go.AddComponent<MarkerClusterSelectable>();
            typeof(MarkerClusterView).GetField("_memberPoiIds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(go.GetComponent<MarkerClusterView>(), new HashSet<string> { Place });
            int clusters = 0;
            System.Action<IReadOnlyList<string>> count = _ => clusters++;
            SelectionEventBus.OnClusterSelected += count;
            try
            {
                var show = new WallShowTargets(() => Session).Resolve(null, new ShowTarget.Segment(ShowTarget.Wall, Place), out string error);
                Assert.IsNotNull(show, error);
                Assert.IsTrue(show.InView, "precondition: the place in view");

                var outer = layer.Hold();
                var inner = layer.Hold();
                cluster.OnPointerClick(null);
                Assert.AreEqual(0, clusters, "inert: a cluster's tap reports nothing");
                Assert.IsFalse(show.Reach.Go(), "inert: a show target's go selects nothing");
                Assert.IsNull(SelectionEventBus.CurrentPoiId);
                inner.Dispose();
                Assert.IsTrue(layer.Inert, "a hold inside a hold: the outer one still holds");
                outer.Dispose();
                Assert.IsFalse(layer.Inert, "both released");
                cluster.OnPointerClick(null);
                Assert.AreEqual(1, clusters, "released: the cluster's tap reports its members (the control)");
                Assert.IsTrue(show.Reach.Go(), "and the show target selects its place");
                Assert.AreEqual(Place, SelectionEventBus.CurrentPoiId);
                SelectionEventBus.Clear();

                var late = layer.Hold();
                layer.Place(Place).Enter(PlaceState.Placing);
                Assert.IsTrue(layer.Inert);
                layer.LeaveTheWall();
                Assert.IsFalse(layer.Inert, "leaving the wall drops every hold");
                Assert.AreEqual(PlaceState.Rest, layer.Place(Place).State, "and every place rests");
                late.Dispose();
                Assert.IsFalse(layer.Inert, "a hold from before the leave releases nothing twice");
                var next = layer.Hold();
                Assert.IsTrue(layer.Inert, "the next visit holds again");
                next.Dispose();
                Assert.IsFalse(layer.Inert);
            }
            finally
            {
                SelectionEventBus.OnClusterSelected -= count;
                Object.Destroy(go);
            }
        }

        [UnityTest]
        public IEnumerator TheStatesStage_OneScenePerState_PremiumLight()
        {
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Stage();
            var layer = WorldLayer.Of(Session);
            int n = 0;
            foreach (var state in PlaceGroupRule.States)
            {
                var group = WorldStatesDemo.Show(Session, state, Place);
                Assert.IsNotNull(group, "the stage puts " + Place + " in " + state);
                Assert.AreEqual(state, group.State);
                Assert.AreEqual(PlaceGroupRule.Of(state).Inert, layer.Inert, state + ": the wall inert as the rule says");
                if (PlaceGroupRule.Of(state).OnTap == PlaceSeen.Shown) Assert.AreEqual(Place, Tap.OpenPoiId, "On tap open");
                if (state == PlaceState.Inside) Assert.IsNotNull(group.Panel, "the card on the wall in the place's one container");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                try { File.WriteAllBytes(TestEvidence.PathFor("Wall", "WorldStates_" + (++n) + "_" + state + ".png"), tex.EncodeToPNG()); }
                finally { Object.Destroy(tex); }
            }
            WorldStatesDemo.Reset(Session);
            Assert.IsFalse(layer.Inert, "the stage leaves the wall at rest");
        }
    }
}
