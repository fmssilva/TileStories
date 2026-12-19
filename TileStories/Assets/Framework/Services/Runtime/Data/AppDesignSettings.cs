using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The wall's app/design.json: start Theme, knob cells, bright light, Reduce Motion, cues.
    // App > 1.2 Design system, the file Apps/<Wall>/Data/app/design.json (the Lab's D.app.theme, D.app.brightLight, D.app.motion, the
    // UI cues' D.card.fb). The author's design picks the app starts with:
    [Serializable]
    public class AppDesignSettings
    {
        public AppThemeStyles themes = new AppThemeStyles();
        public AppThemePicks theme = new AppThemePicks();
        public BrightLightSettings bright_light = new BrightLightSettings();
        public string motion_reduced = "fade";
        public UiCueSettings cues = new UiCueSettings();
        public AppComponentPicks components = new AppComponentPicks();
    }

    [Serializable]
    public class AppComponentPicks
    {
        public string notice = "disc";
        public string wellLook = "raised";
        public string periodLook = "raised";
        public string navHighlight = "one";
        public string navHiLook = "raised";
        public float navDepth = -1f;
        public string liveLight = "comet";
        public string aurora = "on";
    }

    [Serializable]
    public class AppThemeStyles
    {
        public string premium = "";
        public string playful = "";

        public IEnumerable<KeyValuePair<string, string>> Picked()
        {
            if (!string.IsNullOrEmpty(premium)) yield return new KeyValuePair<string, string>("premium", premium);
            if (!string.IsNullOrEmpty(playful)) yield return new KeyValuePair<string, string>("playful", playful);
        }
    }

    [Serializable]
    public class AppThemePicks
    {
        public const string ModeLight = "light";
        public const string ModeFollow = "follow";

        public string theme = "";
        public string mode = ModeLight;
        public List<KnobCells> knobs = new List<KnobCells>();
    }

    [Serializable]
    public class KnobCells
    {
        public string knob = "";
        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> cells = new List<ScopeCell>();
    }

    [Serializable]
    public class BrightLightSettings
    {
        public string mode = "auto";
        public float threshold = 0.8f;
    }
}
