using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Media
{
    // How a model preview is framed: a developer CHOICE.
    // since each option trades size against safety (_3.1 10B-pre.1)
    public enum ModelFitMode
    {
        YawSafe,
        Sphere,
        AtRest,
        Visible,
    }

    public static class ModelFitRule
    {
        public const string FitYawSafe = "yaw_safe";
        public const string FitSphere = "sphere";
        public const string FitAtRest = "at_rest";
        public const string FitVisible = "visible";
        public const float VisibleYawStepDegrees = 10f;

        public const float TargetFillOfShorterSide = 0.8f;
        public const float FrameFill = 0.88f;
        private const float MinDepthMetres = 0.02f;

        public static ModelFitMode ModeOf(string value) =>
            value == FitSphere ? ModelFitMode.Sphere : value == FitAtRest ? ModelFitMode.AtRest : value == FitVisible ? ModelFitMode.Visible : ModelFitMode.YawSafe;

        public static (Vector3 Center, float Radius) SphereOf(IReadOnlyList<Bounds> boxes)
        {
            if (boxes == null || boxes.Count == 0) return (Vector3.zero, 0f);
            var centre = UnionCentre(boxes);
            float farthest = 0f;
            foreach (var corner in CornersAround(boxes, centre)) farthest = Mathf.Max(farthest, corner.magnitude);
            return (centre, farthest);
        }

        public static List<Vector3> CornersAround(IReadOnlyList<Bounds> boxes, Vector3 pivot)
        {
            var corners = new List<Vector3>();
            if (boxes == null) return corners;
            foreach (var box in boxes)
            {
                var e = box.extents;
                for (int corner = 0; corner < 8; corner++)
                    corners.Add(box.center + new Vector3((corner & 1) == 0 ? -e.x : e.x, (corner & 2) == 0 ? -e.y : e.y, (corner & 4) == 0 ? -e.z : e.z) - pivot);
            }
            return corners;
        }

        public static Vector3 UnionCentre(IReadOnlyList<Bounds> boxes)
        {
            if (boxes == null || boxes.Count == 0) return Vector3.zero;
            var union = boxes[0];
            for (int i = 1; i < boxes.Count; i++) union.Encapsulate(boxes[i]);
            return union.center;
        }

        public static float DistanceFor(float radius, float verticalFovDegrees, float aspect, float fill = TargetFillOfShorterSide)
        {
            aspect = Mathf.Max(aspect, 0.01f);
            float halfFovTan = Mathf.Tan(verticalFovDegrees * 0.5f * Mathf.Deg2Rad);
            float shorterAxisTan = halfFovTan * Mathf.Min(1f, aspect);
            float halfAngle = Mathf.Atan(Mathf.Clamp(fill, 0.05f, 1f) * shorterAxisTan);
            return Mathf.Max(radius / Mathf.Sin(halfAngle), 0.01f);
        }

        public static float YawSafeDistance(IReadOnlyList<Vector3> corners, float pitchDegrees, float verticalFovDegrees, float aspect, float fill = FrameFill)
        {
            var (kh, kv) = FrameTangents(verticalFovDegrees, aspect, fill);
            float p = pitchDegrees * Mathf.Deg2Rad, sin = Mathf.Sin(p), cos = Mathf.Cos(p);
            float distance = 0f;
            foreach (var v in corners)
            {
                float rho = new Vector2(v.x, v.z).magnitude, y = v.y;
                distance = Mathf.Max(distance, y * sin + rho * Mathf.Sqrt(1f / (kh * kh) + cos * cos));
                for (int end = -1; end <= 1; end += 2)
                {
                    float z = -y * sin + end * rho * cos;
                    distance = Mathf.Max(distance, Mathf.Abs(y * cos + end * rho * sin) / kv - z, MinDepthMetres - z);
                }
            }
            return Mathf.Max(distance, 0.01f);
        }

        public static float AtRestDistance(IReadOnlyList<Vector3> corners, float verticalFovDegrees, float aspect, float fill = FrameFill)
        {
            var (kh, kv) = FrameTangents(verticalFovDegrees, aspect, fill);
            float distance = 0f;
            foreach (var v in corners)
                distance = Mathf.Max(distance, Mathf.Abs(v.x) / kh - v.z, Mathf.Abs(v.y) / kv - v.z, MinDepthMetres - v.z);
            return Mathf.Max(distance, 0.01f);
        }

        public static float VisibleDistance(IReadOnlyList<Vector3> triangles, float pitchDegrees, float referenceDistance, float verticalFovDegrees, float aspect, float fill = FrameFill)
        {
            var (kh, kv) = FrameTangents(verticalFovDegrees, aspect, fill);
            float distance = 0f;
            for (float yaw = 0f; yaw < 360f; yaw += VisibleYawStepDegrees)
            {
                var toCamera = Quaternion.Inverse(Quaternion.Euler(pitchDegrees, yaw, 0f));
                var camera = Quaternion.Euler(pitchDegrees, yaw, 0f) * Vector3.back * referenceDistance;
                for (int t = 0; t + 2 < triangles.Count; t += 3)
                {
                    Vector3 a = triangles[t], b = triangles[t + 1], c = triangles[t + 2];
                    if (Vector3.Dot(Vector3.Cross(b - a, c - a), camera - a) <= 0f) continue;
                    for (int k = 0; k < 3; k++)
                    {
                        var p = toCamera * triangles[t + k];
                        distance = Mathf.Max(distance, Mathf.Abs(p.x) / kh - p.z, Mathf.Abs(p.y) / kv - p.z, MinDepthMetres - p.z);
                    }
                }
            }
            return Mathf.Max(distance, 0.01f);
        }

        private static (float Horizontal, float Vertical) FrameTangents(float verticalFovDegrees, float aspect, float fill)
        {
            float vertical = Mathf.Tan(verticalFovDegrees * 0.5f * Mathf.Deg2Rad) * Mathf.Clamp(fill, 0.05f, 1f);
            return (vertical * Mathf.Max(aspect, 0.01f), vertical);
        }
    }
}
