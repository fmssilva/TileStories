using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Azu's welcome said aloud: his line, then his question, each word lit as said.
    // The Lab's guidance/present.js gdPgSay (round L3g): once Azu has formed (the long duration under full motion, at once under Calm
    // and Reduce Motion) plus a beat, the line (gd_pg_hello: the wall's own over the framework's) then the question (gd_pg_ask), each
    // said by the guide's one voice (GuideVoiceService: the voice set's clip, else Azure live, else the words alone by time, so the
    // words still move). Stop() when the page goes (a page change stops him). The words of both lines are imported into the packs by
    // VoicePackImporter (Keys); the Sounds switch never mutes the guide (App > 1.3.3 Sounds).
    public sealed class HelloVoice
    {
        // The app's spoken words on Azu's welcome, in the order he says them (read by the voice pack importer too)
        public static readonly IReadOnlyList<string> Keys = new[] { "gd_pg_hello", "gd_pg_ask" };

        // The beat after Azu has formed, before he speaks (the Lab's +200 ms)
        public const float BeatSeconds = 0.2f;

        private readonly MonoBehaviour _runner;
        private Coroutine _run;

        // A word said: (line index in Keys order, word index in that line; -1 once the line is said)
        public event Action<int, int> Word;

        // Both lines said
        public event Action Done;

        // The line being said (-1 before the first, Keys.Count once done)
        public int LineAt { get; private set; } = -1;

        // How each line was said: true from its recording, false otherwise (index = line)
        public List<bool> Recorded { get; } = new List<bool>();

        // Why the last line had no recording ("" when it had one)
        public string Failure { get; private set; } = "";

        public bool Speaking => _run != null;

        // The guide's voice saying the lines (its Recording: the line's pack entry while a recorded line plays)
        public GuideVoiceService Voice { get; }

        // runner: hosts the coroutines; output: the guide's sound device; voice: the wall's guide.json voice (null: the defaults)
        public HelloVoice(MonoBehaviour runner, IAudioOutput output, GuideVoiceSettings voice)
        {
            _runner = runner;
            var settings = voice ?? new GuideVoiceSettings();
            Voice = new GuideVoiceService(runner, output, () => settings);
            Voice.Player.Word += k => Word?.Invoke(LineAt, k);
            Voice.Started += () =>
            {
                Recorded.Add(Voice.Recording != null);
                Failure = Voice.Recording != null ? "" : string.Join("; ", Voice.Whys);
            };
        }

        // Say `lines` (Keys' words in the visitor's language `lang`) after `delaySeconds`
        public void Say(string lang, IReadOnlyList<string> lines, float delaySeconds)
        {
            Stop();
            if (_runner == null || !_runner.isActiveAndEnabled) return;
            _run = _runner.StartCoroutine(Run(lang, lines, delaySeconds));
        }

        // Stop where he is
        public void Stop()
        {
            if (_run != null && _runner != null) _runner.StopCoroutine(_run);
            _run = null;
            Voice.Stop();
        }

        private IEnumerator Run(string lang, IReadOnlyList<string> lines, float delaySeconds)
        {
            Recorded.Clear();
            LineAt = -1;
            if (delaySeconds > 0f) yield return new WaitForSecondsRealtime(delaySeconds);
            for (int i = 0; i < lines.Count; i++)
            {
                LineAt = i;
                string text = (lines[i] ?? "").Trim();
                if (text.Length == 0) { Recorded.Add(false); continue; }
                int before = Recorded.Count;
                Voice.Say(text, lang);
                while (Voice.Speaking) yield return null;
                if (Recorded.Count == before) Recorded.Add(false);
                // - the line said: none of its words lit while the next one loads
                Word?.Invoke(i, -1);
            }
            LineAt = lines.Count;
            _run = null;
            Done?.Invoke();
        }
    }
}
