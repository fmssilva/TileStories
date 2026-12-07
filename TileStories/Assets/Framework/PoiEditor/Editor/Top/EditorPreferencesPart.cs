using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace TileStories.Editor
{
    // 0.10 Editor preferences: the index's rows, live where Unity has the behaviour, else planned.
    // Names, help and options are the index rows'; each value is the Editor's own (EditorPrefs), never the wall's.
    public static class EditorPreferencesPart
    {
        public const string PartId = EditorTopLine.PrefsPart;
        public const string NodeId = "tools.editor-preferences";

        private static readonly Dictionary<string, (string Group, Func<string> Get, Action<EditorPartContext, string> Set)> Live =
            new Dictionary<string, (string, Func<string>, Action<EditorPartContext, string>)>
            {
                ["tools.the-scope-bar.filling-an-empty-field"] = ("fill", () => ScopeBarPrefs.Fill, (ctx, v) => ScopeBarPrefs.Fill = v),
                ["tools.the-scope-bar.a-pick-in-the-phone-s-settings"] = ("settings", () => ScopeBarPrefs.Settings, ScopeBar.SettingsPicked),
                ["tools.editor-preferences.one-section-open-at-a-time"] = ("one-open", () => OutlineFolds.OneOpen ? "true" : "false",
                    (ctx, v) => OutlineFolds.OneOpen = v == "true"),
            };

        public static bool IsLive(string rowId) => Live.ContainsKey(rowId);

        [EditorPart("tools:prefs")]
        private static void Draw(EditorPartContext ctx)
        {
            var node = EditorIndex.Shared.Find(NodeId).Node;
            if (node == null) return;
            var flow = new ScopeBar.Flow();
            flow.Begin();
            var planned = new List<EditorIndex.Row>();
            foreach (var row in node.RowsOf(PartId))
            {
                if (!Live.TryGetValue(row.Id, out var pref))
                {
                    planned.Add(row);
                    continue;
                }
                string now = pref.Get();
                string picked = flow.Group(row.Name, row.Help,
                    row.Options.Select(o => new ScopeBar.Seg(pref.Group + "|" + o.Key, o.Name, o.Key == now, false)).ToList());
                if (picked != null)
                {
                    pref.Set(ctx, picked.Substring(pref.Group.Length + 1));
                    ctx.Repaint();
                }
            }
            flow.End();
            foreach (var row in planned)
                POIEditorToolWindow.DrawPlannedLine(row.Name + "  --  planned, " + node.BlockOf(row));
        }
    }
}
