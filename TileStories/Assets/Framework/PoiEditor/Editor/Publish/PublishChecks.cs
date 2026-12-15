// Tab 9 Publish's lines: each home row's check, its state, count and link home
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace TileStories.Editor
{
    // Marks the check of one home row of the index (a row whose `check` names a Publish node): `[PublishCheck("<row id>")] static
    // PublishCheckResult X(WallDocumentSet documents)`, in the row's own <Domain>/Editor/. Tab 9 stores nothing: a node 9.x lists the
    // rows whose check names it, each with its state from this check.
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class PublishCheckAttribute : Attribute
    {
        public string RowId { get; }

        public PublishCheckAttribute(string rowId) => RowId = rowId;
    }

    // What a check found: the things with a problem, by name ("3. North tower: no name in PT"); none = ready
    public sealed class PublishCheckResult
    {
        public readonly List<string> Items = new List<string>();

        public PublishCheckResult(IEnumerable<string> items = null)
        {
            if (items != null) Items.AddRange(items);
        }
    }

    // One line of a Publish node: its home row, its state, how many things it names and the first of them
    public sealed class PublishLine
    {
        public enum States { Ready, ToLookAt, NotChecked }

        public string RowId, Name, NodeId, NodeNumber, NodeName, Severity;
        public States State;
        public readonly List<string> Items = new List<string>();

        public int Count => Items.Count;
    }

    // The checks, found once through TypeCache in the TileStories.Editor assembly (called as delegates), and the lines of a node.
    public static class PublishChecks
    {
        public delegate PublishCheckResult Check(WallDocumentSet documents);

        private static Dictionary<string, Check> _all;
        private static List<string> _problems;

        // Each home row id's check
        public static IReadOnlyDictionary<string, Check> All { get { Build(); return _all; } }
        // Marked methods that do not fit, or a second check of one row
        public static IReadOnlyList<string> Problems { get { Build(); return _problems; } }

        private static void Build()
        {
            if (_all != null) return;
            _all = new Dictionary<string, Check>();
            _problems = new List<string>();
            var mine = typeof(PublishChecks).Assembly;
            foreach (var method in TypeCache.GetMethodsWithAttribute<PublishCheckAttribute>().Where(m => m.DeclaringType?.Assembly == mine))
            {
                string id = method.GetCustomAttribute<PublishCheckAttribute>().RowId, where = method.DeclaringType?.Name + "." + method.Name;
                var p = method.GetParameters();
                if (!method.IsStatic || method.ReturnType != typeof(PublishCheckResult) || p.Length != 1 || p[0].ParameterType != typeof(WallDocumentSet))
                    _problems.Add(where + ": a publish check is `static PublishCheckResult X(WallDocumentSet)`");
                else if (_all.ContainsKey(id)) _problems.Add("row " + id + " has two publish checks (" + where + " is the second)");
                else _all[id] = (Check)Delegate.CreateDelegate(typeof(Check), method);
            }
        }

        // The lines of one Publish node (its id, "publish.content"): every row of the index whose check names it, in the index's order, each with its
        // check's state (a row whose check is not built yet: NotChecked)
        public static List<PublishLine> Lines(EditorIndex index, string group, WallDocumentSet documents, IReadOnlyDictionary<string, Check> checks)
        {
            var lines = new List<PublishLine>();
            foreach (var node in index.AllNodes())
                foreach (var row in EditorIndex.AllRows(node.Rows).Where(r => r.CheckGroup == group))
                {
                    var line = new PublishLine { RowId = row.Id, Name = row.CheckLine != "" ? row.CheckLine : row.Name, NodeId = node.Id, NodeNumber = node.Number, NodeName = node.Name, Severity = row.CheckSeverity };
                    if (!checks.TryGetValue(row.Id, out var check) || documents?.Config == null) line.State = PublishLine.States.NotChecked;
                    else
                    {
                        line.Items.AddRange(check(documents)?.Items ?? new List<string>());
                        line.State = line.Count == 0 ? PublishLine.States.Ready : PublishLine.States.ToLookAt;
                    }
                    lines.Add(line);
                }
            return lines;
        }

        // A row id's check rows that the index does not hold, or holds with no check
        public static List<string> Unplaced(EditorIndex index, IEnumerable<string> checkRowIds)
        {
            var rows = index.AllNodes().SelectMany(n => EditorIndex.AllRows(n.Rows)).GroupBy(r => r.Id).ToDictionary(g => g.Key, g => g.First());
            return checkRowIds.Where(id => !rows.TryGetValue(id, out var row) || row.CheckGroup == "").ToList();
        }
    }
}
