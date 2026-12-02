using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The POI Editor's one tree as data (PoiEditor/EditorIndex.json, `_6.1_Editor_Index/README.md` "The JSON's shape"): its tabs, their
    // nodes (nested once: 3.1 holds 3.1.1-3.1.6) and each node's parts and rows. Read with JsonTree (the nodes and rows nest, which
    // JsonUtility cannot read), only the fields the window and its tests use. Plain C#: the outline draws it, a part with no hand
    // drawer is drawn from its rows (EditorRowDispatch), the part and row registries and their tests check it.
    public sealed class EditorIndex
    {
        public const string ToolsTab = "tools";
        public const string StatusDecided = "decided";
        public const string StatusUnityOnly = "Unity-only";
        public const string FlagLab = "LAB";
        public const string FlagDev = "DEV";
        public const string KindRow = "row", KindPick = "pick", KindCue = "cue", KindMedia = "media";
        public const string KindRef = "ref", KindPassive = "passive", KindGroup = "group";
        public const string CellNone = "none", CellStyleMode = "style-mode";

        public sealed class Tab
        {
            public string Id, Number, Name, Line, Help;
            public readonly List<Node> Nodes = new List<Node>();
        }

        public sealed class Node
        {
            public string Id, Number, Name, Status, Block, Sub, Help, UnityTool, Flag;
            // A list node (an accordion of items, e.g. the POIs): its items' part id and its count words; null for a plain node
            public string ListItems, CountOne, CountMany;
            public readonly List<Part> Parts = new List<Part>();
            public readonly List<Row> Rows = new List<Row>();
            public readonly List<Node> Nodes = new List<Node>();

            // The block that builds a part: its own, else the node's
            public string BlockOf(Part part) => !string.IsNullOrEmpty(part?.Block) ? part.Block : Block;

            // The block that builds a row: its own, else its part's, else the node's
            public string BlockOf(Row row) =>
                !string.IsNullOrEmpty(row.Block) ? row.Block : BlockOf(Parts.FirstOrDefault(p => p.Id == row.Part));

            // A part's rows at the node's top level, in the index's order (their nested rows stay inside them)
            public IEnumerable<Row> RowsOf(string partId) => Rows.Where(r => r.Part == partId);
        }

        public sealed class Part
        {
            public string Id, Name, Status, Flag, Block;
        }

        // One option of a closed choice: its stored key and the name the author reads
        public sealed class Option
        {
            public readonly string Key, Name;
            public Option(string key, string name) { Key = key ?? ""; Name = name ?? ""; }
        }

        // A number's range: its ends, its step (0 = any) and its unit ("" = none)
        public sealed class Range
        {
            public double Min, Max, Step;
            public string Unit = "";
        }

        public sealed class Row
        {
            // Part: the row's own, else its parent row's
            public string Id, Name, Part, To, Status, Flag;
            // The (i) text, the family (`kind`), the block, the Lab's data path, the binding to its C# storage ("<family>:<key path>"),
            // the C# owner of a list that is never copied, what it varies by, the value a reference prints
            public string Help, Kind, Block, Data, Field, Source, Cell, Shows;
            // The closed list typed in the index (empty: none, or `source` gives it)
            public readonly List<Option> Options = new List<Option>();
            // Null for a row with no range
            public Range Range;
            // The typed default as text (a number in the invariant culture); null when the index types none
            public string Default;
            public readonly List<Row> Rows = new List<Row>();

            public bool IsValue => Kind == KindRow || Kind == KindPick || Kind == KindCue || Kind == KindMedia;
            // True when the row's value is a cell table (it varies by the scope)
            public bool HasCell => !string.IsNullOrEmpty(Cell) && Cell != CellNone;
        }

        public readonly List<Tab> Tabs = new List<Tab>();
        // Each moved node's old id and its id now (the index's `moved` entries that carry both)
        public readonly List<(string FromId, string Id)> Moved = new List<(string, string)>();
        // The blocks whose parts Unity must draw now (each block's gate adds its id to the index)
        public readonly List<string> BuiltBlocks = new List<string>();
        // The parts Unity draws from their rows, with no hand drawer
        public readonly List<string> IndexParts = new List<string>();
        public string IndexVersion = "";

        private static EditorIndex _shared;

        // The project's index, read once per domain reload (the window draws from it every repaint)
        public static EditorIndex Shared => _shared ??= Load(EditorPaths.EditorIndex);

        public static EditorIndex Load(string path) => Parse(File.ReadAllText(path, Encoding.UTF8));

        public static EditorIndex Parse(string json)
        {
            var root = (JsonObject)JsonTree.Parse(json);
            var index = new EditorIndex { IndexVersion = Str(root, "indexVersion") };
            index.BuiltBlocks.AddRange(Strings(root, "builtBlocks"));
            index.IndexParts.AddRange(Strings(root, "indexParts"));
            foreach (var t in Items(root, "tabs"))
            {
                var tab = new Tab { Id = Str(t, "id"), Number = Str(t, "number"), Name = Str(t, "name"), Line = Str(t, "line"), Help = Str(t, "help") };
                tab.Nodes.AddRange(Items(t, "nodes").Select(ReadNode));
                index.Tabs.Add(tab);
            }
            foreach (var m in Items(root, "moved"))
                if (Str(m, "fromId") != "" && Str(m, "id") != "") index.Moved.Add((Str(m, "fromId"), Str(m, "id")));
            return index;
        }

        public Tab TabOf(string id) => Tabs.FirstOrDefault(t => t.Id == id);

        // Every node, depth first, in the index's order
        public IEnumerable<Node> AllNodes() => Tabs.SelectMany(t => Walk(t.Nodes));

        // The node a `to` names (its id or number; a moved node's old id resolves through `moved`) with its tab, or nulls
        public (Tab Tab, Node Node) Find(string idOrNumber)
        {
            string id = idOrNumber;
            foreach (var (fromId, now) in Moved)
                if (fromId == id) id = now;
            foreach (var tab in Tabs)
                foreach (var node in Walk(tab.Nodes))
                    if (node.Id == id || node.Number == id) return (tab, node);
            return (null, null);
        }

        // Every row of a node with its nested rows, depth first
        public static IEnumerable<Row> AllRows(IEnumerable<Row> rows)
        {
            foreach (var r in rows)
            {
                yield return r;
                foreach (var sub in AllRows(r.Rows)) yield return sub;
            }
        }

        private static IEnumerable<Node> Walk(IEnumerable<Node> nodes)
        {
            foreach (var n in nodes)
            {
                yield return n;
                foreach (var sub in Walk(n.Nodes)) yield return sub;
            }
        }

        private static Node ReadNode(JsonObject o)
        {
            var node = new Node
            {
                Id = Str(o, "id"), Number = Str(o, "number"), Name = Str(o, "name"), Status = Str(o, "status"), Block = Str(o, "block"),
                Sub = Str(o, "sub"), Help = Str(o, "help"), UnityTool = Str(o, "unityTool"), Flag = Str(o, "flag"),
            };
            if (o.Get("list") is JsonObject list)
            {
                node.ListItems = Str(list, "items");
                if (list.Get("counts") is JsonArray counts && counts.Items.Count == 2)
                {
                    node.CountOne = (counts.Items[0] as JsonString)?.Value ?? "";
                    node.CountMany = (counts.Items[1] as JsonString)?.Value ?? "";
                }
            }
            foreach (var p in Items(o, "parts"))
                node.Parts.Add(new Part { Id = Str(p, "id"), Name = Str(p, "name"), Status = Str(p, "status"), Flag = Str(p, "flag"), Block = Str(p, "block") });
            node.Rows.AddRange(Items(o, "rows").Select(r => ReadRow(r, "")));
            node.Nodes.AddRange(Items(o, "nodes").Select(ReadNode));
            return node;
        }

        private static Row ReadRow(JsonObject o, string parentPart)
        {
            string part = Str(o, "part");
            var row = new Row
            {
                Id = Str(o, "id"), Name = Str(o, "name"), Part = part != "" ? part : parentPart, To = Str(o, "to"), Status = Str(o, "status"),
                Flag = Str(o, "flag"), Help = Str(o, "help"), Kind = Str(o, "kind"), Block = Str(o, "block"), Data = Str(o, "data"),
                Field = Str(o, "field"), Source = Str(o, "source"), Cell = Str(o, "cell"), Shows = Str(o, "shows"), Default = Text(o.Get("default")),
            };
            foreach (var option in Items(o, "options")) row.Options.Add(new Option(Str(option, "key"), Str(option, "name")));
            if (o.Get("range") is JsonObject range)
                row.Range = new Range { Min = Num(range, "min"), Max = Num(range, "max"), Step = Num(range, "step"), Unit = Str(range, "unit") };
            row.Rows.AddRange(Items(o, "rows").Select(r => ReadRow(r, row.Part)));
            return row;
        }

        private static IEnumerable<JsonObject> Items(JsonObject o, string key) =>
            o.Get(key) is JsonArray a ? a.Items.OfType<JsonObject>() : Enumerable.Empty<JsonObject>();

        private static IEnumerable<string> Strings(JsonObject o, string key) =>
            o.Get(key) is JsonArray a ? a.Items.OfType<JsonString>().Select(s => s.Value) : Enumerable.Empty<string>();

        private static string Str(JsonObject o, string key) => (o.Get(key) as JsonString)?.Value ?? "";

        private static double Num(JsonObject o, string key) => o.Get(key) is JsonNumber n ? n.Value : 0d;

        // A typed value as text: a string as it is, a number in the invariant culture, a bool as true / false; null when absent
        private static string Text(JsonNode node) => node switch
        {
            JsonString s => s.Value,
            JsonNumber n => n.Value.ToString("R", CultureInfo.InvariantCulture),
            JsonBool b => b.Value ? "true" : "false",
            _ => null,
        };
    }
}
