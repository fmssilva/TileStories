namespace TileStories.Data
{
    // Every option string the composed blocks' data shares (_3.3 R14, R17), for the runtime and the Editor dropdowns: the same shape as
    // CardOptions, kept beside the element code. In each list the FIRST value is the default, also read for an unknown stored value.
    // An element's STYLE options are its own (ElementKindDefinition.StyleFields), not listed here.
    public static class ElementOptions
    {
        public const string PreviewAutomatic = "automatic";
        public const string PreviewCustom = "custom";
        public static readonly string[] PreviewModes = { PreviewAutomatic, PreviewCustom };
        public static readonly string[] PreviewModeLabels = { "Automatic", "Custom" };

        public const string PreviewTapOpenPage = "open_page";
        public const string PreviewTapNone = "none";
        public static readonly string[] PreviewTaps = { PreviewTapOpenPage, PreviewTapNone };
        public static readonly string[] PreviewTapLabels = { "Open The Page", "Nothing" };

        public const string PreviewEntryRise = "rise";
        public const string PreviewEntryNone = "none";
        public static readonly string[] PreviewEntries = { PreviewEntryRise, PreviewEntryNone };
        public static readonly string[] PreviewEntryLabels = { "Rises In", "None" };

        public const string MotionAuto = "auto";
        public const string MotionNone = "none";
        public const string MotionReveal = "reveal";
        public const string MotionSlideIn = "slide_in";
        public const string MotionParallax = "parallax";
        public const string MotionSlowZoom = "slow_zoom";
        public const string MotionPan = "pan";
        public static readonly string[] Motions = { MotionAuto, MotionNone, MotionReveal, MotionSlideIn, MotionParallax, MotionSlowZoom, MotionPan };
        public static readonly string[] MotionLabels = { "Auto", "None", "Reveal", "Slide In", "Parallax", "Slow Zoom", "Pan" };

        public const string StrengthSubtle = "subtle";
        public const string StrengthStrong = "strong";
        public static readonly string[] Strengths = { StrengthSubtle, StrengthStrong };
        public static readonly string[] StrengthLabels = { "Subtle", "Strong" };

        public const string TapNone = "none";
        public const string TapOpenItem = "open_item";
        public static readonly string[] Taps = { TapNone, TapOpenItem };
        public static readonly string[] TapLabels = { "None", "Opens the item" };

        public const string ScopePage = "page";
        public const string ScopeBlock = "block";
        public const string ScopeShared = "shared";
        public static readonly string[] Scopes = { ScopePage, ScopeBlock, ScopeShared };
        public static readonly string[] ScopeLabels = { "This Page", "Another Block", "Shared" };

        public const string ComponentOpenRow = "open_row";
        public const string ComponentPageChrome = "page_chrome";
        public static readonly string[] Components = { ComponentOpenRow, ComponentPageChrome };
        public static readonly string[] ComponentLabels = { "Open Row", "Page Chrome" };

        public const string ChromeShown = "shown";
        public const string ChromeHidden = "hidden";
        public static readonly string[] ChromeParts = { ChromeShown, ChromeHidden };
        public static readonly string[] ChromePartLabels = { "Shown", "Hidden" };

        public const string EmphasisPlain = TileStories.Services.OpenRowMotionRule.Plain;
        public const string EmphasisNudge = TileStories.Services.OpenRowMotionRule.Nudge;
        public const string EmphasisShine = TileStories.Services.OpenRowMotionRule.Shine;
        public static readonly string[] OpenRowEmphases = TileStories.Services.OpenRowMotionRule.Emphases;
        public static readonly string[] OpenRowEmphasisLabels = { "Plain", "Nudge", "Shine" };

        public static string OneOf(string value, string[] options)
        {
            if (value != null)
                foreach (string option in options)
                    if (option == value) return value;
            return options[0];
        }
    }
}
