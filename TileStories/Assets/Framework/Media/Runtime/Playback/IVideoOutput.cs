using UnityEngine;
using UnityEngine.Video;

namespace TileStories.Media
{
    // The video device Média plays through: the seam to Unity's VideoPlayer.
    // UnityVideoOutput is the app's; ManualVideoOutput moves time only when a test says; HasFrame and Ended come from the device.
    public interface IVideoOutput
    {
        bool IsPlaying { get; }
        bool Ended { get; }
        float Time { get; set; }
        bool HasFrame { get; }
        Texture Texture { get; }
        bool Muted { get; set; }
        bool Looping { get; set; }
        float Speed { get; set; }
        void Load(VideoClip clip);
        void Play();
        void Pause();
        void Stop();
    }
}
