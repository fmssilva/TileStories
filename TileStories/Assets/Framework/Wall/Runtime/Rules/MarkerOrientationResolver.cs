// Pure orientation math for markers, labels, badges and clusters (_2.1).
// wall_fixed keeps the authored rotation; the running marker asks never to be read from behind (readFromFront, U-CL-WALL);
// yaw_only tracks the camera's yaw, always_facing_camera looks at it (pitch clamped 80 degrees); ScreenUpWorld reads the real projection.
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    public struct OrientationResult
    {
        public Quaternion Rotation;
        public bool Resolved;
    }

    public static class MarkerOrientationResolver
    {
        private const float AlwaysFacingCameraMaxPitchDeg = 80f;

        public static Vector3 ScreenUpWorld(Camera cam)
        {
            if (cam == null) return Vector3.up;

            float z = cam.nearClipPlane + 1f;
            Vector3 a = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, z));
            Vector3 b = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.6f, z));
            Vector3 d = b - a;
            return d.sqrMagnitude > 1e-12f ? d.normalized : cam.transform.up;
        }

        public static Vector3 ResolveVerticalUp(string verticalAlignmentMode, Vector3 screenUpWorld, Vector3 upReference)
        {
            return verticalAlignmentMode == "screen_up" ? screenUpWorld : upReference;
        }

        public static Quaternion ReadFromFront(Quaternion rotation, Vector3 camToMarker)
        {
            Vector3 forward = rotation * Vector3.forward;
            if (camToMarker.sqrMagnitude < 1e-12f || Vector3.Dot(forward, camToMarker) >= 0f) return rotation;
            return Quaternion.AngleAxis(180f, rotation * Vector3.up) * rotation;
        }

        public static OrientationResult ResolveRootRotation(
            OrientationSettings settings,
            string facingModeOverride,
            Vector3 markerWorldPos, Vector3 camPos, Vector3 camForward,
            Vector3 screenUpWorld, Vector3 upReference,
            Quaternion parentRotation, Quaternion authoredLocalRotation, bool readFromFront = false)
        {
            string facingMode = string.IsNullOrEmpty(facingModeOverride) ? settings.facing_mode : facingModeOverride;
            Vector3 up = ResolveVerticalUp(settings.vertical_alignment_mode, screenUpWorld, upReference);

            if (facingMode == "wall_fixed")
            {
                return new OrientationResult { Rotation = readFromFront ? ReadFromFront(parentRotation * authoredLocalRotation, markerWorldPos - camPos) : parentRotation * authoredLocalRotation, Resolved = true };
            }

            if (facingMode == "yaw_only")
            {
                Quaternion toParent = Quaternion.Inverse(parentRotation);
                Vector3 localUp = toParent * up;
                Vector3 camFwdFlat = Vector3.ProjectOnPlane(toParent * (markerWorldPos - camPos), localUp);
                if (camFwdFlat.sqrMagnitude < 1e-12f)
                {
                    return new OrientationResult { Rotation = parentRotation * authoredLocalRotation, Resolved = false };
                }

                float liveYawDeg = Quaternion.LookRotation(camFwdFlat, localUp).eulerAngles.y;
                Vector3 authoredEuler = authoredLocalRotation.eulerAngles;
                Quaternion yawOnly = parentRotation * Quaternion.Euler(authoredEuler.x, liveYawDeg, authoredEuler.z);
                return new OrientationResult { Rotation = yawOnly, Resolved = true };
            }

            Vector3 fwd = settings.facing_basis == "camera_position"
                ? markerWorldPos - camPos
                : camForward;

            if (fwd.sqrMagnitude < 1e-12f || up.sqrMagnitude < 1e-12f ||
                Mathf.Abs(Vector3.Dot(fwd.normalized, up.normalized)) > 0.999f)
            {
                return new OrientationResult { Rotation = parentRotation, Resolved = false };
            }

            Quaternion rotation = Quaternion.LookRotation(fwd, up);
            rotation = ClampPitch(rotation, up, AlwaysFacingCameraMaxPitchDeg);

            return new OrientationResult { Rotation = rotation, Resolved = true };
        }

        public static Quaternion ResolveChildLocalRotation(
            string childVerticalAlignmentMode, Quaternion rootWorldRotation,
            Vector3 screenUpWorld, Vector3 upReference)
        {
            if (string.IsNullOrEmpty(childVerticalAlignmentMode) || childVerticalAlignmentMode == "inherit")
                return Quaternion.identity;

            Vector3 desiredUp = ResolveVerticalUp(childVerticalAlignmentMode, screenUpWorld, upReference);
            float angle = Vector3.SignedAngle(rootWorldRotation * Vector3.up, desiredUp, rootWorldRotation * Vector3.forward);
            return Quaternion.Euler(0f, 0f, angle);
        }

        public static float RootRollDeg(Quaternion rootWorldRotation, Vector3 screenUpWorld)
        {
            return Vector3.SignedAngle(screenUpWorld, rootWorldRotation * Vector3.up, rootWorldRotation * Vector3.forward);
        }

        public static Vector2 Rotate2D(Vector2 v, float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
        }

        public static Quaternion ClampPitch(Quaternion target, Vector3 upReference, float maxPitchDeg)
        {
            Vector3 up = upReference.normalized;
            Vector3 fwd = target * Vector3.forward;
            Vector3 flatFwd = Vector3.ProjectOnPlane(fwd, up);
            if (flatFwd.sqrMagnitude < 1e-12f) return target;
            flatFwd.Normalize();

            Vector3 axis = Vector3.Cross(up, flatFwd);
            if (axis.sqrMagnitude < 1e-12f) return target;
            axis.Normalize();

            float pitchDeg = Vector3.SignedAngle(flatFwd, fwd, axis);
            if (Mathf.Abs(pitchDeg) <= maxPitchDeg) return target;

            float clampedPitchDeg = Mathf.Sign(pitchDeg) * maxPitchDeg;
            Vector3 clampedFwd = Quaternion.AngleAxis(clampedPitchDeg, axis) * flatFwd;
            return Quaternion.LookRotation(clampedFwd, up);
        }

        public static bool ShouldUpdate(OrientationSettings s, float secondsSinceLastUpdate, float cameraAngleDeltaDeg)
        {
            switch (s.update_mode)
            {
                case "interval": return secondsSinceLastUpdate >= s.update_interval_s;
                case "on_camera_delta": return cameraAngleDeltaDeg >= s.camera_delta_deg;
                default: return true;
            }
        }

        public static Vector3 ResolveUpReference(OrientationSettings s, Transform spawnRoot)
        {
            switch (s.up_reference)
            {
                case "spawn_root":
                    return spawnRoot != null ? spawnRoot.up : Vector3.up;
                case "custom":
                    var custom = new Vector3(s.custom_up_x, s.custom_up_y, s.custom_up_z);
                    return custom.sqrMagnitude > 1e-12f ? custom.normalized : Vector3.up;
                default:
                    return Vector3.up;
            }
        }
    }
}
