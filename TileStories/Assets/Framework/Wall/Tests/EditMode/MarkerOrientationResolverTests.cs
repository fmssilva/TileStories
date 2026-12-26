// Pure tests for MarkerOrientationResolver (_2.1_Marker_Orientation.md v4)
// No scene, no MonoBehaviour: every call is a plain static function.
// wall_fixed is never read from behind (the lamp on the flat wall photo, U-CL-WALL).
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class MarkerOrientationResolverTests
    {
        private static GameObject CreateCamera(Vector3 pos, Quaternion rot)
        {
            var go = new GameObject("TestCam");
            var cam = go.AddComponent<Camera>();
            cam.transform.SetPositionAndRotation(pos, rot);
            return go;
        }

        [Test]
        public void ScreenUpWorld_UnrotatedCamera_EqualsCameraUp()
        {
            var go = CreateCamera(Vector3.zero, Quaternion.identity);
            var cam = go.GetComponent<Camera>();

            Vector3 result = MarkerOrientationResolver.ScreenUpWorld(cam);

            Assert.Less(Vector3.Angle(result, cam.transform.up), 0.5f);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void ResolveRootRotation_ScreenUp_AlwaysFacingCamera_MarkerUpMatchesScreenUp()
        {
            var go = CreateCamera(new Vector3(0, 0, -2), Quaternion.Euler(10f, 20f, 33f));
            var cam = go.GetComponent<Camera>();
            var settings = new OrientationSettings { vertical_alignment_mode = "screen_up", facing_mode = "always_facing_camera" };
            Vector3 screenUp = MarkerOrientationResolver.ScreenUpWorld(cam);

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", Vector3.zero, cam.transform.position, cam.transform.forward,
                screenUp, Vector3.up, Quaternion.identity, Quaternion.identity);

            Assert.IsTrue(result.Resolved);
            Assert.Less(Vector3.Angle(result.Rotation * Vector3.up, screenUp), 0.5f);
            Object.DestroyImmediate(go);
        }

        [TestCase(0f)]
        [TestCase(45f)]
        [TestCase(90f)]
        public void ResolveRootRotation_WorldUp_AlwaysFacingCamera_MarkerUpMatchesGravity_RegardlessOfCameraRoll(float rollDeg)
        {
            var go = CreateCamera(new Vector3(0, 0, -2), Quaternion.Euler(0f, 0f, rollDeg));
            var cam = go.GetComponent<Camera>();
            var settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = "always_facing_camera" };
            Vector3 screenUp = MarkerOrientationResolver.ScreenUpWorld(cam);

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", Vector3.zero, cam.transform.position, cam.transform.forward,
                screenUp, Vector3.up, Quaternion.identity, Quaternion.identity);

            Assert.IsTrue(result.Resolved);
            Assert.Less(Vector3.Angle(result.Rotation * Vector3.up, Vector3.up), 0.5f);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void ResolveRootRotation_CameraPositionBasis_ForwardPointsAtCamera()
        {
            var camPos = new Vector3(3, 1, -2);
            var go = CreateCamera(camPos, Quaternion.identity);
            var cam = go.GetComponent<Camera>();
            var settings = new OrientationSettings { vertical_alignment_mode = "screen_up", facing_mode = "always_facing_camera", facing_basis = "camera_position" };
            Vector3 markerPos = Vector3.zero;
            Vector3 screenUp = MarkerOrientationResolver.ScreenUpWorld(cam);

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", markerPos, camPos, cam.transform.forward,
                screenUp, Vector3.up, Quaternion.identity, Quaternion.identity);

            Vector3 expectedFwd = (markerPos - camPos).normalized;
            Assert.Less(Vector3.Angle(result.Rotation * Vector3.forward, expectedFwd), 0.5f);
            Object.DestroyImmediate(go);
        }

        [TestCase("yaw_only", "view_plane")]
        [TestCase("always_facing_camera", "view_plane")]
        [TestCase("always_facing_camera", "camera_position")]
        public void ResolveRootRotation_CameraFacingModes_ShowTheReadableSideToTheCamera(string facingMode, string basis)
        {
            var settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = facingMode, facing_basis = basis };
            Vector3 markerPos = new Vector3(1f, 0.5f, 2f);
            for (int i = 0; i < 8; i++)
            {
                float yaw = i * 45f;
                Vector3 camPos = markerPos + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, (i % 3 - 1) * 0.8f, -3f);
                Vector3 camForward = (markerPos - camPos).normalized;

                var result = MarkerOrientationResolver.ResolveRootRotation(
                    settings, "", markerPos, camPos, camForward,
                    Vector3.up, Vector3.up, Quaternion.identity, Quaternion.identity);

                Assert.IsTrue(result.Resolved, facingMode + " camera at " + yaw + " deg");
                Vector3 markerForward = result.Rotation * Vector3.forward;
                Vector3 awayFromCamera = Vector3.ProjectOnPlane(markerPos - camPos, Vector3.up).normalized;
                Assert.Greater(Vector3.Dot(Vector3.ProjectOnPlane(markerForward, Vector3.up).normalized, awayFromCamera), 0.9f,
                    facingMode + "/" + basis + ": camera at " + yaw + " deg sees the BACK of the marker (mirrored text)");
            }
        }

        [TestCase(0f)]
        [TestCase(37f)]
        [TestCase(90f)]
        [TestCase(-120f)]
        [TestCase(283.3f)]
        public void ResolveRootRotation_YawOnly_UnderARotatedParent_StillShowsTheReadableSideToTheCamera(float parentYawDeg)
        {
            var settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = "yaw_only" };
            var parent = Quaternion.Euler(0f, parentYawDeg, 0f);
            Vector3 markerPos = new Vector3(1f, 0.5f, 2f);
            for (int i = 0; i < 8; i++)
            {
                Vector3 camPos = markerPos + Quaternion.Euler(0f, i * 45f, 0f) * new Vector3(0f, 0.3f, -3f);
                var result = MarkerOrientationResolver.ResolveRootRotation(
                    settings, "", markerPos, camPos, (markerPos - camPos).normalized,
                    Vector3.up, Vector3.up, parent, Quaternion.identity);

                Assert.IsTrue(result.Resolved);
                Vector3 markerForward = Vector3.ProjectOnPlane(result.Rotation * Vector3.forward, Vector3.up).normalized;
                Vector3 awayFromCamera = Vector3.ProjectOnPlane(markerPos - camPos, Vector3.up).normalized;
                Assert.Greater(Vector3.Dot(markerForward, awayFromCamera), 0.999f,
                    "parent yaw " + parentYawDeg + ", camera at " + (i * 45) + " deg: the marker must face the camera, not turn by the parent's yaw again");
            }
        }

        [Test]
        public void ResolveRootRotation_YawOnly_HasNoPitchComponent()
        {
            var camPos = new Vector3(0, 5, -2);
            var go = CreateCamera(camPos, Quaternion.identity);
            var cam = go.GetComponent<Camera>();
            var settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = "yaw_only" };
            Vector3 markerPos = Vector3.zero;
            Vector3 screenUp = MarkerOrientationResolver.ScreenUpWorld(cam);

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", markerPos, camPos, cam.transform.forward,
                screenUp, Vector3.up, Quaternion.identity, Quaternion.identity);

            Assert.IsTrue(result.Resolved);
            Vector3 fwd = result.Rotation * Vector3.forward;
            Assert.Less(Mathf.Abs(fwd.y), 0.01f, "yaw_only with zero authored tilt must stay in the horizontal plane");
        }

        [Test]
        public void ResolveRootRotation_YawOnly_KeepsAuthoredXZTilt_RegardlessOfCameraRoll()
        {
            var camPos = new Vector3(2, 0, -2);
            var go = CreateCamera(camPos, Quaternion.Euler(0f, 0f, 60f));
            var cam = go.GetComponent<Camera>();
            var settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = "yaw_only" };
            Quaternion authored = Quaternion.Euler(15f, 0f, 8f);

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", Vector3.zero, camPos, cam.transform.forward,
                Vector3.up, Vector3.up, Quaternion.identity, authored);

            Assert.IsTrue(result.Resolved);
            Vector3 authoredEuler = authored.eulerAngles;
            Vector3 resultEuler = result.Rotation.eulerAngles;
            Assert.AreEqual(authoredEuler.x, resultEuler.x, 0.01f, "yaw_only must preserve the authored X tilt exactly");
            Assert.AreEqual(authoredEuler.z, resultEuler.z, 0.01f, "yaw_only must preserve the authored Z tilt exactly");
            Object.DestroyImmediate(go);
        }

        [Test]
        public void ResolveRootRotation_WallFixed_ReturnsParentTimesAuthored()
        {
            var settings = new OrientationSettings { facing_mode = "wall_fixed" };
            Quaternion parent = Quaternion.Euler(0f, 30f, 0f);
            Quaternion authored = Quaternion.Euler(10f, 0f, 5f);

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", Vector3.zero, Vector3.zero, Vector3.forward,
                Vector3.up, Vector3.up, parent, authored);

            Assert.IsTrue(result.Resolved);
            Assert.Less(Quaternion.Angle(result.Rotation, parent * authored), 0.01f);
        }

        [Test]
        public void ResolveRootRotation_WallFixed_UnaffectedByCameraPose()
        {
            var settings = new OrientationSettings { facing_mode = "wall_fixed" };
            Quaternion authored = Quaternion.Euler(10f, 0f, 5f);

            var resultA = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", Vector3.zero, new Vector3(0, 0, -2), Vector3.forward,
                Vector3.up, Vector3.up, Quaternion.identity, authored);
            var resultB = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", Vector3.zero, new Vector3(3, 4, -9), new Vector3(0.5f, 0.5f, 0.5f).normalized,
                Vector3.up, Vector3.up, Quaternion.identity, authored);

            Assert.Less(Quaternion.Angle(resultA.Rotation, resultB.Rotation), 0.01f);
        }

        [TestCase(151.9816f, 342.31494f, 8.911751f)]
        [TestCase(180f, 0f, 0f)]
        public void ResolveRootRotation_WallFixed_SeenFromBehind_TurnsToBeRead(float yaw, float pitch, float roll)
        {
            var settings = new OrientationSettings { facing_mode = "wall_fixed" };
            Quaternion authored = Quaternion.Euler(pitch, yaw, roll);
            var marker = new Vector3(-0.859f, -1.142f, -3.857f);
            var cam = new Vector3(-0.859f, -1.142f, -8f);

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", marker, cam, Vector3.forward, Vector3.up, Vector3.up, Quaternion.identity, authored, readFromFront: true);

            Assert.IsTrue(result.Resolved);
            Assert.Greater(Vector3.Dot(result.Rotation * Vector3.forward, marker - cam), 0f, "a wall-fixed canvas is read from its front: never mirrored (the lamp on the flat wall photo, U-CL-WALL)");
            Assert.Less(Vector3.Angle(result.Rotation * Vector3.up, authored * Vector3.up), 0.01f, "it turns about its own up, its tilt kept");
        }

        [Test]
        public void ResolveRootRotation_ModeOverride_BeatsWallSetting()
        {
            var settings = new OrientationSettings { facing_mode = "always_facing_camera" };
            Quaternion parent = Quaternion.Euler(5f, 10f, 15f);
            Quaternion authored = Quaternion.identity;

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "wall_fixed", Vector3.zero, Vector3.zero, Vector3.forward,
                Vector3.up, Vector3.up, parent, authored);

            Assert.IsTrue(result.Resolved);
            Assert.Less(Quaternion.Angle(result.Rotation, parent * authored), 0.01f);
        }

        [Test]
        public void ResolveRootRotation_DegenerateLookDirection_ReturnsNotResolved()
        {
            var camPos = new Vector3(0, 5, 0);
            var settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = "always_facing_camera" };
            Vector3 markerPos = Vector3.zero;
            Vector3 camForward = (markerPos - camPos).normalized;

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", markerPos, camPos, camForward,
                Vector3.up, Vector3.up, Quaternion.identity, Quaternion.identity);

            Assert.IsFalse(result.Resolved);
        }

        [Test]
        public void ResolveRootRotation_AlwaysFacingCamera_NearCameraDoesNotFlipEdgeOn()
        {
            var settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = "always_facing_camera" };
            var camPos = new Vector3(0.26f, -3f, 0f);

            var result = MarkerOrientationResolver.ResolveRootRotation(
                settings, "", Vector3.zero, camPos, (Vector3.zero - camPos).normalized,
                Vector3.up, Vector3.up, Quaternion.identity, Quaternion.identity);

            Assert.IsTrue(result.Resolved, "an ~85-degree pitch is steep but not degenerate - it must still resolve");
            Vector3 fwd = result.Rotation * Vector3.forward;
            float pitchFromHorizontal = Vector3.Angle(Vector3.ProjectOnPlane(fwd, Vector3.up), fwd);
            Assert.LessOrEqual(pitchFromHorizontal, 80.5f, "the hardcoded pitch clamp must stop the marker tipping fully edge-on");
        }

        [Test]
        public void ResolveVerticalUp_ScreenUp_ReturnsScreenUpWorld()
        {
            Vector3 screenUp = new Vector3(0.1f, 0.9f, 0f).normalized;
            Vector3 upReference = Vector3.up;

            Vector3 result = MarkerOrientationResolver.ResolveVerticalUp("screen_up", screenUp, upReference);

            Assert.Less(Vector3.Angle(result, screenUp), 0.01f);
        }

        [Test]
        public void ResolveVerticalUp_WorldUp_ReturnsUpReference()
        {
            Vector3 screenUp = new Vector3(0.1f, 0.9f, 0f).normalized;
            Vector3 upReference = new Vector3(0f, 0.7f, 0.7f).normalized;

            Vector3 result = MarkerOrientationResolver.ResolveVerticalUp("world_up", screenUp, upReference);

            Assert.Less(Vector3.Angle(result, upReference), 0.01f);
        }

        [Test]
        public void ResolveChildLocalRotation_Inherit_IsIdentity()
        {
            var result = MarkerOrientationResolver.ResolveChildLocalRotation("inherit", Quaternion.Euler(10, 20, 30), Vector3.up, Vector3.up);

            Assert.AreEqual(Quaternion.identity, result);
        }

        [Test]
        public void ResolveChildLocalRotation_WorldUp_CancelsRootRoll()
        {
            Quaternion rootRotation = Quaternion.LookRotation(Vector3.forward, Vector3.up) * Quaternion.Euler(0, 0, 40f);
            Vector3 screenUp = Vector3.up;
            Vector3 upReference = Vector3.up;

            Quaternion childLocal = MarkerOrientationResolver.ResolveChildLocalRotation("world_up", rootRotation, screenUp, upReference);
            Quaternion composed = rootRotation * childLocal;

            Assert.Less(Vector3.Angle(composed * Vector3.up, Vector3.up), 0.5f);
        }

        [Test]
        public void ResolveChildLocalRotation_IsPureZ()
        {
            Quaternion rootRotation = Quaternion.Euler(15f, 25f, 35f);
            Quaternion result = MarkerOrientationResolver.ResolveChildLocalRotation("screen_up", rootRotation, Vector3.up, Vector3.up);

            Assert.AreEqual(0f, result.eulerAngles.x, 0.01f);
            Assert.AreEqual(0f, result.eulerAngles.y, 0.01f);
        }

        [Test]
        public void RootRollDeg_UnrolledRoot_IsZero()
        {
            Quaternion root = Quaternion.LookRotation(Vector3.forward, Vector3.up);
            float roll = MarkerOrientationResolver.RootRollDeg(root, Vector3.up);

            Assert.AreEqual(0f, roll, 0.01f);
        }

        [Test]
        public void Rotate2D_NinetyDegrees_MapsXToY()
        {
            Vector2 result = MarkerOrientationResolver.Rotate2D(new Vector2(1f, 0f), 90f);

            Assert.AreEqual(0f, result.x, 0.001f);
            Assert.AreEqual(1f, result.y, 0.001f);
        }

        [Test]
        public void ClampPitch_BeyondMax_ClampsToMax()
        {
            Quaternion steep = Quaternion.LookRotation(new Vector3(0f, 0.99f, 0.01f).normalized, Vector3.up);

            Quaternion clamped = MarkerOrientationResolver.ClampPitch(steep, Vector3.up, 75f);

            Vector3 flatFwd = Vector3.ProjectOnPlane(clamped * Vector3.forward, Vector3.up).normalized;
            float pitchDeg = Vector3.Angle(flatFwd, clamped * Vector3.forward);
            Assert.LessOrEqual(pitchDeg, 75.1f);
        }

        [Test]
        public void ShouldUpdate_IntervalMode_FalseBeforeInterval_TrueAfter()
        {
            var settings = new OrientationSettings { update_mode = "interval", update_interval_s = 0.05f };

            Assert.IsFalse(MarkerOrientationResolver.ShouldUpdate(settings, 0.02f, 0f));
            Assert.IsTrue(MarkerOrientationResolver.ShouldUpdate(settings, 0.06f, 0f));
        }

        [Test]
        public void ShouldUpdate_CameraDeltaMode_FalseBelowThreshold()
        {
            var settings = new OrientationSettings { update_mode = "on_camera_delta", camera_delta_deg = 0.5f };

            Assert.IsFalse(MarkerOrientationResolver.ShouldUpdate(settings, 0f, 0.1f));
            Assert.IsTrue(MarkerOrientationResolver.ShouldUpdate(settings, 0f, 1f));
        }

        [Test]
        public void ResolveUpReference_SpawnRoot_UsesTransformUp()
        {
            var go = new GameObject("SpawnRoot");
            go.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            var settings = new OrientationSettings { up_reference = "spawn_root" };

            Vector3 result = MarkerOrientationResolver.ResolveUpReference(settings, go.transform);

            Assert.Less(Vector3.Angle(result, go.transform.up), 0.5f);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void OrientationSettings_CopyConstructor_CopiesEveryField()
        {
            var original = new OrientationSettings();
            var fields = typeof(OrientationSettings).GetFields(BindingFlags.Public | BindingFlags.Instance);

            foreach (var field in fields)
            {
                if (field.FieldType == typeof(string)) field.SetValue(original, "changed_" + field.Name);
                else if (field.FieldType == typeof(float)) field.SetValue(original, 12345.6f);
                else if (field.FieldType == typeof(bool)) field.SetValue(original, !(bool)field.GetValue(original));
            }

            var copy = new OrientationSettings(original);

            foreach (var field in fields)
            {
                Assert.AreEqual(field.GetValue(original), field.GetValue(copy), $"Field '{field.Name}' was not copied by the copy constructor.");
            }
        }
    }
}
