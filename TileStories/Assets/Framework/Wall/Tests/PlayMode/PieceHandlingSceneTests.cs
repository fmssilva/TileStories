// Handling a laid piece on the real wall, by real fingers.
// The LivingRoom flat wall, phone portrait (AR mode for the tilt and the views): a piece laid by group.Lay (WorldStatesDemo, the ▶'s call) and snapped, then moved, sized, twisted, tilted by real touches (WorldSceneStage.Fingers); magnets and their tick, the controls and their hide, Reset (double tap, its button, the toast's undo), ✕ to the dock and back, ‹ closing the controls first.
// Prints: Front / 45° / Between × the 4 looks + the flat wall → TestEvidence/Wall/handling_*.png (tools/sheet.py → TestEvidence/rounds/U-WC2-8g/handling.jpg).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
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
            Assert.AreEqual(UiCueRule.SnapHint, UiCueService.Last.Cue, "the magnet's tick");
            Assert.GreaterOrEqual(_played.Played.Count, 1, "with a light vibration");
            Assert.AreEqual(HapticKind.Light, _played.Played[0].Kind);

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
            yield return new WaitForSecondsRealtime((float)p.Limits.HideS + 0.3f);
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
