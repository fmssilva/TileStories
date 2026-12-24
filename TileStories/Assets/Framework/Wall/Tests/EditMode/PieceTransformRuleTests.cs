// Handling a piece: each axis alone, limits, magnets on both sides.
// PieceTransformRule (pure): size 0.25-4x and the touch floor, twist wrap, tilt 15 deg per finger cm (Roll) and its cap, one axis per gesture locked on the fingers (a pivot pinch or twist too), magnets in and out, re-snap only at the automatic pose (a later one inside the place's magnet too), the coast, the masks; U-WC2-8h: an arrow moves one axis, depth and near limits on both sides, the depth magnet, the cut at the wall, the back seen from between, the shadow, the z arrow head-on.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class PieceTransformRuleTests
    {
        private static readonly HandlingLimits L = HandlingLimits.Default;
        private const float Eps = 0.01f;

        [Test]
        public void Size_FollowsTheSpread_WithinItsLimits_AndNeverUnderTheTouchTarget()
        {
            Assert.AreEqual(2f, PieceTransformRule.Size(1f, 100, 200, L), 1e-5);
            Assert.AreEqual(4f, PieceTransformRule.Size(1f, 100, 900, L), 1e-5, "4x at most");
            Assert.AreEqual(0.25f, PieceTransformRule.Size(1f, 100, 5, L), 1e-5, "0.25x at least");
            Assert.AreEqual(0.5f, PieceTransformRule.Size(1f, 100, 5, L, 88, 44), 1e-5, "a piece 88 pt across never under 44 pt");
            Assert.AreEqual(1f, PieceTransformRule.Size(1f, 0, 50, L), 1e-5, "no spread: unchanged");
        }

        [Test]
        public void TheTouchFloor_ReadsTheUntiltedSize_APinchOnAPieceTiltedTo75_NeverJumps()
        {
            var l = HandlingLimits.Default;
            var tilted = new PiecePose(0f, Quaternion.AngleAxis(75f, Vector3.right), 1f);
            float SeenMin(PiecePose p)
            {
                const float ptPerM = 400f;
                var turn = p.Turn;
                Vector3 r = turn * Vector3.right * 0.3f, u = turn * Vector3.up * 0.2f;
                var c = new[] { -r + u, r + u, r - u, -r - u };
                float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue;
                foreach (var v in c) { x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y); }
                return Mathf.Min(x1 - x0, y1 - y0) * ptPerM;
            }
            float seenTilted = SeenMin(tilted), seenFlat = SeenMin(PieceTransformRule.Untilted(tilted));
            Assert.Less(seenTilted, 44f, "precondition: seen tilted, the piece is under the touch target");
            Assert.Greater(PieceTransformRule.Size(1f, 100, 100, l, seenTilted, 44), 1.01f, "read tilted, a still pinch would jump the size up");
            Assert.AreEqual(1f, PieceTransformRule.Size(1f, 100, 100, l, seenFlat, 44), 1e-4f, "read untilted: a still pinch keeps the size");
            Assert.AreEqual(0f, PieceTransformRule.Untilted(tilted).TiltDeg, 1e-3f);
            Assert.AreEqual(20f, PieceTransformRule.Untilted(tilted.With(twist: 20f)).Twist, 1e-4f, "the twist stays");
        }

        [Test]
        public void Twist_Wraps_AndTilt_Is15DegPerCm_AcrossTheDrag_CappedAt75()
        {
            Assert.AreEqual(-170f, PieceTransformRule.Twist(170f, 20), 1e-4);
            var t = PieceTransformRule.Tilt(Quaternion.identity, new Vector2(0.02f, 0f), L);
            Assert.AreEqual(30f, Vector3.Angle(t * Vector3.forward, Vector3.forward), 0.05f, "2 cm = 30 deg");
            Assert.Greater((t * new Vector3(0, 0, -1)).x, 0.4f, "dragged right: the visitor-facing side turns right");
            Assert.AreEqual(0f, (t * Vector3.up - Vector3.up).magnitude, 1e-4, "a sideways drag turns about the up axis only");
            var far = PieceTransformRule.Tilt(Quaternion.identity, new Vector2(0f, 0.06f), L);
            Assert.AreEqual(75f, Vector3.Angle(far * Vector3.forward, Vector3.forward), 0.05f, "the photo's cap");
            var free = PieceTransformRule.Tilt(Quaternion.identity, new Vector2(0f, 0.08f), new HandlingLimits(0.25, 4, 15, 0.3, double.PositiveInfinity, 10, 10, 3, 0.1, 2));
            Assert.AreEqual(120f, Vector3.Angle(free * Vector3.forward, Vector3.forward), 0.1f, "no cap: free (3D)");
        }

        [Test]
        public void Split_LocksTheFirstAxisPastItsThreshold()
        {
            Assert.AreEqual(HandleAxis.None, PieceTransformRule.Split(100, 105, 3, new Vector2(5f, 0), true));
            Assert.AreEqual(HandleAxis.Size, PieceTransformRule.Split(100, 112, 3, Vector2.zero, true));
            Assert.AreEqual(HandleAxis.Twist, PieceTransformRule.Split(100, 102, 12, Vector2.zero, true));
            Assert.AreEqual(HandleAxis.Tilt, PieceTransformRule.Split(100, 101, 1, new Vector2(0, 15f), true));
            Assert.AreEqual(HandleAxis.None, PieceTransformRule.Split(100, 101, 1, new Vector2(0, 15f), false), "no tilt (the flat wall): a two-finger drag does nothing");
            Assert.AreEqual(HandleAxis.Size, PieceTransformRule.Split(120, 130, 0, new Vector2(5f, 0), true), "one finger still, the other out: the midpoint drifts half as far, still a pinch");
            Assert.AreEqual(HandleAxis.Twist, PieceTransformRule.Split(120, 121, 8.5, new Vector2(0, -8.5f), true), "one finger still, the other round it: still a twist");
        }

        [Test]
        public void Roll_IsTheFingersTravel_InMetresOfFinger_YUp()
        {
            var r = PieceTransformRule.Roll(new Vector2(0f, -63f), 63f);
            Assert.AreEqual(0.01f, r.y, 1e-6f, "1 finger cm up the screen = 1 cm of drag up");
            Assert.AreEqual(0f, r.x, 1e-6f);
            Assert.AreEqual(15f, Vector3.Angle(PieceTransformRule.Tilt(Quaternion.identity, r, L) * Vector3.forward, Vector3.forward), 0.05f, "the row's degrees per finger cm, at any distance");
            Assert.AreEqual(Vector2.zero, PieceTransformRule.Roll(new Vector2(10f, 0f), 0f));
        }

        [Test]
        public void Magnets_PullJustInside_LetGoJustOutside_EachAxis()
        {
            var twistIn = PieceTransformRule.Magnet(new PiecePose((float)L.MagnetTwist - Eps, Quaternion.identity, 1f), L);
            var twistOut = PieceTransformRule.Magnet(new PiecePose((float)L.MagnetTwist + Eps, Quaternion.identity, 1f), L);
            Assert.AreEqual(0f, twistIn.Twist);
            Assert.AreEqual((float)L.MagnetTwist + Eps, twistOut.Twist, 1e-5);
            var tiltIn = Quaternion.AngleAxis((float)L.MagnetTilt - Eps, Vector3.right);
            var tiltOut = Quaternion.AngleAxis((float)L.MagnetTilt + 0.05f, Vector3.right);
            Assert.AreEqual(0f, PieceTransformRule.Magnet(new PiecePose(0, tiltIn, 1f), L).TiltDeg, 1e-3);
            Assert.Greater(PieceTransformRule.Magnet(new PiecePose(0, tiltOut, 1f), L).TiltDeg, (float)L.MagnetTilt);
            Assert.AreEqual(1f, PieceTransformRule.Magnet(new PiecePose(0, Quaternion.identity, 1f + (float)L.MagnetScale - Eps), L).Scale);
            Assert.AreEqual(1f + (float)L.MagnetScale + Eps, PieceTransformRule.Magnet(new PiecePose(0, Quaternion.identity, 1f + (float)L.MagnetScale + Eps), L).Scale, 1e-5);
            Assert.IsTrue(PieceTransformRule.PullsPlace(0.099, L));
            Assert.IsFalse(PieceTransformRule.PullsPlace(0.101, L));
            int outside = PieceTransformRule.Pulls(new PiecePose(30, Quaternion.identity, 1f), L);
            int inside = PieceTransformRule.Pulls(new PiecePose(5, Quaternion.identity, 1f), L);
            Assert.IsTrue(PieceTransformRule.Entered(outside, inside), "coming back into a magnet ticks");
            Assert.IsFalse(PieceTransformRule.Entered(inside, inside), "staying in does not");
        }

        [Test]
        public void ReSnap_OnlyAtTheAutomaticPose_AndReset_IsExact()
        {
            Assert.IsTrue(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(9.9f, Quaternion.AngleAxis(2.9f, Vector3.up), 1.09f), L), 0, false, L), "every axis inside its magnet");
            Assert.IsFalse(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(10.1f, Quaternion.identity, 1f), L), 0, false, L), "twist outside");
            Assert.IsFalse(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(0, Quaternion.AngleAxis(3.1f, Vector3.up), 1f), L), 0, false, L), "tilt outside");
            Assert.IsFalse(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(0, Quaternion.identity, 1.11f), L), 0, false, L), "size outside");
            Assert.IsTrue(PieceTransformRule.Resnaps(PiecePose.Auto, 0.5, false, L), "the first placing: the overlap alone decides");
            Assert.IsTrue(PieceTransformRule.Resnaps(PiecePose.Auto, 0.099, true, L), "a later snap: inside the place's magnet");
            Assert.IsFalse(PieceTransformRule.Resnaps(PiecePose.Auto, 0.101, true, L), "a later snap: outside the place's magnet, it stays where the visitor put it");
            var auto = PiecePose.Auto;
            Assert.IsTrue(auto.IsAuto);
            Assert.AreEqual(Quaternion.identity, auto.Turn);
        }

        [Test]
        public void Coast_Fades_InItsTime_AndNeverUnderReduceMotion()
        {
            Assert.AreEqual(1, PieceTransformRule.Coast(1, 0, 0.3, false), 1e-9);
            Assert.AreEqual(0.5, PieceTransformRule.Coast(1, 0.15, 0.3, false), 1e-9);
            Assert.AreEqual(0, PieceTransformRule.Coast(1, 0.3, 0.3, false), 1e-9);
            Assert.AreEqual(0, PieceTransformRule.Coast(1, 0, 0.3, true), 1e-9, "reduce motion: no inertia");
        }

        [Test]
        public void Along_TheFingerRayOnTheAxis_MovesOnlyThatAxis()
        {
            var eye = new Vector3(0f, 0f, -1f);
            var ray0 = new Ray(eye, (new Vector3(0f, 0f, 0f) - eye).normalized);
            var ray = new Ray(eye, (new Vector3(0.2f, 0.15f, 0f) - eye).normalized);
            bool plane = PieceTransformRule.OnPlane(ray0, Vector3.forward);
            Assert.IsTrue(plane, "facing the wall: the wall-parallel plane");
            float x = PieceTransformRule.Along(Vector3.zero, Vector3.right, Vector3.forward, ray, plane) - PieceTransformRule.Along(Vector3.zero, Vector3.right, Vector3.forward, ray0, plane);
            float y = PieceTransformRule.Along(Vector3.zero, Vector3.up, Vector3.forward, ray, plane) - PieceTransformRule.Along(Vector3.zero, Vector3.up, Vector3.forward, ray0, plane);
            Assert.AreEqual(0.2f, x, 1e-4, "x: the finger's own x on the axis, its y ignored");
            Assert.AreEqual(0.15f, y, 1e-4, "y: its own y");
            Assert.AreEqual(0f, PieceTransformRule.Along(Vector3.zero, Vector3.forward, new Ray(eye, Vector3.forward)), 1e-6, "a ray along the axis: no move");
            var graze = new Ray(new Vector3(-1f, 0f, -0.01f), Vector3.right);
            Assert.IsFalse(PieceTransformRule.OnPlane(graze, Vector3.forward), "grazing: the closest point on the line, chosen once for the gesture");
            Assert.AreEqual(0f, PieceTransformRule.Along(Vector3.zero, Vector3.up, Vector3.forward, graze, false), 1e-4, "a grazing ray: the closest point, never a far plane hit");
            Assert.AreEqual(0.1f, PieceTransformRule.AlongScreen(new Vector2(-30f, 30f), new Vector2(-1f, 1f), 424.26f), 1e-3, "z: travel along the arrow's screen line");
            Assert.AreEqual(0f, PieceTransformRule.AlongScreen(new Vector2(30f, 30f), new Vector2(-1f, 1f), 400f), 1e-6, "across the arrow: nothing");
        }

        [Test]
        public void Depth_StopsAtItsLimits_AndNeverNearerTheCameraThanNear_BothSides()
        {
            Assert.AreEqual(2f, PieceTransformRule.Depth(2.5, 1.9, L, 10, 5), 1e-6, "2 m in front at most");
            Assert.AreEqual(-0.5f, PieceTransformRule.Depth(-0.9, -0.4, L, 10, 5), 1e-6, "0.5 m behind at most");
            Assert.AreEqual(1.99f, PieceTransformRule.Depth(1.99, 1.9, L, 10, 5), 1e-6, "just inside: free");
            Assert.AreEqual(0.7f, PieceTransformRule.Depth(0.8, 0.5, L, 1.0, 0), 1e-5, "camera 1 m out in front: stops 0.3 m short");
            Assert.AreEqual(0.69f, PieceTransformRule.Depth(0.69, 0.5, L, 1.0, 0), 1e-5, "0.31 m away: free");
            Assert.AreEqual(1.3f, PieceTransformRule.Depth(1.2, 1.5, L, 1.0, 0), 1e-5, "coming from beyond the camera: stops on its own side");
            Assert.AreEqual(0.8f, PieceTransformRule.Depth(0.8, 0.5, L, 1.0, 0.35), 1e-5, "camera 0.35 m aside: never nearer than 0.3 m anyway");
            float aside = PieceTransformRule.Depth(0.95, 0.5, L, 1.0, 0.2);
            Assert.AreEqual(1.0 - System.Math.Sqrt(0.09 - 0.04), aside, 1e-5, "0.2 m aside: the sphere's edge");
        }

        [Test]
        public void Near_AFlickPastTheCamera_StaysOnTheSideItStarted_ForDepthAndBothFlatAxes()
        {
            Assert.AreEqual(0.7f, PieceTransformRule.Depth(1.9, 0.5, L, 1.0, 0), 1e-5, "a flick from the wall side past the camera: stops 0.3 m short, never jumps beyond");
            Assert.AreEqual(1.3f, PieceTransformRule.Depth(0.1, 1.8, L, 1.0, 0), 1e-5, "a flick from beyond the camera toward the wall: stops on its side");
            Assert.AreEqual(1.0f, PieceTransformRule.Depth(1.9, 0.5, L, 1.0, 0.5), 1e-5, "camera well aside: still never past its plane");
            Assert.AreEqual(1.8f, PieceTransformRule.Depth(2.5, 0.5, L, 2.1, 0), 1e-5, "the far limit and the camera together: the nearer stop wins");
            var eye = new Vector3(0.5f, 0f, -0.1f);
            Assert.AreEqual(0.5f - Mathf.Sqrt(0.09f - 0.01f), PieceTransformRule.NearOnAxis(2f, Vector3.zero, Vector3.right, eye, Vector3.forward, 0.3f), 1e-5, "x: a flick toward the camera stops at the near disc");
            Assert.AreEqual(2f, PieceTransformRule.NearOnAxis(2f, Vector3.zero, Vector3.right, eye + new Vector3(0f, 0.4f, 0f), Vector3.forward, 0.3f), 1e-5, "the axis misses the near disc: free");
            Assert.AreEqual(-0.5f + Mathf.Sqrt(0.08f), PieceTransformRule.NearOnAxis(-2f, Vector3.zero, Vector3.right, new Vector3(-0.5f, 0f, -0.1f), Vector3.forward, 0.3f), 1e-5, "from the far side: stops on that side");
            var pushed = PieceTransformRule.OffNear(new Vector3(0.45f, 0f, 0f), eye, Vector3.forward, Vector3.right, 0.3f);
            Assert.AreEqual(0.3f, Vector3.Distance(pushed, eye), 1e-4, "a body drag under the camera: pushed to the near limit");
            Assert.AreEqual(new Vector3(1f, 0f, 0f), PieceTransformRule.OffNear(new Vector3(1f, 0f, 0f), eye, Vector3.forward, Vector3.right, 0.3f), "far enough: untouched");
            var past = PieceTransformRule.PastPlane(new Ray(new Vector3(0f, 0f, 0.5f), new Vector3(1f, 0f, -1f).normalized), new Vector3(0f, 0f, 0.8f), Vector3.forward, Vector3.right, 0.3f);
            Assert.AreEqual(new Vector3(0.3f, 0f, 0.8f), past, "its plane behind the finger's ray: stops at the limit the way the finger points");
        }

        [Test]
        public void DepthMagnet_PullsNearTheWall_AndOnlyDepthZeroReSnaps()
        {
            Assert.IsTrue(PieceTransformRule.Guided(0), "on the wall: rested at the screen edge when its spot is out of view");
            Assert.IsFalse(PieceTransformRule.Guided(0.6), "off the wall: it stays in the room");
            var cm = (float)L.MagnetCm / 100f;
            Assert.AreEqual(0f, PieceTransformRule.Magnet(new PiecePose(0, Quaternion.identity, 1f, cm - 0.001f), L).Depth, "just inside: back on the wall");
            Assert.AreEqual(cm + 0.001f, PieceTransformRule.Magnet(new PiecePose(0, Quaternion.identity, 1f, cm + 0.001f), L).Depth, 1e-6, "just outside: held");
            Assert.IsTrue(PieceTransformRule.Entered(PieceTransformRule.Pulls(new PiecePose(0, Quaternion.identity, 1f, 0.5f), L), PieceTransformRule.Pulls(new PiecePose(0, Quaternion.identity, 1f, 0.05f), L)), "entering the depth magnet ticks");
            Assert.IsFalse(new PiecePose(0, Quaternion.identity, 1f, 0.2f).IsAuto, "a piece off the wall is not automatic");
            Assert.IsFalse(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(0, Quaternion.identity, 1f, 0.2f), L), 0, false, L), "no re-snap off the wall");
            Assert.AreEqual(0.4f, new PiecePose(0, Quaternion.identity, 1f).With(depth: 0.4f).Depth, 1e-6);
        }

        private static readonly Vector3[] Square = { new(-0.5f, 0.5f, 0f), new(0.5f, 0.5f, 0f), new(0.5f, -0.5f, 0f), new(-0.5f, -0.5f, 0f) };
        private static readonly Vector2[] SquareUv = { new(0f, 1f), new(1f, 1f), new(1f, 0f), new(0f, 0f) };

        private static float Area(List<Vector3> p)
        {
            float a = 0f;
            for (int i = 0; i < p.Count; i++) a += p[i].x * p[(i + 1) % p.Count].y - p[(i + 1) % p.Count].x * p[i].y;
            return Mathf.Abs(a) / 2f;
        }

        [Test]
        public void Clip_TheGhostIsOnlyThePartBehindTheWall()
        {
            var front = PieceTransformRule.Clip(Square, SquareUv, new[] { 0.1f, 0.1f, 0.1f, 0.1f });
            Assert.AreEqual(4, front.Front.Count);
            Assert.AreEqual(0, front.Back.Count, "all in front: no ghost");
            var behind = PieceTransformRule.Clip(Square, SquareUv, new[] { -0.1f, -0.1f, -0.1f, -0.1f });
            Assert.AreEqual(0, behind.Front.Count);
            Assert.AreEqual(4, behind.Back.Count, "all behind: all ghost");
            Assert.IsTrue(behind.BackEdge.TrueForAll(e => e), "all its edges dashed");
            var cut = PieceTransformRule.Clip(Square, SquareUv, new[] { 0.3f, -0.1f, -0.1f, 0.3f });
            Assert.AreEqual(1f, Area(cut.Front) + Area(cut.Back), 1e-5, "the two parts make the piece");
            Assert.AreEqual(0.25f, Area(cut.Back), 1e-5, "the back quarter behind the wall");
            Assert.AreEqual(0.25f, cut.Back[0].x, 1e-5, "cut where the distance crosses 0");
            Assert.AreEqual(0.75f, cut.BackUv[0].x, 1e-5, "its uv follows");
            Assert.AreEqual(1, cut.BackEdge.FindAll(e => !e).Count, "the cut line is the one undashed edge");
        }

        [Test]
        public void BackSeen_FromBetween_Shadow_GrowsInFront_ZArrowHeadOn()
        {
            Assert.IsFalse(PieceTransformRule.BackSeen(new Vector3(0, 0, -2), new Vector3(0, 0, -0.6f), Vector3.back), "from in front: the face");
            Assert.IsTrue(PieceTransformRule.BackSeen(new Vector3(0.5f, 0, -0.3f), new Vector3(0, 0, -0.6f), Vector3.back), "from between the piece and the wall: the back");
            Assert.AreEqual(0f, PieceTransformRule.ShadowScale(0), "on the wall: no shadow");
            Assert.AreEqual(0f, PieceTransformRule.ShadowScale(-0.3), "behind: no shadow");
            Assert.Greater(PieceTransformRule.ShadowScale(1.0), PieceTransformRule.ShadowScale(0.6), "grows with depth");
            Assert.Greater(PieceTransformRule.ShadowScale(0.01), 1f);
            Assert.IsTrue(PieceTransformRule.HeadOn(new Vector2(2f, 1f), 24f));
            Assert.AreEqual(new Vector2(-1f, 1f).normalized, PieceTransformRule.ArrowScreenDir(new Vector2(2f, 1f), 24f), "head-on: the mockup's diagonal, down-left = toward you");
            Assert.AreEqual(new Vector2(0f, 1f), PieceTransformRule.ArrowScreenDir(new Vector2(0f, 60f), 24f), "seen from aside: its own direction");
        }

        [Test]
        public void Masks_Visit_Game_Flat()
        {
            Assert.IsTrue(PlacingAids.Visit().Can(PieceHandle.All));
            var game = PlacingAids.Game(0.5);
            Assert.IsTrue(game.Can(PieceHandle.Move | PieceHandle.Reset));
            Assert.IsFalse(game.Can(PieceHandle.Size));
            var flat = PlacingAids.Visit().Flat();
            Assert.IsFalse(flat.Can(PieceHandle.Tilt));
            Assert.IsFalse(flat.Can(PieceHandle.Depth));
            Assert.IsTrue(flat.Can(PieceHandle.Twist | PieceHandle.Size | PieceHandle.Move | PieceHandle.Close | PieceHandle.Reset));
            Assert.IsTrue(PlacingAids.Visit().Carried().Can(PieceHandle.All), "carrying keeps the mask");
            Assert.AreEqual(SnapParty.None, SnapAidRule.Party(0, SnapCause.Reset), "a reset never celebrates");
        }
    }
}
