using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor
{
    // App > 1.5 > What plays at once > Unprompted things: the one manager's records, read only, in its order.
    // One line per composed record (AppUnprompted.Build: each owner registers its own; a block not built has none), in the manager's
    // order (safety, system notices, then one at a time), through UnpromptedRule.Row: "<name>   <class> · <pacing> · node <n> <node's
    // name>", its tooltip the record's (i) (its owner, how it waits). Each line is cut with an ellipsis to the window.
    public static class UnpromptedRows
    {
        [EditorRow("app.policy.what-plays-at-once.unprompted")]
        private static void DrawUnprompted(EditorPartContext ctx, EditorIndex.Row row)
        {
            var lines = Lines();
            EditorRowDrawers.Passive(row, lines.Length + " things");
            float longest = lines.Length == 0 ? 0f : lines.Max(l => EditorStyles.label.CalcSize(new GUIContent(l.Name)).x) + 2f;
            using (new EditorGUI.IndentLevelScope())
                foreach (var (name, line, help) in lines)
                {
                    var rect = EditorGUI.IndentedRect(EditorGUILayout.GetControlRect());
                    float nameWidth = Mathf.Min(longest, rect.width * 0.45f);
                    var nameRect = new Rect(rect.x, rect.y, nameWidth, rect.height);
                    var lineRect = new Rect(rect.x + nameWidth + NameGap, rect.y, Mathf.Max(0f, rect.width - nameWidth - NameGap), rect.height);
                    int indent = EditorGUI.indentLevel;
                    EditorGUI.indentLevel = 0;
                    GUI.Label(nameRect, new GUIContent(POIEditorToolWindow.FitWithEllipsis(name, nameRect.width, EditorStyles.label), name + "\n" + help), EditorStyles.label);
                    GUI.Label(lineRect, new GUIContent(POIEditorToolWindow.FitWithEllipsis(line, lineRect.width, EditorStyles.miniLabel), help), EditorStyles.miniLabel);
                    EditorGUI.indentLevel = indent;
                }
        }

        private const float NameGap = 10f;

        // One line per composed record in the manager's order: its name, "<class> · <pacing> · node <n> <name>", its (i)
        public static (string Name, string Line, string Help)[] Lines() =>
            AppUnprompted.Build().InOrder.Select(d =>
            {
                var r = UnpromptedRule.Row(d);
                return (r.Name, r.Value + NodeName(d.Node), r.Help);
            }).ToArray();

        // " · node <n> <name>" from the index, the record naming its node by id (ED-13); the id alone when the index has no such node
        private static string NodeName(string id)
        {
            var node = EditorIndex.Shared.Find(id).Node;
            return " \u00b7 node " + (node != null ? node.Number + " " + node.Name : id);
        }
    }
}
