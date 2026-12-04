using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEditor;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The Data records' declared cell fields ([Scoped]), read once into one ScopeDeclarations (a field's path: "<Type>.<field>"), and
    // the scope bar's one generic provider: it walks the window's documents and yields every declared field that is set (a cell with
    // a value), its path "<family id>.<field>.<index>..." ("time.axes.0.stops.2.name"). A type whose owner registered its own
    // provider (the theme's knobs: DesignRows) is skipped, so no field is counted twice. Only the fields and lists that can reach a
    // declared field are walked.
    public static class ScopedFields
    {
        private static ScopeDeclarations _declarations;
        private static Dictionary<string, ScopeField> _byField;
        private static readonly HashSet<Type> Owned = new HashSet<Type>();
        private static readonly Dictionary<Type, bool> Reaches = new Dictionary<Type, bool>();
        // Per type: its public instance fields and each one's declaration (null: none), read once (the bar walks every event)
        private static readonly Dictionary<Type, (FieldInfo[] Fields, ScopeField[] Declared)> Plans = new Dictionary<Type, (FieldInfo[], ScopeField[])>();
        private static WallDocumentFamilyRegistry _families;

        [InitializeOnLoadMethod]
        private static void JoinTheBar() => ScopeBar.FieldSources.Add(Values);

        // Every [Scoped] field of the loaded assemblies, as declarations
        public static ScopeDeclarations Declarations
        {
            get { Read(); return _declarations; }
        }

        // The declaration of one field, or null when it carries none
        public static ScopeField FieldOf(FieldInfo field)
        {
            Read();
            return field != null && _byField.TryGetValue(KeyOf(field), out var found) ? found : null;
        }

        // A type whose owner yields its cells through its own provider: the generic one skips it
        public static void OwnProvider(Type type)
        {
            if (type != null && Owned.Add(type)) Reaches.Clear();
        }

        // The window's documents: each family's (a config-node family's object once, however many families share it)
        public static IEnumerable<ScopeFieldValue> Values(EditorPartContext ctx)
        {
            _families ??= AppDocumentFamilies.Build();
            var seen = new HashSet<object>(Same.Instance);
            var result = new List<ScopeFieldValue>();
            foreach (var family in _families.All)
            {
                if (family.IsFolder) continue;
                var document = ctx.Document<object>(family.Id);
                if (document != null) Walk(family.Id, document, seen, result);
            }
            return result;
        }

        // One document's declared fields that are set
        public static List<ScopeFieldValue> Walk(string root, object document)
        {
            var result = new List<ScopeFieldValue>();
            Walk(root, document, new HashSet<object>(Same.Instance), result);
            return result;
        }

        private static void Walk(string path, object value, HashSet<object> seen, List<ScopeFieldValue> result)
        {
            if (value == null || !CanReach(value.GetType()) || !seen.Add(value)) return;
            var plan = PlanOf(value.GetType());
            for (int f = 0; f < plan.Fields.Length; f++)
            {
                var info = plan.Fields[f];
                var held = info.GetValue(value);
                if (held == null) continue;
                var declared = plan.Declared[f];
                if (declared != null)
                {
                    if (held is List<ScopeCell> cells && cells.Any(c => c != null && !string.IsNullOrEmpty(c.value)))
                        result.Add(new ScopeFieldValue(path + "." + info.Name, declared, cells));
                    continue;
                }
                // - a path is built only for what can hold a declared field
                if (held is IList list)
                {
                    for (int i = 0; i < list.Count; i++)
                        if (list[i] != null && CanReach(list[i].GetType())) Walk(path + "." + info.Name + "." + i, list[i], seen, result);
                    continue;
                }
                if (CanReach(held.GetType())) Walk(path + "." + info.Name, held, seen, result);
            }
        }

        private static (FieldInfo[] Fields, ScopeField[] Declared) PlanOf(Type type)
        {
            if (Plans.TryGetValue(type, out var plan)) return plan;
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
            plan = (fields, fields.Select(FieldOf).ToArray());
            Plans[type] = plan;
            return plan;
        }

        // Whether a type holds a declared field, itself or below (a list's item type counts); owned types never
        private static bool CanReach(Type type)
        {
            if (type == null || type == typeof(string) || type.IsPrimitive || type.IsEnum || Owned.Contains(type)) return false;
            if (Reaches.TryGetValue(type, out var known)) return known;
            Reaches[type] = false;
            bool reaches = false;
            foreach (var info in type.GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                if (FieldOf(info) != null) { reaches = true; break; }
                var t = info.FieldType;
                if (t.IsGenericType && typeof(IList).IsAssignableFrom(t)) t = t.GetGenericArguments()[0];
                else if (t.IsArray) t = t.GetElementType();
                if (t != type && CanReach(t)) { reaches = true; break; }
            }
            Reaches[type] = reaches;
            return reaches;
        }

        private static void Read()
        {
            if (_declarations != null) return;
            var declarations = new ScopeDeclarations();
            var byField = new Dictionary<string, ScopeField>(StringComparer.Ordinal);
            foreach (var info in TypeCache.GetFieldsWithAttribute<ScopedAttribute>())
            {
                var field = info.GetCustomAttribute<ScopedAttribute>().Field(info.DeclaringType.Name + "." + info.Name);
                declarations.Declare(field);
                byField[KeyOf(info)] = field;
            }
            _declarations = declarations;
            _byField = byField;
        }

        // A field by its declaring type and name (an inherited field reflected from a subtype is the same field)
        private static string KeyOf(FieldInfo info) => info.DeclaringType.AssemblyQualifiedName + "|" + info.Name;

        private sealed class Same : IEqualityComparer<object>
        {
            public static readonly Same Instance = new Same();
            public new bool Equals(object a, object b) => ReferenceEquals(a, b);
            public int GetHashCode(object o) => RuntimeHelpers.GetHashCode(o);
        }
    }
}
