using UnityEngine;
using UnityEngine.Video;
using TileStories.Media;

namespace TileStories.Media
{
    // The MonoBehaviour side of the card's video, thin on purpose, like MediaAudioPlayer.
    // it owns the ONE VideoPlayer (and the (_3.1 step 9B) output's RenderTexture), gives the service its per-frame Tick and forwards the app going to the background. Every decision is
    // MediaVideoService's.
    [RequireComponent(typeof(VideoPlayer))]
    public sealed class MediaVideoPlayer : MonoBehaviour
    {
        public MediaVideoService Service { get; set; }

        private UnityVideoOutput _output;

        public UnityVideoOutput CreateOutput() => _output ??= new UnityVideoOutput(GetComponent<VideoPlayer>());

        private void Update() => Service?.Tick();

        private void OnApplicationPause(bool paused) => Service?.OnApplicationPause(paused);

        private void OnDestroy() => _output?.Dispose();
    }
}
