// Handling a piece: each axis alone, limits, magnets on both sides.
// PieceTransformRule (pure): size 0.25-4x and the touch floor, twist wrap, tilt 15 deg/cm and its cap, one axis per gesture, magnets in and out, re-snap only at the automatic pose, the coast, the masks.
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
            Assert.AreEqual(HandleAxis.None, PieceTransformRule.Split(100, 105, 3, new Vector2(0.002f, 0), true));
            Assert.AreEqual(HandleAxis.Size, PieceTransformRule.Split(100, 112, 3, Vector2.zero, true));
            Assert.AreEqual(HandleAxis.Twist, PieceTransformRule.Split(100, 102, 12, Vector2.zero, true));
            Assert.AreEqual(HandleAxis.Tilt, PieceTransformRule.Split(100, 101, 1, new Vector2(0, 0.01f), true));
            Assert.AreEqual(HandleAxis.None, PieceTransformRule.Split(100, 101, 1, new Vector2(0, 0.01f), false), "no tilt (the flat wall): a two-finger drag does nothing");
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
            Assert.IsTrue(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(9.9f, Quaternion.AngleAxis(2.9f, Vector3.up), 1.09f), L)), "every axis inside its magnet");
            Assert.IsFalse(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(10.1f, Quaternion.identity, 1f), L)), "twist outside");
            Assert.IsFalse(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(0, Quaternion.AngleAxis(3.1f, Vector3.up), 1f), L)), "tilt outside");
            Assert.IsFalse(PieceTransformRule.Resnaps(PieceTransformRule.Magnet(new PiecePose(0, Quaternion.identity, 1.11f), L)), "size outside");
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
