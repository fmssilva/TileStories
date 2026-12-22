// The inert wall by a real finger; the place-states print.
// The inert wall by a real finger on the LivingRoom scene: while a piece is held, a marker's tap does nothing. The same tap after the release opens On tap (the control); a place entering Placing holds the wall itself until it leaves.
// Through the Input System's touchscreen and the marker's uGUI click (as OnTapFlowTests), the flat wall, phone portrait.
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

        private IEnumerator Stage()
        {
            Assert.IsNotNull(OnTapHost.Actions, "precondition: the app composed On tap at boot");
            TileStories.Data.AppScreensSettings screens = null;
            var read = Session.Documents.Read(TileStories.AppShell.AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, TileStories.AppShell.AppLaunchHost.Picture(Session, screens));
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(4);
            var flat = WallArSessionHost.Of(Session).FlatView;
            for (int i = 0; i < 4; i++)
            {
                Vector2 px = Camera.main.WorldToScreenPoint(Marker().transform.position);
                flat.Pan(new Vector2(Screen.width * 0.5f, Screen.height * 0.3f) - px);
                yield return Frames(2);
            }
            Vector2 seen = Camera.main.WorldToScreenPoint(Marker().transform.position);
            foreach (var m in Session.SpawnedMarkers)
                if (m != null && m.PoiId != Place && m.gameObject.activeSelf && Vector2.Distance(Camera.main.WorldToScreenPoint(m.transform.position), seen) < 30f)
                {
                    _hidden.Add(m.gameObject);
                    m.gameObject.SetActive(false);
                }
            Assert.IsTrue(seen.x > 4 && seen.x < Screen.width - 4 && seen.y > 30 && seen.y < Screen.height - 30, "precondition: the place on the screen: " + seen);
        }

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
