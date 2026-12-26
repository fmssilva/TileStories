// The flat wall without AR: photo, markers, pan, zoom, a spot framed
// The camera turns orthographic on the wall's photo; one finger pans, two fingers zoom 1x..FlatWallRule.MaxZoom; the photo seated in the Wall photo row (WorldLayers.Seat)
// (never when a finger started on screen UI); its lens and LOD distance follow the zoom, so markers keep their screen size; Look frames a spot whole and centred, or in a part of the screen (an item page's free area, U-MD10) (the pan bounds grow to hold it) and gives the way back (See through); a view made while another still holds the camera takes its rest and its paused parts over (U-MD11: one made and one destroyed in the same frame), so the camera always comes back to its AR pose.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TileStories.Data;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;
using InputTouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TileStories.Wall
{
    public sealed class FlatWallView : MonoBehaviour
    {
        public const float ViewDistanceM = 2f;
        public const float TapSlopScreenRatio = 0.02f;

        private Camera _camera;
        private Transform _root;
        private Vector3 _cameraLocalPos;
        private Quaternion _cameraLocalRot;
        private Transform _cameraParent;
        private bool _wasOrthographic;
        private float _wasSize, _wasFov;
        private int _wasMask;
        private int _layer;
        private readonly List<Behaviour> _paused = new List<Behaviour>();
        private float _zNear;
        private LODController _lod;
        private bool _pinching;
        private float _pinchZoom0, _pinchSpan0;
        private bool _dragging;
        private Vector2 _dragStart, _lastPointer;

        public Rect Extent { get; private set; }

        private Rect? _looked;

        public Rect Bounds => _looked is Rect r ? FlatWallRule.Union(Extent, r) : Extent;
        public float Fit { get; private set; }
        public float Zoom { get; private set; } = 1f;
        public Vector2 Centre { get; private set; }
        public float Size => _camera != null ? _camera.orthographicSize : 0f;
        public Camera ViewCamera => _camera;
        public bool HandedOn { get; private set; }

        private FlatWallView Before(Camera cam)
        {
            foreach (var v in FindObjectsByType<FlatWallView>(FindObjectsSortMode.None))
                if (v != this && v._camera == cam && !v.HandedOn) return v;
            return null;
        }
        public SpriteRenderer Photo { get; private set; }

        public static FlatWallView Make(WallSession session, Texture2D photo)
        {
            var cam = Camera.main;
            if (session == null || cam == null) return null;
            var go = new GameObject("FlatWall");
            go.transform.SetParent(session.MarkerSpawnRoot, false);
            var view = go.AddComponent<FlatWallView>();
            view.Begin(session, cam, photo);
            return view;
        }

        private void Begin(WallSession session, Camera cam, Texture2D photo)
        {
            _root = session.MarkerSpawnRoot;
            _camera = cam;
            _lod = session.GetComponent<LODController>();
            if (_lod != null) _lod.DistanceScale = () => Zoom;
            var points = new List<Vector2>();
            float zNear = float.MaxValue, zFar = float.MinValue;
            foreach (var poi in session.Config != null && session.Config.pois != null ? session.Config.pois : new List<POIData>())
            {
                if (poi == null || !POIPositionResolver.TryResolvePosition(poi, out Vector3 p, logErrors: false)) continue;
                points.Add(new Vector2(p.x, p.y));
                zNear = Mathf.Min(zNear, p.z);
                zFar = Mathf.Max(zFar, p.z);
            }
            if (points.Count == 0) { zNear = zFar = 0f; points.Add(Vector2.zero); }
            Extent = FlatWallRule.Extent(points);
            _zNear = zNear;

            var before = Before(cam);
            if (before != null)
            {
                before.HandedOn = true;
                (_cameraParent, _cameraLocalPos, _cameraLocalRot) = (before._cameraParent, before._cameraLocalPos, before._cameraLocalRot);
                (_wasOrthographic, _wasSize, _wasFov, _wasMask) = (before._wasOrthographic, before._wasSize, before._wasFov, before._wasMask);
                _paused.AddRange(before._paused);
                before._paused.Clear();
            }
            else
            {
                _cameraParent = cam.transform.parent;
                _cameraLocalPos = cam.transform.localPosition;
                _cameraLocalRot = cam.transform.localRotation;
                _wasOrthographic = cam.orthographic;
                _wasSize = cam.orthographicSize;
                _wasFov = cam.fieldOfView;
                _wasMask = cam.cullingMask;
            }
            _layer = MarkerLayer(session);
            cam.cullingMask = 1 << _layer;
            Pause(cam.GetComponent<ARCameraBackground>());
            Pause(cam.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>());
            cam.orthographic = true;
            Fit = FlatWallRule.Fit(Extent, cam.aspect);
            cam.orthographicSize = FlatWallRule.SizeAt(Fit, Zoom);
            cam.fieldOfView = _wasFov / Zoom;
            Centre = Extent.center;
            Place();

            if (photo != null) MakePhoto(photo, zFar);
            EnhancedTouch.EnhancedTouchSupport.Enable();
            TileStories.Services.TsLog.Info("[FlatWall] shown: " + points.Count + " places, " + Extent.width.ToString("F2") + " x " + Extent.height.ToString("F2") + " m");
        }

        private void MakePhoto(Texture2D photo, float zFar)
        {
            var go = new GameObject("FlatWallPhoto");
            go.transform.SetParent(transform, false);
            go.layer = _layer;
            Photo = go.AddComponent<SpriteRenderer>();
            Photo.sprite = Sprite.Create(photo, new Rect(0, 0, photo.width, photo.height), new Vector2(0.5f, 0.5f), 100f);
            float coverW = Mathf.Max(Extent.width, 2f * Fit * _camera.aspect), coverH = Mathf.Max(Extent.height, 2f * Fit);
            float spriteW = photo.width / 100f, spriteH = photo.height / 100f;
            float scale = Mathf.Max(coverW / spriteW, coverH / spriteH);
            go.transform.localPosition = new Vector3(Extent.center.x, Extent.center.y, zFar + 0.05f);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            WorldLayers.Seat(Photo, WorldLayerId.WallPhoto);
        }

        private static int MarkerLayer(WallSession session)
        {
            foreach (var m in session.SpawnedMarkers)
                if (m != null) return m.gameObject.layer;
            int ui = LayerMask.NameToLayer("UI");
            return ui >= 0 ? ui : 0;
        }

        private void Pause(Behaviour b)
        {
            if (b == null || !b.enabled) return;
            b.enabled = false;
            _paused.Add(b);
        }

        private void Place()
        {
            Centre = FlatWallRule.Clamp(Centre, _camera.orthographicSize, _camera.aspect, Bounds);
            _camera.transform.position = _root.TransformPoint(new Vector3(Centre.x, Centre.y, _zNear - ViewDistanceM));
            _camera.transform.rotation = _root.rotation;
        }

        public void Pan(Vector2 screenDelta)
        {
            float metresPerPx = 2f * _camera.orthographicSize / Mathf.Max(1, Screen.height);
            Centre -= screenDelta * metresPerPx;
            Place();
        }

        public void ZoomTo(float zoom)
        {
            Zoom = Mathf.Clamp(zoom, 1f, FlatWallRule.MaxZoom);
            Frame();
        }

        public System.Action Look(IReadOnlyList<Vector3> worldCorners) => Look(worldCorners, new Rect(0f, 0f, 1f, 1f));

        public System.Action Look(IReadOnlyList<Vector3> worldCorners, Rect view)
        {
            if (_camera == null || worldCorners == null || worldCorners.Count < 4) return () => { };
            float zoom = Zoom;
            var centre = Centre;
            var lo = new Vector2(float.MaxValue, float.MaxValue);
            var hi = new Vector2(float.MinValue, float.MinValue);
            foreach (var w in worldCorners)
            {
                var p = (Vector2)_root.InverseTransformPoint(w);
                lo = Vector2.Min(lo, p);
                hi = Vector2.Max(hi, p);
            }
            var spot = Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
            var looked = _looked;
            float vw = Mathf.Clamp(view.width, 0.05f, 1f), vh = Mathf.Clamp(view.height, 0.05f, 1f), fit = FlatWallRule.Fit(Extent, _camera.aspect);
            float to = FlatWallRule.ZoomFor(new Rect(0f, 0f, spot.width / vw, spot.height / vh), fit, _camera.aspect);
            float half = fit / to;
            var at = spot.center - new Vector2((view.center.x - 0.5f) * 2f * half * _camera.aspect, (view.center.y - 0.5f) * 2f * half);
            _looked = FlatWallRule.Around(at, half * _camera.aspect, half);
            Centre = at;
            ZoomTo(to);
            return () =>
            {
                if (this == null || _camera == null) return;
                _looked = looked;
                Centre = centre;
                ZoomTo(zoom);
            };
        }

        private void Frame()
        {
            Fit = FlatWallRule.Fit(Extent, _camera.aspect);
            _camera.orthographicSize = FlatWallRule.SizeAt(Fit, Zoom);
            _camera.fieldOfView = _wasFov / Zoom;
            Place();
        }

        private void LateUpdate()
        {
            if (_camera == null) return;
            if (!Mathf.Approximately(FlatWallRule.SizeAt(FlatWallRule.Fit(Extent, _camera.aspect), Zoom), _camera.orthographicSize)) Frame();
            var touches = EnhancedTouch.Touch.activeTouches;
            if (touches.Count >= 2) { _dragging = false; Pinch(touches[0], touches[1]); return; }
            _pinching = false;
            if (touches.Count == 1 && TileStories.Services.ScreenUIHit.IsClaimed(touches[0].startScreenPosition)) { _dragging = false; return; }
            if (touches.Count == 1) { Drag(touches[0].screenPosition, touches[0].phase == InputTouchPhase.Began); return; }
#if UNITY_EDITOR
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed) { Drag(mouse.position.ReadValue(), mouse.leftButton.wasPressedThisFrame); return; }
#endif
            _dragging = false;
            _dragStart = Vector2.zero;
        }

        private void Pinch(EnhancedTouch.Touch a, EnhancedTouch.Touch b)
        {
            if (OnScreenUI(a) || OnScreenUI(b)) { _pinching = false; return; }
            float span = Vector2.Distance(a.screenPosition, b.screenPosition);
            if (!_pinching) { _pinching = true; _pinchZoom0 = Zoom; _pinchSpan0 = span; return; }
            ZoomTo((float)TileStories.Services.PinchRule.Zoom(_pinchZoom0, _pinchSpan0, span, 1f, FlatWallRule.MaxZoom));
        }

        private static bool OnScreenUI(EnhancedTouch.Touch t) =>
            TileStories.Services.ScreenUIHit.IsOverScreenUI(t.startScreenPosition) || TileStories.Services.ScreenUIHit.IsClaimed(t.startScreenPosition);

        private void Drag(Vector2 at, bool began)
        {
            if (began || (!_dragging && _dragStart == Vector2.zero)) { _dragStart = at; _lastPointer = at; _dragging = false; }
            if (!_dragging && Vector2.Distance(at, _dragStart) > TapSlopScreenRatio * Screen.height) _dragging = true;
            if (_dragging) Pan(at - _lastPointer);
            _lastPointer = at;
        }

        private void OnDestroy()
        {
            EnhancedTouch.EnhancedTouchSupport.Disable();
            if (Photo != null && Photo.sprite != null) Destroy(Photo.sprite);
            if (HandedOn) return;
            if (_lod != null) _lod.DistanceScale = null;
            if (_camera == null) return;
            _camera.orthographic = _wasOrthographic;
            _camera.orthographicSize = _wasSize;
            _camera.fieldOfView = _wasFov;
            _camera.cullingMask = _wasMask;
            _camera.transform.SetParent(_cameraParent, true);
            _camera.transform.localPosition = _cameraLocalPos;
            _camera.transform.localRotation = _cameraLocalRot;
            foreach (var b in _paused) if (b != null) b.enabled = true;
            TileStories.Services.TsLog.Info("[FlatWall] left");
        }
    }
}
