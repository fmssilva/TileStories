// The POI Detail Card's config: card_settings and each POI's card.
// Block content is generic (_3.1 section 3.1): one BlockInstanceData of keyed values per block, its kind saying the keys; CardOptions
// lists every closed option's stored names (the section Divider's old names are kept for DividerNameRule, U-KIT-SEP-1).
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class CardSettings
    {
        public bool enabled = true;
        public string media_resources_path = "";
        public string default_media_library_resources_path = "";
        public CardContainerSettings container = new();
        public CardNavigationSettings navigation = new();
        public List<BlockKindSetting> kinds = new();
        public List<WordEntry> strings = new();
        public List<GlossaryEntry> glossary = new();
        public CardDemoSettings demo_card = new();
        public CardComponentSettings components = new();
        [AuthorOnly("the Editor's block templates (the add-block picker); the card never reads it")]
        public List<BlockTemplateData> block_templates = new();
        public CardSectionSettings sections = new();
        public CardOnTheWall on_the_wall = new();
        public CardDockSettings dock = new();
    }

    [Serializable]
    public class CardDockSettings
    {
        public List<CardDockHeight> height_cm = new();
    }

    [Serializable]
    public class CardDockHeight
    {
        public string family = "";
        public float cm;
    }

    [Serializable]
    public class CardOnTheWall
    {
        public WorldCell world = new();
        public WorldCell line = new();
    }

    [Serializable]
    public class CardSectionSettings
    {
        public string start = CardOptions.SectionStartTiles;
        public string divider = CardOptions.SectionDividerNone;
        public string divider_image = "";
        public string colour = CardOptions.SectionColourGroup;
        public float intensity = 0.12f;
        public float tint_depth = 120f;
        public string motion = CardOptions.SectionMotionReveal;
        public string replay = CardOptions.SectionReplayEveryPass;
        public string vary = CardOptions.SectionVarySame;

        public const float IntensityMin = 0.04f;
        public const float IntensityMax = 0.20f;
        public const float TintDepthMin = 40f;
        public const float TintDepthMax = 340f;
        public const float TintDepthDefault = 120f;
    }

    [Serializable]
    public class BlockTemplateData
    {
        public string key;
        public string name = "";
        public BlockInstanceData block = new();
    }

    [Serializable]
    public class CardComponentSettings
    {
        public string open_row_emphasis = ElementOptions.EmphasisNudge;
        public bool page_chrome_prev_next = true;
    }

    [Serializable]
    public class CardNavigationSettings
    {
        public string block_order = CardOptions.BlockOrderByFamily;
        public List<CardFamilySetting> families = new();
        public string group_by = CardOptions.GroupByFamily;
        public int min_blocks = 8;
        public int max_slots = 5;
        public bool follow_scroll = true;
        public string jump_raises_to = CardOptions.JumpRaisesFull;
        public string jump_motion = CardOptions.JumpMotionSmooth;
        public string back_button = CardOptions.BackButtonStepDown;
        public string top = CardOptions.NavNone;
        public string bottom = CardOptions.NavNone;
        public string menu = CardOptions.NavNone;
        public string placed_model_control = CardOptions.PlacedModelChip;
        public string show_at = CardOptions.ShowNavHalfAndFull;
        public string hide_on_scroll = CardOptions.HideOnScrollDown;
        public string labels = CardOptions.LabelsIconAndText;
        public bool show_counts = false;
        public string layout = CardOptions.LayoutScroll;
        public bool accordion_one_open = false;
        public CardNavBarSettings bar = new();

        public const int MinBlocksMin = 2;
        public const int MinBlocksMax = 30;
        public const int MaxSlotsMin = 3;
        public const int MaxSlotsMax = 5;
    }

    [Serializable]
    public class CardFamilySetting
    {
        public string family;
        public int order;
        public bool at_end;
    }

    [Serializable]
    public class CardNavBarSettings
    {
        public bool enabled = true;
        public string position = CardOptions.NavBarBottom;
        public string shape = CardOptions.NavBarFloating;
        public string fill = CardOptions.NavBarSolid;
        public string indicator = CardOptions.NavBarIndicatorRaised;
        public string chosen_icon = CardOptions.NavBarChosenIconFilled;
        public string labels = CardOptions.NavBarLabelsIconAndText;
        public string icon_color = CardOptions.NavBarIconGroup;
        public string selected_color = CardOptions.NavBarColourGroup;
        public bool bold_selected = true;
        public string show = CardOptions.NavBarShowAlways;
        public string hide_on_scroll = CardOptions.NavBarHideNever;
        public string sticky_action = CardOptions.NavBarStickyAuto;
        public List<CardNavBarItem> items = new();
        public List<ItemRef> actions = new() { new ItemRef(GuideAction) };
        public const string GuideAction = "menu";
    }

    [Serializable]
    public class CardNavBarItem
    {
        public string key;
        public bool shown = true;
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> label = new();
        public string icon = "";
        public string icon_selected = "";
        public string color = "";
        public List<string> families = new();
        public string section_style = "";
    }

    [Serializable]
    public class CardDemoSettings
    {
        public bool enabled = false;
        public string poi_id = "";
        public string stop = CardOptions.StopHalf;
    }

    [Serializable]
    public class GlossaryEntry
    {
        [VisitorText] public string term;
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> definition = new();
    }

    [Serializable]
    public class CardContainerSettings
    {
        public string open_stop = CardOptions.StopPeek;
        public float half_max_ratio = 0.40f;
        public string full_height = CardOptions.FullHeightTop;
        public string top_band = CardOptions.TopBandFade;
        public string blocks = CardOptions.BlocksOpen;
        public bool dismiss_on_tap_outside = true;
        public bool keep_audio_on_close = true;
        public string audio_when_another_starts = CardOptions.AudioSwitch;
        public bool audio_android_output_poll;
        public bool reduce_motion;
        public bool peek_next_card = true;

        public const float HalfMaxRatioMin = 0.25f;
        public const float HalfMaxRatioMax = 0.40f;
    }

    [Serializable]
    public class BlockKindSetting
    {
        public string kind;
        public bool enabled = true;
        public string default_variant = "";
        [AuthorOnly("a row note for the author (the Details popup); no runtime code reads it")]
        public string details = "";
        public List<BlockFieldDefault> field_defaults = new();
    }

    [Serializable]
    public class BlockFieldDefault
    {
        public string key;
        public string value;
    }

    [Serializable]
    public class POICardData
    {
        public List<BlockInstanceData> blocks = new();
        [AuthorOnly("the Editor's block-key memory (TaxonomyRowKeys.TakeBlockKey); the card never reads it")]
        public int last_block_number;
    }

    [Serializable]
    public class BlockInstanceData
    {
        public string key;
        public string kind;
        public string variant = "";
        public string display = CardOptions.DisplayInline;
        public string emphasis = CardOptions.EmphasisNormal;
        public List<BlockFieldValue> fields = new();
        public ShownTags tags = new();
        public List<GuideAsk> asks = new();
        public float dock_cm = -1f;
        public string on_wall = "";
    }

    [Serializable]
    public class BlockFieldValue
    {
        public string key;
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> text = new();
        public float number;
        public bool flag;
        public string value = "";
        public string asset = "";
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> asset_by_language = new();
        public List<BlockItemData> items = new();
    }

    [Serializable]
    public class BlockItemData
    {
        public List<BlockItemFieldValue> fields = new();
    }

    [Serializable]
    public class BlockItemFieldValue
    {
        public string key;
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> text = new();
        public float number;
        public bool flag;
        public string value = "";
        public string asset = "";
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> asset_by_language = new();
    }

    public static class CardOptions
    {
        public const string StopPeek = "peek";
        public const string StopHalf = "half";
        public const string StopFull = "full";
        public static readonly string[] OpenStops = { StopPeek, StopHalf };
        public static readonly string[] DemoStops = { StopPeek, StopHalf, StopFull };

        public const string FullHeightTop = "top";
        public const string FullHeightCameraStrip = "camera_strip";
        public static readonly string[] FullHeights = { FullHeightTop, FullHeightCameraStrip };
        public static readonly string[] FullHeightLabels = { "To The Top", "Leave A Camera Strip" };

        public const string TopBandFade = "fade";
        public const string TopBandGlass = "glass";
        public static readonly string[] TopBands = { TopBandFade, TopBandGlass };
        public static readonly string[] TopBandLabels = { "Fade", "Glass" };

        public const string BlocksOpen = "open";
        public const string BlocksCards = "cards";
        public static readonly string[] Blocks = { BlocksOpen, BlocksCards };
        public static readonly string[] BlockLabels = { "Open", "Cards" };

        public const string SectionStartPlain = "plain";
        public const string SectionStartBands = "bands";
        public const string SectionStartFade = "fade";
        public const string SectionStartWave = "wave";
        public const string SectionStartTiles = "tiles";
        public static readonly string[] SectionStarts = { SectionStartPlain, SectionStartBands, SectionStartFade, SectionStartWave, SectionStartTiles };
        public static readonly string[] SectionStartLabels = { "Plain", "Bands", "Fade", "Wave", "Tiles" };
        public const string SectionDividerNone = "none";
        public const string SectionDividerHairline = "hairline";
        public const string SectionDividerOrnament = "ornament";
        public const string SectionDividerAzulejo = "azulejo";
        public const string SectionDividerMosaic = "mosaic";
        public const string SectionDividerImage = "image";
        public const string SectionColourGroup = "group";
        public const string SectionColourAccent = "accent";
        public const string SectionColourNeutral = "neutral";
        public static readonly string[] SectionColours = { SectionColourGroup, SectionColourAccent, SectionColourNeutral };
        public static readonly string[] SectionColourLabels = { "Group", "Accent", "Neutral" };
        public const string SectionMotionStill = "still";
        public const string SectionMotionReveal = "reveal";
        public const string SectionMotionDrift = "drift";
        public static readonly string[] SectionMotions = { SectionMotionStill, SectionMotionReveal, SectionMotionDrift };
        public static readonly string[] SectionMotionLabels = { "Still", "Reveal", "Drift" };
        public const string SectionReplayEveryPass = "every_pass";
        public const string SectionReplayOnce = "once";
        public static readonly string[] SectionReplays = { SectionReplayEveryPass, SectionReplayOnce };
        public static readonly string[] SectionReplayLabels = { "Every Pass", "Once" };
        public const string SectionVarySame = "same";
        public const string SectionVaryByGroup = "by_group";
        public static readonly string[] SectionVaries = { SectionVarySame, SectionVaryByGroup };
        public static readonly string[] SectionVaryLabels = { "Same", "By Group" };

        public const string NavBarBottom = "bottom";
        public const string NavBarTop = "top";
        public const string NavBarUnderTitle = "under_title";
        public static readonly string[] NavBarPositions = { NavBarBottom, NavBarTop };
        public static readonly string[] NavBarPositionLabels = { "Bottom", "Top" };
        public const string NavBarFloating = "floating";
        public const string NavBarFullWidth = "full_width";
        public static readonly string[] NavBarShapes = { NavBarFloating, NavBarFullWidth };
        public static readonly string[] NavBarShapeLabels = { "Floating", "Full Width" };
        public const string NavBarSolid = "solid";
        public const string NavBarGlass = "glass";
        public const string NavBarClear = "clear";
        public static readonly string[] NavBarFills = { NavBarSolid, NavBarGlass, NavBarClear };
        public static readonly string[] NavBarFillLabels = { "Solid", "Glass", "Clear" };
        public const string NavBarIndicatorRaised = "raised";
        public const string NavBarIndicatorPill = "pill";
        public const string NavBarIndicatorUnderline = "underline";
        public const string NavBarIndicatorNone = "none";
        public static readonly string[] NavBarIndicators = { NavBarIndicatorRaised, NavBarIndicatorPill, NavBarIndicatorUnderline, NavBarIndicatorNone };
        public static readonly string[] NavBarIndicatorLabels = { "Raised", "Pill", "Underline", "None" };
        public const string NavBarChosenIconPlain = "plain";
        public const string NavBarChosenIconFilled = "filled";
        public static readonly string[] NavBarChosenIcons = { NavBarChosenIconPlain, NavBarChosenIconFilled };
        public static readonly string[] NavBarChosenIconLabels = { "Plain", "Filled" };
        public const string NavBarLabelsIconAndText = "icon_and_text";
        public const string NavBarLabelsIcon = "icon";
        public const string NavBarLabelsText = "text";
        public const string NavBarLabelsSelectedOnly = "selected_only";
        public static readonly string[] NavBarLabels = { NavBarLabelsIconAndText, NavBarLabelsIcon, NavBarLabelsText, NavBarLabelsSelectedOnly };
        public static readonly string[] NavBarLabelLabels = { "Icon And Text", "Icon", "Text", "Text On The Chosen" };
        public const string NavBarColourAccent = "accent";
        public const string NavBarColourInk = "ink";
        public const string NavBarColourGroup = "group";
        public static readonly string[] NavBarSelectedColours = { NavBarColourAccent, NavBarColourInk, NavBarColourGroup };
        public static readonly string[] NavBarSelectedColourLabels = { "Accent", "Ink", "Group" };
        public const string NavBarIconGroup = "group";
        public const string NavBarIconAccent = "accent";
        public const string NavBarIconNeutral = "neutral";
        public static readonly string[] NavBarIconColours = { NavBarIconGroup, NavBarIconAccent, NavBarIconNeutral };
        public static readonly string[] NavBarIconColourLabels = { "Group", "Accent", "Neutral" };
        public const string NavBarShowAlways = "always";
        public const string NavBarShowAfterHero = "after_hero";
        public static readonly string[] NavBarShows = { NavBarShowAlways, NavBarShowAfterHero };
        public static readonly string[] NavBarShowLabels = { "Always", "After The Hero" };
        public const string NavBarHideNever = "never";
        public const string NavBarHideDown = "down";
        public static readonly string[] NavBarHides = { NavBarHideNever, NavBarHideDown };
        public const string NavBarStickyAuto = "auto";
        public const string NavBarStickyShown = "shown";
        public const string NavBarStickyHidden = "hidden";
        public static readonly string[] NavBarStickyActions = { NavBarStickyAuto, NavBarStickyShown, NavBarStickyHidden };
        public static readonly string[] NavBarStickyActionLabels = { "Automatic", "Shown", "Hidden" };

        public const string AudioSwitch = "switch";
        public const string AudioQueue = "queue";
        public static readonly string[] AudioModes = { AudioSwitch, AudioQueue };
        public static readonly string[] AudioModeLabels = { "Switch To The New One", "Queue The New One" };
        public static bool QueuesAudio(string mode) => mode == AudioQueue;

        public const string BlockOrderAuthored = "authored";
        public const string BlockOrderEndFamiliesLast = "end_families_last";
        public const string BlockOrderByFamily = "by_family";
        public static readonly string[] BlockOrders = { BlockOrderAuthored, BlockOrderEndFamiliesLast, BlockOrderByFamily };
        public static readonly string[] BlockOrderLabels = { "As Authored", "End Families Last", "Grouped By Family" };

        public const string FormatRead = "read";
        public const string FormatLook = "look";
        public const string FormatWatch = "watch";
        public const string FormatListen = "listen";
        public const string FormatModel = "model";
        public const string FormatInteract = "interact";
        public static readonly string[] Formats = { FormatRead, FormatLook, FormatWatch, FormatListen, FormatModel, FormatInteract };

        public const string NeedHeadphones = "headphones";
        public const string NeedCamera = "camera";
        public const string NeedNetwork = "network";
        public static readonly string[] Needs = { NeedHeadphones, NeedCamera, NeedNetwork };

        public const string GroupByFamily = "family";
        public const string GroupByFormat = "format";
        public static readonly string[] GroupBys = { GroupByFamily, GroupByFormat };

        public const string JumpRaisesFull = "full";
        public const string JumpRaisesKeep = "keep";
        public static readonly string[] JumpRaises = { JumpRaisesFull, JumpRaisesKeep };

        public const string JumpMotionSmooth = "smooth";
        public const string JumpMotionInstant = "instant";
        public static readonly string[] JumpMotions = { JumpMotionSmooth, JumpMotionInstant };
        public static readonly string[] JumpRaiseLabels = { "Full", "Keep Its Stop" };
        public static readonly string[] JumpMotionLabels = { "Smooth", "Instant" };

        public const string BackButtonStepDown = "step_down";
        public const string BackButtonNone = "none";
        public static readonly string[] BackButtons = { BackButtonStepDown, BackButtonNone };
        public static readonly string[] BackButtonLabels = { "Step The Card Down", "Leave It To The App" };

        public const string NavNone = "none";
        public const string NavNoneLabel = "None";

        public const string PlacedModelChip = "chip";
        public const string PlacedModelNone = "none";
        public static readonly string[] PlacedModelControls = { PlacedModelChip, PlacedModelNone };
        public static readonly string[] PlacedModelControlLabels = { "Chip", "None" };

        public const string ModeLight = "light";
        public const string ModeDark = "dark";
        public static readonly string[] Modes = { ModeLight, ModeDark };
        public static readonly string[] ModeLabels = { "Light", "Dark" };

        public const string ShowNavHalfAndFull = "half_and_full";
        public const string ShowNavFullOnly = "full_only";
        public static readonly string[] ShowNavigationAts = { ShowNavHalfAndFull, ShowNavFullOnly };
        public static readonly string[] ShowNavigationAtLabels = { "Half And Full", "Full Only" };

        public const string HideOnScrollDown = "down";
        public const string HideOnScrollNever = "never";
        public static readonly string[] HideOnScrolls = { HideOnScrollDown, HideOnScrollNever };
        public static readonly string[] HideOnScrollLabels = { "When Scrolling Down", "Never" };

        public const string LabelsIconAndText = "icon_and_text";
        public const string LabelsIcon = "icon";
        public const string LabelsText = "text";
        public static readonly string[] Labels = { LabelsIconAndText, LabelsIcon, LabelsText };
        public static readonly string[] LabelsLabels = { "Icon And Text", "Icon", "Text" };

        public const string LayoutScroll = "scroll";
        public const string LayoutAccordion = "accordion";
        public const string LayoutTabs = "tabs";
        public const string LayoutPages = "pages";
        public static readonly string[] Layouts = { LayoutScroll, LayoutAccordion, LayoutTabs, LayoutPages };
        public static readonly string[] LayoutLabels = { "Scroll", "Accordion", "Tabs", "Pages" };

        public static readonly string[] GroupByLabels = { "Family", "Format" };

        public const string DisplayInline = "inline";
        public const string DisplayExpandable = "expandable";
        public const string DisplayTakeover = "takeover";

        public const string EmphasisNormal = "normal";
        public const string EmphasisFeatured = "featured";
        public const string EmphasisQuiet = "quiet";
        public static readonly string[] Emphases = { EmphasisNormal, EmphasisFeatured, EmphasisQuiet };
        public static readonly string[] EmphasisLabels = { "Normal", "Featured", "Quiet" };
    }
}
