// Tests for WallFaceRule: faces, corners and the U
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The faces (the U; _6.0 decision 6): no Lab source. The dev wall's three prints, and a U of three joined faces
    [Category("Wall")]
    public class WallFaceRuleTests
    {
        // A 24 m U: 6 m, 12 m, 6 m, the inside corners +90 (toward the viewer)
        private static List<WallFace> U() => new List<WallFace>
        {
            PanoramaFixture.Face("left", "The left arm", 0, 600, ""),
            PanoramaFixture.Face("back", "The back", 600, 1200, "", "left", 90),
            PanoramaFixture.Face("right", "The right arm", 1800, 600, "", "back", 90),
        };

        [Test]
        public void FaceAt_ThePrints_AGapIsNoFace_AFacesRightEndIsItsOwn()
        {
            var faces = PanoramaFixture.Faces();
            Assert.AreEqual("print_zone_1", WallFaceRule.FaceAt(faces, 1806).id, "the Paco stands on zone 1's print");
            Assert.IsNull(WallFaceRule.FaceAt(faces, 600), "between Belem and Santos nothing is printed");
            Assert.AreEqual("print_zone_1", WallFaceRule.FaceAt(faces, 2067.7).id, "a print holds its right end");
            Assert.AreEqual("print_zone_3", WallFaceRule.FaceAt(faces, 1003).id);
            var spot = WallFaceRule.SpotOf(faces, 1806, 51.6).Value;
            Assert.AreEqual((98.3, 51.6), (System.Math.Round(spot.U, 3), spot.V), "the Paco in its print's own cm");
            Assert.IsNull(WallFaceRule.SpotOf(faces, 1806, 120), "below the panel's foot");
        }

        [Test]
        public void Frames_EachPrintIsItsOwnChain_AtItsOrigin_FacingTheViewer()
        {
            var frames = WallFaceRule.Frames(PanoramaFixture.Faces());
            Assert.AreEqual(3, frames.Count);
            foreach (var kv in frames)
            {
                Assert.AreEqual(kv.Key, kv.Value.Chain, "a free-standing face starts its own chain (its own tracking map)");
                Assert.AreEqual((0.0, 0.0, 1.0, 0.0, 0.0, -1.0), (kv.Value.OriginX, kv.Value.OriginZ, kv.Value.DirX, kv.Value.DirZ, kv.Value.NormalX, kv.Value.NormalZ));
            }
            var p = WallFaceRule.Position(PanoramaFixture.Faces(), frames, 1806, 51.6).Value;
            Assert.AreEqual(("print_zone_1", 0.983, -0.516, 0.0), (p.Face, System.Math.Round(p.X, 6), System.Math.Round(p.Y, 6), p.Z), "metres from the print's top-left corner");
        }

        [Test]
        public void TheU_ThreeJoinedFaces_EachArmTurnedTowardTheViewer()
        {
            var u = U();
            var frames = WallFaceRule.Frames(u);
            Assert.IsTrue(frames.Values.All(f => f.Chain == "left"), "one chain");
            Assert.AreEqual("back", WallFaceRule.FaceAt(u, 600).id, "a shared edge belongs to the face starting there");
            var back = frames["back"];
            Assert.AreEqual((6.0, 0.0, 0.0, -1.0), (back.OriginX, back.OriginZ, back.DirX, back.DirZ), "the back starts where the left arm ends, turned +90");
            var right = frames["right"];
            Assert.AreEqual((6.0, -12.0, -1.0, 0.0), (right.OriginX, right.OriginZ, right.DirX, right.DirZ));
            Assert.AreEqual((-1.0, 0.0), (back.NormalX, back.NormalZ), "the back faces the U's inside (x under 6)");
            Assert.AreEqual((0.0, 1.0), (right.NormalX, right.NormalZ), "the right arm faces the left arm");
            var a = WallFaceRule.Position(u, frames, 300, 0).Value;
            var b = WallFaceRule.Position(u, frames, 1200, 0).Value;
            var c = WallFaceRule.Position(u, frames, 2100, 0).Value;
            Assert.AreEqual((3.0, 0.0), (a.X, a.Z));
            Assert.AreEqual((6.0, -6.0), (b.X, b.Z));
            Assert.AreEqual((3.0, -12.0), (c.X, c.Z), "the two arms face each other across the U");
        }

        [Test]
        public void Corners_TheUsTwo_AMarkerNearOneSeesTwoFaces()
        {
            var corners = WallFaceRule.Corners(U());
            Assert.AreEqual(new[] { 600.0, 1800.0 }, corners.Select(c => c.XCm).ToArray());
            var near = WallFaceRule.CornerNear(U(), 590, 20).Value;
            Assert.AreEqual(("left", "back", 90.0), (near.Left, near.Right, near.TurnDeg));
            Assert.IsNull(WallFaceRule.CornerNear(U(), 900, 20));
            Assert.IsEmpty(WallFaceRule.Corners(PanoramaFixture.Faces()), "free-standing prints have no corner");
            var straight = U();
            straight[1].turn_deg = 0;
            Assert.AreEqual(1, WallFaceRule.Corners(straight).Count, "a straight join is no corner");
        }

        [Test]
        public void Problems_ThePrintsAreClean_EachBrokenFaceIsNamed()
        {
            Assert.IsEmpty(WallFaceRule.Problems(PanoramaFixture.Faces(), PanoramaFixture.Units()));
            Assert.IsEmpty(WallFaceRule.Problems(U(), new WallUnits(new WallPlaneData { w = 2400, h = 114 })));
            var bad = U();
            bad[2].x0_cm = 1790;
            bad.Add(PanoramaFixture.Face("left", "A copy", 2500, 0, ""));
            bad.Add(PanoramaFixture.Face("ghost", "The ghost", 2400, 10, "", "nowhere", 0));
            var problems = WallFaceRule.Problems(bad, new WallUnits(new WallPlaneData { w = 2405, h = 114 }));
            CollectionAssert.AreEquivalent(new[]
            {
                "A copy: its id left is taken", "A copy: no size", "A copy: outside the wall (2500 to 2500 cm of 2405)",
                "The right arm: overlaps The back", "The right arm: starts at 1790 cm, not where The back ends (1800 cm)",
                "The ghost: joins nowhere, which no face has", "The ghost: outside the wall (2400 to 2410 cm of 2405)",
            }, problems);
            var loop = new List<WallFace> { PanoramaFixture.Face("a", "A", 0, 100, "", "b", 90), PanoramaFixture.Face("b", "B", 100, 100, "", "a", 90) };
            Assert.That(WallFaceRule.Problems(loop, null), Has.Some.EqualTo("A: its chain of faces loops"));
            Assert.IsEmpty(WallFaceRule.Frames(loop));
        }

        [Test]
        public void Yaw_IsUnitys_Plus90TurnsXToMinusZ()
        {
            Assert.AreEqual((0.0, -1.0), WallFaceRule.Yaw(1, 0, 90));
            Assert.AreEqual((1.0, 0.0), WallFaceRule.Yaw(0, 1, 90));
            Assert.AreEqual((-1.0, 0.0), WallFaceRule.Yaw(1, 0, 180));
        }
    }
}
