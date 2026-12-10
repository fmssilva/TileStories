using System;
using System.Linq;
using System.Reflection;
using TileStories.Wall;

namespace TileStories.Editor
{
    // One stored field of a wall document, reached by reflection: what a generic Editor row reads and writes.
    // Owner is the object that holds it (a document, or an item a list hands in); On walks a dotted path of public fields from a
    // target, so a per-item row resolves against its item.
    public sealed class EditorField
    {
        public readonly object Owner;
        public readonly FieldInfo Info;

        private EditorField(object owner, FieldInfo info)
        {
            Owner = owner;
            Info = info;
        }

        public Type Type => Info.FieldType;
        public object Get() => Info.GetValue(Owner);
        public void Set(object value) => Info.SetValue(Owner, value);

        // Resolve "a.b.c" on a target: each step a public instance field, each holder a class instance; null with the reason else
        public static EditorField On(object target, string path, out string problem)
        {
            problem = null;
            if (target == null || string.IsNullOrEmpty(path))
            {
                problem = "no target or no path";
                return null;
            }
            var steps = path.Split('.');
            object owner = target;
            for (int i = 0; i < steps.Length; i++)
            {
                var info = owner.GetType().GetField(steps[i], BindingFlags.Public | BindingFlags.Instance);
                if (info == null)
                {
                    problem = owner.GetType().Name + " has no field '" + steps[i] + "'";
                    return null;
                }
                if (i == steps.Length - 1) return new EditorField(owner, info);
                if (info.FieldType.IsValueType)
                {
                    problem = "'" + steps[i] + "' is a struct: a field path steps through classes only";
                    return null;
                }
                owner = info.GetValue(owner);
                if (owner == null)
                {
                    problem = "'" + steps[i] + "' is empty";
                    return null;
                }
            }
            return null;
        }
    }

    // Any family's document and fields from the wall's document set, config-node families included.
    // A row's `field` is "<family id>:<the file's key path>" ("app.design:bright_light.mode", "card:sections.start"). A record
    // family resolves on its record; a config-node family maps the path's first key through WallDataFileMap to its place in the
    // config ("sections" -> card_settings.sections), so no family needs a field of its own on WallConfigData.
    //   - A `*` step names every item of a list ("app.profiles:audiences.*.traits.rewards"): the row is drawn once per item, against
    //     the item (the list drawer); the binding guard reads it on a fresh item.
    public static class WallDocumentAccess
    {
        public const string ItemMark = ".*.";

        // Whether a `field` is a row of each item of a list
        public static bool IsItemField(string field) => !string.IsNullOrEmpty(field) && field.Contains(ItemMark);

        // "app.profiles:audiences.*.traits.rewards" -> the list's field and the path on an item
        public static (string List, string ItemPath) SplitItemField(string field)
        {
            int at = field.IndexOf(ItemMark, StringComparison.Ordinal);
            return (field.Substring(0, at), field.Substring(at + ItemMark.Length));
        }

        // The type of a list field's items when they are records; null for any other field
        public static Type ItemTypeOf(EditorField list)
        {
            if (list == null || !list.Type.IsGenericType || list.Type.GetGenericTypeDefinition() != typeof(System.Collections.Generic.List<>)) return null;
            var item = list.Type.GetGenericArguments()[0];
            return item.IsClass && item != typeof(string) && item.GetConstructor(Type.EmptyTypes) != null ? item : null;
        }

        // The field a row's `field` names; null with the reason when it does not resolve
        public static EditorField Field(WallDocumentSet documents, WallDocumentFamilyRegistry families, string field, out string problem)
        {
            problem = null;
            int colon = (field ?? "").IndexOf(':');
            if (colon <= 0 || colon == field.Length - 1)
            {
                problem = "'" + field + "' is not <family id>:<key path>";
                return null;
            }
            string familyId = field.Substring(0, colon), path = field.Substring(colon + 1);
            var family = families.All.FirstOrDefault(f => f.Id == familyId);
            if (family == null)
            {
                problem = "'" + familyId + "' is no document family";
                return null;
            }
            if (!family.IsConfig)
            {
                documents.Records.TryGetValue(familyId, out var record);
                return EditorField.On(record, path, out problem);
            }
            if (family.IsFolder)
            {
                problem = "'" + familyId + "' is a folder of items: a row of an item resolves against its item";
                return null;
            }
            string key = path.Split('.')[0];
            var file = WallDataFileMap.NodeFiles.First(f => f.Family == familyId);
            var mapped = file.Keys.Where(k => k.FileKey == key).ToList();
            if (mapped.Count == 0)
            {
                problem = file.Path + " has no key '" + key + "'";
                return null;
            }
            return EditorField.On(documents.Config, mapped[0].ModelPath + path.Substring(key.Length), out problem);
        }

        // What each `field` is on a fresh wall (a new config, a fresh record per family): its type and its value there. For the
        // binding guard (EditorRowBinding).
        public static Func<string, EditorRowBinding.FieldFacts> FreshFacts(WallDocumentFamilyRegistry families)
        {
            var fresh = new WallDocumentSet { Config = new Data.WallConfigData() };
            fresh.FillMissing(families);
            return field =>
            {
                if (IsItemField(field))
                {
                    var (list, itemPath) = SplitItemField(field);
                    var itemType = ItemTypeOf(Field(fresh, families, list, out string listProblem));
                    if (itemType == null) return new EditorRowBinding.FieldFacts(null, null, listProblem ?? "'" + list + "' is no list of records");
                    var onItem = EditorField.On(Activator.CreateInstance(itemType), itemPath, out string itemProblem);
                    return onItem == null ? new EditorRowBinding.FieldFacts(null, null, itemProblem) : new EditorRowBinding.FieldFacts(onItem.Type, onItem.Get(), null);
                }
                var found = Field(fresh, families, field, out string problem);
                return found == null ? new EditorRowBinding.FieldFacts(null, null, problem) : new EditorRowBinding.FieldFacts(found.Type, found.Get(), null);
            };
        }

        // A family's document: its record, or the one object of the config every key of its file lives under (card ->
        // WallConfigData.card_settings; markers -> the config itself). Null with the reason for a family whose keys live under several.
        public static object Document(WallDocumentSet documents, WallDocumentFamilyRegistry families, string familyId, out string problem)
        {
            problem = null;
            var family = families.All.FirstOrDefault(f => f.Id == familyId);
            if (family == null)
            {
                problem = "'" + familyId + "' is no document family";
                return null;
            }
            if (!family.IsConfig)
            {
                documents.Records.TryGetValue(familyId, out var record);
                return record;
            }
            if (family.IsFolder)
            {
                problem = "'" + familyId + "' is a folder of items";
                return null;
            }
            var parents = WallDataFileMap.NodeFiles.First(f => f.Family == familyId).Keys
                .Select(k => k.ModelPath.Contains(".") ? k.ModelPath.Substring(0, k.ModelPath.LastIndexOf('.')) : "").Distinct().ToList();
            if (parents.Count != 1)
            {
                problem = "'" + familyId + "' keeps its keys under several objects (" + string.Join(", ", parents.Select(p => p == "" ? "the config" : p))
                    + "): read a field by its path";
                return null;
            }
            if (parents[0] == "") return documents.Config;
            return EditorField.On(documents.Config, parents[0], out problem)?.Get();
        }
    }
}
