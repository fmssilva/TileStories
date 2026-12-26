// Orients a marker root per OrientationSettings (_2.1_Marker_Orientation.md).
// On the POI_Marker root, so the marker turns as one block; its Label/Badge children (MarkerChildOrientation) may counter-rotate.
// Do not rename: POI_Marker.prefab references it by script GUID. A running wall_fixed marker is read from the front (U-CL-WALL).
using System;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    public class MarkerBillboard : MonoBehaviour
    {
        private const float RotationSmoothingTimeS = 0.12f;

        private Camera _camera;

        private OrientationSettings _settings = new();
        private string _facingModeOverride = "";
        private Transform _spawnRoot;
        private Quaternion _authoredLocalRotation = Quaternion.identity;
        private MarkerChildOrientation[] _children = Array.Empty<MarkerChildOrientation>();

        private float _lastUpdateTime;
        private Vector3 _lastCamForward;
        private bool _hasLastCamForward;
        private bool _hasResolvedOnce;
        private bool _forceNextResolve;

        internal OrientationSettings ConfiguredSettings => _settings;
        internal string ConfiguredModeOverride => _facingModeOverride;

        public void Configure(OrientationSettings settings, string facingModeOverride, Transform spawnRoot)
        {
            _settings = settings ?? new OrientationSettings();
            _facingModeOverride = facingModeOverride ?? "";
            _spawnRoot = spawnRoot;
            _authoredLocalRotation = transform.localRotation;
            _hasResolvedOnce = false;

            ConfigureChildren();
        }

        public void ReapplySettings(OrientationSettings settings, string facingModeOverride)
        {
            _settings = settings ?? new OrientationSettings();
            _facingModeOverride = facingModeOverride ?? "";
            ConfigureChildren();
            _forceNextResolve = true;
        }

        public Quaternion AuthoredLocalRotation => _authoredLocalRotation;

        public void SetAuthoredLocalRotation(Quaternion authoredLocalRotation)
        {
            _authoredLocalRotation = authoredLocalRotation;
            _forceNextResolve = true;
        }

        private void ConfigureChildren()
        {
            _children = GetComponentsInChildren<MarkerChildOrientation>(true);
            foreach (var child in _children)
            {
                if (child.gameObject.name == "Label")
                    child.Configure(_settings.label_vertical_alignment_mode);
                else if (child.gameObject.name == "Badge")
                    child.Configure(_settings.badge_vertical_alignment_mode);
            }
        }

        private void Awake()
        {
            _camera = Camera.main;
            if (_camera == null)
            {
                Debug.LogWarning("[Marker] MarkerBillboard found no Main Camera - disabling");
                enabled = false;
                return;
            }

            var canvas = GetComponentInChildren<UnityEngine.Canvas>(true);
            if (canvas != null && canvas.worldCamera == null)
            {
                canvas.worldCamera = _camera;
            }
        }

        private void LateUpdate()
        {
            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return;

            float cameraAngleDeltaDeg = _hasLastCamForward ? Vector3.Angle(_lastCamForward, _camera.transform.forward) : 0f;
            float secondsSinceLastUpdate = Time.time - _lastUpdateTime;
            if (!_forceNextResolve && !MarkerOrientationResolver.ShouldUpdate(_settings, secondsSinceLastUpdate, cameraAngleDeltaDeg))
                return;
            _forceNextResolve = false;

            _lastUpdateTime = Time.time;
            _lastCamForward = _camera.transform.forward;
            _hasLastCamForward = true;

            Vector3 screenUp = MarkerOrientationResolver.ScreenUpWorld(_camera);
            Vector3 upReference = MarkerOrientationResolver.ResolveUpReference(_settings, _spawnRoot);
            Quaternion parentRotation = transform.parent != null ? transform.parent.rotation : Quaternion.identity;

            var result = MarkerOrientationResolver.ResolveRootRotation(
                _settings, _facingModeOverride, transform.position, _camera.transform.position, _camera.transform.forward,
                screenUp, upReference, parentRotation, _authoredLocalRotation, readFromFront: true);

            if (result.Resolved)
            {
                transform.rotation = _hasResolvedOnce
                    ? Quaternion.Slerp(transform.rotation, result.Rotation, 1f - Mathf.Exp(-Time.deltaTime / RotationSmoothingTimeS))
                    : result.Rotation;
                _hasResolvedOnce = true;
            }

            foreach (var child in _children)
                child.Tick(transform.rotation, screenUp, upReference);
        }
    }
}
