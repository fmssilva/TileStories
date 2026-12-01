using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace TileStories.Services
{
    // A rendered line, found by what it says (the Lab's src/services/voice.js fnvKey, voiceKey, recFile, lineSecs; voicebench's keys;
    // VOICE_MAP section 2 "a VoiceSet asset ... keyed by FNV-1a(lang|text)"). Editor rows guide.the-mascot.voice-and-guide.the-voice
    // (Coverage) and a-line-with-no-recording.
    //   - The key: FNV-1a 32-bit of the UTF-8 of "lang|text" (text trimmed), or "lang|recipe|text" for a line rendered with its own
    //     recipe (the Secret line, a cameo's voice); eight lower-case hex digits. A changed word is a new key: render after the freeze.
    //   - The clip's Addressables address: "<set>/<lang>/<key>".
    //   - A line asked with a recipe and rendered only plain: the plain clip stands in (Plain = true, and the service says so).
    //   - How long a line takes (the one estimator, NarrationClock): the reference set's last word end at the speed, plus 0.7 s between
    //     lines; a line it lacks, its words at 170 a minute. The reference set is the first set every visitor may be offered, never
    //     the visitor's pick, so "a 2-minute tour" does not change with the voice (the host passes that set's entry).
    // SERVICES-OWNED (L1): the plan's tree puts voice in Services, and M1's one voiced tour step needs it before Guide exists (README
    // question 2). Pure.
    public static class VoiceLineKey
    {
        public const double WordsPerMinute = 170;
        public const double GapS = 0.7;

        // FNV-1a 32 of a string's UTF-8 bytes, as eight hex digits (Lab fnvKey)
        public static string Fnv1a(string s)
        {
            uint h = 0x811c9dc5;
            foreach (byte b in Encoding.UTF8.GetBytes(s ?? ""))
            {
                h ^= b;
                unchecked { h *= 0x01000193; }
            }
            return h.ToString("x8", CultureInfo.InvariantCulture);
        }

        // A line's key (Lab voiceKey)
        public static string Key(string lang, string text, string recipe = "") =>
            Fnv1a((lang ?? "") + "|" + (string.IsNullOrEmpty(recipe) ? "" : recipe + "|") + (text ?? "").Trim());

        // The clip's Addressables address
        public static string AddressOf(string set, string lang, string key) => set + "/" + lang + "/" + key;

        // The Addressables address of a set's manifest for one language (its lines and their word times)
        public static string ManifestAddressOf(string set, string lang) => AddressOf(set, lang, "manifest");

        // A pack's lines by key (built once per pack load from Data.VoiceSetManifest.lines)
        public static Dictionary<string, VoiceLineEntry> Index(IEnumerable<VoiceLineEntry> lines)
        {
            var d = new Dictionary<string, VoiceLineEntry>();
            foreach (var l in lines ?? new List<VoiceLineEntry>())
                if (l != null && !string.IsNullOrEmpty(l.key)) d[l.key] = l;
            return d;
        }

        // A line's recording: with a recipe its own rendering first, else the plain one (Plain: the stand-in); null when the set has
        // neither (Lab recFile)
        public static VoiceLineFound Find(IReadOnlyDictionary<string, VoiceLineEntry> lines, string lang, string text, string recipe = "")
        {
            if (lines == null || string.IsNullOrWhiteSpace(text)) return null;
            if (!string.IsNullOrEmpty(recipe) && lines.TryGetValue(Key(lang, text, recipe), out var own)) return new VoiceLineFound(own, false);
            if (lines.TryGetValue(Key(lang, text), out var plain)) return new VoiceLineFound(plain, !string.IsNullOrEmpty(recipe));
            return null;
        }

        // A text's words, as the voice splits them (runs of non-space)
        public static int WordCount(string text) =>
            string.IsNullOrEmpty(text) ? 0 : text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length;

        // How long a line takes at a speed (Lab lineSecs): the reference set's entry for it (null when that set lacks it)
        public static double LineSecs(string text, double speed, VoiceLineEntry reference)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            double sp = speed > 0 ? speed : 1;
            var w = reference?.words;
            if (w != null && w.Count >= 2) return w[w.Count - 1] / sp + GapS;
            return Math.Max(1, WordCount(text)) * 60 / (WordsPerMinute * sp) + GapS;
        }

        // Every line of a list of texts (a tour's minutes)
        public static double LinesSecs(IEnumerable<string> texts, double speed, Func<string, VoiceLineEntry> reference) =>
            (texts ?? Enumerable.Empty<string>()).Sum(t => LineSecs(string.IsNullOrEmpty(t) ? " " : t, speed, reference?.Invoke(t)));
    }
}
