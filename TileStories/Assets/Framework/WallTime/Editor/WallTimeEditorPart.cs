using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // Places > 3.1.4 The wall's time (part wall:time): the time record's read-only rows.
    // A static part drawer, the first.
    // Each axis with its home and its stops in order (date and name), and its highlights. The node's editable rows (an axis's Home,
    // a stop's fields, + Add a highlight, the day, the sounds, the rules, the loupe) are built with its block, on the same record
    // (the window's undo, Save and live push already carry it).
    public static class WallTimeEditorPart
    {
        public const string SectionTitle = "The wall's time";

        [EditorPart("wall:time")]
        public static void Draw(EditorPartContext ctx) => ctx.FramedFoldout(SectionTitle, () => DrawSection(ctx));

        private static void DrawSection(EditorPartContext ctx)
        {
            var time = ctx.Record(WallTimeRegistrations.Time);
            if (time.axes.Count == 0)
            {
                EditorGUILayout.HelpBox("This wall has no time.json: no axes, so no time control and no time chip.", MessageType.Info);
                return;
            }
            EditorGUILayout.HelpBox("Read only for now: the wall's time is edited in its data file (time.json), then the wall is opened again. "
                + "These rows become editable here with the node's block.", MessageType.None);
            string lang = ctx.Scope.Lang;
            foreach (var axis in time.axes)
            {
                if (!ctx.Foldout(axis.id, AxisTitle(axis, lang))) continue;
                using (new EditorGUI.IndentLevelScope())
                    foreach (var line in AxisLines(axis, lang))
                        EditorGUILayout.LabelField(line.Label, line.Value);
            }
        }

        // An axis's foldout title: its name, how many stops, its home
        public static string AxisTitle(TimeAxisDefinition axis, string lang) =>
            Word(axis.name, lang) + "  (" + axis.stops.Count + " stops, home " + StopLabel(axis, axis.home, lang) + ")";

        // An axis's rows: each stop ("Home" beside its home), then each highlight with its span
        public static List<(string Label, string Value)> AxisLines(TimeAxisDefinition axis, string lang)
        {
            var lines = new List<(string, string)>();
            foreach (var stop in axis.stops)
                lines.Add((stop.id == axis.home ? "Home" : " ", StopLabel(axis, stop.id, lang)));
            foreach (var highlight in axis.highlights)
                lines.Add(("Highlight", Word(highlight.name, lang) + "  (" + string.Join(" - ", highlight.span) + ")"));
            return lines;
        }

        // "date  name" of a stop, by id
        private static string StopLabel(TimeAxisDefinition axis, string stopId, string lang)
        {
            var stop = axis.stops.FirstOrDefault(s => s.id == stopId);
            if (stop == null) return stopId;
            return (string.IsNullOrEmpty(stop.date) ? "" : stop.date + "  ") + Word(stop.name, lang);
        }

        // A name in the scope's language, else its first cell
        private static string Word(List<ScopeCell> cells, string lang)
        {
            var cell = cells?.FirstOrDefault(c => c.key == lang) ?? cells?.FirstOrDefault();
            return cell?.value ?? "";
        }
    }
}
