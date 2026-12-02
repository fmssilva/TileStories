using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The POI Editor's one tree as data (PoiEditor/EditorIndex.json, `_6.1_Editor_Index/README.md` "The JSON's shape"): its tabs, their
    // nodes (nested once: 3.1 holds 3.1.1-3.1.6) and each node's parts and rows. Read with JsonTree (the nodes and rows nest, which
    // JsonUtility cannot read), only the fields the window and its tests use. Plain C#: the outline draws it, the part registry and
    // EditorPartRegistryTests check it.
    public sealed class EditorIndex
    {
        public const string ToolsTab = "tools";
        public const string StatusDecided = "decided";
        public const string StatusUnityOnly = "Unity-only";
        public const string FlagLab = "LAB";
        public const string FlagDev = "DEV";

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
        }

        public sealed class Part
        {
            public string Id, Name, Status, Flag;
        }

        public sealed class Row
        {
            public string Id, Name, Part, To, Status, Flag;
            public readonly List<Row> Rows = new List<Row>();
        }

        public readonly List<Tab> Tabs = new List<Tab>();
        // Each moved node's old id and its id now (the index's `moved` entries that carry both)
        public readonly List<(string FromId, string Id)> Moved = new List<(string, string)>();
        public string IndexVersion = "";

        private static EditorIndex _shared;

        // The project's index, read once per domain reload (the window draws from it every repaint)
        public static EditorIndex Shared => _shared ??= Load(EditorPaths.EditorIndex);

        public static EditorIndex Load(string path) => Parse(File.ReadAllText(path, Encoding.UTF8));

        public static EditorIndex Parse(string json)
        {
            var root = (JsonObject)JsonTree.Parse(json);
            var index = new EditorIndex { IndexVersion = Str(root, "indexVersion") };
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
                node.Parts.Add(new Part { Id = Str(p, "id"), Name = Str(p, "name"), Status = Str(p, "status"), Flag = Str(p, "flag") });
            node.Rows.AddRange(Items(o, "rows").Select(ReadRow));
            node.Nodes.AddRange(Items(o, "nodes").Select(ReadNode));
            return node;
        }

        private static Row ReadRow(JsonObject o)
        {
            var row = new Row { Id = Str(o, "id"), Name = Str(o, "name"), Part = Str(o, "part"), To = Str(o, "to"), Status = Str(o, "status"), Flag = Str(o, "flag") };
            row.Rows.AddRange(Items(o, "rows").Select(ReadRow));
            return row;
        }

        private static IEnumerable<JsonObject> Items(JsonObject o, string key) =>
            o.Get(key) is JsonArray a ? a.Items.OfType<JsonObject>() : Enumerable.Empty<JsonObject>();

        private static string Str(JsonObject o, string key) => (o.Get(key) as JsonString)?.Value ?? "";
    }
}
