// The flat wall without AR: the wall's photo, its markers, pan and pinch
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TileStories.Data;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;
using InputTouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TileStories.Wall
{
    // A phone without AR (WallArSessionHost.ShowFlat; App > 1.3.4 > A phone without AR = The flat wall): the scene's own camera turns
    // orthographic and faces the wall's frame (its AR pose driver and camera feed paused), the wall's photo stands behind the places'
    // markers, covering the whole view at the farthest zoom (FlatWallRule), and the markers stay the wall's own (taps, labels, LOD).
    // The zoom is the app's one (ARZoomState: pinch, double tap, the zoom buttons, as in AR) on the fit; one finger pans past the tap's
    // slop (the mouse's left drag in the Editor). Leaving restores the camera as it was. The tiled high-resolution copy comes after the pilot (M3L).
    public sealed class FlatWallView : MonoBehaviour
    {
        // How far the camera stands in front of the nearest place (m): LOD's distance bands read it as a visitor's
        public const float ViewDistanceM = 2f;
        // A drag shorter than this share of the screen's height is a tap (TapRule's 2 %)
        public const float TapSlopScreenRatio = 0.02f;

        private Camera _camera;
        private Transform _root;
        private Vector3 _cameraLocalPos;
        private Quaternion _cameraLocalRot;
        private Transform _cameraParent;
        private bool _wasOrthographic;
        private float _wasSize;
        private int _wasMask;
        private int _layer;
        private readonly List<Behaviour> _paused = new List<Behaviour>();
        private float _z;
        private bool _dragging;
        private Vector2 _dragStart, _lastPointer;

        public Rect Extent { get; private set; }
        public float Fit { get; private set; }
        public Vector2 Centre { get; private set; }
        public float Size => _camera != null ? _camera.orthographicSize : 0f;
        public Camera ViewCamera => _camera;
        public SpriteRenderer Photo { get; private set; }

        // Make the flat wall over this session's markers (null without a main camera or places)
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
            _z = zNear - ViewDistanceM;

            // - the scene's camera, as it was: restored on leaving
            _cameraParent = cam.transform.parent;
            _cameraLocalPos = cam.transform.localPosition;
            _cameraLocalRot = cam.transform.localRotation;
            _wasOrthographic = cam.orthographic;
            _wasSize = cam.orthographicSize;
            _wasMask = cam.cullingMask;
            // - only the markers' layer and the photo: the room around a dev wall (its scan) is not the wall
            _layer = MarkerLayer(session);
            cam.cullingMask = 1 << _layer;
            Pause(cam.GetComponent<ARCameraBackground>());
            Pause(cam.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>());
            cam.orthographic = true;
            Fit = FlatWallRule.Fit(Extent, cam.aspect);
            cam.orthographicSize = FlatWallRule.SizeAt(Fit, ARZoomState.ZoomFactor);
            Centre = Extent.center;
            Place();

            if (photo != null) MakePhoto(photo, zFar);
            EnhancedTouch.EnhancedTouchSupport.Enable();
            TileStories.Services.TsLog.Info("[FlatWall] shown: " + points.Count + " places, " + Extent.width.ToString("F2") + " x " + Extent.height.ToString("F2") + " m");
        }

        // The photo behind the farthest place, covering the view at the farthest zoom on any screen of this aspect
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
            Photo.sortingOrder = -100;
        }

        // The layer the markers draw on (their canvases'); the UI layer before any marker exists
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

        // The camera at the view's centre, facing the wall's front
        private void Place()
        {
            Centre = FlatWallRule.Clamp(Centre, _camera.orthographicSize, _camera.aspect, Extent);
            _camera.transform.position = _root.TransformPoint(new Vector3(Centre.x, Centre.y, _z));
            _camera.transform.rotation = _root.rotation;
        }

        // Pan by a screen drag (px): the visitor's finger, and the tests' planted drags
        public void Pan(Vector2 screenDelta)
        {
            float metresPerPx = 2f * _camera.orthographicSize / Mathf.Max(1, Screen.height);
            Centre -= screenDelta * metresPerPx;
            Place();
        }

        private void LateUpdate()
        {
            if (_camera == null) return;
            // - the app's zoom (a screen turn changes the fit too)
            Fit = FlatWallRule.Fit(Extent, _camera.aspect);
            float size = FlatWallRule.SizeAt(Fit, ARZoomState.ZoomFactor);
            if (!Mathf.Approximately(size, _camera.orthographicSize)) { _camera.orthographicSize = size; Place(); }
            var touches = EnhancedTouch.Touch.activeTouches;
            // - two fingers are the zoom's pinch (ARZoomGestureInput)
            if (touches.Count >= 2) { _dragging = false; return; }
            // - a finger that started on a wall panel is the panel's (its content), never the pan
            if (touches.Count == 1 && TileStories.Services.ScreenUIHit.IsClaimed(touches[0].startScreenPosition)) { _dragging = false; return; }
            if (touches.Count == 1) { Drag(touches[0].screenPosition, touches[0].phase == InputTouchPhase.Began); return; }
#if UNITY_EDITOR
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed) { Drag(mouse.position.ReadValue(), mouse.leftButton.wasPressedThisFrame); return; }
#endif
            _dragging = false;
            _dragStart = Vector2.zero;
        }

        // One pointer held: a pan once it passed the tap's slop (a short one stays a tap on a marker)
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
            if (_camera == null) return;
            _camera.orthographic = _wasOrthographic;
            _camera.orthographicSize = _wasSize;
            _camera.cullingMask = _wasMask;
            _camera.transform.SetParent(_cameraParent, true);
            _camera.transform.localPosition = _cameraLocalPos;
            _camera.transform.localRotation = _cameraLocalRot;
            foreach (var b in _paused) if (b != null) b.enabled = true;
            TileStories.Services.TsLog.Info("[FlatWall] left");
        }
    }
}
