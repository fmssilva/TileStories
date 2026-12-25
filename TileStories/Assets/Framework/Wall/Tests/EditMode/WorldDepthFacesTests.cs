// A world thing stands in front of its own face
// The distance from the wall along each face's normal (U-WORLD-FACES, §20i). No face, one face and the dev wall's three free prints answer the root (today's numbers, bit for bit); a U (three faces, two +90 turns) and a round wall (12 faces, 30 degrees apart) put each place on its face and lift it along that face's normal; the old single normal is red on the U's other arms.
// The wall's root stands anywhere in the room, turned; a faces edit rebuilds the frames.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldDepthFacesTests
    {
        private GameObject _root;
        private WallFaces _faces;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("faces root");
            _root.transform.SetPositionAndRotation(new Vector3(1f, 0.5f, 2f), Quaternion.Euler(0f, 20f, 0f));
            _faces = new WallFaces();
        }

        [TearDown]
        public void TearDown()
        {
            _faces.Sync(null, null);
            Object.DestroyImmediate(_root);
        }

        private static List<WallFace> U() => new()
        {
            PanoramaFixture.Face("left", "The left arm", 0, 600, ""),
            PanoramaFixture.Face("back", "The back", 600, 1200, "", "left", 90),
            PanoramaFixture.Face("right", "The right arm", 1800, 600, "", "back", 90),
        };

        private static List<WallFace> Round12() =>
            Enumerable.Range(0, 12).Select(i => PanoramaFixture.Face("r" + i, "Stretch " + i, i * 200, 200, "", i == 0 ? "" : "r" + (i - 1), i == 0 ? 0 : 30)).ToList();

        private Transform Root => _root.transform;

        private Vector3 Place(double xCm, float y, float cm, out Transform face)
        {
            var local = _faces.Lifted(new Vector3((float)(xCm / 100), y, 0f), true, cm, out face);
            return Root.TransformPoint(local);
        }

        private Vector3 FrontInRoot(Transform face) => Root.InverseTransformDirection(-face.forward);

        [Test]
        public void NoFace_OneFace_TheDevWallsFreePrints_AreTheRoot_TodaysNumbers()
        {
            var data = new Vector3(4.2f, -0.6f, 0f);
            var today = WorldDepth.Lifted(data, true, WorldDepth.MarkerCm);
            foreach (var faces in new[] { new List<WallFace>(), new List<WallFace> { PanoramaFixture.Face("one", "One", 0, 2400, "") }, PanoramaFixture.Faces() })
            {
                _faces.Sync(Root, faces);
                Assert.IsFalse(_faces.Turns, faces.Count + " free faces: nothing turns");
                Assert.AreEqual(0, Root.childCount, "no frame of its own: the root is every face's");
                Assert.AreSame(Root, _faces.At(data.x * 100), "the face of a place is the root");
                Assert.AreSame(Root, _faces.Near(Root.TransformPoint(data)));
                Assert.AreEqual(today, _faces.Lifted(data, true, WorldDepth.MarkerCm, out var face), "bit-equal to WorldDepth.Lifted");
                Assert.AreSame(Root, face);
                Assert.AreEqual(Quaternion.identity, _faces.Turn(face));
            }
            Assert.AreEqual(new Vector3(0.2f, 0.1f, 1.5f), _faces.Lifted(new Vector3(0.2f, 0.1f, 1.5f), true, 5f, out _), "a place with its own z (a 3D room) keeps it");
        }

        [Test]
        public void TheU_EachArmItsOwnNormal_MarkerPanelAndSeat_StandOffAlongIt_NearFindsIt()
        {
            _faces.Sync(Root, U());
            Assert.IsTrue(_faces.Turns);
            var fronts = new Dictionary<double, Vector3> { [300] = new(0, 0, -1), [1200] = new(-1, 0, 0), [2100] = new(0, 0, 1) };
            var frames = WallFaceRule.RootFrames(U());
            foreach (var (x, front) in fronts)
            {
                foreach (float cm in new[] { WorldDepth.MarkerCm, WorldDepth.PanelCm, WorldDepth.LiftCm })
                {
                    var at = Place(x, -0.5f, cm, out var face);
                    Assert.That(Vector3.Distance(front, FrontInRoot(face)), Is.LessThan(1e-4f), "x " + x + ": its arm's front " + front);
                    Assert.AreEqual(cm, WorldDepth.Cm(at, face.position, face.forward), 1e-3f, "x " + x + ": " + cm + " cm along its own face's normal");
                    var on = WallFaceRule.Position(U(), frames, x, 50).Value;
                    var want = Root.TransformPoint(new Vector3((float)on.X, (float)on.Y, (float)on.Z) + front * (cm / 100f));
                    Assert.Less(Vector3.Distance(want, at), 1e-4f, "x " + x + ": on its face's spot (WallFaceRule.Position), not on the root's straight line");
                }
                var near = Place(x, -0.5f, WorldDepth.MarkerCm, out var own);
                Assert.AreSame(own, _faces.Near(near), "x " + x + ": a point 5 cm in front of an arm finds that arm");
            }
            Assert.AreSame(_faces.At(1200), _faces.At(600), "a shared edge belongs to the face starting there");
            Assert.AreSame(Root, _faces.At(300), "the chain's first face is the root's own");
        }

        [Test]
        public void TheU_TodaysSingleNormal_IsOffOnTheOtherArms()
        {
            _faces.Sync(Root, U());
            foreach (double x in new[] { 1200.0, 2100.0 })
            {
                var data = new Vector3((float)(x / 100), -0.5f, 0f);
                var today = Root.TransformPoint(WorldDepth.Lifted(data, true, WorldDepth.MarkerCm));
                var right = Place(x, -0.5f, WorldDepth.MarkerCm, out var face);
                Assert.Greater(Vector3.Distance(today, right), 0.049f, "x " + x + ": the old answer misses its arm (the test is red on the old code)");
                Assert.Greater(Mathf.Abs(WorldDepth.Cm(today, face.position, face.forward) - WorldDepth.MarkerCm), 4.9f, "x " + x + ": the old point is not 5 cm in front of its arm");
            }
        }

        [Test]
        public void TheRoundWall_TwelveFaces_ThirtyDegreesApart_EveryStandOffInward_NearFindsEach()
        {
            _faces.Sync(Root, Round12());
            var middles = Enumerable.Range(0, 12).Select(i => Place(i * 200 + 100, -0.5f, 0f, out _)).ToList();
            var centre = middles.Aggregate(Vector3.zero, (a, b) => a + b) / 12f;
            for (int i = 0; i < 12; i++)
            {
                var at = Place(i * 200 + 100, -0.5f, WorldDepth.MarkerCm, out var face);
                var want = Quaternion.Euler(0f, 30f * i, 0f) * new Vector3(0, 0, -1);
                Assert.Less(Vector3.Distance(want, FrontInRoot(face)), 1e-4f, "face " + i + ": its front turned " + (30 * i) + " degrees");
                Assert.AreEqual(WorldDepth.MarkerCm, WorldDepth.Cm(at, face.position, face.forward), 1e-3f, "face " + i + ": 5 cm along its normal");
                Assert.Greater(Vector3.Dot(centre - middles[i], -face.forward), 0.5f, "face " + i + ": its stand-off points to the circle's inside");
                Assert.AreSame(face, _faces.Near(at), "face " + i + ": Near finds it");
            }
        }

        [Test]
        public void AFacesEdit_RebuildsTheFrames_TheRootOnlyWhenNothingTurns()
        {
            _faces.Sync(Root, U());
            Assert.AreEqual(2, Root.childCount, "the U's two turned arms have frames");
            _faces.Sync(Root, Round12());
            Assert.AreEqual(11, Root.childCount, "a round wall: 11 turned stretches");
            _faces.Sync(Root, PanoramaFixture.Faces());
            Assert.AreEqual(0, Root.childCount, "back to free prints: none");
        }
    }
}
