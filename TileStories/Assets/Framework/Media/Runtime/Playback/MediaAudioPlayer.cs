using System;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Media
{
    // The MonoBehaviour side of Média's audio: the one AudioSource, the Tick.
    // Forwards app pause, audio configuration changes and the Android Bluetooth poll; every decision is MediaAudioService's.
    [RequireComponent(typeof(AudioSource))]
    public sealed class MediaAudioPlayer : MonoBehaviour
    {
        public MediaAudioService Service { get; set; }

        public Func<bool> PollForOutputLoss { get; set; } = () => false;

        private readonly OutputRouteWatcher _route = new();
        private float _sincePoll;

        public UnityAudioOutput CreateOutput() => new UnityAudioOutput(GetComponent<AudioSource>());

        private void OnEnable() => AudioSettings.OnAudioConfigurationChanged += OnConfigurationChanged;

        private void OnDisable() => AudioSettings.OnAudioConfigurationChanged -= OnConfigurationChanged;

        private void Update()
        {
            if (Service == null) return;
            Service.Tick();
            PollTheOutputRoute();
        }

        private void OnApplicationPause(bool paused) => Service?.OnApplicationPause(paused);

        private void OnConfigurationChanged(bool deviceWasChanged) => Service?.OnAudioConfigurationChanged(deviceWasChanged);

        private void PollTheOutputRoute()
        {
            if (Service == null || Service.State != MediaAudioState.Playing || !PollForOutputLoss())
            {
                _route.Reset();
                _sincePoll = 0f;
                return;
            }
            _sincePoll += Time.unscaledDeltaTime;
            if (_sincePoll < OutputRouteWatcher.PollSeconds) return;
            _sincePoll = 0f;
            if (TryReadBluetoothOutput(out bool bluetoothOn) && _route.Observe(bluetoothOn))
                Service.OnAudioConfigurationChanged(true);
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static bool TryReadBluetoothOutput(out bool on)
        {
            on = false;
            try
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var audioManager = activity.Call<AndroidJavaObject>("getSystemService", "audio"))
                {
                    on = audioManager.Call<bool>("isBluetoothA2dpOn");
                    return true;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Audio] output route poll failed: " + e.Message);
                return false;
            }
        }
#else
        private static bool TryReadBluetoothOutput(out bool on)
        {
            on = false;
            return false;
        }
#endif
    }
}
