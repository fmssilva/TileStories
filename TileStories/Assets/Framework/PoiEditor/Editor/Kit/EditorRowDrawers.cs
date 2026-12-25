// An index row's family drawers: choice, switch, text, number, cell, reference, passive.
// Each draws through the window's shared rows (POIEditorToolWindow.Draw*Field), its label and (i) the index's name and help;
// Value draws a row bound by `field` from its type, an [EditorRow] drawer calls one family itself.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class EditorRowDrawers
    {
        public const string StyleOwnMark = " (style's own)";
        public const string VariesMark = "  (varies)";
        public const string StyleOwnKey = "";
        internal static Action<string, string> VariesProbe;

        internal static Func<EditorIndex.Row, string, string> PickForTest;
        internal static Action<string, string, string, string, string> DrawnProbe;
        internal static string FlatRowId;

        public static bool IsFlat(EditorIndex.Row row) => row != null && row.Id == FlatRowId;

        public static string NameOf(string key) =>
            string.IsNullOrEmpty(key) ? "" : CultureInfo.InvariantCulture.TextInfo.ToTitleCase(key.Replace('_', ' ').Replace('-', ' '));

        public static IReadOnlyList<EditorIndex.Option> OptionsOf(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (row.Options.Count > 0) return row.Options;
            return EditorRowRegistry.Sources.TryGetValue(row.Source, out var provider) ? provider(ctx, row) : Array.Empty<EditorIndex.Option>();
        }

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

        public static bool? Switch(EditorIndex.Row row, bool current)
        {
            bool now = POIEditorToolWindow.DrawToggleField(row.Name, current, row.Help);
            string test = TestPick(row, current ? "true" : "false");
            if (test != null) now = test == "true";
            Drawn(row, "switch", current ? "true" : "false");
            return now != current ? now : (bool?)null;
        }

        public static string Text(EditorIndex.Row row, string current)
        {
            string now = POIEditorToolWindow.DrawTextField(row.Name, current ?? "", row.Help);
            now = TestPick(row, current ?? "") ?? now;
            Drawn(row, "text", current ?? "");
            return now != (current ?? "") ? now : null;
        }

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
            if (whole ? (int)now == (int)shown : (float)now == (float)shown) return null;
            if (range == null) return now;
            if (range.Step > 0) now = range.Min + Math.Round((now - range.Min) / range.Step) * range.Step;
            return Math.Min(range.Max, Math.Max(range.Min, now));
        }

        public static UnityEngine.Color? Colour(EditorIndex.Row row, UnityEngine.Color current)
        {
            string shown = "#" + UnityEngine.ColorUtility.ToHtmlStringRGB(current);
            string hex = shown;
            POIEditorToolWindow.DrawColorField(row.Name, ref hex, row.Help);
            hex = TestPick(row, shown) ?? hex;
            Drawn(row, "colour", shown);
            if (string.Equals(hex, shown, StringComparison.OrdinalIgnoreCase)) return null;
            if (!UnityEngine.ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#" + hex, out var picked)) return null;
            picked.a = current.a;
            return picked;
        }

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

        public static List<ScopeCell> WordCell(EditorPartContext ctx, string label, List<ScopeCell> cells, ScopeField field, string help)
        {
            var at = ctx.Scope;
            string now = ProfileValues.Cell(cells, field, at);
            string edited = POIEditorToolWindow.DrawTextField(WordCellLabel(label, field, at), now, help);
            return edited == now ? cells : ProfileValues.Set(cells, field, ctx.Dimensions, at, edited ?? "", ScopeBarPrefs.FillsEveryone);
        }

        public static string WordCellLabel(string label, ScopeField field, ScopeOptions at) =>
            label + " (" + string.Join(" \u00b7 ", field.Dimensions.Select(d => d == ScopeDimension.Lang ? at.Get(d).ToUpperInvariant() : NameOf(at.Get(d)))) + ")";

        public static string VariesLine(List<ScopeCell> cells, ScopeField field, ScopeDimensions dimensions, IReadOnlyList<EditorIndex.Option> options)
        {
            if (cells == null) return null;
            var all = ProfileValues.AllCells(cells, field, dimensions);
            var values = all.Select(c => ProfileValues.Get(cells, field, c.Options)).ToList();
            if (values.Distinct().Count() < 2) return null;
            return string.Join("\n", all.Select((c, i) => ScopeName(field, c.Options) + ": "
                + (options.FirstOrDefault(o => o.Key == values[i])?.Name ?? NameOf(values[i])) + (c.Empty && field.IsDesign ? StyleOwnMark : "")));
        }

        public static readonly Dictionary<string, EditorListSpec> Lists = new Dictionary<string, EditorListSpec>();
        internal static Action<string, string, string> ListItemProbe;
        private static readonly Dictionary<string, string> NewIds = new Dictionary<string, string>();
        private static readonly System.Text.RegularExpressions.Regex IdShape = new System.Text.RegularExpressions.Regex("^[a-z][a-z0-9_]*$");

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

        public static string IdOf(object item) => EditorField.On(item, "id", out _)?.Get() as string ?? "";

        public static string NewIdProblem(string id, System.Collections.IList items)
        {
            if (string.IsNullOrEmpty(id)) return "Type its id first: lower-case letters, digits and _";
            if (!IdShape.IsMatch(id)) return "An id is lower-case letters, digits and _, starting with a letter";
            foreach (object item in items)
                if (IdOf(item) == id) return "'" + id + "' is already in the list";
            return null;
        }

        private static void Probe(string listField, string id, string control)
        {
            if (Event.current.type == EventType.Repaint)
                POIEditorToolWindow.TableCellRectProbe?.Invoke("list:" + listField + "|" + id + "|" + control, 0, GUILayoutUtility.GetLastRect());
        }

        public static bool Press(EditorIndex.Row row, string words, string label = null)
        {
            bool go = POIEditorToolWindow.DrawLinkField(label ?? row.Name, words, row.Help, hideLabel: IsFlat(row));
            if (TestPick(row, words) != null) go = true;
            Drawn(row, "press", words);
            return go;
        }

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

        public static void Passive(EditorIndex.Row row, string value = null)
        {
            POIEditorToolWindow.DrawReadOnlyField(row.Name, value ?? "", row.Help, hideLabel: IsFlat(row));
            Drawn(row, "passive", value ?? "");
        }

        public static string ScopeName(ScopeField field, ScopeOptions at) =>
            string.Join(" · ", field.Dimensions.Select(d => NameOf(at.Get(d))));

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

        internal static void Planned(EditorIndex.Row row, string text)
        {
            POIEditorToolWindow.DrawPlannedLine(text);
            if (DrawnProbe != null && Event.current != null && Event.current.type == EventType.Repaint) DrawnProbe(row.Id, "planned", text, "", "");
        }
    }

    public sealed class EditorListSpec
    {
        public string Noun = "item";
        public bool Editable;
        public Func<EditorPartContext, object, string> Header;
        public Func<EditorPartContext, object, string> RemoveRefusal;
    }
}
