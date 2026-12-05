using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace TileStories.Guide
{
    // One live sentence as a clip: from the device's cache, else Azure, then kept.
    // One live sentence as a clip: from the device's cache when it was said before, else from the transport (then kept), the clip
    // decoded from its file (the Lab's src/services/voice-live.js lvSay, lvCached, lvKeep; LiveVoiceRule decides the paths and the cap).
    // A failure is an answer (Error), never an exception: GuideVoiceService then hands the rest of the line on.
    public sealed class LiveVoice
    {
        private readonly ILiveSpeechTransport _transport;
        private readonly string _root;

        // root: the device's folder (persistentDataPath; a test's temp folder)
        public LiveVoice(ILiveSpeechTransport transport, string root)
        {
            _transport = transport;
            _root = root ?? "";
        }

        // What one fetch gave: the clip, whether it came from the cache, and why not
        public sealed class Fetch
        {
            public AudioClip Clip;
            public bool Cached;
            public bool TimedOut;
            public string Error = "";
            public long Ms;
        }

        // Whether the sentence is in the cache
        public bool Has(string set, string lang, string text) => File.Exists(LiveVoiceRule.CachePathOf(_root, set, lang, text));

        // Fetch the sentence said by `voice` (Azure's name) for the set and language
        public IEnumerator Get(string set, string lang, string voice, string text, Fetch result)
        {
            string path = LiveVoiceRule.CachePathOf(_root, set, lang, text);
            if (File.Exists(path))
            {
                result.Cached = true;
                File.SetLastWriteTimeUtc(path, DateTime.UtcNow);
            }
            else
            {
                if (_transport == null) { result.Error = "no live voice transport"; yield break; }
                var answer = new LiveSpeechResult();
                yield return _transport.Synthesize(LiveVoiceRule.Ssml(text, voice), answer);
                result.Ms = answer.Ms;
                result.TimedOut = answer.TimedOut;
                if (!answer.Ok) { result.Error = answer.Error != "" ? answer.Error : "no audio"; yield break; }
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllBytes(path, answer.Audio);
                }
                catch (IOException e)
                {
                    result.Error = "the cache refused the clip (" + e.GetType().Name + ")";
                    yield break;
                }
                Trim();
            }
            using (var req = UnityWebRequestMultimedia.GetAudioClip(new Uri(Path.GetFullPath(path)).AbsoluteUri, AudioType.MPEG))
            {
                ((DownloadHandlerAudioClip)req.downloadHandler).streamAudio = false;
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { result.Error = "the clip did not decode"; yield break; }
                result.Clip = DownloadHandlerAudioClip.GetContent(req);
            }
            if (result.Clip == null || result.Clip.length <= 0f)
            {
                result.Error = "the clip did not decode";
                if (result.Cached) TryDelete(path);
            }
        }

        // Keep the cache under its cap (the files used longest ago go first)
        public void Trim()
        {
            string folder = Path.Combine(_root, LiveVoiceRule.CacheFolder);
            if (!Directory.Exists(folder)) return;
            var files = new DirectoryInfo(folder).GetFiles("*" + LiveVoiceRule.ClipExtension, SearchOption.AllDirectories)
                .Select(f => (f.FullName, f.Length, f.LastWriteTimeUtc.Ticks));
            foreach (string gone in LiveVoiceRule.Evict(files, LiveVoiceRule.CacheCapBytes)) TryDelete(gone);
        }

        private static void TryDelete(string path)
        {
            try { File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
