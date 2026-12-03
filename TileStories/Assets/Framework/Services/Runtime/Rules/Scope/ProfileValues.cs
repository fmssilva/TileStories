using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // One cell of a field, seen whole: its key, its options, its value and whether it is empty (the scope bar's warning and the
    // Editor's review views read this)
    public sealed class ScopeCellView
    {
        public readonly string Key;
        public readonly ScopeOptions Options;
        public readonly string Value;
        public readonly bool Empty;

        public ScopeCellView(string key, ScopeOptions options, string value)
        {
            Key = key;
            Options = options;
            Value = value;
            Empty = string.IsNullOrEmpty(value);
        }
    }

    // One empty cell of a declared field that is set (the scope bar's "! n empty" list)
    public sealed class ScopeEmptyCell
    {
        public readonly string Path;
        public readonly string Key;
        public readonly ScopeOptions Options;

        public ScopeEmptyCell(string path, string key, ScopeOptions options)
        {
            Path = path;
            Key = key;
            Options = options;
        }
    }

    // A declared field as the empty-cell list walks it: its path, its declaration and its cells (null = not set: a wall field that
    // follows the app's)
    public sealed class ScopeFieldValue
    {
        public readonly string Path;
        public readonly ScopeField Field;
        public readonly List<ScopeCell> Cells;

        public ScopeFieldValue(string path, ScopeField field, List<ScopeCell> cells)
        {
            Path = path;
            Field = field;
            Cells = cells;
        }
    }

    // The ONE place a value that varies by the visitor's options is read and written (the Lab's core/scope.js; the plan's ProfileValues
    // service, _6.0 section 3). Pure: the cells, the declaration, the options and the dimensions' options are all arguments.
    //   - Reading (Get) is the cell for the options, exactly, never another option's. An empty cell is decided here only: a design
    //     cell shows the style's own value, any other cell "" (nothing).
    //   - Writing (Set) writes the cell of the given options (the scope bar's). With fill ("Filling an empty field": For everyone),
    //     the same value also goes into every other EMPTY cell, a word's only in its own language; a cell that has a value is never
    //     touched, and a clear ("") empties its own cell only, never copied.
    public static class ProfileValues
    {
        // The one Lab -> Unity option mapping (lab_src/STATE_MAP.md, L2): the Lab keys the Depth's Normal as "classic", Unity as "normal";
        // a Lab cell key or option read into Unity passes here once (the Lab's "length" dimension is Unity's Depth, ScopeDimension.Length)
        public static string FromLab(string option) => option == "classic" ? "normal" : option ?? "";
        // Back to the Lab's key (a word key that keeps the Lab's name: length_classic)
        public static string ToLab(string option) => option == "normal" ? "classic" : option ?? "";

        // The cell key of a field for some options, or null when an option it needs is missing (the Lab's scopeKey)
        public static string Key(ScopeField field, ScopeOptions options)
        {
            if (field == null || options == null) return null;
            var parts = new List<string>();
            foreach (var d in field.Dimensions)
            {
                string v = options.Get(d);
                if (string.IsNullOrEmpty(v)) return null;
                parts.Add(field.IsWord ? v : Name(d) + ":" + v);
            }
            return string.Join("|", parts);
        }

        // A cell key's options (the inverse of Key, for the field's dimensions)
        public static ScopeOptions OptionsOfKey(ScopeField field, string key)
        {
            var result = new ScopeOptions();
            if (field == null || string.IsNullOrEmpty(key)) return result;
            var parts = key.Split('|');
            for (int i = 0; i < parts.Length; i++)
            {
                if (field.IsWord)
                {
                    if (i < field.Dimensions.Count) result = result.With(field.Dimensions[i], parts[i]);
                    continue;
                }
                int colon = parts[i].IndexOf(':');
                if (colon < 0) continue;
                var name = parts[i].Substring(0, colon);
                foreach (ScopeDimension d in ScopeDimensions.Order)
                    if (Name(d) == name) result = result.With(d, parts[i].Substring(colon + 1));
            }
            return result;
        }

        // The raw cell for some options: its value, or "" when it is empty, absent or the field is not set (what the Editor's controls
        // and the warning read; the Lab's scopeCell)
        public static string Cell(IReadOnlyList<ScopeCell> cells, ScopeField field, ScopeOptions options)
        {
            string key = Key(field, options);
            if (cells == null || key == null) return "";
            var cell = Find(cells, key);
            return cell == null || string.IsNullOrEmpty(cell.value) ? "" : cell.value;
        }

        // The value for some options (the phone's): the exact cell; an empty one by the field's kind, decided here only (the Lab's pv)
        public static string Get(IReadOnlyList<ScopeCell> cells, ScopeField field, ScopeOptions options)
        {
            string v = Cell(cells, field, options);
            return v == "" && field != null && field.IsDesign ? field.Own(options) : v;
        }

        // Write one value into the cell of `at` (the scope bar's options); fill: also into every other empty cell (a word's only in its
        // language). Returns the list (made when the field was not set). Cells stay in the combinations' order.
        public static List<ScopeCell> Set(List<ScopeCell> cells, ScopeField field, ScopeDimensions dimensions, ScopeOptions at,
            string value, bool fill)
        {
            if (field == null) throw new ArgumentNullException(nameof(field));
            cells = cells ?? new List<ScopeCell>();
            string key = Key(field, at);
            if (key == null) throw new InvalidOperationException("scope: no cell of " + field.Path + " for the options " + at);
            value = value ?? "";
            Write(cells, key, value);
            if (fill && value != "")
                foreach (var c in AllCells(cells, field, dimensions))
                    if (c.Empty && (!field.IsWord || c.Options.Lang == at.Lang)) Write(cells, c.Key, value);
            Order(cells, field, dimensions);
            return cells;
        }

        // Every cell of a field: one per combination of its dimensions' options, with its emptiness (the Lab's scopeCells)
        public static List<ScopeCellView> AllCells(IReadOnlyList<ScopeCell> cells, ScopeField field, ScopeDimensions dimensions)
        {
            var result = new List<ScopeCellView>();
            if (field == null) return result;
            foreach (var o in dimensions.Combos(field.Dimensions))
            {
                string key = Key(field, o);
                var cell = cells == null ? null : Find(cells, key);
                result.Add(new ScopeCellView(key, o, cell?.value ?? ""));
            }
            return result;
        }

        // Every empty cell of every declared field that is set, in the given order; a word field is never listed (the one word list
        // counts the words) and a field not set follows the app's, with no cell of its own (the Lab's scopeEmptyAll)
        public static List<ScopeEmptyCell> EmptyAll(IEnumerable<ScopeFieldValue> values, ScopeDimensions dimensions)
        {
            var result = new List<ScopeEmptyCell>();
            foreach (var v in values)
            {
                if (v.Field == null || v.Field.IsWord || v.Cells == null) continue;
                foreach (var c in AllCells(v.Cells, v.Field, dimensions))
                    if (c.Empty) result.Add(new ScopeEmptyCell(v.Path, c.Key, c.Options));
            }
            return result;
        }

        // A full table: a value per cell from the options (the Lab's scopeFull)
        public static List<ScopeCell> Full(ScopeField field, ScopeDimensions dimensions, Func<ScopeOptions, string> valueOf)
        {
            return dimensions.Combos(field.Dimensions).Select(o => new ScopeCell(Key(field, o), valueOf(o))).ToList();
        }

        // A plain value into every cell, the value the phone showed for every combination (the Lab's scopeExpandAll, one field: the
        // migration of a value that was not yet in cells)
        public static List<ScopeCell> Expand(ScopeField field, ScopeDimensions dimensions, string plain)
        {
            return Full(field, dimensions, o => plain);
        }

        public static string Name(ScopeDimension d)
        {
            switch (d)
            {
                case ScopeDimension.Style: return "style";
                case ScopeDimension.Mode: return "mode";
                case ScopeDimension.Lang: return "lang";
                case ScopeDimension.Audience: return "audience";
                default: return "length";
            }
        }

        private static ScopeCell Find(IReadOnlyList<ScopeCell> cells, string key)
        {
            if (key == null) return null;
            for (int i = 0; i < cells.Count; i++)
                if (cells[i] != null && cells[i].key == key) return cells[i];
            return null;
        }

        private static void Write(List<ScopeCell> cells, string key, string value)
        {
            var cell = Find(cells, key);
            if (cell != null) cell.value = value;
            else cells.Add(new ScopeCell(key, value));
        }

        // The combinations' order, a key no combination makes kept after them in its own order (stable keys for the canonical file)
        private static void Order(List<ScopeCell> cells, ScopeField field, ScopeDimensions dimensions)
        {
            var order = dimensions.Combos(field.Dimensions).Select(o => Key(field, o)).ToList();
            var sorted = cells.Select((c, i) => new { c, i, at = order.IndexOf(c.key) })
                .OrderBy(x => x.at < 0 ? int.MaxValue : x.at).ThenBy(x => x.i).Select(x => x.c).ToList();
            cells.Clear();
            cells.AddRange(sorted);
        }
    }
}
