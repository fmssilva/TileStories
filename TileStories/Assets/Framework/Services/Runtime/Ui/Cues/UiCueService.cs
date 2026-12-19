using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // Plays the six UI cues: a short sound and a haptic through IHaptics.
    // Plays the design system's UI cues: a short sound (PlayOneShot) and a haptic through the IHaptics port (App > 1.4 Cues).
    // UiCueRule decides what plays; this owns the clips, one 2D AudioSource and the visitor's two switches (Settings > Sound and motion
    public static class UiCueService
    {
        public const string ResourcesFolder = "TileStories/Cues/";
        public const string SoundsKey = ServicesSaveKeys.Sounds;
        public const string VibrationKey = ServicesSaveKeys.Vibration;
        private const string Off = "off";
        public const float SameMomentS = 0.04f;

        public static UiCueSettings Settings { get; private set; } = new UiCueSettings();

        public static IHaptics Haptics { get; set; } = new NullHaptics();

        public static UiCuePlay Last { get; private set; }
        private static float _lastAt = float.NegativeInfinity;

        private static AudioSource _source;
        private static readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();

        public static void Apply(UiCueSettings settings) => Settings = settings ?? new UiCueSettings();

        public static bool SoundsOn
        {
            get => IsOn(SoundsKey);
            set => DeviceStateStore.Current.Set(SoundsKey, value ? "on" : Off);
        }

        public static bool VibrationOn
        {
            get => IsOn(VibrationKey);
            set => DeviceStateStore.Current.Set(VibrationKey, value ? "on" : Off);
        }

        public static UiCuePlay Play(string id) => Play(id, null, null);

        public static UiCuePlay Play(string id, string roleSound, HapticKind? roleHaptic)
        {
            float now = Time.realtimeSinceStartup;
            if (Last.Cue == id && now - _lastAt < SameMomentS) return default;
            _lastAt = now;
            var play = UiCueRule.Decide(Settings, id, SoundsOn, VibrationOn, roleSound, roleHaptic);
            Last = play;
            if (play.Sound != "" && Application.isPlaying)
            {
                var clip = ClipOf(play.Sound);
                if (clip != null) Source().PlayOneShot(clip, play.Volume);
            }
            if (play.Haptic != HapticKind.None) Haptics.Play(play.Haptic, play.Level);
            return play;
        }

        public static AudioClip ClipOf(string sound)
        {
            if (Clips.TryGetValue(sound, out var clip)) return clip;
            clip = Resources.Load<AudioClip>(ResourcesFolder + sound);
            Debug.Assert(clip != null, "[Cues] no clip Resources/" + ResourcesFolder + sound);
            Clips[sound] = clip;
            return clip;
        }

        public static void ResetStaticState()
        {
            Settings = new UiCueSettings();
            Haptics = new NullHaptics();
            Last = default;
            _lastAt = float.NegativeInfinity;
            _source = null;
            Clips.Clear();
        }

        private static bool IsOn(string key) => !DeviceStateStore.Current.TryGet(key, out string v) || v != Off;

        private static AudioSource Source()
        {
            if (_source != null) return _source;
            var host = new GameObject("UiCues");
            Object.DontDestroyOnLoad(host);
            _source = host.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
            return _source;
        }
    }
}
