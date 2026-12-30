// The Wall life kit on a turned face: pieces drawn in the face's frame.
// A U of three joined faces (+90 each): a piece on the back stands on the back's plane with the back's turn; a piece on a free face hangs from the root itself.
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallLifeTurnedFaceTests
    {
        private GameObject _root;

        [SetUp]
        public void SetUp() => _root = new GameObject("turned face root") { hideFlags = HideFlags.DontSave };

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        private static List<WallFace> U() => new List<WallFace>
        {
            PanoramaFixture.Face("left", "The left arm", 0, 600, ""),
            PanoramaFixture.Face("back", "The back", 600, 1200, "", "left", 90),
            PanoramaFixture.Face("right", "The right arm", 1800, 600, "", "back", 90),
        };

        [Test]
        public void APieceOnATurnedFace_StandsOnThatFace_WithItsTurn()
        {
            _root.transform.SetPositionAndRotation(new Vector3(1, 0, 2), Quaternion.Euler(0, 30, 0));
            var faces = new WallFaces().Sync(_root.transform, U());
            var back = faces.At(900);
            Assert.AreNotEqual(_root.transform, back, "the back is a turned face (its own frame)");
            var h = new LifeHandle(LifeRecipeRule.Of(LifeRecipeRule.Colour), LifeTarget.Wall(null), "", _root.transform);
            var on = h.On(back);
            Assert.AreSame(on, h.On(back), "one anchor per face");
            Assert.Less(Quaternion.Angle(back.rotation, on.rotation), 0.01f, "the anchor carries the back's turn");
            Assert.Less(Vector3.Distance(back.position, on.position), 1e-4f, "the anchor stands at the back's origin");

            var piece = new GameObject("piece").transform;
            piece.SetParent(on, false);
            piece.localPosition = new Vector3(3f, -0.5f, 0f);
            Assert.AreEqual(0f, back.InverseTransformPoint(piece.position).z, 1e-4f, "a piece at the back's 3 m lies on the back's plane");
            Assert.Greater(Vector3.Distance(_root.transform.TransformPoint(piece.localPosition), piece.position), 1f, "drawn in the root's frame it would stand off the back");
            Assert.Less(Vector3.Angle(back.forward, piece.forward), 0.01f, "the piece faces the way the back faces");
            h.Stop();
        }

        [Test]
        public void APieceOnAFreeFace_HangsFromTheRootItself()
        {
            var faces = new WallFaces().Sync(_root.transform, PanoramaFixture.Faces());
            var h = new LifeHandle(LifeRecipeRule.Of(LifeRecipeRule.Colour), LifeTarget.Wall(null), "", _root.transform);
            Assert.AreSame(_root.transform, faces.At(1806), "a free face answers the root");
            Assert.AreSame(h.Root.transform, h.On(faces.At(1806)), "so the pieces hang from the handle's root (a flat wall bit for bit)");
            h.Stop();
        }
    }
}
