// Editor window for POI marker placement + wall-level marker editing.
// Key behavior:
// - Config JSON is edited in-memory, then written explicitly by Save.
using UnityEditor;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow : EditorWindow
    {
        private const string DefaultWallDataFolder = EditorPaths.DefaultWallData;
        private const string DefaultPrefabPath = FrameworkPaths.MarkerPrefab;
        private const string DefaultIconLibraryPath = FrameworkPaths.MarkerIconLibrary;
        private const string DefaultFontLibraryPath = FrameworkPaths.MarkerFontLibrary;
        private const float SyncPositionTolerance = 0.001f;

        internal const string VerifiedPositionLockedMessage = "Those positions are already verified. If you want to change them, click the Verified button to enable editing.";

        private readonly Dictionary<string, Vector3> _lastVerifiedPositions = new();

        private Vector3 GetLastVerifiedPositionForPoi(POIData poi)
        {
            if (poi == null)
                return Vector3.zero;

            if (_lastVerifiedPositions.TryGetValue(poi.id, out var verifiedPosition))
                return verifiedPosition;

            if (poi.position != null)
                return new Vector3(poi.position.x, poi.position.y, poi.position.z);

            var rig = GetExistingRig();
            if (rig != null)
            {
                var child = rig.Find(poi.id);
                if (child != null)
                    return child.localPosition;
            }

            return Vector3.zero;
        }

        internal static bool ShouldBlockVerifiedPositionMove(POIData poi, Vector3 currentLocalPosition, out Vector3 correctedLocalPosition, out string message)
        {
            return ShouldBlockVerifiedPositionMove(poi, currentLocalPosition, null, out correctedLocalPosition, out message);
        }

        internal static bool ShouldBlockVerifiedPositionMove(POIData poi, Vector3 currentLocalPosition, Vector3? lastVerifiedLocalPosition, out Vector3 correctedLocalPosition, out string message)
        {
            correctedLocalPosition = currentLocalPosition;
            message = string.Empty;

            if (poi == null || !poi.position_verified)
                return false;

            Vector3 lockPosition = lastVerifiedLocalPosition ?? (poi.position != null
                ? new Vector3(poi.position.x, poi.position.y, poi.position.z)
                : currentLocalPosition);

            if (Vector3.Distance(currentLocalPosition, lockPosition) <= 0.0001f)
                return false;

            correctedLocalPosition = lockPosition;
            message = VerifiedPositionLockedMessage;
            return true;
        }

        private void HandleSceneGui(SceneView sceneView)
        {
            if (_config == null || _config.pois == null || Event.current == null)
                return;

            if (Event.current.type != EventType.MouseDrag && Event.current.type != EventType.MouseUp)
                return;

            bool gizmoGesture = MarkerEditDetector.IsGizmoEditGesture(
                Event.current.type == EventType.MouseDrag, GUIUtility.hotControl, Tools.viewToolActive, Tools.current);

            HandleSelectedMarkerEdit(revealOnEdit: true, gizmoGesture);
        }

        private void OnInspectorUpdate()
        {
            RepaintLiveReadoutsWhilePlaying();
            if (_config == null || _config.pois == null)
                return;

            HandleSelectedMarkerEdit(revealOnEdit: false, gizmoGesture: false);
        }

        internal static bool SyncPoiRotationFromScene(POIData poi, Vector3 euler)
        {
            if (poi == null)
                return false;

            Quaternion stored = PoiRotationResolver.ToEulerQuaternion(poi.editor_rotation_x_deg, poi.editor_rotation_deg, poi.editor_rotation_z_deg);
            if (PoiRotationResolver.IsSameOrientation(Quaternion.Euler(euler), stored))
                return false;

            poi.editor_rotation_x_deg = PoiRotationResolver.NormalizeAngleDeg(euler.x);
            poi.editor_rotation_deg = PoiRotationResolver.NormalizeAngleDeg(euler.y);
            poi.editor_rotation_z_deg = PoiRotationResolver.NormalizeAngleDeg(euler.z);
            return true;
        }

        [EditorQuestion] internal const string PlayGateQuestion = "play-gate";
        [EditorQuestion] internal const string BuildGateQuestion = "build-gate";

        internal static bool PromptBeforePlayOrBuild(bool isBuild) =>
            PromptBeforePlayOrBuild(isBuild, FindOpenEditorWithConfig());

        internal static bool PromptBeforePlayOrBuild(bool isBuild, POIEditorToolWindow tool)
        {
            int markerCount = GetRigChildCountStatic();
            if (markerCount == 0)
                return true;

            bool canSave = tool != null && tool._config != null;
            int movedCount = 0;
            if (canSave)
                tool.IsRigInSyncWithConfig(out movedCount);
            bool hasUnsavedEdits = canSave && tool._hasUnsavedChanges;

            var answer = EditorDecision.Ask(BuildRigSafetyQuestion(markerCount, isBuild, canSave, movedCount, hasUnsavedEdits));
            if (answer == DecisionAnswer.Confirm)
            {
                ClearRigBeforePlayOrBuild(canSave && (movedCount > 0 || hasUnsavedEdits) ? tool : null);
                return true;
            }
            return answer == DecisionAnswer.Alternative;
        }

        internal static DecisionRequest BuildRigSafetyQuestion(int markerCount, bool isBuild, bool canSave,
            int movedCount, bool hasUnsavedEdits)
        {
            string run = isBuild ? "Build" : "Play";
            bool save = canSave && (movedCount > 0 || hasUnsavedEdits);

            var lines = new List<string>
            {
                isBuild
                    ? $"The scene still holds {markerCount} POI Editor stand-in marker(s). They exist only for editing and must not ship in a build."
                    : $"The scene still holds {markerCount} POI Editor stand-in marker(s). Play spawns its own markers from the config, so each of these would show twice."
            };
            if (save)
            {
                if (movedCount > 0) lines.Add($"- {movedCount} of them were moved since the last save.");
                if (hasUnsavedEdits) lines.Add("- The config has unsaved edits.");
                lines.Add($"Save, Clear & {run} saves everything to the wall's data files (what {run} reads), then removes the stand-ins.");
            }
            else if (canSave)
            {
                lines.Add($"Everything is already saved. Clear & {run} removes the stand-ins.");
            }
            else
            {
                lines.Add($"The POI Editor window is closed, so nothing can be saved from here: Clear & {run} removes the stand-ins, and a marker moved since the last save loses its new place. To keep it, press Cancel, open the POI Editor and press Save All to JSON.");
            }
            if (!isBuild)
                lines.Add("Play With Duplicates leaves the stand-ins in the scene, e.g. to compare them with the real markers.");

            return new DecisionRequest
            {
                Id = isBuild ? BuildGateQuestion : PlayGateQuestion,
                Title = "POI Editor stand-in markers in the scene",
                Message = string.Join("\n\n", lines),
                ConfirmLabel = (save ? "Save, Clear & " : "Clear & ") + run,
                AlternativeLabel = isBuild ? null : "Play With Duplicates",
            };
        }

        private static void ClearRigBeforePlayOrBuild(POIEditorToolWindow saveWith)
        {
            if (saveWith != null)
            {
                saveWith.SaveAllToJson();
            }

            var rig = GameObject.Find("POIEditorRig");
            if (rig != null)
            {
                for (int i = rig.transform.childCount - 1; i >= 0; i--)
                    Undo.DestroyObjectImmediate(rig.transform.GetChild(i).gameObject);
            }
            Debug.Log(saveWith != null
                ? "[POIEditorRigSafety] Saved and cleared the rig."
                : "[POIEditorRigSafety] Cleared the rig (nothing saved).");
        }

        private static POIEditorToolWindow FindOpenEditorWithConfig()
        {
            foreach (var window in Resources.FindObjectsOfTypeAll<POIEditorToolWindow>())
                if (window != null && window._config != null)
                    return window;
            return null;
        }

        internal static int GetRigChildCountStatic()
        {
            var rig = GameObject.Find("POIEditorRig");
            if (rig == null)
                return 0;

            if (rig.transform.parent == null || rig.transform.parent.name != "PlacementCorrectionAnchor")
                return 0;

            return rig.transform.childCount;
        }

        [SerializeField] private WallConfigData _config;
        [SerializeField] private GameObject _wallMesh;
        [SerializeField] private string _wallDataFolder = DefaultWallDataFolder;
        [SerializeField] private string _prefabPath = DefaultPrefabPath;
        [SerializeField] private Vector2 _scrollPos;

        internal const string NoWallLine = "No wall loaded: open DEV (above) and press Load & Populate Rig.";

        [SerializeField] private bool _showGlobalLabelsAndFonts = false;
        [SerializeField] private bool _showGlobalMarker = false;
        [SerializeField] private bool _showGlobalOrientation = false;
        [SerializeField] private bool _showGlobalBadge = false;
        [SerializeField] private bool _showGlobalOutline = false;
        [SerializeField] private bool _showGlobalHierarchy = false;
        [SerializeField] private bool _showGlobalEffects = false;
        [SerializeField] private bool _showGlobalLod = false;
        [SerializeField] private bool _showGlobalDisplacement = false;
        [SerializeField] private bool _showGlobalSearchFilter = false;

        [SerializeField] private bool _showPoiPosition = false;
        [SerializeField] private bool _showPoiMarkerStyle = false;
        [SerializeField] private bool _showPoiBadgeStyle = false;
        [SerializeField] private bool _showPoiOutline = false;
        [SerializeField] private bool _showPoiSearchKeywords = false;
        [SerializeField] private bool _showPoiMedia = false;
        [SerializeField] private bool _showPoiCardContent = false;

        [SerializeField] private bool _showCardContainer = false;
        [SerializeField] private bool _showCardSections = false;
        [SerializeField] private bool _showCardNavigation = false;
        [SerializeField] private bool _showCardMini = false;
        [SerializeField] private bool _showCardGuideButton = false;
        [SerializeField] private bool _showCardBlockLibrary = false;
        [SerializeField] private bool _showCardDockHeights = false;
        [SerializeField] private bool _showCardComponents = false;
        [SerializeField] private bool _showCardTexts = false;
        [SerializeField] private bool _showCardGlossary = false;
        [SerializeField] private bool _showCardDefaultMedia = false;

        [SerializeField] private SpriteKeyLibrary _defaultIconLibrary;
        [SerializeField] private SpriteKeyLibrary _wallIconLibrary;
        [SerializeField] private FontKeyLibrary _wallFontLibrary;
        [SerializeField] private bool _hasUnsavedChanges;

        private readonly Dictionary<string, bool> _poiFoldouts = new();
        private readonly DocumentHistory _history = new();
        private SortedDictionary<string, string> _savedTexts = new(System.StringComparer.Ordinal);
        private bool _isApplyingHistory;

        [MenuItem("TileStories/POI Editor #P")]
        private static void ShowWindow()
        {
            var w = GetWindow<POIEditorToolWindow>();
            w.titleContent = new GUIContent("POI Editor");
            w.Show();
        }

        private void OnEnable()
        {
            SceneView.duringSceneGui -= HandleSceneGui;
            SceneView.duringSceneGui += HandleSceneGui;
            SceneView.duringSceneGui -= HandleOrientationPreviewSceneGui;
            SceneView.duringSceneGui += HandleOrientationPreviewSceneGui;
            EnsureDefaultIconLibraryLoaded();
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= HandleSceneGui;
            SceneView.duringSceneGui -= HandleOrientationPreviewSceneGui;
        }

        private void OnGUI()
        {
            EndEditGestureIfFocusMoved();
            HandleUndoShortcuts();

            EditorAutomationChip.Draw();
            DrawPart("tools:editing");

            if (_config == null)
            {
                EditorTopLine.Draw(partId => DrawPart(partId));
                EditorGUILayout.HelpBox(NoWallLine, MessageType.Info);
                return;
            }

            DrawPart(ScopeBar.PartId);
            EditorTopLine.Draw(partId => DrawPart(partId));
            DrawPart("tools:nav");
            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
            DrawSelectedTab();
            EditorGUILayout.EndScrollView();
        }

        private static GUIStyle CreateFoldoutStyle(Color textColor)
        {
            var style = new GUIStyle(EditorStyles.foldout);
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = textColor;
            style.onNormal.textColor = textColor;
            return style;
        }

        private static GUIStyle CreateHeaderLabelStyle(Color textColor)
        {
            var style = new GUIStyle(EditorStyles.boldLabel);
            style.normal.textColor = textColor;
            return style;
        }

        private static bool DrawFramedFoldout(ref bool expanded, Action content, string title, Color titleColor, Action drawHeaderTrailing = null, bool rightAlignTrailing = false)
        {
            var boldStyle = CreateFoldoutStyle(titleColor);
            if (drawHeaderTrailing == null)
            {
                expanded = EditorGUILayout.Foldout(expanded, title, true, boldStyle);
            }
            else if (rightAlignTrailing)
            {
                float indent = EditorGUI.IndentedRect(new Rect(0f, 0f, 0f, 0f)).x;
                float rowWidth = EditorRowWidthForIndent(EditorGUIUtility.currentViewWidth, AddButtonRowRightMargin, indent);
                using (new EditorGUILayout.HorizontalScope(GUILayout.Width(indent + rowWidth)))
                {
                    float titleWidth = boldStyle.CalcSize(new GUIContent(title)).x + 20f;
                    Rect foldoutRect = GUILayoutUtility.GetRect(
                        new GUIContent(title), boldStyle, GUILayout.Width(titleWidth), GUILayout.ExpandWidth(false));
                    expanded = EditorGUI.Foldout(foldoutRect, expanded, title, true, boldStyle);
                    GUILayout.FlexibleSpace();
                    drawHeaderTrailing();
                }
            }
            else
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    float titleWidth = boldStyle.CalcSize(new GUIContent(title)).x + 20f;
                    Rect foldoutRect = GUILayoutUtility.GetRect(
                        new GUIContent(title), boldStyle, GUILayout.Width(titleWidth), GUILayout.ExpandWidth(false));
                    expanded = EditorGUI.Foldout(foldoutRect, expanded, title, true, boldStyle);
                    GUILayout.Space(40f);
                    drawHeaderTrailing();
                }
            }

            if (expanded)
            {
                using (new EditorGUI.IndentLevelScope())
                {
                    content?.Invoke();
                }
            }

            return expanded;
        }

        private static void DrawTabContentContainer(Action content, Color containerColor, string label = "", GUIStyle labelStyle = null)
        {
            using (new EditorGUI.IndentLevelScope())
            {
                Rect startRect;
                if (!string.IsNullOrEmpty(label))
                {
                    EditorGUILayout.LabelField(label, labelStyle ?? EditorStyles.boldLabel);
                    startRect = GUILayoutUtility.GetLastRect();
                }
                else
                {
                    startRect = EditorGUILayout.GetControlRect(false, 0f, GUILayout.ExpandWidth(true));
                }
                float startY = startRect.yMax;

                content?.Invoke();

                Rect endRect = GUILayoutUtility.GetLastRect();
                float height = Mathf.Max(0f, endRect.yMax - startY);

                EditorGUI.DrawRect(new Rect(startRect.x, startY, startRect.width, 2f), containerColor);
                EditorGUI.DrawRect(new Rect(startRect.x, startY, 3f, height), containerColor);
            }
        }

        [EditorPart("tools:chrome")]
        private void DrawDeveloperChromePart()
        {
            DrawTabContentContainer(() =>
            {
                DrawPathRow("Wall data folder", ref _wallDataFolder, null, out _, out _, out _);
                DrawPathRow("Marker prefab", ref _prefabPath, "prefab", out _, out _, out _);

                DrawEditorRow(out float meshRowWidth, out _);
                _wallMesh = (GameObject)EditorGUILayout.ObjectField("Wall mesh (reference)", _wallMesh, typeof(GameObject), true,
                    GUILayout.Width(meshRowWidth), GUILayout.ExpandWidth(false));
                EditorRowEnd();
            }, SceneConfigSectionColor, "Scene configuration");

            EditorGUILayout.Space(4f);

            DrawEditorRow(out float rigRowWidth, out _);
            {
                float rigShare = Mathf.Max(0f, (rigRowWidth - 4f) / 2f);
                if (GUILayout.Button("Load & Populate Rig", GUILayout.Height(26f), GUILayout.Width(rigShare), GUILayout.ExpandWidth(false)))
                    LoadAndPopulateRig();
                ReportTool("load-rig");

                bool hasRigChildren = GetRigChildCount() > 0;
                var previousColor = GUI.color;
                if (hasRigChildren)
                    GUI.color = new Color(0.95f, 0.55f, 0.25f);

                if (GUILayout.Button("Clear Rig", GUILayout.Height(26f), GUILayout.Width(rigShare), GUILayout.ExpandWidth(false)))
                    ClearRig();

                GUI.color = previousColor;
            }
            EditorRowEnd();
        }

        [EditorPart("tools:editing")]
        private void DrawEditingPart()
        {
            DrawEditorRow(out float saveRowWidth, out _);
            {
                float saveShare = Mathf.Max(0f, saveRowWidth - ToolButtonWidth * 2f - ToolGap * 4f);

                using (new EditorGUI.DisabledScope(!CanUndoConfigChange()))
                {
                    if (GUILayout.Button("Undo", GUILayout.Height(ToolHeight), GUILayout.Width(ToolButtonWidth)))
                        UndoConfigChange();
                }
                ReportTool("undo");

                using (new EditorGUI.DisabledScope(!CanRedoConfigChange()))
                {
                    if (GUILayout.Button("Redo", GUILayout.Height(ToolHeight), GUILayout.Width(ToolButtonWidth)))
                        RedoConfigChange();
                }
                ReportTool("redo");
                GUILayout.Space(ToolGap * 2f);

                var previousColor = GUI.color;
                if (_hasUnsavedChanges)
                    GUI.color = new Color(0.96f, 0.78f, 0.25f);
                if (GUILayout.Button("Save All to JSON", GUILayout.Height(ToolHeight), GUILayout.Width(saveShare), GUILayout.ExpandWidth(false)))
                    SaveAllToJson();
                GUI.color = previousColor;
                ReportTool("save");
            }
            EditorRowEnd();
        }

        private const float ToolButtonWidth = 85f, ToolGap = 4f, ToolHeight = 24f;

        private static void ReportTool(string key)
        {
            if (Event.current.type == EventType.Repaint) TableCellRectProbe?.Invoke("tools:" + key, 0, GUILayoutUtility.GetLastRect());
        }
    }
}
