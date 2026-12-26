// A laid model in the world, with its ring while it floats.
// U-MD-3D-WORLD (§19b 3D row): the model's back face (+z) is the piece's face; floating it stands on a dashed ellipse with a soft shadow, centred at its foot in the plane of its back (md-27; its proportions, line and shade are the kit's --ts-cmp-model-ring-* tokens; its seen box reaches the ring, so the bar sits under it) (the outline's dash ink, the piece shadow ink: PieceLook), turned to the viewer and spun by Yaw; snapped by its 3 points it stands exactly where its match puts it (Pin); opaque in the Opaque 3D row (WorldLayers.Seat: the depth buffer), no frame, no ghost, never behind the wall (HandlingLimits.ForModel); an opaque model cannot fade, so under half alpha it hides (a dithered fade: U-WC2-7).
// Made by WorldPiece.Make only; Dispose gives its model's load back (WorldItem.Release). BoundsOf measures a model asset in its own frame without instantiating it.
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class Object3DContent : IPieceBody
    {
        public const int RingSegments = 48;
        public const string RingShareToken = "--ts-cmp-model-ring-share", RingSquashToken = "--ts-cmp-model-ring-squash", RingLineToken = "--ts-cmp-model-ring-line", RingShadeToken = "--ts-cmp-model-ring-shade";

        private readonly WorldItem _item;
        private readonly Bounds _box;
        private readonly List<Renderer> _renderers = new();
        private readonly GameObject _ring;
        private readonly Mesh _ringMesh = new() { name = "Model ring" };
        private readonly MeshRenderer _ringRenderer;
        private readonly Color[] _ringColours;
        private readonly int _dashCount;
        private Color _dash = Color.clear, _shadow = Color.clear, _drawnDash = new(-1f, 0f, 0f, 0f), _drawnShadow;
        private float _alpha = 1f;
        private float _drawnAlpha = -1f;
        private bool _ringOn;

        public GameObject Body { get; }
        public GameObject Model { get; }
        public Vector2 SizeM { get; private set; }
        public float Yaw { get; set; }
        public (Transform Face, WorldMatch Match)? Pin { get; set; }
        public bool RingShown => _ring.activeSelf;
        public Renderer Ring => _ringRenderer;
        public bool ModelShown => _renderers.Count > 0 && _renderers[0].enabled;
        public IReadOnlyList<Renderer> Renderers => _renderers;
        public Bounds Box => _box;
        public Vector3 FaceAt => Body.transform.TransformPoint(Object3DRule.FaceCentre(_box));
        public float ScaleM => SizeM.x / Mathf.Max(1e-4f, _box.size.x);

        internal Object3DContent(Transform parent, int layer, WorldItem item, Vector2 sizeM)
        {
            _item = item;
            _box = item.Box ?? new Bounds(Vector3.zero, Vector3.one * 0.1f);
            Body = new GameObject("Laid model") { layer = layer };
            Body.transform.SetParent(parent, false);
            Model = Object.Instantiate(item.Model, Body.transform, false);
            Model.name = "Model " + item.Id;
            Model.transform.localPosition = Vector3.zero;
            Model.transform.localRotation = Quaternion.identity;
            Model.transform.localScale = Vector3.one;
            foreach (var t in Model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            _renderers.AddRange(Model.GetComponentsInChildren<Renderer>(true));
            _ring = new GameObject("Model ring") { layer = layer };
            _ring.transform.SetParent(parent, false);
            _ring.AddComponent<MeshFilter>().sharedMesh = _ringMesh;
            _ringRenderer = _ring.AddComponent<MeshRenderer>();
            _ringRenderer.sharedMaterial = PictureQuadContent.Plain();
            _dashCount = BuildRing(_ringMesh, KitTheme.Number(RingLineToken), KitTheme.Number(RingSquashToken));
            _ringColours = new Color[_ringMesh.vertexCount];
            _ring.SetActive(false);
            Size(sizeM);
            Stack(WorldLayerId.FloatingPieces, WorldDepth.FrontCm, 0);
        }

        public float Alpha
        {
            get => _alpha;
            set
            {
                _alpha = Mathf.Clamp01(value);
                bool on = _alpha >= 0.5f;
                foreach (var r in _renderers)
                    if (r != null && r.enabled != on) r.enabled = on;
                Ink();
            }
        }

        public void Size(Vector2 sizeM) => SizeM = sizeM;

        public void Place(Vector3 centre, Quaternion rotation, Transform wall)
        {
            var parent = Body.transform.parent;
            float parentScale = parent != null ? Mathf.Max(1e-6f, Mathf.Abs(parent.lossyScale.x)) : 1f;
            float s = ScaleM;
            Quaternion turn;
            Vector3 at;
            if (Pin is var (face, m) && face != null)
            {
                turn = face.rotation * m.Rotation;
                at = face.TransformPoint(m.Position);
                s = m.Scale * Mathf.Abs(face.lossyScale.x);
            }
            else
            {
                turn = rotation * Quaternion.AngleAxis(Yaw, Vector3.up);
                var middle = centre + rotation * new Vector3(0f, 0f, -_box.size.z * s / 2f);
                at = middle - turn * (_box.center * s);
            }
            Body.transform.SetPositionAndRotation(at, turn);
            Body.transform.localScale = Vector3.one * (s / parentScale);
            if (!_ringOn) return;
            var up = wall.up.normalized;
            var mid = at + turn * (_box.center * s);
            var foot = mid - up * (_box.size.y * s / 2f);
            foot = WorldDepth.OnWall(foot, centre, wall.forward);
            var (rx, _) = RingRadii();
            _ring.transform.SetPositionAndRotation(foot, wall.rotation * Quaternion.Euler(-90f, 0f, 0f));
            _ring.transform.localScale = new Vector3(rx * s / parentScale, 1f, rx * s / parentScale);
        }

        public void Stack(WorldLayerId id, float cm, int rank)
        {
            foreach (var r in _renderers) WorldLayers.Seat(r, WorldLayerId.Opaque3D);
            WorldLayers.Seat(_ringRenderer, id, cm, rank, under: true);
        }

        public void Cut(Transform wall, Vector3 eye, PieceLook look) => _dash = look.Dash;

        public void Shade(Transform wall, Vector3 foot, Quaternion flat, float depthM, Color shadow)
        {
            _shadow = shadow;
            _ringOn = depthM > 1e-3f && Pin == null;
            if (_ring.activeSelf != _ringOn) _ring.SetActive(_ringOn);
            Ink();
        }

        public void Frame(PieceFrameAsk ask) { }

        public void Use(Texture picture) { }

        public Vector3[] Corners8()
        {
            var t = Body.transform;
            Vector3 lo = _box.min, hi = _box.max;
            if (_ringOn)
            {
                var (rx, ry) = RingRadii();
                lo.y -= ry;
                lo.x = Mathf.Min(lo.x, _box.center.x - rx);
                hi.x = Mathf.Max(hi.x, _box.center.x + rx);
            }
            var c = new Vector3[8];
            for (int i = 0; i < 8; i++)
                c[i] = t.TransformPoint(new Vector3((i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z));
            return c;
        }

        public void Dispose()
        {
            if (Body != null) Object.Destroy(Body);
            if (_ring != null) Object.Destroy(_ring);
            Object.Destroy(_ringMesh);
            _item?.Release?.Invoke();
        }

        private void Ink()
        {
            if (!_ringOn || (_dash == _drawnDash && _shadow == _drawnShadow && Mathf.Approximately(_alpha, _drawnAlpha))) return;
            (_drawnDash, _drawnShadow) = (_dash, _shadow);
            _drawnAlpha = _alpha;
            var dash = _dash;
            dash.a *= _alpha;
            var shade = _shadow;
            shade.a = Mathf.Clamp01(shade.a * KitTheme.Number(RingShadeToken)) * _alpha;
            var clear = Color.clear;
            for (int i = 0; i < _ringColours.Length; i++) _ringColours[i] = i < _dashCount ? dash : i == _dashCount ? shade : clear;
            _ringMesh.colors = _ringColours;
        }

        private (float X, float Y) RingRadii()
        {
            float rx = KitTheme.Number(RingShareToken) * Mathf.Max(_box.size.x, _box.size.z);
            return (rx, rx * KitTheme.Number(RingSquashToken));
        }

        private static int BuildRing(Mesh mesh, float line, float squash)
        {
            squash = Mathf.Max(0.05f, squash);
            Vector3 On(float a) => new(Mathf.Cos(a), 0f, squash * Mathf.Sin(a));
            Vector3 In(float a) => On(a) - new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a) / squash).normalized * line;
            var v = new List<Vector3>();
            var t = new List<int>();
            for (int i = 0; i < RingSegments; i += 2)
            {
                float a0 = i * Mathf.PI * 2f / RingSegments, a1 = (i + 1) * Mathf.PI * 2f / RingSegments;
                int k = v.Count;
                v.Add(On(a0));
                v.Add(On(a1));
                v.Add(In(a1));
                v.Add(In(a0));
                t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3, k, k + 2, k + 1, k, k + 3, k + 2 });
            }
            int dashes = v.Count, centre = v.Count;
            v.Add(Vector3.zero);
            for (int i = 0; i < RingSegments; i++) v.Add(On(i * Mathf.PI * 2f / RingSegments));
            for (int i = 0; i < RingSegments; i++)
            {
                int a = centre + 1 + i, b = centre + 1 + (i + 1) % RingSegments;
                t.AddRange(new[] { centre, a, b, centre, b, a });
            }
            mesh.SetVertices(v);
            mesh.SetTriangles(t, 0);
            mesh.colors = new Color[v.Count];
            return dashes;
        }

        public static Bounds? BoundsOf(GameObject model)
        {
            if (model == null) return null;
            var root = model.transform.worldToLocalMatrix;
            bool any = false;
            var bounds = new Bounds();
            void Take(Mesh mesh, Transform t)
            {
                if (mesh == null) return;
                var local = mesh.bounds;
                var toRoot = root * t.localToWorldMatrix;
                for (int corner = 0; corner < 8; corner++)
                {
                    var p = toRoot.MultiplyPoint3x4(local.center + Vector3.Scale(local.extents, new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1)));
                    if (!any) { bounds = new Bounds(p, Vector3.zero); any = true; }
                    else bounds.Encapsulate(p);
                }
            }
            foreach (var f in model.GetComponentsInChildren<MeshFilter>(true)) Take(f.sharedMesh, f.transform);
            foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) Take(s.sharedMesh, s.transform);
            return any ? bounds : (Bounds?)null;
        }
    }
}
