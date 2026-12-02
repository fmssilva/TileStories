using System;
using UnityEditor;
using UnityEngine;

namespace TileStories.Editor
{
    // The POI Editor toolbar's chip shown while an unattended session is on.
    // "Unattended: questions answer Cancel", its source, and End for a named session.
    // So the developer is never surprised by an Editor that asks nothing. A test run alone shows no chip (EditorAutomation.ShowsChip).
    internal static class EditorAutomationChip
    {
        public const string Text = "Unattended: questions answer Cancel";

        // Test seams: told the chip's rect and the End button's rect as they are painted
        internal static Action<Rect> DrawnProbe;
        internal static Action<Rect> EndRectProbe;

        // Draw the chip when a person-facing source is on (call at the top of the window's OnGUI)
        public static void Draw()
        {
            if (!EditorAutomation.ShowsChip) return;
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                GUILayout.Label(Text + "  (" + string.Join(", ", EditorAutomation.ActiveSources) + ")", EditorStyles.boldLabel);
                if (Event.current.type == EventType.Repaint) DrawnProbe?.Invoke(GUIUtility.GUIToScreenRect(GUILayoutUtility.GetLastRect()));
                GUILayout.FlexibleSpace();
                // - only a named session can be ended from here; batch mode and the variable belong to whoever started Unity
                if (EditorAutomation.BegunBy != "")
                {
                    if (GUILayout.Button("End", GUILayout.Width(60f)))
                        EditorAutomation.End();
                    if (Event.current.type == EventType.Repaint) EndRectProbe?.Invoke(GUIUtility.GUIToScreenRect(GUILayoutUtility.GetLastRect()));
                }
            }
        }
    }
}
