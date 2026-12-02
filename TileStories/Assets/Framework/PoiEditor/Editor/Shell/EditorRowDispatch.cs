using System;
using System.Linq;
using UnityEditor;

namespace TileStories.Editor
{
    // Draws a part with no hand drawer from its rows in the index.
    //   - A LAB row is skipped. An [EditorRow] drawer draws its row. A row bound by `field`, a reference and a passive line go to
    //     their family drawer (EditorRowDrawers). A group is a plain foldout over its nested rows; one named like its part is
    //     drawn flat. A row named like its part stands under the part's title: its name is not drawn again.
    //   - A row is live when it is bound, or it is a reference or a passive line whose block is built. Any other row (status later,
    //     not bound yet, a family not built) is one dimmed line with its block.
    //   - A part with a cell row says once which cell its edits land in, until the scope bar shows it.
    // The shell names no row and no part: a row's own behaviour lives on its [EditorRow] drawer.
    public static class EditorRowDispatch
    {
        // Whether a row is bound to its storage: a `field` in the index, or an [EditorRow] drawer
        public static bool IsBound(EditorIndex.Row row) => IsBound(row, id => EditorRowRegistry.Drawers.ContainsKey(id));

        // The same over the given [EditorRow] ids (a test's, or the shown rule's)
        public static bool IsBound(EditorIndex.Row row, Func<string, bool> hasRowDrawer) => !string.IsNullOrEmpty(row.Field) || hasRowDrawer(row.Id);

        // Whether a row draws live (a group: any of its rows)
        public static bool IsLive(EditorIndex index, EditorIndex.Node node, EditorIndex.Row row) =>
            IsLive(index, node, row, id => EditorRowRegistry.Drawers.ContainsKey(id));

        public static bool IsLive(EditorIndex index, EditorIndex.Node node, EditorIndex.Row row, Func<string, bool> hasRowDrawer)
        {
            if (row.Flag == EditorIndex.FlagLab) return false;
            if (row.Kind == EditorIndex.KindGroup) return row.Rows.Any(r => IsLive(index, node, r, hasRowDrawer));
            if (IsBound(row, hasRowDrawer)) return true;
            return (row.Kind == EditorIndex.KindRef || row.Kind == EditorIndex.KindPassive)
                && (row.Status == EditorIndex.StatusDecided || row.Status == EditorIndex.StatusUnityOnly)
                && index.BuiltBlocks.Contains(node.BlockOf(row));
        }

        // Whether a part has a row to draw live: the outline then draws it from its rows
        public static bool HasLiveRow(EditorIndex index, EditorIndex.Node node, string partId) =>
            HasLiveRow(index, node, partId, id => EditorRowRegistry.Drawers.ContainsKey(id));

        public static bool HasLiveRow(EditorIndex index, EditorIndex.Node node, string partId, Func<string, bool> hasRowDrawer) =>
            node.RowsOf(partId).Any(r => IsLive(index, node, r, hasRowDrawer));

        // The part's rows, inside its foldout
        public static void DrawRows(EditorPartContext ctx, EditorIndex index, EditorIndex.Node node, EditorIndex.Part part)
        {
            var cell = EditorIndex.AllRows(node.RowsOf(part.Id)).FirstOrDefault(r => r.HasCell && IsLive(index, node, r));
            if (cell != null)
                EditorGUILayout.LabelField(ScopeLine(ctx, cell), EditorStyles.wordWrappedMiniLabel);
            foreach (var row in node.RowsOf(part.Id)) DrawRow(ctx, index, node, part, row);
        }

        // "Design cells edit Premium · Light": where a cell row's edit lands
        public static string ScopeLine(EditorPartContext ctx, EditorIndex.Row cellRow) =>
            (cellRow.Cell == EditorIndex.CellStyleMode ? "Design cells edit " : "Cells edit ")
            + EditorRowDrawers.ScopeName(EditorRowDrawers.CellField(cellRow), ctx.Scope);

        private static void DrawRow(EditorPartContext ctx, EditorIndex index, EditorIndex.Node node, EditorIndex.Part part, EditorIndex.Row row)
        {
            if (row.Flag == EditorIndex.FlagLab) return;
            if (!IsLive(index, node, row))
            {
                EditorRowDrawers.Planned(row, PlannedLine(node, row));
                return;
            }
            if (row.Kind == EditorIndex.KindGroup)
            {
                if (row.Name == part.Name)
                {
                    foreach (var inner in row.Rows) DrawRow(ctx, index, node, part, inner);
                    return;
                }
                if (!ctx.Foldout(row.Id, row.Name)) return;
                using (new EditorGUI.IndentLevelScope())
                    foreach (var inner in row.Rows) DrawRow(ctx, index, node, part, inner);
                return;
            }
            // - the part's title already names this row
            string flatBefore = EditorRowDrawers.FlatRowId;
            EditorRowDrawers.FlatRowId = row.Name == part.Name ? row.Id : null;
            try { DrawLiveRow(ctx, row); }
            finally { EditorRowDrawers.FlatRowId = flatBefore; }
        }

        private static void DrawLiveRow(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (EditorRowRegistry.Drawers.TryGetValue(row.Id, out var draw))
            {
                draw(ctx, row);
                return;
            }
            if (!string.IsNullOrEmpty(row.Field))
            {
                var field = ctx.Field(row.Field);
                // - a wall whose document lacks the field's holder: nothing to edit
                if (field == null) EditorRowDrawers.Planned(row, row.Name + "  --  not on this wall");
                else EditorRowDrawers.Value(ctx, row, field);
                return;
            }
            if (row.Kind == EditorIndex.KindRef) EditorRowDrawers.Reference(ctx, row);
            else EditorRowDrawers.Passive(row);
        }

        // "Formats · the tablet layout  --  planned, M15"
        public static string PlannedLine(EditorIndex.Node node, EditorIndex.Row row)
        {
            string block = node.BlockOf(row);
            return row.Name + "  --  " + (row.Status == EditorIndex.StatusUnityOnly ? "in Unity" : "planned") + (string.IsNullOrEmpty(block) ? "" : ", " + block);
        }
    }
}
