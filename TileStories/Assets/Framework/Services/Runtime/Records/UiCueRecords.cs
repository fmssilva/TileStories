using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The UI cues' settings as the author writes them (App > 1.2.5 Cues).
    // The Lab's D.card.fb: the haptics and sound masters, the haptics' strength, the sound volume, and one entry per cue. SERVICES-OWNED like ItemRef: the
    // cue rule reads it, Data's app/design.json holds it (AppDesignSettings.cues).
    [Serializable]
    public class UiCueSettings
    {
        // Haptics on (the app's master; the visitor's Vibration switch can still turn them off)
        public bool haptics = true;
        // "soft" | "medium" | "strong": every pattern scaled (0.6, 1, 1.5)
        public string haptics_strength = "medium";
        // Sounds on: quiet by default (the Lab's fb.sound false); the visitor's Sounds switch and the phone's silent switch still win
        public bool sound;
        // The cues' sound volume (0..1) under each cue's own
        public float volume = 0.5f;
        public List<UiCue> cues = UiCue.Defaults();
    }

    // One UI cue: on or off, its own volume, its haptic pattern and its sound (a named UI sound)
    [Serializable]
    public class UiCue
    {
        public string id = "";
        public bool on = true;
        public float vol = 1f;
        // a haptic kind: none, selection, light, medium, heavy, success, reward, warning, double, rumble
        public string hap = "none";
        // a UI sound's id (its file sfx/ui/<snd>.wav); "none" = silent
        public string snd = "none";

        public UiCue() { }

        public UiCue(string id, string hap, string snd, float vol)
        {
            this.id = id;
            this.hap = hap;
            this.snd = snd;
            this.vol = vol;
        }

        // The design system's cues: the Lab's six (phone/feedback.js D.card.fb.events) and the two snap cues, in the Editor's order
        public static List<UiCue> Defaults() => new List<UiCue>
        {
            new UiCue("tap", "selection", "tick", 0.6f),
            new UiCue("open", "light", "open", 1f),
            new UiCue("found", "success", "found", 1f),
            new UiCue("collect", "reward", "reward", 1f),
            new UiCue("wrong", "none", "hmm", 0.8f),
            new UiCue("page", "selection", "page", 0.7f),
            // - a piece placed on the wall (MD-124): the soft chime is the existing reward clip at 60 %; the hint has no sound
            new UiCue("snapped", "success", "reward", 0.6f),
            new UiCue("snap_hint", "selection", "none", 1f),
        };
    }
}
