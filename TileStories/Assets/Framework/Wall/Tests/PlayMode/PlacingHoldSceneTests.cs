// Follow and Stay after the snap, by a real phone turn.
// The LivingRoom wall in AR (the Mock turns the camera, WorldStatesDemo.Hold / TurnAway: the ▶'s calls) and the flat wall (a pan): a snapped piece lets go after 0.3 s, waits fully in the free area with the chevron at the true angle beside it, flies back with a soft party, its size eased; a place across a corner, lost and found away; Stay, a moved piece, a second piece, the phone lowered (on the wall, away, moved), wall.pointers / wall.hints off and Reduce motion.
// Prints: follow_* (on the wall, away, back, Stay away × 4 looks + the flat wall away) → TestEvidence/Wall; the size per frame: follow_scale_frames.txt.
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
    public class PlacingHoldSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private readonly List<GameObject> _hidden = new();
        private IHaptics _haptics;
        private NullHaptics _played;
        private Pose _camera;

        [UnitySetUp]
        public IEnumerator KeepState()
        {
            _haptics = UiCueService.Haptics;
            _played = new NullHaptics();
            UiCueService.Haptics = _played;
            _camera = new Pose(Camera.main.transform.position, Camera.main.transform.rotation);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            UiCueService.Haptics = _haptics;
            if (Session != null)
            {
                if (Ar.DeviceStandIn != null)
                {
                    Ar.DeviceStandIn = null;
                    Mock.Device = DeviceTracking.Tracking;
                    Mock.Lock();
                    yield return Until(() => Ar.State == ArSessionState.Tracking);
                }
                WorldStatesDemo.Reset(Session);
                OnTapHost.Of(Session).Close(false);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            if (Camera.main != null) Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
            AppSettings.Service.Set(WallRegistrations.Pointers, "");
            AppSettings.Service.Set(WallRegistrations.Hints, "");
            SelectionEventBus.Clear();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            yield return null;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Until(System.Func<bool> done, float s = 3f)
        {
            float t = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t < s) yield return null;
        }

        private static IEnumerator Wait(float s)
        {
            float t = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t < s) yield return null;
        }

        private static Vector2 Px(Vector2 pt) => ScreenFrame.Of(Camera.main).ToPx(pt);

        private IEnumerator Snapped(List<WorldPiece> into, PlacingHold hold = PlacingHold.Follow, bool flat = false)
        {
            if (flat) yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.4f), _hidden);
            else WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            var piece = WorldStatesDemo.Hold(Session, hold, Place);
            Assert.IsNotNull(piece, "laid through the demo's Hold (group.Lay)");
            yield return Until(() => piece.IsSnapped && !piece.Settling && !piece.Flying);
            yield return Frames(4);
            Assert.IsTrue(piece.IsSnapped, "precondition: the visit flight snapped it");
            Assert.IsFalse(piece.Away);
            Assert.Greater(piece.SpotShare, 0.6, "precondition: its place in view");
            Assert.AreEqual(flat, Camera.main.orthographic, "precondition: " + (flat ? "the flat wall" : "AR"));
            into.Add(piece);
        }

        private static bool Inside(Rect r, Rect area) => r.xMin >= area.xMin - 1f && r.xMax <= area.xMax + 1f && r.yMin >= area.yMin - 1f && r.yMax <= area.yMax + 1f;

        private static void CheckAway(WorldPiece p, string where)
        {
            Assert.IsTrue(p.Away, where + ": let go");
            Assert.IsTrue(p.IsSnapped, where + ": still counted as snapped (no new celebration, no inert wall)");
            Assert.AreEqual(PlacingStep.Guide, p.Step, where + ": guided");
            Assert.IsTrue(Inside(p.SeenRect, p.Area), where + ": 100 % inside the free area: " + p.SeenRect + " in " + p.Area);
            Assert.AreNotEqual(EdgeSide.None, p.View.Edge.Side, where + ": the phone chevron shows");
            Assert.IsTrue(p.Bearing.Off, where + ": its place is off the free area");
            var toward = EdgeIndicatorView.Direction((float)p.Bearing.Deg);
            var toSpot = SpotCentre(p) - p.Area.center;
            Assert.Greater(Vector2.Dot(toward, toSpot.normalized), 0.7f, where + ": the chevron points the true way to its place");
            Assert.IsFalse(Box(p.View.Edge.ChevronAt, p.View.Edge.ChevronSize * 1.4f).Overlaps(Shrunk(p.SeenRect, 2f)), where + ": the chevron beside the piece, never on it: " + p.View.Edge.ChevronAt + " / " + p.SeenRect);
        }

        private static Rect Box(Vector2 c, float d) => new(c.x - d / 2f, c.y - d / 2f, d, d);

        private static Rect Shrunk(Rect r, float by) => new(r.x + by, r.y + by, r.width - 2f * by, r.height - 2f * by);

        private WallArSessionHost Ar => WallArSessionHost.Of(Session);
        private MockLocalizationProvider Mock => Session.GetComponent<MockLocalizationProvider>();

        private IEnumerator Lose()
        {
            Mock.LockEveryS = 0f;
            Ar.DeviceStandIn = DeviceTracking.None;
            yield return Until(() => Ar.State == ArSessionState.Lost);
            Assert.AreEqual(ArSessionState.Lost, Ar.State, "the simulated loss: Lost");
            yield return Until(() => WorldLayer.Of(Session).Places.All(g => g.Pieces.All(p => p == null || p.Floating)), 4f);
            yield return Frames(3);
        }

        private IEnumerator Find()
        {
            Ar.DeviceStandIn = null;
            Mock.Device = DeviceTracking.Tracking;
            Mock.Lock();
            yield return Until(() => Ar.State == ArSessionState.Tracking);
            Assert.AreEqual(ArSessionState.Tracking, Ar.State, "found again");
        }

        private static IEnumerator Aim(Camera cam, System.Func<Vector2> now, Vector2 want)
        {
            for (int i = 0; i < 6; i++)
            {
                var f = ScreenFrame.Of(cam);
                var at = cam.ScreenPointToRay(f.ToPx(now())).direction;
                var to = cam.ScreenPointToRay(f.ToPx(want)).direction;
                cam.transform.rotation = Quaternion.FromToRotation(to, at) * cam.transform.rotation;
                yield return null;
            }
        }

        private static IEnumerator LowerAbove(Camera cam, Vector3 seat, float deg)
        {
            var v = cam.transform.position - seat;
            var axis = cam.transform.right;
            var a = seat + Quaternion.AngleAxis(deg, axis) * v;
            var b = seat + Quaternion.AngleAxis(-deg, axis) * v;
            var from = a.y > b.y ? a : b;
            cam.transform.SetPositionAndRotation(from, Quaternion.LookRotation(seat - from, Vector3.up));
            yield return null;
        }

        private static Vector2 SpotCentre(WorldPiece p) => SpotBox(p).center;

        private static Rect SpotBox(WorldPiece p)
        {
            var cam = Camera.main;
            var f = ScreenFrame.Of(cam);
            Vector2 lo = new(float.MaxValue, float.MaxValue), hi = new(float.MinValue, float.MinValue);
            foreach (var c in p.Spot)
            {
                Vector2 q = f.ToPt(cam.WorldToScreenPoint(c));
                lo = Vector2.Min(lo, q);
                hi = Vector2.Max(hi, q);
            }
            return Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
        }

        private static Vector3 SpotSeat(WorldPiece p)
        {
            var s = p.Spot;
            return (s[0] + s[1] + s[2] + s[3]) / 4f;
        }

        [UnityTest]
        public IEnumerator ARealTurn_LetsGoAfter03s_WaitsInTheFreeArea_ComesBackSoft()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            int full = p.View.Celebrations, soft = p.View.SoftCelebrations;
            Assert.IsTrue(WorldStatesDemo.TurnAway(Session, true), "the Mock turns the phone");
            yield return Wait(0.15f);
            Assert.Less(p.SpotShare, 0.5, "the place left the free area");
            Assert.IsFalse(p.Away, "under 0.3 s: still holds its place");
            yield return Wait(0.3f);
            Assert.IsTrue(p.Away, "past 0.3 s: lets go");
            yield return Until(() => !p.Flying, 2f);
            yield return Frames(3);
            CheckAway(p, "turned away");
            Assert.IsTrue(WorldStatesDemo.TurnAway(Session, false), "the Mock turns back");
            yield return Frames(2);
            Assert.IsFalse(p.Away, "60 % of its place in view: back");
            Assert.IsTrue(p.Settling, "it flies home");
            yield return Until(() => !p.Settling, 2f);
            yield return Frames(2);
            Assert.AreEqual(soft + 1, p.View.SoftCelebrations, "a soft party on the return");
            Assert.AreEqual(full, p.View.Celebrations, "never a second full one");
            Assert.AreEqual(SnapParty.Soft, p.Party);
            Assert.Less(Vector2.Distance(p.SeenRect.center, SpotCentre(p)), 2f, "home on its place");
        }

        [UnityTest]
        public IEnumerator ThePlaceStraddlesACorner_ItsCentreStillInside_RestsByTheNearestSide()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            var box = SpotBox(p);
            var want = new Vector2(p.Area.xMin + 0.12f * box.width, p.Area.yMin + 0.12f * box.height);
            yield return Aim(Camera.main, () => SpotCentre(p), want);
            yield return Wait(0.5f);
            yield return Until(() => !p.Flying, 2f);
            yield return Frames(3);
            Assert.IsTrue(p.Area.Contains(SpotCentre(p)), "precondition: its place's centre still inside the free area " + SpotCentre(p) + " in " + p.Area);
            Assert.Less(p.SpotShare, 0.5, "precondition: under half of it in the area (the corner cuts it)");
            CheckAway(p, "the place across the top-left corner");
            Assert.IsFalse(p.Flying, "it rests, never stuck mid-way");
        }

        [UnityTest]
        public IEnumerator LostWhileAway_FoundWithItsPlaceStillOff_StaysAway_NoFlightHome()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            float lockEvery = Mock.LockEveryS;
            try
            {
                WorldStatesDemo.TurnAway(Session, true);
                yield return Wait(0.5f);
                yield return Until(() => !p.Flying, 2f);
                Assert.IsTrue(p.Away, "precondition: away at the edge");
                yield return Lose();
                Assert.IsTrue(p.Away, "lost: still away, never home");
                yield return Find();
                bool settled = false, home = false;
                float t = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t < 1f)
                {
                    settled |= p.Settling;
                    home |= !p.Away;
                    yield return null;
                }
                Assert.IsFalse(settled, "found with its place off: no flight home");
                Assert.IsFalse(home, "it stays away (no home-and-out-again 0.3 s later)");
                yield return Until(() => !p.Flying, 2f);
                CheckAway(p, "found, its place still off");
                WorldStatesDemo.TurnAway(Session, false);
                yield return Until(() => !p.Away && !p.Settling, 2f);
                Assert.IsFalse(p.Away, "turned back: home");
            }
            finally { Mock.LockEveryS = lockEvery; }
        }

        [UnityTest]
        public IEnumerator LostOnTheWall_FoundWithItsPlaceOff_RestsAtTheEdge_NeverHomeFirst()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            float lockEvery = Mock.LockEveryS;
            try
            {
                yield return Lose();
                WorldStatesDemo.TurnAway(Session, true);
                yield return Frames(3);
                Assert.IsTrue(p.Floating, "precondition: floats while lost");
                yield return Find();
                bool settled = false;
                float t = Time.realtimeSinceStartup;
                while (p.Floating && Time.realtimeSinceStartup - t < 3f)
                {
                    settled |= p.Settling;
                    yield return null;
                }
                Assert.IsFalse(p.Floating, "precondition: the wall's settle over, the piece found");
                Assert.IsTrue(p.Away, "found with its place off: away at once (share " + p.SpotShare.ToString("0.00") + ")");
                Assert.IsFalse(settled || p.Settling, "never a flight home first");
                yield return Wait(0.5f);
                yield return Until(() => !p.Flying, 2f);
                CheckAway(p, "found off");
            }
            finally { Mock.LockEveryS = lockEvery; }
        }

        [UnityTest]
        public IEnumerator TheSize_EasesAlongTheFlight_OutAndBack()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            var log = new List<string> { "t_s\tphase\tscale\tflying\tsettling" };
            var outward = new List<(float t, float v)>();
            var back = new List<(float t, float v)>();
            float t0 = Time.realtimeSinceStartup;
            IEnumerator Record(List<(float t, float v)> into, string phase, float s)
            {
                float t = Time.realtimeSinceStartup;
                into.Add((t, p.Scale));
                while (Time.realtimeSinceStartup - t < s)
                {
                    yield return null;
                    into.Add((Time.realtimeSinceStartup, p.Scale));
                    log.Add((Time.realtimeSinceStartup - t0).ToString("0.000") + "\t" + phase + "\t" + p.Scale.ToString("0.000") + "\t" + p.Flying + "\t" + p.Settling);
                }
            }
            WorldStatesDemo.TurnAway(Session, true);
            yield return Record(outward, "away", 1.4f);
            float rest = p.Scale;
            WorldStatesDemo.TurnAway(Session, false);
            yield return Record(back, "back", 1.4f);
            File.WriteAllLines(TestEvidence.PathFor("Wall", "follow_scale_frames.txt"), log);
            Assert.Less(rest, 0.95f, "precondition: the rest is smaller (" + rest + ")");
            Assert.AreEqual(1f, p.Scale, 1e-3f, "home at full size");
            foreach (var (seq, what, from, to) in new[] { (outward, "let go", 1f, rest), (back, "the return", rest, 1f) })
            {
                float rate = 0f, prev = seq[0].v, tPrev = seq[0].t;
                int between = 0;
                foreach (var (t, v) in seq.Skip(1))
                {
                    rate = Mathf.Max(rate, Mathf.Abs(v - prev) / Mathf.Max(1e-3f, t - tPrev));
                    if (v > Mathf.Min(from, to) + 0.02f && v < Mathf.Max(from, to) - 0.02f) between++;
                    prev = v;
                    tPrev = t;
                }
                Assert.GreaterOrEqual(between, 3, what + ": the size passes through the flight, never a pop");
                Assert.Less(rate, 0.5f * Mathf.Abs(to - from) / 0.02f, what + ": never a pop, at most half the change per 20 ms frame, a long frame pro rata (" + rate + "/s)");
            }
        }

        [UnityTest]
        public IEnumerator ThePhoneLowered_WithThePieceStillOnTheWall_StillLetsGo_NeverFrozenOnTheWall()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            var layer = WorldLayer.Of(Session);
            var cam = Camera.main;
            var level = new Pose(cam.transform.position, cam.transform.rotation);
            yield return LowerAbove(cam, SpotSeat(p), 52f);
            yield return Until(() => layer.Lowered, 3f);
            Assert.IsTrue(layer.Lowered, "precondition: looking down at its place 1.5 s: lowered");
            Assert.IsFalse(p.Away, "precondition: its place still in view, the piece on the wall");
            Assert.Greater(p.SpotShare, 0.5);
            float hfov = (float)StandingRule.Hfov(cam.fieldOfView, cam.aspect);
            cam.transform.rotation = Quaternion.AngleAxis(WorldStatesDemo.TurnShare * hfov, Vector3.up) * cam.transform.rotation;
            yield return Wait(0.5f);
            Assert.IsTrue(layer.Lowered, "still lowered");
            Assert.IsTrue(p.Away, "lowered, its place off: it still lets go, never frozen on the wall");
            yield return Until(() => !p.Flying, 2f);
            yield return Frames(3);
            Assert.IsTrue(Inside(p.SeenRect, p.Area), "it rests in the free area: " + p.SeenRect + " in " + p.Area);
            Assert.AreEqual(EdgeSide.None, p.View.Edge.Side, "no chevron while lowered");
            cam.transform.SetPositionAndRotation(level.position, level.rotation);
            yield return Until(() => !p.Away, 2f);
            Assert.IsFalse(layer.Lowered, "level again");
            Assert.IsFalse(p.Away, "its place in view: back");
        }

        [UnityTest]
        public IEnumerator ThePhoneLowered_AMovedPiece_StaysWhereItWasPut()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            var to = p.SeenRect.center + new Vector2(0f, p.SeenRect.height * 0.9f);
            yield return WorldSceneStage.Drag(Px(p.SeenRect.center), Px(to), 14);
            yield return Frames(4);
            Assert.IsTrue(p.Handled, "precondition: moved by the visitor");
            var at = p.Corners(Session.MarkerSpawnRoot);
            var cam = Camera.main.transform;
            cam.rotation = Quaternion.AngleAxis(60f, cam.right) * cam.rotation;
            yield return Until(() => WorldLayer.Of(Session).Lowered, 3f);
            Assert.IsTrue(WorldLayer.Of(Session).Lowered, "precondition: lowered");
            Assert.IsFalse(p.Away, "a moved piece never follows, lowered or not");
            var now = p.Corners(Session.MarkerSpawnRoot);
            Assert.Less(Vector3.Distance(at[0], now[0]), 0.005f, "it stays where the visitor put it, on the wall");
        }

        [UnityTest]
        public IEnumerator Stay_LeavesWithTheWall()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, PlacingHold.Stay);
            var p = laid[0];
            WorldStatesDemo.TurnAway(Session, true);
            yield return Wait(0.6f);
            Assert.IsFalse(p.Away, "Stay never follows");
            Assert.AreEqual(PlacingStep.Snapped, p.Step);
            Assert.Less(Vector2.Distance(p.SeenRect.center, SpotCentre(p)), 2f, "on its place, off the screen with the wall");
            Assert.IsFalse(p.Area.Contains(p.SeenRect.center), "off the free area");
            Assert.IsNull(p.BarRect, "its bar leaves with it");
        }

        [UnityTest]
        public IEnumerator TheDevelopersStay_TurnsAVisitToStay_AGamesStayAlwaysWins()
        {
            var layer = WorldLayer.Of(Session);
            var keep = layer.App.placing.hold;
            try
            {
                layer.App.placing.hold = WorldClassResolver.Stay;
                var laid = new List<WorldPiece>();
                yield return Snapped(laid);
                Assert.AreEqual(PlacingHold.Stay, laid[0].Hold, "1.2.8 «Stays on the wall»: a visit stays");
                WorldStatesDemo.TurnAway(Session, true);
                yield return Wait(0.6f);
                Assert.IsFalse(laid[0].Away);
            }
            finally { layer.App.placing.hold = keep; }
        }

        [UnityTest]
        public IEnumerator AMovedPiece_StaysWhereItWasPut()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            var to = p.SeenRect.center + new Vector2(0f, p.SeenRect.height * 0.9f);
            yield return WorldSceneStage.Drag(Px(p.SeenRect.center), Px(to), 14);
            yield return Frames(4);
            Assert.IsFalse(p.IsSnapped, "precondition: dragged out of its magnet");
            Assert.IsTrue(p.Handled);
            var at = p.Corners(Session.MarkerSpawnRoot);
            WorldStatesDemo.TurnAway(Session, true);
            yield return Wait(0.6f);
            Assert.IsFalse(p.Away, "a moved piece never follows");
            Assert.AreNotEqual(PlacingStep.Guide, p.Step, "and is never pulled to the edge");
            var now = p.Corners(Session.MarkerSpawnRoot);
            Assert.Less(Vector3.Distance(at[0], now[0]), 0.005f, "it stays where the visitor put it, on the wall");
        }

        [UnityTest]
        public IEnumerator TwoPieces_OnlyTheActiveFollows()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            WorldStatesDemo.Reset(Session);
            yield return Frames(2);
            var layer = WorldLayer.Of(Session);
            var a = WorldStatesDemo.LayEntry(Session, layer.Place(Place), Place, Place, WorldStatesDemo.GalleryEntry);
            var b = WorldStatesDemo.LayEntry(Session, layer.Place(Place), Place, Place, WorldStatesDemo.GalleryEntry);
            yield return Until(() => a != null && b != null && a.IsSnapped && b.IsSnapped && !a.Settling && !b.Settling && !a.Flying && !b.Flying);
            yield return Frames(4);
            Assert.IsTrue(a != null && b != null && a.IsSnapped && b.IsSnapped, "precondition: two snapped pieces, one gallery entry");
            Assert.AreEqual(b, layer.Active, "the last laid is the active one");
            WorldStatesDemo.TurnAway(Session, true);
            yield return Wait(0.6f);
            Assert.IsTrue(b.Away, "the active piece follows");
            Assert.IsFalse(a.Away, "the other stays with the wall");
        }

        [UnityTest]
        public IEnumerator ThePhoneLowered_Freezes_NoChevron_LevelAgainComesBack()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid);
            var p = laid[0];
            var layer = WorldLayer.Of(Session);
            WorldStatesDemo.TurnAway(Session, true);
            yield return Wait(0.5f);
            yield return Until(() => !p.Flying, 2f);
            Assert.IsTrue(p.Away, "precondition: away at the edge");
            var cam = Camera.main.transform;
            var level = new Pose(cam.position, cam.rotation);
            var down = Quaternion.AngleAxis(60f, level.rotation * Vector3.right) * level.rotation;
            cam.SetPositionAndRotation(level.position, down);
            yield return Wait(0.8f);
            Assert.IsFalse(layer.Lowered, "a glance down (< 1.5 s) is not lowered");
            yield return Until(() => layer.Lowered, 2f);
            Assert.IsTrue(layer.Lowered, "held down 1.5 s: lowered");
            var seen = p.SeenRect.center;
            yield return Frames(10);
            Assert.IsTrue(p.Away, "lowered: no flight home");
            Assert.Less(Vector2.Distance(seen, p.SeenRect.center), 2f, "frozen on the glass");
            Assert.AreEqual(EdgeSide.None, p.View.Edge.Side, "no chevron while lowered");
            WorldStatesDemo.TurnAway(Session, false);
            yield return Frames(3);
            Assert.IsFalse(layer.Lowered, "level again");
            Assert.IsFalse(p.Away, "and its place in view: it comes back");
        }

        [UnityTest]
        public IEnumerator PointersAndHintsOff_HideTheirAids_ThePieceStillHolds()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, flat: true);
            var p = laid[0];
            AppSettings.Service.Set(WallRegistrations.Pointers, false);
            AppSettings.Service.Set(WallRegistrations.Hints, false);
            WorldStatesDemo.TurnAway(Session, true);
            yield return Wait(0.5f);
            yield return Until(() => !p.Flying, 2f);
            yield return Frames(3);
            Assert.IsTrue(p.Away, "the piece still lets go and holds at the edge");
            Assert.IsTrue(Inside(p.SeenRect, p.Area), "fully in the free area");
            Assert.AreEqual(EdgeSide.None, p.View.Edge.Side, "wall.pointers off: no chevron");
            Assert.AreEqual(0f, p.View.Edge.GlowAlpha, "and no glow");
            Assert.IsFalse(p.Showing.Outline || p.Showing.Arrow, "wall.hints off: no outline nor arrow");
            AppSettings.Service.Set(WallRegistrations.Pointers, true);
            yield return Frames(3);
            Assert.AreNotEqual(EdgeSide.None, p.View.Edge.Side, "pointers on: the chevron");
        }

        [UnityTest]
        public IEnumerator ReduceMotion_ComesBackWithoutAFlight()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, flat: true);
            var p = laid[0];
            p.View.Host.AddToClassList(UiMotion.ReducedClass);
            try
            {
                WorldStatesDemo.TurnAway(Session, true);
                yield return Wait(0.45f);
                yield return Frames(2);
                Assert.IsTrue(p.Away);
                Assert.IsFalse(p.Flying, "Reduce motion: at the edge at once");
                Assert.IsTrue(Inside(p.SeenRect, p.Area));
                int soft = p.View.SoftCelebrations;
                WorldStatesDemo.TurnAway(Session, false);
                yield return Frames(3);
                Assert.IsFalse(p.Away);
                Assert.IsFalse(p.Settling, "home in the same frames: no flight");
                Assert.AreEqual(soft + 1, p.View.SoftCelebrations, "still the soft party (a light vibration, no motion)");
            }
            finally { p.View.Host.RemoveFromClassList(UiMotion.ReducedClass); }
        }

        [UnityTest]
        public IEnumerator FlatWall_APanAway_FollowsTheSameWay()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, flat: true);
            var p = laid[0];
            WorldStatesDemo.TurnAway(Session, true);
            yield return Wait(0.5f);
            yield return Until(() => !p.Flying, 2f);
            yield return Frames(3);
            CheckAway(p, "the flat wall panned away");
            Assert.IsFalse(p.View.Figure.Drawn, "the flat wall: no visitor figure (no visitor position), one phone chevron");
            Assert.AreEqual(StandingHint.Ok, WorldLayer.Of(Session).Standing.Pill, "and no «Move this way» pill");
            WorldStatesDemo.TurnAway(Session, false);
            yield return Until(() => !p.Away && !p.Settling, 2f);
            Assert.IsFalse(p.Away, "panned back: home");
            Assert.Less(Vector2.Distance(p.SeenRect.center, SpotCentre(p)), 2f);
        }

        private static IEnumerator Shot(string name, float settleS = 0.4f)
        {
            yield return Wait(settleS);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Follow_FourLooks_AndTheFlatWall()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                string Name(int n, string what) => "follow_" + n + "_" + what + "_" + theme + "_" + mode;
                var laid = new List<WorldPiece>();
                yield return Snapped(laid);
                var p = laid[0];
                yield return Shot(Name(1, "onwall"), 1.2f);
                WorldStatesDemo.TurnAway(Session, true);
                yield return Wait(0.5f);
                yield return Until(() => !p.Flying, 2f);
                yield return Shot(Name(2, "away"), 0.5f);
                WorldStatesDemo.TurnAway(Session, false);
                yield return Frames(2);
                yield return Shot(Name(3, "back"), 0.05f);
                laid.Clear();
                yield return Snapped(laid, PlacingHold.Stay);
                yield return Wait(2.5f);
                WorldStatesDemo.TurnAway(Session, true);
                yield return Shot(Name(4, "stay"), 0.6f);
                laid.Clear();
                yield return Snapped(laid, flat: true);
                p = laid[0];
                WorldStatesDemo.TurnAway(Session, true);
                yield return Wait(0.5f);
                yield return Until(() => !p.Flying, 2f);
                yield return Shot(Name(5, "flat"), 0.5f);
                WorldStatesDemo.Reset(Session);
                WallArSessionHost.Of(Session).ShowFlat(false);
                Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
            }
        }
    }
}
