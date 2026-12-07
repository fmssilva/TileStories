using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The Lab's theme.json read as a ThemeTable, plus the Lab's own resolve (the parity fixture).
    // Written by lab_src/tools/export_lab_theme.js into LabExport/ (never by hand): the table (tokens, knobs, the style catalogue with its
    // palettes, the Themes, the materials' options, the type) is what ThemeTableImport lays into the ThemeAsset; `expected` holds the Lab's
    // themeResolve of six looks, its applyTokens sheet, the cut set, the light states and each style's glass, read by the parity tests.
    public sealed class LabThemeJson
    {
        public const string Folder = "Assets/Framework/Services/Editor/Theme/LabExport";
        public const string ThemePath = Folder + "/theme.json";

        // One look the Lab resolved: its name, mode, picks (knob -> option, and text) and every token's value in the Lab's order
        public sealed class Look
        {
            public string Name, Mode;
            public Dictionary<string, string> Picks = new Dictionary<string, string>();
            public List<KeyValuePair<string, string>> Values = new List<KeyValuePair<string, string>>();
        }

        public ThemeTable Table { get; private set; }
        public readonly List<Look> Looks = new List<Look>();
        // applyTokens' rules: the selector, then "name:value" per declaration
        public readonly List<KeyValuePair<string, List<string>>> Sheet = new List<KeyValuePair<string, List<string>>>();
        public readonly List<string> CutSet = new List<string>();
        public readonly List<string> States = new List<string>();
        // style -> mode -> (opacity drawn, css, bright)
        public readonly Dictionary<string, Dictionary<string, (double op, string css, string bright)>> Glass =
            new Dictionary<string, Dictionary<string, (double, string, string)>>();
        public double GlassBright { get; private set; }

        private static LabThemeJson _cached;
        private static DateTime _cachedAt;

        // The project's theme.json, read once per change of the file
        public static LabThemeJson Load()
        {
            var at = File.GetLastWriteTimeUtc(ThemePath);
            if (_cached == null || at != _cachedAt) { _cached = Parse(File.ReadAllText(ThemePath)); _cachedAt = at; }
            return _cached;
        }

        // A theme.json text read; a missing part or an unknown kind is refused, naming it
        public static LabThemeJson Parse(string text)
        {
            var root = Obj(JsonTree.Parse(text), "theme.json");
            var th = Obj(root.Get("theme"), "theme");
            var r = new LabThemeJson();
            var t = new ThemeTable(Str(th, "key"), Str(th, "defaultMode"));
            var type = Obj(th.Get("type"), "type");
            t.Type = new ThemeTypeDef(Str(type, "displayFont"), (int)Num(type, "displayWeight"), Str(type, "bodyFont"), Str(type, "bodyMediumFont"), Str(type, "bodyBoldFont"));
            Set(t.Shared, th.Get("shared"));
            Set(t.Card, th.Get("card"));
            foreach (var m in Arr(th, "modes")) Set(t.AddMode(Str(m, "key")), Obj(m, "mode").Get("tokens"));
            foreach (var k in Arr(th, "knobs"))
            {
                var o = new KnobOptionDef(Str(k, "knob"), Str(k, "option"), State(Str(k, "state")), Str(k, "style"));
                t.Knobs.Add(o);
                Set(o.Shared, k.Get("shared"));
                foreach (var m in Arr(k, "modes")) Set(o.ModeSet(Str(m, "key")), m.Get("tokens"));
                if (k.Has("cut")) Set(o.Cut = new TokenSet(), k.Get("cut"));
            }
            foreach (var s in Arr(th, "styles"))
            {
                var d = new StyleDef(Str(s, "key"), Str(s, "name"), Str(s, "base"), Str(s, "material"), State(Str(s, "state")));
                t.StyleDefs.Add(d);
                foreach (var tk in (s.Get("palette") as JsonArray)?.Items ?? new List<JsonNode>()) d.Palette.Add(Token(Obj(tk, "palette"), TokenKind.Colours));
                Set(d.Shared, s.Get("shared"));
                foreach (var m in Arr(s, "modes")) Set(d.ModeSet(Str(m, "key")), m.Get("tokens"));
                if (s.Get("own") is JsonObject own) foreach (var kv in own.Members) d.Own[kv.Key] = Text(kv.Value);
                if (s.Get("type") is JsonObject st && Str(st, "displayFont") != "") d.Type = new ThemeTypeDef(Str(st, "displayFont"));
            }
            foreach (var kv in Obj(th.Get("themes"), "themes").Members) t.ThemeStyles.Add(new KeyValuePair<string, string>(kv.Key, Text(kv.Value)));
            foreach (var m in Arr(th, "materials"))
            {
                var d = new MaterialDef(Str(m, "key"), Str(m, "name"), Str(m, "cls"), m.Get("glass") is JsonBool g && g.Value);
                foreach (var o in Arr(m, "options"))
                    d.Options.Add(new MaterialOptionDef(Str(o, "key"), Str(o, "name"), ((o.Get("values") as JsonArray)?.Items ?? new List<JsonNode>()).Select(Text), Text(o.Get("def"))));
                t.Materials.Add(d);
            }
            if (th.Get("hand") is JsonObject hand)
            {
                Line("hand", hand.Get("hand") as JsonObject);
                if (hand.Get("kinds") is JsonObject kinds) foreach (var kv in kinds.Members) Line(kv.Key, kv.Value as JsonObject);
                void Line(string key, JsonObject o)
                {
                    if (o != null) t.HandLines.Add(new ThemeHandLine { key = key, lo = (float)Num(o, "lo"), hi = (float)Num(o, "hi"), breaks = (float)Num(o, "breaks") });
                }
            }
            r.Table = t;
            r.GlassBright = Num(th, "glassBright");
            var ex = Obj(root.Get("expected"), "expected");
            foreach (var l in Arr(ex, "looks"))
            {
                var look = new Look { Name = Str(l, "name"), Mode = Str(l, "mode") };
                foreach (var kv in Obj(l.Get("picks"), "picks").Members) look.Picks[kv.Key] = Text(kv.Value);
                foreach (var v in ((JsonArray)l.Get("values")).Items)
                {
                    var pair = (JsonArray)v;
                    look.Values.Add(new KeyValuePair<string, string>(Text(pair.Items[0]), Text(pair.Items[1])));
                }
                r.Looks.Add(look);
            }
            foreach (var rule in Arr(ex, "sheet"))
                r.Sheet.Add(new KeyValuePair<string, List<string>>(Str(rule, "selector"), ((JsonArray)rule.Get("decls")).Items.Select(Text).ToList()));
            r.CutSet.AddRange(((JsonArray)ex.Get("cutSet")).Items.Select(Text));
            r.States.AddRange(((JsonArray)ex.Get("states")).Items.Select(Text));
            foreach (var s in Obj(ex.Get("glass"), "glass").Members)
            {
                var modes = new Dictionary<string, (double, string, string)>();
                foreach (var m in Obj(s.Value, s.Key).Members)
                {
                    var g = Obj(m.Value, m.Key);
                    modes[m.Key] = (Num(g, "op"), Str(g, "css"), Str(g, "bright"));
                }
                r.Glass[s.Key] = modes;
            }
            return r;
        }

        private static readonly Dictionary<string, TokenKind> Kinds = new Dictionary<string, TokenKind>
        {
            ["colours"] = TokenKind.Colours, ["lengths"] = TokenKind.Lengths, ["numbers"] = TokenKind.Numbers, ["durations"] = TokenKind.Durations,
            ["easings"] = TokenKind.Easings, ["tints"] = TokenKind.Tints, ["shadows"] = TokenKind.Shadows, ["gradients"] = TokenKind.Gradients,
        };

        // One token set ({kind: [tokens]}) into a table set, in the file's kind order
        private static void Set(TokenSet into, JsonNode node)
        {
            if (!(node is JsonObject o)) return;
            foreach (var kv in o.Members)
            {
                if (!Kinds.TryGetValue(kv.Key, out var kind)) throw new FormatException("theme.json: unknown token kind " + kv.Key);
                foreach (var tk in ((JsonArray)kv.Value).Items) into.Add(Token(Obj(tk, kv.Key), kind));
            }
        }

        private static TokenDef Token(JsonObject t, TokenKind kind) =>
            new TokenDef(Str(t, "name"), kind, Str(t, "value"), State(Str(t, "state")), t.Get("lab") is JsonBool b && b.Value);

        private static TokenState State(string s) =>
            s == "awaiting" ? TokenState.Awaiting : s == "developer" ? TokenState.DeveloperApproved : s == "approved" ? TokenState.Approved : TokenState.Unity;

        private static JsonObject Obj(JsonNode n, string what) => n as JsonObject ?? throw new FormatException("theme.json: " + what + " is not an object");

        private static IEnumerable<JsonObject> Arr(JsonObject o, string key) =>
            ((o.Get(key) as JsonArray)?.Items ?? new List<JsonNode>()).Select(x => Obj(x, key));

        private static string Str(JsonObject o, string key) => Text(o.Get(key));

        private static double Num(JsonObject o, string key) => o.Get(key) is JsonNumber n ? n.Value : 0;

        // A value as text: a string as is, a number as JavaScript writes it, a bool as true / false; null and absent ""
        private static string Text(JsonNode n)
        {
            switch (n)
            {
                case JsonString s: return s.Value;
                case JsonNumber num: return ThemeTableRule.Number(num.Value);
                case JsonBool b: return b.Value ? "true" : "false";
                default: return "";
            }
        }
    }
}
