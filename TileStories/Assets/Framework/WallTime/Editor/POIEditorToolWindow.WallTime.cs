using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // Places > 3.1.4 The wall's time (EditorIndex part wall:time; rows the-axes, the-stops, highlights): the first POI Editor part born in
    // its own domain's Editor folder. It shows the wall's time.json as the outline's rows -- each axis with its home and its stops in
    // order (date and name), and its highlights -- read only: the node's editable rows (an axis's Home, a stop's fields, + Add a
    // highlight, the day, the sounds, the rules, the loupe) are built with its block (M4-M7), on WallTimeDefinition and TimeValidator.
    public partial class POIEditorToolWindow
    {
        [SerializeField] private bool _showWallTime;
        private readonly Dictionary<string, bool> _wallTimeAxisFoldouts = new Dictionary<string, bool>();
        private WallTimeDefinition _wallTime;
        private string _wallTimePath;
        private System.DateTime _wallTimeStamp;

        [EditorPart("wall:time")]
        private void DrawWallTimePart() =>
            _showWallTime = DrawFramedFoldout(ref _showWallTime, DrawWallTimeSection, "The wall's time", FoldoutDefaultColor);

        private void DrawWallTimeSection()
        {
            var time = WallTimeOfThisWall();
            if (time == null || time.axes.Count == 0)
            {
                EditorGUILayout.HelpBox("This wall has no time.json: no axes, so no time control and no time chip.", MessageType.Info);
                return;
            }
            EditorGUILayout.HelpBox("Read only for now: the wall's time is edited in its data file (time.json), then the wall is opened again. "
                + "These rows become editable here with the node's block.", MessageType.None);
            foreach (var axis in time.axes)
            {
                _wallTimeAxisFoldouts.TryGetValue(axis.id, out bool open);
                string title = WallTimeWord(axis.name) + "  (" + axis.stops.Count + " stops, home " + StopLabel(axis, axis.home) + ")";
                open = EditorGUILayout.Foldout(open, title, true);
                _wallTimeAxisFoldouts[axis.id] = open;
                if (!open) continue;
                using (new EditorGUI.IndentLevelScope())
                {
                    foreach (var stop in axis.stops)
                        EditorGUILayout.LabelField(stop.id == axis.home ? "Home" : " ", StopLabel(axis, stop.id));
                    foreach (var highlight in axis.highlights)
                        EditorGUILayout.LabelField("Highlight", WallTimeWord(highlight.name) + "  (" + string.Join(" - ", highlight.span) + ")");
                }
            }
        }

        // The wall's time.json beside its other data files, read again only when the file changes
        private WallTimeDefinition WallTimeOfThisWall()
        {
            string path = Path.Combine(_wallDataFolder ?? "", WallTimeHost.TimeFileName);
            if (!File.Exists(path)) return null;
            var stamp = File.GetLastWriteTimeUtc(path);
            if (_wallTime == null || path != _wallTimePath || stamp != _wallTimeStamp)
            {
                _wallTime = JsonUtility.FromJson<WallTimeDefinition>(File.ReadAllText(path)) ?? new WallTimeDefinition();
                _wallTimePath = path;
                _wallTimeStamp = stamp;
            }
            return _wallTime;
        }

        // "date  name" of a stop, by id
        private string StopLabel(TimeAxisDefinition axis, string stopId)
        {
            var stop = axis.stops.FirstOrDefault(s => s.id == stopId);
            if (stop == null) return stopId;
            return (string.IsNullOrEmpty(stop.date) ? "" : stop.date + "  ") + WallTimeWord(stop.name);
        }

        // A name in the wall's first language (the scope bar picks the language in M2)
        private string WallTimeWord(List<ScopeCell> cells)
        {
            string lang = CardLanguageRule.Fallback(_config?.card_settings?.languages) ?? "en";
            var cell = cells?.FirstOrDefault(c => c.key == lang) ?? cells?.FirstOrDefault();
            return cell?.value ?? "";
        }
    }
}
