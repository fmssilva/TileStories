using System;

namespace TileStories.Media
{
    // One player MediaService keeps to one playback (MD-27): a page's video, audio or animation. It says when it changed; the service
    // decides (PlaybackRule) and may pause it, or resume it when the Guide's voice that paused it ends (MD-506, 527). A muted loop is
    // never Playing. IsVoice: the Guide's voice player (it registers in U-MD15); media players keep the default.
    public interface IMediaPlayer
    {
        bool Playing { get; }
        bool IsVideo { get; }
        bool IsVoice => false;
        event Action Changed;
        void Pause();
        void Resume();
    }
}
