using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace TileStories.Editor
{
    // Draws a part with no hand drawer from its rows in the index.
    //   - A LAB row is skipped. An [EditorRow] drawer draws its row. A row bound by `field`, a reference and a passive line go to
    //     their family drawer (EditorRowDrawers). A group is a plain foldout over its nested rows; one named like its part is
    //     drawn flat. A row named like its part stands under the part's title: its name is not drawn again.
    //   - A row is live when it is bound, or it is a reference or a passive line whose block is built. Any other row (status later,
    //     not bound yet, a family not built) is one dimmed line with its block (a group: its rows' block when they share one).
    //   - A row bound with a `*` step is a row of each item of a list: the part's item rows of one list are drawn inside that
    //     list's accordion (EditorRowDrawers.List), once, where the list's own row or its first item row stands.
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
            if (row.Kind == EditorIndex.KindGroup) return hasRowDrawer(row.Id) || row.Rows.Any(r => IsLive(index, node, r, hasRowDrawer));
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
            var lists = new Dictionary<string, List<EditorIndex.Row>>();
            foreach (var row in EditorIndex.AllRows(node.RowsOf(part.Id)))
                if (WallDocumentAccess.IsItemField(row.Field) && IsLive(index, node, row))
                {
                    string list = WallDocumentAccess.SplitItemField(row.Field).List;
                    if (!lists.TryGetValue(list, out var itemRows)) lists[list] = itemRows = new List<EditorIndex.Row>();
                    itemRows.Add(row);
                }
            var pass = new Pass { Index = index, Node = node, Part = part, Lists = lists };
            foreach (var row in node.RowsOf(part.Id)) DrawRow(ctx, pass, row);
        }

        // One part's drawing: its item rows by list, and the lists drawn so far
        private sealed class Pass
        {
            public EditorIndex Index;
            public EditorIndex.Node Node;
            public EditorIndex.Part Part;
            public Dictionary<string, List<EditorIndex.Row>> Lists;
            public readonly HashSet<string> Drawn = new HashSet<string>();
        }

        // Whether a row is drawn inside a list's accordion: an item row, or a group of nothing else
        private static bool IsOfItems(EditorIndex.Row row) =>
            row.Kind == EditorIndex.KindGroup ? row.Rows.Count > 0 && row.Rows.All(IsOfItems) : WallDocumentAccess.IsItemField(row.Field);

        // The list an item row (or a group of item rows) belongs to
        private static string ListOf(EditorIndex.Row row) =>
            row.Kind == EditorIndex.KindGroup ? ListOf(row.Rows[0]) : WallDocumentAccess.SplitItemField(row.Field).List;

        // A list's accordion, once per part
        private static void DrawList(EditorPartContext ctx, Pass pass, string list, EditorIndex.Row listRow)
        {
            if (!pass.Drawn.Add(list)) return;
            var field = ctx.Field(list);
            pass.Lists.TryGetValue(list, out var itemRows);
            if (field == null) EditorRowDrawers.Planned(listRow ?? itemRows[0], (listRow ?? itemRows[0]).Name + "  --  not on this wall");
            else EditorRowDrawers.List(ctx, listRow, list, field, itemRows ?? new List<EditorIndex.Row>());
        }

        private static void DrawRow(EditorPartContext ctx, Pass pass, EditorIndex.Row row)
        {
            var (index, node, part) = (pass.Index, pass.Node, pass.Part);
            if (row.Flag == EditorIndex.FlagLab) return;
            if (!IsLive(index, node, row))
            {
                EditorRowDrawers.Planned(row, PlannedLine(node, row));
                return;
            }
            // - a list's own row (the list is its accordion), or the first of its item rows
            if (row.Kind == EditorIndex.KindList && !string.IsNullOrEmpty(row.Field))
            {
                DrawList(ctx, pass, row.Field, row);
                return;
            }
            if (IsOfItems(row))
            {
                DrawList(ctx, pass, ListOf(row), null);
                return;
            }
            // - a group with its own drawer draws itself (a foldout whose rows the index lists after it: On tap's Compose)
            if (row.Kind == EditorIndex.KindGroup && !EditorRowRegistry.Drawers.ContainsKey(row.Id))
            {
                if (row.Name == part.Name)
                {
                    foreach (var inner in row.Rows) DrawRow(ctx, pass, inner);
                    return;
                }
                if (!ctx.Foldout(row.Id, row.Name)) return;
                using (new EditorGUI.IndentLevelScope())
                    foreach (var inner in row.Rows) DrawRow(ctx, pass, inner);
                return;
            }
            // - the part's title already names this row
            string flatBefore = EditorRowDrawers.FlatRowId;
            EditorRowDrawers.FlatRowId = row.Name == part.Name ? row.Id : null;
            try { DrawLiveRow(ctx, row); }
            finally { EditorRowDrawers.FlatRowId = flatBefore; }
        }

        // One plain row inside a hand drawer's own list (a group drawn by an [EditorRow]): live by its binding, else its dimmed line
        public static void DrawOne(EditorPartContext ctx, EditorIndex index, EditorIndex.Node node, EditorIndex.Row row)
        {
            if (row.Flag == EditorIndex.FlagLab) return;
            if (IsLive(index, node, row)) DrawLiveRow(ctx, row);
            else EditorRowDrawers.Planned(row, PlannedLine(node, row));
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
            if (row.Kind == EditorIndex.KindRef) EditorRowDrawers.Reference(ctx, row, ShownValue(ctx, row));
            else EditorRowDrawers.Passive(row);
        }

        // The value a reference prints: its `shows` when it is Unity's form (<family>:<key path>) and resolves to a text, by the name
        // the row bound to that field gives the option ("On Wi-Fi only"), else the value's own name
        public static string ShownValue(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (string.IsNullOrEmpty(row.Shows) || row.Shows.StartsWith("D.", StringComparison.Ordinal) || !row.Shows.Contains(":")) return null;
            if (!(ctx.Field(row.Shows)?.Get() is string value) || value == "") return null;
            var option = EditorIndex.Shared.AllNodes().SelectMany(n => EditorIndex.AllRows(n.Rows))
                .Where(r => r.Field == row.Shows).SelectMany(r => r.Options).FirstOrDefault(o => o.Key == value);
            return option != null ? option.Name : EditorRowDrawers.NameOf(value);
        }

        // The block a dimmed line names: the row's; a group's is its rows' when they all share one
        private static string PlannedBlock(EditorIndex.Node node, EditorIndex.Row row)
        {
            if (row.Kind != EditorIndex.KindGroup || row.Rows.Count == 0) return node.BlockOf(row);
            var blocks = EditorIndex.AllRows(row.Rows).Where(r => r.Kind != EditorIndex.KindGroup).Select(node.BlockOf).Distinct().ToList();
            return blocks.Count == 1 ? blocks[0] : node.BlockOf(row);
        }

        // "Formats · the tablet layout  --  planned, M15"
        public static string PlannedLine(EditorIndex.Node node, EditorIndex.Row row)
        {
            string block = PlannedBlock(node, row);
            return row.Name + "  --  " + (row.Status == EditorIndex.StatusUnityOnly ? "in Unity" : "planned") + (string.IsNullOrEmpty(block) ? "" : ", " + block);
        }
    }
}
