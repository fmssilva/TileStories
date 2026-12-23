using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // Plays the UI cues: sound and haptic, or the haptic alone.
    // UiCueRule decides what plays; this owns the clips and one 2D AudioSource. The visitor's switches, the effects volume and
    // the haptic strength are setting keys (sound.*), read through AppSettings at each play.
    public static class UiCueService
    {
        public const string ResourcesFolder = "TileStories/Cues/";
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
            get => AppSettings.Service.Bool(ServicesSettings.SoundCues);
            set => AppSettings.Service.Set(ServicesSettings.SoundCues, value);
        }

        public static bool VibrationOn
        {
            get => AppSettings.Service.Bool(ServicesSettings.SoundVibration);
            set => AppSettings.Service.Set(ServicesSettings.SoundVibration, value);
        }

        public static UiCuePlay Play(string id) => Play(id, null, null);

        public static UiCuePlay Play(string id, string roleSound, HapticKind? roleHaptic) => Cue(id, roleSound, roleHaptic, true);

        public static UiCuePlay Haptic(string id, HapticKind kind) => Cue(id, null, kind, false);

        private static UiCuePlay Cue(string id, string roleSound, HapticKind? roleHaptic, bool withSound)
        {
            float now = Time.realtimeSinceStartup;
            if (Last.Cue == id && now - _lastAt < SameMomentS) return default;
            _lastAt = now;
            var keys = AppSettings.Service;
            var decided = UiCueRule.Decide(Settings, id, withSound && SoundsOn, VibrationOn, roleSound, roleHaptic);
            var play = new UiCuePlay(decided.Cue, decided.Sound, decided.Volume * keys.Float(ServicesSettings.EffectsVolume), decided.Haptic,
                decided.Level * keys.Float(ServicesSettings.HapticStrength));
            Last = play;
            if (play.Sound != "" && Application.isPlaying)
            {
                var clip = ClipOf(play.Sound);
                if (clip != null) Source().PlayOneShot(clip, play.Volume);
            }
            if (play.Haptic != HapticKind.None && play.Level > 0f) Haptics.Play(play.Haptic, play.Level);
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
