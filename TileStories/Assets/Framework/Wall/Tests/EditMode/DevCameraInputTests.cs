// The dev camera's input frame and the demo orbit.
// Headless: nothing pressed reads zero (the pressed branches are walked live, _2.3 Playmode guide); the orbit keeps its distance and the wheel brings it nearer.
using NUnit.Framework;
using TileStories;
using UnityEngine;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class DevCameraInputTests
    {
        [Test]
        public void ReadThisFrame_WithNothingPressed_ReturnsExactlyNone()
        {
            var frame = DevCameraInput.ReadThisFrame();

            Assert.AreEqual(Vector2.zero, frame.LookDelta);
            Assert.AreEqual(0f, frame.RollDelta);
            Assert.AreEqual(Vector3.zero, frame.MoveDelta);
        }

        [Test]
        public void None_IsTheSameZeroValue_ReadThisFrameFallsBackTo()
        {
            var none = DevCameraInputFrame.None;
            Assert.AreEqual(Vector2.zero, none.LookDelta);
            Assert.AreEqual(0f, none.RollDelta);
            Assert.AreEqual(Vector3.zero, none.MoveDelta);
        }

        [Test]
        public void TheOrbit_KeepsItsDistance_LooksAtTheTarget_TheWheelBringsItNearer()
        {
            var target = new Vector3(0f, 1f, 2f);
            var cam = new Pose(new Vector3(0f, 1f, 0f), Quaternion.identity);
            var turned = MockLocalizationProvider.Orbit(cam, target, new Vector2(120f, 0f), 0f);
            Assert.AreEqual(2f, Vector3.Distance(turned.position, target), 1e-3f, "an orbit keeps the distance");
            Assert.Greater(Vector3.Distance(turned.position, cam.position), 0.1f, "and moves the camera");
            Assert.Greater(Vector3.Dot(turned.rotation * Vector3.forward, (target - turned.position).normalized), 0.999f, "looking at the target");
            var nearer = MockLocalizationProvider.Orbit(cam, target, Vector2.zero, 1f);
            Assert.Less(Vector3.Distance(nearer.position, target), 2f, "the wheel up brings it nearer");
            var near = cam;
            for (int i = 0; i < 80; i++) near = MockLocalizationProvider.Orbit(near, target, Vector2.zero, 1f);
            Assert.GreaterOrEqual(Vector3.Distance(near.position, target), MockLocalizationProvider.OrbitNearM - 1e-4f, "never through the piece");
        }
    }
}
