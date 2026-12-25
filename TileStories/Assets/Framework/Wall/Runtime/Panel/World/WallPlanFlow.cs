// The wall plan applied: when to show it, what it shows, where.
// One per WorldLayer, ticked after OffWall: WallViewRule.Plan over the session (OffWall's), Lowered, the flat wall, wall.minimap and off_wall.plan_after_s; Seen (WallPlanRule)
// over the free area (no faces: the places' box); the kit's TsMiniPlan Wall on the world's screen layer, top right of the free area, below the system notices (WorldRow.Notice) and the side rows.
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Wall
{
    public sealed class WallPlanFlow
    {
        public const string MetreWord = "plan_metre", ViewName = "wall-plan";
        private readonly WorldLayer _layer;
        private WallPlanStatus _status = new();
        private readonly List<Vector3> _places = new();
        private readonly List<string> _ids = new();

        internal WallPlanFlow(WorldLayer layer) => _layer = layer;

        public bool Shown => _status.Shown;
        public double AwayS => _status.AwayS;
        public bool WallSeen { get; private set; } = true;
        public TsMiniPlan View { get; private set; }
        public MiniPlanWall Plan { get; private set; }
        public Rect? Box { get; private set; }
        public double PlanAfterS => WorldClassResolver.PlanAfterOf(_layer.World, _layer.App);

        public static WallPlanMode Mode
        {
            get
            {
                var keys = AppSettings.Service;
                return WallViewRule.ModeOf(keys != null ? keys.Choice(WallRegistrations.Minimap) : "auto");
            }
        }

        internal void Tick(double dt)
        {
            var cam = Camera.main;
            var session = _layer.Session;
            var root = session != null ? session.MarkerSpawnRoot : null;
            bool flat = cam == null || cam.orthographic;
            var segments = new List<(Vector2 A, Vector2 B)>();
            if (!flat && root != null)
            {
                Gather(session, root);
                var plane = session.Config?.plane;
                var units = plane != null && plane.w > 0f ? new WallUnits(plane) : null;
                segments = WallPlanRule.Segments(plane?.faces, units != null ? units.WidthCm / 100.0 : 0);
                WallSeen = SeenFrom(cam, new Pose(cam.transform.position, cam.transform.rotation), segments, FaceHeightM(plane, units));
            }
            else WallSeen = true;
            _status = WallViewRule.Plan(_status, new WallPlanInput
            {
                Dt = dt,
                Session = _layer.OffWall.State(),
                Lowered = _layer.Lowered,
                Flat = flat || root == null,
                WallInArea = WallSeen,
                Mode = Mode,
                PlanAfterS = PlanAfterS,
            });
            if (!_status.Shown) { Hide(); return; }
            var local = root.InverseTransformPoint(cam.transform.position);
            var forward = root.InverseTransformDirection(cam.transform.forward);
            Plan = WallPlanRule.Of(segments, _places, _ids.IndexOf(_layer.OffWall.OpenPlace), local, forward, StandingRule.Hfov(cam.fieldOfView, cam.aspect), AppWords.Get(MetreWord));
            Draw(cam);
        }

        public bool SeenFrom(Pose pose)
        {
            var cam = Camera.main;
            var session = _layer.Session;
            var root = session != null ? session.MarkerSpawnRoot : null;
            if (cam == null || cam.orthographic || root == null) return true;
            Gather(session, root);
            var plane = session.Config?.plane;
            var units = plane != null && plane.w > 0f ? new WallUnits(plane) : null;
            return SeenFrom(cam, pose, WallPlanRule.Segments(plane?.faces, units != null ? units.WidthCm / 100.0 : 0), FaceHeightM(plane, units));
        }

        private bool SeenFrom(Camera cam, Pose pose, List<(Vector2 A, Vector2 B)> segments, double faceM)
        {
            var root = _layer.Session.MarkerSpawnRoot;
            var (lo, hi) = WallPlanRule.Height(_places, faceM);
            var toCam = Matrix4x4.TRS(pose.position, pose.rotation, Vector3.one).inverse * root.localToWorldMatrix;
            var quads = new List<Vector3[]>();
            var local = root.InverseTransformPoint(pose.position);
            foreach (var q in segments.Count > 0 ? WallPlanRule.Quads(segments, lo, hi) : WallPlanRule.PlacesBox(_places, local))
            {
                var c = new Vector3[q.Length];
                for (int i = 0; i < q.Length; i++) c[i] = toCam.MultiplyPoint3x4(q[i]);
                quads.Add(c);
            }
            var places = new List<Vector3>(_places.Count);
            foreach (var p in _places) places.Add(toCam.MultiplyPoint3x4(p));
            var frame = ScreenFrame.Of(cam);
            var proj = cam.projectionMatrix;
            float pw = cam.pixelWidth, ph = cam.pixelHeight;
            Vector2 Project(Vector3 p)
            {
                var clip = proj * new Vector4(p.x, p.y, -p.z, 1f);
                var ndc = new Vector2(clip.x / clip.w, clip.y / clip.w);
                return frame.ToPt(new Vector2((ndc.x + 1f) * 0.5f * pw, (ndc.y + 1f) * 0.5f * ph));
            }
            var area = _layer.FreeArea(frame);
            return WallPlanRule.Seen(quads, places, Project, cam.nearClipPlane, new Rect((float)area.L, (float)area.T, (float)area.W, (float)area.H));
        }

        private static double FaceHeightM(WallPlaneData plane, WallUnits units)
        {
            double h = units != null ? units.HeightCm / 100.0 : 0;
            if (plane?.faces != null)
                foreach (var f in plane.faces)
                    if (f != null) h = System.Math.Max(h, f.h_cm / 100.0);
            return h;
        }

        private void Gather(WallSession session, Transform root)
        {
            _places.Clear();
            _ids.Clear();
            foreach (var m in session.SpawnedMarkers)
            {
                if (m == null || !m.isActiveAndEnabled || string.IsNullOrEmpty(m.PoiId)) continue;
                _places.Add(root.InverseTransformPoint(m.UndisplacedWorldPosition));
                _ids.Add(m.PoiId);
            }
        }

        private void Draw(Camera cam)
        {
            var host = _layer.WorldRoot();
            if (host == null) return;
            if (View == null || View.parent != host)
            {
                View?.RemoveFromHierarchy();
                View = new TsMiniPlan(MiniPlanForm.Wall) { name = ViewName };
                View.style.position = Position.Absolute;
                host.Add(View);
            }
            var frame = ScreenFrame.Of(cam);
            var area = _layer.FreeArea(frame);
            var avoid = _layer.Obstacles(false);
            foreach (var r in _layer.Rows(WorldRow.Notice)) avoid.Add(new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H));
            Box = WallPlanRule.Seat(new Rect((float)area.L, (float)area.T, (float)area.W, (float)area.H), TsMiniPlan.WallSize, avoid, (float)WorldLayer.Gap);
            View.style.display = Box.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!Box.HasValue) return;
            var origin = host.worldBound.position;
            View.style.left = Box.Value.x - origin.x;
            View.style.top = Box.Value.y - origin.y;
            View.Show(Plan);
        }

        private void Hide()
        {
            Box = null;
            if (View != null) View.style.display = DisplayStyle.None;
        }

        internal void Dispose()
        {
            View?.RemoveFromHierarchy();
            View = null;
            Box = null;
        }
    }
}
