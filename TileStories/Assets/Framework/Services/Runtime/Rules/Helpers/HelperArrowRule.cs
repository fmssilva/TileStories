// The 3D helpers' geometry (H3, H4-D, H6); pure.
// Directions, faces, sizes and the echo's light. Snap turns an axis that faces the camera to the down-right diagonal; Lean keeps an arrow from end-on; Face turns its wide face to the camera;
// Floor lays any direction on the floor; Echo lights the copies 1-2-3 on HelperLookRule's run; Size reads S, M or L; Hits: an arrow's screen box over a control.
using UnityEngine;

namespace TileStories.Services
{
    public static class HelperArrowRule
    {
        public const string Small = "s", Medium = "m", Large = "l";
        public const float FaceStepDeg = 5f;

        public static string Size(string size) => size == Small || size == Large ? size : Medium;

        public static float SizePt(string size, float s, float m, float l) => Size(size) == Small ? s : Size(size) == Large ? l : m;

        public static float OffView(Vector3 dir, Vector3 toCam) =>
            Vector3.Angle(dir, Vector3.Dot(dir, toCam) >= 0f ? toCam : -toCam);

        public static Vector3 Snap(Vector3 dir, Vector3 toCam, Vector3 right, Vector3 up, float snapDeg, out bool snapped)
        {
            dir = dir.normalized;
            toCam = toCam.normalized;
            snapped = OffView(dir, toCam) < snapDeg;
            if (!snapped) return dir;
            var line = Vector3.Dot(dir, toCam) >= 0f ? toCam : -toCam;
            var diagonal = Vector3.ProjectOnPlane((right.normalized - up.normalized).normalized, line);
            if (diagonal.sqrMagnitude < 1e-8f) diagonal = Vector3.ProjectOnPlane(right, line);
            float a = snapDeg * Mathf.Deg2Rad;
            return (line * Mathf.Cos(a) + diagonal.normalized * Mathf.Sin(a)).normalized;
        }

        public static Vector3 Lean(Vector3 dir, Vector3 toCam, Vector3 up, float leanDeg)
        {
            dir = dir.normalized;
            float least = 90f - leanDeg;
            if (OffView(dir, toCam) >= least) return dir;
            bool toward = Vector3.Dot(dir, toCam) >= 0f;
            var line = toward ? toCam.normalized : -toCam.normalized;
            var tilt = Vector3.ProjectOnPlane(toward ? -up : up, line);
            if (tilt.sqrMagnitude < 1e-8f) return dir;
            float a = least * Mathf.Deg2Rad;
            return (line * Mathf.Cos(a) + tilt.normalized * Mathf.Sin(a)).normalized;
        }

        public static Vector3 Face(Vector3 dir, Vector3 toCam, Vector3 fallback)
        {
            var n = Vector3.ProjectOnPlane(toCam, dir.normalized);
            if (n.sqrMagnitude < 1e-8f) n = Vector3.ProjectOnPlane(fallback, dir.normalized);
            return n.normalized;
        }

        public static Vector3 Stepped(Vector3 face, Vector3 dir, Vector3 reference)
        {
            var r = Vector3.ProjectOnPlane(reference, dir).normalized;
            if (r.sqrMagnitude < 1e-8f) return face;
            float deg = Vector3.SignedAngle(r, face, dir);
            deg = Mathf.Round(deg / FaceStepDeg) * FaceStepDeg;
            return Quaternion.AngleAxis(deg, dir) * r;
        }

        public static Vector3 Floor(Vector3 dir, Vector3 up, Vector3 fallback)
        {
            var d = Vector3.ProjectOnPlane(dir, up);
            if (d.sqrMagnitude < 1e-8f) d = Vector3.ProjectOnPlane(fallback, up);
            return d.normalized;
        }

        public static float Ghost(bool front, float back) => front ? 1f : back;

        public static bool Hits(Vector2 a, Vector2 b, float wide, System.Collections.Generic.IReadOnlyList<Rect> avoid)
        {
            if (avoid == null) return false;
            var box = Rect.MinMaxRect(Mathf.Min(a.x, b.x) - wide, Mathf.Min(a.y, b.y) - wide, Mathf.Max(a.x, b.x) + wide, Mathf.Max(a.y, b.y) + wide);
            for (int i = 0; i < avoid.Count; i++)
                if (avoid[i].Overlaps(box)) return true;
            return false;
        }

        public static double Echo(int copy, int copies, double age, HelperPace pace, HelperTiming k) =>
            HelperLookRule.Chevron(copies - copy, copies + 1, age, pace, k);
    }
}
