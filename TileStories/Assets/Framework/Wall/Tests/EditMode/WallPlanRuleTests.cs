// WallPlanRule: the wall plan's segments, bearing, seen and seat.
// A flat wall, a U (two +90 turns toward the visitor), a room without a plane, a faceless wall's places box; a pinhole camera for Seen; the seat under a notice (U-WC2-8e, §19 R8).
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallPlanRuleTests
    {
        private static WallFace Face(string id, float x0, float w, string joins = "", float turn = 0f) => new() { id = id, x0_cm = x0, w_cm = w, h_cm = 200f, joins = joins, turn_deg = turn };

        [Test]
        public void AFlatWall_IsOneSegmentOnTop_TheVisitorBelow()
        {
            var seg = WallPlanRule.Segments(null, 4.0);
            Assert.AreEqual(1, seg.Count);
            Assert.AreEqual(Vector2.zero, seg[0].A);
            Assert.AreEqual(new Vector2(4f, 0f), seg[0].B);
            var plan = WallPlanRule.Of(seg, new List<Vector3> { new(1f, 1f, -0.05f) }, 0, new Vector3(2f, 1.5f, -3f), Vector3.forward, 60, "1 m");
            Assert.AreEqual(3f, plan.Viewer.y, 1e-4f, "3 m in front of the wall = 3 m below it on the plan");
            Assert.AreEqual(0f, plan.Bearing, 1e-4f, "facing the wall: the cone points up");
            Assert.AreEqual(30f, plan.HalfFov, 1e-4f, "the camera's real horizontal field");
            Assert.AreEqual("1 m", plan.Metre);
        }

        [Test]
        public void AUWall_DrawsItsThreeFaces_TheArmsComingTowardTheVisitor()
        {
            var faces = new List<WallFace> { Face("l", 0, 100), Face("b", 100, 200, "l", 90), Face("r", 300, 100, "b", 90) };
            var seg = WallPlanRule.Segments(faces, 4.0);
            Assert.AreEqual(3, seg.Count, "one segment a face");
            Assert.AreEqual(seg[0].B.x, seg[1].A.x, 1e-4f, "the faces join");
            Assert.AreEqual(seg[0].B.y, seg[1].A.y, 1e-4f);
            Assert.AreEqual(seg[1].B.x, seg[2].A.x, 1e-4f);
            Assert.AreEqual(seg[1].B.y, seg[2].A.y, 1e-4f);
            Assert.Greater(seg[1].B.y - seg[1].A.y, 1.99f, "the middle face runs 2 m down the plan, toward the visitor (+90)");
        }

        [Test]
        public void AUWall_OnThePlan_ItsLongestFaceRunsAlongTheTop_TheVisitorBelow_TheArmsComingDown()
        {
            var faces = new List<WallFace> { Face("l", 0, 100), Face("b", 100, 200, "l", 90), Face("r", 300, 100, "b", 90) };
            var plan = WallPlanRule.Of(WallPlanRule.Segments(faces, 4.0), null, -1, new Vector3(0.5f, 1.5f, -1f), Vector3.right, 60, "");
            var back = plan.Segments[1];
            Assert.AreEqual(back.A.y, back.B.y, 1e-3f, "the back face level");
            Assert.AreEqual(2f, Mathf.Abs(back.B.x - back.A.x), 1e-3f, "at its length");
            Assert.Greater(plan.Viewer.y, back.A.y, "the visitor below it");
            foreach (var arm in new[] { plan.Segments[0], plan.Segments[2] })
                Assert.Greater(Mathf.Max(arm.A.y, arm.B.y), back.A.y + 0.99f, "each arm comes down toward the visitor");
            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, plan.Bearing), 1e-3f, "facing +x, the back face's normal in the U: the cone points up at it");
        }

        [Test]
        public void APlanelessRoom_DrawsNoWall_ItsPlacesCountAsSeen()
        {
            Assert.AreEqual(0, WallPlanRule.Segments(null, 0).Count, "a room without a plane: no wall invented, only its places");
            var place = new List<Vector3> { new(0f, 0f, 3f) };
            Assert.IsTrue(WallPlanRule.Seen(null, place, Pinhole, 0.1f, Area), "a place in the free area: the wall is seen");
            Assert.IsFalse(WallPlanRule.Seen(null, new List<Vector3> { new(0f, 0f, -3f) }, Pinhole, 0.1f, Area), "a place behind: not seen");
        }

        [Test]
        public void AFacelessWall_ItsPlacesBox_SeenBetweenItsPlaces_ARoomHasNone()
        {
            var places = new List<Vector3> { new(-30f, -1f, 3f), new(30f, 1f, 3f) };
            Assert.IsFalse(WallPlanRule.Seen(null, places, Pinhole, 0.1f, Area), "precondition: both places off the area's sides");
            Assert.IsTrue(WallPlanRule.Seen(WallPlanRule.PlacesBox(places, Vector3.zero), places, Pinhole, 0.1f, Area), "the wall between them, ahead: seen by its places' box");
            var room = new List<Vector3> { new(-3f, 0f, -3f), new(3f, 0f, 3f) };
            Assert.AreEqual(0, WallPlanRule.PlacesBox(room, Vector3.zero).Count, "standing inside its places: a room, no box");
        }

        [Test]
        public void TheCone_TurnsWithTheCamera_TheWallStays()
        {
            var seg = WallPlanRule.Segments(null, 4.0);
            var right = WallPlanRule.Of(seg, null, -1, new Vector3(2f, 1.5f, -3f), Vector3.right, 60, "");
            var left = WallPlanRule.Of(seg, null, -1, new Vector3(2f, 1.5f, -3f), Vector3.left, 60, "");
            var back = WallPlanRule.Of(seg, null, -1, new Vector3(2f, 1.5f, -3f), Vector3.back, 60, "");
            Assert.AreEqual(90f, right.Bearing, 1e-3f, "turned right: the cone points right");
            Assert.AreEqual(-90f, left.Bearing, 1e-3f);
            Assert.AreEqual(180f, Mathf.Abs(back.Bearing), 1e-3f, "turned round: down the plan");
            Assert.AreEqual(seg[0].A, right.Segments[0].A, "the wall stays on top");
            Assert.AreEqual(seg[0].B, back.Segments[0].B);
        }

        private static Vector2 Pinhole(Vector3 p) => new(200f + 200f * p.x / p.z, 400f - 200f * p.y / p.z);

        private static readonly Rect Area = new(0f, 100f, 400f, 600f);

        [Test]
        public void Seen_TheWallAhead_Yes_Behind_No_AcrossTheNearPlane_Clipped()
        {
            var ahead = new List<Vector3[]> { new[] { new Vector3(-1, -1, 3), new Vector3(1, -1, 3), new Vector3(1, 1, 3), new Vector3(-1, 1, 3) } };
            Assert.IsTrue(WallPlanRule.Seen(ahead, null, Pinhole, 0.1f, Area), "ahead: seen");
            var behind = new List<Vector3[]> { new[] { new Vector3(-1, -1, -3), new Vector3(1, -1, -3), new Vector3(1, 1, -3), new Vector3(-1, 1, -3) } };
            Assert.IsFalse(WallPlanRule.Seen(behind, null, Pinhole, 0.1f, Area), "behind: never seen (no mirrored projection)");
            var side = new List<Vector3[]> { new[] { new Vector3(10, -1, 3), new Vector3(12, -1, 3), new Vector3(12, 1, 3), new Vector3(10, 1, 3) } };
            Assert.IsFalse(WallPlanRule.Seen(side, null, Pinhole, 0.1f, Area), "off to the side: out of the area");
            var across = new List<Vector3[]> { new[] { new Vector3(-1, -1, -2), new Vector3(-1, -1, 2), new Vector3(-1, 1, 2), new Vector3(-1, 1, -2) } };
            Assert.IsTrue(WallPlanRule.Seen(across, null, Pinhole, 0.1f, Area), "a wall running past the camera: its part ahead counts");
            var underBar = new List<Vector3[]> { new[] { new Vector3(-1, 5, 3), new Vector3(1, 5, 3), new Vector3(1, 6, 3), new Vector3(-1, 6, 3) } };
            Assert.IsFalse(WallPlanRule.Seen(underBar, null, Pinhole, 0.1f, Area), "only under the top bars, outside the free area: not seen");
        }

        [Test]
        public void Seat_TopRight_SlidesUnderANotice_NullWhenNoRoom()
        {
            var at = WallPlanRule.Seat(Area, 120f, null, 8f);
            Assert.AreEqual(new Rect(280f, 100f, 120f, 120f), at, "top right of the free area");
            var notice = new Rect(20f, 90f, 360f, 60f);
            var under = WallPlanRule.Seat(Area, 120f, new[] { notice }, 8f);
            Assert.AreEqual(158f, under.Value.y, 1e-3f, "slid below the system notice + the gap");
            Assert.IsFalse(under.Value.Overlaps(notice));
            Assert.IsNull(WallPlanRule.Seat(new Rect(0, 0, 400, 100), 120f, null, 8f), "no room: no plan");
        }

        [Test]
        public void Height_IsThePlacesSpan_OrTheFaceAroundThem()
        {
            var places = new List<Vector3> { new(0, 1f, 0), new(1, 1.4f, 0) };
            var (lo, hi) = WallPlanRule.Height(places, 0);
            Assert.AreEqual(1f, lo, 1e-4f);
            Assert.AreEqual(1.4f, hi, 1e-4f);
            (lo, hi) = WallPlanRule.Height(places, 2);
            Assert.AreEqual(2f, hi - lo, 1e-4f, "a 2 m face round its places");
            Assert.AreEqual(1.2f, (lo + hi) / 2f, 1e-4f);
        }
    }
}
