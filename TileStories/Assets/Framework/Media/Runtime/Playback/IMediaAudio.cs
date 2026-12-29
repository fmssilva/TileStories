// Média's ONE audio player as its clients see it.
// the item page and the Mini ask it, never an AudioSource. One sound at a time; an AudioTrack names its place and clip, so the same clip is the same audio. Every action is safe at any time.
using System;
using System.Collections.Generic;

namespace TileStories.Media
{
    public enum MediaAudioState
    {
        Idle,
        Playing,
        Paused,
    }

    public sealed class AudioTrack
    {
        public readonly string PoiId;
        public readonly string ClipPath;
        public readonly string Title;

        public AudioTrack(string poiId, string clipPath, string title)
        {
            PoiId = poiId ?? "";
            ClipPath = clipPath ?? "";
            Title = title ?? "";
        }

        public bool SameAudio(AudioTrack other) => other != null && PoiId == other.PoiId && ClipPath == other.ClipPath;
    }

    public interface IMediaAudio
    {
        MediaAudioState State { get; }
        AudioTrack Current { get; }
        float Position { get; }
        float Length { get; }
        float Speed { get; }
        IReadOnlyList<AudioTrack> Queue { get; }
        event Action Changed;

        bool IsCurrent(AudioTrack track);
        bool IsQueued(AudioTrack track);
        void Toggle(AudioTrack track);
        void Pause();
        void Resume();
        void Seek(float seconds);
        void SetSpeed(float speed);
        void Stop();
    }
}
