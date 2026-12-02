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
    public static class EditorRowDrawers
    {
        public const string StyleOwnMark = " (style's own)";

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
        public static string Choice(EditorIndex.Row row, string current, IReadOnlyList<EditorIndex.Option> options, Func<EditorIndex.Option, string> label = null)
        {
            if (options.Count == 0)
            {
                Passive(row, current);
                return null;
            }
            var keys = options.Select(o => o.Key).ToArray();
            string shown = keys.Contains(current) ? current : row.Default != null && keys.Contains(row.Default) ? row.Default : keys[0];
            string picked = POIEditorToolWindow.DrawPopupField(row.Name, shown, keys, options.Select(o => label != null ? label(o) : o.Name).ToArray(), row.Help);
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
                now = POIEditorToolWindow.DrawIntSliderField(row.Name, (int)shown, (int)range.Min, (int)range.Max, row.Help);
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

        // A cell row: reads and writes the cell of the window's scope (ProfileValues). An empty cell of a design field shows the
        // style's own option, marked; a pick also fills the field's other empty cells (the cell model's default); a cell holding
        // no option of the list is a warning.
        public static void Cell(EditorPartContext ctx, EditorIndex.Row row, List<ScopeCell> cells, Action<List<ScopeCell>> write, ScopeField field,
            IReadOnlyList<EditorIndex.Option> options)
        {
            var at = ctx.Scope;
            string own = field.Own(at);
            string raw = ProfileValues.Cell(cells, field, at);
            string value = raw != "" && options.Any(o => o.Key == raw) ? raw : own;
            string picked = Choice(row, value, options, o => o.Name + (o.Key == own && own != "" ? StyleOwnMark : ""));
            if (picked != null) write(ProfileValues.Set(cells, field, ctx.Dimensions, at, picked, true));
            if (cells == null) return;
            foreach (var c in ProfileValues.AllCells(cells, field, ctx.Dimensions))
                if (!c.Empty && options.All(o => o.Key != c.Value))
                    EditorGUILayout.HelpBox(row.Name + " (" + ScopeName(field, c.Options) + "): \"" + c.Value + "\" is not one of its options ("
                        + string.Join(", ", options.Select(o => o.Name)) + ")" + (field.IsDesign ? "; it shows the style's own" : ""), MessageType.Warning);
        }

        // A reference: the row's name and "Edit in <node> >", which shows that node's tab
        public static void Reference(EditorPartContext ctx, EditorIndex.Row row, string value = null)
        {
            var (_, node) = EditorIndex.Shared.Find(row.To);
            string where = node != null ? node.Number + " " + node.Name : row.To;
            bool go = POIEditorToolWindow.DrawLinkField(row.Name, (string.IsNullOrEmpty(value) ? "" : value + "   ") + "Edit in " + where + " >", row.Help,
                hideLabel: IsFlat(row));
            if (TestPick(row, where) != null) go = true;
            Drawn(row, "ref", where);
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
                case EditorIndex.CellStyleMode: return new ScopeField(path, ScopeKind.Design);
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
}
