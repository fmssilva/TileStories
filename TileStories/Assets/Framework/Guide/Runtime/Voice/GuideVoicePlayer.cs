using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Guide
{
    // The line being said, part by part: the reading head and the controls.
    // The line being said, as its parts arrive: the reading head and the controls (the Lab's src/services/voice.js recPlay's tick,
    // the controls pause, resume, seek, mute, speed; src/guide/readalong.js markWord).
    //   - A line is said in parts: one clip for a rendered line, one per sentence for a live line, or the words alone (no clip: their
    //     time is 170 words a minute, ReadAlongRule.TimedTimes). A part not here yet holds the head on its first word's threshold.
    //   - Each frame the part's clock gives the word being said (ReadAlongRule.WordAt) and every word passed since the last frame is
    //     lit in order, so a slow frame never skips one; a part that ends lights the rest of its words.
    //   - Pause keeps the word; Resume says it again from its start. Seek moves to a word or by seconds over the parts already here.
    //     Mute silences the voice and keeps its time (the words still move). Speed is the clip's rate and the words' pace.
    //   - The words alone for 1.5 s raise NoVoice (the "no voice" notice); a voice speaking again, or Stop, lowers it.
    // Plain C#: GuideVoiceService supplies the parts and ticks it; tests hand it a ManualAudioOutput and a clock.
    public sealed class GuideVoicePlayer
    {
        // The words alone this long raise the "no voice" notice (_6.0 M5a; the Lab's voice.none)
        public const double NoVoiceAfterS = 1.5;

        private sealed class Part
        {
            public int Offset, Count;
            public bool Ready;
            public AudioClip Clip;
            public List<float> Times = new List<float>();

            // The part's length in seconds at speed 1
            public double Length => Clip != null ? Clip.length : Times.Count > 0 ? Times[Times.Count - 1] : 0;
        }

        private readonly IAudioOutput _output;
        private readonly Func<double> _now;
        private readonly List<Part> _parts = new List<Part>();
        private int _at = -1;
        private bool _started;
        // the words alone: the clock when the part's time was 0 (at speed), and the part's time held by a pause
        private double _wordsT0, _heldT;
        private double _wordsSince = -1;
        private float _speed = 1f;

        public GuideVoicePlayer(IAudioOutput output, Func<double> now)
        {
            _output = output;
            _now = now;
        }

        // The line's words (white-space split), the word being said (-1 before the first)
        public IReadOnlyList<string> Words { get; private set; } = new List<string>();
        public int Head { get; private set; } = -1;
        public bool Speaking { get; private set; }
        public bool Paused { get; private set; }
        // The voice's loudness now, 0..1 (DC-108: the output's RMS; 0 when no clip plays)
        public float Level => _output != null ? _output.Level : 0f;
        public bool Muted { get; private set; }
        public bool Ended { get; private set; }
        public float Speed => _speed;

        // Whether the part being said now is the words alone (no clip)
        public bool WordsAlone => Speaking && _at >= 0 && _at < _parts.Count && _parts[_at].Ready && _parts[_at].Clip == null;
        public bool NoVoice { get; private set; }

        // The word times of the part being said, flat s0, e0, ... (empty while it is not here)
        public IReadOnlyList<float> PartTimes => _at >= 0 && _at < _parts.Count ? _parts[_at].Times : new List<float>();
        public int PartOffset => _at >= 0 && _at < _parts.Count ? _parts[_at].Offset : 0;
        public int PartCount => _parts.Count;

        // The line's length in seconds at speed 1 over the parts here (the tour's seek across steps), and where the head is in it
        public double Length
        {
            get
            {
                double s = 0;
                foreach (var p in _parts) if (p.Ready) s += p.Length;
                return s;
            }
        }

        public double Elapsed
        {
            get
            {
                if (_at < 0 || _at >= _parts.Count) return Ended ? Length : 0;
                double before = 0;
                for (int j = 0; j < _at; j++) before += _parts[j].Length;
                return before + (_started ? PartTime(_parts[_at]) : 0);
            }
        }

        // A word said (index in Words), the line said to its end, the "no voice" notice up or down, a seek (the head's new word)
        public event Action<int> Word;
        public event Action Finished;
        public event Action<bool> NoVoiceChanged;
        public event Action<int> Sought;

        // Start a line: its text and how many words each part holds (they sum to the text's words); every part waits for Supply
        public void Begin(string text, IReadOnlyList<int> partWords)
        {
            StopOutput();
            Words = (text ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            _parts.Clear();
            int offset = 0;
            foreach (int n in partWords)
            {
                _parts.Add(new Part { Offset = offset, Count = n });
                offset += n;
            }
            Debug.Assert(offset == Words.Count, "[Guide] the parts hold " + offset + " words, the line " + Words.Count);
            _at = _parts.Count > 0 ? 0 : -1;
            _started = false;
            Head = -1;
            Paused = false;
            Ended = _parts.Count == 0;
            Speaking = _parts.Count > 0;
            _wordsSince = -1;
        }

        // A part arrived: its clip (null = the words alone) and its word times (flat, at speed 1)
        public void Supply(int part, AudioClip clip, IReadOnlyList<float> times)
        {
            if (part < 0 || part >= _parts.Count) return;
            var p = _parts[part];
            p.Clip = clip;
            p.Times = new List<float>(times ?? new List<float>());
            p.Ready = true;
            // - the part being waited for starts at once (its first sound never waits for the next frame)
            if (part == _at && Speaking && !_started && !Paused) StartPart(p, 0);
        }

        // Whether part i has arrived
        public bool IsReady(int part) => part >= 0 && part < _parts.Count && _parts[part].Ready;

        // One frame: start a part that arrived, light every word passed, move to the next part at a part's end
        public void Tick()
        {
            if (!Speaking || Paused || _at < 0) return;
            var p = _parts[_at];
            if (!p.Ready) return;
            if (!_started) StartPart(p, 0);
            bool clipEnded = p.Clip != null && !_output.IsPlaying;
            double t = PartTime(p);
            bool ended = clipEnded || (p.Clip == null && t >= p.Length);
            int k = ended ? p.Count - 1 : Mathf.Min(ReadAlongRule.WordAt(p.Times, t), p.Count - 1);
            if (k >= 0) LightTo(p.Offset + k);
            FollowNoVoice();
            if (!ended) return;
            _at++;
            _started = false;
            if (_at < _parts.Count) { Tick(); return; }
            Speaking = false;
            Ended = true;
            Finished?.Invoke();
        }

        // Hold the word being said
        public void Pause()
        {
            if (!Speaking || Paused) return;
            Paused = true;
            if (_at >= 0 && _started)
            {
                var p = _parts[_at];
                if (p.Clip != null) _output.Pause();
                else _heldT = PartTime(p);
            }
        }

        // Say the held word again from its start
        public void Resume()
        {
            if (!Paused) return;
            Paused = false;
            if (_at < 0 || !_started) return;
            var p = _parts[_at];
            StartPart(p, ReadAlongRule.SeekTime(p.Times, Mathf.Max(0, Head - p.Offset)));
        }

        // Say the line from word k (Previous, Resume from a sentence); false when its part has not arrived
        public bool SeekTo(int k)
        {
            if (!Speaking && !Ended) return false;
            int i = _parts.FindIndex(x => k >= x.Offset && k < x.Offset + x.Count);
            if (i < 0 || !_parts[i].Ready) return false;
            Speaking = true;
            Ended = false;
            _at = i;
            var p = _parts[i];
            Head = k - 1;
            Sought?.Invoke(k);
            if (Paused) { _started = true; _heldT = ReadAlongRule.SeekTime(p.Times, k - p.Offset); if (p.Clip != null) { _output.Load(p.Clip); _output.Time = (float)_heldT; } return true; }
            StartPart(p, ReadAlongRule.SeekTime(p.Times, k - p.Offset));
            return true;
        }

        // Move by `seconds` over the parts already here (minus: back), at speed 1; clamped to the line's start and the last part here
        public void SeekBy(double seconds)
        {
            if (_at < 0 || _at >= _parts.Count || !_parts[_at].Ready) return;
            double before = 0;
            for (int j = 0; j < _at; j++) before += _parts[j].Length;
            double target = Math.Max(0, before + (_started ? PartTime(_parts[_at]) : 0) + seconds);
            double start = 0;
            for (int j = 0; j < _parts.Count && _parts[j].Ready; j++)
            {
                var p = _parts[j];
                bool last = j + 1 >= _parts.Count || !_parts[j + 1].Ready;
                if (target < start + p.Length || last)
                {
                    double inPart = Math.Min(target - start, Math.Max(0, p.Length - 0.05));
                    int k = Mathf.Max(0, ReadAlongRule.WordAt(p.Times, inPart));
                    SeekTo(p.Offset + Mathf.Min(k, p.Count - 1));
                    return;
                }
                start += p.Length;
            }
        }

        // The voice off (its time goes on, the words still move) or back on
        public void SetMuted(bool muted)
        {
            Muted = muted;
            _output.Volume = muted ? 0f : 1f;
        }

        // The clip's rate and the words' pace
        public void SetSpeed(float speed)
        {
            speed = speed > 0 ? speed : 1f;
            if (_at >= 0 && _at < _parts.Count && _started && _parts[_at].Clip == null)
            {
                // - the words alone keep their place when the pace changes
                double t = PartTime(_parts[_at]);
                _speed = speed;
                _wordsT0 = _now() - t / _speed;
            }
            _speed = speed;
            _output.Speed = speed;
        }

        // Stop the line where it is (no Finished)
        public void Stop()
        {
            StopOutput();
            Speaking = false;
            Paused = false;
            _wordsSince = -1;
            if (NoVoice) { NoVoice = false; NoVoiceChanged?.Invoke(false); }
        }

        private void StopOutput()
        {
            if (_started && _at >= 0 && _at < _parts.Count && _parts[_at].Clip != null) _output.Stop();
            _started = false;
        }

        private void StartPart(Part p, double from)
        {
            _started = true;
            if (p.Clip != null)
            {
                _output.Load(p.Clip);
                _output.Speed = _speed;
                _output.Volume = Muted ? 0f : 1f;
                _output.Time = (float)from;
                _output.Play();
                _wordsSince = -1;
                if (NoVoice) { NoVoice = false; NoVoiceChanged?.Invoke(false); }
            }
            else
            {
                if (_output.IsPlaying) _output.Stop();
                _wordsT0 = _now() - from / _speed;
                if (_wordsSince < 0) _wordsSince = _now();
            }
        }

        // The part's time in seconds at speed 1
        private double PartTime(Part p)
        {
            if (p.Clip != null) return _output.Time;
            if (Paused) return _heldT;
            return (_now() - _wordsT0) * _speed;
        }

        private void LightTo(int k)
        {
            if (k == Head) return;
            if (k < Head) { Head = k; return; }
            var lit = Head < 0 ? new List<int>() : ReadAlongRule.Passed(Head, k);
            if (Head < 0) for (int q = 0; q <= k; q++) lit.Add(q);
            Head = k;
            foreach (int q in lit) Word?.Invoke(q);
        }

        // The words alone for 1.5 s (never while muted: the visitor's own choice) raise the notice once
        private void FollowNoVoice()
        {
            if (NoVoice || Muted || _wordsSince < 0 || !WordsAlone) return;
            if (_now() - _wordsSince < NoVoiceAfterS) return;
            NoVoice = true;
            NoVoiceChanged?.Invoke(true);
        }
    }
}
