using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    // One line in the world: from an anchor on the wall to a piece standing off it, a core over a halo, drawn behind the piece.
    // The world's one line (WP-45, WP-47, WP-59; the Lab's wall-panel.js wpLineSvg / wpLineWidth; plan WC: WorldLineView): from the
    // anchor's centre to the panel's centre along WorldLineRule's points (straight, a soft S, a coil), drawn behind the marker and the
    // panel (sorting orders below theirs: it is seen only between them; no ring on the marker, no route round the model); its width is the
    // Line class's (cm on the real wall, at least its min px, at most ScreenScale.LineMaxPx), its tones the style's (--ts-ontap-line over
    // --ts-ontap-halo: one of the two always holds on the wall). Two LineRenderers facing the camera.
    public sealed class WorldLineView : MonoBehaviour
    {
        // The halo's extra width round the core (pt each side)
        public const float HaloPt = (float)OnTapDecl.HaloPt;
        // Under everything else on the wall (the markers, the regions, a model and the panel draw at 0 and above)
        public const int HaloOrder = -20;
        public const int CoreOrder = -19;

        private LineRenderer _core;
        private LineRenderer _halo;
        private Material _material;
        private bool _ownsMaterial;

        public Color Core { get; set; } = new(0.1f, 0.09f, 0.08f, 1f);
        public Color Halo { get; set; } = new(0.97f, 0.96f, 0.94f, 1f);
        public bool Shown => _core != null && _core.enabled;
        public Vector3 From => _core != null && _core.positionCount > 0 ? _core.GetPosition(0) : default;
        public Vector3 To => _core != null && _core.positionCount > 0 ? _core.GetPosition(_core.positionCount - 1) : default;
        public int Count => _core != null ? _core.positionCount : 0;
        public Vector3 At(int i) => _core.GetPosition(i);
        // The core's width (m) as last drawn
        public float WidthM => _core != null ? _core.startWidth : 0f;

        // OT-39: the share of the line drawn from its anchor (the marker); DrawIn grows it from 0 to 1, Draw shows only that share
        public float Drawn { get; private set; } = 1f;
        private float _drawFrom = -1f, _drawS;
        private readonly List<Vector3> _part = new();

        // Draw the line in from its anchor over `seconds` (0 or less: whole at once)
        public void DrawIn(float seconds)
        {
            _drawS = seconds;
            _drawFrom = seconds > 0f ? Time.unscaledTime : -1f;
            Drawn = seconds > 0f ? 0f : 1f;
        }

        private void Update()
        {
            if (_drawFrom < 0f) return;
            Drawn = Mathf.Clamp01((Time.unscaledTime - _drawFrom) / _drawS);
            if (Drawn >= 1f) _drawFrom = -1f;
        }

        // The first `share` of `points` along its length (the anchor first) into `into`: whole points, then the cut one
        public static void Part(IReadOnlyList<Vector3> points, float share, List<Vector3> into)
        {
            into.Clear();
            if (points == null || points.Count == 0) return;
            float total = 0f;
            for (int i = 1; i < points.Count; i++) total += Vector3.Distance(points[i - 1], points[i]);
            float left = Mathf.Clamp01(share) * total;
            into.Add(points[0]);
            for (int i = 1; i < points.Count; i++)
            {
                float l = Vector3.Distance(points[i - 1], points[i]);
                if (l >= left)
                {
                    into.Add(Vector3.Lerp(points[i - 1], points[i], l > 0f ? left / l : 1f));
                    return;
                }
                left -= l;
                into.Add(points[i]);
            }
        }

        public static WorldLineView Make(Transform parent, int layer, Material shared)
        {
            var go = new GameObject("WorldLine");
            go.transform.SetParent(parent, false);
            go.layer = layer;
            var view = go.AddComponent<WorldLineView>();
            view._ownsMaterial = shared == null;
            view._material = shared != null ? shared : new Material(Shader.Find("Sprites/Default"));
            view._halo = view.Renderer("Halo", layer, HaloOrder);
            view._core = view.Renderer("Core", layer, CoreOrder);
            return view;
        }

        private LineRenderer Renderer(string name, int layer, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.layer = layer;
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = _material;
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.alignment = LineAlignment.View;
            lr.numCapVertices = 4;
            lr.sortingOrder = order;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            return lr;
        }

        // Draw from `a` to `b`, the core `widthM` wide and the halo HaloPt more each side (`mPerPt`: metres per point at the line)
        public void Draw(Vector3 a, Vector3 b, float widthM, float mPerPt) => Draw(new[] { a, b }, widthM, mPerPt);

        // Draw along `points` (the anchor first, the body's centre last)
        public void Draw(IReadOnlyList<Vector3> points, float widthM, float mPerPt)
        {
            if (points == null || points.Count < 2) { Hide(); return; }
            if (Drawn < 1f)
            {
                Part(points, Drawn, _part);
                points = _part;
            }
            foreach (var (lr, w, c) in new[] { (_halo, widthM + 2 * HaloPt * mPerPt, Halo), (_core, widthM, Core) })
            {
                lr.enabled = true;
                lr.positionCount = points.Count;
                for (int i = 0; i < points.Count; i++) lr.SetPosition(i, points[i]);
                lr.startWidth = lr.endWidth = w;
                lr.startColor = lr.endColor = c;
            }
        }

        public void Hide()
        {
            if (_core != null) _core.enabled = false;
            if (_halo != null) _halo.enabled = false;
        }

        private void OnDestroy()
        {
            if (_ownsMaterial && _material != null) Destroy(_material);
        }
    }
}
