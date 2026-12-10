using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    // The family drawers of an index row: choice, switch, number, cell, reference, passive.
    // Each draws through the window's shared rows (POIEditorToolWindow.Draw*Field), its label and (i) the index's `name` and
    // `help`. Value draws a row bound by `field` from the field's type; an [EditorRow] drawer calls Choice, Cell or Passive with
    // its own value. A control writes only when the author picks or moves it: a stored value outside the options or the range is
    // shown, never normalised while drawing.
    //   - List draws a list of records as its accordion, each item's rows the index rows bound with `*` (EditorListSpec: the
    //     list's own header line, whether items are added and removed, and when one must stay).
    public static class EditorRowDrawers
    {
        public const string StyleOwnMark = " (style's own)";
        // The mark after a cell row's name while its cells differ; its tooltip lists the cells
        public const string VariesMark = "  (varies)";
        // The key of a design cell row's first choice: the style's own, which empties the cell
        public const string StyleOwnKey = "";
        // A test's probe: each cell row drawn with the Varies mark, on Repaint: (row id, the tooltip)
        internal static Action<string, string> VariesProbe;

        // A test's pick: asked (row, the key or number shown) on any event but Layout and Repaint; its answer is the control's
        // (null: none). A popup's menu cannot be clicked from a test; the write path after the pick is the real one.
        internal static Func<EditorIndex.Row, string, string> PickForTest;
        // A test's probe: each row drawn, on Repaint: (row id, family, label, help, the value shown)
        internal static Action<string, string, string, string, string> DrawnProbe;
        // The row drawn under a part's title that already names it (EditorRowDispatch sets it around that row): its name is not drawn again
        internal static string FlatRowId;

        // Whether a row stands under its part's own title: a read-only line, a reference and a list then draw no second name
        public static bool IsFlat(EditorIndex.Row row) => row != null && row.Id == FlatRowId;

        // "soft_by_role" -> "Soft By Role": an option's key as a name, when its owner gives none
        public static string NameOf(string key) =>
            string.IsNullOrEmpty(key) ? "" : CultureInfo.InvariantCulture.TextInfo.ToTitleCase(key.Replace('_', ' ').Replace('-', ' '));

        // A row's closed list: typed in the index, else its source's (the owner's provider), else empty
        public static IReadOnlyList<EditorIndex.Option> OptionsOf(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (row.Options.Count > 0) return row.Options;
            return EditorRowRegistry.Sources.TryGetValue(row.Source, out var provider) ? provider(ctx, row) : Array.Empty<EditorIndex.Option>();
        }

        // A row bound by `field`: the control its type asks for. field may be an item's (EditorField.On(item, path)).
        public static void Value(EditorPartContext ctx, EditorIndex.Row row, EditorField field)
        {
            if (field.Type == typeof(List<ScopeCell>))
                Cell(ctx, row, (List<ScopeCell>)field.Get(), cells => field.Set(cells), CellField(row), OptionsOf(ctx, row));
            else if (field.Type == typeof(string))
            {
                string picked = Choice(row, (string)field.Get(), OptionsOf(ctx, row));
                if (picked != null) field.Set(picked);
            }
            else if (field.Type == typeof(bool))
            {
                bool? now = Switch(row, (bool)field.Get());
                if (now.HasValue) field.Set(now.Value);
            }
            else if (field.Type == typeof(int))
            {
                double? now = Number(row, (int)field.Get(), true);
                if (now.HasValue) field.Set((int)Math.Round(now.Value));
            }
            else if (field.Type == typeof(float))
            {
                double? now = Number(row, (float)field.Get(), false);
                if (now.HasValue) field.Set((float)now.Value);
            }
        }

        // A closed choice. Shows the stored key; one that is no option shows the typed default, else the first option, and stays
        // stored. Returns the key picked, or null when nothing was picked.
        public static string Choice(EditorIndex.Row row, string current, IReadOnlyList<EditorIndex.Option> options, Func<EditorIndex.Option, string> label = null,
            string mark = "")
        {
            if (options.Count == 0)
            {
                Passive(row, current);
                return null;
            }
            var keys = options.Select(o => o.Key).ToArray();
            string shown = keys.Contains(current) ? current : row.Default != null && keys.Contains(row.Default) ? row.Default : keys[0];
            string picked = POIEditorToolWindow.DrawPopupField(row.Name + mark, shown, keys, options.Select(o => label != null ? label(o) : o.Name).ToArray(), row.Help,
                helpTitle: row.Name);
            picked = TestPick(row, shown) ?? picked;
            Drawn(row, "choice", shown);
            return picked != shown && keys.Contains(picked) ? picked : null;
        }

        // A switch; returns the new state, or null when it was not clicked
        public static bool? Switch(EditorIndex.Row row, bool current)
        {
            bool now = POIEditorToolWindow.DrawToggleField(row.Name, current, row.Help);
            string test = TestPick(row, current ? "true" : "false");
            if (test != null) now = test == "true";
            Drawn(row, "switch", current ? "true" : "false");
            return now != current ? now : (bool?)null;
        }

        // A number: a slider inside the index's range (snapped to its step), else a free field. Returns the new value, or null
        // when it was not moved (a stored value outside the range is shown at the range's end and kept).
        public static double? Number(EditorIndex.Row row, double current, bool whole)
        {
            var range = row.Range;
            double shown = range == null ? current : Math.Min(range.Max, Math.Max(range.Min, current));
            double now;
            if (range == null)
                now = whole ? POIEditorToolWindow.DrawIntField(row.Name, (int)current, row.Help) : POIEditorToolWindow.DrawScalarField(row.Name, (float)current, row.Help);
            else if (whole)
                now = POIEditorToolWindow.DrawIntSliderField(row.Name, (int)shown, (int)range.Min, (int)range.Max, row.Help, fitLabel: true);
            else
                now = POIEditorToolWindow.DrawSliderField(row.Name, (float)shown, (float)range.Min, (float)range.Max, row.Help);
            string test = TestPick(row, EditorRowBinding.Text(whole ? (object)(int)shown : (float)shown));
            if (test != null) now = double.Parse(test, CultureInfo.InvariantCulture);
            Drawn(row, "number", EditorRowBinding.Text(whole ? (object)(int)shown : (float)shown));
            // - compared as the control holds them (a float): the stored 0.8f is not the double 0.8
            if (whole ? (int)now == (int)shown : (float)now == (float)shown) return null;
            if (range == null) return now;
            if (range.Step > 0) now = range.Min + Math.Round((now - range.Min) / range.Step) * range.Step;
            return Math.Min(range.Max, Math.Max(range.Min, now));
        }

        // A cell row: reads and writes the cell of the window's scope (ProfileValues).
        //   - A design field's choice lists the style's own first ("Soft (style's own)"): it is what an empty cell shows, and
        //     picking it empties the cell (never copied to another cell).
        //   - A pick of an option writes the scope's cell and, under the scope bar's "For everyone", the field's other empty
        //     cells; "Only this option" writes that cell alone.
        //   - "(varies)" follows the name while the field's cells show different values; its tooltip lists them.
        //   - A cell holding no option of the list is a warning.
        public static void Cell(EditorPartContext ctx, EditorIndex.Row row, List<ScopeCell> cells, Action<List<ScopeCell>> write, ScopeField field,
            IReadOnlyList<EditorIndex.Option> options)
        {
            var at = ctx.Scope;
            string own = field.Own(at);
            bool ownFirst = field.IsDesign && own != "";
            string raw = ProfileValues.Cell(cells, field, at);
            string value = raw != "" && options.Any(o => o.Key == raw) ? raw : ownFirst ? StyleOwnKey : own;
            var shown = ownFirst
                ? new[] { new EditorIndex.Option(StyleOwnKey, (options.FirstOrDefault(o => o.Key == own)?.Name ?? NameOf(own)) + StyleOwnMark) }.Concat(options).ToList()
                : options;
            string varies = VariesLine(cells, field, ctx.Dimensions, options);
            string picked = Choice(row, value, shown, null, varies != null ? VariesMark : "");
            if (varies != null && Event.current.type == EventType.Repaint)
            {
                // - the mark's tooltip, over the row's label column
                Rect line = GUILayoutUtility.GetLastRect();
                GUI.Label(new Rect(line.x, line.y, EditorGUIUtility.labelWidth, line.height), new GUIContent("", varies));
                VariesProbe?.Invoke(row.Id, varies);
            }
            if (picked != null)
                write(ownFirst && picked == StyleOwnKey
                    ? ProfileValues.Set(cells, field, ctx.Dimensions, at, "", false)
                    : ProfileValues.Set(cells, field, ctx.Dimensions, at, picked, ScopeBarPrefs.FillsEveryone));
            if (cells == null) return;
            foreach (var c in ProfileValues.AllCells(cells, field, ctx.Dimensions))
                if (!c.Empty && options.All(o => o.Key != c.Value))
                    EditorGUILayout.HelpBox(row.Name + " (" + ScopeName(field, c.Options) + "): \"" + c.Value + "\" is not one of its options ("
                        + string.Join(", ", options.Select(o => o.Name)) + ")" + (field.IsDesign ? "; it shows the style's own" : ""), MessageType.Warning);
        }

        // A word row: a text box on the scope's cell (its language, and its audience for a content word), its label naming that cell
        // ("Name (EN \u00b7 Expert)"). An edit writes the cell and, under the scope bar's "For everyone", the field's other empty cells
        // of its language (ProfileValues.Set). Returns the cells (a list made when the field was not set)
        public static List<ScopeCell> WordCell(EditorPartContext ctx, string label, List<ScopeCell> cells, ScopeField field, string help)
        {
            var at = ctx.Scope;
            string now = ProfileValues.Cell(cells, field, at);
            string edited = POIEditorToolWindow.DrawTextField(WordCellLabel(label, field, at), now, help);
            return edited == now ? cells : ProfileValues.Set(cells, field, ctx.Dimensions, at, edited ?? "", ScopeBarPrefs.FillsEveryone);
        }

        // "Name (EN \u00b7 Expert)": a word row's label with the cell it edits
        public static string WordCellLabel(string label, ScopeField field, ScopeOptions at) =>
            label + " (" + string.Join(" \u00b7 ", field.Dimensions.Select(d => d == ScopeDimension.Lang ? at.Get(d).ToUpperInvariant() : NameOf(at.Get(d)))) + ")";

        // The cells of a field as lines ("Premium · Light: Soft"), when they do not all show one value; null when they do
        public static string VariesLine(List<ScopeCell> cells, ScopeField field, ScopeDimensions dimensions, IReadOnlyList<EditorIndex.Option> options)
        {
            if (cells == null) return null;
            var all = ProfileValues.AllCells(cells, field, dimensions);
            var values = all.Select(c => ProfileValues.Get(cells, field, c.Options)).ToList();
            if (values.Distinct().Count() < 2) return null;
            return string.Join("\n", all.Select((c, i) => ScopeName(field, c.Options) + ": "
                + (options.FirstOrDefault(o => o.Key == values[i])?.Name ?? NameOf(values[i])) + (c.Empty && field.IsDesign ? StyleOwnMark : "")));
        }

        // Each list's own behaviour, by its field ("app.profiles:audiences"): its owner declares it (<Domain>/Editor/); a list
        // with none is a fixed list whose items show their id
        public static readonly Dictionary<string, EditorListSpec> Lists = new Dictionary<string, EditorListSpec>();
        // A test's probe: each list item drawn, on Repaint: (the list's field, the item's id, its header line)
        internal static Action<string, string, string> ListItemProbe;
        // The id typed for a list's next item, by list (Editor state)
        private static readonly Dictionary<string, string> NewIds = new Dictionary<string, string>();
        private static readonly System.Text.RegularExpressions.Regex IdShape = new System.Text.RegularExpressions.Regex("^[a-z][a-z0-9_]*$");

        // A list of records as its accordion, edited in place: one foldout per item (its header line the collapsed row), inside
        // it the item's rows (the index rows bound with `*`, drawn against the item by the family drawers), then Move earlier,
        // Move later and Remove when the list is editable; under the items, the new item's id and Add. Each act is one edit
        // of the list (one Undo step). Remove is greyed with its reason when the list's owner refuses it.
        public static void List(EditorPartContext ctx, EditorIndex.Row listRow, string listField, EditorField field, IReadOnlyList<EditorIndex.Row> itemRows)
        {
            var items = field.Get() as System.Collections.IList;
            var itemType = WallDocumentAccess.ItemTypeOf(field);
            if (items == null || itemType == null)
            {
                POIEditorToolWindow.DrawPlannedLine(listField + "  --  no list of records");
                return;
            }
            Lists.TryGetValue(listField, out var spec);
            spec ??= new EditorListSpec();
            (int From, int To)? move = null;
            int remove = -1;
            for (int i = 0; i < items.Count; i++)
            {
                object item = items[i];
                string id = IdOf(item);
                string header = spec.Header != null ? spec.Header(ctx, item) : NameOf(id);
                if (ListItemProbe != null && Event.current.type == EventType.Repaint) ListItemProbe(listField, id, header);
                bool open = ctx.Foldout(listField + "/" + id, header);
                Probe(listField, id, "item");
                if (!open) continue;
                using (new EditorGUI.IndentLevelScope())
                {
                    foreach (var row in itemRows)
                    {
                        var onItem = EditorField.On(item, WallDocumentAccess.SplitItemField(row.Field).ItemPath, out _);
                        if (onItem == null) Planned(row, row.Name + "  --  not on this item");
                        else Value(ctx, row, onItem);
                    }
                    if (!spec.Editable) continue;
                    POIEditorToolWindow.DrawEditorRow(out _, out _);
                    using (new EditorGUI.DisabledScope(i == 0))
                        if (GUILayout.Button("Move earlier", EditorStyles.miniButtonLeft, GUILayout.ExpandWidth(false))) move = (i, i - 1);
                    Probe(listField, id, "earlier");
                    using (new EditorGUI.DisabledScope(i == items.Count - 1))
                        if (GUILayout.Button("Move later", EditorStyles.miniButtonRight, GUILayout.ExpandWidth(false))) move = (i, i + 1);
                    Probe(listField, id, "later");
                    GUILayout.Space(8f);
                    string refusal = spec.RemoveRefusal?.Invoke(ctx, item);
                    using (new EditorGUI.DisabledScope(refusal != null))
                        if (GUILayout.Button(new GUIContent("Remove", refusal ?? "Remove this " + spec.Noun), EditorStyles.miniButton, GUILayout.ExpandWidth(false))) remove = i;
                    Probe(listField, id, "remove");
                    if (refusal != null) GUILayout.Label(refusal, EditorStyles.wordWrappedMiniLabel);
                    POIEditorToolWindow.EditorRowEnd();
                }
            }
            if (spec.Editable)
            {
                NewIds.TryGetValue(listField, out string typed);
                typed ??= "";
                string problem = NewIdProblem(typed, items);
                POIEditorToolWindow.DrawEditorRow(out _, out _);
                GUILayout.Label("New " + spec.Noun, GUILayout.ExpandWidth(false));
                string now = EditorGUILayout.TextField(typed, GUILayout.Width(140f));
                Probe(listField, "", "new-id");
                if (now != typed) NewIds[listField] = now;
                using (new EditorGUI.DisabledScope(problem != null))
                    if (GUILayout.Button(new GUIContent("+ Add", problem ?? "Add the " + spec.Noun + " '" + typed + "'"), EditorStyles.miniButton, GUILayout.ExpandWidth(false)))
                    {
                        object item = Activator.CreateInstance(itemType);
                        EditorField.On(item, "id", out _)?.Set(typed);
                        items.Add(item);
                        NewIds[listField] = "";
                        GUI.FocusControl(null);
                    }
                Probe(listField, "", "add");
                if (typed != "" && problem != null) GUILayout.Label(problem, EditorStyles.wordWrappedMiniLabel);
                POIEditorToolWindow.EditorRowEnd();
            }
            if (move.HasValue)
            {
                object moved = items[move.Value.From];
                items.RemoveAt(move.Value.From);
                items.Insert(move.Value.To, moved);
            }
            if (remove >= 0) items.RemoveAt(remove);
        }

        // An item's id (its `id` field), "" when it has none
        public static string IdOf(object item) => EditorField.On(item, "id", out _)?.Get() as string ?? "";

        // Why a typed id cannot name a new item; null when it can
        public static string NewIdProblem(string id, System.Collections.IList items)
        {
            if (string.IsNullOrEmpty(id)) return "Type its id first: lower-case letters, digits and _";
            if (!IdShape.IsMatch(id)) return "An id is lower-case letters, digits and _, starting with a letter";
            foreach (object item in items)
                if (IdOf(item) == id) return "'" + id + "' is already in the list";
            return null;
        }

        // A list control's rect for a test's real click: "list:<field>|<item id>|<control>" (TableCellRectProbe, row 0)
        private static void Probe(string listField, string id, string control)
        {
            if (Event.current.type == EventType.Repaint)
                POIEditorToolWindow.TableCellRectProbe?.Invoke("list:" + listField + "|" + id + "|" + control, 0, GUILayoutUtility.GetLastRect());
        }

        // A reference: the row's name and "Edit in <node> >", which shows that node's tab
        public static void Reference(EditorPartContext ctx, EditorIndex.Row row, string value = null)
        {
            var (_, node) = EditorIndex.Shared.Find(row.To);
            string where = node != null ? node.Number + " " + node.Name : row.To;
            bool go = POIEditorToolWindow.DrawLinkField(row.Name, (string.IsNullOrEmpty(value) ? "" : value + "   ") + "Edit in " + where + " >", row.Help,
                hideLabel: IsFlat(row));
            if (TestPick(row, where) != null) go = true;
            Drawn(row, "ref", string.IsNullOrEmpty(value) ? where : value + " · " + where);
            if (go) ctx.SelectNode(row.To);
        }

        // A read-only line: the row's name (none under a title that says it), its (i), and a value when its [EditorRow] drawer hands one
        public static void Passive(EditorIndex.Row row, string value = null)
        {
            POIEditorToolWindow.DrawReadOnlyField(row.Name, value ?? "", row.Help, hideLabel: IsFlat(row));
            Drawn(row, "passive", value ?? "");
        }

        // The scope's options a field varies by, as words: "Premium · Light"
        public static string ScopeName(ScopeField field, ScopeOptions at) =>
            string.Join(" · ", field.Dimensions.Select(d => NameOf(at.Get(d))));

        // The declared field of a row bound by `field` to a cell table, from its `cell`
        public static ScopeField CellField(EditorIndex.Row row)
        {
            string path = row.Data.StartsWith("D.") ? row.Data.Substring(2) : row.Data;
            switch (row.Cell)
            {
                case EditorIndex.CellThemeMode: return new ScopeField(path, ScopeKind.Design);
                case "theme": return new ScopeField(path, ScopeDimension.Theme);
                case "audience": return new ScopeField(path, ScopeDimension.Audience);
                case "depth": return new ScopeField(path, ScopeDimension.Length);
                case "audience-depth": return new ScopeField(path, ScopeDimension.Audience, ScopeDimension.Length);
                case "language-audience": return new ScopeField(path, ScopeKind.Words);
                default: return new ScopeField(path, ScopeKind.Ui);
            }
        }

        private static string TestPick(EditorIndex.Row row, string shown)
        {
            var e = Event.current;
            if (PickForTest == null || e == null || e.type == EventType.Layout || e.type == EventType.Repaint) return null;
            return PickForTest(row, shown);
        }

        private static void Drawn(EditorIndex.Row row, string family, string value)
        {
            if (DrawnProbe != null && Event.current != null && Event.current.type == EventType.Repaint)
                DrawnProbe(row.Id, family, IsFlat(row) && (family == "passive" || family == "ref") ? "" : row.Name, row.Help, value);
        }

        // A dimmed line of a row not drawn live yet, reported to the probe as family "planned"
        internal static void Planned(EditorIndex.Row row, string text)
        {
            POIEditorToolWindow.DrawPlannedLine(text);
            if (DrawnProbe != null && Event.current != null && Event.current.type == EventType.Repaint) DrawnProbe(row.Id, "planned", text, "", "");
        }
    }

    // A list's own behaviour, declared by its owner (EditorRowDrawers.Lists): its item's collapsed line, whether the author adds,
    // removes and moves items, and why an item must stay.
    public sealed class EditorListSpec
    {
        // What one item is called ("audience"): the Add row and the Remove tooltip say it
        public string Noun = "item";
        // Add, Remove, Move earlier / later
        public bool Editable;
        // The item's collapsed line (null: its id as words)
        public Func<EditorPartContext, object, string> Header;
        // Why this item cannot be removed (null result: it can)
        public Func<EditorPartContext, object, string> RemoveRefusal;
    }
}
