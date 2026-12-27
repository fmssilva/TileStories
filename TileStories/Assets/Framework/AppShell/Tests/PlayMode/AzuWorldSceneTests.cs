// Azu on the flat wall of the real LivingRoom scene
// U-DC21 (DC-178/191/197, LY2-08): a show on w:<place>: Playful walks beside the marker and points, leans on the exit edge off screen; Premium stays home.
// U-CL-GUIDE-WORLD: a child of its place (On tap beside, Placing looks, animating hides); the trail settles on its own clock (10 arrivals, 10 hitches, a one-frame loss); crowded by Through time; Inside by a real page; the demo's prints.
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
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class AzuWorldSceneTests : SearchSceneFixture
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
            WorldLayer.Of(Session)?.Place(Place)?.Enter(PlaceState.Rest);
            OnTapHost.Current?.Close(false);
            if (Session != null) WorldStatesDemo.Reset(Session);
            ThemeController.SetMotion(MotionLevel.Follow, false);
            if (AppScreens.Router != null)
                foreach (var o in AppScreens.Router.State.Overlays.ToList()) AppScreens.Router.Close(o);
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
            for (int i = 0; i < 120 && Main != null && Main.Presence.Jump.Playing; i++) yield return null;
            for (int i = 0; i < 600 && Session != null && Azu != null && Azu.Out; i++) yield return null;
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
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
            yield return Frames(4);
        }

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

        private void ShowThePlace()
        {
            var nodes = AppShowTargets.Build().Resolve("w:" + Place, "", out string error);
            Assert.IsNotNull(nodes, error);
            _node = nodes[nodes.Count - 1];
            Assert.IsTrue(_node.Show(""), "shown");
        }

        private SpotBox MarkerSeen(MarkerView m) => WorldLayer.SeenBox(Cam, PlaceWorldGroup.FrameOf(m)) ?? default;

        private static IEnumerator Settled()
        {
            float t0 = Time.unscaledTime;
            while (Time.unscaledTime - t0 < TsComet.FadeS) yield return null;
            yield return null;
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
                double dx = seen.X + seen.W / 2 - (Azu.Box.X + Azu.Box.W / 2);
                if (System.Math.Abs(dx) > Azu.Box.W / 4) Assert.AreEqual(dx < 0, Azu.FacesLeft, "facing the marker (beside it, not under it: the side kept from before)");
                yield return Print("2_arrived_" + look, 0.05f);
                yield return Settled();
                Assert.AreEqual(0, Azu.Trail.Path.Count, "the comet gone: nothing stays (arrived " + Azu.Arrived + ", " + Azu.Place.Kind + ", walking " + Azu.Walking + ", t " + Time.unscaledTime.ToString("0.00") + ")");
                yield return Print("3_trail_gone_" + look, 0.05f);

                yield return Put(marker, 1.6f, 0.55f);
                yield return Until(() => Azu.Arrived && Azu.Place.Kind == AzuWorldKind.Edge, "at the edge: " + Azu.Place.Kind);
                Assert.AreEqual(EdgeSide.Right, Azu.Place.Edge);
                Assert.AreEqual(EdgeSide.Right, Guide.Indicator.Side, "the chevron and the glow at that edge");
                Assert.Greater(Azu.Box.X + Azu.Box.W, 390 - 16, "leaning past the band's edge");
                yield return Print("4_edge_" + look);

                yield return Put(marker, 0.55f, 0.55f);
                _node.Clear();
                yield return Until(() => !Azu.Out, "back home");
                Assert.AreEqual(MascotPlace.Home, Main.Presence.Place);
                yield return Put(marker, 0.55f, 0.55f);
            }
        }

        [UnityTest]
        public IEnumerator Playful_TenArrivals_AndTenHitches_LeaveNoTrail_TheTraceSaysWhy()
        {
            yield return FlatWall();
            var marker = Marker(Place);
            Look("playful", "light");
            var trace = new System.Text.StringBuilder("i\tt\tkind\tarrived\twalking\tpoints\tfade\tguiding\tonband\tstage\n");
            int left = 0;
            for (int i = 0; i < 10; i++)
            {
                yield return Put(marker, 0.55f, 0.55f);
                ShowThePlace();
                yield return Until(() => Azu.Arrived && Azu.Place.Kind == AzuWorldKind.Beside, "arrived " + i, 6f);
                float t0 = Time.unscaledTime;
                while (Time.unscaledTime - t0 < TsComet.FadeS + 0.1f)
                {
                    trace.Append(i).Append('\t').Append((Time.unscaledTime - t0).ToString("0.000")).Append('\t').Append(Azu.Place.Kind).Append('\t').Append(Azu.Arrived).Append('\t')
                        .Append(Azu.Walking).Append('\t').Append(Azu.Trail.Path.Count).Append('\t').Append(Azu.Trail.Fade.ToString("0.00")).Append('\t').Append(Guide.Guiding)
                        .Append('\t').Append(Guide.Frame?.OnBand).Append('\t').Append(Guide.Guide?.Stage).Append('\n');
                    yield return null;
                }
                yield return null;
                if (Azu.Trail.Path.Count > 0) left++;
                _node.Clear();
                yield return Until(() => !Azu.Out, "back home " + i);
            }
            int hitchLeft = 0;
            for (int i = 0; i < 10; i++)
            {
                yield return Put(marker, 0.55f, 0.55f);
                ShowThePlace();
                yield return Until(() => Azu.Arrived && Azu.Place.Kind == AzuWorldKind.Beside, "hitch arrived " + i, 6f);
                float r0 = Time.realtimeSinceStartup, u0 = Time.unscaledTime;
                System.Threading.Thread.Sleep(400 + 100 * i);
                yield return Settled();
                trace.Append("hitch ").Append(i).Append('\t').Append(Azu.Trail.Path.Count).Append("\treal ").Append((Time.realtimeSinceStartup - r0).ToString("0.000"))
                    .Append("\tunscaled ").Append((Time.unscaledTime - u0).ToString("0.000")).Append('\n');
                if (Azu.Trail.Path.Count > 0) hitchLeft++;
                _node.Clear();
                yield return Until(() => !Azu.Out, "hitch back home " + i);
            }
            trace.Append("hitch frames: ").Append(hitchLeft).Append(" of 10 left points\n");
            File.WriteAllText(TestEvidence.PathFor("U-CL-GUIDE-WORLD", "trail_trace.tsv"), trace.ToString());
            Assert.AreEqual(0, left, left + " of 10 arrivals left a trail (trace: trail_trace.tsv)");
            Assert.AreEqual(0, hitchLeft, hitchLeft + " of 10 hitch arrivals left a trail (trace: trail_trace.tsv)");
        }

        private static readonly (string Style, string Mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private static IEnumerator Shot(string name, float settle = 0.2f)
        {
            yield return new WaitForSecondsRealtime(settle);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor("U-CL-GUIDE-WORLD", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private void NotOverItsPanel(string when)
        {
            var panel = OnTapHost.Current?.Panel;
            if (WorldLayer.Of(Session).AzuSpot is SpotBox a && panel != null && panel.Shown)
                Assert.IsFalse(WorldSpotRule.Hit(a, panel.Drawn, 0), when + ": the Azu never touches the panel, its round photo included: " + a + " vs " + panel.Drawn);
        }

        private string State() => "seen " + Azu.Seen + ", role " + Azu.Role + ", " + Azu.Place.Kind + ", crowded " + Azu.Crowded + ", home " + Azu.HomeBox + ", box " + Azu.Box;

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TheDemoSteps_Home_Walking_AtTheChosenFrame_BesideOnTap_Crowded_InTheFourLooks()
        {
            yield return FlatWall();
            foreach (var (style, mode) in Looks)
            {
                string look = Look(style, mode);
                yield return Put(Marker(Place), 0.6f, 0.5f);
                Assert.IsTrue(AzuWorldDemo.Show(Session, 0, Place), "the demo's home step");
                yield return Until(() => Azu.Arrived && !Azu.Out, look + ": back in his corner (" + State() + ")");
                Assert.IsTrue(Azu.Seen && Azu.Role == AzuRole.Home, look + ": home (" + State() + ")");
                yield return Shot("azu_home_" + look, 0.3f);

                Assert.IsTrue(AzuWorldDemo.Show(Session, 1, Place), "the demo's chosen frame step");
                yield return Shot("azu_walking_" + look, 0.25f);
                yield return Until(() => Azu.Arrived, look + ": arrived", 6f);
                yield return Settled();
                Assert.IsTrue(Azu.Seen, look + ": at the frame (" + State() + ")");
                Assert.IsTrue(Guide.FrameView?.Target.HasValue == true, look + ": the frame on the place");
                Assert.IsFalse(WorldSpotRule.Hit(Azu.Box, MarkerSeen(Marker(Place)), 0), look + ": never over the marker");
                Assert.AreEqual(0, Azu.Trail.Path.Count, look + ": no trail stays");
                yield return Shot("azu_frame_" + look, 0.1f);

                Assert.IsTrue(AzuWorldDemo.Show(Session, 2, Place), "the demo's On tap step");
                yield return new WaitForSecondsRealtime(1.2f);
                NotOverItsPanel(look + " beside On tap");
                yield return Shot("azu_ontap_" + look, 0.1f);

                Assert.IsTrue(AzuWorldDemo.Show(Session, AzuWorldDemo.Crowded, Place), "the demo's crowded step: Through time open");
                yield return Until(() => Azu.Arrived && !Azu.Out, look + ": back from the panel (" + State() + ")");
                yield return Frames(2);
                Assert.IsTrue(Azu.Crowded, look + ": Through time over his corner: crowded (" + State() + ")");
                Assert.IsFalse(Azu.Seen, look + ": he steps out");
                yield return Shot("azu_crowded_" + look, 0.2f);
                Assert.IsTrue(AzuWorldDemo.Show(Session, AzuWorldDemo.Steps.Length - 1, Place), "back home");
                yield return Frames(6);
            }
        }

        [UnityTest]
        public IEnumerator Crowded_ThroughTimeOverHisCorner_HeStepsOut_ClosedHeComesBack()
        {
            yield return FlatWall();
            yield return Put(Marker(Place), 0.6f, 0.5f);
            Look("playful", "light");
            Assert.IsTrue(AzuWorldDemo.Show(Session, 0, Place));
            yield return Until(() => Azu.Seen && !Azu.Out, "home first (" + State() + ")");
            Assert.IsFalse(Azu.Crowded, "precondition: room at home");
            Assert.IsTrue(AzuWorldDemo.Show(Session, AzuWorldDemo.Crowded, Place), "Through time opens (the real side row)");
            yield return Frames(8);
            Assert.IsTrue(Azu.Crowded && !Azu.Seen, "crowded: he steps out (" + State() + ")");
            Assert.IsNull(WorldLayer.Of(Session).AzuSpot, "no spot kept for him while he is out");
            Assert.IsTrue(AzuWorldDemo.Show(Session, AzuWorldDemo.Steps.Length - 1, Place), "closed");
            yield return Until(() => Azu.Seen && !Azu.Crowded, "closed: he comes back (" + State() + ")");
        }

        [UnityTest]
        public IEnumerator AOneFrameLoss_OfHisTarget_KeepsHimBeside_NoNewWalk_NoTrail()
        {
            yield return FlatWall();
            var marker = Marker(Place);
            yield return Put(marker, 0.55f, 0.55f);
            Look("playful", "light");
            var group = WorldLayer.Of(Session).Place(Place);
            group.Enter(PlaceState.OnTap);
            yield return Until(() => Azu.Arrived && Azu.Place.Kind == AzuWorldKind.Beside, "beside its place (" + State() + ")");
            yield return Settled();
            var before = Azu.Box;
            bool facedLeft = Azu.FacesLeft;
            marker.gameObject.SetActive(false);
            yield return null;
            Assert.AreEqual(AzuWorldKind.Beside, Azu.Place.Kind, "the lost frame: still beside (the held target)");
            marker.gameObject.SetActive(true);
            yield return Frames(2);
            Assert.IsTrue(Azu.Arrived && !Azu.Walking, "a one-frame loss holds his target: no new walk (" + State() + ")");
            Assert.AreEqual(AzuWorldKind.Beside, Azu.Place.Kind);
            Assert.AreEqual(0, Azu.Trail.Path.Count, "no trail starts");
            Assert.AreEqual(facedLeft, Azu.FacesLeft, "the same side of his place");
            Assert.Less(Mathf.Abs((float)(Azu.Box.X - before.X)) + Mathf.Abs((float)(Azu.Box.Y - before.Y)), (float)Azu.Box.H / 4f, "beside the same spot (the marker's label may come back a step away): " + before + " → " + Azu.Box);
        }

        [UnityTest]
        public IEnumerator Inside_TheItemPageAsksTheWall_TheAzuStandsBesideTheLaidPiece_NeverOnIt()
        {
            yield return FlatWall();
            yield return Put(Marker(Place), 0.5f, 0.6f);
            Look("playful", "light");
            var layer = WorldLayer.Of(Session);
            var media = MediaService.Of(Session);
            var records = new System.Collections.Generic.List<MediaRecord>
            {
                new() { id = "m_snap", kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = "m_snap", world = new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place } },
            };
            var choiceWas = MediaSettings.PlaceChoice;
            MediaSettings.PlaceChoice = PagePlace.World;
            try
            {
                media.UseRecords(records);
                media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), "m_snap", new MediaOrigin("poi:" + Place));
                yield return Frames(6);
                var piece = layer.PieceOf("m_snap");
                Assert.IsNotNull(piece, "the page's item laid by the container (the real ask)");
                yield return Until(() => piece.IsSnapped, "snapped", 4f);
                Assert.AreEqual(PlaceState.Inside, layer.StateOf(Place), "the place is Inside");
                yield return Until(() => Azu.Arrived && Azu.Role == AzuRole.BesidePiece, "beside the laid piece (" + State() + ")");
                Assert.AreEqual(Place, Azu.Holder, "his place holds him");
                var r = piece.SeenRect;
                if (Azu.Seen) Assert.IsFalse(WorldSpotRule.Hit(Azu.Box, new SpotBox(r.x, r.y, r.width, r.height), 0), "never on the piece: " + Azu.Box + " vs " + r);
                yield return Shot("azu_inside_playful_light", 0.2f);
            }
            finally
            {
                if (media.IsOpen) media.Close();
                AppScreens.Router?.ClosePath();
                MediaSettings.PlaceChoice = choiceWas;
            }
            yield return Frames(4);
        }

        [UnityTest]
        public IEnumerator TheAzu_IsAChildOfThePlace_OnTapBeside_PlacingLooks_AnimatingHides_RestHome()
        {
            yield return FlatWall();
            var marker = Marker(Place);
            yield return Put(marker, 0.55f, 0.55f);
            Look("playful", "light");
            yield return Frames(4);
            var group = WorldLayer.Of(Session).Place(Place);
            Assert.AreEqual(AzuWorldKind.Home, Azu.Place.Kind, "at rest: home");

            group.Enter(PlaceState.OnTap);
            yield return Until(() => Azu.Arrived && Azu.Place.Kind == AzuWorldKind.Beside, "On tap: beside its place (" + Azu.Role + ", " + Azu.Place.Kind + ")");
            Assert.AreEqual((AzuRole.Beside, Place), (Azu.Role, Azu.Holder), "the place gives his spot");
            var seen = MarkerSeen(marker);
            Assert.IsFalse(WorldSpotRule.Hit(Azu.Box, seen, 0), "never over its marker");
            yield return Print("8_ontap_beside_playful_light");

            group.Enter(PlaceState.Placing);
            yield return Until(() => Azu.Arrived && !Azu.Out, "Placing: home");
            Assert.AreEqual((AzuRole.Look, AzuWorldSpot.Look), (Azu.Role, Azu.Pose), "§12: he looks at the spot from home");
            Assert.IsFalse(Azu.FacesLeft, "home at the left, the spot at his right");

            group.Enter(PlaceState.WallAnimating);
            yield return Frames(3);
            Assert.AreEqual(AzuRole.Hidden, Azu.Role);
            Assert.IsFalse(Azu.Seen, "the wall animating: not shown");

            group.Enter(PlaceState.Rest);
            yield return Until(() => Azu.Seen && !Azu.Out, "back home at rest");
            Assert.AreEqual(AzuRole.Home, Azu.Role);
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
