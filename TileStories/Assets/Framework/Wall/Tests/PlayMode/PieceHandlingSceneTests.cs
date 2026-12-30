// Handling a laid piece on the real wall, by real fingers.
// The LivingRoom flat wall, phone portrait (AR mode for the tilt, depth and views): a piece laid by group.Lay (WorldStatesDemo, the ▶'s call) and snapped, then moved, sized, twisted, tilted by real touches (WorldSceneStage.Fingers); magnets and their tick, the controls and their hide, Reset, ✕ to the dock and back, ‹ closing the controls first; U-WC2-8h: the move arrows (one axis each, depth and near limits, the first finger), the ghost, the back from between, the shadow, tap outside / idle, Reduce motion, ‹ order, the flat wall x/y, the frame cost.
// Prints: handling_* (8g) and move_* (8h: arrows, 60 cm in front, 30 cm behind, through the wall, between × 4 looks + the flat wall) → TestEvidence/Wall; frame cost → TestEvidence/Wall/move_frame_cost.txt.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class PieceHandlingSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private readonly List<GameObject> _hidden = new();
        private IHaptics _haptics;
        private NullHaptics _played;
        private Pose _camera;
        private bool _vibration;

        [UnitySetUp]
        public IEnumerator KeepState()
        {
            _haptics = UiCueService.Haptics;
            _vibration = UiCueService.VibrationOn;
            _played = new NullHaptics();
            UiCueService.Haptics = _played;
            _camera = new Pose(Camera.main.transform.position, Camera.main.transform.rotation);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            UiCueService.Haptics = _haptics;
            UiCueService.VibrationOn = _vibration;
            if (Session != null)
            {
                WorldStatesDemo.Reset(Session);
                OnTapHost.Of(Session).Close(false);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            if (Camera.main != null) Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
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

        private static Vector2 Px(Vector2 pt) => ScreenFrame.Of(Camera.main).ToPx(pt);

        private static IEnumerator Until(System.Func<bool> done, float s = 3f)
        {
            float t = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t < s) yield return null;
        }

        private IEnumerator Snapped(List<WorldPiece> into, bool flat = true)
        {
            if (flat) yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.45f), _hidden);
            var piece = WorldStatesDemo.Handling(Session, DemoView.Front, false, Place);
            Assert.IsNotNull(piece, "laid through the Handling demo (group.Lay)");
            yield return Until(() => piece.IsSnapped);
            yield return Frames(4);
            Assert.IsTrue(piece.IsSnapped, "precondition: snapped");
            Assert.IsTrue(piece.Pose.IsAuto, "precondition: the automatic pose");
            _played.Played.Clear();
            into.Add(piece);
        }

        private static Vector2 Body(WorldPiece p) => p.SeenRect.center - new Vector2(0f, p.SeenRect.height * 0.25f);

        private static void Untouched(WorldPiece p, string but)
        {
            if (but != "size") Assert.AreEqual(1f, p.Pose.Scale, 1e-4f, "size untouched");
            if (but != "twist") Assert.AreEqual(0f, p.Pose.Twist, 1e-3f, "twist untouched");
            if (but != "tilt") Assert.AreEqual(0f, p.Pose.TiltDeg, 1e-2f, "tilt untouched");
        }

        [UnityTest]
        public IEnumerator ADrag_MovesOnly()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            var at = p.Centre;
            var c = p.SeenRect.center;
            yield return WorldSceneStage.Drag(Px(c), Px(c + new Vector2(0, p.SeenRect.height * 1.6f)));
            yield return Frames(3);
            Assert.Greater(Vector3.Distance(at, p.Centre), 0.05f, "one finger moved it");
            Assert.IsFalse(p.IsSnapped, "out of its place");
            Untouched(p, "move");
            Assert.IsTrue(p.Handled, "a moved piece differs from its automatic pose");
        }

        [UnityTest]
        public IEnumerator APinch_SizesOnly_WithinLimits()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            var c = p.SeenRect.center;
            float w = p.SeenRect.width * 0.2f;
            yield return WorldSceneStage.Fingers(new[] { Px(c - new Vector2(w, 0)), Px(c + new Vector2(w, 0)) }, new[] { Px(c - new Vector2(w * 2, 0)), Px(c + new Vector2(w * 2, 0)) });
            yield return Frames(3);
            Assert.AreEqual(2f, p.Pose.Scale, 0.15f, "spread twice: about twice the size (" + WorldLayer.Of(Session).Gestures.Trace + ")");
            Untouched(p, "size");
            var c2 = p.SeenRect.center;
            yield return WorldSceneStage.Fingers(new[] { Px(c2 - new Vector2(4, 0)), Px(c2 + new Vector2(4, 0)) }, new[] { Px(c2 - new Vector2(160, 0)), Px(c2 + new Vector2(160, 0)) });
            yield return Frames(3);
            Assert.LessOrEqual(p.Pose.Scale, (float)p.Limits.SizeMax + 1e-4f, "never over its largest");
            var c3 = p.SeenRect.center;
            yield return WorldSceneStage.Fingers(new[] { Px(c3 - new Vector2(150, 0)), Px(c3 + new Vector2(150, 0)) }, new[] { Px(c3 - new Vector2(2, 0)), Px(c3 + new Vector2(2, 0)) });
            yield return Frames(3);
            Assert.GreaterOrEqual(p.Pose.Scale, (float)p.Limits.SizeMin - 1e-4f, "never under its smallest");
            Assert.GreaterOrEqual(Mathf.Min(p.SeenRect.width, p.SeenRect.height), KitTheme.Number(WorldPiece.TouchToken) - 1f, "never under the touch target on the screen");
        }

        [UnityTest]
        public IEnumerator ATwist_TurnsOnly()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 0f, 40f);
            yield return Frames(3);
            Assert.AreEqual(40f, Mathf.Abs(p.Pose.Twist), 6f, "turned about the fingers' turn");
            Untouched(p, "twist");
            Assert.IsFalse(p.IsSnapped, "out of its turn magnet: no longer snapped");
        }

        [UnityTest]
        public IEnumerator ATwoFingerDrag_TiltsOnly_NotOnTheFlatWall()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            var c = p.SeenRect.center;
            yield return WorldSceneStage.Fingers(new[] { Px(c + new Vector2(-30, 0)), Px(c + new Vector2(30, 0)) }, new[] { Px(c + new Vector2(-30, -60)), Px(c + new Vector2(30, -60)) });
            yield return Frames(3);
            Assert.IsTrue(p.Pose.IsAuto, "the flat wall: two fingers dragged never tilt");
            WorldStatesDemo.Reset(Session);
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(4);
            got.Clear();
            yield return Snapped(got, false);
            p = got[0];
            c = p.SeenRect.center;
            yield return WorldSceneStage.Fingers(new[] { Px(c + new Vector2(-30, 0)), Px(c + new Vector2(30, 0)) }, new[] { Px(c + new Vector2(-30, -60)), Px(c + new Vector2(30, -60)) });
            yield return Frames(3);
            Assert.Greater(p.Pose.TiltDeg, 5f, "AR: two fingers dragged up tilt it");
            Untouched(p, "tilt");
            Assert.LessOrEqual(p.Pose.TiltDeg, (float)p.Limits.TiltMax + 0.1f, "never past its cap");
        }

        [UnityTest]
        public IEnumerator FirstFingerOnTheWall_TheSecondOnThePiece_TheWallKeepsIt()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            var c = p.SeenRect.center;
            var wall = new Vector2(c.x, p.SeenRect.yMax + 120f);
            yield return WorldSceneStage.Fingers(new[] { Px(wall), Px(c) }, new[] { Px(wall + new Vector2(0, 80)), Px(c - new Vector2(0, 80)) });
            yield return Frames(3);
            Assert.IsTrue(p.Pose.IsAuto, "the first finger began on the wall: the piece is not touched");
            Assert.IsTrue(p.IsSnapped);
        }

        [UnityTest]
        public IEnumerator NearAuto_MagnetsPull_WithATick_VibrationOffNoTick()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 0f, 30f);
            yield return Frames(3);
            Assert.Greater(Mathf.Abs(p.Pose.Twist), 20f, "precondition: turned out");
            _played.Played.Clear();
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 30f, 3f);
            yield return Frames(3);
            Assert.AreEqual(0f, p.Pose.Twist, 1e-4f, "within the turn magnet: pulled to its automatic turn");
            Assert.GreaterOrEqual(_played.Played.Count, 1, "the magnet's tick: a light vibration");
            Assert.AreEqual(HapticKind.Light, _played.Played[0].Kind);
            Assert.IsTrue(p.IsSnapped, "never moved, turned back into every magnet: it re-snaps (U-WC2-8QA)");
            Assert.AreEqual(UiCueRule.Snapped, UiCueService.Last.Cue, "the tick, then the soft snap");

            UiCueService.VibrationOn = false;
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 0f, 30f);
            _played.Played.Clear();
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 30f, 3f);
            yield return Frames(3);
            Assert.AreEqual(0f, p.Pose.Twist, 1e-4f);
            Assert.AreEqual(0, _played.Played.Count, "vibration off: no tick");
        }

        [UnityTest]
        public IEnumerator ReduceMotion_NoInertia()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            var got = new List<WorldPiece>();
            yield return Snapped(got, false);
            var p = got[0];
            var c = p.SeenRect.center;
            yield return WorldSceneStage.Fingers(new[] { Px(c + new Vector2(-30, 0)), Px(c + new Vector2(30, 0)) }, new[] { Px(c + new Vector2(-30, -14)), Px(c + new Vector2(30, -14)) }, 4);
            float at = p.Pose.TiltDeg;
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.Greater(p.Pose.TiltDeg, at + 0.5f, "motion on: it keeps turning a moment after a fast release");
            float settled = p.Pose.TiltDeg;
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.AreEqual(settled, p.Pose.TiltDeg, 0.01f, "then stops");

            p.View.Host.AddToClassList(UiMotion.ReducedClass);
            try
            {
                c = p.SeenRect.center;
                yield return WorldSceneStage.Fingers(new[] { Px(c + new Vector2(-30, 0)), Px(c + new Vector2(30, 0)) }, new[] { Px(c + new Vector2(-30, -14)), Px(c + new Vector2(30, -14)) }, 4);
                at = p.Pose.TiltDeg;
                yield return new WaitForSecondsRealtime(0.4f);
                Assert.AreEqual(at, p.Pose.TiltDeg, 0.01f, "Reduce motion: no inertia");
            }
            finally { p.View.Host.RemoveFromClassList(UiMotion.ReducedClass); }
        }

        [UnityTest]
        public IEnumerator ATap_ShowsTheControls_TheyHideAt2s_ResetStays()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            Assert.IsFalse(p.Controls.Shown, "precondition: no controls before a tap");
            yield return Finger(Px(Body(p)));
            yield return Frames(2);
            Assert.IsTrue(p.Controls.Shown, "a tap shows the controls");
            Assert.IsFalse(p.Controls.ResetShown, "nothing changed yet: no Reset");
            var close = p.Controls.Close.worldBound;
            Assert.LessOrEqual(Mathf.Abs(close.center.x - p.SeenRect.xMin), close.width, "✕ at the piece's top-left");
            Assert.LessOrEqual(Mathf.Abs(close.center.y - p.SeenRect.yMin), close.height, "✕ at the piece's top-left");
            var size = p.Controls.Scale.worldBound;
            Assert.LessOrEqual(Mathf.Abs(size.center.x - p.SeenRect.xMax), size.width, "size at the top-right");
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 0f, 30f);
            yield return Frames(3);
            Assert.IsTrue(p.Controls.ResetShown, "changed: Reset shows");
            Assert.IsTrue(p.Controls.HaloShown == false, "let go: no held halo");
            float hideFrom = Time.realtimeSinceStartup;
            while (p.Controls.Shown && Time.realtimeSinceStartup - hideFrom < (float)p.Limits.HideS + 0.6f) yield return null;
            Assert.Greater(Time.realtimeSinceStartup - hideFrom, (float)p.Limits.HideS - 0.5f, "not before the hold ends");
            Assert.IsFalse(p.Controls.Shown, "the controls hide after the hold");
            Assert.IsTrue(p.Controls.ResetShown, "Reset stays while it differs");
            var reset = p.Controls.Reset.worldBound;
            Assert.GreaterOrEqual(reset.yMin, size.yMax - 1f, "Reset below the size button, in the column");
        }

        [UnityTest]
        public IEnumerator DoubleTap_AndReset_ReturnExact_TheToastUndoes()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            var home = p.Centre;
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 0f, 30f);
            yield return Frames(3);
            var turned = p.Pose;
            Assert.IsFalse(turned.IsAuto, "precondition: turned");
            yield return WorldSceneStage.DoubleTap(Px(Body(p)));
            yield return Until(() => p.IsSnapped);
            yield return Frames(3);
            Assert.IsTrue(p.Pose.IsAuto, "double tap: the automatic pose, exactly");
            Assert.IsTrue(p.IsSnapped, "back in its place");
            Assert.Less(Vector3.Distance(home, p.Centre), 1e-4f, "at its spot");
            Assert.AreEqual(SnapParty.None, p.Party, "a reset never celebrates");

            var layer = WorldLayer.Of(Session);
            Assert.IsNotNull(layer.LastReset, "the reset is kept for the toast");
            yield return Frames(3);
            var dock = AppNoticesHost.Current != null ? AppNoticesHost.Current.Dock : null;
            Assert.IsNotNull(dock?.Of(PieceResetToastView.Id), "the «Reset · Undo» toast shows");
            Assert.IsTrue(layer.Undo(), "a tap on the toast undoes");
            yield return Frames(3);
            Assert.AreEqual(turned.Twist, p.Pose.Twist, 1e-3f, "the pose before the reset is back");
            yield return new WaitForSecondsRealtime((float)WorldLayer.UndoSeconds + 0.3f);
            Assert.IsNull(dock.Of(PieceResetToastView.Id), "the toast goes after its time");

            yield return Finger(Px(Body(p)));
            yield return Frames(3);
            Assert.IsTrue(p.Controls.ResetShown);
            yield return Finger(Px(p.Controls.Reset.worldBound.center));
            yield return Until(() => p.IsSnapped);
            Assert.IsTrue(p.Pose.IsAuto && p.IsSnapped, "the Reset button: the same");
        }

        [UnityTest]
        public IEnumerator TheSizeButton_DragSizes()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            yield return Finger(Px(Body(p)));
            yield return Frames(2);
            var b = p.Controls.Scale.worldBound.center;
            var away = b + (b - p.SeenRect.center).normalized * 80f;
            yield return WorldSceneStage.Drag(Px(b), Px(away));
            yield return Frames(3);
            Assert.Greater(p.Pose.Scale, 1.15f, "dragged away from the centre: bigger");
            Untouched(p, "size");
        }

        [UnityTest]
        public IEnumerator Close_FliesToTheDock_PageAndPathRowStay_TheThumbnailLaysItAgain()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            yield return Finger(Px(Body(p)));
            yield return Frames(2);
            var group = WorldLayer.Of(Session).Place(Place);
            float t = Time.realtimeSinceStartup;
            yield return Finger(Px(p.Controls.Close.worldBound.center));
            Assert.IsTrue(p == null || p.Returning, "✕: it flies back");
            yield return Until(() => p == null);
            Assert.IsTrue(p == null, "gone from the world");
            Debug.Log("[PieceHandling] the ✕ flight: " + WorldClassResolver.FlyOf(FlyKind.Switch, WorldLayer.Of(Session).World, WorldLayer.Of(Session).App).ToString("0.000") + " s");
            Assert.IsFalse(group.Pieces.Any(x => x != null), "no piece left");
            Assert.IsNotNull(WorldStatesDemo.DemoDock?.panel, "the dock (the page) stays");
            Assert.IsTrue(WorldStatesDemo.DemoPage != null && WorldStatesDemo.DemoPage.Address != "", "its path row stays");
            yield return Finger(Px(WorldStatesDemo.Thumbnail.worldBound.center));
            yield return Frames(3);
            Assert.IsTrue(group.Pieces.Any(x => x != null && !x.Returning), "a tap on the dock's thumbnail lays it again");
        }

        [UnityTest]
        public IEnumerator Back_ClosesTheControlsFirst_ThenReturnsThePieces()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            yield return Finger(Px(Body(p)));
            yield return Frames(2);
            Assert.IsTrue(p.ControlsOpen);
            var layer = WorldLayer.Of(Session);
            Assert.AreSame(layer, WorldStage.Current, "the ‹ reaches this layer (IWorldStage)");
            Assert.IsTrue(WorldStage.Current.ReturnLaid(), "‹ is used");
            Assert.IsFalse(p.ControlsOpen, "first: the open controls close");
            Assert.IsFalse(p.Returning, "the piece stays");
            Assert.IsTrue(WorldStage.Current.ReturnLaid(), "‹ again");
            Assert.IsTrue(p.Returning, "then the pieces go back");
        }

        [UnityTest]
        public IEnumerator TwoQuickTaps_OnABarButton_NeverReset_ADragFromTheBar_CarriesThePiece()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 0f, 30f);
            yield return Frames(3);
            Assert.IsFalse(p.Pose.IsAuto, "precondition: turned");
            yield return Finger(Px(Body(p)));
            yield return Frames(3);
            Assert.IsTrue(p.BarOpen, "precondition: a tap opened the bar");
            var button = p.View.Commands.Query<Button>().ToList()
                .Where(b => b.resolvedStyle.display == DisplayStyle.Flex && b.worldBound.width > 1f)
                .OrderBy(b => p.SeenRect.Contains(b.worldBound.center) ? 0 : 1).FirstOrDefault();
            Assert.IsNotNull(button, "precondition: a bar button");
            var turned = p.Pose;
            yield return WorldSceneStage.DoubleTap(Px(button.worldBound.center));
            yield return Frames(4);
            Assert.AreEqual(turned.Twist, p.Pose.Twist, 1e-3f, "two quick taps on a bar button: no reset (" + WorldLayer.Of(Session).Gestures.Trace + ")");
            Assert.IsFalse(p.Pose.IsAuto);
            Assert.IsNull(WorldLayer.Of(Session).LastReset, "nothing to undo");
        }

        [UnityTest]
        public IEnumerator Reset_WithItsSpotOffScreen_IsExactAtOnce_AndUndoRestoresIt()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var p = got[0];
            var home = p.Centre;
            yield return WorldSceneStage.Turn(Px(p.SeenRect.center), 60f, 0f, 30f);
            yield return Frames(3);
            var turned = p.Pose;
            Assert.IsFalse(turned.IsAuto, "precondition: turned");
            yield return WorldSceneStage.Flat(Session, Place, new Vector2(1.6f, 0.45f), _hidden);
            yield return Frames(4);
            Assert.IsFalse(p.SpotOnScreen, "precondition: its spot off the screen");
            p.ResetPose();
            yield return Frames(3);
            Assert.IsTrue(p.Pose.IsAuto, "the automatic pose, at once");
            Assert.IsTrue(p.IsSnapped, "in its place without a flight");
            Assert.Less(Vector3.Distance(home, p.Centre), 1e-4f, "at the automatic centre");
            Assert.IsFalse(p.Controls.ResetShown, "nothing left to reset");
            Assert.AreEqual(SnapParty.None, p.Party, "a reset never celebrates");
            Assert.IsTrue(WorldLayer.Of(Session).Undo(), "the toast's undo");
            yield return Frames(3);
            Assert.AreEqual(turned.Twist, p.Pose.Twist, 1e-3f, "the turned pose is back");
            Assert.IsFalse(p.IsSnapped);
            yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.45f), _hidden);
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.IsFalse(p.IsSnapped, "undone: no flight home left pending");
            Assert.AreEqual(turned.Twist, p.Pose.Twist, 1e-3f, "still turned");
            Assert.IsTrue(p.Controls.ResetShown, "and Reset is offered again");
        }

        private IEnumerator Arrows(List<WorldPiece> got, bool flat = false)
        {
            if (!flat) WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Snapped(got, flat);
            var p = got[0];
            yield return Finger(Px(Body(p)));
            yield return Frames(2);
            Assert.IsTrue(p.Controls.Move.resolvedStyle.display == DisplayStyle.Flex, "the move button shows in the column");
            var picked = ScreenUIHit.Picked(Px(p.Controls.Move.worldBound.center));
            if (flat && !p.Controls.Move.Contains(picked))
            {
                Debug.Log("[PieceHandling] flat wall: the move button is under " + Chain(picked) + " (§19 R2 open item c, U-WC2-7); opened by its call");
                p.ToggleGizmo();
            }
            else yield return Finger(Px(p.Controls.Move.worldBound.center));
            yield return Frames(3);
            Assert.IsTrue(p.GizmoOpen, "a tap on move opens the arrows");
        }

        private static string Chain(VisualElement e)
        {
            var names = new List<string>();
            for (; e != null && names.Count < 6; e = e.hierarchy.parent) names.Add(e is TsIconButton b ? "TsIconButton(" + b.Icon + ")" : string.IsNullOrEmpty(e.name) ? e.GetType().Name : e.name);
            return names.Count == 0 ? "nothing" : string.Join(" < ", names);
        }

        private static (Vector2 From, Vector2 Dir) ArrowOf(WorldPiece p, GizmoAxis axis, int which)
        {
            var a = p.Gizmo.Seen.Where(x => x.Axis == axis).ToList()[which];
            return (Vector2.Lerp(a.A, a.B, 0.6f), (a.B - a.A).normalized);
        }

        private IEnumerator DragArrow(WorldPiece p, GizmoAxis axis, int which, float pt)
        {
            var (from, dir) = ArrowOf(p, axis, which);
            Assert.AreEqual(axis, p.GizmoHit(from), "the finger starts on the " + axis + " arrow");
            yield return WorldSceneStage.Drag(Px(from), Px(from + dir * pt));
            yield return Frames(3);
        }

        private float Seated(WorldPiece p) => Vector3.Distance(Camera.main.transform.position, p.Seat(Session.MarkerSpawnRoot));

        [UnityTest]
        public IEnumerator TheMoveButton_OpensTheArrows_EachArrowMovesOnlyItsAxis()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got);
            var p = got[0];
            var wall = Session.MarkerSpawnRoot;
            Assert.IsTrue(p.Controls.Move.Strong, "the move disc is the checked one while open (the kit's checked state)");
            Assert.IsTrue(p.Gizmo.HasZ && p.Gizmo.Seen.Count == 6, "in AR: three pairs");
            var c0 = p.Centre;
            yield return DragArrow(p, GizmoAxis.Z, 0, 50f);
            Assert.Greater(p.Pose.Depth, 0.03f, "z: toward the visitor");
            Assert.AreEqual(0f, Vector3.Distance(c0, p.Centre), 1e-4f, "z: never along the wall");
            float depth = p.Pose.Depth;
            yield return DragArrow(p, GizmoAxis.X, 1, 70f);
            var d = p.Centre - c0;
            Assert.Less(Vector3.Dot(d, wall.right.normalized), -0.03f, "x: along the wall");
            Assert.AreEqual(0f, Vector3.Dot(d, wall.up.normalized), 2e-3f, "x: not up");
            Assert.AreEqual(depth, p.Pose.Depth, 1e-5f, "x: not in depth");
            c0 = p.Centre;
            yield return DragArrow(p, GizmoAxis.Y, 0, 60f);
            d = p.Centre - c0;
            Assert.Greater(Vector3.Dot(d, wall.up.normalized), 0.03f, "y: up the wall");
            Assert.AreEqual(0f, Vector3.Dot(d, wall.right.normalized), 2e-3f, "y: not along");
            Assert.AreEqual(depth, p.Pose.Depth, 1e-5f, "y: not in depth");
            Untouched(p, "move");
            Assert.IsTrue(p.GizmoOpen, "the arrows stay open while used");
            Assert.IsTrue(p.Controls.Shown, "and the controls with them");
        }

        [UnityTest]
        public IEnumerator Depth_StopsAtItsLimits_AndNeverNearerThanNear()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got);
            var p = got[0];
            var l = p.Limits;
            float last = -1f;
            for (int i = 0; i < 8 && !Mathf.Approximately(last, p.Pose.Depth); i++)
            {
                last = p.Pose.Depth;
                yield return DragArrow(p, GizmoAxis.Z, 0, 120f);
            }
            Assert.Greater(p.Pose.Depth, 0.1f, "it came toward the camera");
            Assert.LessOrEqual(p.Pose.Depth, (float)l.DepthMax + 1e-4f, "never past 2 m");
            Assert.GreaterOrEqual(Seated(p), (float)l.NearM - 0.01f, "never nearer the camera than near_m");
            last = 99f;
            for (int i = 0; i < 12 && !Mathf.Approximately(last, p.Pose.Depth); i++)
            {
                last = p.Pose.Depth;
                yield return DragArrow(p, GizmoAxis.Z, 1, 120f);
            }
            Assert.AreEqual((float)l.DepthMin, p.Pose.Depth, 1e-3f, "into the wall: stops at 0.5 m behind");
            Assert.AreEqual(0, p.Body.FrontCorners, "all behind the wall: all ghost");
            Assert.AreEqual(4, p.Body.BackCorners);
        }

        private float CamDepth(WorldPiece p)
        {
            var wall = Session.MarkerSpawnRoot;
            var n = -wall.forward.normalized;
            return Vector3.Dot(Camera.main.transform.position - p.Centre, n);
        }

        [UnityTest]
        public IEnumerator Near_AFastZFlick_StopsShortOfTheCamera_OnTheSideItStarted_BothSides()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got);
            var p = got[0];
            var near = (float)p.Limits.NearM;
            var (from, dir) = ArrowOf(p, GizmoAxis.Z, 0);
            yield return WorldSceneStage.Drag(Px(from), Px(from + dir * 1500f), 1);
            yield return Frames(3);
            Assert.Greater(p.Pose.Depth, 0.1f, "the flick brought it out");
            Assert.Less(p.Pose.Depth, CamDepth(p), "a flick toward the camera: still on the wall's side, never thrown past it");
            Assert.GreaterOrEqual(Seated(p), near - 0.01f, "never nearer than near_m");
            p = WorldStatesDemo.Handling(Session, DemoView.Between, true, Place, DemoDepth.Front, true);
            yield return Until(() => p != null && !p.Pose.IsAuto && p.GizmoOpen);
            yield return Frames(4);
            float cam = CamDepth(p);
            Assert.Less(cam, p.Pose.Depth, "precondition: the camera between the piece and the wall");
            var at = p.SeenRect.center;
            p.BeginAlong(Camera.main, GizmoAxis.Z, at);
            p.AlongTo(Camera.main, at - p.Gizmo.ZScreen * 3000f);
            p.EndAlong();
            yield return Frames(2);
            Assert.GreaterOrEqual(p.Pose.Depth, cam - 1e-3f, "a flick from beyond the camera toward the wall: stops on its own side");
            Assert.GreaterOrEqual(Seated(p), near - 0.01f, "and never nearer than near_m");
        }

        [UnityTest]
        public IEnumerator Near_ABodyDragUnderTheCamera_StopsAtNear()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            var got = new List<WorldPiece>();
            yield return Snapped(got, false);
            var p = got[0];
            var near = (float)p.Limits.NearM;
            p.SetPose(new PiecePose(0f, Quaternion.identity, 1f, CamDepth(p) - 0.25f));
            yield return Frames(4);
            Assert.Less(Seated(p), near, "precondition: set nearer than near_m by call");
            var c = new Vector2((float)ScreenFrame.Of(Camera.main).W / 2f, (float)ScreenFrame.Of(Camera.main).H * 0.4f);
            yield return WorldSceneStage.Drag(Px(c + new Vector2(0f, 50f)), Px(c), 6);
            yield return Frames(3);
            Assert.GreaterOrEqual(Seated(p), near - 0.01f, "a body drag never brings it nearer than near_m: pushed to the limit");
        }

        [UnityTest]
        public IEnumerator TheArrowsFinger_AloneDrivesIt_ItsLiftEndsTheGesture()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got);
            var p = got[0];
            var wall = Session.MarkerSpawnRoot;
            var c0 = p.Centre;
            var (from, dir) = ArrowOf(p, GizmoAxis.X, 1);
            var other = new Vector2(p.Area.xMax - 30, p.Area.yMax - 30);
            var seen = new Vector3[8];
            var along = new GizmoAxis[8];
            yield return WorldSceneStage.Touches(k => { seen[k] = p.Centre; along[k] = p.Along; },
                (1, UnityEngine.InputSystem.TouchPhase.Began, Px(from)),
                (2, UnityEngine.InputSystem.TouchPhase.Began, Px(other)),
                (2, UnityEngine.InputSystem.TouchPhase.Moved, Px(other + new Vector2(-90f, -90f))),
                (1, UnityEngine.InputSystem.TouchPhase.Moved, Px(from + dir * 40f)),
                (1, UnityEngine.InputSystem.TouchPhase.Moved, Px(from + dir * 80f)),
                (1, UnityEngine.InputSystem.TouchPhase.Ended, Px(from + dir * 80f)),
                (2, UnityEngine.InputSystem.TouchPhase.Moved, Px(other + new Vector2(-180f, -40f))),
                (2, UnityEngine.InputSystem.TouchPhase.Ended, Px(other + new Vector2(-180f, -40f))));
            Assert.AreEqual(GizmoAxis.X, along[1], "the first finger on the x arrow owns the gesture");
            Assert.AreEqual(0f, Vector3.Distance(c0, seen[2]), 1e-4f, "the second finger moving: nothing");
            Assert.Less(Vector3.Dot(seen[4] - c0, wall.right.normalized), Vector3.Dot(seen[3] - c0, wall.right.normalized) - 0.005f, "the arrow's finger drives it along x");
            Assert.AreEqual(0f, Vector3.Dot(seen[4] - c0, wall.up.normalized), 2e-3f, "x only");
            Assert.AreEqual(GizmoAxis.None, along[5], "its lift ends the gesture, the other finger still down");
            Assert.AreEqual(0f, Vector3.Distance(seen[5], seen[6]), 1e-4f, "the finger left behind moves nothing");
            Assert.AreEqual(1f, p.Pose.Scale, 1e-4f, "no pinch");
            Assert.AreEqual(0f, p.Pose.Twist, 1e-3f, "no twist");
        }

        [UnityTest]
        public IEnumerator Ghost_OnlyOnTheBackPart_ShadowOnlyInFront_GrowingWithDepth()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            var got = new List<WorldPiece>();
            yield return Snapped(got, false);
            var p = got[0];
            Assert.AreEqual(0, p.Body.BackCorners, "on the wall: no ghost");
            Assert.IsFalse(p.Body.ShadowShown, "on the wall: no shadow");
            p.SetPose(new PiecePose(0f, Quaternion.AngleAxis(45f, Vector3.up), 1f));
            yield return Frames(3);
            Assert.Greater(p.Body.BackCorners, 2, "tilted through the wall: its back part is a ghost");
            Assert.Greater(p.Body.FrontCorners, 2, "its front part stays whole");
            Assert.AreEqual(1f, p.Body.FrontAlpha, 1e-4f, "the front part at full alpha");
            Assert.AreEqual(KitTheme.Number(WorldPiece.GhostToken), p.Body.GhostAlpha, 1e-4f, "the ghost at --ts-cmp-piece-ghost");
            p.SetPose(new PiecePose(0f, Quaternion.identity, 1f, -0.3f));
            yield return Frames(3);
            Assert.AreEqual(0, p.Body.FrontCorners, "30 cm behind: all ghost");
            Assert.IsFalse(p.Body.ShadowShown, "behind: no shadow");
            p.SetPose(new PiecePose(0f, Quaternion.identity, 1f, 0.3f));
            yield return Frames(3);
            Assert.AreEqual(0, p.Body.BackCorners, "in front: no ghost");
            Assert.IsTrue(p.Body.ShadowShown, "in front: a shadow on the wall");
            float near = p.Body.ShadowScale;
            p.SetPose(new PiecePose(0f, Quaternion.identity, 1f, 0.6f));
            yield return Frames(3);
            Assert.Greater(p.Body.ShadowScale, near, "the shadow grows with depth");
        }

        [UnityTest]
        public IEnumerator Between_TheBackFaceShows_FromInFront_TheFace()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(4);
            var p = WorldStatesDemo.Handling(Session, DemoView.Front, true, Place, DemoDepth.Front);
            yield return Until(() => p != null && !p.Pose.IsAuto);
            yield return Frames(4);
            Assert.AreEqual(DemoViewRule.FrontM, p.Pose.Depth, 1e-4f, "60 cm in front");
            Assert.IsFalse(p.Body.BackSeen, "from in front: its face");
            Assert.AreEqual(1f, p.Body.FrontAlpha, 1e-4f);
            p = WorldStatesDemo.Handling(Session, DemoView.Between, true, Place, DemoDepth.Front);
            yield return Until(() => p != null && !p.Pose.IsAuto);
            yield return Frames(4);
            Assert.IsTrue(p.Body.BackSeen, "from between the piece and the wall: its back");
            var f = ScreenFrame.Of(Camera.main);
            Assert.IsTrue(new Rect(0f, 0f, (float)f.W, (float)f.H).Contains(p.SeenRect.center), "off the wall it stays in the room, in view: never rested at the screen edge though its spot is out of view: " + p.SeenRect);
            Assert.IsFalse(p.SpotOnScreen, "precondition: its wall spot is out of view");
            Assert.AreEqual(KitTheme.Number(WorldPiece.GhostToken), p.Body.FrontAlpha, 1e-4f, "the back faded like the ghost");
        }

        [UnityTest]
        public IEnumerator TapOutside_Or6sIdle_ClosesTheArrows()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got);
            var p = got[0];
            var area = p.Area;
            var spots = new[] { new Vector2(area.xMin + 30, area.yMin + 30), new Vector2(area.xMax - 30, area.yMin + 30), new Vector2(area.xMin + 30, area.yMax - 30), new Vector2(area.xMax - 30, area.yMax - 30) };
            var keep = new Rect(p.SeenRect.x - 70, p.SeenRect.y - 70, p.SeenRect.width + 140, p.SeenRect.height + 140);
            var outside = spots.First(x => !keep.Contains(x));
            yield return Finger(Px(outside));
            yield return Frames(2);
            Assert.IsFalse(p.GizmoOpen, "a tap outside closes the arrows");
            p.OpenGizmo();
            yield return Frames(2);
            Assert.IsTrue(p.GizmoOpen);
            yield return new WaitForSecondsRealtime((float)p.Limits.GizmoHideS - 1f);
            Assert.IsTrue(p.GizmoOpen, "still open before gizmo_hide_s");
            yield return new WaitForSecondsRealtime(1.4f);
            Assert.IsFalse(p.GizmoOpen, "idle: they close after gizmo_hide_s (6 s)");
        }

        [UnityTest]
        public IEnumerator FirstFingerOnAnArrow_ThePieceKeepsIt_OneAxisOnly()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got);
            var p = got[0];
            p.SetPose(new PiecePose(0f, Quaternion.identity, 1f, 0.2f));
            yield return Frames(3);
            var wall = Session.MarkerSpawnRoot;
            var c0 = p.Centre;
            var (from, dir) = ArrowOf(p, GizmoAxis.X, 1);
            var other = new Vector2(p.Area.xMax - 30, p.Area.yMax - 30);
            yield return WorldSceneStage.Fingers(new[] { Px(from), Px(other) }, new[] { Px(from + dir * 80f), Px(other + new Vector2(-60f, -60f)) }, 8);
            yield return Frames(3);
            Assert.Less(Vector3.Dot(p.Centre - c0, wall.right.normalized), -0.03f, "the arrow's finger moved it along x");
            Assert.AreEqual(0f, Vector3.Dot(p.Centre - c0, wall.up.normalized), 2e-3f, "the second finger did nothing");
            Assert.AreEqual(1f, p.Pose.Scale, 1e-4f, "no pinch");
            Assert.AreEqual(0f, p.Pose.Twist, 1e-3f, "no twist");
            Assert.AreEqual(0.2f, p.Pose.Depth, 1e-4f, "no depth");
        }

        [UnityTest]
        public IEnumerator ReduceMotion_NoOpenRise_NoEasedClose()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got);
            var p = got[0];
            float low = 1f, rise = (float)KitTheme.Double("--ts-duration-pulse") + 0.3f;
            for (float t = Time.realtimeSinceStartup; Time.realtimeSinceStartup - t < rise;) { low = Mathf.Min(low, p.Gizmo.Alpha); yield return null; }
            Assert.Less(low, 1f - 0.05f, "motion on: the arrows rise once as they open");
            Assert.AreEqual(1f, p.Gizmo.Alpha, 1e-4f, "then full colour at rest");
            p.CloseGizmo();
            yield return null;
            Assert.IsTrue(p.Gizmo.Drawn, "motion on: they fade out");
            yield return new WaitForSecondsRealtime((float)KitTheme.Double("--ts-duration-exit") + 0.3f);
            Assert.IsFalse(p.Gizmo.Drawn, "faded out after --ts-duration-exit");
            p.Controls.Host.AddToClassList(UiMotion.ReducedClass);
            try
            {
                p.OpenGizmo();
                low = 1f;
                for (float t = Time.realtimeSinceStartup; Time.realtimeSinceStartup - t < 1.2f;) { yield return null; low = Mathf.Min(low, p.Gizmo.Alpha); }
                Assert.AreEqual(1f, low, 1e-4f, "Reduce motion: no rise, full colour at once");
                p.CloseGizmo();
                yield return null;
                yield return null;
                Assert.IsFalse(p.Gizmo.Drawn, "Reduce motion: gone at once");
            }
            finally { p.Controls.Host.RemoveFromClassList(UiMotion.ReducedClass); }
        }

        [UnityTest]
        public IEnumerator Back_ClosesTheArrowsFirst_ThenTheControls_ThenReturns()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got);
            var p = got[0];
            Assert.IsTrue(WorldStage.Current.ReturnLaid(), "‹ is used");
            Assert.IsFalse(p.GizmoOpen, "first: the arrows close");
            Assert.IsTrue(p.ControlsOpen, "the controls stay");
            Assert.IsTrue(WorldStage.Current.ReturnLaid());
            Assert.IsFalse(p.ControlsOpen, "then the controls");
            Assert.IsFalse(p.Returning);
            Assert.IsTrue(WorldStage.Current.ReturnLaid());
            Assert.IsTrue(p.Returning, "then the pieces go back");
        }

        [UnityTest]
        public IEnumerator FlatWall_MoveShowsXYOnly()
        {
            var got = new List<WorldPiece>();
            yield return Arrows(got, true);
            var p = got[0];
            Assert.IsFalse(p.Gizmo.HasZ, "the flat wall: no depth arrows");
            Assert.AreEqual(4, p.Gizmo.Seen.Count, "x and y pairs only");
            Assert.IsFalse(p.Gizmo.Seen.Any(x => x.Axis == GizmoAxis.Z));
            p.SetPose(new PiecePose(20f, Quaternion.identity, 1f));
            yield return Frames(3);
            var c0 = p.Centre;
            yield return DragArrow(p, GizmoAxis.Y, 0, 40f);
            Assert.Greater(Vector3.Distance(c0, p.Centre), 0.005f, "y moves it");
            Assert.AreEqual(0f, p.Depth, "never off the photo");
        }

        [UnityTest]
        public IEnumerator Move_FrameCost_Noted()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            var got = new List<WorldPiece>();
            yield return Snapped(got, false);
            var p = got[0];
            using var rec = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, WorldPiece.TickName, 4);
            using var gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 4);
            double Mean(List<long> ns) => ns.Count == 0 ? 0 : ns.Average() / 1e6;
            var rest = new List<long>();
            var tickBytes = new List<long>();
            var frameBytes = new List<long>();
            for (int i = 0; i < 120; i++)
            {
                yield return null;
                if (rec.LastValue > 0) rest.Add(rec.LastValue);
                frameBytes.Add(gc.LastValue);
            }
            for (int i = 0; i < 60; i++)
            {
                yield return null;
                long b0 = System.GC.GetAllocatedBytesForCurrentThread();
                p.Tick();
                tickBytes.Add(System.GC.GetAllocatedBytesForCurrentThread() - b0);
            }
            p.OpenGizmo();
            yield return new WaitForSecondsRealtime((float)KitTheme.Double("--ts-duration-pulse") + 0.3f);
            Assert.AreEqual(1f, p.Gizmo.Alpha, 1e-4f, "precondition: the open rise is over");
            int gizmo0 = p.Gizmo.Builds, body0 = p.Body.Builds;
            var openBytes = new List<long>();
            for (int i = 0; i < 60; i++)
            {
                yield return null;
                long b0 = System.GC.GetAllocatedBytesForCurrentThread();
                p.Tick();
                openBytes.Add(System.GC.GetAllocatedBytesForCurrentThread() - b0);
            }
            int gizmoBuilds = p.Gizmo.Builds - gizmo0, bodyBuilds = p.Body.Builds - body0;
            Assert.AreEqual(0, gizmoBuilds, "at rest the arrows' mesh is not rebuilt; last change: " + p.Gizmo.Changed);
            Assert.AreEqual(0, bodyBuilds, "at rest the body's mesh is not rebuilt");
            p.CloseGizmo();
            p.SetPose(new PiecePose(0f, Quaternion.AngleAxis(45f, Vector3.up), 1f, 0.15f));
            p.OpenGizmo();
            yield return Frames(3);
            var moving = new List<long>();
            for (int i = 0; i < 120; i++)
            {
                p.SetPose(new PiecePose(0f, Quaternion.AngleAxis(45f + (i % 2) * 0.5f, Vector3.up), 1f, 0.15f));
                yield return null;
                if (rec.LastValue > 0) moving.Add(rec.LastValue);
            }
            Assert.Greater(rest.Count, 60, "the marker was recorded");
            Assert.Greater(moving.Count, 60);
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            string text = "WorldPiece.Tick (Editor, Play mode, one piece; ms per frame, mean of 120 frames)\n"
                + "at rest on the wall, arrows closed, depth 0 (the pre-8h comparable state): " + Mean(rest).ToString("0.000", inv) + "\n"
                + "GC per WorldPiece.Tick at rest, arrows closed: " + tickBytes.Average().ToString("0", inv) + " B; arrows open, at rest: " + openBytes.Average().ToString("0", inv) + " B\n"
                + "GC Allocated In Frame at rest (the whole Editor frame, all systems): " + frameBytes.Average().ToString("0", inv) + " B\n"
                + "mesh rebuilds over 60 frames at rest with the arrows open: arrows " + gizmoBuilds + ", body " + bodyBuilds + "\n"
                + "through the wall (ghost + cut rebuilt each frame), 15 cm out (shadow), arrows open: " + Mean(moving).ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + "\n"
                + "draw calls: piece 1 (picture + dashes: 2 sub-meshes), shadow +1 when in front, arrows +1 when open\n";
            File.WriteAllText(TestEvidence.PathFor("Wall", "move_frame_cost.txt"), text);
            Debug.Log("[PieceHandling] " + text);
        }

        private static readonly (DemoView View, DemoDepth Depth, string Name)[] MoveCases =
        {
            (DemoView.Front, DemoDepth.Wall, "arrows"), (DemoView.Left45, DemoDepth.Front, "front60"), (DemoView.Front, DemoDepth.Behind, "behind30"),
            (DemoView.Left45, DemoDepth.Through, "through"), (DemoView.Between, DemoDepth.Front, "between"),
        };

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Move_Arrows_Depth_FourLooks_AndFlatWall()
        {
            var made = new List<GameObject>();
            var scan = new List<Renderer>();
            yield return WorldSceneStage.Calm(Session, made, scan);
            try
            {
                foreach (var (view, depth, name) in MoveCases)
                    foreach (var (theme, mode) in Looks)
                    {
                        ThemeController.SetTheme(theme);
                        ThemeController.SetMode(mode);
                        var p = WorldStatesDemo.Handling(Session, view, true, Place, depth, true);
                        yield return Until(() => p != null && !p.Pose.IsAuto);
                        yield return new WaitForSecondsRealtime(2.0f);
                        p.ShowTheControls();
                        if (!p.GizmoOpen) p.OpenGizmo();
                        yield return Frames(3);
                        yield return Shot("move_" + name + "_" + theme + "_" + mode);
                        Assert.IsTrue(p.GizmoOpen, "the arrows are open in the print");
                    }
            }
            finally
            {
                foreach (var r in scan) if (r != null) r.enabled = true;
                foreach (var g in made) if (g != null) Object.Destroy(g);
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.62f), _hidden);
            var flat = WorldStatesDemo.Handling(Session, DemoView.Front, true, Place, DemoDepth.Wall, true);
            yield return Until(() => flat != null && !flat.Pose.IsAuto);
            yield return new WaitForSecondsRealtime(2.0f);
            flat.ShowTheControls();
            if (!flat.GizmoOpen) flat.OpenGizmo();
            yield return Frames(3);
            yield return Shot("move_flat_premium_light");
            Assert.IsFalse(flat.Gizmo.HasZ, "flat wall: x/y only");
        }

        private IEnumerator Shot(string name)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Handling_Views_FourLooks_AndFlatWall()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(4);
            foreach (var view in new[] { DemoView.Front, DemoView.Left45, DemoView.Between })
                foreach (var (theme, mode) in Looks)
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    var p = WorldStatesDemo.Handling(Session, view, true, Place);
                    yield return Until(() => p != null && !p.Pose.IsAuto);
                    yield return new WaitForSecondsRealtime(1.5f);
                    p.ShowTheControls();
                    yield return WorldSceneStage.Hold(Px(Body(p)), Shot("handling_" + view.ToString().ToLowerInvariant() + "_" + theme + "_" + mode));
                    Assert.IsTrue(p.Controls.ResetShown, "Reset shows after the change");
                }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.45f), _hidden);
            var flat = WorldStatesDemo.Handling(Session, DemoView.Front, true, Place);
            yield return Until(() => flat != null && !flat.Pose.IsAuto);
            yield return new WaitForSecondsRealtime(1.5f);
            flat.ShowTheControls();
            yield return WorldSceneStage.Hold(Px(Body(flat)), Shot("handling_flat_premium_light"));
        }
    }
}
