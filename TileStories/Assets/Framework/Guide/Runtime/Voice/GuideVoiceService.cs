using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // The guide's one voice: a rendered clip, else Azure live, else the words alone.
    // The guide's one voice: every line and answer the guide says goes through Say (the Lab's src/services/voice.js say, voiceNext,
    // voice-live.js lvSay; VOICE_MAP section 2; _6.0 M5a "the voice, always Azure").
    //   - The sources in the resolver's order (GuideVoiceResolver): the set's rendered clip (VoicePackLoader), else Azure live in the
    //     set's voice and language, sentence by sentence (LiveVoice: the cache first; the first sentence plays while the next is
    //     fetched), else the words alone. Never the device's voice.
    //   - A source that fails hands the line on with its why (Whys, Speaking now); a live sentence failing mid-line leaves the rest of
    //     the line to the words alone and raises "voice failed".
    //   - The line is said by GuideVoicePlayer (the head, pause / resume from the word, seek, mute, speed); the "no voice" notice
    //     after 1.5 s of the words alone.
    //   - Events: voice live (a line made live: ms to its first sound), cached (from the cache), none (the words alone: why).
    // Thin over its parts: the runner (a MonoBehaviour) hosts the load, its GuideVoiceTicker ticks the player each frame; tests
    // replace the transport, the secrets, the device folder and the clock.
    public sealed class GuideVoiceService
    {
        public const string NoVoiceNotice = "voice.none", FailedNotice = "voice.failed";
        public const string EventFeature = "voice";
        public const string EvLive = "live", EvCached = "cached", EvNone = "none";

        // A live request's wait before the line is handed on (the network's slow wait, App > 1.5, when the app has one)
        public const int DefaultTimeoutS = 6;

        // The system notices the voice raises (id, on); AppShell's unprompted host follows them (StaticState resets it)
        public static event Action<string, bool> Notice;

        private readonly MonoBehaviour _runner;
        private readonly IAudioOutput _output;
        private readonly Func<GuideVoiceSettings> _settings;
        private readonly VoicePackLoader _pack = new VoicePackLoader();
        private readonly List<AudioClip> _made = new List<AudioClip>();
        private Coroutine _load;
        private int _line;
        private bool _failedUp;

        // The device's secret store, its folder (the live cache), the live transport, whether this build may speak live, the clock
        public Func<ISecretStore> Secrets = DeviceSecrets.Open;
        public string DeviceFolder = Application.persistentDataPath;
        public ILiveSpeechTransport Transport;
        public bool LiveAllowed = Debug.isDebugBuild;
        public Func<double> Now = () => Time.realtimeSinceStartupAsDouble;

        // runner: hosts the coroutines; output: the guide's sound device; settings: the wall's guide.json voice (read at each line)
        public GuideVoiceService(MonoBehaviour runner, IAudioOutput output, Func<GuideVoiceSettings> settings)
        {
            _runner = runner;
            _output = output;
            _settings = settings ?? (() => new GuideVoiceSettings());
            Player = new GuideVoicePlayer(output, () => Now());
            Player.NoVoiceChanged += on => RaiseNotice(NoVoiceNotice, on);
            if (runner != null) GuideVoiceTicker.Of(runner.gameObject).Add(Player);
        }

        public GuideVoicePlayer Player { get; }

        // The line being said, its plan, the source saying it now and why the ones before it did not
        public string Line { get; private set; } = "";
        public VoicePlan Plan { get; private set; }
        public VoiceSourceKind Source { get; private set; }
        public List<string> Whys { get; } = new List<string>();

        // The rendered clip's pack entry when the line is said from the pack (null otherwise)
        public VoiceLineEntry Recording { get; private set; }

        // The line's source is known and its first part is here (Source, Recording and Whys are final)
        public event Action Started;

        // Whether the line is still being loaded or said
        public bool Speaking => _load != null || Player.Speaking;

        // Say a line or an answer in the language (the voice's own clips first); a line already being said stops
        public void Say(string text, string lang, SpeechKind kind = SpeechKind.Line, string recipe = "")
        {
            Stop();
            text = (text ?? "").Trim();
            if (text.Length == 0 || _runner == null || !_runner.isActiveAndEnabled) return;
            int line = ++_line;
            _load = _runner.StartCoroutine(Load(line, text, lang ?? "", kind, recipe ?? ""));
        }

        // Say it and wait until it is said (or stopped)
        public IEnumerator SayAndWait(string text, string lang, SpeechKind kind = SpeechKind.Line, string recipe = "")
        {
            Say(text, lang, kind, recipe);
            while (Speaking) yield return null;
        }

        // Stop the line where it is and give its clips back
        public void Stop()
        {
            _line++;
            if (_runner != null && _load != null) _runner.StopCoroutine(_load);
            _load = null;
            Player.Stop();
            _pack.ReleaseClip();
            Recording = null;
            foreach (var clip in _made) if (clip != null) UnityEngine.Object.Destroy(clip);
            _made.Clear();
        }

        // Stop and lower the notices (the guide leaves: a tour's end, the page goes)
        public void StopAll()
        {
            Stop();
            _pack.Release();
            if (_failedUp) { _failedUp = false; RaiseNotice(FailedNotice, false); }
        }

        // Stop, lower the notices and leave the runner's ticker (the owner goes)
        public void Dispose()
        {
            StopAll();
            if (_runner != null) _runner.GetComponent<GuideVoiceTicker>()?.Remove(Player);
        }

        // The device's facts the resolver reads: the key, this build, the network, the set's pack (when loaded)
        public VoiceEnv Env(VoiceSetManifest manifest)
        {
            var store = Secrets?.Invoke();
            var net = AppNetwork.Service;
            var env = new VoiceEnv
            {
                LiveKey = store != null && store.Has(SecretNames.AzureSpeechKey) && store.Has(SecretNames.AzureSpeechRegion),
                LiveAllowed = LiveAllowed,
                Online = net == null || net.State == NetState.Wifi || net.State == NetState.Mobile,
            };
            if (manifest != null && !string.IsNullOrEmpty(manifest.id))
            {
                var set = new VoiceSetInfo
                {
                    Id = manifest.id, Provider = manifest.provider ?? "", Lines = manifest.lines?.Count ?? 0,
                    Name = !string.IsNullOrEmpty(manifest.label) ? manifest.label : GuideVoiceResolver.IdLabel(manifest.id),
                };
                if (!string.IsNullOrEmpty(manifest.voice)) set.Voices[manifest.lang ?? ""] = manifest.voice;
                env.Sets.Add(set);
            }
            return env;
        }

        private IEnumerator Load(int line, string text, string lang, SpeechKind kind, string recipe)
        {
            var settings = _settings() ?? new GuideVoiceSettings();
            Whys.Clear();
            Line = text;
            yield return _pack.LoadManifest(settings.set, lang);
            if (line != _line) yield break;
            Plan = GuideVoiceResolver.For(new VoiceRequest { Lang = lang, Kind = kind, Voice = settings, Env = Env(_pack.Manifest) });
            Player.SetSpeed(Plan.Speed);
            var source = GuideVoiceResolver.NextAfter(Plan, null, Whys);
            while (true)
            {
                Source = source.Kind;
                if (source.Kind == VoiceSourceKind.Recorded)
                {
                    yield return _pack.LoadClip(text, recipe);
                    if (line != _line) yield break;
                    if (_pack.Clip != null)
                    {
                        Recording = _pack.Found.Entry;
                        Player.Begin(text, new[] { VoiceLineKey.WordCount(text) });
                        Player.Supply(0, _pack.Clip, _pack.Found.Entry.words);
                        Voiced();
                        Started?.Invoke();
                        break;
                    }
                    Whys.Add(_pack.Failure);
                    source = GuideVoiceResolver.NextAfter(Plan, VoiceSourceKind.Recorded, Whys);
                    continue;
                }
                if (source.Kind == VoiceSourceKind.Live)
                {
                    var outcome = new LiveOutcome();
                    yield return SayLive(line, text, lang, source, outcome);
                    if (line != _line) yield break;
                    if (outcome.Started) break;
                    Whys.Add(outcome.Why);
                    source = GuideVoiceResolver.NextAfter(Plan, VoiceSourceKind.Live, Whys);
                    continue;
                }
                // - the words alone (offline, no key, every source failing): the caption still reads along
                int n = VoiceLineKey.WordCount(text);
                Player.Begin(text, new[] { n });
                Player.Supply(0, null, ReadAlongRule.TimedTimes(n));
                Started?.Invoke();
                AppMetrics.Log(EventFeature, EvNone, Whys.LastOrDefault(w => !string.IsNullOrEmpty(w)) ?? "");
                break;
            }
            if (line == _line) _load = null;
        }

        private sealed class LiveOutcome
        {
            public bool Started;
            public string Why = "";
        }

        // The live voice, sentence by sentence: the first plays as soon as it arrives, each next one is fetched meanwhile; a sentence
        // failing after the first leaves the rest to the words alone
        private IEnumerator SayLive(int line, string text, string lang, VoiceSource source, LiveOutcome outcome)
        {
            var sentences = SentenceRule.Sentences(text);
            var parts = LiveVoiceRule.PartWords(sentences);
            var store = Secrets?.Invoke();
            var transport = Transport ?? new AzureSpeechTransport(() => store?.Get(SecretNames.AzureSpeechKey),
                () => store?.Get(SecretNames.AzureSpeechRegion), TimeoutS());
            var live = new LiveVoice(transport, DeviceFolder);
            double t0 = Now();
            bool allCached = true;
            for (int i = 0; i < sentences.Count; i++)
            {
                var got = new LiveVoice.Fetch();
                yield return live.Get(source.Set, lang, source.Voice, sentences[i], got);
                if (line != _line) { if (got.Clip != null) UnityEngine.Object.Destroy(got.Clip); yield break; }
                if (!got.Cached) AppNetwork.Service?.Requested(got.Ms, got.TimedOut);
                if (got.Clip == null)
                {
                    RaiseFailed();
                    if (i == 0) { outcome.Why = GuideVoiceResolver.LiveName + " failed (" + got.Error + ")"; yield break; }
                    // - the rest of the line: its words alone
                    for (int j = i; j < sentences.Count; j++) Player.Supply(j, null, ReadAlongRule.TimedTimes(parts[j]));
                    Whys.Add(GuideVoiceResolver.LiveName + " failed (" + got.Error + ")");
                    yield break;
                }
                _made.Add(got.Clip);
                allCached &= got.Cached;
                var words = sentences[i].Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                if (i == 0)
                {
                    Player.Begin(text, parts);
                    outcome.Started = true;
                    Voiced();
                }
                Player.Supply(i, got.Clip, ReadAlongRule.EstimateTimes(words, got.Clip.length));
                if (i == 0) Started?.Invoke();
                if (i == 0) AppMetrics.Log(EventFeature, got.Cached ? EvCached : EvLive, sentences.Count.ToString(), (Now() - t0) * 1000, sentences.Count);
            }
        }

        private int TimeoutS()
        {
            var net = AppNetwork.Service;
            return net != null ? NetworkRule.SlowMs(net.SlowWaitS) / 1000 : DefaultTimeoutS;
        }

        // A voice speaks this line: "voice failed" goes down
        private void Voiced()
        {
            if (!_failedUp) return;
            _failedUp = false;
            RaiseNotice(FailedNotice, false);
        }

        private void RaiseFailed()
        {
            if (_failedUp) return;
            _failedUp = true;
            RaiseNotice(FailedNotice, true);
        }

        private static void RaiseNotice(string id, bool on) => Notice?.Invoke(id, on);

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Notice = null;
    }
}
