using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace TileStories.Wall
{
    // One value of a JSON document, as the wall's data files hold it. A number keeps its text, so a document read and written
    // back changes nothing it did not mean to change; objects keep their keys' order (the writers decide the order they print).
    public abstract class JsonNode
    {
        // The compact text of this value (no spaces, keys in their stored order): JsonUtility reads it
        public string ToCompact()
        {
            var sb = new StringBuilder();
            JsonTree.WriteCompact(this, sb);
            return sb.ToString();
        }
    }

    public sealed class JsonObject : JsonNode
    {
        private readonly List<KeyValuePair<string, JsonNode>> _members = new List<KeyValuePair<string, JsonNode>>();

        public IReadOnlyList<KeyValuePair<string, JsonNode>> Members => _members;
        public int Count => _members.Count;
        public IEnumerable<string> Keys => _members.Select(m => m.Key);

        // The value under key, or null
        public JsonNode Get(string key)
        {
            int i = IndexOf(key);
            return i < 0 ? null : _members[i].Value;
        }

        public bool Has(string key) => IndexOf(key) >= 0;

        // Set key to value (in place when the key exists, else at the end)
        public void Set(string key, JsonNode value)
        {
            int i = IndexOf(key);
            if (i < 0) _members.Add(new KeyValuePair<string, JsonNode>(key, value));
            else _members[i] = new KeyValuePair<string, JsonNode>(key, value);
        }

        public bool Remove(string key)
        {
            int i = IndexOf(key);
            if (i < 0) return false;
            _members.RemoveAt(i);
            return true;
        }

        private int IndexOf(string key)
        {
            for (int i = 0; i < _members.Count; i++)
                if (_members[i].Key == key) return i;
            return -1;
        }
    }

    public sealed class JsonArray : JsonNode
    {
        public readonly List<JsonNode> Items = new List<JsonNode>();
    }

    public sealed class JsonString : JsonNode
    {
        public readonly string Value;
        public JsonString(string value) { Value = value ?? ""; }
    }

    public sealed class JsonNumber : JsonNode
    {
        // The number exactly as written ("2", "0.72", "-1.9300001")
        public readonly string Text;
        public JsonNumber(string text) { Text = text; }
        public double Value => double.Parse(Text, NumberStyles.Float, CultureInfo.InvariantCulture);
    }

    public sealed class JsonBool : JsonNode
    {
        public readonly bool Value;
        public JsonBool(bool value) { Value = value; }
    }

    public sealed class JsonNull : JsonNode
    {
    }

    // The wall data's JSON reader and writers: Parse (any valid JSON text), the compact form (what JsonUtility reads and the bake
    // ships) and the canonical form of a data file (`_6.3_M1_Data_Kit/files.md`: header first, then the keys sorted ordinally,
    // 2-space indent, LF, a trailing newline, non-ASCII written as is). Pure.
    public static class JsonTree
    {
        // The keys that open every data file, in this order
        public static readonly string[] HeaderKeys = { "format", "version", "id" };

        // Read one JSON text; throws FormatException with the offset on a malformed text
        public static JsonNode Parse(string text)
        {
            int i = 0;
            var node = ReadValue(text, ref i);
            SkipSpace(text, ref i);
            if (i != text.Length) throw new FormatException("JSON: unexpected text at " + i);
            return node;
        }

        // The canonical text of a data file
        public static string Canonical(JsonNode node)
        {
            var sb = new StringBuilder();
            WriteCanonical(node, 0, sb);
            sb.Append('\n');
            return sb.ToString();
        }

        // The keys of an object in canonical order: the header keys present, then the rest sorted ordinally
        public static IEnumerable<string> CanonicalKeyOrder(IEnumerable<string> keys)
        {
            var list = keys.ToList();
            return HeaderKeys.Where(list.Contains).Concat(list.Where(k => !HeaderKeys.Contains(k)).OrderBy(k => k, StringComparer.Ordinal));
        }

        internal static void WriteCompact(JsonNode node, StringBuilder sb)
        {
            switch (node)
            {
                case JsonObject o:
                    sb.Append('{');
                    for (int i = 0; i < o.Members.Count; i++)
                    {
                        if (i > 0) sb.Append(',');
                        WriteString(o.Members[i].Key, sb);
                        sb.Append(':');
                        WriteCompact(o.Members[i].Value, sb);
                    }
                    sb.Append('}');
                    break;
                case JsonArray a:
                    sb.Append('[');
                    for (int i = 0; i < a.Items.Count; i++)
                    {
                        if (i > 0) sb.Append(',');
                        WriteCompact(a.Items[i], sb);
                    }
                    sb.Append(']');
                    break;
                default:
                    WriteScalar(node, sb);
                    break;
            }
        }

        private static void WriteCanonical(JsonNode node, int indent, StringBuilder sb)
        {
            string pad = new string(' ', indent * 2), pad1 = new string(' ', indent * 2 + 2);
            switch (node)
            {
                case JsonObject o:
                    if (o.Count == 0) { sb.Append("{}"); return; }
                    sb.Append("{\n");
                    bool first = true;
                    foreach (string key in CanonicalKeyOrder(o.Keys))
                    {
                        if (!first) sb.Append(",\n");
                        first = false;
                        sb.Append(pad1);
                        WriteString(key, sb);
                        sb.Append(": ");
                        WriteCanonical(o.Get(key), indent + 1, sb);
                    }
                    sb.Append('\n').Append(pad).Append('}');
                    return;
                case JsonArray a:
                    if (a.Items.Count == 0) { sb.Append("[]"); return; }
                    sb.Append("[\n");
                    for (int i = 0; i < a.Items.Count; i++)
                    {
                        if (i > 0) sb.Append(",\n");
                        sb.Append(pad1);
                        WriteCanonical(a.Items[i], indent + 1, sb);
                    }
                    sb.Append('\n').Append(pad).Append(']');
                    return;
                default:
                    WriteScalar(node, sb);
                    return;
            }
        }

        private static void WriteScalar(JsonNode node, StringBuilder sb)
        {
            switch (node)
            {
                case JsonString s: WriteString(s.Value, sb); break;
                case JsonNumber n: sb.Append(n.Text); break;
                case JsonBool b: sb.Append(b.Value ? "true" : "false"); break;
                default: sb.Append("null"); break;
            }
        }

        // A string with only the escapes JSON needs; every other character (non-ASCII too) as is
        private static void WriteString(string s, StringBuilder sb)
        {
            sb.Append('"');
            foreach (char ch in s)
            {
                switch (ch)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (ch < 0x20) sb.Append("\\u").Append(((int)ch).ToString("x4"));
                        else sb.Append(ch);
                        break;
                }
            }
            sb.Append('"');
        }

        private static JsonNode ReadValue(string t, ref int i)
        {
            SkipSpace(t, ref i);
            if (i >= t.Length) throw new FormatException("JSON: unexpected end");
            char c = t[i];
            if (c == '{') return ReadObject(t, ref i);
            if (c == '[') return ReadArray(t, ref i);
            if (c == '"') return new JsonString(ReadString(t, ref i));
            if (Starts(t, i, "true")) { i += 4; return new JsonBool(true); }
            if (Starts(t, i, "false")) { i += 5; return new JsonBool(false); }
            if (Starts(t, i, "null")) { i += 4; return new JsonNull(); }
            int start = i;
            while (i < t.Length && "+-0123456789.eE".IndexOf(t[i]) >= 0) i++;
            if (i == start) throw new FormatException("JSON: unexpected '" + c + "' at " + i);
            return new JsonNumber(t.Substring(start, i - start));
        }

        private static JsonObject ReadObject(string t, ref int i)
        {
            var o = new JsonObject();
            i++;
            SkipSpace(t, ref i);
            if (i < t.Length && t[i] == '}') { i++; return o; }
            while (true)
            {
                SkipSpace(t, ref i);
                if (i >= t.Length || t[i] != '"') throw new FormatException("JSON: a key expected at " + i);
                string key = ReadString(t, ref i);
                SkipSpace(t, ref i);
                if (i >= t.Length || t[i] != ':') throw new FormatException("JSON: ':' expected at " + i);
                i++;
                o.Set(key, ReadValue(t, ref i));
                SkipSpace(t, ref i);
                if (i < t.Length && t[i] == ',') { i++; continue; }
                if (i < t.Length && t[i] == '}') { i++; return o; }
                throw new FormatException("JSON: ',' or '}' expected at " + i);
            }
        }

        private static JsonArray ReadArray(string t, ref int i)
        {
            var a = new JsonArray();
            i++;
            SkipSpace(t, ref i);
            if (i < t.Length && t[i] == ']') { i++; return a; }
            while (true)
            {
                a.Items.Add(ReadValue(t, ref i));
                SkipSpace(t, ref i);
                if (i < t.Length && t[i] == ',') { i++; continue; }
                if (i < t.Length && t[i] == ']') { i++; return a; }
                throw new FormatException("JSON: ',' or ']' expected at " + i);
            }
        }

        private static string ReadString(string t, ref int i)
        {
            var sb = new StringBuilder();
            i++;
            while (i < t.Length)
            {
                char c = t[i++];
                if (c == '"') return sb.ToString();
                if (c != '\\') { sb.Append(c); continue; }
                char e = t[i++];
                switch (e)
                {
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'u': sb.Append((char)Convert.ToInt32(t.Substring(i, 4), 16)); i += 4; break;
                    default: sb.Append(e); break;
                }
            }
            throw new FormatException("JSON: unterminated string");
        }

        private static void SkipSpace(string t, ref int i)
        {
            while (i < t.Length && char.IsWhiteSpace(t[i])) i++;
        }

        private static bool Starts(string t, int i, string word) => string.CompareOrdinal(t, i, word, 0, word.Length) == 0;
    }
}
