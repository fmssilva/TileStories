// A laid picture on the wall: one mesh, its ghost, its shadow.
// The piece's body (U-WC2-2; U-WC2-8h): a quad mesh on the Sprites/Default material (WorldLineView's; Cull Off, so its back shows mirrored), its size in metres, turned by the visitor's pose; cut at the wall plane (PieceTransformRule.Clip): the part in front whole, the part behind a ghost at PieceLook.Ghost with a dashed edge, the back seen from between faded the same; a soft shadow on the wall grows with depth (PieceTransformRule.ShadowScale). Made by group.Lay only.
// WorldPiece hands it the look each frame (PieceLook) and its draw order (Stack: WorldLayers.Seat, the shadow just under the body); the mesh rebuilds only when the cut, side or look change; SeeThrough: flush in the Surface row, no shadow, see-through by the amount (U-WC2-6b); Frame: PieceFrameView's quads, a third sub-mesh redone each frame (U-WC2-7), the picture, its ghost and its shadow rounded on the frame's contour (U-WC2-7b); Use swaps the picture (a video's live frame, U-MD10). One of the two piece bodies (IPieceBody; the other a model's, Object3DContent, U-MD-3D-WORLD).
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    public readonly struct PieceLook
    {
        public readonly float Ghost, DashM, GapM, DashWidthM;
        public readonly Color Dash, Shadow;

        public PieceLook(float ghost, Color dash, float dashM, float gapM, float dashWidthM, Color shadow) =>
            (Ghost, Dash, DashM, GapM, DashWidthM, Shadow) = (ghost, dash, dashM, gapM, dashWidthM, shadow);
    }

    public sealed class PictureQuadContent : IPieceBody
    {
        public const string ShaderName = "Sprites/Default";
        private static Material _plain, _shade;
        private static Texture2D _soft;

        public GameObject Body { get; }
        public MeshRenderer Renderer { get; }
        public GameObject ShadowBody { get; }
        public Vector2 SizeM { get; private set; }
        public int BackCorners { get; private set; }
        public int FrontCorners { get; private set; } = 4;
        public bool BackSeen { get; private set; }
        public bool ShadowShown => ShadowBody.activeSelf;
        public float ShadowScale { get; private set; }
        public float FrontAlpha { get; private set; } = 1f;
        public float GhostAlpha { get; private set; }

        public float Alpha
        {
            get => _alpha;
            set
            {
                _alpha = Mathf.Clamp01(value);
                _picture.color = White(_alpha);
                Renderer.enabled = _alpha > 0f;
                _shadowRenderer.enabled = _alpha > 0f;
            }
        }
        private float _alpha = 1f;

        private readonly Mesh _mesh = new() { name = "Laid picture" };
        private readonly Mesh _shadowMesh;
        private readonly Material _picture;
        private readonly MeshRenderer _shadowRenderer;
        private int _key;
        private readonly float[] _distance = new float[4];
        private readonly List<Vector3> _round = new();
        private readonly List<Vector2> _roundUv = new();
        private readonly List<float> _roundDistance = new();
        private float _roundM;
        public const float RoundStepM = 0.0005f;
        public const int RoundSteps = 6;
        private PieceLook _look = new(1f, Color.clear, 0f, 0f, 0f, Color.clear);
        private readonly List<Vector3> _v = new();
        private readonly List<Vector2> _uv = new();
        private readonly List<Color> _c = new();
        private readonly List<int> _pictureTris = new(), _dashTris = new(), _frameTris = new();
        private static readonly List<int> NoTris = new();
        private int _bodyCount;
        private Color[] _shadowColours = new Color[4];
        private Color _shadowInk = Color.clear;
        private int _shadowRound;
        private readonly List<Vector3> _shadowPts = new();
        private readonly List<Vector2> _shadowUv = new();

        public int Builds { get; private set; }

        private static readonly Vector3[] Unit = { new(-0.5f, 0.5f, 0f), new(0.5f, 0.5f, 0f), new(0.5f, -0.5f, 0f), new(-0.5f, -0.5f, 0f) };
        private static readonly Vector2[] UnitUv = { new(0f, 1f), new(1f, 1f), new(1f, 0f), new(0f, 0f) };

        public void Use(Texture picture)
        {
            if (picture != null && _picture.mainTexture != picture) _picture.mainTexture = picture;
        }

        internal PictureQuadContent(Transform parent, int layer, Texture picture, Vector2 sizeM)
        {
            Body = new GameObject("Laid picture") { layer = layer };
            Body.transform.SetParent(parent, false);
            _mesh.MarkDynamic();
            _picture = new Material(Plain()) { mainTexture = picture != null ? picture : Texture2D.whiteTexture };
            Body.AddComponent<MeshFilter>().sharedMesh = _mesh;
            Renderer = Body.AddComponent<MeshRenderer>();
            Renderer.sharedMaterials = new[] { _picture, Plain(), Plain() };
            ShadowBody = new GameObject("Piece shadow") { layer = layer };
            ShadowBody.transform.SetParent(parent, false);
            _shadowMesh = Quad();
            ShadowBody.AddComponent<MeshFilter>().sharedMesh = _shadowMesh;
            _shadowRenderer = ShadowBody.AddComponent<MeshRenderer>();
            _shadowRenderer.sharedMaterial = ShadowMaterial();
            ShadowBody.SetActive(false);
            Stack(WorldLayerId.LaidPiece, WorldDepth.SkinCm, 0);
            Size(sizeM);
            Build(new List<Vector3>(Unit), new List<Vector2>(UnitUv), new List<Vector3>(), new List<Vector2>(), new List<bool>(), false);
        }

        public bool SeeingThrough { get; private set; }
        public int FrameVertices { get; private set; }
        public float FrameHead { get; private set; } = -1f;

        public void Frame(PieceFrameAsk ask)
        {
            bool on = ask.On && !SeeingThrough;
            _roundM = on ? PieceFrameView.RadiusM(ask, SizeM) : 0f;
            if (!on && FrameVertices == 0) return;
            int keep = _bodyCount;
            _v.RemoveRange(keep, _v.Count - keep);
            _uv.RemoveRange(keep, _uv.Count - keep);
            _c.RemoveRange(keep, _c.Count - keep);
            _frameTris.Clear();
            var s = Body.transform.lossyScale;
            float head = -1f;
            FrameVertices = on ? PieceFrameView.Append(ask, SizeM, new Vector2(Mathf.Abs(s.x), Mathf.Abs(s.y)), _alpha * FrontAlpha, _v, _uv, _c, _frameTris, out head) : 0;
            FrameHead = head;
            _mesh.SetTriangles(NoTris, 2, false);
            _mesh.SetVertices(_v);
            _mesh.SetUVs(0, _uv);
            _mesh.SetColors(_c);
            _mesh.SetTriangles(_frameTris, 2, true);
        }

        public void SeeThrough(float amount)
        {
            if (!SeeingThrough)
            {
                SeeingThrough = true;
                WorldLayers.Seat(Renderer, WorldLayerId.Surface, 0f, (int)WallSurfaceStep.SeeThrough);
                ShadowBody.SetActive(false);
            }
            Alpha = 1f - Mathf.Clamp01(amount);
        }

        public void Stack(WorldLayerId id, float cm, int rank)
        {
            WorldLayers.Seat(Renderer, id, cm, rank);
            WorldLayers.Seat(_shadowRenderer, id, cm, rank, under: true);
        }

        public void Size(Vector2 sizeM)
        {
            SizeM = sizeM;
            Body.transform.localScale = Scale(Vector3.one);
        }

        public void Place(Vector3 centre, Transform wall, float tiltDeg = 0f) => Place(centre, wall.rotation * Quaternion.AngleAxis(tiltDeg, Vector3.forward), wall);

        public void Place(Vector3 centre, Quaternion rotation, Transform wall)
        {
            Body.transform.SetPositionAndRotation(centre, rotation);
            Body.transform.localScale = Scale(wall.lossyScale);
        }

        public void Cut(Transform wall, Vector3 eye, PieceLook look)
        {
            var t = Body.transform;
            var d = _distance;
            bool behind = false;
            for (int i = 0; i < 4; i++)
            {
                d[i] = -Vector3.Dot(t.TransformPoint(Unit[i]) - wall.position, wall.forward.normalized);
                behind |= d[i] < 0f;
            }
            bool back = PieceTransformRule.BackSeen(eye, t.position, -t.forward);
            int round = Mathf.RoundToInt(_roundM / RoundStepM);
            int key = System.HashCode.Combine(back, Mathf.RoundToInt(look.Ghost * 1000f), look.Dash, Mathf.RoundToInt(look.DashM * 1e5f), Mathf.RoundToInt(look.DashWidthM * 1e5f), behind, round);
            if (behind)
                for (int i = 0; i < 4; i++) key = System.HashCode.Combine(key, Mathf.RoundToInt(d[i] * 1000f), Mathf.RoundToInt(SizeM.x * 1000f), Mathf.RoundToInt(SizeM.y * 1000f));
            if (key == _key) return;
            _key = key;
            _look = look;
            BackSeen = back;
            var cut = PieceTransformRule.Clip(Unit, UnitUv, d);
            BackCorners = cut.Back.Count;
            FrontCorners = cut.Front.Count;
            if (round > 0)
            {
                Rounded(round * RoundStepM, _round, _roundUv);
                _roundDistance.Clear();
                foreach (var p in _round) _roundDistance.Add(-Vector3.Dot(t.TransformPoint(p) - wall.position, wall.forward.normalized));
                cut = PieceTransformRule.Clip(_round, _roundUv, _roundDistance);
            }
            Build(cut.Front, cut.FrontUv, cut.Back, cut.BackUv, cut.BackEdge, back);
        }

        private void Rounded(float radiusM, List<Vector3> pts, List<Vector2> uv)
        {
            pts.Clear();
            uv.Clear();
            float rx = Mathf.Min(0.5f, radiusM / Mathf.Max(1e-6f, SizeM.x)), ry = Mathf.Min(0.5f, radiusM / Mathf.Max(1e-6f, SizeM.y));
            for (int k = 0; k < 4; k++)
            {
                var corner = Unit[k];
                var centre = new Vector3(corner.x - Mathf.Sign(corner.x) * rx, corner.y - Mathf.Sign(corner.y) * ry, 0f);
                float from = (180f - 90f * k) * Mathf.Deg2Rad;
                for (int s = 0; s <= RoundSteps; s++)
                {
                    float a = from - s * Mathf.PI / 2f / RoundSteps;
                    var p = centre + new Vector3(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry, 0f);
                    pts.Add(p);
                    uv.Add(new Vector2(p.x + 0.5f, p.y + 0.5f));
                }
            }
        }

        public void Shade(Transform wall, Vector3 foot, Quaternion flat, float depthM, Color shadow)
        {
            ShadowScale = PieceTransformRule.ShadowScale(depthM);
            bool on = ShadowScale > 0f && shadow.a > 0f;
            if (ShadowBody.activeSelf != on) ShadowBody.SetActive(on);
            if (!on) return;
            var s = wall.lossyScale;
            ShadowBody.transform.SetPositionAndRotation(foot + WorldDepth.Off(wall.forward, WorldDepth.LiftCm / 2f), flat);
            ShadowBody.transform.localScale = new Vector3(SizeM.x * ShadowScale / Mathf.Max(1e-6f, s.x), SizeM.y * ShadowScale / Mathf.Max(1e-6f, s.y), 1f);
            var c = shadow;
            c.a /= ShadowScale * ShadowScale;
            int round = Mathf.RoundToInt(_roundM / RoundStepM);
            if (round != _shadowRound)
            {
                _shadowRound = round;
                ShapeShadow(round);
                _shadowInk = Color.clear;
            }
            if (c == _shadowInk) return;
            _shadowInk = c;
            for (int i = 0; i < _shadowColours.Length; i++) _shadowColours[i] = c;
            _shadowMesh.colors = _shadowColours;
        }

        private void ShapeShadow(int round)
        {
            _shadowMesh.Clear();
            if (round <= 0)
            {
                _shadowMesh.SetVertices(Unit);
                _shadowMesh.SetUVs(0, UnitUv);
                _shadowMesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
                _shadowColours = new Color[4];
                return;
            }
            Rounded(round * RoundStepM, _shadowPts, _shadowUv);
            var tris = new List<int>();
            for (int i = 1; i + 1 < _shadowPts.Count; i++) tris.AddRange(new[] { 0, i, i + 1 });
            _shadowMesh.SetVertices(_shadowPts);
            _shadowMesh.SetUVs(0, _shadowUv);
            _shadowMesh.SetTriangles(tris, 0);
            _shadowColours = new Color[_shadowPts.Count];
        }

        private void Build(List<Vector3> front, List<Vector2> frontUv, List<Vector3> back, List<Vector2> backUv, List<bool> outer, bool backSeen)
        {
            List<Vector3> v = _v;
            List<Vector2> uv = _uv;
            List<Color> c = _c;
            List<int> picture = _pictureTris, dashes = _dashTris;
            v.Clear(); uv.Clear(); c.Clear(); picture.Clear(); dashes.Clear();
            Builds++;
            GhostAlpha = _look.Ghost;
            FrontAlpha = backSeen ? _look.Ghost : 1f;
            Fan(back, backUv, White(GhostAlpha), v, uv, c, picture);
            Fan(front, frontUv, White(FrontAlpha), v, uv, c, picture);
            if (back.Count >= 3 && _look.DashM > 0f && _look.Dash.a > 0f) Dashes(back, outer, v, uv, c, dashes);
            _bodyCount = v.Count;
            _frameTris.Clear();
            FrameVertices = 0;
            _mesh.Clear();
            _mesh.subMeshCount = 3;
            _mesh.SetVertices(v);
            _mesh.SetUVs(0, uv);
            _mesh.SetColors(c);
            _mesh.SetTriangles(picture, 0);
            _mesh.SetTriangles(dashes, 1);
            _mesh.SetTriangles(_frameTris, 2);
            _mesh.RecalculateBounds();
        }

        private static Color White(float alpha)
        {
            var w = Color.white;
            w.a = alpha;
            return w;
        }

        private static void Fan(List<Vector3> poly, List<Vector2> polyUv, Color colour, List<Vector3> v, List<Vector2> uv, List<Color> c, List<int> t)
        {
            if (poly.Count < 3) return;
            int at = v.Count;
            for (int i = 0; i < poly.Count; i++)
            {
                v.Add(poly[i]);
                uv.Add(polyUv[i]);
                c.Add(colour);
            }
            for (int i = 1; i < poly.Count - 1; i++)
            {
                t.Add(at);
                t.Add(at + i);
                t.Add(at + i + 1);
            }
        }

        private void Dashes(List<Vector3> poly, List<bool> outer, List<Vector3> v, List<Vector2> uv, List<Color> c, List<int> t)
        {
            var s = Body.transform.lossyScale;
            float sx = Mathf.Max(1e-6f, Mathf.Abs(s.x)), sy = Mathf.Max(1e-6f, Mathf.Abs(s.y));
            var colour = _look.Dash;
            colour.a *= GhostAlpha;
            for (int i = 0; i < poly.Count; i++)
            {
                if (i >= outer.Count || !outer[i]) continue;
                Vector2 a = Metres(poly[i], sx, sy), b = Metres(poly[(i + 1) % poly.Count], sx, sy);
                float len = Vector2.Distance(a, b);
                if (len < 1e-5f) continue;
                var dir = (b - a) / len;
                var inward = new Vector2(dir.y, -dir.x) * _look.DashWidthM;
                for (float at = 0f; at < len; at += _look.DashM + _look.GapM)
                {
                    float end = Mathf.Min(len, at + _look.DashM);
                    int k = v.Count;
                    Corner(a + dir * at, sx, sy, colour, v, uv, c);
                    Corner(a + dir * end, sx, sy, colour, v, uv, c);
                    Corner(a + dir * end + inward, sx, sy, colour, v, uv, c);
                    Corner(a + dir * at + inward, sx, sy, colour, v, uv, c);
                    t.Add(k); t.Add(k + 1); t.Add(k + 2);
                    t.Add(k); t.Add(k + 2); t.Add(k + 3);
                }
            }
        }

        private static void Corner(Vector2 p, float sx, float sy, Color colour, List<Vector3> v, List<Vector2> uv, List<Color> c)
        {
            v.Add(new Vector3(p.x / sx, p.y / sy, 0f));
            uv.Add(Vector2.zero);
            c.Add(colour);
        }

        private static Vector2 Metres(Vector3 local, float sx, float sy) => new(local.x * sx, local.y * sy);

        private Vector3 Scale(Vector3 parent) =>
            new(SizeM.x / Mathf.Max(1e-6f, parent.x), SizeM.y / Mathf.Max(1e-6f, parent.y), 1f);

        private static Mesh Quad()
        {
            var m = new Mesh { name = "Piece shadow" };
            m.SetVertices(Unit);
            m.SetUVs(0, UnitUv);
            m.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            m.colors = new[] { Color.clear, Color.clear, Color.clear, Color.clear };
            return m;
        }

        internal static Material Plain() => _plain != null ? _plain : _plain = new Material(Shader.Find(ShaderName)) { name = "World plain" };

        private static Material ShadowMaterial()
        {
            if (_shade != null) return _shade;
            _shade = new Material(Plain()) { name = "World shadow", mainTexture = Soft() };
            return _shade;
        }

        private static Texture2D Soft()
        {
            if (_soft != null) return _soft;
            const int n = 64;
            _soft = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Soft shadow", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = Mathf.Abs((x + 0.5f) / n * 2f - 1f), w = Mathf.Abs((y + 0.5f) / n * 2f - 1f);
                    float edge = Mathf.Max(u, w);
                    byte a = (byte)(255f * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.55f, 1f, edge)));
                    Color32 ink = Color.white;
                    ink.a = a;
                    px[y * n + x] = ink;
                }
            _soft.SetPixels32(px);
            _soft.Apply(false, true);
            return _soft;
        }

        public void Dispose()
        {
            if (Body != null) Object.Destroy(Body);
            if (ShadowBody != null) Object.Destroy(ShadowBody);
            Object.Destroy(_mesh);
            Object.Destroy(_shadowMesh);
            Object.Destroy(_picture);
        }
    }
}
