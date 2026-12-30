// The UI cues' settings as the author writes them.
// One UiCue a cue id (haptic, sound, volume); Defaults in UiCueRule's order (wall_found: U-WC2-8d).
using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    [Serializable]
    public class UiCueSettings
    {
        public bool haptics = true;
        public string haptics_strength = "medium";
        public bool sound;
        public float volume = 0.5f;
        public List<UiCue> cues = UiCue.Defaults();
    }

    [Serializable]
    public class UiCue
    {
        public string id = "";
        public bool on = true;
        public float vol = 1f;
        public string hap = "none";
        public string snd = "none";

        public UiCue() { }

        public UiCue(string id, string hap, string snd, float vol)
        {
            this.id = id;
            this.hap = hap;
            this.snd = snd;
            this.vol = vol;
        }

        public static List<UiCue> Defaults() => new List<UiCue>
        {
            new UiCue("tap", "selection", "tick", 0.6f),
            new UiCue("select", "selection", "tick", 0.3f),
            new UiCue("open", "light", "open", 1f),
            new UiCue("found", "success", "found", 1f),
            new UiCue("collect", "reward", "reward", 1f),
            new UiCue("wrong", "none", "hmm", 0.8f),
            new UiCue("page", "selection", "page", 0.7f),
            new UiCue("snapped", "success", "reward", 0.6f),
            new UiCue("snap_hint", "selection", "none", 1f),
            new UiCue("wall_found", "light", "none", 1f),
            new UiCue("quake", "rumble", "quake", 0.8f),
        };
    }
}
