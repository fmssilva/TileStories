using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Azu's welcome said aloud: his line, then his question, each word lit as said.
    // The Lab's guidance/present.js gdPgSay (round L3g): once Azu has formed (the long duration under full motion, at once under Calm
    // and Reduce Motion) plus a beat, the line (gd_pg_hello: the wall's own over the framework's) then the question (gd_pg_ask), each
    // from the guide's voice set (VoicePackLoader), the word being said from the clip's word times (TourStepPlayer). A line the pack
    // lacks is lit by time at the Lab's 170 words a minute (services/voice.js sayDevice's timer), so the words still move.
    // Stop() when the page goes (a page change stops him). The words of both lines are imported into the packs by VoicePackImporter
    // (Keys); the Sounds switch never mutes the guide (App > 1.3.3 Sounds).
    public sealed class HelloVoice
    {
        // The app's spoken words on Azu's welcome, in the order he says them (read by the voice pack importer too)
        public static readonly IReadOnlyList<string> Keys = new[] { "gd_pg_hello", "gd_pg_ask" };
        // A line with no recording: its words lit at the Lab's device-voice pace
        public const float WordsPerMinute = 170f;
        // The beat after Azu has formed, before he speaks (the Lab's +200 ms)
        public const float BeatSeconds = 0.2f;

        private readonly MonoBehaviour _runner;
        private readonly string _set;
        private readonly TourStepPlayer _player;
        private readonly VoicePackLoader _pack = new VoicePackLoader();
        private Coroutine _run;

        // A word said: (line index in Keys order, word index in that line; -1 once the line is said)
        public event Action<int, int> Word;
        // Both lines said
        public event Action Done;

        // The line being said (-1 before the first, Keys.Count once done)
        public int LineAt { get; private set; } = -1;
        // How each line was said: true from its recording, false by time (index = line)
        public List<bool> Recorded { get; } = new List<bool>();
        // Why the last line had no recording ("" when it had one)
        public string Failure => _pack.Failure;
        public bool Speaking => _run != null;
        // The line being said's pack entry (Found: its word times) while it plays
        public VoicePackLoader Pack => _pack;

        // runner: hosts the coroutine; output: the guide's sound device; set: the guide's voice set (the wall's guide.json)
        public HelloVoice(MonoBehaviour runner, IAudioOutput output, string set)
        {
            _runner = runner;
            _set = set ?? "";
            _player = new TourStepPlayer(output);
        }

        // Say `lines` (Keys' words in the visitor's language `lang`) after `delaySeconds`
        public void Say(string lang, IReadOnlyList<string> lines, float delaySeconds)
        {
            Stop();
            if (_runner == null || !_runner.isActiveAndEnabled) return;
            _run = _runner.StartCoroutine(Run(_set, lang, lines, delaySeconds));
        }

        // Stop where he is and give the pack back
        public void Stop()
        {
            if (_run != null && _runner != null) _runner.StopCoroutine(_run);
            _run = null;
            _player.Stop();
            _pack.Release();
        }

        private IEnumerator Run(string set, string lang, IReadOnlyList<string> lines, float delaySeconds)
        {
            Recorded.Clear();
            LineAt = -1;
            if (delaySeconds > 0f) yield return new WaitForSecondsRealtime(delaySeconds);
            for (int i = 0; i < lines.Count; i++)
            {
                LineAt = i;
                string text = (lines[i] ?? "").Trim();
                if (text.Length == 0) { Recorded.Add(false); continue; }
                yield return _pack.Load(set, lang, text);
                if (_pack.Clip != null)
                {
                    Recorded.Add(true);
                    _player.Start(_pack.Clip, _pack.Found.Entry);
                    while (!_player.Ended)
                    {
                        foreach (int k in _player.Tick()) Word?.Invoke(i, k);
                        if (!_player.Ended) yield return null;
                    }
                }
                else
                {
                    // - no recording of this line in the set: its words by time, so the caption still reads along
                    Recorded.Add(false);
                    int count = VoiceLineKey.WordCount(text);
                    for (int k = 0; k < count; k++)
                    {
                        Word?.Invoke(i, k);
                        yield return new WaitForSecondsRealtime(60f / WordsPerMinute);
                    }
                }
                // - the line said: none of its words lit while the next one loads
                Word?.Invoke(i, -1);
                _pack.Release();
            }
            LineAt = lines.Count;
            _run = null;
            Done?.Invoke();
        }
    }
}
