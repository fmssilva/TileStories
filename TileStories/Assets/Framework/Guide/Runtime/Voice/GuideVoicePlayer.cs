// The line being said, part by part: reading head and controls.
// Lab voice.js recPlay / readalong.js markWord: parts (a clip, a sentence, or words alone at 170 wpm), every passed word lit in order; pause keeps the word, resume says it again, seek, mute keeps time, speed.
// The words alone 1.5 s raise NoVoice; the voice plays at sound.voice_volume, heard mid-clip (0 when muted; U-CL-GUIDE-WORLD). Plain C#: GuideVoiceService ticks it; tests hand it a ManualAudioOutput and a clock.
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Guide
{
    public sealed class GuideVoicePlayer
    {
        public static float Volume => AppSettings.Service.Float(ServicesSettings.VoiceVolume);

        public const double NoVoiceAfterS = 1.5;

        private sealed class Part
        {
            public int Offset, Count;
            public bool Ready;
            public AudioClip Clip;
            public List<float> Times = new List<float>();

            public double Length => Clip != null ? Clip.length : Times.Count > 0 ? Times[Times.Count - 1] : 0;
        }

        private readonly IAudioOutput _output;
        private readonly Func<double> _now;
        private readonly List<Part> _parts = new List<Part>();
        private int _at = -1;
        private bool _started;
        private double _wordsT0, _heldT;
        private double _wordsSince = -1;
        private float _speed = 1f;

        public GuideVoicePlayer(IAudioOutput output, Func<double> now)
        {
            _output = output;
            _now = now;
        }

        public IReadOnlyList<string> Words { get; private set; } = new List<string>();
        public int Head { get; private set; } = -1;
        public bool Speaking { get; private set; }
        public bool Paused { get; private set; }
        public float Level => _output != null ? _output.Level : 0f;
        public bool Muted { get; private set; }
        public bool Ended { get; private set; }
        public float Speed => _speed;

        public bool WordsAlone => Speaking && _at >= 0 && _at < _parts.Count && _parts[_at].Ready && _parts[_at].Clip == null;
        public bool NoVoice { get; private set; }

        public IReadOnlyList<float> PartTimes => _at >= 0 && _at < _parts.Count ? _parts[_at].Times : new List<float>();
        public int PartOffset => _at >= 0 && _at < _parts.Count ? _parts[_at].Offset : 0;
        public int PartCount => _parts.Count;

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

        public event Action<int> Word;
        public event Action Finished;
        public event Action<bool> NoVoiceChanged;
        public event Action<int> Sought;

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

        public void Supply(int part, AudioClip clip, IReadOnlyList<float> times)
        {
            if (part < 0 || part >= _parts.Count) return;
            var p = _parts[part];
            p.Clip = clip;
            p.Times = new List<float>(times ?? new List<float>());
            p.Ready = true;
            if (part == _at && Speaking && !_started && !Paused) StartPart(p, 0);
        }

        public bool IsReady(int part) => part >= 0 && part < _parts.Count && _parts[part].Ready;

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

        public void Resume()
        {
            if (!Paused) return;
            Paused = false;
            if (_at < 0 || !_started) return;
            var p = _parts[_at];
            StartPart(p, ReadAlongRule.SeekTime(p.Times, Mathf.Max(0, Head - p.Offset)));
        }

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

        public void SetMuted(bool muted)
        {
            Muted = muted;
            _output.Volume = muted ? 0f : Volume;
        }

        public void SetSpeed(float speed)
        {
            speed = speed > 0 ? speed : 1f;
            if (_at >= 0 && _at < _parts.Count && _started && _parts[_at].Clip == null)
            {
                double t = PartTime(_parts[_at]);
                _speed = speed;
                _wordsT0 = _now() - t / _speed;
            }
            _speed = speed;
            _output.Speed = speed;
        }

        public void Stop()
        {
            StopOutput();
            Speaking = false;
            Paused = false;
            _wordsSince = -1;
            if (NoVoice) { NoVoice = false; NoVoiceChanged?.Invoke(false); }
        }

        private SettingsService _heard;

        private void Listen()
        {
            var service = AppSettings.Service;
            if (service == _heard) return;
            if (_heard != null) _heard.Changed -= Heard;
            _heard = service;
            service.Changed += Heard;
        }

        private void Heard(string id)
        {
            if (id == ServicesSettings.VoiceVolume && _output != null) _output.Volume = Muted ? 0f : Volume;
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
                Listen();
                _output.Volume = Muted ? 0f : Volume;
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

        private void FollowNoVoice()
        {
            if (NoVoice || Muted || _wordsSince < 0 || !WordsAlone) return;
            if (_now() - _wordsSince < NoVoiceAfterS) return;
            NoVoice = true;
            NoVoiceChanged?.Invoke(true);
        }
    }
}
