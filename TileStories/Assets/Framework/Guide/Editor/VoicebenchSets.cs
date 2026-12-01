using System;
using System.Collections.Generic;
using System.Globalization;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The Lab's rendered voice sets as voicebench wrote them (voicebench/out/voicesets.js: a script whose `sets=[...]` array holds
    // {id, provider, voices {en, pt}, label, files {key: {src, text, lang, recipe?, words [[s, e], ...], mouth?}}}), read for their
    // structure and keys only. Pure (text in, records out), so the importer and its tests share one reader.
    public static class VoicebenchSets
    {
        private const string ArrayStart = "sets=";
        private const string ArrayEnd = "];sets.forEach";

        // One set as voicebench describes it: its manifest per language comes from here
        public sealed class Set
        {
            public string Id = "";
            public string Provider = "";
            public string Label = "";
            public readonly Dictionary<string, string> Voices = new Dictionary<string, string>();
            // Each rendered line by its key: its entry (word times flattened) and its language and clip file name
            public readonly Dictionary<string, (VoiceLineEntry Entry, string Lang, string Src)> Files =
                new Dictionary<string, (VoiceLineEntry, string, string)>();
        }

        // Every set of a voicesets.js text
        public static List<Set> Parse(string scriptText)
        {
            int a = scriptText?.IndexOf(ArrayStart, StringComparison.Ordinal) ?? -1;
            int b = a < 0 ? -1 : scriptText.IndexOf(ArrayEnd, a, StringComparison.Ordinal);
            if (a < 0 || b < 0) throw new FormatException("voicesets.js has no `sets=[...];sets.forEach` array");
            var array = (JsonArray)JsonTree.Parse(scriptText.Substring(a + ArrayStart.Length, b + 1 - a - ArrayStart.Length));
            var sets = new List<Set>();
            foreach (var node in array.Items)
            {
                var o = (JsonObject)node;
                var set = new Set { Id = Str(o, "id"), Provider = Str(o, "provider"), Label = Str(o, "label") };
                if (o.Get("voices") is JsonObject voices)
                    foreach (var v in voices.Members) set.Voices[v.Key] = (v.Value as JsonString)?.Value ?? "";
                if (o.Get("files") is JsonObject files)
                    foreach (var f in files.Members)
                    {
                        var file = (JsonObject)f.Value;
                        var entry = new VoiceLineEntry { key = f.Key, text = Str(file, "text"), recipe = Str(file, "recipe"), mouth = Str(file, "mouth") };
                        if (file.Get("words") is JsonArray words)
                            foreach (var pair in words.Items)
                                foreach (var t in ((JsonArray)pair).Items)
                                    entry.words.Add((float)((JsonNumber)t).Value);
                        set.Files[f.Key] = (entry, Str(file, "lang"), Str(file, "src"));
                    }
                sets.Add(set);
            }
            return sets;
        }

        // A set's manifest for one language, holding the given lines
        public static VoiceSetManifest ManifestOf(Set set, string lang, IEnumerable<VoiceLineEntry> lines)
        {
            var manifest = new VoiceSetManifest
            {
                id = set.Id,
                provider = set.Provider,
                lang = lang,
                voice = set.Voices.TryGetValue(lang, out var voice) ? voice : "",
                label = set.Label,
            };
            manifest.lines.AddRange(lines);
            return manifest;
        }

        private static string Str(JsonObject o, string key) =>
            o.Get(key) switch
            {
                JsonString s => s.Value,
                JsonNumber n => n.Value.ToString(CultureInfo.InvariantCulture),
                _ => "",
            };
    }
}
