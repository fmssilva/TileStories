using System;

namespace TileStories.Media
{
    // One player MediaService keeps to one playback (MD-27): a page's video, audio or animation. It says when it changed; the service
    // decides (PlaybackRule) and may pause it. A muted loop is never Playing.
    public interface IMediaPlayer
    {
        bool Playing { get; }
        bool IsVideo { get; }
        event Action Changed;
        void Pause();
    }
}
