using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    // The Editor's item-list row: an ordered list of actions over the registry.
    // The Editor's item-list row (index row kind itemList; the Lab's editor/world-rows.js wrTapList): every host's list over the action
    // registry. Each item is one line: On, the Action (the registry's choices for the list's kind; an unknown key stays as "x (missing)"),
    // its icon and its words over the action's own, move earlier / later, remove; then "+ Add <item>" and the warnings
    // (ItemListRule.Problems: an unknown action, one for another kind of list, more items than the cap). It warns, never locks. The
    // window's mutation scope makes each edit one Undo step and pushes it live.
    public partial class POIEditorToolWindow
    {
        private const float ItemListOnWidth = 18f;
        private const float ItemListMoveWidth = 22f;
        private const float ItemListTextWidth = 90f;

        // Draw one item list in place (the list is edited directly). inner: what an item holds, drawn under its line, indented (its
        // words, a sub-list: locality, a Media item's sub-buttons inside it)
        internal static void DrawItemListField(List<ItemRef> items, ItemListSpec spec, ActionRegistry registry, System.Action<ItemRef> inner = null)
        {
            if (items == null || spec == null || registry == null) return;
            var choices = registry.Choices(spec.Scope);
            int removeAt = -1;
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i] ?? (items[i] = new ItemRef());
                // - the section's indent paid once by the row (DrawEditorRow): a control drawn at an indent level slid its hit box off
                //   its glyph, so a real click on the On box missed it (DC-123)
                DrawEditorRow(out _, out _);
                item.on = EditorGUILayout.Toggle(item.on, GUILayout.Width(ItemListOnWidth));
                ReportTableCellRect(spec.Name + " on", i);
                var options = ReferencePopupOptions.Build(choices.Select(c => c.Key).ToList(), choices.Select(c => c.Name).ToList(), item.action, false);
                int picked = EditorGUILayout.Popup(options.SelectedIndex, options.Labels);
                if (picked != options.SelectedIndex) ItemListEdits.Pick(item, registry.Find(options.KeyAt(picked)));
                item.icon = EditorGUILayout.TextField(item.icon, GUILayout.Width(ItemListTextWidth));
                // - a host that draws the item's words under it (inner) shows them by name, never their key
                if (inner == null) item.word = EditorGUILayout.TextField(item.word, GUILayout.Width(ItemListTextWidth));
                using (new EditorGUI.DisabledScope(i == 0))
                    if (GUILayout.Button(new GUIContent("^", "Move earlier"), GUILayout.Width(ItemListMoveWidth))) ItemListEdits.Move(items, i, -1);
                using (new EditorGUI.DisabledScope(i == items.Count - 1))
                    if (GUILayout.Button(new GUIContent("v", "Move later"), GUILayout.Width(ItemListMoveWidth))) ItemListEdits.Move(items, i, 1);
                ReportTableCellRect(spec.Name + " later", i);
                if (DeleteButton.DrawLayout("Remove this " + spec.ItemWord)) removeAt = i;
                ReportTableCellRect(spec.Name + " remove", i);
                EditorRowEnd();
                if (inner != null)
                    using (new EditorGUI.IndentLevelScope())
                        inner(item);
            }
            // - after the list is drawn, inside the window's edit (an ExitGUI here left the remove out of the undo history: DC-123)
            if (removeAt >= 0) ItemListEdits.Remove(items, removeAt);
            DrawAddButtonRow("+ Add " + spec.ItemWord, () => ItemListEdits.Add(items, registry, spec), out _, out var addRect);
            // - a test's real click: "<list name> on|later|remove#<item>", "<list name> add#0" (TableCellRectProbe)
            ReportTableCellRect(spec.Name + " add", 0, addRect);
            foreach (var problem in ItemListRule.Problems(items, registry, spec))
                EditorGUILayout.HelpBox(problem.Line, MessageType.Warning);
        }
    }

    // The item list's edits, plain C# (ItemListFieldTests): each is one step of the author's list
    public static class ItemListEdits
    {
        // Pick another action for an item: its icon and words follow the action's (the author changes them after)
        public static void Pick(ItemRef item, ActionDef action)
        {
            if (item == null || action == null) return;
            item.action = action.Key;
            item.icon = action.Icon;
            item.word = action.Word;
        }

        // Move an item one place earlier (-1) or later (+1); nothing at the ends
        public static bool Move(List<ItemRef> items, int index, int by)
        {
            int to = index + by;
            if (items == null || index < 0 || index >= items.Count || to < 0 || to >= items.Count) return false;
            (items[index], items[to]) = (items[to], items[index]);
            return true;
        }

        // Remove one item
        public static bool Remove(List<ItemRef> items, int index)
        {
            if (items == null || index < 0 || index >= items.Count) return false;
            items.RemoveAt(index);
            return true;
        }

        // "+ Add": the first action that fits and is not in the list yet (ItemListRule.NewItem); false when none fits. Over the cap it
        // still adds: the list warns, never locks
        public static bool Add(List<ItemRef> items, ActionRegistry registry, ItemListSpec spec)
        {
            var item = ItemListRule.NewItem(items, registry, spec);
            if (item == null) return false;
            items.Add(item);
            return true;
        }
    }
}
