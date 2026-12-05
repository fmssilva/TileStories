using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TileStories.Services;

namespace TileStories.Guide
{
    // The live voice's Azure request and its device cache, decided without a network.
    // The live voice's request and its cache, decided without a network (the Lab's src/services/voice-live.js lvAzure, lvSsml,
    // lvCached; _6.0 M5a: text -> Azure TTS in the set's voice and language -> clip -> cache under the clip's own key).
    //   - The request: Azure's REST voice (cognitiveservices/v1), the line as SSML in the voice's own language, an MP3 at 24 kHz.
    //   - The cache: one file per sentence under <root>/voice-live/<set>/<lang>/<key>.mp3, the key VoiceLineKey.Key(lang, text) (the
    //     rendered packs' key: a cached line and a rendered clip of the same words share it); the set in the path, so a change of
    //     set never replays another voice.
    //   - Over the cap, the files used longest ago go first.
    // Pure.
    public static class LiveVoiceRule
    {
        public const string CacheFolder = "voice-live";
        public const string ClipExtension = ".mp3";
        public const string OutputFormat = "audio-24khz-48kbitrate-mono-mp3";

        // The cache's cap on this device (about 1,500 sentences)
        public const long CacheCapBytes = 50L * 1024 * 1024;

        // Azure's REST voice for the region ("westeurope")
        public static string Endpoint(string region) => "https://" + (region ?? "").Trim() + ".tts.speech.microsoft.com/cognitiveservices/v1";

        // The SSML of one sentence in an Azure voice ("pt-PT-DuarteNeural"): its language from the voice's name, the text escaped
        public static string Ssml(string text, string voice)
        {
            voice = voice ?? "";
            string lang = voice.Length >= 5 ? voice.Substring(0, 5) : "en-GB";
            var b = new StringBuilder();
            b.Append("<speak version=\"1.0\" xmlns=\"http://www.w3.org/2001/10/synthesis\" xml:lang=\"").Append(Escape(lang)).Append("\">");
            b.Append("<voice name=\"").Append(Escape(voice)).Append("\">").Append(Escape(text ?? "")).Append("</voice></speak>");
            return b.ToString();
        }

        private static string Escape(string s) =>
            s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");

        // Where a sentence's clip is kept (forward slashes; the host joins the device's folder)
        public static string CachePathOf(string root, string set, string lang, string text) =>
            (root ?? "").TrimEnd('/', '\\') + "/" + CacheFolder + "/" + Safe(set) + "/" + Safe(lang) + "/" + VoiceLineKey.Key(lang, text) + ClipExtension;

        // A folder name from an id: letters, digits, - and _ only
        private static string Safe(string id)
        {
            var s = new string((id ?? "").Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
            return s.Length > 0 ? s : "_";
        }

        // The files to delete so the cache fits its cap: the ones used longest ago first (path, bytes, last used ticks)
        public static List<string> Evict(IEnumerable<(string Path, long Bytes, long LastUsed)> files, long capBytes)
        {
            var all = (files ?? Enumerable.Empty<(string, long, long)>()).ToList();
            long total = all.Sum(f => f.Bytes);
            var gone = new List<string>();
            foreach (var f in all.OrderBy(f => f.LastUsed))
            {
                if (total <= capBytes) break;
                gone.Add(f.Path);
                total -= f.Bytes;
            }
            return gone;
        }

        // How many white-space words each sentence of a line holds (the live voice's parts; they sum to the line's words)
        public static List<int> PartWords(IReadOnlyList<string> sentences) =>
            sentences.Select(s => VoiceLineKey.WordCount(s)).ToList();
    }
}
