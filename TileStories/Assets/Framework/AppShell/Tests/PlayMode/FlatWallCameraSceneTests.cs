// Flat wall camera: a same-frame view inherits its rest, REAL LivingRoom.
// Destroying the old one then the new one puts the AR camera back (U-MD11).

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class FlatWallCameraSceneTests : SearchSceneFixture
    {
        [UnityTest]
        public IEnumerator TwoViewsInOneFrame_TheLastOneLeavingPutsTheCameraBack()
        {
            var cam = Camera.main;
            Assert.IsNotNull(cam, "a main camera");
            var (pos, rot, ortho, mask) = (cam.transform.position, cam.transform.rotation, cam.orthographic, cam.cullingMask);
            var photo = new Texture2D(8, 8);
            FlatWallView first = null, second = null;
            try
            {
                first = FlatWallView.Make(Session, photo);
                second = FlatWallView.Make(Session, photo);
                Assert.IsTrue(first.HandedOn, "the first view handed its camera on");
                Assert.AreSame(second, WorldLayer.Of(Session).Flat, "the layer reads the live view");
                Object.Destroy(first.gameObject);
                yield return null;
                Assert.IsTrue(cam.orthographic, "the old view leaving keeps the new one's camera");
                Object.Destroy(second.gameObject);
                yield return null;
                Assert.AreEqual(ortho, cam.orthographic, "projection back");
                Assert.AreEqual(mask, cam.cullingMask, "culling mask back");
                Assert.Less(Vector3.Distance(pos, cam.transform.position), 0.001f, "position back");
                Assert.Less(Quaternion.Angle(rot, cam.transform.rotation), 0.1f, "rotation back");
            }
            finally
            {
                if (first != null) Object.Destroy(first.gameObject);
                if (second != null) Object.Destroy(second.gameObject);
                Object.Destroy(photo);
            }
        }
    }
}
