using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace TileStories.Editor
{
    // Every [EditorPart(id)] drawer of the POI Editor, found once through Unity's TypeCache, and the checks that keep the index and the
    // drawers in step (`_6.1_Editor_Index/README.md` "How Unity reads it" 3 and 5; EDITOR_INDEX 5.8): the Unity twin of the Lab's tree.js
    // placement checks, run by EditorPartRegistryTests.
    //   - A part must have a drawer when Unity holds it already (status Unity-only) or its block (its own, else its node's) is built (BuiltBlocks, an exact
    //     match: a compound block as "M1 . M12" is not required), unless it is a LAB part (Unity never builds it) or its node's work
    //     is a Unity tool (the Scene view, Timeline...: the hand-off is the tool). A part of the index's `indexParts` is drawn from
    //     its rows (EditorRowDispatch) and needs no drawer; EditorRowBinding keeps that list true.
    //   - A drawer is a static `void Draw(EditorPartContext)` of a class of this assembly, or (legacy) an instance method of
    //     POIEditorToolWindow with no parameters. Only the TileStories.Editor assembly is read.
    //   - A drawer's id names a part of the index or a list node's items; a part another drawer covers needs none of its own.
    //   - A list drawer's item count is its own (EditorPartAttribute.Count, a method on the drawer's type): the shell names no part.
    //   - A row's `to` names a node (its number or id) or a row (its id); a moved node's old id resolves through `moved`.
    public static class EditorPartRegistry
    {
        // The blocks whose parts must have a drawer: the index's `builtBlocks` (each block's gate adds its id there)
        public static IReadOnlyCollection<string> BuiltBlocks => EditorIndex.Shared.BuiltBlocks;

        private static Dictionary<string, MethodInfo> _drawers;
        private static Dictionary<string, string> _coveredBy;
        private static Dictionary<string, MethodInfo> _counters;
        private static List<string> _problems;

        // Each part id's drawer
        public static IReadOnlyDictionary<string, MethodInfo> Drawers { get { Build(); return _drawers; } }
        // Each covered part id and the drawer id that draws it inside itself
        public static IReadOnlyDictionary<string, string> CoveredBy { get { Build(); return _coveredBy; } }
        // Each list drawer's item count method, by part id
        public static IReadOnlyDictionary<string, MethodInfo> Counters { get { Build(); return _counters; } }
        // Drawers that cannot be called (wrong class, parameters, return type) or share an id
        public static IReadOnlyList<string> Problems { get { Build(); return _problems; } }

        private static void Build()
        {
            if (_drawers != null) return;
            _drawers = new Dictionary<string, MethodInfo>();
            _coveredBy = new Dictionary<string, string>();
            _counters = new Dictionary<string, MethodInfo>();
            // - this assembly only: a method marked in a test or dev assembly is never a drawer
            var methods = TypeCache.GetMethodsWithAttribute<EditorPartAttribute>()
                .Where(m => m.DeclaringType != null && m.DeclaringType.Assembly == typeof(EditorPartRegistry).Assembly);
            _problems = Read(methods, _drawers, _coveredBy, _counters);
        }

        // Read the marked methods into drawers by part id, the parts they cover and their count methods; returns the ones that cannot
        // be drawers (neither form, a second drawer of one id) or whose count method does not fit their form
        public static List<string> Read(IEnumerable<MethodInfo> methods, IDictionary<string, MethodInfo> drawers, IDictionary<string, string> coveredBy,
            IDictionary<string, MethodInfo> counters = null)
        {
            var problems = new List<string>();
            foreach (var method in methods)
            {
                var part = method.GetCustomAttribute<EditorPartAttribute>();
                string where = method.DeclaringType?.Name + "." + method.Name;
                if (!IsStaticDrawer(method) && !IsWindowDrawer(method))
                {
                    problems.Add(where + " (part " + part.Id + "): a drawer is `static void Draw(EditorPartContext)`, or an instance method of "
                        + "POIEditorToolWindow, void, with no parameters");
                    continue;
                }
                if (drawers.TryGetValue(part.Id, out var other))
                {
                    problems.Add("part " + part.Id + " has two drawers: " + other.Name + " and " + method.Name);
                    continue;
                }
                drawers[part.Id] = method;
                foreach (string covered in part.Covers) coveredBy[covered] = part.Id;
                if (string.IsNullOrEmpty(part.Count)) continue;
                var count = CountMethodOf(method, part.Count);
                if (count == null)
                    problems.Add(where + " (part " + part.Id + "): its Count '" + part.Count + "' is not "
                        + (IsStaticDrawer(method) ? "`static int " + part.Count + "(EditorPartContext)`" : "an instance `int " + part.Count + "()`")
                        + " on " + method.DeclaringType?.Name);
                else if (counters != null) counters[part.Id] = count;
            }
            return problems;
        }

        // The drawer's count method by name, when it fits the drawer's form (static: int (EditorPartContext); legacy: an instance int ())
        private static MethodInfo CountMethodOf(MethodInfo drawer, string name)
        {
            const BindingFlags any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
            bool isStatic = IsStaticDrawer(drawer);
            return drawer.DeclaringType?.GetMethods(any).FirstOrDefault(m => m.Name == name && m.ReturnType == typeof(int) && m.IsStatic == isStatic
                && (isStatic
                    ? m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(EditorPartContext)
                    : m.GetParameters().Length == 0));
        }

        // A domain's drawer: static, void, one EditorPartContext
        public static bool IsStaticDrawer(MethodInfo method)
        {
            var parameters = method.GetParameters();
            return method.IsStatic && method.ReturnType == typeof(void) && parameters.Length == 1
                && parameters[0].ParameterType == typeof(EditorPartContext);
        }

        // The legacy form: an instance method of the window, void, no parameters
        private static bool IsWindowDrawer(MethodInfo method) =>
            method.DeclaringType == typeof(POIEditorToolWindow) && !method.IsStatic && method.GetParameters().Length == 0
            && method.ReturnType == typeof(void);

        // The parts that must have a drawer now, by the rule above (builtBlocks: BuiltBlocks, or a test's set)
        public static IEnumerable<(EditorIndex.Node Node, EditorIndex.Part Part)> Required(EditorIndex index, ICollection<string> builtBlocks = null)
        {
            builtBlocks ??= (ICollection<string>)BuiltBlocks;
            return index.AllNodes()
                .Where(n => string.IsNullOrEmpty(n.UnityTool))
                .SelectMany(n => n.Parts.Select(p => (n, p)))
                .Where(x => x.p.Flag != EditorIndex.FlagLab
                    && (x.p.Status == EditorIndex.StatusUnityOnly || builtBlocks.Contains(x.n.BlockOf(x.p))));
        }

        // "<part> on <node>" for every required part with no drawer of its own and none covering it
        public static List<string> MissingDrawers(EditorIndex index, ICollection<string> drawerIds, ICollection<string> coveredIds,
            ICollection<string> builtBlocks = null) =>
            Required(index, builtBlocks).Where(x => !drawerIds.Contains(x.Part.Id) && !coveredIds.Contains(x.Part.Id) && !index.IndexParts.Contains(x.Part.Id))
                .Select(x => x.Part.Id + " on " + x.Node.Number + " " + x.Node.Name).ToList();

        // Every drawer or covered id the index does not hold (as a part, or as a list node's items)
        public static List<string> UnknownIds(EditorIndex index, IEnumerable<string> ids)
        {
            var known = new HashSet<string>(index.AllNodes().SelectMany(n => n.Parts.Select(p => p.Id)));
            known.UnionWith(index.AllNodes().Where(n => !string.IsNullOrEmpty(n.ListItems)).Select(n => n.ListItems));
            return ids.Where(id => !known.Contains(id)).ToList();
        }

        // "<row id> -> <to>" for every row whose `to` names no node, no row and no moved node that still exists
        public static List<string> BrokenLinks(EditorIndex index)
        {
            var numbers = new HashSet<string>(index.AllNodes().Select(n => n.Number));
            numbers.UnionWith(index.AllNodes().Select(n => n.Id));
            void AddRows(IEnumerable<EditorIndex.Row> rows)
            {
                foreach (var r in rows) { numbers.Add(r.Id); AddRows(r.Rows); }
            }
            foreach (var node in index.AllNodes()) AddRows(node.Rows);
            foreach (var (fromId, id) in index.Moved)
                if (numbers.Contains(id)) numbers.Add(fromId);
            var broken = new List<string>();
            void Check(IEnumerable<EditorIndex.Row> rows)
            {
                foreach (var r in rows)
                {
                    if (!string.IsNullOrEmpty(r.To) && !numbers.Contains(r.To)) broken.Add(r.Id + " -> " + r.To);
                    Check(r.Rows);
                }
            }
            foreach (var node in index.AllNodes()) Check(node.Rows);
            return broken;
        }
    }
}
