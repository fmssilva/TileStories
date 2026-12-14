using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The wall's app/design.json: start Theme, knob cells, bright light, Reduce Motion, cues.
    // App > 1.2 Design system, the file Apps/<Wall>/Data/app/design.json (the Lab's D.app.theme, D.app.brightLight, D.app.motion, the
    // UI cues' D.card.fb). The author's design picks the app starts with:
    //   - themes: the style each Theme wears (App > 1.1 Themes; empty = the theme asset's: Premium -> Glass, Playful -> Balloons);
    //   - theme: the Theme and the mode a visitor starts on, and each knob's design cells (Theme x Mode; an empty cell shows
    //     the style's own, ThemeCellRule);
    //   - bright_light: Auto or Off, and the brightness it starts at;
    //   - motion_reduced: what Reduce Motion does to a transition, a 0.2 s fade or a cut;
    //   - cues: the six UI cues, the haptics and sound masters;
    //   - components: the shared components' plain options (the app-state notices' look, the Sub-row's lines).
    // Services' record in TileStories.Data (Services/Runtime/Data); AppShell's AppDesignHost applies it to ThemeController and UiCueService.
    [Serializable]
    public class AppDesignSettings
    {
        public AppThemeStyles themes = new AppThemeStyles();
        public AppThemePicks theme = new AppThemePicks();
        public BrightLightSettings bright_light = new BrightLightSettings();
        // "fade" | "cut" (ReducedTransition)
        public string motion_reduced = "fade";
        public UiCueSettings cues = new UiCueSettings();
        public AppComponentPicks components = new AppComponentPicks();
    }

    // The shared components' plain options (App > 1.2.4 Components; not Style x Mode cells)
    [Serializable]
    public class AppComponentPicks
    {
        // App-state notices' look: "disc" Status disc | "edge" Edge strip | "tile" Icon tile (TsNotice.Looks)
        public string notice = "disc";
        public string subRow = "both";
        // The Sub-row's well "raised" | "sunk" | "glow" and its period keys "raised" | "glow_underline" | "outline" (MD-166, 167)
        public string wellLook = "raised";
        public string periodLook = "raised";
        // the Navigation bar's lit button: "one" | "none"; its look "raised" | "lit"
        public string navHighlight = "one";
        public string navHiLook = "raised";
        public float navDepth = -1f;
        // The guide's Live panels (1.2.10, DC-161): how they move -- "comet" | "still" | "off" (LiveStateRule) -- and whether their
        // lights show ("on" | "off": Aurora, both modes, Live panels only)
        public string liveLight = "comet";
        public string aurora = "on";
    }

    // The style each Theme wears, by the Theme's key (a style of the catalogue: "glass", "balloons"); "" = the theme asset's own map
    [Serializable]
    public class AppThemeStyles
    {
        public string premium = "";
        public string playful = "";

        // The Themes given a style, as (Theme, style) pairs (ThemeController.SetThemeStyles)
        public IEnumerable<KeyValuePair<string, string>> Picked()
        {
            if (!string.IsNullOrEmpty(premium)) yield return new KeyValuePair<string, string>("premium", premium);
            if (!string.IsNullOrEmpty(playful)) yield return new KeyValuePair<string, string>("playful", playful);
        }
    }

    // The app's theme picks: the start Theme ("" = the theme's first), the start mode and one cell table per knob that has any
    [Serializable]
    public class AppThemePicks
    {
        // The start mode's options beside the theme's own modes: the phone's light or dark
        public const string ModeLight = "light";
        public const string ModeFollow = "follow";

        public string theme = "";
        // The mode a new visitor starts on: one of the theme's modes ("light", "dark") or "follow" (the phone's own). A visitor's
        // pick in the card's Aa settings wins (ProfileRule.Mode)
        public string mode = ModeLight;
        public List<KnobCells> knobs = new List<KnobCells>();
    }

    // One knob's design cells ("theme:premium|mode:light" -> an option key)
    [Serializable]
    public class KnobCells
    {
        public string knob = "";
        [Scoped(ScopeKind.Design)]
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
