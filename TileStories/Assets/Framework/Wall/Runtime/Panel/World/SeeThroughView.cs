// See through: an item's picture on its own place, translucent.
// U-WC2-6b (§19 R10): one PictureQuadContent on the spot's corners (the 3-point fit), flush in the Surface row; live the camera shows through it, on the flat wall the photo, framed (FlatWallView.Look);
// the wall is inert while it shows; it fades in over the kit's duration (Reduce motion: at once); Dispose puts the world back as it was. Made by WorldLayer.SeeThrough only.
using System;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class SeeThroughView : IWorldSight
    {
        public const string DurationToken = "--ts-duration";

        private readonly WorldLayer _layer;
        private readonly Func<Vector3[]> _spot;
        private readonly Transform _face;
        private readonly GameObject _root;
        private IDisposable _hold;
        private Action _flatBack;
        private float _shown;
        private bool _framed;

        public WorldItem Item { get; }
        public PictureQuadContent Body { get; }
        public float Amount { get; set; }
        public Vector3[] Corners { get; private set; }
        public bool Gone { get; private set; }

        internal SeeThroughView(WorldLayer layer, WorldItem item, Func<Vector3[]> spot, Transform face, float amount)
        {
            _layer = layer;
            _spot = spot;
            _face = face;
            Item = item;
            Amount = amount;
            var parent = layer.Session.MarkerSpawnRoot;
            int seen = parent.gameObject.layer;
            foreach (var m in layer.Session.SpawnedMarkers)
                if (m != null) { seen = m.gameObject.layer; break; }
            _root = new GameObject("See through " + item.Id) { layer = seen };
            _root.transform.SetParent(parent, false);
            Body = new PictureQuadContent(_root.transform, seen, item.Picture, item.SizeM);
            _hold = layer.Hold();
            _shown = UiMotion.Plays(WorldLayers.Root(layer, WorldLayerId.WorldScreen), MotionRule.Transition) ? 0f : 1f;
            Tick(0f);
        }

        internal void Tick(float dt)
        {
            if (Gone) return;
            var corners = _spot?.Invoke();
            Corners = corners;
            bool seen = corners != null && corners.Length == 4;
            Body.Body.SetActive(seen);
            if (!seen) return;
            if (!_framed)
            {
                _framed = true;
                var flat = _layer.Flat;
                if (flat != null) _flatBack = flat.Look(corners);
            }
            if (_face == null) return;
            var centre = (corners[0] + corners[2]) / 2f + WorldDepth.Off(_face.forward, WorldDepth.LiftCm / 2f);
            Body.Place(centre, _face.rotation * Item.Turn, _face);
            if (_shown < 1f)
            {
                float s = KitTheme.Number(DurationToken);
                _shown = s > 0f ? Mathf.Min(1f, _shown + dt / s) : 1f;
            }
            Body.SeeThrough(1f - (1f - Amount) * _shown);
        }

        public void Dispose()
        {
            if (Gone) return;
            Gone = true;
            _hold?.Dispose();
            _hold = null;
            _flatBack?.Invoke();
            _flatBack = null;
            Body.Dispose();
            UnityEngine.Object.Destroy(_root);
            _layer.Forget(this);
        }
    }
}
