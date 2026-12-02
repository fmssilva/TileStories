using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Editor
{
    // The shown state of a node or tab: built, built (part), planned, later or LAB.
    // What the Editor draws of it is the index's `shown`. The index's `shown` is generated, never typed: render_index.py derives it from the C# sources by this same rule, and
    // EditorShownRuleTests compares the two over the live registries.
    //   - The units of a node: its non-LAB parts, its list node's items, and the same of every sub-node. A unit is drawn when it has an
    //     [EditorPart] drawer, is covered by one, has a live row (EditorRowDispatch), or is a Unity-only part of a node whose work is
    //     a Unity tool (the tool is the drawer).
    //   - Every unit drawn: built. Some: built (part). None: later when the node's status is later, else planned.
    //   - A node whose block is none (the Lab's own): LAB. A tab holds the units of its non-LAB nodes.
    // One pure function over a given index and what is drawn; the outline reads it through Live.
    public static class EditorShownRule
    {
        public const string Built = "built", BuiltPart = "built (part)", Planned = "planned", Later = "later", Lab = "LAB";

        // What is drawn: the part drawers, the parts they cover and the row drawers, as questions
        public readonly struct Drawn
        {
            public readonly Func<string, bool> HasPartDrawer, IsCovered, HasRowDrawer;

            public Drawn(Func<string, bool> hasPartDrawer, Func<string, bool> isCovered, Func<string, bool> hasRowDrawer)
            {
                HasPartDrawer = hasPartDrawer;
                IsCovered = isCovered;
                HasRowDrawer = hasRowDrawer;
            }
        }

        // The live registries' answer
        public static Drawn Live => new Drawn(id => EditorPartRegistry.Drawers.ContainsKey(id), id => EditorPartRegistry.CoveredBy.ContainsKey(id),
            id => EditorRowRegistry.Drawers.ContainsKey(id));

        // The state and how many of its units are drawn ("built (part) 2 of 5")
        public readonly struct Result
        {
            public readonly string State;
            public readonly int Done, Total;

            public Result(string state, int done, int total)
            {
                State = state;
                Done = done;
                Total = total;
            }

            public override string ToString() => State == BuiltPart ? State + " " + Done + " of " + Total : State;
        }

        public static Result Of(EditorIndex index, EditorIndex.Node node, Drawn drawn)
        {
            if (node.Block == "none") return new Result(Lab, 0, 0);
            var units = UnitsOf(index, node, drawn).ToList();
            return Decide(units.Count(u => u), units.Count, node.Status == EditorIndex.StatusLater);
        }

        public static Result Of(EditorIndex index, EditorIndex.Tab tab, Drawn drawn)
        {
            var nodes = tab.Nodes.Where(n => n.Block != "none").ToList();
            var units = nodes.SelectMany(n => UnitsOf(index, n, drawn)).ToList();
            return Decide(units.Count(u => u), units.Count, nodes.Count > 0 && nodes.All(n => n.Status == EditorIndex.StatusLater));
        }

        private static Result Decide(int done, int total, bool later)
        {
            if (total > 0 && done == total) return new Result(Built, done, total);
            if (done > 0) return new Result(BuiltPart, done, total);
            return new Result(later ? Later : Planned, done, total);
        }

        // One bool per unit: whether it is drawn
        private static IEnumerable<bool> UnitsOf(EditorIndex index, EditorIndex.Node node, Drawn drawn)
        {
            if (!string.IsNullOrEmpty(node.ListItems)) yield return drawn.HasPartDrawer(node.ListItems);
            foreach (var part in node.Parts)
            {
                if (part.Flag == EditorIndex.FlagLab) continue;
                yield return drawn.HasPartDrawer(part.Id) || drawn.IsCovered(part.Id)
                    || EditorRowDispatch.HasLiveRow(index, node, part.Id, drawn.HasRowDrawer)
                    || (!string.IsNullOrEmpty(node.UnityTool) && part.Status == EditorIndex.StatusUnityOnly);
            }
            foreach (var sub in node.Nodes)
                foreach (bool unit in UnitsOf(index, sub, drawn)) yield return unit;
        }
    }
}
