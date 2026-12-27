// The POI Editor's scene rig: build, refresh, capture and clear its markers.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        private void RefreshRigVisuals()
        {
            if (_config == null || _config.pois == null) return;

            Transform rig = GetExistingRig();
            if (rig == null) return;

            var settings = PrepareRigVisuals();
            foreach (var poi in _config.pois)
            {
                var child = rig.Find(poi.id);
                if (child == null) continue;

                child.localRotation = PoiRotationResolver.ToEulerQuaternion(poi.editor_rotation_x_deg, poi.editor_rotation_deg, poi.editor_rotation_z_deg);

                ConfigureRigChild(poi, child, settings);
            }
        }

        private MarkerVisualSettings PrepareRigVisuals()
        {
            return MarkerVisualSettings.Resolve(_config, _wallIconLibrary, _wallFontLibrary);
        }

        internal void ConfigureRigChild(POIData poi, Transform child, MarkerVisualSettings settings)
        {
            if (_config == null || child == null) return;

            var anchor = child.GetComponentInChildren<POIAnchor>() ?? child.gameObject.AddComponent<POIAnchor>();
            anchor.Initialise(poi);

            child.GetComponentInChildren<MarkerView>()?.Initialise(anchor, settings);
        }

        internal bool IsRigInSyncWithConfig(out int outOfSyncCount)
        {
            outOfSyncCount = 0;

            Transform rig = GetExistingRig();
            if (rig == null || _config == null || _config.pois == null)
                return true;

            foreach (Transform child in rig)
            {
                var poi = _config.pois.Find(p => p.id == child.name);

                if (poi == null)
                {
                    outOfSyncCount++;
                    continue;
                }

                if (poi.position == null)
                {
                    outOfSyncCount++;
                    continue;
                }

                Vector3 savedPos = new Vector3(
                    poi.position.x,
                    poi.position.y,
                    poi.position.z);

                float distance = Vector3.Distance(child.localPosition, savedPos);
                if (distance > SyncPositionTolerance)
                    outOfSyncCount++;
            }

            return outOfSyncCount == 0;
        }

        [EditorQuestion] internal const string ClearRigQuestion = "clear-rig";
        [EditorQuestion] internal const string ReloadQuestion = "reload-wall-data";

        private void ClearRig()
        {
            Transform rig = GetExistingRig();

            if (rig == null || rig.childCount == 0)
            {
                EditorNotice.Queue("Nothing to clear", "POIEditorRig has no children.");
                return;
            }

            bool inSync = IsRigInSyncWithConfig(out int outOfSyncCount);
            bool proceed = inSync || EditorDecision.Ask(ClearRigQuestion,
                "Uncaptured or unsynced positions",
                $"{outOfSyncCount} marker(s) in the rig don't match the saved data (never captured, or moved since the last capture). Clearing now will lose that placement work. Clear anyway?",
                "Clear anyway") == DecisionAnswer.Confirm;

            if (!proceed)
                return;

            for (int i = rig.childCount - 1; i >= 0; i--)
                Undo.DestroyObjectImmediate(rig.GetChild(i).gameObject);

            Debug.Log("[POIEditor] Cleared POIEditorRig children.");
        }

        private Transform GetExistingRig()
        {
            var rigObject = GameObject.Find("POIEditorRig");
            return rigObject != null ? rigObject.transform : null;
        }

        private Transform GetOrCreateRig()
        {
            Transform existing = GetExistingRig();
            if (existing != null)
                return existing;

            var anchor = GameObject.Find("PlacementCorrectionAnchor");
            if (anchor == null)
                return null;

            var go = new GameObject("POIEditorRig");
            Undo.RegisterCreatedObjectUndo(go, "Create POIEditorRig");
            go.transform.SetParent(anchor.transform, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        private int GetRigChildCount()
        {
            Transform rig = GetExistingRig();
            return rig != null ? rig.childCount : 0;
        }

        private void LoadAndPopulateRig()
        {
            int movedCount = 0;
            if (_config != null)
                IsRigInSyncWithConfig(out movedCount);
            bool hasUnsavedEdits = _config != null && _hasUnsavedChanges;

            if (movedCount > 0 || hasUnsavedEdits)
            {
                var answer = EditorDecision.Ask(BuildReloadQuestion(movedCount, hasUnsavedEdits));
                if (answer == DecisionAnswer.Confirm)
                    SaveAllToJson();
                else if (answer != DecisionAnswer.Alternative)
                    return;
            }

            PopulateRig();
        }

        internal static DecisionRequest BuildReloadQuestion(int movedCount, bool hasUnsavedEdits)
        {
            var lines = new List<string> { "Reloading replaces the config and every rig marker with what the saved data holds. It would drop:" };
            if (movedCount > 0) lines.Add($"- {movedCount} rig marker(s) moved since the last save");
            if (hasUnsavedEdits) lines.Add("- unsaved config edits");
            lines.Add("Save & Reload saves them first, so the reload keeps them. Discard & Reload drops them.");
            return new DecisionRequest
            {
                Id = ReloadQuestion,
                Title = "Reload the wall's data?",
                Message = string.Join("\n", lines),
                ConfirmLabel = "Save & Reload",
                AlternativeLabel = "Discard & Reload",
            };
        }

        private void ReconcileRigPlaces(ICollection<string> idsBefore)
        {
            var rig = GetExistingRig();
            if (rig == null || _config?.pois == null) return;
            bool rigShowedEveryPlace = idsBefore.All(id => rig.Find(id) != null);
            var ids = new HashSet<string>(_config.pois.Where(p => p != null).Select(p => p.id));
            for (int i = rig.childCount - 1; i >= 0; i--)
            {
                var child = rig.GetChild(i);
                if (!ids.Contains(child.name)) Undo.DestroyObjectImmediate(child.gameObject);
            }

            GameObject prefab = null;
            MarkerVisualSettings settings = null;
            foreach (var poi in _config.pois)
            {
                if (poi == null) continue;
                var shown = rig.Find(poi.id);
                if (shown != null)
                {
                    if (EditorApplication.isPlaying && POIPositionResolver.TryResolvePosition(poi, out Vector3 stored, logErrors: false))
                        shown.localPosition = stored;
                    continue;
                }
                if (!rigShowedEveryPlace || idsBefore.Contains(poi.id)) continue;
                if (!POIPositionResolver.TryResolvePosition(poi, out Vector3 localPos, logErrors: false)) continue;
                prefab ??= AssetDatabase.LoadAssetAtPath<GameObject>(_prefabPath);
                if (prefab == null) return;
                settings ??= PrepareRigVisuals();
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, rig);
                instance.name = poi.id;
                instance.transform.localPosition = localPos;
                instance.transform.localRotation = PoiRotationResolver.ToEulerQuaternion(poi.editor_rotation_x_deg, poi.editor_rotation_deg, poi.editor_rotation_z_deg);
                Undo.RegisterCreatedObjectUndo(instance, $"Restore marker for {poi.id}");
                ConfigureRigChild(poi, instance.transform, settings);
            }
        }

        private void PopulateRig()
        {
            if (!Directory.Exists(_wallDataFolder))
            {
                Debug.LogError($"[POIEditor] Wall data folder not found at {_wallDataFolder}");
                return;
            }

            LoadConfig();

            if (_config == null || _config.pois == null)
            {
                Debug.LogWarning("[POIEditor] No config loaded.");
                return;
            }

            var rig = GetOrCreateRig();
            if (rig == null)
            {
                Debug.LogError("[POIEditor] Cannot find or create POIEditorRig. Assign a correction anchor.");
                return;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(_prefabPath);
            if (prefab == null)
            {
                Debug.LogError($"[POIEditor] Prefab not found at {_prefabPath}");
                return;
            }

            for (int i = rig.childCount - 1; i >= 0; i--)
                Undo.DestroyObjectImmediate(rig.GetChild(i).gameObject);

            var settings = PrepareRigVisuals();

            foreach (var poi in _config.pois)
            {
                if (!POIPositionResolver.TryResolvePosition(poi, out Vector3 localPos))
                {
                    Debug.LogWarning($"[POIEditor] Skipping POI '{EditorNames.Poi(_config.pois, poi)}' (rig object '{poi.id}') - position could not be resolved.");
                    continue;
                }

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, rig);
                instance.name = poi.id;
                instance.transform.localPosition = localPos;
                instance.transform.localRotation = PoiRotationResolver.ToEulerQuaternion(poi.editor_rotation_x_deg, poi.editor_rotation_deg, poi.editor_rotation_z_deg);

                Undo.RegisterCreatedObjectUndo(instance, $"Populate marker for {poi.id}");

                ConfigureRigChild(poi, instance.transform, settings);
            }

            SelectRigObjects();
            Debug.Log($"[POIEditor] Populated {rig.childCount} markers under POIEditorRig.");
        }

        private void CapturePositions(bool silentWhenRigMissing = false)
        {
            if (_config == null || _config.pois == null)
            {
                Debug.LogWarning("[POIEditor] No config loaded.");
                return;
            }

            Transform rig = GetExistingRig();
            if (rig == null || rig.childCount == 0)
            {
                if (!silentWhenRigMissing)
                    Debug.LogWarning("[POIEditor] No POIEditorRig with children found. Populate first.");
                return;
            }

            int captured = 0;
            int skipped = 0;
            var sceneObjects = new Dictionary<string, Transform>();

            for (int i = 0; i < rig.childCount; i++)
            {
                var child = rig.GetChild(i);
                sceneObjects[child.name] = child;
            }

            foreach (var poi in _config.pois)
            {
                if (!sceneObjects.TryGetValue(poi.id, out var markerTransform))
                {
                    skipped++;
                    continue;
                }

                Vector3 localPos = markerTransform.localPosition;

                poi.position = new PositionData
                {
                    x = localPos.x,
                    y = localPos.y,
                    z = localPos.z
                };

                if (_config.orientation_settings?.edit_mode_preview_enabled != true && !poi.position_verified)
                {
                    Vector3 euler = markerTransform.localRotation.eulerAngles;
                    poi.editor_rotation_x_deg = PoiRotationResolver.NormalizeAngleDeg(euler.x);
                    poi.editor_rotation_deg = PoiRotationResolver.NormalizeAngleDeg(euler.y);
                    poi.editor_rotation_z_deg = PoiRotationResolver.NormalizeAngleDeg(euler.z);
                }

                captured++;
            }

            _hasUnsavedChanges = true;
            Debug.Log($"[POIEditor] {captured} positions synced (skipped {skipped} missing scene objects).");
            Repaint();
        }

        private bool _orientationPreviewWasActive;

        private void HandleOrientationPreviewSceneGui(SceneView sceneView)
        {
            bool active = _config?.orientation_settings?.edit_mode_preview_enabled == true;
            if (!active)
            {
                if (_orientationPreviewWasActive)
                    RestoreRigRotationsFromConfig();
                _orientationPreviewWasActive = false;
                return;
            }

            if (sceneView == null || sceneView.camera == null) return;
            ApplyOrientationPreview(sceneView.camera);
            _orientationPreviewWasActive = true;
            sceneView.Repaint();
        }

        internal void ApplyOrientationPreview(Camera previewCamera)
        {
            Transform rig = GetExistingRig();
            if (rig == null || _config?.pois == null || previewCamera == null) return;

            var settings = _config.orientation_settings ?? new OrientationSettings();
            Vector3 screenUp = MarkerOrientationResolver.ScreenUpWorld(previewCamera);
            Vector3 upReference = MarkerOrientationResolver.ResolveUpReference(settings, rig);
            Quaternion parentRotation = rig.rotation;

            var levels = new MarkerHierarchyResolver(_config.hierarchy_levels);
            foreach (var poi in _config.pois)
            {
                var child = rig.Find(poi.id);
                if (child == null) continue;

                string facingModeOverride = levels.ResolveFacingModeOverride(poi.hierarchy_level_key);
                Quaternion authored = PoiRotationResolver.ToEulerQuaternion(poi.editor_rotation_x_deg, poi.editor_rotation_deg, poi.editor_rotation_z_deg);

                var result = MarkerOrientationResolver.ResolveRootRotation(
                    settings, facingModeOverride, child.position, previewCamera.transform.position, previewCamera.transform.forward,
                    screenUp, upReference, parentRotation, authored);

                if (result.Resolved)
                    child.rotation = result.Rotation;

                TickPreviewChildren(child, settings, screenUp, upReference);
            }
        }

        private static void TickPreviewChildren(Transform marker, OrientationSettings settings, Vector3 screenUp, Vector3 upReference)
        {
            foreach (var childOrientation in marker.GetComponentsInChildren<MarkerChildOrientation>(true))
            {
                string mode = childOrientation.gameObject.name == "Label" ? settings.label_vertical_alignment_mode
                    : childOrientation.gameObject.name == "Badge" ? settings.badge_vertical_alignment_mode
                    : "inherit";
                childOrientation.Configure(mode);
                childOrientation.Tick(marker.rotation, screenUp, upReference);
            }
        }

        internal void RestoreRigRotationsFromConfig()
        {
            Transform rig = GetExistingRig();
            if (rig == null || _config?.pois == null) return;

            foreach (var poi in _config.pois)
            {
                var child = rig.Find(poi.id);
                if (child == null) continue;
                child.localRotation = PoiRotationResolver.ToEulerQuaternion(poi.editor_rotation_x_deg, poi.editor_rotation_deg, poi.editor_rotation_z_deg);

                TickPreviewChildren(child, new OrientationSettings(), Vector3.up, Vector3.up);
            }
        }

        private void SelectRigObjects()
        {
            Transform rig = GetExistingRig();
            if (rig == null || rig.childCount == 0)
                return;

            var gos = new List<GameObject>();
            for (int i = 0; i < rig.childCount; i++)
                gos.Add(rig.GetChild(i).gameObject);

            Selection.objects = gos.ToArray();
        }

    }
}