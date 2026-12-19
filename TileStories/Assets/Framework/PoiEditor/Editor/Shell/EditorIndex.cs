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
    public sealed class EditorIndex
    {
        public const string ToolsTab = "tools";
        public const string StatusDecided = "decided";
        public const string StatusUnityOnly = "Unity-only";
        public const string StatusLater = "later";
        public const string FlagLab = "LAB";
        public const string FlagDev = "DEV";
        public const string KindRow = "row", KindPick = "pick", KindCue = "cue", KindMedia = "media";
        public const string KindRef = "ref", KindPassive = "passive", KindGroup = "group", KindList = "list";
        public const string CellNone = "none", CellThemeMode = "theme-mode";

        public const string ScopeApp = "app", ScopeWall = "wall", ScopeEditor = "editor";

        public static string ScopeName(string scope) => scope switch
        {
            ScopeApp => "App",
            ScopeWall => "Wall",
            ScopeEditor => "Editor",
            _ => "",
        };

        public sealed class Tab
        {
            public string Id, Number, Name, Line, Help, Shown;
            public readonly List<Node> Nodes = new List<Node>();
        }

        public sealed class Node
        {
            public string Id, Number, Name, Status, Block, Sub, Help, UnityTool, Flag, Scope, Shown;
            public string ListItems, CountOne, CountMany;
            public readonly List<Part> Parts = new List<Part>();
            public readonly List<Row> Rows = new List<Row>();
            public readonly List<Node> Nodes = new List<Node>();

            public string BlockOf(Part part) => !string.IsNullOrEmpty(part?.Block) ? part.Block : Block;

            public string BlockOf(Row row) =>
                !string.IsNullOrEmpty(row.Block) ? row.Block : BlockOf(Parts.FirstOrDefault(p => p.Id == row.Part));

            public IEnumerable<Row> RowsOf(string partId) => Rows.Where(r => r.Part == partId);
        }

        public sealed class Part
        {
            public string Id, Name, Status, Flag, Block;
            public bool Inline;
        }

        public sealed class Option
        {
            public readonly string Key, Name;
            public Option(string key, string name) { Key = key ?? ""; Name = name ?? ""; }
        }

        public sealed class Range
        {
            public double Min, Max, Step;
            public string Unit = "";
        }

        public sealed class Row
        {
            public string Id, Name, Part, To, Status, Flag;
            public string Help, Kind, Block, Data, Field, Source, Cell, Shows;
            public string CheckGroup = "", CheckSeverity = "";
            public string CheckLine = "";
            public readonly List<Option> Options = new List<Option>();
            public Range Range;
            public string Default;
            public readonly List<Row> Rows = new List<Row>();

            public bool IsValue => Kind == KindRow || Kind == KindPick || Kind == KindCue || Kind == KindMedia;
            public bool HasCell => !string.IsNullOrEmpty(Cell) && Cell != CellNone;
        }

        public readonly List<Tab> Tabs = new List<Tab>();
        public readonly List<(string FromId, string Id)> Moved = new List<(string, string)>();
        public readonly List<string> RetiredNumbers = new List<string>();
        public readonly List<string> BuiltBlocks = new List<string>();
        public readonly List<string> IndexParts = new List<string>();
        public readonly Dictionary<string, string> ScopeHelp = new Dictionary<string, string>();
        public string IndexVersion = "";

        private static EditorIndex _shared;

        public static EditorIndex Shared => _shared ??= Load(EditorPaths.EditorIndex);

        public static EditorIndex Load(string path) => Parse(File.ReadAllText(path, Encoding.UTF8));

        public static EditorIndex Parse(string json)
        {
            var root = (JsonObject)JsonTree.Parse(json);
            var index = new EditorIndex { IndexVersion = Str(root, "indexVersion") };
            index.BuiltBlocks.AddRange(Strings(root, "builtBlocks"));
            index.IndexParts.AddRange(Strings(root, "indexParts"));
            index.RetiredNumbers.AddRange(Strings(root, "retiredNumbers"));
            if (root.Get("legend") is JsonObject legend && legend.Get("scope") is JsonObject scopes)
                foreach (string key in new[] { ScopeApp, ScopeWall, ScopeEditor }) index.ScopeHelp[key] = Str(scopes, key);
            foreach (var t in Items(root, "tabs"))
            {
                var tab = new Tab { Id = Str(t, "id"), Number = Str(t, "number"), Name = Str(t, "name"), Line = Str(t, "line"), Help = Str(t, "help"), Shown = Str(t, "shown") };
                tab.Nodes.AddRange(Items(t, "nodes").Select(ReadNode));
                index.Tabs.Add(tab);
            }
            foreach (var m in Items(root, "moved"))
                if (Str(m, "fromId") != "" && Str(m, "id") != "") index.Moved.Add((Str(m, "fromId"), Str(m, "id")));
            return index;
        }

        public Tab TabOf(string id) => Tabs.FirstOrDefault(t => t.Id == id);

        public IEnumerable<Node> AllNodes() => Tabs.SelectMany(t => Walk(t.Nodes));

        public (Tab Tab, Node Node) Find(string id)
        {
            foreach (var (fromId, now) in Moved)
                if (fromId == id) id = now;
            foreach (var tab in Tabs)
                foreach (var node in Walk(tab.Nodes))
                    if (node.Id == id) return (tab, node);
            return (null, null);
        }

        public string NumberOf(string id) => Find(id).Node?.Number ?? id;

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
                Sub = Str(o, "sub"), Help = Str(o, "help"), UnityTool = Str(o, "unityTool"), Flag = Str(o, "flag"), Scope = Str(o, "scope"), Shown = Str(o, "shown"),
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
                node.Parts.Add(new Part { Id = Str(p, "id"), Name = Str(p, "name"), Status = Str(p, "status"), Flag = Str(p, "flag"), Block = Str(p, "block"),
                    Inline = p.Get("inline") is JsonBool inline && inline.Value });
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
            foreach (var option in Items(o, "options")) row.Options.Add(new Option(Text(option.Get("key")), Str(option, "name")));
            if (o.Get("check") is JsonObject check)
            {
                row.CheckGroup = Str(check, "group");
                row.CheckSeverity = Str(check, "severity");
                row.CheckLine = Str(check, "line");
            }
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

        private static string Text(JsonNode node) => node switch
        {
            JsonString s => s.Value,
            JsonNumber n => n.Value.ToString("R", CultureInfo.InvariantCulture),
            JsonBool b => b.Value ? "true" : "false",
            _ => null,
        };
    }
}
