using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // Plays the six UI cues: a short sound and a haptic through IHaptics.
    // Plays the design system's UI cues: a short sound (PlayOneShot) and a haptic through the IHaptics port (App > 1.2.5 Cues).
    // UiCueRule decides what plays; this owns the clips, one 2D AudioSource and the visitor's two switches (Settings > Sound and motion
    // > Sounds, Vibration), each its own key in the visitor's store. The same cue twice within one moment (a button's own call and the
    // kit's press) plays once. The device build plugs its haptics in (AppShell); the Editor and the tests keep NullHaptics.
    public static class UiCueService
    {
        // Clips load from Resources/TileStories/Cues/<sound id>
        public const string ResourcesFolder = "TileStories/Cues/";
        // The visitor's switches in DeviceStateStore ("off" = off; anything else on)
        public const string SoundsKey = ServicesSaveKeys.Sounds;
        public const string VibrationKey = ServicesSaveKeys.Vibration;
        private const string Off = "off";
        // One press is one moment: the same cue again inside this window is the same moment (the Lab's 40 ms)
        public const float SameMomentS = 0.04f;

        // The author's settings (app/design.json's cues; the defaults until a wall's are applied)
        public static UiCueSettings Settings { get; private set; } = new UiCueSettings();

        // The haptics port (NullHaptics until the device build plugs a plugin in)
        public static IHaptics Haptics { get; set; } = new NullHaptics();

        // What the last Play decided (the Editor's line, the tests)
        public static UiCuePlay Last { get; private set; }
        private static float _lastAt = float.NegativeInfinity;

        private static AudioSource _source;
        private static readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();

        // The author's settings, as a wall applies them (a live push included); null = the defaults
        public static void Apply(UiCueSettings settings) => Settings = settings ?? new UiCueSettings();

        // The visitor's Sounds switch
        public static bool SoundsOn
        {
            get => IsOn(SoundsKey);
            set => DeviceStateStore.Current.Set(SoundsKey, value ? "on" : Off);
        }

        // The visitor's Vibration switch
        public static bool VibrationOn
        {
            get => IsOn(VibrationKey);
            set => DeviceStateStore.Current.Set(VibrationKey, value ? "on" : Off);
        }

        // Play one cue now (UiCueRule's ids: tap, open, found, collect, wrong, page); returns what played
        public static UiCuePlay Play(string id) => Play(id, null, null);

        // Play one cue now through the style's roles (UiEffects.Feedback): the role's clip and haptic kind in place of the cue's own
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

        // A sound's clip, loaded once; null when Resources holds none (the cue then plays its haptic only)
        public static AudioClip ClipOf(string sound)
        {
            if (Clips.TryGetValue(sound, out var clip)) return clip;
            clip = Resources.Load<AudioClip>(ResourcesFolder + sound);
            Debug.Assert(clip != null, "[Cues] no clip Resources/" + ResourcesFolder + sound);
            Clips[sound] = clip;
            return clip;
        }

        // Back to a fresh domain (StaticState.ResetAll)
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

        // The one 2D source the cues play through, made on first use and kept across scenes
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
