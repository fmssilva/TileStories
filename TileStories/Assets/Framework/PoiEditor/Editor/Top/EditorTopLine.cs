using System;
using UnityEditor;
using UnityEngine;

namespace TileStories.Editor
{
    // The top line of folds under Edit as: Phone preview, Editor preferences, DEV.
    // Each folded by default and remembered on this computer (EditorPrefs).
    public static class EditorTopLine
    {
        public const string PreviewPart = "tools:preview", PrefsPart = "tools:prefs", DevPart = "tools:chrome";
        public const string ProbePrefix = "top:";
        private const string KeyPrefix = "TileStories.Top.";
        private const float FoldGap = 18f, ArrowRoom = 2f;

        public static readonly (string Part, string Node, string Name)[] Folds =
        {
            (PreviewPart, "tools.the-preview-bar", "Phone preview"),
            (PrefsPart, "tools.editor-preferences", "Editor preferences"),
            (DevPart, "tools.unity-s-developer-chrome", "DEV"),
        };

        private static readonly Color RuleColour = new Color(0.5f, 0.5f, 0.5f, 0.35f);
        private static GUIStyle _fold, _heading;
        private static GUIStyle HeadingStyle => _heading ??= new GUIStyle(EditorStyles.boldLabel);
        private static GUIStyle FoldStyle => _fold ??= new GUIStyle(EditorStyles.foldout) { fontStyle = FontStyle.Bold };

        public static bool IsOpen(string part) => EditorPrefs.GetBool(KeyPrefix + part, false);

        public static void SetOpen(string part, bool open)
        {
            if (open) EditorPrefs.SetBool(KeyPrefix + part, true);
            else EditorPrefs.DeleteKey(KeyPrefix + part);
        }

        public static void Draw(Func<string, bool> drawPart)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(4f);
                foreach (var fold in Folds)
                {
                    var node = EditorIndex.Shared.Find(fold.Node).Node;
                    var content = new GUIContent(fold.Name, node?.Sub ?? "");
                    float width = FoldStyle.CalcSize(content).x + ArrowRoom;
                    Rect r = GUILayoutUtility.GetRect(content, FoldStyle, GUILayout.Width(width), GUILayout.ExpandWidth(false));
                    bool open = IsOpen(fold.Part);
                    bool now = EditorGUI.Foldout(r, open, content, true, FoldStyle);
                    if (Event.current.type == EventType.Repaint) POIEditorToolWindow.TableCellRectProbe?.Invoke(ProbePrefix + fold.Part, 0, r);
                    if (now != open) SetOpen(fold.Part, now);
                    GUILayout.Space(FoldGap);
                }
                GUILayout.FlexibleSpace();
            }
            foreach (var fold in Folds)
            {
                if (!IsOpen(fold.Part)) continue;
                EditorGUI.DrawRect(EditorGUILayout.GetControlRect(false, 1f), RuleColour);
                using (new EditorGUI.IndentLevelScope())
                {
                    EditorGUILayout.LabelField(fold.Name, HeadingStyle);
                    drawPart(fold.Part);
                }
                EditorGUILayout.Space(2f);
            }
        }
    }
}
