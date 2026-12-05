// Every line the guide can say, registered by the domain that says it.
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // One line the guide says: who says it (its source's id), where (the Editor's words), its language, its words, its voice recipe
    public readonly struct SpokenLine
    {
        public readonly string Source, Where, Lang, Text, Recipe;

        public SpokenLine(string source, string where, string lang, string text, string recipe = "")
        {
            Source = source ?? "";
            Where = where ?? "";
            Lang = lang ?? "";
            Text = (text ?? "").Trim();
            Recipe = recipe ?? "";
        }

        public string Key => VoiceLineKey.Key(Lang, Text, Recipe);
    }

    // What a source reads: the wall, its words (the wall's own over the framework's), its languages, the audiences
    public sealed class SpokenLineContext
    {
        public WallConfigData Config;
        public WordTable Words;
        public IReadOnlyList<string> Langs = Array.Empty<string>();
        public IReadOnlyList<string> Audiences = Array.Empty<string>();

        // A word in a language and an audience, the mascot's name filled ({name})
        public string Say(string key, string lang, string audience = "") =>
            (Words?.Get(key, lang, audience) ?? "").Replace(TourPlanRule.NameSlot, MascotName(lang, audience)).Trim();

        public string MascotName(string lang, string audience = "") => Words?.Get(CardStrings.Keys.MascotCalled, lang, audience) ?? "";
    }

    // Every line the guide can say, registered by the domain that says it.
    // The spoken-lines registry (the Lab's services/voice-coverage.js voice.lines: each module adds the lines it says; VOICE_MAP
    // section 2). An instance composed by AppShell (AppSpokenLines.Build) from each domain's Registrations.Register(SpokenLineRegistry):
    // Guide's tours, intro sets, end lines and "Where we were"; AppShell's Azu's welcome. VoicePackImporter makes the packs from
    // Collect (a line no set rendered is reported, never invented); 7.1.2's Coverage reads it.
    public sealed class SpokenLineRegistry
    {
        private readonly List<(string Id, Func<SpokenLineContext, IEnumerable<SpokenLine>> Lines)> _sources =
            new List<(string, Func<SpokenLineContext, IEnumerable<SpokenLine>>)>();

        public IReadOnlyList<string> Sources => _sources.Select(s => s.Id).ToList();

        // A source of lines, once by its id ("guide.tours")
        public void Register(string id, Func<SpokenLineContext, IEnumerable<SpokenLine>> lines)
        {
            if (string.IsNullOrEmpty(id) || lines == null) throw new ArgumentException("a spoken-lines source needs an id and its lines");
            if (_sources.Any(s => s.Id == id)) throw new ArgumentException("spoken-lines source registered twice: " + id);
            _sources.Add((id, lines));
        }

        // Every line of every source, once per language and words (the first source to say it keeps it), empty words left out
        public List<SpokenLine> Collect(SpokenLineContext context)
        {
            var seen = new HashSet<string>();
            var lines = new List<SpokenLine>();
            foreach (var (_, source) in _sources)
                foreach (var line in source(context) ?? Enumerable.Empty<SpokenLine>())
                    if (line.Text.Length > 0 && seen.Add(line.Key)) lines.Add(line);
            return lines;
        }
    }
}
