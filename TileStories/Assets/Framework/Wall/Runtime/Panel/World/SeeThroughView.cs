// See through: an item's picture on its own place, translucent.
// U-WC2-6b (§19 R10): one PictureQuadContent on the spot's corners (the 3-point fit), flush in the Surface row; live the camera shows through it, on the flat wall the photo, framed (FlatWallView.Look);
// the wall is inert while it shows; it fades in over the kit's duration (Reduce motion: at once); Dispose puts the world back as it was. Made by WorldLayer.SeeThrough only. U-CL-WALL-WORLD: a tap on the piece seen there raises Tapped (PieceGestures); its spot off the free area: the light run toward it (Helpers Toward, wall.pointers).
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
        public event Action Tapped;
        public EdgeGuide Guide { get; private set; }
        private HelperHandle _toward;
        public EdgeIndicatorView Indicator => _toward?.Part<EdgeIndicatorView>();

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
            Toward(seen ? corners : null);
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

        internal void Tap() => Tapped?.Invoke();

        internal bool Holds(Camera cam, Vector2 pt)
        {
            if (Gone || cam == null || Corners == null || Corners.Length != 4) return false;
            var f = ScreenFrame.Of(cam);
            var q = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                if (Vector3.Dot(Corners[i] - cam.transform.position, cam.transform.forward) <= 0f) return false;
                q[i] = f.ToPt(WorldLayer.OnScreenPx(cam, Corners[i]));
            }
            float side = 0f;
            for (int i = 0; i < 4; i++)
            {
                Vector2 a = q[i], b = q[(i + 1) % 4];
                float c = (b.x - a.x) * (pt.y - a.y) - (b.y - a.y) * (pt.x - a.x);
                if (Mathf.Abs(c) < 1e-6f) continue;
                if (side != 0f && Mathf.Sign(c) != Mathf.Sign(side)) return false;
                side = c;
            }
            return true;
        }

        private void Toward(Vector3[] corners)
        {
            var cam = Camera.main;
            var root = WorldLayers.Root(_layer, WorldLayerId.WorldScreen);
            if (cam == null || root == null) return;
            var area = _layer.FreeArea(ScreenFrame.Of(cam));
            bool on = corners != null && area.W > 0 && area.H > 0 && AppSettings.Service.Bool(WallRegistrations.Pointers);
            Guide = null;
            if (on)
            {
                var (frame, g) = WorldLayer.Aim(cam, corners, area);
                Guide = g;
                on = !(frame.OnBand && g.Stage == EdgeStage.InView);
            }
            if (!on) { _toward?.Move(default); return; }
            _toward ??= Helpers.Show(HelperKind.Toward, HelperTarget.On(root), this);
            _toward.Move(ChosenPlaceGuide.TargetOf(Guide, area: area));
        }

        public void Dispose()
        {
            if (Gone) return;
            Gone = true;
            _toward?.Dispose();
            _toward = null;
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
