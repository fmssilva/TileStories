using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using TileStories.Services;

namespace TileStories.Editor
{
    // Every [EditorRow(id)] row drawer and [EditorRowOptions(source)] list provider, found once through TypeCache.
    // Only the TileStories.Editor assembly is read. Called as delegates, never MethodInfo.Invoke (Invoke wraps IMGUI's
    // ExitGUIException). EditorRowBinding holds the index and these in step.
    public static class EditorRowRegistry
    {
        public delegate void RowDrawer(EditorPartContext ctx, EditorIndex.Row row);
        public delegate IReadOnlyList<EditorIndex.Option> OptionsProvider(EditorPartContext ctx, EditorIndex.Row row);

        private static Dictionary<string, RowDrawer> _drawers;
        private static Dictionary<string, OptionsProvider> _sources;
        private static List<string> _problems;

        // Each row id's drawer
        public static IReadOnlyDictionary<string, RowDrawer> Drawers { get { Build(); return _drawers; } }
        // Each source's list provider
        public static IReadOnlyDictionary<string, OptionsProvider> Sources { get { Build(); return _sources; } }
        // Marked methods that cannot be called (wrong signature) or share a row id or a source
        public static IReadOnlyList<string> Problems { get { Build(); return _problems; } }

        private static void Build()
        {
            if (_drawers != null) return;
            _drawers = new Dictionary<string, RowDrawer>();
            _sources = new Dictionary<string, OptionsProvider>();
            var mine = typeof(EditorRowRegistry).Assembly;
            _problems = Read(TypeCache.GetMethodsWithAttribute<EditorRowAttribute>().Where(m => m.DeclaringType?.Assembly == mine),
                TypeCache.GetMethodsWithAttribute<EditorRowOptionsAttribute>().Where(m => m.DeclaringType?.Assembly == mine), _drawers, _sources);
        }

        // Read the marked methods into drawers by row id and providers by source; returns the ones that do not fit
        public static List<string> Read(IEnumerable<MethodInfo> rowMethods, IEnumerable<MethodInfo> optionMethods,
            IDictionary<string, RowDrawer> drawers, IDictionary<string, OptionsProvider> sources)
        {
            var problems = new List<string>();
            foreach (var method in rowMethods)
            {
                string where = method.DeclaringType?.Name + "." + method.Name;
                if (!Fits(method, typeof(void)))
                {
                    problems.Add(where + ": a row drawer is `static void X(EditorPartContext, EditorIndex.Row)`");
                    continue;
                }
                var draw = (RowDrawer)Delegate.CreateDelegate(typeof(RowDrawer), method);
                foreach (var row in method.GetCustomAttributes<EditorRowAttribute>())
                {
                    if (drawers.ContainsKey(row.Id)) problems.Add("row " + row.Id + " has two drawers (" + where + " is the second)");
                    else drawers[row.Id] = draw;
                }
            }
            foreach (var method in optionMethods)
            {
                string where = method.DeclaringType?.Name + "." + method.Name;
                string source = method.GetCustomAttribute<EditorRowOptionsAttribute>().Source;
                if (!Fits(method, typeof(IReadOnlyList<EditorIndex.Option>)))
                    problems.Add(where + ": a list provider is `static IReadOnlyList<EditorIndex.Option> X(EditorPartContext, EditorIndex.Row)`");
                else if (sources.ContainsKey(source)) problems.Add("source " + source + " has two providers (" + where + " is the second)");
                else sources[source] = (OptionsProvider)Delegate.CreateDelegate(typeof(OptionsProvider), method);
            }
            return problems;
        }

        private static bool Fits(MethodInfo method, Type returns)
        {
            var p = method.GetParameters();
            return method.IsStatic && method.ReturnType == returns && p.Length == 2 && p[0].ParameterType == typeof(EditorPartContext)
                && p[1].ParameterType == typeof(EditorIndex.Row);
        }
    }

    // The binding rule of the index's rows, as one pure function over a given index, the drawers and the fields.
    //   - A row is bound by exactly one of: its `field` in the index, or one [EditorRow(id)] drawer. Every decided, editable,
    //     unflagged value row (a D.* key) of an index part whose block is built has one, never both (a row of a block not built yet
    //     is one dimmed line).
    //   - The index's `indexParts` are exactly the parts Unity must draw that have no hand drawer: the list cannot drift.
    //   - A `field` resolves, and its type fits the row: cells (List<ScopeCell>) exactly when the row has a `cell`; else a
    //     string (with its options or source), a bool, an int or a float. A list row's field is a list of records; a field
    //     with a `*` step is read on a fresh item of its list.
    //   - Every [EditorRow] id is a row of the index; every `source` of a bound row has a provider; `options` and `source` never both.
    //   - A typed `default` is one of the typed options and is what a fresh record holds at `field`.
    //   - No `help` of a bound row names the Lab: the author reads it in Unity.
    public static class EditorRowBinding
    {
        // What a `field` is: its type and a fresh record's value there; Type null when it does not resolve (Problem says why)
        public readonly struct FieldFacts
        {
            public readonly Type Type;
            public readonly object Fresh;
            public readonly string Problem;

            public FieldFacts(Type type, object fresh, string problem)
            {
                Type = type;
                Fresh = fresh;
                Problem = problem;
            }
        }

