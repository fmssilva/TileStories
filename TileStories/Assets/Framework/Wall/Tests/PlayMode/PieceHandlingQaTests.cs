// Handling a laid piece in edge cases, by real fingers (U-WC2-8QA).
// AR from the front, at 45° and the side, at 0.6-2.5 m, and the flat wall: a drag stays on the wall plane under the finger; sequences never jump (PoseTrace, a step bound from the fingers' own step, a magnet only on its frame); magnets, re-snap and Reset after each; the axis lock; a lifted finger; Reduce motion; Speeds_Measured.
// Evidence → TestEvidence/rounds/U-WC2-8QA/: speeds.txt, notes.txt (one feel line a case), traces/<case>.csv; Prints_RealStates (marker over its laid piece, the bar with no room below) → prints/ for real_states.jpg.
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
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
    public class PieceHandlingQaTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private static readonly float Cm = DockHeightRule.PtPerCm;
        private static string Dir => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-8QA"));
        private readonly List<GameObject> _hidden = new();
        private readonly List<GameObject> _made = new();
        private readonly List<Renderer> _off = new();
        private IHaptics _haptics;
        private NullHaptics _played;
        private Pose _camera;
        private float _fov;
        private bool _ortho;
        private MotionLevel _motion;
        private bool _cut;
        private PoseTrace _trace;

        [UnitySetUp]
        public IEnumerator KeepState()
        {
            _haptics = UiCueService.Haptics;
            _played = new NullHaptics();
            UiCueService.Haptics = _played;
            _camera = new Pose(Camera.main.transform.position, Camera.main.transform.rotation);
            (_fov, _ortho) = (Camera.main.fieldOfView, Camera.main.orthographic);
            (_motion, _cut) = (ThemeController.Motion, ThemeController.ReduceCut);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (_trace != null) Object.Destroy(_trace.gameObject);
            UiCueService.Haptics = _haptics;
            ThemeController.SetMotion(_motion, _cut);
            if (Session != null)
            {
                WorldStatesDemo.Reset(Session);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            foreach (var g in _made) if (g != null) Object.Destroy(g);
            foreach (var r in _off) if (r != null) r.enabled = true;
            if (Camera.main != null)
            {
                Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                (Camera.main.fieldOfView, Camera.main.orthographic) = (_fov, _ortho);
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            _made.Clear();
            _off.Clear();
            yield return null;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static Vector2 Px(Vector2 pt) => ScreenFrame.Of(Camera.main).ToPx(pt);

        private static Vector2 Pt(Vector3 world) => ScreenFrame.Of(Camera.main).ToPt(Camera.main.WorldToScreenPoint(world));

        private static IEnumerator Until(System.Func<bool> done, float s = 3f)
        {
            float t = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t < s) yield return null;
        }

        private Transform Wall => Session.MarkerSpawnRoot;

        private static Vector3 Home(WorldPiece p)
        {
            var s = p.Spot;
            return (s[0] + s[1] + s[2] + s[3]) / 4f;
        }

        private IEnumerator Laid(List<WorldPiece> into, DemoView view = DemoView.Front, float distanceM = 0f, bool flat = false)
        {
            if (flat) yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.45f), _hidden);
            else
            {
                WallArSessionHost.Of(Session).ShowFlat(false);
                yield return Frames(3);
            }
            var piece = WorldStatesDemo.Handling(Session, view, false, Place);
            Assert.IsNotNull(piece, "laid through the Handling demo (group.Lay)");
            yield return Until(() => piece.IsSnapped);
            if (distanceM > 0f) Aim(piece, view, distanceM);
            yield return Frames(4);
            Assert.IsTrue(piece.IsSnapped && piece.Pose.IsAuto, "precondition: snapped, the automatic pose");
            Assert.IsFalse(piece.Away, "precondition: the camera's aim keeps its place in view (Follow holds it on the wall)");
            _played.Played.Clear();
            _trace = new GameObject("PoseTrace").AddComponent<PoseTrace>();
            _trace.Follow(piece, Wall);
            into.Add(piece);
        }

        private void Aim(WorldPiece p, DemoView view, float distanceM)
        {
#if UNITY_EDITOR
            Assert.IsTrue(Session.TryGetComponent(out MockLocalizationProvider mock), "precondition: the mock tracker");
            mock.Place(DemoViewRule.Of(view, Home(p), Wall.forward, Wall.up, distanceM, Camera.main.fieldOfView, DemoViewRule.Raise));
#endif
        }

        private static IEnumerator Drag(Vector2 fromPt, Vector2 byCm, int moves = 10) => WorldSceneStage.Drag(Px(fromPt), Px(fromPt + byCm * Cm), moves);

        private static IEnumerator Pinch(Vector2 c, float half, float ratio, int moves = 10) =>
            WorldSceneStage.Fingers(new[] { Px(c - new Vector2(half, 0)), Px(c + new Vector2(half, 0)) }, new[] { Px(c - new Vector2(half * ratio, 0)), Px(c + new Vector2(half * ratio, 0)) }, moves);

        private static IEnumerator Push(Vector2 c, Vector2 byPt, int moves = 10) =>
            WorldSceneStage.Fingers(new[] { Px(c + new Vector2(-30, 0)), Px(c + new Vector2(30, 0)) }, new[] { Px(c + new Vector2(-30, 0) + byPt), Px(c + new Vector2(30, 0) + byPt) }, moves);

        private static IEnumerator Twist(WorldPiece p, float deg, int moves = 12) => WorldSceneStage.Turn(Px(p.SeenRect.center), Mathf.Clamp(0.35f * Mathf.Min(p.SeenRect.width, p.SeenRect.height), 20f, 60f), 0f, deg, moves);

        private static Vector2 Body(WorldPiece p) => p.SeenRect.center - new Vector2(0f, p.SeenRect.height * 0.2f);

        private Vector3 Grab(Vector2 pt, WorldPiece p)
        {
            var ray = Camera.main.ScreenPointToRay(Px(pt));
            var plane = new Plane(Wall.forward, p.Centre);
            Assert.IsTrue(plane.Raycast(ray, out float d), "the finger's ray meets the piece's plane");
            return ray.GetPoint(d);
        }

        private float OffWall(WorldPiece p) => Vector3.Dot(p.Centre - Wall.position, Wall.forward.normalized);

        private IEnumerator Stroke(WorldPiece p, Vector2 byCm, List<string> notes, string name, int moves = 10)
        {
            var from = Body(p);
            var w0 = Grab(from, p);
            var c0 = p.Centre;
            float off0 = OffWall(p);
            int row = _trace.Rows.Count;
            yield return Drag(from, byCm, moves);
            yield return Frames(3);
            var to = from + byCm * Cm;
            float under = Vector2.Distance(Pt(w0 + (p.Centre - c0)), to);
            float drift = _trace.Rows.Skip(row).Select(r => Mathf.Abs(r.OffWall - off0)).DefaultIfEmpty(0f).Max();
            notes.Add(name + " under " + F(under) + " pt, off the wall ±" + F(drift * 1000f) + " mm, moved " + F(Vector3.Distance(c0, p.Centre) * 100f) + " cm");
            Assert.Greater(Vector3.Distance(c0, p.Centre), 0.01f, name + ": it moved (" + WorldLayer.Of(Session).Gestures.Trace + ")");
            Assert.LessOrEqual(drift, 0.001f, name + ": the same distance off the wall all the way (on the wall's plane, never the view's)");
            Assert.LessOrEqual(under, 8f, name + ": the grabbed point stays under the finger");
        }

        [UnityTest]
        public IEnumerator At45_AOneFingerDrag_StaysOnTheWallPlane_UnderTheFinger()
        {
            var notes = new List<string>();
            foreach (var view in new[] { DemoView.Left45, DemoView.Right45 })
            {
                var got = new List<WorldPiece>();
                yield return Laid(got, view);
                var p = got[0];
                yield return Stroke(p, new Vector2(1.5f, 0f), notes, view + " right");
                yield return Stroke(p, new Vector2(0f, -1.5f), notes, view + " up");
                yield return Stroke(p, new Vector2(-3f, 1.5f), notes, view + " diagonal");
                Untouched(p);
                Save(view.ToString(), _trace);
                Object.Destroy(_trace.gameObject);
            }
            Note("At45", string.Join("; ", notes));
        }

        [UnityTest]
        public IEnumerator FromTheSide_AGrazingDrag_NeverJumps()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got, DemoView.Side);
            var p = got[0];
            var notes = new List<string>();
            foreach (var by in new[] { new Vector2(1.5f, 0f), new Vector2(-3f, 0f) })
            {
                int row = _trace.Rows.Count;
                yield return Drag(Body(p), by);
                yield return Frames(3);
                float step = Steps(row).Select(s => s.Metres).DefaultIfEmpty(0f).Max();
                notes.Add("side " + F(by.x) + " cm: largest step " + F(step * 100f) + " cm/frame, at " + F(Vector3.Distance(Camera.main.transform.position, p.Centre)) + " m");
                Assert.LessOrEqual(step, 0.25f, "a grazing drag never throws the piece (" + notes.Last() + ")");
            }
            Save("Side", _trace);
            Note("Side", string.Join("; ", notes));
        }

        [UnityTest]
        public IEnumerator Sequence_RotateMoveScale_NoJumps_ThenMagnetsResnap()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got);
            var p = got[0];
            yield return Twist(p, 40f);
            yield return Stroke(p, new Vector2(1.5f, 0.5f), new List<string>(), "move");
            yield return Pinch(p.SeenRect.center, 40f, 1.6f);
            yield return Frames(3);
            Assert.IsFalse(p.Pose.IsAuto || p.IsSnapped, "precondition: turned, moved, sized");
            NoJumps("RotateMoveScale", p, 1.5f * Cm / 10f, 40f / 12f, Mathf.Log(1.6f) / 10f, 0f);
            yield return Back(p, "RotateMoveScale");
        }

        [UnityTest]
        public IEnumerator Sequence_ScaleTiltMove_NoJumps_ThenMagnetsResnap()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got);
            var p = got[0];
            yield return Pinch(p.SeenRect.center, 40f, 1.4f);
            yield return Push(p.SeenRect.center, new Vector2(0, -0.6f * Cm));
            yield return new WaitForSecondsRealtime((float)p.Limits.InertiaS + 0.1f);
            yield return Stroke(p, new Vector2(-1.5f, 0f), new List<string>(), "move");
            Assert.Greater(p.Pose.TiltDeg, 2f, "precondition: tilted");
            NoJumps("ScaleTiltMove", p, 1.5f * Cm / 10f, 0f, Mathf.Log(1.4f) / 10f, 0.6f / 10f);
            float tilt = p.Pose.TiltDeg;
            yield return Push(p.SeenRect.center, new Vector2(0, 0.6f * Cm), 20);
            yield return new WaitForSecondsRealtime((float)p.Limits.InertiaS + 0.1f);
            Note("ScaleTiltMove.tiltBack", "tilted " + F(tilt) + "°, the same push back by hand leaves " + F(p.Pose.TiltDeg) + "° (magnet " + F((float)p.Limits.MagnetTilt) + "°)");
            yield return Back(p, "ScaleTiltMove");
        }

        [UnityTest]
        public IEnumerator Sequence_ArrowsPinchReset_NoJumps_ResetExact()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got);
            var p = got[0];
            var home = p.Centre;
            yield return Finger(Px(Body(p)));
            yield return Frames(2);
            yield return Finger(Px(p.Controls.Move.worldBound.center));
            yield return Frames(3);
            Assert.IsTrue(p.GizmoOpen, "precondition: a tap on move opens the arrows");
            foreach (var axis in new[] { GizmoAxis.X, GizmoAxis.Z })
            {
                var a = p.Gizmo.Seen.First(s => s.Axis == axis);
                var from = Vector2.Lerp(a.A, a.B, 0.6f);
                Assert.AreEqual(axis, p.GizmoHit(from), "the finger starts on the " + axis + " arrow");
                yield return WorldSceneStage.Drag(Px(from), Px(from + (a.B - a.A).normalized * Cm));
                yield return Frames(3);
            }
            Assert.Greater(Mathf.Abs(p.Pose.Depth), 0.01f, "precondition: z moved it off the wall");
            yield return Pinch(p.SeenRect.center, 40f, 1.5f);
            yield return Frames(3);
            NoJumps("ArrowsPinchReset", p, 1f * Cm / 10f * 2f, 0f, Mathf.Log(1.5f) / 10f, 0f);
            yield return WorldSceneStage.DoubleTap(Px(Body(p)));
            yield return Until(() => p.IsSnapped);
            yield return Frames(3);
            Assert.IsTrue(p.Pose.IsAuto, "double tap: the automatic pose");
            Assert.IsTrue(p.IsSnapped, "double tap: back in its place");
            Assert.Less(Vector3.Distance(home, p.Centre), 0.001f, "double tap: on its spot");
            Note("ArrowsPinchReset", "x and z 1 cm, pinch ×1.5, double tap: back exactly (" + F(Vector3.Distance(home, p.Centre) * 1000f) + " mm)");
        }

        [UnityTest]
        public IEnumerator TwoFingers_LiftOne_TheOtherMovesOn_NoJump()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got);
            var p = got[0];
            var c = p.SeenRect.center;
            var a = c + new Vector2(-50, 0);
            var b = c + new Vector2(50, 0);
            var steps = new List<(int, UnityEngine.InputSystem.TouchPhase, Vector2)> { (81, UnityEngine.InputSystem.TouchPhase.Began, Px(a)), (82, UnityEngine.InputSystem.TouchPhase.Began, Px(b)) };
            for (int i = 1; i <= 8; i++)
            {
                float r = i * 4f * Mathf.Deg2Rad;
                steps.Add((81, UnityEngine.InputSystem.TouchPhase.Moved, Px(c - 50f * new Vector2(Mathf.Cos(r), Mathf.Sin(r)))));
                steps.Add((82, UnityEngine.InputSystem.TouchPhase.Moved, Px(c + 50f * new Vector2(Mathf.Cos(r), Mathf.Sin(r)))));
            }
            var last = c - 50f * new Vector2(Mathf.Cos(32f * Mathf.Deg2Rad), Mathf.Sin(32f * Mathf.Deg2Rad));
            steps.Add((82, UnityEngine.InputSystem.TouchPhase.Ended, Px(c + 50f * new Vector2(Mathf.Cos(32f * Mathf.Deg2Rad), Mathf.Sin(32f * Mathf.Deg2Rad)))));
            int lifted = steps.Count - 1;
            for (int i = 1; i <= 10; i++) steps.Add((81, UnityEngine.InputSystem.TouchPhase.Moved, Px(last + new Vector2(i * 0.15f * Cm, 0))));
            steps.Add((81, UnityEngine.InputSystem.TouchPhase.Ended, Px(last + new Vector2(1.5f * Cm, 0))));
            Vector3 at = default;
            int row = 0;
            yield return WorldSceneStage.Touches(k => { if (k == lifted) { at = p.Centre; row = _trace.Rows.Count; } }, steps.ToArray());
            yield return Frames(3);
            Assert.Greater(Mathf.Abs(p.Pose.Twist), 20f, "precondition: two fingers twisted it");
            float moved = Vector3.Distance(at, p.Centre);
            float step = Steps(row).Select(s => s.Pt).DefaultIfEmpty(0f).Max();
            Save("LiftOne", _trace);
            Note("LiftOne", "after the 2nd finger lifts, the 1st moved it " + F(moved * 100f) + " cm, largest step " + F(step) + " pt/frame");
            Assert.Greater(moved, 0.03f, "the finger left on the piece moves it on (" + WorldLayer.Of(Session).Gestures.Trace + ")");
            Assert.LessOrEqual(step, 0.15f * Cm * 2f + 4f, "no jump when the 2nd finger lifts");
            Assert.IsFalse(p.Controls.Shown && p.Pose.IsAuto, "never read as a tap");
        }

        [UnityTest]
        public IEnumerator PinchThenPush_InOneHold_TheAxisStaysSize()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got);
            var p = got[0];
            var c = p.SeenRect.center;
            var steps = new List<(int, UnityEngine.InputSystem.TouchPhase, Vector2)> { (83, UnityEngine.InputSystem.TouchPhase.Began, Px(c + new Vector2(-40, 0))), (84, UnityEngine.InputSystem.TouchPhase.Began, Px(c + new Vector2(40, 0))) };
            for (int i = 1; i <= 8; i++)
            {
                steps.Add((83, UnityEngine.InputSystem.TouchPhase.Moved, Px(c + new Vector2(-40 - i * 4, 0))));
                steps.Add((84, UnityEngine.InputSystem.TouchPhase.Moved, Px(c + new Vector2(40 + i * 4, 0))));
            }
            for (int i = 1; i <= 8; i++)
            {
                steps.Add((83, UnityEngine.InputSystem.TouchPhase.Moved, Px(c + new Vector2(-72, -i * 6))));
                steps.Add((84, UnityEngine.InputSystem.TouchPhase.Moved, Px(c + new Vector2(72, -i * 6))));
            }
            steps.Add((83, UnityEngine.InputSystem.TouchPhase.Ended, Px(c + new Vector2(-72, -48))));
            steps.Add((84, UnityEngine.InputSystem.TouchPhase.Ended, Px(c + new Vector2(72, -48))));
            yield return WorldSceneStage.Touches(null, steps.ToArray());
            yield return Frames(3);
            Assert.Greater(p.Pose.Scale, 1.4f, "the pinch sized it");
            Assert.AreEqual(0f, p.Pose.TiltDeg, 1e-2f, "one axis a gesture: the push after the pinch never tilts");
            Note("PinchThenPush", "size " + F(p.Pose.Scale) + "×, tilt " + F(p.Pose.TiltDeg) + "°");
        }

        [UnityTest]
        public IEnumerator AxisLock_APivotPinchSizes_APivotTwistTwists_APushTilts()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got);
            var p = got[0];
            var c = p.SeenRect.center;
            var notes = new List<string>();
            yield return WorldSceneStage.Fingers(new[] { Px(c + new Vector2(-60, 0)), Px(c + new Vector2(60, 0)) }, new[] { Px(c + new Vector2(-60, 0)), Px(c + new Vector2(140, 0)) });
            yield return Frames(3);
            notes.Add("pivot pinch: size " + F(p.Pose.Scale) + "×, tilt " + F(p.Pose.TiltDeg) + "°, twist " + F(p.Pose.Twist) + "°");
            Assert.AreEqual(0f, p.Pose.TiltDeg, 1e-2f, "a pinch with one finger still never tilts (" + notes.Last() + ")");
            Assert.Greater(p.Pose.Scale, 1.3f, "a pinch with one finger still sizes");
            yield return WorldSceneStage.DoubleTap(Px(Body(p)));
            yield return Until(() => p.IsSnapped);
            yield return Frames(3);
            c = p.SeenRect.center;
            yield return WorldSceneStage.Fingers(new[] { Px(c + new Vector2(-60, 0)), Px(c + new Vector2(60, 0)) }, new[] { Px(c + new Vector2(-60, 0)), Px(c + new Vector2(60, -70)) });
            yield return Frames(3);
            notes.Add("pivot twist: twist " + F(p.Pose.Twist) + "°, tilt " + F(p.Pose.TiltDeg) + "°");
            Assert.AreEqual(0f, p.Pose.TiltDeg, 1e-2f, "a twist round one finger never tilts (" + notes.Last() + ")");
            Assert.Greater(Mathf.Abs(p.Pose.Twist), 15f, "a twist round one finger twists");
            yield return WorldSceneStage.DoubleTap(Px(Body(p)));
            yield return Until(() => p.IsSnapped);
            yield return Frames(3);
            yield return Push(p.SeenRect.center, new Vector2(0, -0.4f * Cm));
            yield return Frames(3);
            notes.Add("push 0.4 cm: tilt " + F(p.Pose.TiltDeg) + "°, size " + F(p.Pose.Scale) + "×");
            Assert.Greater(p.Pose.TiltDeg, 2f, "two fingers pushed together tilt");
            Note("AxisLock", string.Join("; ", notes));
        }

        [UnityTest]
        public IEnumerator Tilt_DegreesPerFingerCm_TheSameAtAnyDistance()
        {
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            var notes = new List<string>();
            foreach (var d in new[] { 0.6f, 2.5f })
            {
                var got = new List<WorldPiece>();
                yield return Laid(got, DemoView.Front, d);
                var p = got[0];
                yield return Push(p.SeenRect.center, new Vector2(0, -0.3f * Cm));
                yield return Frames(3);
                float want = (float)p.Limits.DegPerCm * 0.3f;
                notes.Add(F(d) + " m: " + F(p.Pose.TiltDeg) + "° for 0.3 finger cm (row " + F((float)p.Limits.DegPerCm) + "°/cm → " + F(want) + "°)");
                Assert.AreEqual(want, p.Pose.TiltDeg, want * 0.35f, "the Turn speed row in degrees per finger cm, at any distance (" + notes.Last() + ")");
                Object.Destroy(_trace.gameObject);
            }
            Note("TiltPerCm", string.Join("; ", notes));
        }

        private IEnumerator Back(WorldPiece p, string name)
        {
            float s = p.Pose.Twist;
            if (Mathf.Abs(s) > 1e-3f)
            {
                yield return Twist(p, 10f);
                float sign = Mathf.Sign((p.Pose.Twist - s) / 10f);
                yield return Twist(p, -p.Pose.Twist * sign);
                yield return Frames(3);
                Assert.AreEqual(0f, p.Pose.Twist, 1e-4f, name + ": twisted back near its turn, the magnet pulls it to 0");
            }
            if (Mathf.Abs(p.Pose.Scale - 1f) > 1e-4f)
            {
                yield return Pinch(p.SeenRect.center, 60f, 1f / p.Pose.Scale);
                yield return Frames(3);
                Assert.AreEqual(1f, p.Pose.Scale, 1e-4f, name + ": pinched back near its size, the magnet pulls it to 1");
            }
            if (p.Pose.TiltDeg > p.Limits.MagnetTilt)
            {
                Note(name + ".resnap", "tilt " + F(p.Pose.TiltDeg) + "° left after pushing back: only Reset brings it home");
                yield return WorldSceneStage.DoubleTap(Px(Body(p)));
                yield return Until(() => p.IsSnapped);
                Assert.IsTrue(p.Pose.IsAuto && p.IsSnapped, name + ": Reset restores the automatic pose");
                yield break;
            }
            Assert.AreEqual(0f, p.Pose.TiltDeg, 1e-2f, name + ": tilt within its magnet reads 0");
            int ticks = _played.Played.Count;
            var from = p.SeenRect.center;
            yield return WorldSceneStage.Drag(Px(from), Px(Pt(Home(p)) + (from - Pt(p.Centre)) + new Vector2(3f, -2f)));
            yield return Until(() => p.IsSnapped);
            yield return Frames(3);
            Note(name + ".resnap", "twist, size and position back by hand: snapped " + p.IsSnapped + ", ticks " + (_played.Played.Count - ticks) + ", party " + p.Party);
            Assert.IsTrue(p.IsSnapped, name + ": back in its magnets, it re-snaps (" + WorldLayer.Of(Session).Gestures.Trace + ")");
            Assert.IsTrue(p.Pose.IsAuto, name + ": re-snapped = the automatic pose");
            Assert.Less(Vector3.Distance(Home(p), p.Centre), 0.001f, name + ": on its spot");
        }

        [UnityTest]
        public IEnumerator Sequence_MoveFirstThenTwistBack_StillResnaps()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got);
            var p = got[0];
            yield return Twist(p, 30f);
            yield return Stroke(p, new Vector2(1.5f, 0f), new List<string>(), "out");
            var from = p.SeenRect.center;
            yield return WorldSceneStage.Drag(Px(from), Px(Pt(Home(p)) + (from - Pt(p.Centre)) + new Vector2(4f, 0f)));
            yield return Frames(3);
            Assert.IsFalse(p.IsSnapped, "precondition: still twisted, not snapped");
            float s = p.Pose.Twist;
            yield return Twist(p, 10f);
            float sign = Mathf.Sign((p.Pose.Twist - s) / 10f);
            yield return Twist(p, -p.Pose.Twist * sign);
            yield return Until(() => p.IsSnapped);
            yield return Frames(3);
            Note("MoveFirst", "moved back over its spot while twisted, then twisted back: snapped " + p.IsSnapped + ", " + F(Vector3.Distance(Home(p), p.Centre) * 100f) + " cm off, twist " + F(p.Pose.Twist) + "°, overlap " + F((float)p.Overlap) + ", carried " + p.Carried + " (" + WorldLayer.Of(Session).Gestures.Trace + ")");
            Assert.IsTrue(p.IsSnapped && p.Pose.IsAuto, "the order of the way back does not matter: it re-snaps");
        }

        [UnityTest]
        public IEnumerator FlatWall_Sequences_UnderTheFingerAtAnyZoom_NoTilt_PinchOwnership()
        {
            var got = new List<WorldPiece>();
            yield return Laid(got, flat: true);
            var p = got[0];
            var flat = WallArSessionHost.Of(Session).FlatView;
            var notes = new List<string>();
            yield return Twist(p, 40f);
            yield return Stroke(p, new Vector2(1.2f, 0f), notes, "zoom " + F(flat.Zoom));
            yield return Pinch(p.SeenRect.center, 40f, 1.5f);
            yield return Push(p.SeenRect.center, new Vector2(0, -0.6f * Cm));
            yield return Frames(3);
            Assert.AreEqual(0f, p.Pose.TiltDeg, 1e-3f, "the flat wall never tilts");
            Assert.AreEqual(0f, p.Pose.Depth, 1e-5f, "nor moves in depth");
            NoJumps("Flat", p, 1.2f * Cm / 10f, 40f / 12f, Mathf.Log(1.5f) / 10f, 0f);
            yield return Back(p, "Flat");
            float zoom = flat.Zoom;
            yield return Pinch(p.SeenRect.center, 40f, 1.5f);
            yield return Frames(3);
            Assert.AreEqual(zoom, flat.Zoom, 1e-4f, "a pinch on the piece never zooms the photo");
            float scale = p.Pose.Scale;
            var away = OffThePiece(p);
            yield return Pinch(away, 30f, 1.6f);
            yield return Frames(3);
            notes.Add("pinch off the piece: photo zoom " + F(zoom) + " → " + F(flat.Zoom) + ", piece " + F(scale) + "× → " + F(p.Pose.Scale) + "×");
            Assert.AreEqual(scale, p.Pose.Scale, 1e-4f, "a pinch off the piece is the wall's, never the piece's");
            Assert.Greater(flat.Zoom, zoom, "a pinch off the piece zooms the photo");
            yield return Frames(4);
            if (!p.SeenRect.Overlaps(p.Area)) Assert.Inconclusive("the piece left the screen at zoom " + F(flat.Zoom));
            yield return Stroke(p, new Vector2(-1f, 0f), notes, "zoom " + F(flat.Zoom));
            Note("Flat", string.Join("; ", notes));
        }

        [UnityTest]
        public IEnumerator ReduceMotion_NoCoast_ResetAtOnce_MagnetsStillPull()
        {
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            var got = new List<WorldPiece>();
            yield return Laid(got);
            var p = got[0];
            yield return Push(p.SeenRect.center, new Vector2(0, -0.4f * Cm), 4);
            float at = p.Pose.TiltDeg;
            yield return new WaitForSecondsRealtime((float)p.Limits.InertiaS + 0.1f);
            Assert.Greater(at, 1f, "precondition: tilted (" + WorldLayer.Of(Session).Gestures.Trace + "; ortho " + Camera.main.orthographic + ", piece " + p.SeenRect + ")");
            Assert.AreEqual(at, p.Pose.TiltDeg, 0.01f, "Reduce motion: no coast after a flick");
            yield return Twist(p, 30f);
            yield return Twist(p, 3f - 30f);
            yield return Frames(3);
            Assert.AreEqual(0f, p.Pose.Twist, 1e-4f, "Reduce motion: the twist magnet still pulls");
            int frames = 0;
            yield return Stroke(p, new Vector2(1.5f, 0f), new List<string>(), "move");
            yield return WorldSceneStage.DoubleTap(Px(Body(p)));
            while (!(p.IsSnapped && p.Pose.IsAuto) && frames < 60) { frames++; yield return null; }
            Note("ReduceMotion", "flick: no coast; Reset home in " + frames + " frames after the double tap");
            Assert.IsTrue(p.IsSnapped && p.Pose.IsAuto, "Reset brings it home");
            Assert.LessOrEqual(frames, 2, "Reduce motion: Reset cuts home, no flight");
        }

        [UnityTest]
        public IEnumerator Speeds_Measured()
        {
            var lines = new List<string> { "U-WC2-8QA speeds (real touches, phone 390x844 pt, " + F(Cm) + " pt per finger cm; AR = the Editor's mock camera; move and arrows on a piece twisted 20°, outside the place's magnet)", "measure | where | value | unit | rec | 1.2.8 row" };
            foreach (var (view, d) in new[] { (DemoView.Front, 0.6f), (DemoView.Front, 1.2f), (DemoView.Front, 2.5f), (DemoView.Left45, 1.2f) })
            {
                string where = view + " " + F(d) + " m";
                var got = new List<WorldPiece>();
                ThemeController.SetMotion(MotionLevel.Reduced, false);
                yield return Laid(got, view, d);
                var p = got[0];
                yield return Push(p.SeenRect.center, new Vector2(0, -0.3f * Cm));
                yield return Frames(3);
                lines.Add(Row("tilt", where, p.Pose.TiltDeg / 0.3f, "deg per finger cm"));
                yield return Reset(p);
                ThemeController.SetMotion(_motion, _cut);
                yield return Push(p.SeenRect.center, new Vector2(0, -0.2f * Cm), 3);
                float released = p.Pose.TiltDeg, t0 = Time.realtimeSinceStartup, still = t0;
                float last = released;
                while (Time.realtimeSinceStartup - t0 < 1f)
                {
                    yield return null;
                    if (Mathf.Abs(p.Pose.TiltDeg - last) > 1e-3f) still = Time.realtimeSinceStartup;
                    last = p.Pose.TiltDeg;
                }
                lines.Add(Row("tilt coast after a flick", where, last - released, "deg"));
                lines.Add(Row("tilt coast lasts", where, still - t0, "s"));
                yield return Reset(p);
                yield return Twist(p, 30f);
                lines.Add(Row("twist", where, Mathf.Abs(p.Pose.Twist) / 30f, "deg per finger deg"));
                yield return Reset(p);
                yield return Pinch(p.SeenRect.center, 40f, 1.5f);
                yield return Frames(3);
                lines.Add(Row("size", where, p.Pose.Scale / 1.5f, "size per span ratio"));
                yield return Reset(p);
                yield return Twist(p, 20f);
                yield return Frames(3);
                var c0 = p.Centre;
                var from = Body(p);
                var w0 = Grab(from, p);
                yield return Drag(from, new Vector2(1f, 0f));
                yield return Frames(3);
                lines.Add(Row("move, 1 finger", where, Vector3.Distance(c0, p.Centre), "m per finger cm"));
                lines.Add(Row("move, off the finger", where, Vector2.Distance(Pt(w0 + (p.Centre - c0)), from + new Vector2(Cm, 0)), "pt"));
                yield return Finger(Px(Body(p)));
                yield return Frames(2);
                yield return Finger(Px(p.Controls.Move.worldBound.center));
                yield return Frames(3);
                if (p.GizmoOpen)
                    foreach (var axis in new[] { GizmoAxis.X, GizmoAxis.Z })
                    {
                        var a = p.Gizmo.Seen.First(s => s.Axis == axis);
                        var at = Vector2.Lerp(a.A, a.B, 0.6f);
                        if (p.GizmoHit(at) != axis) { lines.Add("arrow " + axis + " | " + where + " | not measured: the finger lands on " + p.GizmoHit(at) + " | | | "); continue; }
                        var c1 = p.Centre;
                        float d1 = p.Pose.Depth;
                        yield return WorldSceneStage.Drag(Px(at), Px(at + (a.B - a.A).normalized * Cm));
                        yield return Frames(3);
                        lines.Add(Row("arrow " + axis, where, axis == GizmoAxis.Z ? Mathf.Abs(p.Pose.Depth - d1) : Vector3.Distance(c1, p.Centre), "m per finger cm"));
                    }
                else lines.Add("arrows | " + where + " | not opened | | | ");
                Object.Destroy(_trace.gameObject);
            }
            Directory.CreateDirectory(Dir);
            File.WriteAllLines(Path.Combine(Dir, "speeds.txt"), lines);
            Debug.Log("[PieceHandlingQa] speeds:\n" + string.Join("\n", lines));
        }

        private static readonly Dictionary<string, (string Rec, string Row)> Recs = new()
        {
            ["tilt"] = ("15 per finger cm (row value; feel on the device, R12)", "Turn speed"),
            ["tilt coast after a flick"] = ("keep 0.3 s", "Keeps turning for"),
            ["tilt coast lasts"] = ("keep 0.3 s", "Keeps turning for"),
            ["twist"] = ("keep 1:1", "none (fixed)"),
            ["size"] = ("keep 1:1", "Smallest / Largest"),
            ["move, 1 finger"] = ("keep under the finger", "none (fixed)"),
            ["move, off the finger"] = ("≤ 8 pt", "none (fixed)"),
            ["arrow X"] = ("keep under the finger", "none (fixed)"),
            ["arrow Z"] = ("keep", "Depth range"),
        };

        private static string Row(string measure, string where, float value, string unit)
        {
            var (rec, row) = Recs.TryGetValue(measure, out var r) ? r : ("", "");
            return measure + " | " + where + " | " + F(value) + " | " + unit + " | " + rec + " | " + row;
        }

        private IEnumerator Reset(WorldPiece p)
        {
            if (!p.Handled) yield break;
            yield return WorldSceneStage.DoubleTap(Px(Body(p)));
            yield return Until(() => p.IsSnapped && p.Pose.IsAuto);
            yield return Frames(3);
        }

        private void NoJumps(string name, WorldPiece p, float fingerPt, float fingerDeg, float fingerLog, float fingerCm)
        {
            var l = p.Limits;
            float seenMax = 2f * fingerPt + 4f, twistMax = fingerDeg + 1f, logMax = 1.5f * fingerLog + 0.02f, tiltMax = (float)l.DegPerCm * fingerCm * 1.5f + 1f;
            float magnetPt = (float)l.MagnetCm / 100f * Mathf.Max(1f, PtPerM(p));
            var bad = new List<string>();
            foreach (var s in Steps(0))
            {
                bool home = s.Home || s.Snap;
                if (s.Pt > seenMax + (home ? magnetPt : 0f)) bad.Add("frame " + s.Frame + " seen " + F(s.Pt) + " pt > " + F(seenMax));
                if (s.Twist > twistMax + (s.AutoTwist ? (float)l.MagnetTwist : 0f)) bad.Add("frame " + s.Frame + " twist " + F(s.Twist) + "° > " + F(twistMax));
                if (s.Log > logMax + (s.AutoScale ? (float)l.MagnetScale * 1.1f : 0f)) bad.Add("frame " + s.Frame + " size " + F(s.Log) + " > " + F(logMax));
                if (s.Tilt > tiltMax + (s.AutoTilt ? (float)l.MagnetTilt : 0f)) bad.Add("frame " + s.Frame + " tilt " + F(s.Tilt) + "° > " + F(tiltMax));
            }
            Save(name, _trace);
            Note(name, (bad.Count == 0 ? "no jump" : bad.Count + " jumps: " + string.Join(", ", bad.Take(4))) + "; largest seen step " + F(Steps(0).Select(s => s.Pt).DefaultIfEmpty(0f).Max()) + " pt (bound " + F(seenMax) + ")");
            Assert.IsEmpty(bad, name + ": the pose never jumps");
        }

        private static Vector2 OffThePiece(WorldPiece p)
        {
            var area = p.Area;
            var taken = p.BarRect is Rect bar ? Rect.MinMaxRect(Mathf.Min(p.SeenRect.xMin, bar.xMin), Mathf.Min(p.SeenRect.yMin, bar.yMin), Mathf.Max(p.SeenRect.xMax, bar.xMax), Mathf.Max(p.SeenRect.yMax, bar.yMax)) : p.SeenRect;
            var tries = new[] { new Vector2(area.center.x, (area.yMin + taken.yMin) / 2f), new Vector2(area.center.x, (taken.yMax + area.yMax) / 2f), new Vector2((area.xMin + taken.xMin) / 2f, area.center.y), new Vector2((taken.xMax + area.xMax) / 2f, area.center.y) };
            float Room(Vector2 v) => Mathf.Min(Mathf.Min(v.y - area.yMin, area.yMax - v.y), Mathf.Abs(v.y - taken.center.y) - taken.height / 2f, Mathf.Max(Mathf.Abs(v.x - taken.center.x) - taken.width / 2f, Mathf.Abs(v.y - taken.center.y) - taken.height / 2f));
            var best = tries.OrderByDescending(Room).First();
            Assert.Greater(Room(best), 40f, "precondition: room off the piece and its bar for a pinch (" + taken + " in " + area + ")");
            return best;
        }

        private float PtPerM(WorldPiece p) => Vector2.Distance(Pt(p.Centre), Pt(p.Centre + Wall.right.normalized * 0.1f)) / 0.1f;

        private readonly struct Step
        {
            public readonly int Frame;
            public readonly float Pt, Metres, Twist, Log, Tilt;
            public readonly bool Home, Snap, AutoTwist, AutoScale, AutoTilt;

            public Step(PoseTrace.Row a, PoseTrace.Row b)
            {
                Frame = b.Frame;
                Pt = Vector2.Distance(a.Seen, b.Seen);
                Metres = Vector3.Distance(a.Centre, b.Centre);
                Twist = Mathf.Abs(Mathf.DeltaAngle(a.Twist, b.Twist));
                Log = Mathf.Abs(Mathf.Log(Mathf.Max(1e-4f, b.Scale) / Mathf.Max(1e-4f, a.Scale)));
                Tilt = Mathf.Abs(b.Tilt - a.Tilt);
                Home = a.Home || b.Home;
                Snap = a.Snapped != b.Snapped;
                AutoTwist = a.Twist == 0f || b.Twist == 0f;
                AutoScale = a.Scale == 1f || b.Scale == 1f;
                AutoTilt = a.Tilt == 0f || b.Tilt == 0f;
            }
        }

        private IEnumerable<Step> Steps(int from)
        {
            var r = _trace.Rows;
            for (int i = Mathf.Max(1, from + 1); i < r.Count; i++) yield return new Step(r[i - 1], r[i]);
        }

        private static void Untouched(WorldPiece p)
        {
            Assert.AreEqual(1f, p.Pose.Scale, 1e-4f, "size untouched");
            Assert.AreEqual(0f, p.Pose.Twist, 1e-3f, "twist untouched");
            Assert.AreEqual(0f, p.Pose.TiltDeg, 1e-2f, "tilt untouched");
        }

        private static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

        private static void Save(string name, PoseTrace trace)
        {
            string dir = Path.Combine(Dir, "traces");
            Directory.CreateDirectory(dir);
            var lines = new List<string> { "frame,seen_x,seen_y,centre_x,centre_y,centre_z,off_wall,twist,scale,tilt,depth,snapped,home" };
            foreach (var r in trace.Rows)
                lines.Add(string.Join(",", r.Frame, F(r.Seen.x), F(r.Seen.y), F(r.Centre.x), F(r.Centre.y), F(r.Centre.z), F(r.OffWall), F(r.Twist), F(r.Scale), F(r.Tilt), F(r.Depth), r.Snapped ? 1 : 0, r.Home ? 1 : 0));
            File.WriteAllLines(Path.Combine(dir, name + ".csv"), lines);
        }

        private static void Note(string name, string line)
        {
            Directory.CreateDirectory(Dir);
            string file = Path.Combine(Dir, "notes.txt");
            var lines = File.Exists(file) ? File.ReadAllLines(file).Where(x => !x.StartsWith(name + ": ")).ToList() : new List<string>();
            lines.Add(name + ": " + line);
            lines.Sort(System.StringComparer.Ordinal);
            File.WriteAllLines(file, lines);
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_RealStates_FourLooks()
        {
            string dir = Path.Combine(Dir, "prints");
            Directory.CreateDirectory(dir);
            var log = new List<string>();
            foreach (var (state, at) in new[] { ("marker", new Vector2(0.5f, 0.5f)), ("bar", new Vector2(0.5f, 0.3f)) })
                foreach (var (theme, mode) in Looks)
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    WorldStatesDemo.Reset(Session);
                    yield return WorldSceneStage.Flat(Session, Place, at, _hidden);
                    var p = WorldStatesDemo.Lay(Session, WorldLayer.Of(Session).Place(Place), Place, false);
                    yield return Until(() => p.IsSnapped);
                    yield return new WaitForSecondsRealtime(1.2f);
                    if (state == "bar")
                    {
                        yield return Pinch(p.SeenRect.center, 40f, 1.8f);
                        var low = Body(p);
                        yield return WorldSceneStage.Drag(Px(low), Px(low + new Vector2(0f, p.Area.yMax - p.SeenRect.yMax - 12f)));
                        yield return Frames(4);
                        yield return Finger(Px(Body(p)));
                        yield return new WaitForSecondsRealtime(0.6f);
                        log.Add(state + " " + theme + " " + mode + ": bar " + (p.BarRect.HasValue ? p.BarRect.Value.ToString() : "none") + ", inside " + p.BarInside + ", piece " + p.SeenRect + ", area " + p.Area);
                    }
                    else log.Add(state + " " + theme + " " + mode + ": marker at " + Pt(Marker(Place).transform.position) + ", piece " + p.SeenRect);
                    yield return Shot(Path.Combine(dir, state + "_flat_" + theme + "_" + mode + ".png"));
                }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            WorldStatesDemo.Reset(Session);
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return WorldSceneStage.Calm(Session, _made, _off);
            var ar = WorldStatesDemo.Lay(Session, WorldLayer.Of(Session).Place(Place), Place, false);
            yield return Until(() => ar.IsSnapped);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return Shot(Path.Combine(dir, "marker_ar_premium_light.png"));
            yield return Finger(Px(Body(ar)));
            yield return new WaitForSecondsRealtime(0.6f);
            log.Add("ar: bar " + ar.BarRect + ", inside " + ar.BarInside);
            yield return Shot(Path.Combine(dir, "bar_ar_premium_light.png"));
            File.WriteAllLines(Path.Combine(dir, "states.txt"), log);
        }

        private static IEnumerator Shot(string path)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(path, tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }

    [DefaultExecutionOrder(32000)]
    public sealed class PoseTrace : MonoBehaviour
    {
        public readonly struct Row
        {
            public readonly int Frame;
            public readonly Vector2 Seen;
            public readonly Vector3 Centre;
            public readonly float OffWall, Twist, Scale, Tilt, Depth;
            public readonly bool Snapped, Home;

            public Row(int frame, WorldPiece p, Transform wall)
            {
                Frame = frame;
                Seen = p.SeenRect.center;
                Centre = p.Centre;
                OffWall = Vector3.Dot(p.Centre - wall.position, wall.forward.normalized);
                (Twist, Scale, Tilt, Depth) = (p.Pose.Twist, p.Pose.Scale, p.Pose.TiltDeg, p.Pose.Depth);
                Snapped = p.IsSnapped;
                var s = p.Spot;
                Home = s != null && Vector3.Distance(p.Centre, (s[0] + s[1] + s[2] + s[3]) / 4f) < 1e-3f;
            }
        }

        public readonly List<Row> Rows = new();
        private WorldPiece _piece;
        private Transform _wall;

        public void Follow(WorldPiece piece, Transform wall) => (_piece, _wall) = (piece, wall);

        private void LateUpdate()
        {
            if (_piece != null && _wall != null) Rows.Add(new Row(Time.frameCount, _piece, _wall));
        }
    }
}
