using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TileStories.Wall
{
    // One wall document family: its file or item folder, record, version, owner and scope.
    // The file or folder is under Apps/<Wall>/Data/, in its scope's folder (WallDocumentScopes.Folder).
    // A domain adds a document by registering one family (<Domain>Registrations.Register); AppShell composes the registry
    // (AppDocumentFamilies.Build) for the Editor, the bake and the tests. The store, the validator, the baker and the live push read
    // the registry; a file under Data/ with no family is a finding (WallDocumentFamilyRegistry.Unowned). Inert: data only, the
    // Editor-side rules of a family are found by its id (IWallDocumentRules).

    // Who a document belongs to: the wall, or the app around every wall (the App tab's files, under Data/app/ while one app is one wall)
    public enum WallDocumentScope { Wall, App }

    // Where each scope's documents live under Data/: the one rule (WallDocumentFamilyTests holds every family to it)
    public static class WallDocumentScopes
    {
        // The scope's folder under Data/ ("app" for the App tab's files; "" = Data/ itself for the wall's)
        public static string Folder(WallDocumentScope scope) => scope == WallDocumentScope.App ? "app" : "";

        // True when a family's path sits in its scope's folder (an App file under app/, a Wall file outside it)
        public static bool InItsFolder(WallDocumentFamily family)
        {
            string app = Folder(WallDocumentScope.App) + "/";
            bool underApp = family.Path.StartsWith(app, StringComparison.Ordinal);
            return family.Scope == WallDocumentScope.App ? underApp : !underApp;
        }
    }

    // How a family is held: a node file or an item folder of the wall's config (WallConfigData through WallDataFileMap), a
    // record of its own (one file, one record type), or a folder of records (one file per item, each one record: zones/<id>.json)
    public enum WallDocumentKind { ConfigNode, ConfigItems, Record, RecordItems }

    public class WallDocumentFamily
    {
        // The family's id: the `format` of its files ("time", "markers", "place")
        public readonly string Id;
        // Its file under Data/ ("time.json"), or its item folder ("places")
        public readonly string Path;
        public readonly WallDocumentKind Kind;
        // The record a file reads into (null for the config's families: WallConfigData holds them; an item's for a folder of records)
        public readonly Type RecordType;
        // The version its files are written at
        public readonly int Version;
        // The domain that owns it ("WallTime")
        public readonly string Owner;
        public readonly WallDocumentScope Scope;

        protected WallDocumentFamily(string id, string path, WallDocumentKind kind, Type recordType, int version, string owner, WallDocumentScope scope)
        {
            Id = id;
            Path = path;
            Kind = kind;
            RecordType = recordType;
            Version = version;
            Owner = owner;
            Scope = scope;
        }

        // A node file of the wall's config
        public static WallDocumentFamily ConfigNode(string id, string file, int version, string owner, WallDocumentScope scope) =>
            new WallDocumentFamily(id, file, WallDocumentKind.ConfigNode, null, version, owner, scope);

        // An item folder of the wall's config (one file per item, its id the file's name)
        public static WallDocumentFamily ConfigItems(string id, string folder, int version, string owner, WallDocumentScope scope) =>
            new WallDocumentFamily(id, folder, WallDocumentKind.ConfigItems, null, version, owner, scope);

        // True for the families WallConfigData holds
        public bool IsConfig => Kind == WallDocumentKind.ConfigNode || Kind == WallDocumentKind.ConfigItems;
        // True for a folder of items (the config's places, or a folder of records)
        public bool IsFolder => Kind == WallDocumentKind.ConfigItems || Kind == WallDocumentKind.RecordItems;
        // True for a folder of records: in memory one List of its records, one file per item
        public bool IsRecordItems => Kind == WallDocumentKind.RecordItems;

        // An item's file key under Data/ ("zones/<id>.json")
        public string ItemKey(string itemId) => Path + "/" + itemId + ".json";

        // The item id a key of this folder names ("zones/sec_1.json" -> "sec_1"), or null when the key is not one of its items
        public string ItemIdOf(string key) => IsFolder && Owns(key) ? key.Substring(Path.Length + 1, key.Length - Path.Length - 1 - ".json".Length) : null;

        // A folder of records' item id (its file's name); null for every other family
        public virtual string IdOfItem(object item) => null;

        // True when the document key (a path under Data/) is this family's file, or a file of its folder
        public bool Owns(string key)
        {
            if (key == null) return false;
            if (!IsFolder) return key == Path;
            return key.StartsWith(Path + "/", StringComparison.Ordinal) && key.EndsWith(".json", StringComparison.Ordinal)
                && key.IndexOf('/', Path.Length + 1) < 0;
        }

        // The family's document keys present in a data folder, in ordinal order
        public IEnumerable<string> KeysIn(string dataFolder)
        {
            if (!IsFolder) return File.Exists(System.IO.Path.Combine(dataFolder, Path)) ? new[] { Path } : Array.Empty<string>();
            string folder = System.IO.Path.Combine(dataFolder, Path);
            if (!Directory.Exists(folder)) return Array.Empty<string>();
            return Directory.GetFiles(folder, "*.json", SearchOption.TopDirectoryOnly)
                .Select(p => Path + "/" + System.IO.Path.GetFileName(p)).OrderBy(k => k, StringComparer.Ordinal).ToList();
        }
    }

    // A family with its own record: one file, read into T through WallSession.Documents.
    public sealed class WallDocumentFamily<T> : WallDocumentFamily where T : class, new()
    {
        public WallDocumentFamily(string id, string file, int version, string owner, WallDocumentScope scope)
            : base(id, file, WallDocumentKind.Record, typeof(T), version, owner, scope) { }
    }

    // A folder of records: one file per item (<folder>/<id>.json), each read into T; in the Editor's documents one List<T> in the
    // folder's order (its files' ordinal order). An item's id is its file's name (idOf reads it from the record).
    public sealed class WallItemsFamily<T> : WallDocumentFamily where T : class, new()
    {
        private readonly Func<T, string> _idOf;

        public WallItemsFamily(string id, string folder, int version, string owner, WallDocumentScope scope, Func<T, string> idOf)
            : base(id, folder, WallDocumentKind.RecordItems, typeof(T), version, owner, scope) => _idOf = idOf;

        public override string IdOfItem(object item) => item is T t ? _idOf(t) ?? "" : null;
    }

    // The wall's document families, composed by AppShell (AppDocumentFamilies.Build) from each domain's Register
    public sealed class WallDocumentFamilyRegistry
    {
        private readonly List<WallDocumentFamily> _families = new List<WallDocumentFamily>();

        public IReadOnlyList<WallDocumentFamily> All => _families;
        public IEnumerable<WallDocumentFamily> Records => _families.Where(f => !f.IsConfig);

        // Add one family; throws naming both when it shares an id or a path with one already added
        public void Add(WallDocumentFamily family)
        {
            var problems = Problems(_families.Append(family));
            if (problems.Count > 0) throw new InvalidOperationException("[WallData] " + string.Join("; ", problems));
            _families.Add(family);
        }

        // The family that owns a document key, or null
        public WallDocumentFamily FamilyOf(string key) => _families.FirstOrDefault(f => f.Owns(key));

        // What is wrong with a list of families: two with one id, two claiming one file or folder
        public static List<string> Problems(IEnumerable<WallDocumentFamily> families)
        {
            var list = families.ToList();
            var problems = new List<string>();
            for (int i = 0; i < list.Count; i++)
                for (int j = i + 1; j < list.Count; j++)
                {
                    if (list[i].Id == list[j].Id)
                        problems.Add("two document families share the id '" + list[i].Id + "' (" + list[i].Owner + ", " + list[j].Owner + ")");
                    if (Overlap(list[i], list[j]))
                        problems.Add("the families '" + list[i].Id + "' and '" + list[j].Id + "' both claim " + list[i].Path);
                }
            return problems;
        }

        // The document keys no family owns, in the order given
        public static List<string> Unowned(IEnumerable<WallDocumentFamily> families, IEnumerable<string> keys)
        {
            var list = families.ToList();
            return keys.Where(k => !list.Any(f => f.Owns(k))).ToList();
        }

        // The families that own a document key (one, for every file of a healthy wall)
        public static List<WallDocumentFamily> Owners(IEnumerable<WallDocumentFamily> families, string key) =>
            families.Where(f => f.Owns(key)).ToList();

        private static bool Overlap(WallDocumentFamily a, WallDocumentFamily b)
        {
            if (a.Path == b.Path) return true;
            return a.Owns(b.Path) || b.Owns(a.Path);
        }
    }
}
