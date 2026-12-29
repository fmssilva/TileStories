using System;
using UnityEngine;

namespace TileStories.Media
{
    // Where the card's video stands (IMediaVideo.State): nothing loaded, a clip playing.
    // a clip held paused
    public enum MediaVideoState
    {
        Idle,
        Playing,
        Paused,
    }

    public sealed class VideoTrack
    {
        public readonly string PoiId;
        public readonly string ClipPath;
        public readonly string Title;
        public readonly bool Media;
        public readonly float LoopFrom, LoopTo;

        public VideoTrack(string poiId, string clipPath, string title, bool media = false, float loopFrom = 0f, float loopTo = 0f)
        {
            PoiId = poiId ?? "";
            ClipPath = clipPath ?? "";
            Title = title ?? "";
            Media = media;
            LoopFrom = loopFrom;
            LoopTo = loopTo;
        }

        public bool HasSpan => LoopTo > LoopFrom;

        public bool SameVideo(VideoTrack other) => other != null && PoiId == other.PoiId && ClipPath == other.ClipPath;
    }

    public interface IMediaVideo
    {
        MediaVideoState State { get; }
        VideoTrack Current { get; }
        bool PlayingLoop { get; }
        float Position { get; }
        float Length { get; }
        float Speed { get; }
        bool HasFrame { get; }
        Texture Texture { get; }
        event Action Changed;

        bool IsCurrent(VideoTrack track);
        void Toggle(VideoTrack track);
        void Pause();
        void Resume();
        void Seek(float seconds);
        void SetSpeed(float speed);
        void Stop();
        void PlayLoop(VideoTrack loop);
        void StopLoop(VideoTrack loop);
        void CardShown(string poiId);
        void CardClosed();
    }
}
