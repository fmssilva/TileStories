using UnityEngine;

namespace TileStories.Wall
{
    // One line in the world: from an anchor on the wall to a piece standing off it, a core over a halo, drawn behind the piece.
    // The world's one line (WP-45, WP-47, WP-59; the Lab's wall-panel.js wpLineSvg / wpLineWidth; plan WC: WorldLineView): straight from
    // the anchor's centre toward the panel's centre, ending behind the panel's edge (no ring on the marker, no route round the model);
    // its width is the Line class's (cm on the real wall, at least its min px, at most ScreenScale.LineMaxPx), its tones the style's
    // (--ts-ontap-line over --ts-ontap-halo: one of the two always holds on the wall). Two LineRenderers facing the camera.
    public sealed class WorldLineView : MonoBehaviour
    {
        // The halo's extra width round the core (pt each side)
        public const float HaloPt = (float)OnTapDecl.HaloPt;

        private LineRenderer _core;
        private LineRenderer _halo;
        private Material _material;
        private bool _ownsMaterial;

        public Color Core { get; set; } = new(0.1f, 0.09f, 0.08f, 1f);
        public Color Halo { get; set; } = new(0.97f, 0.96f, 0.94f, 1f);
        public bool Shown => _core != null && _core.enabled;
        public Vector3 From => _core != null ? _core.GetPosition(0) : default;
        public Vector3 To => _core != null ? _core.GetPosition(1) : default;
        // The core's width (m) as last drawn
        public float WidthM => _core != null ? _core.startWidth : 0f;

        public static WorldLineView Make(Transform parent, int layer, Material shared)
        {
            var go = new GameObject("WorldLine");
            go.transform.SetParent(parent, false);
            go.layer = layer;
            var view = go.AddComponent<WorldLineView>();
            view._ownsMaterial = shared == null;
            view._material = shared != null ? shared : new Material(Shader.Find("Sprites/Default"));
            view._halo = view.Renderer("Halo", layer, 0);
            view._core = view.Renderer("Core", layer, 1);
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
        public void Draw(Vector3 a, Vector3 b, float widthM, float mPerPt)
        {
            foreach (var (lr, w, c) in new[] { (_halo, widthM + 2 * HaloPt * mPerPt, Halo), (_core, widthM, Core) })
            {
                lr.enabled = true;
                lr.SetPosition(0, a);
                lr.SetPosition(1, b);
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
