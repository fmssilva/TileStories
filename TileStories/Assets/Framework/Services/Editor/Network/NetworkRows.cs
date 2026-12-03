using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor
{
    // App > 1.5 > Without a network's read-only row: one line per feature's form, from the composed registry (AppOfflineForms.Build:
    // each domain registers its own). "<name>   Offline: ... · Slow: ... · Mobile data: ... · shows on <screens>"; a form that
    // leaves every network out works the same, on the phone. Each line is cut with an ellipsis to the window; its tooltip holds it whole.
    public static class NetworkRows
    {
        // The screens by the names the Editor gives them (the Lab's NET_SCREENS)
        private static readonly Dictionary<string, string> Screens = new Dictionary<string, string>
        {
            ["main"] = "Main AR", ["explore"] = "Explore", ["card"] = "the card", ["you"] = "You", ["album"] = "the album",
            ["ask"] = "Ask", ["settings"] = "Settings", ["start"] = "Start",
        };

        [EditorRow("app.policy.without-a-network.each-feature")]
        private static void DrawEachFeature(EditorPartContext ctx, EditorIndex.Row row)
        {
            var lines = Lines();
            // - the row's name whole (its label column widened for this row only)
            float labelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = Mathf.Max(labelWidth, EditorStyles.label.CalcSize(new GUIContent(row.Name)).x + 8f);
            try { EditorRowDrawers.Passive(row, lines.Length + " features"); }
            finally { EditorGUIUtility.labelWidth = labelWidth; }
            // - one line per form: its name in one column (the longest name's width, at most 40 % of the line), then its networks and
            //   screens, each cut with an ellipsis
            float longest = lines.Length == 0 ? 0f : lines.Max(l => EditorStyles.label.CalcSize(new GUIContent(l.Name)).x) + 2f;
            using (new EditorGUI.IndentLevelScope())
                foreach (var (name, line) in lines)
                {
                    var rect = EditorGUI.IndentedRect(EditorGUILayout.GetControlRect());
                    float nameWidth = Mathf.Min(longest, rect.width * 0.4f);
                    var nameRect = new Rect(rect.x, rect.y, nameWidth, rect.height);
                    var lineRect = new Rect(rect.x + nameWidth + NameGap, rect.y, Mathf.Max(0f, rect.width - nameWidth - NameGap), rect.height);
                    int indent = EditorGUI.indentLevel;
                    EditorGUI.indentLevel = 0;
                    GUI.Label(nameRect, new GUIContent(POIEditorToolWindow.FitWithEllipsis(name, nameRect.width, EditorStyles.label), name), EditorStyles.label);
                    GUI.Label(lineRect, new GUIContent(POIEditorToolWindow.FitWithEllipsis(line, lineRect.width, EditorStyles.miniLabel), line), EditorStyles.miniLabel);
                    EditorGUI.indentLevel = indent;
                }
        }

        private const float NameGap = 10f;

        // One line per composed form, in the registry's order
        public static (string Name, string Line)[] Lines() => AppOfflineForms.Build().All.Select(f => (f.Name, Line(f))).ToArray();

        // A form's networks (Offline first: the one the visitor meets), then the screens it shows on
        public static string Line(OfflineForm form)
        {
            var parts = new List<string>();
            if (form.Offline != "") parts.Add("Offline: " + form.Offline);
            if (form.Slow != "") parts.Add("Slow: " + form.Slow);
            if (form.Mobile != "") parts.Add("Mobile data: " + form.Mobile);
            string forms = parts.Count > 0 ? string.Join(" · ", parts) : "Works the same, on the phone";
            return forms + " · shows on " + string.Join(", ", form.Screens.Select(s => Screens.TryGetValue(s, out string n) ? n : s));
        }
    }
}