        private static readonly Regex NamesTheLab = new Regex(@"\bLab\b");

        public static List<string> Problems(EditorIndex index, ICollection<string> partDrawerIds, ICollection<string> rowDrawerIds,
            ICollection<string> sources, Func<string, FieldFacts> fieldOf)
        {
            var problems = new List<string>();
            var needed = EditorPartRegistry.Required(index, index.BuiltBlocks).Select(x => x.Part.Id).Where(id => !partDrawerIds.Contains(id)).ToList();
            foreach (string id in needed.Except(index.IndexParts))
                problems.Add("part " + id + ": no hand drawer and not in indexParts");
            foreach (string id in index.IndexParts.Except(needed))
                problems.Add("indexParts names " + id + ": it has a hand drawer, or no built block needs it");

            var rowIds = new HashSet<string>();
            foreach (var node in index.AllNodes())
                foreach (var row in EditorIndex.AllRows(node.Rows))
                {
                    rowIds.Add(row.Id);
                    bool byField = !string.IsNullOrEmpty(row.Field), byDrawer = rowDrawerIds.Contains(row.Id);
                    string name = "row " + row.Id + " (" + row.Name + ")";
                    if (byField && byDrawer) problems.Add(name + ": a `field` and an [EditorRow] drawer, never both");
                    bool mustBind = index.IndexParts.Contains(row.Part) && row.Status == EditorIndex.StatusDecided && string.IsNullOrEmpty(row.Flag)
                        && row.IsValue && row.Data.StartsWith("D.") && index.BuiltBlocks.Contains(node.BlockOf(row));
                    if (mustBind && !byField && !byDrawer) problems.Add(name + ": no binding (a `field` in the index, or an [EditorRow] drawer)");
                    if (!byField && !byDrawer) continue;

                    if (row.Options.Count > 0 && row.Source != "") problems.Add(name + ": options and source, never both");
                    if (row.IsValue && row.Source != "" && !sources.Contains(row.Source))
                        problems.Add(name + ": its source " + row.Source + " has no [EditorRowOptions] provider");
                    if (row.Default != null && row.Options.Count > 0 && row.Options.All(o => o.Key != row.Default))
                        problems.Add(name + ": its default " + row.Default + " is none of its options");
                    if (NamesTheLab.IsMatch(row.Help)) problems.Add(name + ": its help names the Lab");
                    if (byField) problems.AddRange(FieldProblems(row, name, fieldOf(row.Field)));
                }
            foreach (string id in rowDrawerIds.Where(id => !rowIds.Contains(id)))
                problems.Add("[EditorRow(\"" + id + "\")]: no row of the index");
            return problems;
        }

        private static IEnumerable<string> FieldProblems(EditorIndex.Row row, string name, FieldFacts field)
        {
            if (field.Type == null)
            {
                yield return name + ": its field " + row.Field + " does not resolve (" + field.Problem + ")";
                yield break;
            }
            if (row.Kind == EditorIndex.KindList)
            {
                bool records = field.Type.IsGenericType && field.Type.GetGenericTypeDefinition() == typeof(List<>)
                    && field.Type.GetGenericArguments()[0].IsClass && field.Type.GetGenericArguments()[0] != typeof(string);
                if (!records) yield return name + ": a list row's field is a list of records, not a " + field.Type.Name;
                yield break;
            }
            bool cells = field.Type == typeof(List<ScopeCell>);
            if (cells != row.HasCell)
            {
                yield return name + ": cell '" + row.Cell + "' on " + (cells ? "a cell table: name what it varies by" : "a plain " + field.Type.Name + ": a cell needs List<ScopeCell>");
                yield break;
            }
            if (cells) yield break;
            if (field.Type == typeof(string))
            {
                if (row.Options.Count == 0 && row.Source == "") yield return name + ": a text choice needs its options or its source";
            }
            else if (field.Type != typeof(bool) && field.Type != typeof(int) && field.Type != typeof(float))
                yield return name + ": its field is a " + field.Type.Name + ": a plain row is a string, a bool, an int or a float";
            if (row.Default != null && Text(field.Fresh) != row.Default)
                yield return name + ": its default " + row.Default + " is not a fresh record's (" + Text(field.Fresh) + ")";
        }

        // A stored value as the index types it
        public static string Text(object value) => value switch
        {
            null => "",
            bool b => b ? "true" : "false",
            float f => ((double)(decimal)f).ToString("R", CultureInfo.InvariantCulture),
            int i => i.ToString(CultureInfo.InvariantCulture),
            _ => value.ToString(),
        };
    }
}
