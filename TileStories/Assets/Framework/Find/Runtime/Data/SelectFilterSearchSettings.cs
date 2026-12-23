// The Select, Filter & Search domain's config block (WallConfigData.select_filter_search,
// _2.6_Select_Filter_Search.md section 3). One sub-block per job, and one Editor Tab
// sub-foldout per sub-block:
using System;
using UnityEngine;

namespace TileStories.Data
{
    [Serializable]
    public class SelectFilterSearchSettings
    {
        public bool enabled = true;
        public SelectionSettings selection = new();
        public SearchSettings search = new();
        public FilterSettings filter = new();
        public ResultsSettings results = new();
        public MinimapSettings minimap = new();
        public VoiceSettings voice = new();
    }

    [Serializable]
    public class SelectionSettings
    {
        public bool highlight_enabled = true;
        public float dim_alpha = 0.3f;

        public const float DimAlphaMin = 0f;
        public const float DimAlphaMax = 1f;
    }

    [Serializable]
    public class SearchSettings
    {
        public string mode = SelectFilterSearchOptions.ModeDynamic;
        public string match_mode = SelectFilterSearchOptions.MatchAll;
        public string prefix_matching = SelectFilterSearchOptions.PrefixAllFields;
        public int typo_tolerance = 1;
        public string no_results_message = "No matches for \"{query}\" - try removing a filter.";
        public string no_results_filters_message = "Nothing matches these filters - try removing one.";

        public const int TypoToleranceMax = 2;
    }

    [Serializable]
    public class FilterSettings
    {
        public bool category_facet = true;
        public bool badge_facet = true;
        public bool status_facet = true;
        public bool hierarchy_facet = true;
        public string mismatch = SelectFilterSearchOptions.MismatchHide;
        public float dim_alpha = 0.3f;
        public bool relax_suggestion = true;
    }

    [Serializable]
    public class ResultsSettings
    {
        public string default_view = SelectFilterSearchOptions.ViewList;
        public bool remember_last_view;
        public int recent_count = 5;
        public bool suggestions_enabled = true;
        public string suggestion_source = SelectFilterSearchOptions.SuggestCategoryDistribution;

        public const int RecentCountMax = 20;
    }

    [Serializable]
    public class MinimapSettings
    {
        public bool enabled = true;
        public string visibility = SelectFilterSearchOptions.VisibilityToggle;
        public string icon_style = SelectFilterSearchOptions.IconCategoryDots;
        public float dot_size_px = 20f;
        public float tap_target_px = 44f;
        public string projection = SelectFilterSearchOptions.ProjectionAuto;
        public string bounds_mode = SelectFilterSearchOptions.BoundsAuto;
        public Vector3 bounds_min;
        public Vector3 bounds_max;

        public const float DotSizeMin = 4f;
        public const float DotSizeMax = 40f;
        public const float TapTargetMin = 24f;
        public const float TapTargetMax = 88f;
    }

    [Serializable]
    public class VoiceSettings
    {
        public bool enabled;
        public string indicator_style = SelectFilterSearchOptions.IndicatorMicText;
    }

    public static class SelectFilterSearchOptions
    {
        public const string ModeDynamic = "dynamic";
        public const string ModeExplicit = "explicit";
        public static readonly string[] Modes = { ModeDynamic, ModeExplicit };

        public const string MatchAll = "all";
        public const string MatchAny = "any";
        public static readonly string[] MatchModes = { MatchAll, MatchAny };

        public const string PrefixOff = "off";
        public const string PrefixNameOnly = "name_only";
        public const string PrefixAllFields = "all_fields";
        public static readonly string[] PrefixModes = { PrefixOff, PrefixNameOnly, PrefixAllFields };

        public const string MismatchHide = "hide";
        public const string MismatchDim = "dim";
        public static readonly string[] Mismatches = { MismatchHide, MismatchDim };

        public const string ViewList = "list";
        public const string ViewMinimap = "minimap";
        public const string ViewCameraHighlight = "camera_highlight";
        public static readonly string[] Views = { ViewList, ViewMinimap, ViewCameraHighlight };

        public const string SuggestCategoryDistribution = "category_distribution";
        public const string SuggestRecentFirst = "recent_first";
        public static readonly string[] SuggestionSources = { SuggestCategoryDistribution, SuggestRecentFirst };

        public const string VisibilityAlways = "always";
        public const string VisibilityToggle = "toggle";
        public static readonly string[] Visibilities = { VisibilityAlways, VisibilityToggle };

        public const string IconDotsOnly = "dots_only";
        public const string IconCategoryDots = "category_colored_dots";
        public const string IconMini = "mini_icons";
        public static readonly string[] IconStyles = { IconDotsOnly, IconCategoryDots, IconMini };

        public const string ProjectionAuto = "auto";
        public const string ProjectionWall = "wall";
        public const string ProjectionFloor = "floor";
        public static readonly string[] Projections = { ProjectionAuto, ProjectionWall, ProjectionFloor };

        public const string BoundsAuto = "auto";
        public const string BoundsManual = "manual";
        public static readonly string[] BoundsModes = { BoundsAuto, BoundsManual };

        public const string IndicatorMicText = "mic_text";
        public const string IndicatorListenBar = "listen_bar";
        public static readonly string[] IndicatorStyles = { IndicatorMicText, IndicatorListenBar };

        public static SearchMatchMode ParseMatchMode(string value) =>
            value == MatchAny ? SearchMatchMode.Any : SearchMatchMode.All;

        public static SearchPrefixScope ParsePrefix(string value) => value switch
        {
            PrefixOff => SearchPrefixScope.Off,
            PrefixNameOnly => SearchPrefixScope.NameOnly,
            _ => SearchPrefixScope.AllFields,
        };

        public static SearchOptions ToSearchOptions(SearchSettings s) => s == null
            ? SearchOptions.Default
            : new SearchOptions(ParseMatchMode(s.match_mode), ParsePrefix(s.prefix_matching),
                Mathf.Clamp(s.typo_tolerance, 0, SearchSettings.TypoToleranceMax));

        public static float MismatchAlpha(FilterSettings f) =>
            f != null && f.mismatch == MismatchDim ? Mathf.Clamp01(f.dim_alpha) : 0f;
    }
}
