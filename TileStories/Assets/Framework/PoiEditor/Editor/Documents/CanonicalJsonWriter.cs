using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The canonical text of the wall's data files (`_6.3_M1_Data_Kit/files.md`, the C# twin of livingroom_split.py's writer; its
    // sample_output/Data is this writer's golden file):
    //   - a field equal to its C# initializer is dropped, recursively: a key against the same path of a fresh WallConfigData, a
    //     list element's fields against a fresh element (an element equal to a fresh one is kept whole, as the Python reference);
    //   - every float in the shortest decimal that reads back to the same float32, positional, ".0" when integral;
    //   - the header first, then the keys sorted, 2-space indent, LF (JsonTree.Canonical).
    // A node file left with nothing but its header is not written (it means "every field at its default"); wall.json always is.
    public static class CanonicalJsonWriter
    {
        private static readonly ConcurrentDictionary<Type, JsonNode> DefaultTrees = new ConcurrentDictionary<Type, JsonNode>();

        // Every file's canonical text, by its path under Data/
        public static SortedDictionary<string, string> Texts(WallDataSplit split)
        {
            var texts = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var file in split.Files)
            {
                var doc = DropDefaults(file.Key, file.Value);
                bool onlyHeader = doc.Keys.All(k => JsonTree.HeaderKeys.Contains(k));
                if (onlyHeader && file.Key != WallDataFileMap.WallFile) continue;
                texts[file.Key] = JsonTree.Canonical(doc);
            }
            return texts;
        }

        // One file's tree without its default values (a node file by its map row, a place file as a POIData)
        public static JsonObject DropDefaults(string filePath, JsonObject doc)
        {
            var row = WallDataFileMap.NodeFiles.FirstOrDefault(f => f.Path == filePath);
            var root = DefaultTree(typeof(WallConfigData)) as JsonObject;
            var output = new JsonObject();
            foreach (var member in doc.Members)
            {
                if (JsonTree.HeaderKeys.Contains(member.Key) || member.Key == WallDataFileMap.PlaceOrderKey)
                {
                    output.Set(member.Key, member.Value);
                    continue;
                }
                Type type;
                JsonNode fallback;
                if (row != null)
                {
                    string path = row.Keys.First(k => k.FileKey == member.Key).ModelPath;
                    type = PathType(typeof(WallConfigData), path);
                    fallback = WallDataFiles.GetPath(root, path);
                }
                else
                {
                    var field = SerializedField(typeof(POIData), member.Key);
                    if (field == null) { output.Set(member.Key, member.Value); continue; }
                    type = field.FieldType;
                    fallback = (DefaultTree(typeof(POIData)) as JsonObject)?.Get(member.Key);
                }
                var value = Drop(Normalise(member.Value, type), type, fallback, out bool isDefault);
                if (!isDefault) output.Set(member.Key, value);
            }
            return output;
        }

        // A record family's canonical text (a family born with its own record, as the wall's time): its header from the family (id
        // and version, never the record's own header fields), then its fields without their defaults
        public static string RecordText(object record, WallDocumentFamily family)
        {
            var type = record.GetType();
            var tree = (JsonObject)Drop(Normalise(JsonTree.Parse(JsonUtility.ToJson(record)), type), type, null, out _);
            var doc = new JsonObject();
            doc.Set("format", new JsonString(family.Id));
            doc.Set("version", new JsonNumber(family.Version.ToString(CultureInfo.InvariantCulture)));
            foreach (var member in tree.Members)
                if (member.Key != "format" && member.Key != "version") doc.Set(member.Key, member.Value);
            return JsonTree.Canonical(doc);
        }

        // A whole record's tree without its default values (the bake's compact copy: JsonUtility restores each dropped field on read)
        internal static JsonObject WithoutDefaults(object record)
        {
            var type = record.GetType();
            return (JsonObject)Drop(Normalise(JsonTree.Parse(JsonUtility.ToJson(record)), type), type, null, out _);
        }

        // The shortest decimal that reads back to the same float32, positional, ".0" when integral (0 and -0 are "0.0")
        public static string FloatText(float value)
        {
            if (value == 0f) return "0.0";
            string shortest = null;
            for (int digits = 1; digits <= 9; digits++)
            {
                shortest = ((double)value).ToString("G" + digits, CultureInfo.InvariantCulture);
                if ((float)double.Parse(shortest, NumberStyles.Float, CultureInfo.InvariantCulture) == value) break;
            }
            string positional = decimal.Parse(shortest, NumberStyles.Float, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            return positional.Contains(".") ? positional : positional + ".0";
        }

        // value without the fields equal to their default; isDefault when the whole value equals it
        private static JsonNode Drop(JsonNode value, Type type, JsonNode fallback, out bool isDefault)
        {
            if (fallback != null && Same(value, Normalise(fallback, type))) { isDefault = true; return value; }
            isDefault = false;
            if (value is JsonObject obj && IsRecord(type))
            {
                var output = new JsonObject();
                var defaults = fallback as JsonObject ?? DefaultTree(type) as JsonObject;
                foreach (var member in obj.Members)
                {
                    var field = SerializedField(type, member.Key);
                    if (field == null) { output.Set(member.Key, member.Value); continue; }
                    var child = Drop(member.Value, field.FieldType, defaults?.Get(member.Key), out bool childDefault);
                    if (!childDefault) output.Set(member.Key, child);
                }
                return output;
            }
            if (value is JsonArray array && ElementType(type) is Type element && IsRecord(element))
            {
                var output = new JsonArray();
                foreach (var item in array.Items) output.Items.Add(Drop(item, element, DefaultTree(element), out _));
                return output;
            }
            return value;
        }

        // Every float of value rewritten in its shortest float32 form, following the model's field types
        private static JsonNode Normalise(JsonNode value, Type type)
        {
            if (value is JsonNumber number && (type == typeof(float) || type == typeof(double)))
                return new JsonNumber(FloatText((float)number.Value));
            if (value is JsonObject obj && IsRecord(type))
            {
                var output = new JsonObject();
                foreach (var member in obj.Members)
                {
                    var field = SerializedField(type, member.Key);
                    output.Set(member.Key, field == null ? member.Value : Normalise(member.Value, field.FieldType));
                }
                return output;
            }
            if (value is JsonArray array && ElementType(type) is Type element)
            {
                var output = new JsonArray();
                foreach (var item in array.Items) output.Items.Add(Normalise(item, element));
                return output;
            }
            return value;
        }

        private static bool Same(JsonNode a, JsonNode b) => a.ToCompact() == b.ToCompact();

        // A fresh instance of type as JsonUtility writes it (its initializers)
        private static JsonNode DefaultTree(Type type) =>
            DefaultTrees.GetOrAdd(type, t => JsonTree.Parse(JsonUtility.ToJson(Activator.CreateInstance(t))));

        // The model type at a dotted path from root
        internal static Type PathType(Type root, string path)
        {
            var type = root;
            foreach (string part in path.Split('.'))
                type = SerializedField(type, part)?.FieldType ?? throw new ArgumentException("no field " + part + " in " + type.Name);
            return type;
        }

        // The field JsonUtility writes under name: public or [SerializeField], not static, not [NonSerialized]
        internal static FieldInfo SerializedField(Type type, string name)
        {
            var field = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field == null || field.IsNotSerialized) return null;
            return field.IsPublic || field.IsDefined(typeof(SerializeField), true) ? field : null;
        }

        internal static Type ElementType(Type type)
        {
            if (type.IsArray) return type.GetElementType();
            if (type.IsGenericType && typeof(IList).IsAssignableFrom(type)) return type.GetGenericArguments()[0];
            return null;
        }

        // A record JsonUtility writes as an object (a [Serializable] class or struct, a Unity vector or colour)
        private static bool IsRecord(Type type) =>
            !type.IsPrimitive && !type.IsEnum && type != typeof(string) && type != typeof(decimal) && ElementType(type) == null;
    }
}
