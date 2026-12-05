using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TileStories.Guide;

namespace TileStories.Editor
{
    // Guide > 7.1.2 Voice and guide: the rows whose list or value is code's. The voice sets a wall may pick (the Lab's rendered sets,
    // voicebench/out/voicesets.js: the ones VoicePackImporter can make packs of) and the live voice's engine line (always Azure). The
    // plain rows (Speeds, Speed, A line with no recording) are index lines on gt:voice.
    public static class GuideVoiceRows
    {
        private static List<(string Id, string Label)> _sets;
        private static DateTime _setsAt;

        // The voice sets rendered on this machine, named by their voices ("Ryan - Duarte (Azure)"), read again when voicesets.js
        // changes; the wall's own set first when missing
        [EditorRowOptions("GuideVoiceSets")]
        private static IReadOnlyList<EditorIndex.Option> Sets(EditorPartContext ctx, EditorIndex.Row row)
        {
            var options = RenderedSets().Select(s => new EditorIndex.Option(s.Id, s.Label)).ToList();
            string current = ctx?.Documents?.Config?.guide?.voice?.set;
            if (!string.IsNullOrEmpty(current) && options.All(o => o.Key != current))
                options.Insert(0, new EditorIndex.Option(current, GuideVoiceResolver.IdLabel(current) + " (not rendered on this computer)"));
            return options;
        }

        // The live voice's engine (read only): Azure's neural voices, the set's own voice per language
        [EditorRow("guide.the-mascot.voice-and-guide.elevenlabs-model")]
        private static void DrawEngine(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, EngineLine());

        public static string EngineLine() =>
            GuideVoiceResolver.LiveName + ", the set's own voice (default "
            + string.Join(" \u00b7 ", GuideVoiceResolver.AzureDefault.Select(p => p.Key.ToUpperInvariant() + " " + p.Value.Split('-').Last().Replace("Neural", ""))) + ")";

        private static List<(string Id, string Label)> RenderedSets()
        {
            string path = Path.Combine(EditorPaths.VoicebenchOut, "voicesets.js");
            if (!File.Exists(path)) return new List<(string, string)>();
            var at = File.GetLastWriteTimeUtc(path);
            if (_sets == null || at != _setsAt)
            {
                _sets = VoicebenchSets.Parse(File.ReadAllText(path, Encoding.UTF8))
                    .Select(s => (s.Id, GuideVoiceResolver.IdLabel(s.Id))).ToList();
                _setsAt = at;
            }
            return _sets;
        }
    }
}
