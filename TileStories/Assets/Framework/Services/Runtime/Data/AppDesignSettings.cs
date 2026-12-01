using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The wall's app/design.json: start style, knob cells, bright light, Reduce Motion, cues.
    // App > 1.2 Design system, the file Apps/<Wall>/Data/app/design.json (the Lab's D.app.theme, D.app.brightLight, D.app.motion, the
    // UI cues' D.card.fb). The author's design picks the app starts with:
    //   - theme: the style a visitor starts on and each knob's design cells (Style x Mode; an empty cell shows the style's own,
    //     ThemeCellRule); the mode a visitor starts on stays CardSettings.default_mode until M2 moves it here;
    //   - bright_light: Auto or Off, and the brightness it starts at;
    //   - motion_reduced: what Reduce Motion does to a transition, a 0.2 s fade or a cut;
    //   - cues: the six UI cues, the haptics and sound masters.
    // Services' record in TileStories.Data (Services/Runtime/Data); AppShell's AppDesignHost applies it to ThemeController and UiCueService.
    [Serializable]
    public class AppDesignSettings
    {
        public AppThemePicks theme = new AppThemePicks();
        public BrightLightSettings bright_light = new BrightLightSettings();
        // "fade" | "cut" (ReducedTransition)
        public string motion_reduced = "fade";
        public UiCueSettings cues = new UiCueSettings();
    }

    // The app's theme picks: the start style ("" = the theme's first) and one cell table per knob that has any
    [Serializable]
    public class AppThemePicks
    {
        public string style = "";
        public List<KnobCells> knobs = new List<KnobCells>();
    }

    // One knob's design cells ("style:premium|mode:light" -> an option key)
    [Serializable]
    public class KnobCells
    {
        public string knob = "";
        public List<ScopeCell> cells = new List<ScopeCell>();
    }

    // Bright light: "auto" (the camera's light estimate sets the sun state) or "off", and the brightness (0..1) it starts at. Data
    // cannot see Services.Ui: the defaults are BrightLightRule.Auto and .DefaultThreshold (AppDesignSettingsTests holds them equal)
    [Serializable]
    public class BrightLightSettings
    {
        public string mode = "auto";
        public float threshold = 0.8f;
    }
}
