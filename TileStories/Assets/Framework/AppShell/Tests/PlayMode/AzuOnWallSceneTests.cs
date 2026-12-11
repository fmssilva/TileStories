// Azu on the wall (U-DC21; DC-178, DC-191, DC-197, LY2-08) on the real LivingRoom scene, the flat wall (no AR): the guide shows a
// place on the wall (w:<place>). Playful, Azu leaves his corner, walks with the comet behind him, stops beside the marker (never over
// it, its name or the corners) and points; off the screen he leans on the exit edge beside the edge guide; Premium he stays home and
// looks; Reduce Motion he appears there; an open guide panel takes him (he gives way). The prints are the round's visual walk
// (TestEvidence/U-DC21/<what>_<look>.png).
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class AzuOnWallSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static MainScreenHost Main => MainScreenHost.Current;
        private AzuWorldView Azu => WorldLayer.Of(Session).Azu;
        private ChosenPlaceGuide Guide => WorldLayer.Of(Session).Chosen;
        private ShowNode _node;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            _node?.Clear();
            _node = null;
            WorldLayer.Of(Session)?.Chosen.Clear();
            ThemeController.SetMotion(MotionLevel.Follow, false);
            if (AppScreens.Router != null)
                foreach (var o in AppScreens.Router.State.Overlays.ToList()) AppScreens.Router.Close(o);
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
            for (int i = 0; i < 120 && Main != null && Main.Presence.Jump.Playing; i++) yield return null;
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Until(System.Func<bool> what, string why, float cap = 6f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!what() && Time.realtimeSinceStartup - t0 < cap) yield return null;
            Assert.IsTrue(what(), why);
        }

        private static string Look(string style, string mode)
        {
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private static IEnumerator Print(string name, float settle = 0.2f)
        {
            yield return new WaitForSecondsRealtime(settle);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor("U-DC21", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(4);
        }

        // The marker brought to the viewport point (vx, vy; 0-1 from the bottom left, outside = off the screen) by moving the camera
        private IEnumerator Put(MarkerView m, float vx, float vy)
        {
            for (int i = 0; i < 3; i++)
            {
                var at = m.transform.position;
                float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
                Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(vx, vy, d));
                yield return Frames(2);
            }
            yield return Frames(3);
        }

        // The guide shows the place on the wall (the show path's leaf: w:<place>)
        private void ShowThePlace()
        {
            var nodes = AppShowTargets.Build().Resolve("w:" + Place, "", out string error);
            Assert.IsNotNull(nodes, error);
            _node = nodes[nodes.Count - 1];
            Assert.IsTrue(_node.Show(""), "shown");
        }

        private SpotBox MarkerSeen(MarkerView m)
        {
            var f = ScreenFrame.Of(Cam);
            var vp = Cam.projectionMatrix * Cam.worldToCameraMatrix;
            var q = ChosenPlaceGuide.MarkerBox(m, Session.MarkerSpawnRoot)
                .Select(c => WorldShowFrameRule.Project(c, vp, Cam.pixelWidth, Cam.pixelHeight, f.PtPerPx)).ToList();
            double x0 = q.Min(p => p.X), y0 = q.Min(p => p.Y);
            return new SpotBox(x0, y0, q.Max(p => p.X) - x0, q.Max(p => p.Y) - y0);
        }

        [UnityTest]
        public IEnumerator Playful_LeavesHome_WalksWithTheComet_StopsBesideTheMarker_Points_OffTheScreen_LeansOnTheEdge()
        {
            yield return FlatWall();
            var marker = Marker(Place);
            yield return Put(marker, 0.55f, 0.55f);
            foreach (string mode in new[] { "light", "dark" })
            {
                string look = Look("playful", mode);
                yield return Frames(4);
                Assert.IsTrue(Azu.Seen, "he stands home on the main AR screen");
                Assert.AreEqual(AzuWorldKind.Home, Azu.Place.Kind);
                Assert.AreEqual(MascotPlace.Home, Main.Presence.Place);
                Assert.Less(Azu.Box.X + Azu.Box.W / 2, 390 / 2f, "home: the left corner");
                Assert.GreaterOrEqual(Azu.Box.H * AzuWorldSpot.SeenShare, AzuWorldSpot.FloorPt - 0.5, "LY2-08: at least 56 pt seen");
                var home = Azu.Box;
                yield return Print("0_home_" + look, 0.1f);

                ShowThePlace();
                yield return Frames(3);
                Assert.IsTrue(Azu.Walking, "Playful: he walks (" + Azu.Place.Kind + ", reach " + Azu.ReachPt + ", seen " + Azu.SeenPt + ", walks " + Azu.Walks() + ", guiding " + Guide.Guiding + ")");
                Assert.IsTrue(Azu.Out);
                Assert.AreEqual(MascotPlace.Wall, Main.Presence.Place, "the one Azu is on the wall");
                Assert.AreEqual(AzuWorldSpot.Walk, Azu.Pose);
                yield return Print("1_walk_a_" + look, 0.25f);
                Assert.Greater(Azu.Trail.Path.Count, 1, "the comet behind him");
                Assert.AreNotEqual(home.ToString(), Azu.Box.ToString(), "home empty: he left");
                yield return Print("1_walk_b_" + look, 0.25f);
                yield return Until(() => Azu.Arrived, "arrived", 6f);
                Assert.AreEqual(AzuWorldKind.Beside, Azu.Place.Kind);
                Assert.AreEqual(AzuWorldSpot.Point, Azu.Pose);
                var seen = MarkerSeen(marker);
                Assert.IsFalse(WorldSpotRule.Hit(Azu.Box, seen, 0), "never over the marker: " + Azu.Box + " vs " + seen);
                var frame = Guide.FrameView.Target;
                Assert.IsTrue(frame.HasValue, "the corners on the marker");
                Assert.IsFalse(WorldSpotRule.Hit(Azu.Box, new SpotBox(frame.Value.x, frame.Value.y, frame.Value.width, frame.Value.height), 0), "never over the corners");
                Assert.AreEqual(seen.X + seen.W / 2 < Azu.Box.X + Azu.Box.W / 2, Azu.FacesLeft, "facing the marker");
                yield return Print("2_arrived_" + look, 0.05f);
                yield return new WaitForSecondsRealtime(AzuWorldView.TrailFadeS + 0.1f);
                Assert.AreEqual(0, Azu.Trail.Path.Count, "the comet gone: nothing stays");
                yield return Print("3_trail_gone_" + look, 0.05f);

                // - off the screen: he leans on the right edge beside the edge guide
                yield return Put(marker, 1.6f, 0.55f);
                yield return Until(() => Azu.Arrived && Azu.Place.Kind == AzuWorldKind.Edge, "at the edge: " + Azu.Place.Kind);
                Assert.AreEqual(EdgeSide.Right, Azu.Place.Edge);
                Assert.AreEqual(EdgeSide.Right, Guide.Indicator.Side, "the chevron and the glow at that edge");
                Assert.Greater(Azu.Box.X + Azu.Box.W, 390 - 16, "leaning past the band's edge");
                yield return Print("4_edge_" + look);

                // - cleared: he walks home
                yield return Put(marker, 0.55f, 0.55f);
                _node.Clear();
                yield return Until(() => !Azu.Out, "back home");
                Assert.AreEqual(MascotPlace.Home, Main.Presence.Place);
                yield return Put(marker, 0.55f, 0.55f);
            }
        }

        [UnityTest]
        public IEnumerator Premium_StaysHome_LooksTowardTheMarker_ReduceMotion_Appears_AnOpenPanelTakesHim()
        {
            yield return FlatWall();
            var marker = Marker(Place);
            yield return Put(marker, 0.6f, 0.55f);
            foreach (string mode in new[] { "light", "dark" })
            {
                string look = Look("premium", mode);
                yield return Frames(4);
                ShowThePlace();
                yield return Frames(6);
                Assert.IsTrue(Azu.Seen);
                Assert.AreEqual((AzuWorldKind.Home, AzuWorldSpot.Look), (Azu.Place.Kind, Azu.Pose), "DC-197: Premium stays home and looks");
                Assert.IsFalse(Azu.Out);
                Assert.IsFalse(Azu.FacesLeft, "home at the left, the marker at his right");
                Assert.AreEqual(MascotPlace.Home, Main.Presence.Place);
                yield return Print("5_premium_look_" + look);
                yield return Put(marker, 1.6f, 0.55f);
                Assert.AreEqual(AzuWorldKind.Home, Azu.Place.Kind, "off the screen: still home; the edge guide guides");
                Assert.AreEqual(EdgeSide.Right, Guide.Indicator.Side);
                yield return Print("5_premium_off_" + look);
                yield return Put(marker, 0.6f, 0.55f);
                _node.Clear();
                yield return Frames(3);
            }

            // - Reduce Motion, Playful: he appears beside it, no walk, no comet
            Look("playful", "light");
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            yield return Frames(4);
            ShowThePlace();
            yield return Frames(2);
            Assert.IsTrue(Azu.Arrived && !Azu.Walking, "appears there");
            Assert.AreEqual(AzuWorldKind.Beside, Azu.Place.Kind, "reach " + Azu.ReachPt + ", walks " + Azu.Walks());
            Assert.AreEqual(0, Azu.Trail.Path.Count, "no comet");
            yield return Print("6_reduce_motion_playful_light");
            ThemeController.SetMotion(MotionLevel.Follow, false);

            // - the guide's panel opens: he gives way (the panel's head holds him; no figure on the wall)
            AppScreens.Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return Frames(6);
            Assert.AreEqual(MascotPlace.Panel, Main.Presence.Place, "the open panel holds him");
            Assert.IsFalse(Azu.Seen, "no figure on the wall while the panel holds him");
            yield return Print("7_panel_open_playful_light");
            AppScreens.Router.Close(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
        }
    }
}
