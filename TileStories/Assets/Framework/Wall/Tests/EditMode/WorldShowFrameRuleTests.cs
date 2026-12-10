// The Show frame on the wall: 4 projected corners, at least 44 pt, kept in the band; off the band = the edge guide
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // WorldShowFrameRule (DC-197, DC-214; dc3 DC7 §2 c) on a phone's screen (390 x 844 pt at 1 pt per px), the camera area above a Half
    // card (0..506): the projection through a real camera's matrices, the perspective quad, the growth to 44 pt about the centre, the
    // move into the band, and off the band (or behind the camera) = the edge guide.
    [Category("Wall")]
    public class WorldShowFrameRuleTests
    {
        private const double W = 390, H = 844;
        private static readonly ScreenRect Band = new(16, 16, W - 32, 506 - 16);

        private static ScreenPoint[] Box(double x, double y, double w, double h) =>
            new[] { new ScreenPoint(x, y), new ScreenPoint(x + w, y), new ScreenPoint(x + w, y + h), new ScreenPoint(x, y + h) };

        [Test]
        public void Project_AWallSeenAtAnAngle_GivesAPerspectiveQuad()
        {
            // - a camera 1.5 m from the wall, turned 30° toward its right: a 40 cm square's near side looks taller than its far side
            var go = new GameObject("cam");
            try
            {
                var cam = go.AddComponent<Camera>();
                cam.fieldOfView = 60f;
                cam.aspect = (float)(W / H);
                go.transform.SetPositionAndRotation(new Vector3(0, 0, -1.5f), Quaternion.Euler(0, 30, 0));
                var vp = cam.projectionMatrix * cam.worldToCameraMatrix;
                var corners = WorldShowFrameRule.Square(new Vector3(0.6f, 0, 0), Vector3.right, Vector3.up, 0.4f);
                var seen = new ScreenPoint[4];
                for (int i = 0; i < 4; i++) seen[i] = WorldShowFrameRule.Project(corners[i], vp, W, H, 1);
                double left = seen[3].Y - seen[0].Y, right = seen[2].Y - seen[1].Y;
                Assert.Greater(System.Math.Abs(left - right), 1, "the two sides differ: perspective, not a rectangle");
                Assert.Less(seen[0].Y, seen[3].Y, "top above bottom (the UI's points grow downward)");
                Assert.Less(seen[0].X, seen[1].X, "left before right");
                Assert.IsFalse(seen[0].Behind);
                Assert.IsTrue(WorldShowFrameRule.Project(new Vector3(0, 0, -3f), vp, W, H, 1).Behind, "behind the camera: told");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void ALargeTarget_KeepsItsCorners()
        {
            var f = WorldShowFrameRule.Of(Box(100, 100, 120, 80), Band);
            Assert.IsTrue(f.OnBand);
            Assert.AreEqual(new Vector2(100, 100), f.Quad[0]);
            Assert.AreEqual(new Vector2(220, 180), f.Quad[2]);
        }

        [Test]
        public void ASmallTargetOrAPoint_GrowsTo44AboutItsCentre()
        {
            var f = WorldShowFrameRule.Of(Box(190, 200, 10, 30), Band);
            Assert.AreEqual(44, f.Quad[1].x - f.Quad[0].x, 1e-3, "each side at least 44 pt");
            Assert.AreEqual(44, f.Quad[3].y - f.Quad[0].y, 1e-3);
            Assert.AreEqual(195, (f.Quad[0].x + f.Quad[1].x) / 2, 1e-3, "about its centre");
            Assert.AreEqual(215, (f.Quad[0].y + f.Quad[3].y) / 2, 1e-3);
            var point = WorldShowFrameRule.Of(Box(150, 150, 0, 0), Band);
            Assert.AreEqual(new Vector2(128, 128), point.Quad[0], "a point: the 44 pt frame round it (DC-197)");
            Assert.AreEqual(new Vector2(172, 172), point.Quad[2]);
        }

        [Test]
        public void NearTheBandsEdge_TheFrameMovesIn_NeverShrinks()
        {
            // - a marker 6 pt from the band's left: its 44 pt frame would stick out; moved in whole
            var f = WorldShowFrameRule.Of(Box(20, 300, 4, 4), Band);
            Assert.AreEqual(16, f.Quad[0].x, 1e-3, "at the band's left");
            Assert.AreEqual(44, f.Quad[1].x - f.Quad[0].x, 1e-3, "still 44");
            // - against the card's top
            var low = WorldShowFrameRule.Of(Box(200, 500, 4, 4), Band);
            Assert.AreEqual(506, low.Quad[2].y, 1e-3, "its bottom on the card's top, never over the card");
        }

        [Test]
        public void OffTheBandOrBehind_IsOff_TheEdgeGuideFirst()
        {
            Assert.IsFalse(WorldShowFrameRule.Of(Box(500, 200, 40, 40), Band).OnBand, "off the right");
            Assert.IsFalse(WorldShowFrameRule.Of(Box(180, 640, 40, 40), Band).OnBand, "under the Half card");
            Assert.IsNull(WorldShowFrameRule.Of(Box(180, 640, 40, 40), Band).Quad, "no corners drawn");
            var behind = Box(100, 100, 40, 40);
            behind[2] = new ScreenPoint(140, 140, behind: true);
            Assert.IsFalse(WorldShowFrameRule.Of(behind, Band).OnBand, "a corner behind the camera");
            Assert.IsFalse(WorldShowFrameRule.Of(null, Band).OnBand);
        }

        [Test]
        public void HalfUnderAPanel_IsOff_TheEdgeGuideTowardIt()
        {
            // - DC-289: a marker whose box crosses the band's bottom (half under the chat or the card), its centre still in the band: no
            //   corners (never moved off it, never over the panel), the edge guide just past the edge it crosses
            var f = WorldShowFrameRule.Of(Box(150, 460, 80, 80), Band);
            Assert.IsFalse(f.OnBand, "crossing the band's bottom: off");
            Assert.IsNull(f.Quad, "no corners drawn");
            Assert.Greater(f.Toward.Y, Band.Bottom, "toward the bottom edge");
            Assert.AreEqual(190, f.Toward.X, 1e-3, "at its own x");
            var top = WorldShowFrameRule.Of(Box(150, 10, 80, 80), Band);
            Assert.IsFalse(top.OnBand, "crossing the top (the search): off");
            Assert.Less(top.Toward.Y, Band.T, "toward the top edge");
            var whole = WorldShowFrameRule.Of(Box(100, 100, 120, 80), Band);
            Assert.AreEqual(whole.Centre.X, whole.Toward.X, 1e-3, "on the band: toward = the centre");
        }
    }
}
