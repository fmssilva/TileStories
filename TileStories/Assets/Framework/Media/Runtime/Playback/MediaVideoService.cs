using System;
using UnityEngine;
using UnityEngine.Video;
using TileStories.Services;

namespace TileStories.Media
{
    // Média's one video owner, plain C#.
    // the visitor's video or a header loop. Loads and releases clips; frames through IVideoOutput, so tests move time by moving the output.
    // Other sounds are MediaPlayback's call; a muted loop never counts as playing.
    public sealed class MediaVideoService : IMediaVideo, IMediaPlayer
    {
        private readonly IVideoOutput _output;
        private readonly Func<IMediaSource> _media;

        private VideoTrack _current;
        private MediaVideoState _state = MediaVideoState.Idle;
        private bool _playingLoop;
        private VideoTrack _loopRequest;
        private IMediaSource _held;
        private string _heldPath;
        private float _length;
        private float _lastPosition;
        private bool _heldByApp;
        private float _speed = 1f;

        public MediaVideoService(IVideoOutput output, Func<IMediaSource> media)
        {
            _output = output;
            _media = media;
        }

        public event Action Changed;

        public MediaVideoState State => _state;
        public VideoTrack Current => _current;
        public bool PlayingLoop => _playingLoop;
        bool IMediaPlayer.Playing => _state == MediaVideoState.Playing && !_playingLoop;
        bool IMediaPlayer.IsVideo => true;
        public float Length => _current != null ? _length : 0f;
        public float Speed => _speed;
        public float Position => _state == MediaVideoState.Idle ? 0f : _state == MediaVideoState.Playing && !_heldByApp ? _output.Time : _lastPosition;
        public bool HasFrame => _current != null && _output.HasFrame;
        public Texture Texture => _output.Texture;

        public bool IsCurrent(VideoTrack track) => _current != null && _current.SameVideo(track);

        public void Toggle(VideoTrack track)
        {
            if (track == null || string.IsNullOrWhiteSpace(track.ClipPath)) return;
            if (IsCurrent(track) && !_playingLoop)
            {
                if (_state == MediaVideoState.Playing) Pause();
                else if (_state == MediaVideoState.Paused) Resume();
                return;
            }
            if (_current != null) LetGoOfCurrent();
            if (!Start(track, false)) StartLoopIfWanted();
        }

        public void Pause()
        {
            if (_state != MediaVideoState.Playing) return;
            _lastPosition = _output.Time;
            _output.Pause();
            _heldByApp = false;
            _state = MediaVideoState.Paused;
            Changed?.Invoke();
        }

        public void Resume()
        {
            if (_state != MediaVideoState.Paused) return;
            _output.Time = _lastPosition;
            _output.Play();
            _state = MediaVideoState.Playing;
            Changed?.Invoke();
        }

        public void Seek(float seconds)
        {
            if (_current == null || _playingLoop || float.IsNaN(seconds)) return;
            float at = Mathf.Clamp(seconds, 0f, Mathf.Max(0f, _length - 0.05f));
            _output.Time = at;
            _lastPosition = at;
            Changed?.Invoke();
        }

        public void SetSpeed(float speed)
        {
            if (!(speed > 0f)) return;
            _speed = speed;
            if (_current != null && !_playingLoop) _output.Speed = speed;
            Changed?.Invoke();
        }

        public void Stop()
        {
            if (_current == null || _playingLoop) return;
            LetGoOfCurrent();
            Changed?.Invoke();
            StartLoopIfWanted();
        }

        public void PlayLoop(VideoTrack loop)
        {
            if (loop == null || string.IsNullOrWhiteSpace(loop.ClipPath)) return;
            bool same = _loopRequest != null && _loopRequest.SameVideo(loop);
            _loopRequest = loop;
            if (_current == null) StartLoopIfWanted();
            else if (_playingLoop && !same)
            {
                LetGoOfCurrent();
                StartLoopIfWanted();
            }
        }

        public void StopLoop(VideoTrack loop)
        {
            if (_loopRequest == null || !_loopRequest.SameVideo(loop)) return;
            _loopRequest = null;
            if (!_playingLoop) return;
            LetGoOfCurrent();
            Changed?.Invoke();
        }

        public void CardShown(string poiId)
        {
            if (_current != null && !_playingLoop && !_current.Media && _current.PoiId != poiId) Stop();
        }

        public void CardClosed()
        {
            _loopRequest = null;
            if (_current == null || (_current.Media && !_playingLoop)) return;
            LetGoOfCurrent();
            Changed?.Invoke();
        }

        public void Tick()
        {
            if (_state != MediaVideoState.Playing || _heldByApp) return;
            if (_output.Ended && !_playingLoop)
            {
                LetGoOfCurrent();
                Changed?.Invoke();
                StartLoopIfWanted();
                return;
            }
            if (_playingLoop && _current.HasSpan && _output.Time >= _current.LoopTo) _output.Time = _current.LoopFrom;
            _lastPosition = _output.Time;
            Changed?.Invoke();
        }

        public void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                if (_state != MediaVideoState.Playing || _heldByApp) return;
                _lastPosition = _output.Time;
                _output.Pause();
                _heldByApp = true;
            }
            else
            {
                if (!_heldByApp) return;
                _heldByApp = false;
                _output.Time = _lastPosition;
                _output.Play();
            }
            Changed?.Invoke();
        }

        private bool Start(VideoTrack track, bool loop)
        {
            var media = _media?.Invoke();
            var clip = media?.Load<VideoClip>(track.ClipPath);
            if (clip == null)
            {
                Changed?.Invoke();
                return false;
            }
            _held = media;
            _heldPath = track.ClipPath;
            _length = (float)clip.length;
            _output.Load(clip);
            _output.Muted = loop;
            _output.Looping = loop;
            _output.Speed = loop ? 1f : _speed;
            if (loop && track.HasSpan) _output.Time = track.LoopFrom;
            _output.Play();
            _current = track;
            _playingLoop = loop;
            _state = MediaVideoState.Playing;
            _lastPosition = 0f;
            _heldByApp = false;
            Changed?.Invoke();
            return true;
        }

        private void StartLoopIfWanted()
        {
            if (_loopRequest != null && _current == null) Start(_loopRequest, true);
        }

        private void LetGoOfCurrent()
        {
            _output.Stop();
            if (_held != null) _held.Release(_heldPath);
            _held = null;
            _heldPath = null;
            _current = null;
            _playingLoop = false;
            _state = MediaVideoState.Idle;
            _length = 0f;
            _lastPosition = 0f;
            _heldByApp = false;
        }
    }
}
