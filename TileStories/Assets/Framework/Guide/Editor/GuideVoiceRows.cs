using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using TileStories.Data;
using TileStories.Guide;

namespace TileStories.Editor
{
    // Guide > 7.1.2 Voice and guide: the rows whose list or value is code's. The voice sets a wall may pick (the Lab's rendered sets,
    // voicebench/out/voicesets.js: the ones VoicePackImporter can make packs of), the live voice's engine line (always Azure),
    // Coverage (every line the guide can say, AppSpokenLines, against the set's recordings, per language) and Speaking now (the
    // scene's tour voice while the app plays). The plain rows (Speeds, Speed, A line with no recording) are index lines on gt:voice.
    public static class GuideVoiceRows
    {
        private static List<VoicebenchSets.Set> _sets;
        private static DateTime _setsAt;
        private static (WallConfigData Config, string Set, DateTime At, double Until, string Line) _coverage;

        // The voice sets rendered on this machine, named by their voices ("Ryan - Duarte (Azure)"), read again when voicesets.js
        // changes; the wall's own set first when missing
        [EditorRowOptions("GuideVoiceSets")]
        private static IReadOnlyList<EditorIndex.Option> Sets(EditorPartContext ctx, EditorIndex.Row row)
        {
            var options = RenderedSets().Select(s => new EditorIndex.Option(s.Id, GuideVoiceResolver.IdLabel(s.Id))).ToList();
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

        // Coverage: per language, how many of the lines the guide can say the wall's set has recorded (read again every 2 s at most)
        [EditorRow("guide.the-mascot.voice-and-guide.coverage")]
        private static void DrawCoverage(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, CoverageLine(ctx?.Documents?.Config));

        public static string CoverageLine(WallConfigData config)
        {
            if (config == null) return "Open a wall to see its lines.";
            string setId = config.guide?.voice?.set ?? "";
            var sets = RenderedSets();
            double now = UnityEditor.EditorApplication.timeSinceStartup;
            if (_coverage.Line != null && ReferenceEquals(_coverage.Config, config) && _coverage.Set == setId && _coverage.At == _setsAt && now < _coverage.Until)
                return _coverage.Line;
            var set = sets.FirstOrDefault(x => x.Id == setId);
            var parts = VoicePackImporter.LinesOf(config, null).OrderBy(l => l.Key, StringComparer.Ordinal).Select(lang =>
                lang.Key.ToUpperInvariant() + " " + lang.Value.Count(l => set != null && set.Files.TryGetValue(l.Key, out var f) && f.Lang == lang.Key) + " of " + lang.Value.Count);
            string line = string.Join(" \u00b7 ", parts) + " recorded" + (set == null ? " (this computer has no rendering of " + GuideVoiceResolver.IdLabel(setId) + ")" : "")
                + "; a line with no recording is said live, else as words alone";
            _coverage = (config, setId, _setsAt, now + 2, line);
            return line;
        }

        // Speaking now: while the app plays, the tour voice's line, its source and why the sources before it did not speak
        [EditorRow("guide.the-mascot.voice-and-guide.speaking-now")]
        private static void DrawSpeakingNow(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, SpeakingNowLine());

        public static string SpeakingNowLine()
        {
            if (!Application.isPlaying) return "Shows while the app plays.";
            var voice = UnityEngine.Object.FindAnyObjectByType<GuideTourHost>()?.Voice;
            if (voice == null || !voice.Speaking) return "Nothing is being said.";
            string line = voice.Line.Length > 60 ? voice.Line.Substring(0, 57) + "..." : voice.Line;
            string source = voice.Source == VoiceSourceKind.Recorded ? "its recording" : voice.Source == VoiceSourceKind.Live ? "live (" + GuideVoiceResolver.LiveName + ")" : "words alone";
            var whys = voice.Whys.Where(w => !string.IsNullOrEmpty(w)).ToList();
            return "\"" + line + "\" \u00b7 " + source + (whys.Count > 0 ? " (" + string.Join("; ", whys) + ")" : "");
        }

        private static List<VoicebenchSets.Set> RenderedSets()
        {
            string path = Path.Combine(EditorPaths.VoicebenchOut, "voicesets.js");
            if (!File.Exists(path)) return new List<VoicebenchSets.Set>();
            var at = File.GetLastWriteTimeUtc(path);
            if (_sets == null || at != _setsAt)
            {
                _sets = VoicebenchSets.Parse(File.ReadAllText(path, Encoding.UTF8));
                _setsAt = at;
            }
            return _sets;
        }
    }
}
