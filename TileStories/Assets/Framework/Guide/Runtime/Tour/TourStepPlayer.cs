using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Guide
{
    // One tour step's line said through a sound device, with its read-along head (the Lab's src/services/voice.js recPlay's tick and
    // src/guide/readalong.js markWord): each frame the clip's time gives the word being said (ReadAlongRule.WordAt) and every word
    // passed since the last frame is lit in order (Passed), so a slow frame never skips one. When the clip ends, every word is said.
    // Plain C#: TourStepVoice drives it; tests hand it a ManualAudioOutput and set the clip's time.
    public sealed class TourStepPlayer
    {
        private readonly IAudioOutput _output;
        private VoiceLineEntry _entry;
        private bool _started;

        public TourStepPlayer(IAudioOutput output) => _output = output;

        // The words of the line, as the read-along splits them (one per word time pair)
        public IReadOnlyList<string> Words { get; private set; } = new List<string>();
        // The word being said (-1 before the first), the last one once the line has ended
        public int Head { get; private set; } = -1;
        public bool IsSpeaking => _started && !Ended;
        public bool Ended { get; private set; }

        // Start saying the line: its clip from the pack and its manifest entry
        public void Start(AudioClip clip, VoiceLineEntry entry)
        {
            _entry = entry;
            Words = (entry?.text ?? "").Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);
            Head = -1;
            Ended = false;
            _output.Load(clip);
            _output.Play();
            _started = true;
        }

        // Stop the line where it is
        public void Stop()
        {
            if (!_started) return;
            _output.Stop();
            _started = false;
        }

        // One frame: the words newly said since the last frame, in order (empty when the head did not move)
        public List<int> Tick()
        {
            var lit = new List<int>();
            if (!_started || Ended) return lit;
            int k;
            if (!_output.IsPlaying)
            {
                // - the clip ran out (its time went back to 0): every word was said
                Ended = true;
                k = Words.Count - 1;
            }
            else
            {
                k = Mathf.Min(ReadAlongRule.WordAt(_entry.words, _output.Time), Words.Count - 1);
            }
            if (k == Head || k < 0) return lit;
            // - a line said from its start lights every word up to k, even when the first frame comes late; ReadAlongRule.Passed
            //   reads a head of -1 as a seek (only its word), which M1's player never does
            if (Head < 0) for (int q = 0; q < k; q++) lit.Add(q);
            lit.AddRange(Head < 0 ? new List<int> { k } : ReadAlongRule.Passed(Head, k));
            Head = k;
            return lit;
        }
    }
}
