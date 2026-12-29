using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Media
{
    // Média's one audio owner, plain C#: what plays, switch or queue, fades.
    // Loads and releases clips, outlives the card (the Mini shows it); sound through IAudioOutput, time through an injected clock.
    // Interruptions (background, output change) through AudioInterruptionRule; tests move time by moving the output.
    public sealed class MediaAudioService : IMediaAudio, IMediaPlayer
    {
        private const float EndToleranceSeconds = 0.75f;
        private const int MaxRestarts = 3;
        private const float ProgressThatRefillsRestarts = 5f;

        private readonly IAudioOutput _output;
        private readonly Func<IMediaSource> _media;
        private readonly Func<float> _clock;
        private readonly Func<bool> _queues;
        private readonly AudioInterruptionRule _interruption = new();
        private readonly List<AudioTrack> _queue = new();

        private AudioTrack _current;
        private MediaAudioState _state = MediaAudioState.Idle;
        private float _speed = AudioSpeedRule.Normal;
        private AudioClip _clip;
        private IMediaSource _held;
        private string _heldPath;
        private bool _fading;
        private float _fadeStart;
        private IMediaSource _outgoingHeld;
        private string _outgoingPath;
        private bool _pauseAfterFade;
        private float _lastPosition;
        private int _restarts;
        private float _restartAt;

        public MediaAudioService(IAudioOutput output, Func<IMediaSource> media, Func<float> clock, Func<bool> queue)
        {
            _output = output;
            _media = media;
            _clock = clock ?? (() => Time.unscaledTime);
            _queues = queue;
        }

        public event Action Changed;

        public MediaAudioState State => _state;
        bool IMediaPlayer.Playing => _state == MediaAudioState.Playing;
        bool IMediaPlayer.IsVideo => false;
        public AudioTrack Current => _current;
        public float Speed => _speed;
        public IReadOnlyList<AudioTrack> Queue => _queue;
        public float Length => _clip != null && !_fading ? _clip.length : 0f;

        public float Position => _state == MediaAudioState.Idle || _fading ? 0f : _output.IsPlaying ? _output.Time : _lastPosition;

        public bool IsCurrent(AudioTrack track) => _current != null && _current.SameAudio(track);

        public bool IsQueued(AudioTrack track) => QueueIndex(track) >= 0;

        public void Toggle(AudioTrack track)
        {
            if (track == null || string.IsNullOrWhiteSpace(track.ClipPath)) return;
            if (IsCurrent(track))
            {
                if (_state == MediaAudioState.Playing) Pause();
                else if (_state == MediaAudioState.Paused) Resume();
                return;
            }
            int queued = QueueIndex(track);
            if (queued >= 0)
            {
                _queue.RemoveAt(queued);
                Changed?.Invoke();
                return;
            }
            bool playing = _current != null && _state == MediaAudioState.Playing;
            switch (AudioSwitchRule.Decide(_queues?.Invoke() ?? false, playing))
            {
                case AudioSwitchRule.Decision.StartNow:
                    if (_current != null) LetGoOfCurrent();
                    StartTrack(track, 0f);
                    break;
                case AudioSwitchRule.Decision.FadeThenStart:
                    BeginFade(track);
                    break;
                default:
                    _queue.Add(track);
                    Changed?.Invoke();
                    break;
            }
        }

        public void Pause()
        {
            if (_state != MediaAudioState.Playing) return;
            if (_fading)
            {
                _pauseAfterFade = true;
                _state = MediaAudioState.Paused;
                Changed?.Invoke();
                return;
            }
            _lastPosition = _output.Time;
            _output.Pause();
            _interruption.Forget();
            _state = MediaAudioState.Paused;
            Changed?.Invoke();
        }

        public void Resume()
        {
            if (_state != MediaAudioState.Paused) return;
            if (_fading)
            {
                _pauseAfterFade = false;
                _state = MediaAudioState.Playing;
                Changed?.Invoke();
                return;
            }
            _output.Time = _lastPosition;
            _output.Play();
            _interruption.Forget();
            _restarts = 0;
            _state = MediaAudioState.Playing;
            Changed?.Invoke();
        }

        public void Seek(float seconds)
        {
            if (_current == null || _clip == null || _fading || float.IsNaN(seconds)) return;
            float at = Mathf.Clamp(seconds, 0f, Mathf.Max(0f, _clip.length - 0.05f));
            _output.Time = at;
            _lastPosition = at;
            _restarts = 0;
            Changed?.Invoke();
        }

        public void SetSpeed(float speed)
        {
            if (!(speed > 0f)) return;
            _speed = speed;
            _output.Speed = speed;
            Changed?.Invoke();
        }

        public void Stop()
        {
            bool had = _current != null || _queue.Count > 0;
            _queue.Clear();
            if (_current != null || _fading) LetGoOfCurrent();
            if (had) Changed?.Invoke();
        }

        public void Tick()
        {
            if (_fading)
            {
                float elapsed = _clock() - _fadeStart;
                _output.Volume = AudioSwitchRule.FadeVolume(elapsed);
                if (AudioSwitchRule.FadeFinished(elapsed)) FinishFade();
                Changed?.Invoke();
                return;
            }
            if (_state != MediaAudioState.Playing || _interruption.HeldByApp) return;
            if (_output.IsPlaying)
            {
                _lastPosition = _output.Time;
                if (_restarts > 0 && _lastPosition - _restartAt >= ProgressThatRefillsRestarts) _restarts = 0;
                Changed?.Invoke();
                return;
            }
            bool ended = _clip == null || _lastPosition >= _clip.length - EndToleranceSeconds * Mathf.Max(1f, _speed);
            if (ended)
            {
                EndCurrent();
                return;
            }
            if (_restarts >= MaxRestarts)
            {
                _state = MediaAudioState.Paused;
                Changed?.Invoke();
                return;
            }
            _restarts++;
            _restartAt = _lastPosition;
            ReloadOutput(_lastPosition, true);
            Changed?.Invoke();
        }

        public void OnApplicationPause(bool paused)
        {
            if (_current == null || _fading) return;
            float position = _output.IsPlaying ? _output.Time : _lastPosition;
            Apply(_interruption.AppPaused(paused, _state == MediaAudioState.Playing, position));
        }

        public void OnAudioConfigurationChanged(bool deviceWasChanged)
        {
            if (_current == null || _fading) return;
            float position = _output.IsPlaying ? _output.Time : _lastPosition;
            Apply(_interruption.DeviceChanged(deviceWasChanged, _state == MediaAudioState.Playing, position));
        }

        private void Apply(AudioInterruptionRule.Result result)
        {
            switch (result.Step)
            {
                case AudioInterruptionRule.Step.Pause:
                    _lastPosition = result.Position;
                    _output.Pause();
                    break;
                case AudioInterruptionRule.Step.Resume:
                    _output.Time = result.Position;
                    _output.Play();
                    _lastPosition = result.Position;
                    break;
                case AudioInterruptionRule.Step.Reload:
                    ReloadOutput(result.Position, result.ResumePlaying);
                    break;
                default:
                    return;
            }
            Changed?.Invoke();
        }

        private void ReloadOutput(float position, bool play)
        {
            if (_clip == null) return;
            _output.Load(_clip);
            _output.Speed = _speed;
            _output.Volume = 1f;
            _output.Time = position;
            _lastPosition = position;
            if (play) _output.Play();
        }

        private bool StartTrack(AudioTrack track, float startAt, bool play = true)
        {
            var media = _media?.Invoke();
            var clip = media?.Load<AudioClip>(track.ClipPath);
            if (clip == null)
            {
                _current = null;
                _state = MediaAudioState.Idle;
                Changed?.Invoke();
                return false;
            }
            _held = media;
            _heldPath = track.ClipPath;
            _clip = clip;
            _output.Load(clip);
            _output.Volume = 1f;
            _output.Speed = _speed;
            _output.Time = startAt;
            if (play) _output.Play();
            _current = track;
            _state = play ? MediaAudioState.Playing : MediaAudioState.Paused;
            _lastPosition = startAt;
            _restarts = 0;
            _interruption.Forget();
            Changed?.Invoke();
            return true;
        }

        private void BeginFade(AudioTrack next)
        {
            if (!_fading)
            {
                _outgoingHeld = _held;
                _outgoingPath = _heldPath;
                _held = null;
                _heldPath = null;
                _clip = null;
                _fading = true;
                _fadeStart = _clock();
            }
            _current = next;
            _state = MediaAudioState.Playing;
            _pauseAfterFade = false;
            Changed?.Invoke();
        }

        private void FinishFade()
        {
            _fading = false;
            bool paused = _pauseAfterFade;
            _pauseAfterFade = false;
            _output.Stop();
            ReleaseOutgoing();
            var next = _current;
            _current = null;
            _state = MediaAudioState.Idle;
            StartTrack(next, 0f, play: !paused);
        }

        private void EndCurrent()
        {
            _output.Stop();
            ReleaseHeld();
            _current = null;
            _clip = null;
            _state = MediaAudioState.Idle;
            _lastPosition = 0f;
            _interruption.Forget();
            Changed?.Invoke();
            if (_queue.Count == 0) return;
            var next = _queue[0];
            _queue.RemoveAt(0);
            StartTrack(next, 0f);
        }

        private void LetGoOfCurrent()
        {
            _fading = false;
            _pauseAfterFade = false;
            _output.Stop();
            _output.Volume = 1f;
            ReleaseHeld();
            ReleaseOutgoing();
            _current = null;
            _clip = null;
            _state = MediaAudioState.Idle;
            _lastPosition = 0f;
            _interruption.Forget();
        }

        private void ReleaseHeld()
        {
            if (_held != null) _held.Release(_heldPath);
            _held = null;
            _heldPath = null;
        }

        private void ReleaseOutgoing()
        {
            if (_outgoingHeld != null) _outgoingHeld.Release(_outgoingPath);
            _outgoingHeld = null;
            _outgoingPath = null;
        }

        private int QueueIndex(AudioTrack track)
        {
            for (int i = 0; i < _queue.Count; i++)
                if (_queue[i].SameAudio(track)) return i;
            return -1;
        }
    }
}
