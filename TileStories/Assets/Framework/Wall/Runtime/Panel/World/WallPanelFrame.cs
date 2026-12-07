using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    // The wall seen by the camera now: the flat frame (the wall from the front), the screen, and the way between them and the wall.
    // The wall panel's geometry for one frame (the Lab's camGeom, camProject, camUnproject, worldToScreen, worldDistance): every point in
    // the screen UI's points (ScreenFrame). The flat frame is the camera turned square to the wall at the same place (the rules' frame:
    // WorldSpotRule solves there); the screen is the camera as it is. Both perspective (AR) and orthographic (the flat wall) cameras.
    public readonly struct WallPanelFrame
    {
        public readonly Camera Cam;
        public readonly ScreenFrame Frame;
        // The wall's plane: a point on it (the anchor) and its normal into the wall (the wall root's forward)
        public readonly Vector3 PlanePoint;
        public readonly Vector3 Normal;
        public readonly Vector3 Up;
        // The camera's turn round the wall's up from square to the wall (deg; + = turned toward the wall's right)
        public readonly double Yaw;
        // The wall's width the camera sees at the plane (m), and the distance it stands for at the rules' field of view (m)
        public readonly double SeenWidthM;
        public readonly double DistanceM;
        private readonly Matrix4x4 _flat;
        private readonly Matrix4x4 _flatInverse;

        public WallPanelFrame(Camera cam, Transform wall, Vector3 planePoint, ScreenFrame frame)
        {
            Cam = cam;
            Frame = frame;
            PlanePoint = planePoint;
            Normal = wall.forward;
            Up = wall.up;
            var fwd = Vector3.ProjectOnPlane(cam.transform.forward, Up);
            Yaw = fwd.sqrMagnitude < 1e-8 ? 0 : Vector3.SignedAngle(Normal, fwd, Up);
            var view = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(cam.transform.position, wall.rotation, Vector3.one).inverse;
            _flat = cam.projectionMatrix * view;
            _flatInverse = _flat.inverse;
            double depth = Mathf.Max(0.05f, Vector3.Dot(planePoint - cam.transform.position, Normal));
            SeenWidthM = cam.orthographic
                ? 2.0 * cam.orthographicSize * cam.aspect
                : 2.0 * depth * Mathf.Tan(Camera.VerticalToHorizontalFieldOfView(cam.fieldOfView, cam.aspect) * 0.5f * Mathf.Deg2Rad);
            DistanceM = SeenWidthM / (2 * System.Math.Tan(WorldSizeRule.FovDeg / 2 * System.Math.PI / 180));
        }

        // Points per cm of the real wall in the flat frame
        public double PtPerCm => Frame.W / System.Math.Max(1e-6, SeenWidthM * 100);

        public bool Square => System.Math.Abs(Yaw) < 0.5;

        // A world point in the flat frame
        public SpotPoint Flat(Vector3 world)
        {
            var c = _flat * new Vector4(world.x, world.y, world.z, 1);
            float w = Mathf.Abs(c.w) < 1e-6f ? 1e-6f : c.w;
            var px = new Vector2((c.x / w + 1) * 0.5f * Cam.pixelWidth, (c.y / w + 1) * 0.5f * Cam.pixelHeight);
            var pt = Frame.ToPt(px);
            return new SpotPoint(pt.x, pt.y);
        }

        // A flat-frame point back on the wall's plane
        public Vector3 WallOfFlat(SpotPoint p)
        {
            var px = Frame.ToPx(new Vector2((float)p.X, (float)p.Y));
            float nx = px.x / Cam.pixelWidth * 2 - 1, ny = px.y / Cam.pixelHeight * 2 - 1;
            var a = _flatInverse * new Vector4(nx, ny, -1, 1);
            var b = _flatInverse * new Vector4(nx, ny, 1, 1);
            return OnPlane((Vector3)a / a.w, (Vector3)b / b.w, PlanePoint);
        }

        // A world point on the screen, and whether it is behind the camera
        public ScreenPoint Seen(Vector3 world)
        {
            var s = Cam.WorldToScreenPoint(world);
            var pt = Frame.ToPt(s);
            return new ScreenPoint(pt.x, pt.y, s.z < 0);
        }

        // The point of the plane through `planePoint` (parallel to the wall) under a screen point
        public Vector3 UnderScreen(Vector2 pt, Vector3 planePoint)
        {
            var ray = Cam.ScreenPointToRay(Frame.ToPx(pt));
            return OnPlane(ray.origin, ray.origin + ray.direction, planePoint);
        }

        private Vector3 OnPlane(Vector3 a, Vector3 b, Vector3 planePoint)
        {
            var d = b - a;
            float den = Vector3.Dot(d, Normal);
            if (Mathf.Abs(den) < 1e-7f) return planePoint;
            return a + d * (Vector3.Dot(planePoint - a, Normal) / den);
        }
    }
}
