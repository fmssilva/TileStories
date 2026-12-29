using UnityEngine;

namespace TileStories.Services
{
    // The sound device the card's audio plays through.
    // the one seam between MediaAudioService's decisions and Unity's (_3.1 step 9A) AudioSource. UnityAudioOutput is the app's; DevTools/ManualAudioOutput is the gallery's and the tests' -- a silent device whose
    // clip time moves only when a test says, so no audio time is ever a real-time wait.
    public interface IAudioOutput
    {
        bool IsPlaying { get; }
        float Time { get; set; }
        float Length { get; }
        float Volume { get; set; }
        float Speed { get; set; }
        float Level { get; }
        void Load(AudioClip clip);
        void Play();
        void Pause();
        void Stop();
    }
}
